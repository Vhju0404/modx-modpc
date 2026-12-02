// Class253SingletonScreen — MOD X - H TEAM (ModX_Game).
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


public class MoneyCharge : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public static MoneyCharge instance; // 0x0
public TField tfSerial; // 0x18
public TField tfCode; // 0x1C
private int x; // 0x20
private int y; // 0x24
private int w; // 0x28
private int h; // 0x2C
private string[] options; // 0x30
private int focus; // 0x34
private int yt; // 0x38
private int freeAreaHeight; // 0x3C
private int yy; // 0x40
private int yP; // 0x44

// Methods

// RVA: 0x202960 Offset: 0x201560 VA: 0x10202960
public MoneyCharge() {
    yy = GameCanvas.hh - mScreen.ITEM_HEIGHT - 5;
    w = GameCanvas.w - 20;
    if (320 < w)
    {
        w = 320;
    }
    options = mFont.tahoma_7b_green2.WrapText(mResources.pay_card, w - 20);
    x = (GameCanvas.w - w) / 2;
    y = GameCanvas.h - options.Length * 20 - 130;
    h = options.Length * 20 + 90;
    yP = y;
    tfSerial = new TField();
    tfSerial.hintText = mResources.SERI_NUM;
    tfSerial.x = x + 10;
    tfSerial.y = y + options.Length * 20 + 15;
    yt = tfSerial.y;
    tfSerial.width = w - 20;
    tfSerial.height = mScreen.ITEM_HEIGHT + 2;
    tfSerial.isFocused = !GameCanvas.isTouch;
    tfSerial.keyPressedAny(TField.TYPE_ANY);
    if (!GameCanvas.isTouch)
    {
        right = tfSerial.button_noc;
    }
    tfCode = new TField();
    tfCode.hintText = mResources.CARD_CODE;
    tfCode.x = x + 10;
    tfCode.y = tfSerial.y + 35;
    tfCode.width = w - 20;
    tfCode.height = mScreen.ITEM_HEIGHT + 2;
    tfCode.isFocused = false;
    tfCode.keyPressedAny(TField.TYPE_ANY);
    left = new Command(mResources.CLOSE, this, 1, null);
    center = new Command(mResources.pay_card2, this, 2, null);
    if (GameCanvas.isTouch)
    {
        center.x = GameCanvas.w / 2 + 18;
        left.x = GameCanvas.w / 2 - 85;
        int num = y + 5 + h;
        left.y = num;
        center.y = num;
    }
    freeAreaHeight = tfSerial.y - tfSerial.height * 4 + 10;
    yP = tfSerial.y;
}

// RVA: 0x2032D0 Offset: 0x201ED0 VA: 0x102032D0 Slot: 5
public override void Paint(mGraphics a) {
    GameScr.getNpcTask().Paint(a);
    PopUp.paintPopUp(a, x, y, w, h, -1, true);
    for (int i = 0; i < options.Length; i++)
    {
        mFont.tahoma_7b_green2.drawString(a, options[i], GameCanvas.w / 2, y + i * 20 + 15, mFont.CENTER);
    }
    tfSerial.DrawIcon(a);
    tfCode.DrawIcon(a);
    int clipHeight = a.getClipY();
    int translateX = a.GetTranslateX();
    a.Translate(-clipHeight, -translateX);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h + 1);
    ChatTextField chatBox = ChatTextField.Instance();
    if (chatBox.isShow && Main.isPC)
    {
        return;
    }
    if (GameCanvas.currentDialog == null && !GameCanvas.menu.showMenu)
    {
        GameCanvas.paintz.DrawPanel(a, left, center, right);
    }
}

// RVA: 0x203610 Offset: 0x202210 VA: 0x10203610 Slot: 7
public override void keyPress(int a) {
    if (tfSerial.isFocused)
    {
        tfSerial.keyPressed(a);
        return;
    }
    if (tfCode.isFocused)
    {
        tfCode.keyPressed(a);
    }
}

// RVA: 0x203A30 Offset: 0x202630 VA: 0x10203A30
public static MoneyCharge gI() {
    MoneyCharge piVar2;
    MoneyCharge var1;
  piVar2 = MoneyCharge.instance;
  if (piVar2 == null) {
    var1 = null; // ALLOC
    var1 = new MoneyCharge();
    MoneyCharge.instance = var1;
    piVar2 = MoneyCharge.instance;
  }
  return piVar2;
}

// RVA: 0x203240 Offset: 0x201E40 VA: 0x10203240 Slot: 9
public override void unLoad() {
    GameScr.getNpcTask().unLoad();
    tfSerial.setPasswordTest();
    tfCode.setPasswordTest();
}

// RVA: 0x203AA0 Offset: 0x2026A0 VA: 0x10203AA0
public void updateTfWhenOpenKb() {
  MoneyCharge.instance = null;
  return;
}

// RVA: 0x203660 Offset: 0x202260 VA: 0x10203660 Slot: 4
public override void Update() {
    int upIndex = 2;
    if (Main.isPC)
    {
        upIndex = 21;
    }
    int downIndex = 8;
    if (Main.isPC)
    {
        downIndex = 22;
    }
    if (GameCanvas.boolArray_hfq[upIndex])
    {
        focus--;
        if (focus < 0)
        {
            focus = 1;
        }
    }
    else if (GameCanvas.boolArray_hfq[downIndex])
    {
        focus++;
        if (1 < focus)
        {
            focus = 1;
        }
    }
    if (GameCanvas.boolArray_hfq[upIndex] || GameCanvas.boolArray_hfq[downIndex])
    {
        GameCanvas.clearKeyPressed();
        if (focus == 1)
        {
            tfSerial.isFocused = false;
            tfCode.isFocused = true;
            if (!GameCanvas.isTouch)
            {
                right = tfCode.button_noc;
            }
        }
        else if (focus == 0)
        {
            tfSerial.isFocused = true;
            tfCode.isFocused = false;
            if (!GameCanvas.isTouch)
            {
                right = tfSerial.button_noc;
            }
        }
        else
        {
            tfSerial.isFocused = false;
            tfCode.isFocused = false;
        }
    }
    if (GameCanvas.isPointerClick)
    {
        if (GameCanvas.isPointer(tfSerial.x, tfSerial.y, tfSerial.width, tfSerial.height))
        {
            focus = 0;
        }
        else if (GameCanvas.isPointer(tfCode.x, tfCode.y, tfCode.width, tfCode.height))
        {
            focus = 1;
        }
    }
    base.Update();
    GameCanvas.clearKeyPressed();
}

// RVA: 0x2030F0 Offset: 0x201CF0 VA: 0x102030F0 Slot: 8
public override void UpdateAlt() {
    focus = 0;
    GameCanvas.clearKeyPressed();
    GameCanvas.updateBG();
    if (GameCanvas.currentScreen != null)
    {
        GameCanvas.currentScreen.OnOpen();
    }
    GameCanvas.currentScreen = this;
    Res.outz(string.Concat(">>>>>>>>>>cur Screen: ", GameCanvas.currentScreen == null? null: GameCanvas.currentScreen.ToString()));
}

// RVA: 0x202ED0 Offset: 0x201AD0 VA: 0x10202ED0 Slot: 10
public void perform(int a, object b) {
    if (a == 1)
    {
        GameScr.instance.UpdateAlt();
        MoneyCharge.instance = null;
        return;
    }
    if (a != 2)
    {
        return;
    }
    if (tfSerial.text == null || tfSerial.text.Equals(string.Empty))
    {
        GameCanvas.ShowInfo(mResources.serial_blank);
        return;
    }
    if (tfCode.text == null || tfCode.text.Equals(string.Empty))
    {
        GameCanvas.ShowInfo(mResources.card_code_blank);
        return;
    }
    ((Service)(object)Service.GetInstance()).chargeCard(tfSerial.text, tfCode.text);
    GameScr.instance.UpdateAlt();
    updateTfWhenOpenKb();
}
}


