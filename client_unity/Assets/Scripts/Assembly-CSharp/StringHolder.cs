// StringHolder — MOD X - H TEAM (ModX_Game).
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


public class StringHolder
{
// Fields
public string value; // 0x8

// Methods

// RVA: 0x1E4690 Offset: 0x1E3290 VA: 0x101E4690
public void SetValue(string a) {
  value = a;
  return;
}

// RVA: 0x1E45F0 Offset: 0x1E31F0 VA: 0x101E45F0
public string GetValue() {
  return value;
}

// RVA: 0x1E4660 Offset: 0x1E3260 VA: 0x101E4660
public StringHolder(string a) {
  value = a;
  return;
}
}


