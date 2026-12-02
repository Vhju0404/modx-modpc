// IntRect — MOD X - H TEAM (ModX_Game).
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


public class MovePoint
{
// Fields
public int xEnd; // 0x8
public int yEnd; // 0xC
public int dir; // 0x10
public int cvx; // 0x14
public int cvy; // 0x18
public int status; // 0x1C

// Methods

// RVA: 0x2053F0 Offset: 0x203FF0 VA: 0x102053F0
public MovePoint(int a, int b, int c, int d) {
  xEnd = a;
  yEnd = b;
  dir = d;
  status = c;
  return;
}

// RVA: 0x205420 Offset: 0x204020 VA: 0x10205420
public MovePoint(int a, int b) {
  xEnd = a;
  yEnd = b;
  return;
}
}


