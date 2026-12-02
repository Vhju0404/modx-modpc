// TimedActionClosure — MOD X - H TEAM (ModX_Game).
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
public sealed class TimedActionClosure
{
// Fields
public int delay; // 0x8
public Action action; // 0xC

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public TimedActionClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x1E3AD0 Offset: 0x1E26D0 VA: 0x101E3AD0
internal void Invoke() {
    try
    {
        if (0 < delay)
        {
            Thread.Sleep(delay);
        }
        action();
    }
    catch
    {
    }
}
}


