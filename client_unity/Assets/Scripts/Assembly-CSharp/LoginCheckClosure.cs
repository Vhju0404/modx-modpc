// Closure22 — MOD X - H TEAM (ModX_Game).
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
public sealed class LoginCheckClosure
{
// Fields
public static readonly LoginCheckClosure br_c___9 = new LoginCheckClosure(); // 0x0
public static Action Action___9__26_0; // 0x4

// Methods

// RVA: 0x34D1A0 Offset: 0x34BDA0 VA: 0x1034D1A0
static LoginCheckClosure() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public LoginCheckClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x34D200 Offset: 0x34BE00 VA: 0x1034D200
internal void InvokeAction() {
    if (AutoController.instance != null)
    {
        ((AutoController)(object)AutoController.instance).CheckLoginThread();
    }
}
}


