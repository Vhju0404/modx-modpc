// ProxyTunnelHelper — MOD X - H TEAM (ModX_Game).
// Parse đa định dạng Proxy (khớp 1-1 Go src/account/proxy.go) và kết nối HTTP CONNECT / SOCKS5 chuẩn RFC 1928 + 1929.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

public static class ProxyTunnelHelper
{
    private const int HandshakeTimeoutMs = 15000;
    private const int MaxHttpHeaderBytes = 4096;
    private const int ProbeTimeoutMs = 6000;
    private const long ProbeIntervalMs = 60000;
    private const int AutoRotateFailThreshold = 3;
    private static readonly Regex StickySessionRegex = new Regex("(-session-|_session_|session=)([A-Za-z0-9]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private const string StickyAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";
    private static readonly string[] IpEchoHosts = new string[]
    {
        "api.ipify.org",
        "ipv4.icanhazip.com",
        "checkip.amazonaws.com"
    };

    private static volatile string resolvedExitIp = string.Empty;
    private static volatile string activeProxyKey = string.Empty;
    private static long lastProbeMs;
    private static int probeInFlight;
    private static int consecutiveFailCount;

    public static bool ParseProxy(string raw, out string scheme, out string host, out int port, out string user, out string pass)
    {
        scheme = string.Empty;
        host = string.Empty;
        port = 0;
        user = string.Empty;
        pass = string.Empty;
        if (string.IsNullOrEmpty(raw))
        {
            return false;
        }
        string s = raw.Trim();
        if (s.Length == 0 || string.Equals(s, "null", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        if (s.IndexOf('\r') >= 0 || s.IndexOf('\n') >= 0 || s.IndexOf('|') >= 0)
        {
            return false;
        }

        int urlIdx = s.IndexOf("://", StringComparison.Ordinal);
        if (urlIdx >= 0)
        {
            if (!TryNormalizeScheme(s.Substring(0, urlIdx).Trim().ToLowerInvariant(), out scheme))
            {
                return false;
            }
            string rest = s.Substring(urlIdx + 3).TrimEnd('/');
            if (rest.Length == 0)
            {
                return false;
            }
            int at = rest.LastIndexOf('@');
            if (at >= 0)
            {
                return BuildFromHostPortUserInfo(scheme, rest.Substring(at + 1), rest.Substring(0, at), true, out host, out port, out user, out pass);
            }
            return BuildFromHostPortUserInfo(scheme, rest, string.Empty, false, out host, out port, out user, out pass);
        }

        // 2. Kiểm tra dạng chuẩn scheme:host:port[:user:pass] TRƯỚC nhánh '@' để mật khẩu chứa '@' không bị cắt nhầm khi round-trip.
        int preColon = s.IndexOf(':');
        if (preColon > 0)
        {
            string preTok = s.Substring(0, preColon).Trim().ToLowerInvariant();
            string preScheme;
            if (TryNormalizeScheme(preTok, out preScheme))
            {
                string[] preParts = s.Substring(preColon + 1).Split(new char[] { ':' }, 4);
                int prePort;
                if ((preParts.Length == 2 || preParts.Length == 4)
                    && int.TryParse(preParts[1], out prePort) && prePort >= 1 && prePort <= 65535
                    && preParts[0].IndexOf('@') < 0)
                {
                    scheme = preScheme;
                    if (preParts.Length == 2)
                    {
                        return ValidateFields(scheme, preParts[0], preParts[1], string.Empty, string.Empty, out host, out port, out user, out pass);
                    }
                    return ValidateFields(scheme, preParts[0], preParts[1], preParts[2], preParts[3], out host, out port, out user, out pass);
                }
            }
        }

        int atNoUrl = s.LastIndexOf('@');
        if (atNoUrl >= 0)
        {
            string left = s.Substring(0, atNoUrl);
            string hostPort = s.Substring(atNoUrl + 1);
            scheme = "http";
            int c = left.IndexOf(':');
            if (c > 0)
            {
                string cand = left.Substring(0, c).Trim().ToLowerInvariant();
                string norm;
                if (TryNormalizeScheme(cand, out norm))
                {
                    string afterPrefix = left.Substring(c + 1);
                    if (afterPrefix.IndexOf(':') >= 0)
                    {
                        scheme = norm;
                        left = afterPrefix;
                    }
                }
                else if (IsUnsupportedScheme(cand))
                {
                    return false;
                }
            }
            return BuildFromHostPortUserInfo(scheme, hostPort, left, true, out host, out port, out user, out pass);
        }

        int firstColon = s.IndexOf(':');
        if (firstColon <= 0)
        {
            return false;
        }
        string firstTok = s.Substring(0, firstColon).Trim().ToLowerInvariant();
        string explicitScheme;
        if (TryNormalizeScheme(firstTok, out explicitScheme))
        {
            scheme = explicitScheme;
            string[] parts = s.Substring(firstColon + 1).Split(new char[] { ':' }, 4);
            if (parts.Length == 2)
            {
                return ValidateFields(scheme, parts[0], parts[1], string.Empty, string.Empty, out host, out port, out user, out pass);
            }
            if (parts.Length == 4)
            {
                return ValidateFields(scheme, parts[0], parts[1], parts[2], parts[3], out host, out port, out user, out pass);
            }
            return false;
        }
        if (IsUnsupportedScheme(firstTok))
        {
            return false;
        }

        scheme = "http";
        string[] rawParts = s.Split(new char[] { ':' }, 4);
        if (rawParts.Length == 2)
        {
            return ValidateFields(scheme, rawParts[0], rawParts[1], string.Empty, string.Empty, out host, out port, out user, out pass);
        }
        if (rawParts.Length == 4)
        {
            return ValidateFields(scheme, rawParts[0], rawParts[1], rawParts[2], rawParts[3], out host, out port, out user, out pass);
        }
        return false;
    }

    private static bool BuildFromHostPortUserInfo(string scheme, string hostPort, string userInfo, bool hasAt, out string host, out int port, out string user, out string pass)
    {
        host = string.Empty;
        port = 0;
        user = string.Empty;
        pass = string.Empty;
        string hp = hostPort.TrimEnd('/');
        int colon = hp.LastIndexOf(':');
        if (colon <= 0)
        {
            return false;
        }
        string rawHost = hp.Substring(0, colon);
        string rawPort = hp.Substring(colon + 1);
        string u = string.Empty;
        string p = string.Empty;
        if (hasAt)
        {
            int uc = userInfo.IndexOf(':');
            if (uc >= 0)
            {
                u = userInfo.Substring(0, uc);
                p = userInfo.Substring(uc + 1);
            }
            else
            {
                u = userInfo;
            }
        }
        return ValidateFields(scheme, rawHost, rawPort, u, p, out host, out port, out user, out pass);
    }

    private static bool ValidateFields(string scheme, string rawHost, string rawPort, string rawUser, string rawPass, out string host, out int port, out string user, out string pass)
    {
        host = string.Empty;
        port = 0;
        user = string.Empty;
        pass = string.Empty;
        if (string.IsNullOrEmpty(rawHost) || rawHost.Trim().Length == 0)
        {
            return false;
        }
        for (int i = 0; i < rawHost.Length; i++)
        {
            char ch = rawHost[i];
            if (ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n' || ch == '/' || ch == '\\' || ch == '@')
            {
                return false;
            }
        }
        if (string.IsNullOrEmpty(rawPort) || rawPort.Trim() != rawPort)
        {
            return false;
        }
        int parsedPort;
        if (!int.TryParse(rawPort, out parsedPort) || parsedPort < 1 || parsedPort > 65535)
        {
            return false;
        }
        string u = rawUser ?? string.Empty;
        string p = rawPass ?? string.Empty;
        if (u.Length == 0 && p.Length > 0)
        {
            return false;
        }
        if (scheme == "socks5" && (Encoding.UTF8.GetByteCount(u) > 255 || Encoding.UTF8.GetByteCount(p) > 255))
        {
            return false;
        }
        host = rawHost;
        port = parsedPort;
        user = u;
        pass = p;
        return true;
    }

    private static bool TryNormalizeScheme(string low, out string norm)
    {
        if (low == "http" || low == "https")
        {
            norm = "http";
            return true;
        }
        if (low == "socks5" || low == "socks5h")
        {
            norm = "socks5";
            return true;
        }
        norm = string.Empty;
        return false;
    }

    private static bool IsUnsupportedScheme(string low)
    {
        return low == "ftp" || low == "ftps" || low == "socks" || low == "socks4" || low == "socks4a" || low == "ssh" || low == "ws" || low == "wss";
    }

    public static bool ConnectViaProxy(TcpClient tcp, ProxyInfo proxy, string targetHost, int targetPort, out string error)
    {
        error = string.Empty;
        if (tcp == null || proxy == null || !proxy.isValid)
        {
            error = "Proxy không hợp lệ";
            return false;
        }
        try
        {
            tcp.SendTimeout = HandshakeTimeoutMs;
            tcp.ReceiveTimeout = HandshakeTimeoutMs;
            IAsyncResult ar = tcp.BeginConnect(proxy.value, proxy.number, null, null);
            if (!ar.AsyncWaitHandle.WaitOne(HandshakeTimeoutMs, false))
            {
                try { tcp.Close(); } catch { }
                error = "Quá thời gian kết nối Proxy (" + HandshakeTimeoutMs + "ms)";
                return false;
            }
            tcp.EndConnect(ar);
            NetworkStream stream = tcp.GetStream();
            bool ok = string.Equals(proxy.name, "http", StringComparison.OrdinalIgnoreCase)
                ? HandshakeHttpConnect(stream, proxy, targetHost, targetPort, out error)
                : HandshakeSocks5(stream, proxy, targetHost, targetPort, out error);
            if (ok)
            {
                tcp.SendTimeout = 0;
                tcp.ReceiveTimeout = 0;
            }
            return ok;
        }
        catch (Exception ex)
        {
            error = ex.GetType().Name + ": " + ex.Message;
            return false;
        }
    }

    private static bool HandshakeHttpConnect(NetworkStream stream, ProxyInfo proxy, string targetHost, int targetPort, out string error)
    {
        error = string.Empty;
        StringBuilder sb = new StringBuilder();
        sb.AppendFormat("CONNECT {0}:{1} HTTP/1.1\r\n", targetHost, targetPort);
        sb.AppendFormat("Host: {0}:{1}\r\n", targetHost, targetPort);
        if (!string.IsNullOrEmpty(proxy.text))
        {
            string auth = proxy.text + ":" + (proxy.extra ?? string.Empty);
            sb.Append("Proxy-Authorization: Basic ").Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(auth))).Append("\r\n");
        }
        sb.Append("\r\n");
        byte[] req = Encoding.UTF8.GetBytes(sb.ToString());
        stream.Write(req, 0, req.Length);
        stream.Flush();

        // Đọc từng byte tới đúng ranh giới \r\n\r\n để không ăn lố sang gói bắt tay của game server.
        byte[] hdrBuf = new byte[MaxHttpHeaderBytes];
        int len = 0;
        bool headerComplete = false;
        while (len < MaxHttpHeaderBytes)
        {
            int b = stream.ReadByte();
            if (b < 0)
            {
                error = "Proxy HTTP đóng kết nối sớm";
                return false;
            }
            hdrBuf[len++] = (byte)b;
            if (len >= 4 && hdrBuf[len - 4] == 13 && hdrBuf[len - 3] == 10 && hdrBuf[len - 2] == 13 && hdrBuf[len - 1] == 10)
            {
                headerComplete = true;
                break;
            }
        }
        if (!headerComplete)
        {
            error = "Phản hồi HTTP CONNECT quá dài hoặc thiếu ranh giới header";
            return false;
        }
        string resp = Encoding.ASCII.GetString(hdrBuf, 0, len);
        int lineEnd = resp.IndexOf('\n');
        string statusLine = lineEnd > 0 ? resp.Substring(0, lineEnd).Trim() : resp.Trim();
        if (statusLine.StartsWith("HTTP/1.", StringComparison.OrdinalIgnoreCase) && statusLine.Contains(" 200"))
        {
            return true;
        }
        error = "Proxy HTTP từ chối: " + statusLine;
        return false;
    }

    private static bool HandshakeSocks5(NetworkStream stream, ProxyInfo proxy, string targetHost, int targetPort, out string error)
    {
        error = string.Empty;
        bool hasAuth = !string.IsNullOrEmpty(proxy.text);
        byte[] greeting = hasAuth ? new byte[] { 5, 2, 0, 2 } : new byte[] { 5, 1, 0 };
        stream.Write(greeting, 0, greeting.Length);
        stream.Flush();

        byte[] greetResp = new byte[2];
        if (!ReadExact(stream, greetResp, 0, 2) || greetResp[0] != 5)
        {
            error = "Phản hồi SOCKS5 greeting không hợp lệ";
            return false;
        }
        if (greetResp[1] == 2)
        {
            if (!hasAuth)
            {
                error = "Proxy SOCKS5 yêu cầu user/pass nhưng chưa cấu hình";
                return false;
            }
            byte[] uBytes = Encoding.UTF8.GetBytes(proxy.text);
            byte[] pBytes = Encoding.UTF8.GetBytes(proxy.extra ?? string.Empty);
            if (uBytes.Length > 255 || pBytes.Length > 255)
            {
                error = "User/pass SOCKS5 vượt quá 255 byte";
                return false;
            }
            byte[] authPkt = new byte[3 + uBytes.Length + pBytes.Length];
            authPkt[0] = 1;
            authPkt[1] = (byte)uBytes.Length;
            Array.Copy(uBytes, 0, authPkt, 2, uBytes.Length);
            authPkt[2 + uBytes.Length] = (byte)pBytes.Length;
            Array.Copy(pBytes, 0, authPkt, 3 + uBytes.Length, pBytes.Length);
            stream.Write(authPkt, 0, authPkt.Length);
            stream.Flush();

            byte[] authResp = new byte[2];
            if (!ReadExact(stream, authResp, 0, 2) || authResp[1] != 0)
            {
                error = "Xác thực SOCKS5 thất bại";
                return false;
            }
        }
        else if (greetResp[1] != 0)
        {
            error = "Proxy SOCKS5 chọn phương thức xác thực không hỗ trợ: " + greetResp[1];
            return false;
        }

        List<byte> req = new List<byte>(32);
        req.Add(5);
        req.Add(1); // CONNECT
        req.Add(0); // RSV
        IPAddress ip;
        if (IPAddress.TryParse(targetHost, out ip))
        {
            byte[] ipBytes = ip.GetAddressBytes();
            req.Add(ipBytes.Length == 16 ? (byte)4 : (byte)1);
            req.AddRange(ipBytes);
        }
        else
        {
            byte[] hostBytes = Encoding.UTF8.GetBytes(targetHost);
            if (hostBytes.Length > 255)
            {
                error = "Tên miền đích quá 255 byte";
                return false;
            }
            req.Add(3);
            req.Add((byte)hostBytes.Length);
            req.AddRange(hostBytes);
        }
        req.Add((byte)((targetPort >> 8) & 0xFF));
        req.Add((byte)(targetPort & 0xFF));
        byte[] reqBytes = req.ToArray();
        stream.Write(reqBytes, 0, reqBytes.Length);
        stream.Flush();

        // RFC 1928: đọc đúng 4 byte đầu (VER, REP, RSV, ATYP) rồi đọc trọn BND.ADDR + BND.PORT theo ATYP.
        byte[] hdr = new byte[4];
        if (!ReadExact(stream, hdr, 0, 4) || hdr[0] != 5)
        {
            error = "Phản hồi SOCKS5 CONNECT không hợp lệ";
            return false;
        }
        if (hdr[1] != 0)
        {
            error = "SOCKS5 CONNECT bị từ chối (REP=" + hdr[1] + ")";
            return false;
        }
        int remaining;
        if (hdr[3] == 1)
        {
            remaining = 6; // IPv4 (4) + port (2)
        }
        else if (hdr[3] == 4)
        {
            remaining = 18; // IPv6 (16) + port (2)
        }
        else if (hdr[3] == 3)
        {
            byte[] dlen = new byte[1];
            if (!ReadExact(stream, dlen, 0, 1))
            {
                error = "Phản hồi SOCKS5 thiếu độ dài tên miền BND.ADDR";
                return false;
            }
            remaining = dlen[0] + 2;
        }
        else
        {
            error = "Phản hồi SOCKS5 trả ATYP không hợp lệ: " + hdr[3];
            return false;
        }
        byte[] tail = new byte[remaining];
        if (!ReadExact(stream, tail, 0, remaining))
        {
            error = "Phản hồi SOCKS5 bị cắt ngắn BND.ADDR/BND.PORT";
            return false;
        }
        return true;
    }

    private static bool ReadExact(NetworkStream stream, byte[] buf, int offset, int count)
    {
        int total = 0;
        while (total < count)
        {
            int n = stream.Read(buf, offset + total, count - total);
            if (n <= 0)
            {
                return false;
            }
            total += n;
        }
        return true;
    }

    public static string GetCurrentExitIp()
    {
        return resolvedExitIp ?? string.Empty;
    }

    public static string BuildCanonical(ProxyInfo proxy)
    {
        if (proxy == null || !proxy.isValid) return string.Empty;
        if (!string.IsNullOrEmpty(proxy.text) || !string.IsNullOrEmpty(proxy.extra))
        {
            return string.Concat(proxy.name, ":", proxy.value, ":", proxy.number.ToString(), ":", proxy.text ?? string.Empty, ":", proxy.extra ?? string.Empty);
        }
        return string.Concat(proxy.name, ":", proxy.value, ":", proxy.number.ToString());
    }

    private static string RandomStickyToken(int len, string avoid)
    {
        byte[] buf = new byte[len];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            for (int attempt = 0; attempt < 8; attempt++)
            {
                rng.GetBytes(buf);
                char[] chars = new char[len];
                for (int i = 0; i < len; i++)
                {
                    chars[i] = StickyAlphabet[buf[i] % StickyAlphabet.Length];
                }
                string cand = new string(chars);
                if (!string.Equals(cand, avoid, StringComparison.OrdinalIgnoreCase))
                {
                    return cand;
                }
            }
        }
        return "s" + (Environment.TickCount & 0x7FFFFFFF).ToString("x");
    }

    private static bool TryRotateField(string input, out string output)
    {
        output = input;
        if (string.IsNullOrEmpty(input)) return false;
        int phIdx = input.IndexOf("{session}", StringComparison.OrdinalIgnoreCase);
        if (phIdx >= 0)
        {
            output = input.Substring(0, phIdx) + RandomStickyToken(8, string.Empty) + input.Substring(phIdx + 9);
            return true;
        }
        Match m = StickySessionRegex.Match(input);
        if (m.Success)
        {
            string oldTok = m.Groups[2].Value;
            string newTok = RandomStickyToken(8, oldTok);
            output = input.Substring(0, m.Groups[2].Index) + newTok + input.Substring(m.Groups[2].Index + m.Groups[2].Length);
            return true;
        }
        return false;
    }

    public static bool HasStickySession(ProxyInfo proxy)
    {
        if (proxy == null || !proxy.isValid) return false;
        string u = proxy.text ?? string.Empty;
        string p = proxy.extra ?? string.Empty;
        return u.IndexOf("{session}", StringComparison.OrdinalIgnoreCase) >= 0
            || p.IndexOf("{session}", StringComparison.OrdinalIgnoreCase) >= 0
            || StickySessionRegex.IsMatch(u)
            || StickySessionRegex.IsMatch(p);
    }

    public static bool TryRotateStickyProxy(ProxyInfo current, out ProxyInfo rotated)
    {
        rotated = current;
        if (current == null || !current.isValid) return false;
        string nextUser;
        if (TryRotateField(current.text, out nextUser))
        {
            string canon = string.Concat(current.name, ":", current.value, ":", current.number.ToString(), ":", nextUser, ":", current.extra ?? string.Empty);
            ProxyInfo next = new ProxyInfo(canon);
            if (next.isValid) { rotated = next; return true; }
        }
        string nextPass;
        if (TryRotateField(current.extra, out nextPass))
        {
            string canon = string.Concat(current.name, ":", current.value, ":", current.number.ToString(), ":", current.text ?? string.Empty, ":", nextPass);
            ProxyInfo next = new ProxyInfo(canon);
            if (next.isValid) { rotated = next; return true; }
        }
        return false;
    }

    /// <summary>Gọi sau mỗi lần bắt tay Proxy (luôn fail-closed, KHÔNG rơi về IP nhà): lỗi 3 lần liên tiếp sẽ tự xoay session IP mới nếu là Proxy sticky.</summary>
    public static bool OnProxyConnectOutcome(AutoController ac, bool success, out string notice)
    {
        notice = string.Empty;
        if (success)
        {
            Interlocked.Exchange(ref consecutiveFailCount, 0);
            return false;
        }
        int fails = Interlocked.Increment(ref consecutiveFailCount);
        if (ac == null || ac.jw_joj == null || !ac.jw_joj.isValid) return false;
        if (fails >= AutoRotateFailThreshold && HasStickySession(ac.jw_joj))
        {
            ProxyInfo next;
            if (TryRotateStickyProxy(ac.jw_joj, out next))
            {
                Interlocked.Exchange(ref consecutiveFailCount, 0);
                ac.jw_joj = next;
                resolvedExitIp = string.Empty;
                activeProxyKey = BuildCanonical(next);
                Interlocked.Exchange(ref lastProbeMs, 0);
                TriggerExitIpProbe(next, true);
                notice = "Proxy lỗi " + fails + " lần — tự xoay session IP mới (fail-closed)";
                return true;
            }
        }
        return false;
    }

    public static bool ApplyLiveProxy(AutoController ac, string rawProxy, out string msg)
    {
        msg = string.Empty;
        if (ac == null) { msg = "AutoController chưa sẵn sàng"; return false; }
        ProxyInfo next = new ProxyInfo(rawProxy);
        if (!next.isValid)
        {
            msg = "Proxy mới không hợp lệ — giữ nguyên Proxy cũ (fail-closed)";
            return false;
        }
        ac.jw_joj = next;
        ac.isUsingProxy = true;
        Interlocked.Exchange(ref consecutiveFailCount, 0);
        resolvedExitIp = string.Empty;
        activeProxyKey = BuildCanonical(next);
        Interlocked.Exchange(ref lastProbeMs, 0);
        TriggerExitIpProbe(next, true);
        msg = "Đã đổi Proxy mới (" + next.value + ":" + next.number + "), đang kết nối lại...";
        return true;
    }

    public static void TriggerExitIpProbe(ProxyInfo proxy, bool force)
    {
        if (proxy == null || !proxy.isValid)
        {
            return;
        }
        string key = BuildCanonical(proxy);
        if (!string.Equals(activeProxyKey, key, StringComparison.Ordinal))
        {
            activeProxyKey = key;
            resolvedExitIp = string.Empty;
            Interlocked.Exchange(ref lastProbeMs, 0);
        }
        long now = Stopwatch.GetTimestamp() * 1000L / Stopwatch.Frequency;
        long prev = Interlocked.Read(ref lastProbeMs);
        if (!force && prev > 0 && (now - prev) < ProbeIntervalMs)
        {
            return;
        }
        if (Interlocked.CompareExchange(ref probeInFlight, 1, 0) != 0)
        {
            return;
        }
        Interlocked.Exchange(ref lastProbeMs, now);
        ProxyInfo snap = proxy;
        ThreadPool.QueueUserWorkItem(delegate
        {
            try
            {
                string ip = FetchExitIpThroughProxy(snap);
                if (!string.IsNullOrEmpty(ip))
                {
                    resolvedExitIp = ip;
                }
            }
            catch
            {
            }
            finally
            {
                Interlocked.Exchange(ref probeInFlight, 0);
            }
        });
    }

    public static string GetHudLabel(AutoController ac)
    {
        ProxyInfo proxy = ac != null ? ac.jw_joj : null;
        if (proxy != null && proxy.isValid)
        {
            TriggerExitIpProbe(proxy, false);
        }
        string ip = resolvedExitIp;
        if (!string.IsNullOrEmpty(ip))
        {
            return "Proxy IP: " + ip;
        }
        if (proxy != null && !string.IsNullOrEmpty(proxy.value))
        {
            return "Proxy: " + proxy.value + ":" + proxy.number;
        }
        return "Đang sử dụng Proxy";
    }

    public static string GetLoadingBanner(AutoController ac)
    {
        return "[" + GetHudLabel(ac) + "]";
    }

    public static string FetchExitIpThroughProxy(ProxyInfo proxy)
    {
        for (int i = 0; i < IpEchoHosts.Length; i++)
        {
            string ip = QuerySingleIpEcho(proxy, IpEchoHosts[i]);
            if (!string.IsNullOrEmpty(ip))
            {
                return ip;
            }
        }
        return string.Empty;
    }

    private static string QuerySingleIpEcho(ProxyInfo proxy, string echoHost)
    {
        using (TcpClient tcp = new TcpClient())
        {
            tcp.NoDelay = true;
            string err;
            if (!ConnectViaProxy(tcp, proxy, echoHost, 80, out err))
            {
                return string.Empty;
            }
            try
            {
                tcp.SendTimeout = ProbeTimeoutMs;
                tcp.ReceiveTimeout = ProbeTimeoutMs;
                NetworkStream ns = tcp.GetStream();
                byte[] req = Encoding.ASCII.GetBytes(
                    "GET / HTTP/1.1\r\nHost: " + echoHost + "\r\nUser-Agent: ModX/1.0\r\nConnection: close\r\n\r\n");
                ns.Write(req, 0, req.Length);
                ns.Flush();

                byte[] buf = new byte[1024];
                int total = 0;
                while (total < buf.Length)
                {
                    int n = ns.Read(buf, total, buf.Length - total);
                    if (n <= 0)
                    {
                        break;
                    }
                    total += n;
                }
                if (total <= 0)
                {
                    return string.Empty;
                }
                string resp = Encoding.ASCII.GetString(buf, 0, total);
                int sep = resp.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                if (sep < 0)
                {
                    return string.Empty;
                }
                string body = resp.Substring(sep + 4).Trim();
                // Nếu proxy/CDN trả chunked encoding (dòng độ dài hex + dòng IP), lấy dòng hợp lệ đầu tiên.
                string[] lines = body.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int k = 0; k < lines.Length; k++)
                {
                    string cand = lines[k].Trim();
                    IPAddress parsed;
                    if (cand.Length >= 7 && cand.Length <= 45 && IPAddress.TryParse(cand, out parsed))
                    {
                        return parsed.ToString();
                    }
                }
            }
            catch
            {
            }
        }
        return string.Empty;
    }
}
