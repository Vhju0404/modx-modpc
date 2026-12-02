// HrMatchEvaluator — MOD X - H TEAM (ModX_Game).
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
public sealed class HrMatchEvaluator
{
// Fields
public int capturedValue; // 0x8

// Methods

// RVA: 0x1B3500 Offset: 0x1B2100 VA: 0x101B3500
internal string EvaluateMatch(Match a) {
    return string.Format("-{0}%", capturedValue);
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public HrMatchEvaluator() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x1B3480 Offset: 0x1B2080 VA: 0x101B3480
internal string EvaluateMatchAlt(Match a) {
    return string.Format("{0}%", capturedValue);
}
}


