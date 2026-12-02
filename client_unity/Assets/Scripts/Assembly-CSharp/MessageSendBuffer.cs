// MessageSendBuffer — MOD X - H TEAM (ModX_Game).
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


public class MessageSendBuffer
{
// Fields
public List<Message> messages; // 0x8

// Methods

// RVA: 0x29FD80 Offset: 0x29E980 VA: 0x1029FD80
public void FlushAll() {
    while (true)
    {
        try
        {
        OuterLoopHead:
        if (Session_ME2.connected == false)
        {
            return;
        }
        if (Session_ME2.getKeyComplete)
        {
            while (true)
            {
                Message nextMsg = null;
                lock (messages)
                {
                    if (messages.Count < 1)
                    {
                        break;
                    }
                    nextMsg = messages[0];
                    messages.RemoveAt(0);
                }
                if (nextMsg != null)
                {
                    Session_ME2.doSendMessage(nextMsg);
                }
            }
        }
        try
        {
            System.Threading.Thread.Sleep(5);
        }
        catch (Exception ex)
        {
            // Binary: the inner try is IL2CPP state 1 = ONLY the Sleep(5)
            // call (FuncInfo 0x10A71784 try[0]=[1,1] -> handler 0x1029FEBF
            // -> catch body 0x1029FEF7): println(ex.ToString()) + jump to
            // the outer head (0x1029FDF0, re-check connected).
            mSystem.println(ex.ToString());
            goto OuterLoopHead;
        }
        }
        catch (Exception)
        {
            // Binary (0x1029FF6B): "error send message! " + resume the outer loop.
            mSystem.println("error send message! ");
        }
    }
}

// RVA: 0x29FCF0 Offset: 0x29E8F0 VA: 0x1029FCF0
public void Enqueue(Message a) {
    if (a == null)
    {
        return;
    }
    lock (messages)
    {
        messages.Add(a);
    }
}

// RVA: 0x29FC80 Offset: 0x29E880 VA: 0x1029FC80
public MessageSendBuffer() {
    messages = new System.Collections.Generic.List<Message>();
}
}


