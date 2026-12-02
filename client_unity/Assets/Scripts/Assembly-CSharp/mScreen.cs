// ScreenBase — MOD X - H TEAM (ModX_Game).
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


public class mScreen
{
// Fields
public Command left; // 0x8
public Command center; // 0xC
public Command right; // 0x10
public Command cmdClose; // 0x14
public static int ITEM_HEIGHT; // 0x0
public static int yOpenKeyBoard; // 0x4
public static int cmdW; // 0x8
public static int cmdH; // 0xC
public static int keyTouch = -1; // 0x10
public static int keyMouse = -1; // 0x14

// Methods

// RVA: 0x20B520 Offset: 0x20A120 VA: 0x1020B520 Slot: 4
public virtual void Update() {
    bool[] keys = GameCanvas.boolArray_hfq;
    int idx = 5;
    if (Main.isPC)
    {
        idx = 0x19;
    }
    if (keys[idx])
    {
        goto PressRight;
    }
    if (GameCanvas.currentScreen != null && mScreen.ContainsButton(GameCanvas.currentScreen.center))
    {
        goto PressRight;
    }
    goto Section2;
    PressRight:
    int idx2 = 5;
    if (Main.isPC)
    {
        idx2 = 0x19;
    }
    GameCanvas.boolArray_hfq[idx2] = false;
    mScreen.keyTouch = -1;
    GameCanvas.isPointerClick = false;
    if (center != null)
    {
        center.setType();
    }
    Section2:
    if (GameCanvas.boolArray_hfq[12] == false)
    {
        if (GameCanvas.currentScreen == null || mScreen.ContainsButton(GameCanvas.currentScreen.left) == false)
        {
            goto Section3;
        }
    }
    GameCanvas.boolArray_hfq[12] = false;
    mScreen.keyTouch = -1;
    GameCanvas.isPointerClick = false;
    if (ChatTextField.Instance().isShow == false)
    {
        if (left != null)
        {
            left.setType();
        }
    }
    else if (ChatTextField.Instance().left != null)
    {
        ChatTextField.Instance().left.setType();
    }
    Section3:
    if (GameCanvas.boolArray_hfq[13] == false)
    {
        if (GameCanvas.currentScreen == null || mScreen.ContainsButton(GameCanvas.currentScreen.right) == false)
        {
            return;
        }
    }
    GameCanvas.boolArray_hfq[13] = false;
    mScreen.keyTouch = -1;
    GameCanvas.isPointerClick = false;
    if (ChatTextField.Instance().isShow == false)
    {
        if (right != null)
        {
            right.setType();
        }
        return;
    }
    if (ChatTextField.Instance().right != null)
    {
        ChatTextField.Instance().right.setType();
    }
}

// RVA: 0x20B3C0 Offset: 0x209FC0 VA: 0x1020B3C0 Slot: 5
public virtual void Paint(mGraphics a) {
    int num1 = a.getClipY();
    int num2 = a.GetTranslateX();
    a.Translate(-num1, -num2);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h + 1);
    ChatTextField chat = ChatTextField.Instance();
    if (chat.isShow != false) {
      if (Main.isPC != false) {
        return;
      }
    }
    if (GameCanvas.currentDialog == null) {
      Menu menu = GameCanvas.menu;
      if (menu.showMenu == false) {
        DrawUtil paintz = GameCanvas.paintz;
        paintz.DrawPanel(a, left, center, right);
      }
    }
    return;
}

// RVA: 0x20B200 Offset: 0x209E00 VA: 0x1020B200
static mScreen() {
    yOpenKeyBoard = 100;
    cmdW = 68;
    cmdH = 26;
}

// RVA: 0x20B990 Offset: 0x20A590 VA: 0x1020B990
public static bool ContainsButton(Command a) {
    if (a == null)
    {
        return false;
    }
    if (-1 < a.x && a.y != 0)
    {
        return a.isPointerPressInside();
    }
    if (GameCanvas.currentDialog == null)
    {
        if (GameCanvas.currentScreen != null && a == GameCanvas.currentScreen.left)
        {
            if (GameCanvas.isPointer(0, GameCanvas.h - mScreen.cmdH - 5, mScreen.cmdW, mScreen.cmdH + 10))
            {
                mScreen.keyTouch = 0;
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                {
                    return true;
                }
            }
        }
        if (GameCanvas.currentScreen != null && a == GameCanvas.currentScreen.right)
        {
            if (GameCanvas.isPointer(GameCanvas.w - mScreen.cmdW, GameCanvas.h - mScreen.cmdH - 5, mScreen.cmdW, mScreen.cmdH + 10))
            {
                mScreen.keyTouch = 2;
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                {
                    return true;
                }
            }
        }
        if (GameCanvas.currentScreen == null || a != GameCanvas.currentScreen.center)
        {
            if (ChatPopup.currChatPopup == null)
            {
                return false;
            }
        }
        if (GameCanvas.isPointer((GameCanvas.w - mScreen.cmdW) >> 1, GameCanvas.h - mScreen.cmdH - 5, mScreen.cmdW, mScreen.cmdH + 10))
        {
            mScreen.keyTouch = 1;
            if (GameCanvas.isPointerDown == false)
            {
                return false;
            }
            return GameCanvas.isPointerClick;
        }
        return false;
    }
    if (GameCanvas.currentDialog.center != null)
    {
        if (GameCanvas.isPointer((GameCanvas.w - mScreen.cmdW) >> 1, GameCanvas.h - mScreen.cmdH - 5, mScreen.cmdW, mScreen.cmdH + 10))
        {
            mScreen.keyTouch = 1;
            if (a == GameCanvas.currentDialog.center)
            {
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                {
                    return true;
                }
            }
        }
    }
    if (GameCanvas.currentDialog.left != null)
    {
        if (GameCanvas.isPointer(0, GameCanvas.h - mScreen.cmdH - 5, mScreen.cmdW, mScreen.cmdH + 10))
        {
            mScreen.keyTouch = 0;
            if (a == GameCanvas.currentDialog.left)
            {
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                {
                    return true;
                }
            }
        }
    }
    if (GameCanvas.currentDialog.right == null)
    {
        return false;
    }
    if (GameCanvas.isPointer(GameCanvas.w - mScreen.cmdW, GameCanvas.h - mScreen.cmdH - 5, mScreen.cmdW, mScreen.cmdH + 10))
    {
        mScreen.keyTouch = 2;
        if (a != GameCanvas.currentDialog.right)
        {
            if (a != ChatTextField.Instance().right)
            {
                return false;
            }
        }
        if (GameCanvas.isPointerDown == false)
        {
            return false;
        }
        return GameCanvas.isPointerClick;
    }
    return false;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public virtual void OnOpen() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public virtual void keyPress(int a) { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public mScreen() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x20B270 Offset: 0x209E70 VA: 0x1020B270 Slot: 8
public virtual void UpdateAlt() {
    GameCanvas.clearKeyPressed();
    GameCanvas.updateBG();
    if (GameCanvas.currentScreen != null)
    {
        GameCanvas.currentScreen.OnOpen();
    }
    GameCanvas.currentScreen = this;
    Res.outz(string.Concat(">>>>>>>>>>cur Screen: ", GameCanvas.currentScreen == null ? null : GameCanvas.currentScreen.ToString()));
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 9
public virtual void unLoad() {
  return;
}
}


