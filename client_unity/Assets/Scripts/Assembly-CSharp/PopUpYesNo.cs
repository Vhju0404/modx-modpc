// ConfirmDialog — MOD X - H TEAM (ModX_Game).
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


public class PopUpYesNo : ICommandHandler // TypeDefIndex
{
// Fields
public Command cmdYes; // 0x8
public Command cmdNo; // 0xC
public string[] lines; // 0x10
private int X; // 0x14
private int Y; // 0x18
private int W; // 0x1C
private int H; // 0x20
private int dem; // 0x24
private long last; // 0x28
private long curr; // 0x30

// Methods

// RVA: 0x253AE0 Offset: 0x2526E0 VA: 0x10253AE0
public void setPopUp(string a, Command b, Command c) {
    lines = new string[1];
    lines[0] = a;
    H = 0x1d;
    cmdYes = b;
    cmdNo = c;
    cmdNo.img = GameScr.dl_hzv;
    cmdYes.img = GameScr.dl_hzv;
    cmdNo.imgFocus = GameScr.dl_hzw;
    cmdYes.imgFocus = GameScr.dl_hzw;
    cmdYes.w = mGraphics.getImageWidth(b.img);
    cmdNo.w = mGraphics.getImageWidth(b.img);
    cmdYes.h = mGraphics.GetImageHeight(b.img);
    cmdNo.h = mGraphics.GetImageHeight(b.img);
    last = mSystem.CurrentTimeMillis();
    dem = lines[0].Length / 3;
    if (dem < 0xf)
    {
        dem = 0xf;
    }
    ScrollingText.resetScroll();
}

// RVA: 0x2540B0 Offset: 0x252CB0 VA: 0x102540B0
public void update() {
    if (lines == null)
    {
        return;
    }
    Y = 0x2d;
    X = GameCanvas.w - W - 5;
    if (W + 0x9b < GameCanvas.w - 0x32)
    {
        Y = 5;
        X = GameCanvas.w - W - 0x37;
    }
    cmdYes.x = X - 0x23;
    cmdYes.y = Y;
    curr = mSystem.CurrentTimeMillis();
    string.Concat("curr - last= ", (curr - last).ToString());
    if (curr - last > 999)
    {
        last = mSystem.CurrentTimeMillis();
        dem = dem - 1;
    }
    if (dem == 0)
    {
        GameScr.getNpcTask().mh_ies = null;
    }
}

// RVA: 0x253AC0 Offset: 0x2526C0 VA: 0x10253AC0
public PopUpYesNo() {
    int uStack00000008;
  W = 0x78;
  uStack00000008 = 0;
  return;
}

// RVA: 0x253D60 Offset: 0x252960 VA: 0x10253D60
public void Paint(mGraphics a) {
    int add = 10;
    if (GameCanvas.isTouch)
    {
        add = 0;
    }
    PopUp.paintPopUp(a, X, Y, W, H + add, 0xffffff, false);
    if (lines == null)
    {
        return;
    }
    ScrollingText.DrawText(a, lines[0], X + 5, Y + H / 2 - (GameCanvas.isTouch ? 4 : 6), W - 10, H, mFont.tahoma_7);
    if (GameCanvas.isTouch == false)
    {
        mFont.tahoma_7b_blue.drawString(a, string.Concat(mResources.do_accept_qwerty, dem.ToString(), ")"), W / 2 + X, Y + H - 6, 2);
    }
    else
    {
        cmdYes.paint(a);
        mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(dem.ToString(), string.Empty), cmdYes.w / 2 + cmdYes.x, cmdYes.y + cmdYes.h + 5, 2, mFont.tahoma_7_grey);
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 4
public void perform(int a, object b) {
  return;
}
}


