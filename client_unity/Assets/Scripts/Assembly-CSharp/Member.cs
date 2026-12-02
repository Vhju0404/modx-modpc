// Member — MOD X - H TEAM (ModX_Game).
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


public class Member
{
// Fields
public int ID; // 0x8
public short head; // 0xC
public short headICON; // 0xE
public short leg; // 0x10
public short body; // 0x12
public string name; // 0x14
public sbyte role; // 0x18
public string powerPoint; // 0x1C
public int donate; // 0x20
public int receive_donate; // 0x24
public int curClanPoint; // 0x28
public int clanPoint; // 0x2C
public int lastRequest; // 0x30
public string joinTime; // 0x34

// Methods

// RVA: 0x1F0430 Offset: 0x1EF030 VA: 0x101F0430
public static string getRole(int a) {
  if (a == 0) {
    return mResources.clan_leader;
  }
  if (a == 1) {
    return mResources.clan_coleader;
  }
  if (a != 2) {
    return string.Empty;
  }
  return mResources.member;
}

// RVA: 0x1F0410 Offset: 0x1EF010 VA: 0x101F0410
public Member() {
    headICON = -1;
}
}


