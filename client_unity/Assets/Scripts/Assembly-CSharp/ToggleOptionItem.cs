// ToggleOptionItem — MOD X - H TEAM (ModX_Game).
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


public class ToggleOptionItem : UIWidget // TypeDefIndex
{
// Fields
public BoolHolder setting; // 0x20
public string label; // 0x24
public ICommandHandler ownerModule; // 0x28
public int commandId; // 0x2C
public object userData; // 0x30

// Methods

// RVA: 0x1C0100 Offset: 0x1BED00 VA: 0x101C0100
public ToggleOptionItem(string a, BoolHolder b) {
  ;
  label = a;
  setting = b;
  height = mScreen.ITEM_HEIGHT;
  return;
}

// RVA: 0x1C0060 Offset: 0x1BEC60 VA: 0x101C0060
public ToggleOptionItem(string a, BoolHolder b, int c, ICommandHandler d, object e) {
  ;
  label = a;
  setting = b;
  ownerModule = d;
  userData = e;
  commandId = c;
  height = mScreen.ITEM_HEIGHT;
  return;
}

// RVA: 0x1C02B0 Offset: 0x1BEEB0 VA: 0x101C02B0 Slot: 7
public override void OnAction() {
    if (TField.instance != null) TField.instance.setFocus(false);
    setting.OnChanged();
    if (ownerModule != null)
    {
        ownerModule.perform(commandId, userData);
    }
}

// RVA: 0x1C0180 Offset: 0x1BED80 VA: 0x101C0180 Slot: 8
public override void Draw(mGraphics a) {
    if (GlassUiTheme.GlassPanel)
    {
        int sw = 16;
        int sh = 9;
        int cyGlass = y + (height - sh) / 2;
        GlassUiTheme.DrawClippedToggle(a, x, cyGlass, sw, sh, setting != null && setting.value);
        (GlassUiTheme.IsLightTheme ? mFont.tahoma_7b_dark : mFont.tahoma_7b_white).drawString(a, label, x + sw + 4, height / 2 + y - 5, 0);
        return;
    }
    int cx = x;
    int cy = height / 2 + y - 6;
    a.SetGray(0x532905);
    a.DrawRect(cx, cy, 0xc, 0xc, 6);
    a.SetColor(new UnityEngine.Color(1f, 1f, 1f, 1f));
    a.DrawRect(cx + 1, cy + 1, 10, 10, 5);
    if (setting.value)
    {
        a.SetGray(0x532905);
        a.DrawRect(cx + 2, cy + 2, 8, 8, 4);
    }
    mFont.tahoma_7b_dark.drawString(a, label, cx + 0x11, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


