// StatAllocationEntry — MOD X - H TEAM (ModX_Game).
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


public class StatAllocationEntry
{
// Fields
public int statType; // 0x8
public int amount; // 0xC
public string text; // 0x10

// Methods

// RVA: 0x1872E0 Offset: 0x185EE0 VA: 0x101872E0
public StatAllocationEntry(int a, int b) {
    string var1;
    string var2;
  statType = b;
  amount = a;
  var1 = b.ToString();
  text = var1;
  if (a == 0) {
    var1 = text;
    var2 = "hp";
  }
  else if (a == 1) {
    var1 = text;
    var2 = "mp";
  }
  else if (a == 2) {
    var1 = text;
    var2 = "sd";
  }
  else if (a == 3) {
    var1 = text;
    var2 = "def";
  }
  else {
    if (a != 4) {
      return;
    }
    var1 = text;
    var2 = "cm";
  }
  var1 = string.Concat(var1, var2);
  text = var1;
  return;
}
}


