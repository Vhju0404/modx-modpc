// GameRandom — MOD X - H TEAM (ModX_Game).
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
using Random = System.Random;


public class MyRandom
{
// Fields
public Random r; // 0x8

// Methods

// RVA: 0x2105D0 Offset: 0x20F1D0 VA: 0x102105D0
public int nextInt(int a) {
    if (a <= 0) return 0;
    return r.Next(a);
}

// RVA: 0x210600 Offset: 0x20F200 VA: 0x10210600
public int NextRange(int a, int b) {
    if (a >= b) return a;
    return r.Next(a, b);
}

// RVA: 0x210540 Offset: 0x20F140 VA: 0x10210540
public MyRandom() {
    r = new Random();
}

// RVA: 0x2105A0 Offset: 0x20F1A0 VA: 0x102105A0
public int NextInt() {
    return r.Next();
}
}


