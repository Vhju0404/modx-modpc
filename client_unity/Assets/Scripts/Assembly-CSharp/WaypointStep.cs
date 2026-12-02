// WaypointStep — MOD X - H TEAM (ModX_Game).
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


public class WaypointStep : SmallSave // TypeDefIndex
{
// Fields
public int waypointType; // 0x10

// Methods

// RVA: 0x3F5700 Offset: 0x3F4300 VA: 0x103F5700
public WaypointStep(int a, int b, int c) {
  state = a;
  id = b;
  waypointType = c;
  return;
}

// RVA: 0x3F5580 Offset: 0x3F4180 VA: 0x103F5580 Slot: 4
public override void Next() {
    Npc npc = GameScr.GetFont((short)id);
    if (npc == null)
    {
        ((AutoMapEngine)(object)AutoMapEngine.instance).steps = null;
        return;
    }
    AutoMapEngine eng = (AutoMapEngine)(object)AutoMapEngine.instance;
    int rx = Res.random_Am(-5, 5);
    int adjY = eng.findLandingY(npc.cx, npc.cy - 10);
    eng.teleportTo(npc.cx + rx, adjY);
    ((Service)(object)Service.GetInstance()).requestMapSelect(id);
    ((Service)(object)Service.GetInstance()).confirmMenu((short)id, (sbyte)waypointType);
}
}


