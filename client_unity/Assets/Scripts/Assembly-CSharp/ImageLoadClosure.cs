// Class304Socks5SessionClosureB — MOD X - H TEAM (ModX_Game).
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
public sealed class ImageLoadClosure
{
// Fields
public int imageIndex; // 0x8
public sbyte[] sbyteArray_mzy; // 0xC

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ImageLoadClosure() {
}

// RVA: 0x29FAF0 Offset: 0x29E6F0 VA: 0x1029FAF0
internal void applyLoadedImage() {
  if (SmallImage.imgNew == null || imageIndex < 0 || imageIndex >= SmallImage.imgNew.Length || sbyteArray_mzy == null) return;
  Small num1 = SmallImage.imgNew[imageIndex];
  if (num1 == null) return;
  Image var3 = Image.FromSBytes(sbyteArray_mzy, 0, sbyteArray_mzy.Length);
  if (num1.img != null && num1.img != SmallImage.imgEmpty && num1.img != var3) {
    Image.Release(num1.img);
  }
  num1.img = var3;
  return;
}
}


