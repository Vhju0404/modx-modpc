// ServerListScreen — MOD X - H TEAM (ModX_Game).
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


public class ServerListScreen : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public static string[] serverNames_mwp; // 0x0
public static string[] serverHosts_mwq; // 0x4
public static sbyte serverPriority; // 0x8
public static bool[] serverStates_mws; // 0xC
public static short[] shortArray_mwt; // 0x10
public static int selected; // 0x14
public static bool isWait; // 0x18
public static Command cmdUpdateServer; // 0x1C
public static sbyte[] buffer_mwx; // 0x20
public static sbyte[] sbyteArray_mwy; // 0x24
public static sbyte[] sbyteArray_mwz; // 0x28
public static sbyte[] sbyteArray_mxa; // 0x2C
public static Char[] listChar; // 0x30
public static bool isHaveChar; // 0x34
private Command[] cmd; // 0x18
private Command cmdCallHotline; // 0x1C
private int nCmdPlay; // 0x20
public static Command cmdDeleteRMS; // 0x38
private int lY; // 0x24
public static string smartPhoneVN = ServerListScreen.FormatServerLine("56C5A9207472E1BBA520313A647261676F6E312E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA520323A647261676F6E322E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA520333A647261676F6E332E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA520343A647261676F6E342E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA520353A647261676F6E352E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA520363A647261676F6E362E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA520373A647261676F6E372E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA520383A647261676F6E31302E7465616D6F62692E636F6D3A31343434363A303A303A302C56C5A9207472E1BBA520393A647261676F6E31302E7465616D6F62692E636F6D3A31343434373A303A303A302C56C5A9207472E1BBA52031303A647261676F6E31302E7465616D6F62692E636F6D3A31343434353A303A303A302C56C5A9207472E1BBA52031313A647261676F6E31312E7465616D6F62692E636F6D3A31343434353A303A303A302C56C3B520C491C3A069206C69C3AA6E2076C5A9207472E1BBA53A647261676F6E7761722E7465616D6F62692E636F6D3A32303030303A303A303A302C556E69766572736520313A647261676F6E2E696E646F6E6167612E636F6D3A31343434353A313A303A302C4E6167613A647261676F6E2E696E646F6E6167612E636F6D3A31343434363A323A303A302C302C30"); // 0x3C
public static string javaVN = ServerListScreen.FormatServerLine("56C5A9207472E1BBA520313A3131322E3231332E39342E32333A31343434353A303A303A302C56C5A9207472E1BBA520323A3231302E3231312E3130392E3139393A31343434353A303A303A302C56C5A9207472E1BBA520333A3131322E3231332E38352E38383A31343434353A303A303A302C56C5A9207472E1BBA520343A32372E302E31322E3136343A31343434353A303A303A302C56C5A9207472E1BBA520353A32372E302E31322E31363A31343434353A303A303A302C56C5A9207472E1BBA520363A32372E302E31322E3137333A31343434353A303A303A302C56C5A9207472E1BBA520373A3131322E3231332E39342E3232333A31343434353A303A303A302C56C5A9207472E1BBA520383A32372E302E31342E36363A31343434363A303A303A302C56C5A9207472E1BBA520393A32372E302E31342E36363A31343434373A303A303A302C56C5A9207472E1BBA52031303A32372E302E31342E36363A31343434353A303A303A302C56C5A9207472E1BBA52031313A3131322E3231332E38352E33353A31343434353A303A303A302C56C3B520C491C3A069206C69C3AA6E2076C5A9207472E1BBA53A32372E302E31322E3137333A32303030303A303A303A302C556E69766572736520313A35322E37342E3233302E32323A31343434353A313A303A302C4E6167613A35322E37342E3233302E32323A31343434363A323A303A302C302C30"); // 0x40
public static string smartPhoneIn = ServerListScreen.FormatServerLine("4E6167613A647261676F6E2E696E646F6E6167612E636F6D3A31343434363A323A303A302C322C30"); // 0x44
public static string javaIn = ServerListScreen.FormatServerLine("4E6167613A35322E37342E3233302E32323A31343434363A323A303A302C322C30"); // 0x48
public static string smartPhoneE = ServerListScreen.FormatServerLine("556E69766572736520313A647261676F6E2E696E646F6E6167612E636F6D3A31343434353A313A303A302C312C30"); // 0x4C
public static string javaE = ServerListScreen.FormatServerLine("556E69766572736520313A35322E37342E3233302E32323A31343434353A313A303A302C312C30"); // 0x50
public static string linkGetHost = "http://112.213.94.23/mod/server_extra.php"; // 0x54
public static string linkDefault = javaVN; // 0x58
public const sbyte languageVersion = 2;
public int keyTouch; // 0x28
private int tam; // 0x2C
public static bool stopDownload; // 0x5C
public static string linkweb = "http://ngocrongonline.com"; // 0x60
public static int countDieConnect; // 0x64
public static bool waitToLogin; // 0x68
public static int tWaitToLogin; // 0x6C
public static long count_reConnect; // 0x70
public static string RMS_NRlink = "NRlink3"; // 0x78
public static int ipSelect; // 0x7C
public static int flagServer; // 0x80
public static bool bigOk; // 0x84
public static int percent; // 0x88
public static string strWait; // 0x8C
public static int nBig; // 0x90
public static int nBg; // 0x94
public static int demPercent; // 0x98
public static int maxBg; // 0x9C
public static bool isGetData = false; // 0xA0
public static Command cmdDownload; // 0xA4
private Command cmdStart; // 0x30
public string dataSize; // 0x34
public static int p; // 0xA8
public static int testConnect = -1; // 0xAC
public static bool loadScreen; // 0xB0
public static bool isAutoConect = true; // 0xB1
public static string RMS_svselect = "svselect"; // 0xB4
public static string RMS_NR_Extralink = "NRlink_extra"; // 0xB8
private Command[] cmd_New_Ui; // 0x38
public static bool isNewUI; // 0xBC
public static bool isAutoLogin = true; // 0xBD

// Methods

// RVA: 0x269A30 Offset: 0x268630 VA: 0x10269A30
public static void createDeleteRMS() {
    try {
        if (ServerListScreen.sbyteArray_mxa != null) {
            DataOutputStream num3 = new DataOutputStream();
            num3.WriteInt(ServerListScreen.sbyteArray_mxa.Length);
            for (int i = 0; i < ServerListScreen.sbyteArray_mxa.Length; i++) {
                num3.WriteInt(ServerListScreen.sbyteArray_mxa[i]);
                if (ServerListScreen.sbyteArray_mxa[i] > -1) {
                    if (ServerListScreen.listChar != null) {
                        if (ServerListScreen.listChar[i] != null) {
                            num3.WriteShort((short)ServerListScreen.listChar[i].headPartId);
                            num3.WriteShort((short)ServerListScreen.listChar[i].legPartId);
                            num3.WriteShort((short)ServerListScreen.listChar[i].bodyPartId);
                            num3.WriteShort((short)ServerListScreen.listChar[i].modPartId);
                            num3.WriteString(ServerListScreen.listChar[i].currStrLevel);
                        }
                    }
                }
            }
            StorageUtil.WriteSBytes(ServerListScreen.RMS_NR_Extralink, num3.ToBytes());
            num3.close();
            SplashScr.loadIP();
        }
        return;
    } catch (Exception) { }
}

// RVA: 0x2678B0 Offset: 0x2664B0 VA: 0x102678B0
public static void doUpdateServer() {
    DataOutputStream num4 = new DataOutputStream();
    try {
    num4.WriteInt(mResources.INDONESIA);
    num4.WriteInt(ServerListScreen.serverNames_mwp.Length);
    for (int i = 0; i < ServerListScreen.serverNames_mwp.Length; i++) {
        num4.WriteString(ServerListScreen.serverNames_mwp[i]);
        num4.WriteString(ServerListScreen.serverHosts_mwq[i]);
        num4.WriteShort(ServerListScreen.shortArray_mwt[i]);
        num4.WriteInt(ServerListScreen.buffer_mwx[i]);
        try { num4.WriteInt(ServerListScreen.sbyteArray_mwy[i]); } catch (Exception) { num4.WriteInt(0); }
        try { num4.WriteInt(ServerListScreen.sbyteArray_mwz[i]); } catch (Exception) { num4.WriteInt(0); }
    }
    num4.WriteInt(ServerListScreen.serverPriority);
    StorageUtil.WriteSBytes(ServerListScreen.RMS_NRlink, num4.ToBytes());
    num4.close();
    Socks5Session session = Socks5Session.GetInstance();
    if (!session.IsConnected()) {
        SplashScr.loadIP();
    }
    } catch (Exception) { }
}

// RVA: 0x265E50 Offset: 0x264A50 VA: 0x10265E50
private static string FormatServerLine(string a) {
    byte[] bytes = new byte[a.Length / 2];
    for (int i = 0; i < bytes.Length; i++)
    {
        bytes[i] = Convert.ToByte(a.Substring(i * 2, 2), 0x10);
    }
    return Encoding.UTF8.GetString(bytes);
}

// RVA: 0x263A00 Offset: 0x262600 VA: 0x10263A00 Slot: 8
public override void UpdateAlt() {
    GameCanvas.debug(">>>>switchToMe  ServerListScreen: ", 0);
    EffectManager.update();
    GameScr.camY = 0;
    GameScr.camX = 0;
    buildCommands();
    ServerListScreen.isWait = false;
    GameCanvas.loginScr = null;
    string text = StorageUtil.ReadText("ResVersion");
    int resVer;
    if (!string.IsNullOrEmpty(text) && int.TryParse(text, out resVer) && 0 < resVer)
    {
        ServerListScreen.loadScreen = true;
        GameCanvas.LoadBg(0x12);
    }
    if (ServerListScreen.loadScreen)
    {
        ServerListScreen.bigOk = true;
    }
    else
    {
        ServerListScreen.bigOk = false;
        ServerListScreen.isGetData = false;
        init();
    }
    int svIdx = ServerListScreen.ipSelect;
    if (ServerListScreen.serverNames_mwp != null && ServerListScreen.serverNames_mwp.Length > 0)
    {
        if (svIdx < 0) svIdx = 0;
        if (svIdx >= ServerListScreen.serverNames_mwp.Length) svIdx = ServerListScreen.serverNames_mwp.Length - 1;
        cmd[nCmdPlay + 2].caption = string.Concat(mResources.server, ": ", ServerListScreen.serverNames_mwp[svIdx]);
    }
    if (ServerListScreen.selected < 0 || ServerListScreen.selected >= cmd.Length)
    {
        ServerListScreen.selected = 0;
    }
    center = new Command(string.Empty, this, cmd[ServerListScreen.selected].idAction, null);
    cmd[nCmdPlay + 1].caption = mResources.change_account;
    if (cmd.Length == nCmdPlay + 4)
    {
        cmd[nCmdPlay + 3].caption = mResources.option;
    }
    Char.isLoadingMap = false;
    mSystem.exitWP();
    AutoController autoController = AutoController.instance;
    if (autoController != null && autoController.isPcPlatform == false && autoController.workerThread == null)
    {
        if (ServerListClosureCache.threadStart == null)
        {
            ServerListClosureCache.threadStart = new ThreadStart(ServerListClosureCache.instance.RunWorker);
        }
        autoController.workerThread = new Thread(ServerListClosureCache.threadStart);
        autoController.workerThread.IsBackground = true;
        autoController.workerThread.Start();
    }
    base.UpdateAlt();
}

// RVA: 0x2675D0 Offset: 0x2661D0 VA: 0x102675D0
private void update() {
    if (ServerListScreen.loadScreen == false)
    {
        center = ServerListScreen.cmdDownload;
        return;
    }
    if (cmd == null || cmd.Length == 0)
    {
        return;
    }
    if (ServerListScreen.selected < 0 || ServerListScreen.selected >= cmd.Length)
    {
        ServerListScreen.selected = 0;
    }
    center = new Command(string.Empty, this, cmd[ServerListScreen.selected].idAction, null);
}

// RVA: 0x265850 Offset: 0x264450 VA: 0x10265850 Slot: 4
public override void Update() {
    MaintenanceGuard.TickMainThread();
    MaintenanceGuard.HandleWaitingBannerInput();
    if (ServerListScreen.loadScreen)
    {
        if (AutoController.instance != null && AutoController.instance.isKeyVerified == false)
        {
            return;
        }
    }
    if (GameCanvas.isTouch == false)
    {
        if (ServerListScreen.loadScreen)
        {
            if (GameCanvas.boolArray_hfq[8])
            {
                int count = mGraphics.zoomLevel;
                GameCanvas.boolArray_hfq[8] = false;
                ServerListScreen.selected++;
                if ((count < 2 ? 4 : 2) < ServerListScreen.selected)
                {
                    ServerListScreen.selected = 0;
                }
                update();
            }
            if (GameCanvas.boolArray_hfq[2])
            {
                int count = mGraphics.zoomLevel;
                GameCanvas.boolArray_hfq[2] = false;
                ServerListScreen.selected--;
                if (ServerListScreen.selected < 0)
                {
                    ServerListScreen.selected = count < 2 ? 4 : 2;
                }
                update();
            }
        }
    }
    else
    {
        if (cmdDeleteRMS != null && cmdDeleteRMS.isPointerPressInside())
        {
            cmdDeleteRMS.setType();
        }
        if (cmdCallHotline != null && cmdCallHotline.isPointerPressInside())
        {
            cmdCallHotline.setType();
        }
        if (ServerListScreen.loadScreen == false)
        {
            if (ServerListScreen.cmdDownload != null && ServerListScreen.cmdDownload.isPointerPressInside())
            {
                ServerListScreen.cmdDownload.setType();
            }
            base.Update();
            return;
        }
        else if (ServerListScreen.isNewUI)
        {
            if (cmd_New_Ui != null)
            {
                for (int i = 0; i < cmd_New_Ui.Length; i++)
                {
                    if (cmd_New_Ui[i] != null && cmd_New_Ui[i].isPointerPressInside())
                    {
                        cmd_New_Ui[i].setType();
                    }
                }
            }
        }
        else if (cmd != null)
        {
            for (int i = 0; i < cmd.Length; i++)
            {
                if (cmd[i] != null && cmd[i].isPointerPressInside())
                {
                    cmd[i].setType();
                }
            }
        }
    }
    if (ServerListScreen.isWait)
    {
        return;
    }
    base.Update();
}

// RVA: 0x269060 Offset: 0x267C60 VA: 0x10269060
public static void updateDeleteData() {
  if (ServerListScreen.serverHosts_mwq == null || ServerListScreen.serverHosts_mwq.Length == 0) {
    return;
  }
  int var3 = ServerListScreen.ipSelect;
  if (var3 < 0) {
    var3 = 0;
  }
  if (ServerListScreen.serverHosts_mwq.Length <= var3) {
    var3 = ServerListScreen.serverHosts_mwq.Length - 1;
  }
  ServerConfig.version = ServerListScreen.serverHosts_mwq[var3];
  ServerConfig.serverPort = (int)ServerListScreen.shortArray_mwt[var3];
  mResources.loadLanguague(ServerListScreen.buffer_mwx[var3]);
  LoginScr.serverName = ServerListScreen.serverNames_mwp[var3];
  GameCanvas.ensureProxyConnected();
  return;
}

// RVA: 0x264000 Offset: 0x262C00 VA: 0x10264000 Slot: 9
public override void unLoad() {
    if (ServerListScreen.waitToLogin)
    {
        ServerListScreen.tWaitToLogin++;
        if (ServerListScreen.tWaitToLogin == 0x32)
        {
            GameCanvas.serverScr.switchToMe();
            ServerListScreen.waitToLogin = false;
        }
        if (ServerListScreen.tWaitToLogin == 100)
        {
            if (GameCanvas.loginScr == null)
            {
                GameCanvas.loginScr = new LoginScr();
            }
            GameCanvas.loginScr.actRegisterLeft();
            Service.GetInstance().requestServerInfo();
            ServerListScreen.waitToLogin = false;
        }
    }
    for (int i = 0; i < cmd.Length; i++)
    {
        cmd[i].isFocus = i == ServerListScreen.selected;
    }
    GameScr.camX++;
    if (ServerListScreen.loadScreen == false && (ServerListScreen.bigOk || ServerListScreen.percent == 100))
    {
        ServerListScreen.cmdDownload = null;
    }
    base.unLoad();
    if (Char.isLoadingMap == false && ServerListScreen.loadScreen && ServerListScreen.isAutoConect && GameCanvas.currentScreen == this)
    {
        Socks5Session session = Socks5Session.GetInstance();
        if (session.IsConnected() == false)
        {
            if (ServerListScreen.count_reConnect < mSystem.CurrentTimeMillis())
            {
                ServerListScreen.SetConnected(ServerListScreen.ipSelect, true);
                Socks5Session.closeSession();
                ServerListScreen.updateDeleteData();
                ServerListScreen.count_reConnect = mSystem.CurrentTimeMillis() + 5000;
                return;
            }
        }
        else
        {
            ServerListScreen.count_reConnect = mSystem.CurrentTimeMillis() + 5000;
        }
    }
}

// RVA: 0x267160 Offset: 0x265D60 VA: 0x10267160
public void switchToMe() {
    ServerListScreen.flagServer = 0x1e;
    GameCanvas.ShowAlert(mResources.PLEASEWAIT);
    Socks5Session.closeSession();
        if (ServerListScreen.serverHosts_mwq == null || ServerListScreen.serverHosts_mwq.Length == 0)
        {
            return;
        }
        int idx = ServerListScreen.ipSelect;
        if (idx < 0)
        {
            idx = 0;
        }
        if (ServerListScreen.serverHosts_mwq.Length <= idx)
        {
            idx = ServerListScreen.serverHosts_mwq.Length - 1;
        }
        ServerConfig.version = ServerListScreen.serverHosts_mwq[idx];
        ServerConfig.serverPort = (int)ServerListScreen.shortArray_mwt[idx];
        ServerConfig.languageId = (int)ServerListScreen.buffer_mwx[idx];
        StorageUtil.SaveValue(ServerListScreen.RMS_svselect, ServerListScreen.ipSelect);
        GameCanvas.debug("1>>>saveRMSInt:  RMS_svselect == " + idx, 0);
        if (ServerListScreen.buffer_mwx[idx] != mResources.INDONESIA)
        {
            mResources.loadLanguague(ServerListScreen.buffer_mwx[idx]);
        }
        LoginScr.serverName = ServerListScreen.serverNames_mwp[idx];
        buildCommands();
        ServerListScreen.loadScreen = true;
        ServerListScreen.countDieConnect = 0;
        Controller.isConnectOK = false;
        ServerListScreen.testConnect = -1;
        ServerListScreen.isAutoConect = true;
        GameCanvas.ensureProxyConnected();
}

// RVA: 0x262320 Offset: 0x260F20 VA: 0x10262320 Slot: 10
public void perform(int a, object b) {
    GameCanvas.debug("perform " + a, 0);
    if (a == 1000)
    {
        GameCanvas.ensureProxyConnected();
    }
    if (a == 1 || a == 4)
    {
        Socks5Session.closeSession();
        ServerListScreen.isAutoConect = false;
        ServerListScreen.countDieConnect = 0;
        ServerListScreen.loadScreen = true;
        ServerListScreen.testConnect = 0;
        ServerListScreen.isGetData = false;
        GameCanvas.debug(">>>>>isGetData: " + ServerListScreen.isGetData, 0);
        StorageUtil.SaveText("ResVersion");
        UpdateAlt();
    }
    if (a == 2)
    {
        ServerListScreen.stopDownload = false;
        ServerListScreen.cmdDownload = new Command(mResources.huy, this, 4, null);
        ServerListScreen.cmdDownload.x = GameCanvas.w / 2 - mScreen.cmdW / 2;
        ServerListScreen.cmdDownload.y = GameCanvas.hh + 0x41;
        right = null;
        if (GameCanvas.isTouch == false)
        {
            ServerListScreen.cmdDownload.x = GameCanvas.w / 2 - mScreen.cmdW / 2;
            ServerListScreen.cmdDownload.y = GameCanvas.h - mScreen.cmdH - 1;
        }
        center = new Command(string.Empty, this, 4, null);
        if (ServerListScreen.isGetData == false)
        {
            if (!Socks5Session.GetInstance().IsConnected())
            {
                ServerListScreen.updateDeleteData();
            }
            Service.GetInstance().requestResource(1, null);
            if (GameCanvas.isTouch == false)
            {
                ServerListScreen.cmdDownload.isFocus = true;
                center = new Command(string.Empty, this, 4, null);
                GameCanvas.debug(">>>>>isGetData: " + ServerListScreen.isGetData, 0);
            }
            ServerListScreen.isGetData = true;
        }
    }
    if (a == 3)
    {
        GameCanvas.debug("toi day", 0);
        Login_New();
    }
    if (a == 0x2774)
    {
        if (GameCanvas.loginScr == null)
        {
            GameCanvas.loginScr = new LoginScr();
        }
        GameCanvas.loginScr.UpdateAlt();
        GameCanvas.ensureProxyConnected();
        Service.GetInstance().chat(string.Empty);
        GameCanvas.debug("tao user ao", 0);
        GameCanvas.CloseDialog();
        LoginScr.serverName = ServerListScreen.serverNames_mwp[ServerListScreen.ipSelect];
    }
    if (a == 5)
    {
        if (ServerListScreen.serverNames_mwp.Length == 1)
        {
            return;
        }
        MyVector gameVector = new MyVector(string.Empty);
        for (int i = 0; i < ServerListScreen.serverNames_mwp.Length; i++)
        {
            string text = string.Concat("[", (i + 1).ToString(), "]\n", ServerListScreen.serverNames_mwp[i]);
            gameVector.Add(new Command(text, this, 6, null));
        }
        GameCanvas.menu.OpenMenu(gameVector, 0);
        if (GameCanvas.isTouch == false)
        {
            GameCanvas.menu.menuSelectedItem = ServerListScreen.ipSelect;
        }
    }
    if (a == 6)
    {
        ServerListScreen.SetConnected(GameCanvas.menu.menuSelectedItem, false);
        switchToMe();
    }
    if (a == 7)
    {
        if (GameCanvas.loginScr == null)
        {
            GameCanvas.loginScr = new LoginScr();
        }
        GameCanvas.loginScr.UpdateAlt();
    }
    if (a == 8)
    {
        MyVector gameVector = new MyVector("cau hinh");
        gameVector.Add(new Command("Cấu Hình\nCao", this, 0x15, (object)0));
        gameVector.Add(new Command("Cấu Hình\nVừa", this, 0x15, (object)1));
        gameVector.Add(new Command("Cấu Hình\nThấp", this, 0x15, (object)2));
        gameVector.Add(new Command("Cấu Hình\nRất Thấp", this, 0x15, (object)3));
        gameVector.Add(new Command("Cấu Hình\nCực Thấp", this, 0x15, (object)4));
        gameVector.Add(new Command("Cấu Hình\nSiêu Thấp", this, 0x15, (object)5));
        gameVector.Add(new Command("Size x1", this, 0x14, (object)1));
        gameVector.Add(new Command("Size x2", this, 0x14, (object)2));
        gameVector.Add(new Command("Size x3", this, 0x14, (object)3));
        gameVector.Add(new Command("Size x4", this, 0x14, (object)4));
        GameCanvas.menu.OpenMenu(gameVector, 0);
    }
    if (a == 9)
    {
        StorageUtil.SaveValue("lowGraphic", 1);
        GameCanvas.startOK(mResources.plsRestartGame, 0x22b5, null);
    }
    if (a == 10)
    {
        StorageUtil.SaveValue("lowGraphic", 0);
        GameCanvas.startOK(mResources.plsRestartGame, 0x22b5, null);
    }
    if (a == 0xb)
    {
        if (GameCanvas.loginScr == null)
        {
            GameCanvas.loginScr = new LoginScr();
        }
        GameCanvas.loginScr.UpdateAlt();
        string text = StorageUtil.ReadText(string.Concat("userAo", ServerListScreen.ipSelect.ToString()));
        if (text == null || text.Equals(string.Empty))
        {
            Service.GetInstance().chat(string.Empty);
        }
        else
        {
            GameCanvas.loginScr.isLogin2 = true;
            GameCanvas.ensureProxyConnected();
            Service.GetInstance().setClientType();
            Service.GetInstance().SendAccountData(text, string.Empty, ServerConfig.text_hmo, 1);
        }
        GameCanvas.ShowAlert(mResources.PLEASEWAIT);
        GameCanvas.debug("tao user ao", 0);
    }
    if (a == 0xc)
    {
        ServerConfig.dd_hmr.Exit();
    }
    if (a == 0xd)
    {
        if (ServerListScreen.isGetData == false || ServerListScreen.loadScreen)
        {
            switch (mSystem.clientType)
            {
                case 1:
                    TileMap.ensureLoaded();
                    break;
                case 3:
                case 5:
                    TileMap.ensureLoaded();
                    break;
                case 4:
                    mSystem.callHotlinePC();
                    break;
                case 6:
                    TileMap.ensureLoaded();
                    break;
            }
        }
    }
    if (a == 0xe)
    {
        Command cmdOk = new Command(mResources.YES, GameCanvas.serverScr, 0xf, null);
        Command cmdCancel = new Command(mResources.NO, GameCanvas.serverScr, 0x10, null);
        GameCanvas.ShowConfirm(mResources.deletaDataNote, cmdOk, cmdCancel);
    }
    if (a == 0xf)
    {
        StorageUtil.InitStorage();
        GameCanvas.startOK(mResources.plsRestartGame, 0x22b5, null);
    }
    if (a == 0x10)
    {
        TopNotifyBanner.Stop();
        GameCanvas.currentDialog = null;
    }
    if (a == 0x13)
    {
        if (mSystem.clientType == 1)
        {
            TopNotifyBanner.Stop();
            GameCanvas.currentDialog = null;
        }
        else
        {
            ServerListScreen.countDieConnect = 0;
            ServerListScreen.testConnect = 0;
            ServerListScreen.isAutoConect = true;
        }
    }
    if (a == 0x14)
    {
        int value = (int)b;
        StorageUtil.SaveValue("zoom_tool", value);
        GameCanvas.startOK(mResources.plsRestartGame, 0x22b5, null);
    }
    if (a == 0x15)
    {
        int value = (int)b;
        StorageUtil.SaveValue(GraphicsSettingsModule.moduleName, value);
        GameCanvas.startOK(mResources.plsRestartGame, 0x22b5, null);
    }
}

// RVA: 0x268A60 Offset: 0x267660 VA: 0x10268A60
public void init() {
    if (ServerListScreen.loadScreen == false)
    {
        ServerListScreen.cmdDownload = new Command(mResources.taidulieu, this, 2, null);
        ServerListScreen.cmdDownload.isFocus = true;
        ServerListScreen.cmdDownload.x = GameCanvas.w / 2 - mScreen.cmdW / 2;
        ServerListScreen.cmdDownload.y = GameCanvas.hh + 0x2d;
        if (GameCanvas.h - 0x1a < ServerListScreen.cmdDownload.y)
        {
            ServerListScreen.cmdDownload.y = GameCanvas.h - 0x1a;
        }
    }
    if (GameCanvas.isTouch)
    {
        return;
    }
    ServerListScreen.selected = 0;
    update();
}

// RVA: 0x269500 Offset: 0x268100 VA: 0x10269500
public void Login_New() {
    if (GameCanvas.loginScr == null)
    {
        GameCanvas.loginScr = new LoginScr();
    }
    GameCanvas.loginScr.UpdateAlt();
    bool flagAcc = false;
    bool flagUser = false;
    string user = StorageUtil.ReadText("userAo" + ServerListScreen.ipSelect.ToString());
    string acc;
    try
    {
        acc = StorageUtil.ReadText("acc");
        flagAcc = !string.IsNullOrEmpty(acc);
        flagUser = !string.IsNullOrEmpty(user);
    }
    catch (Exception) { }
    GameCanvas.ensureProxyConnected();
    Service.GetInstance().setClientType();
    if (GuestAccountHelper.TryAutoLogin(flagAcc, flagUser)) return;
    if (flagAcc || flagUser)
    {
        GameCanvas.loginScr.actRegisterLeft();
    }
    else
    {
        if (user == null || user.Equals(string.Empty))
        {
            Service.GetInstance().chat(string.Empty);
        }
        else
        {
            GameCanvas.loginScr.isLogin2 = true;
            Service.GetInstance().SendAccountData(user, string.Empty, ServerConfig.text_hmo, 1);
        }
        StorageUtil.SaveValue(ServerListScreen.RMS_svselect, ServerListScreen.ipSelect);
        if (Socks5Session.isRunning)
        {
            GameCanvas.CloseDialog();
        }
        else
        {
            GameCanvas.startOK(string.Concat(mResources.maychutathoacmatsong, " [3]"), 8884, null);
        }
    }
    if (ServerListScreen.serverNames_mwp != null && ServerListScreen.ipSelect >= 0 && ServerListScreen.ipSelect < ServerListScreen.serverNames_mwp.Length)
    {
        LoginScr.serverName = ServerListScreen.serverNames_mwp[ServerListScreen.ipSelect];
    }
}

// RVA: 0x269250 Offset: 0x267E50 VA: 0x10269250
public static void SetConnected(int a, bool b) {
    ServerListScreen.ipSelect = a;
    AutoController autoController = AutoController.instance;
    if (autoController != null && 0 < autoController.selectedServer)
        {
            if (autoController.coroutine_jpb != null)
            {
                ServerListScreen.ipSelect = autoController.selectedServer - 1;
            }
        }
        if (ServerListScreen.ipSelect < 0)
        {
            try
            {
                if (ServerListScreen.serverPriority == -1)
                {
                    ServerListScreen.ipSelect = Res.random_Am(0, ServerListScreen.serverHosts_mwq.Length);
                }
                else
                {
                    ServerListScreen.ipSelect = (int)ServerListScreen.serverPriority;
                }
            }
            catch
            {
                ServerListScreen.ipSelect = 0;
            }
        }
        if (b)
        {
            StorageUtil.SaveValue(ServerListScreen.RMS_svselect, ServerListScreen.ipSelect);
        }
}

// RVA: 0x261D20 Offset: 0x260920 VA: 0x10261D20
static ServerListScreen() { }

// RVA: 0x269E30 Offset: 0x268A30 VA: 0x10269E30
public void PaintContent(mGraphics a) {
  if (ServerListScreen.isNewUI == false || cmd_New_Ui == null) {
    return;
  }
  for (int i = 0; i < cmd_New_Ui.Length; i++) {
    if (cmd_New_Ui[i] != null) cmd_New_Ui[i].paint(a);
  }
}

// RVA: 0x268E50 Offset: 0x267A50 VA: 0x10268E50
public void setLinkDefault(sbyte a) {
    string var2;
    if (a == 2) {
        var2 = (mSystem.clientType == 1) ? ServerListScreen.javaIn : ServerListScreen.smartPhoneIn;
    }
    else if (a == 1) {
        ServerListScreen.linkDefault = ServerListScreen.javaE;
        var2 = (mSystem.clientType == 1) ? ServerListScreen.javaE : ServerListScreen.smartPhoneE;
    }
    else {
        ServerListScreen.linkDefault = ServerListScreen.javaVN;
        var2 = (mSystem.clientType == 1) ? ServerListScreen.javaVN : ServerListScreen.smartPhoneVN;
    }
    ServerListScreen.linkDefault = var2;
    TileMap.ensureLoaded();
    return;
}

// RVA: 0x268760 Offset: 0x267360 VA: 0x10268760
public void ConfirmSelection() {
    if (GameCanvas.serverScr == null)
    {
        GameCanvas.serverScr = new ServerListScreen();
    }
    ServerListScreen.demPercent = 0;
    ServerListScreen.percent = 0;
    ServerListScreen.stopDownload = true;
    ServerListScreen scr = GameCanvas.serverScr;
    GameScr.camX = 0;
    GameScr.camY = 0;
    scr.buildCommands();
    ServerListScreen.loadScreen = false;
    ServerListScreen.percent = 0;
    ServerListScreen.bigOk = false;
    ServerListScreen.isGetData = false;
    ServerListScreen.p = 0;
    ServerListScreen.demPercent = 0;
    ServerListScreen.strWait = mResources.PLEASEWAIT;
    Char.isLoadingMap = false;
    scr.init();
    base.UpdateAlt();
    ServerListScreen.isGetData = false;
    ServerListScreen.cmdDownload.isFocus = true;
    center = new Command(string.Empty, this, 2, null);
}

// RVA: 0x2645D0 Offset: 0x2631D0 VA: 0x102645D0 Slot: 5
public override void Paint(mGraphics a) {
        if (!ServerListScreen.loadScreen)
        {
            a.SetGray(0);
            a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
        }
        else
        {
            GameCanvas.PaintMenu(a);
            if (!AutoController.instance.isKeyVerified)
            {
                GameCanvas.instance.paintChangeMap(a);
                a.CreateLineMaterial();
                return;
            }
        }
        string[] verParts = new string[5];
        verParts[0] = "v";
        verParts[1] = AutoController.version;
        verParts[2] = "(";
        verParts[3] = mGraphics.zoomLevel.ToString();
        verParts[4] = ")";
        string verText = string.Concat(verParts);
        mFont.tahoma_7_white.drawStringBorder(a, verText, GameCanvas.w - 2, 12, 1, mFont.tahoma_7_grey);
        try {
        string serverName = ServerListScreen.serverNames_mwp[ServerListScreen.ipSelect];
        string connText = ServerListScreen.testConnect == 0 ? " disconnect" : " connected";
        string statusText = string.Concat(string.Empty, serverName, connText);
        if (mSystem.isTest)
        {
            mFont.tahoma_7_white.drawStringBorder(a, statusText, GameCanvas.w - 2, 32, 1, mFont.tahoma_7_grey);
        }
        } catch (Exception) { }
        int titleY = 2;
        if (!ServerListScreen.isGetData || ServerListScreen.loadScreen)
        {
            if (mSystem.clientType == 1 && !GameCanvas.isTouch)
            {
                titleY = GameCanvas.h - 15;
            }
        }
        mFont.tahoma_7_white.drawStringBorder(a, AutoController.websiteUrl, GameCanvas.w - 2, titleY, 1, mFont.tahoma_7_grey);
        mFont.tahoma_7_white.drawStringBorder(a, AutoController.footerText, 4, GameCanvas.h - 14, 0, mFont.tahoma_7_grey);
        if (ServerListScreen.cmdDeleteRMS != null)
        {
            mFont.tahoma_7_white.drawStringBorder(a, mResources.xoadulieu, GameCanvas.w - 2, GameCanvas.h - 15, 1, mFont.tahoma_7_grey);
        }
        if (!ServerListScreen.loadScreen)
        {
            if (!ServerListScreen.bigOk)
            {
                a.drawImageFog(AutoController.instance.dl_jph, GameCanvas.hw, GameCanvas.hh - 32, 3);
                if (!ServerListScreen.isGetData)
                {
                    mFont.tahoma_7b_white.drawString(a, mResources.taidulieudechoi, GameCanvas.hw, GameCanvas.hh + 24, 2);
                    if (ServerListScreen.cmdDownload != null)
                    {
                        ServerListScreen.cmdDownload.paint(a);
                    }
                    if (GameCanvas.gameTick % 20 == 0)
                    {
                        perform(2, null);
                    }
                }
                else
                {
                    if (ServerListScreen.cmdDownload != null)
                    {
                        ServerListScreen.cmdDownload.paint(a);
                    }
                    string percentText = string.Concat(mResources.downloading_data, ServerListScreen.percent.ToString(), "%");
                    mFont.tahoma_7b_white.drawString(a, percentText, GameCanvas.w / 2, GameCanvas.hh + 24, 2);
                    GameScr.paintTiledBar(GameScr.dl_huc, GameScr.dl_hud, GameScr.dl_huf, (float)(GameCanvas.w / 2 - 50), (float)(GameCanvas.hh + 45), 100, 100f, a);
                    GameScr.paintTiledBar(GameScr.dl_htz, GameScr.dl_hua, GameScr.dl_hub, (float)(GameCanvas.w / 2 - 50), (float)(GameCanvas.hh + 45), 100, (float)ServerListScreen.percent, a);
                }
            }
        }
        else
        {
            int listY = GameCanvas.hh - (cmd.Length * 16 - cmd.Length) / 2 - 18;
            if (listY < 25)
            {
                listY = 25;
            }
            a.drawImageFog(AutoController.instance.dl_jph, GameCanvas.hw, listY, GraphicsAnchors.anchorBottomCenter);
            if (!ServerListScreen.isNewUI)
            {
                if (cmd != null)
                {
                    for (int i = 0; i < cmd.Length; i++)
                    {
                        cmd[i].paint(a);
                    }
                }
                a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                if (ServerListScreen.testConnect == -1)
                {
                    if (GameCanvas.gameTick % 20 >= 11)
                    {
                        Command selCmd = cmd[nCmdPlay + 2];
                        if (selCmd != null && mFont.tahoma_7b_dark != null)
                        {
                            int textW = mFont.tahoma_7b_dark.GetTextWidth(selCmd.caption);
                            a.DrawImageClipFlipped(GameScr.dl_hty, 0, 14, 7, 7, 0, (GameCanvas.w - textW) / 2 - 10, selCmd.y + 10, 0);
                        }
                    }
                }
                else
                {
                    Command selCmd = cmd[nCmdPlay + 2];
                    if (selCmd != null && mFont.tahoma_7b_dark != null)
                    {
                        int textW = mFont.tahoma_7b_dark.GetTextWidth(selCmd.caption);
                        a.DrawImageClipFlipped(GameScr.dl_hty, 0, ServerListScreen.testConnect * 7, 7, 7, 0, (GameCanvas.w - textW) / 2 - 10, selCmd.y + 9, 0);
                    }
                }
            }
            else if (cmd_New_Ui != null)
            {
                for (int i = 0; i < cmd_New_Ui.Length; i++)
                {
                    if (cmd_New_Ui[i] != null) cmd_New_Ui[i].paint(a);
                }
            }
        }
        MaintenanceGuard.DrawWaitingBanner(a);
        base.Paint(a);
}

// RVA: 0x2677A0 Offset: 0x2663A0 VA: 0x102677A0
public static void paintDeleteData(mGraphics a) {
  if (ServerListScreen.cmdDeleteRMS != null) {
    mFont.tahoma_7_white.drawStringBorder(a, mResources.xoadulieu, GameCanvas.w - 2, GameCanvas.h - 15, 1, mFont.tahoma_7_grey);
  }
  return;
}

// RVA: 0x268CD0 Offset: 0x2678D0 VA: 0x10268CD0
public void switchToMe2() {
    string var1;
  GameScr.camX = 0;
  GameScr.camY = 0;
  buildCommands();
  ServerListScreen.loadScreen = 0 != 0;
  ServerListScreen.percent = 0;
  ServerListScreen.bigOk = 0 != 0;
  ServerListScreen.isGetData = 0 != 0;
  ServerListScreen.p = 0;
  ServerListScreen.demPercent = 0;
  var1 = mResources.PLEASEWAIT;
  ServerListScreen.strWait = var1;
  Char.isLoadingMap = 0 != 0;
  init();
  base.UpdateAlt();
  return;
}

// RVA: 0x267D30 Offset: 0x266930 VA: 0x10267D30
public static void ConnectIP() {
    // Fidelity (fix round 10): the original has catch (Exception) here
    // (filter 0x1026828e, handler 0x102682b7 -> SetStatusText(linkDefault)).
    // Without it, a truncated NRlink3 throws out of ConnectIP, loadIP()
    // never runs at boot and the server arrays stay partial. The catch
    // does NOT call loadIP() directly — SetStatusText -> doUpdateServer()
    // -> loadIP() performs it when disconnected.
    try
    {
    sbyte[] num4 = StorageUtil.ReadSBytes(ServerListScreen.RMS_NRlink);
    if (num4 == null) {
        ServerListScreen.SetStatusText(ServerListScreen.linkDefault);
        return;
    }
    DataInputStream num5 = new DataInputStream(num4);
    sbyte var1 = num5.ReadSByte();
    mResources.loadLanguague(var1);
    sbyte ch2 = num5.ReadSByte();
    ServerListScreen.serverNames_mwp = new string[ch2];
    ServerListScreen.serverHosts_mwq = new string[ch2];
    ServerListScreen.shortArray_mwt = new short[ch2];
    ServerListScreen.buffer_mwx = new sbyte[ch2];
    ServerListScreen.sbyteArray_mwy = new sbyte[ch2];
    ServerListScreen.sbyteArray_mwz = new sbyte[ch2];
    for (int i = 0; i < ch2; i++) {
        ServerListScreen.serverNames_mwp[i] = num5.ReadString();
        ServerListScreen.serverHosts_mwq[i] = num5.ReadString();
        ServerListScreen.shortArray_mwt[i] = num5.ReadShort();
        ServerListScreen.buffer_mwx[i] = num5.ReadSByte();
        try { ServerListScreen.sbyteArray_mwy[i] = num5.ReadSByte(); } catch (Exception) { ServerListScreen.sbyteArray_mwy[i] = 0; }
        try { ServerListScreen.sbyteArray_mwz[i] = num5.ReadSByte(); } catch (Exception) { ServerListScreen.sbyteArray_mwz[i] = 0; }
    }
    ServerListScreen.serverPriority = num5.ReadSByte();
    num5.close();
    SplashScr.loadIP();
    }
    catch (Exception)
    {
        ServerListScreen.SetStatusText(ServerListScreen.linkDefault);
    }
}

// RVA: 0x2660E0 Offset: 0x264CE0 VA: 0x102660E0
private void buildCommands() {
    nCmdPlay = 0;
    string acc = StorageUtil.ReadText("acc");
    bool hasData;
    if (acc == null)
    {
        hasData = StorageUtil.ReadSBytes(string.Concat("userAo", ServerListScreen.ipSelect.ToString())) != null;
    }
    else if (acc.Equals(string.Empty))
    {
        hasData = StorageUtil.ReadSBytes(string.Concat("userAo", ServerListScreen.ipSelect.ToString())) != null;
    }
    else
    {
        hasData = true;
    }
    if (hasData)
    {
        nCmdPlay = 1;
    }
    cmd = new Command[nCmdPlay + 4];
    int y = GameCanvas.hh - (cmd.Length * 0x10 - cmd.Length) + 0x1c;
    for (int i = 0; i < cmd.Length; i++)
    {
        switch (i)
        {
            case 0:
                cmd[0] = new Command(string.Empty, this, 3, null);
                if (acc == null)
                {
                    cmd[0].caption = mResources.playNew;
                    if (StorageUtil.ReadSBytes(string.Concat("userAo", ServerListScreen.ipSelect.ToString())) != null)
                    {
                        cmd[0].caption = mResources.choitiep;
                    }
                }
                else if (acc.Equals(string.Empty))
                {
                    cmd[0].caption = mResources.playNew;
                    if (StorageUtil.ReadSBytes(string.Concat("userAo", ServerListScreen.ipSelect.ToString())) != null)
                    {
                        cmd[0].caption = mResources.choitiep;
                    }
                }
                else
                {
                    cmd[0].caption = string.Concat(mResources.playAcc, ": ", acc);
                    if (0x17 < cmd[0].caption.Length)
                    {
                        cmd[0].caption = cmd[0].caption.Substring(0, 0x17);
                        cmd[0].caption = string.Concat(cmd[0].caption, "...");
                    }
                }
                break;
            case 1:
                if (nCmdPlay != 1)
                {
                    cmd[1] = new Command(mResources.change_account, this, 7, null);
                }
                else
                {
                    cmd[1] = new Command(string.Empty, this, 0x2774, null);
                    cmd[1].caption = mResources.playNew;
                }
                break;
            case 2:
                if (nCmdPlay == 1)
                {
                    cmd[2] = new Command(mResources.change_account, this, 7, null);
                }
                else
                {
                    cmd[2] = new Command(string.Empty, this, 5, null);
                }
                break;
            case 3:
                if (nCmdPlay == 1)
                {
                    cmd[3] = new Command(string.Empty, this, 5, null);
                }
                else
                {
                    cmd[3] = new Command(mResources.option, this, 8, null);
                }
                break;
            case 4:
                cmd[4] = new Command(mResources.option, this, 8, null);
                break;
        }
        cmd[i].y = y;
        cmd[i].performAction();
        cmd[i].x = (GameCanvas.w - cmd[i].w) / 2;
        y += 0x1e;
    }
}

// RVA: 0x2676F0 Offset: 0x2662F0 VA: 0x102676F0
public static void LoadRMS_ExtraLink() {
    if (ServerListScreen.cmdDeleteRMS != null) {
        if (ServerListScreen.cmdDeleteRMS.isPointerPressInside()) {
            ServerListScreen.cmdDeleteRMS.setType();
        }
    }
    return;
}

// RVA: 0x2683B0 Offset: 0x266FB0 VA: 0x102683B0
public void Set_UI_New() {
    GameScr.camY = 0;
    GameScr.camX = 0;
    buildCommands();
    ServerListScreen.isWait = false;
    GameCanvas.loginScr = null;
    string text = StorageUtil.ReadText("ResVersion");
    int resVer;
    if (!string.IsNullOrEmpty(text) && int.TryParse(text, out resVer) && 0 < resVer)
    {
        ServerListScreen.loadScreen = true;
        GameCanvas.LoadBg(0x12);
    }
    if (ServerListScreen.loadScreen)
    {
        ServerListScreen.bigOk = true;
    }
    else
    {
        ServerListScreen.bigOk = false;
        ServerListScreen.isGetData = false;
        init();
    }
    int svIdx = ServerListScreen.ipSelect;
    if (ServerListScreen.serverNames_mwp != null && ServerListScreen.serverNames_mwp.Length > 0)
    {
        if (svIdx < 0) svIdx = 0;
        if (svIdx >= ServerListScreen.serverNames_mwp.Length) svIdx = ServerListScreen.serverNames_mwp.Length - 1;
        cmd[nCmdPlay + 2].caption = string.Concat(mResources.server, ": ", ServerListScreen.serverNames_mwp[svIdx]);
    }
    if (ServerListScreen.selected < 0 || ServerListScreen.selected >= cmd.Length)
    {
        ServerListScreen.selected = 0;
    }
    center = new Command(string.Empty, this, cmd[ServerListScreen.selected].idAction, null);
    cmd[nCmdPlay + 1].caption = mResources.change_account;
    if (cmd.Length == nCmdPlay + 4)
    {
        cmd[nCmdPlay + 3].caption = mResources.option;
    }
    mSystem.exitWP();
    base.UpdateAlt();
}

// RVA: 0x265F30 Offset: 0x264B30 VA: 0x10265F30
public static void CheckBack_ServerListScreen() {
  if (ServerListScreen.cmdDeleteRMS != null) {
    return;
  }
  if (GameCanvas.serverScr == null) {
    GameCanvas.serverScr = new ServerListScreen();
  }
  ServerListScreen.cmdDeleteRMS = new Command(string.Empty, GameCanvas.serverScr, 0xe, null);
  ServerListScreen.cmdDeleteRMS.x = GameCanvas.w + -0x4e;
  ServerListScreen.cmdDeleteRMS.y = GameCanvas.h + -0x1a;
  return;
}

// RVA: 0x261FB0 Offset: 0x260BB0 VA: 0x10261FB0
public ServerListScreen() {
    keyTouch = -1;
    buildCommands();
    if (GameCanvas.isTouch == false)
    {
        ServerListScreen.selected = 0;
        update();
    }
    GameScr.initScreenLayout(true, -1, -1);
    if (cmdCallHotline == null)
    {
        cmdCallHotline = new Command("Gọi hotline", this, 0xd, null);
        cmdCallHotline.x = GameCanvas.w - 0x4b;
        if (mSystem.clientType == 1 && GameCanvas.isTouch == false)
        {
            cmdCallHotline.y = GameCanvas.h - 0x14;
        }
        else
        {
            cmdCallHotline.y = 8;
        }
    }
    ServerListScreen.cmdUpdateServer = new Command();
    if (ServerListClosureCache.chatHandler == null)
    {
        ServerListClosureCache.chatHandler = new ActionChat(ServerListClosureCache.instance.OnChat);
    }
    ServerListScreen.cmdUpdateServer.actionChat = ServerListClosureCache.chatHandler;
    setLinkDefault(mSystem.LANGUAGE);
}

// RVA: 0x266A80 Offset: 0x265680 VA: 0x10266A80
public static void SetStatusText(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    string[] parts = Res.SplitString(a.Trim(), ",", 0);
    if (parts == null || parts.Length < 3)
    {
        return;
    }
    GameCanvas.debug(">>> getServerList= " + a, 0);
    sbyte langVal = 0;
    sbyte.TryParse(parts[parts.Length - 2], out langVal);
    mResources.loadLanguague(langVal);
        int n = parts.Length - 2;
        ServerListScreen.serverNames_mwp = new string[n];
        ServerListScreen.serverHosts_mwq = new string[n];
        ServerListScreen.shortArray_mwt = new short[n];
        ServerListScreen.buffer_mwx = new sbyte[n];
        ServerListScreen.sbyteArray_mwy = new sbyte[n];
        ServerListScreen.sbyteArray_mwz = new sbyte[n];
        ServerListScreen.serverStates_mws = new bool[2];
        for (int i = 0; i < n; i++)
        {
            string[] fields = Res.SplitString(parts[i].Trim(), ":", 0);
            if (fields == null || fields.Length < 4)
            {
                ServerListScreen.serverNames_mwp[i] = string.Empty;
                ServerListScreen.serverHosts_mwq[i] = string.Empty;
                continue;
            }
            ServerListScreen.serverNames_mwp[i] = fields[0];
            ServerListScreen.serverHosts_mwq[i] = fields[1];
            short portVal;
            if (!short.TryParse(fields[2].Trim(), out portVal))
            {
                portVal = 14445;
            }
            ServerListScreen.shortArray_mwt[i] = portVal;
            sbyte langField = 0;
            sbyte.TryParse(fields[3].Trim(), out langField);
            ServerListScreen.buffer_mwx[i] = langField;
            try { ServerListScreen.sbyteArray_mwy[i] = fields.Length > 4 ? sbyte.Parse(fields[4].Trim()) : (sbyte)0; } catch (Exception) { ServerListScreen.sbyteArray_mwy[i] = 0; }
            try { ServerListScreen.sbyteArray_mwz[i] = fields.Length > 5 ? sbyte.Parse(fields[5].Trim()) : (sbyte)0; } catch (Exception) { ServerListScreen.sbyteArray_mwz[i] = 0; }
        }
        sbyte prio = 0;
        sbyte.TryParse(parts[parts.Length - 1], out prio);
        ServerListScreen.serverPriority = prio;
        ServerListScreen.doUpdateServer();
        return;
}
}


