// Class281Record — MOD X - H TEAM (ModX_Game).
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


public class PlayerData
{
// Fields
public int id_mkr; // 0x8
public string name_mks; // 0xC
public short headId; // 0x10
public short bodyId; // 0x12
public short legId; // 0x14
public long value_mkw; // 0x18

// Methods

// RVA: 0x251970 Offset: 0x250570 VA: 0x10251970
public PlayerData(int a, string b, short c, short d, short e, long f) {
    id_mkr = a;
    name_mks = b;
    headId = c;
    bodyId = d;
    legId = e;
    value_mkw = f;
}
}


