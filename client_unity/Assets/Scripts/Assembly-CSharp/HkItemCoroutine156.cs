// HkItemCoroutine156 — MOD X - H TEAM (ModX_Game).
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
public sealed class HkItemCoroutine156 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
private Item item; // 0x14
private int waitCounter; // 0x18

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x1A7E60 Offset: 0x1A6A60 VA: 0x101A7E60 Slot: 5
public void Dispose() {
    if (state == -3 || (uint)(state - 1) < 10)
    {
        try { return; }
        finally { state = -1; if (owner != null) ((AutoController)(object)owner).coroutine_jpa = null; }
    }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrentGeneric() {
  return current;
}

// RVA: 0x1A7F10 Offset: 0x1A6B10 VA: 0x101A7F10
public void Reset() {
    state = -1;
    if (owner != null) ((AutoController)(object)owner).coroutine_jpa = null;
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkItemCoroutine156(int a) {
  state = a;
  return;
}

// RVA: 0x1A6E70 Offset: 0x1A5A70 VA: 0x101A6E70 Slot: 6
public bool MoveNext() {
    try {
    Char me = Char.GetChar();
    Service svc = Service.GetInstance();
    if (owner == null || me == null || svc == null)
    {
        Reset();
        return false;
    }
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            item = null;
            waitCounter = 0;
            if (me.arrItemBag != null)
            {
                for (int i = 0; i < me.arrItemBag.Length; i++)
                {
                    Item e = me.arrItemBag[i];
                    if (e != null && e.template != null && e.template.id == 0x1c9)
                    {
                        item = e;
                        break;
                    }
                }
            }
            goto ScanDone;
        case 1:
            state = -3;
            goto ApproachA;
        case 2:
            state = -3;
            goto UseItem735e;
        case 3:
            state = -3;
            if (item == null) goto Complete;
            svc.SendShortData(0, 1, (short)item.indexUI);
            if (item.quantity < 2)
            {
                current = new WaitForSecondsRealtime(1f);
                state = 5;
                return true;
            }
            waitCounter = 0;
            break;
        case 4:
            state = -3;
            waitCounter = waitCounter + 1;
            break;
        case 5:
            state = -3;
            goto SendFinal;
        case 6:
            state = -3;
            goto ApproachB;
        case 7:
            state = -3;
            goto UseItem792a;
        case 8:
            state = -3;
            if (item == null) goto Complete;
            svc.SendShortData(0, 1, (short)item.indexUI);
            if (item.quantity < 2)
            {
                current = new WaitForSecondsRealtime(1f);
                state = 10;
                return true;
            }
            waitCounter = 0;
            goto WaitLoop9;
        case 9:
            state = -3;
            waitCounter = waitCounter + 1;
            goto WaitLoop9;
        case 10:
            state = -3;
            goto SendFinal;
        default:
            return false;
    }
    MainFlow:
    if (waitCounter < 20)
    {
        if (GameDialog.instance == null || !GameDialog.instance.isVisible)
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 4;
            return true;
        }
    }
    if (item == null || GameDialog.instance == null || !GameDialog.instance.isVisible || GameDialog.instance.buttons == null || GameDialog.instance.buttons.Length == 0 || GameDialog.instance.buttons[0] == null)
    {
        goto Complete;
    }
    long quotient = (2000000000L - me.xu) / 195000000;
    string text = GameDialog.instance.buttons[0].hintText;
    if (text != null)
    {
        Match match = Regex.Match(text, "\\d+");
        if (match.Success)
        {
            try { long.Parse(match.ToString()); } catch { }
        }
    }
    if (quotient <= 0)
    {
        goto Complete;
    }
    if (quotient > item.quantity)
    {
        quotient = item.quantity;
    }
    owner.Sale(quotient);
    GameScr.instance.UpdateAlt();
    goto Complete;
    ScanDone:
    if (item == null && me.arrItemBag != null)
    {
        for (int i = 0; i < me.arrItemBag.Length; i++)
        {
            Item e = me.arrItemBag[i];
            if (e != null && e.template != null && e.template.id == 0x7f0)
            {
                item = e;
                break;
            }
        }
    }
    if (item != null && item.template != null)
    {
        if (item.template.id == 0x7f0)
        {
            waitCounter = 0;
            goto ApproachA;
        }
        if (me.xu <= 1963000000)
        {
            waitCounter = 0;
            goto ApproachB;
        }
    }
    Complete:
    item = null;
    state = -1;
    owner.coroutine_jpa = null;
    return false;
    ApproachA:
    if (TileMap.mapID == 5)
    {
        Npc npc = GameScr.GetFont(0x27);
        if (npc == null)
        {
            waitCounter = waitCounter + 1;
            if (waitCounter > 20)
            {
                goto Complete;
            }
            current = new WaitForSecondsRealtime(0.2f);
            state = 1;
            return true;
        }
        if (Math.Abs(npc.cx - me.cx) < 61 && Math.Abs(npc.cy - me.cy) < 61)
        {
            goto UseItem735e;
        }
        owner.ResetMovement(npc.cx, npc.cy - 3);
        current = new WaitForSecondsRealtime(0.1f);
        state = 2;
        return true;
    }
    AutoMapEngine.instance.goToMap(5);
    current = new WaitForSecondsRealtime(0.5f);
    state = 1;
    return true;
    UseItem735e:
    svc.requestMapSelect(0x27);
    current = new WaitForSecondsRealtime(0.1f);
    state = 3;
    return true;
    ApproachB:
    if (TileMap.mapID == 5)
    {
        Npc npc = GameScr.GetFont(0x27);
        if (npc == null)
        {
            waitCounter = waitCounter + 1;
            if (waitCounter > 20)
            {
                goto Complete;
            }
            current = new WaitForSecondsRealtime(0.2f);
            state = 6;
            return true;
        }
        if (Math.Abs(npc.cx - me.cx) < 61 && Math.Abs(npc.cy - me.cy) < 61)
        {
            goto UseItem792a;
        }
        owner.ResetMovement(npc.cx, npc.cy - 3);
        current = new WaitForSecondsRealtime(0.1f);
        state = 7;
        return true;
    }
    AutoMapEngine.instance.goToMap(5);
    current = new WaitForSecondsRealtime(0.5f);
    state = 6;
    return true;
    UseItem792a:
    svc.requestMapSelect(0x27);
    current = new WaitForSecondsRealtime(0.1f);
    state = 8;
    return true;
    SendFinal:
    if (item != null)
    {
        svc.SendShortData(1, 1, (short)item.indexUI);
    }
    GameCanvas.CloseMenu();
    goto Complete;
    WaitLoop9:
    if (waitCounter < 20)
    {
        if (GameDialog.instance == null || !GameDialog.instance.isVisible)
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 9;
            return true;
        }
    }
    if (item == null || GameDialog.instance == null || !GameDialog.instance.isVisible || GameDialog.instance.buttons == null || GameDialog.instance.buttons.Length == 0 || GameDialog.instance.buttons[0] == null)
    {
        goto Complete;
    }
    long quotient9 = (2000000000L - me.xu) / 36900000;
    string text9 = GameDialog.instance.buttons[0].hintText;
    if (text9 != null)
    {
        Match match9 = Regex.Match(text9, "\\d+");
        if (match9.Success)
        {
            try { long.Parse(match9.ToString()); } catch { }
        }
    }
    if (quotient9 <= 0)
    {
        goto Complete;
    }
    if (quotient9 > item.quantity)
    {
        quotient9 = item.quantity;
    }
    owner.Sale(quotient9);
    GameScr.instance.UpdateAlt();
    item = null;
    Reset();
    return false;
    } catch { Dispose(); throw; }
}
}


