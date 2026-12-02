// GePredicateCache — MOD X - H TEAM (ModX_Game).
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
public sealed class GePredicateCache
{
// Fields
public static readonly GePredicateCache instance = new GePredicateCache(); // 0x0
public static Predicate<StepBase> predicate28_0; // 0x4
public static Predicate<StepBase> predicate28_1; // 0x8

// Methods

// RVA: 0x3F46B0 Offset: 0x3F32B0 VA: 0x103F46B0
static GePredicateCache() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public GePredicateCache() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3F4770 Offset: 0x3F3370 VA: 0x103F4770
internal bool InvokePredicate(StepBase a) {
    return a.state == 0x69;
}

// RVA: 0x3F4790 Offset: 0x3F3390 VA: 0x103F4790
internal bool InvokePredicate2(StepBase a) {
    return a.state == 0x50;
}
}


