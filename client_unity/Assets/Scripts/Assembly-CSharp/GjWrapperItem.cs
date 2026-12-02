// GjWrapperItem — MOD X - H TEAM (ModX_Game).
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


public class GjWrapperItem : UIWidget // TypeDefIndex
{
// Fields
private PickupLogEntry wrappedData; // 0x20

// Methods

// RVA: 0x1C1550 Offset: 0x1C0150 VA: 0x101C1550
public GjWrapperItem(PickupLogEntry a) {
  ;
  wrappedData = a;
  height = mScreen.ITEM_HEIGHT;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1C15C0 Offset: 0x1C01C0 VA: 0x101C15C0 Slot: 8
public override void Draw(mGraphics a) {
  mFont.tahoma_7b_dark.drawString(a, wrappedData.FormatEntry(), x, y + 3, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


