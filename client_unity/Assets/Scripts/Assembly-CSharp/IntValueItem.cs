// IntValueItem — MOD X - H TEAM (ModX_Game).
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


public class IntValueItem : UIWidget, ICommandHandler // TypeDefIndex
{
// Fields
public TField inputHelper; // 0x20
public string label; // 0x24
public IntHolder intValue; // 0x28

// Methods

// RVA: 0x1C5D00 Offset: 0x1C4900 VA: 0x101C5D00
public IntValueItem(string a, IntHolder b) {
    label = a;
    intValue = b;
    height = mScreen.ITEM_HEIGHT + 6;
    SubmitIconButton num2 = new SubmitIconButton(this, 1);
    num2.hintText = "giá trị";
    num2.width = 0x3c;
    num2.height = mScreen.ITEM_HEIGHT + 2;
    num2.inputType = TField.TYPE_NUMERIC;
    num2.maxLength = 10;
    inputHelper = num2.SetText(b.value.ToString());
}

// RVA: 0x1C5B90 Offset: 0x1C4790 VA: 0x101C5B90
public IntValueItem(string a, int b, IntHolder c) {
    label = a;
    intValue = c;
    height = mScreen.ITEM_HEIGHT + 6;
    SubmitIconButton num1 = new SubmitIconButton(this, 1);
    num1.hintText = "giá trị";
    num1.height = mScreen.ITEM_HEIGHT + 2;
    num1.width = b;
    num1.inputType = TField.TYPE_NUMERIC;
    num1.maxLength = 10;
    inputHelper = num1.SetText(c.value.ToString());
}

// RVA: 0x1C6060 Offset: 0x1C4C60 VA: 0x101C6060 Slot: 8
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
  TField num1 = inputHelper;
  y = a;
    num1.y = (height - num1.height) / 2 + 1 + a;
    return;
}

// RVA: 0x1C5710 Offset: 0x1C4310 VA: 0x101C5710 Slot: 11
public override void OnCommandKey(int a) {
  TField num1 = inputHelper;
  width = a;
    num1.x = (x - num1.width) + a;
    return;
}

// RVA: 0x1C56A0 Offset: 0x1C42A0 VA: 0x101C56A0 Slot: 12
public override void OnPointerPressed(int a) {
    base.OnPointerPressed(a);
    inputHelper.keyPressed(a);
}

// RVA: 0x1C5E70 Offset: 0x1C4A70 VA: 0x101C5E70 Slot: 13
public void perform(int a, object b) {
    if (a != 1)
    {
        return;
    }
    SubmitIconButton button = (SubmitIconButton)b;
    button.setFocused(false);
    try {
        intValue.value = int.Parse(button.text);
    } catch { GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); return; }
    GameScr.ds_hvx.HandleSystemMessage("Giá Trị Mới: " + button.text, 0);
}
}


