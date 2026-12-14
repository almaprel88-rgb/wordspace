using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Wordspace
{
    internal sealed class AppTheme
    {
        public readonly string Id, Name, Description;
        public readonly string Background, Field, PopupBg, HighlightBg, ScrollThumb, ScrollThumbHover;
        public readonly string Accent, Secondary, Muted, PrimaryInk, PrimaryBorder;
        public readonly string Surf0, Surf1, Surf2;
        public readonly string Elev0, Elev1, Elev2;
        public readonly string Hero0, Hero1, Hero2;
        public readonly string Win0, Win1, Win2;
        public readonly string Border0, Border1, Border2;
        public readonly string Pill0, Pill1, Pill2;
        public readonly string Logo0, Logo1, Logo2;
        public readonly string Prim0, Prim1, Prim2;
        public readonly string PrimH0, PrimH1, PrimH2;
        public readonly string Glow1, Glow2, Glow3, Glow4;
        public readonly string[] Swatches;

        private AppTheme(
            string id, string name, string description,
            string bg, string field, string popupBg, string highlightBg, string scrollThumb, string scrollThumbHover,
            string accent, string secondary, string muted, string primaryInk, string primaryBorder,
            string surf0, string surf1, string surf2,
            string elev0, string elev1, string elev2,
            string hero0, string hero1, string hero2,
            string win0, string win1, string win2,
            string border0, string border1, string border2,
            string pill0, string pill1, string pill2,
            string logo0, string logo1, string logo2,
            string prim0, string prim1, string prim2,
            string primH0, string primH1, string primH2,
            string glow1, string glow2, string glow3, string glow4,
            params string[] swatches)
        {
            Id = id; Name = name; Description = description;
            Background = bg; Field = field; PopupBg = popupBg; HighlightBg = highlightBg;
            ScrollThumb = scrollThumb; ScrollThumbHover = scrollThumbHover;
            Accent = accent; Secondary = secondary; Muted = muted; PrimaryInk = primaryInk; PrimaryBorder = primaryBorder;
            Surf0 = surf0; Surf1 = surf1; Surf2 = surf2;
            Elev0 = elev0; Elev1 = elev1; Elev2 = elev2;
            Hero0 = hero0; Hero1 = hero1; Hero2 = hero2;
            Win0 = win0; Win1 = win1; Win2 = win2;
            Border0 = border0; Border1 = border1; Border2 = border2;
            Pill0 = pill0; Pill1 = pill1; Pill2 = pill2;
            Logo0 = logo0; Logo1 = logo1; Logo2 = logo2;
            Prim0 = prim0; Prim1 = prim1; Prim2 = prim2;
            PrimH0 = primH0; PrimH1 = primH1; PrimH2 = primH2;
            Glow1 = glow1; Glow2 = glow2; Glow3 = glow3; Glow4 = glow4;
            Swatches = swatches;
        }

        public static readonly AppTheme[] All = {
            new AppTheme(
                "violet", "Космос", "Классический фиолетовый и мята",
                "#0E0F1A", "#CE24253B", "#F01C1C30", "#3A2E57", "#5A4F78", "#9A83C4",
                "#D4BFFF", "#B6F7C6", "#BDBAD4", "#13261B", "#D6FFE5",
                "#CC2A2742", "#C21D1E32", "#CC161828",
                "#DA362E54", "#CE24223D", "#D61C2034",
                "#E8332652", "#E0211D3B", "#E818223A",
                "#EA2A2344", "#E61A1B2E", "#EC1C253B",
                "#74D9C7FF", "#40565682", "#666284AB",
                "#66B6A8FA", "#2E7466C2", "#2484D5FF",
                "#F3E7FF", "#C9B0FF", "#7F98F2",
                "#E2FFEC", "#B3F5C9", "#8CEAB6",
                "#EEFFF4", "#C6FBD6", "#A2F2C6",
                "#5E5B3FA6", "#4E265E8A", "#34246657", "#3B63347C",
                "#D4BFFF", "#B6F7C6", "#7F98F2"),

            new AppTheme(
                "ocean", "Океан", "Глубокий синий и бирюза",
                "#08101C", "#CE14243B", "#F0101D31", "#1E3C60", "#3B5E86", "#6EA8DE",
                "#7ED0FF", "#6EF3DB", "#A6BDD6", "#082329", "#C5FFF5",
                "#CC142640", "#C2101F35", "#CC0D182A",
                "#DA193356", "#CE132744", "#D610213A",
                "#E814325A", "#E0102544", "#E80E3245",
                "#EA102440", "#E60D1B31", "#EC0E263A",
                "#7482CEFF", "#403D6492", "#6658B6C8",
                "#666EC8FF", "#2E3582C8", "#245AE6D4",
                "#DFF5FF", "#7ED0FF", "#47B5E8",
                "#D7FFF7", "#7CF0DE", "#52D8E8",
                "#E8FFFB", "#98F7E8", "#70E4F0",
                "#5A2678D4", "#4E24A8A4", "#361D58B0", "#3A368EC8",
                "#7ED0FF", "#6EF3DB", "#47B5E8"),

            new AppTheme(
                "emerald", "Изумруд", "Ночной лес и свежая мята",
                "#081410", "#CE132922", "#F00E211B", "#1E4B3B", "#3A6E5C", "#6CB89E",
                "#7FF2B8", "#A8F7E4", "#A8C9BC", "#082418", "#D4FFE8",
                "#CC152E25", "#C210241D", "#CC0C1C17",
                "#DA1B3C30", "#CE142E25", "#D6112722",
                "#E8153E2F", "#E0112D24", "#E8103436",
                "#EA102C23", "#E60D211B", "#EC0E2926",
                "#747FF2B8", "#403C705C", "#6656B49E",
                "#666CE8B0", "#2E30966E", "#245AE0C8",
                "#E0FFEF", "#7FF2B8", "#44C99B",
                "#E3FFF0", "#8CF5C0", "#58DFAA",
                "#F0FFF7", "#A8FAD0", "#76E8BC",
                "#5826A670", "#4A289EA0", "#34328A5A", "#36267C74",
                "#7FF2B8", "#A8F7E4", "#44C99B"),

            new AppTheme(
                "sunset", "Закат", "Тёплый коралл и персик",
                "#170E12", "#CE2E1B22", "#F025161C", "#572A32", "#804B54", "#C47D85",
                "#FFAD87", "#FFD98A", "#D1B3B8", "#2B130A", "#FFE6CC",
                "#CC341F26", "#C229181F", "#CC201319",
                "#DA45272E", "#CE341E26", "#D62B1A22",
                "#E84E262A", "#E0351C24", "#E83E2620",
                "#EA341B22", "#E626151C", "#EC321D1D",
                "#74FFB68E", "#408A4E5A", "#66C87E62",
                "#66F59C78", "#2EB85648", "#24F5B86E",
                "#FFF0D8", "#FFB38A", "#F07D7D",
                "#FFF1D9", "#FFC18E", "#F79779",
                "#FFF7E8", "#FFD1A8", "#FBA990",
                "#5AD65A3E", "#4CE08E40", "#38AE3C5E", "#3AC86A46",
                "#FFAD87", "#FFD98A", "#F07D7D"),

            new AppTheme(
                "rose", "Рубин", "Бархатный розовый и малина",
                "#160C15", "#CE2D192B", "#F0241423", "#56254A", "#7C4570", "#C076AE",
                "#FFA3D1", "#FFD1E8", "#CFAEC4", "#2C0D1F", "#FFDBF0",
                "#CC321B30", "#C2271526", "#CC1E101E",
                "#DA42233E", "#CE311A30", "#D6281629",
                "#E84C1E42", "#E0321630", "#E83A1C3C",
                "#EA32172E", "#E6241223", "#EC2E1630",
                "#74FFA8D4", "#40824A72", "#66BA72B4",
                "#66F290C4", "#2EB04684", "#24C878E0",
                "#FFE5F2", "#FF9FD0", "#E072B8",
                "#FFE6F3", "#FFAAD4", "#F584BE",
                "#FFF0F8", "#FFC0DF", "#F99DCE",
                "#5AD44092", "#4AB450BE", "#36CE567C", "#38943CA0",
                "#FFA3D1", "#FFD1E8", "#E072B8"),

            new AppTheme(
                "amber", "Золото", "Тёплый янтарь и шампань",
                "#14110B", "#CE2B2418", "#F0221C12", "#4D3D1E", "#756139", "#B89A5E",
                "#F7D47C", "#FFBA7A", "#C9BFA6", "#261B06", "#FFEFC2",
                "#CC30291B", "#C2252015", "#CC1D1810",
                "#DA403421", "#CE302719", "#D6272015",
                "#E846361A", "#E02E2616", "#E83A2817",
                "#EA2E2516", "#E6221C11", "#EC2B2114",
                "#74F7D47C", "#407C6A42", "#66C8924C",
                "#66F0C866", "#2EB4822E", "#24E69C54",
                "#FFF5D6", "#F7D47C", "#E39E4B",
                "#FFF6D9", "#F7D57E", "#EBA952",
                "#FFF9E6", "#FAE09C", "#F2BC72",
                "#58CC9028", "#48CE6E32", "#349E7A2E", "#36B4622E",
                "#F7D47C", "#FFBA7A", "#E39E4B"),

            new AppTheme(
                "slate", "Графит", "Строгий стальной минимализм",
                "#0F1116", "#CE20242F", "#F0181B24", "#363E50", "#556078", "#8B99B8",
                "#D4DEF5", "#A8E6CF", "#ADB5C7", "#131824", "#EEF4FF",
                "#CC242936", "#C21D212C", "#CC171A23",
                "#DA2E3545", "#CE242936", "#D61E2430",
                "#E8303748", "#E0222734", "#E81F2A36",
                "#EA222632", "#E61A1E28", "#EC1E2430",
                "#74D2DEF6", "#4058647E", "#667892B0",
                "#66B8C6E2", "#2E6A7A9A", "#2488A8C8",
                "#FFFFFF", "#D2DCED", "#98A9C4",
                "#FFFFFF", "#DCE6F7", "#B8CAE8",
                "#FFFFFF", "#EAF0FC", "#CAD9F2",
                "#467A8CB4", "#3E5C82A4", "#30608480", "#346C7A9A",
                "#D4DEF5", "#A8E6CF", "#98A9C4"),
        };

        public static AppTheme Find(string id)
        {
            return All.FirstOrDefault(t => t.Id == id) ?? All[0];
        }
    }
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
            int goal = progress.Goal;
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

        private static LinearGradientBrush MakeGradient(string c0, string c1, string c2, double endX = 1, double endY = 1)
        {
            var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(endX, endY) };
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(c0), 0));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(c1), .52));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(c2), 1));
            g.Freeze();
            return g;
        }

        private void ApplyTheme(string themeId, bool redraw = true)
        {
            var p = AppTheme.Find(themeId);
            var res = Application.Current.Resources;
            res["Background"] = Color(p.Background);
            res["Field"] = Color(p.Field);
            res["PopupBg"] = Color(p.PopupBg);
            res["HighlightBg"] = Color(p.HighlightBg);
            res["ScrollThumb"] = Color(p.ScrollThumb);
            res["ScrollThumbHover"] = Color(p.ScrollThumbHover);
            res["Violet"] = Color(p.Accent);
            res["Mint"] = Color(p.Secondary);
            res["Muted"] = Color(p.Muted);
            res["PrimaryInk"] = Color(p.PrimaryInk);
            res["PrimaryBorder"] = Color(p.PrimaryBorder);
            res["Surface"] = MakeGradient(p.Surf0, p.Surf1, p.Surf2);
            res["SurfaceElevated"] = MakeGradient(p.Elev0, p.Elev1, p.Elev2);
            res["HeroGlass"] = MakeGradient(p.Hero0, p.Hero1, p.Hero2);
            res["WindowGlass"] = MakeGradient(p.Win0, p.Win1, p.Win2, .85, 1);
            res["AssessmentGlass"] = MakeGradient(p.Hero0, p.Elev1, p.Hero2);
            res["Border"] = MakeGradient(p.Border0, p.Border1, p.Border2);
            res["GlassReflection"] = MakeGradient(p.Border0, "#14FFFFFF", p.Border2, 1, 0);
            res["GlassPill"] = MakeGradient(p.Pill0, p.Pill1, p.Pill2);
            res["LogoGlass"] = MakeGradient(p.Logo0, p.Logo1, p.Logo2);
            res["PrimaryGlass"] = MakeGradient(p.Prim0, p.Prim1, p.Prim2);
            res["PrimaryGlassHover"] = MakeGradient(p.PrimH0, p.PrimH1, p.PrimH2);

            Background = Theme("Background");
            if (shellRoot != null) shellRoot.Background = Theme("Background");
            if (backdropHost != null) backdropHost.Child = GlassBackdrop(p);
            if (noticeBar != null)
            {
                noticeBar.Background = Theme("SurfaceElevated");
                noticeBar.BorderBrush = Theme("Border");
            }
            if (headerHost != null)
            {
                headerHost.Child = Header();
                UpdateHeader();
            }
            if (redraw && currentPage == "settings") ShowSettings();
        }

        private void ShowSettings()
        {
            Page("settings", 940);
            PageTitle("Настройки приложения", "Выбери цветовую тему, дневную цель и параметры озвучки — изменения применяются сразу.");

            var activeId = AppTheme.Find(progress.ActiveThemeId).Id;
            var paletteGrid = new UniformGrid { Columns = compact ? 2 : 4, Margin = new Thickness(-5, 12, -5, 0) };
            foreach (var item in AppTheme.All)
            {
                var palette = item;
                bool active = palette.Id == activeId;
                var preview = new Border
                {
                    Height = 52,
                    CornerRadius = new CornerRadius(11),
                    Background = MakeGradient(palette.Hero0, palette.Hero1, palette.Background),
                    BorderBrush = active ? Color(palette.Accent) : Theme("Border"),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8)
                };
                var previewRow = Columns(Star(), GridLength.Auto);
                var dots = Row();
                dots.VerticalAlignment = VerticalAlignment.Bottom;
                foreach (var hex in palette.Swatches)
                {
                    dots.Children.Add(new Border
                    {
                        Width = 13, Height = 13, CornerRadius = new CornerRadius(7),
                        Background = Color(hex), BorderBrush = Color("#70FFFFFF"), BorderThickness = new Thickness(1),
                        Margin = new Thickness(0, 0, 5, 0)
                    });
                }
                Put(previewRow, dots, 0, 0);
                if (active)
                {
                    var check = new Border
                    {
                        Width = 22, Height = 22, CornerRadius = new CornerRadius(11),
                        Background = Color(palette.Secondary), VerticalAlignment = VerticalAlignment.Bottom,
                        Child = Text("✓", 13, Color(palette.PrimaryInk), true)
                    };
                    ((TextBlock)check.Child).HorizontalAlignment = HorizontalAlignment.Center;
                    ((TextBlock)check.Child).VerticalAlignment = VerticalAlignment.Center;
                    Put(previewRow, check, 0, 1);
                }
                preview.Child = previewRow;

                var titleText = Text(palette.Name, 16, active ? Color(palette.Accent) : Theme("Ink"), true);
                titleText.Margin = new Thickness(0, 9, 0, 0);
                var btn = Button("", () =>
                {
                    progress.SetTheme(palette.Id);
                    ApplyTheme(palette.Id, true);
                    ShowNotice("Цветовая тема изменена: " + palette.Name);
                }, "Tile");
                btn.Padding = new Thickness(12);
                btn.Margin = new Thickness(5);
                if (active)
                {
                    btn.BorderBrush = Color(palette.Accent);
                    btn.BorderThickness = new Thickness(2);
                }
                btn.Content = Stack(preview, titleText, Caption(palette.Description, 2));
                AutomationProperties.SetName(btn, "Тема: " + palette.Name);
                paletteGrid.Children.Add(btn);
            }
            var themesCard = Card(Stack(
                Text("Цветовая тема приложения", 20, null, true),
                Caption("7 авторских палитр — обновляют фон, карточки, кнопки и подсветку всего окна.", 3),
                paletteGrid), 18);
            themesCard.Margin = new Thickness(0, 0, 0, 14);
            body.Children.Add(themesCard);

            // Daily goal row
            int curGoal = progress.Goal;
            var goalPills = new WrapPanel();
            foreach (int g in new[] { 5, 10, 12, 20, 30 })
            {
                int capturedGoal = g;
                bool isSel = capturedGoal == curGoal;
                var pill = Button(capturedGoal.ToString(), () =>
                {
                    progress.SetDailyGoal(capturedGoal);
                    UpdateHeader();
                    ShowNotice("Дневная цель: " + capturedGoal + " действий");
                    ShowSettings();
                }, isSel ? "Primary" : "Pill");
                pill.Margin = new Thickness(0, 0, 6, 0);
                goalPills.Children.Add(pill);
            }
            var goalRow = Columns(Star(), new GridLength(12), GridLength.Auto);
            Put(goalRow, Stack(Text("Дневная цель", 16, null, true), Caption("Количество действий для заполнения шкалы цели дня.", 2)), 0, 0);
            goalPills.VerticalAlignment = VerticalAlignment.Center;
            Put(goalRow, goalPills, 0, 2);

            // Auto-pronounce row
            var autoBtn = Button(progress.Data.AutoPronounce ? "Включено" : "Выключено", () =>
            {
                progress.SetAutoPronounce(!progress.Data.AutoPronounce);
                ShowNotice(progress.Data.AutoPronounce ? "Авто-озвучка карточек включена." : "Авто-озвучка карточек выключена.");
                ShowSettings();
            }, progress.Data.AutoPronounce ? "Primary" : "Action", "volume");
            autoBtn.MinHeight = 36;
            autoBtn.Padding = new Thickness(12, 6, 12, 6);
            autoBtn.VerticalAlignment = VerticalAlignment.Center;
            var autoRow = Columns(Star(), new GridLength(12), GridLength.Auto);
            autoRow.Margin = new Thickness(0, 16, 0, 0);
            Put(autoRow, Stack(Text("Авто-озвучка карточек", 16, null, true), Caption("Автоматически произносить английское слово при открытии новой карточки.", 2)), 0, 0);
            Put(autoRow, autoBtn, 0, 2);

            // Speech rate row
            int curRate = progress.ActiveSpeechRate;
            var ratePills = new WrapPanel();
            var rates = new[]
            {
                new Tuple<int, string>(-3, "Медленно"),
                new Tuple<int, string>(-1, "Обычно"),
                new Tuple<int, string>(1, "Быстро"),
            };
            foreach (var r in rates)
            {
                int val = r.Item1;
                string label = r.Item2;
                bool isSel = val == curRate;
                var pill = Button(label, () =>
                {
                    progress.SetSpeechRate(val);
                    voice.SetRate(val);
                    voice.SpeakText("Welcome to Wordspace");
                    ShowNotice("Скорость озвучки: " + label);
                    ShowSettings();
                }, isSel ? "Primary" : "Pill");
                pill.Margin = new Thickness(0, 0, 6, 0);
                ratePills.Children.Add(pill);
            }
            var rateRow = Columns(Star(), new GridLength(12), GridLength.Auto);
            rateRow.Margin = new Thickness(0, 16, 0, 0);
            Put(rateRow, Stack(Text("Скорость озвучки примеров", 16, null, true), Caption("Темп синтеза речи для предложений и примеров.", 2)), 0, 0);
            ratePills.VerticalAlignment = VerticalAlignment.Center;
            Put(rateRow, ratePills, 0, 2);

            var studyCard = Card(Stack(Text("Обучение и озвучка", 20, null, true),
                new Border { Height = 1, Background = Theme("Border"), Margin = new Thickness(0, 12, 0, 14) },
                goalRow, autoRow, rateRow), 18);
            body.Children.Add(studyCard);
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
                bool examDone = progress.IsLevelExamPassed(lvl.Id);
                string footer = "Закреплено: " + mastered + (examDone ? " · ✓ Экзамен сдан" : "");
                tile.Content = Stack(head, meter, Caption(footer, 5));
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
