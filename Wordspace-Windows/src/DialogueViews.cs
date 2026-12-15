using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Wordspace
{
    internal sealed partial class MainWindow
    {
        private readonly DialogueEngine dialogueEngine = new DialogueEngine();
        private Scenario conversation;
        private readonly List<DialogueTurn> turns = new List<DialogueTurn>();
        private CancellationTokenSource pendingTurn;
        private void ShowDialogues()
        {
            Page("dialogue", 990);
            dialogueEngine.Prewarm();
            PageTitle("Диалоги с ИИ · " + StudyLevel.Id, "Переписывайся по-английски в коротких ситуациях. Встроенный ИИ-собеседник ответит в роли, проверит грамматику и оценит каждую реплику.");
            body.Children.Add(LevelSwitcher(ShowDialogues));

            var cards = new UniformGrid { Columns = 2, Margin = new Thickness(-5, 10, -5, 0) };
            foreach (var scene in Scenario.All.Where(item => item.Level == StudyLevel.Id))
            {
                var button = Button("", () => StartConversation(scene), "Tile");
                button.Margin = new Thickness(5);
                button.MinHeight = 147;
                var header = Columns(Star(), GridLength.Auto);
                Put(header, Badge(scene.Icon, scene.Theme, 38), 0, 0);
                Put(header, Text(scene.Level + "  ·  3 реплики", 13, Accent(scene.Theme), true), 0, 1);
                var title = Text(scene.Title, 20, null, true);
                title.Margin = new Thickness(0, 9, 0, 0);
                button.Content = Stack(header, title, Caption(scene.Situation, 4));
                AutomationProperties.SetName(button, "Диалог: " + scene.Title);
                cards.Children.Add(button);
            }
            body.Children.Add(cards);
            body.Children.Add(Caption(dialogueEngine.HasLocalModel
                ? "Встроенный ИИ + локальная нейросеть готовы к работе прямо на твоём компьютере."
                : "Встроенный ИИ работает мгновенно и офлайн — ничего дополнительно скачивать не нужно.", 12));
        }

        private void StartConversation(Scenario scene)
        {
            conversation = scene;
            turns.Clear();
            ShowConversation();
        }

        private void ShowConversation(string draft = "", string error = "")
        {
            Page("conversation", 790);
            SessionHeading(conversation.Title, "К диалогам", ShowDialogues, turns.Count, conversation.Questions.Length);
            var feed = Stack();
            body.Children.Add(feed);
            for (int step = 0; step < turns.Count; step++)
            {
                var turn = turns[step];
                feed.Children.Add(ChatBubble("Собеседник", conversation.Questions[step], "violet", false,
                    conversation.QuestionTranslations[step]));
                feed.Children.Add(ChatBubble("Ты", turn.Answer, "mint", true));
                var capturedTurn = turn;
                feed.Children.Add(ChatBubble("Собеседник", turn.Evaluation.Reply, "violet", false,
                    turn.ReplyTranslation, () => capturedTurn.ReplyTranslation, t => capturedTurn.ReplyTranslation = t));
                var grade = Caption(turn.Evaluation.Feedback + "  ·  " + turn.Evaluation.Score + "/3  ·  +" + PointsText(turn.Points), 0);
                var feedback = Card(grade, 10);
                feedback.Margin = new Thickness(0, 2, 0, 9);
                feed.Children.Add(feedback);
            }

            if (turns.Count == conversation.Questions.Length)
            {
                body.Children.Add(Card(Stack(Text("Диалог завершён", 22, null, true),
                    Caption("Оценка: " + turns.Sum(turn => turn.Evaluation.Score) + " из " + turns.Count * 3 +
                        " · +" + PointsText(turns.Sum(turn => turn.Points))),
                    Actions(Button("Выбрать другой диалог", ShowDialogues, "Primary"), Button("Мои награды", ShowProgress)))));
                return;
            }

            feed.Children.Add(ChatBubble("Собеседник", conversation.Questions[turns.Count], "violet", false,
                conversation.QuestionTranslations[turns.Count]));
            var helper = Caption(conversation.Goals[turns.Count], 0);
            helper.Margin = new Thickness(4, 0, 4, 10);
            if (error.Length > 0) body.Children.Add(ChatBubble("Попробуй ещё раз", error, "peach", false));
            var input = new TextBox { Text = draft, MaxLength = 400, MaxHeight = 114,
                Style = (Style)Application.Current.FindResource("ChatInput") };
            AutomationProperties.SetName(input, "Реплика по-английски");
            input.CaretIndex = input.Text.Length;
            SpellCheck.SetIsEnabled(input, false);
            var button = Button("Отправить", () => { }, "Primary");
            button.Height = 46;
            button.VerticalAlignment = VerticalAlignment.Bottom;
            button.IsDefault = true;
            var form = Columns(Star(), new GridLength(8), GridLength.Auto);
            Put(form, input, 0, 0);
            Put(form, button, 0, 2);
            var status = Caption("", 6);
            AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
            var compose = Card(Stack(helper, form, status), 14);
            compose.Background = Theme("WindowGlass");
            compose.CornerRadius = new CornerRadius(26);
            compose.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(compose);
            button.Click += async (sender, args) =>
            {
                string answer = input.Text.Trim();
                if (answer.Length == 0) { status.Text = "Введи ответ по-английски."; return; }
                if (pendingTurn != null) return;
                input.IsReadOnly = true;
                button.IsEnabled = false;
                status.Text = dialogueEngine.HasLocalModel
                    ? "ИИ готовит ответ…"
                    : "Встроенный ИИ проверяет ответ…";
                var scene = conversation;
                var token = new CancellationTokenSource();
                pendingTurn = token;
                try
                {
                    var previous = turns.LastOrDefault();
                    var reply = await dialogueEngine.Evaluate(scene, turns.Count, answer, token.Token,
                        previous == null ? null : previous.Answer.Substring(0, Math.Min(150, previous.Answer.Length)));
                    if (token.IsCancellationRequested || currentPage != "conversation" || conversation != scene) return;
                    int points = progress.ScoreDialogue(CourseLevel.Find(scene.Level), reply.Score);
                    turns.Add(new DialogueTurn { Answer = answer, Evaluation = reply, ReplyTranslation = reply.ReplyTranslation, Points = points });
                    ShowConversation();
                }
                catch (Exception failure)
                {
                    if (!(failure is IOException || failure is HttpRequestException || failure is TimeoutException ||
                        failure is OperationCanceledException || failure is InvalidOperationException ||
                        failure is ArgumentException || failure is Win32Exception)) throw;
                    if (!token.IsCancellationRequested && currentPage == "conversation" && conversation == scene)
                        ShowConversation(answer, "Ответ ИИ пока не получен. Нажми «Отправить», чтобы попробовать снова.");
                }
                finally
                {
                    if (pendingTurn == token) pendingTurn = null;
                    token.Dispose();
                }
            };
            Focus(input);
            form.Loaded += (sender, args) => form.BringIntoView();
        }

        private Border ChatBubble(string speaker, string message, string theme, bool learner,
            string staticTranslation = null, Func<string> getCachedTranslation = null, Action<string> setCachedTranslation = null)
        {
            var line = Text(message, 17);
            line.Margin = new Thickness(0, 4, 0, 0);
            var content = Stack(Text(speaker, 12, Accent(theme), true), line);

            if (!learner && (staticTranslation != null || setCachedTranslation != null))
            {
                var translationText = Text(staticTranslation ?? "", 14, Theme("Mint"));
                var translationBox = new Border
                {
                    BorderBrush = Theme("Mint"),
                    BorderThickness = new Thickness(2, 0, 0, 0),
                    Padding = new Thickness(10, 3, 0, 3),
                    Margin = new Thickness(0, 8, 0, 0),
                    Visibility = Visibility.Collapsed,
                    Child = translationText
                };
                content.Children.Add(translationBox);

                bool shown = false;
                bool loading = false;
                var translateBtn = Button("Перевод", () => { }, "Pill", "globe");
                translateBtn.HorizontalAlignment = HorizontalAlignment.Left;
                translateBtn.Margin = new Thickness(0, 9, 0, 0);
                translateBtn.Padding = new Thickness(10, 4, 10, 4);
                translateBtn.MinHeight = 30;
                translateBtn.ToolTip = "Показать перевод фразы на русский";

                Action<string> setBtnLabel = label =>
                {
                    var mark = Glyph("globe", shown ? Theme("Mint") : Theme("Muted"), 14);
                    mark.Margin = new Thickness(0, 0, 6, 0);
                    var txt = Text(label, 12, shown ? Theme("Mint") : Theme("Muted"), true);
                    txt.VerticalAlignment = VerticalAlignment.Center;
                    translateBtn.Content = Row(mark, txt);
                    AutomationProperties.SetName(translateBtn, label);
                };
                setBtnLabel("Перевод");

                translateBtn.Click += async (s, e) =>
                {
                    if (loading) return;
                    if (shown)
                    {
                        shown = false;
                        translationBox.Visibility = Visibility.Collapsed;
                        setBtnLabel("Перевод");
                        return;
                    }
                    string ready = staticTranslation ?? (getCachedTranslation != null ? getCachedTranslation() : null);
                    if (!string.IsNullOrEmpty(ready))
                    {
                        translationText.Text = ready;
                        translationBox.Visibility = Visibility.Visible;
                        shown = true;
                        setBtnLabel("Скрыть перевод");
                        return;
                    }
                    loading = true;
                    setBtnLabel("Переводим…");
                    try
                    {
                        using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(25)))
                        {
                            string translated = await dialogueEngine.TranslateToRussian(message, cts.Token);
                            if (setCachedTranslation != null) setCachedTranslation(translated);
                            translationText.Text = translated;
                            translationBox.Visibility = Visibility.Visible;
                            shown = true;
                            setBtnLabel("Скрыть перевод");
                        }
                    }
                    catch (Exception)
                    {
                        translationText.Text = "Не удалось перевести фразу сейчас. Попробуй ещё раз.";
                        translationBox.Visibility = Visibility.Visible;
                        shown = true;
                        setBtnLabel("Скрыть перевод");
                    }
                    finally { loading = false; }
                };

                var listenBtn = Button("Озвучить", () => voice.SpeakText(message), "Pill", "volume");
                listenBtn.Margin = new Thickness(6, 9, 0, 0);
                listenBtn.Padding = new Thickness(10, 4, 10, 4);
                listenBtn.MinHeight = 30;
                listenBtn.ToolTip = "Прослушать фразу";
                var listenMark = Glyph("volume", Theme("Muted"), 14);
                listenMark.Margin = new Thickness(0, 0, 6, 0);
                var listenTxt = Text("Озвучить", 12, Theme("Muted"), true);
                listenTxt.VerticalAlignment = VerticalAlignment.Center;
                listenBtn.Content = Row(listenMark, listenTxt);

                content.Children.Add(Row(translateBtn, listenBtn));
            }

            var bubble = Card(content, 15);
            bubble.CornerRadius = learner ? new CornerRadius(24, 24, 8, 24) : new CornerRadius(24, 24, 24, 8);
            bubble.Background = Tint(theme);
            bubble.MaxWidth = 580;
            bubble.HorizontalAlignment = learner ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            bubble.Margin = new Thickness(learner ? 34 : 0, 0, learner ? 0 : 34, 10);
            return bubble;
        }
    }
}
