// LongValueItem — MOD X - H TEAM (ModX_Game).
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


public class LongValueItem : UIWidget, ICommandHandler // TypeDefIndex
{
// Fields
public TField inputHelper; // 0x20
public string label; // 0x24
public LongHolder longValue; // 0x28

// Methods

// RVA: 0x1C6130 Offset: 0x1C4D30 VA: 0x101C6130
public LongValueItem(string a, int b, LongHolder c) {
    label = a;
    longValue = c;
    height = mScreen.ITEM_HEIGHT + 6;
    SubmitIconButton num1 = new SubmitIconButton(this, 1);
    num1.hintText = "(0 - 100)";
    num1.height = mScreen.ITEM_HEIGHT + 2;
    num1.width = b;
    num1.inputType = TField.TYPE_NUMERIC;
    num1.maxLength = 0x14;
    inputHelper = num1.SetText(c.value.ToString());
}

// RVA: 0x1C64A0 Offset: 0x1C50A0 VA: 0x101C64A0 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_dark.drawString(a, label + ":", x + 2, height / 2 + y - 5, 0);
    inputHelper.DrawIcon(a);
}

// RVA: 0x1C5550 Offset: 0x1C4150 VA: 0x101C5550 Slot: 6
public override void Update() {
    inputHelper.setPasswordTest();
}

// RVA: 0x1C56E0 Offset: 0x1C42E0 VA: 0x101C56E0 Slot: 10
public override void OnKeyPressed(int a) {
    y = a;
    inputHelper.y = (height - inputHelper.height) / 2 + 1 + a;
}

// RVA: 0x1C5710 Offset: 0x1C4310 VA: 0x101C5710 Slot: 11
public override void OnCommandKey(int a) {
    width = a;
    inputHelper.x = (x - inputHelper.width) + a;
}

// RVA: 0x1C56A0 Offset: 0x1C42A0 VA: 0x101C56A0 Slot: 12
public override void OnPointerPressed(int a) {
    base.OnPointerPressed(a);
    inputHelper.keyPressed(a);
}

// RVA: 0x1C62A0 Offset: 0x1C4EA0 VA: 0x101C62A0 Slot: 13
public void perform(int a, object b) {
    if (a != 1)
    {
        return;
    }
    SubmitIconButton button = (SubmitIconButton)b;
    button.setFocused(false);
    try {
        longValue.value = long.Parse(button.text);
    } catch { GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); return; }
    GameScr.ds_hvx.HandleSystemMessage("Giá Trị Mới: " + button.text, 0);
}
}


