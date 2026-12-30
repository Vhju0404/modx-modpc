// AutoSkhProfile — MOD X - H TEAM (ModX_Game).
// Cấu hình đầy đủ Auto Up SKH (port 1-1 từ auto-skh v2.6.1, codec wire k=v gọn nhẹ không cần thư viện JSON ngoài).
using System;
using System.Collections.Generic;
using System.Text;

public sealed class AutoSkhProfile
{
    public string FarmMode = "tdlt";            // "tdlt" | "normal" | "private_ticket"
    public string Planet = "auto";              // "auto" | "trai_dat" | "namec" | "xayda" | "custom"
    public int MapId = -1;                      // -1 = tự chọn theo hành tinh (TD=3, NM=11, XD=17)
    public int DefaultMapTD = 3;
    public int DefaultMapNM = 11;
    public int DefaultMapXD = 17;

    public string ZoneStrategy = "empty";       // "empty" | "fixed" | "stay"
    public int FixedZoneId = 0;
    public int MaxPlayersInZone = 2;
    public int NoExpSwitchSec = 45;

    public bool KeepSkh = true;
    public int MinStarKeep = 3;
    public bool AutoStoreHome = true;
    public string OnBoxFull = "keep_farming";   // "keep_farming" | "stop_at_home"
    public bool AutoSellTrash = true;
    public HashSet<int> SellItemIds = new HashSet<int>();

    public bool AutoAttack = true;
    public bool AutoUseClover = true;
    public bool AutoUseTdlt = true;
    public bool AutoReviveHome = true;
    public bool ReviveWithGem = false;
    public int AutoBeanHp = 35;
    public int AutoBeanMp = 25;
    public int AutoPurpleGrape = 20;
    public bool AutoAskClanBean = false;

    // Shop & Bùa & Danh hiệu — MẶC ĐỊNH TẮT HẾT (0 tiêu hao khi chưa bật)
    public bool AutoBuyGoldBar = false;
    public long MinGoldForBar = 550000000L;
    public bool AutoBuyTdlt = false;
    public int TdltPackId = 1524;               // 521 (20p) | 1523 (200p) | 1524 (500p)
    public int TdltQty = 1;
    public bool AutoBuyClover = false;
    public int CloverQty = 1;
    public bool AutoBuyPrivateTicket = false;
    public int TicketQty = 1;
    public bool AutoBuyTitle = false;
    public bool AutoBuyCharm = false;
    public string CharmDuration = "1h";         // "1h" | "8h" | "1m"
    public HashSet<int> CharmIds = new HashSet<int> { 213, 214, 215, 216, 217, 218, 219 };
    public int MinGemKeep = 100;
    public string GemLockType = "green";        // "green" | "pink" | "total"

    public bool IsTdltMode { get { return string.Equals(FarmMode, "tdlt", StringComparison.OrdinalIgnoreCase); } }
    public bool IsPrivateTicketMode { get { return string.Equals(FarmMode, "private_ticket", StringComparison.OrdinalIgnoreCase); } }

    public int ResolveTargetMap(Char me)
    {
        if (string.Equals(Planet, "trai_dat", StringComparison.OrdinalIgnoreCase)) return DefaultMapTD;
        if (string.Equals(Planet, "namec", StringComparison.OrdinalIgnoreCase)) return DefaultMapNM;
        if (string.Equals(Planet, "xayda", StringComparison.OrdinalIgnoreCase)) return DefaultMapXD;
        if (string.Equals(Planet, "custom", StringComparison.OrdinalIgnoreCase) && MapId >= 0) return MapId;
        if (MapId >= 0 && !string.Equals(Planet, "auto", StringComparison.OrdinalIgnoreCase)) return MapId;
        int planet = me != null ? me.planet : 0;
        if (planet == 1) return DefaultMapNM;
        if (planet == 2) return DefaultMapXD;
        return DefaultMapTD;
    }

    public static AutoSkhProfile FromBase64Wire(string b64)
    {
        AutoSkhProfile p = new AutoSkhProfile();
        if (string.IsNullOrEmpty(b64)) return p;
        string raw;
        try
        {
            raw = Encoding.UTF8.GetString(Convert.FromBase64String(b64.Trim()));
        }
        catch
        {
            raw = b64;
        }
        return FromWire(raw);
    }

    public static AutoSkhProfile FromWire(string raw)
    {
        AutoSkhProfile p = new AutoSkhProfile();
        if (string.IsNullOrEmpty(raw)) return p;
        string[] pairs = raw.Split(';');
        for (int i = 0; i < pairs.Length; i++)
        {
            string entry = pairs[i];
            if (string.IsNullOrEmpty(entry)) continue;
            int eq = entry.IndexOf('=');
            if (eq <= 0) continue;
            string k = entry.Substring(0, eq).Trim().ToLowerInvariant();
            string v = entry.Substring(eq + 1).Trim();
            switch (k)
            {
                case "mode": p.FarmMode = NormalizeMode(v); break;
                case "planet": p.Planet = v.ToLowerInvariant(); break;
                case "map": p.MapId = ParseInt(v, p.MapId); break;
                case "map_td": p.DefaultMapTD = ParseInt(v, p.DefaultMapTD); break;
                case "map_nm": p.DefaultMapNM = ParseInt(v, p.DefaultMapNM); break;
                case "map_xd": p.DefaultMapXD = ParseInt(v, p.DefaultMapXD); break;
                case "zstrat": p.ZoneStrategy = NormalizeZoneStrat(v); break;
                case "fzone": p.FixedZoneId = Math.Max(0, ParseInt(v, p.FixedZoneId)); break;
                case "maxp": p.MaxPlayersInZone = Math.Max(0, ParseInt(v, p.MaxPlayersInZone)); break;
                case "noexp": p.NoExpSwitchSec = Math.Max(0, ParseInt(v, p.NoExpSwitchSec)); break;
                case "kskh": p.KeepSkh = ParseBool(v, p.KeepSkh); break;
                case "mstar": p.MinStarKeep = Math.Max(0, ParseInt(v, p.MinStarKeep)); break;
                case "store": p.AutoStoreHome = ParseBool(v, p.AutoStoreHome); break;
                case "boxfull": p.OnBoxFull = v == "stop_at_home" ? "stop_at_home" : "keep_farming"; break;
                case "sell": p.AutoSellTrash = ParseBool(v, p.AutoSellTrash); break;
                case "sell_ids": ParseIntSet(v, p.SellItemIds); break;
                case "atk": p.AutoAttack = ParseBool(v, p.AutoAttack); break;
                case "clover": p.AutoUseClover = ParseBool(v, p.AutoUseClover); break;
                case "tdlt": p.AutoUseTdlt = ParseBool(v, p.AutoUseTdlt); break;
                case "rev_home": p.AutoReviveHome = ParseBool(v, p.AutoReviveHome); break;
                case "rev_gem": p.ReviveWithGem = ParseBool(v, p.ReviveWithGem); break;
                case "bean_hp": p.AutoBeanHp = Clamp(ParseInt(v, p.AutoBeanHp), 0, 95); break;
                case "bean_mp": p.AutoBeanMp = Clamp(ParseInt(v, p.AutoBeanMp), 0, 95); break;
                case "grape": p.AutoPurpleGrape = Clamp(ParseInt(v, p.AutoPurpleGrape), 0, 95); break;
                case "clan_bean": p.AutoAskClanBean = ParseBool(v, p.AutoAskClanBean); break;
                case "buy_bar": p.AutoBuyGoldBar = ParseBool(v, p.AutoBuyGoldBar); break;
                case "bar_gold": p.MinGoldForBar = Math.Max(500000000L, ParseLong(v, p.MinGoldForBar)); break;
                case "buy_tdlt": p.AutoBuyTdlt = ParseBool(v, p.AutoBuyTdlt); break;
                case "tdlt_pack": p.TdltPackId = NormalizeTdltPack(ParseInt(v, p.TdltPackId)); break;
                case "tdlt_qty": p.TdltQty = Clamp(ParseInt(v, p.TdltQty), 1, 50); break;
                case "buy_clover": p.AutoBuyClover = ParseBool(v, p.AutoBuyClover); break;
                case "clover_qty": p.CloverQty = Clamp(ParseInt(v, p.CloverQty), 1, 50); break;
                case "buy_ticket": p.AutoBuyPrivateTicket = ParseBool(v, p.AutoBuyPrivateTicket); break;
                case "ticket_qty": p.TicketQty = Clamp(ParseInt(v, p.TicketQty), 1, 50); break;
                case "buy_title": p.AutoBuyTitle = ParseBool(v, p.AutoBuyTitle); break;
                case "buy_charm": p.AutoBuyCharm = ParseBool(v, p.AutoBuyCharm); break;
                case "charm_dur": p.CharmDuration = (v == "8h" || v == "1m") ? v : "1h"; break;
                case "charm_ids":
                    p.CharmIds.Clear();
                    ParseIntSet(v, p.CharmIds);
                    if (p.CharmIds.Count == 0) { p.CharmIds.Add(213); p.CharmIds.Add(214); p.CharmIds.Add(215); p.CharmIds.Add(216); p.CharmIds.Add(217); p.CharmIds.Add(218); p.CharmIds.Add(219); }
                    break;
                case "min_gem": p.MinGemKeep = Math.Max(0, ParseInt(v, p.MinGemKeep)); break;
                case "gem_lock": p.GemLockType = (v == "pink" || v == "total") ? v : "green"; break;
            }
        }
        return p;
    }

    private static string NormalizeMode(string v)
    {
        if (string.Equals(v, "normal", StringComparison.OrdinalIgnoreCase)) return "normal";
        if (string.Equals(v, "private_ticket", StringComparison.OrdinalIgnoreCase)) return "private_ticket";
        return "tdlt";
    }

    private static string NormalizeZoneStrat(string v)
    {
        if (string.Equals(v, "fixed", StringComparison.OrdinalIgnoreCase)) return "fixed";
        if (string.Equals(v, "stay", StringComparison.OrdinalIgnoreCase)) return "stay";
        return "empty";
    }

    private static int NormalizeTdltPack(int id)
    {
        return (id == 521 || id == 1523 || id == 1524) ? id : 1524;
    }

    private static bool ParseBool(string v, bool fallback)
    {
        if (v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase)) return true;
        if (v == "0" || string.Equals(v, "false", StringComparison.OrdinalIgnoreCase)) return false;
        return fallback;
    }

    private static int ParseInt(string v, int fallback)
    {
        int n;
        return int.TryParse(v, out n) ? n : fallback;
    }

    private static long ParseLong(string v, long fallback)
    {
        long n;
        return long.TryParse(v, out n) ? n : fallback;
    }

    private static int Clamp(int v, int min, int max)
    {
        if (v < min) return min;
        if (v > max) return max;
        return v;
    }

    private static void ParseIntSet(string csv, HashSet<int> dest)
    {
        if (string.IsNullOrEmpty(csv) || dest == null) return;
        string[] parts = csv.Split(',');
        for (int i = 0; i < parts.Length; i++)
        {
            int n;
            if (int.TryParse(parts[i].Trim(), out n) && n > 0) dest.Add(n);
        }
    }
}
