// GeClosure123 — MOD X - H TEAM (ModX_Game).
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
public sealed class GeClosure123
{
// Fields
public int state; // 0x8

// Methods

// RVA: 0x3F6A20 Offset: 0x3F5620 VA: 0x103F6A20
internal bool Invoke(StepBase a) {
    if (a.state != state)
    {
        return false;
    }
    return a is GoToWaypointStep;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public GeClosure123() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


