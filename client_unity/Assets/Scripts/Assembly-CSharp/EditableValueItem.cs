// EditableValueItem — MOD X - H TEAM (ModX_Game).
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


public class EditableValueItem : UIWidget // TypeDefIndex
{
// Fields
public TField inputHelper; // 0x20
public string label; // 0x24

// Methods

// RVA: 0x1C5580 Offset: 0x1C4180 VA: 0x101C5580
public EditableValueItem(string a, TField b) {
  ;
  label = a;
  inputHelper = b;
  height = mScreen.ITEM_HEIGHT + 6;
  return;
}

// RVA: 0x1C5600 Offset: 0x1C4200 VA: 0x101C5600 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_dark.drawString(a, label, x + 2, height / 2 + y - 5, 0);
    inputHelper.DrawIcon(a);
}

// RVA: 0x1C5550 Offset: 0x1C4150 VA: 0x101C5550 Slot: 6
public override void Update() {
    inputHelper.setPasswordTest();
}

// RVA: 0x1C56E0 Offset: 0x1C42E0 VA: 0x101C56E0 Slot: 10
public override void OnKeyPressed(int a) {
    TField num1;
  num1 = inputHelper;
  y = a;
    num1.y = (height - num1.height) / 2 + 1 + a;
    return;
}

// RVA: 0x1C5710 Offset: 0x1C4310 VA: 0x101C5710 Slot: 11
public override void OnCommandKey(int a) {
    TField num1;
  num1 = inputHelper;
  width = a;
    num1.x = (x - num1.width) + a;
    return;
}

// RVA: 0x1C56A0 Offset: 0x1C42A0 VA: 0x101C56A0 Slot: 12
public override void OnPointerPressed(int a) {
    base.OnPointerPressed(a);
    inputHelper.keyPressed(a);
}
}


