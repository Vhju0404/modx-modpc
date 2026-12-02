// MathUtils — MOD X - H TEAM (ModX_Game).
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


public class MathUtils
{
// Methods

// RVA: 0x160AC0 Offset: 0x15F6C0 VA: 0x10160AC0
public static int abs(int a) {
  if (a < 1) {
    a = -a;
  }
  return a;
}

// RVA: 0x1F4990 Offset: 0x1F3590 VA: 0x101F4990
public static int min(int a, int b) {
  if (b <= a) {
    a = b;
  }
  return a;
}

// RVA: 0x1F49B0 Offset: 0x1F35B0 VA: 0x101F49B0
public static long MaxLong(long a, long b) {
    if (a <= b)
    {
        a = b;
    }
    return a;
}

// RVA: 0x1F49A0 Offset: 0x1F35A0 VA: 0x101F49A0
public static int max(int a, int b) {
  if (a <= b) {
    a = b;
  }
  return a;
}

// RVA: 0x1F49D0 Offset: 0x1F35D0 VA: 0x101F49D0
public static int pow(int a, int b) {
    int num1;
    int num2;
  num2 = 0;
  num1 = 1;
  if (0 < b) {
    do {
      num2 = num2 + 1;
      num1 = num1 * a;
    } while (num2 < b);
  }
  return num1;
}
}


