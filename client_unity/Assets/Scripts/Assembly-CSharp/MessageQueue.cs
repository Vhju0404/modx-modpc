// MessageQueue — MOD X - H TEAM (ModX_Game).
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


public class MessageQueue
{
// Fields
public readonly BlockingCollection<Message> queue; // 0x8

// Methods

// RVA: 0x29EB70 Offset: 0x29D770 VA: 0x1029EB70
public void DispatchLoop() {
    while (true)
    {
        try
        {
            if (Socks5Session.isRunning == false || queue.IsAddingCompleted)
            {
                break;
            }
            if (Socks5Session.useEncryption)
            {
                Message msg;
                if (queue.TryTake(out msg, 50))
                {
                    if (msg != null)
                    {
                        Socks5Session.WriteMessage(msg);
                    }
                }
            }
            else
            {
                Thread.Sleep(5);
            }
        }
        catch (ThreadInterruptedException)
        {
            if (!Socks5Session.isRunning || queue.IsAddingCompleted)
            {
                break;
            }
        }
        catch
        {
            if (!Socks5Session.isRunning || queue.IsAddingCompleted)
            {
                break;
            }
            Thread.Sleep(5);
        }
    }
}

// RVA: 0x29EA80 Offset: 0x29D680 VA: 0x1029EA80
public MessageQueue() {
    queue = new System.Collections.Concurrent.BlockingCollection<Message>(new System.Collections.Concurrent.ConcurrentQueue<Message>());
}

// RVA: 0x29EB20 Offset: 0x29D720 VA: 0x1029EB20
public void Enqueue(Message a) {
    if (a == null || queue.IsAddingCompleted)
    {
        return;
    }
    try
    {
        queue.Add(a);
    }
    catch (InvalidOperationException)
    {
    }
}
}


