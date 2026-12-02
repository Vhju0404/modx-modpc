// Class303Socks5SessionClosureA — MOD X - H TEAM (ModX_Game).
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
public sealed class LoadEffectClosure
{
// Fields
public short effectId; // 0x8
public sbyte loadMode; // 0xA
public sbyte[] sbyteArray_mzv; // 0xC
public sbyte[] sbyteArray_mzw; // 0x10

// Methods

// RVA: 0x29FA40 Offset: 0x29E640 VA: 0x1029FA40
internal void loadEffectData() {
    SpriteData num3 = Effect.GetTemplate((int)effectId);
    if (num3 == null) return;
    if (loadMode == 0) {
        num3.LoadData(sbyteArray_mzv);
    }
    else {
        num3.Load(sbyteArray_mzv, loadMode);
    }
    if (sbyteArray_mzw != null) {
        Image var4 = Image.FromSBytes(sbyteArray_mzw, 0, sbyteArray_mzw.Length);
        if (num3.image != null && num3.image != var4) {
            Image.Release(num3.image);
        }
        num3.image = var4;
    }
    return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public LoadEffectClosure() {
  return;
}
}


