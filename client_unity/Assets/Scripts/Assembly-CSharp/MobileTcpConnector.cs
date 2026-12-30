// MobileTcpConnector — MOD X - H TEAM (ModX_Game).
// Hỗ trợ nối TCP đa tầng IPv4 + IPv6 (NAT64/4G/5G) + IP dự phòng TeaMobi trên Android/iOS,
// giữ nguyên 100% hành vi gốc trên Windows PC.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public static class MobileTcpConnector
{
    public static volatile string LastError = string.Empty;

    private static readonly Dictionary<string, string> FallbackIps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "dragon1.teamobi.com", "112.213.94.23" },
        { "dragon2.teamobi.com", "210.211.109.161" },
        { "dragon3.teamobi.com", "112.213.85.88" },
        { "dragon4.teamobi.com", "27.0.12.164" },
        { "dragon5.teamobi.com", "27.0.12.16" },
        { "dragon6.teamobi.com", "27.0.12.173" },
        { "dragon7.teamobi.com", "112.213.94.223" },
        { "dragon10.teamobi.com", "27.0.14.66" },
        { "dragon11.teamobi.com", "112.213.85.35" },
        { "dragonwar.teamobi.com", "27.0.12.173" },
        { "dragon.indonaga.com", "52.74.230.22" }
    };

    public static TcpClient Connect(string host, int port, int perAttemptTimeoutMs = 5000)
    {
        if (string.IsNullOrEmpty(host))
        {
            LastError = "empty host";
            throw new IOException("Empty host");
        }

        // Windows PC: giữ nguyên 100% hành vi gốc
        if (Main.isPC)
        {
            TcpClient pcTcp = new TcpClient();
            pcTcp.NoDelay = true;
            pcTcp.Connect(host, port);
            LastError = string.Empty;
            return pcTcp;
        }

        List<IPAddress> candidates = BuildCandidates(host);
        string lastReason = "no address";

        for (int i = 0; i < candidates.Count; i++)
        {
            IPAddress addr = candidates[i];
            TcpClient tcp = TryConnectAddress(addr, port, perAttemptTimeoutMs, out lastReason);
            if (tcp != null)
            {
                LastError = string.Empty;
                return tcp;
            }
        }

        // Thử lần cuối bằng DualMode IPv6 trực tiếp với hostname (hỗ trợ mạng 4G/5G IPv6 NAT64 Android)
        TcpClient fallbackDual = TryConnectHostDualMode(host, port, perAttemptTimeoutMs, out string dualErr);
        if (fallbackDual != null)
        {
            LastError = string.Empty;
            return fallbackDual;
        }
        if (!string.IsNullOrEmpty(dualErr))
        {
            lastReason = dualErr;
        }

        LastError = string.Concat(host, ":", port.ToString(), " - ", lastReason);
        UnityEngine.Debug.LogWarning("[MobileTcpConnector] Connect failed: " + LastError);
        throw new IOException(LastError);
    }

    private static List<IPAddress> BuildCandidates(string host)
    {
        List<IPAddress> list = new List<IPAddress>(6);
        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        IPAddress parsed;
        if (IPAddress.TryParse(host, out parsed))
        {
            AddUnique(list, seen, parsed);
            if (parsed.AddressFamily == AddressFamily.InterNetwork)
            {
                try { AddUnique(list, seen, parsed.MapToIPv6()); } catch { }
            }
            return list;
        }

        try
        {
            IPAddress[] resolved = Dns.GetHostAddresses(host);
            if (resolved != null)
            {
                // Ưu tiên IPv4 trước, sau đó IPv6 (NAT64 / dual-stack)
                for (int i = 0; i < resolved.Length; i++)
                {
                    if (resolved[i].AddressFamily == AddressFamily.InterNetwork)
                    {
                        AddUnique(list, seen, resolved[i]);
                    }
                }
                for (int i = 0; i < resolved.Length; i++)
                {
                    if (resolved[i].AddressFamily == AddressFamily.InterNetworkV6)
                    {
                        AddUnique(list, seen, resolved[i]);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogWarning("[MobileTcpConnector] DNS failed for " + host + ": " + ex.Message);
        }

        string fallbackIpStr;
        if (FallbackIps.TryGetValue(host, out fallbackIpStr) && IPAddress.TryParse(fallbackIpStr, out IPAddress fbIp))
        {
            AddUnique(list, seen, fbIp);
            if (fbIp.AddressFamily == AddressFamily.InterNetwork)
            {
                try { AddUnique(list, seen, fbIp.MapToIPv6()); } catch { }
            }
        }

        return list;
    }

    private static void AddUnique(List<IPAddress> list, HashSet<string> seen, IPAddress ip)
    {
        if (ip == null) return;
        string key = ip.AddressFamily.ToString() + ":" + ip.ToString();
        if (seen.Add(key))
        {
            list.Add(ip);
        }
    }

    private static TcpClient TryConnectAddress(IPAddress addr, int port, int timeoutMs, out string error)
    {
        error = string.Empty;
        TcpClient tcp = null;
        try
        {
            tcp = new TcpClient(addr.AddressFamily);
            if (addr.AddressFamily == AddressFamily.InterNetworkV6)
            {
                try { tcp.Client.DualMode = true; } catch { }
            }
            tcp.NoDelay = true;
            IAsyncResult ar = tcp.BeginConnect(addr, port, null, null);
            bool signaled = ar.AsyncWaitHandle.WaitOne(timeoutMs, false);
            if (!signaled)
            {
                error = "timeout(" + addr + ")";
                SafeClose(tcp);
                return null;
            }
            tcp.EndConnect(ar);
            if (!tcp.Connected)
            {
                error = "not-connected(" + addr + ")";
                SafeClose(tcp);
                return null;
            }
            return tcp;
        }
        catch (Exception ex)
        {
            error = ex.GetType().Name + ":" + ex.Message;
            SafeClose(tcp);
            return null;
        }
    }

    private static TcpClient TryConnectHostDualMode(string host, int port, int timeoutMs, out string error)
    {
        error = string.Empty;
        TcpClient tcp = null;
        try
        {
            tcp = new TcpClient(AddressFamily.InterNetworkV6);
            tcp.Client.DualMode = true;
            tcp.NoDelay = true;
            IAsyncResult ar = tcp.BeginConnect(host, port, null, null);
            bool signaled = ar.AsyncWaitHandle.WaitOne(timeoutMs, false);
            if (!signaled)
            {
                error = "dual-timeout";
                SafeClose(tcp);
                return null;
            }
            tcp.EndConnect(ar);
            if (!tcp.Connected)
            {
                error = "dual-not-connected";
                SafeClose(tcp);
                return null;
            }
            return tcp;
        }
        catch (Exception ex)
        {
            error = ex.GetType().Name + ":" + ex.Message;
            SafeClose(tcp);
            return null;
        }
    }

    private static void SafeClose(TcpClient tcp)
    {
        if (tcp == null) return;
        try { tcp.Close(); } catch { }
    }
}
