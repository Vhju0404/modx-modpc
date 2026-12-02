//  — MOD X - H TEAM (Assembly-CSharp).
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


public struct AutoMapState
{
// Fields
public int mapId; // 0x0
public bool itemUsed; // 0x4

// Methods

// RVA: 0x3F4690 Offset: 0x3F3290 VA: 0x103F4690
public AutoMapState(int id, bool used) {
    mapId = id;
    itemUsed = used;
}

// RVA: 0x3F4670 Offset: 0x3F3270 VA: 0x103F4670 Slot: 2
public override int GetHashCode() {
    return (itemUsed ? 1 : 0) ^ mapId * 0x18d;
}

// RVA: 0x3F4600 Offset: 0x3F3200 VA: 0x103F4600 Slot: 0
public override bool Equals(object obj) {
    if (obj is AutoMapState)
    {
        AutoMapState other = (AutoMapState)obj;
        if (mapId == other.mapId)
        {
            return itemUsed == other.itemUsed;
        }
    }
    return false;
}
}


