// AutoSkhLootFilter — MOD X - H TEAM (ModX_Game).
// 1 Nguồn Sự Thật (SSOT) cho: lọc đồ SKH 14 bộ + Sao Pha Lê + Chỉ vứt đồ trắng không chỉ số thêm +
// blacklist ô kẹt (không thể bỏ / không thể bán / không thể cất) + tính % May Mắn chuẩn Auto SKH.
using System;
using System.Collections.Generic;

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
    public const int PartTitleFastHand = 254;

    public static readonly AutoSkhLootFilter Shared = new AutoSkhLootFilter();

    private readonly Dictionary<string, int> dropFailCounts = new Dictionary<string, int>();
    private readonly Dictionary<string, int> sellFailCounts = new Dictionary<string, int>();
    private readonly Dictionary<string, int> storeFailCounts = new Dictionary<string, int>();
    private string lastDropKey = string.Empty;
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
            if (opt == null) continue;
            if (opt.activeCard != 0) return true;
            if (opt.optionTemplate == null) continue;
            if (!string.IsNullOrEmpty(SetNameFromOptionId(opt.optionTemplate.id))) return true;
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
            if (id == 30 || id == 72 || id == 93 || id == 63 || id == 64 || id == 252)
            {
                if (id != 72 || opt.param > 0) return true;
            }
        }
        return false;
    }

    public static bool IsBaseEquipmentStatOption(int optId)
    {
        // Chỉ số gốc duy nhất của trang bị 0..4:
        // 0 = Sức đánh (Găng), 6/22 = HP (Quần), 7/23 = KI (Giày), 14 = Chí mạng (Rada), 47 = Giáp (Áo)
        return optId == 0 || optId == 6 || optId == 7 || optId == 14 || optId == 22 || optId == 23 || optId == 47;
    }

    /// <summary>
    /// Trang bị trắng hoàn toàn: KHÔNG SKH, KHÔNG Sao Pha Lê, KHÔNG cường hóa/khóa/HSD,
    /// KHÔNG có bất kỳ chỉ số phụ thêm nào ngoài 1 dòng chỉ số gốc (0/6/7/14/22/23/47) + tùy chọn yêu cầu SM (opt 21).
    /// </summary>
    public static bool IsPlainWhiteEquipment(Item item)
    {
        if (item == null || item.template == null) return false;
        if (item.template.type < 0 || item.template.type > 4) return false;
        if (item.template.id >= 555) return false;
        if (IsSkh(item) || GetStars(item) > 0 || HasLockedOrExpiryOrUpgrade(item)) return false;

        ItemOption[] opts = item.itemOption;
        if (opts == null || opts.Length == 0) return true;
        int baseStatCount = 0;
        for (int i = 0; i < opts.Length; i++)
        {
            ItemOption opt = opts[i];
            if (opt == null || opt.optionTemplate == null) continue;
            int id = opt.optionTemplate.id;
            if (id == 21) continue; // Yêu cầu sức mạnh
            if (IsBaseEquipmentStatOption(id))
            {
                baseStatCount++;
                if (baseStatCount > 1) return false;
                continue;
            }
            // Mọi chỉ số khác (SPL, SKH, %HP/KI/SD, hút máu, giảm ST, HSD, chỉ số sự kiện...) -> GIỮ LẠI!
            return false;
        }
        return true;
    }

    /// <summary>
    /// Kiểm tra an toàn cho Auto Vứt Đồ (`ServerScr`):
    /// - Trang bị (type 0..4): TUYỆT ĐỐI không vứt SKH, đồ nâng cấp (+1..+8), đồ khóa/HSD, đồ thần (ID>=555), hoặc đồ có chỉ số phụ thêm.
    /// - Nếu user ghi ID trơn (minStarsToKeep == 0): CHỈ vứt đồ trắng tinh (`IsPlainWhiteEquipment`).
    /// - Nếu user ghi ID-N (minStarsToKeep > 0): giữ mọi món >= N sao và chỉ vứt đồ < N sao không có chỉ số phụ thêm.
    /// </summary>
    public static bool CanSafeDropByRule(Item item, int minStarsToKeep)
    {
        if (item == null || item.template == null) return false;
        if (item.template.type < 0 || item.template.type > 4)
        {
            // Vật phẩm thường (đá nâng cấp, rác sự kiện...): chỉ chặn đồ bị khóa không thể giao dịch/bỏ (opt 30).
            if (item.itemOption != null)
            {
                for (int i = 0; i < item.itemOption.Length; i++)
                {
                    ItemOption opt = item.itemOption[i];
                    if (opt != null && opt.optionTemplate != null && opt.optionTemplate.id == 30) return false;
                }
            }
            return true;
        }
        if (item.template.id >= 555) return false;
        if (IsSkh(item) || HasLockedOrExpiryOrUpgrade(item)) return false;
        if (minStarsToKeep <= 0)
        {
            return IsPlainWhiteEquipment(item);
        }
        int stars = GetStars(item);
        if (stars >= minStarsToKeep) return false;
        // Bảo vệ đồ có chỉ số bonus lạ ngoài 1 chỉ số gốc + opt 21 + opt 102/107
        if (item.itemOption != null)
        {
            int baseCount = 0;
            for (int i = 0; i < item.itemOption.Length; i++)
            {
                ItemOption opt = item.itemOption[i];
                if (opt == null || opt.optionTemplate == null) continue;
                int id = opt.optionTemplate.id;
                if (id == 21 || id == 102 || id == 107) continue;
                if (IsBaseEquipmentStatOption(id))
                {
                    baseCount++;
                    if (baseCount > 1) return false;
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
        if (bag == null || (dropFailCounts.Count == 0 && sellFailCounts.Count == 0 && storeFailCounts.Count == 0)) return;
        HashSet<string> alive = new HashSet<string>();
        for (int i = 0; i < bag.Length; i++)
        {
            if (bag[i] != null) alive.Add(BagKey(bag[i], i));
        }
        PruneDict(dropFailCounts, alive);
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
        string key = BagKey(item, idx);
        int fail;
        return !string.IsNullOrEmpty(key) && dropFailCounts.TryGetValue(key, out fail) && fail >= 2;
    }

    public void RecordDropAttempt(Item item, int idx)
    {
        string key = BagKey(item, idx);
        if (string.IsNullOrEmpty(key)) return;
        lastDropKey = key;
        int c;
        dropFailCounts[key] = dropFailCounts.TryGetValue(key, out c) ? c + 1 : 1;
    }

    public void MarkLastDropRejected()
    {
        if (!string.IsNullOrEmpty(lastDropKey)) dropFailCounts[lastDropKey] = 99;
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
        if (string.IsNullOrEmpty(text)) return;
        string low = text.ToLowerInvariant();
        if (low.Contains("không thể bỏ") || low.Contains("khong the bo") || low.Contains("không thể vứt"))
        {
            MarkLastDropRejected();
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
        return ItemTime.getMessageById(iconId) != null;
    }

    /// <summary>Tính tổng % May Mắn chuẩn Auto SKH (Cỏ 4 lá +100% + Danh hiệu Tay nhanh hơn não + trang bị có dòng May mắn).</summary>
    public static int ComputeLuckPercent(Char ch)
    {
        int total = 0;
        if (HasBuffIcon(IconClover))
        {
            total += 100;
        }
        long nowMs = TimeUtils.GetCurrentTimeMillis();
        if (ch != null && (ch.danhHieuEff || TrackedTitleExpiryMs > nowMs))
        {
            total += (TrackedTitleLuck > 0 ? TrackedTitleLuck : 20);
        }
        if (ch != null && ch.arrItemBody != null)
        {
            for (int i = 0; i < ch.arrItemBody.Length; i++)
            {
                Item it = ch.arrItemBody[i];
                if (it == null || it.itemOption == null) continue;
                for (int j = 0; j < it.itemOption.Length; j++)
                {
                    ItemOption opt = it.itemOption[j];
                    if (opt == null || opt.optionTemplate == null) continue;
                    string oname = opt.optionTemplate.name;
                    if (!string.IsNullOrEmpty(oname))
                    {
                        string low = oname.ToLowerInvariant();
                        if (low.Contains("may mắn") || low.Contains("may man"))
                        {
                            total += opt.param;
                        }
                    }
                }
            }
        }
        return total;
    }
}
