// Buff — MOD X - H TEAM (ModX_Game).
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


public class ItemTime
{
// Fields
public static int staticInt_ith = 15; // 0x0
public static int staticInt_iti = 15; // 0x4
public short idIcon; // 0x8
public int second; // 0xC
public int minute; // 0x10
private bool isText; // 0x14
private bool dontClear; // 0x15
private string text; // 0x18
private bool isPaint_coolDownBar; // 0x1C
public int time; // 0x20
private int coutTime; // 0x24
public long curr; // 0x28
public long last; // 0x30

// Methods

// RVA: 0x3D3F40 Offset: 0x3D2B40 VA: 0x103D3F40
public void initTimeText(sbyte a, string b, int c) {
    dontClear = c == -1;
    isText = true;
    time = c;
    minute = c / 60;
    second = c % 60;
    idIcon = (short)a;
    curr = (long)time * 1000 + TimeUtils.GetCurrentTimeMillis();
    text = b;
    isPaint_coolDownBar = idIcon == 0xe;
}

// RVA: 0x3D4BE0 Offset: 0x3D37E0 VA: 0x103D4BE0
public bool IsExpired() {
    AutoItemModule mod = (AutoItemModule)(object)AutoItemModule.instance;
    return mod != null && mod.excludedItemIds != null && mod.excludedItemIds.Contains((int)idIcon);
}

// RVA: 0x3D40D0 Offset: 0x3D2CD0 VA: 0x103D40D0
public static bool HasAnyBuff(HashSet<int> a) {
    if (a == null || Char.vItemTime == null) return false;
    for (int i = 0; i < Char.vItemTime.Size(); i++)
    {
        ItemTime buff = (ItemTime)Char.vItemTime.Get(i);
        if (buff != null && a.Contains((int)buff.idIcon))
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x3D43D0 Offset: 0x3D2FD0 VA: 0x103D43D0
public static ItemTime getMessageById(int a) {
    if (Char.vItemTime == null) return null;
    for (int i = 0; i < Char.vItemTime.Size(); i++)
    {
        ItemTime buff = (ItemTime)Char.vItemTime.Get(i);
        if (buff != null && buff.idIcon == a)
        {
            return buff;
        }
    }
    return null;
}

// RVA: 0x3D44C0 Offset: 0x3D30C0 VA: 0x103D44C0
public void initTime(int a) {
    minute = a / 60;
    time = a;
    second = a % 60;
    curr = (long)a * 1000 + TimeUtils.GetCurrentTimeMillis();
}

// RVA: 0x3D3E50 Offset: 0x3D2A50 VA: 0x103D3E50
static ItemTime() { }

// RVA: 0x3D4530 Offset: 0x3D3130 VA: 0x103D4530
public void paint(mGraphics a, int b, int c) {
    if (mGraphics.zoomLevel == 1)
    {
        SmallImage.PaintPart(a, (int)idIcon, b, c, 0, 3);
        string text_arg = string.Concat(minute == 0 ? second.ToString() : minute.ToString(), minute == 0 ? "s" : "'");
        mFont.tahoma_7_white.drawStringBorder(a, text_arg, b + 2, c + 12, 2, mFont.tahoma_7_grey);
        return;
    }
    GraphicsSettingsModule module = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
    if (module.selectedPart < 5 && 0 < idIcon)
    {
        int fill;
        if (!Main.isResBase)
        {
            a.SetGray(0x165b56);
            a.FillRect(b, c, staticInt_ith, staticInt_iti);
            fill = 0xc3f1ff;
        }
        else
        {
            a.SetGray(0xd68e32);
            a.FillRect(b, c, staticInt_ith, staticInt_iti);
            fill = 0xf5deb3;
        }
        a.SetGray(fill);
        a.FillRect(b + 1, c + 1, staticInt_ith - 2, staticInt_iti - 2);
        SmallImage.PaintPartFlipped(a, (int)idIcon, b + 1, c + 1, staticInt_ith - 2, staticInt_iti - 2);
    }
    string label = string.Concat("<color=yellow>", minute == 0 ? second.ToString() : minute.ToString(), minute == 0 ? "s</color>" : "'</color>");
    mFont.kr_kpf.drawString(a, label, staticInt_ith / 2 + b + 2, staticInt_iti + c + 6, 2);
}

// RVA: 0x3D3FE0 Offset: 0x3D2BE0 VA: 0x103D3FE0
public static bool HasBuff(int a) {
    if (Char.vItemTime == null) return false;
    for (int i = 0; i < Char.vItemTime.Size(); i++)
    {
        ItemTime buff = (ItemTime)Char.vItemTime.Get(i);
        if (buff != null && buff.idIcon == a)
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x3D3EB0 Offset: 0x3D2AB0 VA: 0x103D3EB0
public ItemTime(short a, int b) {
    coutTime = 100;
    idIcon = a;
    time = b;
    minute = b / 60;
    second = b % 60;
    isPaint_coolDownBar = a == 0xe;
    curr = (long)b * 1000 + TimeUtils.GetCurrentTimeMillis();
}

// RVA: 0x3D3E90 Offset: 0x3D2A90 VA: 0x103D3E90
public ItemTime() {
    int uStack00000008;
  coutTime = 100;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3D49A0 Offset: 0x3D35A0 VA: 0x103D49A0
public void paintText(mGraphics a, int b, int c) {
    mFont num4;
    int num5;
    string var1;
    string var2;
    string var3;
  if (isPaint_coolDownBar == false) {
    var1 = minute.ToString();
    var2 = "'";
    var1 = string.Concat(var1, var2);
    if (minute < 1) {
      var1 = second.ToString();
      var2 = "s";
      var1 = string.Concat(var1, var2);
    }
    if (minute < 0) {
      var1 = string.Empty;
    }
    if (dontClear != false) {
      var1 = string.Empty;
    }
    var2 = text;
    num4 = mFont.tahoma_7_white;
    var3 = " ";
    var1 = string.Concat(var2, var3, var1);
    num4.drawStringBorder(a, var1, b, c, 0, mFont.tahoma_7_grey);
  }
  else {
    Char ch1 = Char.GetChar();
    if (ch1 != null) {
      int y = GameCanvas.h + -0x50;
      int x = GameCanvas.w / 2 + -0x28;
      a.SetGray(0x808080);
      a.FillRect(x, y, 0x50, 2);
      a.SetGray(0xffffff);
      if (0 < coutTime) {
        a.FillRect(x, y, (coutTime * 0x50) / 100, 2);
        return;
      }
    }
  }
  return;
}

// RVA: 0x3D4C60 Offset: 0x3D3860 VA: 0x103D4C60
public void update() {
    if (!isText)
    {
        AutoItemModule mod = (AutoItemModule)(object)AutoItemModule.instance;
        if (mod != null && mod.excludedItemIds != null && mod.excludedItemIds.Contains((int)idIcon))
        {
            Char me = Char.GetChar();
            if (me != null && TileMap.mapID == me.planet + 0x15)
            {
                if (last == 0)
                {
                    last = TimeUtils.GetCurrentTimeMillis();
                }
            }
            else if (last > 0)
            {
                curr += TimeUtils.GetCurrentTimeMillis() - last;
                last = 0;
            }
            if (last > 0)
            {
                return;
            }
        }
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    if (curr < now)
    {
        if (isText && dontClear)
        {
            return;
        }
        (isText ? GameScr.entities : Char.vItemTime).addElement(this);
    }
    else
    {
        int remain = (int)((curr - now) / 1000);
        minute = remain / 60;
        second = remain % 60;
        if (0 < time)
        {
            coutTime = remain * 100 / time;
        }
    }
}

// RVA: 0x3D41F0 Offset: 0x3D2DF0 VA: 0x103D41F0
public static ItemTime FindBuff(int a) {
    if (GameScr.entities == null) return null;
    for (int i = 0; i < GameScr.entities.Size(); i++)
    {
        ItemTime buff = (ItemTime)GameScr.entities.Get(i);
        if (buff != null && buff.idIcon == a)
        {
            return buff;
        }
    }
    return null;
}

// RVA: 0x3D42E0 Offset: 0x3D2EE0 VA: 0x103D42E0
public static bool IsBuffActive(int a) {
    if (GameScr.entities == null) return false;
    for (int i = 0; i < GameScr.entities.Size(); i++)
    {
        ItemTime buff = (ItemTime)GameScr.entities.Get(i);
        if (buff != null && buff.idIcon == a)
        {
            return true;
        }
    }
    return false;
}
}


