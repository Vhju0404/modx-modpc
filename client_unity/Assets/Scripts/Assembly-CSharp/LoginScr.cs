// LoginScreen — MOD X - H TEAM (ModX_Game).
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


public class LoginScr : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public TField tfUser; // 0x18
public TField tfPass; // 0x1C
public static bool isContinueToLogin = false; // 0x0
private int focus; // 0x20
private int wC; // 0x24
private int yL; // 0x28
private int defYL; // 0x2C
public bool isCheck; // 0x30
public bool isRes; // 0x31
public Command cmdLogin; // 0x34
public Command cmdCheck; // 0x38
public Command cmdFogetPass; // 0x3C
public Command cmdRes; // 0x40
public Command cmdMenu; // 0x44
public Command cmdBackFromRegister; // 0x48
public Command cmdBack; // 0x4C
public string listFAQ; // 0x50
public string titleFAQ; // 0x54
public string subtitleFAQ; // 0x58
private string numSupport; // 0x5C
public static bool isLocal; // 0x1
public static bool isUpdateAll; // 0x2
public static bool isUpdateData; // 0x3
public static bool isUpdateMap; // 0x4
public static bool isUpdateSkill; // 0x5
public static bool isUpdateItem; // 0x6
public static string serverName; // 0x8
public static Image imgTitle; // 0xC
public int plX; // 0x60
public int plY; // 0x64
public int lY; // 0x68
public int lX; // 0x6C
public int logoDes; // 0x70
public int lineX; // 0x74
public int lineY; // 0x78
public static int[] logoPositions; // 0x10
public static bool isTryGetIPFromWap; // 0x14
public static short timeLogin; // 0x16
public static long lastTimeLogin; // 0x18
public static long currTimeLogin; // 0x20
private int yt; // 0x7C
private Command cmdSelect; // 0x80
private Command cmdOK; // 0x84
private int xLog; // 0x88
private int yLog; // 0x8C
public static ServerConfig m; // 0x28
private int yy; // 0x90
private int freeAreaHeight; // 0x94
private int xP; // 0x98
private int yP; // 0x9C
private int wP; // 0xA0
private int hP; // 0xA4
private int t; // 0xA8
private bool isRegistering; // 0xAC
private string passRe; // 0xB0
public bool isFAQ; // 0xB4
private int tipid; // 0xB8
public bool isLogin2; // 0xBC
private int v; // 0xC0
private int g; // 0xC4
private int ylogo; // 0xC8
private int dir; // 0xCC
private Command cmdCallHotline; // 0xD0
private Command bq_khw; // 0xD4
public static bool isLoggingIn; // 0x2C

// Methods

// RVA: 0x1ECDA0 Offset: 0x1EB9A0 VA: 0x101ECDA0
public void switchToMe() {
    if (isLogin2)
    {
        actRegisterLeft();
        return;
    }
    isRes = false;
    tfPass.isFocused = false;
    tfUser.isFocused = true;
    left = cmdMenu;
}

// RVA: 0x1ECD70 Offset: 0x1EB970 VA: 0x101ECD70
public void setUserPass() {
  if (defYL != yL) {
    yL = yL + (defYL - yL >> 1);
  }
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void updateTfWhenOpenKb() {
  return;
}

// RVA: 0x1EB880 Offset: 0x1EA480 VA: 0x101EB880
protected void doMenu() {
    MyVector vec = new MyVector();
    vec.Add(new Command(mResources.registerNewAcc, this, 0x7D4, null));
    if (!isLogin2)
    {
        vec.Add(new Command(mResources.selectServer, this, 0x3EC, null));
    }
    vec.Add(new Command(mResources.forgetPass, this, 0x3EB, null));
    vec.Add(new Command(mResources.website, this, 0x3ED, null));
    if (Main.isPC)
    {
        vec.Add(new Command(mResources.EXIT, GameCanvas.instance, 0x22B5, null));
    }
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350 Slot: 6
public override void OnOpen() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x1E9FA0 Offset: 0x1E8BA0 VA: 0x101E9FA0 Slot: 9
public override void unLoad() {
    if (timeLogin > 0)
    {
        GameCanvas.CloseDialog();
        currTimeLogin = mSystem.CurrentTimeMillis();
        if (currTimeLogin - lastTimeLogin > 999)
        {
            timeLogin--;
            if (timeLogin == 0)
            {
                GameCanvas.loginScr.actRegisterLeft();
            }
            lastTimeLogin = currTimeLogin;
        }
    }
    if (!isLogin2 || isRes)
    {
        tfUser.hintText = (mResources.INDONESIA == 2 ? string.Empty : mResources.phone + "/") + mResources.email;
        tfPass.hintText = mResources.password;
    }
    else
    {
        tfUser.hintText = (mResources.INDONESIA == 2 ? string.Empty : mResources.phone + "/") + mResources.email;
        tfPass.hintText = mResources.password;
        tfUser.showCaret = false;
        tfPass.showCaret = false;
    }
    tfUser.setPasswordTest();
    tfPass.setPasswordTest();
            if (TouchScreenKeyboard.visible)
            {
                mGraphics.addYWhenOpenKeyBoard = 0x32;
            }
            for (int i = 0; i < Effect2.vEffect2.Size(); i++)
            {
                Effect2 elem = (Effect2)Effect2.vEffect2.Get(i);
                if (elem != null) elem.update();
            }
            if (isUpdateAll && !isUpdateData && !isUpdateItem && !isUpdateMap && !isUpdateSkill)
            {
                isUpdateAll = false;
                TileMap.ensureLoaded();
                ((Service)(object)Service.GetInstance()).requestServerInfo();
            }
            GameScr.camX++;
            if (GameCanvas.w * 3 + 100 < GameScr.camX)
            {
                GameScr.camX = 100;
            }
            if (ChatPopup.currChatPopup != null)
            {
                return;
            }
            GameCanvas.SetTitle("LGU1", 0);
            GameCanvas.SetTitle("LGU2", 0);
            GameCanvas.SetTitle("LGU3", 0);
            yL += (defYL - yL) >> 1;
            GameCanvas.SetTitle("LGU4", 0);
            GameCanvas.SetTitle("LGU5", 0);
            if (g > -1)
            {
                ylogo += dir * g;
                g += dir * v;
                if (g < 1)
                {
                    dir = -dir;
                }
                if (ylogo > 0)
                {
                    dir = -dir;
                    g -= v * 2;
                }
            }
            GameCanvas.SetTitle("LGU6", 0);
            if (tipid > -1 && GameCanvas.gameTick % 100 == 0 && mResources.stringArray_lde != null && mResources.stringArray_lde.Length > 0)
            {
                tipid++;
                if (mResources.stringArray_lde.Length <= tipid)
                {
                    tipid = 0;
                }
                if (GameCanvas.currentDialog == GameCanvas.msgdlg && GameCanvas.msgdlg != null && GameCanvas.msgdlg.isWait)
                {
                    GameCanvas.msgdlg.SetText(mResources.stringArray_lde[tipid]);
                }
            }
            if (!GameCanvas.isTouch)
            {
                center = isRes ? cmdRes : cmdOK;
                left = isRes ? cmdBackFromRegister : cmdFogetPass;
            }
            else
            {
                center = isRes ? cmdRes : cmdOK;
                left = isRes ? cmdBackFromRegister : cmdFogetPass;
                if (cmdBack != null && cmdBack.isPointerPressInside())
                {
                    cmdBack.setType();
                    return;
                }
            }
}

// RVA: 0x1EC230 Offset: 0x1EAE30 VA: 0x101EC230
protected void SetStatusText(string a) {
    isFAQ = false;
    GameCanvas.ShowAlert(mResources.CONNECTING);
    GameCanvas.ensureProxyConnected();
    GameCanvas.ShowAlert(mResources.REGISTERING);
    passRe = tfPass.text;
        Service svc = (Service)(object)Service.GetInstance();
        string user = StorageUtil.ReadText("userAo" + ServerListScreen.ipSelect.ToString());
        string pass = StorageUtil.ReadText("passAo" + ServerListScreen.ipSelect.ToString());
        svc.SendRegisterData(a, passRe, user, pass, ServerConfig.text_hmo);
        StorageUtil.WriteText("acc", a);
        StorageUtil.WriteText("pass", tfPass.text);
        t = 0x14;
        isRegistering = true;
}

// RVA: 0x1ECAF0 Offset: 0x1EB6F0 VA: 0x101ECAF0
public void doViewFAQ() {
    if (!isCheck)
    {
        StorageUtil.SaveValue("check", 2);
        StorageUtil.WriteText("acc", string.Empty);
        StorageUtil.WriteText("pass", string.Empty);
        return;
    }
    StorageUtil.SaveValue("check", 1);
    StorageUtil.WriteText("acc", (tfUser.text ?? string.Empty).ToLower().Trim());
    StorageUtil.WriteText("pass", (tfPass.text ?? string.Empty).ToLower().Trim());
}

// RVA: 0x1E93D0 Offset: 0x1E7FD0 VA: 0x101E93D0 Slot: 10
public void perform(int a, object b) {
    if (a == 1)
    {
        AccountManagerPanel.RefreshList();
        return;
    }
    if (a == 13)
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
        return;
    }
    if (a == 0x65)
    {
        GameCanvas.serverScr.UpdateAlt();
        return;
    }
    if (a == 1000)
    {
        try
        {
            ServerConfig.dd_hmr.SendPlatformRequest((string)b);
        }
        catch (Exception) { }
        GameCanvas.CloseMenu();
        return;
    }
    if (a == 1001)
    {
        GameCanvas.CloseMenu();
        isRes = false;
        return;
    }
    if (a == 1002)
    {
        GameCanvas.CloseDialog();
        string saved = StorageUtil.ReadText("userAo" + ServerListScreen.ipSelect.ToString());
        if (saved == null || saved == string.Empty)
        {
            ((Service)(object)Service.GetInstance()).chat(string.Empty);
            return;
        }
        GameCanvas.loginScr.isLogin2 = true;
        GameCanvas.ensureProxyConnected();
        ((Service)(object)Service.GetInstance()).setClientType();
        Service svc = (Service)(object)Service.GetInstance();
        svc.SendAccountData(saved, string.Empty, ServerConfig.text_hmo, 1);
        return;
    }
    if (a == 1003)
    {
        GameCanvas.ShowInfo(mResources.goToWebForPassword);
        return;
    }
    if (a == 1004)
    {
        GameCanvas.serverScr.UpdateAlt();
        return;
    }
    if (a == 1005)
    {
        try
        {
            ServerConfig.dd_hmr.SendPlatformRequest("http://ngocrongonline.com");
        }
        catch (Exception) { }
        return;
    }
    if (a > 1000 && a < 1009)
    {
        return;
    }
    if (a > 4000)
    {
        if (a == 10021)
        {
            switchToMe();
            return;
        }
        if (a == 10041)
        {
            StorageUtil.SaveValue("lowGraphic", 0);
            GameCanvas.startOK(mResources.plsRestartGame, 0x22B5, null);
            return;
        }
        if (a == 10042)
        {
            StorageUtil.SaveValue("lowGraphic", 1);
            GameCanvas.startOK(mResources.plsRestartGame, 0x22B5, null);
            return;
        }
        return;
    }
    if (a == 4000)
    {
        if (tfUser != null)
        {
            SetStatusText(tfUser.text);
        }
        return;
    }
    if (a == 2001)
    {
        isCheck = !isCheck;
        return;
    }
    if (a == 2002)
    {
        resetLogo();
        return;
    }
    if (a == 2003)
    {
        doMenu();
        return;
    }
    if (a == 2004)
    {
        GameCanvas.CloseMenu();
        isRes = true;
        tfPass.isFocused = false;
        tfUser.isFocused = true;
        return;
    }
    if (a == 2008)
    {
        string trimmedUser = (tfUser.text ?? string.Empty).Trim();
        string trimmedPass = (tfPass.text ?? string.Empty).Trim();
        StorageUtil.WriteText("acc", trimmedUser);
        StorageUtil.WriteText("pass", trimmedPass);
        if (AutoController.instance != null && !((AutoController)(object)AutoController.instance).isPcPlatform)
        {
            AccountManagerPanel.AddAccount(trimmedUser, trimmedPass);
        }
        if (ServerListScreen.isNewUI)
        {
            Controller.isGet_CLIENT_INFO = false;
            ((ServerListScreen)(object)GameCanvas.serverScr).Login_New();
            return;
        }
        if (!ServerListScreen.loadScreen)
        {
            GameCanvas.serverScr.switchToMe2();
            return;
        }
        GameCanvas.serverScr.UpdateAlt();
        return;
    }

}

// RVA: 0x1ECE70 Offset: 0x1EBA70 VA: 0x101ECE70
public void OpenAccountManager() {
    long lng7 = mSystem.CurrentTimeMillis();
    GameCanvas.timeBreakLoading = lng7 + 30000;
    ServerListScreen.countDieConnect = 0;
    LoginScr num1 = GameCanvas.loginScr;
    if (num1 != null && num1.isLogin2 != false) {
        string var2 = mResources.note;
        string var3 = mResources.YES;
        Panel var4 = GameCanvas.panel;
        Command var5 = new Command(var3, var4, 0x2723, null);
        var3 = mResources.NO;
        var4 = GameCanvas.panel;
        Command var6 = new Command(var3, var4, 0x2724, null);
        GameCanvas.ShowConfirm(var2, var5, var6);
        return;
    }
    GameCanvas gc = GameCanvas.instance;
    if (gc == null) { return; }
    gc.resetToLoginScr = 0 != 0;
    ServerListScreen.isAutoLogin = 0 != 0;
    gc.doResetToLoginScr(GameCanvas.serverScr);
    return;
}

// RVA: 0x1ECD90 Offset: 0x1EB990 VA: 0x101ECD90
public void savePass() {
  yL = unchecked((int)0xffffffce);
  return;
}

// RVA: 0x1ECC30 Offset: 0x1EB830 VA: 0x101ECC30
private void update() {
    string[] num1;
    int num2;
  num1 = mResources.stringArray_lde;
  if (num1 == null || num1.Length == 0) {
    return;
  }
  num2 = tipid + 1;
  tipid = num2;
  if (num1.Length <= num2 || tipid < 0) {
    tipid = 0;
  }
  if (GameCanvas.currentDialog != GameCanvas.msgdlg || GameCanvas.msgdlg == null) {
    return;
  }
  MsgDlg dlg = GameCanvas.msgdlg;
  if (dlg.isWait == false) {
    return;
  }
  dlg.SetText(num1[tipid]);
  return;
}


// RVA: 0x1ECE00 Offset: 0x1EBA00 VA: 0x101ECE00
public void doChangeTip() {
    GameCanvas.CloseMenu();
    isRes = true;
    tfPass.isFocused = false;
    tfUser.isFocused = true;
}

// RVA: 0x1E8530 Offset: 0x1E7130 VA: 0x101E8530
public LoginScr() {
    listFAQ = string.Empty;
    numSupport = string.Empty;
    t = 0x14;
    yy = GameCanvas.hh - mScreen.ITEM_HEIGHT - 5;
    passRe = string.Empty;
    tipid = -1;
    v = 2;
    ylogo = -40;
    dir = 1;
    yLog = GameCanvas.hh - 0x1E;
    long nowMs = mSystem.CurrentTimeMillis();
    TileMap.bgID = (sbyte)((sbyte)nowMs - (sbyte)(nowMs / 9) * 9);
    if (TileMap.bgID == 5 || TileMap.bgID == 6)
    {
        TileMap.bgID = 4;
    }
    GameScr.initScreenLayout(true, -1, -1);
    GameScr.camX = 100;
    GameScr.camY = 200;
    defYL = GameCanvas.h < 0xC9 ? GameCanvas.hh - 0x41 : GameCanvas.hh - 0x50;
    yL = -50;
    wC = GameCanvas.w > 199 ? 0xA0 : 0x8C;
    yt = GameCanvas.hh - mScreen.ITEM_HEIGHT - 5;
    if (GameCanvas.h < 0xA1)
    {
        yt = 0x14;
    }
    tfUser = new TField();
    tfUser.y = GameCanvas.hh - mScreen.ITEM_HEIGHT - 9;
    tfUser.width = wC;
    tfUser.height = mScreen.ITEM_HEIGHT + 2;
    tfUser.isFocused = true;
    tfUser.keyPressedAny(TField.TYPE_ANY);
    tfUser.hintText = (mResources.INDONESIA == 2 ? string.Empty : mResources.phone + "/") + mResources.email;
    tfPass = new TField();
    tfPass.y = GameCanvas.hh - 4;
    tfPass.keyPressedAny(TField.TYPE_PASSWORD);
    tfPass.width = wC;
    tfPass.height = mScreen.ITEM_HEIGHT + 2;
    yt += 0x23;
    isCheck = true;
    int checkVal = StorageUtil.ReadInt("check");
    if (checkVal == 1)
    {
        isCheck = true;
    }
    else if (checkVal == 2)
    {
        isCheck = false;
    }
    tfUser.SetText(StorageUtil.ReadText("acc"));
    tfPass.SetText(StorageUtil.ReadText("pass"));
    if (cmdCallHotline == null)
    {
        cmdCallHotline = new Command("Gọi hotline", this, 0xD, null);
        cmdCallHotline.x = GameCanvas.w - 0x4B;
        if (mSystem.clientType == 1 && !GameCanvas.isTouch)
        {
            cmdCallHotline.y = GameCanvas.h - 0x14;
        }
        else
        {
            cmdCallHotline.y = 8;
        }
    }
    focus = 0;
    string cmdText = GameCanvas.w < 0xC9 ? mResources.login2 : mResources.login;
    cmdLogin = new Command(cmdText, GameCanvas.instance, 0xD8E49, null);
    cmdCheck = new Command(mResources.remember, this, 0x7D1, null);
    cmdRes = new Command(mResources.register, this, 0x7D2, null);
    cmdBackFromRegister = new Command(mResources.CANCEL, this, 0x2725, null);
    cmdBack = new Command(mResources.BACK, this, 0x65, null);
    cmdMenu = new Command(mResources.MENU, this, 0x7D3, null);
    left = cmdMenu;
    freeAreaHeight = tfUser.y - tfUser.height * 2;
    if (GameCanvas.isTouch)
    {
        cmdLogin.x = GameCanvas.w / 2 + 8;
        cmdMenu.x = GameCanvas.w / 2 - mScreen.cmdW - 8;
        if (GameCanvas.h > 199)
        {
            cmdLogin.y = yLog + 0x6E;
            cmdMenu.y = yLog + 0x6E;
        }
        cmdBackFromRegister.x = GameCanvas.w / 2 + 3;
        cmdBackFromRegister.y = yLog + 0x6E;
        cmdRes.x = GameCanvas.w / 2 - 0x54;
        cmdRes.y = cmdMenu.y;
        cmdBack.x = GameCanvas.w - cmdBack.w - 2;
        cmdBack.y = GameCanvas.h - mScreen.cmdH;
    }
    wP = 0xAA;
    hP = isRes ? 0x6E : 100;
    xP = GameCanvas.hw - wP / 2;
    yP = tfUser.y - 0xF;
        xLog = GameCanvas.w / 2 - (GameCanvas.w > 0xB8 ? 0x5C : 0x4C);
        yLog = GameCanvas.hh - 0x1E;
        int baseY = GameCanvas.hh - 0x1E;
        if (GameCanvas.w < 200)
        {
            baseY = tfUser.y;
        }
        lY = baseY - 0x1E;
        tfUser.x = xLog + 10;
        tfUser.y = yLog + 0x14;
        cmdOK = new Command(mResources.OK, this, 0x7D8, null);
        cmdOK.x = GameCanvas.w / 2 - 0x54;
        cmdOK.y = cmdLogin.y;
        cmdFogetPass = new Command(mResources.forgetPass, this, 0x3EB, null);
        cmdFogetPass.x = GameCanvas.w / 2 + 3;
        cmdFogetPass.y = cmdLogin.y;
        center = cmdOK;
        left = cmdFogetPass;
        bq_khw = new Command("Auto Manager", this, 1, null);
        bq_khw.x = 2;
        bq_khw.y = GameCanvas.h - bq_khw.h - 2;
        AccountManagerPanel.HidePanel();
}

// RVA: 0x1E84A0 Offset: 0x1E70A0 VA: 0x101E84A0
static LoginScr() { isContinueToLogin = false; isLocal = false; logoPositions = new int[] { 0, 8, 2, 6, 9 }; }

// RVA: 0x1EAA00 Offset: 0x1E9600 VA: 0x101EAA00 Slot: 5
public override void Paint(mGraphics a) {
    GameCanvas.debug("PLG1", 1);
    GameCanvas.PaintMenu(a);
    GameCanvas.debug("PLG2", 2);
    int y = (GameCanvas.h > 0xDC ? -0x32 : -0x2D) + tfUser.y;
    string ver = "v" + AutoController.version;
    mFont.tahoma_7_white.drawStringBorder(a, ver, GameCanvas.w - 2, 0x11, 1, mFont.tahoma_7_grey);
    int y2 = (mSystem.clientType == 1 && !GameCanvas.isTouch) ? GameCanvas.h - 0xF : 2;
    mFont.tahoma_7_white.drawStringBorder(a, AutoController.websiteUrl, GameCanvas.w - 2, y2, 1, mFont.tahoma_7_grey);
    if (GameCanvas.currentDialog == null)
    {
        AutoController ac = (AutoController)(object)AutoController.instance;
        if (ac != null && !ac.isPcPlatform && bq_khw != null)
        {
            bq_khw.paint(a);
        }
        PopUp.paintPopUp(a, xLog, yLog - 10, GameCanvas.w > 199 ? 0xB4 : 0xA0, 0x69, -1, true);
        if (ac != null && ac.dl_jph != null)
        {
            a.DrawImageSimple(ac.dl_jph, GameCanvas.hw, y, 3);
        }
        GameCanvas.debug("PLG4", 1);
        xLog = GameCanvas.w / 2 - (GameCanvas.w > 0xB8 ? 0x5C : 0x4C);
        tfUser.x = xLog + 10;
        tfUser.y = yLog + 0x14;
        tfPass.x = xLog + 10;
        tfPass.y = yLog + 0x37;
        tfUser.DrawIcon(a);
        tfPass.DrawIcon(a);
        if (GameCanvas.w < 0xB0)
        {
            mFont.tahoma_7b_green2.drawString(a, mResources.acc + ":", tfUser.x - 0x23, tfUser.y + 7, 0);
            mFont.tahoma_7b_green2.drawString(a, mResources.pwd + ":", tfPass.x - 0x23, tfPass.y + 7, 0);
            mFont.tahoma_7b_green2.drawString(a, mResources.server + ":" + serverName, GameCanvas.w / 2, tfPass.y + 0x20, 2);
        }
    }
    base.Paint(a);
    cmdBack.paint(a);
}

// RVA: 0x1EB150 Offset: 0x1E9D50 VA: 0x101EB150 Slot: 7
public override void keyPress(int a) {
    if (tfUser.isFocused)
    {
        tfUser.keyPressed(a);
    }
    else if (tfPass.isFocused)
    {
        tfPass.keyPressed(a);
    }
    base.keyPress(a);
}

// RVA: 0x1E9E50 Offset: 0x1E8A50 VA: 0x101E9E50 Slot: 8
public override void UpdateAlt() {
    isRegistering = false;
    SoundMn.GetInstance().HatToolOption();
    tfUser.isFocused = true;
    tfPass.isFocused = false;
    if (GameCanvas.isTouch)
    {
        tfUser.isFocused = false;
    }
    GameCanvas.LoadBg(0x12);
    left = new Command(mResources.BACK, this, 0x65, null);
    base.UpdateAlt();
}

// RVA: 0x1EBB00 Offset: 0x1EA700 VA: 0x101EBB00
protected void resetLogo() {
    if (string.IsNullOrEmpty(tfUser.text))
    {
        GameCanvas.ShowInfo(mResources.userBlank);
        return;
    }
    tfUser.text.ToCharArray();
    if (string.IsNullOrEmpty(tfPass.text))
    {
        GameCanvas.ShowInfo(mResources.passwordBlank);
        return;
    }
    if (tfUser.text.Length < 5)
    {
        GameCanvas.ShowInfo(mResources.accTooShort);
        return;
    }
    string errText = null;
    bool isPhone;
    if (mResources.INDONESIA == 2)
    {
        isPhone = false;
        if (tfUser.text.IndexOf("@") == -1 || tfUser.text.IndexOf(".") == -1)
        {
            errText = mResources.emailInvalid;
        }
    }
    else
    {
        isPhone = true;
        try
        {
            long.Parse(tfUser.text);
            if (tfUser.text.Length < 8 || tfUser.text.Length > 12)
            {
                errText = mResources.phoneInvalid;
            }
            else if (!tfUser.text.StartsWith("0") && !tfUser.text.StartsWith("84"))
            {
                errText = mResources.phoneInvalid;
            }
        }
        catch
        {
            if (tfUser.text.IndexOf("@") == -1 || tfUser.text.IndexOf(".") == -1)
            {
                errText = mResources.emailInvalid;
            }
            isPhone = false;
        }
    }
    if (errText == null)
    {
        string[] lines = new string[7];
        lines[0] = mResources.plsCheckAcc;
        lines[1] = (isPhone ? mResources.phone : mResources.email) + ": ";
        lines[2] = tfUser.text;
        lines[3] = "\n";
        lines[4] = mResources.password;
        lines[5] = ": ";
        lines[6] = tfPass.text;
        string text = string.Concat(lines);
        Command cmd1 = new Command(mResources.ACCEPT, this, 4000, null);
        Command cmd2 = new Command(mResources.NO, GameCanvas.instance, 0x22B2, null);
        GameCanvas.msgdlg.setInfo(text, cmd1, cmd2, null);
    }
    else
    {
        GameCanvas.ShowInfo(errText);
    }
    GameCanvas.currentDialog = GameCanvas.msgdlg;
}

// RVA: 0x1EC440 Offset: 0x1EB040 VA: 0x101EC440
public void actRegisterLeft() {
    string acc = StorageUtil.ReadText("acc");
    string pass = StorageUtil.ReadText("pass");
    if (acc == null || string.Equals(acc, string.Empty))
    {
        string userAo = StorageUtil.ReadText("userAo" + ServerListScreen.ipSelect.ToString());
        if (userAo == null)
        {
            isLogin2 = false;
        }
        else
        {
            string userAo2 = StorageUtil.ReadText("userAo" + ServerListScreen.ipSelect.ToString());
            isLogin2 = !string.Equals(userAo2, string.Empty);
        }
    }
    else
    {
        isLogin2 = GuestAccountHelper.IsGuestCredentials(acc, pass);
        if (isLogin2 && pass == null) pass = string.Empty;
    }
    if (acc == null || string.Equals(acc, string.Empty))
    {
        if (isLogin2)
        {
            acc = StorageUtil.ReadText("userAo" + ServerListScreen.ipSelect.ToString());
            pass = "a";
        }
        if (acc == null)
        {
            return;
        }
    }
    if (pass != null && ServerConfig.text_hmo != null && !string.Equals(acc, string.Empty))
    {
        if (!string.Equals(pass, string.Empty) || isLogin2)
        {
            Socks5Session socks = (Socks5Session)(object)Socks5Session.GetInstance();
            if (!socks.IsConnected()) { GameCanvas.ensureProxyConnected(); }
            Service svc = (Service)(object)Service.GetInstance();
            svc.SendAccountData(acc, isLogin2 && string.Equals(pass, string.Empty) ? string.Empty : pass, ServerConfig.text_hmo, (sbyte)(isLogin2 ? 1 : 0));
            string[] parts = new string[9];
            parts[0] = Controller.isGet_CLIENT_INFO.ToString();
            parts[1] = " = Controller.isEXTRA_LINK ";
            parts[2] = acc;
            parts[3] = " ";
            parts[4] = pass;
            parts[5] = " ";
            parts[6] = ServerConfig.text_hmo;
            parts[7] = " ";
            parts[8] = ((sbyte)(isLogin2 ? 1 : 0)).ToString();
            string joined = string.Concat(parts);
            mSystem.println(joined);
            StorageUtil.SaveValue(ServerListScreen.RMS_svselect, ServerListScreen.ipSelect);
            if (!Socks5Session.isRunning)
            {
                GameCanvas.startOK(mResources.maychutathoacmatsong + " [0]", 0x22B4, null);
            }
            else
            {
                GameCanvas.CloseDialog();
            }
            focus = 0;
            if (!isLogin2)
            {
                switchToMe();
            }
            if (!Main.isPC)
            {
                if (tfUser != null) tfUser.setFocus(false);
                if (tfPass != null) tfPass.setFocus(false);
            }
            GameCanvas.timeBreakLoading = mSystem.CurrentTimeMillis() + 30000;
            return;
        }
        else
        {
            focus = 1;
            tfUser.isFocused = false;
            tfPass.isFocused = true;
            if (GameCanvas.isTouch)
            {
                return;
            }
            right = tfPass.button_noc;
        }
    }
}

// RVA: 0x1EB1A0 Offset: 0x1E9DA0 VA: 0x101EB1A0 Slot: 4
public override void Update() {
    if (!GameCanvas.isTouch)
    {
        if (mSystem.clientType == 1 && GameCanvas.boolArray_hfq[13])
        {
            GameCanvas.boolArray_hfq[13] = false;
            cmdCallHotline.setType();
        }
    }
    else if (cmdCallHotline != null && cmdCallHotline.isPointerPressInside())
    {
        cmdCallHotline.setType();
    }
    if (isContinueToLogin)
    {
        return;
    }
    if (AutoController.instance != null && !((AutoController)(object)AutoController.instance).isPcPlatform && bq_khw != null && bq_khw.isPointerPressInside())
    {
        bq_khw.setType();
        return;
    }
    if (!GameCanvas.isTouch)
    {
        TField focused = tfUser.isFocused ? tfUser : tfPass;
        right = focused.button_noc;
    }
    int idx = Main.isPC ? 0x15 : 2;
    int idx2 = Main.isPC ? 0x16 : 8;
    if (GameCanvas.boolArray_hfq[idx])
    {
        focus--;
        if (focus < 0)
        {
            focus = 1;
        }
    }
    else if (GameCanvas.boolArray_hfq[idx2] || GameCanvas.boolArray_hfq[16])
    {
        focus++;
        if (focus > 1)
        {
            focus = 0;
        }
    }
    if (GameCanvas.boolArray_hfq[idx] || GameCanvas.boolArray_hfq[idx2] || GameCanvas.boolArray_hfq[16])
    {
        GameCanvas.clearKeyPressed();
        if (!isLogin2 || isRes)
        {
            if (focus == 1)
            {
                tfUser.isFocused = false;
                tfPass.isFocused = true;
            }
            else if (focus == 0)
            {
                tfUser.isFocused = true;
                tfPass.isFocused = false;
            }
            else
            {
                tfUser.isFocused = false;
                tfPass.isFocused = false;
            }
        }
    }
    if (!isRes)
    {
        center = cmdOK;
        left = cmdFogetPass;
    }
    else
    {
        center = cmdRes;
        left = cmdBackFromRegister;
    }
    if (GameCanvas.isPointerClick && (!isLogin2 || isRes))
    {
        if (GameCanvas.isPointer(tfUser.x, tfUser.y, tfUser.width, tfUser.height))
        {
            focus = 0;
        }
        else if (GameCanvas.isPointer(tfPass.x, tfPass.y, tfPass.width, tfPass.height))
        {
            focus = 1;
        }
    }
    int idx3 = Main.isPC ? 0x19 : 5;
    if (GameCanvas.boolArray_hfq[idx3] && right != null)
    {
        right.setType();
    }
    base.Update();
    GameCanvas.clearKeyPressed();
}
}


