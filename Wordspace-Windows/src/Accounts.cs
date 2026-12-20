using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Wordspace
{
    internal sealed class AccountReply
    {
        public TrophyWallet collection { get; set; }
        public string error { get; set; }
        public string playerId { get; set; }
        public string token { get; set; }
        public string name { get; set; }
        public string level { get; set; }
        public int points { get; set; }
        public long expires { get; set; }
    }

    internal sealed partial class RankingClient
    {
        public async Task<AccountReply> Account(string mode, object data, string token = null)
        {
            bool idempotent = mode != "register" && mode != "link";
            var response = await ServerTransport.SendAsync(
                HttpMethod.Post, "api/account/" + mode, json.Serialize(data), token,
                TimeSpan.FromSeconds(20), idempotent).ConfigureAwait(false);
            AccountReply result = null;
            if (!string.IsNullOrWhiteSpace(response.Body))
            {
                try { result = json.Deserialize<AccountReply>(response.Body); }
                catch (ArgumentException) { result = null; }
            }
            if (result != null && !string.IsNullOrEmpty(result.error)) return result;
            if (!response.IsSuccessStatusCode) throw new HttpRequestException("HTTP " + (int)response.StatusCode);
            if (mode == "avatar" && (result == null || result.collection == null)) throw new InvalidDataException();
            if (mode != "avatar" && mode != "logout" && (result == null || !Regex.IsMatch(result.playerId ?? "", "^[a-f0-9]{32}$") ||
                !Regex.IsMatch(result.token ?? "", "^[a-f0-9]{64}$") || string.IsNullOrEmpty(result.name)))
                throw new InvalidDataException();
            return result;
        }
    }

    internal sealed partial class LearningProgress
    {
        public bool SessionExpired
        {
            get { return !string.IsNullOrEmpty(Data.AccountEmail) &&
                Data.SessionExpires <= (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds; }
        }

        private string ProfileFile(string id)
        {
            if (!Regex.IsMatch(id ?? "", "^[a-f0-9]{32}$")) throw new InvalidDataException();
            return Path.Combine(Path.GetDirectoryName(filePath), "profile-" + id + ".json");
        }

        public LearningProgress EnterAccount(AccountReply result, string email, bool link)
        {
            var profile = link ? this : new LearningProgress(ProfileFile(result.playerId), clock);
            var active = new LearningProgress(filePath, clock);
            active.Data = json.Deserialize<ProgressData>(json.Serialize(profile.Data));
            active.Data.AccountEmail = email;
            active.Data.Wallet = result.collection ?? new TrophyWallet();
            active.Data.NicknameChanges = Math.Max(active.Data.NicknameChanges, active.Data.Wallet.renames);
            active.Data.RankingId = result.playerId;
            active.Data.RankingName = result.name;
            active.Data.RankingToken = result.token;
            active.Data.SessionExpires = result.expires;
            active.Data.Points = Math.Max(active.Data.Points, result.points);
            if (active.Data.Placement == null && result.level != "A1" && CourseLevel.Find(result.level) != null)
                active.Data.Placement = new PlacementResult { Level = result.level };
            active.Save();
            if (!active.Saved) throw new IOException();
            return active;
        }

        public LearningProgress LeaveAccount()
        {
            var local = new LearningProgress(ProfileFile(Data.RankingId), clock);
            local.Data = json.Deserialize<ProgressData>(json.Serialize(Data));
            local.Data.RankingToken = null;
            local.Data.AccountEmail = null;
            local.Data.SessionExpires = 0;
            local.Save();
            if (!local.Saved) throw new IOException();
            var empty = new LearningProgress(filePath, clock);
            empty.Data = new ProgressData { Version = 2 };
            empty.Save();
            if (!empty.Saved) throw new IOException();
            return empty;
        }
    }

    internal sealed partial class MainWindow
    {
        private void SwitchProfile(LearningProgress next)
        {
            var window = new MainWindow(catalog, next);
            Application.Current.MainWindow = window;
            window.Show();
            Close();
        }

        private async void SignOut()
        {
            StopRankingSyncTimer();
            var view = Page("nickname", 560);
            view.Children.Add(Caption("Сохраняем профиль на этом устройстве…"));
            try
            {
                var next = progress.LeaveAccount();
                try { await rankingClient.Account("logout", new { }, progress.Data.RankingToken); }
                catch (Exception) { /* Local sign-out must also work offline. */ }
                if (IsLoaded) SwitchProfile(next);
            }
            catch (IOException) { ShowSettings(); ShowNotice("Не удалось сохранить профиль на устройстве."); }
        }

        private static string AccountMessage(string code)
        {
            switch (code)
            {
                case "bad_credentials": return "Проверь почту и пароль. Если аккаунта ещё нет, нажми «Создать аккаунт».";
                case "invalid_email": return "Укажи адрес электронной почты полностью.";
                case "invalid_password": return "Пароль должен содержать от 12 до 128 символов.";
                case "name_taken": return "Этот ник уже занят. Выбери другой.";
                case "invalid_name": return "Начни ник с буквы или цифры. Допустимы пробел, дефис и _.";
                case "slow_down": return "Слишком много попыток. Попробуй снова через пять минут.";
                case "unavailable": return "Не удалось создать аккаунт. Попробуй войти или укажи другую почту.";
                case "link_failed": return "Не удалось подтвердить профиль. Проверь синхронизацию рейтинга.";
                default: return "Сервер недоступен. Проверь подключение и попробуй снова.";
            }
        }

        private void ShowAccount(string mode = "login")
        {
            bool link = mode == "link", create = mode == "register";
            var view = Page("nickname", 590);
            var title = link ? "Привязать почту" : create ? "Создать аккаунт" : "Войти в Wordspace";
            var email = new TextBox { MaxLength = 254, FontSize = 17 };
            var password = new PasswordBox { MaxLength = 128, FontSize = 17, Padding = new Thickness(10) };
            var repeat = new PasswordBox { MaxLength = 128, FontSize = 17, Padding = new Thickness(10) };
            var alias = new TextBox { MaxLength = 24, FontSize = 17 };
            foreach (var box in new[] { password, repeat })
            {
                box.Background = Theme("SurfaceElevated");
                box.Foreground = Theme("Ink");
                box.BorderBrush = Theme("Border");
                box.CaretBrush = Theme("Ink");
            }
            var credentials = Stack(Field("Электронная почта", email), Field("Пароль · от 12 символов", password));
            if (mode != "login") credentials.Children.Add(Field("Повтори пароль", repeat));
            var nick = Field("Ник в рейтинге · от 2 до 24 символов", alias);
            nick.Visibility = Visibility.Collapsed;
            var status = Text("", 14, Accent("peach"));
            var submit = Button(create ? "Далее" : link ? "Привязать почту" : "Войти", () => {}, "Primary");
            submit.IsDefault = true;
            var alternate = Button(link ? "Назад" : create ? "Уже есть аккаунт" : "Создать аккаунт", () => {});
            var offline = Button("Продолжить без сети", () =>
            {
                string chosen = create ? CleanNickname(alias.Text) : "";
                if (IsValidNickname(chosen) && progress.PrepareRankingIdentity())
                {
                    progress.SetRankingName(chosen);
                    ShowNotice("Ник «" + chosen + "» сохранён локально и автоматически отправится в рейтинг при подключении.");
                    OpenCoursePage(ShowOverview);
                    if (!progress.Data.GuideCompleted && StudyLevel != null) ShowAstronautGuide(0);
                    return;
                }
                ShowNicknameSetup(ShowOverview, false);
            }, "Action");
            offline.Visibility = Visibility.Collapsed;
            Action<bool> step = chooseName =>
            {
                credentials.Visibility = chooseName ? Visibility.Collapsed : Visibility.Visible;
                nick.Visibility = chooseName ? Visibility.Visible : Visibility.Collapsed;
                submit.Content = chooseName ? "Создать аккаунт" : "Далее";
                alternate.Content = chooseName ? "Назад" : "Уже есть аккаунт";
                Focus(chooseName ? alias : email);
            };
            alternate.Click += (s, e) =>
            {
                offline.Visibility = Visibility.Collapsed;
                if (nick.Visibility == Visibility.Visible) { step(false); status.Text = ""; }
                else if (link) OpenCoursePage(ShowOverview);
                else ShowAccount(create ? "login" : "register");
            };
            submit.Click += async (s, e) =>
            {
                offline.Visibility = Visibility.Collapsed;
                string address = email.Text.Trim().ToLowerInvariant();
                if (!Regex.IsMatch(address, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { status.Text = AccountMessage("invalid_email"); return; }
                if (password.Password.Length < 12) { status.Text = AccountMessage("invalid_password"); return; }
                if (mode != "login" && password.Password != repeat.Password) { status.Text = "Пароли не совпадают."; return; }
                if (create && nick.Visibility != Visibility.Visible) { status.Text = ""; step(true); return; }
                if (create && !IsValidNickname(CleanNickname(alias.Text))) { status.Text = AccountMessage("invalid_name"); return; }
                submit.IsEnabled = alternate.IsEnabled = offline.IsEnabled = credentials.IsEnabled = nick.IsEnabled = false;
                status.Text = "Подключаемся…";
                try
                {
                    if (link)
                    {
                        if (!progress.PrepareRankingIdentity()) throw new IOException();
                        await rankingClient.Publish(progress.Data, progress.Data.RankingName, RankingLevel(), false);
                    }
                    var reply = await rankingClient.Account(mode,
                        new { email = address, password = password.Password, name = alias.Text, playerId = link ? progress.Data.RankingId : null },
                        link ? progress.Data.RankingToken : null);
                    if (body != view || !IsLoaded) return;
                    if (reply.error != null)
                    {
                        if (create && (reply.error == "unavailable" || reply.error == "invalid_email" || reply.error == "invalid_password")) step(false);
                        status.Text = AccountMessage(reply.error);
                        return;
                    }
                    SwitchProfile(progress.EnterAccount(reply, address, link));
                }
                catch (NicknameTakenException) { status.Text = AccountMessage("name_taken"); }
                catch (IOException) { status.Text = "Не удалось сохранить профиль на устройстве."; }
                catch (Exception)
                {
                    status.Text = AccountMessage(null);
                    if (!link) offline.Visibility = Visibility.Visible;
                }
                finally { submit.IsEnabled = alternate.IsEnabled = offline.IsEnabled = credentials.IsEnabled = nick.IsEnabled = true; }
            };
            var desc = link ? "Сохраним ник «" + progress.Data.RankingName + "», очки и уроки на этом устройстве."
                : create ? "Сначала укажи почту и пароль, затем выбери ник. Письма не отправляются. Сохрани пароль, восстановление пока недоступно."
                : "Ник и очки загрузятся из аккаунта. Пройденные уроки хранятся на этом устройстве.";
            view.Children.Add(Card(Stack(Text(title, 28, null, true), Caption(desc, 8), credentials, nick, status,
                WrapActions(submit, alternate, offline)), 26));
            Focus(email);
        }
    }
}
