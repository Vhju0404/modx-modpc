// HkClosure141 — MOD X - H TEAM (ModX_Game).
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
public sealed class GuardLoopClosure
{
// Fields
public int guardMode; // 0x8
public HkCommandClosure commandClosure; // 0xC

// Methods

// RVA: 0x1A1BF0 Offset: 0x1A07F0 VA: 0x101A1BF0
internal void Invoke() {
    AutoController ctrl = commandClosure != null ? commandClosure.owner : null;
    if (ctrl != null && MainThreadDispatcher.instance != null)
    {
        int mode = guardMode;
        MainThreadDispatcher.instance.Enqueue(delegate { ctrl.StartUseSkillSlot(mode); });
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public GuardLoopClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


