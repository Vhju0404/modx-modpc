// ItemTemplate — MOD X - H TEAM (ModX_Game).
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


public class ItemTemplate
{
// Fields
public short id; // 0x8
public sbyte type; // 0xA
public sbyte gender; // 0xB
public string name; // 0xC
public string[] stringArray_isu; // 0x10
public string description; // 0x14
public sbyte level; // 0x18
public short iconID; // 0x1A
public short part; // 0x1C
public bool isUpToUp; // 0x1E
public int w; // 0x20
public int h; // 0x24
public int strRequire; // 0x28
public BoolHolder flag_itf; // 0x2C

// Methods

// RVA: 0x3D3BC0 Offset: 0x3D27C0 VA: 0x103D3BC0
public ItemTemplate(short a, sbyte b, sbyte c, string d, string e, sbyte f, int g, short h_arg, short i, bool j) {
  id = a;
  type = b;
  gender = c;
  name = d;
  name = Res.changeString(name);
  description = e;
  description = Res.changeString(description);
  level = f;
  strRequire = g;
  iconID = h_arg;
  part = i;
  isUpToUp = j;
  return;
}
}


