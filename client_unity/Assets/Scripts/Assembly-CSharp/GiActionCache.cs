// GiActionCache — MOD X - H TEAM (ModX_Game).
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
[Serializable]
public sealed class GiActionCache
{
// Fields
public static readonly GiActionCache instance = new GiActionCache(); // 0x0
public static Action action26_0; // 0x4
public static Action action26_1; // 0x8
public static Action action26_2; // 0xC

// Methods

// RVA: 0x3F4710 Offset: 0x3F3310 VA: 0x103F4710
static GiActionCache() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public GiActionCache() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3F47B0 Offset: 0x3F33B0 VA: 0x103F47B0
internal void Invoke() {
  Service.GetInstance().clanMessage(1, "", -1);
  return;
}

// RVA: 0x3F4820 Offset: 0x3F3420 VA: 0x103F4820
internal void InvokeSecond() {
    int i = 0;
    while (ClanMessage.vMessage.Size() > i)
    {
        ClanMessage line = (ClanMessage)ClanMessage.vMessage.Get(i);
        if (line.maxCap > 0 && line.recieve < line.maxCap)
        {
            Char ch = Char.GetChar();
            if (line.playerId == ch.cID)
            {
                i++;
            }
            else
            {
                ((Service)(object)Service.GetInstance()).finishUpdate(line.id);
                return;
            }
        }
        else
        {
            i++;
        }
    }
}

// RVA: 0x3F4960 Offset: 0x3F3560 VA: 0x103F4960
internal void InvokeThird() {
  if (TileMap.mapID == 0x15 || TileMap.mapID == 0x16 || TileMap.mapID == 0x17) {
    int num4 = 0;
    Item[] arrItemBox = Char.GetChar().arrItemBox;
    for (int i = 0; i < arrItemBox.Length; i++) {
      Item item = arrItemBox[i];
      if (item != null) {
        if (item.template.type == 6) {
          num4 = num4 + item.quantity;
        }
      }
    }
    if (num4 < 0x1e) {
      Item[] arrItemBag = Char.GetChar().arrItemBag;
      for (int j = 0; j < arrItemBag.Length; j++) {
        Item item2 = arrItemBag[j];
        if (item2 != null) {
          if (item2.template.type == 6) {
            Service.GetInstance().SendTwoBytes((sbyte)1, (sbyte)item2.indexUI);
            break;
          }
        }
      }
    }
    if (0 < GameScr.getNpcTask().kn_hwk.currPeas) {
      if ((GameScr.potionCount < 10) || (num4 < 0x1e)) {
        Service.GetInstance().requestMapSelect(4);
        Service.GetInstance().doMenu(4, 0, 0);
        return;
      }
    }
  }
  return;
}
}


