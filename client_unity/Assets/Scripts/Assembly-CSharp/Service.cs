// GameService — MOD X - H TEAM (ModX_Game).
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


public class Service
{
// Fields
private IMessageListener70 session; // 0x8
protected static Service instance; // 0x0
public static long curCheckController; // 0x8
public static long curCheckMap; // 0x10
public static long logController; // 0x18
public static long logMap; // 0x20
public static bool isProxySession; // 0x28
public static bool blockCheckController; // 0x29
public Coroutine coroutine_mzk; // 0xC
public static bool reciveFromMainSession; // 0x2A
public static long timer_mzm; // 0x30

// Methods

// RVA: 0x26AC90 Offset: 0x269890 VA: 0x1026AC90
public IEnumerator LoadDataCoroutine(string a) {
    ServiceCoroutineState state = new ServiceCoroutineState(0);
    state.owner_myz = this;
    state.arg_myy = a;
    return state;
}

// RVA: 0x26AD00 Offset: 0x269900 VA: 0x1026AD00
public void gotoPlayer(int a) {
    string name = string.Empty;
    Char ch = Char.GetChar();
    Item[] body = ch != null ? ch.arrItemBody : null;
    Item[] bag = ch != null ? ch.arrItemBag : null;
    if (body != null && body.Length > 5 && (body[5] == null || !body[5].isTypeUIMe()))
    {
        if (bag != null)
        {
            for (int i = 0; i < bag.Length; i++)
            {
                Item item = bag[i];
                if (item != null && item.template != null && item.template.type == 5 && item.isTypeUIMe())
                {
                    if (body[5] != null)
                    {
                        name = body[5].getUpgradestring();
                    }
                    SendTwoBytes((sbyte)4, (sbyte)(i & 0xff));
                    break;
                }
            }
        }
        if (coroutine_mzk == null && !string.IsNullOrEmpty(name) && Main.main != null)
        {
            coroutine_mzk = Main.main.StartCoroutine(LoadDataCoroutine(name));
        }
    }
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)0x12);
            msg.writer().writeByte(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            ex.StackTrace.ToString();
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2736F0 Offset: 0x2722F0 VA: 0x102736F0
public void requestCharInfo(sbyte a, sbyte b, int c) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-59));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    writer.WriteByteValue(b);
    writer.writeByte(c);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x275030 Offset: 0x273C30 VA: 0x10275030
public void androidPack() {
    Message msg = null;
    try
    {
        try
        {
            msg = new Message((sbyte)(-33));
            myWriter writer = msg.writer();
            session.SendMessageQueued(msg);
            return;
        }
        catch (Exception ex)
        {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    }
    finally
    {
        msg.cleanup();
    }
}

// RVA: 0x26B640 Offset: 0x26A240 VA: 0x1026B640
public void androidPack2() {
    if (mSystem.android_pack == null)
    {
        return;
    }
    Message msg = null;
    try
    {
        try
        {
            msg = new Message((sbyte)0x7e);
            msg.writer().writeUTF(mSystem.android_pack);
            Session_ME2 gs = Session_ME2.GetInstance();
            IMessageListener70 targetSession = (gs.isConnected() && !Session_ME2.connecting) ? (IMessageListener70)gs : Socks5Session.GetInstance();
            targetSession.SendMessageQueued(msg);
            return;
        }
        catch (Exception ex) { ex.StackTrace.ToString(); }
    }
    finally
    {
        msg.cleanup();
    }
}

// RVA: 0x2710F0 Offset: 0x26FCF0 VA: 0x102710F0
public void confirmDialog(short a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(27));
            myWriter writer = msg.writer();
            writer.writeShort((short)(a));
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26D950 Offset: 0x26C550 VA: 0x1026D950
public void clanMemberAction(int a, sbyte b) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-56));
    myWriter writer = msg.writer();
    writer.writeByte(a);
    writer.WriteByteValue(b);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26B930 Offset: 0x26A530 VA: 0x1026B930
public void giaodich(sbyte a, int b, sbyte c, int d) {
    mSystem.println(string.Concat("giao dich action = ", a.ToString()));
    Message msg = null;
    try {
    msg = new Message((sbyte)(-86));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (a == 0 || a == 1)
    {
        mSystem.println(string.Concat(">>>> len playerID =", b.ToString()));
        writer.writeByte(b);
    }
    if (a == 2)
    {
        mSystem.println(string.Concat("gui len index =", c.ToString(), " num= ", d.ToString()));
        writer.WriteByteValue(c);
        writer.writeByte(d);
    }
    if (a == 4)
    {
        mSystem.println(string.Concat(">>>> len index =", c.ToString()));
        writer.WriteByteValue(c);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26BD10 Offset: 0x26A910 VA: 0x1026BD10
public void sendClientInput(TField[] a) {
    Message msg = null;
    try {
    mSystem.println(" gui input ");
    msg = new Message((sbyte)(-125));
    mSystem.println("byte lent = " + a.Length);
    myWriter writer = msg.writer();
    writer.WriteByteValue(a.Length);
    for (int i = 0; i < a.Length; i++)
    {
        writer.writeUTF(a[i].text);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x2728B0 Offset: 0x2714B0 VA: 0x102728B0
public void test2() {
    Message msg = null;
    try {
        try {
            msg = CreateMessageFor((sbyte)(6));
            Session_ME2 session2 = Session_ME2.GetInstance();
            IMessageListener70 targetSession = (!session2.isConnected() || Session_ME2.connecting) ? (IMessageListener70)Socks5Session.GetInstance() : session2;
            targetSession.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2773D0 Offset: 0x275FD0 VA: 0x102773D0
public void testJoint() {
    Message msg = null;
    try {
    mSystem.println("------------transportNow  ");
    msg = new Message((sbyte)(-105));
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x275F30 Offset: 0x274B30 VA: 0x10275F30
public void requestResource(sbyte a, MyVector b) {
    Message msg = null;
    try {
    try {
    mSystem.println(string.Concat("request resource action= ", a.ToString()));
    msg = new Message((sbyte)-74);
    msg.writer().WriteByteValue(a);
    if ((char)a == '\x02' && b != null) {
        msg.writer().checkLenght(b.Size());
        for (int i = 0; i < b.Size(); i++) {
            msg.writer().writeShort(short.Parse((string)b.Get(i)));
        }
    }
    Session_ME2 session2 = Session_ME2.GetInstance();
    IMessageListener70 targetSession;
    if (!session2.isConnected() || Session_ME2.connecting) {
        Service.isProxySession = true;
        targetSession = Socks5Session.GetInstance();
    }
    else {
        targetSession = session2;
    }
    targetSession.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}
// RVA: 0x273910 Offset: 0x272510 VA: 0x10273910
public void getArchivemnt(int a) {
    Message msg = null;
    try {
        try {
            msg = CreateMessageFor((sbyte)10);
            msg.writer().WriteByteValue(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26E150 Offset: 0x26CD50 VA: 0x1026E150
public void clanImage(sbyte a) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-41));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26EA60 Offset: 0x26D660 VA: 0x1026EA60
public void RequestInfo() {
    try {
    mSystem.println("SET CLIENT TYPE");
    if (StorageUtil.ReadInt("clienttype") != -1)
    {
        mSystem.clientType = StorageUtil.ReadInt("clienttype");
    }
    mSystem.println(">>send ClientType2");
    Message msg = CreateMessageAlt((sbyte)2);
    myWriter writer = msg.writer();
    writer.WriteByteValue(mSystem.clientType);
    writer.WriteByteValue(mGraphics.zoomLevel);
    mSystem.println(string.Concat("gui zoomlevel = ", mGraphics.zoomLevel.ToString()));
    writer.WriteBool(false);
    writer.writeByte(GameCanvas.w);
    writer.writeByte(GameCanvas.h);
    writer.WriteBool(true);
    writer.WriteBool(GameCanvas.isTouch);
    writer.writeUTF(GameCanvas.GetPlatform() + "|" + ServerConfig.text_hmo);
    DataInputStream reader = ResourceStreamFactory.openStream("/info");
    if (reader != null)
    {
        sbyte[] data = new sbyte[reader.r.buffer.Length];
        reader.ReadBytes(ref data);
        if (data != null)
        {
            writer.checkLenght(data.Length);
            writer.WriteBytesAlt(data);
        }
    }
    Session_ME2.GetInstance().SendMessageQueued(msg);
    msg.cleanup();
    return;
    } catch (Exception ex) { ex.StackTrace.ToString(); }
}

// RVA: 0x273180 Offset: 0x271D80 VA: 0x10273180
public void searchPlayerByName(string a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(53));
            myWriter writer = msg.writer();
            writer.writeUTF(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26F0B0 Offset: 0x26DCB0 VA: 0x1026F0B0
public void replyCheckMap() {
    Message msg = null;
    try {
        msg = new Message((sbyte)(-121));
        session.SendMessageQueued(msg);
    } catch (Exception) { }
    finally {
        Service.curCheckMap = mSystem.CurrentTimeMillis();
        msg.cleanup();
    }
}

// RVA: 0x274BC0 Offset: 0x2737C0 VA: 0x10274BC0
public void clanDonate(int a) {
    Message msg = null;
    try {
    try {
    msg = CreateMessageFor((sbyte)0x27);
    msg.writer().writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26DCF0 Offset: 0x26C8F0 VA: 0x1026DCF0
public void clanInviteAction(sbyte a, int b, int c, int d) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)-57);
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (a == 0)
    {
        writer.writeByte(b);
    }
    else if (a == 1 || a == 2)
    {
        writer.writeByte(c);
        writer.writeByte(d);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26CF20 Offset: 0x26BB20 VA: 0x1026CF20
public void clanMessage(int a, string b, int c) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-51));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (a == 0)
    {
        writer.writeUTF(b);
    }
    else if (a == 2)
    {
        writer.writeByte(c);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2714B0 Offset: 0x2700B0 VA: 0x102714B0
public void sendItemList(Item[] a) {
    GameCanvas.msgdlg.UpdateDialog();
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)0xD);
            if (a != null) {
                myWriter writer = msg.writer();
                for (int i = 0; i < a.Length; i++) {
                    if (a[i] != null) {
                        writer.WriteByteValue(a[i].indexUI);
                    }
                }
                session.SendMessageQueued(msg);
            }
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2784F0 Offset: 0x2770F0 VA: 0x102784F0
public void sendPlayerAction(int a, short b) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(-30));
    myWriter writer = msg.writer();
    writer.WriteByteValue(0x40);
    writer.writeByte(a);
    writer.writeShort((short)(b));
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) { ex.StackTrace.ToString(); }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26FA00 Offset: 0x26E600 VA: 0x1026FA00
public void clanMember(int a) {
    try {
    Message msg = new Message((sbyte)(-78));
    myWriter writer = msg.writer();
    writer.writeByte(a);
    session.SendMessageQueued(msg);
    msg.cleanup();
    return;
    } catch (Exception) { }
}

// RVA: 0x270CC0 Offset: 0x26F8C0 VA: 0x10270CC0
public void confirmMenu(short a, sbyte b) {
    mSystem.println(string.Concat("confirme menu", b.ToString()));
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(32));
            myWriter writer = msg.writer();
            writer.writeShort(a);
            writer.WriteByteValue(b);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2751E0 Offset: 0x273DE0 VA: 0x102751E0
public void requestServerInfo() {
    AutoController ac = AutoController.instance;
    if (ac == null || !ac.isKeyVerified) {
        return;
    }
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)-38);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26EF60 Offset: 0x26DB60 VA: 0x1026EF60
public void CloseSession() {
    Message msg = null;
    try {
        msg = new Message((sbyte)(-120));
        session.SendMessageQueued(msg);
    } catch (Exception) { }
    finally {
        Service.curCheckController = mSystem.CurrentTimeMillis();
        msg.cleanup();
    }
}

// RVA: 0x2786F0 Offset: 0x2772F0 VA: 0x102786F0
public void searchClan(string a) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(66));
    myWriter writer = msg.writer();
    writer.writeUTF(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26CB40 Offset: 0x26B740 VA: 0x1026CB40
public void sendAction(sbyte a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-45));
            msg.writer().WriteByteValue(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
    if (a == '\n' && AutoRecallSettings.instance != null) {
        AutoRecallSettings.instance.lastRecallTime = TimeUtils.GetCurrentTimeMillis();
    }
}

// RVA: 0x272470 Offset: 0x271070 VA: 0x10272470
public void leaveClan() {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-16));
            myWriter writer = msg.writer();
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26F7C0 Offset: 0x26E3C0 VA: 0x1026F7C0
public void updateCaption(sbyte a) {
    try {
    Message msg = new Message((sbyte)(-34));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    session.SendMessageQueued(msg);
    msg.cleanup();
    return;
    } catch (Exception) { }
}

// RVA: 0x26A640 Offset: 0x269240 VA: 0x1026A640
public void combineItem(Item item) {
    mSystem.println("combine");
    Message msg = null;
    try {
    msg = new Message((sbyte)(-81));
    myWriter writer = msg.writer();
    writer.WriteByteValue(1);
    writer.WriteByteValue(1);
    writer.WriteByteValue(item.indexUI);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x277C70 Offset: 0x276870 VA: 0x10277C70
public void onServerData(sbyte a, int b, sbyte[] c) {
    Message msg = null;
    try {
    mSystem.println("SERVER DATA");
    msg = new Message((sbyte)(-110));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (a == 1)
    {
        writer.writeByte(b);
        if (c != null)
        {
            writer.checkLenght(c.Length);
            writer.WriteBytesRange(ref c, 0, c.Length);
        }
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x277590 Offset: 0x276190 VA: 0x10277590
public void sendFusion(sbyte a) {
    Message msg = null;
    try {
    mSystem.println("FUNSION");
    msg = new Message((sbyte)(125));
    msg.writer().WriteByteValue(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) { ex.StackTrace.ToString(); }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x271720 Offset: 0x270320 VA: 0x10271720
public void partyInvite(int a) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(37));
    myWriter writer = msg.writer();
    writer.writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26E630 Offset: 0x26D230 VA: 0x1026E630
public void setClientType() {
    try
    {
        int ct = StorageUtil.ReadInt("clienttype");
        if (ct != -1)
        {
            Main.typeClient = StorageUtil.ReadInt("clienttype");
        }
        mSystem.println(">>send ClientType1");
        Message msg = CreateMessageAlt((sbyte)2);
        myWriter writer = msg.writer();
        writer.WriteByteValue(Main.typeClient);
        writer.WriteByteValue(mGraphics.zoomLevel);
        writer.WriteBool(false);
        writer.writeByte(GameCanvas.w);
        writer.writeByte(GameCanvas.h);
        writer.WriteBool(true);
        writer.WriteBool(GameCanvas.isTouch);
        writer.writeUTF(GameCanvas.GetPlatform() + "|" + ServerConfig.text_hmo);
        DataInputStream reader = ResourceStreamFactory.openStream("/info");
        if (reader != null)
        {
            sbyte[] data = new sbyte[reader.r.buffer.Length];
            reader.ReadBytes(ref data);
            if (data != null)
            {
                writer.checkLenght(data.Length);
                writer.WriteBytesAlt(data);
            }
        }
        session.SendMessageQueued(msg);
        msg.cleanup();
        return;
    }
    catch (Exception ex)
    {
        mSystem.println(ex.Message + ex.StackTrace);
    }
}

// RVA: 0x272D90 Offset: 0x271990 VA: 0x10272D90
public void setClientType2() {
    Message msg = null;
    try {
    try
    {
        msg = CreateMessageFor((sbyte)8);
        Session_ME2 session2 = Session_ME2.GetInstance();
        IMessageListener70 targetSession = (!session2.isConnected() || Session_ME2.connecting) ? (IMessageListener70)Socks5Session.GetInstance() : session2;
        targetSession.SendMessageQueued(msg);
        return;
    }
    catch (Exception ex) { ex.StackTrace.ToString(); }
    } finally {
        msg.cleanup();
    }
}
// RVA: 0x273CA0 Offset: 0x2728A0 VA: 0x10273CA0
public void chatToPlayer(string a, int b) {
    Message msg = null;
    try {
    try {
    mSystem.println(string.Concat("chat player text = ", a));
    msg = new Message((sbyte)(-72));
    myWriter writer = msg.writer();
    writer.writeByte(b);
    writer.writeUTF(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26C140 Offset: 0x26AD40 VA: 0x1026C140
public void sendCaptchaChar(char a) {
    mSystem.println("cap char c= " + a.ToString());
    Message msg = null;
    try {
    msg = new Message((sbyte)(-85));
    msg.writer().WriteChar(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x277ED0 Offset: 0x276AD0 VA: 0x10277ED0
public void processServerData(sbyte[] a) {
    if (a == null || GameScr.onScreenSkill == null)
    {
        return;
    }
    Message msg = null;
    try {
    msg = new Message((sbyte)(-113));
    myWriter writer = msg.writer();
    int i = 0;
    while (true)
    {
        if (GameScr.onScreenSkill.Length <= i || a.Length <= i)
        {
            break;
        }
        writer.WriteByteValue(a[i]);
        i++;
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        ex.StackTrace.ToString();
    }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26A470 Offset: 0x269070 VA: 0x1026A470
public void chatPublic(string text) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(44));
    myWriter writer = msg.writer();
    writer.writeUTF(text);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x274A00 Offset: 0x273600 VA: 0x10274A00
public void requestPlayerById(int a) {
    Message msg = null;
    try {
        try {
            msg = CreateMessageFor((sbyte)0x29);
            msg.writer().writeByte(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x275560 Offset: 0x274160 VA: 0x10275560
public void sendCheckController() {
    AutoController ac = AutoController.instance;
    if (ac != null) ac.checkReplied = false;
    if (Service.blockCheckController) {
        return;
    }
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)-39);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26DB40 Offset: 0x26C740 VA: 0x1026DB40
public void sendCheckMap() {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-55));
            myWriter writer = msg.writer();
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26DF30 Offset: 0x26CB30 VA: 0x1026DF30
public void clanAction(sbyte a, int b, string c) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-46));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (a == 2 || a == 4)
    {
        writer.writeShort((short)b);
        writer.writeUTF(c);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x276610 Offset: 0x275210 VA: 0x10276610
public void requestTop(string a, sbyte b) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(-96));
    myWriter writer = msg.writer();
    writer.writeUTF(a);
    writer.WriteByteValue(b);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x276E00 Offset: 0x275A00 VA: 0x10276E00
public void sendFlag(sbyte a, sbyte b) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(-103));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    mSystem.println(string.Concat("------------service--  ", a.ToString(), "   ", b.ToString()));
    if (a != 0)
    {
        writer.WriteByteValue(b);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x270B10 Offset: 0x26F710 VA: 0x10270B10
public void requestChangeMap() {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(29));
            myWriter writer = msg.writer();
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26D5B0 Offset: 0x26C1B0 VA: 0x1026D5B0
public void checkMMove(int a) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-50));
    myWriter writer = msg.writer();
    writer.writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x275760 Offset: 0x274360 VA: 0x10275760
public void requestModTemplate(int a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-63));
            myWriter writer = msg.writer();
            writer.checkLenght(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x278100 Offset: 0x276D00 VA: 0x10278100
public void requestSkill(int a) {
    mSystem.println("GUI THACH DAU");
    Message msg = null;
    try {
    msg = new Message((sbyte)(-118));
    msg.writer().writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        ex.StackTrace.ToString();
    }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26F8E0 Offset: 0x26E4E0 VA: 0x1026F8E0
public void requestItemInfo(int a, int b) {
    try {
    Message msg = new Message((sbyte)(21));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    session.SendMessageQueued(msg);
    msg.cleanup();
    return;
    } catch (Exception) { }
}

// RVA: 0x272620 Offset: 0x271220 VA: 0x10272620
public void requestUpdateData() {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)-87);
            Session_ME2 session2 = Session_ME2.GetInstance();
            IMessageListener70 targetSession = (!session2.isConnected() || Session_ME2.connecting) ? (IMessageListener70)Socks5Session.GetInstance() : session2;
            targetSession.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}
// RVA: 0x278D40 Offset: 0x277940 VA: 0x10278D40
public void sendMove(sbyte a, sbyte b, short c, short d) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-45));
            myWriter writer = msg.writer();
            writer.WriteByteValue(0x14);
            writer.WriteByteValue(a);
            writer.checkLenght(Char.GetChar().cx);
            writer.checkLenght(Char.GetChar().cy);
            writer.WriteByteValue(b);
            writer.writeShort(c);
            writer.writeShort(d);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x275B40 Offset: 0x274740 VA: 0x10275B40
public void sendTreeUpdate(sbyte a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-34));
            myWriter writer = msg.writer();
            writer.WriteByteValue(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x278A30 Offset: 0x277630 VA: 0x10278A30
public void requestItemPlayer(int a, int b) {
    Message msg = new Message((sbyte)(127));
    try {
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (b != -1)
    {
        writer.checkLenght(b);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x2712C0 Offset: 0x26FEC0 VA: 0x102712C0
public void sendDialogInput(short a, string b) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(88));
            myWriter writer = msg.writer();
            writer.writeShort((short)(a));
            writer.writeUTF(b);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26D3C0 Offset: 0x26BFC0 VA: 0x1026D3C0
public void replyToMessage(int a, sbyte b) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-49));
    myWriter writer = msg.writer();
    writer.writeByte(a);
    writer.WriteByteValue(b);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x270550 Offset: 0x26F150 VA: 0x10270550
public void buyItem(sbyte a, int b, int c) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(6));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    writer.checkLenght(b);
    if (1 < c)
    {
        writer.checkLenght(c);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2742B0 Offset: 0x272EB0 VA: 0x102742B0
public void gotoPlayerByName(string a, int b) {
    Message msg = null;
    try {
        try {
            msg = CreateMessageFor((sbyte)0x12);
            myWriter writer = msg.writer();
            writer.writeByte(b);
            writer.writeUTF(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x270940 Offset: 0x26F540 VA: 0x10270940
public void getEffData(short a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-66));
            myWriter writer = msg.writer();
            writer.writeShort((short)(a));
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x272060 Offset: 0x270C60 VA: 0x10272060
public void openMenu(int a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-20));
            myWriter writer = msg.writer();
            writer.checkLenght(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26FFD0 Offset: 0x26EBD0 VA: 0x1026FFD0
public void SendTextData(string a, int b, int c) {
    Message msg = new Message((sbyte)(-28));
    try {
    myWriter writer = msg.writer();
    writer.WriteByteValue(2);
    writer.writeUTF(a);
    writer.WriteByteValue(b);
    writer.WriteByteValue(c);
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    session.SendMessageQueued(msg);
}

// RVA: 0x26E5D0 Offset: 0x26D1D0 VA: 0x1026E5D0
public static Message CreateMessage(sbyte a) {
    Message msg = new Message((sbyte)-30);
    msg.writer().WriteByteValue(a);
    return msg;
}

// RVA: 0x275D10 Offset: 0x274910 VA: 0x10275D10
public void sendUpPotential(int a, int b) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-30));
            myWriter writer = msg.writer();
            writer.WriteByteValue(0x10);
            writer.WriteByteValue(a);
            writer.checkLenght(b);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x275930 Offset: 0x274530 VA: 0x10275930
public void chat(string a) {
    mSystem.println(string.Concat("Login 2:  ", a));
    Message msg = null;
    try {
    msg = new Message((sbyte)(-101));
    myWriter writer = msg.writer();
    writer.writeUTF(a);
    writer.WriteByteValue(1);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x274840 Offset: 0x273440 VA: 0x10274840
public void tradeInvite(int a) {
    Message msg = null;
    try {
        try {
            msg = CreateMessageFor((sbyte)0x25);
            msg.writer().writeByte(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x273F00 Offset: 0x272B00 VA: 0x10273F00
public void addFriend(string a) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-71));
    myWriter writer = msg.writer();
    writer.writeUTF(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26C970 Offset: 0x26B570 VA: 0x1026C970
public void requestItemImage(sbyte a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-62));
            myWriter writer = msg.writer();
            writer.WriteByteValue(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2753D0 Offset: 0x273FD0 VA: 0x102753D0
public void addPartyAccept(int a) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(-38));
    myWriter writer = msg.writer();
    writer.writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26C7E0 Offset: 0x26B3E0 VA: 0x1026C7E0
public void addPartyCancel(int a) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(-79));
    myWriter writer = msg.writer();
    writer.writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26F200 Offset: 0x26DE00 VA: 0x1026F200
public void SendAccountData(string a, string b, string c, sbyte d) {
    AutoController ac = AutoController.instance;
    if (ac == null || !ac.isKeyVerified)
    {
        return;
    }
    try
    {
    if (ac.coroutine_jpb == null || (!ac.isPcPlatform && !string.IsNullOrEmpty(a)))
    {
        ac.username = a;
        ac.serverKey = ac.GetServerKey();
        ac.password = b;
        ac.selectedServer = ServerListScreen.ipSelect + 1;
    }
    bool isAutoGuest = GuestAccountHelper.IsAutoGuest(ac);
    string autoUser = ac.username != null ? ac.username.Trim() : string.Empty;
    if (isAutoGuest && GameCanvas.loginScr != null)
    {
        GameCanvas.loginScr.isLogin2 = true;
        StorageUtil.WriteText("userAo" + ServerListScreen.ipSelect.ToString(), autoUser);
    }
    Message msg = CreateMessageAlt((sbyte)0);
    myWriter writer = msg.writer();
    writer.writeUTF(ac.coroutine_jpb == null ? a : autoUser);
    writer.writeUTF(isAutoGuest ? string.Empty : (ac.coroutine_jpb == null ? b : (ac.password ?? string.Empty)));
    writer.writeUTF(c);
    writer.WriteByteValue(isAutoGuest ? (sbyte)1 : d);
    session.SendMessageQueued(msg);
    msg.cleanup();
    }
    catch (Exception ex)
    {
        mSystem.println(ex.Message + ex.StackTrace);
    }
}

// RVA: 0x273350 Offset: 0x271F50 VA: 0x10273350
public void testInvite(int a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(76));
            myWriter writer = msg.writer();
            writer.writeByte(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26B150 Offset: 0x269D50 VA: 0x1026B150
public void outParty() {
    if (mSystem.android_pack == null)
    {
        return;
    }
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)0x7e);
            msg.writer().writeUTF(mSystem.android_pack);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            ex.StackTrace.ToString();
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x274490 Offset: 0x273090 VA: 0x10274490
public void requestIcon(int a) {
    GameCanvas.ensureProxyConnected();
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)-67);
            msg.writer().writeByte(a);
            Session_ME2 gs = Session_ME2.GetInstance();
            IMessageListener70 targetSession = (gs.isConnected() && !Session_ME2.connecting) ? (IMessageListener70)gs : Socks5Session.GetInstance();
            targetSession.SendMessageQueued(msg);
            mSystem.println(string.Concat(">>>>>>>>>>>>>REQUEST ICON ", a.ToString(), "  isConnected:", Controller.isStopReadMessage.ToString()));
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x279030 Offset: 0x277C30 VA: 0x10279030
public void sendHatOption(sbyte a, sbyte b) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(24));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    writer.WriteByteValue(b);
    mSystem.println(string.Concat(" =====> SEND OPTION_HAT ", a.ToString(), "_", b.ToString()));
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26BF80 Offset: 0x26AB80 VA: 0x1026BF80
public void openInfoAction(sbyte a) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(112));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        ex.StackTrace.ToString();
    }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x270770 Offset: 0x26F370 VA: 0x10270770
public void activeAccProtect(int a) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(34));
    myWriter writer = msg.writer();
    writer.checkLenght(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26E510 Offset: 0x26D110 VA: 0x1026E510
public Message CreateMessageAlt(sbyte a) {
    Message msg = new Message((sbyte)-29);
    msg.writer().WriteByteValue(a);
    return msg;
}

// RVA: 0x26ABE0 Offset: 0x2697E0 VA: 0x1026ABE0
public static Service GetInstance() {
    if (instance == null)
    {
        Service svc = new Service();
        svc.session = Socks5Session.GetInstance();
        instance = svc;
    }
    return instance;
}

// RVA: 0x270160 Offset: 0x26ED60 VA: 0x10270160
public void clearAccProtect(int a) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(11));
    myWriter writer = msg.writer();
    writer.checkLenght(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x277240 Offset: 0x275E40 VA: 0x10277240
public void setPetStatus(sbyte a) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(-108));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x2777A0 Offset: 0x2763A0 VA: 0x102777A0
public void getImgByName(MyVector a) {
    Message msg = null;
    try {
    mSystem.println(string.Concat("IMAGE SOURCE size= ", a.Size().ToString()));
    msg = new Message((sbyte)(-111));
    myWriter writer = msg.writer();
    writer.checkLenght(a.Size());
    if (a.Size() > 0)
    {
        for (int i = 0; i < a.Size(); i++)
        {
            mSystem.println(string.Concat("gui len str ", ((ImageSource)a.Get(i)).id));
            writer.writeUTF(((ImageSource)a.Get(i)).id);
        }
    }
    Session_ME2 session2 = Session_ME2.GetInstance();
    IMessageListener70 targetSession;
    if (!session2.isConnected() || Session_ME2.connecting)
    {
        targetSession = Socks5Session.GetInstance();
        Service.isProxySession = true;
    }
    else
    {
        targetSession = session2;
    }
    targetSession.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        ex.StackTrace.ToString();
    }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26F740 Offset: 0x26E340 VA: 0x1026F740
public void getMapOffline() {
    Message msg = new Message((sbyte)(-23));
    myWriter writer = msg.writer();
    session.SendMessageQueued(msg);
    msg.cleanup();
    return;
}

// RVA: 0x271AA0 Offset: 0x2706A0 VA: 0x10271AA0
public void attackMobAndChar(MyVector a, MyVector b, int c) {
    try
    {
    if (c == 0 || a == null || b == null)
    {
        return;
    }
    Message msg = null;
    myWriter writer = null;
    if (a.Size() >= 1 && b.Size() >= 1)
    {
        if (c == 1) msg = new Message((sbyte)-4);
        else if (c == 2) msg = new Message((sbyte)0x43);
        if (msg == null) return;
        writer = msg.writer();
            writer.WriteByteValue(a.Size());
            for (int i = 0; i < a.Size(); i++)
            {
                writer.WriteByteValue(((Mob)a.Get(i)).mobId);
            }
            for (int j = 0; j < b.Size(); j++)
            {
                object elem = b.Get(j);
                if (elem == null)
                {
                    writer.writeByte(-1);
                }
                else
                {
                    writer.writeByte(((Char)elem).cID);
                }
            }
    }
    else if (a.Size() >= 1)
    {
        msg = new Message((sbyte)0x36);
            writer = msg.writer();
            for (int i = 0; i < a.Size(); i++)
            {
                Mob m = (Mob)a.Get(i);
                if (!m.isMobMe)
                {
                    writer.WriteByteValue(m.mobId);
                }
                else
                {
                    writer.WriteByteValue(-1);
                    writer.writeByte(m.mobId);
                }
            }
    }
    else if (b.Size() >= 1)
    {
        msg = new Message((sbyte)-60);
        writer = msg.writer();
        for (int j = 0; j < b.Size(); j++)
        {
            writer.writeByte(((Char)b.Get(j)).cID);
        }
    }
    if (msg != null && writer != null)
    {
        Char ch = Char.GetChar();
        writer.WriteByteValue(ch.cDir & 0xff);
        session.SendMessageQueued(msg);
        if (a.Size() >= 1) TrainSessionTracker.Shared.OnAttackVectorSent(a, TimeUtils.GetCurrentTimeMillis());
    }
    }
    catch (Exception)
    {
        int mobCnt = a == null ? 0 : a.Size();
        int charCnt = b == null ? 0 : b.Size();
        mSystem.println(">>err ATTACT  vMob=" + mobCnt.ToString() + "  vChar=" + charCnt.ToString());
    }
}

// RVA: 0x26A260 Offset: 0x268E60 VA: 0x1026A260
public void Method_Attack(Mob mob) {
    try {
    Message msg = new Message((sbyte)(54));
    myWriter writer = msg.writer();
    if (mob.isMobMe == false)
    {
        writer.WriteByteValue(mob.mobId);
    }
    else
    {
        writer.WriteByteValue(-1);
        writer.writeByte(mob.mobId);
    }
    Char ch = Char.GetChar();
    writer.WriteByteValue(ch.cDir & 0xff);
    session.SendMessageQueued(msg);
    if (mob != null) TrainSessionTracker.Shared.BeginAttackMobBatch(mob.mobId, TimeUtils.GetCurrentTimeMillis());
    } catch { }
}

// RVA: 0x26CD50 Offset: 0x26B950 VA: 0x1026CD50
public void finishUpdate(int a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-54));
            myWriter writer = msg.writer();
            writer.writeByte(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x272FF0 Offset: 0x271BF0 VA: 0x10272FF0
public void finishLoadMap() {
    Message msg = null;
    try {
        try {
            msg = CreateMessageFor((sbyte)(0xd));
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x277040 Offset: 0x275C40 VA: 0x10277040
public void requestBagImage(int a) {
    Message msg = null;
    try {
    mSystem.println(string.Concat("------------setLockInventory:     ", a.ToString()));
    msg = new Message((sbyte)(-104));
    msg.writer().writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26A870 Offset: 0x269470 VA: 0x1026A870
public void getResource(sbyte action, MyVector id) {
    mSystem.println("combine");
    Message msg = null;
    try {
    msg = new Message((sbyte)-81);
    myWriter writer = msg.writer();
    writer.WriteByteValue(action);
    if (action == 1)
    {
        writer.WriteByteValue(id.Size());
        for (int i = 0; i < id.Size(); i++)
        {
            writer.WriteByteValue(((Item)id.Get(i)).indexUI);
            mSystem.println(string.Concat("gui id ", ((Item)id.Get(i)).indexUI.ToString()));
        }
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x270F20 Offset: 0x26FB20 VA: 0x10270F20
public void requestMapSelect(int a) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(33));
    myWriter writer = msg.writer();
    writer.checkLenght(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2740D0 Offset: 0x272CD0 VA: 0x102740D0
public void chargeCard(string a, string b) {
    Message msg = null;
    try {
    try {
    msg = CreateMessageFor((sbyte)0x10);
    myWriter writer = msg.writer();
    writer.writeUTF(a);
    writer.writeUTF(b);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26FB20 Offset: 0x26E720 VA: 0x1026FB20
public void petInfo() {
    try {
    int oldCy = Char.GetChar().cy;
    int oldAnchorY = Char.GetChar().anchorY;
    if (Char.ischangingMap || (Char.GetChar().cx == Char.GetChar().anchorX && oldCy == oldAnchorY))
    {
        return;
    }
    if (Char.GetChar().cy <= 0)
    {
        return;
    }
    if (Char.GetChar().autoBlockFlagA)
    {
        return;
    }
    Message msg = new Message((sbyte)(-7));
    Char.GetChar().anchorX = Char.GetChar().cx;
    Char.GetChar().anchorY = Char.GetChar().cy;
    Char.GetChar().flagDefaultRb = Char.GetChar().cDir;
    Char.GetChar().countDefaultRe = Char.GetChar().status;
    int tileType = TileMap.getTileType(Char.GetChar().cx / TileMap.size, Char.GetChar().cy / TileMap.size);
    myWriter writer = msg.writer();
    writer.WriteByteValue(tileType == 0 ? 1 : 0);
    writer.checkLenght(Char.GetChar().cx);
    if (oldCy != oldAnchorY)
    {
        writer.checkLenght(Char.GetChar().cy);
    }
    session.SendMessageQueued(msg);
    GameScr.altUpdateState = GameScr.altUpdateState + 1;
    msg.cleanup();
    return;
    } catch (Exception ex) {
        mSystem.println("LOI CHAR MOVE " + ex.ToString());
    }
}

// RVA: 0x2767C0 Offset: 0x2753C0 VA: 0x102767C0
public void enemy(sbyte a, int b) {
    mSystem.println("add enemy");
    Message msg = null;
    try {
    msg = new Message((sbyte)(-99));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (a == 1 || a == 2)
    {
        writer.writeByte(b);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26E320 Offset: 0x26CF20 VA: 0x1026E320
public void SendTwoBytes(sbyte a, sbyte b) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(-40));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    writer.WriteByteValue(b);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2769D0 Offset: 0x2755D0 VA: 0x102769D0
public void kigui(sbyte a, int b, sbyte c, int d, int e) {
    Message msg = null;
    try {
    mSystem.println(string.Concat("ki gui action= ", a.ToString()));
    msg = new Message((sbyte)-100);
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (a == 0)
    {
        writer.checkLenght(b);
        writer.WriteByteValue(c);
        writer.writeByte(d);
        writer.writeByte(e);
    }
    if (a == 1 || a == 2)
    {
        writer.checkLenght(b);
    }
    if (a == 3)
    {
        writer.checkLenght(b);
        writer.WriteByteValue(c);
        writer.writeByte(d);
    }
    if (a == 4)
    {
        writer.WriteByteValue(c);
        writer.WriteByteValue(d);
        mSystem.println(string.Concat("currTab= ", c.ToString(), " page= ", d.ToString()));
    }
    if (a == 5)
    {
        writer.checkLenght(b);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x276340 Offset: 0x274F40 VA: 0x10276340
public void setLockInventory(int a) {
    try {
    MainGameScreen.closePanelOnMapLoad = true;
    Message msg = new Message((sbyte)(-91));
    msg.writer().WriteByteValue(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
}

// RVA: 0x26C5B0 Offset: 0x26B1B0 VA: 0x1026C5B0
public void getGem(int a) {
    Message msg = null;
    try {
    try {
    mSystem.println("get ngoc");
    msg = new Message((sbyte)(-76));
    msg.writer().WriteByteValue(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x276480 Offset: 0x275080 VA: 0x10276480
public void transportNow() {
    Service.timer_mzm = TimeUtils.GetCurrentTimeMillis();
    Message msg = null;
    try {
    msg = new Message((sbyte)(-107));
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x270330 Offset: 0x26EF30 VA: 0x10270330
public void SendShortData(sbyte a, sbyte b, short c) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(7));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    writer.WriteByteValue(b);
    writer.writeShort(c);
    Socks5Session.WriteMessage(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x278880 Offset: 0x277480 VA: 0x10278880
public void sendCrackBall(byte a, byte b) {
    Message msg = new Message((sbyte)(-127));
    try {
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (b != 0)
    {
        writer.WriteByteValue(b);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26C360 Offset: 0x26AF60 VA: 0x1026C360
public void addFriendById(sbyte a, int b) {
    Message msg = null;
    try {
    try {
    mSystem.println("add friend");
    msg = new Message((sbyte)(-80));
    myWriter writer = msg.writer();
    writer.WriteByteValue(a);
    if (b != -1)
    {
        writer.writeByte(b);
    }
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x272230 Offset: 0x270E30 VA: 0x10272230
public void getQuayso() {
    Char ch = Char.GetChar();
    if (ch.hasStatusEff1)
    {
        return;
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    if (now - Char.GetChar().lastActionMillis < 500)
    {
        return;
    }
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)-15);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26B360 Offset: 0x269F60 VA: 0x1026B360
public void SendLoginData(string a, string b, string c, string d, string e, string f, string g, string h, string i) {
    Message msg = null;
    try {
    try {
    msg = new Message((sbyte)(42));
    myWriter writer = msg.writer();
    writer.writeUTF(a);
    writer.writeUTF(b);
    writer.writeUTF(c);
    writer.writeUTF(d);
    writer.writeUTF(e);
    writer.writeUTF(f);
    writer.writeUTF(g);
    writer.writeUTF(h);
    writer.writeUTF(i);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) { ex.StackTrace.ToString(); }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x279270 Offset: 0x277E70 VA: 0x10279270
public void doMenu(int npcId, int menuId, int optionId) {
    mSystem.println(string.Concat("menuid: ", menuId.ToString()));
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(22));
            myWriter writer = msg.writer();
            writer.WriteByteValue(npcId);
            writer.WriteByteValue(menuId);
            writer.WriteByteValue(optionId);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26F560 Offset: 0x26E160 VA: 0x1026F560
public void SendRegisterData(string a, string b, string c, string d, string e) {
    try {
    Message msg = CreateMessageAlt((sbyte)1);
    myWriter writer = msg.writer();
    writer.writeUTF(a);
    writer.writeUTF(b);
    if (c != null && !c.Equals(string.Empty))
    {
        writer.writeUTF(c);
        writer.writeUTF("a");
    }
    session.SendMessageQueued(msg);
    msg.cleanup();
    return;
    } catch (Exception ex) {
        mSystem.println(ex.Message + ex.StackTrace);
    }
}

// RVA: 0x278BE0 Offset: 0x2777E0 VA: 0x10278BE0
public void requestPean() {
    Message msg = new Message((sbyte)(69));
    try {
    myWriter writer = msg.writer();
    session.SendMessageQueued(msg);
    return;
    } catch (Exception) { }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26E570 Offset: 0x26D170 VA: 0x1026E570
public Message CreateMessageFor(sbyte a) {
    Message msg = new Message((sbyte)-28);
    msg.writer().WriteByteValue(a);
    return msg;
}

// RVA: 0x26A410 Offset: 0x269010 VA: 0x1026A410
public Service() {
    session = Socks5Session.GetInstance();
}

// RVA: 0x272B30 Offset: 0x271730 VA: 0x10272B30
public void requestSkillUpdate() {
    Message msg = null;
    try {
    msg = CreateMessageFor((sbyte)(7));
    Session_ME2 session2 = Session_ME2.GetInstance();
    IMessageListener70 targetSession = (!session2.isConnected() || Session_ME2.connecting) ? (IMessageListener70)Socks5Session.GetInstance() : session2;
    targetSession.SendMessageQueued(msg);
    return;
    } catch (Exception ex) {
        ex.StackTrace.ToString();
    }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x26D140 Offset: 0x26BD40 VA: 0x1026D140
public void useItem(sbyte a, sbyte b, sbyte c, short d) {
    mSystem.println(string.Concat("USE ITEM! ", a.ToString()));
    Char ch = Char.GetChar();
    if (ch.status == 0xe)
    {
        return;
    }
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-43));
            myWriter writer = msg.writer();
            writer.WriteByteValue(a);
            writer.WriteByteValue(b);
            writer.WriteByteValue(c);
            if (c == -1)
            {
                writer.writeShort(d);
            }
            session.SendMessageQueued(msg);
            if (a == 0) AutoDropManager.Shared.NotifyExternalUseItem(TimeUtils.GetCurrentTimeMillis());
            return;
        } catch (Exception) { }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x274D80 Offset: 0x273980 VA: 0x10274D80
public void requestImageById(short a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-32));
            msg.writer().writeShort(a);
            Session_ME2 session2 = Session_ME2.GetInstance();
            IMessageListener70 targetSession = (!session2.isConnected() || Session_ME2.connecting) ? (IMessageListener70)Socks5Session.GetInstance() : session2;
            targetSession.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x273AD0 Offset: 0x2726D0 VA: 0x10273AD0
public void getPlayerByName(string a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(17));
            myWriter writer = msg.writer();
            writer.writeUTF(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x278310 Offset: 0x276F10 VA: 0x10278310
public void sendThachDau(int a) {
    Message msg = null;
    try {
    msg = new Message((sbyte)(-30));
    myWriter writer = msg.writer();
    writer.WriteByteValue(0x3f);
    writer.writeByte(a);
    session.SendMessageQueued(msg);
    return;
    } catch (Exception ex) { ex.StackTrace.ToString(); }
    finally {
        msg.cleanup();
    }
}

// RVA: 0x273520 Offset: 0x272120 VA: 0x10273520
public void messagePlayerMenu(int a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(77));
            myWriter writer = msg.writer();
            writer.writeByte(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x2718F0 Offset: 0x2704F0 VA: 0x102718F0
public void requestGameInfo() {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(50));
            myWriter writer = msg.writer();
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}

// RVA: 0x26D780 Offset: 0x26C380 VA: 0x1026D780
public void getImgByName(string a) {
    Message msg = null;
    try {
        try {
            msg = new Message((sbyte)(-47));
            msg.writer().writeUTF(a);
            session.SendMessageQueued(msg);
        } catch (Exception ex) {
            mSystem.println(ex.Message + ex.StackTrace);
        }
    } finally {
        msg.cleanup();
    }
}
}


