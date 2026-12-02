// TextDialog — MOD X - H TEAM (ModX_Game).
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


public class MsgDlg : Dialog // TypeDefIndex
{
// Fields
public string[] lines; // 0x18
public bool isWait; // 0x1C
private int h; // 0x20
private int padLeft; // 0x24
private long time; // 0x28

// Methods

// RVA: 0x20C500 Offset: 0x20B100 VA: 0x1020C500 Slot: 7
public override void show() {
    GameCanvas.currentDialog = this;
    time = -1L;
}

// RVA: 0x20C150 Offset: 0x20AD50 VA: 0x1020C150
public MsgDlg() {
    time = -1L;
    padLeft = 35;
    if (GameCanvas.w < 0xB1)
    {
        padLeft = 10;
    }
    if (0x140 < GameCanvas.w)
    {
        padLeft = 0x50;
    }
}

// RVA: 0x20C200 Offset: 0x20AE00 VA: 0x1020C200 Slot: 4
public override void paint(mGraphics a) {
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    if (LoginScr.isContinueToLogin)
    {
        return;
    }
    int y = GameCanvas.h - h - 0x26;
    GameCanvas.paintz.DrawBox(padLeft, y, GameCanvas.w - padLeft * 2, h, a);
    if (lines == null)
    {
        base.paint(a);
        return;
    }
    int fontH = mFont.tahoma_8b.GetFontHeight();
    int ty = y + (h - lines.Length * fontH) / 2 - 2;
    int curY = ty;
    if (isWait)
    {
        curY = ty + 8;
        GameCanvas.paintShukiren(GameCanvas.hw, ty - 4, a);
    }
    for (int i = 0; i < lines.Length; i++)
    {
        mFont.tahoma_7b_dark.drawString(a, lines[i], GameCanvas.hw, curY, 2);
        curY += mFont.tahoma_8b.GetFontHeight();
    }
    base.paint(a);
}

// RVA: 0x20C470 Offset: 0x20B070 VA: 0x1020C470 Slot: 6
public override void Update() {
    base.Update();
    if (time != -1L)
    {
        if (time < TimeUtils.GetCurrentTimeMillis())
        {
            GameCanvas.CloseMenu();
        }
    }
}

// RVA: 0x20C750 Offset: 0x20B350 VA: 0x1020C750
public void setInfo(string a, Command b, Command c, Command d) {
    lines = mFont.tahoma_8b.WrapText(a, GameCanvas.w - (padLeft * 2 + 0x14));
    left = b;
    center = c;
    right = d;
    h = 0x50;
    if (4 < lines.Length)
    {
        h = lines.Length * mFont.tahoma_8b.GetFontHeight() + 0x14;
    }
    if (GameCanvas.isTouch)
    {
        if (b != null)
        {
            left.x = GameCanvas.w / 2 - 0x49;
            left.y = GameCanvas.h - 0x32;
        }
        if (d != null)
        {
            right.x = GameCanvas.w / 2 + 5;
            right.y = GameCanvas.h - 0x32;
        }
        if (c != null)
        {
            center.x = GameCanvas.w / 2 - 0x23;
            center.y = GameCanvas.h - 0x32;
        }
    }
    isWait = false;
    time = -1L;
}

// RVA: 0x20C570 Offset: 0x20B170 VA: 0x1020C570
public void UpdateDialog() {
    int lng1;
  setInfo(mResources.PLEASEWAIT, null, null, null);
  GameCanvas.currentDialog = this;
  time = TimeUtils.GetCurrentTimeMillis() + 5000;
  return;
}

// RVA: 0x20C650 Offset: 0x20B250 VA: 0x1020C650
public void SetText(string a) {
    lines = mFont.tahoma_8b.WrapText(a, GameCanvas.w - (padLeft * 2 + 0x14));
    h = 0x50;
    if (4 < lines.Length)
    {
        h = lines.Length * mFont.tahoma_8b.GetFontHeight() + 0x14;
    }
}
}


