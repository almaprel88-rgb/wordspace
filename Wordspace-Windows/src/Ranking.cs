using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace Wordspace
{
    public sealed class RankingPlayer
    {
        public string name { get; set; }
        public string level { get; set; }
        public int points { get; set; }
    }

    public sealed class RankingTable
    {
        public RankingPlayer[] players { get; set; }
    }

    internal sealed class RankingClient : IDisposable
    {
        private readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri("https://wordspace-english-practice.almondbat4096.chatgpt.site/"),
            Timeout = TimeSpan.FromSeconds(15)
        };
        private readonly JavaScriptSerializer json = new JavaScriptSerializer();

        public RankingClient()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }

        public async Task<RankingPlayer[]> Read()
        {
            var table = json.Deserialize<RankingTable>(await http.GetStringAsync("api/leaderboard"));
            if (table == null || table.players == null) throw new InvalidOperationException("Ranking is unavailable.");
            return table.players;
        }

        public async Task Publish(ProgressData data, string name, CourseLevel level)
        {
            using (var request = Create(HttpMethod.Put, data))
            {
                request.Content = new StringContent(json.Serialize(new { name, level = level.Id, points = data.Points }),
                    Encoding.UTF8, "application/json");
                using (var reply = await http.SendAsync(request)) reply.EnsureSuccessStatusCode();
            }
        }

        public async Task Hide(ProgressData data)
        {
            using (var request = Create(HttpMethod.Delete, data))
            using (var reply = await http.SendAsync(request))
            {
                if (reply.StatusCode != HttpStatusCode.NotFound) reply.EnsureSuccessStatusCode();
            }
        }

        private static HttpRequestMessage Create(HttpMethod verb, ProgressData data)
        {
            var request = new HttpRequestMessage(verb, "api/leaderboard/" + data.RankingId);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", data.RankingToken);
            return request;
        }

        public void Dispose()
        {
            http.Dispose();
        }
    }

    internal sealed partial class MainWindow
    {
        private readonly RankingClient rankingClient = new RankingClient();

        private async void ShowRanking()
        {
            var view = Page("ranking", 780);
            PageTitle("Дружеский рейтинг", "Сравни очки с другими игроками Wordspace. В таблице видны ник, уровень и очки.");
            var name = new TextBox { Text = progress.Data.RankingName ?? "", MaxLength = 24 };
            AutomationProperties.SetName(name, "Публичный ник в рейтинге");
            var status = Caption("", 6);
            AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
            var rows = Stack();
            var publish = Button("Опубликовать результат", () => { }, "Primary", "trophy");
            var refresh = Button("Обновить", () => { }, "Action", "repeat");
            var hide = Button("Скрыть мой результат", () => { }, "Nav");
            hide.Visibility = progress.Data.RankingName == null ? Visibility.Collapsed : Visibility.Visible;
            var controls = Actions(publish, refresh, hide);
            controls.Margin = new Thickness(0, 9, 0, 0);
            var editor = Card(Stack(Field("Твой ник", name), Caption("Твой результат: " + PointsText(progress.Data.Points)),
                controls, status), 15);
            body.Children.Add(editor);
            rows.Margin = new Thickness(0, 11, 0, 0);
            body.Children.Add(rows);

            Func<Task> load = async () =>
            {
                var players = await rankingClient.Read();
                if (body != view) return;
                rows.Children.Clear();
                if (players.Length == 0)
                {
                    rows.Children.Add(Card(Caption("Здесь появятся первые результаты игроков.", 0), 15));
                    return;
                }
                for (int index = 0; index < players.Length; index++)
                {
                    var player = players[index];
                    var row = Columns(new GridLength(35), Star(), new GridLength(45), new GridLength(84));
                    Put(row, Text((index + 1).ToString(), 16, index < 3 ? Accent("yellow") : Theme("Muted"), true), 0, 0);
                    Put(row, Text(player.name, 16, null, true), 0, 1);
                    Put(row, Text(player.level, 14, Theme("Muted")), 0, 2);
                    var amount = Text(player.points.ToString(), 16, Theme("Mint"), true);
                    amount.HorizontalAlignment = HorizontalAlignment.Right;
                    Put(row, amount, 0, 3);
                    var line = Card(row, 10);
                    line.Margin = new Thickness(0, 0, 0, 5);
                    rows.Children.Add(line);
                }
            };

            Func<Func<Task>, string, Task> run = async (operation, success) =>
            {
                publish.IsEnabled = refresh.IsEnabled = hide.IsEnabled = false;
                status.Text = "Связываюсь с рейтингом…";
                try
                {
                    await operation();
                    status.Text = success;
                }
                catch (Exception error)
                {
                    if (!(error is HttpRequestException || error is TaskCanceledException ||
                        error is InvalidOperationException || error is ArgumentException)) throw;
                    status.Text = "Рейтинг сейчас недоступен. Проверь подключение и попробуй ещё раз.";
                }
                finally { publish.IsEnabled = refresh.IsEnabled = hide.IsEnabled = true; }
            };

            publish.Click += async (sender, args) =>
            {
                if (progress.Level == null)
                {
                    status.Text = "Пройди тест уровня, чтобы опубликовать результат.";
                    return;
                }
                string alias = Regex.Replace(name.Text.Trim(), @"\s+", " ");
                if (!Regex.IsMatch(alias, @"^[\p{L}\p{N}][\p{L}\p{N} _\-]{1,23}$"))
                {
                    status.Text = "В нике нужно от 2 до 24 букв, цифр, пробелов, дефисов или подчёркиваний.";
                    return;
                }
                if (!progress.PrepareRankingIdentity())
                {
                    status.Text = "Windows не смогла сохранить данные для рейтинга.";
                    return;
                }
                await run(async () =>
                {
                    await rankingClient.Publish(progress.Data, alias, progress.Level);
                    progress.SetRankingName(alias);
                    hide.Visibility = Visibility.Visible;
                    await load();
                }, "Результат опубликован.");
            };
            hide.Click += async (sender, args) => await run(async () =>
            {
                await rankingClient.Hide(progress.Data);
                progress.SetRankingName(null);
                hide.Visibility = Visibility.Collapsed;
                await load();
            }, "Результат скрыт.");
            refresh.Click += async (sender, args) => await run(load, "");
            await run(load, "");
        }
    }
}
