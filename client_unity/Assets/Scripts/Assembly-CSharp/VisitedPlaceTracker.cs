// VisitedPlaceTracker — MOD X - H TEAM (ModX_Game).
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


public class VisitedPlaceTracker
{
// Fields
public HashSet<int> ids; // 0x8

// Methods

// RVA: 0x3F6410 Offset: 0x3F5010 VA: 0x103F6410
public VisitedPlaceTracker() {
    ids = new System.Collections.Generic.HashSet<int>();
}

// RVA: 0x3F6480 Offset: 0x3F5080 VA: 0x103F6480
public void ParseNames(string[] a) {
    ids.Clear();
    Char ch = Char.GetChar();
    ids.Add(ch.planet + 0x15);
    bool anySuffix = false;
    for (int i = 0; i < a.Length; i++)
    {
        string name = a[i];
        if (name.EndsWith(TileMap.stringArray_nqx[0]))
        {
            anySuffix = true;
            break;
        }
        if (name.EndsWith(TileMap.stringArray_nqx[7]))
        {
            anySuffix = true;
            break;
        }
        if (name.EndsWith(TileMap.stringArray_nqx[14]))
        {
            anySuffix = true;
            break;
        }
    }
    if (anySuffix == false)
    {
        return;
    }
    for (int i = 0; i < a.Length; i++)
    {
        int match = -1;
        for (int j = 0; j < TileMap.stringArray_nqx.Length; j++)
        {
            if (a[i].EndsWith(TileMap.stringArray_nqx[j]))
            {
                match = j;
                break;
            }
        }
        if (match < 0)
        {
            continue;
        }
        if (((AutoMapEngine)(object)AutoMapEngine.instance).isRecalling == false)
        {
            ids.Add(match);
        }
        else if (a[i].Contains("chỗ cũ") == false)
        {
            ids.Add(match);
        }
    }
}
}


