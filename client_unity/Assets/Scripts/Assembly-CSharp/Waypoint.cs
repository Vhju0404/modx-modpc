// Class337ActionHandler — MOD X - H TEAM (ModX_Game).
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


public class Waypoint : ICommandHandler // TypeDefIndex
{
// Fields
public short minX; // 0x8
public short minY; // 0xA
public short maxX; // 0xC
public short maxY; // 0xE
public bool isEnter; // 0x10
public bool isOffline; // 0x11
public string name; // 0x14
public PopUp popup; // 0x18

// Methods

// RVA: 0x34C650 Offset: 0x34B250 VA: 0x1034C650
public Waypoint(short a, short b, short c, short d, bool e, bool f, string g) {
    maxX = c;
    minX = a;
    maxY = d;
    minY = b;
    name = g;
    string clean = Res.changeString(g);
    isEnter = e;
    isOffline = f;
    if ((TileMap.mapID == 0x15 || TileMap.mapID == 0x16 || TileMap.mapID == 0x17) && -1 < minX && (ushort)minX < 0x19)
    {
        return;
    }
    bool flag;
    if (TileMap.mapID == 0)
    {
        flag = Char.GetChar().planet != 0;
    }
    else if (TileMap.mapID == 7)
    {
        flag = Char.GetChar().planet != 1;
    }
    else if (TileMap.mapID == 0xe)
    {
        flag = Char.GetChar().planet != 2;
    }
    else
    {
        flag = false;
    }
    if (f && flag)
    {
        return;
    }
    if (!TileMap.isNoPkMap())
    {
        if (TileMap.mapID != 0x2f)
        {
            Command cmd;
            if (!e && !f)
            {
                popup = new PopUp(clean, a, b - 0x18);
                cmd = new Command(null, this, 1, this);
            }
            else
            {
                int bx;
                int by;
                if (TileMap.mapID == 0x27 || TileMap.mapID == 0x28 || TileMap.mapID == 0x29)
                {
                    bx = a;
                    by = b - 0x10;
                }
                else
                {
                    bx = a + (c - a) / 2;
                    by = b - (b != 0 ? 0x10 : -0x20);
                }
                popup = new PopUp(clean, bx, by);
                cmd = new Command(null, this, 2, this);
            }
            popup.command = cmd;
            popup.isWayPoint = true;
            popup.isPaint = false;
            PopUp.Register(popup);
            TileMap.ll_nqu.Add(this);
            return;
        }
    }
    if (0x96 < b)
    {
        if (TileMap.isNoPkMap())
        {
            return;
        }
    }
    int dy = 0x30;
    if (100 < a)
    {
        dy = 0x18;
    }
    popup = new PopUp(clean, a + (c - a) / 2, d - dy);
    Command cmd2 = new Command(null, this, 1, this);
    popup.command = cmd2;
    popup.isWayPoint = true;
    popup.isPaint = false;
    PopUp.Register(popup);
    TileMap.ll_nqu.Add(this);
}

// RVA: 0x34CC50 Offset: 0x34B850 VA: 0x1034CC50 Slot: 4
public void perform(int a, object b) {
    AutoMapEngine engine = (AutoMapEngine)(object)AutoMapEngine.instance;
    if (engine.kb_jfa.value)
    {
        return;
    }
    if (a == 1)
    {
        int mid = maxY;
        if (minY + 0x18 < maxY)
        {
            mid = (maxY + minY) / 2;
        }
        GameScr.getNpcTask().autoFireState = 0;
        Char chr = Char.GetChar();
        chr.eProtect = new MovePoint((maxX + minX) / 2, mid);
        Char chr2 = Char.GetChar();
        int cx = Char.GetChar().cx;
        Char chr3 = Char.GetChar();
        chr2.cDir = cx <= chr3.eProtect.xEnd ? 1 : -1;
        Service service = (Service)(object)Service.GetInstance();
        service.petInfo();
        return;
    }
    if (a != 2)
    {
        return;
    }
    GameScr.getNpcTask().autoFireState = 0;
    Char ch = Char.GetChar();
    if (Char.GetChar().getOfflineWaypoint() != null)
    {
        Service s1 = (Service)(object)Service.GetInstance();
        s1.petInfo();
        TopNotifyBanner.Start();
        Service s2 = (Service)(object)Service.GetInstance();
        s2.androidPack();
        Char.ischangingMap = true;
        return;
    }
    if (Char.GetChar().getEnterWaypoint() != null)
    {
        Service s1 = (Service)(object)Service.GetInstance();
        s1.petInfo();
        Service s2 = (Service)(object)Service.GetInstance();
        s2.getMapOffline();
        Char.isLockKey = true;
        Char.ischangingMap = true;
        GameCanvas.updateBG();
        GameCanvas.clearKeyPressed();
        TopNotifyBanner.Start();
        return;
    }
    Char.GetChar().eProtect = new MovePoint((maxX + minX) / 2, maxY);
    Char chrB = Char.GetChar();
    int cxB = Char.GetChar().cx;
    chrB.cDir = cxB <= Char.GetChar().eProtect.xEnd ? 1 : -1;
    ch.endMovePointCommand = new Command(null, this, 2, null);
}
}


