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
public sealed class AutoItemUseIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public Item item; // 0x10
public int count; // 0x14

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public AutoItemUseIterator(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 5
public void Dispose() {
  return;
}

// RVA: 0x3F4F30 Offset: 0x3F3B30 VA: 0x103F4F30 Slot: 6
public bool MoveNext() {
    if (state == 0 || state == 1)
    {
        int remaining = count;
        state = -1;
        count = remaining - 1;
        if (remaining > 0)
        {
            GameScr scr = GameScr.getNpcTask();
            if (scr != null && scr.checkClickToCapcha())
            {
                return false;
            }
            Service svc = Service.GetInstance();
            if (item == null || item.template == null || svc == null)
            {
                return false;
            }
            svc.buyItem(item.buyGold > 0 ? (sbyte)1 : (sbyte)0, item.template.id, 0);
            current = new UnityEngine.WaitForSecondsRealtime(1.05f);
            state = 1;
            return true;
        }
    }
    return false;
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
public void Reset() { throw new System.NotSupportedException(); }
}


