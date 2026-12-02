// Socks5Session — MOD X - H TEAM (ModX_Game).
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


public class Socks5Session : IMessageListener70 // TypeDefIndex
{
// Fields
protected static Socks5Session instance = new Socks5Session(); // 0x0
private static NetworkStream networkStream; // 0x4
public static BinaryReader reader; // 0x8
private static BinaryWriter writer; // 0xC
public static IMessageListener messageHandler; // 0x10
public static bool isConnected = true; // 0x14
public static TcpClient tcpClient; // 0x18
public static bool isRunning; // 0x1C
public static bool isConnecting; // 0x1D
private static MessageQueue socks5Proxy; // 0x20
public static Thread receiveThread; // 0x24
public static Thread sendThread; // 0x28
public static Thread thread_nas; // 0x2C
public static Thread thread_nat; // 0x30
public static bool useEncryption; // 0x34
public static sbyte[] sessionKey = null; // 0x38
private static sbyte writeKeyCursor; // 0x3C
private static sbyte readKeyCursor; // 0x3D
public static int connectTick; // 0x40
public static bool isSessionReady; // 0x44
private string host; // 0x8
private int port; // 0xC
private long nextConnectTime; // 0x10
public static long loopTick; // 0x48
public static ConcurrentQueue<Message> sendQueue = new ConcurrentQueue<Message>(); // 0x50
public static ConcurrentQueue<Message> receiveQueue = new ConcurrentQueue<Message>(); // 0x54
public static ConcurrentQueue<int> intQueue_nbg = new ConcurrentQueue<int>(); // 0x58
public static ConcurrentQueue<int> intQueue_nbh = new ConcurrentQueue<int>(); // 0x5C
public static ConcurrentQueue<SpriteData> ciQueue_nbi = new ConcurrentQueue<SpriteData>(); // 0x60
public static ConcurrentQueue<string> stringQueue_nbj = new ConcurrentQueue<string>(); // 0x64
private static readonly object writeLock = new object();
public static volatile int sessionGen;

internal static bool SetSessionKey(sbyte[] key, int expectedGen) {
    lock (writeLock)
    {
        if (sessionGen != expectedGen || !isRunning || key == null || key.Length == 0)
        {
            return false;
        }
        sessionKey = key;
        useEncryption = true;
        return true;
    }
}

// Methods

// RVA: 0x2797E0 Offset: 0x2783E0 VA: 0x102797E0 Slot: 5
public void Connect(string a, int b) {
    if (!isRunning && !isConnecting)
    {
        if (nextConnectTime <= mSystem.CurrentTimeMillis())
        {
            nextConnectTime = mSystem.CurrentTimeMillis() + 50;
            if (isConnected)
            {
                ServerListScreen.testConnect = -1;
            }
            host = a;
            port = b;
            useEncryption = false;
            Close();
            lock (writeLock)
            {
                sessionGen = sessionGen + 1;
            }
            receiveThread = new Thread(new ThreadStart(connectWorker));
            receiveThread.IsBackground = true;
            receiveThread.Start();
            return;
        }
        UnityEngine.Debug.Log(">>>>chặn việc nó kết nối 2 3 lần liên tục");
        return;
    }
    UnityEngine.Debug.Log(">>>return connect ...!" + isRunning.ToString() + "  ::  " + isConnecting.ToString());
}

// RVA: 0x279BA0 Offset: 0x2787A0 VA: 0x10279BA0
public static Socks5Session GetInstance() {
    if (instance == null)
    {
        instance = new Socks5Session();
    }
    return instance;
}

// RVA: 0x27B010 Offset: 0x279C10 VA: 0x1027B010
public static void WriteMessage(Message a) {
    if (a == null)
    {
        return;
    }
    lock (writeLock)
    {
        if (writer == null || !isRunning)
        {
            return;
        }
        sbyte[] data = null;
        try
        {
            data = a.ToByteArray();
            if (!useEncryption)
            {
                writer.Write(a.command);
            }
            else
            {
                writer.Write(EncodeByte(a.command));
            }
            if (data == null)
            {
                if (!useEncryption)
                {
                    writer.Write((ushort)0);
                }
                else
                {
                    writer.Write(EncodeByte(0));
                    writer.Write(EncodeByte(0));
                }
            }
            else
            {
                if (!useEncryption)
                {
                    writer.Write((ushort)data.Length);
                }
                else
                {
                    writer.Write(EncodeByte((sbyte)(data.Length >> 8)));
                    writer.Write(EncodeByte((sbyte)(data.Length & 0xff)));
                    for (int i = 0; i < data.Length; i++)
                    {
                        writer.Write(EncodeByte(data[i]));
                    }
                }
            }
            writer.Flush();
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.Log(ex.StackTrace);
        }
    }
}

// RVA: 0x279B00 Offset: 0x278700 VA: 0x10279B00 Slot: 4
public void SendMessageQueued(Message a) {
    MessageQueue mq = socks5Proxy;
    if (mq != null && a != null)
    {
        mq.Enqueue(a);
    }
}


// RVA: 0x27BD60 Offset: 0x27A960 VA: 0x1027BD60
public static void SendLoop() {
    while (true)
    {
        Message msg;
        if (!sendQueue.TryDequeue(out msg))
        {
            try
            {
                // Binary (SendLoop 0x1027BD60, inlined idle branch 0x1027BEDD): gI() is
                // called at every use (x5, no handler local, no casts); the timestamp
                // is taken once, after the messWait check, and reused for the store.
                if (Controller.gI().messWait != null)
                {
                    long now = TimeUtils.GetCurrentTimeMillis();
                    if (now - Controller.gI().lastWaitCheckTime > 1000)
                    {
                        Controller.gI().waitRetryCount++;
                        if (Controller.gI().waitRetryCount > 9)
                        {
                            Service.GetInstance().requestItemInfo(TileMap.zoneID, -1);
                            return;
                        }
                        Controller.gI().lastWaitCheckTime = now;
                        Service.GetInstance().getArchivemnt(TileMap.mapID);
                    }
                }
            }
            catch
            {
            }
            return;
        }
        try
        {
            if (messageHandler != null)
            {
                messageHandler.createMap(msg);
            }
        }
        catch
        {
            // Binary (0x1027BD60): on a createMap exception the idle branch runs once and SendLoop returns for this tick; no Debug.Log in SendLoop.
            try
            {
                // Binary (SendLoop 0x1027BD60, inlined idle branch 0x1027BEDD): gI() is
                // called at every use (x5, no handler local, no casts); the timestamp
                // is taken once, after the messWait check, and reused for the store.
                if (Controller.gI().messWait != null)
                {
                    long now = TimeUtils.GetCurrentTimeMillis();
                    if (now - Controller.gI().lastWaitCheckTime > 1000)
                    {
                        Controller.gI().waitRetryCount++;
                        if (Controller.gI().waitRetryCount > 9)
                        {
                            Service.GetInstance().requestItemInfo(TileMap.zoneID, -1);
                            return;
                        }
                        Controller.gI().lastWaitCheckTime = now;
                        Service.GetInstance().getArchivemnt(TileMap.mapID);
                    }
                }
            }
            catch
            {
            }
            return;
        }
    }
}

// RVA: 0x279C50 Offset: 0x278850 VA: 0x10279C50
private void connectWorker() {
    int myGen = sessionGen;
  Socks5Session.isSessionReady = 0 != 0;
  Socks5Session.isConnecting = 1 != 0;
  Socks5Session.isRunning = 1 != 0;
  try
  {
    ConnectTo(host, port);
    if (sessionGen == myGen && Socks5Session.messageHandler != null)
    {
      Socks5Session.messageHandler.SetActive(Socks5Session.isConnected);
    }
  }
  catch (Exception)
  {
    if (sessionGen != myGen)
    {
      return;
    }
    Close();
    if (Socks5Session.messageHandler == null)
    {
      return;
    }
    Socks5Session.messageHandler.SetOnline(Socks5Session.isConnected);
  }
}

// RVA: 0x27DF50 Offset: 0x27CB50 VA: 0x1027DF50
public static bool isInterceptedCommand(int a) {
  if (((a != -0x43) && (a != -0x42)) && (a != 0x42)) {
    return a == -0x6e;
  }
  return true;
}

// RVA: 0x2794D0 Offset: 0x2780D0 VA: 0x102794D0
static Socks5Session() { }

// RVA: 0x27CAA0 Offset: 0x27B6A0 VA: 0x1027CAA0
public void sessionLoop() {
    int myGen = sessionGen;
    while (true)
    {
        if (!isRunning || sessionGen != myGen)
        {
            return;
        }
        loopTick++;
        Message msg;
        // Binary (sessionLoop VA 0x1027CAA0, FuncInfo 0x10A707E8): outermost
        // try E11 (range states 0-22, bare filter 0x1027DDCE -> handler
        // 0x1027DE06, silent, resume loop top 0x1027CC20). The isRunning
        // check + loopTick++ above run in state -1, outside every try —
        // a throw there still unwinds out of sessionLoop, as in the binary.
        try
        {
            // Binary E2 (range states 1-5): outer bare try over the receive
            // drain. Filter 0x1027D2F3 (bare token 0x10AC10E0) -> handler
            // 0x1027D32B: silent, resume at the intQueue drain head.
            try
            {
                while (receiveQueue.TryDequeue(out msg))
                {
                    // Binary E1 (range states 2-4): per-message body.
                    // Filter 0x1027D27E (Exception) -> handler 0x1027D2B6:
                    // Debug.LogException(ex), resume at the loop head.
                    try
                    {
                        if (msg.command == -0x43)
                        {
                            NeSendClosure item = new NeSendClosure();
                            item.length_mzo = msg.reader().ReadInt();
                            item.payload = NinjaUtil.SerializeMessage(msg);
                            if (item.payload != null)
                            {
                                MainThreadDispatcher.instance.Enqueue(new Action(item.Run));
                                StorageUtil.WriteSBytes(mGraphics.zoomLevel.ToString() + "Small" + item.length_mzo.ToString(), item.payload);
                            }
                        }
                        else if (msg.command == -0x42)
                        {
                            LoadEffectClosure item = new LoadEffectClosure();
                            item.effectId = msg.reader().ReadShort();
                            item.sbyteArray_mzv = NinjaUtil.SerializeMessage(msg);
                            item.loadMode = msg.reader().readSByte();
                            item.sbyteArray_mzw = NinjaUtil.SerializeMessage(msg);
                            if (item.sbyteArray_mzw != null)
                            {
                                MainThreadDispatcher.instance.Enqueue(new Action(item.loadEffectData));
                                // Binary E0 (range state 3 only): the save
                                // tail is its own nested try. State 3 is set
                                // at 0x1027CF31, right after the Enqueue call
                                // (0x1027CF24); the save runs 0x1027CF31-
                                // 0x1027D094. Filter 0x1027D099 (Exception) ->
                                // handler 0x1027D0D1: Debug.Log(ex), resume
                                // at the loop head (re-dequeue).
                                try
                                {
                                    string name = mGraphics.zoomLevel.ToString() + "eff_" + item.effectId.ToString();
                                    DataOutputStream pw = new DataOutputStream(1000000);
                                    pw.WriteInt(item.loadMode);
                                    pw.WriteInt3(item.sbyteArray_mzv.Length);
                                    for (int i = 0; i < item.sbyteArray_mzv.Length; i++)
                                    {
                                        pw.WriteInt(item.sbyteArray_mzv[i]);
                                    }
                                    pw.WriteInt3(item.sbyteArray_mzw.Length);
                                    for (int i = 0; i < item.sbyteArray_mzw.Length; i++)
                                    {
                                        pw.WriteInt(item.sbyteArray_mzw[i]);
                                    }
                                    StorageUtil.WriteSBytes(name, pw.ToBytes());
                                    pw.close();
                                }
                                catch (Exception ex)
                                {
                                    UnityEngine.Debug.Log(ex);
                                }
                            }
                        }
                        else if (msg.command == 0x42)
                        {
                            NeConnectClosure item = new NeConnectClosure();
                            item.host_mzr = msg.reader().ReadStringAlt();
                            item.command_mzs = (sbyte)msg.reader().ReadByteAlt();
                            item.payload = NinjaUtil.SerializeMessage(msg);
                            if (item.payload != null)
                            {
                                MainThreadDispatcher.instance.Enqueue(new Action(item.Run));
                                ImgByName.Load(item.host_mzr, item.command_mzs, item.payload);
                            }
                        }
                        else
                        {
                            messageHandler.createMap(msg);
                        }
                    }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogException(ex);
                    }
                }
            }
            catch
            {
                // Binary E2 (see above): a throw from TryDequeue / the
                // drain head is swallowed silently and this iteration moves
                // on to the intQueue drain. A bare catch on this OUTER try
                // is legal C# (CS1017 only forbids a bare catch AFTER a
                // catch (Exception) on the SAME try).
            }
            // Binary E4 (range states 7-9): outer bare try over the intQueue
            // drain. Filter 0x1027D5F7 (bare) -> handler 0x1027D632: silent,
            // resume at the stringQueue drain head.
            try
            {
                while (true)
                {
                    ImageLoadClosure item = new ImageLoadClosure();
                    if (!intQueue_nbg.TryDequeue(out item.imageIndex))
                    {
                        break;
                    }
                    // Binary E3 (range state 8 only): the body.
                    // Filter 0x1027D57F (Exception) -> handler 0x1027D5BA:
                    // Debug.LogException(ex), resume at the intQueue head.
                    try
                    {
                        string name = mGraphics.zoomLevel.ToString() + "Small" + item.imageIndex.ToString();
                        item.sbyteArray_mzy = StorageUtil.ReadSBytes(name);
                        if (item.sbyteArray_mzy == null)
                        {
                            intQueue_nbh.Enqueue(item.imageIndex);
                            continue;
                        }
                        if (SmallImage.sbyteArray_nfg != null && item.imageIndex >= 0 && item.imageIndex < SmallImage.sbyteArray_nfg.Length && item.sbyteArray_mzy.Length % 0x7f != (int)SmallImage.sbyteArray_nfg[item.imageIndex])
                        {
                            intQueue_nbh.Enqueue(item.imageIndex);
                            continue;
                        }
                        MainThreadDispatcher.instance.Enqueue(new Action(item.applyLoadedImage));
                    }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogException(ex);
                    }
                }
            }
            catch
            {
                // Binary E4 (see above): silent, resume at the stringQueue
                // drain head.
            }
            // Binary E6 (range states 11-13): outer bare try over the
            // stringQueue drain. Filter 0x1027D873 (bare) -> handler
            // 0x1027D8AE: silent, resume at the ciQueue drain head.
            try
            {
                while (true)
                {
                    ImageDownloadClosure item = new ImageDownloadClosure();
                    if (!stringQueue_nbj.TryDequeue(out item.imageName))
                    {
                        break;
                    }
                    // Binary E5 (range state 12 only): the body.
                    // Filter 0x1027D7FB (Exception) -> handler 0x1027D836:
                    // Debug.LogException(ex), resume at the stringQueue head.
                    try
                    {
                        string name = mGraphics.zoomLevel.ToString() + "ImgByName_" + item.imageName;
                        sbyte[] data = StorageUtil.ReadSBytes(name);
                        if (data == null || data.Length < 1)
                        {
                            ((Service)(object)Service.GetInstance()).searchClan(item.imageName);
                        }
                        else
                        {
                            item.imageKind = data[0];
                            item.sbyteArray_naa = new sbyte[data.Length - 1];
                            for (int i = 0; i < item.sbyteArray_naa.Length; i++)
                            {
                                item.sbyteArray_naa[i] = data[i + 1];
                            }
                            MainThreadDispatcher.instance.Enqueue(new Action(item.setImageFromBytes));
                        }
                    }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogException(ex);
                    }
                }
            }
            catch
            {
                // Binary E6 (see above): silent, resume at the ciQueue
                // drain head.
            }
            // Binary E9 (range states 15-19): outer bare try over the ciQueue
            // drain. Filter 0x1027DC7A (bare) -> handler 0x1027DCB5: silent,
            // resume at the icon-request block.
            try
            {
                while (true)
                {
                    SpriteDataLoadClosure item = new SpriteDataLoadClosure();
                    if (!ciQueue_nbi.TryDequeue(out item.ci_nac))
                    {
                        break;
                    }
                    // Binary E8 (range states 16-18): the body head — part
                    // mapping + string build. State 0x10 is set at
                    // 0x1027D928. Filter 0x1027DC02 (Exception) -> handler
                    // 0x1027DC3D: Debug.Log(ex), resume at the ciQueue head.
                    try
                    {
                        uint raw = (uint)item.ci_nac.id;
                        int part = (int)(raw & 0xffff);
                        if ((ushort)((short)raw - 0x2a) < 5)
                        {
                            part = 0x6a;
                        }
                        string[] parts = new string[5];
                        parts[0] = "/x";
                        parts[1] = mGraphics.zoomLevel.ToString();
                        parts[2] = "/effectdata/";
                        parts[3] = ((short)part).ToString();
                        parts[4] = "/data";
                        string.Concat(parts);
                        // Binary E7 (range state 17 only): the ReadSBytes
                        // tail. State 0x11 is set at 0x1027DA63, right after
                        // String.Concat (0x1027DA56); the tail runs
                        // 0x1027DA63-0x1027DB96. Filter 0x1027DB9B
                        // (Exception) -> handler 0x1027DBD6: NO log —
                        // re-request the effect data from the server
                        // (getEffData 0x10270940, called at 0x1027DBF5 with
                        // the MAPPED part id from [ebp-0x2c]) and resume the
                        // ciQueue drain. REQUIRED (not cosmetic): without
                        // this, a failed effect-data load is dropped forever
                        // and the effect never renders.
                        try
                        {
                            string name = mGraphics.zoomLevel.ToString() + "eff_" + ((short)part).ToString();
                            DataInputStream pr = new DataInputStream(StorageUtil.ReadSBytes(name));
                            item.loadMode = pr.readByte();
                            item.sbyteArray_nae = NinjaUtil.SerializeReader(pr.r);
                            item.sbyteArray_naf = NinjaUtil.SerializeReader(pr.r);
                            MainThreadDispatcher.instance.Enqueue(new Action(item.loadSpriteData));
                        }
                        catch (Exception)
                        {
                            ((Service)(object)Service.GetInstance()).getEffData((short)part);
                        }
                    }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.Log(ex);
                    }
                }
            }
            catch
            {
                // Binary E9 (see above): silent, resume at the icon
                // block.
            }
            // Binary E10 (range state 21 only): unchanged from round 22.
            // Filter 0x1027DD87 (bare) -> handler 0x1027DDC2: silent,
            // resume at Thread.Sleep(5).
            try
            {
                int req;
                if (loopTick % 0x14 == 0 && intQueue_nbh.TryDequeue(out req))
                {
                    ((Service)(object)Service.GetInstance()).requestIcon(req);
                }
            }
            catch
            {
            }
            // No narrow try around Thread.Sleep(5): the binary has none.
            // Sleep runs in state 0 (set at 0x1027DD6B, called at
            // 0x1027DD73) and is covered only by the E11 outer bare try;
            // a Sleep throw is swallowed silently and the loop iterates.
            Thread.Sleep(5);
        }
        catch
        {
            // Binary E11 (see above): silent, resume at the loop top
            // (0x1027CC20).
        }
    }
}
// RVA: 0x27CA80 Offset: 0x27B680 VA: 0x1027CA80
public static int getSessionTick() {
  // IL2CPP GetTime thunk (VA 0x1027CA80) = Environment.TickCount; the
  // transpiled stub returned 0, so every disconnect epilogue took the
  // wrong (SetOnline) branch.
  return Environment.TickCount;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public Socks5Session() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x27CA90 Offset: 0x27B690 VA: 0x1027CA90
public bool isReady() {
  return true;
}

// RVA: 0x27B590 Offset: 0x27A190 VA: 0x1027B590
public static sbyte EncodeByte(sbyte a) {
    sbyte[] keyArr = sessionKey;
    if (keyArr == null || keyArr.Length == 0)
    {
        return a;
    }
    sbyte cursor = readKeyCursor;
    readKeyCursor = (sbyte)(cursor + 1);
    sbyte key = keyArr[(int)cursor % keyArr.Length];
    if (keyArr.Length <= (int)readKeyCursor)
    {
        readKeyCursor = (sbyte)((int)readKeyCursor % keyArr.Length);
    }
    return (sbyte)(a ^ key);
}

// RVA: 0x279B60 Offset: 0x278760 VA: 0x10279B60 Slot: 6
public void Close() {
  Socks5Session.closeSession();
  return;
}

// RVA: 0x279780 Offset: 0x278380 VA: 0x10279780 Slot: 7
public void SetMessageHandler(IMessageListener a) {
  Socks5Session.messageHandler = a;
  return;
}

// RVA: 0x2796F0 Offset: 0x2782F0 VA: 0x102796F0 Slot: 8
public bool IsConnected() {
    return isRunning && tcpClient != null && reader != null;
}

// RVA: 0x27B4C0 Offset: 0x27A0C0 VA: 0x1027B4C0
public static sbyte DecodeByte(sbyte a) {
    sbyte[] keyArr = sessionKey;
    if (keyArr == null || keyArr.Length == 0)
    {
        return a;
    }
    sbyte cursor = writeKeyCursor;
    writeKeyCursor = (sbyte)(cursor + 1);
    sbyte key = keyArr[(int)cursor % keyArr.Length];
    if (keyArr.Length <= (int)writeKeyCursor)
    {
        writeKeyCursor = (sbyte)((int)writeKeyCursor % keyArr.Length);
    }
    return (sbyte)(a ^ key);
}

// RVA: 0x27B660 Offset: 0x27A260 VA: 0x1027B660
public static void QueueSendMessage(Message a) {
    try
    {
    if (a.command == -0x4f)
    {
        try
        {
            int v = a.reader().ReadInt();
            if (Char.GetChar().cID == v && PingMonitor.instance != null)
            {
                PingMonitor.instance.onPingResponse();
            }
        }
        finally
        {
            a.reader().close();
        }
    }
    else if (a.command == 0x44)
    {
        try
        {
            ServerScr settings = (ServerScr)(object)ServerScr.instance;
            if (settings.vecServer.value)
            {
                if (settings.isOnFieldMap())
                {
                    short v2 = a.reader().ReadShort();
                    short v3 = a.reader().ReadShort();
                    if (settings.IsItemAllowed((int)v3))
                    {
                        short v4 = a.reader().ReadShort();
                        short v5 = a.reader().ReadShort();
                        int v7 = a.reader().ReadInt();
                        short v6 = 0;
                        if (v7 == -2)
                        {
                            v6 = a.reader().ReadShort();
                        }
                        ItemMap item = new ItemMap(v7, v2, v3, (int)v4, (int)v5, v6);
                        ServerScr targetSettings = settings;
                        if (MainThreadDispatcher.instance != null)
                        {
                            MainThreadDispatcher.instance.Enqueue(delegate
                            {
                                targetSettings.paintChooseArea(item);
                            });
                        }
                    }
                }
            }
        }
        finally
        {
            a.reader().close();
        }
    }
    else if (a.command == -0xe)
    {
        try
        {
            ServerScr settings = (ServerScr)(object)ServerScr.instance;
            if (settings.vecServer.value)
            {
                if (settings.isOnFieldMap())
                {
                    a.reader().ReadInt();
                    short v2 = a.reader().ReadShort();
                    short v3 = a.reader().ReadShort();
                    if (settings.IsItemAllowed((int)v3))
                    {
                        short v4 = a.reader().ReadShort();
                        short v5 = a.reader().ReadShort();
                        ItemMap item = new ItemMap(v2, v3, 0, 0, (int)v4, (int)v5);
                        ServerScr targetSettings = settings;
                        if (MainThreadDispatcher.instance != null)
                        {
                            MainThreadDispatcher.instance.Enqueue(delegate
                            {
                                targetSettings.paintChooseArea(item);
                            });
                        }
                    }
                }
            }
        }
        finally
        {
            a.reader().close();
        }
    }
    }
    catch
    {
    }
    if (a.command == -0x43 || a.command == -0x42 || a.command == 0x42 || a.command == -0x6e)
    {
        receiveQueue.Enqueue(a);
    }
    else
    {
        sendQueue.Enqueue(a);
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void clearSendQueue() {
  return;
}

// RVA: 0x279E40 Offset: 0x278A40 VA: 0x10279E40
public void ConnectTo(string a, int b) {
    int myGen = sessionGen;
    TcpClient localTcp = new TcpClient();
    localTcp.NoDelay = true;
    lock (writeLock)
    {
        if (sessionGen != myGen || !isRunning)
        {
            try { localTcp.Close(); } catch { }
            return;
        }
        tcpClient = localTcp;
    }
    // Proxy connection (supports any configured http / socks5 proxy directly).
    NetworkStream stream = null;
    AutoController ac = AutoController.instance;
    ProxyInfo proxy;
    if (ac == null)
    {
        proxy = null;
    }
    else
    {
        proxy = ac.jw_joj;
    }
    bool isHttpProxy = proxy != null && string.Equals(proxy.name, "http", StringComparison.OrdinalIgnoreCase);
    bool isSocks5Proxy = proxy != null && string.Equals(proxy.name, "socks5", StringComparison.OrdinalIgnoreCase);
    if (!isHttpProxy && !isSocks5Proxy)
    {
        localTcp.Connect(a, b);
        stream = localTcp.GetStream();
        goto connectDone;
    }
    if (isHttpProxy)
    {
        localTcp.Connect(proxy.value, proxy.number);
        stream = localTcp.GetStream();
        string request = string.Format("CONNECT {0}:{1} HTTP/1.1\r\n", a, b);
        request = string.Concat(request, string.Format("Host: {0}:{1}\r\n", a, b));
        if (!string.IsNullOrEmpty(proxy.text) && !string.IsNullOrEmpty(proxy.extra))
        {
            string auth = string.Concat(proxy.text, ":", proxy.extra);
            request = string.Concat(request, "Proxy-Authorization: Basic ", Convert.ToBase64String(Encoding.UTF8.GetBytes(auth)), "\r\n");
        }
        request = string.Concat(request, "\r\n");
        byte[] httpRequestBytes = Encoding.UTF8.GetBytes(request);
        stream.Write(httpRequestBytes, 0, httpRequestBytes.Length);
        stream.Flush();
        byte[] buffer = new byte[0x400];
        int count = stream.Read(buffer, 0, buffer.Length);
        string response = count > 0 ? Encoding.UTF8.GetString(buffer, 0, count) : string.Empty;
        if (count > 0 && response.Contains("HTTP/1") && response.Contains("200"))
        {
            UnityEngine.Debug.Log("Đã Kết Nối Proxy!");
            if (ac != null) ac.isUsingProxy = true;
            goto connectDone;
        }
        UnityEngine.Debug.Log(string.Concat("Kết Nối Proxy HTTP Thất Bại:\n", response));
        goto connectFailed;
    }
    try
    {
        localTcp.Connect(proxy.value, proxy.number);
        NetworkStream socksStream = localTcp.GetStream();
        byte[] greeting = new byte[] { 5, 2, 0, 2 };
        socksStream.Write(greeting, 0, greeting.Length);
        socksStream.Flush();
        byte[] greetingResponse = new byte[2];
        int gRead = socksStream.Read(greetingResponse, 0, 2);
        if (gRead < 2 || greetingResponse[0] != 5)
        {
            UnityEngine.Debug.Log("Phản Hồi Socks5 Không Hợp Lệ");
            goto connectFailed;
        }
        if (greetingResponse[1] == 2 && !string.IsNullOrEmpty(proxy.text) && !string.IsNullOrEmpty(proxy.extra))
        {
            byte[] userBytes = Encoding.UTF8.GetBytes(proxy.text);
            byte[] passBytes = Encoding.UTF8.GetBytes(proxy.extra);
            byte[] authPacket = new byte[passBytes.Length + userBytes.Length + 3];
            authPacket[0] = 1;
            authPacket[1] = (byte)userBytes.Length;
            Array.Copy(userBytes, 0, authPacket, 2, userBytes.Length);
            authPacket[userBytes.Length + 2] = (byte)passBytes.Length;
            Array.Copy(passBytes, 0, authPacket, userBytes.Length + 3, passBytes.Length);
            socksStream.Write(authPacket, 0, authPacket.Length);
            socksStream.Flush();
            byte[] authResponse = new byte[2];
            int aRead = socksStream.Read(authResponse, 0, 2);
            if (aRead < 2 || authResponse[1] != 0)
            {
                UnityEngine.Debug.Log("Xác Thực SOCKS5 Thất Bại!");
                goto connectFailed;
            }
        }
        else if (greetingResponse[1] != 0)
        {
            UnityEngine.Debug.Log("Proxy SOCKS5 Yêu Cầu Phương Thức Xác Thực Không Hỗ Trợ");
            goto connectFailed;
        }
        List<byte> requestPacket = new List<byte>();
        requestPacket.Add(5);
        requestPacket.Add(1);
        requestPacket.Add(0);
        IPAddress address;
        byte[] addressBytes;
        if (!IPAddress.TryParse(a, out address))
        {
            addressBytes = Encoding.UTF8.GetBytes(a);
            requestPacket.Add(3);
            requestPacket.Add((byte)(addressBytes.Length & 0xff));
        }
        else
        {
            requestPacket.Add(1);
            addressBytes = address.GetAddressBytes();
        }
        requestPacket.AddRange(addressBytes);
        requestPacket.Add((byte)(b >> 8));
        requestPacket.Add((byte)(b & 0xff));
        byte[] requestBytes = requestPacket.ToArray();
        socksStream.Write(requestBytes, 0, requestBytes.Length);
        socksStream.Flush();
        byte[] connectResponse = new byte[10];
        int cRead = socksStream.Read(connectResponse, 0, 10);
        if (cRead < 4 || connectResponse[1] != 0)
        {
            UnityEngine.Debug.Log(string.Concat("Kết Nối Socks5 Thất Bại: ", cRead < 4 ? "EOF" : connectResponse[1].ToString()));
            goto connectFailed;
        }
    }
    catch (Exception ex)
    {
        UnityEngine.Debug.Log("Lỗi Kết Nối Socks5: " + ex?.ToString());
        goto connectFailed;
    }
    if (ac != null) ac.isUsingProxy = true;
    stream = localTcp.GetStream();
    goto connectDone;
connectDone:
    BinaryReader localReader = new BinaryReader(stream, new UTF8Encoding());
    BinaryWriter localWriter = new BinaryWriter(stream, new UTF8Encoding());
    lock (writeLock)
    {
        if (sessionGen != myGen || !isRunning)
        {
            try { localWriter.Close(); } catch { }
            try { localReader.Close(); } catch { }
            try { stream.Close(); } catch { }
            try { localTcp.Close(); } catch { }
            return;
        }
        tcpClient = localTcp;
        networkStream = stream;
        reader = localReader;
        writer = localWriter;
        sessionKey = null;
        writeKeyCursor = 0;
        readKeyCursor = 0;
        useEncryption = false;
    }
    socks5Proxy = new MessageQueue();
    thread_nat = new Thread(new ThreadStart(socks5Proxy.DispatchLoop));
    thread_nat.IsBackground = true;
    thread_nat.Start();
    sendThread = new Thread(new ThreadStart(new MessageCollector(myGen, localReader).run));
    sendThread.IsBackground = true;
    sendThread.Start();
    thread_nas = new Thread(new ThreadStart(sessionLoop));
    thread_nas.IsBackground = true;
    thread_nas.Start();
    connectTick = Environment.TickCount;
    isConnecting = false;
    WriteMessage(new Message(-27));
    return;
connectFailed:
    try { if (stream != null) stream.Close(); } catch { }
    try { localTcp.Close(); } catch { }
    throw new IOException("Proxy connection failed");
}

// RVA: 0x27C0E0 Offset: 0x27ACE0 VA: 0x1027C0E0
public static void closeSession() {
    if (AutoController.instance != null && AutoController.instance.sessionStartTime > 0)
    {
        AutoController.instance.accumulatedOnlineTime += TimeUtils.GetCurrentTimeMillis() - AutoController.instance.sessionStartTime;
        AutoController.instance.sessionStartTime = 0;
    }
    TcpClient oldTcp = null;
    NetworkStream oldStream = null;
    BinaryReader oldReader = null;
    MessageQueue oldProxy = null;
    try
    {
    lock (writeLock)
    {
        sessionGen = sessionGen + 1;
        sessionKey = null;
        writeKeyCursor = 0;
        readKeyCursor = 0;
        isRunning = false;
        isConnecting = false;
        useEncryption = false;
        try
        {
            if (writer != null)
            {
                writer.Close();
            }
        }
        catch
        {
        }
        writer = null;
        oldProxy = socks5Proxy;
        socks5Proxy = null;
        oldTcp = tcpClient;
        tcpClient = null;
        oldStream = networkStream;
        networkStream = null;
        oldReader = reader;
        reader = null;
    }
    try
    {
        if (oldProxy != null && oldProxy.queue != null)
        {
            oldProxy.queue.CompleteAdding();
        }
    }
    catch
    {
    }
    try
    {
        if (oldTcp != null)
        {
            oldTcp.Close();
        }
    }
    catch
    {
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
        if (oldReader != null)
        {
            oldReader.Close();
        }
    }
    catch
    {
    }
    Message discarded;
    while (sendQueue != null && sendQueue.TryDequeue(out discarded))
    {
    }
    while (receiveQueue != null && receiveQueue.TryDequeue(out discarded))
    {
    }
    try
    {
        if (thread_nat != null)
        {
            if (thread_nat.IsAlive && thread_nat != Thread.CurrentThread)
            {
                thread_nat.Interrupt();
            }
        }
    }
    catch
    {
    }
    thread_nat = null;
    try
    {
        if (receiveThread != null)
        {
            if (receiveThread.IsAlive && receiveThread != Thread.CurrentThread)
            {
                receiveThread.Interrupt();
            }
        }
    }
    catch
    {
    }
    receiveThread = null;
    try
    {
        if (sendThread != null)
        {
            if (sendThread.IsAlive && sendThread != Thread.CurrentThread)
            {
                sendThread.Interrupt();
            }
        }
    }
    catch
    {
    }
    sendThread = null;
    try
    {
        if (thread_nas != null)
        {
            if (thread_nas.IsAlive && thread_nas != Thread.CurrentThread)
            {
                thread_nas.Interrupt();
            }
        }
    }
    catch
    {
    }
    thread_nas = null;
    if (isConnected) { ServerListScreen.testConnect = 0; }
    Controller.isStopReadMessage = false;
    if (AutoMapEngine.instance != null)
    {
        AutoMapEngine.instance.SetMapLoading(false);
    }
    Char.isLoadingMap = false;
    if (Controller.gI() != null)
    {
        Controller.gI().messWait = null;
    }
    }
    catch (Exception)
    {
    }
}
}


