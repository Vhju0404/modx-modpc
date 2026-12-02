// NeConnectClosure — MOD X - H TEAM (ModX_Game).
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
public sealed class NeConnectClosure
{
// Fields
public sbyte[] payload; // 0x8
public string host_mzr; // 0xC
public sbyte command_mzs; // 0x10

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public NeConnectClosure() {
}

// RVA: 0x29F9C0 Offset: 0x29E5C0 VA: 0x1029F9C0
internal void Run() {
  Image image = Image.FromSBytes(payload, 0, payload.Length);
  ImgByName.SetImage(host_mzr, image, command_mzs);
  return;
}
}


