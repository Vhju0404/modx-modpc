// SimpleValueItem — MOD X - H TEAM (ModX_Game).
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


public class SimpleValueItem : UIWidget // TypeDefIndex
{
// Fields
public string label; // 0x20
public int value; // 0x24

// Methods

// RVA: 0x1C24D0 Offset: 0x1C10D0 VA: 0x101C24D0
public SimpleValueItem(string a, int b) {
  ;
  label = a;
  height = mScreen.ITEM_HEIGHT;
  value = b;
  return;
}

// RVA: 0x1C26A0 Offset: 0x1C12A0 VA: 0x101C26A0 Slot: 7
public override void OnAction() {
  AutoDailyTaskModule.instance.currentMapId = value;
}

// RVA: 0x1C2540 Offset: 0x1C1140 VA: 0x101C2540 Slot: 8
public override void Draw(mGraphics a) {
    int drawY = height / 2 + y - 6;
    a.SetGray(0x532905);
    a.DrawRect(x, drawY, 12, 12, 6);
    a.SetColor(new Color(1f, 1f, 1f, 1f));
    a.DrawRect(x + 1, drawY + 1, 10, 10, 5);
    if (value == ((AutoDailyTaskModule)(object)AutoDailyTaskModule.instance).currentMapId)
    {
        a.SetGray(0x532905);
        a.DrawRect(x + 2, drawY + 2, 8, 8, 4);
    }
    mFont.tahoma_7b_dark.drawString(a, label, x + 0x11, height / 2 + y - 5, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


