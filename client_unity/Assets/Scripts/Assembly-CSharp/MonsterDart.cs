// Class254CharEffect — MOD X - H TEAM (ModX_Game).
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


public class MonsterDart : Effect2 // TypeDefIndex
{
// Fields
public int va; // 0x8
private TileSetData info; // 0xC
public static MyRandom r; // 0x0
public int angle; // 0x10
public int vx; // 0x14
public int vy; // 0x18
public int x; // 0x1C
public int y; // 0x20
public int z; // 0x24
public int xTo; // 0x28
private int yTo; // 0x2C
public bool isSpeedUp; // 0x30
public long dame; // 0x38
public long dameMp; // 0x40
public Char c; // 0x48
public bool isBoss; // 0x4C
public MyVector darts; // 0x50
private int life; // 0x54
private int dx; // 0x58
public static int[] angleRanges; // 0x4
public static int[] frameFlips; // 0x8
public static sbyte[] frameByAngle; // 0xC

// Methods

// RVA: 0x204C40 Offset: 0x203840 VA: 0x10204C40
public void setAngle(int a) {
    int num1;
    int num2;
    int num3;
  num3 = va;
  angle = a;
  num2 = Res.random_Am_0(a);
  num1 = va;
  vx = num2 * num3 >> 10;
  num3 = Res.cos(a);
  vy = num3 * num1 >> 10;
  return;
}

// RVA: 0x204D60 Offset: 0x203960 VA: 0x10204D60
public static int ComputeValue(int a) {
    int i = 0;
    while (true)
    {
        if (angleRanges.Length - 1 <= i)
        {
            return 0;
        }
        if (angleRanges[i] <= a && a <= angleRanges[i + 1])
        {
            if (i < 16)
            {
                return i;
            }
            return 0;
        }
        i++;
    }
}

// RVA: 0x204CB0 Offset: 0x2038B0 VA: 0x10204CB0
public static void addMonsterDart(int a, int b, bool c_arg, long d, long e, Char f, int g) {
    MonsterDart effect = new MonsterDart(a, b, c_arg, d, e, f, g);
    Effect2.vEffect2.Add(effect);
}

// RVA: 0x203AE0 Offset: 0x2026E0 VA: 0x10203AE0
static MonsterDart()
{
    r = new MyRandom();
    angleRanges = new int[] { 0, 15, 37, 52, 75, 105, 127, 142, 165, 195, 217, 232, 255, 285, 307, 322, 345, 370 };
    frameFlips = new int[] { 0, 0, 0, 7, 6, 6, 6, 2, 2, 3, 3, 4, 5, 5, 5, 1 };
    frameByAngle = new sbyte[] { 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0 };
}

// RVA: 0x203C70 Offset: 0x202870 VA: 0x10203C70
public MonsterDart(int a, int b, bool c_arg, long d, long e, Char f, int g) {
    darts = new MyVector();
    if (GameScr.darts != null && g >= 0 && g < GameScr.darts.Length)
    {
        info = GameScr.darts[g];
    }
    x = a;
    y = b;
    isBoss = c_arg;
    dame = d;
    dameMp = e;
    c = f;
    va = info != null ? info.speed : 0;
    if (f != null)
    {
        angle = Res.atan2(f.cx - a, f.cy - b);
    }
    vx = Res.random_Am_0(angle) * va >> 10;
    vy = Res.cos(angle) * va >> 10;
    if (GameScr.camX <= a && a <= GameCanvas.w + GameScr.camX)
    {
        SoundMn.GetInstance().playKameSound(g);
    }
}

// RVA: 0x203F20 Offset: 0x202B20 VA: 0x10203F20 Slot: 4
public override void update() {
    if (info == null)
    {
        Effect2.vEffect2.addElement(this);
        return;
    }
    int i = 0;
    while (i < info.frameCount)
    {
        if (info.shortArray_guc.Length != 0)
        {
            darts.Add(new SmallDart(x, y));
        }
        life = (c == null ? z : c.cx) - x;
        dx = ((c == null ? xTo : c.cy) - y) - 10;
        int limit = TileMap.mapID != 0 ? 60 : 600;
        yTo++;
        if (c == null)
        {
            x += (z - x) / 2;
            y += (xTo - y) / 2;
        }
        else if (c.status == 5 || c.status == 14)
        {
            x += (c.cx - x) / 2;
            y += (c.cy - y) / 2;
        }
        bool remove = false;
        // IL2CPP: native 0x10203F20 calls Char::abs 0x10160AC0 (NOT Res::tan;
        // Res::tan's claimed VA 0x10160AC0 IS Char::abs — one binary method,
        // two recovered names). Second site is `abs(dx) < 16` (native
        // cmp eax,0x10; jl), not `<= 15` (same value for ints, wrong IL shape).
        if (Char.abs(life) < 16 && Char.abs(dx) < 16)
        {
            remove = true;
        }
        else if (limit < yTo)
        {
            remove = true;
        }
        if (remove)
        {
            if (c != null && -1 < c.cID && dameMp == -100L)
            {
                ServerEffect.SpawnOnEntityAlt(0x50, c, 1);
            }
            Effect2.vEffect2.addElement(this);
            if (dameMp != -100L)
            {
                ServerEffect.SpawnOnEntityAlt(0x51, c, 1);
                if (GameScr.camX <= x && x <= GameCanvas.w + GameScr.camX)
                {
                    SoundMn.GetInstance().thaiduonghasan();
                }
            }
        }
        int angle_arg = Res.atan2(life, dx);
        // IL2CPP: Char::abs 0x10160AC0 at 0x10204274 / 0x102042A3 (NOT Res::tan).
        if (Char.abs(angle_arg - angle) < 0x5A || 0x1000 < dx * dx + life * life)
        {
            if (Char.abs(angle_arg - angle) < 0xF)
            {
                angle = angle_arg;
            }
            else if ((angle_arg - angle < 0 || 0xB3 < (uint)(angle_arg - angle)) && -0xB5 < angle_arg - angle)
            {
                angle = Res.fixangle(angle - 0xF);
            }
            else
            {
                angle = Res.fixangle(angle + 0xF);
            }
        }
        if (!isSpeedUp && va < 0x2000)
        {
            va += 0x400;
        }
        vx = Res.random_Am_0(angle) * va >> 10;
        int sumX = life + vx;
        x += sumX >> 10;
        life = sumX & 0x3FF;
        vy = Res.cos(angle) * va >> 10;
        int sumY = dx + vy;
        y += sumY >> 10;
        dx = sumY & 0x3FF;
        i++;
    }
    for (int j = 0; j < darts.Size(); j++)
    {
        SmallDart pt = (SmallDart)darts.Get(j);
        pt.index++;
        if (info.shortArray_guc.Length <= pt.index)
        {
            darts.RemoveAt(j);
        }
    }
}

// RVA: 0x2044F0 Offset: 0x2030F0 VA: 0x102044F0 Slot: 5
public override void paint(mGraphics a) {
    if (info == null || info.shortArrayArray_gub == null || info.shortArrayArray_gub.Length == 0)
    {
        return;
    }
    int idx = ComputeValue(0x168 - angle);
    int frame = frameByAngle[idx];
    int flip = frameFlips[idx];
    int half = darts.Size() / 2;
    for (int i = half; i < darts.Size(); i++)
    {
        SmallDart pt = (SmallDart)darts.Get(i);
        if (pt != null && info.shortArray_gud != null && pt.index >= 0 && pt.index < info.shortArray_gud.Length)
        {
            SmallImage.PaintPart(a, info.shortArray_gud[pt.index], pt.y, pt.yPos, 0, 3);
        }
    }
    int sel = GameCanvas.gameTick % info.shortArrayArray_gub.Length;
    SmallImage.PaintPart(a, info.shortArrayArray_gub[sel][frame], x, y, flip, 3);
    for (int i = 0; i < darts.Size(); i++)
    {
        SmallDart pt = (SmallDart)darts.Get(i);
        if (pt != null && info.shortArray_guc != null && pt.index >= 0 && pt.index < info.shortArray_guc.Length)
        {
            SmallImage.PaintPart(a, info.shortArray_guc[pt.index], pt.y, pt.yPos, 0, 3);
        }
    }
    if (info.shortArrayArray_gua != null && sel < info.shortArrayArray_gua.Length)
    {
        SmallImage.PaintPart(a, info.shortArrayArray_gua[sel][frame], x, y, flip, 3);
    }
    for (int i = 0; i < darts.Size(); i++)
    {
        SmallDart pt = (SmallDart)darts.Get(i);
        if (pt != null && Char.abs(r.r.Next(100)) < info.sparkPercent)
        {
            short[] arr = (GameCanvas.gameTick & 1) == 0 ? info.shortArray_gue : info.shortArray_guf;
            if (arr != null && pt.index >= 0 && pt.index < arr.Length)
            {
                SmallImage.PaintPart(a, arr[pt.index], pt.y, pt.yPos, 0, 3);
            }
        }
    }
}
}


