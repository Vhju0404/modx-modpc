//  — MOD X - H TEAM (Assembly-CSharp).
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;


public class AutoDailyTaskModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoDailyTaskModule instance = new AutoDailyTaskModule(); // 0x0
public static string moduleName = "auto-daily-task"; // 0x4
public BoolHolder flagEnabled; // 0x8
public int currentMapId; // 0xC
public DailyQuestInfo currentQuest; // 0x10
public BoolHolder[] optionFlags; // 0x14
public int step; // 0x18
public int retryCount; // 0x1C
public long startTime; // 0x20
public long tickCounter; // 0x28
public TField goldMapInput; // 0x30
public TField killMapInput; // 0x34
private long lastFlagRequestTime;
private long lastZoneRequestTime;
private long menuOpenSince;
private long flagWaitSince;
private int zoneRetryCount;

// Methods

// RVA: 0x3E91E0 Offset: 0x3E7DE0 VA: 0x103E91E0
public void GoToMap(int a, int b) {
    Char me = Char.GetChar();
    Service service = Service.GetInstance();
    if (me == null || service == null) {
        return;
    }
  if (GameScr.autoCombatOn == false) {
    me.cx = a;
    me.cy = b;
    service.petInfo();
    me.cx = a;
    me.cy = b + 1;
    service.petInfo();
    me.cx = a;
    me.cy = b;
  }
  else {
    me.cx = a;
    me.cy = b;
  }
  service.petInfo();
}

// RVA: 0x3E8300 Offset: 0x3E6F00 VA: 0x103E8300
public void StartAuto() {
    AutoMapEngine engine = AutoMapEngine.instance;
    
    if (engine == null || engine.IsMapLoadingSafe())
    {
        return;
    }
    Char me = Char.GetChar();
    Service svc = Service.GetInstance();
    if (me == null || svc == null)
    {
        return;
    }
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.DailyTask)) return;
    if (!GameScr.autoCombatOn)
    {
        tickCounter = tickCounter + 1;
        if (tickCounter % 20 == 0 && AutoController.instance != null)
        {
            AutoController.instance.ActOnTarget(0x209);
        }
    }
    
    if (me.meDead)
    {
        svc.getQuayso();
        return;
    }
    long nowTick = TimeUtils.GetCurrentTimeMillis();
    if (currentQuest == null || currentQuest.isDone || currentQuest.questType == -1)
    {
        flagWaitSince = 0;
        zoneRetryCount = 0;
        if (TileMap.mapID == 0x2f)
        {
            Npc npc = GameScr.GetFont(0x11);
            if (npc == null)
            {
                return;
            }
            me.npcFocus = npc;
            if (Math.Abs(me.cx - npc.cx) > 0x32 || Math.Abs(me.cy - npc.cy) > 0x32)
            {
                GoToMap(npc.cx, npc.cy - 3);
                return;
            }
            if (GameCanvas.menu != null && GameCanvas.menu.showMenu)
            {
                if (menuOpenSince == 0)
                {
                    menuOpenSince = nowTick;
                }
                else if (nowTick - menuOpenSince > 5000 && nowTick - Menu.lastAutoPressTime > 5000)
                {
                    GameCanvas.menu.ForceCloseMenu();
                    menuOpenSince = 0;
                }
                return;
            }
            menuOpenSince = 0;
            if (nowTick - Menu.lastAutoPressTime <= 0x7d0)
            {
                return;
            }
            Menu.lastAutoPressTime = nowTick;
            svc.requestMapSelect(0x11);
            return;
        }
        menuOpenSince = 0;
        engine.goToMap(0x2f);
        return;
    }
    menuOpenSince = 0;
    if (currentQuest.questType == 1)
    {
        flagWaitSince = 0;
        zoneRetryCount = 0;
        if (currentQuest.mapId < 0)
        {
            currentQuest.questType = -1;
            return;
        }
        if (me.cFlag != 0 && nowTick - lastFlagRequestTime > 1500)
        {
            lastFlagRequestTime = nowTick;
            svc.sendFlag(1, 0);
        }
        if (TileMap.mapID != currentQuest.mapId)
        {
            engine.goToMap(currentQuest.mapId);
            return;
        }
        if (me.meDead || me.cHP <= 0)
        {
            return;
        }
        if (nowTick - engine.lastMapLoadTime <= 0x7d0)
        {
            return;
        }
        bool scanMobs = me.mobFocus == null;
        if (!scanMobs && me.mobFocus.isMobMe)
        {
            scanMobs = true;
        }
        if (!scanMobs)
        {
            bool keepTarget = false;
            if (me.mobFocus.mp > 0 && me.mobFocus.status != 1 && me.mobFocus.status != 0)
            {
                MobTemplate skill = me.mobFocus.GetSkill();
                if (skill != null && skill.mobTemplateId == currentQuest.mobTemplateId)
                {
                    keepTarget = true;
                }
            }
            if (!keepTarget)
            {
                me.mobFocus = null;
                scanMobs = true;
            }
        }
        if (scanMobs && GameScr.ll_hqd != null)
        {
            for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
            {
                Mob mob = (Mob)GameScr.ll_hqd.Get(i);
                if (mob != null && mob.status != 0 && mob.status != 1 && mob.mp > 0 && !mob.isMobMe)
                {
                    MobTemplate skill = mob.GetSkill();
                    if (skill != null && skill.mobTemplateId == currentQuest.mobTemplateId)
                    {
                        me.mobFocus = mob;
                        break;
                    }
                }
            }
        }
        if (me.mobFocus == null)
        {
            if (nowTick - lastZoneRequestTime > 2000)
            {
                lastZoneRequestTime = nowTick;
                svc.requestItemInfo(-1, -1);
            }
            return;
        }
        AutoCombatModule combat = AutoCombatModule.instance;
        if (combat != null)
        {
            combat.SendSkillPacket(me.mobFocus);
        }
        return;
    }
    if (currentQuest.questType == 2)
    {
        flagWaitSince = 0;
        int goldMap = retryCount >= 0 ? retryCount : 1;
        if (TileMap.mapID != goldMap)
        {
            engine.goToMap(goldMap);
            return;
        }
        if (nowTick - engine.lastMapLoadTime <= 0x7d0)
        {
            return;
        }
        if (currentQuest.zoneId == -1)
        {
            currentQuest.zoneId = TileMap.zoneID;
            zoneRetryCount = 0;
        }
        if (TileMap.zoneID != currentQuest.zoneId)
        {
            startTime = startTime + 1;
            if (startTime % 20 != 0)
            {
                return;
            }
            zoneRetryCount = zoneRetryCount + 1;
            if (zoneRetryCount > 10)
            {
                currentQuest.zoneId = TileMap.zoneID;
                zoneRetryCount = 0;
                return;
            }
            svc.requestItemInfo(currentQuest.zoneId, -1);
            return;
        }
        zoneRetryCount = 0;
        if (me.itemFocus != null)
        {
            bool validGold = false;
            bool blockOthers = ServerScr.instance != null && ServerScr.instance.IsBlockOtherPlayers();
            if (GameScr.ll_hqa != null && me.itemFocus.template != null && me.itemFocus.template.type == 9 &&
                AutoPickupHelper.IsOwnerAllowed(me, me.itemFocus, blockOthers) &&
                (ServerScr.instance == null || !ServerScr.instance.IsItemSkipped(me.itemFocus.itemMapID)))
            {
                for (int i = 0; i < GameScr.ll_hqa.Size(); i++)
                {
                    if (GameScr.ll_hqa.Get(i) == me.itemFocus)
                    {
                        validGold = true;
                        break;
                    }
                }
            }
            if (!validGold)
            {
                me.itemFocus = null;
            }
        }
        if (me.itemFocus == null && GameScr.ll_hqa != null)
        {
            bool blockOthers = ServerScr.instance != null && ServerScr.instance.IsBlockOtherPlayers();
            for (int i = 0; i < GameScr.ll_hqa.Size(); i++)
            {
                ItemMap item = (ItemMap)GameScr.ll_hqa.Get(i);
                if (item != null && item.template != null &&
                    AutoPickupHelper.IsOwnerAllowed(me, item, blockOthers) &&
                    item.template.type == 9 &&
                    (ServerScr.instance == null || !ServerScr.instance.IsItemSkipped(item.itemMapID)))
                {
                    me.itemFocus = item;
                    break;
                }
            }
        }
        if (me.itemFocus != null)
        {
            if (ServerScr.instance != null)
            {
                ServerScr.instance.UpdTouch_NewUI_Popup();
            }
            return;
        }
        if (me.cFlag == 8)
        {
            AutoCombatModule combat2 = AutoCombatModule.instance;
            if (combat2 != null)
            {
                combat2.SendSkillPacket(me);
            }
            return;
        }
        if (nowTick - lastFlagRequestTime > 1500)
        {
            lastFlagRequestTime = nowTick;
            svc.sendFlag(1, 8);
        }
        return;
    }
    if (currentQuest.questType != 3)
    {
        return;
    }
    zoneRetryCount = 0;
    int targetMap3 = step >= 0 ? step : 7;
    if (me.cFlag == 8)
    {
        flagWaitSince = 0;
        if (nowTick - engine.lastMapLoadTime <= 0x3e8)
        {
            return;
        }
        if (TileMap.mapID == targetMap3)
        {
            if (AutoAttackCharModule.instance != null)
            {
                AutoAttackCharModule.instance.Stop();
            }
            return;
        }
        else
        {
            engine.goToMap(targetMap3);
            return;
        }
    }
    if (flagWaitSince == 0)
    {
        flagWaitSince = nowTick;
    }
    else if (TileMap.mapID != targetMap3 && nowTick - flagWaitSince > 3000)
    {
        flagWaitSince = nowTick;
        engine.goToMap(targetMap3);
        return;
    }
    if (nowTick - lastFlagRequestTime > 1500)
    {
        lastFlagRequestTime = nowTick;
        svc.sendFlag(1, 8);
    }
    return;
}

// RVA: 0x3E82B0 Offset: 0x3E6EB0 VA: 0x103E82B0
public void SetStatusText(string a) {
    DailyQuestInfo var1;

  var1 = new DailyQuestInfo(a);
  currentQuest = var1;
  return;
}

[CompilerGenerated]
// RVA: 0x3E9380 Offset: 0x3E7F80 VA: 0x103E9380
private void onAutoTimerTick() {
    StartAuto();
}

// RVA: 0x3E7960 Offset: 0x3E6560 VA: 0x103E7960
static AutoDailyTaskModule() { }

// RVA: 0x3E78D0 Offset: 0x3E64D0 VA: 0x103E78D0
public void Done() {
    flagEnabled.value = false;
    menuOpenSince = 0;
    flagWaitSince = 0;
    zoneRetryCount = 0;
    if (DelayTimerManager.instance != null)
    {
        ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoDailyTaskModule.moduleName);
    }
}

// RVA: 0x3E7CA0 Offset: 0x3E68A0 VA: 0x103E7CA0 Slot: 5
public void perform(int a, object b) {
    if (a == 1)
    {
        menuOpenSince = 0;
        flagWaitSince = 0;
        zoneRetryCount = 0;
        lastFlagRequestTime = 0;
        lastZoneRequestTime = 0;
        if (!flagEnabled.value)
        {
            if (DelayTimerManager.instance != null)
            {
                ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoDailyTaskModule.moduleName);
            }
            return;
        }
        AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.DailyTask);
        DialogWindow.instance.Close();
        if (DelayTimerManager.instance != null)
        {
            ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoDailyTaskModule.moduleName, 100f, new Action(onAutoTimerTick));
        }
        GameCanvas.ShowInfo("Cảnh Báo:\nLoad Map Nhanh Quá Có Thể Gây Kẹt Map.\nVào Cài Đặt Trong Auto Map Để Thay Đổi Delay Chậm Xuống '2000'");
        return;
    }
try {
        if (a == 2)
        {
            SubmitIconButton input = (SubmitIconButton)b;
            if (input != null)
            {
                input.setFocused(false);
                int parsed = int.Parse(input.text);
                if (parsed < 0 || (TileMap.stringArray_nqx != null && parsed >= TileMap.stringArray_nqx.Length))
                {
                    throw new ArgumentOutOfRangeException();
                }
                retryCount = parsed;
            }
            return;
        }
    } catch { if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("MapID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
try {
        if (a == 3)
        {
            SubmitIconButton input = (SubmitIconButton)b;
            if (input != null)
            {
                input.setFocused(false);
                int parsed = int.Parse(input.text);
                if (parsed < 0 || (TileMap.stringArray_nqx != null && parsed >= TileMap.stringArray_nqx.Length))
                {
                    throw new ArgumentOutOfRangeException();
                }
                step = parsed;
            }
            return;
        }
    } catch { if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("MapID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
    return;
}

// RVA: 0x3E80A0 Offset: 0x3E6CA0 VA: 0x103E80A0 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> items = new List<UIWidget>();
    items.Add(new ToggleOptionItem("Tự Động Làm Nhiệm Vụ Hàng Ngày", flagEnabled, 1, this, null));
    items.Add(new QuestDifficultyPickerItem());
    items.Add(new QuestTypePickerItem(optionFlags));
    items.Add(new EditableValueItem("Map Làm Nhiệm Vụ Nhặt Vàng:", goldMapInput));
    items.Add(new EditableValueItem("Map Làm Nhiệm Vụ Giết Người:", killMapInput));
    DialogWindow.instance.Show("Auto Daily Task", -200, 170, items);
}

// RVA: 0x3E7A00 Offset: 0x3E6600 VA: 0x103E7A00
public AutoDailyTaskModule() {
    flagEnabled = new BoolHolder();
    optionFlags = new BoolHolder[3];
    step = 7;
    retryCount = 1;
    for (int i = 0; i < optionFlags.Length; i++)
    {
        optionFlags[i] = new BoolHolder(true);
    }
    SubmitIconButton btn1 = new SubmitIconButton(this, 2);
    btn1.hintText = "mapID";
    btn1.width = 0x32;
    btn1.height = mScreen.ITEM_HEIGHT + 2;
    btn1.inputType = TField.TYPE_NUMERIC;
    btn1.maxLength = 500;
    goldMapInput = btn1.SetText(retryCount.ToString());
    SubmitIconButton btn2 = new SubmitIconButton(this, 3);
    btn2.hintText = "mapID";
    btn2.width = 0x32;
    btn2.height = mScreen.ITEM_HEIGHT + 2;
    btn2.inputType = TField.TYPE_NUMERIC;
    btn2.maxLength = 500;
    killMapInput = btn2.SetText(step.ToString());
}
}


