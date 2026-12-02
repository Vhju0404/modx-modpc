// HkBlackDragonBallCoroutine — MOD X - H TEAM (ModX_Game).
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
public sealed class HkBlackDragonBallCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
private long hpBefore; // 0x18
private int waitTicks; // 0x20

// Properties
// IL2CPP (VA 0x10187BD0): the original has ONE current slot at +0xC — the native
// getter (shared by IEnumerator.Current slot 4 and IEnumerator<object>.Current slot 7)
// returns [this+0xC], the same field MoveNext writes. Auto-property backing fields are
// separate storage that MoveNext never writes, so get_Current()/get_CurrentAlt() would
// always return null (same bug pattern as AutoItemUseIterator, fixed in round-40 s10).
// Explicit getters returning current compile to the same body as GetCurrent().
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x1A9210 Offset: 0x1A7E10 VA: 0x101A9210 Slot: 5
public void Dispose() {
    try {
    if (state == -3 || (uint)(state - 1) < 3)
    {
        state = -1;
        if (owner != null) ((AutoController)(object)owner).coroutine_joy = null;
    }
    } catch { state = -1; if (owner != null) ((AutoController)(object)owner).coroutine_joy = null; throw; }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentGeneric() {
  return current;
}

// RVA: 0x1A92C0 Offset: 0x1A7EC0 VA: 0x101A92C0
public void Reset() {
    state = -1;
    if (owner != null) ((AutoController)(object)owner).coroutine_joy = null;
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkBlackDragonBallCoroutine(int a) {
  state = a;
  return;
}

// RVA: 0x1A87E0 Offset: 0x1A73E0 VA: 0x101A87E0 Slot: 6
public bool MoveNext() {
    try {
    AutoController ac = (AutoController)(object)owner;
    Char me = Char.GetChar();
    if (ac == null || me == null)
    {
        Reset();
        return false;
    }
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            if (!ac.IsAutoActive())
            {
                GameScr.ds_hvx.HandleSystemMessage("Cần Phải Vào Trong Map Ngọc Rồng Đen!", 0);
                Reset();
                return false;
            }
            if (!me.isUseSkillSpec())
            {
                GameScr.ds_hvx.HandleSystemMessage("Cần Phải Ôm Ngọc Rồng Đen!", 0);
                Reset();
                return false;
            }
            if (GameScr.ll_hqe == null || GameScr.ll_hqe.Size() == 0)
            {
                GameScr.ds_hvx.HandleSystemMessage("Không Tìm Thấy NPC XHP", 0);
                Reset();
                return false;
            }
            int mapId = ac.getMapSymbol();
            Npc npc = GameScr.GetFont((short)mapId);
            if (npc == null)
            {
                Reset();
                return false;
            }
            if (Math.Abs(npc.cx - me.cx) < 61 && Math.Abs(npc.cy - me.cy) <= 60)
            {
                goto Arrived;
            }
            if (me.holdEffID == 0 && !me.hasStatusEff2 && !me.hasStatusEff1 && !me.isVisible)
            {
                ac.ResetMovement(npc.cx, npc.cy - 3);
                goto Arrived;
            }
            GameScr.ds_hvx.HandleSystemMessage("Không Thể Di Chuyển Khi Đang Bị Khống Chế", 0);
            Reset();
            return false;
        Arrived:
            hpBefore = me.cMaxHP;
            if (GameCanvas.menu != null && GameCanvas.menu.menuItems != null)
            {
                GameCanvas.menu.menuItems.removeAllElements();
            }
            Service svc = Service.GetInstance();
            if (svc == null)
            {
                Reset();
                return false;
            }
            svc.requestMapSelect(mapId);
            waitTicks = 200;
            goto Phase1;
        case 1:
            state = -3;
            goto Phase1;
        case 2:
            state = -3;
            goto Phase2;
        case 3:
            state = -3;
            if (hpBefore == me.cMaxHP)
            {
                GameScr.ds_hvx.HandleSystemMessage("Lỗi!", 0);
            }
            else
            {
                GameScr.ds_hvx.HandleSystemMessage("Xhp xong!", 0);
            }
            Reset();
            return false;
        default:
            return false;
    }
    Phase1:
    if (GameCanvas.menu == null || GameCanvas.menu.menuItems == null || GameCanvas.menu.menuItems.Size() == 0)
    {
        waitTicks = waitTicks - 1;
        if (waitTicks > 0)
        {
            current = new WaitForSecondsRealtime(0.05f);
            state = 1;
            return true;
        }
        Reset();
        return false;
    }
    Command cmd1 = (Command)GameCanvas.menu.menuItems.Get(0);
    ac.RunCommandWithArg(cmd1, 0);
    if (GameCanvas.menu.menuItems != null)
    {
        GameCanvas.menu.menuItems.removeAllElements();
    }
    waitTicks = 200;
    Phase2:
    if (GameCanvas.menu == null || GameCanvas.menu.menuItems == null || GameCanvas.menu.menuItems.Size() == 0)
    {
        waitTicks = waitTicks - 1;
        if (waitTicks > 0)
        {
            current = new WaitForSecondsRealtime(0.05f);
            state = 2;
            return true;
        }
        Reset();
        return false;
    }
    if (GameCanvas.menu.menuItems.Size() > 2)
    {
        Command cmd2 = (Command)GameCanvas.menu.menuItems.Get(2);
        ac.RunCommandWithArg(cmd2, 2);
        current = new WaitForSecondsRealtime(0.1f);
        state = 3;
        return true;
    }
    Reset();
    return false;
    } catch { Dispose(); throw; }
}
}


