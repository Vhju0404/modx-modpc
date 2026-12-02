// Class306Socks5SessionClosureD — MOD X - H TEAM (ModX_Game).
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
public sealed class SpriteDataLoadClosure
{
// Fields
public SpriteData ci_nac; // 0x8
public sbyte loadMode; // 0xC
public sbyte[] sbyteArray_nae; // 0x10
public sbyte[] sbyteArray_naf; // 0x14

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public SpriteDataLoadClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x29FC00 Offset: 0x29E800 VA: 0x1029FC00
internal void loadSpriteData() {
  if (ci_nac == null) return;
  if (loadMode == '\0') {
    ci_nac.LoadData(sbyteArray_nae);
  }
  else {
    ci_nac.Load(sbyteArray_nae, (sbyte)(loadMode));
  }
  if (sbyteArray_naf != null) {
    Image var4 = Image.FromSBytes(sbyteArray_naf, 0, sbyteArray_naf.Length);
    if (ci_nac.image != null && ci_nac.image != var4) {
      Image.Release(ci_nac.image);
    }
    ci_nac.image = var4;
  }
  return;
}
}


