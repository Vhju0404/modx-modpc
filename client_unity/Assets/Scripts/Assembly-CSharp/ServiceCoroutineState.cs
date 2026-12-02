// ServiceCoroutineState — MOD X - H TEAM (ModX_Game).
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
public sealed class ServiceCoroutineState : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state_myw; // 0x8
private object current_myx; // 0xC
public string arg_myy; // 0x10
public Service owner_myz; // 0x14
private int label_mza; // 0x18

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public ServiceCoroutineState(int a) {
  state_myw = a;
  return;
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 7 — IEnumerator.Current returns `current_myx` (no backing field in the binary)
object IEnumerator.Current
{
    get { return current_myx; }
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 4 — IEnumerator<object>.Current returns `current_myx`
object IEnumerator<object>.Current
{
    get { return current_myx; }
}

[DebuggerHidden]
// RVA: 0x26A170 Offset: 0x268D70 VA: 0x1026A170 Slot: 5
public void Dispose() {
  try {
  if ((state_myw == -3) || (state_myw == 1)) {
    state_myw = -1;
    if (owner_myz != null) owner_myz.coroutine_mzk = null;
  }
  } catch { state_myw = -1; if (owner_myz != null) owner_myz.coroutine_mzk = null; throw; }
}

[DebuggerHidden]
// RVA: 0x26A220 Offset: 0x268E20 VA: 0x1026A220
public void Reset() {
    state_myw = -1;
    if (owner_myz != null) owner_myz.coroutine_mzk = null;
}

// RVA: 0x269EE0 Offset: 0x268AE0 VA: 0x10269EE0 Slot: 6
public bool MoveNext() {
    try {
    Service service = owner_myz;
    if (state_myw == 0)
    {
        state_myw = -1;
        state_myw = -3;
        Service.reciveFromMainSession = true;
        label_mza = 0x14;
    }
    else
    {
        if (state_myw != 1)
        {
            return false;
        }
        state_myw = -3;
    }
    int remaining = label_mza;
    label_mza = remaining - 1;
    if (0 < remaining && Service.reciveFromMainSession)
    {
        current_myx = new UnityEngine.WaitForSecondsRealtime(0.1f);
        state_myw = 1;
        return true;
    }
    uint i = 0;
    Item[] bag = Char.GetChar().arrItemBag;
    while (true)
    {
        if (bag == null || bag.Length <= (int)i)
        {
            state_myw = -1;
            if (owner_myz != null) owner_myz.coroutine_mzk = null;
            return false;
        }
        Item item = bag[i];
        if (item != null && item.template != null)
        {
            if (item.template.type == 5)
            {
                if (item.getUpgradestring() == arg_myy)
                {
                    if (service != null) service.SendTwoBytes((sbyte)4, (sbyte)(i & 0xff));
                    state_myw = -1;
                    if (owner_myz != null) owner_myz.coroutine_mzk = null;
                    return false;
                }
            }
        }
        i = i + 1;
    }
    } catch { Dispose(); throw; }
}
}


