// Class329TemplateRecord — MOD X - H TEAM (ModX_Game).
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


public class InfoTemplate
{
// Fields
public int type; // 0x8
public int index; // 0xC
public short[] shortArray_nmo; // 0x10
public short id; // 0x14
public string[] stringArray_nmq; // 0x18
public string[] stringArray_nmr; // 0x1C
public string[] stringArray_nms; // 0x20
public string[] stringArray_nmt; // 0x24
public short iconId; // 0x28

// Methods

// RVA: 0x346010 Offset: 0x344C10 VA: 0x10346010
public InfoTemplate(short a, sbyte b, string c, string d, string[] e, short[] f, short g, string[] h) {
    string[] var2;
  id = a;
  type = (int)b;
  // IL2CPP (VA 0x10346010, batch 11 F15): binary THROWS on null font (jz 0x10346139 -> NRE);
  // src silently returned, leaving stringArray_nmq/nmr null and e/f/g/h unassigned.
  // Typed dereferences throw NullReferenceException, as in the binary.
  mFont font1 = mFont.tahoma_7b_green2;
  var2 = font1.WrapText(c, Panel.WIDTH_PANEL + -0x14);
  stringArray_nmq = var2;
  mFont font2 = mFont.tahoma_7;
  var2 = font2.WrapText(d, Panel.WIDTH_PANEL + -0x14);
  stringArray_nmr = var2;
  stringArray_nms = e;
  shortArray_nmo = f;
  iconId = g;
  stringArray_nmt = h;
  return;
}
}


