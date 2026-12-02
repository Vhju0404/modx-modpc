// FrameInstance — MOD X - H TEAM (ModX_Game).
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


public class Arrow
{
// Fields
public int life; // 0x8
public int ax; // 0xC
public int ay; // 0x10
public int axTo; // 0x14
public int ayTo; // 0x18
public int avx; // 0x1C
public int avy; // 0x20
public int adx; // 0x24
public int ady; // 0x28
public Char charBelong; // 0x2C
public FrameData arrp; // 0x30
public static sbyte[] sbyteArray_ewl; // 0x0
public static int[] intArray_ewm; // 0x4
public static int[] intArray_ewn; // 0x8

// Methods

// RVA: 0x17F380 Offset: 0x17DF80 VA: 0x1017F380
public Arrow(Char a, FrameData b) {
  charBelong = a;
  arrp = b;
  return;
}

// RVA: 0x17F720 Offset: 0x17E320 VA: 0x1017F720
public void Paint(mGraphics a) {
    if (arrp == null || arrp.frameTable == null) return;
    int angle = Res.atan2(axTo - ax, ay - ayTo);
    int frame = GetFrameValue(angle);
    int part = arrp.frameTable[(uint)Arrow.sbyteArray_ewl[frame]];
    int transform = Arrow.intArray_ewn[frame];
    SmallImage.PaintPart(a, part, ax, ay, transform, mGraphics.HCENTER | mGraphics.VCENTER);
}

// RVA: 0x17F680 Offset: 0x17E280 VA: 0x1017F680
private void update() {
  if (charBelong != null) {
    charBelong.dart = null;
  }
  ady = 0;
  adx = 0;
  avy = 0;
  avx = 0;
  ayTo = 0;
  axTo = 0;
  ay = 0;
  ax = 0;
  if (charBelong != null) {
    charBelong.updateFHead();
    if (charBelong.me) {
      TileMap.ensureLoaded();
    }
  }
  return;
}

// RVA: 0x17F270 Offset: 0x17DE70 VA: 0x1017F270
static Arrow() {
    sbyteArray_ewl = new sbyte[] { 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0 };
    intArray_ewm = new int[] { 0, 15, 37, 52, 75, 105, 127, 142, 165, 195, 217, 232, 255, 285, 307, 322, 345, 370 };
    intArray_ewn = new int[] { 0, 0, 0, 7, 6, 6, 6, 2, 2, 3, 3, 4, 5, 5, 5, 1 };
}

// RVA: 0x17F950 Offset: 0x17E550 VA: 0x1017F950
public static int GetFrameValue(int a) {
    int i = 0;
    while (true)
    {
        if (Arrow.intArray_ewm.Length - 1 <= i)
        {
            return 0;
        }
        if (Arrow.intArray_ewm[i] <= a && a <= Arrow.intArray_ewm[i + 1])
        {
            if (i < 0x10)
            {
                return i;
            }
            return 0;
        }
        i = i + 1;
    }
}

// RVA: 0x17F3C0 Offset: 0x17DFC0 VA: 0x1017F3C0
public void endMe() {
    if (charBelong == null || (charBelong.mobFocus == null && charBelong.charFocus == null))
    {
        update();
        return;
    }
    if (charBelong.mobFocus == null)
    {
        axTo = charBelong.charFocus.cx;
        ayTo = charBelong.charFocus.cy - charBelong.charFocus.ch / 4;
    }
    else
    {
        axTo = charBelong.mobFocus.x;
        ayTo = charBelong.mobFocus.y - charBelong.mobFocus.h / 4;
    }
    sbyte shift = 4;
    int dx = axTo - ax;
    int dy = ayTo - ay;
    if (dy + dx < 0x3c)
    {
        shift = 3;
    }
    if (ax != axTo)
    {
        if (1 <= dx && dx <= 4)
        {
            ax = axTo;
        }
        else if (dx < 0 && -5 < dx)
        {
            ax = axTo;
        }
        else
        {
            int step = (axTo - ax) * 4;
            uint acc = (uint)(adx + step);
            avx = step;
            ax = ax + ((int)acc >> shift);
            adx = (int)(acc & 0xf);
        }
    }
    if (ay != ayTo)
    {
        if (1 <= dy && dy <= 4)
        {
            ay = ayTo;
        }
        else if (dy < 0 && -5 < dy)
        {
            ay = ayTo;
        }
        else
        {
            int step = (ayTo - ay) * 4;
            uint acc = (uint)(ady + step);
            avy = step;
            ay = ay + ((int)acc >> shift);
            ady = (int)(acc & 0xf);
        }
    }
    int minX;
    int maxX;
    int minY;
    int maxY;
    if (charBelong.mobFocus == null)
    {
        minX = axTo - charBelong.charFocus.cw / 4;
        maxX = axTo + charBelong.charFocus.cw / 4;
        minY = ayTo - charBelong.charFocus.ch / 4;
        maxY = ayTo + charBelong.charFocus.ch / 4;
    }
    else
    {
        minX = axTo - charBelong.mobFocus.w / 4;
        maxX = axTo + charBelong.mobFocus.w / 4;
        minY = ayTo - charBelong.mobFocus.h / 4;
        maxY = ayTo + charBelong.mobFocus.h / 4;
    }
    if (0 < life)
    {
        life = life - 1;
    }
    if (life != 0 && (ax < minX || maxX < ax || ay < minY || maxY < ay))
    {
        return;
    }
    update();
}
}


