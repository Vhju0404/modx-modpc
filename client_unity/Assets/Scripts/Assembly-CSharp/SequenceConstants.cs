// SequenceConstants — MOD X - H TEAM (ModX_Game).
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


public class SequenceConstants
{
// Fields
public static int id1 = 1; // 0x0
public static int id2 = 2; // 0x4
public static int id3 = 3; // 0x8
public static int id4 = 4; // 0xC
public static int id5 = 5; // 0x10
public static int id6 = 6; // 0x14
public static int id7 = 7; // 0x18
public static int id8 = 8; // 0x1C
public static int id9 = 9; // 0x20
public static int id10 = 10; // 0x24
public static int id11 = 11; // 0x28
public static int id12 = 12; // 0x2C
public static int id13 = 13; // 0x30
public static int id14 = 14; // 0x34
public static int id15 = 15; // 0x38
public static int id16 = 16; // 0x3C
public static int id17 = 17; // 0x40
public static int id18 = 18; // 0x44
public static int id19 = 19; // 0x48
public static int id20 = 20; // 0x4C

// Methods

// RVA: 0x1E8250 Offset: 0x1E6E50 VA: 0x101E8250
static SequenceConstants() { }

// RVA: 0x1E83A0 Offset: 0x1E6FA0 VA: 0x101E83A0
public static void Setup() {
  if (Main.isPC != false) {
    SequenceConstants.id12 = 0xf;
    SequenceConstants.id13 = 0x10;
    SequenceConstants.id14 = 0x11;
    SequenceConstants.id15 = 0x12;
  }
  return;
}
}


