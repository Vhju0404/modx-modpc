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
public sealed class AutoItemBatchIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoItemModule module; // 0x10
public HashSet<string> nameSet; // 0x14
private int subState; // 0x18

// Properties
public object Current { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x3F52F0 Offset: 0x3F3EF0 VA: 0x103F52F0 Slot: 5
public void Dispose() {
    if (state == -3 || state == 1)
    {
        try {}
        finally { Cleanup();}
    }
}

// RVA: 0x3F5040 Offset: 0x3F3C40 VA: 0x103F5040 Slot: 6
public bool MoveNext() {
    try
    {
    bool resume = state == 1;
    if (state != 0 && !resume)
    {
        return false;
    }
    if (resume)
    {
        state = -3;
    }
    else
    {
        state = -1;
        if (module != null)
        {
            module.isRunning = true;
        }
        state = -3;
        Char initChar = Char.GetChar();
        if (initChar == null || initChar.arrItemBag == null || nameSet == null)
        {
            Cleanup();
            return false;
        }
        subState = initChar.arrItemBag.Length - 1;
    }
    while (true)
    {
        if (resume)
        {
            subState = subState - 1;
        }
        resume = true;
        Char curChar = Char.GetChar();
        if (curChar == null || curChar.arrItemBag == null || nameSet == null)
        {
            break;
        }
        Item[] bag = curChar.arrItemBag;
        if (subState >= bag.Length)
        {
            subState = bag.Length - 1;
        }
        if (subState <= -1)
        {
            break;
        }
        Item item = bag[subState];
        if (item != null && nameSet.Contains(item.getUpgradestring()))
        {
            Service svc = Service.GetInstance();
            if (svc == null)
            {
                break;
            }
            if (!item.isTypeBody())
            {
                svc.useItem(0, 1, (sbyte)subState, -1);
            }
            else
            {
                svc.SendTwoBytes(4, (sbyte)subState);
            }
            current = new WaitForSecondsRealtime(0.05f);
            state = 1;
            return true;
        }
    }
    state = -1;
    if (module != null)
    {
        module.isRunning = false;
    }
    return false;
    }
    catch
    {
        Dispose();
        throw;
    }
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public AutoItemBatchIterator(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentNonGeneric() {
  return current;
}

// RVA: 0x3F5390 Offset: 0x3F3F90 VA: 0x103F5390
private void Cleanup() {
    state = -1;
    if (module != null)
    {
        module.isRunning = false;
    }
}
public void Reset() { throw new System.NotSupportedException(); }
}


