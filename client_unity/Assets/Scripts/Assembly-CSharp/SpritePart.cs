// SpritePart — MOD X - H TEAM (ModX_Game).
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


public class SpritePart
{
// Fields
public int frameWidth; // 0x8
public int frameHeight; // 0xC
public int frameCount; // 0x10
public Image image; // 0x14
public int imageId; // 0x18
public int offsetX; // 0x1C
public int offsetY; // 0x20

// Methods

// RVA: 0x3816F0 Offset: 0x3802F0 VA: 0x103816F0
public void Paint(int a, int b, int c, int d, int e, mGraphics f) {
    try
    {
    int local_10;
    int local_8;
    int num1;
    int puStack_c;
  local_8 = 0;
  if (image != null && f != null) {
    if (frameCount < a) {
      a = frameCount;
    }
    a = frameHeight * a;
    num1 = (frameCount + -1) * frameHeight;
    if ((a - num1 != 0 && num1 <= a) || (a < 0)) {
      a = (frameCount + -1) * frameHeight;
    }
    f.DrawImageClipFlipped(image, 0, a, frameWidth, frameHeight, d, b, c, e);
  }
  return;
    }
    catch (Exception)
    {
    }
}

// RVA: 0x381550 Offset: 0x380150 VA: 0x10381550
public SpritePart(int a) {
  imageId = unchecked((int)0xffffffff);
  imageId = a;
  image = Effect_End.LoadImage(a);
  if (image == null) {
    return;
  }
  if (Effect_End.shortArrayArray_hbx == null || a < 0 || a >= Effect_End.shortArrayArray_hbx.Length) {
    return;
  }
  short[] row = Effect_End.shortArrayArray_hbx[a];
  if (row == null || row.Length < 3 || row[2] <= 0) {
    return;
  }
  frameWidth = row[0];
  frameHeight = row[1] / row[2];
  frameCount = row[2];
  return;
}

// RVA: 0x381690 Offset: 0x380290 VA: 0x10381690
public SpritePart(Image a, int b, int c) {
    int num1;
  imageId = unchecked((int)0xffffffff);
  if (a != null) {
    image = a;
    frameWidth = b;
    frameHeight = c;
    num1 = a.getWidth();
    frameCount = c > 0 ? (num1 / c) : 1;
    if (frameCount < 1) {
      frameCount = 1;
    }
  }
  return;
}

// RVA: 0x3817E0 Offset: 0x3803E0 VA: 0x103817E0
public void PaintTransformed(int a, int b, int c, int d, int e, mGraphics f, float g) {
    try
    {
    if (f == null) return;
    if (g == 0f)
    {
        Paint(a, b, c, d, e, f);
        return;
    }
    if (image != null)
    {
        if (frameCount < a)
        {
            a = frameCount;
        }
        a = frameHeight * a;
        int last = (frameCount - 1) * frameHeight;
        if ((a - last != 0 && last <= a) || a < 0)
        {
            a = last;
        }
        f.DrawImageClipScaled(image, 0, a, frameWidth, frameHeight, d, b, c, e, g);
    }
    }
    catch (Exception)
    {
    }
}
}


