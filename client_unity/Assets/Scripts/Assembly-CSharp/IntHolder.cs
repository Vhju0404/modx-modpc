// IntHolder — MOD X - H TEAM (ModX_Game).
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


public class IntHolder
{
// Fields
public int value; // 0x8

// Methods

// RVA: 0x1E45F0 Offset: 0x1E31F0 VA: 0x101E45F0
public int GetValue() {
  return value;
}

// RVA: 0x1E3120 Offset: 0x1E1D20 VA: 0x101E3120
public void SetValue(int a) {
  value = a;
  return;
}

// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public IntHolder(int a) {
  value = a;
  return;
}
}


