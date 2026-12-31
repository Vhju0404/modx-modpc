// AutoSkhLootFilter — MOD X - H TEAM (ModX_Game).
// 1 Nguồn Sự Thật (SSOT) cho: lọc đồ SKH 15 bộ (NRitem0) + Sao Pha Lê + Chỉ vứt đồ trắng chuẩn loại trang bị +
// blacklist ô kẹt theo Reference/Server-Reject có TTL + tính % May Mắn đúng ground-truth game NRO.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public sealed class AutoSkhLootFilter
{
    public const short IconTdlt = 4387;
    public const short IconClover = 13618;
    public const short IconPrivateTicket = 13948;
    public const int ItemClover = 1635;
    public const int ItemTicketPrivate = 1825;
    public const int ItemTicketPrivateAlt = 1823;
    public const int ItemGoldBar = 457;
    public const int ItemLoaLvt = 1653;
    public const int ItemTitleFastHand = 1673;
    public const int ItemPanVip = 1921;
    public const int ItemFireworkNro = 1965;
    public const int PartTitleFastHand = 254;

    public static readonly AutoSkhLootFilter Shared = new AutoSkhLootFilter();

    private readonly Dictionary<string, long> dropBlacklistUntilMs = new Dictionary<string, long>();
    private readonly Dictionary<string, int> dropTimeoutCounts = new Dictionary<string, int>();
    private readonly Dictionary<string, int> sellFailCounts = new Dictionary<string, int>();
    private readonly Dictionary<string, int> storeFailCounts = new Dictionary<string, int>();
    private string lastDropKey = string.Empty;
    private Item lastDropRef;
    private int lastDropSlot = -1;
    private int lastDropQty = -1;
    private int lastDropSameRefCount;
    private long lastDropSentMs;
    private string lastSellKey = string.Empty;
    private string lastStoreKey = string.Empty;

    public static int TrackedTitleLuck = 20;
    public static long TrackedTitleExpiryMs = 0L;

    public static string SetNameFromOptionId(int optId)
    {
        switch (optId)
        {
            case 127: return "Thiên Xin Hăng";
            case 128: return "Kirin";
            case 129: return "Songoku";
            case 130: return "Picolo";
            case 131: return "Ốc Tiêu";
            case 132: return "Pikkoro Daimao";
            case 133: return "Kakarot";
            case 134: return "Cadic";
            case 135: return "Nappa";
            case 233: return "Gohan";
            case 237: return "Nail Chiến Binh Namếc";
            case 241: return "Cadic M";
            case 245: return "Thần Vũ Trụ Kaio";
            case 254: return "Thần Hủy Diệt Champa";
            case 268: return "Thần Hủy Diệt Beerus";
            default: return string.Empty;
        }
    }

    public static string MatchKnownSetName(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;
        string low = raw.ToLowerInvariant().Trim();
        if (low.Contains("daimao")) return "Pikkoro Daimao";
        if (low.Contains("picolo") || low.Contains("pikkoro")) return "Picolo";
        if (low.Contains("ốc tiêu") || low.Contains("oc tieu")) return "Ốc Tiêu";
        if (low.Contains("nail")) return "Nail Chiến Binh Namếc";
        if (low.Contains("vũ trụ kaio") || low.Contains("vu tru kaio") || low.Contains("set kaio") || low == "kaio") return "Thần Vũ Trụ Kaio";
        if (low.Contains("champa")) return "Thần Hủy Diệt Champa";
        if (low.Contains("beerus")) return "Thần Hủy Diệt Beerus";
        if (low.Contains("gohan")) return "Gohan";
        if (low.Contains("cađic m") || low.Contains("cadic m") || low.Contains("ca đíc m") || low.Contains("ca dic m")) return "Cadic M";
        if (low.Contains("ca đíc") || low.Contains("cađic") || low.Contains("cadic") || low.Contains("ca dic")) return "Cadic";
        if (low.Contains("kirin")) return "Kirin";
        if (low.Contains("sôngôku") || low.Contains("songoku") || low.Contains("son goku") || low.Contains("sgk")) return "Songoku";
        if (low.Contains("thên xin") || low.Contains("thiên xin") || low.Contains("thien xin") || low.Contains("then xin") || low.Contains("txh")) return "Thiên Xin Hăng";
        if (low.Contains("kakarot") || low.Contains("ca ca rot")) return "Kakarot";
        if (low.Contains("nappa")) return "Nappa";
        return string.Empty;
    }

    public static string ExtractSetName(Item item)
    {
        if (item == null || item.itemOption == null) return string.Empty;
        for (int i = 0; i < item.itemOption.Length; i++)
        {
            ItemOption opt = item.itemOption[i];
            if (opt != null && opt.optionTemplate != null)
            {
                string byId = SetNameFromOptionId(opt.optionTemplate.id);
                if (!string.IsNullOrEmpty(byId)) return byId;
            }
        }
        for (int i = 0; i < item.itemOption.Length; i++)
        {
            ItemOption opt = item.itemOption[i];
            if (opt == null || opt.optionTemplate == null) continue;
            string name = opt.optionTemplate.name;
            if (string.IsNullOrEmpty(name)) continue;
            string matched = MatchKnownSetName(name);
            if (!string.IsNullOrEmpty(matched)) return matched;
        }
        return string.Empty;
    }

    public static bool IsSkh(Item item)
    {
        if (item == null || item.itemOption == null || item.template == null) return false;
        if (item.template.type < 0 || item.template.type > 4) return false;
        for (int i = 0; i < item.itemOption.Length; i++)
        {
            ItemOption opt = item.itemOption[i];
            if (opt == null || opt.optionTemplate == null) continue;
            if (!string.IsNullOrEmpty(SetNameFromOptionId(opt.optionTemplate.id))) return true;
            if (opt.optionTemplate.type == 9 || opt.optionTemplate.type == 10) return true;
            string name = opt.optionTemplate.name;
            if (!string.IsNullOrEmpty(name) && (
                name.StartsWith("$", StringComparison.Ordinal) ||
                name.StartsWith("Set ", StringComparison.OrdinalIgnoreCase) ||
                name.IndexOf("kích hoạt", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("kich hoat", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return true;
            }
        }
        return !string.IsNullOrEmpty(ExtractSetName(item));
    }

    /// <summary>Số lỗ Sao Pha Lê thật của trang bị (opt 107 = số sao tối đa, fallback opt 102 = sao đã ép).</summary>
    public static int GetStars(Item item)
    {
        if (item == null || item.itemOption == null) return 0;
        int maxSlots = 0;
        int slotted = 0;
        for (int i = 0; i < item.itemOption.Length; i++)
        {
            ItemOption opt = item.itemOption[i];
            if (opt == null || opt.optionTemplate == null) continue;
            if (opt.optionTemplate.id == 107 && opt.param > maxSlots) maxSlots = opt.param;
            else if (opt.optionTemplate.id == 102 && opt.param > slotted) slotted = opt.param;
        }
        return maxSlots > 0 ? maxSlots : slotted;
    }

    public static bool HasLockedOrExpiryOrUpgrade(Item item)
    {
        if (item == null) return false;
        if (item.upgrade > 0) return true;
        if (item.itemOption == null) return false;
        for (int i = 0; i < item.itemOption.Length; i++)
        {
            ItemOption opt = item.itemOption[i];
            if (opt == null || opt.optionTemplate == null) continue;
            int id = opt.optionTemplate.id;
            if (id == 30 || id == 34 || id == 35 || id == 36 || id == 63 || id == 64 || id == 93 || id == 252 || id == 264)
            {
                return true;
            }
            if (id == 72 && opt.param > 0)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Chỉ số gốc theo đúng loại trang bị (đối chiếu 1-1 bảng NRitem0):
    /// - Áo (0): 47 (Giáp)
    /// - Quần (1): 6 (HP), 22 (HP#K), 27 (HP/30s)
    /// - Găng (2): 0 (Tấn công)
    /// - Giày (3): 7 (KI), 23 (KI#K), 28 (KI/30s)
    /// - Rađa (4): 14 (Chí mạng), 48 (HP, KI+#), 2 (HP, KI+#000)
    /// </summary>
    public static bool IsAllowedBaseStatForEquipType(int equipType, int optId)
    {
        switch (equipType)
        {
            case 0: return optId == 47;
            case 1: return optId == 6 || optId == 22 || optId == 27;
            case 2: return optId == 0;
            case 3: return optId == 7 || optId == 23 || optId == 28;
            case 4: return optId == 14 || optId == 48 || optId == 2;
            default: return false;
        }
    }

    /// <summary>Các dòng metadata/placeholder vô hại mà server tự gắn trên đồ trắng (không phải chỉ số bonus).</summary>
    public static bool IsHarmlessMetaOption(int optId)
    {
        return optId == 21   // Yêu cầu sức mạnh
            || optId == 31   // Số lượng #
            || optId == 37   // Số lần đã ký gửi
            || optId == 73   // Dòng rỗng placeholder trên đồ trắng
            || optId == 86   // Ký gửi vàng
            || optId == 87   // Ký gửi ngọc
            || optId == 154  // Không thể bán lại
            || optId == 218  // Dòng ngăn cách "---------"
            || optId == 232  // Số lần giao dịch còn lại
            || optId == 235; // Số lần ký gửi còn lại
    }

    /// <summary>Khóa cứng vật phẩm tối quan trọng (không vứt nhầm kể cả gõ lộn ID): Đậu thần, Porata, Thỏi vàng, TĐLT, Capsule.</summary>
    public static bool IsProtectedEssentialItem(int tplId, int equipType)
    {
        if (equipType == 6) return true;
        return tplId == 454 || tplId == 921 || tplId == 1884
            || tplId == ItemGoldBar
            || tplId == 521 || tplId == 1523 || tplId == 1524
            || tplId == 193 || tplId == 194;
    }

    /// <summary>
    /// Trang bị trắng hoàn toàn: KHÔNG SKH, KHÔNG Sao Pha Lê, KHÔNG cường hóa/khóa/Ấn/HSD,
    /// mọi dòng chỉ số đều là chỉ số gốc đúng loại (Áo/Quần/Găng/Giày/Rađa) hoặc metadata vô hại.
    /// </summary>
    public static bool IsPlainWhiteEquipment(Item item)
    {
        if (item == null || item.template == null) return false;
        int equipType = item.template.type;
        if (equipType < 0 || equipType > 4) return false;
        if (item.template.id >= 555) return false;
        if (IsSkh(item) || GetStars(item) > 0 || HasLockedOrExpiryOrUpgrade(item)) return false;

        ItemOption[] opts = item.itemOption;
        if (opts == null || opts.Length == 0) return true;
        for (int i = 0; i < opts.Length; i++)
        {
            ItemOption opt = opts[i];
            if (opt == null || opt.optionTemplate == null) continue;
            int id = opt.optionTemplate.id;
            if ((id == 72 || id == 102 || id == 107) && opt.param <= 0)
            {
                continue;
            }
            if (IsHarmlessMetaOption(id) || IsAllowedBaseStatForEquipType(equipType, id))
            {
                continue;
            }
            // Mọi chỉ số phụ thêm (%SD/%HP/%KI, May mắn, SPL, SKH, hút máu/KI, né đòn, vàng rơi, TNSM...) -> GIỮ LẠI!
            return false;
        }
        return true;
    }

    /// <summary>
    /// Kiểm tra an toàn cho Auto Vứt Đồ (`ServerScr`):
    /// - Vật phẩm thường (đá nâng cấp, nho, NRB 931, quả châu 1460, rác sự kiện...): đã nằm trong D/S ID vứt
    ///   thì cho vứt kể cả có `opt[30]` (Không giao dịch) hay HSD, chỉ khóa cứng Đậu/Porata/Thỏi vàng/TĐLT/Capsule.
    /// - Trang bị (type 0..4): TUYỆT ĐỐI không vứt SKH, đồ nâng cấp/Ấn/khóa/HSD, đồ thần (ID>=555), hoặc đồ có chỉ số phụ thêm.
    /// - minStarsToKeep == 0: CHỈ vứt đồ trắng tinh (`IsPlainWhiteEquipment`).
    /// - minStarsToKeep > 0: giữ mọi món >= N sao và chỉ vứt đồ < N sao không có chỉ số phụ thêm.
    /// </summary>
    public static bool CanSafeDropByRule(Item item, int minStarsToKeep)
    {
        if (item == null || item.template == null) return false;
        int equipType = item.template.type;
        if (equipType < 0 || equipType > 4)
        {
            if (item.upgrade > 0) return false;
            return !IsProtectedEssentialItem(item.template.id, equipType);
        }
        if (item.template.id >= 555) return false;
        if (IsSkh(item) || HasLockedOrExpiryOrUpgrade(item)) return false;
        if (minStarsToKeep <= 0)
        {
            return IsPlainWhiteEquipment(item);
        }
        if (GetStars(item) >= minStarsToKeep) return false;
        if (item.itemOption != null)
        {
            for (int i = 0; i < item.itemOption.Length; i++)
            {
                ItemOption opt = item.itemOption[i];
                if (opt == null || opt.optionTemplate == null) continue;
                int id = opt.optionTemplate.id;
                if ((id == 72 && opt.param <= 0) || id == 102 || id == 107 || IsHarmlessMetaOption(id) || IsAllowedBaseStatForEquipType(equipType, id))
                {
                    continue;
                }
                return false;
            }
        }
        return true;
    }

    public static bool IsValuableKeep(Item item, bool keepSkh, int minStars)
    {
        if (item == null || item.template == null) return false;
        if (item.template.type < 0 || item.template.type > 4) return false;
        if (keepSkh && IsSkh(item)) return true;
        if (minStars > 0 && GetStars(item) >= minStars) return true;
        return false;
    }

    public static string BagKey(Item item, int idx)
    {
        if (item == null || item.template == null) return string.Empty;
        int slot = item.indexUI >= 0 ? item.indexUI : idx;
        int optHash = 17;
        if (item.itemOption != null)
        {
            for (int i = 0; i < item.itemOption.Length; i++)
            {
                ItemOption o = item.itemOption[i];
                if (o != null && o.optionTemplate != null)
                {
                    optHash = optHash * 31 + o.optionTemplate.id * 13 + o.param;
                }
            }
        }
        return string.Concat(item.template.id.ToString(), ":", slot.ToString(), ":", optHash.ToString());
    }

    public void Prune(Item[] bag)
    {
        Prune(bag, TimeUtils.GetCurrentTimeMillis());
    }

    public void Prune(Item[] bag, long nowMs)
    {
        if (bag == null || (dropBlacklistUntilMs.Count == 0 && dropTimeoutCounts.Count == 0 && sellFailCounts.Count == 0 && storeFailCounts.Count == 0)) return;
        HashSet<string> alive = new HashSet<string>();
        for (int i = 0; i < bag.Length; i++)
        {
            if (bag[i] != null) alive.Add(BagKey(bag[i], i));
        }
        if (dropBlacklistUntilMs.Count > 0)
        {
            List<string> staleDrop = null;
            foreach (KeyValuePair<string, long> kv in dropBlacklistUntilMs)
            {
                if (nowMs >= kv.Value || !alive.Contains(kv.Key))
                {
                    if (staleDrop == null) staleDrop = new List<string>();
                    staleDrop.Add(kv.Key);
                }
            }
            if (staleDrop != null)
            {
                for (int i = 0; i < staleDrop.Count; i++) dropBlacklistUntilMs.Remove(staleDrop[i]);
            }
        }
        PruneDict(dropTimeoutCounts, alive);
        PruneDict(sellFailCounts, alive);
        PruneDict(storeFailCounts, alive);
    }

    private static void PruneDict(Dictionary<string, int> dict, HashSet<string> alive)
    {
        if (dict.Count == 0) return;
        List<string> stale = null;
        foreach (string k in dict.Keys)
        {
            if (!alive.Contains(k))
            {
                if (stale == null) stale = new List<string>();
                stale.Add(k);
            }
        }
        if (stale != null)
        {
            for (int i = 0; i < stale.Count; i++) dict.Remove(stale[i]);
        }
    }

    public bool IsDropBlacklisted(Item item, int idx)
    {
        return IsDropBlacklisted(item, idx, TimeUtils.GetCurrentTimeMillis());
    }

    public bool IsDropBlacklisted(Item item, int idx, long nowMs)
    {
        string key = BagKey(item, idx);
        long untilMs;
        if (string.IsNullOrEmpty(key) || !dropBlacklistUntilMs.TryGetValue(key, out untilMs)) return false;
        if (nowMs >= untilMs)
        {
            dropBlacklistUntilMs.Remove(key);
            return false;
        }
        return true;
    }

    public void SetLastDropCandidate(Item item, int idx, long nowMs)
    {
        string key = BagKey(item, idx);
        if (string.IsNullOrEmpty(key)) return;
        lastDropKey = key;
        lastDropSentMs = nowMs;
    }

    public void RecordDropTimeout(Item item, int idx, long nowMs)
    {
        string key = BagKey(item, idx);
        if (string.IsNullOrEmpty(key)) return;
        int fails;
        fails = dropTimeoutCounts.TryGetValue(key, out fails) ? (fails + 1) : 1;
        if (fails >= 4)
        {
            dropBlacklistUntilMs[key] = nowMs + 12000L;
            dropTimeoutCounts.Remove(key);
        }
        else
        {
            dropTimeoutCounts[key] = fails;
        }
    }

    public void ClearDropTimeout(string key)
    {
        if (!string.IsNullOrEmpty(key)) dropTimeoutCounts.Remove(key);
    }

    public void RecordDropAttempt(Item item, int idx)
    {
        RecordDropAttempt(item, idx, TimeUtils.GetCurrentTimeMillis());
    }

    public void RecordDropAttempt(Item item, int idx, long nowMs)
    {
        string key = BagKey(item, idx);
        if (string.IsNullOrEmpty(key)) return;
        int qty = item != null ? item.quantity : 0;
        if (object.ReferenceEquals(item, lastDropRef) && idx == lastDropSlot && (nowMs - lastDropSentMs) <= 15000L)
        {
            if (qty == lastDropQty)
            {
                lastDropSameRefCount++;
                if (lastDropSameRefCount >= 4)
                {
                    dropBlacklistUntilMs[key] = nowMs + 60000L;
                    lastDropSameRefCount = 0;
                }
            }
            else
            {
                // Số lượng đã giảm (vứt thành công 1 món trong stack) -> KHÔNG blacklist!
                lastDropQty = qty;
                lastDropSameRefCount = 1;
            }
        }
        else
        {
            lastDropRef = item;
            lastDropSlot = idx;
            lastDropQty = qty;
            lastDropSameRefCount = 1;
        }
        lastDropKey = key;
        lastDropSentMs = nowMs;
    }

    public void MarkLastDropRejected()
    {
        MarkLastDropRejected(TimeUtils.GetCurrentTimeMillis());
    }

    public void MarkLastDropRejected(long nowMs)
    {
        if (!string.IsNullOrEmpty(lastDropKey) && (nowMs - lastDropSentMs) <= 4500L)
        {
            dropBlacklistUntilMs[lastDropKey] = nowMs + 300000L;
        }
    }

    public void RecordSellAttempt(Item item, int idx)
    {
        string key = BagKey(item, idx);
        if (string.IsNullOrEmpty(key)) return;
        lastSellKey = key;
        int c;
        sellFailCounts[key] = sellFailCounts.TryGetValue(key, out c) ? c + 1 : 1;
    }

    public void MarkLastSellRejected()
    {
        if (!string.IsNullOrEmpty(lastSellKey)) sellFailCounts[lastSellKey] = 99;
    }

    public void RecordStoreAttempt(Item item, int idx)
    {
        string key = BagKey(item, idx);
        if (string.IsNullOrEmpty(key)) return;
        lastStoreKey = key;
        int c;
        storeFailCounts[key] = storeFailCounts.TryGetValue(key, out c) ? c + 1 : 1;
    }

    public void MarkLastStoreRejected()
    {
        if (!string.IsNullOrEmpty(lastStoreKey)) storeFailCounts[lastStoreKey] = 99;
    }

    public bool ShouldStore(Item item, int idx, bool keepSkh, int minStars)
    {
        if (!IsValuableKeep(item, keepSkh, minStars)) return false;
        string key = BagKey(item, idx);
        int fail;
        return !(storeFailCounts.TryGetValue(key, out fail) && fail >= 3);
    }

    public bool ShouldSell(Item item, int idx, bool keepSkh, int minStars, HashSet<int> extraSellIds)
    {
        if (item == null || item.template == null || item.template.type == 99) return false;
        if (IsValuableKeep(item, keepSkh, minStars) || ShouldStore(item, idx, keepSkh, minStars)) return false;
        string key = BagKey(item, idx);
        int fail;
        if (sellFailCounts.TryGetValue(key, out fail) && fail >= 2) return false;
        if (extraSellIds != null && extraSellIds.Contains(item.template.id)) return true;
        if (item.template.type >= 0 && item.template.type <= 4)
        {
            if (item.template.id >= 555) return false;
            if (HasLockedOrExpiryOrUpgrade(item)) return false;
            return true;
        }
        return false;
    }

    public void OnServerInfo(string text)
    {
        OnServerInfo(text, TimeUtils.GetCurrentTimeMillis());
    }

    public void OnServerInfo(string text, long nowMs)
    {
        if (string.IsNullOrEmpty(text)) return;
        string low = text.ToLowerInvariant();
        if (low.Contains("không thể bỏ") || low.Contains("khong the bo") || low.Contains("không thể vứt") || low.Contains("khong the vut"))
        {
            MarkLastDropRejected(nowMs);
        }
        if (low.Contains("không thể bán") || low.Contains("khong the ban"))
        {
            MarkLastSellRejected();
        }
        if (low.Contains("không thể cất") || low.Contains("khong the cat") || low.Contains("rương đồ đã đầy") || low.Contains("ruong do da day"))
        {
            MarkLastStoreRejected();
        }
    }

    public static bool HasBuffIcon(short iconId)
    {
        ItemTime buff = ItemTime.getMessageById(iconId);
        if (buff == null) return false;
        return buff.curr <= 0L || buff.curr >= TimeUtils.GetCurrentTimeMillis();
    }

    private static int ParseGohanSetLuckBonus(string opt234Name)
    {
        if (!string.IsNullOrEmpty(opt234Name))
        {
            try
            {
                Match m = Regex.Match(opt234Name, @"\+(\d+)%\s*may", RegexOptions.IgnoreCase);
                if (m.Success) return int.Parse(m.Groups[1].Value);
            }
            catch { }
        }
        return 300;
    }

    private static int ParseSpecialInfoLuck(string specialInfo)
    {
        if (string.IsNullOrEmpty(specialInfo)) return 0;
        string low = specialInfo.ToLowerInvariant();
        if (!low.Contains("may mắn") && !low.Contains("may man")) return 0;
        try
        {
            Match m = Regex.Match(low, @"\+(\d+)%");
            if (m.Success) return int.Parse(m.Groups[1].Value);
        }
        catch { }
        return 0;
    }

    /// <summary>
    /// Hàm thuần tính % May Mắn chuẩn ground-truth game NRO (tách tham số để Tier-1 test 100%):
    /// 1) Trang bị đang mặc: opt[236] (+#% May mắn) & opt[206] (Vật phẩm hiếm rơi từ quái +#%).
    /// 2) Set Gohan 5 món (opt[233] >= 5 món): +300% May mắn (opt[234]) + bonus Pan VIP (1921: +50%).
    /// 3) Combo Pháo hoa NRO (1965) + Tiến Sĩ Buma: +50% May mắn.
    /// 4) Danh hiệu Tay nhanh hơn não (modPartId == 254 hoặc TrackedTitleExpiryMs > nowMs cho Sư phụ, không cộng đúp nếu đã có opt[236] trên item 1673).
    /// 5) Cỏ bốn lá (IconClover = 13618, +100% — chỉ tính cho Sư phụ).
    /// 6) Nội tại có dòng May mắn (chỉ tính cho Sư phụ).
    /// </summary>
    public static int ComputeLuckPercentCore(
        Item[] body,
        int modPartId,
        bool isSelf,
        bool hasCloverBuff,
        bool hasTrackedTitle,
        int trackedTitleLuck,
        string opt234TemplateName,
        string specialInfo)
    {
        int total = 0;
        int gohanPieces = 0;
        bool hasTitleOpt236OnBody = false;
        bool hasPanVipWithout236 = false;
        bool hasFireworkWithout236 = false;
        bool hasDrBuma = false;

        if (body != null)
        {
            for (int i = 0; i < body.Length; i++)
            {
                Item it = body[i];
                if (it == null) continue;
                int tid = it.template != null ? it.template.id : -1;
                int ttype = it.template != null ? it.template.type : -1;
                bool itemHasGohan = false;
                bool itemHas236 = false;

                if (it.template != null && !string.IsNullOrEmpty(it.template.name))
                {
                    string nlow = it.template.name.ToLowerInvariant();
                    if ((nlow.Contains("tiến sĩ") || nlow.Contains("tien si")) && (nlow.Contains("buma") || nlow.Contains("bulma")))
                    {
                        hasDrBuma = true;
                    }
                }

                if (it.itemOption != null)
                {
                    for (int j = 0; j < it.itemOption.Length; j++)
                    {
                        ItemOption opt = it.itemOption[j];
                        if (opt == null || opt.optionTemplate == null) continue;
                        int oid = opt.optionTemplate.id;
                        if (oid == 236 || oid == 206)
                        {
                            total += opt.param;
                            if (oid == 236) itemHas236 = true;
                        }
                        else if (oid == 233)
                        {
                            itemHasGohan = true;
                        }
                    }
                }

                if (itemHasGohan) gohanPieces++;
                if (itemHas236 && (tid == ItemTitleFastHand || ttype == 36)) hasTitleOpt236OnBody = true;
                if (tid == ItemPanVip && !itemHas236) hasPanVipWithout236 = true;
                if (tid == ItemFireworkNro && !itemHas236) hasFireworkWithout236 = true;
            }
        }

        if (gohanPieces >= 5)
        {
            total += ParseGohanSetLuckBonus(opt234TemplateName);
            if (hasPanVipWithout236) total += 50;
        }
        if (hasFireworkWithout236 && hasDrBuma)
        {
            total += 50;
        }

        bool hasFastHandPart = (modPartId == PartTitleFastHand) || (isSelf && hasTrackedTitle);
        if (hasFastHandPart && !hasTitleOpt236OnBody)
        {
            total += (trackedTitleLuck > 0 ? trackedTitleLuck : 20);
        }

        if (isSelf && hasCloverBuff)
        {
            total += 100;
        }

        if (isSelf)
        {
            total += ParseSpecialInfoLuck(specialInfo);
        }

        return total;
    }

    /// <summary>Tính tổng % May Mắn chuẩn game NRO (KHÔNG dùng ch.danhHieuEff vốn luôn true).</summary>
    public static int ComputeLuckPercent(Char ch)
    {
        if (ch == null) return 0;
        bool isSelf = object.ReferenceEquals(ch, Char.GetChar());
        long nowMs = TimeUtils.GetCurrentTimeMillis();
        string opt234Name = null;
        try
        {
            GameScr scr = GameScr.getNpcTask();
            if (scr != null && scr.iOptionTemplates != null && scr.iOptionTemplates.Length > 234 && scr.iOptionTemplates[234] != null)
            {
                opt234Name = scr.iOptionTemplates[234].name;
            }
        }
        catch { }

        return ComputeLuckPercentCore(
            ch.arrItemBody,
            ch.modPartId,
            isSelf,
            isSelf && HasBuffIcon(IconClover),
            isSelf && TrackedTitleExpiryMs > nowMs,
            TrackedTitleLuck,
            opt234Name,
            isSelf ? Panel.specialInfo : null);
    }
}
