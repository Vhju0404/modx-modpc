// RectBounds — MOD X - H TEAM (ModX_Game).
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


public class RectBounds
{
// Fields
public int x; // 0x8
public int y; // 0xC
public int width; // 0x10
public int height; // 0x14
public int right; // 0x18
public int bottom; // 0x1C
public int shiftCount; // 0x20
public int shiftLimit; // 0x24
public bool active; // 0x28

// Methods

// RVA: 0x1E8440 Offset: 0x1E7040 VA: 0x101E8440
public void SetBounds(int a, int b, int c, int d, int e, int f, bool g) {
  x = a;
  y = b;
  width = c;
  height = d;
  right = e;
  bottom = f;
  active = g;
  return;
}

// RVA: 0x1E8480 Offset: 0x1E7080 VA: 0x101E8480
public void Reset() {
  x = x + right;
  width = width + right;
  y = y + bottom;
  height = height + bottom;
  shiftCount = shiftCount + 1;
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public RectBounds() {
}
}


