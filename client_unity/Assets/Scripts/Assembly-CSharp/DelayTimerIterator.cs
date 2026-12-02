// DelayTimerIterator — MOD X - H TEAM (ModX_Game).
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
public sealed class DelayTimerIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public DelayTimerManager owner; // 0x10
private readonly List<DelayTimerEntry> snapshot = new List<DelayTimerEntry>();

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public DelayTimerIterator(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 5
public void Dispose() {
  return;
}

// RVA: 0x1E1260 Offset: 0x1DFE60 VA: 0x101E1260 Slot: 6
public bool MoveNext() {
    if (state != 0 && state != 1)
    {
        return false;
    }
    DelayTimerManager manager = owner;
    if (manager == null)
    {
        state = -1;
        return false;
    }
    try
    {
        state = -1;
        float now = Time.unscaledTime;
        if (manager.pendingNames.Count > 0)
        {
            foreach (string name in manager.pendingNames)
            {
                manager.timers.Remove(name);
            }
            manager.pendingNames.Clear();
        }
        snapshot.Clear();
        foreach (DelayTimerEntry item in manager.timers.Values)
        {
            snapshot.Add(item);
        }
        for (int i = 0; i < snapshot.Count; i++)
        {
            DelayTimerEntry entry = snapshot[i];
            if (entry == null || entry.name == null)
            {
                continue;
            }
            if (manager.pendingNames.Contains(entry.name))
            {
                continue;
            }
            DelayTimerEntry activeEntry;
            if (!manager.timers.TryGetValue(entry.name, out activeEntry) || activeEntry != entry)
            {
                continue;
            }
            try
            {
                if (entry.elapsed <= now)
                {
                    entry.elapsed = entry.duration + now;
                    if (entry.callback != null)
                    {
                        entry.callback();
                    }
                }
            }
            catch
            {
            }
        }
    }
    catch
    {
    }
    finally
    {
        snapshot.Clear();
    }
    current = manager.waitInstruction;
    state = 1;
    return true;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentObject() {
  return current;
}
public void Reset() { throw new System.NotSupportedException(); }
}


