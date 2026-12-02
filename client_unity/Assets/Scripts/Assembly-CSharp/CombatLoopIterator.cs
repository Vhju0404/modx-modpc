// CombatLoopIterator — MOD X - H TEAM (ModX_Game).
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
public sealed class CombatLoopIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoCombatModule owner; // 0x10

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public CombatLoopIterator(int a) {
  state = a;
  return;
}

// RVA: 0x1B3440 Offset: 0x1B2040 VA: 0x101B3440
public void Dispose() {
    state = -1;
    owner.coroutine_jrl = null;
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 7 — IEnumerator.Current returns `current` (no backing field in the binary)
object IEnumerator.Current
{
    get { return current; }
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 4 — IEnumerator<object>.Current returns `current`
object IEnumerator<object>.Current
{
    get { return current; }
}

[DebuggerHidden]
// RVA: 0x1B3390 Offset: 0x1B1F90 VA: 0x101B3390 Slot: 5
public void Reset() {
    if (state == -3 || state == 1)
    {
        try { return; }
        finally { state = -1; owner.coroutine_jrl = null; }
    }
}

// RVA: 0x1B3200 Offset: 0x1B1E00 VA: 0x101B3200 Slot: 6
public bool MoveNext() {
    try {
    if (state == 1)
    {
        state = -3;
        Char.GetChar().SetState(0x19);
        state = -1;
        owner.coroutine_jrl = null;
        return false;
    }
    if (state != 0)
    {
        return false;
    }
    state = -1;
    state = -3;
    current = new WaitForSecondsRealtime(0.5f);
    state = 1;
    return true;
    } catch { Reset(); throw; }
}
}


