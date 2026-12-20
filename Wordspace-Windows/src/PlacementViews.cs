using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Wordspace
{
    internal sealed partial class MainWindow
    {
        private PlacementSession placement;
        private Button[] placementOptions = new Button[0];
        private Button placementNext;
        private int placementChoice = -1;
        private readonly List<int> placementOrder = new List<int>();

        private void ShowPlacementIntro()
        {
            Page("placement-intro", 1030);
            var hero = Columns(Star(1.28), Star());
            hero.Height = 336;
            hero.ClipToBounds = true;
            Put(hero, SpaceArtwork(), 0, 1);

            var label = Text("ВХОДНОЙ ТЕСТ", 13, Theme("Violet"), true);
            var title = Text("Узнай свой уровень английского", 37, null, true);
            title.Margin = new Thickness(0, 10, 0, 0);
            var description = Caption("Послушай диалоги, собери фразы и прочитай короткие тексты. По твоим ответам Wordspace подберёт уроки.", 12);
            description.MaxWidth = 390;
            description.HorizontalAlignment = HorizontalAlignment.Left;
            bool resume = placement != null && placement.Result == null;
            var start = Button(resume ? "Продолжить тест" : "Начать тест", () =>
            {
                if (!resume) placement = new PlacementSession(random);
                RenderPlacement();
            }, "Primary", "play");
            start.HorizontalAlignment = HorizontalAlignment.Left;
            var actions = Actions(start);
            var copy = Stack(label, title, description, actions);
            copy.VerticalAlignment = VerticalAlignment.Center;
            copy.Margin = new Thickness(25, 16, 8, 16);
            Put(hero, copy, 0, 0);
            body.Children.Add(new Border
            {
                Background = Theme("WindowGlass"), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(20), Child = hero
            });

            var facts = Card(Stack(Text("По нарастающей: от A1 до C2", 19, null, true), Caption(
                progress.Level == null ? "От 5 до 30 заданий. Начинаем с самых простых вопросов и постепенно повышаем сложность — тест остановится, как только точно определит твой уровень." :
                "От 5 до 30 заданий по нарастающей сложности. Если пройти тест заново, Wordspace обновит твой уровень, а изученные слова и очки сохранятся.", 5)), 17);
            facts.Margin = new Thickness(0, 13, 0, 0);
            body.Children.Add(facts);
            var formats = new UniformGrid { Columns = 3, Margin = new Thickness(-4, 8, -4, 0) };
            formats.Children.Add(FormatTile("headset", "blue", "Аудирование", "Улови деталь на слух."));
            formats.Children.Add(FormatTile("pencil", "mint", "Сборка фраз", "Собери предложение из слов."));
            formats.Children.Add(FormatTile("message", "pink", "Диалоги", "Подбери реплику к ситуации."));
            body.Children.Add(formats);
            if (progress.Level != null)
            {
                var lastMistakes = progress.Data.Placement != null ? progress.Data.Placement.Mistakes : null;
                if (lastMistakes != null && lastMistakes.Length > 0)
                    body.Children.Add(Actions(
                        Button("К моему маршруту", ShowOverview, "Action"),
                        Button("Ошибки прошлого теста · " + lastMistakes.Length, () => ShowPlacementResult(progress.Data.Placement), "Action")));
                else
                    body.Children.Add(Actions(Button("К моему маршруту", ShowOverview, "Action")));
            }
        }

        private static Border FormatTile(string icon, string theme, string title, string description)
        {
            var info = Columns(GridLength.Auto, new GridLength(10), Star());
            Put(info, Badge(icon, theme, 34), 0, 0);
            Put(info, Stack(Text(title, 15, null, true), Caption(description, 3)), 0, 2);
            var tile = Card(info, 12);
            tile.Margin = new Thickness(4);
            return tile;
        }

        private void RenderPlacement()
        {
            if (placement.Result != null)
            {
                progress.RecordPlacement(placement.Result);
                topicSearch = "";
                ShowPlacementResult(placement.Result);
                return;
            }

            Page("placement", 870);
            placementChoice = -1;
            placementOrder.Clear();
            var question = placement.Current;
            var back = Button("К началу теста", ShowPlacementIntro, "Nav", "back");
            back.Margin = new Thickness(-9, -3, 0, 6);
            back.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(back);

            var heading = Columns(Star(), GridLength.Auto);
            Put(heading, Text("Входной тест", 26, null, true), 0, 0);
            var step = Text("Ступень " + placement.CurrentLevel + " · Задание " + (placement.QuestionInStage + 1) + " из " + placement.QuestionsPerStage, 15, Theme("Violet"), true);
            step.VerticalAlignment = VerticalAlignment.Center;
            Put(heading, step, 0, 1);
            body.Children.Add(heading);
            var meter = PlacementMeter();
            meter.Margin = new Thickness(0, 10, 0, 15);
            body.Children.Add(meter);

            var levelMeta = CourseLevel.Find(placement.CurrentLevel);
            var levelChip = new Border
            {
                Background = Tint(levelMeta.Theme), BorderBrush = Accent(levelMeta.Theme), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10), Padding = new Thickness(9, 4, 9, 4),
                Child = Text("Уровень " + placement.CurrentLevel, 13, Accent(levelMeta.Theme), true),
                Margin = new Thickness(0, 0, 8, 0)
            };
            var skill = Text(question.Skill, 14, Theme("Violet"), true);
            var skillChip = new Border
            {
                Background = Tint("violet"), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10), Padding = new Thickness(9, 4, 9, 4), Child = skill,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            var chips = Row(levelChip, skillChip);
            var prompt = Text(question.Prompt, 24, null, true);
            prompt.Margin = new Thickness(0, 8, 0, 13);
            var content = Stack(chips);
            if (question.Context != null)
            {
                var context = Text(question.Context, 18);
                context.Margin = new Thickness(0, 6, 0, 0);
                var example = new Border
                {
                    Background = Theme("GlassPill"), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(13), Padding = new Thickness(12), Child = context,
                    Margin = new Thickness(0, 10, 0, 6)
                };
                content.Children.Add(example);
            }
            content.Children.Add(prompt);

            placementNext = Button("Далее", () =>
            {
                if (question.Tokens == null) AdvancePlacement(placementChoice);
                else if (currentPage == "placement" && placement.Current == question)
                {
                    placement.AnswerOrder(placementOrder.ToArray());
                    RenderPlacement();
                }
            }, "Primary");
            placementNext.IsEnabled = false;
            placementNext.IsDefault = true;
            if (question.Audio != null) content.Children.Add(PlacementAudio(question));
            if (question.Tokens != null)
            {
                placementOptions = new Button[0];
                content.Children.Add(PlacementSentence());
            }
            else
            {
                var grid = new UniformGrid { Columns = 2, Margin = new Thickness(-4, 0, -4, 0) };
                placementOptions = placement.Choices.Select((answer, position) => PlacementOption(answer, position)).ToArray();
                foreach (var option in placementOptions) grid.Children.Add(option);
                content.Children.Add(grid);
                if (question.Audio == null) FocusPage();
            }
            var skip = Button("Не знаю", () => AdvancePlacement(-1), "Action");
            var controls = Actions(placementNext, skip);
            controls.HorizontalAlignment = HorizontalAlignment.Right;
            content.Children.Add(controls);
            var panel = Card(content, 22);
            panel.Background = Theme("AssessmentGlass");
            body.Children.Add(panel);
        }

        private Border PlacementMeter()
        {
            double progressRatio = placement.Answered / (double)placement.Total;
            double previousRatio = Math.Max(0, placement.Answered - 1) / (double)placement.Total;
            var track = new Grid { ClipToBounds = true };
            var scale = new ScaleTransform(progressRatio, 1);
            var fill = new Border
            {
                Background = new LinearGradientBrush(((SolidColorBrush)Theme("Mint")).Color,
                    ((SolidColorBrush)Theme("Violet")).Color, 0),
                CornerRadius = new CornerRadius(5), RenderTransform = scale
            };
            track.Children.Add(fill);
            if (SystemParameters.ClientAreaAnimation && placement.Answered > 0)
                fill.Loaded += (sender, args) => scale.BeginAnimation(ScaleTransform.ScaleXProperty,
                    Ease(previousRatio, progressRatio, 360));
            var border = new Border { Height = 9, Background = Color("#40405A"), CornerRadius = new CornerRadius(5), Child = track };
            AutomationProperties.SetName(border, "Заданий пройдено: " + placement.Answered);
            return border;
        }

        private Border PlacementAudio(PlacementQuestion question)
        {
            int[] heights = { 11, 19, 25, 16, 29, 22, 12, 24, 15, 20, 10 };
            var scales = heights.Select(height => new ScaleTransform(1, 1)).ToArray();
            var waveform = Row();
            for (int i = 0; i < heights.Length; i++)
                waveform.Children.Add(new Border
                {
                    Width = 3, Height = heights[i], CornerRadius = new CornerRadius(2), Background = Theme("Violet"),
                    VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 2, 0),
                    RenderTransform = scales[i], RenderTransformOrigin = new Point(.5, .5)
                });
            waveform.VerticalAlignment = VerticalAlignment.Center;
            var play = Button("Послушать запись", () =>
            {
                var duration = voice.PlayPlacement(question.Audio);
                if (!SystemParameters.ClientAreaAnimation || duration == TimeSpan.Zero) return;
                for (int i = 0; i < scales.Length; i++)
                {
                    var pulse = Ease(.59, 1.18, 230 + i % 4 * 39);
                    pulse.AutoReverse = true;
                    pulse.RepeatBehavior = new RepeatBehavior(duration);
                    scales[i].BeginAnimation(ScaleTransform.ScaleYProperty, pulse);
                }
            }, "Primary", "volume");
            Focus(play);
            var line = Columns(GridLength.Auto, new GridLength(14), Star());
            Put(line, play, 0, 0);
            Put(line, waveform, 0, 2);
            var audio = Card(line, 11);
            audio.Background = Theme("GlassPill");
            audio.Margin = new Thickness(0, 0, 0, 9);
            return audio;
        }

        private StackPanel PlacementSentence()
        {
            var phrase = new WrapPanel { MinHeight = 46 };
            var bank = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            Action refresh = null;
            refresh = () =>
            {
                phrase.Children.Clear();
                bank.Children.Clear();
                foreach (int i in placementOrder)
                {
                    int slot = i;
                    phrase.Children.Add(WordToken(placement.Choices[slot], () => { placementOrder.Remove(slot); refresh(); }, true));
                }
                if (placementOrder.Count == 0)
                {
                    var hint = Caption("Здесь появится твоя фраза", 0);
                    hint.Margin = new Thickness(7, 10, 7, 0);
                    phrase.Children.Add(hint);
                }
                for (int i = 0; i < placement.Choices.Length; i++)
                {
                    int slot = i;
                    if (placementOrder.Contains(slot)) continue;
                    bank.Children.Add(WordToken(placement.Choices[slot], () => { placementOrder.Add(slot); refresh(); }, false));
                }
                placementNext.IsEnabled = placementOrder.Count == placement.Choices.Length;
                if (placementNext.IsEnabled) placementNext.Focus();
            };
            refresh();
            var phraseCard = Card(phrase, 8);
            phraseCard.Background = Theme("GlassPill");
            var clear = Button("Очистить фразу", () => { placementOrder.Clear(); refresh(); }, "Nav");
            clear.HorizontalAlignment = HorizontalAlignment.Left;
            return Stack(phraseCard, bank, clear);
        }

        private static Button WordToken(string word, Action click, bool remove)
        {
            var button = Button(word, click);
            button.Margin = new Thickness(4);
            button.MinHeight = 35;
            button.Padding = new Thickness(10, 5, 10, 5);
            if (remove) button.Background = Theme("GlassPill");
            AutomationProperties.SetName(button, (remove ? "Убрать: " : "Добавить: ") + word);
            return button;
        }

        private Button PlacementOption(string answer, int position)
        {
            var button = Button("", () => SelectPlacementOption(position));
            button.Margin = new Thickness(4);
            button.Padding = new Thickness(10);
            button.MinHeight = 48;
            button.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            var row = Columns(new GridLength(29), Star());
            var number = Text((position + 1).ToString(), 13, Theme("Violet"), true);
            number.VerticalAlignment = VerticalAlignment.Center;
            Put(row, number, 0, 0);
            Put(row, Text(answer, 15, null, true), 0, 1);
            button.Content = row;
            AutomationProperties.SetName(button, answer);
            return button;
        }

        private void SelectPlacementOption(int selected)
        {
            placementChoice = selected;
            for (int position = 0; position < placementOptions.Length; position++)
            {
                var button = placementOptions[position];
                button.Background = Theme(position == selected ? "GlassPill" : "Field");
                button.BorderBrush = Theme(position == selected ? "Violet" : "Border");
                AutomationProperties.SetItemStatus(button, position == selected ? "Выбранный ответ" : "");
            }
            placementNext.IsEnabled = true;
            placementNext.Focus();
            if (SystemParameters.ClientAreaAnimation)
                placementOptions[selected].BeginAnimation(OpacityProperty, Ease(.75, 1, 160));
        }

        private void AdvancePlacement(int index)
        {
            if (currentPage != "placement") return;
            placement.Answer(index);
            RenderPlacement();
        }

        private void HandlePlacementKeys(object sender, KeyEventArgs args)
        {
            if (currentPage != "placement" || placementOptions.Length == 0 || args.IsRepeat || Keyboard.Modifiers != ModifierKeys.None) return;
            int position;
            if (args.Key >= Key.D1 && args.Key <= Key.D4) position = args.Key - Key.D1;
            else if (args.Key >= Key.NumPad1 && args.Key <= Key.NumPad4) position = args.Key - Key.NumPad1;
            else return;
            if (position < 0 || position >= placementOptions.Length) return;
            args.Handled = true;
            SelectPlacementOption(position);
        }

        private void ShowPlacementResult(PlacementResult result)
        {
            Page("placement-result", 870);
            var level = CourseLevel.Find(result.Level);
            var mistakes = result.Mistakes ?? new PlacementMistake[0];
            var mistakesHeader = Text("Ошибки в тесте · " + mistakes.Length, 20, null, true);
            var chip = new Border
            {
                Background = Tint(level.Theme), BorderBrush = Accent(level.Theme), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(13), Padding = new Thickness(15, 5, 15, 5),
                HorizontalAlignment = HorizontalAlignment.Left, Child = Text(level.Id, 35, Accent(level.Theme), true)
            };
            var heading = Text("Твой уровень по результатам теста", 29, null, true);
            heading.Margin = new Thickness(0, 10, 0, 0);
            var start = Button("Начать занятия · " + level.Id, () =>
            {
                ShowOverview();
                if (!progress.Data.GuideCompleted) ShowAstronautGuide(0);
            }, "Primary", "play");
            var summaryActions = mistakes.Length > 0
                ? Actions(start, Button("Посмотреть ошибки · " + mistakes.Length, () => mistakesHeader.BringIntoView(), "Action"))
                : Actions(start);
            var summary = Card(Stack(chip, heading, Text(level.Title, 20, Accent(level.Theme), true),
                Caption("Тебе открыты уроки, тренировки и диалоги уровня " + level.Id + ".", 8),
                summaryActions), 24);
            summary.Background = Theme("AssessmentGlass");
            body.Children.Add(summary);
            Focus(start);

            var skillTitle = Text("По типам заданий", 20, null, true);
            skillTitle.Margin = new Thickness(0, 13, 0, 8);
            body.Children.Add(skillTitle);
            var skills = new UniformGrid { Columns = 3, Margin = new Thickness(-4, 0, -4, 0) };
            foreach (var skill in result.Skills)
            {
                var bar = Meter(skill.Correct, skill.Total, Accent(level.Theme), skill.Name);
                bar.Margin = new Thickness(0, 8, 0, 0);
                var item = Card(Stack(Text(skill.Name, 15, null, true), Caption(skill.Correct + " из " + skill.Total, 3), bar), 12);
                item.Margin = new Thickness(4);
                skills.Children.Add(item);
            }
            body.Children.Add(skills);

            if (mistakes.Length == 0)
            {
                var clean = Card(Stack(Text("Ошибок нет", 19, Theme("Mint"), true),
                    Caption("Ты ответил правильно на все задания теста.", 4)), 16);
                clean.Background = Color("#244238");
                clean.BorderBrush = Color("#4C8267");
                clean.Margin = new Thickness(0, 16, 0, 0);
                body.Children.Add(clean);
                return;
            }

            mistakesHeader.Margin = new Thickness(0, 18, 0, 2);
            body.Children.Add(mistakesHeader);
            body.Children.Add(Caption("Разбор заданий, в которых были ошибки. Снизу каждого задания показан правильный ответ.", 2));
            for (int index = 0; index < mistakes.Length; index++)
                body.Children.Add(PlacementMistakeCard(mistakes[index], index + 1, mistakes.Length));
        }

        private Border PlacementMistakeCard(PlacementMistake mistake, int number, int total)
        {
            var levelMeta = CourseLevel.Find(mistake.Level) ?? CourseLevel.All[0];
            var levelChip = new Border
            {
                Background = Tint(levelMeta.Theme), BorderBrush = Accent(levelMeta.Theme), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9), Padding = new Thickness(8, 3, 8, 3),
                Child = Text(levelMeta.Id, 12, Accent(levelMeta.Theme), true),
                Margin = new Thickness(0, 0, 7, 0)
            };
            var skillChip = new Border
            {
                Background = Tint("violet"), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9), Padding = new Thickness(8, 3, 8, 3),
                Child = Text(mistake.Skill ?? "Задание", 12, Theme("Violet"), true)
            };
            var top = Columns(Star(), GridLength.Auto);
            Put(top, Row(levelChip, skillChip), 0, 0);
            var indexLabel = Text("Ошибка " + number + " из " + total, 13, Theme("Muted"));
            indexLabel.VerticalAlignment = VerticalAlignment.Center;
            Put(top, indexLabel, 0, 1);

            var content = Stack(top);
            if (!string.IsNullOrEmpty(mistake.Context))
            {
                var contextBox = new Border
                {
                    Background = Theme("GlassPill"), BorderBrush = Theme("Border"), BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(12), Padding = new Thickness(10),
                    Child = Text(mistake.Context, 15),
                    Margin = new Thickness(0, 10, 0, 0)
                };
                content.Children.Add(contextBox);
            }

            var prompt = Text(mistake.Prompt ?? "", 18, null, true);
            prompt.Margin = new Thickness(0, 10, 0, 0);
            content.Children.Add(prompt);

            if (!string.IsNullOrEmpty(mistake.Audio))
            {
                string clip = mistake.Audio;
                var replay = Button("Послушать запись", () => voice.PlayPlacement(clip), "Action", "volume");
                replay.HorizontalAlignment = HorizontalAlignment.Left;
                replay.Margin = new Thickness(0, 10, 0, 0);
                replay.MinHeight = 35;
                replay.Padding = new Thickness(10, 5, 10, 5);
                content.Children.Add(replay);
            }

            string userText = string.IsNullOrEmpty(mistake.UserAnswer) ? "Не знаю (пропущено)" : mistake.UserAnswer;
            var wrongBox = new Border
            {
                Background = Color("#482E3C"), BorderBrush = Color("#7A4C63"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(0, 12, 0, 0),
                Child = Stack(Text("ТВОЙ ОТВЕТ", 11, Color("#F3B6D2"), true),
                    Text(userText, 15, Theme("Ink")))
            };
            content.Children.Add(wrongBox);

            var rightBox = new Border
            {
                Background = Color("#244238"), BorderBrush = Color("#5A9B7B"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(0, 8, 0, 0),
                Child = Stack(Text("ПРАВИЛЬНЫЙ ОТВЕТ", 11, Theme("Mint"), true),
                    Text(mistake.CorrectAnswer ?? "", 16, Theme("Ink"), true))
            };
            content.Children.Add(rightBox);

            var card = Card(content, 16);
            card.Margin = new Thickness(0, 10, 0, 0);
            return card;
        }
    }
}
