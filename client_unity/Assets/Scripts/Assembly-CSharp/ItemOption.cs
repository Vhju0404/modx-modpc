// ItemOption — MOD X - H TEAM (ModX_Game).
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


public class ItemOption
{
// Fields
public int param; // 0x8
public sbyte active; // 0xC
public sbyte activeCard; // 0xD
public ItemOptionTemplate optionTemplate; // 0x10

// Methods

// RVA: 0x3D39B0 Offset: 0x3D25B0 VA: 0x103D39B0
public ItemOption(int a, int b) {
  if (a == 0x16) {
    a = 6;
  }
  else {
    if (a != 0x17) goto LAB_103d3a03;
    a = 7;
  }
  b = b * 1000;
    LAB_103d3a03:
  param = b;
  // IL2CPP (VA 0x103D39B0): binary THROWS on null getNpcTask() / null
  // iOptionTemplates / out-of-range index. The guard lives in Controller.ParseResult
  // (round 18 scope B), which drops out-of-range options before calling this ctor.
  optionTemplate = GameScr.getNpcTask().iOptionTemplates[a];
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ItemOption() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3D3A60 Offset: 0x3D2660 VA: 0x103D3A60
public string getOptionString() {
    if (optionTemplate == null)
    {
        return string.Empty;
    }
    if (param < 10000)
    {
        return Res.replace(optionTemplate.name, "#", string.Concat(param.ToString(), string.Empty));
    }
    return Res.replace(optionTemplate.name, "#", NinjaUtil.getDate2(param));
}

// RVA: 0x3D3B40 Offset: 0x3D2740 VA: 0x103D3B40
public string getOptionName() {
    if (optionTemplate == null)
    {
        return string.Empty;
    }
    return Res.replace(optionTemplate.name, "$", string.Empty);
}
}


