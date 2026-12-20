using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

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
                "#0C0D18", "#68242640", "#E21A1B30", "#78423466", "#6872669A", "#B4B29CE0",
                "#D6C2FF", "#B6F7C6", "#C2BEDA", "#11241A", "#DEFFE9",
                "#742C2848", "#5C1E2038", "#6A17192C",
                "#923A325C", "#78262444", "#841D223A",
                "#AA3A2B5E", "#8E242042", "#981B2642",
                "#8A282244", "#76191B30", "#821B243C",
                "#8CE2D2FF", "#36626296", "#727098C8",
                "#6CBCAEFF", "#347E6FD4", "#2C8CD8FF",
                "#F6ECFF", "#CCB4FF", "#829CF8",
                "#E8FFF0", "#B8F8CE", "#8CEEBA",
                "#F4FFF8", "#CCFDDC", "#A6F5CA",
                "#7A6A4AC2", "#662C74AE", "#4A2A7E6B", "#52763E96",
                "#D6C2FF", "#B6F7C6", "#829CF8"),

            new AppTheme(
                "ocean", "Океан", "Глубокий синий и бирюза",
                "#070F1B", "#68142640", "#E20E1C32", "#781E446C", "#68426A98", "#B47AB8F0",
                "#84D4FF", "#72F5DE", "#AFC6DF", "#082329", "#CCFFF6",
                "#74142A48", "#5C10223C", "#6A0D1A2F",
                "#92193860", "#78132B4C", "#84102442",
                "#AA143866", "#8E10284C", "#980E384E",
                "#8A102646", "#760D1D36", "#820E2840",
                "#8C8ED6FF", "#36406E9E", "#7264C4D8",
                "#6C76CEFF", "#343B8CD4", "#2C64ECDA",
                "#E4F7FF", "#84D4FF", "#4BBCEB",
                "#DDFFF9", "#82F3E2", "#58DCED",
                "#EEFFFC", "#9EF9EC", "#78E8F4",
                "#762888E8", "#6428C0BC", "#4A2066C6", "#4E3CA2DE",
                "#84D4FF", "#72F5DE", "#4BBCEB"),

            new AppTheme(
                "emerald", "Изумруд", "Ночной лес и свежая мята",
                "#07130F", "#68132C24", "#E20D201A", "#781F5442", "#683E7A66", "#B476C8AC",
                "#84F5BC", "#AEF9E8", "#B0D2C4", "#082418", "#DAFFEC",
                "#7416342A", "#5C102820", "#6A0C1F1A",
                "#921C4436", "#7815342A", "#84112C26",
                "#AA164636", "#8E113228", "#98103C3E",
                "#8A103026", "#760D241E", "#820E2E2A",
                "#8C8AF5C2", "#363E7A64", "#7262C2AC",
                "#6C74ECB8", "#3434A278", "#2C64E6CE",
                "#E6FFF2", "#84F5BC", "#48CFA0",
                "#E9FFF4", "#92F7C5", "#5EE3B0",
                "#F4FFF9", "#AEFCD4", "#7CECC2",
                "#7428BE80", "#622CB4B6", "#4A369C66", "#4A288C84",
                "#84F5BC", "#AEF9E8", "#48CFA0"),

            new AppTheme(
                "sunset", "Закат", "Тёплый коралл и персик",
                "#160D11", "#68321C24", "#E224141B", "#78622E38", "#688C525C", "#B4D48892",
                "#FFB490", "#FFDD92", "#D8BAC0", "#2B130A", "#FFEAD2",
                "#743A222A", "#5C2C1A22", "#6A22141B",
                "#924C2B34", "#7838202A", "#842E1C25",
                "#AA562A30", "#8E3A1E28", "#98442A24",
                "#8A381C24", "#7628161E", "#82361F20",
                "#8CFFC098", "#36945460", "#72D48A6C",
                "#6CF8A480", "#34C45E4E", "#2CF8C076",
                "#FFF3DE", "#FFB992", "#F48484",
                "#FFF4DF", "#FFC796", "#FA9E80",
                "#FFF9EC", "#FFD7B0", "#FCB098",
                "#76E86646", "#64EE9A48", "#4EC04268", "#50DA744E",
                "#FFB490", "#FFDD92", "#F48484"),

            new AppTheme(
                "rose", "Рубин", "Бархатный розовый и малина",
                "#150B14", "#68301A2E", "#E2231322", "#78602852", "#68884C7C", "#B4CE82BA",
                "#FFAAD6", "#FFD7EC", "#D6B6CC", "#2C0D1F", "#FFE2F4",
                "#74381E36", "#5C2A162A", "#6A201120",
                "#924A2646", "#78361C36", "#842C182E",
                "#AA54224A", "#8E381836", "#98401E44",
                "#8A361832", "#76261326", "#82321834",
                "#8CFFB2DC", "#368C507C", "#72C67CC0",
                "#6CF698CA", "#34BC4C8E", "#2CD282E8",
                "#FFEAF5", "#FFA6D4", "#E67AC0",
                "#FFECF6", "#FFB2DA", "#F88CC4",
                "#FFF4FA", "#FFC8E4", "#FCA6D4",
                "#76E648A0", "#64C458CE", "#4EDC5E88", "#4EA442B0",
                "#FFAAD6", "#FFD7EC", "#E67AC0"),

            new AppTheme(
                "amber", "Золото", "Тёплый янтарь и шампань",
                "#13100A", "#682F2719", "#E2211B11", "#78584522", "#68826B3F", "#B4C6A668",
                "#FAD984", "#FFC082", "#D2C8B0", "#261B06", "#FFF2CA",
                "#74362E1E", "#5C292317", "#6A201A12",
                "#92483A25", "#78362B1C", "#842C2418",
                "#AA4E3C1E", "#8E342A19", "#98402C1A",
                "#8A322818", "#76241E12", "#822F2416",
                "#8CFADC86", "#36887448", "#72D49E56",
                "#6CF4CE70", "#34C08C34", "#2CEEA45C",
                "#FFF7DC", "#FAD984", "#E8A652",
                "#FFF8E0", "#FADA86", "#F0B05A",
                "#FFFBEC", "#FCE4A4", "#F6C47A",
                "#74DE9E2E", "#62DE7838", "#4AB08834", "#4EC46C34",
                "#FAD984", "#FFC082", "#E8A652"),

            new AppTheme(
                "slate", "Графит", "Строгий стальной минимализм",
                "#0E1016", "#68222734", "#E2171B25", "#783E485E", "#685E6B86", "#B49AA8C8",
                "#DAE4FA", "#AEECD5", "#B8C0D2", "#131824", "#F2F7FF",
                "#74282E3E", "#5C202532", "#6A191D28",
                "#92343C50", "#78282E3E", "#84222836",
                "#AA363E52", "#8E262C3C", "#98222F3E",
                "#8A252A38", "#761C202C", "#82212836",
                "#8CDCE6FF", "#3662708C", "#7284A0C0",
                "#6CC2D0EC", "#347486A8", "#2C92B4D6",
                "#FFFFFF", "#DAE4F4", "#A2B4D0",
                "#FFFFFF", "#E2ECFC", "#C0D2EE",
                "#FFFFFF", "#F0F5FF", "#D2E0F6",
                "#5E889CC8", "#546892B8", "#446C9490", "#4A7888AC",
                "#DAE4FA", "#AEECD5", "#A2B4D0"),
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
            res["GlassReflection"] = MakeGradient(p.Border0, "#24FFFFFF", p.Border2, 1, 0);
            res["GlassPill"] = MakeGradient(p.Pill0, p.Pill1, p.Pill2);
            res["LogoGlass"] = MakeGradient(p.Logo0, p.Logo1, p.Logo2);
            res["PrimaryGlass"] = MakeGradient(p.Prim0, p.Prim1, p.Prim2);
            res["PrimaryGlassHover"] = MakeGradient(p.PrimH0, p.PrimH1, p.PrimH2);

            UpdateShellBackdrop(p);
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
            UpdateServerStatus();
            if (redraw && currentPage == "settings") ShowSettings();
        }

        private void ShowSettings()
        {
            Page("settings", 1020);
            var activePalette = AppTheme.Find(progress.ActiveThemeId);
            var activeId = activePalette.Id;

            // Sleek Settings Hero Header
            var heroDots = Row();
            heroDots.VerticalAlignment = VerticalAlignment.Center;
            foreach (var hex in activePalette.Swatches)
            {
                heroDots.Children.Add(new Border
                {
                    Width = 11, Height = 11, CornerRadius = new CornerRadius(6),
                    Background = Color(hex), BorderBrush = Color("#77FFFFFF"), BorderThickness = new Thickness(1),
                    Margin = new Thickness(0, 0, 4, 0)
                });
            }
            var activeThemePill = new Border
            {
                Background = Theme("GlassPill"),
                BorderBrush = Color(activePalette.Accent),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(11, 6, 12, 6),
                VerticalAlignment = VerticalAlignment.Center,
                Child = Row(heroDots, Text("  " + activePalette.Name, 13, Color(activePalette.Accent), true))
            };
            var heroLeft = Columns(GridLength.Auto, new GridLength(14), Star());
            Put(heroLeft, Badge("settings", "violet", 46), 0, 0);
            Put(heroLeft, Stack(
                Text("Настройки", 28, null, true),
                Caption("Оформление, цель дня, озвучка и твой космический проводник Космо.", 2)), 0, 2);
            var heroRow = Columns(Star(), new GridLength(12), GridLength.Auto);
            Put(heroRow, heroLeft, 0, 0);
            Put(heroRow, activeThemePill, 0, 2);
            var heroCard = Card(heroRow, 20);
            heroCard.Background = Theme("HeroGlass");
            heroCard.Margin = new Thickness(0, 0, 0, 16);
            body.Children.Add(heroCard);

            // Visual Theme Studio
            var paletteGrid = new UniformGrid { Columns = compact ? 2 : 4, Margin = new Thickness(-6, 14, -6, 0) };
            foreach (var item in AppTheme.All)
            {
                var palette = item;
                bool active = palette.Id == activeId;

                // Mini window UI preview inside each theme card
                var miniTopBar = new Border
                {
                    Height = 14,
                    CornerRadius = new CornerRadius(6, 6, 0, 0),
                    Background = Color(palette.PopupBg),
                    Padding = new Thickness(6, 0, 6, 0)
                };
                var miniDots = Row();
                miniDots.VerticalAlignment = VerticalAlignment.Center;
                foreach (var hex in palette.Swatches)
                {
                    miniDots.Children.Add(new Border
                    {
                        Width = 6, Height = 6, CornerRadius = new CornerRadius(3),
                        Background = Color(hex), Margin = new Thickness(0, 0, 3, 0)
                    });
                }
                miniTopBar.Child = miniDots;

                var miniBody = new Grid { Margin = new Thickness(7, 7, 7, 7) };
                miniBody.ColumnDefinitions.Add(new ColumnDefinition { Width = Star(1.3) });
                miniBody.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
                miniBody.ColumnDefinitions.Add(new ColumnDefinition { Width = Star(0.8) });
                var miniLine1 = new Border { Height = 6, CornerRadius = new CornerRadius(3), Background = Color(palette.Accent), HorizontalAlignment = HorizontalAlignment.Left, Width = 54 };
                var miniLine2 = new Border { Height = 4, CornerRadius = new CornerRadius(2), Background = Color(palette.Muted), Opacity = 0.55, Margin = new Thickness(0, 5, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, Width = 40 };
                Put(miniBody, Stack(miniLine1, miniLine2), 0, 0);
                var miniBtn = new Border { Height = 16, CornerRadius = new CornerRadius(6), Background = Color(palette.Secondary), VerticalAlignment = VerticalAlignment.Center };
                Put(miniBody, miniBtn, 0, 2);

                var preview = new Border
                {
                    CornerRadius = new CornerRadius(11),
                    Background = MakeGradient(palette.Hero0, palette.Hero1, palette.Background),
                    BorderBrush = active ? Color(palette.Accent) : Theme("Border"),
                    BorderThickness = new Thickness(1),
                    Child = Stack(miniTopBar, miniBody)
                };

                var nameRow = Columns(Star(), GridLength.Auto);
                nameRow.Margin = new Thickness(0, 10, 0, 0);
                Put(nameRow, Text(palette.Name, 15, active ? Color(palette.Accent) : Theme("Ink"), true), 0, 0);
                if (active)
                {
                    var badge = new Border
                    {
                        Background = Color(palette.Secondary),
                        CornerRadius = new CornerRadius(7),
                        Padding = new Thickness(6, 1, 6, 1),
                        VerticalAlignment = VerticalAlignment.Center,
                        Child = Text("✓", 11, Color(palette.PrimaryInk), true)
                    };
                    Put(nameRow, badge, 0, 1);
                }

                var btn = Button("", () =>
                {
                    progress.SetTheme(palette.Id);
                    ApplyTheme(palette.Id, true);
                    ShowNotice("Цветовая тема изменена: " + palette.Name);
                }, "Tile");
                btn.Padding = new Thickness(11);
                btn.Margin = new Thickness(6);
                if (active)
                {
                    btn.Background = Theme("SurfaceElevated");
                    btn.BorderBrush = Color(palette.Accent);
                    btn.BorderThickness = new Thickness(1.8);
                }
                btn.Content = Stack(preview, nameRow, Caption(palette.Description, 2));
                AutomationProperties.SetName(btn, "Тема: " + palette.Name);
                paletteGrid.Children.Add(btn);
            }
            var themesHead = Columns(Star(), GridLength.Auto);
            Put(themesHead, Stack(
                Text("Оформление и цветовая тема", 19, null, true),
                Caption("Выбери настроение приложения — палитра мгновенно обновляет всё окно.", 2)), 0, 0);
            Put(themesHead, Text("7 палитр", 12, Theme("Muted"), true), 0, 1);
            var themesCard = Card(Stack(themesHead, paletteGrid), 20);
            themesCard.Margin = new Thickness(0, 0, 0, 16);
            body.Children.Add(themesCard);

            // 2-column lower section: Left = Study & Voice, Right = Cosmo Guide & Profile
            int curGoal = progress.Goal;
            var goalPills = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            foreach (int g in new[] { 5, 10, 12, 20, 30 })
            {
                int capturedGoal = g;
                bool isSel = capturedGoal == curGoal;
                var pill = Button(capturedGoal + " / день", () =>
                {
                    progress.SetDailyGoal(capturedGoal);
                    UpdateHeader();
                    ShowNotice("Дневная цель: " + capturedGoal + " действий");
                    ShowSettings();
                }, isSel ? "Primary" : "Pill");
                pill.Margin = new Thickness(0, 0, 6, 6);
                goalPills.Children.Add(pill);
            }

            var autoBtn = Button(progress.Data.AutoPronounce ? "Включено" : "Выключено", () =>
            {
                progress.SetAutoPronounce(!progress.Data.AutoPronounce);
                ShowNotice(progress.Data.AutoPronounce ? "Авто-озвучка карточек включена." : "Авто-озвучка карточек выключена.");
                ShowSettings();
            }, progress.Data.AutoPronounce ? "Primary" : "Action", "volume");
            autoBtn.MinHeight = 36;
            autoBtn.Padding = new Thickness(12, 6, 12, 6);
            autoBtn.VerticalAlignment = VerticalAlignment.Center;
            var autoRow = Columns(Star(), new GridLength(10), GridLength.Auto);
            autoRow.Margin = new Thickness(0, 14, 0, 0);
            Put(autoRow, Stack(Text("Авто-озвучка карточек", 15, null, true), Caption("Произносить слово сразу при открытии карточки.", 2)), 0, 0);
            Put(autoRow, autoBtn, 0, 2);

            int curRate = progress.ActiveSpeechRate;
            var ratePills = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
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
                pill.Margin = new Thickness(0, 0, 6, 6);
                ratePills.Children.Add(pill);
            }

            var divider1 = new Border { Height = 1, Background = Theme("Border"), Opacity = 0.45, Margin = new Thickness(0, 14, 0, 0) };
            var divider2 = new Border { Height = 1, Background = Theme("Border"), Opacity = 0.45, Margin = new Thickness(0, 14, 0, 12) };
            var studyCard = Card(Stack(
                Text("Обучение и озвучка", 19, null, true),
                Caption("Настрой комфортный ритм занятий и скорость речи.", 2),
                new Border { Height = 1, Background = Theme("Border"), Opacity = 0.45, Margin = new Thickness(0, 12, 0, 12) },
                Text("Дневная цель", 15, null, true),
                Caption("Сколько действий нужно выполнить за день.", 1),
                goalPills,
                divider1,
                autoRow,
                divider2,
                Text("Скорость озвучки примеров", 15, null, true),
                ratePills), 20);

            // Right card: Cosmo interactive guide + profile shortcuts
            var cosmoThumb = new Border
            {
                Width = 84,
                Height = 84,
                CornerRadius = new CornerRadius(42),
                BorderBrush = Theme("Mint"),
                BorderThickness = new Thickness(2.2),
                Background = new ImageBrush(astronautArt) { Stretch = Stretch.UniformToFill },
                HorizontalAlignment = HorizontalAlignment.Center
            };
            var guideTitle = Text("Гайд от космонавта Космо", 18, Theme("Ink"), true);
            guideTitle.TextAlignment = TextAlignment.Center;
            guideTitle.HorizontalAlignment = HorizontalAlignment.Center;
            guideTitle.Margin = new Thickness(0, 12, 0, 0);
            var guideDesc = Caption("Космо пролетит по всем вкладкам приложения, подсветит нужные кнопки и расскажет, где что находится.", 4);
            guideDesc.TextAlignment = TextAlignment.Center;
            guideDesc.HorizontalAlignment = HorizontalAlignment.Center;

            var guideBtn = Button("Посмотреть гайд Космо", () =>
            {
                if (StudyLevel == null)
                {
                    ShowNotice("Сначала пройди входной тест уровня, чтобы открыть все разделы для гайда.");
                    return;
                }
                ShowAstronautGuide(0);
            }, "Primary", "orbit");
            guideBtn.Margin = new Thickness(0, 14, 0, 0);
            guideBtn.HorizontalAlignment = HorizontalAlignment.Stretch;

            var profileDivider = new Border { Height = 1, Background = Theme("Border"), Opacity = 0.45, Margin = new Thickness(0, 16, 0, 12) };
            var nickLabel = string.IsNullOrEmpty(progress.Data.RankingName) ? "Выбрать ник" : "Сменить ник · " + progress.Data.RankingName;
            var renameShortcut = Button(nickLabel, () => ShowNicknameSetup(ShowSettings, !string.IsNullOrEmpty(progress.Data.RankingName)), "Action", "user");
            renameShortcut.HorizontalAlignment = HorizontalAlignment.Stretch;
            renameShortcut.Margin = new Thickness(0, 0, 0, 8);
            var testShortcut = Button("Пройти тест уровня заново", ShowPlacementIntro, "Action", "target");
            testShortcut.HorizontalAlignment = HorizontalAlignment.Stretch;

            var account = Stack();
            account.Margin = new Thickness(0, 0, 0, 8);
            if (string.IsNullOrEmpty(progress.Data.AccountEmail))
                account.Children.Add(Button("Привязать почту к профилю", () => ShowAccount("link"), "Primary", "user"));
            else
            {
                var email = Caption(progress.Data.AccountEmail + (progress.Data.EmailVerified ? " · ✓ подтверждена" : " · не подтверждена"));
                email.Margin = new Thickness(0, 4, 0, 8);
                account.Children.Add(email);
                if (!progress.Data.EmailVerified)
                {
                    var verifyBtn = Button("Подтвердить почту", ShowEmailVerify, "Primary");
                    verifyBtn.Margin = new Thickness(0, 0, 0, 6);
                    account.Children.Add(verifyBtn);
                }
                account.Children.Add(Button("Выйти из аккаунта", SignOut, "Action"));
            }
            var privacyShortcut = Button("Политика конфиденциальности", ShowPrivacy, "Nav");
            privacyShortcut.Margin = new Thickness(0, 4, 0, 0);
            var cosmoCard = Card(Stack(cosmoThumb, guideTitle, guideDesc, guideBtn, profileDivider, account, renameShortcut, testShortcut, privacyShortcut), 20);
            cosmoCard.Background = Theme("SurfaceElevated");
            cosmoCard.BorderBrush = Theme("Violet");

            if (compact)
            {
                cosmoCard.Margin = new Thickness(0, 14, 0, 0);
                body.Children.Add(studyCard);
                body.Children.Add(cosmoCard);
            }
            else
            {
                var lower = Columns(Star(1.35), new GridLength(16), Star(1));
                Put(lower, studyCard, 0, 0);
                Put(lower, cosmoCard, 0, 2);
                body.Children.Add(lower);
            }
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
                bool unlocked = progress.IsLevelUnlocked(lvl.Id);
                var prev = lvl.Rank > 0 ? CourseLevel.All[lvl.Rank - 1] : null;
                var lvlWords = catalog.Words.Where(w => w.Topic.Level == lvl.Id).ToArray();
                int seen = lvlWords.Count(progress.HasSeen);
                int mastered = lvlWords.Count(progress.IsMastered);
                var head = Columns(Star(), GridLength.Auto);
                if (unlocked)
                {
                    Put(head, Text(lvl.Id + " · " + lvl.Title, 14, Accent(lvl.Theme), true), 0, 0);
                    Put(head, Text("Пройдено " + seen + "/" + lvlWords.Length, 12, Theme("Muted")), 0, 1);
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
                else
                {
                    var lockIcon = Glyph("lock", Color("#9A97B5"), 13);
                    lockIcon.Margin = new Thickness(0, 0, 5, 0);
                    Put(head, Row(lockIcon, Text(lvl.Id + " · " + lvl.Title, 14, Color("#9A97B5"), true)), 0, 0);
                    var lockPill = new Border
                    {
                        Background = Color("#6624253B"),
                        BorderBrush = Color("#46476A"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(7),
                        Padding = new Thickness(6, 2, 6, 2),
                        Child = Text("Закрыт", 10, Color("#A9A6C4"), true)
                    };
                    Put(head, lockPill, 0, 1);
                    var meter = Meter(0, Math.Max(1, lvlWords.Length), Color("#4A4B6C"), lvl.Id, 6);
                    meter.Margin = new Thickness(0, 7, 0, 0);
                    var tile = Button("", () => ShowLockedLevelModal(lvl), "Tile");
                    tile.Padding = new Thickness(12);
                    tile.Margin = new Thickness(4);
                    tile.Background = Color("#5818192B");
                    tile.BorderBrush = Color("#393B58");
                    tile.Opacity = 0.68;
                    tile.Content = Stack(head, meter, Caption("Откроется после сдачи " + (prev != null ? prev.Id : ""), 5));
                    grid.Children.Add(tile);
                }
            }
            var card = Card(Stack(Text("Прогресс по уровням A1–C2", 19, null, true),
                Caption("Открытые уровни доступны сразу; уровни выше твоего открываются после итоговой контрольной.", 3), grid), 16);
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

        private DispatcherTimer achievementTimer;
        private int achievementSeq;
        private int overlaySeq;

        private void StopAchievementTimer()
        {
            if (achievementTimer != null)
            {
                achievementTimer.Stop();
                achievementTimer = null;
            }
        }

        private void ShowAchievementCelebration(Reward reward)
        {
            if (reward == null || achievementHost == null) return;
            achievementSeq++;
            int seq = achievementSeq;
            StopAchievementTimer();
            var badge = Badge(reward.Icon, reward.Theme, 46);
            badge.RenderTransformOrigin = new Point(0.5, 0.5);
            var popScale = new ScaleTransform(0.4, 0.4);
            badge.RenderTransform = popScale;

            var sparkle = Glyph("sparkle", Accent("yellow"), 14);
            sparkle.Margin = new Thickness(0, 0, 6, 0);
            var eyebrow = Row(sparkle, Text("ДОСТИЖЕНИЕ ОТКРЫТО!", 11, Accent("yellow"), true));
            var title = Text("«" + reward.Title + "»", 18, Theme("Ink"), true);
            title.Margin = new Thickness(0, 2, 0, 0);
            var sub = Caption("Порог достигнут: " + PointsText(reward.Points) + " · Нажми, чтобы открыть награды", 1);

            var closeBtn = Button("×", () => HideAchievementCelebration(), "Nav");
            closeBtn.Padding = new Thickness(8, 2, 8, 2);
            closeBtn.MinHeight = 28;
            closeBtn.FontSize = 18;
            closeBtn.VerticalAlignment = VerticalAlignment.Top;

            var row = Columns(GridLength.Auto, new GridLength(13), Star(), new GridLength(8), GridLength.Auto);
            Put(row, badge, 0, 0);
            Put(row, Stack(eyebrow, title, sub), 0, 2);
            Put(row, closeBtn, 0, 4);

            var banner = Card(row, 14);
            banner.MinWidth = 360;
            banner.MaxWidth = 540;
            banner.Background = MakeGradient("#3D2B5E", "#221E3D", "#182936");
            banner.BorderBrush = Accent(reward.Theme);
            banner.BorderThickness = new Thickness(1.8);
            banner.Cursor = System.Windows.Input.Cursors.Hand;
            banner.MouseLeftButtonUp += (s, e) => { HideAchievementCelebration(); ShowProgress(); };

            achievementHost.Child = banner;
            achievementHost.Visibility = Visibility.Visible;

            if (SystemParameters.ClientAreaAnimation)
            {
                var slide = new TranslateTransform(0, -28);
                banner.RenderTransform = slide;
                banner.Opacity = 1;
                banner.Loaded += (s, e) =>
                {
                    banner.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(280)))
                    {
                        EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                        FillBehavior = FillBehavior.HoldEnd
                    });
                    slide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(-28, 0, new Duration(TimeSpan.FromMilliseconds(420)))
                    {
                        EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.45 },
                        FillBehavior = FillBehavior.HoldEnd
                    });
                    var scaleAnim = new DoubleAnimation(0.4, 1.0, new Duration(TimeSpan.FromMilliseconds(520)))
                    {
                        BeginTime = TimeSpan.FromMilliseconds(120),
                        EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1, Springiness = 4 },
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    popScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                    popScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
                };
            }

            achievementTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4.8) };
            achievementTimer.Tick += (s, e) => HideAchievementCelebration();
            achievementTimer.Start();
        }

        private void HideAchievementCelebration()
        {
            StopAchievementTimer();
            if (achievementHost == null || achievementHost.Visibility != Visibility.Visible) return;
            int seq = achievementSeq;
            var child = achievementHost.Child as FrameworkElement;
            if (child != null && SystemParameters.ClientAreaAnimation)
            {
                var fade = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromMilliseconds(220)));
                fade.Completed += (s, e) =>
                {
                    if (seq != achievementSeq) return;
                    achievementHost.Visibility = Visibility.Collapsed;
                    achievementHost.Child = null;
                };
                child.BeginAnimation(OpacityProperty, fade);
            }
            else
            {
                achievementHost.Visibility = Visibility.Collapsed;
                achievementHost.Child = null;
            }
        }

        private Border RewardShelf()
        {
            int pts = progress.Data.Points;
            var nextReward = Reward.All.FirstOrDefault(r => pts < r.Points);
            int unlockedCount = Reward.All.Count(r => pts >= r.Points);
            var tiles = new UniformGrid { Columns = compact ? 2 : 3, Margin = new Thickness(-4, 10, -4, 0) };
            for (int i = 0; i < Reward.All.Length; i++)
            {
                var reward = Reward.All[i];
                bool unlocked = pts >= reward.Points;
                bool isNext = reward == nextReward;
                var label = Text(reward.Title, 14, unlocked ? Accent(reward.Theme) : Theme("Muted"), true);
                label.Margin = new Thickness(0, 7, 0, 0);
                var color = unlocked ? reward.Theme : "violet";
                var badge = Badge(reward.Icon, color, 38);
                if (!unlocked) badge.Opacity = .42;
                else if (SystemParameters.ClientAreaAnimation)
                {
                    badge.RenderTransformOrigin = new Point(0.5, 0.5);
                    var pulse = new ScaleTransform(1, 1);
                    badge.RenderTransform = pulse;
                    int pulseDelay = (i % 4) * 350;
                    badge.Loaded += (s, e) =>
                    {
                        var anim = new DoubleAnimation(1.0, 1.09, new Duration(TimeSpan.FromMilliseconds(1600)))
                        {
                            BeginTime = TimeSpan.FromMilliseconds(pulseDelay),
                            AutoReverse = true,
                            RepeatBehavior = RepeatBehavior.Forever,
                            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                        };
                        pulse.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
                        pulse.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
                    };
                }

                var topRow = Columns(GridLength.Auto, Star(), GridLength.Auto);
                Put(topRow, badge, 0, 0);
                if (unlocked)
                {
                    var chip = new Border
                    {
                        Background = Tint("mint"),
                        BorderBrush = Color("#5CA886"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(9),
                        Padding = new Thickness(8, 2, 8, 2),
                        VerticalAlignment = VerticalAlignment.Top,
                        Child = Text("✓ Получено", 10, Theme("Mint"), true)
                    };
                    Put(topRow, chip, 0, 2);
                }
                else
                {
                    var lockIcon = Glyph("lock", Color("#7C7A99"), 13);
                    lockIcon.VerticalAlignment = VerticalAlignment.Top;
                    Put(topRow, lockIcon, 0, 2);
                }

                var tileContent = Stack(topRow, label,
                    Caption(unlocked ? "Открыто на " + PointsText(reward.Points) : "Цель: " + PointsText(reward.Points), 3));
                if (isNext)
                {
                    var bar = Meter(pts, reward.Points, Accent(reward.Theme), reward.Title, 5);
                    bar.Margin = new Thickness(0, 7, 0, 0);
                    tileContent.Children.Add(bar);
                }

                var card = Card(tileContent, 12);
                card.Margin = new Thickness(4);
                if (unlocked)
                {
                    card.Background = Theme("SurfaceElevated");
                    card.BorderBrush = Accent(reward.Theme);
                }
                else if (isNext)
                {
                    card.BorderBrush = Theme("Violet");
                }
                AnimateEntrance(card, i * 42, 12, 320);
                tiles.Children.Add(card);
            }
            var headRow = Columns(Star(), GridLength.Auto);
            Put(headRow, Text("Космические достижения", 20, null, true), 0, 0);
            Put(headRow, Text("Открыто: " + unlockedCount + " из " + Reward.All.Length, 13, Theme("Mint"), true), 0, 1);
            return Card(Stack(headRow, tiles), 16);
        }

        private int activeGuideStep = -1;

        private void CloseOverlaySmoothly(Action afterClose = null)
        {
            activeGuideStep = -1;
            overlaySeq++;
            int seq = overlaySeq;
            if (overlayHost == null || overlayHost.Visibility != Visibility.Visible)
            {
                if (afterClose != null) afterClose();
                return;
            }
            if (SystemParameters.ClientAreaAnimation)
            {
                var fade = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromMilliseconds(170)))
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                fade.Completed += (s, e) =>
                {
                    if (seq != overlaySeq) return;
                    overlayHost.Visibility = Visibility.Collapsed;
                    overlayHost.Children.Clear();
                    overlayHost.BeginAnimation(OpacityProperty, null);
                    overlayHost.Opacity = 1;
                    if (afterClose != null) afterClose();
                };
                overlayHost.BeginAnimation(OpacityProperty, fade);
            }
            else
            {
                overlayHost.Visibility = Visibility.Collapsed;
                overlayHost.Children.Clear();
                if (afterClose != null) afterClose();
            }
        }

        private void ShowLockedLevelModal(CourseLevel lockedLevel)
        {
            if (lockedLevel == null || overlayHost == null) return;
            overlaySeq++;
            activeGuideStep = -1;
            var currentMax = progress.MaxUnlockedLevel;
            var prev = lockedLevel.Rank > 0 ? CourseLevel.All[lockedLevel.Rank - 1] : currentMax;
            var curTopics = catalog.Topics.Where(t => t.Level == currentMax.Id).ToArray();
            int doneTopics = curTopics.Count(t => t.Words.All(progress.HasSeen));

            overlayHost.Children.Clear();
            overlayHost.BeginAnimation(OpacityProperty, null);
            overlayHost.Opacity = 1;

            var scrim = new Border
            {
                Background = Color("#88070814"),
                Margin = new Thickness(0, TitleBarHeight, 0, 0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            scrim.MouseLeftButtonUp += (s, e) => CloseOverlaySmoothly();
            overlayHost.Children.Add(scrim);

            var lockIcon = Glyph("lock", Accent(lockedLevel.Theme), 28);
            var lockEmblem = new Border
            {
                Width = 66,
                Height = 66,
                CornerRadius = new CornerRadius(33),
                Background = Tint(lockedLevel.Theme),
                BorderBrush = Accent(lockedLevel.Theme),
                BorderThickness = new Thickness(2),
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = lockIcon
            };

            var chip = new Border
            {
                Background = Tint(lockedLevel.Theme),
                BorderBrush = Accent(lockedLevel.Theme),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(11, 3, 11, 3),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 14, 0, 0),
                Child = Text("ДОСТУП ПОКА ЗАКРЫТ  ·  " + lockedLevel.Id, 11, Accent(lockedLevel.Theme), true)
            };

            var title = Text("Уровень " + lockedLevel.Id + " ждёт тебя впереди", 23, Theme("Ink"), true);
            title.TextAlignment = TextAlignment.Center;
            title.HorizontalAlignment = HorizontalAlignment.Center;
            title.Margin = new Thickness(0, 10, 0, 0);

            string message = prev.Id == currentMax.Id
                ? "Чтобы открыть «" + lockedLevel.Id + " · " + lockedLevel.Title + "», пройди все темы уровня " +
                  currentMax.Id + " и успешно сдай итоговую контрольную от " + Quiz.ExamPassPercent +
                  "%. Шаг за шагом ты выйдешь на новую орбиту!"
                : "Доступ к «" + lockedLevel.Id + " · " + lockedLevel.Title + "» открывается последовательно. " +
                  "Сначала заверши текущий уровень " + currentMax.Id + " с итоговой контрольной, затем пройди " +
                  prev.Id + " — и эта вершина станет твоей!";
            var desc = Text(message, 14.5, Theme("Muted"));
            desc.TextAlignment = TextAlignment.Center;
            desc.HorizontalAlignment = HorizontalAlignment.Center;
            desc.Margin = new Thickness(0, 8, 0, 0);
            desc.LineHeight = 21;

            // Live progress bar for current unlocked level
            var progHead = Columns(Star(), GridLength.Auto);
            Put(progHead, Text("Твой прогресс на уровне " + currentMax.Id, 12.5, Accent(currentMax.Theme), true), 0, 0);
            Put(progHead, Text(doneTopics + " из " + curTopics.Length + " тем", 12, Theme("Muted"), true), 0, 1);
            var progBar = Meter(doneTopics, Math.Max(1, curTopics.Length), Accent(currentMax.Theme), "Прогресс уровня", 6);
            progBar.Margin = new Thickness(0, 7, 0, 0);
            var progBox = new Border
            {
                Background = Color("#721B192E"),
                BorderBrush = Theme("Border"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 11, 14, 11),
                Margin = new Thickness(0, 16, 0, 0),
                Child = Stack(progHead, progBar)
            };

            var goCurBtn = Button("Продолжить уровень " + currentMax.Id, () =>
            {
                CloseOverlaySmoothly(() =>
                {
                    progress.SetSelectedLevel(currentMax.Id);
                    practiceTopicFilter = 0;
                    ShowOverview();
                });
            }, "Primary", "play");
            goCurBtn.Margin = new Thickness(0, 0, 8, 0);

            var okBtn = Button("Понятно", () => CloseOverlaySmoothly(), "Action");
            var actions = Row(goCurBtn, okBtn);
            actions.HorizontalAlignment = HorizontalAlignment.Center;
            actions.Margin = new Thickness(0, 18, 0, 0);

            var modal = Card(Stack(lockEmblem, chip, title, desc, progBox, actions), 26);
            modal.MaxWidth = 490;
            modal.HorizontalAlignment = HorizontalAlignment.Center;
            modal.VerticalAlignment = VerticalAlignment.Center;
            modal.Margin = new Thickness(24, TitleBarHeight + 16, 24, 24);
            modal.Background = Theme("HeroGlass");
            modal.BorderBrush = Accent(lockedLevel.Theme);
            modal.BorderThickness = new Thickness(1.6);

            if (SystemParameters.ClientAreaAnimation)
            {
                scrim.Opacity = 1;
                scrim.Loaded += (s, e) => scrim.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(200))) { FillBehavior = FillBehavior.HoldEnd });

                var mSlide = new TranslateTransform(0, 20);
                modal.RenderTransform = mSlide;
                modal.Opacity = 1;
                modal.Loaded += (s, e) =>
                {
                    modal.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(240)))
                    {
                        EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                        FillBehavior = FillBehavior.HoldEnd
                    });
                    mSlide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(20, 0, new Duration(TimeSpan.FromMilliseconds(360)))
                    {
                        EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.45 },
                        FillBehavior = FillBehavior.HoldEnd
                    });
                };

                lockEmblem.RenderTransformOrigin = new Point(0.5, 0.5);
                var eScale = new ScaleTransform(0.5, 0.5);
                lockEmblem.RenderTransform = eScale;
                lockEmblem.Loaded += (s, e) =>
                {
                    var pop = new DoubleAnimation(0.5, 1.0, new Duration(TimeSpan.FromMilliseconds(460)))
                    {
                        BeginTime = TimeSpan.FromMilliseconds(80),
                        EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1, Springiness = 4 },
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    eScale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
                    eScale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
                };
            }

            overlayHost.Children.Add(modal);
            overlayHost.Visibility = Visibility.Visible;
            Focus(goCurBtn);
        }

        private void CloseAstronautGuide(bool returnOverview)
        {
            overlaySeq++;
            activeGuideStep = -1;
            progress.SetGuideCompleted(true);
            if (overlayHost != null)
            {
                overlayHost.BeginAnimation(OpacityProperty, null);
                overlayHost.Opacity = 1;
                overlayHost.Visibility = Visibility.Collapsed;
                overlayHost.Children.Clear();
            }
            if (returnOverview && StudyLevel != null && currentPage != "overview") ShowOverview();
        }

        private void ShowAstronautGuide(int step, bool navigate = true)
        {
            if (overlayHost == null || StudyLevel == null) return;
            overlaySeq++;
            overlayHost.BeginAnimation(OpacityProperty, null);
            overlayHost.Opacity = 1;
            string nick = string.IsNullOrEmpty(progress.Data.RankingName) ? "исследователь" : progress.Data.RankingName;
            string curLvl = StudyLevel != null ? StudyLevel.Id : "A1";
            var steps = new[]
            {
                new {
                    Tag = "ДОБРО ПОЖАЛОВАТЬ",
                    Title = "Привет, " + nick + "! Я Космо",
                    Body = "Я твой проводник в Wordspace! Давай быстро пролетим по всем вкладкам — я буду выскакивать прямо рядом с тем, о чём рассказываю.",
                    TargetKey = "overview",
                    Navigate = (Action)(() => { if (StudyLevel != null) ShowOverview(); })
                },
                new {
                    Tag = "ТВОЙ МАРШРУТ",
                    Title = "Обзор, темы и замок на уровнях",
                    Body = "Здесь темы твоего уровня " + curLvl + " и «Слово дня». Более сложные уровни пока под замком — пройди все темы текущего уровня и сдай итоговую контрольную от 75%, чтобы открыть следующий!",
                    TargetKey = "overview",
                    Navigate = (Action)(() => { if (StudyLevel != null) ShowOverview(); })
                },
                new {
                    Tag = "СЛОВАРЬ И ГРАММАТИКА",
                    Title = "Словарь · " + catalog.Words.Length + " слов",
                    Body = "Здесь собраны все слова от A1 до C2. Слова твоего уровня " + curLvl + " всегда идут первыми, а остальные — ниже по порядку. Отмечай важные слова звёздочкой ★ и открывай «Грамматику».",
                    TargetKey = "dictionary",
                    Navigate = (Action)(() => { if (StudyLevel != null) OpenDictionary(); })
                },
                new {
                    Tag = "ИНТЕРАКТИВНАЯ ПРАКТИКА",
                    Title = "12 тренажёров и честные подсказки",
                    Body = "Здесь пары, сборка слов, конструктор фраз, блиц и спринт дня. Если застрянешь — нажми «Подсказка», но помни: подсказка снижает очки за этот вопрос!",
                    TargetKey = "practice",
                    Navigate = (Action)(() => { if (StudyLevel != null) ShowPractice(); })
                },
                new {
                    Tag = "ЖИВОЕ ОБЩЕНИЕ",
                    Title = "Диалоги с ИИ и перевод фраз",
                    Body = "Общайся с локальным ИИ-собеседником по ситуациям твоего уровня. Если непонятна фраза — жми «Перевод» или «Озвучить» прямо под ней!",
                    TargetKey = "dialogue",
                    Navigate = (Action)(() => { if (StudyLevel != null) ShowDialogues(); })
                },
                new {
                    Tag = "РЕЙТИНГ И НАГРАДЫ",
                    Title = "Общий рейтинг и достижения",
                    Body = "Здесь видны все игроки Wordspace, а твои очки синхронизируются сами. Первая смена ника бесплатна, дальше — за 100 очков. Собирай достижения и выходи на пьедестал!",
                    TargetKey = "ranking",
                    Navigate = (Action)(() => ShowRanking())
                },
                new {
                    Tag = "МОЙ ПРОФИЛЬ",
                    Title = "Твой прогресс в одном месте",
                    Body = "Нажми на значок профиля рядом с настройками. Здесь видны цель дня, активность за неделю, закреплённые слова и награды.",
                    TargetKey = "progress",
                    Navigate = (Action)(() => { if (StudyLevel != null) ShowProgress(); })
                },
                new {
                    Tag = "НАСТРОЙКИ И ТЕМЫ",
                    Title = "Настройки, 7 тем и повтор гайда",
                    Body = "Нажми на шестерёнку, чтобы сменить цветовую тему (7 палитр!), задать цель дня, скорость озвучки или в любой момент заново запустить этот гайд от Космо!",
                    TargetKey = "settings",
                    Navigate = (Action)(() => ShowSettings())
                }
            };

            if (step < 0) step = 0;
            if (step >= steps.Length)
            {
                CloseAstronautGuide(true);
                return;
            }

            activeGuideStep = step;
            var current = steps[step];
            if (navigate && current.Navigate != null) current.Navigate();

            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                if (activeGuideStep != step || overlayHost == null) return;
                overlayHost.Children.Clear();

                double winW = Math.Max(700, shellRoot.ActualWidth);
                double winH = Math.Max(480, shellRoot.ActualHeight);

                var canvas = new Canvas { Width = winW, Height = winH, ClipToBounds = true };

                // Subtle dimmed veil below title bar so tabs & window buttons stay bright and usable
                var scrim = new Border
                {
                    Width = winW,
                    Height = Math.Max(0, winH - TitleBarHeight),
                    Background = Color("#66080915")
                };
                Canvas.SetTop(scrim, TitleBarHeight);
                canvas.Children.Add(scrim);

                // Locate target UI control in header
                FrameworkElement targetEl = null;
                if (step > 0)
                {
                    if (current.TargetKey == "settings" && settingsButton != null && settingsButton.Visibility == Visibility.Visible)
                        targetEl = settingsButton;
                    else if (current.TargetKey == "progress" && profileButton.Visibility == Visibility.Visible)
                        targetEl = profileButton;
                    else
                    {
                        Button navBtn;
                        if (navigation.TryGetValue(current.TargetKey, out navBtn) && navBtn.Visibility == Visibility.Visible)
                            targetEl = navBtn;
                    }
                }

                double targetCenterX = winW / 2.0;
                double targetBottomY = 66;
                bool hasTarget = false;

                if (targetEl != null && targetEl.ActualWidth > 0 && targetEl.ActualHeight > 0)
                {
                    try
                    {
                        var origin = targetEl.TransformToAncestor(shellRoot).Transform(new Point(0, 0));
                        double tx = origin.X;
                        double ty = origin.Y;
                        double tw = targetEl.ActualWidth;
                        double th = targetEl.ActualHeight;
                        targetCenterX = tx + tw / 2.0;
                        targetBottomY = ty + th;
                        hasTarget = true;

                        // Glowing pulsing spotlight ring around the target tab
                        var ring = new Border
                        {
                            Width = tw + 12,
                            Height = th + 10,
                            CornerRadius = new CornerRadius(14),
                            BorderBrush = Theme("Mint"),
                            BorderThickness = new Thickness(2.2),
                            Background = Color("#24B6F7C6"),
                            IsHitTestVisible = false
                        };
                        Canvas.SetLeft(ring, tx - 6);
                        Canvas.SetTop(ring, ty - 5);
                        if (SystemParameters.ClientAreaAnimation)
                        {
                            ring.RenderTransformOrigin = new Point(0.5, 0.5);
                            var ringScale = new ScaleTransform(1, 1);
                            ring.RenderTransform = ringScale;
                            ring.Loaded += (s, e) =>
                            {
                                var pulse = new DoubleAnimation(1.0, 1.07, new Duration(TimeSpan.FromMilliseconds(950)))
                                {
                                    AutoReverse = true,
                                    RepeatBehavior = RepeatBehavior.Forever,
                                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                                };
                                ringScale.BeginAnimation(ScaleTransform.ScaleXProperty, pulse);
                                ringScale.BeginAnimation(ScaleTransform.ScaleYProperty, pulse);
                            };
                        }
                        canvas.Children.Add(ring);
                    }
                    catch (InvalidOperationException) { }
                }

                // Cosmo peeking portrait with bouncy pop-out + float
                double bubbleW = Math.Min(500, winW - 44);
                var portrait = new Border
                {
                    Width = 104,
                    Height = 104,
                    CornerRadius = new CornerRadius(52),
                    BorderBrush = Theme("Mint"),
                    BorderThickness = new Thickness(2.4),
                    Background = new ImageBrush(astronautArt) { Stretch = Stretch.UniformToFill },
                    VerticalAlignment = VerticalAlignment.Center
                };
                if (SystemParameters.ClientAreaAnimation)
                {
                    portrait.RenderTransformOrigin = new Point(0.5, 0.5);
                    var popGroup = new TransformGroup();
                    var pScale = new ScaleTransform(0.55, 0.55);
                    var pBob = new TranslateTransform(0, 14);
                    popGroup.Children.Add(pScale);
                    popGroup.Children.Add(pBob);
                    portrait.RenderTransform = popGroup;
                    portrait.Loaded += (s, e) =>
                    {
                        var spring = new DoubleAnimation(0.55, 1.0, new Duration(TimeSpan.FromMilliseconds(460)))
                        {
                            EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.65 }
                        };
                        pScale.BeginAnimation(ScaleTransform.ScaleXProperty, spring);
                        pScale.BeginAnimation(ScaleTransform.ScaleYProperty, spring);
                        var popUp = new DoubleAnimation(14, 0, new Duration(TimeSpan.FromMilliseconds(380)))
                        {
                            EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.5 }
                        };
                        popUp.Completed += (s2, e2) =>
                        {
                            pBob.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(-4, 4, new Duration(TimeSpan.FromMilliseconds(2000)))
                            {
                                AutoReverse = true,
                                RepeatBehavior = RepeatBehavior.Forever,
                                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                            });
                        };
                        pBob.BeginAnimation(TranslateTransform.YProperty, popUp);
                    };
                }

                var chip = new Border
                {
                    Background = Tint("violet"),
                    BorderBrush = Theme("Violet"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11),
                    Padding = new Thickness(10, 3, 10, 3),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Child = Text("КОСМО  ·  " + current.Tag + "  ·  " + (step + 1) + "/" + steps.Length, 10.5, Theme("Violet"), true)
                };
                var titleText = Text(current.Title, 19, Theme("Ink"), true);
                titleText.Margin = new Thickness(0, 8, 0, 0);
                var bodyText = Text(current.Body, 14, Theme("Muted"));
                bodyText.Margin = new Thickness(0, 6, 0, 0);
                bodyText.LineHeight = 20;

                var dots = Row();
                dots.Margin = new Thickness(0, 12, 0, 0);
                for (int d = 0; d < steps.Length; d++)
                {
                    bool active = d == step;
                    dots.Children.Add(new Border
                    {
                        Width = active ? 20 : 7,
                        Height = 7,
                        CornerRadius = new CornerRadius(3.5),
                        Background = active ? Theme("Mint") : Color("#454666"),
                        Margin = new Thickness(0, 0, 5, 0)
                    });
                }

                var actions = Row();
                actions.Margin = new Thickness(0, 13, 0, 0);
                actions.HorizontalAlignment = HorizontalAlignment.Right;
                if (step > 0)
                {
                    var prevBtn = Button("Назад", () => ShowAstronautGuide(step - 1), "Action");
                    prevBtn.MinHeight = 34;
                    prevBtn.Padding = new Thickness(11, 5, 11, 5);
                    prevBtn.Margin = new Thickness(0, 0, 6, 0);
                    actions.Children.Add(prevBtn);
                }
                var skipBtn = Button("Пропустить", () => CloseAstronautGuide(true), "Action");
                skipBtn.Background = Color("#D7C6FF");
                skipBtn.BorderBrush = Color("#EDE5FF");
                skipBtn.Foreground = Color("#281649");
                skipBtn.MinHeight = 34;
                skipBtn.Padding = new Thickness(11, 5, 11, 5);
                skipBtn.MouseEnter += (s, e) => skipBtn.Foreground = Theme("Ink");
                skipBtn.MouseLeave += (s, e) => skipBtn.Foreground = Color("#281649");
                skipBtn.Margin = new Thickness(0, 0, 6, 0);
                actions.Children.Add(skipBtn);

                bool last = step == steps.Length - 1;
                var nextBtn = Button(last ? "Поехали!" : "Далее", () => ShowAstronautGuide(step + 1), "Primary", last ? "orbit" : "play");
                nextBtn.MinHeight = 36;
                nextBtn.Padding = new Thickness(13, 5, 13, 5);
                actions.Children.Add(nextBtn);

                var cardGrid = Columns(new GridLength(112), new GridLength(14), Star());
                Put(cardGrid, portrait, 0, 0);
                Put(cardGrid, Stack(chip, titleText, bodyText, dots, actions), 0, 2);

                var callout = Card(cardGrid, 18);
                callout.Width = bubbleW;
                callout.Background = Theme("HeroGlass");
                callout.BorderBrush = Theme("Mint");
                callout.BorderThickness = new Thickness(1.6);

                double leftPos;
                double topPos;
                if (hasTarget)
                {
                    leftPos = Math.Max(20, Math.Min(winW - bubbleW - 20, targetCenterX - bubbleW / 2.0));
                    topPos = targetBottomY + 18;
                }
                else
                {
                    leftPos = (winW - bubbleW) / 2.0;
                    topPos = Math.Max(92, (winH - 270) / 2.0);
                }

                // Wrapper containing the callout + upward speech arrow pointing straight at target tab
                var wrapper = new Grid();
                wrapper.Children.Add(callout);
                if (hasTarget)
                {
                    double arrowX = Math.Max(26, Math.Min(bubbleW - 42, targetCenterX - leftPos - 9));
                    var pointer = new System.Windows.Shapes.Polygon
                    {
                        Points = new PointCollection { new Point(0, 11), new Point(10, 0), new Point(20, 11) },
                        Fill = Theme("Mint"),
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Top,
                        Margin = new Thickness(arrowX, -11, 0, 0),
                        IsHitTestVisible = false
                    };
                    wrapper.Children.Add(pointer);
                }

                Canvas.SetLeft(wrapper, leftPos);
                Canvas.SetTop(wrapper, topPos);

                if (SystemParameters.ClientAreaAnimation)
                {
                    var wSlide = new TranslateTransform(0, hasTarget ? -14 : 18);
                    wrapper.RenderTransform = wSlide;
                    wrapper.Opacity = 1;
                    wrapper.Loaded += (s, e) =>
                    {
                        wrapper.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(240)))
                        {
                            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                            FillBehavior = FillBehavior.HoldEnd
                        });
                        wSlide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(hasTarget ? -14 : 18, 0, new Duration(TimeSpan.FromMilliseconds(360)))
                        {
                            EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.45 },
                            FillBehavior = FillBehavior.HoldEnd
                        });
                    };
                }

                canvas.Children.Add(wrapper);
                overlayHost.Children.Add(canvas);
                overlayHost.Visibility = Visibility.Visible;
                Focus(nextBtn);
            }));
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
