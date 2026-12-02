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
public sealed class AutoItemPairClosure
{
// Fields
public AutoItemModule module; // 0x8
public int itemId; // 0xC
public int count; // 0x10

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public AutoItemPairClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3F4E40 Offset: 0x3F3A40 VA: 0x103F4E40
internal void RunPairAction() {
    if (module.GetItemCount(itemId) > count)
    {
        ((Service)(object)Service.GetInstance()).useItem(0, 1, -1, (short)itemId);
        return;
    }
    ((DelayTimerManager)(object)DelayTimerManager.instance).StopTimer(string.Concat(AutoItemModule.moduleName, itemId.ToString()));
}
}


