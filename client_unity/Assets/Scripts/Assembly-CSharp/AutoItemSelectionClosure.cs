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
public sealed class AutoItemSelectionClosure
{
// Fields
public AutoItemModule module; // 0x8
public HashSet<int> itemIds; // 0xC
public Action continuation; // 0x10

// Methods

// RVA: 0x3F4CB0 Offset: 0x3F38B0 VA: 0x103F4CB0
internal void OnUseItemsDone() {
    foreach (int id in itemIds)
    {
        module.AddItem(id, 1000);
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public AutoItemSelectionClosure() {
}

// RVA: 0x3F4BA0 Offset: 0x3F37A0 VA: 0x103F4BA0
internal void RunUseItems() {
    if (GameCanvas.currentScreen is GameScr)
    {
        if (continuation == null)
        {
            continuation = OnUseItemsDone;
        }
        MainThreadDispatcher.instance.Enqueue(continuation);
    }
}
}


