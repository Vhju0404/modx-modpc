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


[CompilerGenerated]
public sealed class AutoControllerTimedWaitIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
private long longLocal; // 0x18
private int intLocal; // 0x20

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public AutoControllerTimedWaitIterator(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentGeneric() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

// RVA: 0x1A92C0 Offset: 0x1A7EC0 VA: 0x101A92C0
// Native crw: private non-virtual (flags 0x81), slot -1 — reached ONLY by
// direct calls from MoveNext. Demoted from public virtual so the runtime
// does NOT bind IDisposable.Dispose to this unconditional body.
private void Dispose() {
    state = -1;
    if (owner != null)
    {
        ((AutoController)(object)owner).coroutine_joy = null;
    }
}

// Explicit IDisposable.Dispose — native crv (slot 5, VA 0x101A9210):
// the CONDITIONAL body. This is what ((IDisposable)it).Dispose() resolves
// to in the original (vtable slot 5). Body identical to Reset() below,
// which mirrors native where one function serves both roles.
void IDisposable.Dispose() {
    try {
    if (state == -3 || (uint)(state - 1) < 3)
    {
        state = -1;
        if (owner != null)
        {
            ((AutoController)(object)owner).coroutine_joy = null;
        }
    }
    } catch { state = -1; if (owner != null) { ((AutoController)(object)owner).coroutine_joy = null; } throw; }
}

// RVA: 0x1AA0C0 Offset: 0x1A8CC0 VA: 0x101AA0C0 Slot: 6
public bool MoveNext() {
    try {
    AutoController ac = (AutoController)(object)owner;
    if (ac == null)
    {
        state = -1;
        return false;
    }
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            if (!ac.IsAutoActive())
            {
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Cần Phải Vào Trong Map Ngọc Rồng Đen!", 0);
                }
                Dispose();
                return false;
            }
            Char me0 = Char.GetChar();
            if (me0 == null)
            {
                Dispose();
                return false;
            }
            if (!me0.isUseSkillSpec())
            {
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Cần Phải Ôm Ngọc Rồng Đen!", 0);
                }
                Dispose();
                return false;
            }
            if (GameScr.ll_hqe == null || GameScr.ll_hqe.Size() == 0)
            {
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Không Tìm Thấy NPC xSD", 0);
                }
                Dispose();
                return false;
            }
            int mapId = ac.getMapSymbol();
            Npc npc = GameScr.GetFont((short)mapId);
            if (npc == null)
            {
                Dispose();
                return false;
            }
            if (Math.Abs(npc.cx - me0.cx) < 61 && Math.Abs(npc.cy - me0.cy) <= 60)
            {
                goto Arrived;
            }
            if (me0.holdEffID == 0 && !me0.hasStatusEff2 && !me0.hasStatusEff1 && !me0.isVisible)
            {
                ac.ResetMovement(npc.cx, npc.cy - 3);
                goto Arrived;
            }
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage("Không Thể Di Chuyển Khi Đang Bị Khống Chế", 0);
            }
            Dispose();
            return false;
        Arrived:
            longLocal = me0.attackPower;
            if (GameCanvas.menu != null && GameCanvas.menu.menuItems != null)
            {
                GameCanvas.menu.menuItems.removeAllElements();
            }
            ((Service)(object)Service.GetInstance()).requestMapSelect(mapId);
            intLocal = 200;
            goto Phase1;
        case 1:
            state = -3;
            goto Phase1;
        case 2:
            state = -3;
            goto Phase2;
        case 3:
            state = -3;
            if (Char.GetChar() != null && GameScr.ds_hvx != null)
            {
                if (longLocal == Char.GetChar().attackPower)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Lỗi!", 0);
                }
                else
                {
                    GameScr.ds_hvx.HandleSystemMessage("xSD xong!", 0);
                }
            }
            Dispose();
            return false;
        default:
            return false;
    }
    Phase1:
    if (GameCanvas.menu == null || GameCanvas.menu.menuItems == null || GameCanvas.menu.menuItems.Size() == 0)
    {
        intLocal = intLocal - 1;
        if (intLocal > 0)
        {
            current = new WaitForSecondsRealtime(0.05f);
            state = 1;
            return true;
        }
        Dispose();
        return false;
    }
    Command cmd1 = (Command)GameCanvas.menu.menuItems.Get(0);
    if (cmd1 == null)
    {
        Dispose();
        return false;
    }
    ac.RunCommandWithArg(cmd1, 0);
    if (GameCanvas.menu.menuItems != null)
    {
        GameCanvas.menu.menuItems.removeAllElements();
    }
    intLocal = 200;
    Phase2:
    if (GameCanvas.menu == null || GameCanvas.menu.menuItems == null || GameCanvas.menu.menuItems.Size() == 0)
    {
        intLocal = intLocal - 1;
        if (intLocal > 0)
        {
            current = new WaitForSecondsRealtime(0.05f);
            state = 2;
            return true;
        }
        Dispose();
        return false;
    }
    if (GameCanvas.menu.menuItems.Size() > 5)
    {
        Command cmd2 = (Command)GameCanvas.menu.menuItems.Get(5);
        if (cmd2 == null)
        {
            Dispose();
            return false;
        }
        ac.RunCommandWithArg(cmd2, 2);
        current = new WaitForSecondsRealtime(0.2f);
        state = 3;
        return true;
    }
    Dispose();
    return false;
    } catch { Reset(); throw; }
}

[DebuggerHidden]
// RVA: 0x1A9210 Offset: 0x1A7E10 VA: 0x101A9210 Slot: 5
public void Reset() {
    try {
    if (state == -3 || (uint)(state - 1) < 3)
    {
        state = -1;
        if (owner != null)
        {
            ((AutoController)(object)owner).coroutine_joy = null;
        }
    }
    } catch { state = -1; if (owner != null) { ((AutoController)(object)owner).coroutine_joy = null; } throw; }
}
}


