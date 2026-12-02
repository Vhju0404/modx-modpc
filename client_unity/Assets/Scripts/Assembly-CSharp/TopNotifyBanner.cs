// TopNotifyBanner — MOD X - H TEAM (ModX_Game).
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


public class TopNotifyBanner
{
// Fields
public static bool visible; // 0x0
private static string title; // 0x4
private static string subtitle; // 0x8
public static int remainSeconds; // 0xC
public static bool active; // 0x10

// Methods

// RVA: 0x3CEEE0 Offset: 0x3CDAE0 VA: 0x103CEEE0
public static void Update() {
    if (visible && 0 < remainSeconds)
    {
        remainSeconds = remainSeconds - 1;
        if (remainSeconds < 1)
        {
            title = string.Empty;
            subtitle = null;
            active = false;
            remainSeconds = 0;
            visible = false;
        }
    }
}

// RVA: 0x3CEC20 Offset: 0x3CD820 VA: 0x103CEC20
public static void Paint(mGraphics a) {
    if (visible && (!active || remainSeconds < 0x137F)) {
        if (GameScr.chatVipEnabled == false) {
            GameCanvas.paintz.DrawBox(GameCanvas.hw + -0x4b, 10, 0x96, 0x37, a);
            if (active == false) {
                if (subtitle == null) {
                    mFont.tahoma_8b.drawString(a, title, GameCanvas.hw, 0x1f, 2);
                }
                else {
                    mFont.tahoma_8b.drawString(a, title, GameCanvas.hw, 0x17, 2);
                    mFont.tahoma_7b_green2.drawString(a, subtitle, GameCanvas.hw, 0x28, 2);
                }
            }
            else {
                int num4 = mFont.tahoma_8b.GetTextWidth(title);
                GameCanvas.paintShukiren((GameCanvas.hw - num4 / 2) + -10, 0x26, a);
                mFont.tahoma_8b.drawString(a, title, GameCanvas.hw + 5, 0x1f, 2);
            }
        }
    }
}

// RVA: 0x3CEB40 Offset: 0x3CD740 VA: 0x103CEB40
public static void Start() {
    string text = mResources.PLEASEWAIT;
    if (text != null)
    {
        visible = true;
        title = text;
        subtitle = null;
        remainSeconds = 1000;
    }
    active = true;
}

// RVA: 0x3CEFD0 Offset: 0x3CDBD0 VA: 0x103CEFD0
public static void Stop() {
  TopNotifyBanner.title = string.Empty;
  TopNotifyBanner.subtitle = null;
  TopNotifyBanner.active = false;
  TopNotifyBanner.remainSeconds = 0;
  TopNotifyBanner.visible = false;
  return;
}

// RVA: 0x3CEAB0 Offset: 0x3CD6B0 VA: 0x103CEAB0
public static void Show(string a, string b, int c) {
  if (a != null) {
    TopNotifyBanner.visible = 1 != 0;
    TopNotifyBanner.title = a;
    TopNotifyBanner.subtitle = b;
    TopNotifyBanner.remainSeconds = c;
  }
  return;
}
}


