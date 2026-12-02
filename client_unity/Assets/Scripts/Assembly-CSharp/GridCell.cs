// Class285GridData — MOD X - H TEAM (ModX_Game).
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


public class GridCell
{
// Fields
public int x; // 0x8
public int y; // 0xC
public int layer; // 0x10
public int tileType; // 0x14
public int tileId; // 0x18
public int frameId; // 0x1C
public int objectId; // 0x20
public int state; // 0x24
public int flags; // 0x28
public MovePointTarget ref_mpg; // 0x2C
public short width; // 0x30
public short height; // 0x32
public short depth; // 0x34

// Methods

// RVA: 0x205420 Offset: 0x204020 VA: 0x10205420
public GridCell(int a, int b) {
  x = a;
  y = b;
  return;
}

// RVA: 0x2542C0 Offset: 0x252EC0 VA: 0x102542C0
public GridCell() {
  x = 0;
  y = 0;
  return;
}
}


