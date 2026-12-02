// Projectile — MOD X - H TEAM (ModX_Game).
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


public class Firework
{
// Fields
public int w; // 0x8
public int h; // 0xC
public int v; // 0x10
public int x0; // 0x14
public int x; // 0x18
public int y; // 0x1C
public int y0; // 0x20
public int angle; // 0x24
public int t; // 0x28
public int cl; // 0x2C
public float a; // 0x30
public long last; // 0x38
public long delay; // 0x40
public bool act; // 0x48
public int[] intArray_hdp; // 0x4C
public int[] intArray_hdq; // 0x50

// Methods

// RVA: 0x3804A0 Offset: 0x37F0A0 VA: 0x103804A0
public void Paint(mGraphics a_arg, int b, int c, int d) {
  a_arg.SetGray(d);
  a_arg.FillRect(b, c, 1, 2);
  return;
}

// RVA: 0x3803A0 Offset: 0x37EFA0 VA: 0x103803A0
public void PaintTrail(mGraphics a_arg) {
    a_arg.SetGray(cl);
    a_arg.FillRect(w - x, h - y, 1, 2);
    for (int i = 0; i < 2; i++)
    {
        a_arg.SetGray(cl);
        a_arg.FillRect(w - intArray_hdp[i], h - intArray_hdq[i], 1, 2);
    }
    if (act)
    {
        preDraw();
    }
}

// RVA: 0x380190 Offset: 0x37ED90 VA: 0x10380190
public void preDraw() {
    if (mSystem.CurrentTimeMillis() - last < delay)
    {
        return;
    }
    t = t + 1;
    last = mSystem.CurrentTimeMillis();
    intArray_hdp[1] = intArray_hdp[0];
    intArray_hdq[1] = intArray_hdq[0];
    intArray_hdp[0] = x;
    intArray_hdq[0] = y;
    int cosVal = Res.random_Am_0((int)((double)angle * Math.PI / 180.0));
    x = t * v * cosVal + x0;
    int sinVal = Res.cos((int)((double)angle * Math.PI / 180.0));
    y = (int)((float)(t * sinVal * v) - (float)t * a * (float)t * 0.5f) + y0;
}

// RVA: 0x380030 Offset: 0x37EC30 VA: 0x10380030
public Firework(int a_arg, int b, int c, int d, int e) {
    cl = 0xff0000;
    delay = 0x96;
    act = true;
    intArray_hdp = new int[2];
    intArray_hdq = new int[2];
    v = c;
    y0 = b;
    x0 = a_arg;
    a = 1.0f;
    angle = d;
    w = GameCanvas.w;
    h = GameCanvas.h;
    last = mSystem.CurrentTimeMillis();
    for (int i = 0; i < 2; i++)
    {
        intArray_hdp[i] = a_arg;
        intArray_hdq[i] = b;
    }
    cl = e;
}

// RVA: 0x380460 Offset: 0x37F060 VA: 0x10380460
public long time() {
  return mSystem.CurrentTimeMillis();
}
}


