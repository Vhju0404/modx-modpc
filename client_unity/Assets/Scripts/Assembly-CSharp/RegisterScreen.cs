// AccountInfoScreen — MOD X - H TEAM (ModX_Game).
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


public class RegisterScreen : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public TField tfUser; // 0x18
public TField tfNgay; // 0x1C
public TField tfThang; // 0x20
public TField tfNam; // 0x24
public TField tfDiachi; // 0x28
public TField tfCMND; // 0x2C
public TField tfNgayCap; // 0x30
public TField tfNoiCap; // 0x34
public TField tfSodt; // 0x38
public static bool isContinueToLogin; // 0x0
private int focus; // 0x3C
private int wC; // 0x40
private int yL; // 0x44
private int defYL; // 0x48
public bool isCheck; // 0x4C
public bool isRes; // 0x4D
private Command cmdLogin; // 0x50
private Command cmdCheck; // 0x54
private Command cmdFogetPass; // 0x58
private Command cmdRes; // 0x5C
private Command cmdMenu; // 0x60
private Command cmdBackFromRegister; // 0x64
public string listFAQ; // 0x68
public string titleFAQ; // 0x6C
public string subtitleFAQ; // 0x70
private string numSupport; // 0x74
private string strUser; // 0x78
private string strPass; // 0x7C
public static bool isLocal; // 0x1
public static bool isUpdateAll; // 0x2
public static bool isUpdateData; // 0x3
public static bool isUpdateMap; // 0x4
public static bool isUpdateSkill; // 0x5
public static bool isUpdateItem; // 0x6
public static string serverName; // 0x8
public static Image imgTitle; // 0xC
public int plX; // 0x80
public int plY; // 0x84
public int lY; // 0x88
public int lX; // 0x8C
public int logoDes; // 0x90
public int lineX; // 0x94
public int lineY; // 0x98
public static int[] intArray_mti; // 0x10
public static bool isTryGetIPFromWap; // 0x14
public static short timeLogin; // 0x16
public static long lastTimeLogin; // 0x18
public static long currTimeLogin; // 0x20
private int yt; // 0x9C
private Command cmdSelect; // 0xA0
private Command cmdOK; // 0xA4
private int xLog; // 0xA8
private int yLog; // 0xAC
private int xP; // 0xB0
private int yP; // 0xB4
private int wP; // 0xB8
private int hP; // 0xBC
private int tipid; // 0xC0
public bool isLogin2; // 0xC4
private int v; // 0xC8
private int g; // 0xCC
private int ylogo; // 0xD0
private int dir; // 0xD4
public static bool isLoggingIn; // 0x28

// Methods

// RVA: 0x25A290 Offset: 0x258E90 VA: 0x1025A290 Slot: 9
public override void unLoad() {
    tfUser.setPasswordTest();
    tfSodt.setPasswordTest();
    tfNgay.setPasswordTest();
    tfThang.setPasswordTest();
    tfNam.setPasswordTest();
    for (int i = 0; i < Effect2.vEffect2.Size(); i++)
    {
        ((Effect2)Effect2.vEffect2.Get(i)).update();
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
    if (ChatPopup.currChatPopup == null)
    {
        GameCanvas.SetTitle("LGU1", 0);
        GameCanvas.SetTitle("LGU2", 0);
        GameCanvas.SetTitle("LGU3", 0);
        if (defYL != yL)
        {
            yL += (defYL - yL) >> 1;
        }
        GameCanvas.SetTitle("LGU4", 0);
        GameCanvas.SetTitle("LGU5", 0);
        if (-1 < g)
        {
            ylogo += dir * g;
            g += dir * v;
            if (g < 1)
            {
                dir = -dir;
            }
            if (0 < ylogo)
            {
                dir = -dir;
                g += v * -2;
            }
        }
        GameCanvas.SetTitle("LGU6", 0);
        if (-1 < tipid && GameCanvas.gameTick % 100 == 0 && mResources.stringArray_lde != null && mResources.stringArray_lde.Length > 0)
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
        if (isRes)
        {
            center = cmdRes;
            left = cmdBackFromRegister;
            return;
        }
        center = cmdOK;
        left = cmdFogetPass;
    }
}

// RVA: 0x25A910 Offset: 0x259510 VA: 0x1025A910 Slot: 5
public override void Paint(mGraphics a) {
    GameCanvas.debug("PLG1", 1);
    GameCanvas.PaintMenu(a);
    GameCanvas.debug("PLG2", 2);
    int iVar6 = -0x2d;
    if (0xdc < GameCanvas.h)
    {
        iVar6 = -0x32;
    }
    int iVar1 = tfUser.y;
    if (ChatPopup.currChatPopup != null)
    {
        return;
    }
    if (ChatPopup.serverChatPopUp != null)
    {
        return;
    }
    if (GameCanvas.currentDialog == null)
    {
        xLog = GameCanvas.hw - 0x78;
        yLog = (GameCanvas.h - 0x6e) / 2;
        PopUp.paintPopUp(a, xLog, yLog, 0xf0, 0x6e, -1, true);
        if (0xa0 < GameCanvas.h && imgTitle != null)
        {
            a.DrawImageSimple(imgTitle, GameCanvas.hw, iVar6 + iVar1, 3);
        }
        GameCanvas.debug("PLG4", 1);
        tfUser.x = xLog + 10;
        tfUser.y = yLog + 0xf;
        tfSodt.x = tfUser.x;
        tfSodt.y = tfUser.y + 0x1e;
        tfNgay.x = xLog + 10;
        tfNgay.y = tfSodt.y + 0x1e;
        tfThang.x = tfNgay.x + 0x4b;
        tfThang.y = tfNgay.y;
        tfNam.x = tfThang.x + 0x4b;
        tfNam.y = tfThang.y;
        mFont.tahoma_7b_focus.drawString(a, "Cập nhật thông tin", GameCanvas.hw, yLog + 2, 2);
        tfUser.DrawIcon(a);
        tfSodt.DrawIcon(a);
        tfNgay.DrawIcon(a);
        tfThang.DrawIcon(a);
        tfNam.DrawIcon(a);
    }
    GameCanvas.PaintShadow(a);
    string str = ServerConfig.text_hmo;
        a.SetGray(GameCanvas.skyColor);
        a.FillRect(GameCanvas.w - 0x28, 4, 0x24, 0xb);
            mFont.tahoma_7_grey.drawString(a, str, GameCanvas.w - 0x16, 4, mFont.CENTER);
            a.DrawImageSimple(GameCanvas.img18, 10, 10, 0);
            base.Paint(a);
            return;
}

// RVA: 0x2588E0 Offset: 0x2574E0 VA: 0x102588E0
public RegisterScreen(sbyte a) {
    listFAQ = string.Empty;
    numSupport = string.Empty;
    tipid = -1;
    v = 2;
    ylogo = -40;
    dir = 1;
    yLog = 0x82;
    long now = mSystem.CurrentTimeMillis();
    TileMap.bgID = (int)(char)((char)now + (char)(now / 9) * -9);
    if (TileMap.bgID == 5 || TileMap.bgID == 6)
    {
        TileMap.bgID = 4;
    }
    GameScr.initScreenLayout(true, -1, -1);
    GameScr.camX = 100;
    GameScr.camY = 200;
    if (GameCanvas.h < 0xc9)
    {
        defYL = GameCanvas.hh - 0x41;
    }
    else
    {
        defYL = GameCanvas.hh - 0x50;
    }
    yL = -50;
    if (199 < GameCanvas.w)
    {
        wC = 0xa0;
    }
    else
    {
        wC = 0x8c;
    }
    yt = GameCanvas.hh - mScreen.ITEM_HEIGHT - 5;
    if (GameCanvas.h < 0xa1)
    {
        yt = 0x14;
    }
    tfSodt = new TField();
    tfSodt.keyPressedAny(TField.TYPE_NUMERIC);
    tfSodt.width = 0xdc;
    tfSodt.height = mScreen.ITEM_HEIGHT + 2;
    tfSodt.hintText = "Số điện thoại";
    if (a == 1)
    {
        tfSodt.SetText("01234567890");
    }
    tfUser = new TField();
    tfUser.width = 0xdc;
    tfUser.height = mScreen.ITEM_HEIGHT + 2;
    tfUser.isFocused = true;
    tfUser.hintText = "Họ và tên";
    if (a == 1)
    {
        tfUser.SetText("Nguyễn Văn A");
    }
    tfUser.keyPressedAny(TField.TYPE_ANY);
    tfNgay = new TField();
    tfNgay.keyPressedAny(TField.TYPE_NUMERIC);
    tfNgay.width = 0x46;
    tfNgay.height = mScreen.ITEM_HEIGHT + 2;
    tfNgay.hintText = "Ngày sinh";
    if (a == 1)
    {
        tfNgay.SetText("01");
    }
    tfThang = new TField();
    tfThang.keyPressedAny(TField.TYPE_NUMERIC);
    tfThang.width = 0x46;
    tfThang.height = mScreen.ITEM_HEIGHT + 2;
    tfThang.hintText = "Tháng sinh";
    if (a == 1)
    {
        tfThang.SetText("01");
    }
    tfNam = new TField();
    tfNam.keyPressedAny(TField.TYPE_NUMERIC);
    tfNam.width = 0x46;
    tfNam.height = mScreen.ITEM_HEIGHT + 2;
    tfNam.hintText = "Năm sinh";
    if (a == 1)
    {
        tfNam.SetText("1990");
    }
    tfDiachi = new TField();
    tfDiachi.keyPressedAny(TField.TYPE_ANY);
    tfDiachi.width = 0xdc;
    tfDiachi.height = mScreen.ITEM_HEIGHT + 2;
    tfDiachi.hintText = "Địa chỉ đăng ký thường trú";
    if (a == 1)
    {
        tfDiachi.SetText("123 đường số 1, Quận 1, TP.HCM");
    }
    tfCMND = new TField();
    tfCMND.keyPressedAny(TField.TYPE_NUMERIC);
    tfCMND.width = 0xdc;
    tfCMND.height = mScreen.ITEM_HEIGHT + 2;
    tfCMND.hintText = "Số Chứng minh nhân dân hoặc số hộ chiếu";
    if (a == 1)
    {
        tfCMND.SetText("123456789");
    }
    tfNgayCap = new TField();
    tfNgayCap.keyPressedAny(TField.TYPE_ANY);
    tfNgayCap.width = 0xdc;
    tfNgayCap.height = mScreen.ITEM_HEIGHT + 2;
    tfNgayCap.hintText = "Ngày cấp";
    if (a == 1)
    {
        tfNgayCap.SetText("01/01/2005");
    }
    tfNoiCap = new TField();
    tfNoiCap.keyPressedAny(TField.TYPE_ANY);
    tfNoiCap.width = 0xdc;
    tfNoiCap.height = mScreen.ITEM_HEIGHT + 2;
    tfNoiCap.hintText = "Nơi cấp";
    if (a == 1)
    {
        tfNoiCap.SetText("TP.HCM");
    }
    yt += 0x23;
    isCheck = true;
    focus = 0;
    string cmdText;
    if (GameCanvas.w < 0xc9)
    {
        cmdText = mResources.login2;
    }
    else
    {
        cmdText = mResources.login;
    }
    cmdLogin = new Command(cmdText, GameCanvas.instance, 0xd8e49, null);
    cmdCheck = new Command(mResources.remember, this, 0x7d1, null);
    cmdRes = new Command(mResources.register, this, 0x7d2, null);
    cmdBackFromRegister = new Command(mResources.CANCEL, this, 0x2725, null);
    cmdMenu = new Command(mResources.MENU, this, 0x7d3, null);
    left = cmdMenu;
    if (GameCanvas.isTouch)
    {
        cmdLogin.x = GameCanvas.w / 2 - 100;
        cmdMenu.x = GameCanvas.w / 2 - mScreen.cmdW - 8;
        if (199 < GameCanvas.h)
        {
            cmdLogin.y = GameCanvas.h / 2 - 0x28;
            cmdMenu.y = yLog + 0x6e;
        }
        cmdBackFromRegister.x = GameCanvas.w / 2 + 3;
        cmdBackFromRegister.y = yLog + 0x6e;
        cmdRes.x = GameCanvas.w / 2 - 0x54;
        cmdRes.y = cmdMenu.y;
    }
    wP = 0xaa;
    if (isRes)
    {
        hP = 0x6e;
    }
    else
    {
        hP = 100;
    }
    xP = GameCanvas.hw - wP / 2;
        yP = tfUser.y - 0xf;
        yLog = 5;
        int iVar7 = 0x4c;
        if (0xb8 < GameCanvas.w)
        {
            iVar7 = 0x5c;
        }
        xLog = GameCanvas.w / 2 - iVar7;
        if (GameCanvas.w < 200)
        {
            lY = tfUser.y - 0x1e;
        }
        else
        {
            lY = -0x19;
        }
        tfUser.x = xLog + 10;
        tfUser.y = yLog + 0x14;
        cmdOK = new Command(mResources.OK, this, 0x7d8, null);
        cmdOK.x = 0x104;
        cmdOK.y = GameCanvas.h - 0x3c;
        cmdFogetPass = new Command("Thoát", this, 0x3eb, null);
        cmdFogetPass.x = 0x104;
        cmdFogetPass.y = GameCanvas.h - 0x1e;
        cmdOK.x = GameCanvas.w / 2 - 0x50;
        cmdFogetPass.x = GameCanvas.w / 2 + 10;
        int iVar5 = GameCanvas.h - 0x19;
        cmdOK.y = iVar5;
        cmdFogetPass.y = iVar5;
        center = cmdOK;
        left = cmdFogetPass;
        return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void accountInfoHook() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
protected void doRegister(string a) {
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350 Slot: 6
public override void OnOpen() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x25C300 Offset: 0x25AF00 VA: 0x1025C300
public void savePass() {
  if (defYL != yL) {
    yL = yL + (defYL - yL >> 1);
  }
  return;
}

// RVA: 0x25AEF0 Offset: 0x259AF0 VA: 0x1025AEF0 Slot: 7
public override void keyPress(int a) {
    if (tfUser.isFocused)
    {
        tfUser.keyPressed(a);
    }
    else if (tfNgay.isFocused)
    {
        tfNgay.keyPressed(a);
    }
    else if (tfThang.isFocused)
    {
        tfThang.keyPressed(a);
    }
    else if (tfNam.isFocused)
    {
        tfNam.keyPressed(a);
    }
    else if (tfDiachi.isFocused)
    {
        tfDiachi.keyPressed(a);
    }
    else if (tfCMND.isFocused)
    {
        tfCMND.keyPressed(a);
    }
    else if (tfNoiCap.isFocused)
    {
        tfNoiCap.keyPressed(a);
    }
    else if (tfSodt.isFocused)
    {
        tfSodt.keyPressed(a);
    }
    else if (tfNgayCap.isFocused)
    {
        tfNgayCap.keyPressed(a);
    }
    base.keyPress(a);
}

// RVA: 0x259B70 Offset: 0x258770 VA: 0x10259B70 Slot: 10
public void perform(int a, object b) {
        if (a < 0x7d9)
        {
            switch (a)
            {
                case 1000:
                    if (ServerConfig.dd_hmr == null) { GameCanvas.CloseMenu(); return; }
                    string s = (string)b;
                    try { ServerConfig.dd_hmr.SendPlatformRequest(s); } catch (Exception e) { e.StackTrace.ToString(); }
                    GameCanvas.CloseMenu();
                    return;
                case 0x3e9:
                    GameCanvas.CloseMenu();
                    isRes = false;
                    return;
                case 0x3ea:
                    return;
                case 0x3eb:
                    {
                        Socks5Session session = (Socks5Session)(object)Socks5Session.GetInstance();
                        if (session != null)
                        {
                            session.Close();
                        }
                    }
                    goto case 0x3ec;
                case 0x3ec:
                    if (GameCanvas.serverScr != null)
                    {
                        ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
                    }
                    return;
                case 0x3ed:
                    try { if (ServerConfig.dd_hmr != null) ServerConfig.dd_hmr.SendPlatformRequest("http://ngocrongonline.com"); } catch (Exception e) { e.StackTrace.ToString(); }
                    return;
                default:
                    switch (a)
                    {
                        case 0x7d1:
                            isCheck = !isCheck;
                            return;
                        case 0x7d2:
                            update();
                            return;
                        case 0x7d3:
                            actRegister();
                            return;
                        case 0x7d4:
                            GameCanvas.CloseMenu();
                            GameCanvas.ShowInfo(mResources.regNote);
                            isRes = true;
                            tfNgay.isFocused = false;
                            tfUser.isFocused = true;
                            return;
                        case 0x7d8:
                            if (string.IsNullOrEmpty(tfNgay.text))
                            {
                                GameCanvas.ShowInfo("Vui lòng điền đầy đủ thông tin");
                                return;
                            }
                            if (string.IsNullOrEmpty(tfThang.text))
                            {
                                GameCanvas.ShowInfo("Vui lòng điền đầy đủ thông tin");
                                return;
                            }
                            if (string.IsNullOrEmpty(tfNam.text))
                            {
                                GameCanvas.ShowInfo("Vui lòng điền đầy đủ thông tin");
                                return;
                            }
                            if (string.IsNullOrEmpty(tfSodt.text))
                            {
                                GameCanvas.ShowInfo("Vui lòng điền đầy đủ thông tin");
                                return;
                            }
                            if (string.IsNullOrEmpty(tfUser.text))
                            {
                                GameCanvas.ShowInfo("Vui lòng điền đầy đủ thông tin");
                                return;
                            }
                            GameCanvas.ShowInfo(mResources.PLEASEWAIT);
                            ((Service)(object)Service.GetInstance()).SendLoginData(tfNgay.text, tfThang.text, tfNam.text, string.Empty, string.Empty, string.Empty, string.Empty, tfSodt.text, tfUser.text);
                            return;
                        default:
                            return;
                    }
            }
        }
        else if (a == 4000)
        {
            return;
        }
        else
        {
            if (a != 0x2725)
            {
                return;
            }
            if (isLogin2)
            {
                return;
            }
            isRes = false;
            tfNgay.isFocused = false;
            tfUser.isFocused = true;
            left = cmdMenu;
            return;
        }
}

// RVA: 0x25BA90 Offset: 0x25A690 VA: 0x1025BA90
protected void update() {
        if (string.IsNullOrEmpty(tfUser.text))
        {
            GameCanvas.ShowInfo(mResources.userBlank);
            return;
        }
        tfUser.text.ToCharArray();
        if (string.IsNullOrEmpty(tfNgay.text))
        {
            GameCanvas.ShowInfo(mResources.passwordBlank);
            return;
        }
        if (tfUser.text.Length < 5)
        {
            GameCanvas.ShowInfo(mResources.accTooShort);
            return;
        }
        string error = null;
        bool flag;
        if (mResources.INDONESIA == 2)
        {
            if (tfUser.text.IndexOf("@") == -1)
            {
                error = mResources.emailInvalid;
            }
            else if (tfUser.text.IndexOf(".") == -1)
            {
                error = mResources.emailInvalid;
            }
            flag = false;
        }
        else
        {
            try {
            long.Parse(tfUser.text);
            if (tfUser.text.Length < 8 || 0xc < tfUser.text.Length)
            {
                error = mResources.phoneInvalid;
            }
            else if (!tfUser.text.StartsWith("0") && !tfUser.text.StartsWith("84"))
            {
                error = mResources.phoneInvalid;
            }
            flag = true;
            } catch (Exception) {
            if (tfUser.text.IndexOf("@") == -1)
            {
                error = mResources.emailInvalid;
            }
            else if (tfUser.text.IndexOf(".") == -1)
            {
                error = mResources.emailInvalid;
            }
            flag = false;
            }
        }
        if (error == null)
        {
            string[] arr = new string[7];
            arr[0] = mResources.plsCheckAcc;
            arr[1] = (flag ? mResources.phone : mResources.email) + ": ";
            arr[2] = tfUser.text;
            arr[3] = "\n";
            arr[4] = mResources.password;
            arr[5] = ": ";
            arr[6] = tfNgay.text;
            string text = string.Concat(arr);
            Command cmd1 = new Command(mResources.ACCEPT, this, 4000, null);
            Command cmd2 = new Command(mResources.NO, GameCanvas.instance, 0x22b2, null);
            GameCanvas.msgdlg.setInfo(text, cmd1, null, cmd2);
        }
        else
        {
            GameCanvas.ShowInfo(error);
        }
        GameCanvas.currentDialog = GameCanvas.msgdlg;
}

// RVA: 0x25B670 Offset: 0x25A270 VA: 0x1025B670
public void doChangeTip() {
    SoundMn settings = SoundMn.GetInstance();
        settings.HatToolOption();
        focus = 0;
        tfUser.isFocused = true;
        tfNgay.isFocused = false;
        if (GameCanvas.isTouch)
        {
            tfUser.isFocused = false;
            focus = -1;
        }
        base.UpdateAlt();
}

// RVA: 0x25C4E0 Offset: 0x25B0E0 VA: 0x1025C4E0
public void updateLogo() {
    GameCanvas.CloseMenu();
    GameCanvas.ShowInfo(mResources.regNote);
    isRes = true;
    tfNgay.isFocused = false;
    tfUser.isFocused = true;
}

// RVA: 0x25C490 Offset: 0x25B090 VA: 0x1025C490
public void unLoadScreen() {
    if (isLogin2)
    {
        return;
    }
    isRes = false;
    tfNgay.isFocused = false;
    tfUser.isFocused = true;
    left = cmdMenu;
}

// RVA: 0x25C1C0 Offset: 0x25ADC0 VA: 0x1025C1C0
private void turnOffFocus() {
    string[] num1;
    int n;
    MsgDlg dlg;
  num1 = mResources.stringArray_lde;
  if (num1 == null || num1.Length == 0) {
    return;
  }
  n = tipid + 1;
  tipid = n;
    if (num1.Length <= n || tipid < 0) {
      tipid = 0;
    }
    if (GameCanvas.currentDialog != GameCanvas.msgdlg || GameCanvas.msgdlg == null) {
      return;
    }
    dlg = GameCanvas.msgdlg;
      if (dlg.isWait == false) {
        return;
      }
        dlg.SetText(num1[tipid]);
        return;
}

// RVA: 0x25AFA0 Offset: 0x259BA0 VA: 0x1025AFA0 Slot: 4
public override void Update() {
    if (isContinueToLogin)
    {
        return;
    }
    if (!GameCanvas.isTouch)
    {
        TField focused = null;
        if (tfUser.isFocused)
        {
            focused = tfUser;
        }
        else if (tfNgay.isFocused)
        {
            focused = tfNgay;
        }
        else if (tfThang.isFocused)
        {
            focused = tfThang;
        }
        else if (tfNam.isFocused)
        {
            focused = tfNam;
        }
        else if (tfDiachi.isFocused)
        {
            focused = tfDiachi;
        }
        else if (tfCMND.isFocused)
        {
            focused = tfCMND;
        }
        else if (tfNgayCap.isFocused)
        {
            focused = tfNgayCap;
        }
        else if (tfNoiCap.isFocused)
        {
            focused = tfNoiCap;
        }
        else if (tfSodt.isFocused)
        {
            focused = tfSodt;
        }
        if (focused != null)
        {
            right = focused.button_noc;
        }
    }
    if (!GameCanvas.boolArray_hfq[0x15])
    {
        if (GameCanvas.boolArray_hfq[0x16])
        {
            focus++;
            if (8 < focus)
            {
                focus = 0;
            }
            resetLogo();
        }
    }
    else
    {
        focus--;
        if (focus < 0)
        {
            focus = 8;
        }
        resetLogo();
    }
    if (GameCanvas.boolArray_hfq[0x15] || GameCanvas.boolArray_hfq[0x16])
    {
        GameCanvas.clearKeyPressed();
        if (!isLogin2 || isRes)
        {
            if (focus == 1)
            {
                tfUser.isFocused = false;
                tfNgay.isFocused = true;
            }
            else if (focus == 0)
            {
                tfUser.isFocused = true;
                tfNgay.isFocused = false;
            }
            else
            {
                tfUser.isFocused = false;
                tfNgay.isFocused = false;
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
    if (GameCanvas.isPointerClick)
    {
        bool hit = false;
        if (GameCanvas.isPointer(tfUser.x, tfUser.y, tfUser.width, tfUser.height))
        {
            focus = 0;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfNgay.x, tfNgay.y, tfNgay.width, tfNgay.height))
        {
            focus = 1;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfThang.x, tfThang.y, tfThang.width, tfThang.height))
        {
            focus = 2;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfNam.x, tfNam.y, tfNam.width, tfNam.height))
        {
            focus = 3;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfDiachi.x, tfDiachi.y, tfDiachi.width, tfDiachi.height))
        {
            focus = 4;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfCMND.x, tfCMND.y, tfCMND.width, tfCMND.height))
        {
            focus = 5;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfNgayCap.x, tfNgayCap.y, tfNgayCap.width, tfNgayCap.height))
        {
            focus = 6;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfNoiCap.x, tfNoiCap.y, tfNoiCap.width, tfNoiCap.height))
        {
            focus = 7;
            hit = true;
        }
        else if (GameCanvas.isPointer(tfSodt.x, tfSodt.y, tfSodt.width, tfSodt.height))
        {
            focus = 8;
            hit = true;
        }
        if (hit)
        {
            resetLogo();
        }
    }
    base.Update();
    GameCanvas.clearKeyPressed();
}

// RVA: 0x25C320 Offset: 0x25AF20 VA: 0x1025C320
private void clearAllFieldFocus() {
    tfUser.isFocused = false;
    tfNgay.isFocused = false;
    tfThang.isFocused = false;
    tfNam.isFocused = false;
    tfDiachi.isFocused = false;
    tfCMND.isFocused = false;
    tfNgayCap.isFocused = false;
    tfNoiCap.isFocused = false;
    tfSodt.isFocused = false;
}

// RVA: 0x25C390 Offset: 0x25AF90 VA: 0x1025C390
private void resetLogo() {
    tfUser.isFocused = false;
    tfNgay.isFocused = false;
    tfThang.isFocused = false;
    tfNam.isFocused = false;
    tfDiachi.isFocused = false;
    tfCMND.isFocused = false;
    tfNgayCap.isFocused = false;
    tfNoiCap.isFocused = false;
    tfSodt.isFocused = false;
    TField field = null;
    switch (focus)
    {
        case 0:
            field = tfUser;
            break;
        case 1:
            field = tfNgay;
            break;
        case 2:
            field = tfThang;
            break;
        case 3:
            field = tfNam;
            break;
        case 4:
            field = tfDiachi;
            break;
        case 5:
            field = tfCMND;
            break;
        case 6:
            field = tfNgayCap;
            break;
        case 7:
            field = tfNoiCap;
            break;
        case 8:
            field = tfSodt;
            break;
        default:
            return;
    }
        field.isFocused = true;
}

// RVA: 0x25C480 Offset: 0x25B080 VA: 0x1025C480
public void actRegisterLeft() {
  yL = unchecked((int)0xffffffce);
  return;
}

// RVA: 0x25B780 Offset: 0x25A380 VA: 0x1025B780
protected void actRegister() {
    MyVector vec = new MyVector("vMenu Login");
    vec.Add(new Command(mResources.registerNewAcc, this, 0x7d4, null));
    if (!isLogin2)
    {
        vec.Add(new Command(mResources.selectServer, this, 0x3ec, null));
    }
    vec.Add(new Command(mResources.forgetPass, this, 0x3eb, null));
    vec.Add(new Command(mResources.website, this, 0x3ed, null));
    Command cmd = null;
    if (StorageUtil.ReadInt("lowGraphic") == 1)
    {
        cmd = new Command(mResources.increase_vga, this, 0x2739, null);
    }
    else
    {
        cmd = new Command(mResources.decrease_vga, this, 0x273a, null);
    }
    vec.Add(cmd);
    vec.Add(new Command(mResources.EXIT, GameCanvas.instance, 0x22b5, null));
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x258850 Offset: 0x257450 VA: 0x10258850
static RegisterScreen() { isContinueToLogin = false; isLocal = false; intArray_mti = new int[] { 0, 8, 2, 6, 9 }; }
}


