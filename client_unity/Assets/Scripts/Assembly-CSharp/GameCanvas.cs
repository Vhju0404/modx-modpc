// GameManager — MOD X - H TEAM (ModX_Game).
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


public class GameCanvas : ICommandHandler // TypeDefIndex
{
// Fields
public static long timeNow = 0; // 0x0
public static bool open3Hour; // 0x8
public static bool lowGraphic = false; // 0x9
public static bool serverchat = false; // 0xA
public static bool isMoveNumberPad = true; // 0xB
public static bool isLoading; // 0xC
public static bool isTouch = false; // 0xD
public static bool isTouchControl; // 0xE
public static bool isTouchControlSmallScreen; // 0xF
public static bool isTouchControlLargeScreen; // 0x10
public static bool isConnectFail; // 0x11
public static GameCanvas instance; // 0x14
public static bool[] boolArray_hfq = new bool[30]; // 0x18
public static bool[] boolArray_hfr = new bool[30]; // 0x1C
public static bool[] boolArray_hfs = new bool[30]; // 0x20
public static bool bRun; // 0x24
public static bool isPointerDown; // 0x25
public static bool isPointerClick; // 0x26
public static bool isPointerJustRelease; // 0x27
public static bool isPointerSelect; // 0x28
public static bool isPointerMove; // 0x29
public static int px; // 0x2C
public static int py; // 0x30
public static int pxFirst; // 0x34
public static int pyFirst; // 0x38
public static int pxLast; // 0x3C
public static int pyLast; // 0x40
public static int pxMouse; // 0x44
public static int pyMouse; // 0x48
public static GridCell[] arrPos = new GridCell[4]; // 0x4C
public static int gameTick; // 0x50
public static int taskTick; // 0x54
public static bool isEff1; // 0x58
public static bool isEff2; // 0x59
public static long timeTickEff1; // 0x60
public static long timeTickEff2; // 0x68
public static int w; // 0x70
public static int h; // 0x74
public static int hw; // 0x78
public static int hh; // 0x7C
public static int wd3; // 0x80
public static int hd3; // 0x84
public static int w2d3; // 0x88
public static int h2d3; // 0x8C
public static int w3d4; // 0x90
public static int h3d4; // 0x94
public static int wd6; // 0x98
public static int hd6; // 0x9C
public static mScreen currentScreen; // 0xA0
public static Menu menu = new Menu(); // 0xA4
public static Panel panel; // 0xA8
public static Panel panel2; // 0xAC
public static ChooseCharScr chooseCharScr; // 0xB0
public static LoginScr loginScr; // 0xB4
public static RegisterScreen registerScr; // 0xB8
public static Dialog currentDialog; // 0xBC
public static MsgDlg msgdlg; // 0xC0
public static InputDlg inputDlg; // 0xC4
public static MyVector currentPopup = new MyVector(); // 0xC8
public static int requestLoseCount; // 0xCC
public static MyVector listPoint; // 0xD0
public static DrawUtil paintz; // 0xD4
public static bool isGetResFromServer; // 0xD8
public static Image[] imgBG; // 0xDC
public static int skyColor; // 0xE0
public static int curPos = 0; // 0xE4
public static int[] intArray_hhs; // 0xE8
public static int[] intArray_hht; // 0xEC
public static int planet = 0; // 0xF0
private mGraphics g; // 0x8
public static Image img18; // 0xF4
public static Image[] imgBlue = new Image[7]; // 0xF8
public static Image[] imgViolet = new Image[7]; // 0xFC
public static MyHashTable danhHieu = new MyHashTable(); // 0x100
public static MyVector messageServer = new MyVector(string.Empty); // 0x104
public static bool isPlaySound; // 0x108
private static int clearOldData; // 0x10C
public static int timeOpenKeyBoard; // 0x110
public static bool isFocusPanel2; // 0x114
public static int isRequestMapID = -1; // 0x118
public static long waitingTimeChangeMap; // 0x120
private static int dir_ = -1; // 0x128
private int tickWaitThongBao; // 0xC
public bool isPaintCarret; // 0x10
private static bool isShowErrorForm = false; // 0x12C
public static bool paintBG; // 0x12D
public static int gsskyHeight; // 0x130
public static int gsgreenField1Y; // 0x134
public static int gsgreenField2Y; // 0x138
public static int gshouseY; // 0x13C
public static int gsmountainY; // 0x140
public static int bgLayer0y; // 0x144
public static int bgLayer1y; // 0x148
public static Image imgCloud; // 0x14C
public static Image imgSun; // 0x150
public static Image imgSun2; // 0x154
public static Image imgClear; // 0x158
public static Image[] imgBorder = new Image[3]; // 0x15C
public static Image[] imgSunSpec = new Image[3]; // 0x160
public static int borderConnerW; // 0x164
public static int borderConnerH; // 0x168
public static int borderCenterW; // 0x16C
public static int borderCenterH; // 0x170
public static int[] intArray_hjd; // 0x174
public static int[] intArray_hje; // 0x178
public static int sunX; // 0x17C
public static int sunY; // 0x180
public static int sunX2; // 0x184
public static int sunY2; // 0x188
public static int[] intArray_hjj; // 0x18C
public static int[] intArray_hjk; // 0x190
public static int[] intArray_hjl; // 0x194
public static bool isBoltEff; // 0x198
public static bool boltActive; // 0x199
public static int tBolt; // 0x19C
public static Image imgBgIOS; // 0x1A0
public static int typeBg = -1; // 0x1A4
public static int transY; // 0x1A8
public static int[] intArray_hjs = new int[5]; // 0x1AC
public static int[] intArray_hjt; // 0x1B0
public static int[] intArray_hju; // 0x1B4
public static int yb1; // 0x1B8
public static int yb2; // 0x1BC
public static int yb3; // 0x1C0
public static int nBg = 0; // 0x1C4
public static int lastBg = -1; // 0x1C8
public static int[] intArray_hka = new int[] { 1, 4, 11 }; // 0x1CC
public static int[] intArray_hkb = new int[] { -1 }; // 0x1D0
public static Image imgCaycot; // 0x1D4
public static Image tam; // 0x1D8
public static int typeBackGround = -1; // 0x1DC
public static int saveIDBg = -10; // 0x1E0
public static bool isLoadBGok; // 0x1E4
private static long lastTimePress = 0; // 0x1E8
public static int keyAsciiPress; // 0x1F0
public static int pXYScrollMouse; // 0x1F4
private static Image imgSignal; // 0x1F8
public static MyVector flyTexts = new MyVector(); // 0x1FC
public int longTime; // 0x14
public static long timeBreakLoading; // 0x200
private static string thongBaoTest; // 0x208
public static int xThongBaoTranslate = GameCanvas.w - 0x3c; // 0x20C
public static bool isPointerJustDown = false; // 0x210
private int count; // 0x18
public static bool csWait; // 0x211
public static MyRandom r = new MyRandom(); // 0x214
public static bool isBlackScreen; // 0x218
public static int[] intArray_hkv; // 0x21C
public static int cmdBarX; // 0x220
public static int cmdBarY; // 0x224
public static int cmdBarW; // 0x228
public static int cmdBarH; // 0x22C
public static int cmdBarLeftW; // 0x230
public static int cmdBarRightW; // 0x234
public static int cmdBarCenterW; // 0x238
public static int hpBarX; // 0x23C
public static int hpBarY; // 0x240
public static int hpBarW; // 0x244
public static int expBarW; // 0x248
public static int lvPosX; // 0x24C
public static int moneyPosX; // 0x250
public static int hpBarH; // 0x254
public static int girlHPBarY; // 0x258
public int timeOut; // 0x1C
public int[] intArray_hlm; // 0x20
public int[] intArray_hln; // 0x24
public int[] intArray_hlo; // 0x28
public static int[] intArray_hlp; // 0x25C
public static int[] intArray_hlq; // 0x260
public static int[] intArray_hlr; // 0x264
public static int[] intArray_hls; // 0x268
public static Image[] imgWS; // 0x26C
public static Image imgShuriken; // 0x270
public static Image[][] imgDust; // 0x274
public static bool isResume; // 0x278
public static ServerListScreen serverScr; // 0x27C
public static SelectCharScr _SelectCharScr; // 0x280
public bool resetToLoginScr; // 0x2C
public static int timeLoading; // 0x284
public static long TIMEOUT; // 0x288
public static bool isDragLocked; // 0x290
public static bool pointerMoved; // 0x291

// Methods

// RVA: 0x387C00 Offset: 0x386800 VA: 0x10387C00
public void doResetToLoginScr(mScreen a) {
    try
    {
        SoundMn.GetInstance().HatToolOption();
        LoginScr.isContinueToLogin = false;
        TileMap.bgType = 0;
        TileMap.lastType = 0;
        Char.ResetAll();
        GameScr.checkRemoveImage();
        GameScr.resetAllvector();
        TopNotifyBanner.Stop();
        GameScr.ds_hvx.loadCharId();
        GameScr.ds_hvy.loadCharId();
        GameScr.ds_hvy.cmdChat = null;
        Hint.isShow = false;
        ChatPopup.currChatPopup = null;
        GameScr.initScreenLayout(true, -1, -1);
        GameScr.camX = 100;
        GameCanvas.panel.currentTabIndex = 0;
        GameCanvas.panel.selected = GameCanvas.isTouch ? -1 : 0;
        GameCanvas.panel.setTabPetSkill();
        GameCanvas.panel2 = null;
        GameScr.isPaintReady = true;
        ClanMessage.vMessage.removeAllElements();
        GameScr.entities.removeAllElements();
        GameScr.ll_hpv.removeAllElements();
        GameScr.ll_hpx.removeAllElements();
        GameScr.ll_hpy.removeAllElements();
        TileMap.ll_nqw.removeAllElements();
        BackgroudEffect.vBgEffect.removeAllElements();
        EffecMn.vEff.removeAllElements();
        GameCanvas.menu.showMenu = false;
        GameCanvas.panel.vItemCombine.removeAllElements();
        GameCanvas.panel.isShow = false;
        if (GameCanvas.panel.tabIcon != null)
        {
            GameCanvas.panel.tabIcon.isShow = false;
        }
        Socks5Session.GetInstance().Close();
        Session_ME2.GetInstance().close();
    }
    catch (System.Exception ex)
    {
        mSystem.println("Loi tai doResetToLoginScr " + ex.ToString());
    }
    ServerListScreen.isAutoConect = true;
    ServerListScreen.countDieConnect = 0;
    ServerListScreen.testConnect = -1;
    ServerListScreen.loadScreen = true;
    if (GameCanvas.serverScr == null)
    {
        GameCanvas.serverScr = new ServerListScreen();
    }
    GameCanvas.serverScr.UpdateAlt();
}

// RVA: 0x385140 Offset: 0x383D40 VA: 0x10385140
public static void closeKeyBoard() {
    mGraphics.addYWhenOpenKeyBoard = 0;
    GameCanvas.timeOpenKeyBoard = 0;
    Main.closeKeyBoard();
}

// RVA: 0x386EF0 Offset: 0x385AF0 VA: 0x10386EF0
public void onDisconnected() {
    if (Controller.isConnectionFail) {
        Controller.isConnectionFail = false;
    }
    GameCanvas.isResume = true;
    Socks5Session.GetInstance().clearSendQueue();
    ((Session_ME2)(object)Session_ME2.GetInstance()).NetworkInit();
    ((Socks5Session)(object)Socks5Session.GetInstance()).Close();
    ((Session_ME2)(object)Session_ME2.GetInstance()).close();
    if (Controller.isLoadingData) {
        GameCanvas.startOK(mResources.pls_restart_game_error, 0x22b5, null);
        Controller.isDisconnected = false;
        return;
    }
    ((AutoController)(object)AutoController.instance).Close();
    if (GameCanvas.currentScreen == (object)GameCanvas.serverScr) {
        GameCanvas.CloseMenu();
    } else {
        GameCanvas.serverScr.UpdateAlt();
        GameCanvas.startOK(string.Concat(mResources.maychutathoacmatsong, " [4]"), 0x22b4, null);
    }
    Char.isLoadingMap = false;
    if (Controller.isMain) {
        ServerListScreen.testConnect = 0;
    }
    TileMap.ensureLoaded();
    doResetToLoginScr((ServerListScreen)(object)GameCanvas.serverScr);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void PaintLoading(mGraphics a) { }

// RVA: 0x395B30 Offset: 0x394730 VA: 0x10395B30
public static void ShowAlert(string a) {
  GameCanvas.closeKeyBoard();
  Command cmd = new Command(mResources.CANCEL, GameCanvas.instance, 0x22b2, null);
  GameCanvas.msgdlg.setInfo(a, null, cmd, null);
  GameCanvas.currentDialog = GameCanvas.msgdlg;
  GameCanvas.msgdlg.isWait = true;
}

// RVA: 0x396950 Offset: 0x395550 VA: 0x10396950
public static string ImagePath(string a) {
    if (a.Contains(".png")) {
        return a.Replace(".png", string.Empty);
    }
    return a;
}

// RVA: 0x3935D0 Offset: 0x3921D0 VA: 0x103935D0
public void updateMousePosition(int a, int b) {
  GameCanvas.pxMouse = a;
  GameCanvas.pyMouse = b;
  return;
}

// RVA: 0x387730 Offset: 0x386330 VA: 0x10387730
public static bool isWaiting() {
    if (!TopNotifyBanner.visible) {
        if (GameCanvas.msgdlg != null && GameCanvas.msgdlg.lines != null) {
            if (((System.Collections.Generic.ICollection<string>)GameCanvas.msgdlg.lines).Contains(mResources.PLEASEWAIT)) {
                return true;
            }
        }
        if (!Char.isLoadingMap) {
            return LoginScr.isContinueToLogin;
        }
    }
    return true;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void ClearDialog() { }

// RVA: 0x395A20 Offset: 0x394620 VA: 0x10395A20
public static void ShowInfo(string a) {
  GameCanvas.closeKeyBoard();
  Command cmd = new Command(mResources.OK, GameCanvas.instance, 0x22b2, null);
  GameCanvas.msgdlg.setInfo(a, null, cmd, null);
  GameCanvas.currentDialog = GameCanvas.msgdlg;
}

// RVA: 0x3927E0 Offset: 0x3913E0 VA: 0x103927E0
public void keyReleased(int a) {
    GameCanvas.keyAsciiPress = 0;
    mapKeyPress(a);
}

// RVA: 0x3972F0 Offset: 0x395EF0 VA: 0x103972F0
public static bool isPointerHoldIn(int a, int b, int c, int d) {
    if (GameCanvas.bRun || GameCanvas.isPointerClick) {
        if (a <= GameCanvas.px && GameCanvas.px <= c + a && b <= GameCanvas.py && GameCanvas.py <= d + b) {
            return true;
        }
    }
    return false;
}

// RVA: 0x3851E0 Offset: 0x383DE0 VA: 0x103851E0
public void OpenMenu() {
    try
    {
    if (GameCanvas.isRequestMapID == 2) {
        long now0 = mSystem.CurrentTimeMillis();
        if (GameCanvas.waitingTimeChangeMap < now0 && (GameCanvas.gameTick & 1) == 0) {
            if (GameCanvas.currentScreen != null && GameCanvas.currentScreen == (object)GameScr.getNpcTask()) {
                if (Char.isLoadingMap) {
                    Char.isLoadingMap = false;
                }
                if (ServerListScreen.waitToLogin) {
                    ServerListScreen.waitToLogin = false;
                }
            }
        }
    }
    if (0 < GameCanvas.messageServer.Size()) {
        if (GameCanvas.thongBaoTest == null) {
            GameCanvas.thongBaoTest = (string)GameCanvas.messageServer.Get(0);
            GameCanvas.xThongBaoTranslate = GameCanvas.w - 0x3c;
            GameCanvas.dir_ = -1;
            GameCanvas.messageServer.RemoveAt(0);
        }
    }
    if (GameCanvas.gameTick % 5 == 0) {
        GameCanvas.timeNow = mSystem.CurrentTimeMillis();
    }
    if (!UnityEngine.TouchScreenKeyboard.visible) {
        mGraphics.addYWhenOpenKeyBoard = 0;
        GameCanvas.timeOpenKeyBoard = 0;
    } else {
        GameCanvas.timeOpenKeyBoard = GameCanvas.timeOpenKeyBoard + 1;
        if (10 < GameCanvas.timeOpenKeyBoard) {
            mGraphics.addYWhenOpenKeyBoard = 0x5e;
        }
    }
    long now = mSystem.CurrentTimeMillis();
    if (now - GameCanvas.timeTickEff1 < 0x30c || GameCanvas.isEff1) {
        GameCanvas.isEff1 = false;
    } else {
        GameCanvas.timeTickEff1 = now;
        GameCanvas.isEff1 = true;
    }
    if (now - GameCanvas.timeTickEff2 < 0x1e78 || GameCanvas.isEff2) {
        GameCanvas.isEff2 = false;
    } else {
        GameCanvas.timeTickEff2 = now;
        GameCanvas.isEff2 = true;
    }
    if (0 < GameCanvas.taskTick) {
        GameCanvas.taskTick = GameCanvas.taskTick - 1;
    }
    GameCanvas.gameTick = GameCanvas.gameTick + 1;
    if (10000 < GameCanvas.gameTick) {
        if (20000 < mSystem.CurrentTimeMillis() - GameCanvas.lastTimePress) {
            if (GameCanvas.currentScreen == (object)GameCanvas.loginScr) {
                ServerConfig.dd_hmr.Exit();
            }
        }
        GameCanvas.gameTick = 0;
    }
    if (GameCanvas.currentScreen != null) {
        bool mobileMenuHandled = false;
        if (!Main.isPC && GameCanvas.currentDialog == null && !DialogWindow.instance.isShown) {
            if (GlassAutoMenu.instance.IsShown && GlassAutoMenu.instance.Update()) {
                mobileMenuHandled = true;
            } else if (MobileMenuButton.instance.Update()) {
                mobileMenuHandled = true;
            }
        }
        if (mobileMenuHandled) {
            // Đã xử lý chạm/kéo nút MENU X hoặc bảng Menu Auto 4x8
        } else if (ChatPopup.serverChatPopUp != null) {
            ChatPopup.serverChatPopUp.update();
            ChatPopup.serverChatPopUp.updateKey();
        } else if (ChatPopup.currChatPopup != null) {
            ChatPopup.currChatPopup.update();
            ChatPopup.currChatPopup.updateKey();
        } else if (GameCanvas.currentDialog == null) {
            bool done = false;
            if (GameCanvas.menu.showMenu) {
                GameCanvas.menu.updateMenu();
                GameCanvas.menu.updateMenuKey();
                done = true;
            }
            if (!done && DialogWindow.instance.isShown) {
                DialogWindow.instance.Update();
                done = true;
            }
            if (!done && GlassAutoMenu.instance.IsShown && GlassAutoMenu.instance.Update()) {
                done = true;
            }
            AutoController ac = (AutoController)(object)AutoController.instance;
            if (!done && ac.bh_jon != null && ac.bh_jon.isShow) {
                ac.bh_jon.initChatTextField();
                ac.bh_jon.updateWhenKeyBoardVisible();
                done = true;
            }
            if (!done && GameDialog.instance.isVisible) {
                GameDialog.instance.Update();
                GameDialog.instance.Hide();
                done = true;
            }
            if (!done) {
                Panel gs = (Panel)(object)GameCanvas.panel;
                if (gs.isShow) {
                    gs.updateCombineEff();
                    if (GameCanvas.isPointerHoldIn(gs.X, gs.Y, gs.W, gs.H)) {
                        GameCanvas.isFocusPanel2 = false;
                    }
                    Panel gs2 = (Panel)(object)GameCanvas.panel2;
                    if (gs2 != null && gs2.isShow) {
                        gs2.updateCombineEff();
                        if (GameCanvas.isPointerHoldIn(gs2.X, gs2.Y, gs2.W, gs2.H)) {
                            GameCanvas.isFocusPanel2 = true;
                        }
                    }
                    Panel target = gs2 == null || !GameCanvas.isFocusPanel2 ? gs : gs2;
                    target.updatePanelKeys();
                    bool duiDone = false;
                    if (gs.chatTField != null && gs.chatTField.isShow) {
                        gs.updateChatSoftKeys();
                        duiDone = true;
                    }
                    if (!duiDone && gs2 != null && gs2.chatTField != null && gs2.chatTField.isShow) {
                        gs2.updateChatSoftKeys();
                        duiDone = true;
                    }
                    if (!duiDone) {
                        bool gsHit = GameCanvas.isPointerHoldIn(gs.X, gs.Y, gs.W, gs.H);
                        if (gsHit || gs2 == null || (gs2.isShow && GameCanvas.isPointerHoldIn(gs2.X, gs2.Y, gs2.W, gs2.H))) {
                            gs.updatePanelKeys();
                        }
                    }
                    if (GameCanvas.isPointerHoldIn(gs.X + gs.W, gs.Y, GameCanvas.w + gs.W * -2, gs.H)) {
                        if (GameCanvas.isPointerClick) {
                            if (gs.isDoneCombine) {
                                gs.closePanel();
                            }
                        }
                    }
                }
            }
        } else {
            GameCanvas.currentDialog.Update();
        }
    }
    if (!GameCanvas.isLoading && GameCanvas.currentScreen != null) {
        GameCanvas.currentScreen.unLoad();
    }
    Panel gsx = (Panel)(object)GameCanvas.panel;
    if (gsx != null && !gsx.isShow) {
        if (!DialogWindow.instance.isShown && !GlassAutoMenu.instance.BlocksGameInput() && !MobileMenuButton.instance.BlocksGameInput()) {
            if (ChatPopup.serverChatPopUp == null && GameCanvas.currentScreen != null) {
                GameCanvas.currentScreen.Update();
            }
        }
    }
    Hint.clickMob();
    SoundMn.GetInstance().soundOptionHook();
    NpcActionScheduler.processScheduledAction();
    TopNotifyBanner.Update();
    if (resetToLoginScr) {
        resetToLoginScr = false;
        doResetToLoginScr(GameCanvas.loginScr);
    }
    if (Controller.isConnectOK) {
        if (!Controller.isMain) {
            ((Service)(object)Service.GetInstance()).RequestInfo();
            ((Service)(object)Service.GetInstance()).androidPack2();
        } else {
            ServerListScreen.testConnect = 2;
            ((Service)(object)Service.GetInstance()).setClientType();
            ((Service)(object)Service.GetInstance()).outParty();
        }
        Controller.isConnectOK = false;
        GameCanvas.CloseMenu();
    }
    if (Controller.isDisconnected) {
        if (Controller.isMain) {
            onDisconnected();
        } else {
            if (GameCanvas.currentScreen == (object)GameCanvas.serverScr && !Service.isProxySession) {
                ((ServerListScreen)(object)GameCanvas.serverScr).ConfirmSelection();
            }
            if (GameCanvas.currentScreen == (object)GameCanvas.loginScr && !Service.isProxySession) {
                onDisconnected();
            }
        }
        Controller.isDisconnected = false;
    }
    if (Controller.isConnectionFail) {
        if (Controller.isMain) {
            if (((Socks5Session)(object)Socks5Session.GetInstance()).isReady()) {
                onConnectionFail();
            }
        } else {
            if (GameCanvas.currentScreen == (object)GameCanvas.serverScr) {
                if (ServerListScreen.isGetData && !Service.isProxySession) {
                    ServerListScreen.testConnect = 0;
                    ((ServerListScreen)(object)GameCanvas.serverScr).ConfirmSelection();
                }
            }
            if (GameCanvas.currentScreen == (object)GameCanvas.loginScr && !Service.isProxySession) {
                onConnectionFail();
            }
        }
        Controller.isConnectionFail = false;
    }
    if (Main.isResume) {
        Main.isResume = false;
        if (GameCanvas.currentDialog != null) {
            if (GameCanvas.currentDialog.left != null) {
                if (GameCanvas.currentDialog.left.actionListener != null) {
                    GameCanvas.currentDialog.left.setType();
                }
            }
        }
    }
    if (GameCanvas.currentScreen != null) {
        if (GameCanvas.currentScreen is GameScr) {
            GameCanvas.xThongBaoTranslate = GameCanvas.xThongBaoTranslate + GameCanvas.dir_ * 2;
            if (Panel.imgNew != null && GameCanvas.xThongBaoTranslate - Panel.imgNew.getHeight() < 0x3d) {
                GameCanvas.dir_ = 0;
                tickWaitThongBao = tickWaitThongBao + 1;
                if (0x96 < tickWaitThongBao) {
                    tickWaitThongBao = 0;
                    GameCanvas.thongBaoTest = null;
                }
            }
        }
    }
    if (GameCanvas.currentScreen != null) {
        if (GameCanvas.currentScreen.Equals(GameScr.getNpcTask())) {
            if (GameScr.ds_hvx != null) {
                GameScr.ds_hvx.moveCamera();
            }
            if (GameScr.ds_hvy != null) {
                GameScr.ds_hvy.moveCamera();
            }
        }
    }
    GameCanvas.isPointerJustRelease = false;
    }
    catch (Exception e) {
        UnityEngine.Debug.LogException(e);
    }
}

// RVA: 0x3937B0 Offset: 0x3923B0 VA: 0x103937B0
public void handlePointerMove(int a, int b) {
    GameCanvas.isPointerMove = false;
    GameCanvas.isPointerJustRelease = false;
    if (Res.tan(a - GameCanvas.pxLast) >= 10 || Res.tan(b - GameCanvas.pyLast) >= 10) {
        GameCanvas.isPointerDown = false;
        GameCanvas.bRun = true;
        GameCanvas.isPointerSelect = true;
    }
    if (!(a == GameCanvas.pxLast && b == GameCanvas.pyLast)) {
        GameCanvas.isDragLocked = true;
    }
    GameCanvas.px = a;
    GameCanvas.py = b;
    GameCanvas.curPos = GameCanvas.curPos + 1;
    if (GameCanvas.curPos > 3) {
        GameCanvas.curPos = 0;
    }
    GameCanvas.arrPos[GameCanvas.curPos] = new GridCell(a, b);
}

// RVA: 0x396E20 Offset: 0x395A20 VA: 0x10396E20
public static bool isPaint(int a, int b) {
    if (GameScr.camX <= a && a <= GameScr.camX + GameScr.screenWidth && GameScr.camY <= b && b <= GameScr.screenHeight + 30 + GameScr.camY) {
        return true;
    }
    return false;
}

// RVA: 0x396AA0 Offset: 0x3956A0 VA: 0x10396AA0
public void start() {
    if (!GameCanvas.lowGraphic) {
        GameCanvas.imgWS = new Image[3];
        for (int i = 0; i < 3; i++) {
            GameCanvas.imgWS[i] = GameCanvas.LoadImage(string.Concat("/e/w", i.ToString(), ".png"));
        }
        GameCanvas.intArray_hlp = new int[2];
        GameCanvas.intArray_hlq = new int[2];
        GameCanvas.intArray_hlr = new int[2];
        GameCanvas.intArray_hls = new int[2];
        GameCanvas.intArray_hlr[1] = -1;
        GameCanvas.intArray_hlr[0] = -1;
    }
}

// RVA: 0x394310 Offset: 0x392F10 VA: 0x10394310
public static void updateBG() {
    for (int i = 0; i < GameCanvas.boolArray_hfs.Length; i++) {
        GameCanvas.boolArray_hfs[i] = false;
    }
}

// RVA: 0x393C60 Offset: 0x392860 VA: 0x10393C60
public void handlePointerPress(int a, int b) {
    long var1;
  GameCanvas.pointerMoved = 0 != 0;
  GameCanvas.isDragLocked = 0 != 0;
  GameCanvas.isPointerMove = 0 != 0;
  GameCanvas.isPointerJustRelease = 0 != 0;
  GameCanvas.isPointerClick = 0 != 0;
  GameCanvas.isPointerJustDown = 1 != 0;
  GameCanvas.bRun = 1 != 0;
  GameCanvas.isPointerDown = 0 != 0;
  GameCanvas.isPointerSelect = 0 != 0;
  var1 = mSystem.CurrentTimeMillis();
  GameCanvas.lastTimePress = var1;
  GameCanvas.pxFirst = a;
  GameCanvas.pyFirst = b;
  GameCanvas.pxLast = a;
  GameCanvas.pyLast = b;
  GameCanvas.px = a;
  GameCanvas.py = b;
  return;
}

// RVA: 0x395950 Offset: 0x394550 VA: 0x10395950
public static void CloseMenu() {
    if (GameCanvas.inputDlg != null && GameCanvas.inputDlg.tfInput != null) {
        GameCanvas.inputDlg.tfInput.maxLength = 500;
        GameCanvas.inputDlg.tfInput.setFocus(false);
    }
    GameCanvas.currentDialog = null;
    TopNotifyBanner.Stop();
}

// RVA: 0x395D70 Offset: 0x394970 VA: 0x10395D70
public static void CloseDialog() {
  GameCanvas.closeKeyBoard();
  Char.isLoadingMap = 1 != 0;
  return;
}

// RVA: 0x396160 Offset: 0x394D60 VA: 0x10396160
public static void ShowConfirm(string a, Command b, Command c) {
    GameCanvas.closeKeyBoard();
    GameCanvas.msgdlg.setInfo(a, b, null, c);
    GameCanvas.msgdlg.show();
}

// RVA: 0x3969F0 Offset: 0x3955F0 VA: 0x103969F0
public bool startDust(int a, int b, int c) {
    if (GameCanvas.lowGraphic) {
        return false;
    }
    int idx = a != 1 ? 1 : 0;
    if (intArray_hlo[idx] != -1) {
        return false;
    }
    intArray_hlo[idx] = 0;
    intArray_hlm[idx] = b;
    intArray_hln[idx] = c;
    return true;
}

// RVA: 0x27CA90 Offset: 0x27B690 VA: 0x1027CA90
public static bool isHDVersion() {
  return true;
}

// RVA: 0x387B10 Offset: 0x386710 VA: 0x10387B10
public static void paint_ios_bg(mGraphics a) {
    int num1;
    int num2;
  num1 = a.getClipY();
  num2 = a.GetTranslateX();
  a.Translate(-num1, -num2);
  a.Translate(0, 0);
  a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
  a.Translate(-GameScr.camX, -GameScr.camY);
  return;
}

// RVA: 0x3973F0 Offset: 0x395FF0 VA: 0x103973F0
public static void resetBg() {
  GameCanvas.isPointerDown = false;
  GameCanvas.bRun = false;
  GameCanvas.isPointerJustDown = false;
  GameCanvas.isPointerClick = false;
  GameCanvas.isPointerJustRelease = false;
  GameScr g = GameScr.getNpcTask();
  g.lastClickTime = 0;
  GameScr g2 = GameScr.getNpcTask();
  g2.skillTouchLatch = false;
}

// RVA: 0x3965A0 Offset: 0x3951A0 VA: 0x103965A0
public static Image LoadImage(string a) {
    try
    {
        string path;
        if (Main.isResBase && (a.Contains("mainImage") || a.Contains("pc/"))) {
            path = string.Concat("res_base/x", mGraphics.zoomLevel.ToString(), a);
        } else {
            path = string.Concat(Main.res, "/x", mGraphics.zoomLevel.ToString(), a);
        }
        return Image.createImage(GameCanvas.ImagePath(path));
    }
    catch (System.Exception ex)
    {
        return null;
    }
}

// RVA: 0x393630 Offset: 0x392230 VA: 0x10393630
public void scrollMouse(int a) {
    GameCanvas.pXYScrollMouse = a;
    if (a == 0) {
        return;
    }
    if (GameCanvas.currentScreen is GameScr) {
        if (DialogWindow.instance.isShown) {
            DialogWindow.instance.scrollBy(a);
            return;
        }
        if (GlassAutoMenu.instance.IsShown) {
            GlassAutoMenu.instance.ScrollBy(a);
            return;
        }
    }
    if (GameCanvas.panel != null && ((Panel)(object)GameCanvas.panel).isShow) {
        ((Panel)(object)GameCanvas.panel).scrollByMouseWheel(a);
    }
    if (GameCanvas.panel2 != null && ((Panel)(object)GameCanvas.panel2).isShow) {
        ((Panel)(object)GameCanvas.panel2).scrollByMouseWheel(a);
    }
}

// RVA: 0x388370 Offset: 0x386F70 VA: 0x10388370
public static void PaintBox(mGraphics a, int b, int c, int d, int e, int f, int g_arg) {
    int num1;
  a.SetGray(b);
  num1 = GameScr.camY;
  if (GameCanvas.h < num1) {
    num1 = GameCanvas.h;
  }
  if (g_arg == 0) {
    num1 = 0;
  }
  else {
    d = d - (num1 >> ((byte)g_arg & 0x1f));
    num1 = num1 >> ((byte)g_arg & 0x1f);
  }
  a.FillRect(c, d, e, f + num1);
  return;
}

// RVA: 0x395FE0 Offset: 0x394BE0 VA: 0x10395FE0
public static void ShowMenu(string a, int b, object c, int d, object e) {
    GameCanvas.closeKeyBoard();
    Command cmd1 = new Command(mResources.YES, GameCanvas.instance, b, c);
    Command cmd2 = new Command(string.Empty, GameCanvas.instance, b, c);
    Command cmd3 = new Command(mResources.NO, GameCanvas.instance, d, e);
    GameCanvas.msgdlg.setInfo(a, cmd1, cmd2, cmd3);
    GameCanvas.msgdlg.show();
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void UpdateAll() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void resetBgHook() { }

// RVA: 0x396200 Offset: 0x394E00 VA: 0x10396200
public static void ShowNotify(string a) {
  GameCanvas.thongBaoTest = a;
  GameCanvas.xThongBaoTranslate = GameCanvas.w + -0x3c;
  GameCanvas.dir_ = unchecked((int)0xffffffff);
  return;
}

// RVA: 0x391370 Offset: 0x38FF70 VA: 0x10391370
private static void SetSub(int a) {
    for (int i = 0; i < GameCanvas.intArray_hka.Length; i++) {
        if (a == GameCanvas.intArray_hka[i]) {
            if (Res.random_Am(0, 2) == 0) {
                BackgroudEffect.SetWeather(0);
                return;
            }
        }
    }
}

// RVA: 0x3974C0 Offset: 0x3960C0 VA: 0x103974C0
public static bool IsOnline() {
    if (!Char.isLoadingMap) {
        if (!LoginScr.isContinueToLogin) {
            if (!ServerListScreen.waitToLogin) {
                if (!ServerListScreen.isWait) {
                    return SelectCharScr.isWait;
                }
            }
        }
    }
    return true;
}

// RVA: 0x384080 Offset: 0x382C80 VA: 0x10384080
public void LoadAuraImages() {
    try
    {
    MotherCanvas.instance.config_db = this;
    GameCanvas.w = MotherCanvas.instance.getWidthz();
    GameCanvas.h = MotherCanvas.instance.getHeightz();
    GameCanvas.hw = GameCanvas.w / 2;
    GameCanvas.hh = GameCanvas.h / 2;
    GameCanvas.isTouch = true;
    if (0xef < GameCanvas.w) {
        GameCanvas.isTouchControl = true;
    }
    if (GameCanvas.w < 0x140) {
        GameCanvas.isTouchControlSmallScreen = true;
    }
    if (0x13f < GameCanvas.w) {
        GameCanvas.isTouchControlLargeScreen = true;
    }
    GameCanvas.msgdlg = new MsgDlg();
    if (GameCanvas.h < 0xa1) {
        DrawUtil.bottomMargin = 0xf;
        mScreen.cmdH = 0x11;
    }
    GameScr.staticUnusedInt = (GameCanvas.h < GameCanvas.w ? GameCanvas.w : GameCanvas.h) + 0x14;
    GameCanvas.instance = this;
    mFont.InitFonts();
    mScreen.ITEM_HEIGHT = mFont.tahoma_8b.GetFontHeight() + 8;
    GameCanvas.paintz = new DrawUtil();
    loadDust();
    start();
    GameCanvas.panel = (Panel)(object)new MainGameScreen();
    GameCanvas.imgShuriken = GameCanvas.LoadImage("/mainImage/myTexture2df.png");
    int clientType = StorageUtil.ReadInt("clienttype");
    if (clientType != -1) {
        if (clientType < 8) {
            mSystem.clientType = clientType;
        } else {
            StorageUtil.SaveValue("clienttype", mSystem.clientType);
        }
    }
    if (mSystem.clientType == 7) {
        string fake = StorageUtil.ReadText("fake");
        if (fake == null || string.Equals(StorageUtil.ReadText("fake"), string.Empty)) {
            GameCanvas.imgShuriken = GameCanvas.LoadImage("/mainImage/wait.png");
        }
    }
    GameCanvas.imgClear = GameCanvas.LoadImage("/mainImage/myTexture2der.png");
    GameCanvas.img18 = GameCanvas.LoadImage("/mainImage/18+.png");
    for (int i = 0; i < 3; i++) {
        GameCanvas.imgBorder[i] = GameCanvas.LoadImage(string.Concat("/mainImage/myTexture2dbd", i.ToString(), ".png"));
    }
    GameCanvas.borderConnerW = mGraphics.getImageWidth(GameCanvas.imgBorder[0]);
    GameCanvas.borderConnerH = mGraphics.GetImageHeight(GameCanvas.imgBorder[0]);
    GameCanvas.borderCenterW = mGraphics.getImageWidth(GameCanvas.imgBorder[1]);
    GameCanvas.borderCenterH = mGraphics.GetImageHeight(GameCanvas.imgBorder[1]);
    Char.isPaintAura = StorageUtil.ReadInt("isPaintAura") != 0;
    Char.isPaintAura2 = StorageUtil.ReadInt("isPaintAura2") != 0;
    Res.InitTables();
    SmallImage.createEmptyImage();
    Panel.WIDTH_PANEL = 200;
    if (GameCanvas.w < Panel.WIDTH_PANEL) {
        Panel.WIDTH_PANEL = GameCanvas.w;
    }
    InfoMe.GetInstance().update();
    Command.btn0left = GameCanvas.LoadImage("/mainImage/btn0left.png");
    Command.btn0mid = GameCanvas.LoadImage("/mainImage/btn0mid.png");
    Command.btn0right = GameCanvas.LoadImage("/mainImage/btn0right.png");
    Command.btn1left = GameCanvas.LoadImage("/mainImage/btn1left.png");
    Command.btn1mid = GameCanvas.LoadImage("/mainImage/btn1mid.png");
    Command.btn1right = GameCanvas.LoadImage("/mainImage/btn1right.png");
    GameCanvas.serverScr = new ServerListScreen();
    GameCanvas.img18 = GameCanvas.LoadImage("/mainImage/18+.png");
    for (int i = 0; i < 7; i++) {
        GameCanvas.imgBlue[i] = GameCanvas.LoadImage(string.Concat("/effectdata/blue/", i.ToString(), ".png"));
        GameCanvas.imgViolet[i] = GameCanvas.LoadImage(string.Concat("/effectdata/violet/", i.ToString(), ".png"));
    }
    ServerListScreen.CheckBack_ServerListScreen();
    GameCanvas.loginScr = new LoginScr();
    GameCanvas._SelectCharScr = new SelectCharScr();
    }
    catch (Exception ex) {
        UnityEngine.Debug.LogError(ex);
    }
}

// RVA: 0x391520 Offset: 0x390120 VA: 0x10391520
public void keyPressed(int a) {
    if (GameCanvas.currentDialog != null) {
        GameCanvas.currentDialog.keyPress(a);
        GameCanvas.keyAsciiPress = 0;
        return;
    }
    if (DialogWindow.instance.isShown) {
        DialogWindow.instance.handleKeyPress(a);
        return;
    }
    if (GlassAutoMenu.instance.IsShown && a == 0x78) {
        GlassAutoMenu.instance.Close();
        return;
    }
    if (GameCanvas.currentScreen != null) {
        GameCanvas.currentScreen.keyPress(a);
    }
    bool[] hfs = GameCanvas.boolArray_hfs;
    bool[] hfq = GameCanvas.boolArray_hfq;
    switch (a) {
        case -39:
        case -38:
        case -4:
        case -3:
        case 10:
        case -5:
        case -2:
        case -1:
            if ((GameCanvas.currentScreen is GameScr || GameCanvas.currentScreen is CrackBallScr) && Char.GetChar().isAttack) {
                GameCanvas.updateBG();
                GameCanvas.clearKeyPressed();
                return;
            }
            break;
    }
    switch (a) {
        case -39:
        case -1:
            hfs[0x15] = true;
            hfq[0x15] = true;
            break;
        case -38:
        case -2:
            hfs[0x16] = true;
            hfq[0x16] = true;
            break;
        case -26:
            hfs[0x10] = true;
            hfq[0x10] = true;
            break;
        case -22:
        case -7:
            hfs[0xd] = true;
            hfq[0xd] = true;
            break;
        case -21:
        case -6:
            hfs[0xc] = true;
            hfq[0xc] = true;
            break;
        case -8:
            hfs[0xe] = true;
            hfq[0xe] = true;
            break;
        case 10:
        case -5:
            hfs[0x19] = true;
            hfq[0x19] = true;
            hfs[0xf] = true;
            hfq[0xf] = true;
            break;
        case -4:
            hfs[0x18] = true;
            hfq[0x18] = true;
            break;
        case -3:
            hfs[0x17] = true;
            hfq[0x17] = true;
            break;
        case 0x23:
            hfs[0xb] = true;
            hfq[0xb] = true;
            break;
        case 0x2a:
            hfs[0xa] = true;
            hfq[0xa] = true;
            break;
        case 0x30:
            hfs[0] = true;
            hfq[0] = true;
            break;
        case 0x31:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[1] = true;
            hfq[1] = true;
            break;
        case 0x32:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[2] = true;
            hfq[2] = true;
            break;
        case 0x33:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[3] = true;
            hfq[3] = true;
            break;
        case 0x34:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[4] = true;
            hfq[4] = true;
            break;
        case 0x35:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[5] = true;
            hfq[5] = true;
            break;
        case 0x36:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[6] = true;
            hfq[6] = true;
            break;
        case 0x38:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[8] = true;
            hfq[8] = true;
            break;
        case 0x37:
            hfs[7] = true;
            hfq[7] = true;
            break;
        case 0x39:
            hfs[9] = true;
            hfq[9] = true;
            break;
        case 0x71:
            hfs[0x11] = true;
            hfq[0x11] = true;
            break;
    }
}

// RVA: 0x397230 Offset: 0x395E30 VA: 0x10397230
public static void paintShukiren(int a, int b, mGraphics c) {
    c.DrawImageClipAlt(GameCanvas.imgShuriken, 0, (GameCanvas.gameTick % 9) * 16, 16, 16, 0, a, b, mGraphics.VCENTER | mGraphics.HCENTER);
}

// RVA: 0x396D50 Offset: 0x395950 VA: 0x10396D50
public void updateDust() {
    if (!GameCanvas.lowGraphic)
    {
        for (int i = 0; i < 2; i++)
        {
            if (intArray_hlo[i] != -1)
            {
                intArray_hlo[i] = intArray_hlo[i] + 1;
                if (4 < intArray_hlo[i])
                {
                    intArray_hlo[i] = -1;
                }
                if (i == 0)
                {
                    intArray_hlm[0] = intArray_hlm[0] - 1;
                }
                else
                {
                    intArray_hlm[i] = intArray_hlm[i] + 1;
                }
                intArray_hln[i] = intArray_hln[i] - 1;
            }
        }
    }
}

// RVA: 0x382060 Offset: 0x380C60 VA: 0x10382060 Slot: 4
public void perform(int a, object b) {
    switch (a) {
        case 100001: {
            ((Service)(object)Service.GetInstance()).sendFlag(0, -1);
            TopNotifyBanner.Start();
            return;
        }
        case 100002: {
            if (GameCanvas.loginScr == null) {
                GameCanvas.loginScr = new LoginScr();
            }
            GameCanvas.loginScr.OpenAccountManager();
            return;
        }
        case 100003:
        case 100004: {
            return;
        }
        case 100005: {
            Char ch = Char.GetChar();
            if (ch.status == 0xe) {
                GameCanvas.ShowInfo(mResources.can_not_do_when_die);
                return;
            }
            ((Service)(object)Service.GetInstance()).requestChangeMap();
            return;
        }
        case 100006: {
            mSystem.endKey();
            return;
        }
        case 100016: {
            ServerListScreen.SetConnected(0x11, false);
            GameCanvas.instance.doResetToLoginScr((ServerListScreen)(object)GameCanvas.serverScr);
            ServerListScreen.waitToLogin = true;
            GameCanvas.CloseMenu();
            return;
        }
        case 101023: {
            return;
        }
        case 101024: {
            mSystem.println("output 101024");
            GameCanvas.CloseMenu();
            return;
        }
        case 101025: {
            GameCanvas.CloseMenu();
            if (!ServerListScreen.loadScreen) {
                ((ServerListScreen)(object)GameCanvas.serverScr).switchToMe2();
                return;
            }
            ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
            return;
        }
        case 101026: {
            mSystem.endKey();
            return;
        }
        case 888361: {
            if (GameCanvas.inputDlg == null || GameCanvas.inputDlg.tfInput == null) {
                GameCanvas.CloseMenu();
                return;
            }
            string s = GameCanvas.inputDlg.tfInput.text;
            GameCanvas.CloseMenu();
            if (string.IsNullOrEmpty(s) || s.Length < 6) {
                GameCanvas.ShowInfo(mResources.ALERT_PRIVATE_PASS_1);
                return;
            }
            int passVal;
            if (!int.TryParse(s, out passVal)) {
                GameCanvas.ShowInfo(mResources.ALERT_PRIVATE_PASS_2);
                return;
            }
            ((Service)(object)Service.GetInstance()).tradeInvite(passVal);
            return;
        }
        case 888391: {
            string s = b as string;
            GameCanvas.CloseMenu();
            int passVal;
            if (!int.TryParse(s, out passVal)) {
                GameCanvas.ShowInfo(mResources.ALERT_PRIVATE_PASS_2);
                return;
            }
            ((Service)(object)Service.GetInstance()).requestPlayerById(passVal);
            return;
        }
        case 888392: {
            ((Service)(object)Service.GetInstance()).doMenu(4, GameCanvas.menu.menuSelectedItem, 0);
            return;
        }
        case 888393: {
            if (GameCanvas.loginScr == null) {
                GameCanvas.loginScr = new LoginScr();
            }
            GameCanvas.loginScr.actRegisterLeft();
            Main.closeKeyBoard();
            return;
        }
        case 888394:
        case 888395:
        case 888396: {
            GameCanvas.CloseMenu();
            return;
        }
        case 888397: {
            return;
        }
        case 999: {
            TileMap.ensureLoaded();
            GameCanvas.CloseMenu();
            return;
        }
        case 8881: {
            string s = (string)b;
            if (ServerConfig.dd_hmr != null) {
                mSystem.println("PLATFORM REQUEST: " + s);
                try {
                    UnityEngine.Application.OpenURL(s);
                } catch (Exception) {
                }
            }
            GameCanvas.currentDialog = null;
            return;
        }
        case 8882: {
            TopNotifyBanner.Stop();
            GameCanvas.currentDialog = null;
            ServerListScreen.isAutoConect = false;
            ServerListScreen.countDieConnect = 0;
            return;
        }
        case 8884: {
            GameCanvas.CloseMenu();
            if (GameCanvas.serverScr == null) {
                GameCanvas.serverScr = new ServerListScreen();
            }
            ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
            if (!ServerListScreen.loadScreen) {
                ServerListScreen.updateDeleteData();
            }
            return;
        }
        case 8885: {
            GameCanvas.CloseMenu();
            Main.exit();
            return;
        }
        case 8886: {
            GameCanvas.CloseMenu();
            string s = (string)b;
            ((Service)(object)Service.GetInstance()).searchPlayerByName(s);
            return;
        }
        case 8887: {
            GameCanvas.CloseMenu();
            int v = (int)b;
            ((Service)(object)Service.GetInstance()).testInvite(v);
            return;
        }
        case 8888: {
            int v = (int)b;
            ((Service)(object)Service.GetInstance()).messagePlayerMenu(v);
            GameCanvas.CloseMenu();
            return;
        }
        case 8889: {
            string s = (string)b;
            GameCanvas.CloseMenu();
            ((Service)(object)Service.GetInstance()).getPlayerByName(s);
            return;
        }
        case 9000: {
            GameCanvas.CloseMenu();
            SplashScr.imgLogo = null;
            SmallImage.loadBigRMS();
            ServerListScreen.bigOk = true;
            ServerListScreen.loadScreen = true;
            GameScr gc = GameScr.getNpcTask();
            gc.loadDefaultonScreenSkill();
            if (GameCanvas.currentScreen == (object)GameCanvas.loginScr) {
                return;
            }
            ((ServerListScreen)(object)GameCanvas.serverScr).Set_UI_New();
            return;
        }
        case 9999: {
            GameCanvas.CloseMenu();
            if (!Socks5Session.GetInstance().IsConnected()) {
                Socks5Session.GetInstance().Connect(ServerConfig.version, ServerConfig.serverPort);
            }
            ((Service)(object)Service.GetInstance()).setClientType();
            if (GameCanvas.loginScr == null) {
                GameCanvas.loginScr = new LoginScr();
            }
            GameCanvas.loginScr.actRegisterLeft();
            return;
        }
        case 88810: {
            int v = (int)b;
            GameCanvas.CloseMenu();
            ((Service)(object)Service.GetInstance()).partyInvite(v);
            return;
        }
        case 88811: {
            GameCanvas.CloseMenu();
            ((Service)(object)Service.GetInstance()).requestGameInfo();
            return;
        }
        case 88814: {
            Item[] arr = (Item[])b;
            GameCanvas.CloseMenu();
            ((Service)(object)Service.GetInstance()).sendItemList(arr);
            return;
        }
        case 88817:
        case 88822: {
            Char ch = Char.GetChar();
            if (ch == null || ch.npcFocus == null || ch.npcFocus.template == null) {
                return;
            }
            ChatPopup.CreateSimple(string.Empty, 1, ch.npcFocus);
            Service svc = (Service)(object)Service.GetInstance();
            svc.doMenu(ch.npcFocus.template.npcTemplateId, GameCanvas.menu.menuSelectedItem, 0);
            return;
        }
        case 88818: {
            short sh = (short)b;
            if (GameCanvas.inputDlg != null && GameCanvas.inputDlg.tfInput != null) {
                Service svc = (Service)(object)Service.GetInstance();
                svc.sendDialogInput(sh, GameCanvas.inputDlg.tfInput.text);
            }
            GameCanvas.CloseMenu();
            return;
        }
        case 88819: {
            short sh = (short)b;
            ((Service)(object)Service.GetInstance()).confirmDialog(sh);
            return;
        }
        case 88820: {
            string[] arr = (string[])b;
            Char ch = Char.GetChar();
            if (ch == null || ch.npcFocus == null || ch.npcFocus.template == null || arr == null) {
                return;
            }
            int menuX = GameCanvas.menu.menuSelectedItem;
            if (arr.Length < 2) {
                ChatPopup.CreateSimple(string.Empty, 1, ch.npcFocus);
                Service svc = (Service)(object)Service.GetInstance();
                svc.doMenu(ch.npcFocus.template.npcTemplateId, menuX, 0);
                return;
            }
            MyVector vec = new MyVector();
            for (int i = 0; i < arr.Length - 1; i++) {
                vec.Add(new Command(arr[i + 1], GameCanvas.instance, 88821, menuX));
            }
            GameCanvas.menu.OpenMenu(vec, 3);
            return;
        }
        case 88821: {
            int v = (int)b;
            Char ch = Char.GetChar();
            if (ch == null || ch.npcFocus == null || ch.npcFocus.template == null) {
                return;
            }
            ChatPopup.CreateSimple(string.Empty, 1, ch.npcFocus);
            Service svc = (Service)(object)Service.GetInstance();
            svc.doMenu(ch.npcFocus.template.npcTemplateId, v, GameCanvas.menu.menuSelectedItem);
            return;
        }
        case 88823: {
            GameCanvas.ShowInfo(mResources.SENTMSG);
            return;
        }
        case 88824: {
            GameCanvas.ShowInfo(mResources.NOSENDMSG);
            return;
        }
        case 88825: {
            GameCanvas.startOKDlg(mResources.sendMsgSuccess, false);
            return;
        }
        case 88826: {
            GameCanvas.startOKDlg(mResources.cannotSendMsg, false);
            return;
        }
        case 88827: {
            GameCanvas.ShowInfo(mResources.sendGuessMsgSuccess);
            return;
        }
        case 88828: {
            GameCanvas.ShowInfo(mResources.sendMsgFail);
            return;
        }
        case 88829: {
            if (GameCanvas.inputDlg == null || GameCanvas.inputDlg.tfInput == null) {
                return;
            }
            string s = GameCanvas.inputDlg.tfInput.text;
            if (string.IsNullOrEmpty(s)) {
                return;
            }
            ((Service)(object)Service.GetInstance()).gotoPlayerByName(s, (int)b);
            TopNotifyBanner.Start();
            return;
        }
        case 88836: {
            GameCanvas.inputDlg.tfInput.maxLength = 6;
            GameCanvas.inputDlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.ACCEPT, GameCanvas.instance, 888361, null), TField.TYPE_NUMERIC);
            return;
        }
        case 88837: {
            if (GameCanvas.inputDlg == null || GameCanvas.inputDlg.tfInput == null) {
                GameCanvas.CloseMenu();
                return;
            }
            string s = GameCanvas.inputDlg.tfInput.text;
            GameCanvas.CloseMenu();
            int donateVal;
            if (s != null && int.TryParse(s.Trim(), out donateVal)) {
                ((Service)(object)Service.GetInstance()).clanDonate(donateVal);
            }
            return;
        }
        case 88839: {
            if (GameCanvas.inputDlg == null || GameCanvas.inputDlg.tfInput == null) {
                GameCanvas.CloseMenu();
                return;
            }
            string s = GameCanvas.inputDlg.tfInput.text;
            GameCanvas.CloseMenu();
            if (string.IsNullOrEmpty(s) || s.Length < 6) {
                GameCanvas.ShowInfo(mResources.ALERT_PRIVATE_PASS_1);
                return;
            }
            GameCanvas.closeKeyBoard();
            try {
                GameCanvas.msgdlg.setInfo(mResources.cancelAccountProtection, new Command(mResources.YES, GameCanvas.instance, 888391, s), new Command(string.Empty, GameCanvas.instance, 888391, s), new Command(mResources.NO, GameCanvas.instance, 8882, null));
                GameCanvas.msgdlg.show();
            } catch (Exception) {
                GameCanvas.ShowInfo(mResources.ALERT_PRIVATE_PASS_2);
            }
            return;
        }
    }
}

// RVA: 0x3872C0 Offset: 0x385EC0 VA: 0x103872C0
public void onConnectionFail() {
    string detail = (!Main.isPC && !string.IsNullOrEmpty(MobileTcpConnector.LastError))
        ? ("\n" + MobileTcpConnector.LastError)
        : string.Empty;
    if (GameCanvas.currentScreen != null && GameCanvas.currentScreen.Equals(SplashScr.instance)) {
        GameCanvas.startOK(string.Concat(mResources.maychutathoacmatsong, " [1]", detail), 0x22b4, null);
        return;
    }
    Socks5Session.GetInstance().clearSendQueue();
    ((Session_ME2)(object)Session_ME2.GetInstance()).NetworkInit();
    ServerListScreen.isWait = false;
    if (Controller.isLoadingData) {
        GameCanvas.startOK(string.Concat(mResources.maychutathoacmatsong, " [2]", detail), 0x22b4, null);
        Controller.isConnectionFail = false;
        return;
    }
    GameCanvas.isResume = true;
    LoginScr.isContinueToLogin = false;
    if (ServerListScreen.serverNames_mwp != null && ServerListScreen.ipSelect >= 0 && ServerListScreen.ipSelect < ServerListScreen.serverNames_mwp.Length) {
        LoginScr.serverName = ServerListScreen.serverNames_mwp[ServerListScreen.ipSelect];
    }
    if (GameCanvas.currentScreen == (object)GameCanvas.serverScr) {
        GameCanvas.CloseMenu();
        ServerListScreen.loadScreen = true;
        ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
    } else {
        ServerListScreen.countDieConnect = 0;
    }
    Char.isLoadingMap = false;
    if (Controller.isMain) {
        ServerListScreen.testConnect = 0;
    }
    TileMap.ensureLoaded();
}

// RVA: 0x381E80 Offset: 0x380A80 VA: 0x10381E80
public GameCanvas() {
    g = new mGraphics();
    count = 1;
    int lang = StorageUtil.ReadInt("languageVersion");
    if (lang == -1) {
        StorageUtil.SaveValue("languageVersion", 2);
    } else if (lang != 2) {
        Main.main.ApplySavedSettings();
        StorageUtil.SaveValue("languageVersion", 2);
    }
    int hmo = StorageUtil.ReadInt(ServerConfig.text_hmo);
    GameCanvas.clearOldData = hmo;
    if (GameCanvas.clearOldData != 1) {
        Main.main.ApplySavedSettings();
        StorageUtil.SaveValue(ServerConfig.text_hmo, 1);
    }
    LoadAuraImages();
}

// RVA: 0x395C50 Offset: 0x394850 VA: 0x10395C50
public static void startOKDlg(string a, bool b)
{
    GameCanvas.closeKeyBoard();
    Command cmd = new Command(mResources.CANCEL, GameCanvas.instance, 0x22b2, null);
    GameCanvas.msgdlg.setInfo(a, null, cmd, null);
    GameCanvas.currentDialog = GameCanvas.msgdlg;
    GameCanvas.msgdlg.isWait = true;
}

// RVA: 0x392850 Offset: 0x391450 VA: 0x10392850
public void mapKeyPress(int a) {
    bool[] hfs = GameCanvas.boolArray_hfs;
    bool[] hfr = GameCanvas.boolArray_hfr;
    bool[] hfq = GameCanvas.boolArray_hfq;
    switch (a) {
        case -39:
        case -2:
            hfs[0x16] = false;
            break;
        case -38:
        case -1:
            hfs[0x15] = false;
            break;
        case -26:
            hfs[0x10] = false;
            break;
        case -22:
        case -7:
            hfs[0xd] = false;
            hfr[0xd] = true;
            break;
        case -21:
        case -6:
            hfs[0xc] = false;
            hfr[0xc] = true;
            break;
        case -8:
            hfs[0xe] = false;
            break;
        case 10:
        case -5:
            hfs[0x19] = false;
            hfr[0x19] = true;
            hfs[0xf] = true;
            hfq[0xf] = true;
            break;
        case -4:
            hfs[0x18] = false;
            break;
        case -3:
            hfs[0x17] = false;
            break;
        case 0x23:
            hfs[0xb] = false;
            hfr[0xb] = true;
            break;
        case 0x2a:
            hfs[0xa] = false;
            hfr[0xa] = true;
            break;
        case 0x30:
            hfs[0] = false;
            hfr[0] = true;
            break;
        case 0x31:
        case 0x32:
        case 0x33:
        case 0x34:
        case 0x35:
        case 0x36:
        case 0x38:
            if (GameCanvas.currentScreen != (object)CrackBallScr.instance) {
                if (GameCanvas.currentScreen != (object)GameScr.instance) {
                    return;
                }
                if (!GameCanvas.isMoveNumberPad) {
                    return;
                }
                if (ChatTextField.Instance().isShow) {
                    return;
                }
            }
            hfs[a - 0x30] = false;
            hfr[a - 0x30] = true;
            break;
        case 0x37:
            hfs[7] = false;
            hfr[7] = true;
            break;
        case 0x39:
            hfs[9] = false;
            hfr[9] = true;
            break;
        case 0x71:
            hfs[0x11] = false;
            hfr[0x11] = true;
            break;
    }
}

// RVA: 0x391480 Offset: 0x390080 VA: 0x10391480
public void keyReleasedz(int a) {
    GameCanvas.lastTimePress = mSystem.CurrentTimeMillis();
    GameCanvas.keyAsciiPress = a;
    keyPressed(a);
}

// RVA: 0x3899A0 Offset: 0x3885A0 VA: 0x103899A0
public static void PaintMenu(mGraphics a) {
    if (!GameCanvas.isLoadBGok) {
        a.SetGray(0);
        a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
    }
    if (Char.isLoadingMap) {
        return;
    }
    int scrW = GameScr.screenWidth;
    a.Translate(-a.getClipY(), -a.GetTranslateX());
    if (mGraphics.zoomLevel != 1) {
        if (!GameCanvas.lowGraphic) {
            AutoBackgroundModule abm = (AutoBackgroundModule)(object)AutoBackgroundModule.instance;
            if (!abm.flagHideGameBackground.value) {
                a.SetGray(0);
                a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                try {
                if (!GameCanvas.paintBG) {
                    a.SetGray(0x235653);
                    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                    if (GameCanvas.tam != null) {
                        int tamW = mGraphics.getImageWidth(GameCanvas.tam);
                        if (tamW > 0) {
                            int x = -((GameScr.camX >> 2) % tamW);
                            while (GameScr.screenWidth > x) {
                                a.DrawImageSimple(GameCanvas.tam, x, GameCanvas.h / 2 + (GameScr.camY >> 3) - 0x32, 0);
                                x = x + tamW;
                            }
                        }
                    }
                a.SetGray(0x4d9677);
                    int tamH = mGraphics.GetImageHeight(GameCanvas.tam);
                    a.FillRect(0, GameCanvas.h / 2 - 0x32 + (GameScr.camY >> 3) + tamH, scrW, GameCanvas.h);
                    return;
                }
                if (GameCanvas.currentScreen == (object)GameScr.getNpcTask()) {
                    int m = TileMap.mapID;
                    if (m != 0xac && (m == 0x89 || m == 0x73 || m == 0x75 || m == 0x76 || m == 0x78 || TileMap.isMapDouble)) {
                        a.SetGray(0);
                        a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                        return;
                    }
                    if (m == 0x8a) {
                        a.SetGray(0x676767);
                        a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                        return;
                    }
                }
                switch (GameCanvas.typeBg) {
                    case 0: {
                        GameCanvas.PaintBar(a, 4, 6, GameCanvas.intArray_hjt[3], GameCanvas.intArray_hju[3]);
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 1: {
                        GameCanvas.PaintBar(a, 4, 6, -1, -1);
                        GameCanvas.PaintBar(a, 3, 3, -1, -1);
                        GameCanvas.PaintBox(a, GameCanvas.intArray_hjt[2], 0, -(GameScr.camY >> 5), scrW, GameCanvas.intArray_hjs[2], 5);
                        GameCanvas.PaintBox(a, GameCanvas.intArray_hju[2], 0, (GameCanvas.intArray_hht[2] - (GameScr.camY >> 3)) + GameCanvas.intArray_hjs[2], scrW, 0x46, 3);
                        GameCanvas.PaintBar(a, 2, 2, -1, -1);
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 2: {
                        GameCanvas.PaintBar(a, 5, 10, GameCanvas.intArray_hjt[4], GameCanvas.intArray_hju[4]);
                        GameCanvas.PaintBar(a, 4, 8, -1, GameCanvas.intArray_hjt[2]);
                        GameCanvas.PaintBar(a, 3, 5, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 2, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 3: {
                        int t3 = GameScr.camY + GameScr.heightTwoThirds - 0x145;
                        a.Translate(0, -t3);
                        int col3 = GameScr.getNpcTask().fireEffectActive || GameScr.getNpcTask().urgentAnnouncement ? GameScr.getNpcTask().effectTintColor : GameCanvas.intArray_hjt[2];
                        GameCanvas.PaintBox(a, col3, 0, t3 - (GameScr.camY >> 3), scrW, (GameScr.camY >> 3) - t3 + GameCanvas.intArray_hjs[2] + 100, 2);
                        GameCanvas.PaintBar(a, 3, 2, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 0, -1, -1);
                        GameCanvas.PaintBar(a, 1, 0, -1, GameCanvas.intArray_hju[0]);
                        a.Translate(0, -a.GetTranslateX());
                        return;
                    }
                    case 4: {
                        GameCanvas.PaintBar(a, 4, 7, GameCanvas.intArray_hjt[3], -1);
                        int col4 = mGraphics.zoomLevel < 2 ? GameCanvas.intArray_hjt[1] : GameCanvas.intArray_hju[2];
                        GameCanvas.PaintBar(a, 3, 3, -1, col4);
                        GameCanvas.PaintBar(a, 2, 2, GameCanvas.intArray_hjt[1], GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 5: {
                        GameCanvas.PaintBar(a, 4, 15, GameCanvas.intArray_hjt[3], -1);
                        GameCanvas.PaintBorder(a);
                        a.Translate(100, 10);
                        GameCanvas.PaintBorder(a);
                        a.Translate(-100, -10);
                        GameCanvas.PaintFrame(a);
                        GameCanvas.PaintBar(a, 3, 10, -1, -1);
                        GameCanvas.PaintBar(a, 2, 6, -1, -1);
                        GameCanvas.PaintBar(a, 1, 4, -1, -1);
                        a.Translate(0, 0x1b);
                        GameCanvas.PaintBar(a, 1, 2, -1, -1);
                        a.Translate(0, 0x14);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        a.Translate(-a.getClipY(), -a.GetTranslateX());
                        return;
                    }
                    case 6: {
                        GameCanvas.PaintBar(a, 5, 10, GameCanvas.intArray_hjt[4], GameCanvas.intArray_hju[4]);
                        GameCanvas.PaintBorder(a);
                        GameCanvas.PaintFrame(a);
                        a.Translate(0x3c, 0x28);
                        GameCanvas.PaintFrame(a);
                        a.Translate(-0x3c, -0x28);
                        GameCanvas.PaintBar(a, 4, 7, -1, GameCanvas.intArray_hju[3]);
                        BackgroudEffect.PaintLeaves(a);
                        GameCanvas.PaintBar(a, 3, 4, -1, -1);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 7: {
                        GameCanvas.PaintBar(a, 4, 6, GameCanvas.intArray_hjt[3], GameCanvas.intArray_hju[3]);
                        GameCanvas.PaintBar(a, 3, 5, -1, -1);
                        GameCanvas.PaintBar(a, 2, 4, -1, -1);
                        GameCanvas.PaintBar(a, 1, 3, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 8: {
                        GameCanvas.PaintBar(a, 4, 8, GameCanvas.intArray_hjt[3], GameCanvas.intArray_hju[3]);
                        GameCanvas.PaintBorder(a);
                        GameCanvas.PaintFrame(a);
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 2, -1, GameCanvas.intArray_hju[1]);
                        int m = TileMap.mapID;
                        if (m == 0x33 || m == 0x34 || (0x5c <= m && m <= 0x60)) {
                            if (GameCanvas.currentScreen != (object)GameCanvas.loginScr) {
                                return;
                            }
                        }
                        GameCanvas.PaintBar(a, 1, 1, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 9: {
                        GameCanvas.PaintBar(a, 4, 8, GameCanvas.intArray_hjt[3], GameCanvas.intArray_hju[3]);
                        GameCanvas.PaintBorder(a);
                        GameCanvas.PaintFrame(a);
                        a.Translate(-0x50, 0x14);
                        GameCanvas.PaintFrame(a);
                        a.Translate(0x50, -0x14);
                        BackgroudEffect.PaintLeaves(a);
                        GameCanvas.PaintBar(a, 3, 5, -1, -1);
                        GameCanvas.PaintBar(a, 2, 3, -1, -1);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 10: {
                        int t8 = GameScr.camY + GameScr.heightTwoThirds - 0x17c;
                        a.Translate(0, -t8);
                        int col8 = GameScr.getNpcTask().fireEffectActive ? GameScr.getNpcTask().effectTintColor : GameCanvas.intArray_hjt[1];
                        GameCanvas.PaintBox(a, col8, 0, t8 - (GameScr.camY >> 2), scrW, (GameScr.camY >> 2) + (GameCanvas.intArray_hjs[1] - t8) + 100, 2);
                        GameCanvas.PaintBar(a, 2, 2, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBorder(a);
                        GameCanvas.PaintFrame(a);
                        GameCanvas.PaintBar(a, 1, 0, -1, -1);
                        a.Translate(0, -a.GetTranslateX());
                        return;
                    }
                    case 11: {
                        GameCanvas.PaintBar(a, 3, 6, GameCanvas.intArray_hjt[2], GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBorder(a);
                        break;
                    }
                    case 12: {
                        a.SetGray(0x8bcaff);
                        a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                        GameCanvas.PaintBar(a, 3, 4, -1, 0xdbffff);
                        GameCanvas.PaintBar(a, 2, 3, -1, 0xdbffff);
                        GameCanvas.PaintBar(a, 1, 2, -1, 0xdbffff);
                        return;
                    }
                    case 13: {
                        a.SetGray(0xe8f8f8);
                        a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                        GameCanvas.PaintBar(a, 1, 5, -1, 0xe8f8f8);
                        return;
                    }
                    case 15: {
                        a.SetGray(0x282848);
                        a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 16: {
                        GameCanvas.PaintBar(a, 4, 6, GameCanvas.intArray_hjt[3], GameCanvas.intArray_hju[3]);
                        for (int i = 0; i < GameCanvas.imgSunSpec.Length; i++) {
                            a.DrawImageSimple(GameCanvas.imgSunSpec[i], GameCanvas.intArray_hjd[i], GameCanvas.intArray_hje[i], 0x21);
                        }
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    case 19: {
                        GameCanvas.PaintBar(a, 5, 10, GameCanvas.intArray_hjt[4], GameCanvas.intArray_hju[4]);
                        GameCanvas.PaintBar(a, 4, 8, -1, GameCanvas.intArray_hjt[2]);
                        GameCanvas.PaintBar(a, 3, 5, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 2, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                    default: {
                        GameCanvas.PaintBox(a, GameCanvas.intArray_hju[3], 0, GameCanvas.intArray_hjs[3] + GameCanvas.intArray_hht[3], scrW, GameCanvas.intArray_hht[2] + GameCanvas.intArray_hjs[2], 6);
                        GameCanvas.PaintBar(a, 4, 6, GameCanvas.intArray_hjt[3], GameCanvas.intArray_hju[3]);
                        GameCanvas.PaintBorder(a);
                        GameCanvas.PaintBar(a, 3, 4, -1, GameCanvas.intArray_hju[2]);
                        GameCanvas.PaintBar(a, 2, 3, -1, GameCanvas.intArray_hju[1]);
                        GameCanvas.PaintBar(a, 1, 2, -1, GameCanvas.intArray_hju[0]);
                        return;
                    }
                }
                }
                catch (System.Exception) {
                    a.SetGray(0);
                    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                    return;
                }
            }
        }
    }
    a.SetGray(999999999);
    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
    AutoBackgroundModule abm2 = (AutoBackgroundModule)(object)AutoBackgroundModule.instance;
    if (!abm2.flagHideGameBackground.value) {
        return;
    }
    a.DrawImage(abm2.GetBackgroundImage(), 0, 0);
}

// RVA: 0x394270 Offset: 0x392E70 VA: 0x10394270
public static void clearKeyPressed() {
    for (int i = 0; i < GameCanvas.boolArray_hfq.Length; i++) {
        GameCanvas.boolArray_hfq[i] = false;
    }
    GameCanvas.isPointerClick = false;
}

// RVA: 0x393D90 Offset: 0x392990 VA: 0x10393D90
public void pointerMouse(int a, int b) {
    long var1;
  GameCanvas.isPointerMove = 1 != 0;
  GameCanvas.isPointerClick = 0 != 0;
  GameCanvas.isPointerJustDown = 1 != 0;
  GameCanvas.bRun = 1 != 0;
  GameCanvas.isPointerDown = 1 != 0;
  GameCanvas.isPointerSelect = 0 != 0;
  var1 = mSystem.CurrentTimeMillis();
  GameCanvas.lastTimePress = var1;
  GameCanvas.pxFirst = a;
  GameCanvas.pyFirst = b;
  GameCanvas.pxLast = a;
  GameCanvas.pyLast = b;
  GameCanvas.px = a;
  GameCanvas.py = b;
  return;
}

// RVA: 0x393EA0 Offset: 0x392AA0 VA: 0x10393EA0
public void pointerDragged(int a, int b) {
  GameCanvas.isPointerMove = 0 != 0;
  if (GameCanvas.isPointerSelect == false) {
    GameCanvas.isPointerJustRelease = 1 != 0;
  }
  if (GameCanvas.isDragLocked == false) {
    GameCanvas.pointerMoved = 1 != 0;
  }
  GameCanvas.bRun = 0 != 0;
  GameCanvas.isPointerSelect = 0 != 0;
  GameCanvas.isPointerClick = 1 != 0;
  GameCanvas.isPointerDown = 1 != 0;
  mScreen.keyTouch = unchecked((int)0xffffffff);
  GameCanvas.px = a;
  GameCanvas.py = b;
  return;
}

// RVA: 0x387930 Offset: 0x386530 VA: 0x10387930
public static void PrintAddress() {
    Session_ME2 session = Session_ME2.GetInstance();
    if (!session.isConnected()) {
        string text = string.Concat("IP2= ", ServerConfig.serverIp, " PORT 2= ", ServerConfig.loginPort.ToString());
        mSystem.println(text);
        Session_ME2 session2 = Session_ME2.GetInstance();
        session2.connect(ServerConfig.serverIp, ServerConfig.loginPort);
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void SetTitle(string a, int b) {
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void debug(string a, int b) { }

// RVA: 0x38B8A0 Offset: 0x38A4A0 VA: 0x1038B8A0
public static void SetMode(int a) {
    try
    {
        int w_arg = GameScr.heightTwoThirds;
        switch (a) {
            case 0: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x46;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 0x14;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 0x1e;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) + 0x32;
                return;
            }
            case 1: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x78;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 0x28;
                GameCanvas.intArray_hjs[2] = GameCanvas.intArray_hjs[1] - 0x5a;
                GameCanvas.intArray_hjs[3] = GameCanvas.intArray_hjs[2] - 0x19;
                return;
            }
            case 2: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x96;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) - 0x3c;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) - 0x28;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) - 10;
                GameCanvas.intArray_hjs[4] = GameCanvas.intArray_hjs[3] - GameCanvas.intArray_hht[4];
                return;
            }
            case 3: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 10;
                GameCanvas.intArray_hjs[1] = GameCanvas.intArray_hjs[0] + 0x50;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) - 10;
                return;
            }
            case 4: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x82;
                GameCanvas.intArray_hjs[1] = GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1];
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) - 0x14;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) - 0x50;
                return;
            }
            case 5: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x28;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 10;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 0xf;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) + 0x32;
                return;
            }
            case 6: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 100;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) - 0x1e;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 10;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) + 0xf;
                GameCanvas.intArray_hjs[4] = (GameCanvas.intArray_hjs[3] - GameCanvas.intArray_hht[4]) + 0xf;
                return;
            }
            case 7: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x14;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 0xf;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 0x14;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) - 10;
                return;
            }
            case 8: {
                GameCanvas.intArray_hjs[0] = w_arg + 0x2f;
                if (TileMap.mapID == 103)
                {
                    GameCanvas.intArray_hjs[0] -= 100;
                }
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) - 10;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 0x28;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) + 10;
                return;
            }
            case 9: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 100;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 0x16;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 0x32;
                GameCanvas.intArray_hjs[3] = GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3];
                return;
            }
            case 10: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) - 0x2d;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) - 10;
                return;
            }
            case 11: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x3c;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 5;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) - 0xf;
                return;
            }
            case 12: {
                GameCanvas.intArray_hjs[0] = w_arg + 0x28;
                GameCanvas.intArray_hjs[1] = GameCanvas.intArray_hjs[0] - 0x28;
                GameCanvas.intArray_hjs[2] = GameCanvas.intArray_hjs[1] - 0x28;
                return;
            }
            case 13: {
                GameCanvas.intArray_hjs[0] = w_arg - 0x50;
                GameCanvas.intArray_hjs[1] = GameCanvas.intArray_hjs[0];
                return;
            }
            case 15: {
                GameCanvas.intArray_hjs[0] = w_arg - 0x14;
                GameCanvas.intArray_hjs[1] = GameCanvas.intArray_hjs[0] - 0x50;
                return;
            }
            case 16: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x4b;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 0x32;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 0x32;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) + 0x5a;
                return;
            }
            case 19: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x96;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) - 0x3c;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) - 0x28;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) - 10;
                GameCanvas.intArray_hjs[4] = GameCanvas.intArray_hjs[3] - GameCanvas.intArray_hht[4];
                return;
            }
            default: {
                GameCanvas.intArray_hjs[0] = (w_arg - GameCanvas.intArray_hht[0]) + 0x4b;
                GameCanvas.intArray_hjs[1] = (GameCanvas.intArray_hjs[0] - GameCanvas.intArray_hht[1]) + 0x32;
                GameCanvas.intArray_hjs[2] = (GameCanvas.intArray_hjs[1] - GameCanvas.intArray_hht[2]) + 0x32;
                GameCanvas.intArray_hjs[3] = (GameCanvas.intArray_hjs[2] - GameCanvas.intArray_hht[3]) + 0x5a;
                return;
            }
        }
    }
    catch (System.Exception ex)
    {
        for (int i = 0; i < GameCanvas.intArray_hjs.Length; i++)
        {
            GameCanvas.intArray_hjs[i] = 1;
        }
    }
}

// RVA: 0x389950 Offset: 0x388550 VA: 0x10389950
public static bool isHoldPress() {
    return 1 < mGraphics.zoomLevel;
}

// RVA: 0x381920 Offset: 0x380520 VA: 0x10381920
static GameCanvas() { }

// RVA: 0x3940B0 Offset: 0x392CB0 VA: 0x103940B0
public static bool isPointer(int a, int b, int c, int d) {
    if (GameCanvas.bRun || GameCanvas.isPointerClick) {
        if (a <= GameCanvas.px && GameCanvas.px <= c + a && b <= GameCanvas.py && GameCanvas.py <= d + b) {
            return true;
        }
    }
    return false;
}

// RVA: 0x394000 Offset: 0x392C00 VA: 0x10394000
public void pointerPressed(int a, int b) {
  GameCanvas.isPointerMove = 1 != 0;
  GameCanvas.bRun = 0 != 0;
  GameCanvas.isPointerClick = 1 != 0;
  GameCanvas.isPointerSelect = 0 != 0;
  mScreen.keyTouch = unchecked((int)0xffffffff);
  GameCanvas.px = a;
  GameCanvas.py = b;
  return;
}

// RVA: 0x395ED0 Offset: 0x394AD0 VA: 0x10395ED0
public static void startOK(string a, int b, object c) {
    GameCanvas.closeKeyBoard();
    Command cmd = new Command(mResources.OK, GameCanvas.instance, b, c);
    GameCanvas.msgdlg.setInfo(a, null, cmd, null);
    GameCanvas.msgdlg.show();
}

// RVA: 0x385080 Offset: 0x383C80 VA: 0x10385080
public static GameCanvas Instance() {
  return GameCanvas.instance;
}

// RVA: 0x3898C0 Offset: 0x3884C0 VA: 0x103898C0
public static void PaintFrame(mGraphics a) {
    if (GameCanvas.imgSun2 != null) {
        a.DrawImageSimple(GameCanvas.imgSun2, GameCanvas.sunX2, GameCanvas.sunY2, 0);
    }
}

// RVA: 0x394890 Offset: 0x393490 VA: 0x10394890
public void PaintTop(mGraphics a) {
    try {
    mGraphics g_arg = g;
    if (GameCanvas.currentScreen != null) {
        GameCanvas.currentScreen.Paint(g_arg);
    }
    g_arg.Translate(-g_arg.getClipY(), -g_arg.GetTranslateX());
    g_arg.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    Panel gs = (Panel)(object)GameCanvas.panel;
    if (gs.isShow) {
        gs.addItemDetail(g_arg);
        Panel gs2 = (Panel)(object)GameCanvas.panel2;
        if (gs2 != null && gs2.isShow) {
            gs2.addItemDetail(g_arg);
        }
        if (gs.chatTField != null && gs.chatTField.isShow) {
            gs.chatTField.Paint(g_arg);
        }
        if (gs2 != null && gs2.chatTField != null && gs2.chatTField.isShow) {
            gs2.chatTField.Paint(g_arg);
        }
    }
    TopNotifyBanner.Paint(g_arg);
    if (!Main.isPC) { MobileMenuButton.instance.Draw(g_arg); }
    if (GlassAutoMenu.instance.IsShown) { GlassAutoMenu.instance.Draw(g_arg); }
    if (DialogWindow.instance.isShown) {
        DialogWindow.instance.Draw(g_arg);
    }
    if (GameCanvas.currentDialog == null) {
        if (GameCanvas.menu != null && GameCanvas.menu.showMenu) {
            GameCanvas.PaintShadow(g_arg);
            GameCanvas.menu.paintMenu(g_arg);
        }
    } else {
        GameCanvas.currentDialog.paint(g_arg);
    }
    AutoController ac = (AutoController)(object)AutoController.instance;
    if (ac.bh_jon != null && ac.bh_jon.isShow) {
        ac.bh_jon.Paint(g_arg);
    } else if (GameDialog.instance.isVisible) {
        GameDialog.instance.Paint(g_arg);
    }
    GameScr.ds_hvx.Paint(g_arg);
    GameScr.ds_hvy.Paint(g_arg);
    if (GameScr.getNpcTask().mh_ies != null) {
        GameScr.getNpcTask().mh_ies.Paint(g_arg);
    }
    if (ChatPopup.currChatPopup != null) {
        ChatPopup.currChatPopup.paint(g_arg);
    }
    Hint.paint(g_arg);
    if (ChatPopup.serverChatPopUp != null) {
        ChatPopup.serverChatPopUp.paint(g_arg);
    }
    for (int i = 0; i < Effect2.vEffect2.Size(); i++) {
        Effect2 elem = (Effect2)Effect2.vEffect2.Get(i);
        if (elem is ChatPopup && elem != ChatPopup.currChatPopup && elem != ChatPopup.serverChatPopUp) {
            elem.paint(g_arg);
        }
    }
    if (GameCanvas.currentDialog != null) {
        GameCanvas.currentDialog.paint(g_arg);
    }
    if (!Char.isLoadingMap && !LoginScr.isContinueToLogin && !ServerListScreen.waitToLogin && !ServerListScreen.isWait && !SelectCharScr.isWait) {
        GameCanvas.timeLoading = 0x3c;
    } else {
        paintChangeMap(g_arg);
        if (0 < GameCanvas.timeLoading) {
            long now = TimeUtils.GetCurrentTimeMillis();
            if (1000 < now - GameCanvas.TIMEOUT) {
                GameCanvas.TIMEOUT = now;
                GameCanvas.timeLoading = GameCanvas.timeLoading - 1;
                if (GameCanvas.timeLoading == 0) {
                    doResetToLoginScr((ServerListScreen)(object)GameCanvas.serverScr);
                }
            }
        }
    }
    g_arg.Translate(-g_arg.getClipY(), -g_arg.GetTranslateX());
    g_arg.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    EffecMn.paintLayer1(g_arg);
    if (GameCanvas.open3Hour) {
        if (!GameCanvas.isLoading) {
            if (GameCanvas.currentScreen == (object)GameCanvas.loginScr || GameCanvas.currentScreen == (object)GameCanvas.serverScr) {
                g_arg.DrawImageSimple(GameCanvas.img18, 5, 5, 0);
            }
            if (GameCanvas.currentScreen == (object)CreateCharScr.instance) {
                g_arg.DrawImageSimple(GameCanvas.img18, GameCanvas.hw, 5, 0);
            }
        }
    }
    g_arg.Translate(-g_arg.getClipY(), -g_arg.GetTranslateX());
    g_arg.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    int y = GameCanvas.h / 4;
    if (GameCanvas.currentScreen is GameScr && GameCanvas.thongBaoTest != null) {
        g_arg.setClip(0x3c, y, GameCanvas.w - 0x78, mFont.tahoma_7_white.GetFontHeight() + 2);
        mFont.tahoma_7_grey.drawString(g_arg, GameCanvas.thongBaoTest, GameCanvas.xThongBaoTranslate, y + 1, 0);
        mFont.tahoma_7_yellow.drawString(g_arg, GameCanvas.thongBaoTest, GameCanvas.xThongBaoTranslate, y, 0);
        g_arg.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    }
    } catch (Exception) {
        // Original swallows silently (binary 0x10395910: restore + ret, no log).
    }
}

// RVA: 0x396EE0 Offset: 0x395AE0 VA: 0x10396EE0
public void loadDust() {
    if (!GameCanvas.lowGraphic) {
        if (GameCanvas.imgDust == null) {
            GameCanvas.imgDust = new Image[2][];
            for (int i = 0; i < GameCanvas.imgDust.Length; i++) {
                GameCanvas.imgDust[i] = new Image[5];
            }
            for (int r_arg = 0; r_arg < 2; r_arg++) {
                for (int c = 0; c < 5; c++) {
                    GameCanvas.imgDust[r_arg][c] = GameCanvas.LoadImage(string.Concat("/e/d", r_arg.ToString(), c.ToString(), ".png"));
                }
            }
        }
        intArray_hlm = new int[2];
        intArray_hln = new int[2];
        intArray_hlo = new int[2];
        intArray_hlo[1] = -1;
        intArray_hlo[0] = -1;
    }
}

// RVA: 0x387A80 Offset: 0x386680 VA: 0x10387A80
public static void PaintShadow(mGraphics a) {
    int num1;
    int num2;
  num1 = a.getClipY();
  num2 = a.GetTranslateX();
  a.Translate(-num1, -num2);
  a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
  return;
}

// RVA: 0x395DE0 Offset: 0x3949E0 VA: 0x10395DE0
public static void ShowDialog(string a, ICommandHandler b, int c, object d) {
    GameCanvas.closeKeyBoard();
    Command cmd = new Command(mResources.OK, b, c, d);
    GameCanvas.msgdlg.setInfo(a, null, cmd, null);
    GameCanvas.msgdlg.show();
}

// RVA: 0x394390 Offset: 0x392F90 VA: 0x10394390
public void paintChangeMap(mGraphics a) {
    GameCanvas.PaintShadow(a);
    a.SetGray(0);
    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
    AutoController ac = (AutoController)(object)AutoController.instance;
    a.drawImageFog(ac.dl_jph, GameCanvas.w / 2, GameCanvas.h / 2 - 0x12, GraphicsAnchors.anchorBottomCenter);
    mFont.tahoma_7_yellow.drawString(a, AutoController.websiteUrl, GameCanvas.w - 2, 2, 1);
    mFont.tahoma_7_yellow.drawString(a, string.Concat("v", AutoController.version), GameCanvas.w - 2, 0xc, 1);
    mFont.tahoma_7_yellow.drawString(a, AutoController.footerText, 5, GameCanvas.h - 0xf, 0);
    if (ac.isUsingProxy) {
        mFont.tahoma_7_yellow.drawString(a, ProxyTunnelHelper.GetLoadingBanner(ac), GameCanvas.w - 2, GameCanvas.h - 0xf, 1);
    }
    a.DrawImageClipAlt(GameCanvas.imgShuriken, 0, (GameCanvas.gameTick % 9) * 16, 16, 16, 0, GameCanvas.hw, GameCanvas.h / 2 + 0x18, mGraphics.VCENTER | mGraphics.HCENTER);
    string suffix;
    if (LoginScr.timeLogin < 1) {
        suffix = string.Empty;
    } else {
        suffix = string.Concat(" ", LoginScr.timeLogin.ToString(), "s");
    }
    mFont.tahoma_7b_white.drawString(a, string.Concat(mResources.PLEASEWAIT, suffix), GameCanvas.w / 2, GameCanvas.h / 2, 2);
}

// RVA: 0x393A40 Offset: 0x392640 VA: 0x10393A40
public void handlePointerDrag(int a, int b) {
    GameCanvas.isPointerMove = true;
    if (Res.tan(a - GameCanvas.pxLast) >= 10 || Res.tan(b - GameCanvas.pyLast) >= 10) {
        GameCanvas.isPointerDown = false;
        GameCanvas.bRun = true;
        GameCanvas.isPointerSelect = true;
    }
    GameCanvas.px = a;
    GameCanvas.py = b;
    GameCanvas.curPos = GameCanvas.curPos + 1;
    if (GameCanvas.curPos > 3) {
        GameCanvas.curPos = 0;
    }
    GameCanvas.arrPos[GameCanvas.curPos] = new GridCell(a, b);
}

// RVA: 0x387870 Offset: 0x386470 VA: 0x10387870
public static void ensureProxyConnected() {
    Socks5Session session = Socks5Session.GetInstance();
    if (!session.IsConnected()) {
        Socks5Session session2 = Socks5Session.GetInstance();
        session2.Connect(ServerConfig.version, ServerConfig.serverPort);
    }
    return;
}

// RVA: 0x38D170 Offset: 0x38BD70 VA: 0x1038D170
public static void LoadBg(int a) {
    string sVar5;
    string sVar7;
    string sVar8;
    string sVar9;
    string sfx;
    Image img6;
    Image imgA;
    Image imgB;
    Image imgC;
    Image imgE;
    Image[] arrP;
    int[] arr4;
    int[] arr6;
    int[] arr7;
    int[] arrTail;
    int[] local_1c;
    int[] local_20;
    int[] local_28;
    int local_24;
    int local_2c;
    int nVar5;
    uint uVar11;
    uint local_18;
    uint uVar2;
    try
    {
    GameCanvas.isLoadBGok = true;
    BackgroudEffect.yfog = TileMap.mapPixelHeight - (GameCanvas.typeBg == 0xc ? 100 : 0xa0);
    BackgroudEffect.InitEffects();
    uVar11 = 0;
    do
    {
        arr6 = GameCanvas.intArray_hka;
        if (arr6 == null)
        {
            goto LAB_1039118e;
        }
        if (arr6.Length <= (int)uVar11)
        {
            goto LAB_1038d45a;
        }
        arr6 = GameCanvas.intArray_hka;
        if (arr6 == null)
        {
            goto LAB_1039118e;
        }
        
        if (a == arr6[(int)uVar11])
        {
            if (Res.random_Am(0, 2) == 0)
            {
                goto code_r0x1038d43a;
            }
        }
        uVar11 = uVar11 + 1;
    }
    while (true);
    switchD_1038d6de_caseD_5:
    goto LAB_1038ddd0;
    code_r0x1038d43a:
    BackgroudEffect.SetWeather(0);
    LAB_1038d45a:
    if (TileMap.lastBgID == a && TileMap.lastType == TileMap.bgType)
    {
        return;
    }
    if (a == -1)
    {
        return;
    }
    GameCanvas.transY = 0xc;
    TileMap.lastBgID = (sbyte)a;
    TileMap.lastType = (sbyte)TileMap.bgType;
    GameCanvas.intArray_hjj = new int[] { 1, 2, 3, 7, 8 };
    GameCanvas.intArray_hjk = new int[5];
    GameCanvas.intArray_hjl = new int[5];
    GameCanvas.typeBg = a;
    GameCanvas.isBoltEff = false;
    GameScr.firstY = GameScr.camY;
    if (GameCanvas.imgBG != null)
    {
        for (int i = 0; i < GameCanvas.imgBG.Length; i++)
        {
            Image.Release(GameCanvas.imgBG[i]);
        }
        GameCanvas.imgBG = null;
    }
    Image.Release(GameCanvas.imgCloud);
    GameCanvas.imgCloud = null;
    Image.Release(GameCanvas.imgSun);
    GameCanvas.imgSun = null;
    Image.Release(GameCanvas.imgSun2);
    GameCanvas.imgSun2 = null;
    Image.Release(GameCanvas.imgCaycot);
    GameCanvas.imgCaycot = null;
    GameScr.firstY = -1;
    local_24 = GameCanvas.typeBg;
    switch (local_24)
    {
        case 0:
            GameCanvas.imgCaycot = GameCanvas.LoadImageX("/bg/caycot.png");
            GameCanvas.intArray_hjj = new int[] { 1, 3, 5, 7 };
            GameCanvas.nBg = 4;
            if (TileMap.bgType == 2)
            {
                GameCanvas.transY = 8;
            }
            break;
        case 1:
            GameCanvas.transY = 7;
            goto LAB_1038ddd3;
        case 2:
            GameCanvas.intArray_hjk = new int[] { 0, 0, 1, 0, 0 };
            arrTail = new int[] { 0, 0, 2, 0, 0 };
            goto LAB_1038dd35;
        case 3:
            GameCanvas.nBg = 3;
            break;
        case 4:
            BackgroudEffect.SetWeather(3);
            GameCanvas.intArray_hjk = new int[] { 0, 1, 0, 0, 0 };
            GameCanvas.intArray_hjl = new int[] { 0, 1, 0, 0, 0 };
            goto LAB_1038ddc1;
        case 5:
        case 7:
            goto switchD_1038d6de_caseD_5;
        case 6:
            GameCanvas.intArray_hjk = new int[] { 1, 0, 0, 0, 0 };
            arrTail = new int[] { 2, 0, 0, 0, 0 };
            goto LAB_1038dd35;
        case 8:
            GameCanvas.transY = 8;
            goto LAB_1038ddd3;
        case 9:
            BackgroudEffect.SetWeather(9);
            goto switchD_1038d6de_caseD_5;
        case 10:
        case 0xd:
            GameCanvas.nBg = 2;
            break;
        case 0xb:
            GameCanvas.transY = 7;
            GameCanvas.intArray_hjj[2] = 0;
            goto LAB_1038db00;
        case 0xc:
            GameCanvas.intArray_hjk = new int[] { 1, 1, 0, 0, 0 };
            GameCanvas.intArray_hjl = new int[] { 2, 1, 0, 0, 0 };
            goto LAB_1038db00;
        default:
            GameCanvas.intArray_hjj = new int[] { 1, 3, 5, 7 };
            goto LAB_1038ddc1;
        case 0xf:
            mSystem.println("HELL");
            GameCanvas.nBg = 2;
            break;
        case 0x13:
            GameCanvas.intArray_hjk = new int[] { 0, 2, 1, 0, 0 };
            arrTail = new int[] { 0, 2, 1, 0, 0 };
            goto LAB_1038dd35;
    }
    goto AfterModeSwitch;
    LAB_1038ddc1:
    goto LAB_1038ddd0;
    LAB_1038ddd0:
    LAB_1038ddd3:
    GameCanvas.nBg = 4;
    goto AfterModeSwitch;
    LAB_1038db00:
    GameCanvas.nBg = 3;
    goto AfterModeSwitch;
    LAB_1038dd35:
    GameCanvas.intArray_hjl = arrTail;
    GameCanvas.nBg = 5;
    goto AfterModeSwitch;
    AfterModeSwitch:
    if (a < 0x11)
    {
        if (GraphicsAnchors.intArray_nlm == null)
        {
            goto LAB_1039118e;
        }
        
        nVar5 = GraphicsAnchors.intArray_nlm[GameCanvas.typeBg];
    }
    else
    {
        try
        {
            sVar5 = "/bg/b";
            sVar7 = GameCanvas.typeBg.ToString();
            local_24 = 3;
            sVar8 = local_24.ToString();
            sVar9 = ".png";
            sVar5 = string.Concat(sVar5, sVar7, sVar8, sVar9);
            if (TileMap.bgType != 0)
            {
                local_24 = 3;
                sVar5 = string.Concat(new string[]
                {
                    "/bg/b",
                    GameCanvas.typeBg.ToString(),
                    local_24.ToString(),
                    "-",
                    TileMap.bgType.ToString(),
                    ".png"
                });
            }
            local_28 = new int[1];
            img6 = GameCanvas.LoadImageX(sVar5);
            img6.SetPixels(ref local_28, 0, 1, img6.w / 2, 0, 1, 1);
            nVar5 = local_28[0];
        }
        catch (System.Exception ex)
        {
            nVar5 = GraphicsAnchors.intArray_nlm[GraphicsAnchors.intArray_nlm.Length - 1];
        }
    }
    GameCanvas.skyColor = nVar5;
    {
        GameCanvas.intArray_hjt = new int[GraphicsAnchors.intArray_nlm.Length];
        {
            GameCanvas.intArray_hju = new int[GraphicsAnchors.intArray_nlm.Length];
            uVar11 = 0;
            while (true)
            {
                arr6 = GraphicsAnchors.intArray_nlm;
                if (arr6 == null)
                {
                    goto LAB_1039118e;
                }
                if (arr6.Length <= (int)uVar11)
                {
                    break;
                }
                arr6 = GameCanvas.intArray_hjt;
                arr4 = GraphicsAnchors.intArray_nlm;
                if (arr4 == null)
                {
                    goto LAB_1039118e;
                }
                
                if (arr6 == null)
                {
                    goto LAB_1039118e;
                }
                
                arr6[(int)uVar11] = arr4[(int)uVar11];
                arr6 = GameCanvas.intArray_hju;
                arr4 = GraphicsAnchors.intArray_nlm;
                if (arr4 == null)
                {
                    goto LAB_1039118e;
                }
                
                if (arr6 == null)
                {
                    goto LAB_1039118e;
                }
                
                arr6[(int)uVar11] = arr4[(int)uVar11];
                uVar11 = uVar11 + 1;
            }
            if (GameCanvas.lowGraphic)
            {
                GameCanvas.tam = GameCanvas.LoadImageX("/bg/b63.png");
                return;
            }
            GameCanvas.imgBG = new Image[GameCanvas.nBg];
            GameCanvas.intArray_hhs = new int[GameCanvas.nBg];
            GameCanvas.intArray_hht = new int[GameCanvas.nBg];
            GameCanvas.intArray_hju = new int[GameCanvas.nBg];
            GameCanvas.intArray_hjt = new int[GameCanvas.nBg];
            if (TileMap.bgType != 100)
            {
                local_18 = 0;
                do
                {
                    uVar11 = local_18;
                    if (GameCanvas.nBg <= (int)uVar11)
                    {
                        goto LAB_1038f0ab;
                    }
                    sVar5 = "/bg/b";
                    sVar7 = GameCanvas.typeBg.ToString();
                    sVar8 = ((int)local_18).ToString();
                    sVar9 = ".png";
                    sVar5 = string.Concat(sVar5, sVar7, sVar8, sVar9);
                    if (TileMap.bgType != 0)
                    {
                        sVar5 = string.Concat(new string[]
                        {
                            "/bg/b",
                            GameCanvas.typeBg.ToString(),
                            ((int)local_18).ToString(),
                            "-",
                            TileMap.bgType.ToString(),
                            ".png"
                        });
                    }
                    arrP = GameCanvas.imgBG;
                    img6 = GameCanvas.LoadImageX(sVar5);
                    if (arrP == null)
                    {
                        goto LAB_1039118e;
                    }
                    arrP[(int)uVar11] = img6;
                    if (GameCanvas.imgBG == null)
                    {
                        goto LAB_1039118e;
                    }
                    
                    if (GameCanvas.imgBG[(int)local_18] == null)
                    {
                        if (1 < GameCanvas.nBg)
                        {
                            uVar11 = local_18;
                            arrP = GameCanvas.imgBG;
                            sVar5 = string.Concat("/bg/b", GameCanvas.typeBg.ToString(), "0.png");
                            img6 = GameCanvas.LoadImageX(sVar5);
                            if (arrP != null)
                            {
                                arrP[(int)uVar11] = img6;
                                uVar11 = local_18;
                                if (GameCanvas.imgBG != null)
                                {
                                    
                                    imgE = GameCanvas.imgBG[(int)local_18];
                                    goto LAB_1038e873;
                                }
                            }
                            goto LAB_1039118e;
                        }
                    }
                    else
                    {
                        local_1c = new int[1];
                        imgA = GameCanvas.imgBG[(int)local_18];
                        imgB = GameCanvas.imgBG[(int)local_18];
                        imgA.SetPixels(ref local_1c, 0, 1, imgB.w / 2, 0, 1, 1);
                        GameCanvas.intArray_hjt[(int)local_18] = local_1c[0];
                        local_1c = new int[1];
                        imgA = GameCanvas.imgBG[(int)local_18];
                        imgB = GameCanvas.imgBG[(int)local_18];
                        imgC = GameCanvas.imgBG[(int)local_18];
                        imgA.SetPixels(ref local_1c, 0, 1, imgB.w / 2, imgC.h - 1, 1, 1);
                        GameCanvas.intArray_hju[(int)local_18] = local_1c[0];
                        if (GameCanvas.imgBG == null)
                        {
                            goto LAB_1039118e;
                        }
                        
                        imgE = GameCanvas.imgBG[(int)local_18];
                        uVar11 = local_18;
                        goto LAB_1038e873;
                    }
                    goto Loop1Next;
                LAB_1038e873:
                    nVar5 = mGraphics.getImageWidth(imgE);
                    uVar2 = local_18;
                    if (GameCanvas.intArray_hhs == null)
                    {
                        goto LAB_1039118e;
                    }
                    if ((uint)GameCanvas.intArray_hhs.Length <= uVar11)
                    {
                        goto LAB_10391256;
                    }
                    GameCanvas.intArray_hhs[(int)uVar11] = nVar5;
                    if (GameCanvas.imgBG == null)
                    {
                        goto LAB_1039118e;
                    }
                    
                    nVar5 = mGraphics.GetImageHeight(GameCanvas.imgBG[(int)local_18]);
                    if (GameCanvas.intArray_hht == null)
                    {
                        goto LAB_1039118e;
                    }
                    
                    GameCanvas.intArray_hht[(int)uVar2] = nVar5;
                Loop1Next:
                    local_18 = local_18 + 1;
                }
                while (true);
            }
            arrP = GameCanvas.imgBG;
            img6 = GameCanvas.LoadImageX("/bg/b100.png");
            if (arrP != null)
            {
                {
                    arrP[0] = img6;
                    arrP = GameCanvas.imgBG;
                    img6 = GameCanvas.LoadImageX("/bg/b100.png");
                    if (arrP == null)
                    {
                        goto LAB_1039118e;
                    }
                    {
                        arrP[1] = img6;
                        arrP = GameCanvas.imgBG;
                        img6 = GameCanvas.LoadImageX("/bg/b82-1.png");
                        if (arrP == null)
                        {
                            goto LAB_1039118e;
                        }
                        {
                            arrP[2] = img6;
                            arrP = GameCanvas.imgBG;
                            img6 = GameCanvas.LoadImageX("/bg/b93.png");
                            if (arrP == null)
                            {
                                goto LAB_1039118e;
                            }
                            {
                                arrP[3] = img6;
                                uVar11 = 0;
                                do
                                {
                                    if (GameCanvas.nBg <= (int)uVar11)
                                    {
                                        goto LAB_1038f0ab;
                                    }
                                    if (GameCanvas.imgBG == null)
                                    {
                                        goto LAB_1039118e;
                                    }
                                    if (GameCanvas.imgBG[(int)uVar11] == null)
                                    {
                                        if (1 < GameCanvas.nBg)
                                        {
                                            arrP = GameCanvas.imgBG;
                                            sVar5 = string.Concat("/bg/b", GameCanvas.typeBg.ToString(), "0.png");
                                            img6 = GameCanvas.LoadImageX(sVar5);
                                            if (arrP == null)
                                            {
                                                goto LAB_1039118e;
                                            }
                                            arrP[(int)uVar11] = img6;
                                            if (GameCanvas.imgBG == null)
                                            {
                                                goto LAB_1039118e;
                                            }
                                            imgE = GameCanvas.imgBG[(int)uVar11];
                                            goto LAB_1038ee30;
                                        }
                                    }
                                    else
                                    {
                                        local_20 = new int[1];
                                        if (GameCanvas.imgBG == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgA = GameCanvas.imgBG[(int)uVar11];
                                        if (GameCanvas.imgBG == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgB = GameCanvas.imgBG[(int)uVar11];
                                        if (imgB == null || imgA == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgA.SetPixels(ref local_20, 0, 1, imgB.w / 2, 0, 1, 1);
                                        if (local_20 == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        if (GameCanvas.intArray_hjt == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        GameCanvas.intArray_hjt[(int)uVar11] = local_20[0];
                                        local_20 = new int[1];
                                        if (GameCanvas.imgBG == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgA = GameCanvas.imgBG[(int)uVar11];
                                        if (GameCanvas.imgBG == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgB = GameCanvas.imgBG[(int)uVar11];
                                        if (imgB == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        if (GameCanvas.imgBG == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgC = GameCanvas.imgBG[(int)uVar11];
                                        if (imgC == null || imgA == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgA.SetPixels(ref local_20, 0, 1, imgB.w / 2, imgC.h - 1, 1, 1);
                                        if (local_20 == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        if (GameCanvas.intArray_hju == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        GameCanvas.intArray_hju[(int)uVar11] = local_20[0];
                                        if (GameCanvas.imgBG == null)
                                        {
                                            goto LAB_1039118e;
                                        }
                                        imgE = GameCanvas.imgBG[(int)uVar11];
                                        goto LAB_1038ee30;
                                    }
                                    goto Loop2Next;
                                LAB_1038ee30:
                                    nVar5 = mGraphics.getImageWidth(imgE);
                                    if (GameCanvas.intArray_hhs == null)
                                    {
                                        goto LAB_1039118e;
                                    }
                                    GameCanvas.intArray_hhs[(int)uVar11] = nVar5;
                                    if (GameCanvas.imgBG == null)
                                    {
                                        goto LAB_1039118e;
                                    }
                                    nVar5 = mGraphics.GetImageHeight(GameCanvas.imgBG[(int)uVar11]);
                                    if (GameCanvas.intArray_hht == null)
                                    {
                                        goto LAB_1039118e;
                                    }
                                    GameCanvas.intArray_hht[(int)uVar11] = nVar5;
                                Loop2Next:
                                    uVar11 = uVar11 + 1;
                                }
                                while (true);
                            }
                        }
                    }
                }
            }
        }
    }
    return;
    LAB_1038f0ab:
    GameCanvas.SetMode(GameCanvas.typeBg);
    GameCanvas.intArray_hjd = new int[] { GameScr.screenWidth / 2 - 0x28, GameScr.screenWidth / 2 + 0x28, GameScr.screenWidth / 2 - 100, GameScr.screenWidth / 2 - 0x50, GameScr.screenWidth / 2 - 0x78 };
    GameCanvas.intArray_hje = new int[] { 130, 100, 150, 140, 80 };
    if (GameCanvas.imgSunSpec != null)
    {
        for (int i = 0; i < GameCanvas.imgSunSpec.Length; i++)
        {
            Image.Release(GameCanvas.imgSunSpec[i]);
        }
        GameCanvas.imgSunSpec = null;
    }
    if (GameCanvas.typeBg == 0)
    {
        goto LAB_1039105b;
    }
    if (GameCanvas.typeBg == 2)
    {
        GameCanvas.imgSun = GameCanvas.LoadImageX("/bg/sun0.png");
        GameCanvas.sunX = GameScr.screenWidth / 2 + 0x32;
        if (GameCanvas.intArray_hjs == null)
        {
            goto LAB_1039118e;
        }
        if ((uint)GameCanvas.intArray_hjs.Length < 5)
        {
            goto LAB_10391256;
        }
        GameCanvas.sunY = GameCanvas.intArray_hjs[4] - 0x28;
        sVar5 = "/tWater/wts";
        goto LAB_1039101d;
    }
    if (GameCanvas.typeBg == 0x13)
    {
        sVar5 = "/tWater/water_flow_32";
        goto LAB_1039101d;
    }
    if (GameCanvas.typeBg == 4)
    {
        GameCanvas.imgSun = GameCanvas.LoadImageX("/bg/sun2.png");
        GameCanvas.sunX = GameScr.screenWidth / 2 + 0x1e;
        if (GameCanvas.intArray_hjs != null)
        {
            if ((uint)GameCanvas.intArray_hjs.Length < 4)
            {
                goto LAB_10391256;
            }
            GameCanvas.sunY = GameCanvas.intArray_hjs[3];
            goto LAB_1039105b;
        }
        goto LAB_1039118e;
    }
    if (GameCanvas.typeBg == 7)
    {
        if (TileMap.bgType == 0)
        {
            sfx = string.Empty;
        }
        else
        {
            sfx = string.Concat("-", TileMap.bgType.ToString());
        }
        sVar5 = string.Concat("/bg/sun3", sfx, ".png");
        GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
        if (TileMap.bgType == 0)
        {
            sfx = string.Empty;
        }
        else
        {
            sfx = string.Concat("-", TileMap.bgType.ToString());
        }
        sVar5 = string.Concat("/bg/sun4", sfx, ".png");
        GameCanvas.imgSun2 = GameCanvas.LoadImageX(sVar5);
        GameCanvas.sunX = GameScr.screenWidth - GameScr.screenWidth / 3;
        if (GameCanvas.intArray_hjs == null)
        {
            goto LAB_1039118e;
        }
        if ((uint)GameCanvas.intArray_hjs.Length < 4)
        {
            goto LAB_10391256;
        }
        GameCanvas.sunY = GameCanvas.intArray_hjs[3] - 0x50;
        GameCanvas.sunX2 = GameCanvas.sunX - 100;
        goto LAB_10390885;
    }
    if (GameCanvas.typeBg == 6)
    {
        if (TileMap.bgType == 0)
        {
            sfx = string.Empty;
        }
        else
        {
            sfx = string.Concat("-", TileMap.bgType.ToString());
        }
        sVar5 = string.Concat("/bg/sun5", sfx, ".png");
        GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
        if (TileMap.bgType == 0)
        {
            sfx = string.Empty;
        }
        else
        {
            sfx = string.Concat("-", TileMap.bgType.ToString());
        }
        sVar5 = string.Concat("/bg/sun6", sfx, ".png");
        GameCanvas.imgSun2 = GameCanvas.LoadImageX(sVar5);
        GameCanvas.sunX = GameScr.screenWidth - GameScr.screenWidth / 3;
        if (GameCanvas.intArray_hjs != null)
        {
            if (4 < (uint)GameCanvas.intArray_hjs.Length)
            {
                GameCanvas.sunY = GameCanvas.intArray_hjs[4];
                GameCanvas.sunX2 = GameCanvas.sunX - 100;
                if (GameCanvas.intArray_hjs == null)
                {
                    goto LAB_1039118e;
                }
                if (4 < (uint)GameCanvas.intArray_hjs.Length)
                {
                    GameCanvas.sunY2 = GameCanvas.intArray_hjs[4] + 0x14;
                    goto LAB_1039105b;
                }
            }
            goto LAB_10391256;
        }
        goto LAB_1039118e;
    }
    if (a == 5)
    {
        if (TileMap.bgType == 0)
        {
            sfx = string.Empty;
        }
        else
        {
            sfx = string.Concat("-", TileMap.bgType.ToString());
        }
        sVar5 = string.Concat("/bg/sun8", sfx, ".png");
        GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
        if (TileMap.bgType == 0)
        {
            sfx = string.Empty;
        }
        else
        {
            sfx = string.Concat("-", TileMap.bgType.ToString());
        }
        sVar5 = string.Concat("/bg/sun7", sfx, ".png");
        GameCanvas.imgSun2 = GameCanvas.LoadImageX(sVar5);
        GameCanvas.sunX = GameScr.screenWidth / 2 - 0x32;
        if (GameCanvas.intArray_hjs == null)
        {
            goto LAB_1039118e;
        }
        if ((uint)GameCanvas.intArray_hjs.Length < 4)
        {
            goto LAB_10391256;
        }
        GameCanvas.sunY = GameCanvas.intArray_hjs[3] + 0x14;
        GameCanvas.sunX2 = GameScr.screenWidth / 2 + 0x14;
        goto LAB_10390885;
    }
    if (GameCanvas.typeBg == 8)
    {
        if (TileMap.mapID < 0x5a)
        {
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun9", sfx, ".png");
            GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun10", sfx, ".png");
            GameCanvas.imgSun2 = GameCanvas.LoadImageX(sVar5);
            GameCanvas.sunX = GameScr.screenWidth / 2 - 0x1e;
            if (GameCanvas.intArray_hjs != null)
            {
                if (3 < (uint)GameCanvas.intArray_hjs.Length)
                {
                    GameCanvas.sunY = GameCanvas.intArray_hjs[3] + 0x3c;
                    GameCanvas.sunX2 = GameScr.screenWidth / 2 + 0x14;
                    if (GameCanvas.intArray_hjs == null)
                    {
                        goto LAB_1039118e;
                    }
                    if (3 < (uint)GameCanvas.intArray_hjs.Length)
                    {
                        GameCanvas.sunY2 = GameCanvas.intArray_hjs[3] + 10;
                        goto LAB_1039105b;
                    }
                }
                goto LAB_10391256;
            }
            goto LAB_1039118e;
        }
    }
    switch (a)
    {
        case 9:
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun11", sfx, ".png");
            GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun12", sfx, ".png");
            GameCanvas.imgSun2 = GameCanvas.LoadImageX(sVar5);
            GameCanvas.sunX = GameScr.screenWidth - GameScr.screenWidth / 3;
            if (GameCanvas.intArray_hjs == null)
            {
                break;
            }
            if ((uint)GameCanvas.intArray_hjs.Length < 5)
            {
                goto LAB_10391256;
            }
            GameCanvas.sunY = GameCanvas.intArray_hjs[4] + 0x14;
            GameCanvas.sunX2 = GameCanvas.sunX - 0x50;
            if (GameCanvas.intArray_hjs == null)
            {
                break;
            }
            if ((uint)GameCanvas.intArray_hjs.Length < 5)
            {
                goto LAB_10391256;
            }
            GameCanvas.sunY2 = GameCanvas.intArray_hjs[4] + 0x28;
            goto LAB_1039105b;
        case 10:
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun13", sfx, ".png");
            GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun14", sfx, ".png");
            GameCanvas.imgSun2 = GameCanvas.LoadImageX(sVar5);
            GameCanvas.sunX = GameScr.screenWidth - GameScr.screenWidth / 3;
            if (GameCanvas.intArray_hjs != null)
            {
                if (1 < (uint)GameCanvas.intArray_hjs.Length)
                {
                    GameCanvas.sunY = GameCanvas.intArray_hjs[1] - 0x1e;
                    GameCanvas.sunX2 = GameCanvas.sunX - 0x50;
                    if (GameCanvas.intArray_hjs == null)
                    {
                        break;
                    }
                    if (1 < (uint)GameCanvas.intArray_hjs.Length)
                    {
                        GameCanvas.sunY2 = GameCanvas.intArray_hjs[1];
                        goto LAB_1039105b;
                    }
                }
                goto LAB_10391256;
            }
            break;
        case 0xb:
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun15", sfx, ".png");
            GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/b113", sfx, ".png");
            GameCanvas.imgSun2 = GameCanvas.LoadImageX(sVar5);
            GameCanvas.sunX = GameScr.screenWidth / 2 - 0x1e;
            goto LAB_1038fe52;
        case 0xc:
            GameCanvas.intArray_hje = new int[] { 200, 170, 220, 150, 250 };
            goto LAB_10391051;
        default:
            Image.Release(GameCanvas.imgCloud);
            GameCanvas.imgCloud = null;
            Image.Release(GameCanvas.imgSun);
            GameCanvas.imgSun = null;
            Image.Release(GameCanvas.imgSun2);
            GameCanvas.imgSun2 = null;
            if (TileMap.bgType == 0)
            {
                sfx = string.Empty;
            }
            else
            {
                sfx = string.Concat("-", TileMap.bgType.ToString());
            }
            sVar5 = string.Concat("/bg/sun", a.ToString(), sfx, ".png");
            GameCanvas.imgSun = GameCanvas.LoadImageX(sVar5);
            sVar5 = string.Concat("/tWater/water_flow_", a.ToString());
            img6 = GameCanvas.LoadImageX(sVar5);
            if (img6 != null)
            {
                sVar5 = string.Concat("/tWater/water_flow_", a.ToString());
                TileMap.image_nps = GameCanvas.LoadImageX(sVar5);
            }
            GameCanvas.sunX = GameScr.screenWidth - GameScr.screenWidth / 3;
            goto LAB_1038fe52;
        case 0x10:
            GameCanvas.intArray_hjd = new int[] { 90, 170, 250, 320, 400, 450, 500 };
            arr7 = new int[7];
            if (GameCanvas.intArray_hjs != null)
            {
                if ((uint)GameCanvas.intArray_hjs.Length < 3)
                {
                    goto LAB_10391256;
                }
                arr7[0] = GameCanvas.intArray_hjs[2] + 5;
                arr7[1] = GameCanvas.intArray_hjs[2] - 0x14;
                arr7[2] = GameCanvas.intArray_hjs[2] - 0x32;
                arr7[3] = GameCanvas.intArray_hjs[2] - 0x1e;
                arr7[4] = GameCanvas.intArray_hjs[2] - 0x32;
                arr7[5] = GameCanvas.intArray_hjs[2];
                arr7[6] = GameCanvas.intArray_hjs[2] - 0x28;
                GameCanvas.intArray_hje = arr7;
                GameCanvas.imgSunSpec = new Image[7];
                nVar5 = 0;
                while (true)
                {
                    arrP = GameCanvas.imgSunSpec;
                    if (arrP == null)
                    {
                        break;
                    }
                    if (arrP.Length <= nVar5)
                    {
                        goto LAB_1039105b;
                    }
                    local_2c = 0xa1;
                    if (nVar5 == 0 || nVar5 == 2 || nVar5 == 3 || nVar5 == 6)
                    {
                        local_2c = 0xa0;
                    }
                    arrP = GameCanvas.imgSunSpec;
                    sVar5 = string.Concat("/bg/sun", local_2c.ToString(), ".png");
                    img6 = GameCanvas.LoadImageX(sVar5);
                    if (arrP == null)
                    {
                        break;
                    }
                    arrP[nVar5] = img6;
                    nVar5 = nVar5 + 1;
                }
            }
            break;
        case 0x13:
            arr6 = new int[5];
            if (arr6 != null)
            {
                if (1 < (uint)arr6.Length)
                {
                    arr6[1] = 2;
                    if (2 < (uint)arr6.Length)
                    {
                        arr6[2] = 1;
                        GameCanvas.intArray_hjk = arr6;
                        arr6 = new int[5];
                        if (arr6 == null)
                        {
                            break;
                        }
                        if (1 < (uint)arr6.Length)
                        {
                            arr6[1] = 2;
                            if (2 < (uint)arr6.Length)
                            {
                                arr6[2] = 1;
                                GameCanvas.intArray_hjl = arr6;
                                GameCanvas.nBg = 5;
                                goto LAB_1039105b;
                            }
                        }
                    }
                }
                goto LAB_10391256;
            }
            break;
    }
    goto LAB_1039118e;
    LAB_10390885:
    if (GameCanvas.intArray_hjs == null)
    {
        goto LAB_1039118e;
    }
    if (3 < (uint)GameCanvas.intArray_hjs.Length)
    {
        GameCanvas.sunY2 = GameCanvas.intArray_hjs[3] - 0x1e;
        goto LAB_1039105b;
    }
    goto LAB_10391256;
    LAB_1039101d:
    TileMap.image_nps = GameCanvas.LoadImageX(sVar5);
    goto LAB_10391051;
    LAB_10391051:
    goto LAB_1039105b;
    LAB_1038fe52:
    if (GameCanvas.intArray_hjs == null)
    {
        goto LAB_1039118e;
    }
    if (2 < (uint)GameCanvas.intArray_hjs.Length)
    {
        GameCanvas.sunY = GameCanvas.intArray_hjs[2] - 0x1e;
        goto LAB_1039105b;
    }
    goto LAB_10391256;
    LAB_1039105b:
    GameCanvas.paintBG = true;
    return;
    LAB_10391256:
    LAB_1039118e:
    GameCanvas.isLoadBGok = false;
    return;
    }
    catch (System.Exception ex)
    {
        GameCanvas.isLoadBGok = false;
    }
}

// RVA: 0x384040 Offset: 0x382C40 VA: 0x10384040
public static string GetPlatform() {
  if (Application.platform == RuntimePlatform.Android) {
    return "Android";
  }
  if (Application.platform == RuntimePlatform.IPhonePlayer) {
    return "iOS";
  }
  return "Pc platform xxx";
}

// RVA: 0x3896A0 Offset: 0x3882A0 VA: 0x103896A0
public static void PaintBorder(mGraphics a) {
    if (GameCanvas.imgSun != null) {
        a.DrawImageSimple(GameCanvas.imgSun, GameCanvas.sunX, GameCanvas.sunY, 0);
    }
    if (GameCanvas.isBoltEff) {
        if (GameCanvas.gameTick % 200 == 0) {
            GameCanvas.boltActive = true;
        }
        if (GameCanvas.boltActive) {
            GameCanvas.tBolt = GameCanvas.tBolt + 1;
            if (GameCanvas.tBolt == 10) {
                GameCanvas.tBolt = 0;
                GameCanvas.boltActive = false;
            }
            if ((GameCanvas.tBolt & 1) == 0) {
                a.SetGray(0xffffff);
                a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
            }
        }
    }
}

// RVA: 0x3941B0 Offset: 0x392DB0 VA: 0x103941B0
public static bool isMouseFocus(int a, int b, int c, int d) {
    if (a <= GameCanvas.pxMouse && GameCanvas.pxMouse <= c + a && b <= GameCanvas.pyMouse) {
        return GameCanvas.pyMouse <= d + b;
    }
    return false;
}

// RVA: 0x388460 Offset: 0x387060 VA: 0x10388460
public static void PaintBar(mGraphics a, int b, int c, int d, int e) {
    try
    {
        int idx = b - 1;
        if (idx == GameCanvas.imgBG.Length - 1) {
            if (GameScr.getNpcTask().fireEffectActive || GameScr.getNpcTask().urgentAnnouncement) {
                a.SetGray(GameScr.getNpcTask().effectTintColor);
                a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                if (GameCanvas.typeBg == 2 || GameCanvas.typeBg == 4 || GameCanvas.typeBg == 7) {
                    GameCanvas.PaintBorder(a);
                    GameCanvas.PaintFrame(a);
                }
                if (GameScr.getNpcTask().urgentAnnouncement && !GameCanvas.lowGraphic) {
                    FireWorkShow.Paint(a);
                }
                return;
            }
        }
        if (GameCanvas.imgBG[idx] == null || GameCanvas.intArray_hhs[idx] <= 0) {
            return;
        }
        if (GameCanvas.intArray_hjk[idx] != 0) {
            GameCanvas.intArray_hjk[idx] = GameCanvas.intArray_hjk[idx] + GameCanvas.intArray_hjl[idx];
        }
        int h_arg = GameScr.camY;
        if (GameCanvas.h < h_arg) {
            h_arg = GameCanvas.h;
        }
        if (GameCanvas.intArray_hjj[idx] == 0) {
            int x = 0;
            while (GameScr.screenWidth > x) {
                a.DrawImageSimple(GameCanvas.imgBG[idx], x, GameCanvas.intArray_hjs[idx] - (c < 1 ? 0 : h_arg >> (byte)c), 0);
                x = x + GameCanvas.intArray_hhs[idx];
            }
        } else {
            int x = -(((GameScr.camX + GameCanvas.intArray_hjk[idx]) >> (byte)GameCanvas.intArray_hjj[idx]) % GameCanvas.intArray_hhs[idx]);
            while (GameScr.screenWidth > x) {
                a.DrawImageSimple(GameCanvas.imgBG[idx], x, GameCanvas.intArray_hjs[idx] - (c < 1 ? 0 : h_arg >> (byte)c), 0);
                x = x + GameCanvas.intArray_hhs[idx];
            }
        }
        if (d != -1) {
            if (idx == GameCanvas.nBg - 1) {
                GameCanvas.PaintBox(a, d, 0, -(h_arg >> c), GameScr.screenWidth, GameCanvas.intArray_hjs[idx], c);
            } else {
                GameCanvas.PaintBox(a, d, 0, GameCanvas.intArray_hht[b - 2] + GameCanvas.intArray_hjs[b - 2], GameScr.screenWidth, (GameCanvas.intArray_hjs[idx] - GameCanvas.intArray_hht[b - 2]) - GameCanvas.intArray_hjs[b - 2], c);
            }
        }
        if (e != -1) {
            int yNext = (idx == 0) ? GameScr.screenHeight : GameCanvas.intArray_hjs[b - 2];
            GameCanvas.PaintBox(a, e, 0, GameCanvas.intArray_hht[idx] + GameCanvas.intArray_hjs[idx], GameScr.screenWidth, ((yNext - GameCanvas.intArray_hht[idx]) - GameCanvas.intArray_hjs[idx]) + 0x50, c);
        }
        if (GameCanvas.currentScreen == (object)GameScr.instance) {
            if (b == 1) {
                if (GameCanvas.typeBg == 0xb) {
                    a.DrawImageSimple(GameCanvas.imgSun2, 400 - (GameScr.camX >> (byte)GameCanvas.intArray_hjj[0]), (GameCanvas.intArray_hjs[0] - (h_arg >> 2)) + 0x1e, GraphicsAnchors.anchorBottomCenter);
                }
                if (GameCanvas.typeBg == 0xd) {
                    a.DrawImageSimple(GameCanvas.imgBG[1], TileMap.mapTileWidth * 6 - (GameScr.camX >> (byte)GameCanvas.intArray_hjj[0]), (GameCanvas.intArray_hjs[0] - (h_arg >> 3)) + 0x1e, 0);
                    a.DrawImageClipFlipped(GameCanvas.imgBG[1], 0, 0, GameCanvas.intArray_hhs[1], GameCanvas.intArray_hht[1], 2, (TileMap.mapTileWidth * 6 - (GameScr.camX >> (byte)GameCanvas.intArray_hjj[0])) + GameCanvas.intArray_hhs[1], (GameCanvas.intArray_hjs[0] - (h_arg >> 3)) + 0x1e, 0);
                }
            } else if (b == 3) {
                if (TileMap.mapID == 1 && GameCanvas.imgCaycot != null) {
                    int cayH = mGraphics.GetImageHeight(GameCanvas.imgCaycot);
                    if (cayH > 0) {
                        int rows = TileMap.mapPixelHeight / cayH;
                        for (int i = 0; i < rows; i++) {
                            a.DrawImageSimple(GameCanvas.imgCaycot, 300 - (GameScr.camX >> (byte)GameCanvas.intArray_hjj[2]), cayH * i - (h_arg >> 3), 0);
                        }
                    }
                }
            }
        }
        EffecMn.PaintAt(a, -((GameScr.camX + GameCanvas.intArray_hjk[idx]) >> (byte)GameCanvas.intArray_hjj[idx]), (GameCanvas.intArray_hjs[idx] + GameCanvas.intArray_hht[idx]) - (h_arg >> (byte)c), idx);
    }
    catch (System.Exception ex)
    {
        mSystem.println("Loi ham paint bground: " + ex.ToString());
    }
}

// RVA: 0x396800 Offset: 0x395400 VA: 0x10396800
public static Image LoadImageRes(string a) {
    try
    {
        string path = GameCanvas.ImagePath(string.Concat("res/x", mGraphics.zoomLevel.ToString(), a));
        return Image.createImage(path);
    }
    catch (System.Exception ex)
    {
        return null;
    }
}

// RVA: 0x3850C0 Offset: 0x383CC0 VA: 0x103850C0
public void resetToLoginScrz() { GameCanvas.paintz = new DrawUtil(); }

// RVA: 0x396290 Offset: 0x394E90 VA: 0x10396290
public static Image LoadImageX(string a) {
    string path = GameCanvas.ImagePath(string.Concat(Main.res, "/x", mGraphics.zoomLevel.ToString(), a));
    Image img = null;
    try
    {
        img = Image.createImage(path);
    }
    catch (System.Exception ex)
    {
    }
    if (img == null) {
        try
        {
            string[] parts = Res.SplitString(path, "/", 0);
            string path2 = string.Concat("x", mGraphics.zoomLevel.ToString(), parts[parts.Length - 1]);
            // Binary LoadImageX 0x10396290 does exactly ONE ReadSBytes (0x1039649E);
            // there is no ".png" second read. The ".png" key can never exist: the
            // only writer (-74 kind 2, Controller.cs:1355-1361) strips ".png" via
            // ImagePath. Deleted the dead fallback read.
            sbyte[] data = StorageUtil.ReadSBytes(path2);
            if (data != null) {
                return Image.FromSBytes(data, 0, data.Length);
            }
        }
        catch (System.Exception ex)
        {
            mSystem.println("Loi ham khong tim thay a: " + ex.ToString());
        }
    }
    return img;
}
}


