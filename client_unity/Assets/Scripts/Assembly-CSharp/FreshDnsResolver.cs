// FreshDnsResolver — MOD X - H TEAM (ModX_Game).
// Tra cứu DNS tươi trực tiếp qua UDP:53 (1.1.1.1 / 8.8.8.8) với cache ngắn <= 15s và xóa cache tức thì khi lỗi kết nối,
// triệt tiêu lỗi kẹt IP cũ của Windows/ISP/Proxy DNS trên các máy chủ đổi IP liên tục (như Super 3, SV12, SV14, SV15).
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public static class FreshDnsResolver
{
    private const int MinTtlSeconds = 5;
    private const int MaxTtlSeconds = 15;
    private const int MaxCacheEntries = 128;
    private const int UdpReadTimeoutMs = 1200;
    private const int UdpWriteTimeoutMs = 800;

    private static readonly IPEndPoint[] PublicDnsServers = new IPEndPoint[]
    {
        new IPEndPoint(IPAddress.Parse("1.1.1.1"), 53),
        new IPEndPoint(IPAddress.Parse("8.8.8.8"), 53)
    };

    private sealed class CacheEntry
    {
        public IPAddress[] Addrs;
        public long ExpiresAtTicks;
    }

    private static readonly object CacheLock = new object();
    private static readonly Dictionary<string, CacheEntry> Cache = new Dictionary<string, CacheEntry>(StringComparer.OrdinalIgnoreCase);
    private static int roundRobinCounter;
    private static int txIdCounter = 0x4E52;

    public static bool IsPublicFqdn(string host)
    {
        if (string.IsNullOrEmpty(host)) return false;
        string h = host.Trim().TrimEnd('.');
        if (h.Length == 0 || h.Length > 253) return false;
        IPAddress parsed;
        if (IPAddress.TryParse(h, out parsed)) return false;
        if (h.IndexOf('.') < 0) return false;
        string low = h.ToLowerInvariant();
        if (low == "localhost" || low.EndsWith(".localhost", StringComparison.Ordinal) || low.EndsWith(".local", StringComparison.Ordinal))
        {
            return false;
        }
        return true;
    }

    public static void Invalidate(string host)
    {
        if (string.IsNullOrEmpty(host)) return;
        string key = host.Trim().TrimEnd('.').ToLowerInvariant();
        if (key.Length == 0) return;
        lock (CacheLock)
        {
            Cache.Remove(key);
        }
    }

    public static int CachedEntryCount()
    {
        lock (CacheLock)
        {
            return Cache.Count;
        }
    }

    public static byte[] BuildAQuery(string host, ushort txId)
    {
        if (string.IsNullOrEmpty(host)) return null;
        string trimmed = host.Trim().TrimEnd('.');
        if (trimmed.Length == 0 || trimmed.Length > 253) return null;

        List<byte> pkt = new List<byte>(trimmed.Length + 24);
        pkt.Add((byte)(txId >> 8));
        pkt.Add((byte)(txId & 0xFF));
        pkt.Add(0x01);
        pkt.Add(0x00); // standard query, RD=1
        pkt.Add(0x00);
        pkt.Add(0x01); // QDCOUNT=1
        pkt.Add(0x00); pkt.Add(0x00); // ANCOUNT
        pkt.Add(0x00); pkt.Add(0x00); // NSCOUNT
        pkt.Add(0x00); pkt.Add(0x00); // ARCOUNT

        string[] labels = trimmed.Split('.');
        for (int i = 0; i < labels.Length; i++)
        {
            byte[] lb = Encoding.ASCII.GetBytes(labels[i]);
            if (lb.Length == 0 || lb.Length > 63 || lb.Length != labels[i].Length)
            {
                return null;
            }
            for (int j = 0; j < lb.Length; j++)
            {
                if (lb[j] >= 0x80) return null;
            }
            pkt.Add((byte)lb.Length);
            pkt.AddRange(lb);
        }
        pkt.Add(0x00); // root terminator
        pkt.Add(0x00); pkt.Add(0x01); // QTYPE=A
        pkt.Add(0x00); pkt.Add(0x01); // QCLASS=IN
        return pkt.ToArray();
    }

    private static int SkipDnsName(byte[] buf, int len, int pos)
    {
        int steps = 0;
        while (pos < len && steps < 64)
        {
            byte b = buf[pos];
            if (b == 0) return pos + 1;
            if ((b & 0xC0) == 0xC0)
            {
                return (pos + 2 <= len) ? (pos + 2) : -1;
            }
            if ((b & 0xC0) != 0) return -1;
            pos += 1 + b;
            steps++;
        }
        return -1;
    }

    public static List<IPAddress> ParseAResponse(byte[] buf, int length, ushort expectedTxId, out uint minTtl)
    {
        minTtl = MaxTtlSeconds;
        List<IPAddress> outList = new List<IPAddress>();
        if (buf == null || length < 12 || length > buf.Length) return outList;

        ushort txId = (ushort)((buf[0] << 8) | buf[1]);
        ushort flags = (ushort)((buf[2] << 8) | buf[3]);
        if (txId != expectedTxId || (flags & 0x8000) == 0 || (flags & 0x000F) != 0)
        {
            return outList;
        }
        int qdCount = (buf[4] << 8) | buf[5];
        int anCount = (buf[6] << 8) | buf[7];
        if (qdCount > 16 || anCount <= 0 || anCount > 64) return outList;

        int pos = 12;
        for (int i = 0; i < qdCount; i++)
        {
            int next = SkipDnsName(buf, length, pos);
            if (next < 0 || next + 4 > length) return outList;
            pos = next + 4;
        }

        uint bestTtl = uint.MaxValue;
        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < anCount; i++)
        {
            int next = SkipDnsName(buf, length, pos);
            if (next < 0 || next + 10 > length) break;
            ushort rtype = (ushort)((buf[next] << 8) | buf[next + 1]);
            ushort rclass = (ushort)((buf[next + 2] << 8) | buf[next + 3]);
            uint ttl = ((uint)buf[next + 4] << 24) | ((uint)buf[next + 5] << 16) | ((uint)buf[next + 6] << 8) | buf[next + 7];
            int rdlen = (buf[next + 8] << 8) | buf[next + 9];
            int rdataStart = next + 10;
            if (rdataStart + rdlen > length) break;

            if (rtype == 1 && rclass == 1 && rdlen == 4)
            {
                byte[] ipBytes = new byte[4] { buf[rdataStart], buf[rdataStart + 1], buf[rdataStart + 2], buf[rdataStart + 3] };
                if (!(ipBytes[0] == 0 && ipBytes[1] == 0 && ipBytes[2] == 0 && ipBytes[3] == 0))
                {
                    IPAddress ip = new IPAddress(ipBytes);
                    if (seen.Add(ip.ToString()))
                    {
                        outList.Add(ip);
                        if (ttl < bestTtl) bestTtl = ttl;
                    }
                }
            }
            pos = rdataStart + rdlen;
        }

        if (outList.Count > 0 && bestTtl != uint.MaxValue)
        {
            minTtl = bestTtl;
        }
        return outList;
    }

    public static List<IPAddress> QueryUdpDnsASync(string host, out uint minTtl)
    {
        minTtl = MaxTtlSeconds;
        ushort txId = (ushort)(Interlocked.Increment(ref txIdCounter) & 0xFFFF);
        if (txId == 0) txId = 1;
        byte[] query = BuildAQuery(host, txId);
        if (query == null) return null;

        try
        {
            using (Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
            {
                sock.SendTimeout = UdpWriteTimeoutMs;
                sock.ReceiveTimeout = UdpReadTimeoutMs;
                sock.Bind(new IPEndPoint(IPAddress.Any, 0));

                byte[] buf = new byte[512];
                for (int s = 0; s < PublicDnsServers.Length; s++)
                {
                    IPEndPoint dnsEp = PublicDnsServers[s];
                    try
                    {
                        sock.SendTo(query, dnsEp);
                        for (int tries = 0; tries < 4; tries++)
                        {
                            EndPoint remote = new IPEndPoint(IPAddress.Any, 0);
                            int n = sock.ReceiveFrom(buf, ref remote);
                            IPEndPoint remoteIp = remote as IPEndPoint;
                            if (remoteIp == null || !remoteIp.Address.Equals(dnsEp.Address) || remoteIp.Port != 53)
                            {
                                continue;
                            }
                            List<IPAddress> recs = ParseAResponse(buf, n, txId, out minTtl);
                            if (recs != null && recs.Count > 0)
                            {
                                return recs;
                            }
                            break;
                        }
                    }
                    catch
                    {
                    }
                }
            }
        }
        catch
        {
        }
        return null;
    }

    private static IPAddress[] CacheLookup(string hostLow)
    {
        long now = DateTime.UtcNow.Ticks;
        lock (CacheLock)
        {
            CacheEntry entry;
            if (Cache.TryGetValue(hostLow, out entry) && entry.Addrs != null && entry.Addrs.Length > 0 && now < entry.ExpiresAtTicks)
            {
                return entry.Addrs;
            }
        }
        return null;
    }

    private static void CacheStore(string hostLow, IPAddress[] addrs, uint ttlSeconds)
    {
        if (addrs == null || addrs.Length == 0) return;
        int clamped = (int)Math.Max((uint)MinTtlSeconds, Math.Min((uint)MaxTtlSeconds, ttlSeconds));
        long exp = DateTime.UtcNow.Ticks + clamped * TimeSpan.TicksPerSecond;
        lock (CacheLock)
        {
            if (Cache.Count >= MaxCacheEntries)
            {
                Cache.Clear();
            }
            Cache[hostLow] = new CacheEntry { Addrs = addrs, ExpiresAtTicks = exp };
        }
    }

    private static IPAddress[] RotateOrder(IPAddress[] source)
    {
        if (source == null || source.Length <= 1) return source;
        int offset = (Interlocked.Increment(ref roundRobinCounter) & 0x7FFFFFFF) % source.Length;
        IPAddress[] rotated = new IPAddress[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            rotated[i] = source[(offset + i) % source.Length];
        }
        return rotated;
    }

    /// <summary>Trả về danh sách IP ưu tiên: Fresh UDP DNS (1.1.1.1/8.8.8.8) -> OS DNS -> IP dự phòng.</summary>
    public static List<IPAddress> ResolveFresh(string host, bool includeMappedV6)
    {
        List<IPAddress> list = new List<IPAddress>(6);
        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrEmpty(host)) return list;

        string trimmed = host.Trim();
        IPAddress literal;
        if (IPAddress.TryParse(trimmed, out literal))
        {
            AddUnique(list, seen, literal, includeMappedV6);
            return list;
        }

        string hostLow = trimmed.TrimEnd('.').ToLowerInvariant();
        if (IsPublicFqdn(hostLow))
        {
            IPAddress[] cached = CacheLookup(hostLow);
            if (cached != null)
            {
                IPAddress[] ordered = RotateOrder(cached);
                for (int i = 0; i < ordered.Length; i++)
                {
                    AddUnique(list, seen, ordered[i], includeMappedV6);
                }
            }
            else
            {
                uint ttl;
                List<IPAddress> fresh = QueryUdpDnsASync(hostLow, out ttl);
                if (fresh != null && fresh.Count > 0)
                {
                    IPAddress[] arr = fresh.ToArray();
                    CacheStore(hostLow, arr, ttl);
                    IPAddress[] ordered = RotateOrder(arr);
                    for (int i = 0; i < ordered.Length; i++)
                    {
                        AddUnique(list, seen, ordered[i], includeMappedV6);
                    }
                }
            }
        }

        try
        {
            IPAddress[] osAddrs = Dns.GetHostAddresses(trimmed);
            if (osAddrs != null)
            {
                for (int i = 0; i < osAddrs.Length; i++)
                {
                    if (osAddrs[i].AddressFamily == AddressFamily.InterNetwork)
                    {
                        AddUnique(list, seen, osAddrs[i], includeMappedV6);
                    }
                }
                for (int i = 0; i < osAddrs.Length; i++)
                {
                    if (osAddrs[i].AddressFamily == AddressFamily.InterNetworkV6)
                    {
                        AddUnique(list, seen, osAddrs[i], false);
                    }
                }
            }
        }
        catch
        {
        }

        IPAddress fb;
        if (ServerDirectoryHelper.TryGetFallbackIp(trimmed, out fb))
        {
            AddUnique(list, seen, fb, includeMappedV6);
        }
        return list;
    }

    /// <summary>Phân giải FQDN công khai sang IPv4 tươi trước khi đưa vào HTTP/SOCKS5 Proxy để tránh DNS cache cũ của ISP Proxy.</summary>
    public static string ResolveTargetForProxy(string targetHost)
    {
        if (!IsPublicFqdn(targetHost)) return targetHost;
        string hostLow = targetHost.Trim().TrimEnd('.').ToLowerInvariant();
        IPAddress[] cached = CacheLookup(hostLow);
        if (cached != null && cached.Length > 0)
        {
            int idx = (Interlocked.Increment(ref roundRobinCounter) & 0x7FFFFFFF) % cached.Length;
            return cached[idx].ToString();
        }
        uint ttl;
        List<IPAddress> fresh = QueryUdpDnsASync(hostLow, out ttl);
        if (fresh != null && fresh.Count > 0)
        {
            IPAddress[] arr = fresh.ToArray();
            CacheStore(hostLow, arr, ttl);
            int idx = (Interlocked.Increment(ref roundRobinCounter) & 0x7FFFFFFF) % arr.Length;
            return arr[idx].ToString();
        }
        return targetHost;
    }

    private static void AddUnique(List<IPAddress> list, HashSet<string> seen, IPAddress ip, bool includeMappedV6)
    {
        if (ip == null) return;
        string key = ip.AddressFamily.ToString() + ":" + ip.ToString();
        if (seen.Add(key))
        {
            list.Add(ip);
        }
        if (includeMappedV6 && ip.AddressFamily == AddressFamily.InterNetwork)
        {
            try
            {
                IPAddress v6 = ip.MapToIPv6();
                string v6Key = v6.AddressFamily.ToString() + ":" + v6.ToString();
                if (seen.Add(v6Key)) list.Add(v6);
            }
            catch
            {
            }
        }
    }
}
