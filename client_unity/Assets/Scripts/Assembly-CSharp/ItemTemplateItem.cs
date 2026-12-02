// ItemTemplateItem — MOD X - H TEAM (ModX_Game).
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


public class ItemTemplateItem : UIWidget // TypeDefIndex
{
// Fields
public ItemTemplate itemTemplate; // 0x20

// Methods

// RVA: 0x1C1280 Offset: 0x1BFE80 VA: 0x101C1280
public ItemTemplateItem(ItemTemplate a) {
  ;
  itemTemplate = a;
  height = mScreen.ITEM_HEIGHT + 10;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1C12F0 Offset: 0x1BFEF0 VA: 0x101C12F0 Slot: 8
public override void Draw(mGraphics a) {
    if (0 < itemTemplate.iconID)
    {
        if (itemTemplate.iconID < SmallImage.imgNew.Length)
        {
            SmallImage.PaintPart(a, itemTemplate.iconID, x + 10, height / 2 + y, 0, 3);
        }
    }
    string text = string.Concat(new string[]
    {
        "(",
        itemTemplate.type.ToString(),
        ") ",
        itemTemplate.name,
        ": ",
        itemTemplate.part.ToString()
    });
    mFont.tahoma_7b_dark.drawString(a, text, x + 0x23, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


