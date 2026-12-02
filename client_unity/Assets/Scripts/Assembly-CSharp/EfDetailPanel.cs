// EfDetailPanel — MOD X - H TEAM (ModX_Game).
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


public class EfDetailPanel : UIWidget // TypeDefIndex
{
// Fields
public ItemOptionTemplate source; // 0x20

// Methods

// RVA: 0x1DE1A0 Offset: 0x1DCDA0 VA: 0x101DE1A0
public EfDetailPanel(ItemOptionTemplate a) {
  source = a;
  height = mScreen.ITEM_HEIGHT;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1DE210 Offset: 0x1DCE10 VA: 0x101DE210 Slot: 8
public override void Draw(mGraphics a) {
    string text = string.Concat(source.id.ToString(), ". ", source.name);
    mFont.tahoma_7b_dark.drawString(a, text, x + 5, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


