// Class305Socks5SessionClosureC — MOD X - H TEAM (ModX_Game).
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
public sealed class ImageDownloadClosure
{
// Fields
public string imageName; // 0x8
public sbyte[] sbyteArray_naa; // 0xC
public sbyte imageKind; // 0x10

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ImageDownloadClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x29FB80 Offset: 0x29E780 VA: 0x1029FB80
internal void setImageFromBytes() {
  if (sbyteArray_naa == null) return;
  Image image = Image.FromSBytes(sbyteArray_naa, 0, sbyteArray_naa.Length);
  ImgByName.SetImage(imageName, image, imageKind);
  return;
}
}


