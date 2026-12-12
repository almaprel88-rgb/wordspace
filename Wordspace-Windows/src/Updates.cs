using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Wordspace
{
    internal static class Updates
    {
        internal const string Site = "https://wordspace-english-practice.almondbat4096.chatgpt.site/windows";
        private const string PublicKey = "<RSAKeyValue><Modulus>w9vmpXdNvP7L71oqSC8+iYbk2TYtPEw3l47/KUrRRZA6bOPxu6YIcbmPUEi9+XgzgvQRY1BsOPYxC/PAYvWXdcbwhvmxveJF20JK1q4x2Nfka7dM5BYW92atdoRZOCpu7ULgPT/UgtsumzOqDmt2bGKVWvcas9J5gp3z50WKphu9RWcl68dmxZ73r55I4l1oVir6Q1LLc5lRul03IHKv6wY2qSyMTOLrlQpH30O5vnfoHWV6k6RWVBaUfUpPYZ1CkY4sde3B4qc0zuoX/dpsWRQRa2brrKgsuj77LratNfow0RE0DIENL0FrsspiuvAnhvHwv2E2LdxutctfJiG4CPAl3eszqHx0rocYHlhXoIqB1zAh6MeET4qg1akg4DtYzJmcmtRl7CEDN54m8ottvkQIlRZDRO3gctpqvCO4EoszDHBl4whaM/pxqzSoPy9jWbrpglOdvoRGPQ5H//WKZG4kDCVUGif7ROdvVkzBd9b/qrHm5I2F0Bws7t5yP89p</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private static readonly string Cache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Wordspace", "updates");
        private static readonly string ManifestFile = Path.Combine(Cache, "ready.json");
        internal static Version Current { get { return Assembly.GetExecutingAssembly().GetName().Version; } }

        public sealed class Release
        {
            public string version { get; set; }
            public int size { get; set; }
            public string hash { get; set; }
            public string signature { get; set; }
        }

        private static Release Verify(string json)
        {
            var r = new JavaScriptSerializer().Deserialize<Release>(json);
            Version v;
            if (r == null || !Version.TryParse(r.version, out v) || v <= Current ||
                r.size <= 0 || r.size > 64 * 1024 * 1024 || !Regex.IsMatch(r.hash ?? "", @"\A[a-f0-9]{64}\z")) return null;
            using (var rsa = new RSACryptoServiceProvider(new CspParameters(24)))
            {
                rsa.PersistKeyInCsp = false;
                rsa.FromXmlString(PublicKey);
                var payload = Encoding.UTF8.GetBytes(r.version + "\n" + r.size.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\n" + r.hash);
                return rsa.VerifyData(payload, "SHA256", Convert.FromBase64String(r.signature)) ? r : null;
            }
        }

        private static bool Matches(string path, Release r)
        {
            using (var stream = File.OpenRead(path))
            using (var hash = SHA256.Create())
            {
                if (stream.Length != r.size || BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant() != r.hash) return false;
            }
            var name = AssemblyName.GetAssemblyName(path);
            return name.Name == "Wordspace" && name.Version.ToString() == r.version;
        }

        private static string FileFor(Release r) { return Path.Combine(Cache, r.hash + ".exe"); }

        private static bool Recoverable(Exception e)
        {
            return e is IOException || e is UnauthorizedAccessException || e is HttpRequestException ||
                e is OperationCanceledException || e is CryptographicException || e is ArgumentException ||
                e is FormatException || e is InvalidOperationException || e is Win32Exception || e is BadImageFormatException;
        }

        internal static async Task<string> Download()
        {
            string temp = null;
            try
            {
                using (var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromMinutes(8) })
                {
                    client.MaxResponseContentBufferSize = 64 * 1024;
                    var json = await client.GetStringAsync(Site + "/release.json").ConfigureAwait(false);
                    var r = Verify(json);
                    if (r == null) return null;
                    Directory.CreateDirectory(Cache);
                    string target = FileFor(r);
                    if (!File.Exists(target) || !Matches(target, r))
                    {
                        temp = Path.Combine(Cache, Guid.NewGuid().ToString("N") + ".part");
                        using (var response = await client.GetAsync(Site + "/files/" + r.hash, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                        using (var stream = await response.EnsureSuccessStatusCode().Content.ReadAsStreamAsync().ConfigureAwait(false))
                        using (var file = File.Create(temp))
                        {
                            var buffer = new byte[81920];
                            int n;
                            while ((n = await stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0)
                            {
                                if (file.Length + n > r.size) return null;
                                await file.WriteAsync(buffer, 0, n).ConfigureAwait(false);
                            }
                        }
                        if (!Matches(temp, r)) return null;
                        if (File.Exists(target)) File.Replace(temp, target, null); else File.Move(temp, target);
                        temp = null;
                    }
                    temp = Path.Combine(Cache, Guid.NewGuid().ToString("N") + ".tmp");
                    File.WriteAllText(temp, json);
                    if (File.Exists(ManifestFile)) File.Replace(temp, ManifestFile, null); else File.Move(temp, ManifestFile);
                    return r.version;
                }
            }
            catch (Exception e) { if (!Recoverable(e)) throw; return null; }
            finally { if (temp != null) TryDelete(temp); }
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
                temp = Path.Combine(Path.GetDirectoryName(target), ".wordspace-" + Guid.NewGuid().ToString("N") + ".tmp");
                File.Copy(Assembly.GetExecutingAssembly().Location, temp);
                File.Replace(temp, target, null);
                temp = null;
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
