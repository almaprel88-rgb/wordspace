using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Threading;
using Shapes = System.Windows.Shapes;

namespace Wordspace
{
    internal sealed partial class MainWindow : Window
    {
        private readonly Catalog catalog;
        private readonly LearningProgress progress;
        private CourseLevel StudyLevel
        {
            get
            {
                var chosen = string.IsNullOrEmpty(progress.Data.SelectedLevel) ? null : CourseLevel.Find(progress.Data.SelectedLevel);
                if (chosen != null && !progress.IsLevelUnlocked(chosen.Id)) chosen = progress.MaxUnlockedLevel;
                return chosen ?? progress.Level;
            }
        }
        private readonly Pronunciation voice;
        private readonly Random random = new Random();
        private readonly ScrollViewer scroller;
        private readonly Grid shellRoot;
        private readonly Grid overlayHost;
        private readonly Border achievementHost;
        private readonly Border backdropHost;
        private readonly Border headerHost;
        private readonly Border noticeBar;
        private readonly TextBlock notice;
        private readonly Button streakButton;
        private readonly Button scoreButton;
        private readonly Button settingsButton;
        private readonly Button profileButton;
        private readonly Shapes.Ellipse serverDot;
        private readonly TextBlock serverStatusLabel;
        private readonly Button footerUpdatesButton;
        private bool? serverOnline;
        private readonly Dictionary<string, Button> navigation = new Dictionary<string, Button>();
        private readonly ImageSource heroArt;
        private readonly ImageSource astronautArt;
        private StackPanel body;
        private string currentPage;
        private bool compact;
        private Lesson lesson;
        private Quiz quiz;
        private Button[] answerOptions = new Button[0];
        private string searchText = "";
        private int topicFilter;
        private int statusFilter;
        private string topicSearch = "";
        private int practiceTopicFilter;
        private DispatcherTimer blitzTimer;
        private DispatcherTimer noticeTimer;
        private int noticeSeq;

        private static readonly Dictionary<string, string> Glyphs = new Dictionary<string, string>
        {
            { "orbit", "M 6,12 A 6,6 0 1 1 18,12 A 6,6 0 1 1 6,12 M 3,18 C -1,15 18,1 21,5 C 25,8 6,22 3,18 M 19,5 L 20,5" },
            { "grid", "M 4,4 L 10,4 10,10 4,10 Z M 14,4 L 20,4 20,10 14,10 Z M 4,14 L 10,14 10,20 4,20 Z M 14,14 L 20,14 20,20 14,20 Z" },
            { "book", "M 12,6 C 9,4 6,4 3,5 L 3,19 C 6,18 9,18 12,20 C 15,18 18,18 21,19 L 21,5 C 18,4 15,4 12,6 L 12,20" },
            { "bolt", "M 13,2 L 4,14 11,14 10,22 20,10 13,10 Z" },
            { "sparkle", "M 10,3 Q 11,9 17,10 Q 11,11 10,17 Q 9,11 3,10 Q 9,9 10,3 Z M 18,14 L 18,20 M 15,17 L 21,17" },
            { "play", "M 8,5 L 19,12 8,19 Z" },
            { "message", "M 20,11 C 20,16 15,19 9,17 L 4,20 5,15 C 1,9 6,5 12,5 C 17,5 20,8 20,11 Z M 8,11 L 16,11" },
            { "coffee", "M 4,8 L 17,8 17,14 Q 17,18 13,18 L 8,18 Q 4,18 4,14 Z M 17,9 L 19,9 Q 23,9 20,13 L 17,13 M 3,21 L 19,21 M 8,5 L 8,3 M 12,5 L 12,3" },
            { "plane", "M 3,13 L 10,13 17,5 Q 20,3 20,6 L 15,14 15,21 13,20 11,15 7,18 7,20 5,20 5,17 2,15 Z" },
            { "home", "M 3,11 L 12,3 21,11 M 5,9 L 5,21 19,21 19,9 M 10,21 L 10,14 14,14 14,21" },
            { "heart", "M 12,21 L 4,13 C -2,5 8,2 12,8 C 16,2 26,5 20,13 Z" },
            { "briefcase", "M 3,7 L 21,7 21,20 3,20 Z M 8,7 L 8,4 16,4 16,7 M 3,12 L 12,15 21,12" },
            { "target", "M 3,12 A 9,9 0 1 1 21,12 A 9,9 0 1 1 3,12 M 7,12 A 5,5 0 1 1 17,12 A 5,5 0 1 1 7,12 M 12,11 L 12,13" },
            { "volume", "M 4,9 L 8,9 13,5 13,19 8,15 4,15 Z M 16,9 Q 19,12 16,15 M 19,6 Q 24,12 19,18" },
            { "repeat", "M 4,9 A 8,8 0 1 1 4,15 M 4,4 L 4,9 9,9" },
            { "globe", "M 3,12 A 9,9 0 1 1 21,12 A 9,9 0 1 1 3,12 M 3,12 L 21,12 M 12,3 Q 4,12 12,21 Q 20,12 12,3" },
            { "pencil", "M 4,16 L 3,21 8,20 20,8 16,4 Z M 13,7 L 17,11" },
            { "headset", "M 4,14 L 4,12 A 8,8 0 0 1 20,12 L 20,14 M 4,13 L 8,13 8,20 4,20 Z M 16,13 L 20,13 20,20 16,20 Z" },
            { "check", "M 5,12 L 10,17 19,7" },
            { "trophy", "M 8,4 L 16,4 16,10 A 4,4 0 0 1 8,10 Z M 8,6 L 4,6 4,8 Q 4,12 8,12 M 16,6 L 20,6 20,8 Q 20,12 16,12 M 12,14 L 12,20 M 8,20 L 16,20" },
            { "back", "M 10,5 L 3,12 10,19 M 3,12 L 21,12" },
            { "flame", "M 12,21 C 16,21 19,18 19,14.5 C 19,11.5 17,9.5 16,8.5 C 16.2,10.5 15,11.7 13.7,11.5 C 14.7,7.7 12.6,4.4 11,3 C 11.2,6.6 8.5,8.7 7,10.8 C 5.6,12.5 5,13.9 5,15.2 C 5,18.7 8,21 12,21 Z" },
            { "star", "M 12,3 L 14.9,8.9 L 21.4,9.8 L 16.7,14.4 L 17.8,20.8 L 12,17.8 L 6.2,20.8 L 7.3,14.4 L 2.6,9.8 L 9.1,8.9 Z" },
            { "settings", "M 12,9 A 3,3 0 1 1 11.99,9 Z M 19.4,15 A 1.65,1.65 0 0 0 19.73,16.82 L 19.79,16.88 A 2,2 0 1 1 16.96,19.71 L 16.9,19.65 A 1.65,1.65 0 0 0 15.08,19.32 A 1.65,1.65 0 0 0 14.08,20.83 L 14.08,21 A 2,2 0 1 1 10.08,21 L 10.08,20.91 A 1.65,1.65 0 0 0 9,19.4 A 1.65,1.65 0 0 0 7.18,19.73 L 7.12,19.79 A 2,2 0 1 1 4.29,16.96 L 4.35,16.9 A 1.65,1.65 0 0 0 4.68,15.08 A 1.65,1.65 0 0 0 3.17,14.08 L 3,14.08 A 2,2 0 1 1 3,10.08 L 3.09,10.08 A 1.65,1.65 0 0 0 4.6,9 A 1.65,1.65 0 0 0 4.27,7.18 L 4.21,7.12 A 2,2 0 1 1 7.04,4.29 L 7.1,4.35 A 1.65,1.65 0 0 0 8.92,4.68 L 9,4.68 A 1.65,1.65 0 0 0 10,3.17 L 10,3 A 2,2 0 1 1 14,3 L 14,3.09 A 1.65,1.65 0 0 0 15,4.6 A 1.65,1.65 0 0 0 16.82,4.27 L 16.88,4.21 A 2,2 0 1 1 19.71,7.04 L 19.65,7.1 A 1.65,1.65 0 0 0 19.32,8.92 L 19.32,9 A 1.65,1.65 0 0 0 20.83,10 L 21,10 A 2,2 0 1 1 21,14 L 20.91,14 A 1.65,1.65 0 0 0 19.4,15 Z" },
            { "crown", "M 3,18 L 5,7 L 9.5,12 L 12,5 L 14.5,12 L 19,7 L 21,18 Z M 4,21 L 20,21" },
            { "user", "M 12,4.5 A 3.5,3.5 0 1 1 11.99,4.5 Z M 4.5,20 C 4.5,15.8 7.8,13.5 12,13.5 C 16.2,13.5 19.5,15.8 19.5,20" },
            { "lock", "M 7,11 L 7,8 A 5,5 0 0 1 17,8 L 17,11 M 5,11 L 19,11 L 19,20 L 5,20 Z M 12,14.5 L 12,17" },
        };

        public MainWindow(Catalog catalog, LearningProgress progress)
        {
            this.catalog = catalog;
            this.progress = progress;
            heroArt = ReadBitmap("Wordspace.hero");
            astronautArt = ReadBitmap("Wordspace.astronaut");
            Icon = ReadBitmap("Wordspace.icon");
            voice = new Pronunciation();
            voice.SetRate(progress.ActiveSpeechRate);
            voice.PlaybackFailed += () => Dispatcher.BeginInvoke(new Action(() => ShowNotice("Не удалось воспроизвести слово. Проверь устройство вывода звука.")));
            Closed += (sender, args) => { StopBlitzTimer(); StopRankingSyncTimer(); StopAchievementTimer(); if (noticeTimer != null) noticeTimer.Stop(); voice.Dispose(); dialogueEngine.Dispose(); rankingClient.Dispose(); };
            progress.ScoreOrLevelChanged += () => Dispatcher.BeginInvoke(new Action(ScheduleRankingSync));
            progress.ProgressChanged += () => Dispatcher.BeginInvoke(new Action(ScheduleRankingSync));
            progress.PointsEarned += (before, after) =>
            {
                var names = MilestoneIds.Where(id => PortraitCosts[id] > 0 && before < PortraitCosts[id] && after >= PortraitCosts[id])
                    .Select(id => PortraitNames[id]).ToArray();
                if (names.Length > 0) Dispatcher.BeginInvoke(new Action(() =>
                    ShowNotice("Награда в профиле · " + string.Join(", ", names))));
            };
            progress.RewardUnlocked += reward => Dispatcher.BeginInvoke(new Action(() => ShowAchievementCelebration(reward)));

            ApplyTheme(progress.ActiveThemeId, false);
            Title = "Wordspace — английский каждый день";
            Background = Theme("Background");
            Foreground = Theme("Ink");
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 15;
            MinWidth = 740;
            MinHeight = 510;
            Width = Math.Max(MinWidth, Math.Min(1180, SystemParameters.WorkArea.Width - 38));
            Height = Math.Max(MinHeight, Math.Min(820, SystemParameters.WorkArea.Height - 34));
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            compact = Width < 935;

            ConfigureWindowChrome();
            shellRoot = new Grid { Background = Theme("Background") };
            UpdateShellBackdrop(AppTheme.Find(progress.ActiveThemeId));
            shellRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            shellRoot.RowDefinitions.Add(new RowDefinition());
            shellRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            backdropHost = new Border { IsHitTestVisible = false, Child = GlassBackdrop(AppTheme.Find(progress.ActiveThemeId)) };
            Grid.SetRowSpan(backdropHost, 4);
            Put(shellRoot, backdropHost, 0, 0);
            streakButton = Button("", () => OpenCoursePage(ShowProgress), "Nav");
            scoreButton = Button("", () => OpenCoursePage(ShowProgress), "Nav");
            settingsButton = Button("", ShowSettings, "Nav");
            profileButton = Button("", () => OpenCoursePage(ShowProgress), "Nav");
            headerHost = new Border { Child = Header() };
            Put(shellRoot, headerHost, 0, 0);
            scroller = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Focusable = false,
                ClipToBounds = true,
            };
            Put(shellRoot, scroller, 1, 0);
            notice = Text("");
            noticeBar = new Border
            {
                Background = Color("#EC0E101C"), BorderBrush = Theme("Border"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14),
                Padding = new Thickness(18, 9, 18, 9), Margin = new Thickness(24, 4, 24, 6),
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = notice, Visibility = Visibility.Collapsed
            };
            AutomationProperties.SetLiveSetting(notice, AutomationLiveSetting.Polite);
            Put(shellRoot, noticeBar, 2, 0);
            shellRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            bool checkingUpdates = false;
            Button updates = null;
            updates = Button("↻ Обновить", async () =>
            {
                if (checkingUpdates) return;
                checkingUpdates = true;
                updates.IsEnabled = false;
                updates.Content = "Обновляем…";
                try
                {
                    var res = await Updates.CheckAndDownload();
                    if (res.Status == UpdateStatus.Ready && !string.IsNullOrEmpty(res.Version))
                    {
                        if (!Updates.CanOverwriteCurrent())
                        {
                            updates.Content = "↻ Обновить";
                            ShowNotice("Найдена версия " + res.Version + ", но нет прав на запись в эту папку. Перенеси Wordspace.exe на Рабочий стол.");
                            return;
                        }
                        ShowNotice("Обновляем Wordspace до версии " + res.Version + "…");
                        if (Updates.StartPending())
                        {
                            Close();
                            return;
                        }
                        updates.Content = "↻ Обновить";
                        AutomationProperties.SetName(updates, updates.Content.ToString());
                        ShowNotice("Не удалось запустить обновление. Закрой приложение и обнови вручную.");
                    }
                    else if (res.Status == UpdateStatus.UpToDate)
                    {
                        if (!string.IsNullOrEmpty(progress.Data.RankingName)) await SyncRankingSilently();
                        updates.Content = "↻ Обновить · v" + Updates.Current.ToString(3);
                        AutomationProperties.SetName(updates, updates.Content.ToString());
                        ShowNotice("Установлена актуальная версия Wordspace (" + Updates.Current.ToString(3) + ").");
                    }
                    else
                    {
                        updates.Content = "↻ Обновить";
                        AutomationProperties.SetName(updates, updates.Content.ToString());
                        ShowNotice("Не удалось связаться с сервером обновлений. Проверь интернет и попробуй снова.");
                    }
                }
                finally
                {
                    checkingUpdates = false;
                    updates.IsEnabled = true;
                }
            }, "Action");
            updates.Padding = new Thickness(14, 6, 14, 6);
            updates.MinHeight = 32;
            updates.FontSize = 12.5;
            updates.Foreground = Theme("Mint");
            footerUpdatesButton = updates;

            var footerBar = Columns(Star(), GridLength.Auto);
            footerBar.Margin = new Thickness(24, 2, 24, 10);
            serverDot = new System.Windows.Shapes.Ellipse
            {
                Width = 8, Height = 8, Fill = Theme("Mint"), VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            serverStatusLabel = Caption("Wordspace " + Updates.Current.ToString(3) + " · Проверка сервера…", 0);
            var versionMeta = Row(serverDot, serverStatusLabel);
            versionMeta.VerticalAlignment = VerticalAlignment.Center;
            Put(footerBar, versionMeta, 0, 0);
            Put(footerBar, updates, 0, 1);
            Put(shellRoot, footerBar, 3, 0);

            achievementHost = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(16, 14, 16, 0),
                Visibility = Visibility.Collapsed
            };
            Grid.SetRow(achievementHost, 1);
            Grid.SetRowSpan(achievementHost, 2);
            Panel.SetZIndex(achievementHost, 40);
            shellRoot.Children.Add(achievementHost);

            overlayHost = new Grid { Visibility = Visibility.Collapsed };
            Grid.SetRow(overlayHost, 0);
            Grid.SetRowSpan(overlayHost, 4);
            Panel.SetZIndex(overlayHost, 50);
            shellRoot.Children.Add(overlayHost);

            Loaded += (sender, args) =>
            {
                if (!string.IsNullOrEmpty(progress.Data.RankingName)) ScheduleRankingSync(400);
                if (!string.IsNullOrEmpty(progress.Data.RankingName) && StudyLevel != null && !progress.Data.GuideCompleted)
                    ShowAstronautGuide(0);
            };
            Content = shellRoot;

            SizeChanged += (sender, args) =>
            {
                bool narrow = ActualWidth < 935;
                if (compact == narrow) return;
                compact = narrow;
                if (currentPage == "overview") ShowOverview();
                if (currentPage == "practice") ShowPractice();
                if (currentPage == "settings") ShowSettings();
                if (currentPage == "ranking") ShowRanking(false);
                if (currentPage == "progress") ShowProgress();
                if (currentPage == "avatars") ShowAvatars();
                if (activeGuideStep >= 0) ShowAstronautGuide(activeGuideStep, false);
            };
            PreviewKeyDown += HandleQuizKeys;
            PreviewKeyDown += HandleLessonKeys;
            PreviewKeyDown += HandlePlacementKeys;
            OpenCoursePage(ShowOverview);
        }

        private void OpenCoursePage(Action show)
        {
            if (string.IsNullOrEmpty(progress.Data.RankingName))
            {
                ShowAccount();
                return;
            }
            if (show == ShowRanking)
            {
                ShowRanking();
                return;
            }
            if (StudyLevel != null) show();
            else if (currentPage != "placement") ShowPlacementIntro();
        }

        private static ImageSource ReadBitmap(string resource)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = stream;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }

        private static Brush Theme(string key)
        {
            return (Brush)Application.Current.FindResource(key);
        }

        private static Brush Color(string hex)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }

        private static Brush Accent(string theme)
        {
            switch (theme)
            {
                case "mint": return Theme("Mint");
                case "peach": return Color("#F4BA9E");
                case "blue": return Color("#ACD0FC");
                case "pink": return Color("#F3B6D2");
                case "yellow": return Color("#F6DB95");
                default: return Theme("Violet");
            }
        }

        private static Brush Tint(string theme)
        {
            switch (theme)
            {
                case "mint": return Color("#421E3B31");
                case "peach": return Color("#4242242C");
                case "blue": return Color("#421B324C");
                case "pink": return Color("#423E1E40");
                case "yellow": return Color("#423E3219");
                default: return Color("#422F224A");
            }
        }

        private static TextBlock Text(string text, double size = 15, Brush ink = null, bool bold = false)
        {
            return new TextBlock
            {
                Text = text, FontSize = size, Foreground = ink ?? Theme("Ink"),
                FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, TextWrapping = TextWrapping.Wrap,
            };
        }

        private static Viewbox Glyph(string name, Brush color, double size = 18)
        {
            var path = new Shapes.Path
            {
                Data = Geometry.Parse(Glyphs[name]), Stroke = color, StrokeThickness = 1.65,
                StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round
            };
            var canvas = new Canvas { Width = 24, Height = 24 };
            canvas.Children.Add(path);
            return new Viewbox { Child = canvas, Width = size, Height = size, VerticalAlignment = VerticalAlignment.Center };
        }

        private static Border Badge(string glyph, string theme, double size = 44)
        {
            return new Border
            {
                Width = size, Height = size, CornerRadius = new CornerRadius(13),
                Background = Tint(theme), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                Child = Glyph(glyph, Accent(theme), size / 2),
                HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top
            };
        }

        private static StackPanel Stack(params UIElement[] elements)
        {
            var row = new StackPanel();
            foreach (var element in elements) row.Children.Add(element);
            return row;
        }

        private static StackPanel Row(params UIElement[] elements)
        {
            var row = Stack(elements);
            row.Orientation = Orientation.Horizontal;
            return row;
        }

        private static TextBlock Caption(string value, double top = 5)
        {
            var label = Text(value, 14, Theme("Muted"));
            label.Margin = new Thickness(0, top, 0, 0);
            return label;
        }

        private static Border Card(UIElement child, double padding = 17)
        {
            return new Border
            {
                Background = Theme("Surface"), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(20), Padding = new Thickness(padding),
                Child = child
            };
        }

        private static Button Button(string label, Action click, string style = "Action", string glyph = null)
        {
            var button = new Button { Style = (Style)Application.Current.FindResource(style) };
            if (glyph == null) button.Content = label;
            else
            {
                var ink = style == "Primary" ? Theme("PrimaryInk")
                    : (style == "Nav" || style == "Pill") ? Theme("Muted") : Theme("Ink");
                var mark = Glyph(glyph, ink);
                mark.Margin = new Thickness(0, 0, 7, 0);
                var text = Text(label, 15, ink, true);
                text.VerticalAlignment = VerticalAlignment.Center;
                button.Content = Row(mark, text);
            }
            button.Click += (sender, args) => click();
            if (!string.IsNullOrEmpty(label)) AutomationProperties.SetName(button, label);
            return button;
        }

        private Button Sound(Word word, bool large = false)
        {
            string label = large ? "Прослушать" : "Произнести слово";
            var button = Button(large ? label : "", () => voice.Play(word), "Action", large ? "volume" : null);
            if (!large)
            {
                button.Content = Glyph("volume", Theme("Violet"));
                button.Padding = new Thickness(9, 6, 9, 6);
                button.MinHeight = 34;
            }
            button.ToolTip = label;
            AutomationProperties.SetName(button, large ? label : label + ": " + word.English);
            return button;
        }

        private Button FavoriteButton(Word word, Action onChanged)
        {
            bool fav = progress.IsFavorite(word);
            var button = Button("", () =>
            {
                bool nowFav = progress.ToggleFavorite(word);
                ShowNotice(nowFav ? "Добавлено в избранное ★: " + word.English : "Убрано из избранного: " + word.English);
                if (onChanged != null) onChanged();
            }, "Action");
            button.Content = Text(fav ? "★" : "☆", 17, fav ? Accent("yellow") : Theme("Muted"), true);
            button.Padding = new Thickness(9, 4, 9, 4);
            button.MinHeight = 34;
            if (fav)
            {
                button.Background = Tint("yellow");
                button.BorderBrush = Accent("yellow");
            }
            button.ToolTip = fav ? "Убрать из избранного" : "Добавить в избранное";
            AutomationProperties.SetName(button, (fav ? "Убрать из избранного: " : "В избранное: ") + word.English);
            return button;
        }

        private WrapPanel LevelSwitcher(Action onChanged)
        {
            var bar = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            var placementId = progress.Level != null ? progress.Level.Id : null;
            foreach (var level in CourseLevel.All)
            {
                var lvl = level;
                bool unlocked = progress.IsLevelUnlocked(lvl.Id);
                bool active = unlocked && StudyLevel != null && StudyLevel.Id == lvl.Id;
                if (!unlocked)
                {
                    var prev = lvl.Rank > 0 ? CourseLevel.All[lvl.Rank - 1] : null;
                    var lockPill = Button("", () => ShowLockedLevelModal(lvl), "Pill");
                    var lockIcon = Glyph("lock", Color("#8E8BA8"), 13);
                    lockIcon.Margin = new Thickness(0, 0, 5, 0);
                    lockPill.Content = Row(lockIcon, Text(lvl.Id, 13, Color("#8E8BA8"), true));
                    lockPill.Background = Color("#780E101C");
                    lockPill.BorderBrush = Color("#4444476B");
                    lockPill.Opacity = 0.62;
                    lockPill.Margin = new Thickness(0, 0, 6, 6);
                    lockPill.ToolTip = lvl.Id + " — " + lvl.Title + " · Заблокирован (сначала пройди " + (prev != null ? prev.Id : "") + " и итоговую контрольную)";
                    AutomationProperties.SetName(lockPill, lvl.Id + ", заблокирован");
                    bar.Children.Add(lockPill);
                    continue;
                }
                string label = lvl.Id + (placementId == lvl.Id ? " ★" : "");
                var pill = Button(label, () =>
                {
                    if (StudyLevel != null && StudyLevel.Id == lvl.Id) return;
                    progress.SetSelectedLevel(lvl.Id);
                    practiceTopicFilter = 0;
                    if (onChanged != null) onChanged();
                }, active ? "Primary" : "Pill");
                pill.Margin = new Thickness(0, 0, 6, 6);
                pill.ToolTip = lvl.Id + " — " + lvl.Title + (placementId == lvl.Id ? " (твой уровень по тесту)" : "");
                if (!active) pill.Foreground = Accent(lvl.Theme);
                bar.Children.Add(pill);
            }
            return bar;
        }

        private Button ExampleSound(Word word)
        {
            var button = Button("Озвучить пример", () => voice.SpeakExample(word), "Action", "volume");
            button.MinHeight = 34;
            button.Padding = new Thickness(10, 5, 10, 5);
            button.ToolTip = "Прослушать пример предложения";
            AutomationProperties.SetName(button, "Озвучить пример: " + word.Example);
            return button;
        }

        private void StopBlitzTimer()
        {
            if (blitzTimer != null)
            {
                blitzTimer.Stop();
                blitzTimer = null;
            }
        }

        private static Grid Columns(params GridLength[] widths)
        {
            var grid = new Grid();
            foreach (var width in widths) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = width });
            return grid;
        }

        private static GridLength Star(double value = 1)
        {
            return new GridLength(value, GridUnitType.Star);
        }

        private static void Put(Grid grid, UIElement element, int row, int column)
        {
            Grid.SetRow(element, row);
            Grid.SetColumn(element, column);
            grid.Children.Add(element);
        }

        private static Border Meter(int count, int total, Brush fill, string name, double height = 7)
        {
            double part = Math.Min(1, count / (double)Math.Max(1, total));
            var meter = new Grid();
            meter.ColumnDefinitions.Add(new ColumnDefinition { Width = Star(part) });
            meter.ColumnDefinitions.Add(new ColumnDefinition { Width = Star(1 - part) });
            var bar = new Border { Background = fill, CornerRadius = new CornerRadius(height / 2), RenderTransformOrigin = new Point(0, 0.5) };
            if (part > 0 && SystemParameters.ClientAreaAnimation)
            {
                var scale = new ScaleTransform(1, 1);
                bar.RenderTransform = scale;
                bar.Loaded += (s, e) => scale.BeginAnimation(ScaleTransform.ScaleXProperty, Ease(0.06, 1, 460));
            }
            Put(meter, bar, 0, 0);
            var result = new Border { Height = height, Background = Color("#28FFFFFF"), CornerRadius = new CornerRadius(height / 2), Child = meter };
            AutomationProperties.SetName(result, name + ": " + count + " из " + total);
            return result;
        }

        private Border Header()
        {
            navigation.Clear();
            var header = Columns(GridLength.Auto, Star(), GridLength.Auto);
            var brand = Button("Wordspace", () => OpenCoursePage(ShowOverview), "Nav");
            brand.HorizontalAlignment = HorizontalAlignment.Left;
            brand.Padding = new Thickness(0);
            WindowChrome.SetIsHitTestVisibleInChrome(brand, true);
            var logo = new Border
            {
                Width = 36, Height = 36, CornerRadius = new CornerRadius(12), Margin = new Thickness(0, 0, 9, 0),
                Background = Theme("LogoGlass"), BorderBrush = Color("#58FCF1FF"), BorderThickness = new Thickness(1),
                Child = Glyph("orbit", Color("#0D0E18"), 22)
            };
            var brandName = Text("wordspace", 22, Theme("Ink"), true);
            brandName.VerticalAlignment = VerticalAlignment.Center;
            brand.Content = Row(logo, brandName);
            Put(header, brand, 0, 0);

            var tabs = Row();
            AddNav(tabs, "overview", "Обзор", "grid", ShowOverview);
            AddNav(tabs, "dictionary", "Словарь", "book", OpenDictionary);
            AddNav(tabs, "practice", "Тренировка", "bolt", ShowPractice);
            AddNav(tabs, "dialogue", "Диалоги", "message", ShowDialogues);
            AddNav(tabs, "ranking", "Рейтинг", "trophy", ShowRanking);
            tabs.HorizontalAlignment = HorizontalAlignment.Center;
            tabs.VerticalAlignment = VerticalAlignment.Center;
            Put(header, tabs, 0, 1);

            if (streakButton.Parent is Panel) ((Panel)streakButton.Parent).Children.Remove(streakButton);
            if (scoreButton.Parent is Panel) ((Panel)scoreButton.Parent).Children.Remove(scoreButton);
            if (settingsButton.Parent is Panel) ((Panel)settingsButton.Parent).Children.Remove(settingsButton);

            streakButton.VerticalAlignment = VerticalAlignment.Center;
            streakButton.MinWidth = 44;
            streakButton.Margin = new Thickness(0, 0, 6, 0);
            streakButton.Padding = new Thickness(8, 6, 8, 6);
            streakButton.Background = Color("#881B121C");
            streakButton.BorderBrush = Color("#666E4B5E");
            WindowChrome.SetIsHitTestVisibleInChrome(streakButton, true);

            scoreButton.VerticalAlignment = VerticalAlignment.Center;
            scoreButton.MinWidth = 48;
            scoreButton.Margin = new Thickness(0, 0, 6, 0);
            scoreButton.Padding = new Thickness(8, 6, 8, 6);
            scoreButton.Background = Theme("GlassPill");
            WindowChrome.SetIsHitTestVisibleInChrome(scoreButton, true);

            settingsButton.VerticalAlignment = VerticalAlignment.Center;
            settingsButton.MinWidth = 36;
            settingsButton.Margin = new Thickness(0, 0, 7, 0);
            settingsButton.Padding = new Thickness(8, 6, 8, 6);
            settingsButton.ToolTip = "Настройки и цвета приложения";
            AutomationProperties.SetName(settingsButton, "Настройки и цвета приложения");
            WindowChrome.SetIsHitTestVisibleInChrome(settingsButton, true);

            if (profileButton.Parent is Panel) ((Panel)profileButton.Parent).Children.Remove(profileButton);
            profileButton.VerticalAlignment = VerticalAlignment.Center;
            profileButton.MinWidth = 36;
            profileButton.Padding = new Thickness(8, 6, 8, 6);
            profileButton.Margin = new Thickness(0, 0, 7, 0);
            profileButton.ToolTip = "Мой профиль и прогресс";
            AutomationProperties.SetName(profileButton, "Мой профиль и прогресс");
            WindowChrome.SetIsHitTestVisibleInChrome(profileButton, true);
            var right = Row(streakButton, scoreButton, settingsButton, profileButton, WindowButtons());
            header.SizeChanged += (sender, args) =>
            {
                double width = args.NewSize.Width;
                brandName.Visibility = width >= 1120 ? Visibility.Visible : Visibility.Collapsed;
                foreach (Button tab in tabs.Children)
                {
                    var items = (StackPanel)tab.Content;
                    bool iconsOnly = width < 1000;
                    items.Children[1].Visibility = iconsOnly ? Visibility.Collapsed : Visibility.Visible;
                    ((FrameworkElement)items.Children[0]).Margin = new Thickness(0, 0, iconsOnly ? 0 : 7, 0);
                    tab.ToolTip = iconsOnly ? AutomationProperties.GetName(tab) : null;
                }
            };
            right.VerticalAlignment = VerticalAlignment.Center;
            Put(header, right, 0, 2);
            return new Border
            {
                Height = TitleBarHeight, Background = Theme("WindowGlass"), BorderBrush = Theme("GlassReflection"),
                BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(17, 0, 11, 0), Child = header
            };
        }

        private void AddNav(StackPanel tabs, string name, string label, string icon, Action click)
        {
            var button = Button(label, () => OpenCoursePage(click), "Nav", icon);
            button.Margin = new Thickness(1, 0, 1, 0);
            button.Padding = new Thickness(9, 7, 9, 7);
            WindowChrome.SetIsHitTestVisibleInChrome(button, true);
            navigation[name] = button;
            tabs.Children.Add(button);
        }

        private void UpdateHeader()
        {
            bool hasNickname = !string.IsNullOrEmpty(progress.Data.RankingName);
            foreach (var entry in navigation)
            {
                bool active = entry.Key == currentPage || entry.Key == "practice" && (currentPage == "quiz" || currentPage == "exam-intro") ||
                              entry.Key == "overview" && currentPage == "lesson" ||
                              entry.Key == "dictionary" && (currentPage == "card" || currentPage == "guide") ||
                              entry.Key == "dialogue" && currentPage == "conversation";
                entry.Value.Background = active ? Theme("GlassPill") : Brushes.Transparent;
                bool visible = hasNickname && currentPage != "nickname" && (entry.Key == "ranking" || progress.Level != null);
                entry.Value.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
                AutomationProperties.SetItemStatus(entry.Value, active ? "Текущий раздел" : "");
            }
            int streak = progress.CurrentStreak();
            var flame = Glyph("flame", Accent("peach"), 16);
            flame.Margin = new Thickness(0, 0, 5, 0);
            streakButton.Content = Row(flame, Text(streak.ToString(), 15, Accent("peach"), true));
            streakButton.Visibility = hasNickname && currentPage != "nickname" && StudyLevel != null ? Visibility.Visible : Visibility.Collapsed;
            AutomationProperties.SetName(streakButton, "Серия дней: " + PluralDays(streak));
            streakButton.ToolTip = "Серия занятий: " + PluralDays(streak) + " · Сегодня: " + progress.TodayCount + "/" + progress.Goal;

            var prize = Glyph("trophy", Accent("yellow"));
            prize.Margin = new Thickness(0, 0, 6, 0);
            scoreButton.Content = Row(prize, Text(progress.Data.Points.ToString(), 15, Accent("yellow"), true));
            scoreButton.Visibility = hasNickname && currentPage != "nickname" && StudyLevel != null ? Visibility.Visible : Visibility.Collapsed;
            AutomationProperties.SetName(scoreButton, "Мои очки и награды: " + progress.Data.Points);
            scoreButton.ToolTip = "Мои очки и награды";

            bool onProfile = currentPage == "progress" || currentPage == "avatars";
            profileButton.Visibility = scoreButton.Visibility;
            profileButton.Content = progress.Data.Wallet.selected == 0
                ? (UIElement)Glyph("user", onProfile ? Theme("Mint") : Theme("Ink"), 17)
                : AvatarCircle(progress.Data.RankingName, "mint", 28);
            profileButton.Padding = new Thickness(3);
            profileButton.Background = onProfile ? Tint("mint") : Theme("Field");
            profileButton.BorderBrush = onProfile ? Theme("Mint") : Theme("Border");

            bool onSettings = currentPage == "settings";
            settingsButton.Content = Glyph("settings", onSettings ? Theme("Violet") : Theme("Ink"), 17);
            settingsButton.Background = onSettings ? Theme("GlassPill") : Theme("Field");
            settingsButton.BorderBrush = onSettings ? Theme("Violet") : Theme("Border");
        }

        private void UpdateServerStatus(bool? online = null)
        {
            if (online.HasValue) serverOnline = online;
            if (serverDot != null)
                serverDot.Fill = serverOnline == false ? Accent("peach") : Theme("Mint");
            if (serverStatusLabel != null)
            {
                serverStatusLabel.Foreground = Theme("Muted");
                string state = serverOnline == true ? "Сервер подключён"
                    : serverOnline == false ? "Офлайн-режим"
                    : "Готов к работе";
                serverStatusLabel.Text = "Wordspace " + Updates.Current.ToString(3) + " · " + state;
            }
            if (footerUpdatesButton != null)
                footerUpdatesButton.Foreground = Theme("Mint");
        }

        private void ShowNotice(string message)
        {
            noticeSeq++;
            int seq = noticeSeq;
            if (noticeTimer != null) { noticeTimer.Stop(); noticeTimer = null; }
            notice.Text = message;
            if (message.Length == 0)
            {
                noticeBar.BeginAnimation(OpacityProperty, null);
                noticeBar.Visibility = Visibility.Collapsed;
                return;
            }
            noticeBar.BeginAnimation(OpacityProperty, null);
            noticeBar.Visibility = Visibility.Visible;
            if (SystemParameters.ClientAreaAnimation)
            {
                var shift = new TranslateTransform(0, 0);
                noticeBar.RenderTransform = shift;
                noticeBar.Opacity = 1;
                noticeBar.BeginAnimation(OpacityProperty, Ease(0, 1, 220));
                shift.BeginAnimation(TranslateTransform.YProperty, Ease(10, 0, 260));
            }
            else noticeBar.Opacity = 1;
            noticeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(6) };
            noticeTimer.Tick += (s, e) =>
            {
                if (noticeTimer != null) { noticeTimer.Stop(); noticeTimer = null; }
                if (seq != noticeSeq) return;
                if (SystemParameters.ClientAreaAnimation)
                {
                    var fade = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromMilliseconds(240)))
                    {
                        EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                    };
                    fade.Completed += (fs, fe) =>
                    {
                        if (seq != noticeSeq) return;
                        noticeBar.Visibility = Visibility.Collapsed;
                        noticeBar.BeginAnimation(OpacityProperty, null);
                        noticeBar.Opacity = 1;
                    };
                    noticeBar.BeginAnimation(OpacityProperty, fade);
                }
                else noticeBar.Visibility = Visibility.Collapsed;
            };
            noticeTimer.Start();
        }

        private StackPanel Page(string page, double maxWidth = 1170)
        {
            StopBlitzTimer();
            if (currentPage == "placement" || currentPage == "placement-result") voice.Stop();
            if (page != "conversation" && pendingTurn != null)
            {
                pendingTurn.Cancel();
                pendingTurn = null;
            }
            currentPage = page;
            body = new StackPanel { MaxWidth = maxWidth, Margin = new Thickness(25, 22, 25, 26) };
            if (SystemParameters.ClientAreaAnimation)
            {
                var panel = body;
                var slide = new TranslateTransform(0, 0);
                panel.RenderTransform = slide;
                panel.Loaded += (sender, args) =>
                {
                    panel.BeginAnimation(OpacityProperty, Ease(0.35, 1, 200));
                    slide.BeginAnimation(TranslateTransform.YProperty, Ease(10, 0, 230));
                };
            }
            scroller.Content = body;
            scroller.ScrollToTop();
            UpdateHeader();
            ShowNotice(progress.Saved ? "" : "Windows не смогла записать прогресс. Wordspace попробует сохранить его после следующего задания.");
            return body;
        }

        private static DoubleAnimation Ease(double from, double to, int milliseconds)
        {
            return new DoubleAnimation(from, to, new Duration(TimeSpan.FromMilliseconds(milliseconds)))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop
            };
        }

        private void PageTitle(string title, string description)
        {
            body.Children.Add(Text(title, 33, null, true));
            var subtitle = Caption(description);
            subtitle.Margin = new Thickness(0, 6, 0, 18);
            body.Children.Add(subtitle);
        }

        private void ShowOverview()
        {
            Page("overview").Children.Add(Hero());
            var board = Columns(Star(compact ? 1 : 2.65), new GridLength(compact ? 0 : 17), Star(compact ? 0 : 1));
            board.Margin = new Thickness(0, 20, 0, 0);
            var results = Stack();
            var tiles = new UniformGrid { Columns = compact ? 2 : 3, Margin = new Thickness(-5, 3, -5, 0) };
            var query = new TextBox { Text = topicSearch, MaxLength = 100 };
            AutomationProperties.SetName(query, "Поиск по темам и словам");
            var topics = catalog.Topics.Where(topic => topic.Level == StudyLevel.Id).ToArray();
            var words = topics.SelectMany(topic => topic.Words).ToArray();
            var countLabel = Caption("", 6);
            AutomationProperties.SetLiveSetting(countLabel, AutomationLiveSetting.Polite);
            var empty = Card(Caption("В твоём маршруте таких тем пока нет. Попробуй другое слово."), 14);
            empty.Margin = new Thickness(0, 7, 0, 0);
            results.Children.Add(Field("Поиск по темам", query));
            results.Children.Add(countLabel);
            results.Children.Add(tiles);
            results.Children.Add(empty);
            Action refresh = () =>
            {
                var match = topics.Where(topic => Matches(topicSearch, topic.Title, topic.Description, topic.Link.root) ||
                    topic.Words.Any(word => Matches(topicSearch, word.English, word.Russian))).ToArray();
                countLabel.Text = "Найдено тем: " + match.Length + " из " + topics.Length;
                tiles.Children.Clear();
                foreach (var topic in match) tiles.Children.Add(TopicTile(topic));
                tiles.Visibility = match.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
                empty.Visibility = match.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            };
            query.TextChanged += (sender, args) => { topicSearch = query.Text; refresh(); };
            refresh();

            var title = Columns(Star(), GridLength.Auto);
            title.Margin = new Thickness(0, 0, 0, 10);
            int completedTopicCount = topics.Count(topic => progress.Data.CompletedTopics.Contains(topic.Id) || topic.Words.All(progress.HasSeen));
            Put(title, Stack(Text("Твой маршрут · " + StudyLevel.Id, 24, null, true),
                Caption("Пройдено уроков: " + completedTopicCount +
                    " из " + topics.Length + "  ·  Закреплено слов: " + words.Count(progress.IsMastered) + " из " + words.Length, 3),
                    Caption("Чтобы закрепить слово, ответь верно 3 раза подряд в тренировках или 1 раз без подсказок на итоговой.", 3)), 0, 0);
            var all = Button("Словарь · " + catalog.Words.Length, OpenDictionary, "Nav", "book");
            all.VerticalAlignment = VerticalAlignment.Bottom;
            Put(title, all, 0, 1);
            var route = Stack(title);
            if (string.IsNullOrEmpty(progress.Data.AccountEmail))
            {
                var linkBtn = Button("Привязать почту к профилю", () => ShowAccount("link"), "Action", "user");
                linkBtn.Margin = new Thickness(0, 0, 0, 10);
                route.Children.Add(linkBtn);
            }
            route.Children.Add(LevelSwitcher(ShowOverview));
            route.Children.Add(LevelProgressionBanner(topics));
            route.Children.Add(results);
            Put(board, route, 0, 0);

            var dailyGoal = DailyGoalCard();
            var goal = PointsCard();
            var daily = DailyCard();
            int due = words.Count(word => progress.Status(word) == WordStatus.Due);
            var review = Button("Пора повторить · " + due, () => OpenQuiz(Mode.Review), "Action", "repeat");
            review.IsEnabled = due > 0;
            if (compact)
            {
                var side = Columns(Star(), new GridLength(10), Star(), new GridLength(10), Star());
                side.Margin = new Thickness(0, 12, 0, 0);
                Put(side, dailyGoal, 0, 0);
                Put(side, goal, 0, 2);
                Put(side, daily, 0, 4);
                review.Margin = new Thickness(0, 10, 0, 0);
                review.HorizontalAlignment = HorizontalAlignment.Left;
                body.Children.Add(board);
                body.Children.Add(side);
                body.Children.Add(review);
            }
            else
            {
                goal.Margin = new Thickness(0, 10, 0, 0);
                daily.Margin = new Thickness(0, 10, 0, 10);
                Put(board, Stack(dailyGoal, goal, daily, review), 0, 2);
                body.Children.Add(board);
            }
        }

        private void AdvanceToNextLevel(string fromLevelId)
        {
            var next = progress.AdvanceFromLevel(fromLevelId);
            if (next == null) return;
            practiceTopicFilter = 0;
            topicSearch = "";
            ShowOverview();
            ShowNotice("Поздравляем! Ты перешёл на уровень " + next.Id + " — " + next.Title + ".");
        }

        private Border LevelProgressionBanner(Topic[] levelTopics)
        {
            string levelId = StudyLevel.Id;
            var nextLevel = CourseLevel.Next(levelId);
            int doneTopics = levelTopics.Count(t => t.Words.All(progress.HasSeen));
            bool allDone = levelTopics.Length > 0 && doneTopics == levelTopics.Length;
            bool examPassed = progress.IsLevelExamPassed(levelId);

            if (allDone && examPassed)
            {
                string head = nextLevel != null
                    ? "Уровень " + levelId + " завершён · Итоговая контрольная сдана ✓"
                    : "Уровень C2 завершён · Финальная контрольная сдана ✓";
                string sub = nextLevel != null
                    ? "Весь материал уровня " + levelId + " успешно повторен. Теперь можно перейти на " + nextLevel.Id + " («" + nextLevel.Title + "»)."
                    : "Поздравляем! Ты прошёл все темы и сдал финальную контрольную максимального уровня C2.";
                var row = Columns(GridLength.Auto, new GridLength(12), Star(), new GridLength(10), GridLength.Auto);
                Put(row, Badge("trophy", "mint", 42), 0, 0);
                Put(row, Stack(Text(head, 16, Theme("Mint"), true), Caption(sub, 3)), 0, 2);
                var actions = Stack();
                actions.VerticalAlignment = VerticalAlignment.Center;
                if (nextLevel != null)
                {
                    var goNext = Button("Перейти на " + nextLevel.Id, () => AdvanceToNextLevel(levelId), "Primary", "play");
                    goNext.MinHeight = 36;
                    goNext.Padding = new Thickness(12, 6, 12, 6);
                    actions.Children.Add(goNext);
                    var retake = Button("Пройти снова", () => ShowLevelExamIntro(levelId, ShowOverview), "Nav");
                    retake.HorizontalAlignment = HorizontalAlignment.Center;
                    retake.Margin = new Thickness(0, 2, 0, -4);
                    actions.Children.Add(retake);
                }
                else
                {
                    var retake = Button("Повторить экзамен", () => ShowLevelExamIntro(levelId, ShowOverview), "Action", "repeat");
                    retake.MinHeight = 36;
                    retake.Padding = new Thickness(12, 6, 12, 6);
                    actions.Children.Add(retake);
                }
                Put(row, actions, 0, 4);
                var card = Card(row, 14);
                card.Background = Color("#741F382F");
                card.BorderBrush = Color("#995CA886");
                card.Margin = new Thickness(0, 0, 0, 12);
                return card;
            }

            if (allDone)
            {
                string head = "Все темы " + levelId + " пройдены! Сдай итоговую контрольную";
                string sub = nextLevel != null
                    ? "Кратко повтори материал всего уровня (" + levelTopics.Length * Quiz.ExamPerTopic + " задания) и набери от " + Quiz.ExamPassPercent + "%, чтобы открыть переход на " + nextLevel.Id + "."
                    : "Кратко повтори материал уровня C2 (" + levelTopics.Length * Quiz.ExamPerTopic + " задания) и набери от " + Quiz.ExamPassPercent + "% для завершения курса.";
                var row = Columns(GridLength.Auto, new GridLength(12), Star(), new GridLength(10), GridLength.Auto);
                Put(row, Badge("trophy", "yellow", 42), 0, 0);
                Put(row, Stack(Text(head, 16, Accent("yellow"), true), Caption(sub, 3)), 0, 2);
                var openExam = Button("Итоговая контрольная", () => ShowLevelExamIntro(levelId, ShowOverview), "Primary", "trophy");
                openExam.MinHeight = 38;
                openExam.Padding = new Thickness(13, 6, 13, 6);
                openExam.VerticalAlignment = VerticalAlignment.Center;
                Put(row, openExam, 0, 4);
                var card = Card(row, 14);
                card.Background = Theme("SurfaceElevated");
                card.BorderBrush = Accent("yellow");
                card.Margin = new Thickness(0, 0, 0, 12);
                return card;
            }

            string lockHead = nextLevel != null
                ? "Переход на " + nextLevel.Id + " · Итоговая контрольная " + levelId
                : "Финал уровня C2 · Итоговая контрольная";
            string lockSub = "Пройдено тем: " + doneTopics + " из " + levelTopics.Length +
                ". Пройди все темы уровня, затем сдай итоговую контрольную с кратким повторением" +
                (nextLevel != null ? " — после этого появится кнопка перехода на " + nextLevel.Id + "." : ".");
            var progressBar = Meter(doneTopics, Math.Max(1, levelTopics.Length), Accent(StudyLevel.Theme), "Прогресс до итоговой контрольной", 6);
            progressBar.Margin = new Thickness(0, 8, 0, 0);
            var lockRow = Columns(GridLength.Auto, new GridLength(11), Star());
            Put(lockRow, Badge("target", StudyLevel.Theme, 36), 0, 0);
            Put(lockRow, Stack(Text(lockHead, 15, null, true), Caption(lockSub, 2), progressBar), 0, 2);
            var lockCard = Card(lockRow, 13);
            lockCard.Margin = new Thickness(0, 0, 0, 12);
            return lockCard;
        }

        private Border Hero()
        {
            var hero = Columns(Star(1.12), Star(.92));
            hero.Height = compact ? 264 : 292;
            hero.ClipToBounds = true;
            Put(hero, SpaceArtwork(), 0, 1);

            var topic = catalog.Topics.FirstOrDefault(item => item.Level == StudyLevel.Id &&
                item.Words.Any(word => !progress.HasSeen(word)));
            var nextLevel = CourseLevel.Next(StudyLevel.Id);
            bool examPassed = progress.IsLevelExamPassed(StudyLevel.Id);
            Button start;
            if (topic != null)
            {
                string startLabel = topic.Words.Any(progress.HasSeen) ? "Продолжить урок" : "Начать урок";
                start = Button(startLabel, () => OpenLesson(topic, null, ShowOverview), "Primary", "play");
            }
            else if (!examPassed)
            {
                string lvlId = StudyLevel.Id;
                start = Button("Итоговая контрольная · " + lvlId, () => ShowLevelExamIntro(lvlId, ShowOverview), "Primary", "trophy");
            }
            else if (nextLevel != null)
            {
                string lvlId = StudyLevel.Id;
                start = Button("Перейти на уровень " + nextLevel.Id, () => AdvanceToNextLevel(lvlId), "Primary", "play");
            }
            else
            {
                start = Button("Тренировать слова", ShowPractice, "Primary", "play");
            }
            start.Margin = new Thickness(0, 0, 8, 0);
            var sprint = Button("Спринт · 5 слов", () => OpenQuiz(Mode.Sprint), "Action", "flame");
            sprint.Margin = new Thickness(0, 0, 8, 0);
            var controls = Row(start, sprint, Button("Тест уровня", ShowPlacementIntro, "Action", "target"));
            controls.Margin = new Thickness(0, 18, 0, 0);
            var subtitle = Caption("Карточки с озвучкой, 12 интерактивных тренажёров, избранные слова и диалоги с ИИ.", 8);
            var pillIcon = Glyph("sparkle", Accent(StudyLevel.Theme), 13);
            pillIcon.Margin = new Thickness(4, 0, 6, 0);
            var lvlTag = new Border
            {
                Background = Accent(StudyLevel.Theme),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(7, 2, 7, 2),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = Text(StudyLevel.Id, 11, Color("#131422"), true)
            };
            var lvlTitleText = Text("Английский  ·  " + StudyLevel.Title, 12, Theme("Ink"), true);
            lvlTitleText.VerticalAlignment = VerticalAlignment.Center;
            var labelChip = new Border
            {
                Background = Theme("GlassPill"),
                BorderBrush = Accent(StudyLevel.Theme),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(13),
                Padding = new Thickness(5, 4, 13, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = Row(lvlTag, pillIcon, lvlTitleText)
            };
            var lineOne = Text("Твой английский", compact ? 30 : 39, null, true);
            lineOne.Margin = new Thickness(0, 10, 0, -2);
            var lineTwo = Text("выходит на орбиту.", compact ? 30 : 39, Theme("Violet"), true);
            var copy = Stack(labelChip, lineOne, lineTwo, subtitle, controls);
            copy.VerticalAlignment = VerticalAlignment.Center;
            copy.Margin = new Thickness(28, 14, 0, 14);
            copy.SetValue(Panel.ZIndexProperty, 1);
            Put(hero, copy, 0, 0);
            var reflection = new Border
            {
                Height = 1, VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(24, 0, 24, 0),
                Background = Theme("GlassReflection"), IsHitTestVisible = false
            };
            Grid.SetColumnSpan(reflection, 2);
            hero.Children.Add(reflection);
            return new Border
            {
                Background = Theme("HeroGlass"), BorderBrush = Theme("Border"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(24),
                Child = hero
            };
        }

        private Border SpaceArtwork()
        {
            var art = new ImageBrush(heroArt) { Stretch = Stretch.UniformToFill, AlignmentY = AlignmentY.Center, Opacity = 0.78 };
            var mask = new LinearGradientBrush(Colors.Transparent, Colors.Black, 0);
            mask.GradientStops[1].Offset = .48;
            return new Border { Background = art, OpacityMask = mask, CornerRadius = new CornerRadius(0, 18, 18, 0) };
        }

        private Button TopicTile(Topic topic)
        {
            int seen = topic.Words.Count(progress.HasSeen);
            bool completed = progress.Data.CompletedTopics.Contains(topic.Id) || seen == topic.Words.Length;
            var tile = Button("", () => OpenLesson(topic, null, ShowOverview), "Tile");
            tile.Margin = new Thickness(5, 2, 5, 5);
            tile.MinHeight = 144;
            var header = Columns(Star(), GridLength.Auto);
            Put(header, Badge(topic.Icon, topic.Theme, 40), 0, 0);
            string status = completed ? "✓ Пройдено" : topic.Level + " · " + PointsText(CourseLevel.Find(topic.Level).LessonPoints);
            var statusPill = new Border
            {
                Background = completed ? Tint("mint") : Color("#74111322"),
                BorderBrush = completed ? Color("#583E7D60") : Color("#38525478"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(8, 3, 8, 3),
                VerticalAlignment = VerticalAlignment.Top,
                Child = Text(status, 11, completed ? Theme("Mint") : Theme("Muted"), true)
            };
            Put(header, statusPill, 0, 1);
            var name = Text(topic.Title, 16, null, true);
            name.Margin = new Thickness(0, 9, 0, 0);
            var foot = Columns(Star(), new GridLength(8), GridLength.Auto);
            foot.Margin = new Thickness(0, 11, 0, 0);
            Put(foot, Meter(seen, topic.Words.Length, Accent(topic.Theme), topic.Title, 5), 0, 0);
            Put(foot, Text(seen + " / " + topic.Words.Length, 12, Theme("Muted"), true), 0, 2);
            var content = Stack(header, name, Caption(topic.Description, 3));
            if (topic.Link.previous != null) content.Children.Add(Caption("Повторение A1 · " + topic.Link.root, 4));
            content.Children.Add(foot);
            tile.Content = content;
            AutomationProperties.SetName(tile, topic.Title + ", " + seen + " из " + topic.Words.Length + " пройдено");
            return tile;
        }

        private Border DailyCard()
        {
            var word = catalog.WordOfDay(progress.Today, StudyLevel.Id);
            var line = Columns(Star(), GridLength.Auto);
            Put(line, Text(word.English, 22, null, true), 0, 0);
            var soundBtn = Sound(word);
            soundBtn.Margin = new Thickness(0, 0, 5, 0);
            var favBtn = FavoriteButton(word, ShowOverview);
            Put(line, Row(soundBtn, favBtn), 0, 1);
            var example = Caption("«" + word.Example + "»", 7);
            example.FontSize = 13;
            var open = Button("Открыть карточку", () => OpenLesson(word.Topic, word, ShowOverview), "Nav");
            open.HorizontalAlignment = HorizontalAlignment.Left;
            open.Margin = new Thickness(-8, 4, 0, -6);
            var card = Card(Stack(Text("СЛОВО ДНЯ  ·  " + word.Topic.Level, 11, Theme("Violet"), true), line, Caption(word.Russian, 2), example, open), 15);
            card.Background = Theme("SurfaceElevated");
            return card;
        }

        private void ShowProgress()
        {
            Page("progress", 940);
            var level = StudyLevel ?? RankingLevel();
            var identity = Columns(GridLength.Auto, new GridLength(14), Star(), new GridLength(12), GridLength.Auto);
            var avatar = Button("", ShowAvatars, "Nav");
            avatar.Content = AvatarCircle(progress.Data.RankingName, level.Theme, 62);
            avatar.Padding = new Thickness(2);
            avatar.ToolTip = "Выбрать аватарку";
            AutomationProperties.SetName(avatar, "Выбрать аватарку");
            Put(identity, avatar, 0, 0);
            var name = Stack(Text("МОЙ ПРОФИЛЬ", 12, Accent(level.Theme), true),
                Text(progress.Data.RankingName, 23, null, true));
            if (!string.IsNullOrEmpty(progress.Data.AccountEmail))
                name.Children.Add(Caption(progress.Data.AccountEmail, 2));
            else
                name.Children.Add(Button("Привязать почту", () => ShowAccount("link"), "Nav"));
            Put(identity, name, 0, 2);
            var change = Button("Аватарки · " + progress.Balance, ShowAvatars, "Action", "trophy");
            change.Margin = new Thickness(0, 6, 0, 0);
            var levelBadge = LevelChip(level.Id);
            levelBadge.HorizontalAlignment = HorizontalAlignment.Right;
            Put(identity, Stack(levelBadge, change), 0, 4);
            var profile = Card(identity, 18);
            profile.Margin = new Thickness(0, 0, 0, 16);
            body.Children.Add(profile);
            PageTitle("Мой прогресс", "Чтобы закрепить слово, ответь верно 3 раза подряд в тренировках или 1 раз без подсказок на итоговой.");
            int seen = catalog.Words.Count(progress.HasSeen);
            int mastered = catalog.Words.Count(progress.IsMastered);
            int favCount = progress.Data.Favorites != null ? progress.Data.Favorites.Count : 0;
            string accuracy = progress.Data.Answers == 0 ? "—" : Math.Round(100.0 * progress.Data.Correct / progress.Data.Answers) + "%";
            var stats = new UniformGrid { Columns = 4, Margin = new Thickness(-5, 0, -5, 12) };
            stats.Children.Add(Stat("book", "mint", seen.ToString(), "Пройдено слов"));
            stats.Children.Add(Stat("check", "violet", mastered.ToString(), "Закреплено слов"));
            stats.Children.Add(Stat("target", "blue", accuracy, "Точность ответов"));
            stats.Children.Add(Stat("trophy", "yellow", progress.Data.Points.ToString(), "Всего очков · ★ " + favCount));
            body.Children.Add(stats);
            var week = WeekActivityCard();
            var goal = DailyGoalCard();
            goal.Margin = new Thickness(0, 0, 0, 12);
            if (compact)
            {
                body.Children.Add(week);
                body.Children.Add(goal);
            }
            else
            {
                var activity = Columns(Star(1.4), new GridLength(12), Star());
                Put(activity, week, 0, 0);
                Put(activity, goal, 0, 2);
                body.Children.Add(activity);
            }
            body.Children.Add(LevelBreakdownCard());
            body.Children.Add(RewardShelf());
            body.Children.Add(Actions(Button("Открыть рейтинг", ShowRanking, "Primary", "trophy"), Button("Настройки и цвета", ShowSettings, "Action", "settings")));
            body.Children.Add(Caption("Урок: 10–25 очков при первом завершении. Правильный ответ: 2–7 (+бонус за комбо-серию). " +
                "За реплику в диалоге можно получить больше очков на сложном уровне.", 14));
        }

        private static Border Stat(string icon, string theme, string value, string label)
        {
            var number = Text(value, 26, Accent(theme), true);
            number.Margin = new Thickness(0, 6, 0, 0);
            var tile = Card(Stack(Badge(icon, theme, 36), number, Caption(label, 0)), 13);
            tile.Margin = new Thickness(5, 0, 5, 0);
            return tile;
        }
    }
}
