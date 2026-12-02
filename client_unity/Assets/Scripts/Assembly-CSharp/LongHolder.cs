// LongHolder — MOD X - H TEAM (ModX_Game).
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


public class LongHolder
{
// Fields
public long value; // 0x8

// Methods

// RVA: 0x1E4630 Offset: 0x1E3230 VA: 0x101E4630
public void SetValue(long a) {
    value = a;
}

// RVA: 0x1E4650 Offset: 0x1E3250 VA: 0x101E4650
public long GetValue() {
  return value;
}

// RVA: 0x1E4600 Offset: 0x1E3200 VA: 0x101E4600
public LongHolder(long a) {
    value = a;
}
}


