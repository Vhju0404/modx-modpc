// MainThreadDispatcher — MOD X - H TEAM (ModX_Game).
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


public class MainThreadDispatcher
{
// Fields
public static MainThreadDispatcher instance = new MainThreadDispatcher(); // 0x0
private ConcurrentQueue<Action> actionQueue; // 0x8

// Methods

// RVA: 0x3EAA20 Offset: 0x3E9620 VA: 0x103EAA20
public void Update() {
    Action action;
    int budget = Main.isPC ? int.MaxValue : 12;
    int executed = 0;
    while (executed < budget && actionQueue.TryDequeue(out action))
    {
        if (action == null)
        {
            continue;
        }
        executed++;
        try
        {
            action();
        }
        catch (Exception)
        {
        }
    }
}

// RVA: 0x3EAB50 Offset: 0x3E9750 VA: 0x103EAB50
public MainThreadDispatcher() {
    actionQueue = new ConcurrentQueue<Action>();
}

// RVA: 0x3EABC0 Offset: 0x3E97C0 VA: 0x103EABC0
public void Enqueue(Action a) {
    if (a == null)
    {
        return;
    }
    actionQueue.Enqueue(a);
}

// RVA: 0x3EAAA0 Offset: 0x3E96A0 VA: 0x103EAAA0
static MainThreadDispatcher() { }
}


