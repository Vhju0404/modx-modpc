// ActionClosure — MOD X - H TEAM (ModX_Game).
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
public sealed class ActionClosure
{
// Fields
public Action action; // 0x8

// Methods

// RVA: 0x1E3B90 Offset: 0x1E2790 VA: 0x101E3B90
internal void Invoke() {
    try
    {
        action();
    }
    catch
    {
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ActionClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


