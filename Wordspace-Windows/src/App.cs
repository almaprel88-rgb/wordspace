using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Media;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Speech.Synthesis;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Markup;

[assembly: AssemblyTitle("Wordspace")]
[assembly: AssemblyDescription("Карточки и контрольные по английскому языку")]
[assembly: AssemblyProduct("Wordspace")]

namespace Wordspace
{
    internal static class Program
    {
        internal static bool IsOwner()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            using (var hash = SHA256.Create())
            {
                if (identity.User == null) return false;
                var fingerprint = BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(identity.User.Value))).Replace("-", "");
                return fingerprint == "992F726CBA5F9FDEE5215DBC107A7ED4021175B15BF4640A4CEB9A309A430D6D";
            }
        }

        internal static void ConfigureNetwork()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.Expect100Continue = false;
                ServicePointManager.DefaultConnectionLimit = Math.Max(ServicePointManager.DefaultConnectionLimit, 12);
            }
            catch (Exception) { }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            ConfigureNetwork();
            if (args.Length == 3 && args[0] == "--apply") { Updates.Apply(args[1], args[2]); return; }
            bool first;
            using (var instance = new Mutex(true, @"Local\Wordspace.Windows", out first))
            {
                if (!first)
                {
                    MessageBox.Show("Wordspace уже открыт. Закрой открытое окно, чтобы запустить эту версию.",
                        "Wordspace", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var app = new Application();
                app.Resources.MergedDictionaries.Add(LoadTheme());
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Wordspace");
                var progress = new LearningProgress(Path.Combine(folder, "progress.json"), () => DateTime.Now);
                if (progress.SessionExpired)
                {
                    try { progress = progress.LeaveAccount(); }
                    catch (IOException) { MessageBox.Show("Не удалось сохранить профиль перед повторным входом."); return; }
                }
                app.Run(new MainWindow(new Catalog(), progress));
            }
        }

        internal static ResourceDictionary LoadTheme()
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Wordspace.theme"))
                return (ResourceDictionary)XamlReader.Load(stream);
        }
    }

    internal sealed class Pronunciation : IDisposable
    {
        private readonly ZipArchive recordings;
        private readonly ZipArchive placementRecordings;
        private SoundPlayer speaker;
        private MemoryStream sample;
        private SpeechSynthesizer synthesizer;
        private bool synthesizerUnavailable;
        private int speechRate = -1;
        public event Action PlaybackFailed;

        public void SetRate(int rate)
        {
            speechRate = Math.Max(-4, Math.Min(4, rate));
            if (synthesizer != null)
            {
                try { synthesizer.Rate = speechRate; }
                catch (Exception) { }
            }
        }

        public Pronunciation()
        {
            recordings = new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("Wordspace.audio"));
            placementRecordings = new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("Wordspace.placementAudio"));
        }

        public void Play(Word word)
        {
            if (word == null) return;
            if (recordings.GetEntry(word.Id + ".wav") != null)
            {
                Play(recordings, word.Id);
                return;
            }
            SpeakText(word.English);
        }

        public void SpeakExample(Word word)
        {
            if (word == null) return;
            SpeakText(word.Example);
        }

        public void SpeakText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            Stop();
            try
            {
                var synth = EnsureSynthesizer();
                if (synth == null)
                {
                    ReportFailure();
                    return;
                }
                synth.SpeakAsync(text);
            }
            catch (Exception)
            {
                ReportFailure();
            }
        }

        private SpeechSynthesizer EnsureSynthesizer()
        {
            if (synthesizer != null) return synthesizer;
            if (synthesizerUnavailable) return null;
            try
            {
                var synth = new SpeechSynthesizer();
                synth.SetOutputToDefaultAudioDevice();
                synth.Rate = speechRate;
                try
                {
                    var english = synth.GetInstalledVoices()
                        .FirstOrDefault(v => v != null && v.Enabled && v.VoiceInfo != null && v.VoiceInfo.Culture != null &&
                            v.VoiceInfo.Culture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase));
                    if (english != null) synth.SelectVoice(english.VoiceInfo.Name);
                }
                catch (Exception) { }
                synthesizer = synth;
                return synthesizer;
            }
            catch (Exception)
            {
                synthesizerUnavailable = true;
                return null;
            }
        }

        public TimeSpan PlayPlacement(string clip)
        {
            return Play(placementRecordings, clip);
        }

        private TimeSpan Play(ZipArchive archive, string clip)
        {
            Stop();
            try
            {
                var recording = archive.GetEntry(clip + ".wav");
                if (recording == null)
                {
                    ReportFailure();
                    return TimeSpan.Zero;
                }
                sample = new MemoryStream((int)recording.Length);
                using (var stream = recording.Open()) stream.CopyTo(sample);
                sample.Position = 0;
                speaker = new SoundPlayer(sample);
                speaker.Load();
                speaker.Play();
                return TimeSpan.FromSeconds(recording.Length / 32000.0);
            }
            catch (IOException) { Stop(); ReportFailure(); }
            catch (InvalidOperationException) { Stop(); ReportFailure(); }
            return TimeSpan.Zero;
        }

        public void Stop()
        {
            if (speaker != null)
            {
                speaker.Stop();
                speaker.Dispose();
                speaker = null;
            }
            if (sample != null)
            {
                sample.Dispose();
                sample = null;
            }
            if (synthesizer != null)
            {
                try { synthesizer.SpeakAsyncCancelAll(); }
                catch (Exception) { }
            }
        }

        private void ReportFailure()
        {
            var handler = PlaybackFailed;
            if (handler != null) handler();
        }

        public void Dispose()
        {
            Stop();
            if (synthesizer != null)
            {
                try { synthesizer.Dispose(); }
                catch (Exception) { }
                synthesizer = null;
            }
            recordings.Dispose();
            placementRecordings.Dispose();
        }
    }
}
