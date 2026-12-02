// LwDetailPanel — MOD X - H TEAM (ModX_Game).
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


public class LwDetailPanel : UIWidget // TypeDefIndex
{
// Fields
public BodyPartSet source; // 0x20
public int entityId; // 0x24

// Methods

// RVA: 0x1DE2F0 Offset: 0x1DCEF0 VA: 0x101DE2F0
public LwDetailPanel(BodyPartSet a) {
    try {
        source = a;
        height = mScreen.ITEM_HEIGHT + 10;
        PartImage[] entries = a.entries_mjb;
        for (int i = 0; i < entries.Length; i++) {
            PartImage e = entries[i];
            if (e != null && 0 < e.id) {
                entityId = (int)((uint)e.id);
                return;
            }
        }
    } catch { }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1DE420 Offset: 0x1DD020 VA: 0x101DE420 Slot: 8
public override void Draw(mGraphics a) {
    if (0 < entityId)
    {
        if (entityId < SmallImage.imgNew.Length)
        {
            SmallImage.PaintPart(a, entityId, x + 10, height / 2 + y, 0, 3);
        }
    }
    string text = string.Concat("(", source.partType.ToString(), ") ID: ", source.ownerId.ToString());
    mFont.tahoma_7b_dark.drawString(a, text, x + 0x23, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


