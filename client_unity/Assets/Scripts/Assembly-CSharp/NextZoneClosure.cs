// HkClosure144 — MOD X - H TEAM (ModX_Game).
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
public sealed class NextZoneClosure
{
// Fields
public int mapId; // 0x8
public int nextZoneId; // 0xC

// Methods

// RVA: 0x1A1E20 Offset: 0x1A0A20 VA: 0x101A1E20
internal void Invoke() {
  if (TileMap.mapID == mapId) {
    if (TileMap.zoneID != nextZoneId) {
      int mapIdNow = TileMap.mapID;
      Char ch = Char.GetChar();
      if (ch != null && mapIdNow != ch.planet + 0x15) {
        Service svc = Service.GetInstance();
        if (svc != null) {
          svc.requestItemInfo(nextZoneId, unchecked((int)unchecked((int)0xffffffff)));
        }
        return;
      }
    }
  }
  DelayTimerManager dtm = DelayTimerManager.instance;
  dtm.StopTimer(AutoController.timerZoneChange);
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public NextZoneClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


