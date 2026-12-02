// EffectSpawner — MOD X - H TEAM (ModX_Game).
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


public class ServerEffect : Effect2 // TypeDefIndex
{
// Fields
public EffectCharPaint eff; // 0x8
private int i0; // 0xC
private int dx0; // 0x10
private int dy0; // 0x14
private int x; // 0x18
private int y; // 0x1C
private Char c; // 0x20
private Mob m; // 0x24
private short loopCount; // 0x28
private long endTime; // 0x30
private int trans; // 0x38
public float rotation; // 0x3C

// Methods

// RVA: 0x2619B0 Offset: 0x2605B0 VA: 0x102619B0
public static void SpawnOnEntity(int a, Mob b, int c_arg) {
    if (GameScr.efs == null || a - 1 < 0 || a - 1 >= GameScr.efs.Length) return;
    ServerEffect e = new ServerEffect();
    e.eff = GameScr.efs[a - 1];
    e.m = b;
    e.loopCount = (short)c_arg;
    Effect2.vEffect2.Add(e);
}

// RVA: 0x261640 Offset: 0x260240 VA: 0x10261640
public static void addServerEffect(int a, int b, int c_arg, int d) {
    if (GameScr.efs == null || a - 1 < 0 || a - 1 >= GameScr.efs.Length) return;
    ServerEffect e = new ServerEffect();
    e.eff = GameScr.efs[a - 1];
    e.x = b;
    e.y = c_arg;
    e.loopCount = (short)d;
    Effect2.vEffect2.Add(e);
}

// RVA: 0x261BF0 Offset: 0x2607F0 VA: 0x10261BF0
public static void SpawnAttached(int a, Char b, int c_arg, float d) {
    if (GameScr.efs == null || a - 1 < 0 || a - 1 >= GameScr.efs.Length) return;
    ServerEffect e = new ServerEffect();
    e.eff = GameScr.efs[a - 1];
    e.c = b;
    e.rotation = d;
    e.loopCount = (short)c_arg;
    Effect2.vEffect2.Add(e);
}

// RVA: 0x2610D0 Offset: 0x25FCD0 VA: 0x102610D0
public ServerEffect() {
}

// RVA: 0x261120 Offset: 0x25FD20 VA: 0x10261120 Slot: 4
public override void update() {
    if (eff == null || eff.arrEfInfo == null || eff.arrEfInfo.Length == 0)
    {
        Effect2.vEffect2.addElement(this);
        return;
    }
    i0 = i0 + 1;
    if (endTime == 0)
    {
        if (eff.arrEfInfo.Length <= i0)
        {
            loopCount = (short)(loopCount - 1);
            if (loopCount < 1)
            {
                Effect2.vEffect2.addElement(this);
            }
            else
            {
                i0 = 0;
            }
        }
    }
    else
    {
        if (eff.arrEfInfo.Length <= i0)
        {
            i0 = 0;
        }
        if (mSystem.CurrentTimeMillis() > endTime)
        {
            Effect2.vEffect2.addElement(this);
        }
    }
    if (GameCanvas.gameTick % 0xb == 0)
    {
        if (c == null)
        {
            return;
        }
        if (c != Char.GetChar())
        {
            if (!GameScr.ll_hpz.contains(c))
            {
                Effect2.vEffect2.addElement(this);
            }
        }
    }
}

// RVA: 0x261890 Offset: 0x260490 VA: 0x10261890
public static void SpawnRow(int a, int b, int c_arg, int d, int e) {
    if (GameScr.efs == null || a - 1 < 0 || a - 1 >= GameScr.efs.Length) return;
    ServerEffect eff = new ServerEffect();
    eff.eff = GameScr.efs[a - 1];
    eff.x = b;
    eff.y = c_arg;
    eff.loopCount = (short)d;
    eff.trans = e;
    Effect2.vEffect2.Add(eff);
}

// RVA: 0x261AD0 Offset: 0x2606D0 VA: 0x10261AD0
public static void SpawnOnEntityAlt(int a, Char b, int c_arg) {
    if (GameScr.efs == null || a - 1 < 0 || a - 1 >= GameScr.efs.Length) return;
    ServerEffect e = new ServerEffect();
    e.eff = GameScr.efs[a - 1];
    e.c = b;
    e.loopCount = (short)c_arg;
    Effect2.vEffect2.Add(e);
}

// RVA: 0x261310 Offset: 0x25FF10 VA: 0x10261310 Slot: 5
public override void paint(mGraphics a) {
    if (eff == null || eff.arrEfInfo == null || i0 < 0 || i0 >= eff.arrEfInfo.Length || eff.arrEfInfo[i0] == null)
    {
        return;
    }
    if (mGraphics.zoomLevel == 1)
    {
        GameScr.frameCounter = GameScr.frameCounter + 1;
    }
    if (GameScr.frameCounter > 7)
    {
        return;
    }
    if (c != null)
    {
        x = c.cx;
        y = GameCanvas.transY + c.cy;
    }
    if (m != null)
    {
        x = m.x;
        y = GameCanvas.transY + m.y;
    }
    EffectInfoPaint frame = eff.arrEfInfo[i0];
    int px = frame.dx + dx0 + x;
    int py = frame.dy + dy0 + y;
    if (GameCanvas.isPaint(px, py))
    {
        EffectInfoPaint frame2 = eff.arrEfInfo[i0];
        if (0.0f < rotation)
        {
            SmallImage.PaintPartRotated(a, frame2.idImg, px, py, trans, mGraphics.HCENTER | mGraphics.VCENTER, rotation);
        }
        else
        {
            SmallImage.PaintPart(a, frame2.idImg, px, py, trans, mGraphics.HCENTER | mGraphics.VCENTER);
        }
    }
}

// RVA: 0x261760 Offset: 0x260360 VA: 0x10261760
public static void SpawnAtScaled(int a, int b, int c_arg, int d, float e) {
    if (GameScr.efs == null || a - 1 < 0 || a - 1 >= GameScr.efs.Length) return;
    ServerEffect eff = new ServerEffect();
    eff.eff = GameScr.efs[a - 1];
    eff.x = b;
    eff.y = c_arg;
    eff.loopCount = (short)d;
    eff.rotation = e;
    Effect2.vEffect2.Add(eff);
}
}


