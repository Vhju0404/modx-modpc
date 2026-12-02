// WaypointZoneStep — MOD X - H TEAM (ModX_Game).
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


public class WaypointZoneStep : WaypointStep // TypeDefIndex
{
// Fields
public int mapId; // 0x14

// Methods

// RVA: 0x3F5950 Offset: 0x3F4550 VA: 0x103F5950
public WaypointZoneStep(int a, int b, int c, int d)  : base(default(int), default(int), default(int)) {
  state = b;
  id = c;
  waypointType = d;
  mapId = a;
  return;
}

// RVA: 0x3F5730 Offset: 0x3F4330 VA: 0x103F5730 Slot: 4
public override void Next() {
    Npc npc = GameScr.GetFont((short)id);
    if (npc != null)
    {
        AutoMapEngine eng = (AutoMapEngine)(object)AutoMapEngine.instance;
        int adjY = eng.findLandingY(npc.cx, npc.cy - 10);
        eng.teleportTo(npc.cx + Res.random_Am(-5, 5), adjY);
        ((Service)(object)Service.GetInstance()).requestMapSelect(id);
        ((Service)(object)Service.GetInstance()).confirmMenu((short)id, (sbyte)waypointType);
        return;
    }
    if (TileMap.mapID == mapId)
    {
        ((AutoMapEngine)(object)AutoMapEngine.instance).stepsByMap[mapId].Remove(this);
    }
    ((AutoMapEngine)(object)AutoMapEngine.instance).steps = null;
}
}


