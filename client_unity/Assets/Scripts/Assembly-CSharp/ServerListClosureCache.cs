// ServerListClosureCache — MOD X - H TEAM (ModX_Game).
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
public sealed class ServerListClosureCache
{
// Fields
public static readonly ServerListClosureCache instance = new ServerListClosureCache(); // 0x0
public static ActionChat chatHandler; // 0x4
public static ThreadStart threadStart; // 0x8

// Methods

// RVA: 0x25F390 Offset: 0x25DF90 VA: 0x1025F390
static ServerListClosureCache() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ServerListClosureCache() {
}

// RVA: 0x25F3F0 Offset: 0x25DFF0 VA: 0x1025F3F0
internal void OnChat(string a) {
  if (a != null) {
    ServerListScreen.SetStatusText(a);
    return;
  }
  return;
}

// RVA: 0x25F460 Offset: 0x25E060 VA: 0x1025F460
internal void RunWorker() {
    if (AutoController.instance != null)
    {
        ((AutoController)(object)AutoController.instance).CheckKeyThread();
    }
}
}


