// StatUpCoroutineIterator — MOD X - H TEAM (ModX_Game).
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
public sealed class StatUpCoroutineIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public int statIndex; // 0x10
public AutoStatUpSettings owner; // 0x14
public int targetValue; // 0x18

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

// RVA: 0x187AB0 Offset: 0x1866B0 VA: 0x10187AB0 Slot: 5
public void Reset() {
    if (state == -3 || (uint)(state - 1) < 4)
    {
        try { return; }
        finally { state = -1; ((AutoStatUpSettings)(object)owner).coroutines[statIndex] = null; }
    }
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public StatUpCoroutineIterator(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x187B80 Offset: 0x186780 VA: 0x10187B80
public void Dispose() {
    state = -1;
    ((AutoStatUpSettings)(object)owner).coroutines[statIndex] = null;
}

// RVA: 0x1873F0 Offset: 0x185FF0 VA: 0x101873F0 Slot: 6
public bool MoveNext() {
    try
    {
        AutoStatUpSettings settings = (AutoStatUpSettings)(object)owner;
        int num = state;
        if (num == 0)
        {
            state = -1;
            state = -3;
            num = statIndex + 1;
            if (num < 1 || num > 4)
            {
                Dispose();
                return false;
            }
        }
        switch (num)
        {
            case 1:
                state = -3;
                if (Char.GetChar().statPoint2 < targetValue)
                {
                    int avail = settings.calcAvailableHpPoints();
                    if (avail > 0)
                    {
                        int n = (targetValue - Char.GetChar().statPoint2) / 20;
                        if (avail < n)
                        {
                            n = avail;
                        }
                        ((Service)(object)Service.GetInstance()).sendUpPotential(0, n);
                        current = new WaitForSecondsRealtime(0.1f);
                        state = 1;
                        return true;
                    }
                    GameScr.ds_hvx.HandleSystemMessage("Không Đủ Tiềm Năng Để Nâng HP Gốc!", 0);
                    Dispose();
                    return false;
                }
                Dispose();
                return false;
            case 2:
                state = -3;
                if (Char.GetChar().statPoint3 < targetValue)
                {
                    int avail = settings.calcAvailableMpPoints();
                    if (avail > 0)
                    {
                        int n = (targetValue - Char.GetChar().statPoint3) / 20;
                        if (avail < n)
                        {
                            n = avail;
                        }
                        ((Service)(object)Service.GetInstance()).sendUpPotential(1, n);
                        current = new WaitForSecondsRealtime(0.1f);
                        state = 2;
                        return true;
                    }
                    GameScr.ds_hvx.HandleSystemMessage("Không Đủ Tiềm Năng Để Nâng MP Gốc!", 0);
                    Dispose();
                    return false;
                }
                Dispose();
                return false;
            case 3:
                state = -3;
                if (Char.GetChar().statPoint1 < targetValue)
                {
                    int avail = settings.calcAvailableDamagePoints();
                    if (avail > 0)
                    {
                        int n = targetValue - Char.GetChar().statPoint1;
                        if (avail < n)
                        {
                            n = avail;
                        }
                        ((Service)(object)Service.GetInstance()).sendUpPotential(2, n);
                        current = new WaitForSecondsRealtime(0.1f);
                        state = 3;
                        return true;
                    }
                    GameScr.ds_hvx.HandleSystemMessage("Không Đủ Tiềm Năng Để Nâng Sức Đánh Gốc!", 0);
                    Dispose();
                    return false;
                }
                Dispose();
                return false;
            case 4:
                state = -3;
                if (Char.GetChar().statPoint4 < targetValue)
                {
                    int avail = settings.calcAvailableDefensePoints();
                    if (avail > 0)
                    {
                        int n = targetValue - Char.GetChar().statPoint4;
                        if (avail < n)
                        {
                            n = avail;
                        }
                        ((Service)(object)Service.GetInstance()).sendUpPotential(3, n);
                        current = new WaitForSecondsRealtime(0.1f);
                        state = 4;
                        return true;
                    }
                    GameScr.ds_hvx.HandleSystemMessage("Không Đủ Tiềm Năng Để Nâng Giáp Gốc!", 0);
                    Dispose();
                    return false;
                }
                Dispose();
                return false;
            default:
                return false;
        }
    }
    catch
    {
        Reset();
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
}


