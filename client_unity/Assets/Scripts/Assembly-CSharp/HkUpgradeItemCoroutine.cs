// HkUpgradeItemCoroutine — MOD X - H TEAM (ModX_Game).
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


[CompilerGenerated]
public sealed class HkUpgradeItemCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public int maxPowerRequire; // 0x10
public AutoController owner; // 0x14
public int menuIndex; // 0x18
private int attemptsLeft; // 0x1C
private Item item; // 0x20
private int menuWaitCount; // 0x24

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

// RVA: 0x1A3630 Offset: 0x1A2230 VA: 0x101A3630 Slot: 6
public bool MoveNext() {
    try {
    if (owner == null)
    {
        state = -1;
        return false;
    }
    Char me = Char.GetChar();
    if (me == null)
    {
        current = new WaitForSecondsRealtime(0.5f);
        state = 15;
        return true;
    }
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            if (AutoController.longArray_jqo.Length <= maxPowerRequire)
            {
                maxPowerRequire = AutoController.longArray_jqo.Length - 1;
            }
            if (maxPowerRequire < 0)
            {
                maxPowerRequire = 0;
            }
            break;
        case 1:
            state = -3;
            goto ScanStart;
        case 2:
            state = -3;
            goto ScanBody;
        case 3:
            state = -3;
            current = new WaitForSecondsRealtime(1f);
            state = 4;
            return true;
        case 4:
            state = -3;
            goto WaitLoopReset;
        case 5:
            state = -3;
            attemptsLeft = attemptsLeft + 1;
            goto WaitLoop;
        case 6:
            state = -3;
            goto BagCheck;
        case 7:
            state = -3;
            goto MoveStep;
        case 8:
            state = -3;
            goto LoopTail;
        case 9:
            state = -3;
            if (item == null || GameCanvas.panel == null || GameCanvas.panel.vItemCombine == null)
            {
                goto ItemGone;
            }
            GameCanvas.panel.vItemCombine.removeAllElements();
            item.isSelect = true;
            GameCanvas.panel.vItemCombine.Add(item);
            current = new WaitForSecondsRealtime(0.5f);
            state = 10;
            return true;
        case 10:
            state = -3;
            if (item == null || Service.GetInstance() == null)
            {
                goto ItemGone;
            }
            Service.GetInstance().combineItem(item);
            current = new WaitForSecondsRealtime(0.5f);
            state = 11;
            return true;
        case 11:
            state = -3;
            menuWaitCount = 0;
            goto MenuWait;
        case 12:
            state = -3;
            menuWaitCount = menuWaitCount + 1;
            goto MenuWait;
        case 13:
            state = -3;
            if (me.npcFocus != null && me.npcFocus.template != null)
            {
                owner.ClampStep(me.npcFocus.template.npcTemplateId, menuIndex);
                owner.lastUpgradeTime = TimeUtils.GetCurrentTimeMillis();
            }
            goto Yield1State14;
        case 14:
            state = -3;
            goto UpgradeLoop;
        case 15:
            state = -3;
            break;
        default:
            return false;
    }
    if (!owner.autoUpgradeRunning)
    {
        Dispose();
        return false;
    }
    if (TileMap.mapID != 5)
    {
        current = new WaitForSecondsRealtime(1f);
        state = 1;
        return true;
    }
    goto ScanStart;
    ScanStart:
    if (GameCanvas.panel != null && GameCanvas.panel.isPaintCombine)
    {
        current = new WaitForSecondsRealtime(0.5f);
        state = 2;
        return true;
    }
    ScanBody:
    if (me.arrItemBag == null)
    {
        goto WaitYield01;
    }
    List<Item> candidates = new List<Item>();
    for (int i = 0; i < me.arrItemBag.Length; i++)
    {
        Item e = me.arrItemBag[i];
        if (e != null)
        {
            if (owner.stringSet_jqq != null && owner.stringSet_jqq.Contains(e.GetFullName()) && e.GetPowerRequire() < maxPowerRequire)
            {
                e.isSelect = false;
                candidates.Add(e);
            }
        }
    }
    if (candidates.Count == 0)
    {
        owner.autoUpgradeRunning = false;
        GameScr.ds_hvx.HandleSystemMessage("Đã Auto Đập Đồ Xong!", 0);
        Dispose();
        return false;
    }
    if (HkActionCache.itemPredicate167_0 == null)
    {
        HkActionCache.itemPredicate167_0 = new Predicate<Item>(HkActionCache.instance.MatchItem);
    }
    candidates.RemoveAll(HkActionCache.itemPredicate167_0);
    if (candidates.Count == 0)
    {
        if (owner.coroutine_jpb != null)
        {
            goto WaitLoopReset;
        }
        if (GameCanvas.panel != null)
        {
            GameCanvas.panel.closePanel();
        }
        current = owner.RunMonitorLoop();
        state = 3;
        return true;
    }
    if (me.GetGold() < 50)
    {
        bool found = false;
        foreach (Item e in candidates)
        {
            int pReq = e.GetPowerRequire();
            if (pReq >= 0 && pReq < AutoController.longArray_jqp.Length && me.GetGold() >= AutoController.longArray_jqp[pReq])
            {
                found = true;
                break;
            }
        }
        if (!found)
        {
            owner.autoUpgradeRunning = false;
            GameScr.ds_hvx.HandleSystemMessage("Auto Đã Dừng Vì Hết Ngọc!", 0);
            Dispose();
            return false;
        }
    }
    item = candidates[Res.r.nextInt(candidates.Count)];
    attemptsLeft = Res.r.NextRange(3, 7);
    goto UpgradeLoop;
    WaitLoopReset:
    attemptsLeft = 0;
    WaitLoop:
    if (attemptsLeft < 10)
    {
        if (owner.coroutine_jpb != null)
        {
            current = new WaitForSecondsRealtime(0.5f);
            state = 5;
            return true;
        }
    }
    WaitYield01:
    current = new WaitForSecondsRealtime(0.1f);
    state = 15;
    return true;
    MenuWait:
    if (menuWaitCount < 30)
    {
        if (GameCanvas.menu == null || (!GameCanvas.menu.showMenu && GameCanvas.menu.menuItems == null))
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 12;
            return true;
        }
    }
    if (GameCanvas.menu == null || !GameCanvas.menu.showMenu || GameCanvas.menu.menuItems == null)
    {
        goto Yield1State14;
    }
    if (GameCanvas.menu.menuItems.Size() == 1)
    {
        if (me.npcFocus != null && me.npcFocus.template != null)
        {
            owner.ClampStep(me.npcFocus.template.npcTemplateId, 0);
            owner.lastUpgradeTime = TimeUtils.GetCurrentTimeMillis();
        }
        goto Yield1State14;
    }
    GameCanvas.menu.menuSelectedItem = menuIndex;
    current = new WaitForSecondsRealtime(0.1f);
    state = 13;
    return true;
    Yield1State14:
    current = new WaitForSecondsRealtime(1f);
    state = 14;
    return true;
    UpgradeLoop:
    if (!owner.autoUpgradeRunning)
    {
        goto ItemGone;
    }
    int prevJlo = attemptsLeft;
    attemptsLeft = prevJlo - 1;
    if (prevJlo < 1)
    {
        goto ItemGone;
    }
    if (GameCanvas.panel != null && GameCanvas.panel.isPaintCombine)
    {
        current = new WaitForSecondsRealtime(0.5f);
        state = 6;
        return true;
    }
    BagCheck:
    if (item == null || me.arrItemBag == null)
    {
        goto ItemGone;
    }
    bool foundInBag = false;
    for (int i = 0; i < me.arrItemBag.Length; i++)
    {
        if (me.arrItemBag[i] == item)
        {
            foundInBag = true;
            break;
        }
    }
    if (!foundInBag)
    {
        goto ItemGone;
    }
    int req = item.GetPowerRequire();
    if (maxPowerRequire <= req || req < 0 || req >= AutoController.longArray_jqo.Length || req >= AutoController.longArray_jqp.Length)
    {
        goto ItemGone;
    }
    if (me.xu < AutoController.longArray_jqo[req])
    {
        goto ItemGone;
    }
    if (me.GetGold() < AutoController.longArray_jqp[req])
    {
        goto ItemGone;
    }
    me.npcFocus = GameScr.GetFont((short)0x15);
    MoveStep:
    if (me.npcFocus == null)
    {
        goto ItemGone;
    }
    int dist = Res.tan(me.cx - me.npcFocus.cx);
    if (dist > 0x32)
    {
        int targetX = me.npcFocus.cx;
        int dx = Res.r.NextRange(-20, 20);
        owner.ResetMovement(targetX + dx, me.npcFocus.cy - 3);
        current = new WaitForSecondsRealtime(0.5f);
        state = 7;
        return true;
    }
    LoopTail:
    if (!owner.autoUpgradeRunning)
    {
        goto UpgradeLoop;
    }
    if (GameCanvas.panel == null || !GameCanvas.panel.isShow)
    {
        goto CrystalMenu;
    }
    if (GameCanvas.panel.type != 0xc)
    {
        goto CrystalMenu;
    }
    if (GameCanvas.panel.serverMessage == null || !GameCanvas.panel.serverMessage.Contains("trở thành trang bị pha lê"))
    {
        goto CrystalMenu;
    }
    if (GameCanvas.panel.currentTabIndex == 0)
    {
        GameCanvas.panel.updateKeyCombine();
    }
    GameCanvas.panel.currItem = item;
    if (GameCanvas.panel2 != null && me.arrItemBody != null)
    {
        GameCanvas.panel2.currItem = item;
        GameCanvas.panel2.selected = me.arrItemBody.Length + item.indexUI;
        GameCanvas.panel2.updateKeyGiaoDich();
    }
    current = new WaitForSecondsRealtime(0.5f);
    state = 9;
    return true;
    CrystalMenu:
    if (GameCanvas.menu == null || !GameCanvas.menu.showMenu || GameCanvas.menu.menuItems == null)
    {
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - owner.lastUpgradeTime >= 1500)
        {
            owner.lastUpgradeTime = now;
            if (me.npcFocus != null && me.npcFocus.template != null && Service.GetInstance() != null)
            {
                Service.GetInstance().requestMapSelect(me.npcFocus.template.npcTemplateId);
            }
        }
    }
    else
    {
        for (int i = 0; i < GameCanvas.menu.menuItems.Size(); i++)
        {
            Command cmd = (Command)GameCanvas.menu.menuItems.Get(i);
            if (cmd == null || cmd.caption == null)
            {
                continue;
            }
            string text = cmd.caption.ToLower();
            if ((text.Contains("pha lê") && text.Contains("chức năng")) || (text.Contains("pha lê") && text.Contains("hóa") && text.Contains("trang bị")) || text.Contains("bằng ngọc"))
            {
                if (me.npcFocus != null && me.npcFocus.template != null)
                {
                    owner.ClampStep(me.npcFocus.template.npcTemplateId, i);
                    owner.lastUpgradeTime = TimeUtils.GetCurrentTimeMillis();
                }
                break;
            }
        }
    }
    current = new WaitForSecondsRealtime(0.5f);
    state = 8;
    return true;
    ItemGone:
    item = null;
    goto WaitYield01;
    } catch { Reset(); throw; }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentGeneric() {
  return current;
}

// RVA: 0x1A5120 Offset: 0x1A3D20 VA: 0x101A5120
public void Dispose() {
    state = -1;
    if (owner != null) ((AutoController)(object)owner).coroutine_jpe = null;
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkUpgradeItemCoroutine(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x1A5060 Offset: 0x1A3C60 VA: 0x101A5060 Slot: 5
public void Reset() {
    try {
    if (state == -3 || (uint)(state - 1) < 15)
    {
        state = -1;
        if (owner != null) ((AutoController)(object)owner).coroutine_jpe = null;
    }
    } catch { state = -1; if (owner != null) ((AutoController)(object)owner).coroutine_jpe = null; throw; }
}
}


