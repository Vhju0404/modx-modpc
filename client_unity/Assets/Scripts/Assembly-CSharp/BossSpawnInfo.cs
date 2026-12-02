// BossSpawnInfo — MOD X - H TEAM (ModX_Game).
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


public class BossSpawnInfo
{
// Fields
private string bossName; // 0x8
private string mapName; // 0xC
public Nullable<DateTime> spawnTime; // 0x10
private Nullable<DateTime> deathTime; // 0x20
private string statusText; // 0x30
public int mapIndex = -1; // 0x34
public long timestamp; // 0x38

// Methods

// RVA: 0x3E0390 Offset: 0x3DEF90 VA: 0x103E0390
public BossSpawnInfo(string a, string b, string c, Nullable<DateTime> d, Nullable<DateTime> e) {
    bossName = a;
    mapName = b;
    statusText = c;
    spawnTime = d;
    deathTime = e;
    mapIndex = ParseDuration(b);
    timestamp = TimeUtils.GetCurrentTimeMillis();
}

// RVA: 0x3E0C00 Offset: 0x3DF800 VA: 0x103E0C00
public string GetStatusText() {
    if (statusText != null)
    {
        if (statusText != "")
        {
            return statusText;
        }
    }
    return "Chưa có thông tin";
}

// RVA: 0x3E0570 Offset: 0x3DF170 VA: 0x103E0570
public string GetNameText() {
    if (spawnTime.HasValue)
    {
        DateTime now = DateTime.Now;
        TimeSpan span = now - spawnTime.Value;
        int totalSeconds = (int)span.TotalSeconds;
        if (totalSeconds < 0)
        {
            totalSeconds = 0;
        }
        string[] parts = new string[6];
        parts[0] = spawnTime.Value.ToString("HH");
        parts[1] = "h:";
        parts[2] = spawnTime.Value.ToString("mm");
        parts[3] = " (";
        string last;
        if (totalSeconds < 60)
        {
            last = totalSeconds.ToString() + "s";
        }
        else
        {
            last = ((int)span.TotalMinutes).ToString() + "m";
        }
        parts[4] = last;
        parts[5] = " trước)";
        return string.Concat(parts);
    }
    return "Chưa có thông tin";
}

// RVA: 0x3E04B0 Offset: 0x3DF0B0 VA: 0x103E04B0
public int ParseDuration(string a) {
    if (TileMap.stringArray_nqx == null || a == null)
    {
        return -1;
    }
    for (int i = 0; i < TileMap.stringArray_nqx.Length; i++)
    {
        string elem = TileMap.stringArray_nqx[i];
        if (elem != null && elem.Equals(a))
        {
            return i;
        }
    }
    return -1;
}

// RVA: 0x1E45F0 Offset: 0x1E31F0 VA: 0x101E45F0
public string GetZoneText() {
  return bossName;
}

// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0
public string GetMapText() {
  return mapName;
}

// RVA: 0x3E0870 Offset: 0x3DF470 VA: 0x103E0870
public string GetTimeAgoText() {
    if (mapName != null)
    {
        if (mapName != "")
        {
            return mapName;
        }
    }
    return "Chưa có thông tin";
}

// RVA: 0x3E0900 Offset: 0x3DF500 VA: 0x103E0900
public string GetCountdownText() {
    if (deathTime.HasValue)
    {
        DateTime now = DateTime.Now;
        TimeSpan span = now - deathTime.Value;
        int totalSeconds = (int)span.TotalSeconds;
        if (totalSeconds < 0)
        {
            totalSeconds = 0;
        }
        string[] parts = new string[6];
        parts[0] = deathTime.Value.ToString("HH");
        parts[1] = "h:";
        parts[2] = deathTime.Value.ToString("mm");
        parts[3] = " (";
        string last;
        if (totalSeconds < 60)
        {
            last = totalSeconds.ToString() + "s";
        }
        else
        {
            last = ((int)span.TotalMinutes).ToString() + "m";
        }
        parts[4] = last;
        parts[5] = " trước)";
        return string.Concat(parts);
    }
    return "Chưa có thông tin";
}

// RVA: 0x3E02F0 Offset: 0x3DEEF0 VA: 0x103E02F0
public void Update(string name, string player) {
    bossName = name;
    statusText = player;
    deathTime = DateTime.Now;
}
}


