// NeSendClosure — MOD X - H TEAM (ModX_Game).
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
public sealed class NeSendClosure
{
// Fields
public int length_mzo; // 0x8
public sbyte[] payload; // 0xC

// Methods

// RVA: 0x29F930 Offset: 0x29E530 VA: 0x1029F930
internal void Run() {
  if (SmallImage.imgNew == null || length_mzo < 0 || length_mzo >= SmallImage.imgNew.Length || payload == null) return;
  Small num1 = SmallImage.imgNew[length_mzo];
  if (num1 == null) return;
  Image var3 = Image.FromSBytes(payload, 0, payload.Length);
  if (num1.img != null && num1.img != SmallImage.imgEmpty && num1.img != var3) {
    Image.Release(num1.img);
  }
  num1.img = var3;
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public NeSendClosure() {
  return;
}
}


