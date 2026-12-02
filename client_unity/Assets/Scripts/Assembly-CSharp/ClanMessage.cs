// InfoLine — MOD X - H TEAM (ModX_Game).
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


public class ClanMessage : ICommandHandler // TypeDefIndex
{
// Fields
public int id; // 0x8
public int type; // 0xC
public int playerId; // 0x10
public string playerName; // 0x14
public long time; // 0x18
public int headId; // 0x20
public string[] stringArray_gdn; // 0x24
public sbyte color; // 0x28
public sbyte role; // 0x29
private int timeAgo; // 0x2C
public int recieve; // 0x30
public int maxCap; // 0x34
public string[] stringArray_gdt; // 0x38
public static MyVector vMessage = new MyVector(); // 0x0

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ClanMessage() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x34FB00 Offset: 0x34E700 VA: 0x1034FB00
public void Update() {
    if (time != 0)
    {
        timeAgo = (int)(mSystem.CurrentTimeMillis() / 1000) - (int)time;
    }
}

// RVA: 0x34F510 Offset: 0x34E110 VA: 0x1034F510
public void paint(mGraphics a, int b, int c) {
    mFont font = mFont.tahoma_7b_dark;
    if (role == 0)
    {
        font = mFont.tahoma_7b_red;
    }
    else if (role == 1)
    {
        font = mFont.tahoma_7b_green;
    }
    else if (role == 2)
    {
        font = mFont.tahoma_7b_green2;
    }
    if (type == 0)
    {
        font.drawString(a, playerName, b + 5, c + 1, 0);
        mFont font2 = mFont.tahoma_7_grey;
        if (color != 0)
        {
            font2 = mFont.tahoma_7_red;
        }
        if (stringArray_gdn != null && stringArray_gdn.Length > 0)
        {
            string suffix = "...";
            if (stringArray_gdn.Length < 2)
            {
                suffix = string.Empty;
            }
            font2.drawString(a, stringArray_gdn[0] + suffix, b + 5, c + 0xb, 0);
        }
        string text3 = NinjaUtil.FormatValue(timeAgo) + " " + mResources.ago;
        Panel pnl = (Panel)(object)GameCanvas.panel;
        if (pnl != null)
        {
            mFont.tahoma_7_grey.drawString(a, text3, pnl.wScroll + b - 3, c + 1, mFont.RIGHT);
        }
    }
    if (type == 1)
    {
        string[] parts = new string[6];
        parts[0] = playerName;
        parts[1] = " (";
        parts[2] = recieve.ToString();
        parts[3] = "/";
        parts[4] = maxCap.ToString();
        parts[5] = ")";
        font.drawString(a, string.Concat(parts), b + 5, c + 1, 0);
        string[] parts2 = new string[5];
        parts2[0] = mResources.request_pea;
        parts2[1] = " ";
        parts2[2] = NinjaUtil.FormatValue(timeAgo);
        parts2[3] = " ";
        parts2[4] = mResources.ago;
        mFont.tahoma_7_blue.drawString(a, string.Concat(parts2), b + 5, c + 0xb, 0);
    }
    if (type == 2)
    {
        font.drawString(a, playerName, b + 5, c + 1, 0);
        mFont.tahoma_7_blue.drawString(a, mResources.request_join_clan, b + 5, c + 0xb, 0);
    }
}

// RVA: 0x34F200 Offset: 0x34DE00 VA: 0x1034F200
static ClanMessage() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 4
public void perform(int a, object b) {
  return;
}

// RVA: 0x34F260 Offset: 0x34DE60 VA: 0x1034F260
public static void Create(ClanMessage a, int b, bool c) {
    for (int i = 0; i < ClanMessage.vMessage.Size(); i++)
    {
        ClanMessage line = (ClanMessage)ClanMessage.vMessage.Get(i);
        if (line.id == a.id)
        {
            ClanMessage.vMessage.addElement(line);
            if (!c)
            {
                ClanMessage.vMessage.setElementAt(a, i);
                return;
            }
            ClanMessage.vMessage.setElementAt(a, 0);
            return;
        }
        if (line.maxCap != 0 && line.recieve == line.maxCap)
        {
            ClanMessage.vMessage.addElement(line);
        }
    }
    if (b == -1)
    {
        ClanMessage.vMessage.Add(a);
    }
    else
    {
        ClanMessage.vMessage.setElementAt(a, 0);
    }
    if (0x15 <= ClanMessage.vMessage.Size())
    {
        ClanMessage.vMessage.RemoveAt(ClanMessage.vMessage.Size() - 1);
    }
}
}


