// SocketConnectClosure — MOD X - H TEAM (ModX_Game).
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
public sealed class SocketConnectClosure
{
// Fields
public GameSocketClient client; // 0x8
public string host; // 0xC
public int port; // 0x10
public ThreadStart threadStart; // 0x14
public Action callback; // 0x18

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public SocketConnectClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3E4CC0 Offset: 0x3E38C0 VA: 0x103E4CC0
internal void OnConnectFailed() {
    // IL2CPP (VA 0x103E4CC0): binary THROWS NRE when client is null (null check jumps to
    // the shared throw block at 0x103E4D8E); src's `if (client != null)` guard was invented.
    GameSocketClient cl = client;
    string text;
    if (!cl.isSocketConnected)
    {
        text = "Kết Nối Thất Bại";
    }
    else
    {
        text = "Đã Kết Nối";
    }
    GameScr.ds_hvx.HandleSystemMessage(text, 0);
}

// RVA: 0x3E4B20 Offset: 0x3E3720 VA: 0x103E4B20
internal void OnConnectSucceeded() {
    GameSocketClient cl = client;
    byte[] buffer = new byte[0x400];
    while (true)
    {
        // IL2CPP (VA 0x103E4B20): try/catch {} around the read loop; the handler at
        // 0x103E4C72 RESTARTS the loop (re-checks isSocketConnected), it does not return.
        try
        {
            if (!cl.isSocketConnected)
            {
                cl.Close();
                return;
            }
            int count = cl.stream.Read(buffer, 0, buffer.Length);
            string text = Encoding.ASCII.GetString(buffer, 0, count);
            string decoded = cl.DecodeMessage(text);
            AutoController.instance.HandleTestConnect(cl, decoded);
        }
        catch
        {
            continue;
        }
    }
}

// RVA: 0x3E4840 Offset: 0x3E3440 VA: 0x103E4840
internal void ConnectThreadMain() {
    GameSocketClient cl = client;
    try
    {
        TcpClient tcp = new TcpClient(host, port);
        cl.tcpClient = tcp;
        tcp.NoDelay = true;
        cl.stream = tcp.GetStream();
        cl.isSocketConnected = true;
        ThreadStart start = threadStart;
        if (start == null)
        {
            start = new ThreadStart(OnConnectSucceeded);
            threadStart = start;
        }
        Thread thread = new Thread(start);
        cl.sendThread = thread;
        thread.IsBackground = true;
        thread.Start();
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x103E4840): catch (Exception) { } (filter 0x103E4AAB)
    }
    finally
    {
        // IL2CPP (VA 0x103E4840, finally helper 0x103DBEA0): clears connectThreadStarted; if
        // callback is null the original CREATES a new Action(OnConnectFailed) (delegate.ctor
        // with method-pointer slot dword 0x10AC1730 = 0x20002ED3, target = this closure),
        // stores it into callback, and enqueues it unconditionally. Target pin: elimination —
        // OnConnectFailed is the only void() closure method that can be an Action target
        // (OnConnectSucceeded is the send-thread body, ConnectThreadMain is the enclosing
        // method, .ctor cannot be a delegate target); token/RID evidence inconclusive.
        cl.connectThreadStarted = false;
        if (callback == null)
        {
            callback = new Action(OnConnectFailed);
        }
        MainThreadDispatcher.instance.Enqueue(callback);
    }
}
}


