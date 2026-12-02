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
[Serializable]
public sealed class AutoBackgroundClosure
{
// Fields
public static readonly AutoBackgroundClosure instance = new AutoBackgroundClosure(); // 0x0
public static Action cachedAction; // 0x4

// Methods

// RVA: 0x3DC160 Offset: 0x3DAD60 VA: 0x103DC160
static AutoBackgroundClosure() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public AutoBackgroundClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3DC1C0 Offset: 0x3DADC0 VA: 0x103DC1C0
internal void ShowImageLoadError() {
  GameCanvas.ShowInfo("Lỗi Tải Hình Ảnh!");
  return;
}
}


