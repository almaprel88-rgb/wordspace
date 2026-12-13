using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Wordspace
{
    internal sealed class GrammarEntry
    {
        public readonly string Level, Title, Rule, Example, Translation;

        private GrammarEntry(string level, string title, string rule, string example, string translation)
        {
            Level = level;
            Title = title;
            Rule = rule;
            Example = example;
            Translation = translation;
        }

        public static readonly GrammarEntry[] All = {
            new GrammarEntry("A1", "Глагол to be", "С I пишем am, с he, she, it — is, с you, we, they — are. В вопросе ставим глагол перед подлежащим.",
                "I am ready. Are you ready?", "Я готов. Ты готов?"),
            new GrammarEntry("A1", "Артикли a, an и the", "A и an обычно вводят один предмет, который ещё не определён. The указывает на предмет, о котором собеседники уже знают. An ставится перед гласным звуком.",
                "I saw a dog. The dog was near an old tree.", "Я увидел собаку. Она была рядом со старым деревом."),
            new GrammarEntry("A1", "Present Simple", "Говори о привычках и фактах с начальной формой глагола. После he, she и it обычно добавляй -s.",
                "I walk to work. She walks to school.", "Я хожу на работу пешком. Она ходит в школу пешком."),
            new GrammarEntry("A2", "Past Simple", "Используй для законченных событий в прошлом. К правильному глаголу добавляется -ed. После did используется обычная форма.",
                "Did you call? I called yesterday.", "Ты звонил? Я звонил вчера."),
            new GrammarEntry("A2", "Some, any, much и many", "Some обычно встречается в утверждениях и предложениях чего-либо, any — в вопросах и отрицаниях. Many употребляется с исчисляемыми, much — с неисчисляемыми существительными.",
                "Do you have any juice? How many apples do you have?", "У тебя есть сок? Сколько у тебя яблок?"),
            new GrammarEntry("A2", "Планы с be going to", "Для намерения используй am, is или are + going to + глагол. Заранее согласованные планы также часто выражают Present Continuous.",
                "I'm going to buy a ticket. I'm meeting Nina at six.", "Я собираюсь купить билет. Я встречаюсь с Ниной в шесть."),
            new GrammarEntry("B1", "Present Perfect и Past Simple", "Present Perfect связывает прошлое с настоящим или описывает опыт без точной даты. Past Simple подходит для события с закончившимся временем.",
                "I have visited Rome twice. I went there last May.", "Я бывал в Риме дважды. Я ездил туда в мае прошлого года."),
            new GrammarEntry("B1", "First Conditional", "Для реального будущего условия используй Present Simple после if и will + глагол в результате.",
                "If it rains, we will take the bus.", "Если пойдёт дождь, мы поедем на автобусе."),
            new GrammarEntry("B1", "Should, must и have to", "Should выражает совет. Must и have to выражают необходимость. Mustn't означает запрет, don't have to — отсутствие необходимости.",
                "You should rest. You don't have to work today.", "Тебе стоит отдохнуть. Сегодня тебе не обязательно работать."),
            new GrammarEntry("B2", "Second и Third Conditional", "Для воображаемого настоящего используй if + Past Simple и would + глагол. Для несбывшегося прошлого — if + Past Perfect и would have + причастие.",
                "If I had time, I'd go. If I had known, I would have gone.", "Будь у меня время, я бы пошёл. Если бы я знал, я бы тогда пошёл."),
            new GrammarEntry("B2", "Пассивный залог", "Используй be в нужном времени и причастие, когда важнее действие или объект, чем тот, кто его совершил.",
                "The report was published on Tuesday.", "Отчёт был опубликован во вторник."),
            new GrammarEntry("B2", "Косвенная речь", "После глагола сообщения в прошлом время часто сдвигается на шаг назад. Если факт всё ещё актуален, исходное время бывает уместным.",
                "“I am ready,” she said. → She said she was ready.", "«Я готова», — сказала она. → Она сказала, что готова."),
            new GrammarEntry("C1", "Осторожность в выводах", "May, appears to и suggests помогают обозначить степень уверенности. Привязывай вывод к конкретным данным.",
                "The findings suggest that the change may have helped.", "Результаты позволяют предположить, что изменение могло помочь."),
            new GrammarEntry("C1", "Инверсия после отрицательных наречий", "В формальном стиле после never, rarely и not only в начале предложения вспомогательный глагол ставится перед подлежащим.",
                "Rarely do we see such clear results.", "Редко мы видим настолько ясные результаты."),
            new GrammarEntry("C1", "Эмфаза с What … is", "Вынеси ключевую часть мысли в конец конструкции What … is, чтобы сделать акцент без изменения смысла.",
                "What we need is a more reliable method.", "Нам нужен именно более надёжный метод."),
            new GrammarEntry("C2", "Оттенки регистров", "Выбирай формулировку по аудитории и цели. Формальность придаёт дистанцию, разговорность — непосредственность. В переговорах полезно обозначить степень возражения.",
                "I disagree. → I take issue with that interpretation.", "Я не согласен. → Эта интерпретация вызывает у меня возражения."),
            new GrammarEntry("C2", "Эллипсис в сложных предложениях", "Повторяющуюся часть можно опустить, когда она однозначно восстанавливается. Если пропуск создаёт двусмысленность, восстанови её.",
                "The first proposal was accepted; the second, rejected.", "Первое предложение приняли, второе отклонили."),
            new GrammarEntry("C2", "Mandative subjunctive", "После формальных требований и рекомендаций в конструкции that можно использовать исходную форму глагола независимо от лица.",
                "The panel recommended that the decision be reviewed.", "Комиссия рекомендовала пересмотреть решение."),
        };
    }

    internal sealed partial class MainWindow
    {
        private string guideSearch = "";
        private string guideLevelFilter = "";

        private static bool Matches(string query, params string[] fields)
        {
            var normalized = Quiz.Normalize(query);
            return normalized.Length == 0 || fields.Any(field => Quiz.Normalize(field).Contains(normalized));
        }

        private static string PointsText(int points)
        {
            int lastTwo = points % 100;
            int last = points % 10;
            string word = lastTwo >= 11 && lastTwo <= 14 ? "очков" :
                last == 1 ? "очко" : last >= 2 && last <= 4 ? "очка" : "очков";
            return points + " " + word;
        }

        private static string PluralDays(int days)
        {
            int lastTwo = days % 100;
            int last = days % 10;
            string word = lastTwo >= 11 && lastTwo <= 14 ? "дней" :
                last == 1 ? "день" : last >= 2 && last <= 4 ? "дня" : "дней";
            return days + " " + word;
        }

        private Border DailyGoalCard()
        {
            int today = progress.TodayCount;
            int goal = LearningProgress.DailyGoal;
            int streak = progress.CurrentStreak();
            bool done = today >= goal;
            var header = Columns(GridLength.Auto, new GridLength(10), Star());
            Put(header, Badge(done ? "check" : "flame", done ? "mint" : "peach", 37), 0, 0);
            string title = done ? "Цель дня выполнена!" : "Цель на сегодня";
            string sub = streak > 0 ? "Серия: " + PluralDays(streak) : "Начни серию сегодня";
            Put(header, Stack(Text(title, 17, done ? Theme("Mint") : Theme("Ink"), true), Caption(sub, 1)), 0, 2);

            var meter = Meter(today, goal, done ? Theme("Mint") : Accent("peach"), "Дневная цель", 7);
            meter.Margin = new Thickness(0, 10, 0, 0);
            var statsRow = Columns(Star(), GridLength.Auto);
            statsRow.Margin = new Thickness(0, 6, 0, 0);
            Put(statsRow, Caption(today + " из " + goal + " действий", 0), 0, 0);
            Put(statsRow, Text(Math.Min(100, (int)Math.Round(100.0 * today / goal)) + "%", 13, done ? Theme("Mint") : Accent("peach"), true), 0, 1);

            var sprint = Button("Спринт дня · 5 слов", () => OpenQuiz(Mode.Sprint), "Primary", "flame");
            sprint.Margin = new Thickness(0, 12, 0, 0);
            sprint.MinHeight = 36;
            sprint.Padding = new Thickness(12, 6, 12, 6);

            var card = Card(Stack(header, meter, statsRow, sprint), 15);
            card.Background = Theme("SurfaceElevated");
            return card;
        }

        private Border WeekActivityCard()
        {
            var today = progress.Today;
            var days = new UniformGrid { Columns = 7, Margin = new Thickness(-3, 10, -3, 0) };
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                int count = progress.ActivityOn(date);
                bool active = count > 0;
                bool isToday = i == 0;
                var dayName = date.ToString("ddd", new System.Globalization.CultureInfo("ru-RU"));
                var marker = new Border
                {
                    Height = 40,
                    CornerRadius = new CornerRadius(11),
                    Background = active ? Color("#234237") : Color("#222336"),
                    BorderBrush = isToday ? Theme("Violet") : active ? Color("#59A882") : Color("#3A3B55"),
                    BorderThickness = new Thickness(isToday ? 1.5 : 1),
                    Margin = new Thickness(3, 6, 3, 0),
                    Child = active
                        ? (UIElement)Glyph("check", Theme("Mint"), 17)
                        : Text(date.Day.ToString(), 14, Theme("Muted"), true)
                };
                if (!active)
                {
                    var num = (TextBlock)marker.Child;
                    num.HorizontalAlignment = HorizontalAlignment.Center;
                    num.VerticalAlignment = VerticalAlignment.Center;
                }
                marker.ToolTip = date.ToString("d MMMM", new System.Globalization.CultureInfo("ru-RU")) + ": " +
                    (active ? count + " действий" : "нет занятий");
                var nameLabel = Text(dayName, 12, isToday ? Theme("Violet") : Theme("Muted"), isToday);
                nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
                days.Children.Add(Stack(nameLabel, marker));
            }
            var head = Columns(Star(), GridLength.Auto);
            Put(head, Text("Последние 7 дней", 19, null, true), 0, 0);
            Put(head, Text("Серия: " + PluralDays(progress.CurrentStreak()), 14, Accent("peach"), true), 0, 1);
            var card = Card(Stack(head, days), 16);
            card.Margin = new Thickness(0, 0, 0, 12);
            return card;
        }

        private Border LevelBreakdownCard()
        {
            var grid = new UniformGrid { Columns = compact ? 2 : 3, Margin = new Thickness(-4, 10, -4, 0) };
            foreach (var level in CourseLevel.All)
            {
                var lvl = level;
                var lvlWords = catalog.Words.Where(w => w.Topic.Level == lvl.Id).ToArray();
                int seen = lvlWords.Count(progress.HasSeen);
                int mastered = lvlWords.Count(progress.IsMastered);
                var head = Columns(Star(), GridLength.Auto);
                Put(head, Text(lvl.Id + " · " + lvl.Title, 14, Accent(lvl.Theme), true), 0, 0);
                Put(head, Text(seen + "/" + lvlWords.Length, 12, Theme("Muted")), 0, 1);
                var meter = Meter(seen, Math.Max(1, lvlWords.Length), Accent(lvl.Theme), lvl.Id, 6);
                meter.Margin = new Thickness(0, 7, 0, 0);
                var tile = Button("", () =>
                {
                    progress.SetSelectedLevel(lvl.Id);
                    practiceTopicFilter = 0;
                    ShowOverview();
                }, "Tile");
                tile.Padding = new Thickness(12);
                tile.Margin = new Thickness(4);
                tile.Content = Stack(head, meter, Caption("Закреплено: " + mastered, 5));
                grid.Children.Add(tile);
            }
            var card = Card(Stack(Text("Прогресс по уровням A1–C2", 19, null, true),
                Caption("Нажми на любой уровень, чтобы перейти к его темам.", 3), grid), 16);
            card.Margin = new Thickness(0, 0, 0, 12);
            return card;
        }

        private Border PointsCard()
        {
            int points = progress.Data.Points;
            var next = Reward.All.FirstOrDefault(reward => points < reward.Points);
            var header = Columns(GridLength.Auto, new GridLength(10), Star());
            Put(header, Badge("trophy", "yellow", 37), 0, 0);
            Put(header, Stack(Text(PointsText(points), 21, Accent("yellow"), true), Caption("Очки и награды", 1)), 0, 2);
            var card = Stack(header);
            if (next != null)
            {
                card.Children.Add(Caption("До награды «" + next.Title + "» осталось " + PointsText(next.Points - points), 9));
                var meter = Meter(points, next.Points, Accent("yellow"), "Следующая награда");
                meter.Margin = new Thickness(0, 8, 0, 0);
                card.Children.Add(meter);
            }
            else card.Children.Add(Caption("Все награды открыты", 9));
            var open = Button("Смотреть награды", ShowProgress, "Nav");
            open.HorizontalAlignment = HorizontalAlignment.Left;
            open.Margin = new Thickness(-9, 3, 0, -6);
            card.Children.Add(open);
            return Card(card, 14);
        }

        private Border RewardShelf()
        {
            var tiles = new UniformGrid { Columns = compact ? 2 : 3, Margin = new Thickness(-4, 9, -4, 0) };
            foreach (var reward in Reward.All)
            {
                bool unlocked = progress.Data.Points >= reward.Points;
                var label = Text(reward.Title, 14, unlocked ? Accent(reward.Theme) : Theme("Muted"), true);
                label.Margin = new Thickness(0, 6, 0, 0);
                var color = unlocked ? reward.Theme : "violet";
                var badge = Badge(reward.Icon, color, 34);
                if (!unlocked) badge.Opacity = .47;
                var card = Card(Stack(badge, label, Caption(unlocked ? "Получено" : reward.Points + " очков", 3)), 10);
                card.Margin = new Thickness(4);
                tiles.Children.Add(card);
            }
            return Card(Stack(Text("Награды", 20, null, true), tiles), 15);
        }

        private void ReferenceTabs(bool grammar)
        {
            var dictionaryTab = Button("Словарь · " + catalog.Words.Length,
                RenderDictionary, grammar ? "Action" : "Primary", "book");
            var grammarTab = Button("Грамматика · " + GrammarEntry.All.Length,
                ShowGuide, grammar ? "Primary" : "Action", "pencil");
            dictionaryTab.Margin = new Thickness(0, 0, 8, 0);
            var tabs = Row(dictionaryTab, grammarTab);
            tabs.Margin = new Thickness(0, 0, 0, 16);
            body.Children.Add(tabs);
        }

        private void ShowGuide()
        {
            Page("guide", 1040);
            PageTitle("Словарь и грамматика", "Краткие правила с живыми примерами и озвучкой — удобно повторять в любой момент.");
            ReferenceTabs(true);

            var pills = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            Action<string, string, string> addPill = (id, label, theme) =>
            {
                bool active = guideLevelFilter == id;
                var pill = Button(label, () => { guideLevelFilter = id; ShowGuide(); }, active ? "Primary" : "Pill");
                pill.Margin = new Thickness(0, 0, 6, 6);
                if (!active && theme != null) pill.Foreground = Accent(theme);
                pills.Children.Add(pill);
            };
            addPill("", "Все уровни", null);
            foreach (var lvl in CourseLevel.All) addPill(lvl.Id, lvl.Id, lvl.Theme);
            body.Children.Add(pills);

            var query = new TextBox { Text = guideSearch, MaxLength = 100 };
            AutomationProperties.SetName(query, "Поиск по правилам грамматики");
            body.Children.Add(Field("Поиск по правилам", query));
            var results = Stack();
            body.Children.Add(results);
            Action refresh = () =>
            {
                results.Children.Clear();
                var entries = GrammarEntry.All.Where(entry =>
                    (guideLevelFilter.Length == 0 || entry.Level == guideLevelFilter) &&
                    Matches(guideSearch, entry.Title, entry.Rule, entry.Example, entry.Translation, entry.Level)).ToArray();
                foreach (var entry in entries)
                {
                    var captured = entry;
                    var level = CourseLevel.Find(entry.Level);
                    var chip = new Border
                    {
                        Background = Tint(level.Theme),
                        BorderBrush = Accent(level.Theme),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(8),
                        Padding = new Thickness(8, 2, 8, 2),
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Margin = new Thickness(0, 0, 0, 7),
                        Child = Text(level.Id + " · " + level.Title, 12, Accent(level.Theme), true)
                    };
                    var exampleBox = Columns(Star(), new GridLength(8), GridLength.Auto);
                    Put(exampleBox, Stack(Text(entry.Example, 16, Theme("Mint"), true), Caption(entry.Translation, 3)), 0, 0);
                    var listen = Button("Озвучить", () => voice.SpeakText(captured.Example), "Action", "volume");
                    listen.MinHeight = 34;
                    listen.Padding = new Thickness(10, 5, 10, 5);
                    listen.VerticalAlignment = VerticalAlignment.Center;
                    Put(exampleBox, listen, 0, 2);
                    var quote = new Border
                    {
                        BorderBrush = Accent(level.Theme),
                        BorderThickness = new Thickness(2.5, 0, 0, 0),
                        Padding = new Thickness(12, 4, 0, 4),
                        Margin = new Thickness(0, 11, 0, 0),
                        Child = exampleBox
                    };
                    var card = Card(Stack(chip, Text(entry.Title, 19, null, true), Caption(entry.Rule, 6), quote), 17);
                    card.Margin = new Thickness(0, 10, 0, 0);
                    results.Children.Add(card);
                }
                if (entries.Length == 0) results.Children.Add(Caption("Правило не найдено. Попробуй изменить запрос.", 12));
            };
            query.TextChanged += (sender, args) => { guideSearch = query.Text; refresh(); };
            refresh();
        }
    }
}
