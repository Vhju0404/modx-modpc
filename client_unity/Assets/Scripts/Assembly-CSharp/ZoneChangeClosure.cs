// HkClosure142 — MOD X - H TEAM (ModX_Game).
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
public sealed class ZoneChangeClosure
{
// Fields
public int targetMapId; // 0x8
public int targetZoneId; // 0xC

// Methods

// RVA: 0x1A1C20 Offset: 0x1A0820 VA: 0x101A1C20
internal void Invoke() {
  if (TileMap.mapID == targetMapId) {
    if (TileMap.zoneID != targetZoneId) {
      Service svc = Service.GetInstance();
      svc.requestItemInfo(targetZoneId, -1);
      return;
    }
  }
  DelayTimerManager dtm = DelayTimerManager.instance;
  dtm.StopTimer(AutoController.timerZoneChange);
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ZoneChangeClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


