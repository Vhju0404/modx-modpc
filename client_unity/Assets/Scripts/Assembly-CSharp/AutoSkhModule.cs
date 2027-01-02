// AutoSkhModule — MOD X - H TEAM (ModX_Game).
// Port trọn bộ logic ngoài combat của Auto Up SKH v2.6.1 (Sinh tồn/Hồi sinh miễn phí, Cất rương SKH/Sao,
// Bán rác NPC 16/7/8/9, Tự mua Santa/Bùa BHM khóa Ngọc, Map riêng 1825, Tự tìm khu vắng, Báo cáo Loot live).
// TUYỆT ĐỐI KHÔNG can thiệp logic đánh quái: ủy quyền 100% combat cho AutoTrainModule (bản Up Vàng).
using System;
using System.Collections.Generic;

public sealed class AutoSkhModule
{
    public static readonly AutoSkhModule instance = new AutoSkhModule();

    public AutoSkhProfile profile = new AutoSkhProfile();
    public readonly AutoSkhShopManager shop = new AutoSkhShopManager();
    public bool isActive;
    public string fsmState = "IDLE";
    public string statusText = string.Empty;

    private readonly Dictionary<int, long> recentZones = new Dictionary<int, long>();
    private readonly HashSet<string> knownLootKeys = new HashSet<string>();

    private long lastTickMs;
    private long lastStatePushMs;
    private int lastMapId = -1;
    private int lastZoneId = -1;
    private long mapEnteredMs;
    private long homeEnteredMs;
    private long lastExpValue;
    private long lastExpMs;
    private bool switchedNoExp;

    private bool isStoreMode;
    private long storeStartMs;
    private long storeCdUntil;
    private bool stoppedBoxFull;

    private bool isSellMode;
    private long sellStartMs;
    private long sellCdUntil;
    private int sellShopNonce = -1;

    public bool IsSellingTrash { get { return isSellMode; } }

    private bool awaitingZoneList;
    private long lastZoneReqMs;
    private long lastBagOpMs;
    private long lastHomeHarvestMs;
    private long lastHomeExitMs;
    private long lastReviveMs;
    private long lastBeanMs;
    private long lastGrapeMs;
    private long lastAskClanMs;
    private long lastTdltUseMs;
    private long lastCloverUseMs;
    private long lastTicketUseMs;

    public void ApplyProfile(AutoSkhProfile next)
    {
        if (next != null) profile = next;
    }

    public void Start(AutoSkhProfile next)
    {
        if (next != null) profile = next;
        isActive = true;
        stoppedBoxFull = false;
        isStoreMode = false;
        isSellMode = false;
        awaitingZoneList = false;
        switchedNoExp = false;
        shop.Reset();
        recentZones.Clear();
        SnapshotExistingLoot(Char.GetChar());
        long now = TimeUtils.GetCurrentTimeMillis();
        mapEnteredMs = now;
        lastExpMs = now;
        Char me = Char.GetChar();
        lastExpValue = me != null ? me.cPower : 0L;
        fsmState = "INIT";
        statusText = "Khởi động Auto Up SKH";
        PushSkhState(true);
    }

    public void Stop(bool turnOffTrain)
    {
        bool wasActive = isActive;
        isActive = false;
        isStoreMode = false;
        isSellMode = false;
        awaitingZoneList = false;
        stoppedBoxFull = false;
        shop.Reset();
        if (turnOffTrain) SetTrainActive(false);
        AutoSkhShopManager.CloseUi();
        fsmState = "IDLE";
        statusText = "Đã dừng";
        if (wasActive) PushSkhState(true);
    }

    public void OnServerInfo(string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        long nowMs = TimeUtils.GetCurrentTimeMillis();
        AutoSkhLootFilter.Shared.OnServerInfo(text, nowMs);
        AutoDropManager.Shared.OnServerInfo(text, nowMs, AutoSkhLootFilter.Shared);
        shop.OnServerInfo(text);
        if (!isActive) return;
        string low = text.ToLowerInvariant();
        if (low.Contains("rương đồ đã đầy") || low.Contains("ruong do da day"))
        {
            HandleBoxFull(TimeUtils.GetCurrentTimeMillis());
        }
    }

    public void OnZoneListReceived()
    {
        if (!isActive || !awaitingZoneList) return;
        awaitingZoneList = false;
        long now = TimeUtils.GetCurrentTimeMillis();
        int best = PickBestEmptyZone(now, true);
        if (best >= 0 && best != TileMap.zoneID)
        {
            lastZoneReqMs = now;
            recentZones[best] = now;
            Service.GetInstance().requestItemInfo(best, -1);
            lastExpMs = now;
            fsmState = "ZONE";
            statusText = "Đổi sang khu vắng K" + best;
        }
    }

    public void Update()
    {
        if (!isActive) return;
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - lastTickMs < 200L) return;
        lastTickMs = now;

        Char me = Char.GetChar();
        if (me == null) return;

        if (TileMap.mapID != lastMapId || TileMap.zoneID != lastZoneId)
        {
            lastMapId = TileMap.mapID;
            lastZoneId = TileMap.zoneID;
            mapEnteredMs = now;
            switchedNoExp = false;
            recentZones[TileMap.zoneID] = now;
            if (TileMap.mapID == MyHome(me)) homeEnteredMs = now; else homeEnteredMs = 0L;
        }
        if (me.cPower > lastExpValue)
        {
            lastExpValue = me.cPower;
            lastExpMs = now;
            switchedNoExp = false;
        }
        ScanAndReportNewLoot(me);
        PushSkhState(false);

        if (stoppedBoxFull)
        {
            SetTrainActive(false);
            fsmState = "BOX_FULL";
            statusText = "Full rương đồ — đã dừng tại nhà";
            return;
        }

        // 1. Chết -> Hồi sinh về nhà miễn phí (cmd=-15) hoặc ngọc nếu người dùng bật
        if (me.meDead)
        {
            SetTrainActive(false);
            if (now - lastReviveMs >= 2500L)
            {
                lastReviveMs = now;
                if (profile.ReviveWithGem && (me.luong + me.luongKhoa) >= 1)
                {
                    Service.GetInstance().leaveClan();
                    fsmState = "REVIVE";
                    statusText = "Hồi sinh tại chỗ";
                }
                else if (profile.AutoReviveHome)
                {
                    Service.GetInstance().getQuayso();
                    fsmState = "REVIVE";
                    statusText = "Về nhà hồi sinh miễn phí";
                }
            }
            return;
        }

        // 2. Sinh tồn & vật phẩm (Đậu, Nho tím, Xin đậu, Cỏ 4 lá, TĐLT)
        TickSurvivalAndConsumables(me, now);

        bool inPrivate = IsInPrivateMap();

        // 3. Cất đồ SKH / Sao về rương nhà khi túi sắp đầy
        if (!isStoreMode && !isSellMode && !shop.IsBusy && profile.AutoStoreHome && now >= storeCdUntil)
        {
            if (AutoSkhShopManager.BagFree(me) <= 2 && CountToStore(me) > 0)
            {
                isStoreMode = true;
                storeStartMs = now;
            }
        }
        if (isStoreMode)
        {
            SetTrainActive(false);
            TickStoreAtHome(me, now, inPrivate);
            return;
        }

        // 4. Bán đồ rác thường tại NPC làng hành tinh (16/7/8/9)
        if (!isSellMode && !shop.IsBusy && profile.AutoSellTrash && now >= sellCdUntil)
        {
            if (AutoSkhShopManager.BagFree(me) <= 2 && CountToSell(me) > 0)
            {
                isSellMode = true;
                sellStartMs = now;
                AutoSkhShopManager.CloseUi();
                sellShopNonce = AutoTrainShopHelper.ShopOpenNonce;
            }
        }
        if (isSellMode)
        {
            SetTrainActive(false);
            TickSellTrash(me, now, inPrivate);
            return;
        }

        // 5. Tự mua Santa / Bùa Bà Hạt Mít / Danh hiệu (có khóa Ngọc GemGate)
        if (!shop.IsBusy)
        {
            shop.CheckAndStartTrip(me, profile, now, inPrivate);
        }
        if (shop.IsBusy)
        {
            SetTrainActive(false);
            shop.Tick(me, profile, now, inPrivate);
            fsmState = "SHOP";
            statusText = shop.StatusText;
            return;
        }

        // 6. Đang ở trong nhà -> thu đậu & ra ngoài
        if (TileMap.mapID == MyHome(me))
        {
            SetTrainActive(false);
            TickExitHome(me, now);
            return;
        }

        // 7. Chạy XMap tới map Up SKH (dùng AutoMapEngine có sẵn của Mod PC)
        int targetMap = profile.ResolveTargetMap(me);
        if (TileMap.mapID != targetMap)
        {
            SetTrainActive(false);
            if (inPrivate)
            {
                if (now - lastTicketUseMs >= 2500L) { lastTicketUseMs = now; AutoSkhShopManager.UseBagItem(AutoSkhLootFilter.ItemTicketPrivate); }
                fsmState = "TRAVEL";
                statusText = "Rời map riêng tới M" + targetMap;
                return;
            }
            AutoMapEngine nav = AutoMapEngine.instance;
            if (nav != null && (nav.runningCoroutine == null || nav.targetMapId != targetMap))
            {
                nav.goToMap(targetMap);
            }
            fsmState = "TRAVEL";
            statusText = "Đi XMap tới " + AutoController.SafeMapName(targetMap) + " (M" + targetMap + ")";
            return;
        }

        // 8. Chế độ Vé riêng tư [1825]
        if (profile.IsPrivateTicketMode && !inPrivate)
        {
            int ticketId = AutoSkhShopManager.HasInBag(me, AutoSkhLootFilter.ItemTicketPrivate)
                ? AutoSkhLootFilter.ItemTicketPrivate
                : (AutoSkhShopManager.HasInBag(me, AutoSkhLootFilter.ItemTicketPrivateAlt) ? AutoSkhLootFilter.ItemTicketPrivateAlt : 0);
            if (ticketId > 0)
            {
                SetTrainActive(false);
                if (now - lastTicketUseMs >= 3000L)
                {
                    lastTicketUseMs = now;
                    AutoSkhShopManager.UseBagItem(ticketId);
                }
                fsmState = "TICKET";
                statusText = "Dùng Vé riêng tư vào map riêng";
                return;
            }
        }

        // 9. Chọn khu vắng / khu cố định + Watchdog không nhảy TN
        if (!inPrivate && TickZoneSelection(now))
        {
            return;
        }

        // 10. FARM — Ủy quyền 100% đánh quái cho AutoTrainModule (bản Up Vàng gốc, KHÔNG động vào logic đánh!)
        if (ServerScr.instance != null && ServerScr.instance.vecServer != null && !ServerScr.instance.vecServer.value)
        {
            ServerScr.instance.vecServer.value = true;
        }
        if (profile.AutoAttack)
        {
            SetTrainActive(true);
        }
        fsmState = "FARM";
        statusText = (inPrivate ? "Map riêng " : "Khu K" + TileMap.zoneID + " ") + AutoController.SafeMapName(TileMap.mapID);
    }

    private void TickSurvivalAndConsumables(Char me, long now)
    {
        if (now - lastBeanMs >= 1500L)
        {
            bool lowHp = profile.AutoBeanHp > 0 && me.cMaxHP > 0 && (me.cHP * 100L / me.cMaxHP) <= profile.AutoBeanHp;
            bool lowMp = profile.AutoBeanMp > 0 && me.cMaxMP > 0 && (me.cMP * 100L / me.cMaxMP) <= profile.AutoBeanMp;
            if (lowHp || lowMp)
            {
                lastBeanMs = now;
                UseAnyBean(me);
            }
        }
        if (profile.AutoPurpleGrape > 0 && me.cMaxStamina > 0 && (me.skillStateTimer * 100 / me.cMaxStamina) <= profile.AutoPurpleGrape && now - lastGrapeMs >= 2500L)
        {
            if (AutoSkhShopManager.HasInBag(me, 211)) { lastGrapeMs = now; AutoSkhShopManager.UseBagItem(211); }
            else if (AutoSkhShopManager.HasInBag(me, 212)) { lastGrapeMs = now; AutoSkhShopManager.UseBagItem(212); }
        }
        if (profile.AutoAskClanBean && me.clan != null && now - lastAskClanMs >= 305000L)
        {
            lastAskClanMs = now;
            Service.GetInstance().clanMessage(1, "", -1);
        }
        if (profile.AutoUseTdlt && profile.IsTdltMode && !AutoSkhLootFilter.HasBuffIcon(AutoSkhLootFilter.IconTdlt)
            && AutoSkhShopManager.GetTdltMinutes(me) > 0 && now - lastTdltUseMs >= 4000L)
        {
            lastTdltUseMs = now;
            AutoSkhShopManager.UseAnyTdlt(me);
        }
        if (profile.AutoUseClover && !AutoSkhLootFilter.HasBuffIcon(AutoSkhLootFilter.IconClover)
            && AutoSkhShopManager.HasInBag(me, AutoSkhLootFilter.ItemClover) && now - lastCloverUseMs >= 4000L)
        {
            lastCloverUseMs = now;
            AutoSkhShopManager.UseBagItem(AutoSkhLootFilter.ItemClover);
        }
    }

    private void TickStoreAtHome(Char me, long now, bool inPrivate)
    {
        if (now - storeStartMs > 45000L)
        {
            isStoreMode = false;
            storeCdUntil = now + 120000L;
            AutoSkhShopManager.CloseUi();
            return;
        }
        if (inPrivate)
        {
            if (now - lastTicketUseMs >= 2500L) { lastTicketUseMs = now; AutoSkhShopManager.UseBagItem(AutoSkhLootFilter.ItemTicketPrivate); }
            fsmState = "STORE"; statusText = "Rời map riêng về nhà cất đồ";
            return;
        }
        int home = MyHome(me);
        if (TileMap.mapID != home)
        {
            AutoMapEngine nav = AutoMapEngine.instance;
            if (nav != null && (nav.runningCoroutine == null || nav.targetMapId != home)) nav.goToMap(home);
            fsmState = "STORE"; statusText = "Về nhà cất đồ SKH/Sao";
            return;
        }
        if (IsBoxFull(me)) { HandleBoxFull(now); return; }
        if (now - lastBagOpMs < 650L) return;
        AutoSkhLootFilter.Shared.Prune(me.arrItemBag);
        if (me.arrItemBag != null)
        {
            for (int i = me.arrItemBag.Length - 1; i >= 0; i--)
            {
                Item it = me.arrItemBag[i];
                if (it != null && AutoSkhLootFilter.Shared.ShouldStore(it, i, profile.KeepSkh, profile.MinStarKeep))
                {
                    lastBagOpMs = now;
                    sbyte slot = (sbyte)(it.indexUI >= 0 ? it.indexUI : i);
                    AutoSkhLootFilter.Shared.RecordStoreAttempt(it, i);
                    Service.GetInstance().SendTwoBytes(1, slot);
                    fsmState = "STORE";
                    statusText = "Cất rương: " + (it.template != null ? it.template.name : string.Empty);
                    return;
                }
            }
        }
        isStoreMode = false;
        fsmState = "TRAVEL";
        statusText = "Đã cất rương xong";
    }

    private void HandleBoxFull(long now)
    {
        isStoreMode = false;
        if (profile.OnBoxFull == "stop_at_home")
        {
            stoppedBoxFull = true;
            SetTrainActive(false);
            fsmState = "BOX_FULL";
            statusText = "Full rương — dừng tại nhà";
        }
        else
        {
            storeCdUntil = now + 300000L;
            fsmState = "TRAVEL";
            statusText = "Full rương — tiếp tục farm";
        }
        PushSkhState(true);
    }

    private void TickExitHome(Char me, long now)
    {
        if (homeEnteredMs == 0L) homeEnteredMs = now;
        fsmState = "TRAVEL";
        statusText = "Thu đậu & ra khỏi nhà";
        GameScr scr = GameScr.getNpcTask();
        bool hasPeas = scr != null && scr.kn_hwk != null && scr.kn_hwk.currPeas > 0 && !scr.kn_hwk.isUpdateTree;
        if (AutoSkhShopManager.BagFree(me) > 0 && hasPeas && now - lastHomeHarvestMs >= 800L)
        {
            lastHomeHarvestMs = now;
            Service.GetInstance().requestMapSelect(4);
            Service.GetInstance().confirmMenu(4, 0);
            if (now - homeEnteredMs < 1800L) return;
        }
        if (now - lastHomeExitMs >= 700L)
        {
            lastHomeExitMs = now;
            Service.GetInstance().getMapOffline();
        }
    }

    private void TickSellTrash(Char me, long now, bool inPrivate)
    {
        if (now - sellStartMs > 45000L)
        {
            isSellMode = false;
            sellCdUntil = now + 120000L;
            AutoSkhShopManager.CloseUi();
            return;
        }
        if (inPrivate)
        {
            if (now - lastTicketUseMs >= 2500L) { lastTicketUseMs = now; AutoSkhShopManager.UseBagItem(AutoSkhLootFilter.ItemTicketPrivate); }
            fsmState = "SELL"; statusText = "Rời map riêng bán rác";
            return;
        }
        int sellMap = AutoTrainShopHelper.GetSellTrashMapId(me.planet);
        if (TileMap.mapID != sellMap)
        {
            sellShopNonce = AutoTrainShopHelper.ShopOpenNonce;
            AutoMapEngine nav = AutoMapEngine.instance;
            if (nav != null && (nav.runningCoroutine == null || nav.targetMapId != sellMap)) nav.goToMap(sellMap);
            fsmState = "SELL"; statusText = "Tới Map " + sellMap + " bán rác";
            return;
        }
        int fallbackNpc = AutoTrainShopHelper.GetSellTrashNpcId(me.planet);
        Npc npc = AutoSkhShopManager.FindNpc(fallbackNpc, "dende", "appule", "bunma") ?? AutoSkhShopManager.FindNpc(16, "dende", "appule", "bunma");
        int npcId = (npc != null && npc.template != null) ? npc.template.npcTemplateId : fallbackNpc;
        if (npc != null && Math.Abs(npc.cx - me.cx) > 48)
        {
            if (now - lastBagOpMs >= 350L) { lastBagOpMs = now; AutoSkhShopManager.TeleportTo(me, npc.cx, npc.cy); }
            fsmState = "SELL"; statusText = "Tới NPC bán rác";
            return;
        }
        if (AutoTrainShopHelper.ShopOpenNonce != sellShopNonce && GameCanvas.panel != null && GameCanvas.panel.isShow && me.arrItemShop != null)
        {
            if (now - lastBagOpMs < 650L) return;
            AutoSkhLootFilter.Shared.Prune(me.arrItemBag);
            if (me.arrItemBag != null)
            {
                for (int i = me.arrItemBag.Length - 1; i >= 0; i--)
                {
                    Item it = me.arrItemBag[i];
                    if (it != null && AutoSkhLootFilter.Shared.ShouldSell(it, i, profile.KeepSkh, profile.MinStarKeep, profile.SellItemIds))
                    {
                        lastBagOpMs = now;
                        short slot = (short)(it.indexUI >= 0 ? it.indexUI : i);
                        AutoSkhLootFilter.Shared.RecordSellAttempt(it, i);
                        Service.GetInstance().SendShortData(0, 1, slot);
                        fsmState = "SELL";
                        statusText = "Bán rác: " + (it.template != null ? it.template.name : string.Empty);
                        return;
                    }
                }
            }
            isSellMode = false;
            AutoSkhShopManager.CloseUi();
            fsmState = "TRAVEL";
            statusText = "Đã bán sạch rác";
            return;
        }
        if (GameCanvas.menu == null || !GameCanvas.menu.showMenu)
        {
            if (now - lastBagOpMs >= 1100L)
            {
                lastBagOpMs = now;
                if (npc != null) me.npcFocus = npc;
                Service.GetInstance().requestMapSelect(npcId);
            }
        }
        else if (now - lastBagOpMs >= 650L)
        {
            lastBagOpMs = now;
            int idx = AutoSkhShopManager.FindMenuIndexContains("cuahang", "shop", "dongy");
            if (idx < 0) idx = 0;
            if (!AutoTrainShopHelper.TryRunNpcMenuOption(me, npc, idx))
            {
                Service.GetInstance().confirmMenu((short)npcId, (sbyte)idx);
                GameCanvas.menu.doCloseMenu();
            }
        }
    }

    private bool TickZoneSelection(long now)
    {
        if (profile.ZoneStrategy == "stay") return false;
        bool canSwitch = (now - mapEnteredMs >= 6000L) && (now - lastZoneReqMs >= 10000L);
        if (profile.ZoneStrategy == "fixed")
        {
            if (TileMap.zoneID != profile.FixedZoneId && canSwitch)
            {
                lastZoneReqMs = now;
                Service.GetInstance().requestItemInfo(profile.FixedZoneId, -1);
                lastExpMs = now;
                fsmState = "ZONE";
                statusText = "Vào khu cố định K" + profile.FixedZoneId;
                return true;
            }
            return false;
        }
        int others = CountOtherPlayers();
        if (profile.MaxPlayersInZone > 0 && others >= profile.MaxPlayersInZone && canSwitch)
        {
            RequestZoneList(now, "Khu đông (" + (others + 1) + " ng) -> tìm khu vắng");
            return true;
        }
        if (profile.NoExpSwitchSec > 0 && !switchedNoExp && canSwitch && ((now - lastExpMs) / 1000L) >= profile.NoExpSwitchSec)
        {
            switchedNoExp = true;
            RequestZoneList(now, profile.NoExpSwitchSec + "s không nhảy SM -> đổi khu vắng");
            return true;
        }
        return false;
    }

    private void RequestZoneList(long now, string note)
    {
        lastZoneReqMs = now;
        awaitingZoneList = true;
        Service.GetInstance().requestChangeMap();
        fsmState = "ZONE";
        statusText = note;
    }

    private int PickBestEmptyZone(long now, bool excludeCurrent)
    {
        GameScr scr = GameScr.getNpcTask();
        if (scr == null || scr.intArray_htf == null || scr.intArray_hth == null) return -1;
        int len = Math.Min(scr.intArray_htf.Length, scr.intArray_hth.Length);
        int bestFresh = -1, minFresh = int.MaxValue, bestAny = -1, minAny = int.MaxValue;
        for (int i = 0; i < len; i++)
        {
            int zid = scr.intArray_htf[i];
            if (excludeCurrent && zid == TileMap.zoneID) continue;
            int np = scr.intArray_hth[i];
            int mp = (scr.intArray_hti != null && i < scr.intArray_hti.Length) ? scr.intArray_hti[i] : 15;
            if (mp > 0 && np >= mp) continue;
            if (np < minAny) { minAny = np; bestAny = zid; }
            long vAt;
            bool recent = recentZones.TryGetValue(zid, out vAt) && (now - vAt < 90000L);
            if (!recent)
            {
                if (np == 0) return zid;
                if (np < minFresh) { minFresh = np; bestFresh = zid; }
            }
        }
        return (bestFresh >= 0 && minFresh <= minAny + 1) ? bestFresh : bestAny;
    }

    private static void SetTrainActive(bool on)
    {
        AutoTrainModule tr = AutoTrainModule.instance;
        if (tr == null || tr.boolSetting_juf == null) return;
        if (tr.boolSetting_juf.value == on) return;
        tr.boolSetting_juf.value = on;
        tr.perform(2, null);
    }

    private static void UseAnyBean(Char me)
    {
        if (me == null || me.arrItemBag == null) return;
        for (int i = 0; i < me.arrItemBag.Length; i++)
        {
            Item it = me.arrItemBag[i];
            if (it != null && it.template != null && it.template.type == 6)
            {
                Service.GetInstance().useItem(0, 1, -1, it.template.id);
                return;
            }
        }
    }

    private int CountToStore(Char me)
    {
        if (me == null || me.arrItemBag == null) return 0;
        int n = 0;
        for (int i = 0; i < me.arrItemBag.Length; i++)
            if (me.arrItemBag[i] != null && AutoSkhLootFilter.Shared.ShouldStore(me.arrItemBag[i], i, profile.KeepSkh, profile.MinStarKeep)) n++;
        return n;
    }

    private int CountToSell(Char me)
    {
        if (me == null || me.arrItemBag == null) return 0;
        int n = 0;
        for (int i = 0; i < me.arrItemBag.Length; i++)
            if (me.arrItemBag[i] != null && AutoSkhLootFilter.Shared.ShouldSell(me.arrItemBag[i], i, profile.KeepSkh, profile.MinStarKeep, profile.SellItemIds)) n++;
        return n;
    }

    private static int CountOtherPlayers()
    {
        if (GameScr.ll_hpz == null) return 0;
        Char me = Char.GetChar();
        int cnt = 0;
        for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
        {
            Char c = GameScr.ll_hpz.Get(i) as Char;
            if (c != null && (me == null || c.cID != me.cID) && !c.hasRedName && c.cID > 0) cnt++;
        }
        return cnt;
    }

    private static bool IsInPrivateMap()
    {
        return (TileMap.mapID == 3 || TileMap.mapID == 11 || TileMap.mapID == 17)
            && TileMap.ll_nqu != null && TileMap.ll_nqu.Size() == 0;
    }

    private static int MyHome(Char me) { return (me != null ? me.planet : 0) + 21; }

    private static bool IsBoxFull(Char me)
    {
        if (me == null || me.arrItemBox == null || me.arrItemBox.Length == 0) return false;
        for (int i = 0; i < me.arrItemBox.Length; i++) if (me.arrItemBox[i] == null) return false;
        return true;
    }

    private void SnapshotExistingLoot(Char me)
    {
        knownLootKeys.Clear();
        if (me == null || me.arrItemBag == null) return;
        for (int i = 0; i < me.arrItemBag.Length; i++)
        {
            Item it = me.arrItemBag[i];
            if (it != null && AutoSkhLootFilter.IsValuableKeep(it, profile.KeepSkh, profile.MinStarKeep))
            {
                knownLootKeys.Add(AutoSkhLootFilter.BagKey(it, i));
            }
        }
    }

    private void ScanAndReportNewLoot(Char me)
    {
        if (me == null || me.arrItemBag == null) return;
        for (int i = 0; i < me.arrItemBag.Length; i++)
        {
            Item it = me.arrItemBag[i];
            if (it == null || !AutoSkhLootFilter.IsValuableKeep(it, profile.KeepSkh, profile.MinStarKeep)) continue;
            string key = AutoSkhLootFilter.BagKey(it, i);
            if (knownLootKeys.Add(key))
            {
                bool skh = AutoSkhLootFilter.IsSkh(it);
                string setName = skh ? AutoSkhLootFilter.ExtractSetName(it) : string.Empty;
                int stars = AutoSkhLootFilter.GetStars(it);
                string itemName = it.template != null ? (it.template.name ?? string.Empty) : string.Empty;
                string charName = me.GetIdText();
                SendSocketLine(string.Concat("SKH_LOOT|", CleanPipe(charName), "|", CleanPipe(setName), "|", stars.ToString(), "|", CleanPipe(itemName)));
            }
        }
    }

    private void PushSkhState(bool force)
    {
        long now = TimeUtils.GetCurrentTimeMillis();
        if (!force && now - lastStatePushMs < 1500L) return;
        lastStatePushMs = now;
        Char me = Char.GetChar();
        int skhCnt = 0, starCnt = 0, boxUsed = 0, boxMax = 0;
        if (me != null)
        {
            CountLootIn(me.arrItemBag, ref skhCnt, ref starCnt);
            CountLootIn(me.arrItemBox, ref skhCnt, ref starCnt);
            if (me.arrItemBox != null)
            {
                boxMax = me.arrItemBox.Length;
                for (int i = 0; i < me.arrItemBox.Length; i++) if (me.arrItemBox[i] != null) boxUsed++;
            }
        }
        int luck = AutoSkhLootFilter.ComputeLuckPercent(me);
        string line = string.Concat(new string[] {
            "SKH_STATE|", CleanPipe(fsmState), "|", CleanPipe(statusText), "|",
            skhCnt.ToString(), "|", starCnt.ToString(), "|", boxUsed.ToString(), "/", boxMax.ToString(), "|", luck.ToString()
        });
        SendSocketLine(line);
    }

    private static void CountLootIn(Item[] arr, ref int skhCnt, ref int starCnt)
    {
        if (arr == null) return;
        for (int i = 0; i < arr.Length; i++)
        {
            Item it = arr[i];
            if (it == null || it.template == null || it.template.type < 0 || it.template.type > 4) continue;
            if (AutoSkhLootFilter.IsSkh(it)) skhCnt++;
            else if (AutoSkhLootFilter.GetStars(it) >= 2) starCnt++;
        }
    }

    private static void SendSocketLine(string line)
    {
        if (GameSocketClient.instance != null && GameSocketClient.instance.isSocketConnected)
            GameSocketClient.instance.SendText(line);
        if (GameSocketClient.instanceAlt != null && GameSocketClient.instanceAlt.isSocketConnected)
            GameSocketClient.instanceAlt.SendText(line);
    }

    private static string CleanPipe(string s)
    {
        return string.IsNullOrEmpty(s) ? string.Empty : s.Replace("|", "/").Replace("\r", "").Replace("\n", " ");
    }
}
