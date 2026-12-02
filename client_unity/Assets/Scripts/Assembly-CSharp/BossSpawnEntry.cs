// BossSpawnEntry — MOD X - H TEAM (ModX_Game).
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


public class BossSpawnEntry : UIWidget // TypeDefIndex
{
// Fields
public string bossName; // 0x20
public string locationText; // 0x24
public int mapId; // 0x28
public DateTime spawnTime; // 0x30

// Methods

// RVA: 0x1BFEA0 Offset: 0x1BEAA0 VA: 0x101BFEA0 Slot: 7
public override void OnAction() {
    Char chr = Char.GetChar();
    if (chr != null)
    {
        chr.eProtect = null;
    }
    GameCanvas.resetBg();
    if (mapId >= 0 && TileMap.mapID != mapId && AutoMapEngine.instance != null)
    {
        ((AutoMapEngine)(object)AutoMapEngine.instance).goToMap(mapId);
    }
}

// RVA: 0x1BFFA0 Offset: 0x1BEBA0 VA: 0x101BFFA0
public int ParseInt(string a) {
    if (TileMap.stringArray_nqx == null || a == null)
    {
        return -1;
    }
    for (int i = 0; i < TileMap.stringArray_nqx.Length; i++)
    {
        if (TileMap.stringArray_nqx[i] != null && TileMap.stringArray_nqx[i].Equals(a))
        {
            return i;
        }
    }
    return -1;
}

// RVA: 0x1BF7D0 Offset: 0x1BE3D0 VA: 0x101BF7D0
public BossSpawnEntry(string a) {
    string text = (a ?? "").Replace("BOSS ", "");
    text = text.Replace(" vừa xuất hiện tại ", "|");
    text = text.Replace(" appear at ", "|");
    string[] parts = text.Split('|');
    bossName = parts.Length > 0 ? parts[0].Trim() : "";
    locationText = parts.Length > 1 ? parts[1].Trim() : "";
    mapId = ParseInt(locationText);
    spawnTime = DateTime.Now;
    height = 10;
    width = 10;
}

// RVA: 0x1BFA00 Offset: 0x1BE600 VA: 0x101BFA00 Slot: 8
public override void Draw(mGraphics a) {
    if (a == null)
    {
        return;
    }
    TimeSpan elapsed = DateTime.Now - spawnTime;
    int seconds = (int)elapsed.TotalSeconds;
    if (seconds < 0)
    {
        seconds = 0;
    }
    mFont font = mFont.tahoma_7_yellow;
    mFont clipFont = mFont.tahoma_7_grey;
    if (mapId >= 0 && TileMap.mapID == mapId)
    {
        font = mFont.tahoma_7_red;
        if (GameScr.ll_hpz != null)
        {
            for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
            {
                Char chr = (Char)GameScr.ll_hpz.Get(i);
                if (chr != null && chr.currStrLevel != null && chr.currStrLevel.Equals(bossName))
                {
                    clipFont = mFont.tahoma_7b_dark;
                    font = mFont.tahoma_7b_red;
                    break;
                }
            }
        }
    }
    string[] parts = new string[5];
    parts[0] = bossName ?? "";
    parts[1] = " - ";
    parts[2] = locationText ?? "";
    parts[3] = " - ";
    if (seconds < 60)
    {
        parts[4] = seconds.ToString() + "s";
    }
    else
    {
        parts[4] = ((int)elapsed.TotalMinutes).ToString() + "m";
    }
    string text = string.Concat(parts);
    font.drawStringBorder(a, text, x - 1, y, 1, clipFont);
    if (BossNotificationModule.upIcon != null)
    {
        a.DrawImageAtFloat(BossNotificationModule.upIcon, (float)(x + 1), (float)(y + 2), 5, GraphicsAnchors.anchorTopLeft);
    }
}
}


