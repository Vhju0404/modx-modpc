//  — MOD X - H TEAM (Assembly-CSharp).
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
public sealed class AutoItemIndexClosure
{
// Fields
public AutoItemModule module; // 0x8
public int index; // 0xC

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public AutoItemIndexClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3F4DF0 Offset: 0x3F39F0 VA: 0x103F4DF0
internal void RunIndexedAction() {
    if (!module.HasItem(index))
    {
        Service.GetInstance().useItem(0, 1, -1, (short)index);
    }
}
}


