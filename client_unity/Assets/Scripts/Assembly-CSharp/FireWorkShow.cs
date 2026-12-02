// Class045Statics — MOD X - H TEAM (ModX_Game).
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


public class FireWorkShow
{
// Fields
private static int screenW; // 0x0
private static int screenH; // 0x4
private static MyRandom li_hdt; // 0x8
private static MyVector ll_hdu; // 0xC
private static int prevHeadX = 17; // 0x10
private static int headX; // 0x14
private static int headY; // 0x18
private static int launchAngle; // 0x1C
private static int originX; // 0x20
private static int originY; // 0x24
private static int elapsed; // 0x28
private static int launchSpeed; // 0x2C
private static int burstHeight = 269; // 0x30
private static float gravity; // 0x34
private static int[] intArray_hef; // 0x38
private static int[] intArray_heg; // 0x3C
private static bool isLaunching = false; // 0x40
private static long lastStepTime = 0; // 0x48
private static long stepInterval; // 0x50

// Methods

// RVA: 0x3807F0 Offset: 0x37F3F0 VA: 0x103807F0
public static void Paint(mGraphics a) {
    Update();
    a.SetGray(0);
    a.FillRect(0, 0, FireWorkShow.screenW, FireWorkShow.screenH);
    a.SetGray(0xFF0000);
    for (int i = 0; i < FireWorkShow.ll_hdu.Size(); i++)
    {
        FireWorkMn p = (FireWorkMn)FireWorkShow.ll_hdu.Get(i);
        MyVector trails = p.fw;
        for (int j = 0; j < trails.Size(); j++)
        {
            Firework pr = (Firework)trails.Get(j);
            if (pr == null)
            {
                trails.RemoveAt(j);
                j--;
                continue;
            }
            if (pr.y < -200)
            {
                trails.RemoveAt(j);
                j--;
            }
            pr.PaintTrail(a);
        }
    }
    if (!FireWorkShow.isLaunching)
    {
        int v = Res.tan(FireWorkShow.li_hdt.NextInt() % 3);
        if (v == 0)
        {
            if (!FireWorkShow.isLaunching)
            {
                FireWorkShow.originX = FireWorkShow.screenW / 2;
                FireWorkShow.launchAngle = 0x50;
                FireWorkShow.isLaunching = true;
                Clear();
            }
        }
        else if (v == 2)
        {
            if (!FireWorkShow.isLaunching)
            {
                FireWorkShow.launchAngle = 0x3C;
                FireWorkShow.originX = 0;
                FireWorkShow.isLaunching = true;
                Clear();
            }
        }
        else if (v == 1)
        {
            if (!FireWorkShow.isLaunching)
            {
                FireWorkShow.launchAngle = 0x78;
                FireWorkShow.originX = FireWorkShow.screenW;
                FireWorkShow.isLaunching = true;
                Clear();
            }
        }
    }
}

// RVA: 0x380640 Offset: 0x37F240 VA: 0x10380640
public static void Update() {
    if (FireWorkShow.isLaunching)
    {
        Reset();
    }
    if (0x20 < FireWorkShow.elapsed)
    {
        if (FireWorkShow.isLaunching)
        {
            FireWorkShow.isLaunching = false;
            FireWorkShow.ll_hdu.removeAllElements();
            FireWorkShow.ll_hdu.Add(new FireWorkMn(Res.random_Am(0x32, GameCanvas.w - 0x32), Res.random_Am(GameCanvas.h - 100, GameCanvas.h), 5, 0x48));
        }
    }
}

// RVA: 0x380E20 Offset: 0x37FA20 VA: 0x10380E20
public static void Reset() {
    FireWorkShow.intArray_heg[2] = FireWorkShow.intArray_heg[1];
    FireWorkShow.intArray_hef[2] = FireWorkShow.intArray_hef[1];
    FireWorkShow.intArray_heg[1] = FireWorkShow.intArray_heg[0];
    FireWorkShow.intArray_hef[1] = FireWorkShow.intArray_hef[0];
    FireWorkShow.intArray_heg[0] = FireWorkShow.headY;
    FireWorkShow.intArray_hef[0] = FireWorkShow.headX;
    int cosV = Res.random_Am_0((int)(FireWorkShow.launchAngle * 3.141592653589793 / 180.0));
    FireWorkShow.headX = FireWorkShow.launchSpeed * FireWorkShow.elapsed * cosV + FireWorkShow.originX;
    int sinV = Res.cos((int)(FireWorkShow.launchAngle * 3.141592653589793 / 180.0));
    FireWorkShow.headY = (int)((float)(FireWorkShow.elapsed * sinV * FireWorkShow.launchSpeed) - (float)FireWorkShow.elapsed * FireWorkShow.gravity * (float)FireWorkShow.elapsed * 0.5f) + FireWorkShow.originY;
    long now = mSystem.CurrentTimeMillis();
    if (now - FireWorkShow.lastStepTime >= FireWorkShow.stepInterval)
    {
        FireWorkShow.elapsed++;
        FireWorkShow.lastStepTime = mSystem.CurrentTimeMillis();
    }
}

// RVA: 0x3804E0 Offset: 0x37F0E0 VA: 0x103804E0
static FireWorkShow() { li_hdt = new MyRandom(); ll_hdu = new MyVector(); intArray_hef = new int[3]; intArray_heg = new int[3]; stepInterval = 150; }

// RVA: 0x380BD0 Offset: 0x37F7D0 VA: 0x10380BD0
public static void SetMode(int a) {
    if (a == -5)
    {
        if (FireWorkShow.isLaunching)
        {
            return;
        }
        FireWorkShow.originX = FireWorkShow.screenW / 2;
        FireWorkShow.launchAngle = 0x50;
    }
    else if (a == -7)
    {
        if (FireWorkShow.isLaunching)
        {
            return;
        }
        FireWorkShow.launchAngle = 0x3C;
        FireWorkShow.originX = 0;
    }
    else
    {
        if (a != -6)
        {
            return;
        }
        if (FireWorkShow.isLaunching)
        {
            return;
        }
        FireWorkShow.launchAngle = 0x78;
        FireWorkShow.originX = FireWorkShow.screenW;
    }
    FireWorkShow.isLaunching = true;
    Clear();
}

// RVA: 0x380D30 Offset: 0x37F930 VA: 0x10380D30
public static void Clear() {
  FireWorkShow.originY = 0;
  FireWorkShow.launchSpeed = 0x10;
  FireWorkShow.elapsed = 0;
  FireWorkShow.gravity = 0;
  for (int i = 0; i < 3; i++)
  {
    FireWorkShow.intArray_heg[i] = 0;
    FireWorkShow.intArray_hef[i] = FireWorkShow.originX;
  }
  FireWorkShow.isLaunching = true;
}

// RVA: 0x381120 Offset: 0x37FD20 VA: 0x10381120
public static long GetTime() {
  return mSystem.CurrentTimeMillis();
}
}


