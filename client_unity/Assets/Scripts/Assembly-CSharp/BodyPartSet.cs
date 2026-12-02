// Class276PairData — MOD X - H TEAM (ModX_Game).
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


public class BodyPartSet
{
// Fields
public int ownerId; // 0x8
public int partType; // 0xC
public PartImage[] entries_mjb; // 0x10

// Methods

// RVA: 0x250020 Offset: 0x24EC20 VA: 0x10250020
public BodyPartSet(int a, int b) {
    int var1;
  ownerId = b;
  partType = a;
  if (a == 0) {
    var1 = 3;
  }
  else if (a == 1) {
    var1 = 0x11;
  }
  else if (a == 2) {
    var1 = 0xe;
  }
  else {
    if (a != 3) {
      return;
    }
    var1 = 2;
  }
  entries_mjb = new PartImage[var1];
  return;
}
}


