// GameSocketClient — MOD X - H TEAM (ModX_Game).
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


public class GameSocketClient
{
// Fields
public static GameSocketClient instance = new GameSocketClient(); // 0x0
public static GameSocketClient instanceAlt = new GameSocketClient(); // 0x4
public int sessionId; // 0x8
public bool connected; // 0xC
public TcpClient tcpClient; // 0x10
public NetworkStream stream; // 0x14
public bool isSocketConnected; // 0x18
public bool connectThreadStarted; // 0x19
public bool disconnectPending; // 0x1A
public string host; // 0x1C
public int port; // 0x20
public Thread receiveThread; // 0x24
public Thread sendThread; // 0x28
public BlockingCollection<string> sendQueue; // 0x2C
private readonly object stateLock = new object();
private readonly StringBuilder receiveBuffer = new StringBuilder();
private bool manualDisconnected;
private long nextReconnectMs;
private int reconnectFailCount;
private volatile int connectionGen;
private const int MaxReceiveBufferLen = 16384;
private const int MaxSendQueueItems = 64;

// Methods

// RVA: 0x3E5420 Offset: 0x3E4020 VA: 0x103E5420
public void Connect(string[] a) {
    try
    {
        if (a == null || a.Length < 10)
        {
            return;
        }
        connected = a[8] == "1";
        manualDisconnected = false;
        string[] parts = a[9].Split(':');
        if (parts.Length >= 2)
        {
            host = parts[0];
            port = int.Parse(parts[1]);
        }
    }
    catch
    {
    }
}

private static string DecodeSingleHex(string hex) {
    if (string.IsNullOrEmpty(hex))
    {
        return string.Empty;
    }
    string clean = hex.Trim();
    int pairCount = clean.Length / 2;
    if (pairCount <= 0)
    {
        return string.Empty;
    }
    byte[] bytes = new byte[pairCount];
    for (int i = 0; i < pairCount; i++)
    {
        bytes[i] = Convert.ToByte(clean.Substring(i * 2, 2), 16);
    }
    return Encoding.UTF8.GetString(bytes);
}

private static string EncodeUtf8Hex(string text) {
    if (string.IsNullOrEmpty(text))
    {
        return string.Empty;
    }
    byte[] bytes = Encoding.UTF8.GetBytes(text);
    StringBuilder sb = new StringBuilder(bytes.Length * 2 + 1);
    for (int i = 0; i < bytes.Length; i++)
    {
        sb.Append(bytes[i].ToString("X2"));
    }
    return sb.ToString();
}

// RVA: 0x3E5820 Offset: 0x3E4420 VA: 0x103E5820
public string DecodeMessage(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return string.Empty;
    }
    try
    {
        lock (stateLock)
        {
            receiveBuffer.Append(a);
            if (receiveBuffer.Length > MaxReceiveBufferLen)
            {
                receiveBuffer.Clear();
                return string.Empty;
            }
            StringBuilder decodedLines = new StringBuilder();
            while (true)
            {
                string bufStr = receiveBuffer.ToString();
                int nl = bufStr.IndexOf('\n');
                if (nl < 0)
                {
                    break;
                }
                string rawLine = bufStr.Substring(0, nl).Trim();
                receiveBuffer.Remove(0, nl + 1);
                if (rawLine.Length == 0)
                {
                    continue;
                }
                try
                {
                    string line = DecodeSingleHex(rawLine);
                    if (!string.IsNullOrEmpty(line))
                    {
                        if (decodedLines.Length > 0)
                        {
                            decodedLines.Append('\n');
                        }
                        decodedLines.Append(line);
                    }
                }
                catch
                {
                }
            }
            return decodedLines.ToString();
        }
    }
    catch
    {
        return string.Empty;
    }
}

// RVA: 0x3E5590 Offset: 0x3E4190 VA: 0x103E5590
public void Disconnect() {
  if ((isSocketConnected == false) && (connected != false)) {
    manualDisconnected = false;
    DispatchMessage(host, port);
  }
  return;
}

// RVA: 0x3E4DA0 Offset: 0x3E39A0 VA: 0x103E4DA0
public void Close() {
    CloseInternal(false, 0, false);
}

private void CloseInternal(bool checkGen, int expectedGen, bool scheduleReconnect) {
    TcpClient oldClient;
    NetworkStream oldStream;
    Thread oldReceive;
    Thread oldSend;
    lock (stateLock)
    {
        if (checkGen && connectionGen != expectedGen)
        {
            return;
        }
        if (scheduleReconnect && !manualDisconnected)
        {
            nextReconnectMs = TimeUtils.GetCurrentTimeMillis() + 3000L;
        }
        connectionGen++;
        isSocketConnected = false;
        oldClient = tcpClient;
        tcpClient = null;
        oldStream = stream;
        stream = null;
        oldReceive = receiveThread;
        receiveThread = null;
        oldSend = sendThread;
        sendThread = null;
        receiveBuffer.Clear();
        ClearSendQueueLocked();
    }
    try
    {
        if (oldStream != null)
        {
            oldStream.Close();
        }
    }
    catch
    {
    }
    try
    {
        if (oldClient != null)
        {
            oldClient.Close();
        }
    }
    catch
    {
    }
    Thread current = Thread.CurrentThread;
    try
    {
        if (oldReceive != null && oldReceive != current)
        {
            oldReceive.Interrupt();
        }
    }
    catch
    {
    }
    try
    {
        if (oldSend != null && oldSend != current)
        {
            oldSend.Interrupt();
        }
    }
    catch
    {
    }
}

private void ClearSendQueueLocked() {
    if (sendQueue == null)
    {
        return;
    }
    string discarded;
    while (sendQueue.TryTake(out discarded))
    {
    }
}

private void NotifySystemMessage(string msg) {
    if (string.IsNullOrEmpty(msg))
    {
        return;
    }
    if (MainThreadDispatcher.instance != null)
    {
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            }
        });
    }
}

public void SendText(string text) {
    if (string.IsNullOrEmpty(text) || !isSocketConnected)
    {
        return;
    }
    try
    {
        BlockingCollection<string> queue = sendQueue;
        if (queue == null || queue.Count >= MaxSendQueueItems)
        {
            return;
        }
        queue.TryAdd(text);
    }
    catch
    {
    }
}

public void ReconnectTo(string targetHost, int targetPort) {
    if (string.IsNullOrEmpty(targetHost) || targetPort <= 0 || targetPort > 65535)
    {
        return;
    }
    host = targetHost;
    port = targetPort;
    connected = true;
    manualDisconnected = false;
    reconnectFailCount = 0;
    nextReconnectMs = 0;
    lock (stateLock)
    {
        if (connectThreadStarted)
        {
            return;
        }
        connectThreadStarted = true;
        disconnectPending = false;
    }
    Thread thread = new Thread(delegate()
    {
        Close();
        ConnectWorker(targetHost, targetPort, false);
    });
    thread.IsBackground = true;
    thread.Start();
}

public void TickAutoReconnect() {
    if (!connected || manualDisconnected || isSocketConnected || connectThreadStarted || disconnectPending)
    {
        return;
    }
    if (string.IsNullOrEmpty(host) || port <= 0 || port > 65535)
    {
        return;
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    if (nextReconnectMs == 0)
    {
        nextReconnectMs = now + 3000L;
        return;
    }
    if (now < nextReconnectMs)
    {
        return;
    }
    string targetHost = host;
    int targetPort = port;
    lock (stateLock)
    {
        if (isSocketConnected || connectThreadStarted || disconnectPending || manualDisconnected)
        {
            return;
        }
        connectThreadStarted = true;
    }
    Thread thread = new Thread(delegate()
    {
        ConnectWorker(targetHost, targetPort, true);
    });
    thread.IsBackground = true;
    thread.Start();
}

private void ConnectWorker(string targetHost, int targetPort, bool silent) {
    bool ok = false;
    try
    {
        TcpClient tcp = new TcpClient();
        tcp.NoDelay = true;
        IAsyncResult ar = tcp.BeginConnect(targetHost, targetPort, null, null);
        if (!ar.AsyncWaitHandle.WaitOne(3000, false))
        {
            try { tcp.Close(); } catch { }
            throw new TimeoutException();
        }
        tcp.EndConnect(ar);
        NetworkStream netStream = tcp.GetStream();
        lock (stateLock)
        {
            if (manualDisconnected)
            {
                try { netStream.Close(); } catch { }
                try { tcp.Close(); } catch { }
                return;
            }
            receiveBuffer.Clear();
            ClearSendQueueLocked();
            int myGen = ++connectionGen;
            NetworkStream myStream = netStream;
            tcpClient = tcp;
            stream = myStream;
            isSocketConnected = true;
            reconnectFailCount = 0;
            nextReconnectMs = 0;

            Thread reader = new Thread(delegate()
            {
                SocketReadLoop(myGen, myStream);
            });
            reader.IsBackground = true;
            sendThread = reader;

            Thread writer = new Thread(delegate()
            {
                SocketWriteLoop(myGen, myStream);
            });
            writer.IsBackground = true;
            receiveThread = writer;

            reader.Start();
            writer.Start();
            ok = true;
        }
    }
    catch (Exception)
    {
        ok = false;
        reconnectFailCount++;
        long backoff = 3000L * reconnectFailCount;
        if (backoff > 15000L)
        {
            backoff = 15000L;
        }
        nextReconnectMs = TimeUtils.GetCurrentTimeMillis() + backoff;
    }
    finally
    {
        connectThreadStarted = false;
        if (ok)
        {
            NotifySystemMessage("Đã Kết Nối");
        }
        else if (!silent)
        {
            NotifySystemMessage("Kết Nối Thất Bại");
        }
    }
}

private void SocketReadLoop(int myGen, NetworkStream myStream) {
    byte[] buffer = new byte[1024];
    try
    {
        while (isSocketConnected && connectionGen == myGen)
        {
            if (myStream == null)
            {
                break;
            }
            int count = myStream.Read(buffer, 0, buffer.Length);
            if (count <= 0 || connectionGen != myGen)
            {
                break;
            }
            string text = Encoding.ASCII.GetString(buffer, 0, count);
            string decoded = DecodeMessage(text);
            if (!string.IsNullOrEmpty(decoded) && AutoController.instance != null)
            {
                AutoController.instance.HandleTestConnect(this, decoded);
            }
        }
    }
    catch (Exception)
    {
    }
    finally
    {
        CloseInternal(true, myGen, true);
    }
}

private void SocketWriteLoop(int myGen, NetworkStream myStream) {
    try
    {
        while (isSocketConnected && connectionGen == myGen)
        {
            string line;
            if (sendQueue == null || !sendQueue.TryTake(out line, 500))
            {
                continue;
            }
            if (!isSocketConnected || connectionGen != myGen || string.IsNullOrEmpty(line))
            {
                continue;
            }
            if (myStream == null)
            {
                break;
            }
            string hex = EncodeUtf8Hex(line);
            if (string.IsNullOrEmpty(hex))
            {
                continue;
            }
            byte[] payload = Encoding.ASCII.GetBytes(hex + "\n");
            myStream.Write(payload, 0, payload.Length);
        }
    }
    catch (Exception)
    {
        CloseInternal(true, myGen, false);
    }
}

// RVA: 0x3E5650 Offset: 0x3E4250 VA: 0x103E5650
public void DispatchMessage(string a, int b) {
    if (string.IsNullOrEmpty(a) || b <= 0 || b > 65535)
    {
        return;
    }
    if (connectThreadStarted || disconnectPending)
    {
        return;
    }
    if (!isSocketConnected)
    {
        host = a;
        port = b;
        manualDisconnected = false;
        lock (stateLock)
        {
            if (connectThreadStarted || disconnectPending || isSocketConnected)
            {
                return;
            }
            connectThreadStarted = true;
        }
        Thread thread = new Thread(delegate()
        {
            ConnectWorker(a, b, false);
        });
        thread.IsBackground = true;
        thread.Start();
        return;
    }
    if (isSocketConnected && !connectThreadStarted && !disconnectPending)
    {
        manualDisconnected = true;
        disconnectPending = true;
        TimeUtils.RunActionDelayed(new Action(ReceiveLoop));
    }
    if (GameScr.ds_hvx != null)
    {
        GameScr.ds_hvx.HandleSystemMessage("Đã Ngắt Kết Nối", 0);
    }
}

// RVA: 0x3E51E0 Offset: 0x3E3DE0 VA: 0x103E51E0
public GameSocketClient() {
    host = "127.0.0.1";
    port = 20177;
    sendQueue = new BlockingCollection<string>(new ConcurrentQueue<string>());
}

[CompilerGenerated]
// RVA: 0x3E5900 Offset: 0x3E4500 VA: 0x103E5900
private void ReceiveLoop() {
    try
    {
        Close();
    }
    finally
    {
        disconnectPending = false;
    }
}

// RVA: 0x3E55C0 Offset: 0x3E41C0 VA: 0x103E55C0
public void OnDisconnected() {
  manualDisconnected = false;
  DispatchMessage(host, port);
  return;
}

// RVA: 0x3E52B0 Offset: 0x3E3EB0 VA: 0x103E52B0
public void Start(string[] a) {
    try
    {
        if (a == null || a.Length < 8)
        {
            return;
        }
        connected = a[6] == "1";
        manualDisconnected = false;
        string[] parts = a[7].Split(':');
        if (parts.Length >= 2)
        {
            host = parts[0];
            port = int.Parse(parts[1]);
        }
    }
    catch
    {
    }
}

// RVA: 0x3E55E0 Offset: 0x3E41E0 VA: 0x103E55E0
public void WaitLoop() {
    manualDisconnected = true;
    if (isSocketConnected && !connectThreadStarted && !disconnectPending)
    {
        disconnectPending = true;
        TimeUtils.RunActionDelayed(new Action(ReceiveLoop));
    }
}

// RVA: 0x3E5150 Offset: 0x3E3D50 VA: 0x103E5150
static GameSocketClient() { }
}


