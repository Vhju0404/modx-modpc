// DelayTimerManager — MOD X - H TEAM (ModX_Game).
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


public class DelayTimerManager
{
// Fields
public static DelayTimerManager instance = new DelayTimerManager(); // 0x0
internal Dictionary<string, DelayTimerEntry> timers; // 0x8
internal HashSet<string> pendingNames; // 0xC
internal WaitForSecondsRealtime waitInstruction; // 0x10
private Coroutine routine; // 0x14

// Methods

// RVA: 0x1E1A30 Offset: 0x1E0630 VA: 0x101E1A30
public void StopTimer(string a) {
    if (a == null) return;
    pendingNames.Add(a);
    return;
}

// RVA: 0x1E1A80 Offset: 0x1E0680 VA: 0x101E1A80
public bool HasTimer(string a) {
    return a != null && timers.ContainsKey(a) && !pendingNames.Contains(a);
}

// RVA: 0x1E17C0 Offset: 0x1E03C0 VA: 0x101E17C0
public DelayTimerManager() {
    timers = new Dictionary<string, DelayTimerEntry>();
    pendingNames = new HashSet<string>();
    waitInstruction = new WaitForSecondsRealtime(0.1f);
    return;
}

// RVA: 0x1E16A0 Offset: 0x1E02A0 VA: 0x101E16A0
static DelayTimerManager() { }

// RVA: 0x1E1620 Offset: 0x1E0220 VA: 0x101E1620
public void Method_Stop() {
    if (routine != null) {
        if (Main.main != null) {
            Main.main.StopCoroutine(routine);
        }
        routine = null;
    }
    return;
}

// RVA: 0x1E18A0 Offset: 0x1E04A0 VA: 0x101E18A0
public DelayTimerEntry ScheduleTimer(string a, float b, Action c) {
    if (a == null) return null;
    pendingNames.Remove(a);
    float unused = Time.unscaledTime;
    float seconds = b / 1000f;
    if (!timers.ContainsKey(a)) {
        DelayTimerEntry entry = new DelayTimerEntry();
        entry.name = a;
        entry.callback = c;
        entry.duration = seconds;
        entry.elapsed = 0f;
        timers[a] = entry;
        return entry;
    }
    DelayTimerEntry existing = timers[a];
    existing.callback = c;
    existing.duration = seconds;
    existing.elapsed = 0f;
    return existing;
}

// RVA: 0x1E19E0 Offset: 0x1E05E0 VA: 0x101E19E0
public void RemoveTimer(string a) {
    if (a == null) return;
    pendingNames.Remove(a);
    timers.Remove(a);
    return;
}

// RVA: 0x1E1AD0 Offset: 0x1E06D0 VA: 0x101E1AD0
public IEnumerator TickCoroutine() {
    DelayTimerIterator obj = new DelayTimerIterator(0);
    obj.owner = this;
    return obj;
}

// RVA: 0x1E1B30 Offset: 0x1E0730 VA: 0x101E1B30
public void StopAll() {
    try {
        foreach (KeyValuePair<string, DelayTimerEntry> pair in timers) {
            pair.Value.elapsed = 0f;
        }
    } catch {
    }
    if (routine == null && Main.main != null)
    {
        routine = Main.main.StartCoroutine(TickCoroutine());
    }
    return;
}
}


