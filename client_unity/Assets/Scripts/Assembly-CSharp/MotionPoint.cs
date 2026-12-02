// MotionPoint — MOD X - H TEAM (ModX_Game).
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


public class MotionPoint
{
// Fields
public int x; // 0x8
public int y; // 0xC
public int targetX; // 0x10
public int targetY; // 0x14
public int speed; // 0x18
public int delay; // 0x1C
public int pointType; // 0x20
public int dir; // 0x24
public int range; // 0x28
public bool isActive; // 0x2C
public bool isMoving; // 0x2D
public bool isArrived; // 0x2E
public Char charRef; // 0x30

// Methods

// RVA: 0x186910 Offset: 0x185510 VA: 0x10186910
public MotionPoint() {
    int uStack00000008;
  targetX = unchecked((int)0xfffffc19);
  targetY = unchecked((int)0xfffffc19);
  isActive = 1 != 0;
  uStack00000008 = 0;
  return;
}

// RVA: 0x186940 Offset: 0x185540 VA: 0x10186940
public void Update() {
    charRef = new Char();
    charRef.cID = Res.random_Am(-999, -800);
    charRef.headPartId = -1;
    charRef.legPartId = -1;
    charRef.bodyPartId = -1;
    charRef.modPartId = -1;
    charRef.currStrLevel = string.Empty;
    charRef.cMaxHP = 20;
    charRef.cHP = 20;
}
}


