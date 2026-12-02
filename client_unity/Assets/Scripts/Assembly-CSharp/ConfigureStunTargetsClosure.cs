// HkClosure146 — MOD X - H TEAM (ModX_Game).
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
public sealed class ConfigureStunTargetsClosure
{
// Fields
public AutoController owner; // 0x8
public object object_jks; // 0xC

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ConfigureStunTargetsClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x1A1FD0 Offset: 0x1A0BD0 VA: 0x101A1FD0
internal void Invoke() {
    ((AutoController)(object)owner).ConfigureStunTargets((int)object_jks);
}

// RVA: 0x1A2040 Offset: 0x1A0C40 VA: 0x101A2040
internal void InvokeSecond() {
    ((AutoController)(object)owner).ScanBookItems();
}
}


