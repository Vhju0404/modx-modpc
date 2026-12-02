// JlSelectorCache — MOD X - H TEAM (ModX_Game).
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
public sealed class JlSelectorCache
{
// Fields
public static readonly JlSelectorCache instance = new JlSelectorCache(); // 0x0
public static Func<CharStatusPanel, bool> cachedDelegate12_0; // 0x4
public static Func<CharStatusPanel, int> cachedDelegate12_1; // 0x8
public static Func<CharStatusPanel, long> cachedDelegate12_2; // 0xC

// Methods

// RVA: 0x19E210 Offset: 0x19CE10 VA: 0x1019E210
static JlSelectorCache() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public JlSelectorCache() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x19E5A0 Offset: 0x19D1A0 VA: 0x1019E5A0
internal bool JlMatches(CharStatusPanel a) {
    return a.character.hasRedName;
}

// RVA: 0x19E5C0 Offset: 0x19D1C0 VA: 0x1019E5C0
internal int GetJlIntKey(CharStatusPanel a) {
    return a.character.clanId;
}

// RVA: 0x19E5E0 Offset: 0x19D1E0 VA: 0x1019E5E0
internal long GetJlLongKey(CharStatusPanel a) {
    return a.character.cMaxHP;
}
}


