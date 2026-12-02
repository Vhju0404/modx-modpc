// Class110Step — MOD X - H TEAM (ModX_Game).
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


public class GoToWaypointStep : StepBase // TypeDefIndex
{
// Methods

// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public GoToWaypointStep(int a) {
  state = a;
  return;
}

// RVA: 0x3F53B0 Offset: 0x3F3FB0 VA: 0x103F53B0 Slot: 4
public override void Next() {
    string target = TileMap.stringArray_nqx[state];
    for (int i = 0; i < TileMap.ll_nqu.Size(); i++)
    {
        Waypoint elem = (Waypoint)TileMap.ll_nqu.Get(i);
        if (string.Equals(target, string.Join(" ", elem.popup.lines).Trim()))
        {
            ((AutoMapEngine)(object)AutoMapEngine.instance).moveToWaypoint(elem);
            return;
        }
    }
}
}


