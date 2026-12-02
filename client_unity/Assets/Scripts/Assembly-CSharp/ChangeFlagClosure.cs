// HkClosure147 — MOD X - H TEAM (ModX_Game).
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
public sealed class ChangeFlagClosure
{
// Fields
public int flag; // 0x8
public ConfigureStunTargetsClosure innerClosure; // 0xC

// Methods

// RVA: 0x1A2070 Offset: 0x1A0C70 VA: 0x101A2070
internal void Invoke() {
    AutoController ctrl = innerClosure.owner;
    if (!ctrl.IsAutoActive())
    {
        Char ch = Char.GetChar();
        if ((int)ch.cFlag != flag)
        {
            Service.GetInstance().sendFlag(1, (sbyte)flag);
        }
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ChangeFlagClosure() {
}
}


