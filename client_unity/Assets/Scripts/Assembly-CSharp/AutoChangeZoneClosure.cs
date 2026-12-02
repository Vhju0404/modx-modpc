//  — MOD X - H TEAM (Assembly-CSharp).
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


[CompilerGenerated]
public sealed class AutoChangeZoneClosure
{
// Fields
public int mapId; // 0x8
public int zoneId; // 0xC

// Methods

// RVA: 0x1A1D20 Offset: 0x1A0920 VA: 0x101A1D20
internal void Invoke() {
  if (TileMap.mapID == mapId) {
    if (TileMap.zoneID != zoneId) {
      Service svc = Service.GetInstance();
      svc.requestItemInfo(zoneId, -1);
      return;
    }
  }
  DelayTimerManager dtm = DelayTimerManager.instance;
  dtm.StopTimer(AutoController.timerZoneChange);
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public AutoChangeZoneClosure() {
  return;
}
}


