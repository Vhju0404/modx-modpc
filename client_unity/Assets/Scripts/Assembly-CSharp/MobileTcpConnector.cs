// MobileTcpConnector — MOD X - H TEAM (ModX_Game).
// Kết nối TCP tối ưu cho cả Windows PC và Android/iOS: ưu tiên Fresh DNS (1.1.1.1 / 8.8.8.8) chống kẹt IP cũ khi server đổi IP,
// timeout cứng mỗi lần thử (không treo 21s), tự xóa cache DNS khi lỗi và bật TCP KeepAlive.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public static class MobileTcpConnector
{
    public static volatile string LastError = string.Empty;

    public static TcpClient Connect(string host, int port, int perAttemptTimeoutMs = 5000)
    {
        if (string.IsNullOrEmpty(host))
        {
            LastError = "empty host";
            throw new IOException("Empty host");
        }

        List<IPAddress> candidates = FreshDnsResolver.ResolveFresh(host, !Main.isPC);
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

        // Thử lần cuối bằng DualMode IPv6 trực tiếp với hostname (hỗ trợ mạng 4G/5G IPv6 NAT64 trên Mobile)
        if (!Main.isPC)
        {
            string dualErr;
            TcpClient fallbackDual = TryConnectHostDualMode(host, port, perAttemptTimeoutMs, out dualErr);
            if (fallbackDual != null)
            {
                LastError = string.Empty;
                return fallbackDual;
            }
            if (!string.IsNullOrEmpty(dualErr))
            {
                lastReason = dualErr;
            }
        }

        FreshDnsResolver.Invalidate(host);
        LastError = string.Concat(host, ":", port.ToString(), " - ", lastReason);
        UnityEngine.Debug.LogWarning("[MobileTcpConnector] Connect failed: " + LastError);
        throw new IOException(LastError);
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
            ServerDirectoryHelper.EnableTcpKeepAlive(tcp);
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
            ServerDirectoryHelper.EnableTcpKeepAlive(tcp);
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
