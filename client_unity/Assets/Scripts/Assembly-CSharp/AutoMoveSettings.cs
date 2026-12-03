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


public class AutoMoveSettings : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoMoveSettings instance = new AutoMoveSettings(); // 0x0
public static string storageKey = "auto-move-to-nrd"; // 0x4
public static string antiDisconnectTimerKey = "anti-disconnect"; // 0x8
public static string runBackAndForthTimerKey = "auto-move"; // 0xC
public static string jumpBackAndForthTimerKey = "auto-jump"; // 0x10
public BoolHolder[] toggles = new BoolHolder[4]; // 0x8
public int moveDirection; // 0xC
public int anchorX; // 0x10
public int anchorY; // 0x14
public long lastNudgeTime; // 0x18
public BoolHolder kb_jgy = new BoolHolder(); // 0x20

// Methods

// RVA: 0x3FF5B0 Offset: 0x3FE1B0 VA: 0x103FF5B0 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new ToggleOptionItem("Tối Ưu Tọa Độ Người Và Boss", kb_jgy));
    list.Add(new ToggleOptionItem("Dịch Đến Mục Tiêu Khi Bom", AutoRecallSettings.instance.kb_jhm));
    list.Add(new ToggleOptionItem("Dịch Theo Người Ôm NRD", toggles[0], 1, this, null));
    list.Add(new ToggleOptionItem("Chạy Qua Lại", toggles[1], 2, this, null));
    list.Add(new ToggleOptionItem("Nhảy Qua Lại", toggles[2], 3, this, null));
    list.Add(new ToggleOptionItem("Chống Mất Kết Nối", toggles[3], 4, this, null));
    DialogWindow.instance.Show("Auto Di Chuyển", -200, 190, list);
}

// RVA: 0x3FF900 Offset: 0x3FE500 VA: 0x103FF900
public void teleportTo(int a, int b) {
    Char me = Char.GetChar();
    Service svc = Service.GetInstance();
    if (me == null || svc == null) {
        return;
    }
  if (GameScr.autoCombatOn == false) {
    me.cx = a;
    me.cy = b;
    svc.petInfo();
    me.cx = a;
    me.cy = b + 1;
    svc.petInfo();
    me.cx = a;
    me.cy = b;
  }
  else {
    me.cx = a;
    me.cy = b;
  }
  svc.petInfo();
}

// RVA: 0x3FC7C0 Offset: 0x3FB3C0 VA: 0x103FC7C0
private bool isCapsuleItem(ItemMap a) {
    return a != null && a.template != null && a.template.id >= 372 && a.template.id < 379;
}

// RVA: 0x3FF0D0 Offset: 0x3FDCD0 VA: 0x103FF0D0 Slot: 5
public void perform(int a, object b) {
    DelayTimerManager timer = (DelayTimerManager)(object)DelayTimerManager.instance;
    if (timer == null)
    {
        return;
    }
    if (a == 1)
    {
        if (!toggles[0].value)
        {
            timer.RemoveTimer(AutoMoveSettings.storageKey);
            return;
        }
        timer.ScheduleTimer(AutoMoveSettings.storageKey, 100f, new System.Action(followCapsuleHolderTick));
        return;
    }
    if (a == 2)
    {
        if (!toggles[1].value)
        {
            timer.RemoveTimer(AutoMoveSettings.runBackAndForthTimerKey);
            return;
        }
        Char me = Char.GetChar();
        if (me != null)
        {
            anchorX = me.cx;
            anchorY = me.cy;
        }
        timer.ScheduleTimer(AutoMoveSettings.runBackAndForthTimerKey, 500f, new System.Action(runBackAndForthTick));
        return;
    }
    if (a == 3)
    {
        if (!toggles[2].value)
        {
            timer.RemoveTimer(AutoMoveSettings.jumpBackAndForthTimerKey);
            return;
        }
        Char me = Char.GetChar();
        if (me != null)
        {
            anchorY = me.cy;
        }
        timer.ScheduleTimer(AutoMoveSettings.jumpBackAndForthTimerKey, 500f, new System.Action(jumpBackAndForthTick));
        return;
    }
    if (a == 4)
    {
        if (!toggles[3].value)
        {
            timer.RemoveTimer(AutoMoveSettings.antiDisconnectTimerKey);
            return;
        }
        timer.ScheduleTimer(AutoMoveSettings.antiDisconnectTimerKey, 1000f, new System.Action(antiDisconnectTick));
        return;
    }
}

// RVA: 0x3FEDA0 Offset: 0x3FD9A0 VA: 0x103FEDA0
static AutoMoveSettings() { }

// RVA: 0x3FF890 Offset: 0x3FE490 VA: 0x103FF890
public bool isFutureMap() {
    if (TileMap.mapID < 85)
    {
        return false;
    }
    return TileMap.mapID < 92;
}

[CompilerGenerated]
// RVA: 0x400220 Offset: 0x3FEE20 VA: 0x10400220
private void jumpBackAndForthTick() {
    Char me = Char.GetChar();
    Service svc = (Service)(object)Service.GetInstance();
    if (me == null || svc == null)
    {
        return;
    }
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.IdleMove)) return;
    if (Char.isLockKey || me.isActionLocked || Char.ischangingMap || me.meDead)
    {
        return;
    }
    if (AutoMapEngine.instance != null && ((AutoMapEngine)(object)AutoMapEngine.instance).targetMapId != -1)
    {
        return;
    }
    if (me.currentMovePoint != null)
    {
        me.currentMovePoint.removeAllElements();
    }
    me.eProtect = null;
    if (me.cy == anchorY)
    {
        me.cy = anchorY - 50;
    }
    else
    {
        me.cy = anchorY;
    }
    svc.petInfo();
}

// RVA: 0x3FFAA0 Offset: 0x3FE6A0 VA: 0x103FFAA0
public int findGroundY(int a) {
    bool ch1;
    int num2;
    int num3;
  num2 = 0x32;
  num3 = 0;
  do {
    if (0x1d < num3) {
      return num2;
    }
    num3 = num3 + 1;
    num2 = num2 + 0x18;
    ch1 = TileMap.hasTileFlag(a, num2, 2);
  } while (ch1 == false);
  if (num2 == (num2 / 0x18) * 0x18) {
    return num2;
  }
  return (num2 / 0x18) * 0x18;
}

[CompilerGenerated]
// RVA: 0x3FFB40 Offset: 0x3FE740 VA: 0x103FFB40
private void followCapsuleHolderTick() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.IdleMove)) return;
    if (TileMap.mapID > 84 && TileMap.mapID < 92)
    {
        MyVector vec = GameScr.ll_hqa;
        ItemMap found = null;
        if (vec != null)
        {
            for (int i = 0; i < vec.Size(); i++)
            {
                ItemMap item = (ItemMap)vec.Get(i);
                if (item != null && item.template != null && item.template.id > 371 && item.template.id < 379)
                {
                    found = item;
                    break;
                }
            }
        }
        if (found != null)
        {
            if (Math.Abs(me.cx - found.xEnd) < 101 && Math.Abs(me.cy - found.yEnd) < 101)
            {
                return;
            }
            teleportTo(found.xEnd, findGroundY(found.xEnd));
            return;
        }
        AutoController controller = (AutoController)(object)AutoController.instance;
        if (controller == null || controller.charsById == null)
        {
            return;
        }
        foreach (KeyValuePair<int, Char> pair in controller.charsById)
        {
            Char other = pair.Value;
            if (other == null || !other.isUseSkillSpec())
            {
                continue;
            }
            if (Math.Abs(me.cx - other.cx) < 101 && Math.Abs(me.cy - other.cy) < 101)
            {
                return;
            }
            int speed = other.getClassColor();
            teleportTo(other.cx, speed);
            if (Math.Abs(speed - other.cy) < 101)
            {
                return;
            }
            me.cy = speed;
            Service svc = (Service)(object)Service.GetInstance();
            if (svc != null)
            {
                svc.petInfo();
            }
            return;
        }
    }
}

[CompilerGenerated]
// RVA: 0x400460 Offset: 0x3FF060 VA: 0x10400460
private void antiDisconnectTick() {
    Char me = Char.GetChar();
    Service svc = (Service)(object)Service.GetInstance();
    if (me == null || svc == null)
    {
        return;
    }
    if (me.isUseSkillSpec() || me.isActionLocked || me.meDead)
    {
        return;
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    if (now - lastNudgeTime > 10000)
    {
        lastNudgeTime = now;
        if (TileMap.hasTileFlag(me.cx + me.chw, me.cy - me.chh, 4))
        {
            me.cx = me.cx - 1;
        }
        else if (TileMap.hasTileFlag((me.cx - me.chw) - 1, me.cy - me.chh, 8))
        {
            me.cx = me.cx + 1;
        }
        else
        {
            if (moveDirection == 0)
            {
                moveDirection = 1;
            }
            me.cx = me.cx + moveDirection;
            moveDirection = moveDirection < 1 ? 1 : -1;
        }
        svc.petInfo();
    }
}

[CompilerGenerated]
// RVA: 0x3FFFE0 Offset: 0x3FEBE0 VA: 0x103FFFE0
private void runBackAndForthTick() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.IdleMove)) return;
    if (Char.isLockKey || me.isActionLocked || Char.ischangingMap || me.meDead)
    {
        return;
    }
    if (AutoMapEngine.instance != null && ((AutoMapEngine)(object)AutoMapEngine.instance).targetMapId != -1)
    {
        return;
    }
    if (me.currentMovePoint != null)
    {
        me.currentMovePoint.removeAllElements();
    }
    if (me.cx > anchorX)
    {
        me.eProtect = new MovePoint(anchorX - 50, anchorY);
    }
    else
    {
        me.eProtect = new MovePoint(anchorX + 50, anchorY);
    }
}

// RVA: 0x3FEFC0 Offset: 0x3FDBC0 VA: 0x103FEFC0
public AutoMoveSettings() {
    for (int i = 0; i < toggles.Length; i++)
    {
        toggles[i] = new BoolHolder(false);
    }
}
}


