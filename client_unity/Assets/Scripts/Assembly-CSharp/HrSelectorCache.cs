// HrSelectorCache — MOD X - H TEAM (ModX_Game).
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
public sealed class HrSelectorCache
{
// Fields
public static readonly HrSelectorCache instance = new HrSelectorCache(); // 0x0
public static Func<ItemTemplate, short> cachedDelegate15_0; // 0x4
public static Func<BodyPartSet, bool> cachedDelegate15_1; // 0x8
public static Func<BodyPartSet, int> cachedDelegate15_2; // 0xC

// Methods

// RVA: 0x1B3160 Offset: 0x1B1D60 VA: 0x101B3160
static HrSelectorCache() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public HrSelectorCache() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x186BF0 Offset: 0x1857F0 VA: 0x10186BF0
internal short GetEgShort(ItemTemplate a) {
    return a.id;
}

// RVA: 0x1B31C0 Offset: 0x1B1DC0 VA: 0x101B31C0
internal bool FilterLw(BodyPartSet a) {
  return a != null;
}

// RVA: 0x186BB0 Offset: 0x1857B0 VA: 0x10186BB0
internal int GetLwInt(BodyPartSet a) {
    return a.ownerId;
}
}


