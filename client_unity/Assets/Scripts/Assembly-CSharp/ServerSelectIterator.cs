// ServerSelectIterator — MOD X - H TEAM (ModX_Game).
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
public sealed class ServerSelectIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AccountManagerPanel owner; // 0x10

// Properties
// Binary: both getters are the shared 0x10187BD0 (ldfld `current` at 0xC);
 // dump.cs class jf.je has a single object field jxm at 0xC and both
 // properties map to that one VA. MoveNext stores to `current`, so the
 // auto-property backing fields (never written) would always read null.
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

// RVA: 0x1DC490 Offset: 0x1DB090 VA: 0x101DC490 Slot: 6
public bool MoveNext() {
    try
    {
        AccountManagerPanel amp = (AccountManagerPanel)(object)owner;
        if (amp == null || GameCanvas.serverScr == null)
        {
            Reset();
            return false;
        }
        switch (state)
        {
            case 0:
                state = -1;
                state = -3;
                if (!ServerListScreen.loadScreen)
                {
                    ((ServerListScreen)(object)GameCanvas.serverScr).switchToMe2();
                }
                else
                {
                    ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
                }
                break;
            case 1:
                state = -3;
                break;
            case 2:
                state = -3;
                goto Phase2;
            case 3:
                state = -3;
                goto Phase3;
            case 4:
                state = -3;
                goto Phase4;
            case 5:
                state = -3;
                Reset();
                return false;
            default:
                return false;
        }
        if (!ServerListScreen.loadScreen)
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 1;
            return true;
        }
        // r88 M4: native RVA 0x1DC490 — when ipSelect == starRating-1 AND
        // IsConnected() is true, native jumps 0x101DC6AE jne 0x101DC8D6
        // straight to the perform(3, null) block, skipping Phases 2-4.
        // The SaveValue/switchToMe block therefore runs exactly when
        // NOT (equal AND connected): test the native condition first and
        // jump to perform; otherwise fall through to SaveValue. This keeps
        // a single IsConnected() evaluation, called only when ipSelect is
        // already equal — exactly as native does (0x101DC679 jne skips the
        // GetInstance/IsConnected calls entirely when unequal).
        // (A brace-move putting Phases 2-4 inside the old if does NOT
        // compile: CS0159, goto cannot reach labels inside an if block.)
        if (ServerListScreen.ipSelect == amp.starRating - 1 && ((Socks5Session)(object)Socks5Session.GetInstance()).IsConnected())
        {
            goto PerformBlock;
        }
        StorageUtil.SaveValue("svselect", amp.starRating - 1);
        ServerListScreen.ipSelect = amp.starRating - 1;
        ((ServerListScreen)(object)GameCanvas.serverScr).switchToMe();
        Phase2:
        if (!ServerListScreen.loadScreen)
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 2;
            return true;
        }
        Phase3:
        if (!((Socks5Session)(object)Socks5Session.GetInstance()).IsConnected())
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 3;
            return true;
        }
        Phase4:
        if (!ServerListScreen.loadScreen)
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 4;
            return true;
        }
        PerformBlock:
        ((ServerListScreen)(object)GameCanvas.serverScr).perform(3, null);
        current = new WaitForSecondsRealtime(1f);
        state = 5;
        return true;
    }
    catch
    {
        Dispose();
        throw;
    }
}

// RVA: 0x1DCAA0 Offset: 0x1DB6A0 VA: 0x101DCAA0
public void Reset() {
    state = -1;
    if (owner != null)
    {
        ((AccountManagerPanel)(object)owner).loadCoroutine = null;
    }
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public ServerSelectIterator(int a) {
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

[DebuggerHidden]
// RVA: 0x1DC9F0 Offset: 0x1DB5F0 VA: 0x101DC9F0 Slot: 5
public void Dispose() {
    if (state == -3 || (uint)(state - 1) < 5)
    {
        try { }
        finally
        {
            state = -1;
            if (owner != null)
            {
                ((AccountManagerPanel)(object)owner).loadCoroutine = null;
            }
        }
    }
}
}


