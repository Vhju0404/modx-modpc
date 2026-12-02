// ZoneChangeNoticeItem — MOD X - H TEAM (ModX_Game).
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


public class ZoneChangeNoticeItem : UIWidget // TypeDefIndex
{
// Fields
public string label; // 0x20
public int value; // 0x24

// Methods

// RVA: 0x1C21C0 Offset: 0x1C0DC0 VA: 0x101C21C0
public ZoneChangeNoticeItem(string a, int b) {
  ;
  label = a;
  height = mScreen.ITEM_HEIGHT;
  value = b;
  enabled = 1 != 0;
  return;
}

// RVA: 0x1C2390 Offset: 0x1C0F90 VA: 0x101C2390 Slot: 7
public override void OnAction() {
    GraphicsSettingsModule inst = GraphicsSettingsModule.instance;
    inst.selectedPart = value;
    bool oldVal = GameCanvas.lowGraphic;
    GameCanvas.lowGraphic = 0 < value;
    Panel.graphics = GameCanvas.lowGraphic ? 1 : 0;
    if (oldVal != GameCanvas.lowGraphic)
    {
        GameCanvas.ShowInfo("Đổi Khu Vực Hoặc Lưu Cài Đặt Rồi Khởi Động Lại Game Để Load Dữ Liệu");
    }
}

// RVA: 0x1C2230 Offset: 0x1C0E30 VA: 0x101C2230 Slot: 8
public override void Draw(mGraphics a) {
    int drawY = height / 2 + y - 6;
    a.SetGray(0x532905);
    a.DrawRect(x, drawY, 12, 12, 6);
    a.SetColor(new Color(1f, 1f, 1f, 1f));
    a.DrawRect(x + 1, drawY + 1, 10, 10, 5);
    if (value == ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).selectedPart)
    {
        a.SetGray(0x532905);
        a.DrawRect(x + 2, drawY + 2, 8, 8, 4);
    }
    mFont.tahoma_7b_dark.drawString(a, label, x + 0x11, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


