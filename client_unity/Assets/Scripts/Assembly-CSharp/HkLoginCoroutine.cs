// HkLoginCoroutine — MOD X - H TEAM (ModX_Game).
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
public sealed class HkLoginCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
private int retryCount; // 0x14
private int loginCooldownTicks;

// Properties
public object Current { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkLoginCoroutine(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x1A5CA0 Offset: 0x1A48A0 VA: 0x101A5CA0 Slot: 5
public void Dispose() {
    if (state == -3 || (uint)(state - 1) < 8)
    {
        try { return; }
        finally { state = -1; if (owner != null) ((AutoController)(object)owner).coroutine_jpb = null; }
    }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentGeneric() {
  return current;
}

// RVA: 0x1A5D50 Offset: 0x1A4950 VA: 0x101A5D50
public void Reset() {
    state = -1;
    if (owner != null) ((AutoController)(object)owner).coroutine_jpb = null;
}

private static int ResolveTargetServerIndex(AutoController owner)
{
    if (owner != null && owner.isPcPlatform && owner.selectedServer > 0)
    {
        return owner.selectedServer - 1;
    }
    int maxLen = ServerListScreen.serverNames_mwp != null ? ServerListScreen.serverNames_mwp.Length : 0;
    if (ServerListScreen.ipSelect >= 0 && (maxLen <= 0 || ServerListScreen.ipSelect < maxLen))
    {
        return ServerListScreen.ipSelect;
    }
    int saved = StorageUtil.ReadInt("svselect");
    if (saved >= 0 && (maxLen <= 0 || saved < maxLen))
    {
        return saved;
    }
    return 0;
}

// RVA: 0x1A5160 Offset: 0x1A3D60 VA: 0x101A5160 Slot: 6
public bool MoveNext() {
    try {
    if (owner == null)
    {
        state = -1;
        return false;
    }
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            current = new WaitForSecondsRealtime(1f);
            state = 1;
            return true;
        case 1:
        case 2:
            state = -3;
            if (!ServerListScreen.loadScreen)
            {
                goto Yield01State2;
            }
            if (!(GameCanvas.currentScreen is ServerListScreen))
            {
                goto Yield01State2;
            }
            goto Case8Body;
        case 3:
            state = -3;
            StorageUtil.SaveValue("svselect", ResolveTargetServerIndex(owner));
            goto SelectLoop;
        case 4:
            state = -3;
            retryCount = retryCount + 1;
            goto WaitConnect;
        case 5:
            state = -3;
            goto Case5Body;
        case 6:
            state = -3;
            retryCount = retryCount + 1;
            goto Case6Checks;
        case 7:
            state = -3;
            goto Yield3State8;
        case 8:
            state = -3;
            goto Case8Body;
        default:
            return false;
    }
    Yield01State2:
    current = new WaitForSecondsRealtime(0.1f);
    state = 2;
    return true;
    SelectLoop:
    if (MaintenanceGuard.IsHoldingForMaintenance())
    {
        current = new WaitForSecondsRealtime(1f);
        state = 7;
        return true;
    }
    Socks5Session sess = Socks5Session.GetInstance();
    int targetSv = ResolveTargetServerIndex(owner);
    if (ServerListScreen.ipSelect == targetSv)
    {
        if (sess != null && sess.IsConnected())
        {
            goto Case5Body;
        }
    }
    ServerListScreen.ipSelect = targetSv;
    if (GameCanvas.serverScr != null)
    {
        GameCanvas.serverScr.switchToMe();
    }
    retryCount = 0;
    WaitConnect:
    if (retryCount < 80)
    {
        Socks5Session sessWait = Socks5Session.GetInstance();
        if (sessWait == null || !sessWait.IsConnected())
        {
            if (retryCount >= 10 && !Socks5Session.isConnecting)
            {
                goto SelectLoop;
            }
            current = new WaitForSecondsRealtime(0.1f);
            state = 4;
            return true;
        }
    }
    goto SelectLoop;
    Case5Body:
    Socks5Session sess5 = Socks5Session.GetInstance();
    if (!ServerListScreen.loadScreen)
    {
        if (sess5 != null && sess5.IsConnected())
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 5;
            return true;
        }
        if (GameCanvas.serverScr != null)
        {
            GameCanvas.serverScr.UpdateAlt();
        }
    }
    if (sess5 == null || !sess5.IsConnected())
    {
        goto Yield1State7;
    }
    try
    {
        if (!owner.isPcPlatform)
        {
            StorageUtil.SaveValue(owner.serverKey, (int)((TimeUtils.GetCurrentTimeMillis() + 31000) / 1000));
        }
        else
        {
            CrossProcessFileIo.WriteTextAtomic(owner.lockFilePath, (TimeUtils.GetCurrentTimeMillis() + 31000).ToString());
        }
    }
    catch
    {
    }
    owner.autoLoginActive = true;
    if (GameCanvas.serverScr != null)
    {
        GameCanvas.serverScr.perform(3, null);
    }
    retryCount = 0;
    loginCooldownTicks = 0;
    goto Case6Checks;
    Case6Checks:
    if (LoginScr.timeLogin > 0 && loginCooldownTicks < 900)
    {
        Socks5Session sessHold = Socks5Session.GetInstance();
        if (sessHold != null && sessHold.IsConnected())
        {
            loginCooldownTicks = loginCooldownTicks + 1;
            retryCount = 0;
            current = new WaitForSecondsRealtime(0.1f);
            state = 6;
            return true;
        }
    }
    if (retryCount > 299)
    {
        goto Yield1State7;
    }
    Char ch6 = Char.GetChar();
    if (ch6 != null && !string.IsNullOrEmpty(ch6.currStrLevel))
    {
        goto Yield1State7;
    }
    if (!owner.autoLoginActive)
    {
        try
        {
            if (!owner.isPcPlatform)
            {
                StorageUtil.SaveValue(owner.serverKey, 0);
            }
            else
            {
                CrossProcessFileIo.WriteTextAtomic(owner.lockFilePath, "0");
            }
        }
        catch
        {
        }
        if (GameCanvas.serverScr != null)
        {
            GameCanvas.serverScr.UpdateAlt();
        }
        goto Yield1State7;
    }
    Socks5Session sess6 = Socks5Session.GetInstance();
    if (sess6 != null && sess6.IsConnected())
    {
        current = new WaitForSecondsRealtime(0.1f);
        state = 6;
        return true;
    }
    if (GameCanvas.serverScr != null)
    {
        GameCanvas.serverScr.UpdateAlt();
    }
    goto Yield1State7;
    Yield1State7:
    current = new WaitForSecondsRealtime(1f);
    state = 7;
    return true;
    Case8Body:
    if (MaintenanceGuard.IsHoldingForMaintenance())
    {
        current = new WaitForSecondsRealtime(1f);
        state = 7;
        return true;
    }
    Char ch8 = Char.GetChar();
    if (ch8 != null && !string.IsNullOrEmpty(ch8.currStrLevel))
    {
        goto Yield3State8;
    }
    if (owner.isPcPlatform)
    {
        StorageUtil.WriteText("acc", "********");
        StorageUtil.WriteText("pass", "********");
    }
    long target;
    int waitSecs = 1;
    try
    {
        if (!owner.isPcPlatform)
        {
            target = (long)StorageUtil.ReadInt(owner.serverKey) * 1000;
        }
        else
        {
            string lockTxt = CrossProcessFileIo.ReadTextSafe(owner.lockFilePath);
            target = !string.IsNullOrEmpty(lockTxt) ? long.Parse(lockTxt.Trim()) : 0L;
        }
        long nowMs = TimeUtils.GetCurrentTimeMillis();
        if (nowMs < target)
        {
            waitSecs = (int)((target - nowMs) / 1000);
            if (waitSecs < 1) waitSecs = 1;
            GameCanvas.ShowInfo(string.Concat("Vui lòng chờ ", waitSecs.ToString(), "s"));
        }
    }
    catch
    {
    }
    current = new WaitForSecondsRealtime((float)waitSecs);
    state = 3;
    return true;
    Yield3State8:
    current = new WaitForSecondsRealtime(3f);
    state = 8;
    return true;
    } catch { Dispose(); throw; }
}
}


