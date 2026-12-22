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
        public bool verified { get; set; }
        public bool ok { get; set; }
        public bool requiresAccount { get; set; }
        public int cappedAt { get; set; }
    }

    internal sealed partial class RankingClient
    {
        public async Task<AccountReply> Account(string mode, object data, string token = null, TimeSpan? timeout = null)
        {
            bool idempotent = mode != "register" && mode != "link";
            var response = await ServerTransport.SendAsync(
                HttpMethod.Post, "api/account/" + mode, json.Serialize(data), token,
                timeout ?? TimeSpan.FromSeconds(20), idempotent).ConfigureAwait(false);
            AccountReply result = null;
            if (!string.IsNullOrWhiteSpace(response.Body))
            {
                try { result = json.Deserialize<AccountReply>(response.Body); }
                catch (ArgumentException) { result = null; }
            }
            if (result != null && !string.IsNullOrEmpty(result.error)) return result;
            if (!response.IsSuccessStatusCode) throw new HttpRequestException("HTTP " + (int)response.StatusCode);
            if (mode == "avatar" && (result == null || result.collection == null)) throw new InvalidDataException();
            if (mode != "avatar" && mode != "logout" && mode != "send_code" && mode != "verify_email" &&
                (result == null || !Regex.IsMatch(result.playerId ?? "", "^[a-f0-9]{32}$") ||
                !Regex.IsMatch(result.token ?? "", "^[a-f0-9]{64}$") || string.IsNullOrEmpty(result.name)))
                throw new InvalidDataException();
            return result;
        }

        public async Task<CloudProgressEnvelope> GetCloudProgressAsync(string bearerToken)
        {
            var reply = await ServerTransport.SendAsync(
                HttpMethod.Get, "api/progress", null, bearerToken, TimeSpan.FromSeconds(10), true).ConfigureAwait(false);
            if (!reply.IsSuccessStatusCode || string.IsNullOrWhiteSpace(reply.Body)) return null;
            try { return json.Deserialize<CloudProgressEnvelope>(reply.Body); }
            catch (ArgumentException) { return null; }
        }

        public async Task<CloudProgressEnvelope> PutCloudProgressAsync(string bearerToken, int baseRevision, CloudProgressDto payload)
        {
            string body = json.Serialize(new { baseRevision = baseRevision, progress = payload });
            var reply = await ServerTransport.SendAsync(
                HttpMethod.Put, "api/progress", body, bearerToken, TimeSpan.FromSeconds(12), true).ConfigureAwait(false);
            if (!reply.IsSuccessStatusCode || string.IsNullOrWhiteSpace(reply.Body)) return null;
            try { return json.Deserialize<CloudProgressEnvelope>(reply.Body); }
            catch (ArgumentException) { return null; }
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
            active.Data.EmailVerified = result.verified;
            active.Data.Wallet = result.collection ?? new TrophyWallet();
            active.Data.NicknameChanges = Math.Max(active.Data.NicknameChanges, active.Data.Wallet.renames);
            active.Data.RankingId = result.playerId;
            active.Data.RankingName = result.name;
            active.Data.RankingToken = result.token;
            active.Data.SessionExpires = result.expires;
            active.Data.Points = Math.Max(active.Data.Points, result.points);
            if (active.Data.Placement == null && result.level != "A1" && CourseLevel.Find(result.level) != null)
                active.Data.Placement = new PlacementResult { Level = result.level };
            active.Save(false);
            if (!active.Saved) throw new IOException();
            return active;
        }

        public void ClearExpiredSession()
        {
            Data.RankingToken = null;
            Data.EncryptedRankingToken = null;
            Data.AccountEmail = null;
            Data.EmailVerified = false;
            Data.SessionExpires = 0;
            Save();
        }

        public LearningProgress LeaveAccount()
        {
            var local = new LearningProgress(ProfileFile(Data.RankingId), clock);
            local.Data = json.Deserialize<ProgressData>(json.Serialize(Data));
            local.Data.RankingToken = null;
            local.Data.EncryptedRankingToken = null;
            local.Data.AccountEmail = null;
            local.Data.EmailVerified = false;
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
        private async Task BootstrapCloudProgressAsync(LearningProgress target, string token, bool pushLocalFirst)
        {
            if (target == null || string.IsNullOrEmpty(token)) return;
            try
            {
                if (pushLocalFirst || target.HasAnyStudyData())
                {
                    var pushed = await rankingClient.PutCloudProgressAsync(token, 0, target.BuildCloudProgressDto());
                    if (pushed != null && pushed.progress != null)
                        target.ApplyCloudProgress(pushed.progress, pushed.revision);
                    return;
                }
                var pulled = await rankingClient.GetCloudProgressAsync(token);
                if (pulled != null && pulled.revision > 0 && pulled.progress != null)
                    target.ApplyCloudProgress(pulled.progress, pulled.revision);
            }
            catch (Exception) { /* Offline login still works and syncs later. */ }
        }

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
            settingsButton.IsEnabled = false;
            profileButton.IsEnabled = false;
            var view = Page("nickname", 560);
            view.Children.Add(Caption("Сохраняем профиль на этом устройстве…"));
            try
            {
                try { await rankingClient.Account("logout", new { }, progress.Data.RankingToken, TimeSpan.FromSeconds(4)); }
                catch (Exception) { /* Local sign-out must also work offline. */ }
                var next = progress.LeaveAccount();
                if (IsLoaded) SwitchProfile(next);
            }
            catch (IOException)
            {
                settingsButton.IsEnabled = true;
                profileButton.IsEnabled = true;
                ShowSettings();
                ShowNotice("Не удалось сохранить профиль на устройстве.");
            }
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
                case "mail_unavailable": return "Отправка писем сейчас не настроена на сервере (нужен SMTP).";
                case "bad_code": return "Неверный или просроченный 6-значный код.";
                case "score_rate_limit": return "Слишком резкий скачок очков — синхронизация приостановлена.";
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
            var status = Text(Program.SessionExpiredOnStartup ? "Срок сессии истёк — войди в аккаунт заново." : "", 14, Accent("peach"));
            Program.SessionExpiredOnStartup = false;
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
                Control target = chooseName ? (Control)alias : email;
                if (target.IsLoaded) target.Focus();
                else Focus(target);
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
                string cleanedName = CleanNickname(alias.Text);
                if (create && !IsValidNickname(cleanedName)) { status.Text = AccountMessage("invalid_name"); return; }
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
                        new { email = address, password = password.Password, name = cleanedName, playerId = link ? progress.Data.RankingId : null },
                        link ? progress.Data.RankingToken : null);
                    if (body != view || !IsLoaded) return;
                    if (reply.error != null)
                    {
                        if (create && (reply.error == "unavailable" || reply.error == "invalid_email" || reply.error == "invalid_password")) step(false);
                        status.Text = AccountMessage(reply.error);
                        return;
                    }
                    var next = progress.EnterAccount(reply, address, link);
                    await BootstrapCloudProgressAsync(next, reply.token, link);
                    if (!IsLoaded) return;
                    SwitchProfile(next);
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
            var desc = link ? "Сохраним ник «" + progress.Data.RankingName + "», очки, слова и уроки в облаке."
                : create ? "Сначала укажи почту и пароль, затем выбери ник. При наличии SMTP придёт код подтверждения."
                : "Ник, очки, слова и пройденные уроки загрузятся из облака на это устройство.";
            var privacyLink = Button("Политика конфиденциальности", ShowPrivacy, "Nav");
            privacyLink.HorizontalAlignment = HorizontalAlignment.Left;
            privacyLink.Margin = new Thickness(-8, 6, 0, 0);
            var buttons = (!link && !create)
                ? WrapActions(submit, alternate, Button("Забыли пароль?", () => ShowPasswordReset(email.Text.Trim()), "Action"), offline)
                : WrapActions(submit, alternate, offline);
            view.Children.Add(Card(Stack(Text(title, 28, null, true), Caption(desc, 8), credentials, nick, status,
                buttons, privacyLink), 26));
            Focus(email);
        }

        private void ShowPasswordReset(string prefillEmail = "")
        {
            var view = Page("nickname", 590);
            var email = new TextBox { Text = prefillEmail ?? "", MaxLength = 254, FontSize = 17 };
            var code = new TextBox { MaxLength = 6, FontSize = 17 };
            var pass = new PasswordBox { MaxLength = 128, FontSize = 17, Padding = new Thickness(10) };
            var repeat = new PasswordBox { MaxLength = 128, FontSize = 17, Padding = new Thickness(10) };
            foreach (var box in new[] { pass, repeat })
            {
                box.Background = Theme("SurfaceElevated");
                box.Foreground = Theme("Ink");
                box.BorderBrush = Theme("Border");
                box.CaretBrush = Theme("Ink");
            }
            var step2 = Stack(Field("Код из письма (6 цифр)", code), Field("Новый пароль · от 12 символов", pass), Field("Повтори новый пароль", repeat));
            step2.Visibility = Visibility.Collapsed;
            var status = Text("", 14, Accent("peach"));
            var submit = Button("Отправить код", () => { }, "Primary");
            submit.IsDefault = true;
            var resend = Button("Отправить повторно", () => { }, "Action");
            resend.Visibility = Visibility.Collapsed;
            var back = Button("Назад ко входу", () => ShowAccount("login"));
            bool sent = false;
            resend.Click += async (s, e) =>
            {
                string address = email.Text.Trim().ToLowerInvariant();
                submit.IsEnabled = resend.IsEnabled = back.IsEnabled = false;
                status.Text = "Отправляем код повторно…";
                try
                {
                    var r = await rankingClient.Account("send_code", new { email = address, purpose = "reset" });
                    if (body != view || !IsLoaded) return;
                    status.Text = r.error != null ? AccountMessage(r.error) : "Если почта зарегистрирована, новый код отправлен.";
                }
                catch (Exception) { status.Text = AccountMessage(null); }
                finally { submit.IsEnabled = resend.IsEnabled = back.IsEnabled = true; }
            };
            submit.Click += async (s, e) =>
            {
                string address = email.Text.Trim().ToLowerInvariant();
                if (!Regex.IsMatch(address, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { status.Text = AccountMessage("invalid_email"); return; }
                submit.IsEnabled = resend.IsEnabled = back.IsEnabled = false;
                status.Text = "Подключаемся…";
                try
                {
                    if (!sent)
                    {
                        var r = await rankingClient.Account("send_code", new { email = address, purpose = "reset" });
                        if (body != view || !IsLoaded) return;
                        if (r.error != null) { status.Text = AccountMessage(r.error); return; }
                        sent = true;
                        email.IsReadOnly = true;
                        step2.Visibility = Visibility.Visible;
                        resend.Visibility = Visibility.Visible;
                        submit.Content = "Сменить пароль";
                        status.Text = "Если почта зарегистрирована, код отправлен.";
                        code.Focus();
                    }
                    else
                    {
                        if (!Regex.IsMatch(code.Text.Trim(), @"^\d{6}$")) { status.Text = AccountMessage("bad_code"); return; }
                        if (pass.Password.Length < 12) { status.Text = AccountMessage("invalid_password"); return; }
                        if (pass.Password != repeat.Password) { status.Text = "Пароли не совпадают."; return; }
                        var r = await rankingClient.Account("reset_password", new { email = address, code = code.Text.Trim(), newPassword = pass.Password });
                        if (body != view || !IsLoaded) return;
                        if (r.error != null) { status.Text = AccountMessage(r.error); return; }
                        var next = progress.EnterAccount(r, address, false);
                        await BootstrapCloudProgressAsync(next, r.token, false);
                        if (!IsLoaded) return;
                        SwitchProfile(next);
                    }
                }
                catch (IOException) { status.Text = "Не удалось сохранить профиль на устройстве."; }
                catch (Exception) { status.Text = AccountMessage(null); }
                finally { submit.IsEnabled = resend.IsEnabled = back.IsEnabled = true; }
            };
            view.Children.Add(Card(Stack(Text("Сброс пароля", 28, null, true),
                Caption("Укажи почту аккаунта — отправим 6-значный код для задания нового пароля.", 8),
                Field("Электронная почта", email), step2, status, WrapActions(submit, resend, back)), 26));
            Focus(email);
        }

        private void ShowEmailVerify()
        {
            if (string.IsNullOrEmpty(progress.Data.AccountEmail)) { ShowAccount("link"); return; }
            var view = Page("nickname", 590);
            var code = new TextBox { MaxLength = 6, FontSize = 17 };
            var codeField = Field("Код из письма (6 цифр)", code);
            codeField.Visibility = Visibility.Collapsed;
            var status = Text("", 14, Accent("peach"));
            var submit = Button("Отправить код", () => { }, "Primary");
            submit.IsDefault = true;
            var resend = Button("Отправить повторно", () => { }, "Action");
            resend.Visibility = Visibility.Collapsed;
            var back = Button("Назад в Настройки", ShowSettings);
            bool sent = false;
            resend.Click += async (s, e) =>
            {
                submit.IsEnabled = resend.IsEnabled = back.IsEnabled = false;
                status.Text = "Отправляем код повторно…";
                try
                {
                    var r = await rankingClient.Account("send_code", new { email = progress.Data.AccountEmail, purpose = "verify" });
                    if (body != view || !IsLoaded) return;
                    status.Text = r.error != null ? AccountMessage(r.error) : "Новый код отправлен на " + progress.Data.AccountEmail + ".";
                }
                catch (Exception) { status.Text = AccountMessage(null); }
                finally { submit.IsEnabled = resend.IsEnabled = back.IsEnabled = true; }
            };
            submit.Click += async (s, e) =>
            {
                submit.IsEnabled = resend.IsEnabled = back.IsEnabled = false;
                status.Text = "Подключаемся…";
                try
                {
                    if (!sent)
                    {
                        var r = await rankingClient.Account("send_code", new { email = progress.Data.AccountEmail, purpose = "verify" });
                        if (body != view || !IsLoaded) return;
                        if (r.error != null) { status.Text = AccountMessage(r.error); return; }
                        sent = true;
                        codeField.Visibility = Visibility.Visible;
                        resend.Visibility = Visibility.Visible;
                        submit.Content = "Подтвердить почту";
                        status.Text = "Код отправлен на " + progress.Data.AccountEmail + ".";
                        code.Focus();
                    }
                    else
                    {
                        if (!Regex.IsMatch(code.Text.Trim(), @"^\d{6}$")) { status.Text = AccountMessage("bad_code"); return; }
                        var r = await rankingClient.Account("verify_email", new { email = progress.Data.AccountEmail, code = code.Text.Trim() });
                        if (body != view || !IsLoaded) return;
                        if (r.error != null) { status.Text = AccountMessage(r.error); return; }
                        progress.Data.EmailVerified = true;
                        progress.SetGuideCompleted(progress.Data.GuideCompleted);
                        ShowSettings();
                        ShowNotice("Почта подтверждена!");
                    }
                }
                catch (Exception) { status.Text = AccountMessage(null); }
                finally { submit.IsEnabled = resend.IsEnabled = back.IsEnabled = true; }
            };
            view.Children.Add(Card(Stack(Text("Подтверждение почты", 28, null, true),
                Caption("Отправим 6-значный код на " + progress.Data.AccountEmail + ".", 8),
                codeField, status, WrapActions(submit, resend, back)), 26));
        }

        private void ShowPrivacy()
        {
            Page("nickname", 640);
            var back = Button("Назад", () =>
            {
                if (string.IsNullOrEmpty(progress.Data.RankingName)) ShowAccount();
                else ShowSettings();
            }, "Nav", "back");
            back.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(Card(Stack(back, Text("Политика конфиденциальности", 26, null, true),
                Caption("• Аккаунт: электронная почта, хэш пароля (scrypt), игровой ник, уровень, очки и аватарка хранятся на сервере для синхронизации.", 8),
                Caption("• Безопасность на устройстве: токен сессии шифруется средствами Windows (DPAPI) и не сохраняется в открытом виде.", 6),
                Caption("• Прогресс: изученные слова, ошибки, избранное и тема оформления хранятся локально на вашем компьютере.", 6)), 26));
        }
    }
}
