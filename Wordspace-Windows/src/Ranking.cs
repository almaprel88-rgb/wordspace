using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Wordspace
{
    public sealed class RankingPlayer
    {
        public int avatar { get; set; }
        public string name { get; set; }
        public string level { get; set; }
        public int points { get; set; }
    }

    public sealed class RankingTable
    {
        public RankingPlayer[] players { get; set; }
        public int total { get; set; }
    }

    public sealed class NicknameCheckResponse
    {
        public bool valid { get; set; }
        public bool available { get; set; }
    }

    internal sealed class NicknameTakenException : Exception
    {
        public NicknameTakenException() : base("Nickname is already taken.") { }
    }

    internal sealed class ServerReply
    {
        public HttpStatusCode StatusCode { get; set; }
        public string Body { get; set; }
        public bool IsSuccessStatusCode
        {
            get
            {
                int code = (int)StatusCode;
                return code >= 200 && code <= 299;
            }
        }
    }

    internal static class ServerTransport
    {
        internal const string Host = "wordspace.185-70-184-64.sslip.io";
        internal const string FallbackIp = "185.70.184.64";
        internal const string BaseUrl = "https://" + Host + "/";
        private const int MaxApiBytes = 4 * 1024 * 1024;
        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(18);
        private static readonly string UserAgentValue = "Wordspace/" + Updates.Current.ToString(3);
        private static readonly string[] TrustedRootThumbprints =
        {
            "CABD2A79A1076A31F21D253635CB039D4329A5E8", // ISRG Root X1
            "BDB1B93CD5978D45C6261455F8DB95C75AD153AF", // ISRG Root X2
            "3C34E356C7FC17F5ACF04824BC587C6C623951A2"  // ISRG Root X2 (cross-signed by X1)
        };
        private static readonly HttpClient ProxyClient = CreateHttpClient(true);
        private static readonly HttpClient DirectClient = CreateHttpClient(false);
        private static volatile int preferredTier;

        static ServerTransport()
        {
            Program.ConfigureNetwork();
        }

        private static HttpClient CreateHttpClient(bool useProxy)
        {
            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseProxy = useProxy
            };
            var client = new HttpClient(handler)
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = Timeout.InfiniteTimeSpan
            };
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", UserAgentValue);
            return client;
        }

        private static int[] OrderedTiers()
        {
            int first = preferredTier;
            if (first == 1) return new[] { 1, 2, 0 };
            if (first == 2) return new[] { 2, 1, 0 };
            return new[] { 0, 1, 2 };
        }

        private static bool IsTransientStatus(HttpStatusCode status)
        {
            int code = (int)status;
            return code == 502 || code == 503 || code == 504;
        }

        internal static async Task<ServerReply> SendAsync(HttpMethod method, string relativePathAndQuery,
            string jsonBody = null, string bearerToken = null, TimeSpan? timeout = null, bool idempotent = true)
        {
            TimeSpan effectiveTimeout = timeout ?? DefaultTimeout;
            Exception lastError = null;
            int[] tiers = OrderedTiers();
            for (int i = 0; i < tiers.Length; i++)
            {
                int tier = tiers[i];
                try
                {
                    var reply = await SendWithTierAsync(tier, method, relativePathAndQuery, jsonBody, bearerToken, effectiveTimeout, null, MaxApiBytes).ConfigureAwait(false);
                    if (IsTransientStatus(reply.StatusCode) && idempotent && i + 1 < tiers.Length)
                    {
                        await Task.Delay(250).ConfigureAwait(false);
                        continue;
                    }
                    preferredTier = tier;
                    return reply;
                }
                catch (OperationCanceledException ex)
                {
                    lastError = new TaskCanceledException("Request timed out.", ex);
                }
                catch (ObjectDisposedException ex)
                {
                    lastError = new TaskCanceledException("Request timed out.", ex);
                }
                catch (HttpRequestException ex)
                {
                    lastError = ex;
                }
                catch (Exception ex)
                {
                    if (ex is IOException || ex is SocketException || ex is AuthenticationException || ex is WebException)
                        lastError = new HttpRequestException("Server connection failed.", ex);
                    else
                        throw;
                }
                // For non-idempotent POST (register/link), fall through to bypass proxy/DNS ONLY if no HTTP status was received.
            }
            throw lastError ?? new HttpRequestException("Unable to connect to Wordspace server.");
        }

        internal static async Task DownloadToFileAsync(string relativePathAndQuery, string destinationPath, long maxBytes, TimeSpan timeout)
        {
            Exception lastError = null;
            int[] tiers = OrderedTiers();
            for (int i = 0; i < tiers.Length; i++)
            {
                int tier = tiers[i];
                try
                {
                    using (var file = File.Create(destinationPath))
                    {
                        var reply = await SendWithTierAsync(tier, HttpMethod.Get, relativePathAndQuery, null, null, timeout, file, maxBytes).ConfigureAwait(false);
                        if (!reply.IsSuccessStatusCode)
                            throw new HttpRequestException("Server returned HTTP " + (int)reply.StatusCode);
                    }
                    preferredTier = tier;
                    return;
                }
                catch (OperationCanceledException ex)
                {
                    lastError = new TaskCanceledException("Download timed out.", ex);
                }
                catch (ObjectDisposedException ex)
                {
                    lastError = new TaskCanceledException("Download timed out.", ex);
                }
                catch (HttpRequestException ex)
                {
                    lastError = ex;
                }
                catch (Exception ex)
                {
                    if (ex is IOException || ex is SocketException || ex is AuthenticationException || ex is WebException)
                        lastError = new HttpRequestException("Download failed.", ex);
                    else
                        throw;
                }
            }
            throw lastError ?? new HttpRequestException("Unable to download from Wordspace server.");
        }

        private static async Task<ServerReply> SendWithTierAsync(int tier, HttpMethod method, string relativePathAndQuery,
            string jsonBody, string bearerToken, TimeSpan timeout, Stream fileDestination, long maxBytes)
        {
            if (tier == 2)
                return await DirectSslSendAsync(method, relativePathAndQuery, jsonBody, bearerToken, timeout, fileDestination, maxBytes).ConfigureAwait(false);

            var client = tier == 0 ? ProxyClient : DirectClient;
            using (var cts = new CancellationTokenSource(timeout))
            using (var request = new HttpRequestMessage(method, relativePathAndQuery.TrimStart('/')))
            {
                if (!string.IsNullOrEmpty(bearerToken))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
                if (jsonBody != null)
                    request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var completion = fileDestination != null ? HttpCompletionOption.ResponseHeadersRead : HttpCompletionOption.ResponseContentRead;
                using (var response = await client.SendAsync(request, completion, cts.Token).ConfigureAwait(false))
                {
                    if (fileDestination != null)
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                            {
                                await CopyLimitedAsync(stream, fileDestination, maxBytes, cts.Token).ConfigureAwait(false);
                            }
                        }
                        return new ServerReply { StatusCode = response.StatusCode, Body = "" };
                    }
                    string text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    return new ServerReply { StatusCode = response.StatusCode, Body = text };
                }
            }
        }

        private static async Task CopyLimitedAsync(Stream source, Stream destination, long maxBytes, CancellationToken token)
        {
            var buffer = new byte[81920];
            long total = 0;
            int read;
            while ((read = await source.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false)) > 0)
            {
                total += read;
                if (total > maxBytes) throw new IOException("Response exceeded allowed size.");
                await destination.WriteAsync(buffer, 0, read, token).ConfigureAwait(false);
            }
        }

        private static bool CertificateMatchesHost(X509Certificate2 leaf)
        {
            string dns = leaf.GetNameInfo(X509NameType.DnsFromAlternativeName, false);
            if (string.Equals(dns, Host, StringComparison.OrdinalIgnoreCase)) return true;
            var san = leaf.Extensions["2.5.29.17"];
            if (san != null)
            {
                string formatted = san.Format(false);
                if (!string.IsNullOrEmpty(formatted) &&
                    Regex.IsMatch(formatted, @"(?:^|[,;\s])(?:DNS Name|DNS-имя)\s*=\s*" + Regex.Escape(Host) + @"(?:$|[,;\s])", RegexOptions.IgnoreCase))
                    return true;
            }
            string cn = leaf.GetNameInfo(X509NameType.DnsName, false);
            return string.Equals(cn, Host, StringComparison.OrdinalIgnoreCase);
        }

        private static bool ValidateServerCertificate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors errors)
        {
            if (errors == SslPolicyErrors.None) return true;
            if ((errors & ~SslPolicyErrors.RemoteCertificateChainErrors) != 0 || cert == null) return false;

            using (var leaf = new X509Certificate2(cert))
            {
                DateTime now = DateTime.Now;
                if (now < leaf.NotBefore || now > leaf.NotAfter) return false;
                if (!CertificateMatchesHost(leaf)) return false;

                if (chain == null || chain.ChainElements.Count < 2) return false;
                const X509ChainStatusFlags allowedFlags =
                    X509ChainStatusFlags.UntrustedRoot |
                    X509ChainStatusFlags.PartialChain |
                    X509ChainStatusFlags.OfflineRevocation |
                    X509ChainStatusFlags.RevocationStatusUnknown;

                foreach (var st in chain.ChainStatus)
                {
                    if ((st.Status & ~allowedFlags) != 0) return false;
                }
                foreach (var el in chain.ChainElements)
                {
                    foreach (var st in el.ChainElementStatus)
                    {
                        if ((st.Status & ~allowedFlags) != 0) return false;
                    }
                }
                var top = chain.ChainElements[chain.ChainElements.Count - 1].Certificate;
                string thumb = (top.Thumbprint ?? "").ToUpperInvariant();
                return TrustedRootThumbprints.Contains(thumb);
            }
        }

        private sealed class BufferedPrefixStream
        {
            private readonly Stream inner;
            private readonly byte[] prefix;
            private int offset;
            private readonly int count;

            public BufferedPrefixStream(Stream inner, byte[] prefix, int offset, int count)
            {
                this.inner = inner;
                this.prefix = prefix;
                this.offset = offset;
                this.count = count;
            }

            public async Task<int> ReadAsync(byte[] buffer, int destOffset, int maxCount)
            {
                if (offset < count)
                {
                    int n = Math.Min(maxCount, count - offset);
                    Buffer.BlockCopy(prefix, offset, buffer, destOffset, n);
                    offset += n;
                    return n;
                }
                return await inner.ReadAsync(buffer, destOffset, maxCount).ConfigureAwait(false);
            }

            public async Task<string> ReadLineAsciiAsync()
            {
                var sb = new StringBuilder();
                var single = new byte[1];
                while (true)
                {
                    int n = await ReadAsync(single, 0, 1).ConfigureAwait(false);
                    if (n == 0) break;
                    char ch = (char)single[0];
                    if (ch == '\n') break;
                    if (ch != '\r') sb.Append(ch);
                    if (sb.Length > 1024) throw new IOException("Malformed HTTP line.");
                }
                return sb.ToString();
            }
        }

        private static async Task<ServerReply> DirectSslSendAsync(HttpMethod method, string relativePathAndQuery,
            string jsonBody, string bearerToken, TimeSpan timeout, Stream fileDestination, long maxBytes)
        {
            string path = relativePathAndQuery.StartsWith("/") ? relativePathAndQuery : "/" + relativePathAndQuery;
            if (path.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Invalid request path.", "relativePathAndQuery");
            if (!string.IsNullOrEmpty(bearerToken) && bearerToken.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Invalid authorization token.", "bearerToken");
            byte[] bodyBytes = jsonBody != null ? Encoding.UTF8.GetBytes(jsonBody) : null;
            var headerBuilder = new StringBuilder();
            headerBuilder.Append(method.Method).Append(' ').Append(path).Append(" HTTP/1.1\r\n");
            headerBuilder.Append("Host: ").Append(Host).Append("\r\n");
            headerBuilder.Append("User-Agent: ").Append(UserAgentValue).Append("\r\n");
            headerBuilder.Append("Accept: application/json, */*\r\n");
            headerBuilder.Append("Accept-Encoding: identity\r\n");
            headerBuilder.Append("Connection: close\r\n");
            if (!string.IsNullOrEmpty(bearerToken))
                headerBuilder.Append("Authorization: Bearer ").Append(bearerToken).Append("\r\n");
            if (bodyBytes != null)
            {
                headerBuilder.Append("Content-Type: application/json; charset=utf-8\r\n");
                headerBuilder.Append("Content-Length: ").Append(bodyBytes.Length).Append("\r\n");
            }
            headerBuilder.Append("\r\n");
            byte[] headerBytes = Encoding.ASCII.GetBytes(headerBuilder.ToString());

            using (var tcp = new TcpClient())
            using (var cts = new CancellationTokenSource(timeout))
            using (cts.Token.Register(() => { try { tcp.Close(); } catch (Exception) { } }))
            {
                await tcp.ConnectAsync(IPAddress.Parse(FallbackIp), 443).ConfigureAwait(false);
                using (var ssl = new SslStream(tcp.GetStream(), false, ValidateServerCertificate))
                {
                    await ssl.AuthenticateAsClientAsync(Host, null, SslProtocols.Tls12, false).ConfigureAwait(false);
                    await ssl.WriteAsync(headerBytes, 0, headerBytes.Length).ConfigureAwait(false);
                    if (bodyBytes != null && bodyBytes.Length > 0)
                        await ssl.WriteAsync(bodyBytes, 0, bodyBytes.Length).ConfigureAwait(false);
                    await ssl.FlushAsync().ConfigureAwait(false);

                    var rawHeader = new byte[32768];
                    int filled = 0;
                    int headerEnd = -1;
                    while (headerEnd < 0)
                    {
                        if (filled == rawHeader.Length) throw new IOException("HTTP header too large.");
                        int n = await ssl.ReadAsync(rawHeader, filled, rawHeader.Length - filled).ConfigureAwait(false);
                        if (n == 0) throw new IOException("Connection closed before HTTP headers.");
                        filled += n;
                        for (int idx = 3; idx < filled; idx++)
                        {
                            if (rawHeader[idx - 3] == '\r' && rawHeader[idx - 2] == '\n' &&
                                rawHeader[idx - 1] == '\r' && rawHeader[idx] == '\n')
                            {
                                headerEnd = idx + 1;
                                break;
                            }
                        }
                    }

                    string headerText = Encoding.ASCII.GetString(rawHeader, 0, headerEnd - 4);
                    var lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.None);
                    if (lines.Length == 0 || !lines[0].StartsWith("HTTP/", StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Invalid HTTP status line.");
                    var statusParts = lines[0].Split(' ');
                    int statusCode;
                    if (statusParts.Length < 2 || !int.TryParse(statusParts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out statusCode))
                        throw new IOException("Invalid HTTP status code.");

                    long? contentLength = null;
                    bool chunked = false;
                    for (int li = 1; li < lines.Length; li++)
                    {
                        int colon = lines[li].IndexOf(':');
                        if (colon <= 0) continue;
                        string name = lines[li].Substring(0, colon).Trim();
                        string val = lines[li].Substring(colon + 1).Trim();
                        if (name.Equals("Content-Length", StringComparison.OrdinalIgnoreCase))
                        {
                            long parsedLen;
                            if (long.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedLen) && parsedLen >= 0)
                                contentLength = parsedLen;
                        }
                        else if (name.Equals("Transfer-Encoding", StringComparison.OrdinalIgnoreCase) &&
                            val.IndexOf("chunked", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            chunked = true;
                        }
                    }

                    bool isSuccess = statusCode >= 200 && statusCode <= 299;
                    var prefixStream = new BufferedPrefixStream(ssl, rawHeader, headerEnd, filled);
                    using (var memoryTarget = fileDestination == null ? new MemoryStream() : null)
                    {
                        Stream target = fileDestination != null && isSuccess ? fileDestination : memoryTarget;
                        if (method != HttpMethod.Head && statusCode != 204 && statusCode != 304 && target != null)
                        {
                            await ReadHttpBodyAsync(prefixStream, target, chunked, contentLength, maxBytes).ConfigureAwait(false);
                        }
                        string bodyText = memoryTarget != null ? Encoding.UTF8.GetString(memoryTarget.ToArray()) : "";
                        return new ServerReply { StatusCode = (HttpStatusCode)statusCode, Body = bodyText };
                    }
                }
            }
        }

        private static async Task ReadHttpBodyAsync(BufferedPrefixStream stream, Stream destination, bool chunked, long? contentLength, long maxBytes)
        {
            var buf = new byte[81920];
            long total = 0;
            if (chunked)
            {
                while (true)
                {
                    string sizeLine = await stream.ReadLineAsciiAsync().ConfigureAwait(false);
                    int semi = sizeLine.IndexOf(';');
                    if (semi >= 0) sizeLine = sizeLine.Substring(0, semi);
                    int chunkSize;
                    if (!int.TryParse(sizeLine.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out chunkSize) || chunkSize < 0)
                        throw new IOException("Invalid HTTP chunk size.");
                    if (chunkSize == 0) break;
                    int remaining = chunkSize;
                    while (remaining > 0)
                    {
                        int n = await stream.ReadAsync(buf, 0, Math.Min(buf.Length, remaining)).ConfigureAwait(false);
                        if (n == 0) throw new IOException("Unexpected EOF in chunked HTTP response.");
                        total += n;
                        if (total > maxBytes) throw new IOException("HTTP response exceeded allowed size.");
                        await destination.WriteAsync(buf, 0, n).ConfigureAwait(false);
                        remaining -= n;
                    }
                    await stream.ReadLineAsciiAsync().ConfigureAwait(false);
                }
                return;
            }
            if (contentLength.HasValue)
            {
                long remaining = contentLength.Value;
                if (remaining > maxBytes) throw new IOException("HTTP response exceeded allowed size.");
                while (remaining > 0)
                {
                    int n = await stream.ReadAsync(buf, 0, (int)Math.Min(buf.Length, remaining)).ConfigureAwait(false);
                    if (n == 0) throw new IOException("Unexpected EOF in HTTP response.");
                    await destination.WriteAsync(buf, 0, n).ConfigureAwait(false);
                    remaining -= n;
                }
                return;
            }
            while (true)
            {
                int n = await stream.ReadAsync(buf, 0, buf.Length).ConfigureAwait(false);
                if (n == 0) break;
                total += n;
                if (total > maxBytes) throw new IOException("HTTP response exceeded allowed size.");
                await destination.WriteAsync(buf, 0, n).ConfigureAwait(false);
            }
        }
    }

    internal sealed partial class RankingClient : IDisposable
    {
        private readonly JavaScriptSerializer json = new JavaScriptSerializer();
        public int accountCapReached { get; private set; }

        public async Task<RankingPlayer[]> Read()
        {
            Exception last = null;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                bool failed = false;
                try
                {
                    var reply = await ServerTransport.SendAsync(HttpMethod.Get, "api/leaderboard").ConfigureAwait(false);
                    if (!reply.IsSuccessStatusCode) throw new HttpRequestException("HTTP " + (int)reply.StatusCode);
                    var table = json.Deserialize<RankingTable>(reply.Body);
                    if (table == null || table.players == null) throw new InvalidOperationException("Ranking is unavailable.");
                    return table.players;
                }
                catch (Exception ex)
                {
                    if (!(ex is HttpRequestException || ex is TaskCanceledException || ex is InvalidOperationException || ex is ArgumentException)) throw;
                    last = ex;
                    failed = true;
                }
                if (failed && attempt == 0) await Task.Delay(450).ConfigureAwait(false);
            }
            throw last ?? new InvalidOperationException("Ranking is unavailable.");
        }

        public async Task<bool> IsNameAvailable(string name, string playerId, string ownCurrentName)
        {
            string query = "api/leaderboard/check?name=" + Uri.EscapeDataString(name) +
                "&player_id=" + Uri.EscapeDataString(playerId ?? "");
            try
            {
                var reply = await ServerTransport.SendAsync(HttpMethod.Get, query).ConfigureAwait(false);
                if (reply.IsSuccessStatusCode)
                {
                    var parsed = json.Deserialize<NicknameCheckResponse>(reply.Body);
                    if (parsed != null) return parsed.valid && parsed.available;
                }
            }
            catch (HttpRequestException) { throw; }
            catch (TaskCanceledException) { throw; }
            catch (Exception) { }

            var players = await Read().ConfigureAwait(false);
            return players.All(player =>
                !string.Equals(player.name, name, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(ownCurrentName) && string.Equals(player.name, ownCurrentName, StringComparison.OrdinalIgnoreCase)));
        }

        public async Task<TrophyWallet> Publish(ProgressData data, string name, CourseLevel level, bool checkUniqueness = true)
        {
            if (checkUniqueness)
            {
                bool free = await IsNameAvailable(name, data.RankingId, data.RankingName).ConfigureAwait(false);
                if (!free) throw new NicknameTakenException();
            }
            string levelId = level != null ? level.Id : "A1";
            int safePoints = Math.Max(0, data.Points);
            string payload = json.Serialize(new
            {
                name,
                level = levelId,
                points = safePoints,
                rename = checkUniqueness,
                renamedBefore = data.NicknameChanges > 0
            });
            var reply = await ServerTransport.SendAsync(HttpMethod.Put, "api/leaderboard/" + data.RankingId,
                payload, data.RankingToken).ConfigureAwait(false);
            if (reply.StatusCode == HttpStatusCode.Conflict) throw new NicknameTakenException();
            if ((int)reply.StatusCode == 422) throw new InvalidOperationException("score_rate_limit");
            if (!reply.IsSuccessStatusCode) throw new HttpRequestException("HTTP " + (int)reply.StatusCode);
            var parsed = string.IsNullOrWhiteSpace(reply.Body) ? null : json.Deserialize<AccountReply>(reply.Body);
            if (parsed != null && parsed.requiresAccount) accountCapReached = parsed.cappedAt > 0 ? parsed.cappedAt : 1500;
            return parsed != null ? parsed.collection : null;
        }

        public async Task Hide(ProgressData data)
        {
            var reply = await ServerTransport.SendAsync(HttpMethod.Delete, "api/leaderboard/" + data.RankingId,
                null, data.RankingToken).ConfigureAwait(false);
            if (reply.StatusCode != HttpStatusCode.NotFound && !reply.IsSuccessStatusCode)
                throw new HttpRequestException("HTTP " + (int)reply.StatusCode);
        }

        public void Dispose() { }
    }

    internal sealed partial class MainWindow
    {
        private readonly RankingClient rankingClient = new RankingClient();
        private DispatcherTimer rankingSyncTimer;
        private Task rankingSyncTask;
        private string lastRankingSyncError = "";
        private string rankingSearch = "";
        private string rankingLevelFilter = "";
        private RankingPlayer[] cachedRankingPlayers;
        private static readonly string RankingCacheDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Wordspace");

        private string RankingCachePath()
        {
            string id = progress != null && !string.IsNullOrEmpty(progress.Data.RankingId) &&
                Regex.IsMatch(progress.Data.RankingId, @"\A[0-9a-f]{32}\z")
                ? progress.Data.RankingId : "local";
            return Path.Combine(RankingCacheDir, "ranking-cache-" + id + ".json");
        }

        private RankingPlayer[] LoadRankingDiskCache()
        {
            try
            {
                string path = RankingCachePath();
                if (!File.Exists(path)) return null;
                var table = new JavaScriptSerializer().Deserialize<RankingTable>(File.ReadAllText(path));
                return table != null && table.players != null ? table.players : null;
            }
            catch (Exception) { return null; }
        }

        private void SaveRankingDiskCache(RankingPlayer[] players)
        {
            try
            {
                if (players == null) return;
                string path = RankingCachePath();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, new JavaScriptSerializer().Serialize(new RankingTable { players = players, total = players.Length }));
            }
            catch (Exception) { }
        }

        private RankingPlayer[] MergeSelfIntoPlayers(RankingPlayer[] source)
        {
            var list = new List<RankingPlayer>();
            if (source != null)
            {
                foreach (var p in source)
                {
                    if (p == null || string.IsNullOrWhiteSpace(p.name)) continue;
                    list.Add(new RankingPlayer { name = p.name, level = p.level ?? "A1", points = p.points, avatar = p.avatar });
                }
            }
            string myName = progress.Data.RankingName ?? "";
            if (!string.IsNullOrEmpty(myName))
            {
                string myLevel = RankingLevel().Id;
                int myPoints = Math.Max(0, progress.Data.Points);
                var existing = list.FirstOrDefault(p => string.Equals(p.name, myName, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    existing.level = myLevel;
                    if (myPoints > existing.points) existing.points = myPoints;
                }
                else
                {
                    list.Add(new RankingPlayer { name = myName, level = myLevel, points = myPoints });
                }
            }
            return list.OrderByDescending(p => p.points).ThenBy(p => p.name, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        private CourseLevel RankingLevel()
        {
            return progress.Level ?? StudyLevel ?? CourseLevel.All[0];
        }

        private static string CleanNickname(string raw)
        {
            return Regex.Replace((raw ?? "").Trim(), @"\s+", " ");
        }

        private static bool IsValidNickname(string alias)
        {
            return Regex.IsMatch(alias, @"^[\p{L}\p{N}][\p{L}\p{N} _\-]{1,23}$");
        }

        private static string Initials(string name)
        {
            string cleaned = CleanNickname(name);
            if (cleaned.Length == 0) return "?";
            var parts = cleaned.Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpperInvariant();
            return cleaned.Substring(0, Math.Min(2, cleaned.Length)).ToUpperInvariant();
        }

        private void StopRankingSyncTimer()
        {
            if (rankingSyncTimer != null)
            {
                rankingSyncTimer.Stop();
                rankingSyncTimer = null;
            }
        }

        private void ScheduleRankingSync()
        {
            ScheduleRankingSync(2200);
        }

        private void ScheduleRankingSync(int delayMs)
        {
            if (string.IsNullOrEmpty(progress.Data.RankingName)) return;
            StopRankingSyncTimer();
            rankingSyncTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(delayMs) };
            rankingSyncTimer.Tick += async (sender, args) =>
            {
                StopRankingSyncTimer();
                await SyncRankingSilently();
            };
            rankingSyncTimer.Start();
        }

        private Task SyncRankingSilently()
        {
            if (rankingSyncTask != null && !rankingSyncTask.IsCompleted) return rankingSyncTask;
            if (string.IsNullOrEmpty(progress.Data.RankingName)) return Task.FromResult(0);
            if (!progress.PrepareRankingIdentity()) return Task.FromResult(0);
            rankingSyncTask = RunRankingSyncAsync();
            return rankingSyncTask;
        }

        private bool accountCapNotified;

        private async Task RunRankingSyncAsync()
        {
            try
            {
                var wallet = await rankingClient.Publish(progress.Data, progress.Data.RankingName, RankingLevel(), false);
                if (IsLoaded && wallet != null)
                {
                    bool changed = wallet.revision != progress.Data.Wallet.revision || wallet.earned > progress.Data.Points;
                    progress.StoreWallet(wallet);
                    if (changed && currentPage == "progress") ShowProgress();
                    else if (changed && currentPage == "avatars") ShowAvatars();
                    else if (changed) UpdateHeader();
                }
                if (IsLoaded && rankingClient.accountCapReached > 0 && !accountCapNotified && string.IsNullOrEmpty(progress.Data.AccountEmail))
                {
                    accountCapNotified = true;
                    ShowNotice("Привяжи почту в Настройках, чтобы сохранять в рейтинге больше " + rankingClient.accountCapReached + " очков.");
                }
                if (!string.IsNullOrEmpty(progress.Data.AccountEmail) && Regex.IsMatch(progress.Data.RankingToken ?? "", @"\A[0-9a-f]{64}\z"))
                {
                    await SyncCloudProgressAsync().ConfigureAwait(true);
                }
                lastRankingSyncError = "";
                UpdateServerStatus(true);
            }
            catch (NicknameTakenException)
            {
                lastRankingSyncError = "taken";
                UpdateServerStatus(true);
            }
            catch (Exception)
            {
                lastRankingSyncError = "offline";
                UpdateServerStatus(false);
            }
        }

        private async Task SyncCloudProgressAsync()
        {
            string token = progress.Data.RankingToken;
            if (string.IsNullOrEmpty(token)) return;
            try
            {
                if (progress.Data.ProgressDirty)
                {
                    var pushed = await rankingClient.PutCloudProgressAsync(token, progress.Data.ProgressRevision, progress.BuildCloudProgressDto());
                    if (IsLoaded && pushed != null && pushed.progress != null)
                    {
                        progress.ApplyCloudProgress(pushed.progress, pushed.revision);
                        ApplyTheme(progress.ActiveThemeId, false);
                        UpdateHeader();
                    }
                    return;
                }
                var pulled = await rankingClient.GetCloudProgressAsync(token);
                if (!IsLoaded || pulled == null) return;
                if (pulled.revision == 0 && progress.HasAnyStudyData())
                {
                    var seeded = await rankingClient.PutCloudProgressAsync(token, 0, progress.BuildCloudProgressDto());
                    if (IsLoaded && seeded != null && seeded.progress != null)
                    {
                        progress.ApplyCloudProgress(seeded.progress, seeded.revision);
                        UpdateHeader();
                    }
                }
                else if (pulled.revision > progress.Data.ProgressRevision && pulled.progress != null)
                {
                    progress.ApplyCloudProgress(pulled.progress, pulled.revision);
                    ApplyTheme(progress.ActiveThemeId, false);
                    UpdateHeader();
                    if (currentPage == "overview") ShowOverview();
                    else if (currentPage == "progress") ShowProgress();
                    else if (currentPage == "dictionary") OpenDictionary();
                    else if (currentPage == "practice") ShowPractice();
                    else if (currentPage == "settings") ShowSettings();
                }
            }
            catch (Exception) { /* Retry automatically on next sync tick. */ }
        }

        private static void AnimateEntrance(FrameworkElement element, int delayMs, double offsetY = 12, int durationMs = 300)
        {
            if (!SystemParameters.ClientAreaAnimation || element == null) return;
            var shift = new TranslateTransform(0, offsetY);
            element.RenderTransform = shift;
            element.Opacity = 0;
            element.Loaded += (sender, args) =>
            {
                var delay = TimeSpan.FromMilliseconds(Math.Max(0, delayMs));
                var fade = new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(durationMs)))
                {
                    BeginTime = delay,
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                    FillBehavior = FillBehavior.HoldEnd
                };
                var slide = new DoubleAnimation(offsetY, 0, new Duration(TimeSpan.FromMilliseconds(durationMs + 40)))
                {
                    BeginTime = delay,
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                    FillBehavior = FillBehavior.HoldEnd
                };
                element.BeginAnimation(OpacityProperty, fade);
                shift.BeginAnimation(TranslateTransform.YProperty, slide);
            };
        }

        private Border AvatarCircle(string name, string theme, double size, Brush customBorder = null, Brush customBg = null, Brush customInk = null, int portrait = 0)
        {
            if (string.Equals(name, progress.Data.RankingName, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(name))
                portrait = progress.Data.Wallet.selected;
            bool image = portrait > 0 && portrait < PortraitNames.Length;
            var label = Text(Initials(name), size * 0.36, customInk ?? Accent(theme), true);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            return new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(size / 2.0),
                Background = image ? PortraitBrush(portrait) : customBg ?? Tint(theme),
                BorderBrush = customBorder ?? Accent(theme),
                BorderThickness = new Thickness(1.6),
                Child = image ? null : label
            };
        }

        private Border LevelChip(string levelId)
        {
            var meta = CourseLevel.Find(levelId) ?? CourseLevel.All[0];
            return new Border
            {
                Background = Tint(meta.Theme),
                BorderBrush = Accent(meta.Theme),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(9, 3, 9, 3),
                VerticalAlignment = VerticalAlignment.Center,
                Child = Text(meta.Id, 12, Accent(meta.Theme), true)
            };
        }

        private void ShowNicknameSetup(Action afterSuccess, bool isRename)
        {
            var view = Page("nickname", 720);

            if (isRename)
            {
                var backBtn = Button("Назад к рейтингу", () => ShowRanking(), "Nav", "back");
                backBtn.HorizontalAlignment = HorizontalAlignment.Left;
                backBtn.Margin = new Thickness(-10, -4, 0, 8);
                body.Children.Add(backBtn);
            }

            var topChipIcon = Glyph(isRename ? "user" : "trophy", Accent("yellow"), 14);
            topChipIcon.Margin = new Thickness(0, 0, 6, 0);
            var topChip = new Border
            {
                Background = Tint("yellow"),
                BorderBrush = Accent("yellow"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(11, 4, 11, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = Row(topChipIcon, Text(isRename ? "ПРОФИЛЬ ИГРОКА" : "ДОБРО ПОЖАЛОВАТЬ В WORDSPACE", 11, Accent("yellow"), true))
            };

            var heading = Text(isRename ? "Сменить ник в рейтинге" : "Выбери свой ник в игре", 33, null, true);
            heading.Margin = new Thickness(0, 12, 0, 0);
            int renameCost = isRename ? progress.NextRenameCost : 0;
            bool canAfford = !isRename || progress.CanAffordRename;
            var desc = Caption(isRename
                ? (renameCost == 0
                    ? "Первая смена ника — бесплатно! Следующие смены будут стоить " + PointsText(LearningProgress.RenameCostPoints) + ". Ник закрепляется только за тобой."
                    : "Повторная смена ника стоит " + PointsText(renameCost) + " (у тебя сейчас " + PointsText(progress.Balance) + "). Ник закрепится только за тобой.")
                : "Твой ник закрепится только за тобой и будет недоступен другим игрокам. С ним ты сразу появишься в общем рейтинге Wordspace.", 6);

            Border priceBanner = null;
            if (isRename)
            {
                string priceText = renameCost == 0
                    ? "Первая смена ника — БЕСПЛАТНО (далее " + PointsText(LearningProgress.RenameCostPoints) + ")"
                    : canAfford
                    ? "Стоимость смены ника: " + PointsText(renameCost) + " · У тебя: " + PointsText(progress.Balance)
                    : "Нужно " + PointsText(renameCost) + " для смены ника · Не хватает ещё " + PointsText(renameCost - progress.Balance);
                string priceTheme = renameCost == 0 ? "mint" : canAfford ? "yellow" : "pink";
                priceBanner = new Border
                {
                    Background = Tint(priceTheme),
                    BorderBrush = Accent(priceTheme),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(12, 8, 12, 8),
                    Margin = new Thickness(0, 12, 0, 0),
                    Child = Text(priceText, 13, Accent(priceTheme), true)
                };
            }

            // Live player card preview
            var previewLevel = RankingLevel();
            var previewAvatarHost = new Border { VerticalAlignment = VerticalAlignment.Center };
            var previewName = Text(string.IsNullOrEmpty(progress.Data.RankingName) ? "Твой ник" : progress.Data.RankingName, 18, Theme("Ink"), true);
            var previewSub = Caption(previewLevel.Id + " · " + previewLevel.Title + " · " + PointsText(progress.Balance), 2);
            var previewPill = new Border
            {
                Background = Tint("mint"),
                BorderBrush = Color("#5CA886"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(10, 4, 10, 4),
                VerticalAlignment = VerticalAlignment.Center,
                Child = Text("В рейтинге", 12, Theme("Mint"), true)
            };
            var previewGrid = Columns(GridLength.Auto, new GridLength(12), Star(), new GridLength(10), GridLength.Auto);
            Put(previewGrid, previewAvatarHost, 0, 0);
            Put(previewGrid, Stack(previewName, previewSub), 0, 2);
            Put(previewGrid, previewPill, 0, 4);
            var previewCard = new Border
            {
                Background = Color("#960E0F1C"),
                BorderBrush = Theme("Border"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Padding = new Thickness(14, 11, 14, 11),
                Margin = new Thickness(0, 18, 0, 16),
                Child = previewGrid
            };

            var input = new TextBox
            {
                Text = progress.Data.RankingName ?? "",
                MaxLength = 24,
                FontSize = 17,
                Padding = new Thickness(13, 10, 13, 10)
            };
            AutomationProperties.SetName(input, "Игровой ник");

            var status = Text("От 2 до 24 символов: буквы, цифры, пробел, дефис или _.", 13, Theme("Muted"));
            status.Margin = new Thickness(0, 8, 0, 0);
            AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);

            var submitLabel = isRename
                ? (renameCost == 0 ? "Сменить ник бесплатно" : "Сменить ник · " + PointsText(renameCost))
                : "Закрепить ник и войти";
            var submit = Button(submitLabel, () => { }, "Primary", "play");
            submit.IsDefault = true;
            if (isRename && !canAfford) submit.IsEnabled = false;
            var offlineBtn = Button("Продолжить без сети", () => { }, "Action");
            offlineBtn.Visibility = Visibility.Collapsed;
            var cancelBtn = isRename ? Button("Отмена", () => ShowRanking(), "Action") : null;

            Action updatePreview = () =>
            {
                string val = CleanNickname(input.Text);
                previewName.Text = val.Length > 0 ? val : "Твой ник";
                previewName.Foreground = val.Length > 0 ? Theme("Ink") : Theme("Muted");
                previewAvatarHost.Child = AvatarCircle(val.Length > 0 ? val : "WS", previewLevel.Theme, 46);
            };
            updatePreview();
            input.TextChanged += (s, e) =>
            {
                updatePreview();
                offlineBtn.Visibility = Visibility.Collapsed;
                string val = CleanNickname(input.Text);
                if (val.Length == 0)
                {
                    status.Text = "От 2 до 24 символов: буквы, цифры, пробел, дефис или _.";
                    status.Foreground = Theme("Muted");
                }
                else if (!IsValidNickname(val))
                {
                    status.Text = "Нужно от 2 до 24 символов (буквы, цифры, пробел, дефис или _), начинаться с буквы или цифры.";
                    status.Foreground = Accent("peach");
                }
                else
                {
                    status.Text = "Ник подходит по формату — нажми кнопку, чтобы проверить уникальность и закрепить его.";
                    status.Foreground = Theme("Mint");
                }
            };

            Action finishEntry = () =>
            {
                UpdateHeader();
                if (afterSuccess != null) OpenCoursePage(afterSuccess);
                else OpenCoursePage(ShowOverview);
                if (!isRename && !progress.Data.GuideCompleted && StudyLevel != null)
                    ShowAstronautGuide(0);
            };

            offlineBtn.Click += (s, e) =>
            {
                string alias = CleanNickname(input.Text);
                if (!IsValidNickname(alias)) return;
                progress.PrepareRankingIdentity();
                progress.SetRankingName(alias);
                ShowNotice("Ник «" + alias + "» сохранён локально и автоматически отправится в рейтинг при подключении.");
                finishEntry();
            };

            submit.Click += async (s, e) =>
            {
                string alias = CleanNickname(input.Text);
                if (!IsValidNickname(alias))
                {
                    status.Text = "В нике нужно от 2 до 24 букв, цифр, пробелов, дефисов или подчёркиваний.";
                    status.Foreground = Accent("peach");
                    input.Focus();
                    return;
                }
                if (!progress.PrepareRankingIdentity())
                {
                    status.Text = "Windows не смогла сохранить данные профиля. Попробуй ещё раз.";
                    status.Foreground = Accent("peach");
                    return;
                }
                submit.IsEnabled = false;
                input.IsEnabled = false;
                offlineBtn.Visibility = Visibility.Collapsed;
                status.Text = "Проверяем, свободен ли ник «" + alias + "», и регистрируем в рейтинге…";
                status.Foreground = Theme("Violet");
                try
                {
                    bool sameAsOwn = !string.IsNullOrEmpty(progress.Data.RankingName) &&
                        string.Equals(progress.Data.RankingName, alias, StringComparison.OrdinalIgnoreCase);
                    if (isRename && sameAsOwn)
                    {
                        ShowNotice("Ник не изменился.");
                        finishEntry();
                        return;
                    }
                    if (isRename && !progress.CanAffordRename)
                    {
                        status.Text = "Недостаточно очков для смены ника (нужно " + PointsText(progress.NextRenameCost) + ").";
                        status.Foreground = Accent("peach");
                        input.IsEnabled = true;
                        return;
                    }
                    var wallet = await rankingClient.Publish(progress.Data, alias, RankingLevel(), !sameAsOwn);
                    if (body != view) return;
                    if (isRename)
                    {
                        int charged = progress.NextRenameCost;
                        progress.StoreWallet(wallet);
                        progress.SetRankingName(alias);
                        cachedRankingPlayers = null;
                        ShowNotice(charged > 0
                            ? "Ник обновлён: «" + alias + "»! Списано " + PointsText(charged) + "."
                            : "Ник обновлён бесплатно: «" + alias + "» закреплён за тобой!");
                    }
                    else
                    {
                        progress.SetRankingName(alias);
                        cachedRankingPlayers = null;
                        ShowNotice("Добро пожаловать, " + alias + "! Ник закреплён за тобой в общем рейтинге.");
                    }
                    finishEntry();
                }
                catch (NicknameTakenException)
                {
                    if (body != view) return;
                    status.Text = "Ник «" + alias + "» уже занят другим игроком! Придумай другой уникальный ник.";
                    status.Foreground = Color("#FF94B4");
                    submit.IsEnabled = true;
                    input.IsEnabled = true;
                    input.Focus();
                    input.SelectAll();
                }
                catch (Exception error)
                {
                    if (!(error is HttpRequestException || error is TaskCanceledException ||
                        error is InvalidOperationException || error is ArgumentException)) throw;
                    if (body != view) return;
                    if (!isRename)
                    {
                        progress.SetRankingName(alias);
                        ShowNotice("Ник «" + alias + "» сохранён локально — в общий рейтинг он добавится автоматически при подключении.");
                        finishEntry();
                        return;
                    }
                    status.Text = "Сервер рейтинга сейчас недоступен — не удалось проверить уникальность ника. Проверь интернет и попробуй снова.";
                    status.Foreground = Accent("peach");
                    submit.IsEnabled = true;
                    input.IsEnabled = true;
                }
            };

            var actionButtons = new List<UIElement> { submit, offlineBtn };
            if (cancelBtn != null) actionButtons.Add(cancelBtn);
            var cardItems = new List<UIElement> { topChip, heading, desc };
            if (priceBanner != null) cardItems.Add(priceBanner);
            cardItems.Add(previewCard);
            cardItems.Add(Field("Твой уникальный ник", input));
            cardItems.Add(status);
            cardItems.Add(WrapActions(actionButtons.ToArray()));
            var cardContent = Stack(cardItems.ToArray());
            var heroCard = Card(cardContent, 26);
            heroCard.Background = Theme("HeroGlass");
            heroCard.BorderBrush = Theme("Border");
            heroCard.Margin = new Thickness(0, 16, 0, 0);
            AnimateEntrance(heroCard, 0, 14, 320);
            body.Children.Add(heroCard);
            Focus(input);
        }

        private void ShowRanking()
        {
            ShowRanking(true);
        }

        private async void ShowRanking(bool reload)
        {
            if (string.IsNullOrEmpty(progress.Data.RankingName))
            {
                ShowAccount();
                return;
            }

            var view = Page("ranking", 1020);

            // Hero header
            var totalLabel = Caption("Загружаем всех игроков Wordspace…", 3);
            var refreshBtn = Button("Обновить", () => { }, "Action", "repeat");
            var renameBtn = Button("Сменить ник", () => ShowNicknameSetup(ShowRanking, true), "Action", "user");
            refreshBtn.MinHeight = 38;
            refreshBtn.Padding = new Thickness(12, 6, 12, 6);
            refreshBtn.Margin = new Thickness(0, 0, 8, 0);
            renameBtn.MinHeight = 38;
            renameBtn.Padding = new Thickness(12, 6, 12, 6);
            var heroButtons = Row(refreshBtn, renameBtn);
            heroButtons.VerticalAlignment = VerticalAlignment.Center;

            var heroLeft = Columns(GridLength.Auto, new GridLength(14), Star());
            Put(heroLeft, Badge("trophy", "yellow", 48), 0, 0);
            Put(heroLeft, Stack(Text("Общий рейтинг игроков", 28, null, true), totalLabel), 0, 2);

            Grid heroLayout;
            if (compact)
            {
                heroButtons.Margin = new Thickness(0, 12, 0, 0);
                heroLayout = Columns(Star());
                Put(heroLayout, Stack(heroLeft, heroButtons), 0, 0);
            }
            else
            {
                heroLayout = Columns(Star(), new GridLength(14), GridLength.Auto);
                Put(heroLayout, heroLeft, 0, 0);
                Put(heroLayout, heroButtons, 0, 2);
            }
            var heroInner = new Grid();
            heroInner.Children.Add(heroLayout);
            heroInner.Children.Add(new Border
            {
                Height = 1, VerticalAlignment = VerticalAlignment.Top, Background = Theme("GlassReflection"),
                Margin = new Thickness(4, -20, 4, 0), IsHitTestVisible = false
            });
            var heroCard = Card(heroInner, 20);
            heroCard.Background = Theme("HeroGlass");
            heroCard.Margin = new Thickness(0, 0, 0, 14);
            AnimateEntrance(heroCard, 0, 10, 260);
            body.Children.Add(heroCard);

            var selfHost = Stack();
            body.Children.Add(selfHost);

            // Search & Level filter bar
            var searchBox = new TextBox { Text = rankingSearch, MaxLength = 40 };
            AutomationProperties.SetName(searchBox, "Поиск игрока по нику");
            var levelPills = new WrapPanel { VerticalAlignment = VerticalAlignment.Bottom };
            var filterGrid = compact ? Columns(Star()) : Columns(Star(1.2), new GridLength(14), Star(1.4));
            Put(filterGrid, Field("Поиск по нику", searchBox), 0, 0);
            if (compact)
            {
                levelPills.Margin = new Thickness(0, 10, 0, 0);
                var filterWrap = Stack(Field("Поиск по нику", searchBox), levelPills);
                filterWrap.Margin = new Thickness(0, 0, 0, 14);
                body.Children.Add(filterWrap);
            }
            else
            {
                Put(filterGrid, levelPills, 0, 2);
                filterGrid.Margin = new Thickness(0, 0, 0, 14);
                body.Children.Add(filterGrid);
            }

            var boardHost = Stack();
            body.Children.Add(boardHost);

            Action renderBoard = null;
            Action rebuildPills = () =>
            {
                levelPills.Children.Clear();
                Action<string, string, string> addPill = (id, label, theme) =>
                {
                    bool active = rankingLevelFilter == id;
                    var pill = Button(label, () =>
                    {
                        rankingLevelFilter = id;
                        if (renderBoard != null) renderBoard();
                    }, active ? "Primary" : "Pill");
                    pill.Margin = new Thickness(0, 0, 6, 4);
                    if (!active && theme != null) pill.Foreground = Accent(theme);
                    levelPills.Children.Add(pill);
                };
                addPill("", "Все уровни", null);
                foreach (var lvl in CourseLevel.All) addPill(lvl.Id, lvl.Id, lvl.Theme);
            };

            renderBoard = () =>
            {
                rebuildPills();
                selfHost.Children.Clear();
                boardHost.Children.Clear();
                var players = cachedRankingPlayers;
                if (players == null) return;

                string myName = progress.Data.RankingName ?? "";
                int total = players.Length;
                totalLabel.Text = lastRankingSyncError == "taken"
                    ? "Ник «" + myName + "» уже занят другим игроком — нажми «Сменить ник», чтобы синхронизироваться"
                    : lastRankingSyncError == "offline"
                    ? "Сохранённый рейтинг (" + total + ") · обновится при подключении к серверу"
                    : "Все игроки Wordspace · Участников: " + total + " · Сервер подключён";

                int myIndex = -1;
                for (int i = 0; i < players.Length; i++)
                {
                    if (string.Equals(players[i].name, myName, StringComparison.OrdinalIgnoreCase))
                    {
                        myIndex = i;
                        break;
                    }
                }
                selfHost.Children.Add(BuildSelfRankingCard(players, myIndex));

                if (players.Length == 0)
                {
                    boardHost.Children.Add(Card(Stack(
                        Text("Рейтинг пока пуст", 20, null, true),
                        Caption("Как только игроки выберут ник, они сразу появятся здесь.", 4)), 20));
                    return;
                }

                string normSearch = Quiz.Normalize(rankingSearch);
                bool filtered = normSearch.Length > 0 || rankingLevelFilter.Length > 0;
                int maxPoints = Math.Max(1, players[0].points);

                if (!filtered)
                {
                    boardHost.Children.Add(BuildRankingPodium(players, myName));
                    if (players.Length > 3)
                    {
                        var listHead = Columns(Star(), GridLength.Auto);
                        listHead.Margin = new Thickness(2, 16, 2, 8);
                        Put(listHead, Text("Все игроки", 19, null, true), 0, 0);
                        Put(listHead, Caption("С 4 по " + players.Length + " место", 3), 0, 1);
                        boardHost.Children.Add(listHead);

                        var rows = Stack();
                        for (int i = 3; i < players.Length; i++)
                        {
                            var rowCard = BuildRankingRow(players[i], i + 1, maxPoints, myName);
                            if (i < 22) AnimateEntrance(rowCard, (i - 3) * 28, 10, 260);
                            rows.Children.Add(rowCard);
                        }
                        boardHost.Children.Add(rows);
                    }
                    return;
                }

                var matched = new List<Tuple<int, RankingPlayer>>();
                for (int i = 0; i < players.Length; i++)
                {
                    var p = players[i];
                    bool levelOk = rankingLevelFilter.Length == 0 || string.Equals(p.level, rankingLevelFilter, StringComparison.OrdinalIgnoreCase);
                    bool nameOk = normSearch.Length == 0 || Quiz.Normalize(p.name).Contains(normSearch);
                    if (levelOk && nameOk) matched.Add(Tuple.Create(i + 1, p));
                }

                var filteredHead = Columns(Star(), GridLength.Auto);
                filteredHead.Margin = new Thickness(2, 4, 2, 8);
                Put(filteredHead, Text("Найдено игроков: " + matched.Count + " из " + players.Length, 17, null, true), 0, 0);
                var clearFilter = Button("Сбросить фильтр", () =>
                {
                    rankingSearch = "";
                    rankingLevelFilter = "";
                    searchBox.Text = "";
                    renderBoard();
                }, "Nav");
                Put(filteredHead, clearFilter, 0, 1);
                boardHost.Children.Add(filteredHead);

                if (matched.Count == 0)
                {
                    boardHost.Children.Add(Card(Caption("Игроки по такому запросу не найдены.", 0), 18));
                    return;
                }

                var filteredRows = Stack();
                for (int idx = 0; idx < matched.Count; idx++)
                {
                    var entry = matched[idx];
                    var rowCard = BuildRankingRow(entry.Item2, entry.Item1, maxPoints, myName);
                    if (idx < 20) AnimateEntrance(rowCard, idx * 24, 9, 240);
                    filteredRows.Children.Add(rowCard);
                }
                boardHost.Children.Add(filteredRows);
            };

            searchBox.TextChanged += (s, e) =>
            {
                rankingSearch = searchBox.Text;
                if (cachedRankingPlayers != null) renderBoard();
            };

            Func<Task> loadAll = async () =>
            {
                refreshBtn.IsEnabled = false;
                if (cachedRankingPlayers == null)
                {
                    var disk = LoadRankingDiskCache();
                    if (disk != null && disk.Length > 0)
                    {
                        cachedRankingPlayers = MergeSelfIntoPlayers(disk);
                        renderBoard();
                    }
                    else
                    {
                        boardHost.Children.Clear();
                        boardHost.Children.Add(Card(Stack(
                            Text("Загружаем рейтинг…", 18, Theme("Violet"), true),
                            Caption("Синхронизируем твой результат и получаем список всех игроков.", 3)), 20));
                    }
                }
                try
                {
                    await SyncRankingSilently();
                    var players = await rankingClient.Read();
                    if (body != view) return;
                    if (lastRankingSyncError == "offline") lastRankingSyncError = "";
                    UpdateServerStatus(true);
                    var merged = MergeSelfIntoPlayers(players);
                    SaveRankingDiskCache(merged);
                    cachedRankingPlayers = merged;
                    renderBoard();
                }
                catch (Exception error)
                {
                    if (!(error is HttpRequestException || error is TaskCanceledException ||
                        error is InvalidOperationException || error is ArgumentException)) throw;
                    if (body != view) return;
                    UpdateServerStatus(false);
                    var fallback = MergeSelfIntoPlayers(cachedRankingPlayers ?? LoadRankingDiskCache());
                    cachedRankingPlayers = fallback;
                    renderBoard();
                    totalLabel.Text = fallback.Length > 1
                        ? "Сохранённый рейтинг (" + fallback.Length + ") · обновится при подключении к серверу"
                        : "Локальный рейтинг · общий список синхронизируется автоматически при подключении";
                }
                finally
                {
                    if (body == view) refreshBtn.IsEnabled = true;
                }
            };

            refreshBtn.Click += async (s, e) => await loadAll();
            rebuildPills();
            if (cachedRankingPlayers != null) renderBoard();
            if (reload) await loadAll();
            else if (cachedRankingPlayers == null) await loadAll();
        }

        private void EnableProfileLink(Border card)
        {
            card.Cursor = System.Windows.Input.Cursors.Hand;
            card.Focusable = true;
            card.ToolTip = "Открыть мой профиль";
            AutomationProperties.SetName(card, "Открыть мой профиль");
            card.MouseLeftButtonUp += (sender, e) =>
            {
                e.Handled = true;
                OpenCoursePage(ShowProgress);
            };
            card.KeyDown += (sender, e) =>
            {
                if (e.Key != System.Windows.Input.Key.Enter && e.Key != System.Windows.Input.Key.Space) return;
                e.Handled = true;
                OpenCoursePage(ShowProgress);
            };
        }

        private Border BuildSelfRankingCard(RankingPlayer[] players, int myIndex)
        {
            string myName = progress.Data.RankingName ?? "";
            var myLvl = RankingLevel();
            int myPoints = myIndex >= 0 ? Math.Max(players[myIndex].points, progress.Data.Points) : progress.Data.Points;
            string placeText = myIndex >= 0 ? "#" + (myIndex + 1) : "—";
            string subLine;
            Border chaseMeter = null;
            if (myIndex == 0)
            {
                subLine = "Ты на 1-м месте — лидер Wordspace!";
            }
            else if (myIndex > 0)
            {
                var above = players[myIndex - 1];
                int diff = Math.Max(1, above.points - myPoints + 1);
                subLine = "До #" + myIndex + " (" + above.name + ") осталось " + PointsText(diff);
                chaseMeter = Meter(myPoints, Math.Max(1, above.points), Accent(myLvl.Theme), "До следующего места", 5);
                chaseMeter.Margin = new Thickness(0, 7, 0, 0);
            }
            else
            {
                subLine = "Твой результат синхронизируется с общим рейтингом.";
            }

            var meTag = new Border
            {
                Background = Tint("mint"),
                BorderBrush = Color("#5CA886"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(8, 2, 8, 2),
                Margin = new Thickness(8, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = Text("Это ты", 11, Theme("Mint"), true)
            };
            var nameLine = Row(Text(myName, 18, null, true), meTag);
            var middle = Stack(nameLine, Caption(subLine, 2));
            if (chaseMeter != null) middle.Children.Add(chaseMeter);

            var rightStats = Stack(
                Text(placeText, 24, myIndex == 0 ? Accent("yellow") : Theme("Mint"), true),
                Caption(PointsText(myPoints), 0));
            ((TextBlock)rightStats.Children[0]).HorizontalAlignment = HorizontalAlignment.Right;
            ((TextBlock)rightStats.Children[1]).HorizontalAlignment = HorizontalAlignment.Right;
            rightStats.VerticalAlignment = VerticalAlignment.Center;

            var grid = Columns(GridLength.Auto, new GridLength(13), Star(), new GridLength(12), GridLength.Auto, new GridLength(14), GridLength.Auto);
            Put(grid, AvatarCircle(myName, myLvl.Theme, 48), 0, 0);
            Put(grid, middle, 0, 2);
            Put(grid, LevelChip(myLvl.Id), 0, 4);
            Put(grid, rightStats, 0, 6);

            var card = Card(grid, 15);
            card.Background = Theme("SurfaceElevated");
            card.BorderBrush = myIndex == 0 ? Accent("yellow") : Accent(myLvl.Theme);
            card.Margin = new Thickness(0, 0, 0, 14);
            EnableProfileLink(card);
            AnimateEntrance(card, 35, 10, 280);
            return card;
        }

        private Grid BuildRankingPodium(RankingPlayer[] players, string myName)
        {
            var podium = new Grid { Margin = new Thickness(-6, 4, -6, 4) };
            int count = Math.Min(3, players.Length);
            int[] order = count == 1 ? new[] { 0 } : count == 2 ? new[] { 1, 0 } : new[] { 1, 0, 2 };
            for (int c = 0; c < order.Length; c++) podium.ColumnDefinitions.Add(new ColumnDefinition { Width = Star() });

            for (int col = 0; col < order.Length; col++)
            {
                int idx = order[col];
                var player = players[idx];
                int place = idx + 1;
                bool isMe = string.Equals(player.name, myName, StringComparison.OrdinalIgnoreCase);

                string medalColor = place == 1 ? "#FFE184" : place == 2 ? "#DCE6F7" : "#F5BC9E";
                string bgTop = place == 1 ? "#3B2D15" : place == 2 ? "#1E2536" : "#331E1B";
                string bgMid = place == 1 ? "#19172B" : place == 2 ? "#131726" : "#1A1424";
                string bgBot = "#0A0B15";
                string badgeLabel = place == 1 ? "1 МЕСТО" : place == 2 ? "2 МЕСТО" : "3 МЕСТО";

                var rankRow = Row();
                rankRow.HorizontalAlignment = HorizontalAlignment.Center;
                if (place == 1)
                {
                    var crown = Glyph("crown", Color(medalColor), 16);
                    crown.Margin = new Thickness(0, 0, 6, 0);
                    rankRow.Children.Add(crown);
                }
                rankRow.Children.Add(Text(badgeLabel, 12, Color(medalColor), true));
                var rankPill = new Border
                {
                    Background = Color(place == 1 ? "#33FFD977" : "#22FFFFFF"),
                    BorderBrush = Color(medalColor),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11),
                    Padding = new Thickness(11, 3, 11, 3),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Child = rankRow
                };

                double avatarSize = place == 1 ? 66 : 54;
                var avatar = AvatarCircle(player.name, "violet", avatarSize,
                    Color(medalColor), Color(place == 1 ? "#34FFD977" : "#22FFFFFF"), Color(medalColor), player.avatar);
                avatar.HorizontalAlignment = HorizontalAlignment.Center;
                avatar.Margin = new Thickness(0, 12, 0, 8);

                var nameText = Text(player.name, place == 1 ? 18 : 16, Theme("Ink"), true);
                nameText.TextAlignment = TextAlignment.Center;
                nameText.HorizontalAlignment = HorizontalAlignment.Center;

                var chip = LevelChip(player.level);
                chip.HorizontalAlignment = HorizontalAlignment.Center;
                chip.Margin = new Thickness(0, 7, 0, 0);

                var pointsText = Text(PointsText(player.points), place == 1 ? 21 : 18, Theme("Mint"), true);
                pointsText.HorizontalAlignment = HorizontalAlignment.Center;
                pointsText.Margin = new Thickness(0, 8, 0, 0);

                var content = Stack(rankPill, avatar, nameText);
                if (isMe)
                {
                    var youLabel = Text("Это ты ★", 12, Theme("Mint"), true);
                    youLabel.HorizontalAlignment = HorizontalAlignment.Center;
                    youLabel.Margin = new Thickness(0, 2, 0, 0);
                    content.Children.Add(youLabel);
                }
                content.Children.Add(chip);
                content.Children.Add(pointsText);

                var card = Card(content, place == 1 ? 20 : 16);
                card.Background = MakeGradient(bgTop, bgMid, bgBot);
                card.BorderBrush = isMe ? Theme("Mint") : Color(medalColor);
                card.BorderThickness = new Thickness(place == 1 || isMe ? 1.8 : 1.1);
                card.Margin = new Thickness(6, place == 1 ? 0 : 18, 6, 0);
                card.VerticalAlignment = VerticalAlignment.Bottom;
                card.MinHeight = place == 1 ? 236 : 210;

                int delay = place == 1 ? 70 : place == 2 ? 140 : 210;
                AnimateEntrance(card, delay, 16, 360);
                if (isMe) EnableProfileLink(card);
                Put(podium, card, 0, col);
            }
            return podium;
        }

        private Border BuildRankingRow(RankingPlayer player, int place, int maxPoints, string myName)
        {
            bool isMe = string.Equals(player.name, myName, StringComparison.OrdinalIgnoreCase);
            var lvlMeta = CourseLevel.Find(player.level) ?? CourseLevel.All[0];

            string rankColor = place == 1 ? "#FFE184" : place == 2 ? "#DCE6F7" : place == 3 ? "#F5BC9E" : null;
            var rankNum = Text("#" + place, 15, rankColor != null ? Color(rankColor) : Theme("Muted"), true);
            rankNum.HorizontalAlignment = HorizontalAlignment.Center;
            rankNum.VerticalAlignment = VerticalAlignment.Center;

            var avatar = AvatarCircle(player.name, lvlMeta.Theme, 38, portrait: player.avatar);
            avatar.VerticalAlignment = VerticalAlignment.Center;

            var nameRow = Row(Text(player.name, 16, Theme("Ink"), true));
            if (isMe)
            {
                var pill = new Border
                {
                    Background = Tint("mint"),
                    BorderBrush = Color("#5CA886"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(7, 1, 7, 1),
                    Margin = new Thickness(7, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = Text("Ты", 11, Theme("Mint"), true)
                };
                nameRow.Children.Add(pill);
            }

            var bar = Meter(player.points, Math.Max(1, maxPoints), isMe ? Theme("Mint") : Accent(lvlMeta.Theme), player.name, 4);
            bar.Margin = new Thickness(0, 6, 0, 0);
            var middle = Stack(nameRow, bar);
            middle.VerticalAlignment = VerticalAlignment.Center;

            var pts = Text(PointsText(player.points), 16, Theme("Mint"), true);
            pts.HorizontalAlignment = HorizontalAlignment.Right;
            pts.VerticalAlignment = VerticalAlignment.Center;

            var row = Columns(new GridLength(42), new GridLength(46), Star(), new GridLength(12), GridLength.Auto, new GridLength(14), new GridLength(108));
            Put(row, rankNum, 0, 0);
            Put(row, avatar, 0, 1);
            Put(row, middle, 0, 2);
            Put(row, LevelChip(lvlMeta.Id), 0, 4);
            Put(row, pts, 0, 6);

            var card = Card(row, 12);
            card.Margin = new Thickness(0, 0, 0, 7);
            if (isMe)
            {
                EnableProfileLink(card);
                card.Background = Color("#A8112822");
                card.BorderBrush = Color("#4B9C7A");
                card.BorderThickness = new Thickness(1.5);
            }
            return card;
        }
    }
}
