// Class309MessageReader — MOD X - H TEAM (ModX_Game).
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


public class SessionMessageReader
{
// Fields
private readonly int gen;
private readonly BinaryReader localDis;

// Methods

// RVA: 0x2A0430 Offset: 0x29F030 VA: 0x102A0430
private void onSessionKeyMessage(Message a) {
    try
    {
        sbyte count = a.reader().readSByte();
        if (count <= 0)
        {
            return;
        }
        sbyte[] key = new sbyte[count];
        for (int i = 0; i < count; i++)
        {
            key[i] = a.reader().readSByte();
        }
        for (int i = 0; i < key.Length - 1; i++)
        {
            key[i + 1] = (sbyte)(key[i] ^ key[i + 1]);
        }
        if (!Session_ME2.SetSessionKey(key, gen))
        {
            return;
        }
        ServerConfig.serverIp = a.reader().ReadStringAlt();
        ServerConfig.loginPort = a.reader().ReadInt();
        ServerConfig.hasBackupAddress = a.reader().ReadByteAlt() != 0;
        if (Session_ME2.isMainSession && ServerConfig.hasBackupAddress)
        {
            GameCanvas.PrintAddress();
        }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x2A0A70 Offset: 0x29F670 VA: 0x102A0A70
private Message ReadMessage() {
    try
    {
    BinaryReader r = localDis;
    if (r == null || Session_ME2.sessionGen != gen)
    {
        return null;
    }
    sbyte cmd = (sbyte)r.ReadByte();
    if (Session_ME2.getKeyComplete)
    {
        cmd = Session_ME2.EncodeByte(cmd);
    }
    if (cmd == -32 || cmd == -66 || cmd == 11 || cmd == -67 || cmd == -74 || cmd == -87)
    {
        return ReadMessageByCommand(cmd);
    }
    int length;
    if (!Session_ME2.getKeyComplete)
    {
        byte h1 = r.ReadByte();
        byte h2 = r.ReadByte();
        length = (h1 << 8) | h2;
    }
    else
    {
        byte h1 = (byte)Session_ME2.EncodeByte((sbyte)r.ReadByte());
        byte h2 = (byte)Session_ME2.EncodeByte((sbyte)r.ReadByte());
        length = (h1 << 8) | h2;
    }
    if (length < 0)
    {
        return null;
    }
    sbyte[] data = new sbyte[length];
    byte[] raw = r.ReadBytes(length);
    if (raw == null || raw.Length != length)
    {
        return null;
    }
    Buffer.BlockCopy(raw, 0, data, 0, length);
    Session_ME2.recvByteCount = Session_ME2.recvByteCount + 5 + length;
    int total = Session_ME2.sendByteCount + Session_ME2.recvByteCount;
    Session_ME2.strRecvByteCount = (total / 0x400).ToString() + "." + ((total % 0x400) / 0x66).ToString() + "Kb";
    if (Session_ME2.getKeyComplete)
    {
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = Session_ME2.EncodeByte(data[i]);
        }
    }
    return new Message(cmd, data);
    }
    catch (Exception ex)
    {
        UnityEngine.Debug.Log(ex.StackTrace.ToString());
        return null;
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public SessionMessageReader() : this(Session_ME2.sessionGen, Session_ME2.dis) {
}

public SessionMessageReader(int sessionGeneration, BinaryReader reader) {
    this.gen = sessionGeneration;
    this.localDis = reader;
}

// RVA: 0x2A0010 Offset: 0x29EC10 VA: 0x102A0010
public void RunReceiveLoop() {
    try
    {
        while (true)
        {
            if (!Session_ME2.connected || Session_ME2.sessionGen != gen)
            {
                break;
            }
            Message message = ReadMessage();
            if (message == null || Session_ME2.sessionGen != gen)
            {
                break;
            }
            try
            {
            if (message.command == -27)
            {
                onSessionKeyMessage(message);
            }
            else
            {
                Session_ME2.SendMessage(message);
            }
            }
            catch
            {
                mSystem.println("LOI NHAN  MESS THU 1");
                Thread.Sleep(5);
                continue;
            }
            if (Main.isPC)
            {
                try
                {
                    Thread.Sleep(5);
                }
                catch
                {
                    mSystem.println("LOI NHAN  MESS THU 2");
                    continue;
                }
            }
        }
    }
    catch (Exception ex)
    {
        UnityEngine.Debug.Log("error read message!");
        UnityEngine.Debug.Log(ex.Message.ToString());
    }
    if (Session_ME2.connected && Session_ME2.sessionGen == gen)
    {
        if (Session_ME2.messageHandler != null)
        {
            if (Session_ME2.getTickCount() - Session_ME2.timeConnected <= 0x1f4)
            {
                Session_ME2.messageHandler.SetOnline(Session_ME2.isMainSession);
            }
            else
            {
                Session_ME2.messageHandler.SetLoggedIn(Session_ME2.isMainSession);
            }
        }
        Session_ME2.closeConnection();
    }
}

// RVA: 0x2A0790 Offset: 0x29F390 VA: 0x102A0790
private Message ReadMessageByCommand(sbyte a) {
    BinaryReader r = localDis;
    if (r == null || Session_ME2.sessionGen != gen)
    {
        return null;
    }
    sbyte b1 = Session_ME2.EncodeByte((sbyte)r.ReadByte());
    sbyte b2 = Session_ME2.EncodeByte((sbyte)r.ReadByte());
    sbyte b3 = Session_ME2.EncodeByte((sbyte)r.ReadByte());
    int size = ((b2 + b3 * 0x100) * 0x100) + 0x808080 + b1;
    if (size < 0)
    {
        return null;
    }
    mSystem.println("SIZE = " + size.ToString());
    sbyte[] data = new sbyte[size];
    byte[] raw = r.ReadBytes(size);
    if (raw == null || raw.Length != size)
    {
        return null;
    }
    Buffer.BlockCopy(raw, 0, data, 0, size);
    Session_ME2.recvByteCount = Session_ME2.recvByteCount + size + 5;
    int total = Session_ME2.recvByteCount + Session_ME2.sendByteCount;
    Session_ME2.strRecvByteCount = (total / 0x400).ToString() + "." + ((total % 0x400) / 0x66).ToString() + "Kb";
    if (Session_ME2.getKeyComplete)
    {
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = Session_ME2.EncodeByte(data[i]);
        }
    }
    return new Message(a, data);
}
}


