// Menu — MOD X - H TEAM (ModX_Game).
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


public class Menu
{
// Fields
public bool showMenu; // 0x8
public MyVector menuItems; // 0xC
public int menuSelectedItem; // 0x10
public int menuY; // 0x14
public int menuWidth; // 0x18
public int menuW; // 0x1C
public int menuH; // 0x20
public static int[] itemYs; // 0x0
public static int cmtoX; // 0x4
public static int cmx; // 0x8
public static int cmdy; // 0xC
public static int cmvy; // 0x10
public static int cmxLim; // 0x14
public static int xc; // 0x18
private Command left; // 0x24
private Command right; // 0x28
private Command center; // 0x2C
public static Image imgMenu1; // 0x1C
public static Image imgMenu2; // 0x20
private bool disableClose; // 0x30
public int tDelay; // 0x34
public int w; // 0x38
private int pa; // 0x3C
private bool trans; // 0x40
private int pointerDownTime; // 0x44
private int pointerDownFirstX; // 0x48
private int[] pointerXTrail; // 0x4C
private bool pointerIsDowning; // 0x50
private bool isDownWhenRunning; // 0x51
private bool wantUpdateList; // 0x52
private int waitToPerform; // 0x54
private int cmRun; // 0x58
private bool touch; // 0x5C
private bool close; // 0x5D
private int cmvx; // 0x60
private int cmdx; // 0x64
private bool isClose; // 0x68
public bool[] itemPerformed; // 0x6C
public static long lastAutoPressTime; // 0x28
public bool openedViaRefresh; // 0x70

// Methods

// RVA: 0x1F0650 Offset: 0x1EF250 VA: 0x101F0650
public static void loadBg() {
    Menu.imgMenu1 = GameCanvas.LoadImage("/mainImage/myTexture2dbtMenu1.png");
    Menu.imgMenu2 = GameCanvas.LoadImage("/mainImage/myTexture2dbtMenu2.png");
    return;
}

// RVA: 0x1F0710 Offset: 0x1EF310 VA: 0x101F0710
public void startWithoutCloseButton(MyVector a, int b) {
  OpenMenu(a, b);
  disableClose = 1 != 0;
  return;
}

// RVA: 0x1F0730 Offset: 0x1EF330 VA: 0x101F0730
public void startAt(MyVector a, int b, int c) {
    int num1;
    int num2;
  openedViaRefresh = 0 != 0;
  OpenMenu(a, 0);
  menuY = b + 2;
  menuWidth = c;
  while (true) {
    num2 = menuWidth;
    num1 = menuH;
    if (num1 + num2 <= GameCanvas.h) break;
    menuWidth = menuWidth + -2;
  }
  num2 = menuY;
  while (true) {
    if (num2 < 2) {
      return;
    }
    num2 = menuY;
    num1 = w;
    if (num1 + num2 <= GameCanvas.w + -2) break;
    num2 = menuY + -1;
    menuY = num2;
  }
  return;
}

// RVA: 0x1F0810 Offset: 0x1EF410 VA: 0x101F0810
public void RefreshMenu(MyVector a, int b) {
  OpenMenu(a, b);
  openedViaRefresh = 1 != 0;
  return;
}

// RVA: 0x1F0830 Offset: 0x1EF430 VA: 0x101F0830
public void OpenMenu(MyVector a, int b) {
    if (GlassModMenuBridge.TryShowModMenuAsGlassDialog(a, b))
    {
        return;
    }
    openedViaRefresh = false;
    if (showMenu)
    {
        return;
    }
    isClose = false;
    touch = false;
    close = false;
    tDelay = 0;
    if (a.Size() == 1)
    {
        menuSelectedItem = 0;
        Command cmd0 = (Command)a.Get(0);
        if (cmd0 != null && cmd0.caption.Equals(mResources.saying))
        {
            cmd0.setType();
            showMenu = false;
            TopNotifyBanner.Start();
            return;
        }
    }
    SoundMn.GetInstance().HP_MPup();
    itemPerformed = new bool[a.Size()];
    disableClose = false;
    ChatPopup.currChatPopup = null;
    Effect2.vEffect2.removeAllElements();
    Effect2.vEffect2Outside.removeAllElements();
    TopNotifyBanner.Stop();
    if (a.Size() == 0)
    {
        return;
    }
    menuItems = a;
    menuW = 0x3c;
    menuH = 0x3c;
    for (int i = 0; i < a.Size(); i++)
    {
        Command cmd = (Command)a.Get(i);
        cmd.isDisplay = false;
        mFont.tahoma_7_yellow.GetTextWidthTrimmed(cmd.caption);
        MyVector vec = mFont.tahoma_7_yellow.CreateTextImage(cmd.caption, menuW - 10);
        string[] lines = new string[vec.Size()];
        for (int j = 0; j < vec.Size(); j++)
        {
            lines[j] = (string)vec.Get(j);
        }
        cmd.captionLines = lines;
    }
    Menu.itemYs = new int[a.Size()];
    menuY = (GameCanvas.w - menuW * a.Size()) / 2;
    if (menuY < 1)
    {
        menuY = 1;
    }
    int baseW = (GameCanvas.h - DrawUtil.bottomMargin) - menuH;
    if (GameCanvas.isTouch)
    {
        menuWidth = baseW - 5;
    }
    else
    {
        menuWidth = baseW - 2;
    }
    menuWidth = menuWidth + 0x1b;
    for (int i = 0; i < Menu.itemYs.Length; i++)
    {
        Menu.itemYs[i] = GameCanvas.h;
    }
    showMenu = true;
    menuSelectedItem = 0;
    Menu.cmxLim = menuW * menuItems.Size() - GameCanvas.w;
    if (Menu.cmxLim < 0)
    {
        Menu.cmxLim = 0;
    }
    Menu.cmtoX = 0;
    Menu.cmx = 0;
    Menu.xc = 0x32;
    w = menuW * a.Size() - 1;
    if (GameCanvas.w - 2 < w)
    {
        w = GameCanvas.w - 2;
    }
    if (!GameCanvas.isTouch)
    {
        return;
    }
    if (Main.isPC)
    {
        return;
    }
    menuSelectedItem = -1;
}

// RVA: 0x1F0F60 Offset: 0x1EFB60 VA: 0x101F0F60
public bool isScrolling() {
    if (Menu.itemYs == null || Menu.itemYs.Length == 0)
    {
        return false;
    }
    if (!isClose)
    {
        if (menuWidth < Menu.itemYs[Menu.itemYs.Length - 1])
        {
            return true;
        }
        return false;
    }
    return Menu.itemYs[Menu.itemYs.Length - 1] < GameCanvas.h;
}

internal void ForceCloseMenu() {
    isClose = false;
    showMenu = false;
    close = false;
    touch = false;
    waitToPerform = 0;
    TopNotifyBanner.Stop();
}

private static string NormalizeMenuCaption(string raw) {
    if (string.IsNullOrEmpty(raw))
    {
        return string.Empty;
    }
    string s = raw.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ").Replace("\u0008", " ");
    while (s.Contains("  "))
    {
        s = s.Replace("  ", " ");
    }
    return s.Trim().ToLowerInvariant();
}

// RVA: 0x1F1010 Offset: 0x1EFC10 VA: 0x101F1010
public void updateMenuKey() {
    if (GameScr.getNpcTask().fireEventActive && GameScr.getNpcTask().fireRefreshPending)
    {
        return;
    }
    if (!showMenu)
    {
        return;
    }
    if (isScrolling())
    {
        return;
    }
    if (menuItems == null || menuItems.Size() == 0)
    {
        return;
    }
    if (GameCanvas.keyAsciiPress == 119)
    {
        GameCanvas.keyAsciiPress = 0;
        AutoController.instance.CaptureScreenshot();
    }
    bool[] keys = GameCanvas.boolArray_hfq;
    if (!keys[Main.isPC ? 21 : 2])
    {
        if (keys[Main.isPC ? 23 : 4])
        {
            menuSelectedItem--;
            if (menuSelectedItem < 0)
            {
                menuSelectedItem = menuItems.Size() - 1;
            }
            Menu.cmtoX = (menuW * menuSelectedItem - GameCanvas.w / 2) + menuW;
            if (Menu.cmxLim < Menu.cmtoX)
            {
                Menu.cmtoX = Menu.cmxLim;
            }
            if (Menu.cmtoX < 0)
            {
                Menu.cmtoX = 0;
            }
            if (menuSelectedItem == menuItems.Size() - 1 || menuSelectedItem == 0)
            {
                Menu.cmx = Menu.cmtoX;
            }
        }
        else if (keys[Main.isPC ? 22 : 8] || keys[Main.isPC ? 24 : 6])
        {
            menuSelectedItem++;
            if (menuItems.Size() - 1 < menuSelectedItem)
            {
                menuSelectedItem = 0;
            }
            Menu.cmtoX = (menuW * menuSelectedItem - GameCanvas.w / 2) + menuW;
            if (Menu.cmxLim < Menu.cmtoX)
            {
                Menu.cmtoX = Menu.cmxLim;
            }
            if (Menu.cmtoX < 0)
            {
                Menu.cmtoX = 0;
            }
            if (menuSelectedItem == menuItems.Size() - 1 || menuSelectedItem == 0)
            {
                Menu.cmx = Menu.cmtoX;
            }
        }
        else if (!keys[Main.isPC ? 25 : 5])
        {
            if (!keys[12])
            {
                goto Activate;
            }
            else
            {
                if (GameScr.getNpcTask().isFireMapActive()
                    && TileMap.mapID == GameScr.getNpcTask().fireMapId
                    && TileMap.zoneID == GameScr.getNpcTask().fireZoneId
                    && !GameCanvas.panel.isShow && openedViaRefresh)
                {
                    goto Activate;
                }
                if (isScrolling())
                {
                    return;
                }
                if (left.idAction > 0)
                {
                    goto CloseSound;
                }
                waitToPerform = 2;
            }
            goto CloseSound;
        Activate:
            if (GameScr.getNpcTask().isFireMapActive()
                && TileMap.mapID == GameScr.getNpcTask().fireMapId
                && TileMap.zoneID == GameScr.getNpcTask().fireZoneId
                && !GameCanvas.panel.isShow && openedViaRefresh)
            {
                goto PointerSection;
            }
            if (disableClose)
            {
                goto PointerSection;
            }
            if (!keys[13] && !mScreen.ContainsButton(right))
            {
                goto PointerSection;
            }
            if (isScrolling())
            {
                return;
            }
            if (!close)
            {
                close = true;
            }
            isClose = true;
        CloseSound:
            SoundMn.GetInstance().buttonClose();
        }
        else if (center == null)
        {
            waitToPerform = 2;
        }
        else if (center.idAction > 0 && center.actionListener == GameScr.getNpcTask())
        {
            GameScr.getNpcTask().actionPerform(center.idAction, center.p);
        }
    }
    else
    {
        menuSelectedItem--;
        if (menuSelectedItem < 0)
        {
            menuSelectedItem = menuItems.Size() - 1;
        }
        Menu.cmtoX = (menuW * menuSelectedItem - GameCanvas.w / 2) + menuW;
        if (Menu.cmxLim < Menu.cmtoX)
        {
            Menu.cmtoX = Menu.cmxLim;
        }
        if (Menu.cmtoX < 0)
        {
            Menu.cmtoX = 0;
        }
        if (menuSelectedItem == menuItems.Size() - 1 || menuSelectedItem == 0)
        {
            Menu.cmx = Menu.cmtoX;
        }
    }
    PointerSection:
    ChatPopup quest = GameCanvas.panel.cp;
    int u6 = 1;
    if (quest != null && quest.isClip)
    {
        if (GameCanvas.isPointer(quest.cx, 0, quest.sayWidth + 2, quest.ch))
        {
            quest.updateKey();
            u6 = 0;
        }
    }
    int u8 = 0;
    if (!disableClose && GameCanvas.isPointerClick && !GameCanvas.isPointerHoldIn(menuY, menuWidth, w, menuH) && !pointerIsDowning)
    {
        u8 = GameScr.getNpcTask().isFireMapActive() ? 0 : 1;
    }
    if ((u8 & u6) != 0)
    {
        if (isScrolling())
        {
            return;
        }
        pointerDownFirstX = 0;
        pointerDownTime = 0;
        pointerIsDowning = false;
        GameCanvas.resetBg();
        Res.Log("menu select= " + menuSelectedItem);
        isClose = true;
        close = true;
        SoundMn.GetInstance().buttonClose();
        return;
    }
    if (GameCanvas.bRun)
    {
        bool filled = false;
        if (!pointerIsDowning && GameCanvas.isPointerHoldIn(menuY, menuWidth, w, menuH))
        {
            int i = 0;
            while (true)
            {
                if (pointerXTrail.Length <= i)
                {
                    pointerDownFirstX = GameCanvas.px;
                    pointerIsDowning = true;
                    isDownWhenRunning = cmRun != 0;
                    cmRun = 0;
                    filled = true;
                    break;
                }
                pointerXTrail[i] = GameCanvas.px;
                i++;
            }
        }
        if (pointerIsDowning && !filled)
        {
            pointerDownTime++;
            if (pointerDownTime > 5 && pointerDownFirstX == GameCanvas.px && !isDownWhenRunning)
            {
                pointerDownFirstX = -1000;
                menuSelectedItem = ((GameCanvas.px - menuY) + Menu.cmtoX) / menuW;
            }
            int diff = GameCanvas.px - pointerXTrail[0];
            if (diff != 0 && menuSelectedItem != -1)
            {
                menuSelectedItem = -1;
            }
            for (int j = pointerXTrail.Length - 1; j > 0; j--)
            {
                pointerXTrail[j] = pointerXTrail[j - 1];
            }
            pointerXTrail[0] = GameCanvas.px;
            Menu.cmtoX -= diff;
            if (Menu.cmtoX < 0)
            {
                Menu.cmtoX = 0;
            }
            if (Menu.cmxLim < Menu.cmtoX)
            {
                Menu.cmtoX = Menu.cmxLim;
            }
            if (Menu.cmx < 0 || Menu.cmxLim < Menu.cmx)
            {
                diff /= 2;
            }
            Menu.cmx -= diff;
            int q = (int)(((long)GameCanvas.h * 0x55555555L) >> 32) - GameCanvas.h;
            q = (q >> 1) + (int)((uint)q >> 31);
            wantUpdateList = Menu.cmx < q;
        }
    }
    if (GameCanvas.isPointerClick && !pointerIsDowning
        && GameCanvas.isPointerHoldIn(menuY, menuWidth, w, menuH)
        && Res.tan(GameCanvas.px - GameCanvas.pxFirst) < 20
        && Res.tan(GameCanvas.py - GameCanvas.pyFirst) < 20
        && cmRun == 0)
    {
        int fastIdx = ((GameCanvas.px - menuY) + Menu.cmtoX) / menuW;
        if (fastIdx >= 0 && fastIdx < menuItems.Size())
        {
            cmRun = 0;
            Menu.cmtoX = Menu.cmx;
            pointerDownFirstX = -1000;
            menuSelectedItem = fastIdx;
            waitToPerform = 10;
            GameCanvas.isPointerClick = false;
        }
    }
    if (GameCanvas.isPointerClick && pointerIsDowning)
    {
        int pY = GameCanvas.px;
        int first = pointerXTrail[0];
        GameCanvas.isPointerClick = false;
        bool snapped = false;
        if (Res.tan(pY - first) < 20)
        {
            if (Res.tan(GameCanvas.px - pointerDownFirstX) <= 19 && !isDownWhenRunning)
            {
                cmRun = 0;
                Menu.cmtoX = Menu.cmx;
                pointerDownFirstX = -1000;
                waitToPerform = 10;
                menuSelectedItem = ((GameCanvas.px - menuY) + Menu.cmtoX) / menuW;
                snapped = true;
            }
        }
        if (!snapped)
        {
            if (menuSelectedItem == -1 || pointerDownTime < 6)
            {
                if (menuSelectedItem == -1 && !isDownWhenRunning)
                {
                    if (Menu.cmx < 0)
                    {
                        Menu.cmtoX = 0;
                    }
                    else if (Menu.cmxLim < Menu.cmx)
                    {
                        Menu.cmtoX = Menu.cmxLim;
                    }
                    else
                    {
                        int v = GameCanvas.px - pointerXTrail[2];
                        if (v < 11)
                        {
                            cmRun = v < -10 ? 1000 : 0;
                        }
                        else
                        {
                            cmRun = -1000;
                        }
                    }
                }
            }
            else
            {
                waitToPerform = 1;
            }
        }
        pointerIsDowning = false;
        pointerDownTime = 0;
        GameCanvas.isPointerClick = false;
    }
    GameCanvas.clearKeyPressed();
    GameCanvas.updateBG();
}

// RVA: 0x1F2170 Offset: 0x1F0D70 VA: 0x101F2170
public void moveCamera() {
    if (cmRun != 0 && !pointerIsDowning)
    {
        Menu.cmtoX = Menu.cmtoX + cmRun / 100;
        if (Menu.cmtoX < 0)
        {
            Menu.cmtoX = 0;
        }
        else if (Menu.cmxLim < Menu.cmtoX)
        {
            Menu.cmtoX = Menu.cmxLim;
        }
        else
        {
            Menu.cmx = Menu.cmtoX;
        }
        cmRun = (cmRun * 9) / 10;
        if ((uint)(cmRun + 99) < 199)
        {
            cmRun = 0;
        }
    }
    if (Menu.cmx != Menu.cmtoX && !pointerIsDowning)
    {
        int delta = (Menu.cmtoX - Menu.cmx) * 4;
        cmvx = delta;
        cmdx = cmdx + delta;
        Menu.cmx = (cmdx >> 4) + Menu.cmx;
        cmdx = cmdx & 0xf;
    }
}

// RVA: 0x1F2280 Offset: 0x1F0E80 VA: 0x101F2280
public void paintMenu(mGraphics a) {
    if (GameScr.getNpcTask().fireEventActive && GameScr.getNpcTask().fireRefreshPending)
    {
        return;
    }
    a.Translate(-(a.translateX / mGraphics.zoomLevel), -(a.translateY / (mGraphics.zoomLevel + mGraphics.addYWhenOpenKeyBoard)));
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    a.Translate(-Menu.cmx, 0);
    for (int i = 0; i < menuItems.Size(); i++)
    {
        Image img;
        if (i == menuSelectedItem)
        {
            img = Menu.imgMenu2;
        }
        else
        {
            img = Menu.imgMenu1;
        }
        a.DrawImageCentered(img, menuW * i + menuY + 1, Menu.itemYs[i], 0);
        Command cmd = (Command)menuItems.Get(i);
        string[] lines = cmd.captionLines;
        if (lines == null)
        {
            lines = new string[] { ((Command)(object)((Command)menuItems.Get(i))).caption };
        }
        int dy = menuH - lines.Length * 14;
        if (dy < 0)
        {
            dy = dy + 1;
        }
        int textY = Menu.itemYs[i] + (dy >> 1);
        if (!Main.isResBase)
        {
            for (int j = 0; j < lines.Length; j++)
            {
                string prefix;
                if (i == menuSelectedItem)
                {
                    prefix = "<color=#070046>";
                }
                else if (!cmd.isDisplay)
                {
                    prefix = "<color=#002c2a>";
                }
                else
                {
                    prefix = "<color=red>";
                }
                string text = prefix + lines[j] + "</color>";
                mFont.tahoma_7b_white.DrawTextAligned(a, text, menuW * i + menuW / 2 + menuY, textY + 1 + j * 14, 2, 0);
            }
        }
        else
        {
            for (int j = 0; j < lines.Length; j++)
            {
                mFont font;
                if (i == menuSelectedItem)
                {
                    font = mFont.tahoma_7b_green2;
                }
                else if (!cmd.isDisplay)
                {
                    font = mFont.tahoma_7b_dark;
                }
                else
                {
                    font = mFont.tahoma_7b_red;
                }
                font.DrawTextAligned(a, lines[j], menuW * i + menuW / 2 + menuY, textY + 1 + j * 14, 2, 0);
            }
        }
    }
    int clipH = a.getClipY();
    int transX = a.GetTranslateX();
    a.Translate(-clipH, -transX);
}

// RVA: 0x1F28A0 Offset: 0x1F14A0 VA: 0x101F28A0
public void doCloseMenu() {
    Res.Log("CLOSE MENU");
    isClose = false;
    showMenu = false;
    TopNotifyBanner.Stop();
    if (!close)
    {
        if (!touch)
        {
            return;
        }
        Panel screen = (Panel)(object)GameCanvas.panel;
            screen.cp = null;
            Panel screen2 = (Panel)(object)GameCanvas.panel2;
            if (screen2 != null && screen2.cp != null)
            {
                screen2.cp = null;
            }
            if (menuSelectedItem < 0 || menuItems == null || menuSelectedItem >= menuItems.Size())
            {
                return;
            }
                Command cmd = (Command)menuItems.Get(menuSelectedItem);
                if (cmd == null)
                {
                    return;
                }
                SoundMn.GetInstance().buttonClose();
                    cmd.setType();
                    return;
        return;
    }
    Panel main = (Panel)(object)GameCanvas.panel;
    main.cp = null;
    Char.chatPopup = null;
    Panel second = (Panel)(object)GameCanvas.panel2;
    if (second == null)
    {
        return;
    }
    if (second.cp == null)
    {
        return;
    }
    second.cp = null;
}

// RVA: 0x1F2BC0 Offset: 0x1F17C0 VA: 0x101F2BC0
public void performSelect() {
    TopNotifyBanner.Stop();
    if (menuSelectedItem >= 0 && menuItems != null && menuSelectedItem < menuItems.Size())
    {
        Command cmd = (Command)menuItems.Get(menuSelectedItem);
        if (cmd != null)
        {
            cmd.setType();
            return;
        }
    }
}

// RVA: 0x1F2C70 Offset: 0x1F1870 VA: 0x101F2C70
public void updateMenu() {
    if (cmRun != 0 && !pointerIsDowning)
    {
        Menu.cmtoX = cmRun / 100 + Menu.cmtoX;
        if (Menu.cmtoX < 0)
        {
            Menu.cmtoX = 0;
        }
        else if (Menu.cmxLim < Menu.cmtoX)
        {
            Menu.cmtoX = Menu.cmxLim;
        }
        else
        {
            Menu.cmx = Menu.cmtoX;
        }
        cmRun = cmRun * 9 / 10;
        if ((uint)(cmRun + 99) < 199)
        {
            cmRun = 0;
        }
    }
    if (Menu.cmx != Menu.cmtoX && !pointerIsDowning)
    {
        int delta = (Menu.cmtoX - Menu.cmx) * 4;
        cmdx = cmdx + delta;
        cmvx = delta;
        Menu.cmx = (cmdx >> 4) + Menu.cmx;
        cmdx = cmdx & 0xF;
    }
    if (!isClose)
    {
        long now = mSystem.CurrentTimeMillis();
        if (!isScrolling() && menuItems != null && now - Menu.lastAutoPressTime >= 301)
        {
            AutoDailyTaskModule daily = AutoDailyTaskModule.instance;
            bool dailyActiveAtMap47 = TileMap.mapID == 47 && daily != null && daily.flagEnabled != null && daily.flagEnabled.value;
            bool hasRewardOption = false;
            if (dailyActiveAtMap47)
            {
                for (int r = 0; r < menuItems.Size(); r++)
                {
                    Command rCmd = (Command)menuItems.Get(r);
                    if (rCmd != null && rCmd.caption != null)
                    {
                        string rCap = NormalizeMenuCaption(rCmd.caption);
                        if (rCap.Contains("nhận") && rCap.Contains("thưởng"))
                        {
                            hasRewardOption = true;
                            break;
                        }
                    }
                }
            }
            for (int i = 0; i < menuItems.Size(); i++)
            {
                Command cmd = (Command)menuItems.Get(i);
                if (cmd == null)
                {
                    continue;
                }
                bool press = cmd.IsPressed();
                if (!press && dailyActiveAtMap47 && cmd.caption != null)
                {
                    string cap = NormalizeMenuCaption(cmd.caption);
                    if (cap.Contains("nhận") && cap.Contains("thưởng"))
                    {
                        press = true;
                    }
                    else if (!hasRewardOption)
                    {
                        if (cap.Contains("nhiệm vụ") && cap.Contains("hàng ngày"))
                        {
                            press = true;
                        }
                        else if (cap.Equals("dễ"))
                        {
                            if (daily.currentMapId == 0)
                            {
                                press = true;
                            }
                        }
                        else if (cap.Equals("siêu khó"))
                        {
                            if (daily.currentMapId == 2)
                            {
                                press = true;
                            }
                        }
                        else if (cap.Equals("khó"))
                        {
                            if (daily.currentMapId == 1)
                            {
                                press = true;
                            }
                        }
                        else
                        {
                            if (cap.Contains("chi tiết") && cap.Contains("nhiệm vụ") && (daily.currentQuest == null || (daily.currentQuest.isDone && daily.currentQuest.questType != -1)))
                            {
                                press = true;
                            }
                            if (!press && cap.Contains("hủy") && cap.Contains("nhiệm vụ") && daily.currentQuest != null && daily.currentQuest.questType == -1 && !daily.currentQuest.isDone)
                            {
                                press = true;
                            }
                            if (!press && daily.currentQuest != null && daily.currentQuest.questType == -1 && !daily.currentQuest.isDone && (cap.Equals("đồng ý") || cap.Equals("có") || cap.Equals("xác nhận")))
                            {
                                press = true;
                            }
                        }
                    }
                }
                if (press)
                {
                    Menu.lastAutoPressTime = now;
                    menuSelectedItem = i;
                    GameCanvas gameCanvas = GameCanvas.Instance();
                    if (gameCanvas != null)
                    {
                        gameCanvas.keyReleasedz(-5);
                        goto TailLoop;
                    }
                    break;
                }
            }
        }
    }
    else
    {
        tDelay++;
        int i = 0;
        if (Menu.itemYs == null || Menu.itemYs.Length == 0)
        {
            tDelay = 0;
            doCloseMenu();
            goto Decay;
        }
        while (Menu.itemYs != null)
        {
            if (Menu.itemYs.Length <= i)
            {
                if (GameCanvas.h <= Menu.itemYs[Menu.itemYs.Length - 1])
                {
                    tDelay = 0;
                    doCloseMenu();
                }
                goto Decay;
            }
            int elem = Menu.itemYs[i];
            if (elem < GameCanvas.h)
            {
                int delta = ((GameCanvas.h - elem) >> 1) + 2;
                if (delta < 1)
                {
                    delta = 1;
                }
                if (i < tDelay)
                {
                    Menu.itemYs[i] += delta;
                }
            }
            i++;
        }
    }
    TailLoop:
    tDelay++;
    int ti = 0;
    if (Menu.itemYs == null || Menu.itemYs.Length == 0)
    {
        tDelay = 0;
        goto Decay;
    }
    while (Menu.itemYs != null)
    {
        if (Menu.itemYs.Length <= ti)
        {
            if (Menu.itemYs[Menu.itemYs.Length - 1] <= menuWidth)
            {
                tDelay = 0;
            }
            goto Decay;
        }
        if (menuWidth < Menu.itemYs[ti] && ti < tDelay)
        {
            int delta = (Menu.itemYs[ti] - menuWidth) >> 1;
            if (delta < 1)
            {
                delta = 1;
            }
            Menu.itemYs[ti] -= delta;
        }
        ti++;
    }
    Decay:
    if (Menu.xc != 0)
    {
        Menu.xc >>= 1;
        if (Menu.xc < 0)
        {
            Menu.xc = 0;
        }
    }
    if (isScrolling() || waitToPerform < 1)
    {
        return;
    }
    waitToPerform--;
    if (waitToPerform != 0)
    {
        return;
    }
    if (menuSelectedItem > -1 && itemPerformed != null && menuSelectedItem < itemPerformed.Length && !itemPerformed[menuSelectedItem])
    {
        isClose = true;
        touch = true;
        if (GameCanvas.panel != null)
        {
            GameCanvas.panel.cp = null;
        }
        return;
    }
    TopNotifyBanner.Stop();
    if (menuSelectedItem < 0 || menuItems == null || menuSelectedItem >= menuItems.Size())
    {
        return;
    }
    {
        Command cmd = (Command)menuItems.Get(menuSelectedItem);
        if (cmd == null)
        {
            return;
        }
        cmd.setType();
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void perform(int a, object b) {
  return;
}

// RVA: 0x1F04F0 Offset: 0x1EF0F0 VA: 0x101F04F0
public Menu() {
    left = new Command(mResources.SELECT, 0);
    right = new Command(mResources.CLOSE, 0, GameCanvas.w - 0x47, (GameCanvas.h - mScreen.cmdH) + 1);
    pointerXTrail = new int[3];
}
}


