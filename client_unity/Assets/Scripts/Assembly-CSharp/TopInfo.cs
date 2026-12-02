// Class335DataRecord — MOD X - H TEAM (ModX_Game).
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


public class TopInfo
{
// Fields
public int headID; // 0x8
public int headICON; // 0xC
public short body; // 0x10
public short leg; // 0x12
public string name; // 0x14
public string info; // 0x18
public int pId; // 0x1C
public int rank; // 0x20
public string info2; // 0x24

// Methods

// RVA: 0x25F4B0 Offset: 0x25E0B0 VA: 0x1025F4B0
public TopInfo() {
    int uStack00000008;
  headICON = unchecked((int)0xffffffff);
  uStack00000008 = 0;
  return;
}
}


