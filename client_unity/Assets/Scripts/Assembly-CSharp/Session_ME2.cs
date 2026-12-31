// GameSession — MOD X - H TEAM (ModX_Game).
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


public class Session_ME2 : IMessageListener70 // TypeDefIndex
{
// Fields
protected static Session_ME2 instance = new Session_ME2(); // 0x0
private static NetworkStream dataStream; // 0x4
public static BinaryReader dis; // 0x8
private static BinaryWriter dos; // 0xC
public static IMessageListener messageHandler; // 0x10
public static bool isMainSession = true; // 0x14
public static TcpClient sc; // 0x18
public static bool connected; // 0x1C
public static bool connecting; // 0x1D
private static MessageSendBuffer sender = new MessageSendBuffer(); // 0x20
public static Thread initThread; // 0x24
public static Thread collectorThread; // 0x28
public static Thread thread_nbx; // 0x2C
public static int sendByteCount; // 0x30
public static int recvByteCount; // 0x34
public static bool getKeyComplete; // 0x38
public static sbyte[] sessionKey = null; // 0x3C
private static sbyte curR; // 0x40
private static sbyte curW; // 0x41
public static int timeConnected; // 0x44
public static string strRecvByteCount = string.Empty; // 0x48
public static bool isCancel; // 0x4C
private string host; // 0x8
private int port; // 0xC
private long timeWaitConnect; // 0x10
public static MyVector recieveMsg = new MyVector(); // 0x50
private static readonly object writeLock = new object();
public static volatile int sessionGen;

internal static bool SetSessionKey(sbyte[] key, int expectedGen) {
    lock (writeLock)
    {
        if (sessionGen != expectedGen || !connected || key == null || key.Length == 0)
        {
            return false;
        }
        sessionKey = key;
        getKeyComplete = true;
        return true;
    }
}

// Methods

// RVA: 0x2A2250 Offset: 0x2A0E50 VA: 0x102A2250
public static void SendMessage(Message a) {
    if (Thread.CurrentThread.Name == Main.mainThreadName)
    {
        if (messageHandler != null)
        {
            messageHandler.createMap(a);
        }
    }
    else
    {
        lock (recieveMsg)
        {
            recieveMsg.Add(a);
        }
    }
}

// RVA: 0x2A16A0 Offset: 0x2A02A0 VA: 0x102A16A0
private void clearSendingMessage() {
    int myGen = sessionGen;
    isCancel = false;
    connecting = true;
    Thread.CurrentThread.Priority = System.Threading.ThreadPriority.Highest;
    connected = true;
    try
    {
        doConnect(host, port);
    }
    catch (Exception)
    {
        FreshDnsResolver.Invalidate(host);
        if (sessionGen != myGen)
        {
            return;
        }
        close();
        if (messageHandler == null)
        {
            return;
        }
        messageHandler.SetOnline(isMainSession);
        return;
    }
    if (sessionGen == myGen && messageHandler != null)
    {
        messageHandler.SetActive(isMainSession);
    }
}

// RVA: 0x2A20B0 Offset: 0x2A0CB0 VA: 0x102A20B0
public static sbyte EncodeByte(sbyte a) {
    sbyte[] keyArr = sessionKey;
    if (keyArr == null || keyArr.Length == 0)
    {
        return a;
    }
    sbyte cursor = curR;
    curR = (sbyte)(cursor + 1);
    byte keyByte = (byte)keyArr[(int)cursor % keyArr.Length];
    if (keyArr.Length <= curR)
    {
        curR = (sbyte)(curR % keyArr.Length);
    }
    return (sbyte)(a ^ keyByte);
}

// RVA: 0x2A13E0 Offset: 0x29FFE0 VA: 0x102A13E0 Slot: 4
public void SendMessageQueued(Message a) {
    if (a == null)
    {
        return;
    }
    mSystem.println("SEND MSG: " + a.command);
    sender.Enqueue(a);
}

// RVA: 0x2A10B0 Offset: 0x29FCB0 VA: 0x102A10B0 Slot: 5
public bool isConnected() {
    if (connected && sc != null)
    {
        return dis != null;
    }
    return false;
}

// RVA: 0x2A2340 Offset: 0x2A0F40 VA: 0x102A2340
public static void processReceivedMessages() {
    int processed = 0;
    const int MaxMessagesPerFrame = 48;
    while (processed < MaxMessagesPerFrame)
    {
        Message msg;
        lock (recieveMsg)
        {
            if (recieveMsg.Size() < 1)
            {
                return;
            }
            msg = (Message)recieveMsg.Get(0);
            recieveMsg.RemoveAt(0);
        }
        if (msg == null)
        {
            return;
        }
        processed++;
        if (messageHandler != null)
        {
            messageHandler.createMap(msg);
        }
    }
}

// RVA: 0x2A1570 Offset: 0x2A0170 VA: 0x102A1570
public void NetworkInit() {
    lock (sender.messages)
    {
        sender.messages.Clear();
    }
}

// RVA: 0x2A18A0 Offset: 0x2A04A0 VA: 0x102A18A0
public void doConnect(string a, int b) {
    int myGen = sessionGen;
    TcpClient localSc = null;
    AutoController ac = AutoController.instance;
    ProxyInfo proxy = ac != null ? ac.jw_joj : null;
    if (proxy != null && proxy.isConfigured && !proxy.isValid)
    {
        throw new IOException("Proxy không hợp lệ (fail-closed Session_ME2)");
    }
    bool useProxy = proxy != null && proxy.isValid &&
        (string.Equals(proxy.name, "http", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(proxy.name, "socks5", StringComparison.OrdinalIgnoreCase));
    if (useProxy)
    {
        localSc = new TcpClient();
        localSc.NoDelay = true;
        string target = FreshDnsResolver.ResolveTargetForProxy(a);
        string pErr;
        bool ok = ProxyTunnelHelper.ConnectViaProxy(localSc, proxy, target, b, out pErr);
        bool rejected = !string.IsNullOrEmpty(pErr) && (pErr.Contains("từ chối") || pErr.Contains("REP="));
        if (!ok && rejected && !string.Equals(target, a, StringComparison.OrdinalIgnoreCase))
        {
            FreshDnsResolver.Invalidate(a);
            try { localSc.Close(); } catch { }
            localSc = new TcpClient();
            localSc.NoDelay = true;
            ok = ProxyTunnelHelper.ConnectViaProxy(localSc, proxy, a, b, out pErr);
        }
        if (!ok)
        {
            FreshDnsResolver.Invalidate(a);
            try { localSc.Close(); } catch { }
            throw new IOException("Session_ME2 Proxy failed: " + pErr);
        }
        ServerDirectoryHelper.EnableTcpKeepAlive(localSc);
    }
    else
    {
        localSc = MobileTcpConnector.Connect(a, b);
    }
    NetworkStream localStream = localSc.GetStream();
    BinaryReader localDis = new BinaryReader(localStream, new UTF8Encoding());
    BinaryWriter localDos = new BinaryWriter(localStream, new UTF8Encoding());
    lock (writeLock)
    {
        if (sessionGen != myGen || !connected)
        {
            try { localDos.Close(); } catch { }
            try { localDis.Close(); } catch { }
            try { localStream.Close(); } catch { }
            try { localSc.Close(); } catch { }
            return;
        }
        sc = localSc;
        dataStream = localStream;
        dis = localDis;
        dos = localDos;
        sessionKey = null;
        curR = 0;
        curW = 0;
        getKeyComplete = false;
    }
    thread_nbx = new Thread(new ThreadStart(sender.FlushAll));
    thread_nbx.IsBackground = true;
    thread_nbx.Start();
    SessionMessageReader msgReader = new SessionMessageReader(myGen, localDis);
    mSystem.println("new -----");
    collectorThread = new Thread(new ThreadStart(msgReader.RunReceiveLoop));
    collectorThread.IsBackground = true;
    collectorThread.Start();
    timeConnected = Environment.TickCount;
    connecting = false;
    doSendMessage(new Message(-27));
}

// RVA: 0x2A24B0 Offset: 0x2A10B0 VA: 0x102A24B0
public static void closeConnection() {
    TcpClient oldSc = null;
    NetworkStream oldStream = null;
    BinaryReader oldDis = null;
    try
    {
    lock (writeLock)
    {
        sessionGen = sessionGen + 1;
        sessionKey = null;
        curR = 0;
        curW = 0;
        connected = false;
        connecting = false;
        getKeyComplete = false;
        try
        {
            if (dos != null)
            {
                dos.Close();
            }
        }
        catch { }
        dos = null;
        oldSc = sc;
        sc = null;
        oldStream = dataStream;
        dataStream = null;
        oldDis = dis;
        dis = null;
    }
    try
    {
        if (oldSc != null)
        {
            oldSc.Close();
        }
    }
    catch { }
    try
    {
        if (oldStream != null)
        {
            oldStream.Close();
        }
    }
    catch { }
    try
    {
        if (oldDis != null)
        {
            oldDis.Close();
        }
    }
    catch { }
    try
    {
        if (recieveMsg != null)
        {
            lock (recieveMsg)
            {
                recieveMsg.removeAllElements();
            }
        }
    }
    catch { }
    try
    {
        if (sender != null && sender.messages != null)
        {
            lock (sender.messages)
            {
                sender.messages.Clear();
            }
        }
    }
    catch { }
    thread_nbx = null;
    collectorThread = null;
    }
    catch (Exception)
    {
    }
}

// RVA: 0x27CA80 Offset: 0x27B680 VA: 0x1027CA80
public static int getTickCount() {
  // IL2CPP GetTime thunk (VA 0x1027CA80) = Environment.TickCount; the
  // transpiled stub returned 0, so every disconnect epilogue took the
  // wrong (SetOnline) branch.
  return Environment.TickCount;
}

// RVA: 0x2A15F0 Offset: 0x2A01F0 VA: 0x102A15F0
public static Session_ME2 GetInstance() {
    if (instance == null)
    {
        instance = new Session_ME2();
    }
    return instance;
}

// RVA: 0x2A1C00 Offset: 0x2A0800 VA: 0x102A1C00
public static void doSendMessage(Message a) {
    if (a == null)
    {
        return;
    }
    lock (writeLock)
    {
        if (dos == null || !connected)
        {
            return;
        }
        try
        {
            sbyte[] data = a.ToByteArray();
            if (!getKeyComplete)
            {
                dos.Write((byte)a.command);
            }
            else
            {
                dos.Write((byte)readKey(a.command));
            }
            if (data == null)
            {
                if (!getKeyComplete)
                {
                    dos.Write((short)0);
                }
                else
                {
                    dos.Write((byte)readKey(0));
                    dos.Write((byte)readKey(0));
                }
                sendByteCount = sendByteCount + 5;
            }
            else
            {
                if (!getKeyComplete)
                {
                    dos.Write((short)data.Length);
                }
                else
                {
                    dos.Write((byte)readKey((sbyte)(data.Length >> 8)));
                    dos.Write((byte)readKey((sbyte)(data.Length & 0xff)));
                }
                if (getKeyComplete)
                {
                    for (int i = 0; i < data.Length; i++)
                    {
                        dos.Write((byte)readKey(data[i]));
                    }
                }
                sendByteCount = sendByteCount + data.Length + 5;
            }
            dos.Flush();
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.Log(ex.StackTrace);
        }
    }
}

// RVA: 0x2A2180 Offset: 0x2A0D80 VA: 0x102A2180
public static sbyte readKey(sbyte a) {
    sbyte[] keyArr = sessionKey;
    if (keyArr == null || keyArr.Length == 0)
    {
        return a;
    }
    sbyte cursor = curW;
    curW = (sbyte)(cursor + 1);
    byte keyByte = (byte)keyArr[(int)cursor % keyArr.Length];
    if (keyArr.Length <= curW)
    {
        curW = (sbyte)(curW % keyArr.Length);
    }
    return (sbyte)(a ^ keyByte);
}

// RVA: 0x2A1530 Offset: 0x2A0130 VA: 0x102A1530 Slot: 6
public void close() {
  Session_ME2.closeConnection();
  return;
}

// RVA: 0x2A0F30 Offset: 0x29FB30 VA: 0x102A0F30
static Session_ME2() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public Session_ME2() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x2A1140 Offset: 0x29FD40 VA: 0x102A1140 Slot: 7
public void SetMessageHandler(IMessageListener a) {
  Session_ME2.messageHandler = a;
  return;
}

// RVA: 0x2A11A0 Offset: 0x29FDA0 VA: 0x102A11A0 Slot: 8
public void connect(string a, int b) {
    if (!connected && !connecting)
    {
        long now = mSystem.CurrentTimeMillis();
        if (timeWaitConnect <= now)
        {
            timeWaitConnect = mSystem.CurrentTimeMillis() + 50;
            host = a;
            port = b;
            getKeyComplete = false;
            close();
            lock (writeLock)
            {
                sessionGen = sessionGen + 1;
            }
            UnityEngine.Debug.Log("connecting...!");
            UnityEngine.Debug.Log("host: " + a);
            UnityEngine.Debug.Log("port: " + b.ToString());
            initThread = new Thread(new ThreadStart(clearSendingMessage));
            initThread.IsBackground = true;
            initThread.Start();
        }
    }
}
}


