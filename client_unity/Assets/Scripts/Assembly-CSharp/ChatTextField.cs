// ChatBox — MOD X - H TEAM (ModX_Game).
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


public class ChatTextField : ICommandHandler // TypeDefIndex
{
// Fields
private static ChatTextField instance; // 0x0
public TField tfChat; // 0x8
public object object_gbg; // 0xC
public bool isShow; // 0x10
public ITextListener parentScreen; // 0x14
private long lastChatTime; // 0x18
public Command left; // 0x20
public Command cmdChat; // 0x24
public Command right; // 0x28
public Command center; // 0x2C
private int x; // 0x30
private int y; // 0x34
private int w; // 0x38
private int h; // 0x3C
private bool isPublic; // 0x40
public Command cmdChat2; // 0x44
public int yBegin; // 0x48
public int yUp; // 0x4C
public int KC; // 0x50
public string to; // 0x54
public string strChat; // 0x58

// Methods

// RVA: 0x17EBF0 Offset: 0x17D7F0 VA: 0x1017EBF0
public void initChatTextField() {
    if (!isShow)
    {
        return;
    }
    tfChat.setPasswordTest();
    if (!Main.isPC)
    {
        if (right != null)
        {
            right.caption = string.IsNullOrEmpty(tfChat.text) ? mResources.CLOSE : mResources.DELETE;
        }
        if (tfChat.justCompletedMobileDone)
        {
            tfChat.justCompletedMobileDone = false;
            if (!string.IsNullOrEmpty(tfChat.text) && left != null)
            {
                left.setType();
            }
            else
            {
                update();
            }
            return;
        }
        if (tfChat.justCanceledMobile)
        {
            tfChat.justCanceledMobile = false;
        }
        if (left != null && mScreen.ContainsButton(left))
        {
            left.setType();
            GameCanvas.resetBg();
            return;
        }
        if (right != null && mScreen.ContainsButton(right))
        {
            right.setType();
            GameCanvas.resetBg();
            return;
        }
        return;
    }
    bool[] arr = GameCanvas.boolArray_hfq;
    
    if (arr[15])
    {
        if (left != null)
        {
            if (tfChat.text != string.Empty)
            {
                left.setType();
            }
        }
        arr = GameCanvas.boolArray_hfq;
        
        arr[15] = false;
        arr[Main.isPC ? 0x19 : 5] = false;
    }
    arr = GameCanvas.boolArray_hfq;
    if (arr[14])
    {
        if (right != null)
        {
            right.setType();
        }
        arr = GameCanvas.boolArray_hfq;
        
        arr[14] = false;
    }
}

// RVA: 0x17E390 Offset: 0x17CF90 VA: 0x1017E390
public void SetTab(int a) {
    if (isShow)
    {
        tfChat.keyPressed(a);
    }
    string text = tfChat.text;
    bool eq = text.Equals(string.Empty);
    right.caption = eq ? mResources.CLOSE : mResources.DELETE;
}

// RVA: 0x17E8A0 Offset: 0x17D4A0 VA: 0x1017E8A0
public void updateWhenKeyBoardVisible() {
    if (!isShow)
    {
        return;
    }
    if (left != null)
    {
        if (GameCanvas.boolArray_hfq[12] || mScreen.ContainsButton(left))
        {
            left.setType();
        }
    }
    if (right != null)
    {
        if (GameCanvas.boolArray_hfq[13] || mScreen.ContainsButton(right))
        {
            right.setType();
        }
    }
    if (center != null)
    {
        if (GameCanvas.boolArray_hfq[Main.isPC ? 0x19 : 5] || mScreen.ContainsButton(center))
        {
            center.setType();
        }
    }
    if (isShow && GameCanvas.keyAsciiPress != 0)
    {
        
        tfChat.keyPressed(GameCanvas.keyAsciiPress);
        
        string text = tfChat.text;
        
        bool eq = text.Equals(string.Empty);
        
        right.caption = eq ? mResources.CLOSE : mResources.DELETE;
        GameCanvas.keyAsciiPress = 0;
    }
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
}

// RVA: 0x17E4D0 Offset: 0x17D0D0 VA: 0x1017E4D0
public void startChat(ITextListener a, string b) {
    try {
            right.caption = mResources.CLOSE;
            to = b;
            if (GameCanvas.currentDialog == null)
            {
                isShow = true;
            
                tfChat.isFocused = true;
                if (!Main.isPC)
                {
                
                    tfChat.setFocus(true);
                }
            }
                tfChat.SetText(string.Empty);
                    tfChat.clearAllText();
                    isPublic = false;
                    return;

    } catch (Exception e) { UnityEngine.Debug.Log(e); }
}

// RVA: 0x17E6D0 Offset: 0x17D2D0 VA: 0x1017E6D0
public void startChat2(ITextListener a, string b) {
    try {
        tfChat.setFocus(1 != 0);
        to = b;
        parentScreen = a;
        if (GameCanvas.currentDialog == null) {
          isShow = 1 != 0;
          if (Main.isPC == false) {
            tfChat.setFocus(1 != 0);
          }
        }
          tfChat.SetText(string.Empty);
            tfChat.clearAllText();
            isPublic = 0 != 0;
            return;
    } catch (Exception e) { UnityEngine.Debug.Log(e); }
}

[CompilerGenerated]
// RVA: 0x17F000 Offset: 0x17DC00 VA: 0x1017F000
private void OnChatText(string a) {
    tfChat.SetText(a);
    parentScreen.onChatFromMe(a, to);
    tfChat.SetText(string.Empty);
    Command num1 = right;
    string var2 = mResources.CLOSE;
    num1.caption = var2;
}


// RVA: 0x17DE70 Offset: 0x17CA70 VA: 0x1017DE70
public void updateKey() {
    left = new Command(mResources.OK, this, 8000, null, 1, (GameCanvas.h - mScreen.cmdH) + 1);
    right = new Command(mResources.DELETE, this, 0x1F41, null, GameCanvas.w - 0x46, (GameCanvas.h - mScreen.cmdH) + 1);
    center = new Command("Copy Text", this, 0x1F42, null, GameCanvas.w - 0x46, (GameCanvas.h - mScreen.cmdH) + 1);
    w = tfChat.width + 0x14;
    h = tfChat.height + 0x1A;
    x = GameCanvas.w / 2 - w / 2;
    y = tfChat.y - 0x12;
    if (0x140 < w)
    {
        w = 0x140;
    }
    if (!Main.isPC)
    {
        int maxMobileW = Math.Max(180, Math.Min(320, GameCanvas.w - 16));
        if (w > maxMobileW) w = maxMobileW;
        tfChat.width = Math.Max(120, w - 0x14);
        x = GameCanvas.w / 2 - w / 2;
        tfChat.x = x + 10;
    }
    left.x = x;
    right.x = x - 0x44 + w;
    if (GameCanvas.isTouch)
    {
        tfChat.y = tfChat.y - 5;
        y = y - 0x14;
        h = h + 0x1E;
        left.x = GameCanvas.w / 2 - 0x49;
        right.x = GameCanvas.w / 2 + 5;
        left.y = GameCanvas.h - 0x1E;
        right.y = GameCanvas.h - 0x1E;
    }
    cmdChat = new Command();
    cmdChat.actionChat = new ActionChat(OnChatText);
    cmdChat2 = new Command();
    cmdChat2.actionChat = new ActionChat(OnChatText2);
    yBegin = tfChat.y;
    yUp = GameCanvas.h / 2 + tfChat.height * -2;
    return;
}

[CompilerGenerated]
// RVA: 0x17F0D0 Offset: 0x17DCD0 VA: 0x1017F0D0
private void OnChatText2(string a) {
  if (parentScreen != null) {
    tfChat.SetText(a);
    parentScreen.onChatFromMe(a, to);
    tfChat.SetText(string.Empty);
    tfChat.clearKeyboardText();
    if (right != null) {
      right.setType();
    }
  }
  isShow = 0 != 0;
  if (tfChat != null) tfChat.setFocus(false);
  return;
}


// RVA: 0x17EE40 Offset: 0x17DA40 VA: 0x1017EE40
public void Paint(mGraphics a) {
    if (isShow)
    {
        PopUp.paintPopUp(a, x, y - KC, w, h, -1, true);
        mFont font = mFont.tahoma_7b_green2;
        string text = string.Concat(strChat, to);
        int x_arg = tfChat.x;
        int y_arg = tfChat.y;
        int dy = GameCanvas.isTouch ? 0x11 : 0xC;
        font.drawString(a, text, x_arg, y_arg - dy, 0);
        DrawUtil panel = GameCanvas.paintz;
        panel.DrawPanel(a, left, Main.isPC ? center : null, right);
        tfChat.DrawIcon(a);
    }
}

// RVA: 0x17EDF0 Offset: 0x17D9F0 VA: 0x1017EDF0
public void update() {
    tfChat.SetText(string.Empty);
    tfChat.setFocus(false);
    isShow = 0 != 0;
}

// RVA: 0x17D9E0 Offset: 0x17C5E0 VA: 0x1017D9E0
public ChatTextField() {
  strChat = "Chat ";
  tfChat = new TField();
  tfChat.hintText = "chat";
  tfChat.width = GameCanvas.w + -6;
  if (Main.isPC != false) {
    if (0xfa < tfChat.width) {
      tfChat.width = 0xfa;
    }
  }
  tfChat.height = mScreen.ITEM_HEIGHT + 2;
  tfChat.x = GameCanvas.w / 2 - tfChat.width / 2;
  tfChat.isFocused = 1 != 0;
  tfChat.maxLength = 0x50;
}

// RVA: 0x17E470 Offset: 0x17D070 VA: 0x1017E470
public static ChatTextField Instance() {
    ChatTextField num1;
  if (ChatTextField.instance != null) {
    return ChatTextField.instance;
  }

  num1 = new ChatTextField();
  ChatTextField.instance = (ChatTextField)(num1);
  return (ChatTextField)(num1);
}

// RVA: 0x17DBB0 Offset: 0x17C7B0 VA: 0x1017DBB0 Slot: 4
public void perform(int a, object b) {
    if (a == 8000)
    {
        Res.Log("perform chat 8000");
        long now = mSystem.CurrentTimeMillis();
        if (now - lastChatTime >= 1000)
        {
            lastChatTime = now;
            parentScreen.onChatFromMe(tfChat.text, to);
            tfChat.SetText(string.Empty);
            right.caption = mResources.CLOSE;
            tfChat.clearKeyboardText();
        }
        return;
    }
    if (a == 0x1F41)
    {
        Res.Log("perform chat 8001");
        string text = tfChat.text;
        if (text.Equals(string.Empty))
        {
            isShow = false;
            tfChat.setFocus(false);
            parentScreen.stopAutoCrackBall();
        }
        tfChat.clearAll();
        return;
    }
    if (a == 0x1F42)
    {
        GUIUtility.systemCopyBuffer = tfChat.text;
    }
}
}


