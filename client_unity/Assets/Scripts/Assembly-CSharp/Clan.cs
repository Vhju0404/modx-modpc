// Clan — MOD X - H TEAM (ModX_Game).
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


public class Clan
{
// Fields
public int ID; // 0x8
public int imgID; // 0xC
public string name; // 0x10
public string slogan; // 0x14
public int date; // 0x18
public string powerPoint; // 0x1C
public int currMember; // 0x20
public int maxMember; // 0x24
public int leaderID; // 0x28
public string text_gcv; // 0x2C
public int level; // 0x30
public int clanPoint; // 0x34

// Methods

// RVA: 0x34D130 Offset: 0x34BD30 VA: 0x1034D130
public Clan() {
    string var1;
  var1 = string.Empty;
  name = var1;
  var1 = string.Empty;
  slogan = var1;
  maxMember = 0x32;
  return;
}
}


