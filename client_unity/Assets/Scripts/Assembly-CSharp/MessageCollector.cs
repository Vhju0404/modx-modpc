// SocketMessageReader — MOD X - H TEAM (ModX_Game).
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


public class MessageCollector
{
// Fields
private readonly int gen;
private readonly BinaryReader localReader;

// Methods

// RVA: 0x29F030 Offset: 0x29DC30 VA: 0x1029F030
private void Dispatch(Message a) {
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
        if (!Socks5Session.SetSessionKey(key, gen))
        {
            return;
        }
        ServerConfig.serverIp = a.reader().ReadStringAlt();
        ServerConfig.loginPort = a.reader().ReadInt();
        ServerConfig.hasBackupAddress = a.reader().ReadByteAlt() != 0;
        if (Socks5Session.isConnected && ServerConfig.hasBackupAddress)
        {
            GameCanvas.PrintAddress();
        }
    }
    catch (Exception)
    {
        // Original swallows dispatch errors (IL2CPP SEH) so a malformed -27
        // cannot kill the collector thread.
    }
}

// RVA: 0x29ECB0 Offset: 0x29D8B0 VA: 0x1029ECB0
public void run() {
    try
    {
    while (Socks5Session.isRunning && Socks5Session.sessionGen == gen)
    {
        Message message = readMessage();
        if (message == null || Socks5Session.sessionGen != gen)
        {
            break;
        }
        try
        {
        if (message.command == -27)
        {
            Dispatch(message);
        }
        else
        {
            Socks5Session.QueueSendMessage(message);
        }
        }
        catch (Exception ex)
        {
            mSystem.println("LOI NHAN  MESS THU 1");
            continue;
        }
    }
    }
    catch (Exception ex)
    {
        UnityEngine.Debug.Log("error read message!");
        // Second Log arg pinned by the binary (r39-b4): ex.Message.ToString(), NOT ex.GetType().Name.
        UnityEngine.Debug.Log(ex.Message.ToString());
    }
    if (Socks5Session.isRunning && Socks5Session.sessionGen == gen)
    {
        if (Socks5Session.messageHandler != null)
        {
            if (Session_ME2.getTickCount() - Socks5Session.connectTick <= 0x1f4)
            {
                FreshDnsResolver.Invalidate(ServerConfig.version);
                Socks5Session.messageHandler.SetOnline(Socks5Session.isConnected);
            }
            else
            {
                Socks5Session.messageHandler.SetLoggedIn(Socks5Session.isConnected);
            }
        }
        Socks5Session.closeSession();
    }
}

// RVA: 0x29F390 Offset: 0x29DF90 VA: 0x1029F390
private Message readMessage2(sbyte a) {
    BinaryReader r = localReader;
    if (r == null || Socks5Session.sessionGen != gen)
    {
        return null;
    }
    sbyte b1 = Socks5Session.DecodeByte(r.ReadSByte());
    sbyte b2 = Socks5Session.DecodeByte(r.ReadSByte());
    sbyte b3 = Socks5Session.DecodeByte(r.ReadSByte());
    int size = ((b2 + b3 * 0x100) * 0x100) + 0x808080 + b1;
    if (size < 0)
    {
        return null;
    }
    sbyte[] data = new sbyte[size];
    byte[] raw = r.ReadBytes(size);
    if (raw == null || raw.Length != size)
    {
        return null;
    }
    Buffer.BlockCopy(raw, 0, data, 0, size);
    if (Socks5Session.useEncryption)
    {
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = Socks5Session.DecodeByte(data[i]);
        }
    }
    return new Message(a, data);
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public MessageCollector() : this(Socks5Session.sessionGen, Socks5Session.reader) {
}

public MessageCollector(int sessionGeneration, BinaryReader sessionReader) {
    this.gen = sessionGeneration;
    this.localReader = sessionReader;
}

// RVA: 0x29F560 Offset: 0x29E160 VA: 0x1029F560
private Message readMessage() {
    try
    {
    BinaryReader r = localReader;
    if (r == null || Socks5Session.sessionGen != gen)
    {
        return null;
    }
    sbyte cmd = r.ReadSByte();
    if (Socks5Session.useEncryption)
    {
        cmd = Socks5Session.DecodeByte(cmd);
    }
    if (cmd == -32 || cmd == -66 || cmd == 11 || cmd == -67 || cmd == -74 || cmd == -87 || cmd == 66 || cmd == 12)
    {
        return readMessage2(cmd);
    }
    int length;
    if (!Socks5Session.useEncryption)
    {
        byte h1 = (byte)r.ReadSByte();
        byte h2 = (byte)r.ReadSByte();
        length = (h1 << 8) | h2;
    }
    else
    {
        byte h1 = (byte)Socks5Session.DecodeByte(r.ReadSByte());
        byte h2 = (byte)Socks5Session.DecodeByte(r.ReadSByte());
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
    if (Socks5Session.useEncryption)
    {
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = Socks5Session.DecodeByte(data[i]);
        }
    }
    return new Message(cmd, data);
    }
    catch (Exception e)
    {
        UnityEngine.Debug.Log(e.StackTrace.ToString());
        return null;
    }
}
}


