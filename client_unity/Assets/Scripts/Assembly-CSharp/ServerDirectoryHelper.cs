// ServerDirectoryHelper — MOD X - H TEAM (ModX_Game).
// 1 Nguồn Sự Thật (SSOT) cho danh mục 22 máy chủ TeaMobi v250 dùng tên miền động,
// chuẩn hóa IP cứng cũ (vd server_extra.php / NRlink3 cũ) về tên miền chuẩn để FreshDnsResolver luôn lấy IP mới nhất,
// và bật TCP KeepAlive cho mọi kết nối game.
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

public static class ServerDirectoryHelper
{
    // Khớp 1-1 bảng NRlink3 live TeaMobi v250 (22 máy chủ, 100% dùng hostname để không chết khi đổi IP).
    public const string DefaultVNServers =
        "Vũ trụ 1:dragon1.teamobi.com:14445:0:0:0," +
        "Vũ trụ 2:dragon2.teamobi.com:14445:0:0:0," +
        "Vũ trụ 3:dragon3.teamobi.com:14445:0:0:0," +
        "Vũ trụ 4:dragon4.teamobi.com:14445:0:0:0," +
        "Vũ trụ 5:dragon5.teamobi.com:14445:0:0:0," +
        "Vũ trụ 6:dragon6.teamobi.com:14445:0:0:0," +
        "Vũ trụ 7:dragon7.teamobi.com:14445:0:0:0," +
        "Vũ trụ 8:dragon10.teamobi.com:14446:0:0:0," +
        "Vũ trụ 9:dragon10.teamobi.com:14447:0:0:0," +
        "Vũ trụ 10:dragon10.teamobi.com:14445:0:0:0," +
        "Vũ trụ 11:dragon11.teamobi.com:14445:0:0:0," +
        "Vũ trụ 12:dragon12.teamobi.com:14445:0:0:0," +
        "Võ đài liên vũ trụ:dragon6.teamobi.com:20000:0:0:0," +
        "Universe 1:dragon.indonaga.com:14445:1:0:0," +
        "Naga:dragon.indonaga.com:14446:2:0:0," +
        "Super 1:dragon11.teamobi.com:14446:0:1:0," +
        "Super 2:dragonsuper.teamobi.com:17001:0:1:0," +
        "Vũ trụ 13:dragon13.teamobi.com:14446:0:0:0," +
        "VIP 2:dragon11.teamobi.com:18001:0:0:0," +
        "Vũ trụ 14:dragon14.teamobi.com:18001:0:0:0," +
        "Vũ trụ 15:dragon15.teamobi.com:14445:0:0:1," +
        "Super 3:dragonsuper3.teamobi.com:17001:0:1:1,0,20";

    private static readonly Dictionary<string, string> CanonicalHostByServerName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "Vũ trụ 1", "dragon1.teamobi.com" },
        { "Vũ trụ 2", "dragon2.teamobi.com" },
        { "Vũ trụ 3", "dragon3.teamobi.com" },
        { "Vũ trụ 4", "dragon4.teamobi.com" },
        { "Vũ trụ 5", "dragon5.teamobi.com" },
        { "Vũ trụ 6", "dragon6.teamobi.com" },
        { "Vũ trụ 7", "dragon7.teamobi.com" },
        { "Vũ trụ 8", "dragon10.teamobi.com" },
        { "Vũ trụ 9", "dragon10.teamobi.com" },
        { "Vũ trụ 10", "dragon10.teamobi.com" },
        { "Vũ trụ 11", "dragon11.teamobi.com" },
        { "Vũ trụ 12", "dragon12.teamobi.com" },
        { "Võ đài liên vũ trụ", "dragon6.teamobi.com" },
        { "Universe 1", "dragon.indonaga.com" },
        { "Naga", "dragon.indonaga.com" },
        { "Super 1", "dragon11.teamobi.com" },
        { "Super 2", "dragonsuper.teamobi.com" },
        { "Vũ trụ 13", "dragon13.teamobi.com" },
        { "VIP 2", "dragon11.teamobi.com" },
        { "Vũ trụ 14", "dragon14.teamobi.com" },
        { "Vũ trụ 15", "dragon15.teamobi.com" },
        { "Super 3", "dragonsuper3.teamobi.com" }
    };

    private static readonly Dictionary<string, string> FallbackIps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "dragon1.teamobi.com", "112.213.94.23" },
        { "dragon2.teamobi.com", "210.211.109.161" },
        { "dragon3.teamobi.com", "112.213.85.88" },
        { "dragon4.teamobi.com", "27.0.12.164" },
        { "dragon5.teamobi.com", "27.0.12.16" },
        { "dragon6.teamobi.com", "27.0.12.173" },
        { "dragon7.teamobi.com", "112.213.94.223" },
        { "dragon8.teamobi.com", "27.0.14.66" },
        { "dragon9.teamobi.com", "27.0.14.66" },
        { "dragon10.teamobi.com", "27.0.14.66" },
        { "dragon11.teamobi.com", "112.213.85.35" },
        { "dragon12.teamobi.com", "112.213.85.53" },
        { "dragon13.teamobi.com", "27.0.12.164" },
        { "dragon14.teamobi.com", "27.0.12.16" },
        { "dragon15.teamobi.com", "210.211.109.199" },
        { "dragonsuper.teamobi.com", "103.77.167.153" },
        { "dragonsuper3.teamobi.com", "125.212.212.1" },
        { "dragonwar.teamobi.com", "27.0.12.173" },
        { "dragon.indonaga.com", "52.74.230.22" }
    };

    /// <summary>Nếu host trong NRlink3/server_extra là IP cứng (có thể đã cũ khi server đổi IP), chuyển về tên miền chuẩn để phân giải DNS tươi.</summary>
    public static string NormalizeServerHost(string serverName, string rawHost)
    {
        string trimmedHost = (rawHost ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(serverName)) return trimmedHost;
        IPAddress parsed;
        bool isLiteralOrEmpty = trimmedHost.Length == 0 || IPAddress.TryParse(trimmedHost, out parsed);
        if (!isLiteralOrEmpty) return trimmedHost;

        string canonical;
        if (CanonicalHostByServerName.TryGetValue(serverName.Trim(), out canonical))
        {
            return canonical;
        }
        return trimmedHost;
    }

    public static bool TryGetFallbackIp(string host, out IPAddress ip)
    {
        ip = null;
        if (string.IsNullOrEmpty(host)) return false;
        string ipStr;
        return FallbackIps.TryGetValue(host.Trim().TrimEnd('.'), out ipStr) && IPAddress.TryParse(ipStr, out ip);
    }

    public static void EnableTcpKeepAlive(TcpClient tcp)
    {
        if (tcp == null) return;
        try { tcp.NoDelay = true; } catch { }
        try
        {
            Socket s = tcp.Client;
            if (s == null) return;
            s.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
            // Windows SIO_KEEPALIVE_VALS: on=1, idle=15000ms, interval=5000ms (phát hiện socket chết nửa chừng nhanh hơn mặc định 2 giờ)
            byte[] inOption = new byte[12];
            BitConverter.GetBytes((uint)1).CopyTo(inOption, 0);
            BitConverter.GetBytes((uint)15000).CopyTo(inOption, 4);
            BitConverter.GetBytes((uint)5000).CopyTo(inOption, 8);
            s.IOControl(IOControlCode.KeepAliveValues, inOption, null);
        }
        catch
        {
        }
    }
}
