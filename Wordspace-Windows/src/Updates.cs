using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Wordspace
{
    internal enum UpdateStatus
    {
        UpToDate,
        Ready,
        NetworkError,
        WriteError
    }

    internal sealed class UpdateCheckResult
    {
        public UpdateStatus Status { get; set; }
        public string Version { get; set; }
    }

    internal static class Updates
    {
        internal const string Site = "https://wordspace.185-70-184-64.sslip.io/windows";
        internal const string GitHubReleases = "https://github.com/almaprel88-rgb/wordspace/releases/latest/download";
        private const string PublicKey = "<RSAKeyValue><Modulus>w9vmpXdNvP7L71oqSC8+iYbk2TYtPEw3l47/KUrRRZA6bOPxu6YIcbmPUEi9+XgzgvQRY1BsOPYxC/PAYvWXdcbwhvmxveJF20JK1q4x2Nfka7dM5BYW92atdoRZOCpu7ULgPT/UgtsumzOqDmt2bGKVWvcas9J5gp3z50WKphu9RWcl68dmxZ73r55I4l1oVir6Q1LLc5lRul03IHKv6wY2qSyMTOLrlQpH30O5vnfoHWV6k6RWVBaUfUpPYZ1CkY4sde3B4qc0zuoX/dpsWRQRa2brrKgsuj77LratNfow0RE0DIENL0FrsspiuvAnhvHwv2E2LdxutctfJiG4CPAl3eszqHx0rocYHlhXoIqB1zAh6MeET4qg1akg4DtYzJmcmtRl7CEDN54m8ottvkQIlRZDRO3gctpqvCO4EoszDHBl4whaM/pxqzSoPy9jWbrpglOdvoRGPQ5H//WKZG4kDCVUGif7ROdvVkzBd9b/qrHm5I2F0Bws7t5yP89p</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private static readonly string Cache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Wordspace", "updates");
        private static readonly string ManifestFile = Path.Combine(Cache, "ready.json");
        internal static Version Current { get { return Assembly.GetExecutingAssembly().GetName().Version; } }

        static Updates()
        {
            Program.ConfigureNetwork();
        }

        public sealed class Release
        {
            public string version { get; set; }
            public int size { get; set; }
            public string hash { get; set; }
            public string signature { get; set; }
        }

        private sealed class Mirror
        {
            public string ManifestUrl;
            public Func<Release, string> BinaryUrl;
            public bool AllowRedirect;
        }

        private static readonly Mirror[] Mirrors =
        {
            new Mirror
            {
                ManifestUrl = Site + "/release.json",
                BinaryUrl = r => Site + "/files/" + r.hash,
                AllowRedirect = false
            },
            new Mirror
            {
                ManifestUrl = GitHubReleases + "/release.json",
                BinaryUrl = r => "https://github.com/almaprel88-rgb/wordspace/releases/download/v" + r.version + "/Wordspace.exe",
                AllowRedirect = true
            }
        };

        private static bool TryVerifyManifest(string json, out Release release, out bool isNewer)
        {
            release = null;
            isNewer = false;
            if (string.IsNullOrWhiteSpace(json) || json.TrimStart()[0] != '{') return false;
            var r = new JavaScriptSerializer().Deserialize<Release>(json);
            Version v;
            if (r == null || !Version.TryParse(r.version, out v) ||
                r.size <= 0 || r.size > 64 * 1024 * 1024 ||
                !Regex.IsMatch(r.hash ?? "", @"\A[a-f0-9]{64}\z") ||
                string.IsNullOrEmpty(r.signature)) return false;
            using (var rsa = new RSACryptoServiceProvider(new CspParameters(24)))
            {
                rsa.PersistKeyInCsp = false;
                rsa.FromXmlString(PublicKey);
                var payload = Encoding.UTF8.GetBytes(r.version + "\n" + r.size.ToString(CultureInfo.InvariantCulture) + "\n" + r.hash);
                if (!rsa.VerifyData(payload, "SHA256", Convert.FromBase64String(r.signature))) return false;
            }
            release = r;
            isNewer = v > Current;
            return true;
        }

        private static Release Verify(string json)
        {
            Release r;
            bool isNewer;
            return TryVerifyManifest(json, out r, out isNewer) && isNewer ? r : null;
        }

        private static bool Matches(string path, Release r)
        {
            if (!File.Exists(path)) return false;
            using (var stream = File.OpenRead(path))
            using (var hash = SHA256.Create())
            {
                if (stream.Length != r.size || BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant() != r.hash) return false;
            }
            var name = AssemblyName.GetAssemblyName(path);
            Version expected;
            return name.Name == "Wordspace" && Version.TryParse(r.version, out expected) && name.Version == expected;
        }

        private static string FileFor(Release r) { return Path.Combine(Cache, r.hash + ".exe"); }

        private static bool Recoverable(Exception e)
        {
            return e is IOException || e is UnauthorizedAccessException || e is HttpRequestException ||
                e is OperationCanceledException || e is CryptographicException || e is ArgumentException ||
                e is FormatException || e is InvalidOperationException || e is Win32Exception || e is BadImageFormatException;
        }

        private static HttpClient CreateClient(bool allowRedirect, TimeSpan timeout, bool useProxy = true)
        {
            var handler = new HttpClientHandler { AllowAutoRedirect = allowRedirect, UseProxy = useProxy };
            var client = new HttpClient(handler) { Timeout = timeout };
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Wordspace/" + Current.ToString(3));
            return client;
        }

        private static async Task<string> FetchManifestAsync(Mirror mirror)
        {
            if (mirror.ManifestUrl.StartsWith(ServerTransport.BaseUrl, StringComparison.OrdinalIgnoreCase))
            {
                string rel = mirror.ManifestUrl.Substring(ServerTransport.BaseUrl.Length);
                var reply = await ServerTransport.SendAsync(HttpMethod.Get, rel, null, null, TimeSpan.FromSeconds(10)).ConfigureAwait(false);
                if (!reply.IsSuccessStatusCode) throw new HttpRequestException("HTTP " + (int)reply.StatusCode);
                return reply.Body;
            }
            Exception last = null;
            foreach (bool useProxy in new[] { true, false })
            {
                try
                {
                    using (var client = CreateClient(mirror.AllowRedirect, TimeSpan.FromSeconds(mirror.AllowRedirect ? 10 : 6), useProxy))
                    {
                        client.MaxResponseContentBufferSize = 64 * 1024;
                        return await client.GetStringAsync(mirror.ManifestUrl).ConfigureAwait(false);
                    }
                }
                catch (Exception e)
                {
                    if (!Recoverable(e)) throw;
                    last = e;
                }
            }
            throw last ?? new HttpRequestException("Failed to fetch manifest.");
        }

        private static async Task DownloadBinaryAsync(Mirror mirror, Release release, string temp)
        {
            string url = mirror.BinaryUrl(release);
            if (url.StartsWith(ServerTransport.BaseUrl, StringComparison.OrdinalIgnoreCase))
            {
                string rel = url.Substring(ServerTransport.BaseUrl.Length);
                await ServerTransport.DownloadToFileAsync(rel, temp, release.size, TimeSpan.FromMinutes(4)).ConfigureAwait(false);
                return;
            }
            Exception last = null;
            foreach (bool useProxy in new[] { true, false })
            {
                try
                {
                    using (var client = CreateClient(mirror.AllowRedirect, TimeSpan.FromMinutes(4), useProxy))
                    using (var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                    using (var stream = await response.EnsureSuccessStatusCode().Content.ReadAsStreamAsync().ConfigureAwait(false))
                    {
                        var finalUri = response.RequestMessage != null ? response.RequestMessage.RequestUri : null;
                        if (finalUri != null && !string.Equals(finalUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                            throw new HttpRequestException("Insecure redirect blocked.");
                        using (var file = File.Create(temp))
                        {
                            var buffer = new byte[81920];
                            int n;
                            while ((n = await stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0)
                            {
                                if (file.Length + n > release.size) throw new IOException("Oversize binary.");
                                await file.WriteAsync(buffer, 0, n).ConfigureAwait(false);
                            }
                        }
                    }
                    return;
                }
                catch (Exception e)
                {
                    if (!Recoverable(e)) throw;
                    last = e;
                    TryDelete(temp);
                }
            }
            throw last ?? new HttpRequestException("Failed to download binary.");
        }

        internal static bool CanOverwriteCurrent()
        {
            string probe = null;
            try
            {
                string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (string.IsNullOrEmpty(dir)) return false;
                probe = Path.Combine(dir, ".wordspace-probe-" + Guid.NewGuid().ToString("N") + ".tmp");
                File.WriteAllText(probe, "");
                return true;
            }
            catch (Exception) { return false; }
            finally { if (probe != null) TryDelete(probe); }
        }

        internal static async Task<UpdateCheckResult> CheckAndDownload()
        {
            bool anyValidManifest = false;
            Release bestRelease = null;
            string bestJson = null;
            Mirror bestMirror = null;
            Version bestVersion = Current;

            foreach (var mirror in Mirrors)
            {
                try
                {
                    var json = await FetchManifestAsync(mirror).ConfigureAwait(false);
                    Release r;
                    bool isNewer;
                    if (!TryVerifyManifest(json, out r, out isNewer)) continue;
                    anyValidManifest = true;
                    Version v;
                    if (isNewer && Version.TryParse(r.version, out v) && v > bestVersion)
                    {
                        bestVersion = v;
                        bestRelease = r;
                        bestJson = json;
                        bestMirror = mirror;
                    }
                }
                catch (Exception e) { if (!Recoverable(e)) throw; }
            }

            if (bestRelease == null)
            {
                try
                {
                    if (File.Exists(ManifestFile))
                    {
                        var cachedJson = File.ReadAllText(ManifestFile);
                        var cached = Verify(cachedJson);
                        if (cached != null && Matches(FileFor(cached), cached))
                            return new UpdateCheckResult { Status = UpdateStatus.Ready, Version = cached.version };
                    }
                }
                catch (Exception e) { if (!Recoverable(e)) throw; }
                return new UpdateCheckResult { Status = anyValidManifest ? UpdateStatus.UpToDate : UpdateStatus.NetworkError };
            }

            string temp = null;
            try
            {
                Directory.CreateDirectory(Cache);
                string target = FileFor(bestRelease);
                if (!Matches(target, bestRelease))
                {
                    bool downloaded = false;
                    var ordered = bestMirror == Mirrors[1]
                        ? new[] { Mirrors[1], Mirrors[0] }
                        : new[] { Mirrors[0], Mirrors[1] };
                    foreach (var m in ordered)
                    {
                        if (m == null) continue;
                        try
                        {
                            temp = Path.Combine(Cache, Guid.NewGuid().ToString("N") + ".part");
                            await DownloadBinaryAsync(m, bestRelease, temp).ConfigureAwait(false);
                            if (!Matches(temp, bestRelease)) { TryDelete(temp); temp = null; continue; }
                            if (File.Exists(target)) File.Replace(temp, target, null); else File.Move(temp, target);
                            temp = null;
                            downloaded = true;
                            break;
                        }
                        catch (Exception e)
                        {
                            if (!Recoverable(e)) throw;
                            if (temp != null) { TryDelete(temp); temp = null; }
                        }
                    }
                    if (!downloaded) return new UpdateCheckResult { Status = UpdateStatus.NetworkError };
                }

                temp = Path.Combine(Cache, Guid.NewGuid().ToString("N") + ".tmp");
                File.WriteAllText(temp, bestJson);
                if (File.Exists(ManifestFile)) File.Replace(temp, ManifestFile, null); else File.Move(temp, ManifestFile);
                temp = null;
                return new UpdateCheckResult { Status = UpdateStatus.Ready, Version = bestRelease.version };
            }
            catch (UnauthorizedAccessException) { return new UpdateCheckResult { Status = UpdateStatus.WriteError }; }
            catch (Exception e) { if (!Recoverable(e)) throw; return new UpdateCheckResult { Status = UpdateStatus.NetworkError }; }
            finally { if (temp != null) TryDelete(temp); }
        }

        internal static async Task<string> Download()
        {
            var result = await CheckAndDownload().ConfigureAwait(false);
            return result.Status == UpdateStatus.Ready ? result.Version : null;
        }

        internal static bool StartPending()
        {
            try
            {
                if (!File.Exists(ManifestFile)) return false;
                var json = File.ReadAllText(ManifestFile);
                var r = Verify(json);
                if (r == null)
                {
                    var old = new JavaScriptSerializer().Deserialize<Release>(json);
                    if (old != null && Regex.IsMatch(old.hash ?? "", @"\A[a-f0-9]{64}\z")) TryDelete(FileFor(old));
                    TryDelete(ManifestFile);
                    return false;
                }
                string file = FileFor(r);
                if (!Matches(file, r)) return false;
                string target = Assembly.GetExecutingAssembly().Location;
                Process.Start(new ProcessStartInfo(file, "--apply " + Process.GetCurrentProcess().Id + " \"" + target + "\"") { UseShellExecute = false });
                return true;
            }
            catch (Exception e) { if (!Recoverable(e)) throw; return false; }
        }

        internal static void Apply(string pid, string target)
        {
            string temp = null;
            bool restart = false;
            try
            {
                int id;
                if (!int.TryParse(pid, out id) || !Path.IsPathRooted(target) || !File.Exists(target)) return;
                var previous = AssemblyName.GetAssemblyName(target);
                if (previous.Name != "Wordspace" || previous.Version >= Current) return;
                try { using (var parent = Process.GetProcessById(id)) if (!parent.WaitForExit(20000)) return; }
                catch (ArgumentException) { }
                restart = true;
                for (int attempt = 0; attempt < 6; attempt++)
                {
                    try
                    {
                        temp = Path.Combine(Path.GetDirectoryName(target), ".wordspace-" + Guid.NewGuid().ToString("N") + ".tmp");
                        File.Copy(Assembly.GetExecutingAssembly().Location, temp);
                        File.Replace(temp, target, null);
                        temp = null;
                        break;
                    }
                    catch (IOException) { if (temp != null) { TryDelete(temp); temp = null; } Thread.Sleep(350); }
                    catch (UnauthorizedAccessException) { if (temp != null) { TryDelete(temp); temp = null; } Thread.Sleep(350); }
                }
            }
            catch (Exception e) { if (!Recoverable(e)) throw; }
            finally { if (temp != null) TryDelete(temp); }
            if (!restart) return;
            try { Process.Start(new ProcessStartInfo(target, "--skip-update") { UseShellExecute = false }); }
            catch (Win32Exception) { }
        }

        private static void TryDelete(string file)
        {
            try { File.Delete(file); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
