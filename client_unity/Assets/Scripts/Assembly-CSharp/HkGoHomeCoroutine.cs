// HkGoHomeCoroutine — MOD X - H TEAM (ModX_Game).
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
public sealed class HkGoHomeCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
private int waitTicks; // 0x14

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkGoHomeCoroutine(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x1A6470 Offset: 0x1A5070 VA: 0x101A6470 Slot: 5
public void Dispose() {
    if (state == -3 || state == 1)
    {
        try { }
        finally { state = -1; if (owner != null) owner.coroutine_joz = null; }
    }
}

// RVA: 0x1A5D90 Offset: 0x1A4990 VA: 0x101A5D90 Slot: 6
public bool MoveNext() {
    try
    {
    AutoController ac = owner;
    if (ac == null)
    {
        state = -1;
        return false;
    }
    if (state == 0)
    {
        state = -1;
        state = -3;
        Char me = Char.GetChar();
        Service svc = Service.GetInstance();
        if (me != null && svc != null && ac.IsAutoActive())
        {
            int mapId = ac.getMapSymbol();
            Npc npc = GameScr.GetFont((short)mapId);
            if (npc != null)
            {
                if (Math.Abs(npc.cx - me.cx) <= 60 && Math.Abs(npc.cy - me.cy) <= 60)
                {
                }
                else if (me.holdEffID == 0 && !me.hasStatusEff2 && !me.hasStatusEff1 && !me.isVisible)
                {
                    ac.ResetMovement(npc.cx, npc.cy - 3);
                }
                else
                {
                    GameScr.ds_hvx.HandleSystemMessage("Không Thể Di Chuyển Khi Đang Bị Khống Chế", 0);
                    goto ReturnFalse;
                }
                if (GameCanvas.menu != null && GameCanvas.menu.menuItems != null)
                {
                    GameCanvas.menu.menuItems.removeAllElements();
                }
                svc.requestMapSelect(mapId);
                waitTicks = 200;
                goto WaitLoop;
            }
        }
        ReturnFalse:
        state = -1;
        ac.coroutine_joz = null;
        return false;
    }
    if (state != 1)
    {
        return false;
    }
    state = -3;
    WaitLoop:
    if (GameCanvas.menu != null && GameCanvas.menu.menuItems != null && GameCanvas.menu.menuItems.Size() != 0)
    {
        goto ScanCommands;
    }
    int counter = waitTicks;
    waitTicks = counter - 1;
    if (counter > 0)
    {
        current = new WaitForSecondsRealtime(0.05f);
        state = 1;
        return true;
    }
    ScanCommands:
    if (GameCanvas.menu == null || GameCanvas.menu.menuItems == null)
    {
        goto DoReset;
    }
    int i = 0;
    Command cmd;
    while (true)
    {
        MyVector commands = GameCanvas.menu.menuItems;
        if (commands == null || commands.Size() <= i)
        {
            goto DoReset;
        }
        cmd = (Command)commands.Get(i);
        if (cmd == null || cmd.caption == null)
        {
            i = i + 1;
            continue;
        }
        string caption = cmd.caption;
        if (caption.Contains("Về") && caption.Contains("nhà"))
        {
            break;
        }
        if (caption.ToLower().Contains("home"))
        {
            break;
        }
        i = i + 1;
    }
    GameCanvas.menu.menuSelectedItem = i;
    ac.RunCommand(cmd);
    DoReset:
    Reset();
    return false;
    }
    catch
    {
        Dispose();
        throw;
    }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrentGeneric() {
  return current;
}

// RVA: 0x1A6520 Offset: 0x1A5120 VA: 0x101A6520
public void Reset() {
    state = -1;
    if (owner != null) owner.coroutine_joz = null;
}
}


