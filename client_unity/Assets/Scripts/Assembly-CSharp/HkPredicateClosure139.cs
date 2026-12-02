// HkPredicateClosure139 — MOD X - H TEAM (ModX_Game).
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
public sealed class HkPredicateClosure139
{
// Fields
public int charId; // 0x8

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public HkPredicateClosure139() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x19E610 Offset: 0x19D210 VA: 0x1019E610
internal bool Invoke(CharStatusPanel a) {
    return a.character.cID == charId;
}
}


