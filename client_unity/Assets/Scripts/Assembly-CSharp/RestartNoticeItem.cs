// RestartNoticeItem — MOD X - H TEAM (ModX_Game).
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


public class RestartNoticeItem : UIWidget // TypeDefIndex
{
// Fields
public string label; // 0x20
public int value; // 0x24

// Methods

// RVA: 0x1C1EF0 Offset: 0x1C0AF0 VA: 0x101C1EF0
public RestartNoticeItem(string a, int b) {
  ;
  label = a;
  height = mScreen.ITEM_HEIGHT;
  value = b;
  return;
}

// RVA: 0x1C20C0 Offset: 0x1C0CC0 VA: 0x101C20C0 Slot: 7
public override void OnAction() {
    GraphicsSettingsModule module = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
    int old = module.selectedColor;
    module.selectedColor = value;
    if (value == 6 || old == 6)
    {
        StorageUtil.SaveValue("ui_default", value == 6 ? 1 : 0);
        GameCanvas.startOK("Vui Lòng Khởi Động Lại Game Để Hệ Thống Cập Nhật Lại Giao Diện!", 0x22b5, null);
    }
}

// RVA: 0x1C1F60 Offset: 0x1C0B60 VA: 0x101C1F60 Slot: 8
public override void Draw(mGraphics a) {
    int cx = x;
    int cy = height / 2 + y - 6;
    a.SetGray(0x532905);
    a.DrawRect(cx, cy, 0xc, 0xc, 6);
    a.SetColor(new UnityEngine.Color(1f, 1f, 1f, 1f));
    a.DrawRect(cx + 1, cy + 1, 10, 10, 5);
    if (value == ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).selectedColor)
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


