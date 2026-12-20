using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Wordspace
{
    internal sealed partial class MainWindow
    {
        private readonly List<int> builderPicked = new List<int>();
        private Word matchSelectedLeft;
        private Word matchSelectedRight;
        private Word matchErrorLeft;
        private Word matchErrorRight;
        private int writtenHintCount;
        private int builderHintCount;
        private Action quizBack;
        private string quizBackLabel;

        private void ResetQuestionUiState()
        {
            StopBlitzTimer();
            builderPicked.Clear();
            matchSelectedLeft = null;
            matchSelectedRight = null;
            matchErrorLeft = null;
            matchErrorRight = null;
            writtenHintCount = 0;
            builderHintCount = 0;
        }

        private void OpenDictionary()
        {
            searchText = "";
            topicFilter = 0;
            statusFilter = 0;
            RenderDictionary();
        }

        private void RenderDictionary()
        {
            Page("dictionary", 1040);
            string curLevelId = StudyLevel != null ? StudyLevel.Id : "A1";
            PageTitle("Словарь · " + catalog.Words.Length + " слов",
                "Сначала показаны слова твоего уровня " + curLevelId + ", а ниже — все остальные уровни A1–C2 по порядку.");
            ReferenceTabs(false);
            var search = new TextBox { Text = searchText, MaxLength = 100 };
            AutomationProperties.SetName(search, "Поиск по английским и русским словам");
            var topics = new ComboBox
            {
                ItemsSource = new[] { "Все темы" }.Concat(catalog.Topics.Select(topic => topic.Level + " · " + topic.Title)),
                SelectedIndex = topicFilter,
            };
            AutomationProperties.SetName(topics, "Фильтр по темам");
            var statuses = new ComboBox
            {
                ItemsSource = new[] { "Все слова", "Новые", "Знакомые", "Пора повторить", "Закреплённые", "Избранные ★" },
                SelectedIndex = statusFilter,
            };
            AutomationProperties.SetName(statuses, "Фильтр по статусу");
            var filters = Columns(Star(1.7), new GridLength(10), Star(), new GridLength(10), Star());
            Put(filters, Field("Перевод или слово (EN / RU)", search), 0, 0);
            Put(filters, Field("Тема", topics), 0, 2);
            Put(filters, Field("Статус", statuses), 0, 4);
            body.Children.Add(filters);

            var countLabel = Caption("", 9);
            countLabel.Margin = new Thickness(0, 9, 0, 7);
            AutomationProperties.SetLiveSetting(countLabel, AutomationLiveSetting.Polite);
            body.Children.Add(countLabel);
            var result = Stack();
            body.Children.Add(result);
            const int pageSize = 36;
            int limit = pageSize;
            Action refresh = null;
            refresh = () =>
            {
                var normalized = Quiz.Normalize(searchText);
                var stripped = Quiz.StripLeadingGrammar(normalized);
                var matching = catalog.Words.Where(word =>
                {
                    if (topicFilter != 0 && word.Topic != catalog.Topics[topicFilter - 1]) return false;
                    if (statusFilter == 5)
                    {
                        if (!progress.IsFavorite(word)) return false;
                    }
                    else if (statusFilter == 4)
                    {
                        if (!progress.IsMastered(word)) return false;
                    }
                    else if (statusFilter != 0 && (int)progress.Status(word) != statusFilter - 1) return false;
                    if (normalized.Length == 0) return true;
                    var en = Quiz.Normalize(word.English);
                    var ru = Quiz.Normalize(word.Russian);
                    return en.Contains(normalized) || ru.Contains(normalized) ||
                        (stripped.Length > 0 && (en.Contains(stripped) || ru.Contains(stripped)));
                });
                Func<Word, int> levelPriority = word =>
                {
                    if (word.Topic.Level == curLevelId) return 0;
                    var lvl = CourseLevel.Find(word.Topic.Level);
                    return 1 + (lvl != null ? lvl.Rank : 99);
                };
                if (normalized.Length > 0)
                {
                    matching = matching.OrderBy(word =>
                    {
                        var en = Quiz.Normalize(word.English);
                        var ru = Quiz.Normalize(word.Russian);
                        if (en == normalized || en == stripped || ru == normalized) return 0;
                        if (en.StartsWith(normalized, StringComparison.Ordinal) || en.StartsWith(stripped, StringComparison.Ordinal) ||
                            ru.StartsWith(normalized, StringComparison.Ordinal)) return 1;
                        return 2;
                    }).ThenBy(levelPriority);
                }
                else
                {
                    matching = matching.OrderBy(levelPriority);
                }
                var list = matching.ToArray();
                countLabel.Text = "Найдено: " + list.Length + " из " + catalog.Words.Length;
                result.Children.Clear();
                if (list.Length == 0)
                {
                    var message = statusFilter == 5 && topicFilter == 0 && normalized.Length == 0
                        ? "Нажми на звёздочку ☆ рядом с любым словом или в карточке, чтобы добавить его в избранное."
                        : statusFilter == 3 && topicFilter == 0 && normalized.Length == 0
                        ? "Слова появятся здесь после ошибки или когда подойдёт срок повторения."
                        : "Попробуй изменить запрос или фильтры.";
                    var clear = Button("Показать все слова", OpenDictionary);
                    clear.HorizontalAlignment = HorizontalAlignment.Left;
                    clear.Margin = new Thickness(0, 10, 0, 0);
                    result.Children.Add(Card(Stack(Text("Список пока пуст", 20, null, true), Caption(message), clear)));
                    return;
                }
                var items = Stack();
                int shown = Math.Min(limit, list.Length);
                for (int index = 0; index < shown; index++)
                    items.Children.Add(DictionaryRow(list[index], index < shown - 1));
                result.Children.Add(Card(items, 0));
                if (shown < list.Length)
                {
                    var more = Button("Показать ещё " + Math.Min(pageSize, list.Length - shown), () =>
                    {
                        limit += pageSize;
                        refresh();
                    });
                    more.Margin = new Thickness(0, 9, 0, 0);
                    more.HorizontalAlignment = HorizontalAlignment.Left;
                    result.Children.Add(more);
                }
            };
            search.TextChanged += (sender, args) => { searchText = search.Text; limit = pageSize; refresh(); };
            topics.SelectionChanged += (sender, args) => { topicFilter = Math.Max(0, topics.SelectedIndex); limit = pageSize; refresh(); };
            statuses.SelectionChanged += (sender, args) => { statusFilter = Math.Max(0, statuses.SelectedIndex); limit = pageSize; refresh(); };
            refresh();
            search.CaretIndex = search.Text.Length;
            Focus(search);
        }

        private static StackPanel Field(string title, Control field)
        {
            var label = Caption(title, 0);
            label.Margin = new Thickness(0, 0, 0, 4);
            return Stack(label, field);
        }

        private Border DictionaryRow(Word word, bool separator)
        {
            var row = Columns(Star(1.0), Star(1.15), Star(.85), GridLength.Auto);
            var wordLabel = Text(word.English, 16, null, true);
            var translation = Text(word.Russian, 15);
            var st = progress.Status(word);
            string stLabel = st == WordStatus.Mastered ? "Закреплено" : st == WordStatus.Due ? "Повторить" : st == WordStatus.Seen ? "Изучается" : "Новое";
            if (st == WordStatus.Seen || st == WordStatus.Due)
                stLabel += progress.IsMastered(word) ? " · закреплено" : " · " + progress.Data.Words[word.Id].Level + "/3";
            string stTheme = st == WordStatus.Mastered ? "mint" : st == WordStatus.Due ? "pink" : st == WordStatus.Seen ? "blue" : "violet";
            var statusChip = new Border
            {
                Background = Tint(stTheme),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(0, 3, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = Text(stLabel, 11, Accent(stTheme), true)
            };
            var topicBlock = Stack(Caption(word.Topic.Level + " · " + word.Topic.Title, 0), statusChip);
            topicBlock.VerticalAlignment = VerticalAlignment.Center;
            topicBlock.Margin = new Thickness(0, 0, 6, 0);
            foreach (var text in new[] { wordLabel, translation })
            {
                text.VerticalAlignment = VerticalAlignment.Center;
                text.Margin = new Thickness(0, 0, 6, 0);
            }
            Put(row, wordLabel, 0, 0);
            Put(row, translation, 0, 1);
            Put(row, topicBlock, 0, 2);
            var fav = FavoriteButton(word, RenderDictionary);
            fav.Margin = new Thickness(0, 0, 5, 0);
            var audio = Sound(word);
            audio.Margin = new Thickness(0, 0, 5, 0);
            var open = Button("Карточка", () => OpenLesson(word.Topic, word, RenderDictionary));
            open.MinHeight = 34;
            open.Padding = new Thickness(10, 5, 10, 5);
            AutomationProperties.SetName(open, "Карточка: " + word.English);
            Put(row, Row(fav, audio, open), 0, 3);
            return new Border
            {
                BorderBrush = Theme("Border"), BorderThickness = new Thickness(0, 0, 0, separator ? 1 : 0),
                Padding = new Thickness(12, 8, 12, 8), Child = row
            };
        }

        private void OpenLesson(Topic topic, Word single, Action back)
        {
            voice.Stop();
            lesson = new Lesson(topic, single, progress, back);
            RenderLesson(false);
        }

        private void SessionHeading(string title, string backLabel, Action back, int index, int total, int streak = 0)
        {
            var goBack = Button(backLabel, back, "Nav", "back");
            goBack.HorizontalAlignment = HorizontalAlignment.Left;
            goBack.Margin = new Thickness(-10, -5, 0, 4);
            body.Children.Add(goBack);
            var heading = Columns(Star(), GridLength.Auto);
            Put(heading, Text(title, 30, null, true), 0, 0);
            var right = Row();
            right.VerticalAlignment = VerticalAlignment.Center;
            if (streak >= 2)
            {
                string bonusText = streak >= 6 ? " · +2" : streak >= 3 ? " · +1" : "";
                var streakPill = new Border
                {
                    Background = Tint(streak >= 5 ? "yellow" : "mint"),
                    BorderBrush = Accent(streak >= 5 ? "yellow" : "mint"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(9, 3, 9, 3),
                    Margin = new Thickness(0, 0, 10, 0),
                    Child = Text("Серия x" + streak + bonusText, 13, Accent(streak >= 5 ? "yellow" : "mint"), true)
                };
                right.Children.Add(streakPill);
            }
            var step = Text(Math.Min(index + 1, total) + " / " + total, 16, Theme("Violet"), true);
            step.VerticalAlignment = VerticalAlignment.Center;
            right.Children.Add(step);
            Put(heading, right, 0, 1);
            body.Children.Add(heading);
            var meter = Meter(index, total, Theme("Violet"), "Прогресс занятия");
            meter.Margin = new Thickness(0, 9, 0, 16);
            body.Children.Add(meter);
        }

        private static void Focus(Control control)
        {
            control.Loaded += (sender, args) => control.Focus();
        }

        private void FocusPage()
        {
            var container = body;
            container.Focusable = true;
            container.FocusVisualStyle = null;
            container.Loaded += (sender, args) => Keyboard.Focus(container);
        }

        private static StackPanel Actions(params Button[] buttons)
        {
            foreach (var item in buttons) item.Margin = new Thickness(0, 0, 8, 0);
            var row = Row(buttons);
            row.Margin = new Thickness(0, 16, 0, 0);
            return row;
        }

        private static WrapPanel WrapActions(params UIElement[] elements)
        {
            var wrap = new WrapPanel { Margin = new Thickness(0, 14, 0, 0) };
            foreach (var item in elements)
            {
                var fe = item as FrameworkElement;
                if (fe != null) fe.Margin = new Thickness(0, 0, 8, 8);
                wrap.Children.Add(item);
            }
            return wrap;
        }

        private void RenderLesson(bool focusMain)
        {
            Page(lesson.IsSingleCard ? "card" : "lesson", 760);
            SessionHeading(lesson.IsSingleCard ? "Карточка слова" : lesson.Topic.Title,
                "Назад", lesson.Back, lesson.Index, lesson.Queue.Length);
            if (lesson.Index >= lesson.Queue.Length)
            {
                var finished = Text(lesson.IsSingleCard ? "Карточка пройдена" : "Урок завершён", 24, null, true);
                finished.Margin = new Thickness(0, 7, 0, 0);
                var lessonTopic = lesson.Topic;
                Action backToLesson = () => OpenLesson(lessonTopic, null, ShowOverview);
                bool levelReadyForExam = !lesson.IsSingleCard &&
                    progress.IsLevelLessonsComplete(catalog, lessonTopic.Level) &&
                    !progress.IsLevelExamPassed(lessonTopic.Level);
                var nextLevel = CourseLevel.Next(lessonTopic.Level);
                var check = Button("Смешанная контрольная", () => OpenQuiz(Mode.Mixed, lessonTopic, null, backToLesson, "К уроку"),
                    levelReadyForExam ? "Action" : "Primary", "bolt");
                var pairs = Button("Найди пары", () => OpenQuiz(Mode.Matching, lessonTopic, null, backToLesson, "К уроку"), "Action", "grid");
                var scramble = Button("Собери слово", () => OpenQuiz(Mode.Scramble, lessonTopic, null, backToLesson, "К уроку"), "Action", "sparkle");
                var blitz = Button("Блиц", () => OpenQuiz(Mode.TrueFalse, lessonTopic, null, backToLesson, "К уроку"), "Action", "bolt");
                string earned = lesson.PointsEarned > 0 ? " · +" + PointsText(lesson.PointsEarned) : "";
                Button mainFocus = check;
                WrapPanel actions;
                string summary;
                if (levelReadyForExam)
                {
                    string lvlId = lessonTopic.Level;
                    var examBtn = Button("Итоговая контрольная · " + lvlId, () => ShowLevelExamIntro(lvlId, ShowOverview), "Primary", "trophy");
                    mainFocus = examBtn;
                    actions = WrapActions(examBtn, check, pairs, scramble, blitz, Button("Назад", lesson.Back));
                    summary = "Карточки пройдены: " + lesson.Queue.Length + earned +
                        ". Поздравляем — все темы уровня " + lvlId + " завершены! Пройди итоговую контрольную с кратким повторением" +
                        (nextLevel != null ? ", чтобы открыть переход на " + nextLevel.Id + ":" : ":");
                }
                else
                {
                    actions = WrapActions(check, pairs, scramble, blitz, Button("Назад", lesson.Back));
                    summary = "Карточки пройдены: " + lesson.Queue.Length + earned + ". Выбери интерактивную тренировку по этой теме:";
                }
                body.Children.Add(Card(Stack(Badge(levelReadyForExam ? "trophy" : "check", levelReadyForExam ? "yellow" : "mint"), finished,
                    Caption(summary), actions), 24));
                if (!lesson.IsSingleCard)
                {
                    var link = lessonTopic.Link;
                    var previous = catalog.Topics.FirstOrDefault(t => t.Id == link.previous);
                    var review = Stack();
                    if (previous != null) review.Children.Add(Text("От A1 до " + lessonTopic.Level + " · " + link.root, 17, Accent("mint"), true));
                    if (previous != null)
                    {
                        review.Children.Add(Caption(previous.Level + " · " + previous.Title, 8));
                        review.Children.Add(Text(previous.Link.en, 16, null, true));
                        review.Children.Add(Caption(previous.Link.ru, 2));
                    }
                    review.Children.Add(Caption(lessonTopic.Level + " · " + lessonTopic.Title, 8));
                    review.Children.Add(Text(link.en, 17, null, true));
                    review.Children.Add(Caption(link.ru, 2));
                    body.Children.Add(Card(review, 20));
                }
                if (focusMain) Focus(mainFocus);
                return;
            }

            var word = lesson.Queue[lesson.Index];
            var card = Stack();
            var head = Columns(Star(), GridLength.Auto);
            var title = Text(word.English, 48, null, true);
            title.Margin = new Thickness(0, 5, 0, 1);
            Put(head, Stack(Text("КАРТОЧКА  ·  " + word.Topic.Level + "  ·  " + word.Topic.Title.ToUpperInvariant(), 12, Theme("Violet"), true), title), 0, 0);
            var sound = Sound(word);
            sound.VerticalAlignment = VerticalAlignment.Top;
            sound.Margin = new Thickness(0, 0, 6, 0);
            var fav = FavoriteButton(word, () => RenderLesson(false));
            fav.VerticalAlignment = VerticalAlignment.Top;
            Put(head, Row(sound, fav), 0, 1);
            card.Children.Add(head);
            if (lesson.Revealed) card.Children.Add(Text(word.Russian, 23, Theme("Mint"), true));
            var exampleText = Stack(Text(word.Example, 18));
            if (lesson.Revealed) exampleText.Children.Add(Caption(word.ExampleTranslation));
            var exampleRow = Columns(Star(), new GridLength(8), GridLength.Auto);
            Put(exampleRow, exampleText, 0, 0);
            var listenExample = ExampleSound(word);
            listenExample.VerticalAlignment = VerticalAlignment.Top;
            Put(exampleRow, listenExample, 0, 2);
            card.Children.Add(new Border
            {
                BorderBrush = Theme("Violet"), BorderThickness = new Thickness(2, 0, 0, 0),
                Padding = new Thickness(11, 3, 0, 3), Margin = new Thickness(0, 15, 0, 0), Child = exampleRow
            });
            Button main;
            if (lesson.Revealed)
            {
                main = Button("Запомнил [1]", () => FinishCard(false), "Primary", "check");
                card.Children.Add(Actions(main, Button("Повторить позже [2]", () => FinishCard(true), "Action", "repeat")));
            }
            else
            {
                main = Button("Показать перевод [Пробел]", () => { lesson.Revealed = true; RenderLesson(true); }, "Primary");
                card.Children.Add(Actions(main));
            }
            var autoToggle = Button(progress.Data.AutoPronounce ? "Авто-озвучка: Вкл" : "Авто-озвучка: Выкл", () =>
            {
                progress.SetAutoPronounce(!progress.Data.AutoPronounce);
                if (progress.Data.AutoPronounce) voice.Play(word);
                RenderLesson(false);
            }, "Pill", "volume");
            if (progress.Data.AutoPronounce)
            {
                autoToggle.Background = Tint("mint");
                autoToggle.BorderBrush = Color("#5CA886");
                autoToggle.Foreground = Theme("Mint");
            }
            var footerRow = Columns(Star(), new GridLength(10), GridLength.Auto);
            footerRow.Margin = new Thickness(0, 12, 0, 0);
            var shortcuts = Caption("Клавиши: Пробел — перевод · R — слово · E — пример · 1 / 2 — оценка", 0);
            shortcuts.FontSize = 12;
            shortcuts.VerticalAlignment = VerticalAlignment.Center;
            Put(footerRow, shortcuts, 0, 0);
            Put(footerRow, autoToggle, 0, 2);
            card.Children.Add(footerRow);
            var panel = Card(card, 24);
            panel.Background = Theme("SurfaceElevated");
            panel.MinHeight = 278;
            body.Children.Add(panel);
            if (!lesson.Revealed && progress.Data.AutoPronounce) voice.Play(word);
            if (focusMain) Focus(main);
            else FocusPage();
        }

        private void FinishCard(bool difficult)
        {
            progress.CompleteCard(lesson.Queue[lesson.Index], difficult);
            lesson.Revealed = false;
            lesson.Index++;
            if (!lesson.IsSingleCard && lesson.Index == lesson.Queue.Length)
                lesson.PointsEarned = progress.FinishLesson(lesson.Topic);
            RenderLesson(true);
        }

        private void HandleLessonKeys(object sender, KeyEventArgs args)
        {
            if ((currentPage != "lesson" && currentPage != "card") || lesson == null || lesson.Index >= lesson.Queue.Length ||
                args.IsRepeat || Keyboard.Modifiers != ModifierKeys.None || Keyboard.FocusedElement is TextBox) return;
            var word = lesson.Queue[lesson.Index];
            if (args.Key == Key.R)
            {
                args.Handled = true;
                voice.Play(word);
                return;
            }
            if (args.Key == Key.E)
            {
                args.Handled = true;
                voice.SpeakExample(word);
                return;
            }
            if (!lesson.Revealed)
            {
                if (args.Key == Key.Space)
                {
                    args.Handled = true;
                    lesson.Revealed = true;
                    RenderLesson(true);
                }
                return;
            }
            if (args.Key == Key.D1 || args.Key == Key.NumPad1 || args.Key == Key.Right)
            {
                args.Handled = true;
                FinishCard(false);
            }
            else if (args.Key == Key.D2 || args.Key == Key.NumPad2 || args.Key == Key.Left)
            {
                args.Handled = true;
                FinishCard(true);
            }
        }

        private void ShowPractice()
        {
            voice.Stop();
            Page("practice", 1040);
            PageTitle("Тренировка · " + StudyLevel.Id, "Выбирай формат или интерактивный челлендж. Можно тренировать любой уровень, тему или избранные слова.");
            body.Children.Add(LevelSwitcher(ShowPractice));

            var levelTopics = catalog.Topics.Where(t => t.Level == StudyLevel.Id).ToArray();
            if (practiceTopicFilter > levelTopics.Length) practiceTopicFilter = 0;
            Topic selectedTopic = practiceTopicFilter == 0 ? null : levelTopics[practiceTopicFilter - 1];

            var topicItems = new[] { "Все темы уровня " + StudyLevel.Id }
                .Concat(levelTopics.Select(t => t.Title + " (" + t.Words.Count(progress.HasSeen) + " / " + t.Words.Length + ")"));
            var topicPicker = new ComboBox { ItemsSource = topicItems, SelectedIndex = practiceTopicFilter };
            AutomationProperties.SetName(topicPicker, "Выбор темы для тренировки");
            topicPicker.SelectionChanged += (sender, args) =>
            {
                int next = Math.Max(0, topicPicker.SelectedIndex);
                if (next == practiceTopicFilter) return;
                practiceTopicFilter = next;
                ShowPractice();
            };
            var scopeField = Field("Область тренировки", topicPicker);
            scopeField.Margin = new Thickness(0, 0, 0, 14);
            scopeField.MaxWidth = 420;
            scopeField.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(scopeField);

            var scopedWords = selectedTopic == null ? PracticeWords() : selectedTopic.Words;
            int seen = scopedWords.Count(progress.HasSeen);
            int due = scopedWords.Count(word => progress.Status(word) == WordStatus.Due);
            int favCount = (selectedTopic == null ? catalog.Words : selectedTopic.Words).Count(progress.IsFavorite);
            bool hasContext = scopedWords.Any(word => progress.HasSeen(word) && Quiz.GapFor(word) != null);
            bool hasSentences = scopedWords.Any(word => progress.HasSeen(word) && Quiz.SentenceParts(word.Example).Length >= 3);

            var mixed = Format.All.Single(item => item.Mode == Mode.Mixed);
            var top = Columns(GridLength.Auto, new GridLength(11), Star(), GridLength.Auto);
            Put(top, Badge(mixed.Icon, mixed.Theme), 0, 0);
            Put(top, Stack(Text(mixed.Title, 19, null, true), Caption(mixed.Description, 1)), 0, 2);
            var firstTopic = selectedTopic ?? scopedWords[0].Topic;
            var start = seen == 0 ? Button("Выучить первые слова", () => OpenLesson(firstTopic, null, ShowPractice), "Primary", "play")
                                  : Button("Начать контрольную", () => OpenQuiz(Mode.Mixed, selectedTopic), "Primary", "play");
            Put(top, start, 0, 3);
            var mixedCard = Card(top);
            mixedCard.Background = Theme("SurfaceElevated");
            body.Children.Add(mixedCard);

            if (selectedTopic == null)
            {
                string lvlId = StudyLevel.Id;
                var nextLvl = CourseLevel.Next(lvlId);
                int doneTopics = levelTopics.Count(t => t.Words.All(progress.HasSeen));
                bool allDone = levelTopics.Length > 0 && doneTopics == levelTopics.Length;
                bool passed = progress.IsLevelExamPassed(lvlId);
                var examRow = Columns(GridLength.Auto, new GridLength(11), Star(), new GridLength(10), GridLength.Auto);
                Put(examRow, Badge("trophy", passed ? "mint" : "yellow"), 0, 0);
                string examTitle = passed
                    ? "Итоговая контрольная · " + lvlId + " сдана ✓"
                    : "Итоговая контрольная уровня · " + lvlId;
                string examDesc = !allDone
                    ? "Откроется после прохождения всех " + levelTopics.Length + " тем уровня (сейчас пройдено " + doneTopics + " из " + levelTopics.Length + ")."
                    : passed && nextLvl != null
                    ? "Экзамен успешно сдан! Теперь можно перейти на уровень " + nextLvl.Id + " или пройти повторение ещё раз."
                    : nextLvl != null
                    ? "Краткое повторение всего материала уровня (" + levelTopics.Length * Quiz.ExamPerTopic + " задания). Сдай от " + Quiz.ExamPassPercent + "%, чтобы открыть переход на " + nextLvl.Id + "."
                    : "Краткое повторение всего материала уровня C2 (" + levelTopics.Length * Quiz.ExamPerTopic + " задания). Порог зачёта — " + Quiz.ExamPassPercent + "%.";
                Put(examRow, Stack(Text(examTitle, 18, passed ? Theme("Mint") : Accent("yellow"), true), Caption(examDesc, 2)), 0, 2);
                if (allDone)
                {
                    if (passed && nextLvl != null)
                    {
                        var goNext = Button("Перейти на " + nextLvl.Id, () => AdvanceToNextLevel(lvlId), "Primary", "play");
                        var redo = Button("Повторить", () => ShowLevelExamIntro(lvlId, ShowPractice), "Action", "repeat");
                        goNext.Margin = new Thickness(0, 0, 6, 0);
                        var btns = Row(goNext, redo);
                        btns.VerticalAlignment = VerticalAlignment.Center;
                        Put(examRow, btns, 0, 4);
                    }
                    else
                    {
                        var openExam = Button(passed ? "Пройти ещё раз" : "Повторить и сдать",
                            () => ShowLevelExamIntro(lvlId, ShowPractice), passed ? "Action" : "Primary", "trophy");
                        openExam.VerticalAlignment = VerticalAlignment.Center;
                        Put(examRow, openExam, 0, 4);
                    }
                }
                var examCard = Card(examRow, 15);
                examCard.Margin = new Thickness(0, 10, 0, 0);
                if (allDone) examCard.BorderBrush = passed ? Color("#5CA886") : Accent("yellow");
                body.Children.Add(examCard);
            }

            var formats = new UniformGrid { Columns = compact ? 2 : 3, Margin = new Thickness(-5, 8, -5, 0) };
            foreach (var format in Format.All.Where(item => item.Mode != Mode.Mixed && item.Mode != Mode.LevelExam))
            {
                var label = Text(format.Title, 17, null, true);
                label.Margin = new Thickness(0, 7, 0, 0);
                var tile = Stack(Badge(format.Icon, format.Theme, 38), label, Caption(format.Description, 3));
                string hint = "";
                if (format.Mode == Mode.Sprint)
                    hint = "";
                else if (format.Mode == Mode.Favorites && favCount == 0)
                    hint = "Отметь слова звёздочкой ☆ в словаре или карточках.";
                else if (format.Mode == Mode.Review && due == 0)
                    hint = "Пока нет слов на повторение.";
                else if (format.Mode != Mode.Favorites && seen == 0)
                    hint = "Сначала пройди несколько карточек.";
                else if (format.Mode == Mode.Matching && seen < 2)
                    hint = "Нужно минимум 2 пройденных слова.";
                else if ((format.Mode == Mode.Context || format.Mode == Mode.GapWriting) && !hasContext)
                    hint = "Станет доступно после карточек с подходящими примерами.";
                else if (format.Mode == Mode.SentenceBuilder && !hasSentences)
                    hint = "Станет доступно после карточек с примерами предложений.";
                if (hint.Length > 0) tile.Children.Add(Caption(hint, 10));
                else
                {
                    var capturedMode = format.Mode;
                    string btnLabel = capturedMode == Mode.Review ? "Начать · " + due
                        : capturedMode == Mode.Favorites ? "Начать · " + favCount
                        : capturedMode == Mode.Sprint ? "Поехали!"
                        : "Начать";
                    var open = Button(btnLabel, () => OpenQuiz(capturedMode, selectedTopic),
                        capturedMode == Mode.Sprint ? "Primary" : "Action");
                    AutomationProperties.SetName(open, "Начать: " + format.Title);
                    open.HorizontalAlignment = HorizontalAlignment.Left;
                    open.Margin = new Thickness(0, 9, 0, 0);
                    open.MinHeight = 34;
                    open.Padding = new Thickness(10, 5, 10, 5);
                    tile.Children.Add(open);
                }
                var card = Card(tile, 14);
                card.Margin = new Thickness(5, 5, 5, 5);
                formats.Children.Add(card);
            }
            body.Children.Add(formats);
        }

        private void ShowLevelExamIntro(string levelId, Action back)
        {
            voice.Stop();
            var level = CourseLevel.Find(levelId) ?? StudyLevel;
            var nextLevel = CourseLevel.Next(level.Id);
            var levelTopics = catalog.Topics.Where(t => t.Level == level.Id).ToArray();
            var grammarList = GrammarEntry.All.Where(g => g.Level == level.Id).ToArray();
            bool passedBefore = progress.IsLevelExamPassed(level.Id);
            int total = levelTopics.Length * Quiz.ExamPerTopic;
            int passRequired = (int)Math.Ceiling(total * (Quiz.ExamPassPercent / 100.0));
            int bonus = level.LessonPoints * 3;
            Action goBack = back ?? ShowOverview;

            Page("exam-intro", 940);
            var backBtn = Button("Назад", goBack, "Nav", "back");
            backBtn.HorizontalAlignment = HorizontalAlignment.Left;
            backBtn.Margin = new Thickness(-10, -5, 0, 6);
            body.Children.Add(backBtn);

            var chip = new Border
            {
                Background = Tint("yellow"),
                BorderBrush = Accent("yellow"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10, 3, 10, 3),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = Text("ИТОГОВАЯ КОНТРОЛЬНАЯ  ·  " + level.Id + " " + level.Title.ToUpperInvariant(), 12, Accent("yellow"), true)
            };
            var heading = Text("Краткое повторение перед контрольной", 30, null, true);
            heading.Margin = new Thickness(0, 10, 0, 0);
            string goalText = total + " задания. По два слова из каждой темы и " + levelTopics.Length +
                " предложений со словами из разных тем. Для зачёта нужно " + passRequired + " из " + total +
                " (" + Quiz.ExamPassPercent + "%). Правильный ответ без подсказок закрепляет ключевое слово задания.";
            string bonusNote = passedBefore
                ? "Экзамен уровня " + level.Id + " уже сдан ✓ — можешь повторить материал и закрепить результат."
                : "Бонус за первую успешную сдачу: +" + PointsText(bonus) + ".";
            var startTop = Button("Начать итоговую контрольную", () => StartLevelExam(level.Id, goBack), "Primary", "play");
            var topActions = passedBefore && nextLevel != null
                ? Actions(startTop, Button("Перейти на уровень " + nextLevel.Id, () => AdvanceToNextLevel(level.Id), "Action", "trophy"))
                : Actions(startTop);
            var introCard = Card(Stack(chip, heading, Caption(goalText, 6), Text(bonusNote, 14, passedBefore ? Theme("Mint") : Accent("yellow"), true), topActions), 22);
            introCard.Background = Theme("SurfaceElevated");
            introCard.BorderBrush = Accent("yellow");
            body.Children.Add(introCard);

            if (grammarList.Length > 0)
            {
                var gStack = Stack(Text("1. Ключевая грамматика уровня " + level.Id, 20, null, true),
                    Caption("Быстро освежи главные правила перед контрольной.", 2));
                foreach (var entry in grammarList)
                {
                    var captured = entry;
                    var exRow = Columns(Star(), new GridLength(8), GridLength.Auto);
                    Put(exRow, Stack(Text(entry.Example, 15, Theme("Mint"), true), Caption(entry.Translation, 2)), 0, 0);
                    var speakBtn = Button("Озвучить", () => voice.SpeakText(captured.Example), "Action", "volume");
                    speakBtn.MinHeight = 32;
                    speakBtn.Padding = new Thickness(9, 4, 9, 4);
                    speakBtn.VerticalAlignment = VerticalAlignment.Center;
                    Put(exRow, speakBtn, 0, 2);
                    var itemBox = new Border
                    {
                        Background = Color("#9E0D0E1B"),
                        BorderBrush = Theme("Border"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(14),
                        Padding = new Thickness(13, 10, 13, 10),
                        Margin = new Thickness(0, 10, 0, 0),
                        Child = Stack(Text(entry.Title, 16, Accent(level.Theme), true), Caption(entry.Rule, 3),
                            new Border
                            {
                                BorderBrush = Accent(level.Theme), BorderThickness = new Thickness(2, 0, 0, 0),
                                Padding = new Thickness(10, 2, 0, 2), Margin = new Thickness(0, 8, 0, 0), Child = exRow
                            })
                    };
                    gStack.Children.Add(itemBox);
                }
                var gCard = Card(gStack, 18);
                gCard.Margin = new Thickness(0, 14, 0, 0);
                body.Children.Add(gCard);
            }

            var wStack = Stack(Text("2. Опорные слова по всем " + levelTopics.Length + " темам " + level.Id, 20, null, true),
                Caption("По одному важному слову из каждой темы — пробегись глазами и прослушай сложные.", 2));
            var wordsGrid = new UniformGrid { Columns = compact ? 1 : 2, Margin = new Thickness(-4, 10, -4, 0) };
            foreach (var topic in levelTopics)
            {
                var sample = topic.Words.FirstOrDefault(w => progress.IsDifficult(w) || progress.Status(w) == WordStatus.Due)
                    ?? topic.Words.FirstOrDefault(w => !progress.IsMastered(w))
                    ?? topic.Words[0];
                var row = Columns(Star(), new GridLength(6), GridLength.Auto);
                Put(row, Stack(
                    Text(topic.Title, 12, Accent(topic.Theme), true),
                    Text(sample.English, 16, null, true),
                    Caption(sample.Russian, 1)), 0, 0);
                var snd = Sound(sample);
                snd.VerticalAlignment = VerticalAlignment.Center;
                Put(row, snd, 0, 2);
                var box = new Border
                {
                    Background = Color("#9E0D0E1B"),
                    BorderBrush = Theme("Border"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(13),
                    Padding = new Thickness(12, 9, 10, 9),
                    Margin = new Thickness(4),
                    Child = row
                };
                wordsGrid.Children.Add(box);
            }
            wStack.Children.Add(wordsGrid);
            var startBottom = Button("Я повторил — начать контрольную", () => StartLevelExam(level.Id, goBack), "Primary", "play");
            wStack.Children.Add(Actions(startBottom, Button("Назад", goBack)));
            var wCard = Card(wStack, 18);
            wCard.Margin = new Thickness(0, 14, 0, 0);
            body.Children.Add(wCard);
            Focus(startTop);
        }

        private void StartLevelExam(string levelId, Action back)
        {
            OpenQuiz(Mode.LevelExam, null, null, back ?? ShowOverview, "К обзору", levelId);
        }

        private Word[] PracticeWords()
        {
            return catalog.Words.Where(word => word.Topic.Level == StudyLevel.Id).ToArray();
        }

        private void OpenQuiz(Mode mode, Topic topic = null, Word[] retry = null, Action back = null, string backLabel = null, string examLevelId = null)
        {
            voice.Stop();
            ResetQuestionUiState();
            quizBack = back ?? ShowPractice;
            quizBackLabel = backLabel ?? "К тренировкам";
            Word[] pool;
            if (mode == Mode.LevelExam && !string.IsNullOrEmpty(examLevelId))
                pool = catalog.Words.Where(word => word.Topic.Level == examLevelId).ToArray();
            else if (mode == Mode.Favorites && topic == null)
                pool = catalog.Words;
            else
                pool = PracticeWords();
            quiz = new Quiz(mode, topic, pool, progress, random, retry, examLevelId);
            RenderQuiz(true);
        }

        private void RenderQuiz(bool focusMain)
        {
            Page("quiz", 820);
            answerOptions = new Button[0];
            var format = Format.All.Single(item => item.Mode == quiz.Mode);
            Action back = quizBack ?? ShowPractice;
            string backLabel = quizBackLabel ?? "К тренировкам";
            if (quiz.Questions.Length == 0)
            {
                string description = quiz.Mode == Mode.Review ? "Здесь появятся сложные слова и те, которые пора повторить."
                    : "Открой урок или выбери другой формат проверки.";
                body.Children.Add(Card(Stack(Text("Нет слов для тренировки", 23, null, true), Caption(description), Actions(Button(backLabel, back, "Primary")))));
                return;
            }
            string headingTitle = quiz.IsLevelExam
                ? "Итоговая контрольная · " + quiz.ExamLevelId
                : quiz.Topic != null ? format.Title + " · " + quiz.Topic.Title : format.Title;
            SessionHeading(headingTitle, backLabel, back, quiz.Index, quiz.Questions.Length, quiz.Streak);
            if (quiz.Current == null)
            {
                ShowQuizResult(focusMain);
                return;
            }

            var question = quiz.Current;
            if (question.Format == Mode.Matching) { RenderMatchingQuestion(question, focusMain); return; }
            if (question.Format == Mode.Scramble) { RenderScrambleQuestion(question, focusMain); return; }
            if (question.Format == Mode.SentenceBuilder) { RenderSentenceBuilderQuestion(question, focusMain); return; }
            if (question.Format == Mode.TrueFalse) { RenderBlitzQuestion(question, focusMain); return; }

            bool dictation = question.Format == Mode.Dictation;
            bool fillGap = question.Format == Mode.GapWriting;
            bool listened = question.Format == Mode.Listening || dictation;
            bool written = question.Format == Mode.Writing || dictation || fillGap;
            bool context = question.Format == Mode.Context || fillGap;
            bool english = question.Format == Mode.ToEnglish || written || context;
            string instruction = dictation ? "ЗАПИШИ НА СЛУХ" : fillGap ? "ВПИШИ ПРОПУЩЕННОЕ ВЫРАЖЕНИЕ" :
                listened ? "АУДИРОВАНИЕ" : written ? "НАПИШИ ПО-АНГЛИЙСКИ" :
                context ? "ВЫБЕРИ СЛОВО ДЛЯ ПРОПУСКА" : english ? "ВЫБЕРИ АНГЛИЙСКОЕ СЛОВО" : "ВЫБЕРИ ПЕРЕВОД";
            string prompt = dictation ? "Запиши, что услышишь" : listened ? "Что ты услышал?" :
                context ? question.Gap : english ? question.Word.Russian : question.Word.English;
            var questionText = Text(prompt, context ? 24 : 34, null, true);
            questionText.Margin = new Thickness(0, 5, 0, 11);
            string topInstruction = quiz.IsLevelExam ? instruction + "  ·  " + question.Word.Topic.Title.ToUpperInvariant() : instruction;
            var stack = Stack(Text(topInstruction, 13, Theme("Violet"), true), questionText);
            if (context)
            {
                var translation = Caption(question.Translation, 0);
                translation.Margin = new Thickness(0, 0, 0, 9);
                stack.Children.Add(translation);
            }
            var card = Card(stack, 22);
            body.Children.Add(card);
            Control toFocus = null;
            if (listened)
            {
                var play = Sound(question.Word, true);
                play.HorizontalAlignment = HorizontalAlignment.Left;
                play.Margin = new Thickness(0, 0, 0, 9);
                stack.Children.Add(play);
                toFocus = play;
            }

            if (written)
            {
                if (quiz.Correct.HasValue)
                    stack.Children.Add(Caption("Твой ответ: " + quiz.Written));
                else
                {
                    var hintText = Text(writtenHintCount > 0 ? "Подсказка: " + quiz.BuildHintMask(question.Word, writtenHintCount) + "  (очки снижены)" : "", 15, Accent("yellow"), true);
                    hintText.Margin = new Thickness(0, 0, 0, 8);
                    hintText.Visibility = writtenHintCount > 0 ? Visibility.Visible : Visibility.Collapsed;
                    stack.Children.Add(hintText);

                    var input = new TextBox { MaxLength = 100, Height = 44, VerticalAlignment = VerticalAlignment.Center };
                    SpellCheck.SetIsEnabled(input, false);
                    AutomationProperties.SetName(input, "Твой ответ по-английски");
                    var submit = Button("Проверить", () => Respond(null, input.Text), "Primary");
                    submit.Height = 44;
                    submit.VerticalAlignment = VerticalAlignment.Center;
                    submit.IsDefault = true;
                    var hintBtn = Button("Подсказка", () =>
                    {
                        writtenHintCount++;
                        hintText.Text = "Подсказка: " + quiz.BuildHintMask(question.Word, writtenHintCount) + "  (очки снижены)";
                        hintText.Visibility = Visibility.Visible;
                        input.Focus();
                    }, "Action", "sparkle");
                    hintBtn.Height = 44;
                    hintBtn.VerticalAlignment = VerticalAlignment.Center;
                    hintBtn.ToolTip = "Открыть подсказку (снижает очки за этот вопрос)";
                    var form = Columns(Star(), new GridLength(8), GridLength.Auto, new GridLength(8), GridLength.Auto);
                    form.Margin = new Thickness(0, 2, 0, 2);
                    Put(form, input, 0, 0);
                    Put(form, hintBtn, 0, 2);
                    Put(form, submit, 0, 4);
                    stack.Children.Add(form);
                    toFocus = input;
                }
            }
            else
            {
                var grid = new UniformGrid { Columns = 2, Margin = new Thickness(-4, 0, -4, 0) };
                answerOptions = question.Options.Select((answer, position) => AnswerOption(question, answer, position, english)).ToArray();
                foreach (var option in answerOptions) grid.Children.Add(option);
                stack.Children.Add(grid);
            }
            AppendQuizFeedback(stack, question, ref toFocus);
            if (focusMain)
            {
                if (toFocus != null) Focus(toFocus);
                else FocusPage();
            }
        }

        private void RenderMatchingQuestion(Question question, bool focusMain)
        {
            var stack = Stack(
                Text("НАЙДИ ПАРЫ  ·  ИНТЕРАКТИВНАЯ ДОСКА", 13, Theme("Mint"), true),
                Caption("Выбери английское слово слева и его перевод справа. Соедини все пары!", 4));
            var board = Columns(Star(), new GridLength(16), Star());
            board.Margin = new Thickness(0, 14, 0, 0);
            var leftCol = Stack();
            var rightCol = Stack();

            foreach (var word in question.MatchWords)
            {
                var w = word;
                bool matched = quiz.MatchedWords.Contains(w);
                bool selected = matchSelectedLeft == w;
                bool errored = matchErrorLeft == w;

                var entryRow = Columns(Star(), new GridLength(6), GridLength.Auto);
                entryRow.Margin = new Thickness(0, 0, 0, 8);
                var btn = Button((matched ? "✓ " : "") + w.English, () => HandleMatchPick(w, true), "Action");
                btn.HorizontalContentAlignment = HorizontalAlignment.Left;
                btn.Padding = new Thickness(12, 11, 12, 11);
                btn.IsEnabled = !matched && !quiz.Correct.HasValue;
                if (matched) { btn.Background = Color("#153026"); btn.BorderBrush = Color("#5AA482"); btn.Foreground = Theme("Mint"); }
                else if (errored) { btn.Background = Color("#481F31"); btn.BorderBrush = Color("#9C5470"); }
                else if (selected) { btn.Background = Color("#241D40"); btn.BorderBrush = Theme("Violet"); btn.BorderThickness = new Thickness(2); }
                AutomationProperties.SetName(btn, w.English);
                var miniAudio = Sound(w);
                miniAudio.MinHeight = 40;
                miniAudio.Padding = new Thickness(9, 4, 9, 4);
                miniAudio.VerticalAlignment = VerticalAlignment.Stretch;
                Put(entryRow, btn, 0, 0);
                Put(entryRow, miniAudio, 0, 2);
                leftCol.Children.Add(entryRow);
            }

            foreach (var word in question.MatchChoices)
            {
                var w = word;
                bool matched = quiz.MatchedWords.Contains(w);
                bool selected = matchSelectedRight == w;
                bool errored = matchErrorRight == w;

                var btn = Button((matched ? "✓ " : "") + w.Russian, () => HandleMatchPick(w, false), "Action");
                btn.HorizontalContentAlignment = HorizontalAlignment.Left;
                btn.Padding = new Thickness(14, 11, 14, 11);
                btn.Margin = new Thickness(0, 0, 0, 8);
                btn.IsEnabled = !matched && !quiz.Correct.HasValue;
                if (matched) { btn.Background = Color("#153026"); btn.BorderBrush = Color("#5AA482"); btn.Foreground = Theme("Mint"); }
                else if (errored) { btn.Background = Color("#481F31"); btn.BorderBrush = Color("#9C5470"); }
                else if (selected) { btn.Background = Color("#241D40"); btn.BorderBrush = Theme("Violet"); btn.BorderThickness = new Thickness(2); }
                rightCol.Children.Add(btn);
            }

            Put(board, leftCol, 0, 0);
            Put(board, rightCol, 0, 2);
            stack.Children.Add(board);

            Control toFocus = null;
            if (quiz.Correct.HasValue)
            {
                bool clean = quiz.Correct.Value;
                string headline = clean
                    ? "Идеально! Все пары собраны без ошибок · +" + PointsText(quiz.LastPoints)
                    : "Раунд завершён · +" + PointsText(quiz.LastPoints);
                string detail = clean
                    ? "Отличная скорость и точность!"
                    : "Слова с ошибками добавлены в повторение.";
                var fb = Card(Stack(Text(headline, 16, null, true), Caption(detail, 3)), 12);
                fb.Background = clean ? Color("#153026") : Color("#2A2615");
                fb.Margin = new Thickness(0, 12, 0, 0);
                stack.Children.Add(fb);
                var next = Button(quiz.Index + 1 == quiz.Questions.Length ? "Показать результат" : "Следующий раунд",
                    AdvanceQuiz, "Primary");
                next.IsDefault = true;
                stack.Children.Add(Actions(next));
                toFocus = next;
            }
            body.Children.Add(Card(stack, 22));
            if (focusMain && toFocus != null) Focus(toFocus);
        }

        private void HandleMatchPick(Word picked, bool isLeft)
        {
            if (quiz == null || quiz.Correct.HasValue) return;
            matchErrorLeft = null;
            matchErrorRight = null;
            if (isLeft) matchSelectedLeft = matchSelectedLeft == picked ? null : picked;
            else matchSelectedRight = matchSelectedRight == picked ? null : picked;

            if (matchSelectedLeft != null && matchSelectedRight != null)
            {
                var left = matchSelectedLeft;
                var right = matchSelectedRight;
                bool completed;
                bool ok = quiz.TryMatchPair(left, right, progress, out completed);
                matchSelectedLeft = null;
                matchSelectedRight = null;
                if (!ok)
                {
                    matchErrorLeft = left;
                    matchErrorRight = right;
                }
                UpdateHeader();
                RenderQuiz(completed);
                if (!ok) ShowNotice("Пара не совпала — попробуй ещё раз.");
                return;
            }
            RenderQuiz(false);
        }

        private void RenderScrambleQuestion(Question question, bool focusMain)
        {
            bool multiWord = question.Word.English.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length >= 3;
            string topicSuffix = quiz.IsLevelExam ? "  ·  " + question.Word.Topic.Title.ToUpperInvariant() : "";
            var stack = Stack(Text((multiWord ? "СОБЕРИ ВЫРАЖЕНИЕ ИЗ ЧАСТЕЙ" : "СОБЕРИ СЛОВО ИЗ БУКВ") + topicSuffix, 13, Accent("pink"), true));
            var promptRow = Columns(Star(), GridLength.Auto);
            var prompt = Text(question.Word.Russian, 32, null, true);
            prompt.Margin = new Thickness(0, 6, 0, 10);
            Put(promptRow, prompt, 0, 0);
            var listen = Sound(question.Word);
            listen.VerticalAlignment = VerticalAlignment.Center;
            Put(promptRow, listen, 0, 1);
            stack.Children.Add(promptRow);

            var trayWrap = new WrapPanel();
            if (builderPicked.Count == 0)
            {
                var emptyHint = Caption("Нажимай на плитки ниже (или печатай на клавиатуре), чтобы собрать ответ…", 2);
                emptyHint.Margin = new Thickness(4, 6, 4, 6);
                trayWrap.Children.Add(emptyHint);
            }
            else
            {
                for (int pos = 0; pos < builderPicked.Count; pos++)
                {
                    int removePos = pos;
                    string token = question.ScrambleTokens[builderPicked[pos]];
                    var chip = Button(token, () =>
                    {
                        if (quiz.Correct.HasValue) return;
                        builderPicked.RemoveAt(removePos);
                        RenderQuiz(false);
                    }, "Primary");
                    chip.MinHeight = 38;
                    chip.MinWidth = multiWord ? 54 : 38;
                    chip.Padding = new Thickness(multiWord ? 12 : 9, 6, multiWord ? 12 : 9, 6);
                    chip.Margin = new Thickness(0, 0, 6, 6);
                    chip.IsEnabled = !quiz.Correct.HasValue;
                    trayWrap.Children.Add(chip);
                }
            }
            var tray = new Border
            {
                Background = Color("#9E0D0E1B"),
                BorderBrush = Theme("Violet"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(12, 10, 12, 6),
                MinHeight = 58,
                Margin = new Thickness(0, 4, 0, 14),
                Child = trayWrap
            };
            stack.Children.Add(tray);

            if (!quiz.Correct.HasValue)
            {
                var pool = new WrapPanel();
                for (int idx = 0; idx < question.ScrambleTokens.Length; idx++)
                {
                    int tokenIndex = idx;
                    bool used = builderPicked.Contains(tokenIndex);
                    var tile = Button(question.ScrambleTokens[tokenIndex], () =>
                    {
                        builderPicked.Add(tokenIndex);
                        RenderQuiz(false);
                    }, "Action");
                    tile.MinHeight = 40;
                    tile.MinWidth = multiWord ? 56 : 40;
                    tile.Padding = new Thickness(multiWord ? 12 : 10, 6, multiWord ? 12 : 10, 6);
                    tile.Margin = new Thickness(0, 0, 6, 6);
                    tile.IsEnabled = !used;
                    pool.Children.Add(tile);
                }
                stack.Children.Add(pool);

                var check = Button("Проверить", () => SubmitBuilder(question, multiWord), "Primary", "check");
                check.IsEnabled = builderPicked.Count > 0;
                var hint = Button("Подсказка", () => ApplyBuilderHint(question.ScrambleTokens, question.ScrambleAnswer), "Action", "sparkle");
                hint.ToolTip = "Поставить следующий элемент (снижает очки за этот вопрос)";
                var clear = Button("Сбросить", () => { builderPicked.Clear(); RenderQuiz(false); }, "Action", "repeat");
                clear.IsEnabled = builderPicked.Count > 0;
                stack.Children.Add(WrapActions(check, hint, clear));
                if (builderHintCount > 0) stack.Children.Add(Caption("Использована подсказка (" + builderHintCount + ") — награда за вопрос снижена.", 2));
            }

            Control toFocus = null;
            AppendQuizFeedback(stack, question, ref toFocus);
            body.Children.Add(Card(stack, 22));
            if (focusMain)
            {
                if (toFocus != null) Focus(toFocus);
                else FocusPage();
            }
        }

        private void RenderSentenceBuilderQuestion(Question question, bool focusMain)
        {
            string topicSuffix = quiz.IsLevelExam ? "  ·  " + question.Word.Topic.Title.ToUpperInvariant() : "";
            var stack = Stack(
                Text("КОНСТРУКТОР ФРАЗ  ·  СОБЕРИ ПРЕДЛОЖЕНИЕ" + topicSuffix, 13, Accent("blue"), true),
                Text(question.Translation, 23, null, true));
            if (question.Linked) stack.Children.Add(Caption("Тема A1 · " + question.Word.Topic.Link.root, 4));
            var hintLine = Caption("Ключевое слово: " + question.Word.Russian, 5);
            hintLine.Margin = new Thickness(0, 5, 0, 12);
            stack.Children.Add(hintLine);

            var trayWrap = new WrapPanel();
            if (builderPicked.Count == 0)
            {
                var emptyHint = Caption("Кликай по словам ниже, чтобы выстроить предложение по порядку…", 2);
                emptyHint.Margin = new Thickness(4, 6, 4, 6);
                trayWrap.Children.Add(emptyHint);
            }
            else
            {
                for (int pos = 0; pos < builderPicked.Count; pos++)
                {
                    int removePos = pos;
                    string token = question.SentenceTokens[builderPicked[pos]];
                    var chip = Button(token, () =>
                    {
                        if (quiz.Correct.HasValue) return;
                        builderPicked.RemoveAt(removePos);
                        RenderQuiz(false);
                    }, "Primary");
                    chip.MinHeight = 36;
                    chip.Padding = new Thickness(11, 5, 11, 5);
                    chip.Margin = new Thickness(0, 0, 6, 6);
                    chip.IsEnabled = !quiz.Correct.HasValue;
                    trayWrap.Children.Add(chip);
                }
            }
            var tray = new Border
            {
                Background = Color("#9E0D0E1B"),
                BorderBrush = Accent("blue"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(12, 10, 12, 6),
                MinHeight = 58,
                Margin = new Thickness(0, 0, 0, 14),
                Child = trayWrap
            };
            stack.Children.Add(tray);

            if (!quiz.Correct.HasValue)
            {
                var pool = new WrapPanel();
                for (int idx = 0; idx < question.SentenceTokens.Length; idx++)
                {
                    int tokenIndex = idx;
                    bool used = builderPicked.Contains(tokenIndex);
                    var tile = Button(question.SentenceTokens[tokenIndex], () =>
                    {
                        builderPicked.Add(tokenIndex);
                        RenderQuiz(false);
                    }, "Action");
                    tile.MinHeight = 38;
                    tile.Padding = new Thickness(12, 6, 12, 6);
                    tile.Margin = new Thickness(0, 0, 6, 6);
                    tile.IsEnabled = !used;
                    pool.Children.Add(tile);
                }
                stack.Children.Add(pool);

                var check = Button("Проверить", () => SubmitBuilder(question, true), "Primary", "check");
                check.IsEnabled = builderPicked.Count > 0;
                var hint = Button("Подсказка", () => ApplyBuilderHint(question.SentenceTokens, question.SentenceAnswer), "Action", "sparkle");
                hint.ToolTip = "Поставить следующее слово (снижает очки за этот вопрос)";
                var clear = Button("Сбросить", () => { builderPicked.Clear(); RenderQuiz(false); }, "Action", "repeat");
                clear.IsEnabled = builderPicked.Count > 0;
                stack.Children.Add(WrapActions(check, hint, clear));
                if (builderHintCount > 0) stack.Children.Add(Caption("Использована подсказка (" + builderHintCount + ") — награда за вопрос снижена.", 2));
            }

            Control toFocus = null;
            AppendQuizFeedback(stack, question, ref toFocus);
            body.Children.Add(Card(stack, 22));
            if (focusMain)
            {
                if (toFocus != null) Focus(toFocus);
                else FocusPage();
            }
        }

        private void ApplyBuilderHint(string[] tokens, string[] answer)
        {
            if (quiz == null || quiz.Correct.HasValue || tokens == null || answer == null) return;
            builderHintCount++;
            // Keep matching prefix, remove wrong tail if any
            int validPrefix = 0;
            while (validPrefix < builderPicked.Count && validPrefix < answer.Length &&
                   string.Equals(tokens[builderPicked[validPrefix]], answer[validPrefix], StringComparison.OrdinalIgnoreCase))
            {
                validPrefix++;
            }
            while (builderPicked.Count > validPrefix) builderPicked.RemoveAt(builderPicked.Count - 1);
            if (validPrefix < answer.Length)
            {
                string needed = answer[validPrefix];
                for (int i = 0; i < tokens.Length; i++)
                {
                    if (!builderPicked.Contains(i) && string.Equals(tokens[i], needed, StringComparison.OrdinalIgnoreCase))
                    {
                        builderPicked.Add(i);
                        break;
                    }
                }
            }
            RenderQuiz(false);
        }

        private void SubmitBuilder(Question question, bool joinWithSpace)
        {
            if (builderPicked.Count == 0) return;
            var source = question.Format == Mode.SentenceBuilder ? question.SentenceTokens : question.ScrambleTokens;
            var assembled = string.Join(joinWithSpace ? " " : "", builderPicked.Select(i => source[i]));
            Respond(null, assembled);
        }

        private void RenderBlitzQuestion(Question question, bool focusMain)
        {
            var stack = Stack();
            var topRow = Columns(Star(), GridLength.Auto);
            string topicSuffix = quiz.IsLevelExam ? "  ·  " + question.Word.Topic.Title.ToUpperInvariant() : "";
            Put(topRow, Text("БЛИЦ НА ВРЕМЯ  ·  ВЕРНЫЙ ЛИ ПЕРЕВОД?" + topicSuffix, 13, Accent("yellow"), true), 0, 0);
            var timeLabel = Text(quiz.Correct.HasValue ? (quiz.TimedOut ? "Время вышло" : "Ответ принят") : "8.0 с", 14, Accent("yellow"), true);
            Put(topRow, timeLabel, 0, 1);
            stack.Children.Add(topRow);

            var fillCol = new ColumnDefinition { Width = Star(1) };
            var emptyCol = new ColumnDefinition { Width = Star(0) };
            var timerFill = new Border { Background = Theme("Mint"), CornerRadius = new CornerRadius(4) };
            var timerGrid = new Grid();
            timerGrid.ColumnDefinitions.Add(fillCol);
            timerGrid.ColumnDefinitions.Add(emptyCol);
            Put(timerGrid, timerFill, 0, 0);
            var timerBar = new Border
            {
                Height = 8,
                Background = Color("#28FFFFFF"),
                CornerRadius = new CornerRadius(4),
                Margin = new Thickness(0, 8, 0, 16),
                Child = timerGrid
            };
            stack.Children.Add(timerBar);

            var pairCard = Stack();
            var head = Columns(Star(), GridLength.Auto);
            Put(head, Text(question.Word.English, 38, null, true), 0, 0);
            Put(head, Sound(question.Word), 0, 1);
            pairCard.Children.Add(head);
            var arrow = Text("↓", 22, Theme("Violet"), true);
            arrow.Margin = new Thickness(0, 4, 0, 4);
            pairCard.Children.Add(arrow);
            pairCard.Children.Add(Text(question.BlitzShown.Russian, 28, Accent("yellow"), true));
            var pairBox = Card(pairCard, 18);
            pairBox.Background = Color("#A6100F1E");
            stack.Children.Add(pairBox);

            var buttons = new UniformGrid { Columns = 2, Margin = new Thickness(-5, 14, -5, 0) };
            var yesBtn = Button("✓  Верно  [1 / ←]", () => RespondBlitz(true, false), "Action");
            var noBtn = Button("✕  Неверно  [2 / →]", () => RespondBlitz(false, false), "Action");
            yesBtn.Margin = new Thickness(5, 0, 5, 0);
            noBtn.Margin = new Thickness(5, 0, 5, 0);
            yesBtn.MinHeight = 52;
            noBtn.MinHeight = 52;
            yesBtn.FontSize = 17;
            noBtn.FontSize = 17;
            yesBtn.IsEnabled = !quiz.Correct.HasValue;
            noBtn.IsEnabled = !quiz.Correct.HasValue;
            if (!quiz.Correct.HasValue)
            {
                yesBtn.Background = Color("#92142B22");
                yesBtn.BorderBrush = Color("#489270");
                noBtn.Background = Color("#92301725");
                noBtn.BorderBrush = Color("#8E4E68");
            }
            else
            {
                if (question.BlitzIsTrue) { yesBtn.Background = Color("#19372B"); yesBtn.BorderBrush = Color("#5AA482"); }
                else { noBtn.Background = Color("#19372B"); noBtn.BorderBrush = Color("#5AA482"); }
            }
            buttons.Children.Add(yesBtn);
            buttons.Children.Add(noBtn);
            stack.Children.Add(buttons);

            Control toFocus = null;
            AppendQuizFeedback(stack, question, ref toFocus);
            body.Children.Add(Card(stack, 22));

            if (!quiz.Correct.HasValue)
            {
                const double totalSeconds = 8.0;
                var started = DateTime.UtcNow;
                var activeQuiz = quiz;
                int activeIndex = quiz.Index;
                blitzTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
                blitzTimer.Tick += (s, e) =>
                {
                    if (currentPage != "quiz" || quiz != activeQuiz || quiz.Index != activeIndex || quiz.Correct.HasValue)
                    {
                        StopBlitzTimer();
                        return;
                    }
                    double elapsed = (DateTime.UtcNow - started).TotalSeconds;
                    double remaining = Math.Max(0, totalSeconds - elapsed);
                    double ratio = remaining / totalSeconds;
                    fillCol.Width = Star(Math.Max(0.0001, ratio));
                    emptyCol.Width = Star(Math.Max(0.0001, 1 - ratio));
                    timeLabel.Text = remaining.ToString("0.0") + " с";
                    if (ratio < 0.3) timerFill.Background = Color("#E57A96");
                    else if (ratio < 0.55) timerFill.Background = Accent("yellow");
                    if (remaining <= 0)
                    {
                        StopBlitzTimer();
                        RespondBlitz(false, true);
                    }
                };
                blitzTimer.Start();
            }

            if (focusMain)
            {
                if (toFocus != null) Focus(toFocus);
                else FocusPage();
            }
        }

        private void RespondBlitz(bool saidTrue, bool timedOut)
        {
            StopBlitzTimer();
            if (quiz == null || !quiz.RespondTrueFalse(saidTrue, timedOut, progress)) return;
            RenderQuiz(true);
        }

        private void AppendQuizFeedback(StackPanel stack, Question question, ref Control toFocus)
        {
            if (!quiz.Correct.HasValue) return;
            bool correct = quiz.Correct.Value;
            string meaning = question.Word.English + " — " + question.Word.Russian;
            string headline;
            string detail;
            Brush feedbackBg;
            string hintSuffix = quiz.LastHintsUsed > 0 ? " · с подсказкой" : "";
            if (!correct)
            {
                headline = quiz.TimedOut ? "Время вышло" : "Правильный ответ";
                detail = question.Format == Mode.SentenceBuilder ? question.Example : meaning;
                feedbackBg = Color("#361926");
            }
            else if (quiz.Match == AnswerMatch.Close)
            {
                headline = "Почти точно (небольшая опечатка) · +" + PointsText(quiz.LastPoints) + hintSuffix;
                detail = "Точное написание: " + meaning;
                feedbackBg = Color("#2A2615");
            }
            else if (quiz.Match == AnswerMatch.Equivalent)
            {
                headline = "Правильно · +" + PointsText(quiz.LastPoints) + hintSuffix;
                detail = "Засчитано · в словаре: " + meaning;
                feedbackBg = Color("#153026");
            }
            else
            {
                string streakNote = quiz.Streak >= 3 && quiz.LastHintsUsed == 0 ? " · Серия x" + quiz.Streak : "";
                headline = "Правильно · +" + PointsText(quiz.LastPoints) + streakNote + hintSuffix;
                detail = question.Format == Mode.SentenceBuilder ? question.Example : meaning;
                feedbackBg = Color("#153026");
            }

            var fbContent = Stack(Text(headline, 16, null, true), Caption(detail, 3));
            if (question.Format != Mode.SentenceBuilder)
                fbContent.Children.Add(Caption("Пример: " + question.Word.Example, 4));
            var audioRow = Row(Sound(question.Word), question.Linked
                ? Button("Озвучить пример", () => voice.SpeakText(question.Example), "Action", "volume")
                : ExampleSound(question.Word));
            audioRow.Margin = new Thickness(0, 8, 0, 0);
            ((FrameworkElement)audioRow.Children[0]).Margin = new Thickness(0, 0, 6, 0);
            fbContent.Children.Add(audioRow);

            var feedback = Card(fbContent, 12);
            feedback.Background = feedbackBg;
            feedback.Margin = new Thickness(0, 13, 0, 0);
            stack.Children.Add(feedback);
            var next = Button(quiz.Index + 1 == quiz.Questions.Length ? "Показать результат" : "Следующий вопрос",
                AdvanceQuiz, "Primary");
            next.IsDefault = true;
            stack.Children.Add(Actions(next));
            toFocus = next;
        }

        private void AdvanceQuiz()
        {
            voice.Stop();
            ResetQuestionUiState();
            quiz.Next();
            RenderQuiz(true);
        }

        private Button AnswerOption(Question question, Word word, int position, bool english)
        {
            string label = english ? word.English : word.Russian;
            var option = Button("", () => Respond(word, null), "Action");
            option.Margin = new Thickness(4, 4, 4, 4);
            option.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            option.Padding = new Thickness(9);
            option.IsEnabled = !quiz.Correct.HasValue;
            var number = Text((position + 1).ToString(), 13, Theme("Muted"), true);
            number.HorizontalAlignment = HorizontalAlignment.Center;
            number.VerticalAlignment = VerticalAlignment.Center;
            var key = new Border
            {
                Width = 24, Height = 24, CornerRadius = new CornerRadius(5),
                BorderBrush = Color("#363856"), BorderThickness = new Thickness(1), Child = number
            };
            var row = Columns(GridLength.Auto, new GridLength(8), Star());
            Put(row, key, 0, 0);
            var name = Text(label, 15, null, true);
            name.VerticalAlignment = VerticalAlignment.Center;
            Put(row, name, 0, 2);
            option.Content = row;
            string status = "";
            if (quiz.Correct.HasValue && word == question.Word)
            {
                status = ", правильный вариант";
                option.Background = Color("#19372B");
                option.BorderBrush = Color("#5AA482");
            }
            else if (quiz.Correct.HasValue && word == quiz.Picked)
            {
                status = ", ошибочный вариант";
                option.Background = Color("#481F31");
                option.BorderBrush = Color("#9C5470");
            }
            AutomationProperties.SetName(option, (position + 1) + ", " + label + status);
            return option;
        }

        private void Respond(Word chosen, string written)
        {
            int hintsUsed = writtenHintCount + builderHintCount;
            if (!quiz.Respond(chosen, written, progress, hintsUsed))
            {
                if (written != null) ShowNotice("Введи английское слово, чтобы проверить ответ.");
                return;
            }
            RenderQuiz(true);
        }

        private void ShowQuizResult(bool focusMain)
        {
            if (quiz.IsLevelExam)
            {
                ShowLevelExamResult(focusMain);
                return;
            }
            var heading = Text("Тренировка завершена", 24, null, true);
            heading.Margin = new Thickness(0, 7, 0, 0);
            string streakInfo = quiz.BestStreak >= 2 ? " · Лучшая серия: " + quiz.BestStreak : "";
            var results = Stack(Badge("trophy", "mint"), heading,
                Caption("Правильных ответов: " + quiz.Score + " из " + quiz.Questions.Length + " · +" + PointsText(quiz.Points) + streakInfo));
            Button next;
            if (quiz.Mistakes.Count > 0)
            {
                var mistakes = Text("Слова для повторения", 16, Theme("Violet"), true);
                mistakes.Margin = new Thickness(0, 10, 0, 0);
                results.Children.Add(mistakes);
                foreach (var word in quiz.Mistakes) results.Children.Add(Caption(word.English + " — " + word.Russian, 3));
                var retryMode = quiz.Mode == Mode.Matching && quiz.Mistakes.Count < 2 ? Mode.Review : quiz.Mode;
                next = Button("Повторить ошибки", () => OpenQuiz(retryMode, quiz.Topic, quiz.Mistakes.ToArray()), "Primary", "repeat");
            }
            else
            {
                if (quiz.Mode == Mode.Review && PracticeWords().All(word => progress.Status(word) != WordStatus.Due))
                    next = Button("Смешанная контрольная", () => OpenQuiz(Mode.Mixed), "Primary", "bolt");
                else
                    next = Button("Ещё тренировка", () => OpenQuiz(quiz.Mode, quiz.Topic), "Primary", "repeat");
            }
            results.Children.Add(Actions(next, Button("К тренировкам", ShowPractice)));
            body.Children.Add(Card(results, 22));
            if (focusMain) Focus(next);
        }

        private void ShowLevelExamResult(bool focusMain)
        {
            string levelId = quiz.ExamLevelId;
            var nextLevel = CourseLevel.Next(levelId);
            int bonus = quiz.FinalizeExamIfPassed(progress);
            UpdateHeader();
            string streakInfo = quiz.BestStreak >= 2 ? " · Лучшая серия: " + quiz.BestStreak : "";
            int totalPoints = quiz.Points + bonus;
            string bonusInfo = bonus > 0 ? " (включая +" + PointsText(bonus) + " за сдачу экзамена)" : "";

            var levelWords = catalog.Words.Where(w => w.Topic.Level == levelId).ToArray();
            string mastery = "Закреплено среди проверенных слов: " + quiz.Questions.Count(q => progress.IsMastered(q.Word)) +
                " из " + quiz.Questions.Length + ". Всего на " + levelId + ": " + levelWords.Count(progress.IsMastered) + " из " + levelWords.Length + ".";
            if (quiz.ExamPassed)
            {
                var heading = Text("Итоговая контрольная " + levelId + " сдана!", 26, Theme("Mint"), true);
                heading.Margin = new Thickness(0, 8, 0, 0);
                var results = Stack(Badge("trophy", "mint", 48), heading,
                    Caption("Результат: " + quiz.Score + " из " + quiz.Questions.Length + " (" + quiz.ScorePercent + "%) · +" + PointsText(totalPoints) + bonusInfo + streakInfo), Caption(mastery));
                string congrats = nextLevel != null
                    ? "Отличная работа! Весь материал уровня " + levelId + " успешно повторен. Теперь открыт переход на уровень " + nextLevel.Id + " («" + nextLevel.Title + "»)."
                    : "Потрясающе! Ты прошёл все темы и сдал финальную контрольную максимального уровня C2!";
                var congratsText = Text(congrats, 15, Theme("Ink"));
                congratsText.Margin = new Thickness(0, 10, 0, 0);
                results.Children.Add(congratsText);

                if (quiz.Mistakes.Count > 0)
                {
                    var mistakes = Text("Слова, на которые стоит обратить внимание", 15, Theme("Violet"), true);
                    mistakes.Margin = new Thickness(0, 12, 0, 0);
                    results.Children.Add(mistakes);
                    foreach (var word in quiz.Mistakes) results.Children.Add(Caption(word.English + " — " + word.Russian, 3));
                }

                Button primary;
                if (nextLevel != null)
                    primary = Button("Перейти на уровень " + nextLevel.Id, () => AdvanceToNextLevel(levelId), "Primary", "play");
                else
                    primary = Button("Смотреть награды", ShowProgress, "Primary", "trophy");

                var actionList = new List<UIElement> { primary };
                if (quiz.Mistakes.Count > 0)
                {
                    var wrongWords = quiz.Mistakes.ToArray();
                    actionList.Add(Button("Повторить ошибки", () => OpenQuiz(Mode.Review, null, wrongWords, ShowOverview, "К обзору"), "Action", "repeat"));
                }
                actionList.Add(Button("К обзору", ShowOverview));
                results.Children.Add(WrapActions(actionList.ToArray()));
                var card = Card(results, 24);
                card.Background = Color("#98122820");
                card.BorderBrush = Color("#4B9C7A");
                body.Children.Add(card);
                if (focusMain) Focus(primary);
                return;
            }

            var failHeading = Text("Итоговая контрольная пока не сдана", 25, Accent("peach"), true);
            failHeading.Margin = new Thickness(0, 8, 0, 0);
            string failNote = "Результат: " + quiz.Score + " из " + quiz.Questions.Length + " (" + quiz.ScorePercent + "%). " +
                "Для зачёта и открытия перехода" + (nextLevel != null ? " на уровень " + nextLevel.Id : "") +
                " нужно минимум " + quiz.ExamPassRequired + " из " + quiz.Questions.Length + " (" + Quiz.ExamPassPercent + "%).";
            var failStack = Stack(Badge("repeat", "peach", 48), failHeading, Caption(failNote), Caption(mastery));
            if (quiz.Mistakes.Count > 0)
            {
                var mistakes = Text("Ошибки в контрольной", 16, Theme("Violet"), true);
                mistakes.Margin = new Thickness(0, 12, 0, 0);
                failStack.Children.Add(mistakes);
                foreach (var word in quiz.Mistakes) failStack.Children.Add(Caption(word.English + " — " + word.Russian, 3));
            }
            var retryExam = Button("Пересдать контрольную", () => ShowLevelExamIntro(levelId, ShowOverview), "Primary", "repeat");
            var failActions = new List<UIElement> { retryExam };
            if (quiz.Mistakes.Count > 0)
            {
                var wrongWords = quiz.Mistakes.ToArray();
                failActions.Add(Button("Повторить ошибки", () => OpenQuiz(Mode.Review, null, wrongWords, () => ShowLevelExamIntro(levelId, ShowOverview), "К контрольной"), "Action", "bolt"));
            }
            failActions.Add(Button("К обзору", ShowOverview));
            failStack.Children.Add(WrapActions(failActions.ToArray()));
            var failCard = Card(failStack, 24);
            body.Children.Add(failCard);
            if (focusMain) Focus(retryExam);
        }

        private void HandleQuizKeys(object sender, KeyEventArgs args)
        {
            if (currentPage != "quiz" || quiz == null || quiz.Current == null ||
                args.IsRepeat || Keyboard.Modifiers != ModifierKeys.None || Keyboard.FocusedElement is TextBox) return;

            var question = quiz.Current;
            if (quiz.Correct.HasValue) return;

            if (question.Format == Mode.TrueFalse)
            {
                if (args.Key == Key.D1 || args.Key == Key.NumPad1 || args.Key == Key.Left || args.Key == Key.Y)
                {
                    args.Handled = true;
                    RespondBlitz(true, false);
                }
                else if (args.Key == Key.D2 || args.Key == Key.NumPad2 || args.Key == Key.Right || args.Key == Key.N)
                {
                    args.Handled = true;
                    RespondBlitz(false, false);
                }
                return;
            }

            if (question.Format == Mode.SentenceBuilder)
            {
                if (args.Key == Key.Back && builderPicked.Count > 0)
                {
                    args.Handled = true;
                    builderPicked.RemoveAt(builderPicked.Count - 1);
                    RenderQuiz(false);
                    return;
                }
                if (args.Key == Key.Enter && builderPicked.Count > 0)
                {
                    args.Handled = true;
                    SubmitBuilder(question, true);
                    return;
                }
                return;
            }

            if (question.Format == Mode.Scramble)
            {
                if (args.Key == Key.Back && builderPicked.Count > 0)
                {
                    args.Handled = true;
                    builderPicked.RemoveAt(builderPicked.Count - 1);
                    RenderQuiz(false);
                    return;
                }
                if (args.Key == Key.Enter && builderPicked.Count > 0)
                {
                    bool multiWord = question.Word.English.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length >= 3;
                    args.Handled = true;
                    SubmitBuilder(question, multiWord);
                    return;
                }
                if (args.Key >= Key.A && args.Key <= Key.Z)
                {
                    string letter = ((char)('a' + (args.Key - Key.A))).ToString();
                    for (int i = 0; i < question.ScrambleTokens.Length; i++)
                    {
                        if (!builderPicked.Contains(i) && string.Equals(question.ScrambleTokens[i], letter, StringComparison.OrdinalIgnoreCase))
                        {
                            args.Handled = true;
                            builderPicked.Add(i);
                            RenderQuiz(false);
                            return;
                        }
                    }
                }
                return;
            }

            if (answerOptions.Length == 0) return;
            int position = -1;
            if (args.Key >= Key.D1 && args.Key <= Key.D4) position = args.Key - Key.D1;
            if (args.Key >= Key.NumPad1 && args.Key <= Key.NumPad4) position = args.Key - Key.NumPad1;
            if (position < 0 || position >= answerOptions.Length) return;
            args.Handled = true;
            Respond(quiz.Current.Options[position], null);
        }
    }
}
