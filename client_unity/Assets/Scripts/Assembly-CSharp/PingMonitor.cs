// PingMonitor — MOD X - H TEAM (ModX_Game).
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


public class PingMonitor
{
// Fields
public static PingMonitor instance = new PingMonitor(); // 0x0
public static string pingTimerKey = "ping"; // 0x4
private bool isWaitingReply; // 0x8
private int pingStartTime; // 0xC
public int ping; // 0x10

// Methods

// RVA: 0x187080 Offset: 0x185C80 VA: 0x10187080
static PingMonitor() { }

// RVA: 0x187120 Offset: 0x185D20 VA: 0x10187120
public void startPingTimer() {
    ping = 0;
    isWaitingReply = false;
    ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(pingTimerKey, 3000f, new Action(sendPing));
}

// RVA: 0x1871F0 Offset: 0x185DF0 VA: 0x101871F0
public void onPingResponse() {
    if (isWaitingReply)
    {
        isWaitingReply = false;
        ping = (System.Environment.TickCount - pingStartTime) / 2;
    }
}

// RVA: 0x187000 Offset: 0x185C00 VA: 0x10187000
public void Close() {
    isWaitingReply = false;
    // IL2CPP (VA 0x10187000): direct call DelayTimerManager.RemoveTimer(pingTimerKey).
    // DelayTimerManager.instance is declared as DelayTimerManager — no cast, no DLR.
    DelayTimerManager.instance.RemoveTimer(PingMonitor.pingTimerKey);
}

[CompilerGenerated]
// RVA: 0x187220 Offset: 0x185E20 VA: 0x10187220
public void sendPing() {
    Char me = Char.GetChar();
    Service svc = Service.GetInstance();
    if (me == null || svc == null)
    {
        return;
    }
    if (!isWaitingReply)
    {
        isWaitingReply = true;
        pingStartTime = System.Environment.TickCount;
    }
    else
    {
        ping = (System.Environment.TickCount - pingStartTime) / 2;
        if (ping < 5000)
        {
            return;
        }
    }
    svc.addPartyCancel(me.cID);
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public PingMonitor() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


