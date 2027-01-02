// AutoSkhShopManager — MOD X - H TEAM (ModX_Game).
// Port logic tự mua Santa (Thỏi vàng 457, TĐLT 521/1523/1524, Cỏ 4 lá 1635, Vé riêng tư 1825, Danh hiệu 1653->1673)
// + Bùa Bà Hạt Mít (1h/8h/1m) có khóa GemGate (MinGemKeep + green/pink/total) và xử lý ClientInput (cmd=-125).
using System;
using System.Globalization;
using System.Text;

public sealed class AutoSkhShopManager
{
    private const int MapDaoKame = 5;
    private const int NpcSanta = 39;
    private const int NpcBhm = 21;

    private string activeTrip = string.Empty; // "bar" | "tdlt" | "clover" | "ticket" | "title" | "charm"
    private long tripStartMs;
    private int tripShopNonce = -1;
    private long lastActMs;
    private long barCdUntil;
    private long tdltCdUntil;
    private long cloverCdUntil;
    private long ticketCdUntil;
    private long titleCdUntil;
    private long charmCdUntil;

    private static int pendingInputQty;
    private static long pendingInputExpireMs;

    public bool IsBusy { get { return !string.IsNullOrEmpty(activeTrip); } }
    public string StatusText = string.Empty;

    public void Reset()
    {
        activeTrip = string.Empty;
        tripStartMs = 0L;
        pendingInputQty = 0;
        pendingInputExpireMs = 0L;
        StatusText = string.Empty;
    }

    /// <summary>Khóa Ngọc an toàn (fail-closed): luôn giữ lại ít nhất MinGemKeep theo loại ngọc người dùng chọn.</summary>
    public static bool HasGemBudget(Char me, AutoSkhProfile p, int gemCost)
    {
        if (me == null || p == null) return false;
        if (gemCost <= 0) return true;
        long avail;
        if (p.GemLockType == "pink") avail = me.luongKhoa;
        else if (p.GemLockType == "total") avail = (long)me.luong + (long)me.luongKhoa;
        else avail = me.luong;
        return avail - gemCost >= p.MinGemKeep;
    }

    /// <summary>Đăng ký sẵn số lượng mua để Controller2 (case -125) tự điền ClientInput.</summary>
    public static void ArmClientInput(int qty, long nowMs)
    {
        if (qty <= 0) return;
        pendingInputQty = qty;
        pendingInputExpireMs = nowMs + 5000L;
    }

    /// <summary>Hook trong Controller2 (case -125): tự điền số lượng mua Santa khi đang mua hàng loạt.</summary>
    public static bool TryAutoSubmitClientInput(int fieldCount)
    {
        if (pendingInputQty <= 0 || fieldCount <= 0) return false;
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now > pendingInputExpireMs)
        {
            pendingInputQty = 0;
            return false;
        }
        GameDialog dlg = GameDialog.instance;
        if (dlg == null || dlg.buttons == null || dlg.buttons.Length < 1) return false;
        dlg.buttons[0].SetText(pendingInputQty.ToString());
        pendingInputQty = 0;
        Service.GetInstance().sendClientInput(dlg.buttons);
        dlg.Method_Close();
        return true;
    }

    public bool CheckAndStartTrip(Char me, AutoSkhProfile p, long nowMs, bool inPrivateMap)
    {
        if (me == null || p == null || !string.IsNullOrEmpty(activeTrip)) return false;
        if (BagFree(me) < 1) return false;

        if (p.AutoBuyGoldBar && me.xu >= p.MinGoldForBar && nowMs >= barCdUntil)
        { StartTrip("bar", nowMs); return true; }

        if (p.AutoBuyTdlt && p.IsTdltMode && GetTdltMinutes(me) <= 0
            && !AutoSkhLootFilter.HasBuffIcon(AutoSkhLootFilter.IconTdlt)
            && HasGemBudget(me, p, EstimateTdltGemCost(p.TdltPackId) * p.TdltQty) && nowMs >= tdltCdUntil)
        { StartTrip("tdlt", nowMs); return true; }

        if (p.AutoBuyClover && !AutoSkhLootFilter.HasBuffIcon(AutoSkhLootFilter.IconClover)
            && !HasInBag(me, AutoSkhLootFilter.ItemClover)
            && HasGemBudget(me, p, 5 * p.CloverQty) && nowMs >= cloverCdUntil)
        { StartTrip("clover", nowMs); return true; }

        if (p.AutoBuyPrivateTicket && p.IsPrivateTicketMode && !inPrivateMap
            && !HasInBag(me, AutoSkhLootFilter.ItemTicketPrivate)
            && !HasInBag(me, AutoSkhLootFilter.ItemTicketPrivateAlt)
            && HasGemBudget(me, p, 10 * p.TicketQty) && nowMs >= ticketCdUntil)
        { StartTrip("ticket", nowMs); return true; }

        if (p.AutoBuyTitle && me.modPartId != AutoSkhLootFilter.PartTitleFastHand && AutoSkhLootFilter.TrackedTitleExpiryMs <= nowMs
            && HasGemBudget(me, p, 5) && nowMs >= titleCdUntil)
        { StartTrip("title", nowMs); return true; }

        if (p.AutoBuyCharm && p.CharmIds != null && p.CharmIds.Count > 0
            && HasGemBudget(me, p, 5) && nowMs >= charmCdUntil)
        { StartTrip("charm", nowMs); return true; }

        return false;
    }

    public void OnServerInfo(string text)
    {
        if (string.IsNullOrEmpty(activeTrip) || string.IsNullOrEmpty(text)) return;
        string low = Fold(text);
        if (low.Contains("khongdu") || low.Contains("conthieu") || low.Contains("daday")
            || low.Contains("1otrong") || low.Contains("khongthemua"))
        {
            StatusText = "Dừng mua shop: " + text;
            FinishTrip(TimeUtils.GetCurrentTimeMillis(), 180000L);
        }
    }

    private void StartTrip(string trip, long nowMs)
    {
        activeTrip = trip;
        tripStartMs = nowMs;
        CloseUi();
        tripShopNonce = AutoTrainShopHelper.ShopOpenNonce;
        lastActMs = 0L;
    }

    private void FinishTrip(long nowMs, long cdMs)
    {
        string t = activeTrip;
        activeTrip = string.Empty;
        tripStartMs = 0L;
        CloseUi();
        if (t == "bar") barCdUntil = nowMs + cdMs;
        else if (t == "tdlt") tdltCdUntil = nowMs + cdMs;
        else if (t == "clover") cloverCdUntil = nowMs + cdMs;
        else if (t == "ticket") ticketCdUntil = nowMs + cdMs;
        else if (t == "title") titleCdUntil = nowMs + cdMs;
        else if (t == "charm") charmCdUntil = nowMs + cdMs;
    }

    public void Tick(Char me, AutoSkhProfile p, long nowMs, bool inPrivateMap)
    {
        if (string.IsNullOrEmpty(activeTrip) || me == null || p == null) return;
        if (nowMs - tripStartMs > 45000L)
        {
            StatusText = "Quá giờ mua shop, quay lại farm";
            FinishTrip(nowMs, 180000L);
            return;
        }
        if (inPrivateMap)
        {
            if (nowMs - lastActMs >= 2500L) { lastActMs = nowMs; UseBagItem(AutoSkhLootFilter.ItemTicketPrivate); }
            StatusText = "Rời map riêng đi mua đồ";
            return;
        }
        if (TileMap.mapID != MapDaoKame)
        {
            AutoMapEngine nav = AutoMapEngine.instance;
            if (nav != null && (nav.runningCoroutine == null || nav.targetMapId != MapDaoKame))
            {
                nav.goToMap(MapDaoKame);
            }
            StatusText = "Đang tới Đảo Kamê (Map 5)";
            return;
        }
        if (activeTrip == "charm")
        {
            TickBuyCharm(me, p, nowMs);
            return;
        }
        TickBuySanta(me, p, nowMs);
    }

    private void TickBuySanta(Char me, AutoSkhProfile p, long nowMs)
    {
        Npc npc = FindNpc(NpcSanta, "santa");
        int npcId = (npc != null && npc.template != null) ? npc.template.npcTemplateId : NpcSanta;
        if (npc != null && Math.Abs(npc.cx - me.cx) > 48)
        {
            if (nowMs - lastActMs >= 350L) { lastActMs = nowMs; TeleportTo(me, npc.cx, npc.cy); }
            StatusText = "Tới gặp Santa";
            return;
        }
        if (AutoTrainShopHelper.ShopOpenNonce != tripShopNonce && GameCanvas.panel != null && GameCanvas.panel.isShow && me.arrItemShop != null)
        {
            if (nowMs - lastActMs < 900L) return;
            lastActMs = nowMs;
            int wantId = ResolveSantaItemId(p);
            int qty = ResolveSantaQty(p);
            Item shopIt;
            bool isPrereq521 = false;
            if (activeTrip == "tdlt")
            {
                wantId = AutoTrainShopHelper.ResolveTdltBuyTargetId(me.arrItemShop, wantId, HasInBag(me, AutoTrainShopHelper.ItemTdltBase), out shopIt, out isPrereq521);
            }
            else
            {
                shopIt = FindShopItem(me, wantId);
            }
            if (shopIt == null)
            {
                StatusText = "Không thấy item " + wantId + " trong Santa";
                FinishTrip(nowMs, 300000L);
                return;
            }
            if (activeTrip != "bar")
            {
                int unitCost = ExtractGemCost(shopIt);
                if (unitCost > 0 && !HasGemBudget(me, p, unitCost * (isPrereq521 ? 1 : qty)))
                {
                    StatusText = "Chạm mức giữ Ngọc (" + p.MinGemKeep + ") — dừng mua";
                    FinishTrip(nowMs, 300000L);
                    return;
                }
            }
            else if (me.xu < p.MinGoldForBar)
            {
                FinishTrip(nowMs, 60000L);
                return;
            }
            sbyte buyType = AutoTrainShopHelper.ResolveShopBuyType(shopIt, (sbyte)(activeTrip == "bar" ? 0 : 1));
            int sendQty = isPrereq521 ? 1 : qty;
            ArmClientInput(sendQty, nowMs);
            Service.GetInstance().buyItem(buyType, wantId, sendQty > 1 ? sendQty : 0);
            StatusText = "Mua Santa: " + (shopIt.template != null ? shopIt.template.name : wantId.ToString());
            if (isPrereq521)
            {
                return;
            }
            if (activeTrip == "title")
            {
                AutoSkhLootFilter.TrackedTitleExpiryMs = nowMs + 3600000L;
            }
            FinishTrip(nowMs, activeTrip == "bar" ? 15000L : 60000L);
            return;
        }
        if (GameCanvas.menu == null || !GameCanvas.menu.showMenu)
        {
            if (nowMs - lastActMs >= 1100L)
            {
                lastActMs = nowMs;
                if (npc != null) me.npcFocus = npc;
                Service.GetInstance().requestMapSelect(npcId);
            }
            StatusText = "Mở menu Santa";
        }
        else if (nowMs - lastActMs >= 700L)
        {
            lastActMs = nowMs;
            int idx = activeTrip == "title"
                ? FindMenuIndexContains("danhhieu", "cuahang", "shop")
                : FindMenuIndexContains("cuahang", "shop", "dongy");
            if (idx < 0) idx = 0;
            if (!AutoTrainShopHelper.TryRunNpcMenuOption(me, npc, idx))
            {
                Service.GetInstance().confirmMenu((short)npcId, (sbyte)idx);
                GameCanvas.menu.doCloseMenu();
            }
        }
    }

    private void TickBuyCharm(Char me, AutoSkhProfile p, long nowMs)
    {
        Npc npc = FindNpc(NpcBhm, "hatmit", "bahatmit");
        int npcId = (npc != null && npc.template != null) ? npc.template.npcTemplateId : NpcBhm;
        if (npc != null && Math.Abs(npc.cx - me.cx) > 48)
        {
            if (nowMs - lastActMs >= 350L) { lastActMs = nowMs; TeleportTo(me, npc.cx, npc.cy); }
            StatusText = "Tới gặp Bà Hạt Mít";
            return;
        }
        if (AutoTrainShopHelper.ShopOpenNonce != tripShopNonce && GameCanvas.panel != null && GameCanvas.panel.isShow && me.arrItemShop != null)
        {
            if (nowMs - lastActMs < 900L) return;
            lastActMs = nowMs;
            int price;
            int minRemMin;
            int nextId = FindNextCharmToBuy(me, p, out price, out minRemMin);
            if (nextId == -2)
            {
                CloseUi();
                return;
            }
            if (nextId == -1)
            {
                StatusText = "Đã đủ Bùa (còn ~" + minRemMin + "p)";
                long waitMs = (long)Math.Max(5, Math.Min(minRemMin, 180)) * 60000L;
                FinishTrip(nowMs, waitMs);
                return;
            }
            if (price > 0 && !HasGemBudget(me, p, price))
            {
                StatusText = "Chạm mức giữ Ngọc (" + p.MinGemKeep + ") — không mua Bùa";
                FinishTrip(nowMs, 300000L);
                return;
            }
            Service.GetInstance().buyItem(1, nextId, 0);
            StatusText = "Mua Bùa ID " + nextId;
            return;
        }
        if (GameCanvas.menu == null || !GameCanvas.menu.showMenu)
        {
            if (nowMs - lastActMs >= 1100L)
            {
                lastActMs = nowMs;
                if (npc != null) me.npcFocus = npc;
                Service.GetInstance().requestMapSelect(npcId);
            }
            StatusText = "Mở menu Bà Hạt Mít";
        }
        else if (nowMs - lastActMs >= 700L)
        {
            lastActMs = nowMs;
            int durIdx = -1;
            if (p.CharmDuration == "1m") durIdx = FindMenuIndexContains("1thang", "thang");
            else if (p.CharmDuration == "8h") durIdx = FindMenuIndexContains("8gio");
            else durIdx = FindMenuIndexContains("1gio");
            int idx = durIdx >= 0 ? durIdx : FindMenuIndexContains("cuahangbua", "bua", "cuahang");
            if (idx < 0) idx = 0;
            if (!AutoTrainShopHelper.TryRunNpcMenuOption(me, npc, idx))
            {
                Service.GetInstance().confirmMenu((short)npcId, (sbyte)idx);
                GameCanvas.menu.doCloseMenu();
            }
        }
    }

    private int ResolveSantaItemId(AutoSkhProfile p)
    {
        if (activeTrip == "bar") return AutoSkhLootFilter.ItemGoldBar;
        if (activeTrip == "tdlt") return p.TdltPackId;
        if (activeTrip == "clover") return AutoSkhLootFilter.ItemClover;
        if (activeTrip == "ticket") return AutoSkhLootFilter.ItemTicketPrivate;
        if (activeTrip == "title") return AutoSkhLootFilter.ItemLoaLvt;
        return 0;
    }

    private int ResolveSantaQty(AutoSkhProfile p)
    {
        if (activeTrip == "tdlt") return Math.Max(1, p.TdltQty);
        if (activeTrip == "clover") return Math.Max(1, p.CloverQty);
        if (activeTrip == "ticket") return Math.Max(1, p.TicketQty);
        return 1;
    }

    private static int EstimateTdltGemCost(int packId)
    {
        if (packId == 1524) return 22;
        if (packId == 1523) return 9;
        return 1;
    }

    private static Item FindShopItem(Char me, int tid)
    {
        if (me == null || me.arrItemShop == null) return null;
        for (int t = 0; t < me.arrItemShop.Length; t++)
        {
            Item[] tab = me.arrItemShop[t];
            if (tab == null) continue;
            for (int i = 0; i < tab.Length; i++)
            {
                if (tab[i] != null && tab[i].template != null && tab[i].template.id == tid) return tab[i];
            }
        }
        return null;
    }

    private static int ExtractGemCost(Item it)
    {
        if (it == null) return 0;
        if (it.buyGold > 0) return it.buyGold;
        if (it.buyGoldLock > 0) return it.buyGoldLock;
        if (it.buyRuby > 0) return it.buyRuby;
        if (it.buySpec > 0) return it.buySpec;
        return 0;
    }

    private static int FindNextCharmToBuy(Char c, AutoSkhProfile prof, out int price, out int minRem)
    {
        price = 0;
        minRem = int.MaxValue;
        Item[][] shops = c != null ? c.arrItemShop : null;
        if (shops == null || shops.Length == 0 || shops[0] == null) return -2;
        bool foundCharm = false;
        for (int i = 0; i < shops[0].Length; i++)
        {
            Item it = shops[0][i];
            if (it == null || it.template == null) continue;
            int tid = it.template.id;
            if ((tid >= 213 && tid <= 219) || tid == 671 || tid == 672) foundCharm = true;
            if (!prof.CharmIds.Contains(tid)) continue;
            bool active = false;
            int rem = 0;
            if (it.itemOption != null)
            {
                for (int j = 0; j < it.itemOption.Length; j++)
                {
                    ItemOption o = it.itemOption[j];
                    if (o != null && o.optionTemplate != null && o.optionTemplate.name != null
                        && (o.optionTemplate.name.IndexOf("Còn", StringComparison.OrdinalIgnoreCase) >= 0
                            || o.optionTemplate.name.IndexOf("Con ", StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        active = true;
                        int oid = o.optionTemplate.id;
                        if (oid == 63 || oid == 93) rem += Math.Max(1, o.param) * 1440;
                        else if (oid == 64 || oid == 252) rem += Math.Max(1, o.param) * 60;
                        else rem += Math.Max(1, o.param);
                    }
                }
            }
            if (active) { if (rem > 0 && rem < minRem) minRem = rem; continue; }
            price = ExtractGemCost(it);
            return tid;
        }
        if (!foundCharm) return -2;
        if (minRem == int.MaxValue) minRem = 60;
        return -1;
    }

    public static int FindMenuIndexContains(params string[] foldedHints)
    {
        if (GameCanvas.menu == null || !GameCanvas.menu.showMenu || GameCanvas.menu.menuItems == null) return -1;
        MyVector items = GameCanvas.menu.menuItems;
        for (int h = 0; h < foldedHints.Length; h++)
        {
            string hint = foldedHints[h];
            if (string.IsNullOrEmpty(hint)) continue;
            for (int i = 0; i < items.Size(); i++)
            {
                Command cmd = items.Get(i) as Command;
                if (cmd == null) continue;
                string txt = Fold(cmd.caption ?? string.Empty);
                if (txt.Contains(hint)) return i;
            }
        }
        return -1;
    }

    public static Npc FindNpc(int fallbackId, params string[] foldedKeywords)
    {
        if (GameScr.ll_hqe != null && foldedKeywords != null)
        {
            for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
            {
                Npc n = GameScr.ll_hqe.Get(i) as Npc;
                if (n != null && n.template != null)
                {
                    string fn = Fold(n.template.name ?? string.Empty);
                    for (int k = 0; k < foldedKeywords.Length; k++)
                    {
                        if (!string.IsNullOrEmpty(foldedKeywords[k]) && fn.Contains(foldedKeywords[k])) return n;
                    }
                }
            }
            for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
            {
                Npc n = GameScr.ll_hqe.Get(i) as Npc;
                if (n != null && n.template != null && n.template.npcTemplateId == fallbackId) return n;
            }
        }
        return null;
    }

    public static void CloseUi()
    {
        try { if (GameCanvas.panel != null && GameCanvas.panel.isShow) GameCanvas.panel.closePanel(); } catch { }
        try { if (GameCanvas.menu != null && GameCanvas.menu.showMenu) GameCanvas.menu.doCloseMenu(); } catch { }
        try { ChatPopup.currChatPopup = null; } catch { }
    }

    public static void TeleportTo(Char me, int tx, int ty)
    {
        if (me == null) return;
        me.cx = tx;
        me.cy = ty;
        Service.GetInstance().petInfo();
    }

    public static int BagFree(Char c)
    {
        if (c == null || c.arrItemBag == null) return 0;
        int n = 0;
        for (int i = 0; i < c.arrItemBag.Length; i++) if (c.arrItemBag[i] == null) n++;
        return n;
    }

    public static bool HasInBag(Char c, int tid)
    {
        if (c == null || c.arrItemBag == null) return false;
        for (int i = 0; i < c.arrItemBag.Length; i++)
            if (c.arrItemBag[i] != null && c.arrItemBag[i].template != null && c.arrItemBag[i].template.id == tid) return true;
        return false;
    }

    public static void UseBagItem(int tid)
    {
        Char me = Char.GetChar();
        if (me == null || me.arrItemBag == null) return;
        for (int i = 0; i < me.arrItemBag.Length; i++)
        {
            Item it = me.arrItemBag[i];
            if (it != null && it.template != null && it.template.id == tid)
            {
                sbyte slot = (sbyte)(it.indexUI >= 0 ? it.indexUI : i);
                Service.GetInstance().useItem(0, 1, slot, -1);
                return;
            }
        }
    }

    public static int GetTdltMinutes(Char me)
    {
        if (me == null || me.arrItemBag == null) return 0;
        for (int i = 0; i < me.arrItemBag.Length; i++)
        {
            Item it = me.arrItemBag[i];
            if (it != null && it.template != null && (it.template.id == 521 || it.template.id == 1523 || it.template.id == 1524)
                && it.itemOption != null && it.itemOption.Length > 0 && it.itemOption[0] != null && it.itemOption[0].param > 0)
            {
                return it.itemOption[0].param;
            }
        }
        return 0;
    }

    public static void UseAnyTdlt(Char me)
    {
        if (me == null || me.arrItemBag == null) return;
        for (int i = 0; i < me.arrItemBag.Length; i++)
        {
            Item it = me.arrItemBag[i];
            if (it != null && it.template != null && (it.template.id == 521 || it.template.id == 1523 || it.template.id == 1524)
                && it.itemOption != null && it.itemOption.Length > 0 && it.itemOption[0] != null && it.itemOption[0].param > 0)
            {
                sbyte slot = (sbyte)(it.indexUI >= 0 ? it.indexUI : i);
                Service.GetInstance().useItem(0, 1, slot, -1);
                return;
            }
        }
    }

    public static string Fold(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        string norm = s.Normalize(NormalizationForm.FormD);
        StringBuilder sb = new StringBuilder(norm.Length);
        for (int i = 0; i < norm.Length; i++)
        {
            char c = norm[i];
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (c == 'đ' || c == 'Đ') { sb.Append('d'); continue; }
            if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }
}
