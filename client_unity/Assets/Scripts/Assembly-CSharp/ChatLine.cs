// ChatLine — MOD X - H TEAM (ModX_Game).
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


public class ChatLine
{
// Fields
public string text; // 0x8
private mFont font; // 0xC
public int showTime; // 0x10
public Char sender; // 0x14
public bool isSystem; // 0x18
public bool isOnline; // 0x19
public int scrollLength; // 0x1C
public int scrollOffset; // 0x20
public long startTime; // 0x28
public long endTime; // 0x30

// Methods

// RVA: 0x3CF070 Offset: 0x3CDC70 VA: 0x103CF070
public ChatLine(string a) {
    mFont var1;
  showTime = 0x46;
  var1 = mFont.tahoma_7_green2;
  font = var1;
  text = a;
  showTime = 0x14;
  return;
}
}


