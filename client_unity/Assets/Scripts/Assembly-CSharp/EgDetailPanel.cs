// EgDetailPanel — MOD X - H TEAM (ModX_Game).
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


public class EgDetailPanel : UIWidget // TypeDefIndex
{
// Fields
public ItemTemplate source; // 0x20

// Methods

// RVA: 0x1DDEF0 Offset: 0x1DCAF0 VA: 0x101DDEF0
public EgDetailPanel(ItemTemplate a) {
  source = a;
  height = mScreen.ITEM_HEIGHT + 10;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1DDF60 Offset: 0x1DCB60 VA: 0x101DDF60 Slot: 8
public override void Draw(mGraphics a) {
    if (0 < source.iconID)
    {
        if (source.iconID < SmallImage.imgNew.Length)
        {
            SmallImage.PaintPart(a, source.iconID, x + 10, height / 2 + y, 0, 3);
        }
    }
    string text = string.Concat(new string[]
    {
        source.id.ToString(),
        ": (",
        source.type.ToString(),
        ") ",
        source.name
    });
    mFont.tahoma_7b_dark.drawString(a, text, x + 0x23, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


