// CaptionStep — MOD X - H TEAM (ModX_Game).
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


public class CaptionStep : SmallSave // TypeDefIndex
{
// Fields
public string[] texts; // 0x10

// Methods

// RVA: 0x3F5CD0 Offset: 0x3F48D0 VA: 0x103F5CD0 Slot: 5
public override bool IsComplete() {
    return ((AutoMapEngine)(object)AutoMapEngine.instance).labels != null;
}

// RVA: 0x3F5980 Offset: 0x3F4580 VA: 0x103F5980 Slot: 4
public override void Next() {
    Npc npc = GameScr.GetFont((short)id);
    AutoMapEngine engine = (AutoMapEngine)(object)AutoMapEngine.instance;
    if (npc == null)
    {
        engine.steps = null;
        return;
    }
    int jitter = Res.random_Am(-5, 5);
    int result = engine.findLandingY(npc.cx, npc.cy - 10);
    engine.teleportTo(npc.cx + jitter, result);
    if (engine.labels == null)
    {
        ((Service)(object)Service.GetInstance()).requestMapSelect(id);
        return;
    }
    int found = -1;
    for (int i = engine.labels.Length - 1; i >= 0; i--)
    {
        if (Array.IndexOf(texts, FormatText(engine.labels[i])) >= 0)
        {
            found = i;
            break;
        }
    }
    engine.labels = null;
    if (found > -1)
    {
        ((Service)(object)Service.GetInstance()).confirmMenu((short)id, (sbyte)found);
    }
}

// RVA: 0x3F5C10 Offset: 0x3F4810 VA: 0x103F5C10
public CaptionStep(int a, int b, string[] texts) {
  state = a;
  id = b;
  string[] arr = new string[texts.Length];
  this.texts = arr;
  for (int i = 0; i < texts.Length; i++) arr[i] = FormatText(texts[i]);
}

// RVA: 0x3F5D20 Offset: 0x3F4920 VA: 0x103F5D20
public string FormatText(string a) {
    char[] chars = new char[a.Length];
    int count = 0;
    for (int i = 0; i < a.Length; i++)
    {
        char c = a[i];
        if (c != '\n' && c != '\r' && c != '\b' && c != ' ')
        {
            chars[count] = char.ToLowerInvariant(c);
            count = count + 1;
        }
    }
    return new string(chars, 0, count);
}
}


