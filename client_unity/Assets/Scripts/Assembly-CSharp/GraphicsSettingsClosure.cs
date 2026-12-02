// GraphicsSettingsClosure — MOD X - H TEAM (ModX_Game).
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
public sealed class GraphicsSettingsClosure
{
// Fields
public static readonly GraphicsSettingsClosure instance = new GraphicsSettingsClosure(); // 0x0
public static Func<SkillTemplate, bool> cachedPredicate; // 0x4
public static Func<SkillTemplate, sbyte> cachedSelector; // 0x8

// Methods

// RVA: 0x3DC0A0 Offset: 0x3DACA0 VA: 0x103DC0A0
static GraphicsSettingsClosure() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public GraphicsSettingsClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3DC250 Offset: 0x3DAE50 VA: 0x103DC250
internal bool MatchesEntry(SkillTemplate a) {
  if (a == null) {
    return false;
  }
  if (a.type == '\x0f') {
    return false;
  }
  return a.type != '\x10';
}

// RVA: 0x3DC280 Offset: 0x3DAE80 VA: 0x103DC280
internal sbyte GetEntryKey(SkillTemplate a) {
    return a != null ? a.type : (sbyte)0;
}
}


