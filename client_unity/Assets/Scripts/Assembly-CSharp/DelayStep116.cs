// DelayStep116 — MOD X - H TEAM (ModX_Game).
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


public class DelayStep116 : StepBase // TypeDefIndex
{
// Fields
public int targetX; // 0xC
public int targetY; // 0x10

// Methods

// RVA: 0x3F5700 Offset: 0x3F4300 VA: 0x103F5700
public DelayStep116(int a, int b, int c) {
  state = a;
  targetX = b;
  targetY = c;
  return;
}

// RVA: 0x3F62B0 Offset: 0x3F4EB0 VA: 0x103F62B0 Slot: 4
public override void Next() {
    AutoMapEngine eng = (AutoMapEngine)(object)AutoMapEngine.instance;
    eng.teleportTo(Res.random_Am(-5, 5) + targetX, targetY);
    if (TileMap.mapID != 7 && TileMap.mapID != 0xE && TileMap.mapID != 0 && !TileMap.isSpawnMap())
    {
        ((Service)(object)Service.GetInstance()).getMapOffline();
        return;
    }
    ((Service)(object)Service.GetInstance()).androidPack();
}
}


