// AutoTrainShopHelper — MOD X - H TEAM (ModX_Game).
// Máy trạng thái chuẩn TeaMobi v250 cho Auto Train: Dọn Rác (Bunma/Dende/Appule + cmd=7 ACK ngầm),
// Mua TDLT (Santa Map 5 + fresh shop nonce + buyType chuẩn + ClientInput + tự bật TĐLT), Mua Thỏi Vàng.
using System;
using System.Collections.Generic;

public sealed class AutoTrainShopHelper
{
    public const int MapDaoKame = 5;
    public const int NpcSanta = 39;
    public const int ItemTdltBase = 521;
    public const int ItemTdltPack300 = 1523;
    public const int ItemTdltPack2000 = 1524;
    public const int ItemGoldBar = 457;
    public const long GoldBarPrice = 37000000L;

    private const long TripTimeoutMs = 45000L;
    private const long UnsellableTtlMs = 180000L;
    private const long NormalSellCdMs = 5000L;
    private const long ErrorSellCdMs = 90000L;
    private const long NormalBuyCdMs = 30000L;
    private const long ErrorBuyCdMs = 180000L;

    public static readonly AutoTrainShopHelper Shared = new AutoTrainShopHelper();
    public static int ShopOpenNonce;

    private string activeMode = string.Empty; // "sell" | "tdlt" | "bar"
    private long tripStartMs;
    private int tripMapObserved = -1;
    private int tripShopNonce = -1;
    private long lastActMs;
    private long lastMoveMs;
    private long lastTicketExitMs;

    private long sellCdUntilMs;
    private long tdltCdUntilMs;
    private long barCdUntilMs;

    private int pendingSaleSlot = -1;
    private string pendingSaleKey = string.Empty;
    private long pendingSaleStartMs;
    private bool saleConfirmSent;
    private readonly Dictionary<string, int> sellFailCounts = new Dictionary<string, int>();
    private readonly Dictionary<string, long> unsellableUntilMs = new Dictionary<string, long>();

    private long buyPendingMs;
    private long buyBeforeTdltMs;
    private long buyBeforeGems;
    private long buyBeforeGold;
    private bool buyPendingPrereq521;
    private int buyStuckClicks;
    private bool manualTdltTrip;

    public bool IsBusy { get { return !string.IsNullOrEmpty(activeMode); } }
    public bool IsSellingActive { get { return activeMode == "sell"; } }

    public static void OnShopOpened()
    {
        ShopOpenNonce++;
    }

    public void Reset()
    {
        activeMode = string.Empty;
        tripStartMs = 0L;
        tripMapObserved = -1;
        tripShopNonce = -1;
        lastActMs = 0L;
        lastMoveMs = 0L;
        pendingSaleSlot = -1;
        pendingSaleKey = string.Empty;
        pendingSaleStartMs = 0L;
        saleConfirmSent = false;
        buyPendingMs = 0L;
        buyPendingPrereq521 = false;
        buyStuckClicks = 0;
        manualTdltTrip = false;
        sellFailCounts.Clear();
        unsellableUntilMs.Clear();
    }

    public static bool HasAnyActiveWork(bool trainOn, bool gobackOn, bool sellOn, bool tdltOn, bool goldBarOn)
    {
        return trainOn || gobackOn || sellOn || tdltOn || goldBarOn;
    }

    public static int GetSellTrashMapId(int planet)
    {
        if (planet == 1) return 7;
        if (planet == 2) return 14;
        return 0;
    }

    public static int GetSellTrashNpcId(int planet)
    {
        if (planet == 1) return 8;
        if (planet == 2) return 9;
        return 7;
    }

    public static sbyte ResolveShopBuyType(Item shopItem, sbyte fallback)
    {
        if (shopItem == null) return fallback;
        if (shopItem.isBuySpec) return 3;
        if (shopItem.buyType >= 0) return shopItem.buyType;
        if (shopItem.buyGold > 0 && shopItem.buyCoin <= 0) return 1;
        if (shopItem.buyCoin > 0 && shopItem.buyGold <= 0) return 0;
        return fallback;
    }

    public static bool IsProtectedFromTrashSell(Item item)
    {
        if (item == null || item.template == null) return true;
        int tid = item.template.id;
        if (tid == ItemTdltBase || tid == ItemTdltPack300 || tid == ItemTdltPack2000
            || tid == 193 || tid == 194 || tid == 454 || tid == 921
            || tid == ItemGoldBar || tid == AutoSkhLootFilter.ItemTicketPrivate
            || tid == AutoSkhLootFilter.ItemTicketPrivateAlt || tid == AutoSkhLootFilter.ItemClover
            || tid == AutoSkhLootFilter.ItemLoaLvt || tid == AutoSkhLootFilter.ItemTitleFastHand
            || tid == AutoSkhLootFilter.ItemPanVip || tid == AutoSkhLootFilter.ItemFireworkNro)
        {
            return true;
        }
        if (item.template.type == 6) return true;
        if (item.isLock || item.upgrade > 0 || item.isHaveOption(72)) return true;
        if (!string.IsNullOrEmpty(AutoSkhLootFilter.ExtractSetName(item))) return true;
        return false;
    }

    public static int ResolveTdltBuyTargetId(
        Item[][] arrItemShop,
        int preferredId,
        bool hasBase521InBag,
        out Item chosenItem,
        out bool isPrerequisite521)
    {
        chosenItem = null;
        isPrerequisite521 = false;
        if (arrItemShop == null) return -1;
        Item prefItem = FindShopItem(arrItemShop, preferredId);
        Item base521 = FindShopItem(arrItemShop, ItemTdltBase);
        if (preferredId != ItemTdltBase && prefItem != null)
        {
            if (!hasBase521InBag && base521 != null)
            {
                chosenItem = base521;
                isPrerequisite521 = true;
                return ItemTdltBase;
            }
            chosenItem = prefItem;
            return preferredId;
        }
        if (base521 != null)
        {
            chosenItem = base521;
            return ItemTdltBase;
        }
        if (prefItem != null)
        {
            chosenItem = prefItem;
            return preferredId;
        }
        return -1;
    }

    public static Item FindShopItem(Item[][] arrItemShop, int tid)
    {
        if (arrItemShop == null || tid <= 0) return null;
        for (int t = 0; t < arrItemShop.Length; t++)
        {
            Item[] tab = arrItemShop[t];
            if (tab == null) continue;
            for (int i = 0; i < tab.Length; i++)
            {
                Item it = tab[i];
                if (it != null && it.template != null && it.template.id == tid) return it;
            }
        }
        return null;
    }

    public static int FindShopMenuIndex(MyVector items, params string[] foldedHints)
    {
        if (items == null || items.Size() <= 0 || foldedHints == null) return -1;
        for (int h = 0; h < foldedHints.Length; h++)
        {
            string hint = foldedHints[h];
            if (string.IsNullOrEmpty(hint)) continue;
            for (int i = 0; i < items.Size(); i++)
            {
                Command cmd = items.Get(i) as Command;
                if (cmd == null) continue;
                string txt = AutoSkhShopManager.Fold(cmd.caption ?? string.Empty);
                if (txt.Contains("tuchoi") || txt.Contains("huy") || txt == "dong") continue;
                if (txt.Contains(hint)) return i;
            }
        }
        return -1;
    }

    public static bool TryRunNpcMenuOption(Char me, Npc npc, int idx)
    {
        if (GameCanvas.menu == null || !GameCanvas.menu.showMenu || GameCanvas.menu.menuItems == null) return false;
        if (idx < 0 || idx >= GameCanvas.menu.menuItems.Size()) return false;
        Command cmd = GameCanvas.menu.menuItems.Get(idx) as Command;
        if (cmd == null) return false;
        if (me != null && npc != null) me.npcFocus = npc;
        GameCanvas.menu.menuSelectedItem = idx;
        AutoController.instance.RunCommand(cmd);
        return true;
    }

    public static void SyncInputs(AutoTrainModule train)
    {
        if (train == null) return;
        if (train.itemFilter != null)
        {
            TrySyncIntField(train.itemFilter.oh_jtp, ref train.itemFilter.minEmptySlots, 1, 99);
            TrySyncIntField(train.itemFilter.oh_jto, ref train.itemFilter.sellStarThreshold, 0, 12);
            if (train.itemFilter.oh_jtq != null && !train.itemFilter.oh_jtq.isFocused)
            {
                string raw = train.itemFilter.oh_jtq.text ?? string.Empty;
                HashSet<int> parsed = new HashSet<int>();
                bool ok = true;
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    string[] parts = raw.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string s = parts[i].Trim();
                        if (s.Length == 0) continue;
                        int id;
                        if (!int.TryParse(s, out id) || id <= 0) { ok = false; break; }
                        parsed.Add(id);
                    }
                }
                if (ok)
                {
                    train.itemFilter.intSet_jtm.Clear();
                    foreach (int id in parsed) train.itemFilter.intSet_jtm.Add(id);
                }
            }
        }
        if (train.progressTracker != null)
        {
            TrySyncIntField(train.progressTracker.oh_jtx, ref train.progressTracker.targetItemId, 1, 99999);
            TrySyncIntField(train.progressTracker.oh_jtw, ref train.progressTracker.itemQuantity, 1, 999);
        }
        if (train.conditionChecker != null)
        {
            TrySyncIntField(train.conditionChecker.oh_jub, ref train.conditionChecker.minGold, 1, int.MaxValue);
        }
    }

    private static void TrySyncIntField(TField field, ref int target, int minVal, int maxVal)
    {
        if (field == null || field.isFocused || string.IsNullOrWhiteSpace(field.text)) return;
        int val;
        if (int.TryParse(field.text.Trim(), out val) && val >= minVal && val <= maxVal)
        {
            target = val;
        }
    }

    public bool CanStartSellTrip(Char me, TrainItemFilter filter, long nowMs)
    {
        if (me == null || filter == null || filter.boolSetting_jtj == null || !filter.boolSetting_jtj.value) return false;
        if (nowMs < sellCdUntilMs || me.arrItemBag == null) return false;
        if (AutoSkhShopManager.BagFree(me) >= filter.minEmptySlots) return false;
        return FindNextSellableSlot(me, filter, nowMs) >= 0;
    }

    public bool CanStartTdltTrip(Char me, TrainProgressTracker tracker, long nowMs)
    {
        if (me == null || tracker == null || tracker.boolSetting_jtr == null || !tracker.boolSetting_jtr.value) return false;
        if (nowMs < tdltCdUntilMs || GameScr.autoCombatOn || tracker.GetElapsed() > 0) return false;
        if (AutoSkhShopManager.BagFree(me) < 1 && !AutoSkhShopManager.HasInBag(me, ItemTdltBase)) return false;
        return true;
    }

    public bool CanStartGoldBarTrip(Char me, TrainConditionChecker checker, long nowMs)
    {
        if (me == null || checker == null || checker.boolSetting_jty == null || !checker.boolSetting_jty.value) return false;
        if (nowMs < barCdUntilMs) return false;
        return checker.CheckCondition();
    }

    public bool TryHandleSaleConfirm(sbyte itemType, short slot, string info)
    {
        bool skhSelling = AutoSkhModule.instance != null && AutoSkhModule.instance.IsSellingTrash;
        if (activeMode != "sell" && !skhSelling) return false;
        Service.GetInstance().SendShortData(1, itemType, slot);
        saleConfirmSent = true;
        lastActMs = TimeUtils.GetCurrentTimeMillis();
        return true;
    }

    public void OnServerInfo(string msg)
    {
        if (string.IsNullOrEmpty(activeMode) || string.IsNullOrEmpty(msg)) return;
        string low = AutoSkhShopManager.Fold(msg);
        long now = TimeUtils.GetCurrentTimeMillis();
        if (activeMode == "sell")
        {
            if (low.Contains("dayvang") || low.Contains("toida") || low.Contains("gioihanvang"))
            {
                Notify("Dọn Rác: đầy vàng — tạm nghỉ");
                AbortCurrent(AutoTrainModule.instance, now, ErrorSellCdMs);
                return;
            }
            if (low.Contains("khongtheban") || low.Contains("khongban") || low.Contains("khongduocban"))
            {
                if (!string.IsNullOrEmpty(pendingSaleKey))
                {
                    unsellableUntilMs[pendingSaleKey] = now + UnsellableTtlMs;
                    sellFailCounts.Remove(pendingSaleKey);
                }
                pendingSaleSlot = -1;
                pendingSaleKey = string.Empty;
                saleConfirmSent = false;
            }
            return;
        }
        if (low.Contains("khongdu") || low.Contains("conthieu") || low.Contains("daday")
            || low.Contains("1otrong") || low.Contains("khongthemua"))
        {
            Notify("Dừng mua shop: " + msg);
            AbortCurrent(AutoTrainModule.instance, now, ErrorBuyCdMs);
        }
    }

    public bool RequestImmediateTdltBuy(AutoTrainModule train, long nowMs)
    {
        if (train == null || train.progressTracker == null) return false;
        SyncInputs(train);
        manualTdltTrip = true;
        tdltCdUntilMs = 0L;
        BeginTrip("tdlt", nowMs);
        train.progressTracker.trainCount = Math.Max(1, train.progressTracker.itemQuantity);
        train.progressTracker.isReady = true;
        return true;
    }

    public bool Tick(AutoTrainModule train, Char me, long nowMs)
    {
        if (train == null || me == null) return false;
        SyncInputs(train);
        if (train.itemFilter != null && !train.itemFilter.boolSetting_jtj.value)
        {
            train.itemFilter.sellingInProgress = false;
            if (activeMode == "sell") AbortCurrent(train, nowMs, 0L);
        }
        if (train.progressTracker != null && !train.progressTracker.boolSetting_jtr.value && !manualTdltTrip)
        {
            train.progressTracker.isReady = false;
            if (activeMode == "tdlt") AbortCurrent(train, nowMs, 0L);
        }
        if (train.conditionChecker != null && !train.conditionChecker.boolSetting_jty.value)
        {
            train.conditionChecker.alwaysPass = false;
            if (activeMode == "bar") AbortCurrent(train, nowMs, 0L);
        }

        if (string.IsNullOrEmpty(activeMode))
        {
            if (train.itemFilter != null && (train.itemFilter.sellingInProgress || CanStartSellTrip(me, train.itemFilter, nowMs)))
            {
                BeginTrip("sell", nowMs);
                train.itemFilter.sellingInProgress = true;
            }
            else if (train.progressTracker != null && (train.progressTracker.isReady || CanStartTdltTrip(me, train.progressTracker, nowMs)))
            {
                BeginTrip("tdlt", nowMs);
                train.progressTracker.trainCount = Math.Max(1, train.progressTracker.itemQuantity);
                train.progressTracker.isReady = true;
            }
            else if (train.conditionChecker != null && (train.conditionChecker.alwaysPass || CanStartGoldBarTrip(me, train.conditionChecker, nowMs)))
            {
                BeginTrip("bar", nowMs);
                train.conditionChecker.alwaysPass = true;
            }
            else
            {
                return false;
            }
        }

        if (nowMs - tripStartMs > TripTimeoutMs)
        {
            Notify("Quá giờ " + (activeMode == "sell" ? "Dọn Rác" : (activeMode == "tdlt" ? "Mua TĐLT" : "Mua Thỏi Vàng")) + " — quay lại farm");
            AbortCurrent(train, nowMs, activeMode == "sell" ? ErrorSellCdMs : ErrorBuyCdMs);
            return true;
        }
        if (me.meDead)
        {
            if (train.gobackState != null && train.gobackState.kb_jsq != null && train.gobackState.kb_jsq.value)
            {
                Service.GetInstance().getQuayso();
            }
            return true;
        }
        if (AutoTrainModule.IsInPrivateTicketMap())
        {
            if (nowMs - lastTicketExitMs >= 2500L)
            {
                lastTicketExitMs = nowMs;
                int ticketId = AutoSkhShopManager.HasInBag(me, AutoSkhLootFilter.ItemTicketPrivate)
                    ? AutoSkhLootFilter.ItemTicketPrivate
                    : AutoSkhLootFilter.ItemTicketPrivateAlt;
                if (ticketId > 0) AutoSkhShopManager.UseBagItem(ticketId);
            }
            return true;
        }

        if (activeMode == "sell") TickSellTrash(train, me, nowMs);
        else if (activeMode == "tdlt") TickBuyTdlt(train, me, nowMs);
        else if (activeMode == "bar") TickBuyGoldBar(train, me, nowMs);
        return true;
    }

    private void BeginTrip(string mode, long nowMs)
    {
        activeMode = mode;
        tripStartMs = nowMs;
        tripMapObserved = -1;
        tripShopNonce = ShopOpenNonce;
        lastActMs = 0L;
        lastMoveMs = 0L;
        pendingSaleSlot = -1;
        pendingSaleKey = string.Empty;
        pendingSaleStartMs = 0L;
        saleConfirmSent = false;
        buyPendingMs = 0L;
        buyPendingPrereq521 = false;
        buyStuckClicks = 0;
        DialogWindow.instance.Close();
    }

    private void AbortCurrent(AutoTrainModule train, long nowMs, long cdMs)
    {
        string mode = activeMode;
        activeMode = string.Empty;
        tripStartMs = 0L;
        tripMapObserved = -1;
        pendingSaleSlot = -1;
        pendingSaleKey = string.Empty;
        saleConfirmSent = false;
        buyPendingMs = 0L;
        buyPendingPrereq521 = false;
        buyStuckClicks = 0;
        if (mode == "tdlt") manualTdltTrip = false;
        if (train != null)
        {
            if (mode == "sell" && train.itemFilter != null) train.itemFilter.sellingInProgress = false;
            if (mode == "tdlt" && train.progressTracker != null) train.progressTracker.isReady = false;
            if (mode == "bar" && train.conditionChecker != null) train.conditionChecker.alwaysPass = false;
            train.shopActionCounter = 0;
        }
        AutoSkhShopManager.CloseUi();
        if (cdMs > 0L)
        {
            if (mode == "sell") sellCdUntilMs = nowMs + cdMs;
            else if (mode == "tdlt") tdltCdUntilMs = nowMs + cdMs;
            else if (mode == "bar") barCdUntilMs = nowMs + cdMs;
        }
        if (mode == "tdlt" && !GameScr.autoCombatOn)
        {
            Char meNow = Char.GetChar();
            if (meNow != null && AutoSkhShopManager.GetTdltMinutes(meNow) > 0)
            {
                AutoSkhShopManager.UseAnyTdlt(meNow);
            }
        }
    }

    private bool EnsureAtMapAndFreshShop(Char me, int targetMap, int fallbackNpcId, long nowMs, params string[] npcKeywords)
    {
        if (TileMap.mapID != targetMap)
        {
            tripMapObserved = -1;
            AutoMapEngine nav = AutoMapEngine.instance;
            if (nav != null && (nav.runningCoroutine == null || nav.targetMapId != targetMap))
            {
                nav.goToMap(targetMap);
            }
            return false;
        }
        if (tripMapObserved != targetMap)
        {
            tripMapObserved = targetMap;
            AutoSkhShopManager.CloseUi();
            tripShopNonce = ShopOpenNonce;
            lastActMs = 0L;
        }
        Npc npc = AutoSkhShopManager.FindNpc(fallbackNpcId, npcKeywords);
        int npcId = (npc != null && npc.template != null) ? npc.template.npcTemplateId : fallbackNpcId;
        if (npc != null)
        {
            int dx = Math.Abs(npc.cx - me.cx);
            int dy = Math.Abs(npc.cy - me.cy);
            if (dx > 48 || dy > 60)
            {
                if (!GameScr.autoCombatOn && (dx + dy) > 120)
                {
                    if (nowMs - lastMoveMs >= TrainFarmOptimizer.NonTdltMoveGateMs)
                    {
                        lastMoveMs = nowMs;
                        TrainFarmOptimizer.StepBoundedToward(me, npc.cx, npc.cy, TrainFarmOptimizer.NonTdltMaxHopPx, false);
                    }
                }
                else if (nowMs - lastMoveMs >= 300L)
                {
                    lastMoveMs = nowMs;
                    AutoSkhShopManager.TeleportTo(me, npc.cx, npc.cy);
                }
                return false;
            }
        }

        if (ShopOpenNonce != tripShopNonce && GameCanvas.panel != null && GameCanvas.panel.isShow && me.arrItemShop != null)
        {
            return true;
        }

        if (GameCanvas.menu != null && GameCanvas.menu.showMenu && GameCanvas.menu.menuItems != null && GameCanvas.menu.menuItems.Size() > 0)
        {
            if (nowMs - lastActMs >= 650L)
            {
                lastActMs = nowMs;
                int idx = FindShopMenuIndex(GameCanvas.menu.menuItems, "cuahang", "shop", "muaban", "ban");
                if (idx < 0) idx = 0;
                TryRunNpcMenuOption(me, npc, idx);
            }
            return false;
        }

        if (nowMs - lastActMs >= 1100L)
        {
            lastActMs = nowMs;
            if (npc != null) me.npcFocus = npc;
            Service.GetInstance().requestMapSelect(npcId);
        }
        return false;
    }

    private void TickSellTrash(AutoTrainModule train, Char me, long nowMs)
    {
        int sellMap = GetSellTrashMapId(me.planet);
        int sellNpc = GetSellTrashNpcId(me.planet);
        if (!EnsureAtMapAndFreshShop(me, sellMap, sellNpc, nowMs, "bunma", "dende", "appule")) return;

        if (pendingSaleSlot >= 0)
        {
            Item cur = (me.arrItemBag != null && pendingSaleSlot < me.arrItemBag.Length) ? me.arrItemBag[pendingSaleSlot] : null;
            string curKey = MakeSlotKey(pendingSaleSlot, cur);
            if (cur == null || curKey != pendingSaleKey)
            {
                sellFailCounts.Remove(pendingSaleKey);
                pendingSaleSlot = -1;
                pendingSaleKey = string.Empty;
                saleConfirmSent = false;
            }
            else if (!saleConfirmSent && nowMs - pendingSaleStartMs >= 1300L)
            {
                saleConfirmSent = true;
                short idx = (short)(cur.indexUI >= 0 ? cur.indexUI : pendingSaleSlot);
                Service.GetInstance().SendShortData(1, 1, idx);
                return;
            }
            else if (nowMs - pendingSaleStartMs >= 2400L)
            {
                int fails;
                sellFailCounts.TryGetValue(pendingSaleKey, out fails);
                fails++;
                if (fails >= 2)
                {
                    unsellableUntilMs[pendingSaleKey] = nowMs + UnsellableTtlMs;
                    sellFailCounts.Remove(pendingSaleKey);
                }
                else
                {
                    sellFailCounts[pendingSaleKey] = fails;
                }
                pendingSaleSlot = -1;
                pendingSaleKey = string.Empty;
                saleConfirmSent = false;
            }
            else
            {
                return;
            }
        }

        if (nowMs - lastActMs < 550L) return;
        int nextSlot = FindNextSellableSlot(me, train.itemFilter, nowMs);
        if (nextSlot < 0)
        {
            AbortCurrent(train, nowMs, NormalSellCdMs);
            return;
        }
        Item it = me.arrItemBag[nextSlot];
        short uiSlot = (short)(it.indexUI >= 0 ? it.indexUI : nextSlot);
        pendingSaleSlot = nextSlot;
        pendingSaleKey = MakeSlotKey(nextSlot, it);
        pendingSaleStartMs = nowMs;
        saleConfirmSent = false;
        lastActMs = nowMs;
        Service.GetInstance().SendShortData(0, 1, uiSlot);
    }

    private void TickBuyTdlt(AutoTrainModule train, Char me, long nowMs)
    {
        if (!EnsureAtMapAndFreshShop(me, MapDaoKame, NpcSanta, nowMs, "santa")) return;
        TrainProgressTracker tracker = train.progressTracker;
        if (buyPendingMs > 0L)
        {
            long curTdlt = tracker.GetElapsed();
            long curGems = (long)me.luong + (long)me.luongKhoa;
            bool bought = curTdlt > buyBeforeTdltMs
                || curGems < buyBeforeGems
                || (buyPendingPrereq521 && AutoSkhShopManager.HasInBag(me, ItemTdltBase));
            if (bought)
            {
                buyPendingMs = 0L;
                buyStuckClicks = 0;
                if (!buyPendingPrereq521) tracker.trainCount--;
            }
            else if (nowMs - buyPendingMs < 2000L)
            {
                return;
            }
            else
            {
                buyPendingMs = 0L;
                buyStuckClicks++;
                if (buyStuckClicks >= 3)
                {
                    Notify("Không mua được TĐLT (thiếu ngọc/đầy túi) — quay lại farm");
                    AbortCurrent(train, nowMs, ErrorBuyCdMs);
                    return;
                }
            }
        }

        if (tracker.trainCount < 1)
        {
            AbortCurrent(train, nowMs, NormalBuyCdMs);
            if (!GameScr.autoCombatOn && AutoSkhShopManager.GetTdltMinutes(me) > 0)
            {
                AutoSkhShopManager.UseAnyTdlt(me);
            }
            return;
        }

        if (nowMs - lastActMs < 800L) return;
        Item shopItem;
        bool isPrereq521;
        int chosenId = ResolveTdltBuyTargetId(
            me.arrItemShop,
            tracker.targetItemId,
            AutoSkhShopManager.HasInBag(me, ItemTdltBase),
            out shopItem,
            out isPrereq521);
        if (chosenId <= 0 || shopItem == null)
        {
            Notify("Không tìm thấy TĐLT trong cửa hàng Santa");
            AbortCurrent(train, nowMs, ErrorBuyCdMs);
            return;
        }
        sbyte buyType = ResolveShopBuyType(shopItem, 1);
        buyBeforeTdltMs = tracker.GetElapsed();
        buyBeforeGems = (long)me.luong + (long)me.luongKhoa;
        buyPendingMs = nowMs;
        buyPendingPrereq521 = isPrereq521;
        lastActMs = nowMs;
        AutoSkhShopManager.ArmClientInput(1, nowMs);
        Service.GetInstance().buyItem(buyType, chosenId, 0);
    }

    private void TickBuyGoldBar(AutoTrainModule train, Char me, long nowMs)
    {
        if (!EnsureAtMapAndFreshShop(me, MapDaoKame, NpcSanta, nowMs, "santa")) return;
        if (buyPendingMs > 0L)
        {
            if (me.xu < buyBeforeGold)
            {
                buyPendingMs = 0L;
                buyStuckClicks = 0;
            }
            else if (nowMs - buyPendingMs < 2000L)
            {
                return;
            }
            else
            {
                buyPendingMs = 0L;
                buyStuckClicks++;
                if (buyStuckClicks >= 3)
                {
                    AbortCurrent(train, nowMs, ErrorBuyCdMs);
                    return;
                }
            }
        }
        Item shopItem = FindShopItem(me.arrItemShop, ItemGoldBar);
        if (shopItem == null)
        {
            AbortCurrent(train, nowMs, ErrorBuyCdMs);
            return;
        }
        long barCost = shopItem.buyCoin > 0 ? (long)shopItem.buyCoin : GoldBarPrice;
        if (me.xu < barCost)
        {
            AbortCurrent(train, nowMs, NormalBuyCdMs);
            return;
        }
        if (nowMs - lastActMs < 800L) return;
        sbyte buyType = ResolveShopBuyType(shopItem, 0);
        buyBeforeGold = me.xu;
        buyPendingMs = nowMs;
        lastActMs = nowMs;
        AutoSkhShopManager.ArmClientInput(1, nowMs);
        Service.GetInstance().buyItem(buyType, ItemGoldBar, 0);
    }

    private int FindNextSellableSlot(Char me, TrainItemFilter filter, long nowMs)
    {
        if (me == null || me.arrItemBag == null || filter == null) return -1;
        for (int i = me.arrItemBag.Length - 1; i >= 0; i--)
        {
            Item it = me.arrItemBag[i];
            if (it == null || !filter.CheckItem(it)) continue;
            string key = MakeSlotKey(i, it);
            long blUntil;
            if (unsellableUntilMs.TryGetValue(key, out blUntil))
            {
                if (nowMs < blUntil) continue;
                unsellableUntilMs.Remove(key);
            }
            return i;
        }
        return -1;
    }

    private static string MakeSlotKey(int slot, Item it)
    {
        if (it == null || it.template == null) return string.Empty;
        return slot + ":" + it.template.id + ":" + it.quantity;
    }

    private static void Notify(string text)
    {
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(text, 0);
    }
}
