// Small — MOD X - H TEAM (ModX_Game).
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


public class Small
{
// Fields
public Image img; // 0x8
public int timeUpdate; // 0xC

// Methods

// RVA: 0x29CB60 Offset: 0x29B760 VA: 0x1029CB60
public Small(Image img_arg, int id) {
  img = img_arg;
  timeUpdate = id;
  return;
}

// RVA: 0x29CB90 Offset: 0x29B790 VA: 0x1029CB90
public void paint(mGraphics a, int b, int c, int d, int e) {
    if (a == null || img == null) return;
    Image var1 = img;
    int var2 = mGraphics.getImageWidth(var1);
    int var3 = mGraphics.GetImageHeight(img);
    a.DrawImageClipFlipped(var1, 0, 0, var2, var3, b, c, d, e);
    return;
}

// RVA: 0x29CC20 Offset: 0x29B820 VA: 0x1029CC20
public void PaintRotated(mGraphics a, int b, int c, int d, int e, float f) {
    if (a == null || img == null) return;
    Image var1 = img;
    int var2 = mGraphics.getImageWidth(var1);
    int var3 = mGraphics.GetImageHeight(img);
    a.DrawImageClipScaledAlt(var1, 0, 0, var2, var3, b, c, d, e, f);
    return;
}

// RVA: 0x29CCC0 Offset: 0x29B8C0 VA: 0x1029CCC0
public void PaintFrame(mGraphics a, int b, int c, int d, int e, int f, int g, int h) {
    if (a == null || img == null) return;
    Image var1 = img;
    int num2 = mGraphics.getImageWidth(var1);
    if (num2 != 1) {
        a.DrawImageClipMirror(img, 0, c * f, f, g, b, d, e, h, false);
    }
    return;
}

// RVA: 0x29CD50 Offset: 0x29B950 VA: 0x1029CD50
public void PaintFrameFlipped(mGraphics a, int b, int c, int d, int e, int f, int g, int h, bool i) {
    if (a == null || img == null) return;
    Image var1 = img;
    int num2 = mGraphics.getImageWidth(var1);
    if (num2 != 1) {
        a.DrawImageClipMirror(img, 0, c * f, f, g, b, d, e, h, i);
    }
    return;
}
}


