// Class035Template — MOD X - H TEAM (ModX_Game).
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


public class TimedEffectTemplate
{
// Fields
public static ByteEntry[] cqArray_gxj; // 0x0
public static sbyte kind; // 0x4
public int value; // 0x8
public int durationSec; // 0xC
public short level; // 0x10
public ByteEntry cq_gxp; // 0x14

// Methods

// RVA: 0x375950 Offset: 0x374550 VA: 0x10375950
public TimedEffectTemplate(short a, int b, int c, short d) {
    ByteEntry var2;
  // IL2CPP (VA 0x10375950, batch 11 F7): binary THROWS on null cqArray_gxj / out-of-range index;
  // src silently returned, leaving a zeroed template. Direct array access throws both.
  var2 = TimedEffectTemplate.cqArray_gxj[a];
  cq_gxp = var2;
  value = b;
  durationSec = c / 1000;
  level = d;
  return;
}

// RVA: 0x375920 Offset: 0x374520 VA: 0x10375920
static TimedEffectTemplate() {
  // IL2CPP cctor (0x10375920, batch 11 F7): static `kind` (sbyte at +0x4) = 1
  kind = 1;
}
}


