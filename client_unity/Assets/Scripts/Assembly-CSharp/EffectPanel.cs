// SkillEffect — MOD X - H TEAM (ModX_Game).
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


public class EffectPanel : Effect2 // TypeDefIndex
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

// Methods

// RVA: 0x3794C0 Offset: 0x3780C0 VA: 0x103794C0
public static void addServerEffect(int a, int b, int c_arg, int d) {
    if (GameScr.efs == null || a - 1 < 0 || a - 1 >= GameScr.efs.Length) return;
    EffectPanel effect = new EffectPanel();
    effect.eff = GameScr.efs[a - 1];
    effect.x = b;
    effect.y = c_arg;
    effect.loopCount = (short)d;
    Effect2.vEffect3.Add(effect);
}

// RVA: 0x3790B0 Offset: 0x377CB0 VA: 0x103790B0 Slot: 4
public override void update() {
    if (eff == null || eff.arrEfInfo == null || eff.arrEfInfo.Length == 0)
    {
        Effect2.vEffect3.addElement(this);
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
                Effect2.vEffect3.addElement(this);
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
            Effect2.vEffect3.addElement(this);
        }
    }
    if (GameCanvas.gameTick % 11 == 0 && c != null && c != Char.GetChar())
    {
        if (!GameScr.ll_hpz.contains(c))
        {
            Effect2.vEffect3.addElement(this);
        }
    }
}

// RVA: 0x3792A0 Offset: 0x377EA0 VA: 0x103792A0 Slot: 5
public override void paint(mGraphics a) {
    if (eff == null || eff.arrEfInfo == null || i0 < 0 || i0 >= eff.arrEfInfo.Length || eff.arrEfInfo[i0] == null)
    {
        return;
    }
    if (mGraphics.zoomLevel == 1)
    {
        GameScr.frameCounter = GameScr.frameCounter + 1;
    }
    if (7 < GameScr.frameCounter)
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
    SmallImage.PaintPart(a, eff.arrEfInfo[i0].idImg, eff.arrEfInfo[i0].dx + dx0 + x, eff.arrEfInfo[i0].dy + dy0 + y, trans, mGraphics.HCENTER | mGraphics.VCENTER);
}

// RVA: 0x379060 Offset: 0x377C60 VA: 0x10379060
public EffectPanel() {
  return;
}
}


