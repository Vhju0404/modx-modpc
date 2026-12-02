// CharNameItem — MOD X - H TEAM (ModX_Game).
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


public class CharNameItem : UIWidget // TypeDefIndex
{
// Fields
public Char charRef; // 0x20

// Methods

// RVA: 0x1C31F0 Offset: 0x1C1DF0 VA: 0x101C31F0
public CharNameItem(Char a) {
  ;
  charRef = a;
  height = mScreen.ITEM_HEIGHT;
  return;
}

// RVA: 0x1C3400 Offset: 0x1C2000 VA: 0x101C3400 Slot: 7
public override void OnAction() {
    Dictionary<int, string> dict = AutoBossModule.instance.bossNamesById;
    if (!dict.ContainsKey(charRef.cID))
    {
        dict.Add(charRef.cID, charRef.GetIdText());
    }
    else
    {
        dict.Remove(charRef.cID);
    }
}

// RVA: 0x1C3260 Offset: 0x1C1E60 VA: 0x101C3260 Slot: 8
public override void Draw(mGraphics a) {
    int cx = x;
    int cy = height / 2 + y - 6;
    a.SetGray(0x532905);
    a.DrawRect(cx, cy, 0xc, 0xc, 6);
    a.SetColor(new UnityEngine.Color(1f, 1f, 1f, 1f));
    a.DrawRect(cx + 1, cy + 1, 10, 10, 5);
    if (AutoBossModule.instance.bossNamesById.ContainsKey(charRef.cID))
    {
        a.SetGray(0x532905);
        a.DrawRect(cx + 2, cy + 2, 8, 8, 4);
    }
    mFont.tahoma_7b_dark.drawString(a, charRef.GetIdText(), cx + 0x11, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


