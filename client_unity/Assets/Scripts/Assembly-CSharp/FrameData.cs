// FrameData — MOD X - H TEAM (ModX_Game).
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


public class FrameData
{
// Fields
public int arrowId; // 0x8
public int life; // 0xC
public int ax; // 0x10
public int ay; // 0x14
public int axTo; // 0x18
public int ayTo; // 0x1C
public int avx; // 0x20
public int avy; // 0x24
public int adx; // 0x28
public int ady; // 0x2C
public Char charRef; // 0x30
public int[] frameTable = new int[3]; // 0x34
public static sbyte[] sbyteArray_exa; // 0x0
public static int[] intArray_exb; // 0x4
public static int[] intArray_exc; // 0x8

// Methods

// RVA: 0x17FB30 Offset: 0x17E730 VA: 0x1017FB30
public FrameData() {
  return;
}

// RVA: 0x17FA20 Offset: 0x17E620 VA: 0x1017FA20
static FrameData() {
    sbyteArray_exa = new sbyte[] { 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0 };
    intArray_exb = new int[] { 0, 15, 37, 52, 75, 105, 127, 142, 165, 195, 217, 232, 255, 285, 307, 322, 345, 370 };
    intArray_exc = new int[] { 0, 0, 0, 7, 6, 6, 6, 2, 2, 3, 3, 4, 5, 5, 5, 1 };
}
}


