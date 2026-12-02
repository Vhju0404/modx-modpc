// BossRecordItem — MOD X - H TEAM (ModX_Game).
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


public class BossRecordItem : UIWidget // TypeDefIndex
{
// Fields
private BossSpawnInfo bossRecord; // 0x20

// Methods

// RVA: 0x1C0E10 Offset: 0x1BFA10 VA: 0x101C0E10
public BossRecordItem(BossSpawnInfo a) {
  ;
  bossRecord = a;
  height = 0x3c;
  return;
}

// RVA: 0x1C1100 Offset: 0x1BFD00 VA: 0x101C1100 Slot: 7
public override void OnAction() {
    if (bossRecord.mapIndex == -1)
    {
        return;
    }
    MyVector vec = new MyVector();
    string text = string.Concat("Đến ", bossRecord.GetMapText());
    Command cmd = new Command(text, BossNotificationModule.instance, 4, bossRecord.mapIndex);
    vec.Add(cmd);
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x1C0E40 Offset: 0x1BFA40 VA: 0x101C0E40 Slot: 8
public override void Draw(mGraphics a) {
    int color = 0xf9ff4a;
    if (!visible)
    {
        color = 0xe7dfd2;
    }
    a.SetGray(color);
    a.FillRect(x - 8, y + 1, width + 0x10, height - 1);
    int cy = mScreen.ITEM_HEIGHT / 2 + y;
    mFont.tahoma_7b_dark.drawString(a, string.Concat("Boss: ", bossRecord.GetZoneText()), x - 3, cy - 7, 0);
    mFont.tahoma_7b_dark.drawString(a, string.Concat("Xuất hiện: ", bossRecord.GetNameText()), x - 3, cy + 4, 0);
    mFont.tahoma_7b_dark.drawString(a, string.Concat("Map: ", bossRecord.GetTimeAgoText()), x - 3, cy + 0xf, 0);
    mFont.tahoma_7b_dark.drawString(a, string.Concat("Người tiêu diệt: ", bossRecord.GetStatusText()), x - 3, cy + 0x1a, 0);
    mFont.tahoma_7b_dark.drawString(a, string.Concat("Thời gian chết: ", bossRecord.GetCountdownText()), x - 3, cy + 0xf + 0x16, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


