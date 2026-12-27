// ModuleCommandItem — MOD X - H TEAM (ModX_Game).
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


public class ModuleCommandItem : UIWidget // TypeDefIndex
{
// Fields
public ICommandHandler ownerModule; // 0x20
public int commandId; // 0x24
public object userData; // 0x28
public string label; // 0x2C

// Methods

// RVA: 0x1C53C0 Offset: 0x1C3FC0 VA: 0x101C53C0 Slot: 7
public override void OnAction() {
  ownerModule.perform(commandId, userData);
}

// RVA: 0x1C5240 Offset: 0x1C3E40 VA: 0x101C5240
public ModuleCommandItem(string a, ICommandHandler b, int c) {
  ;
  label = a;
  ownerModule = b;
  commandId = c;
  height = 0x1c;
  return;
}

// RVA: 0x1C5290 Offset: 0x1C3E90 VA: 0x101C5290 Slot: 8
public override void Draw(mGraphics a) {
    if (GlassUiTheme.GlassPanel)
    {
        GlassUiTheme.DrawClippedGlassButton(a, x, y + 3, width, 22, visible);
        (GlassUiTheme.IsLightTheme ? mFont.tahoma_7b_dark : mFont.tahoma_7b_white).drawString(a, label, width / 2 + x, y + 9, 2);
        return;
    }
    Image left;
    Image mid;
    Image right;
    if (visible == false) {
        left = Command.btn0left;
        mid = Command.btn0mid;
        right = Command.btn0right;
    }
    else {
        left = Command.btn1left;
        mid = Command.btn1mid;
        right = Command.btn1right;
    }
    ModuleCommandItem.DrawTriStateImage(left, mid, right, x, y + 4, width, a);
    mFont font;
    if (visible == false) {
        font = mFont.tahoma_7b_dark;
    }
    else {
        font = mFont.tahoma_7b_green2;
    }
    string text = string.Concat("<color=#002c2a>", label, "</color>");
    font.drawString(a, text, width / 2 + x, y + 0xb, 2);
    return;
}

// RVA: 0x1C5410 Offset: 0x1C4010 VA: 0x101C5410
public static void DrawTriStateImage(Image a, Image b, Image c, int d, int e, int f, mGraphics g) {
    int i = 10;
    if (9 < f - 0x14)
    {
        do
        {
            g.DrawImageCentered(b, d + i, e, 0);
            i = i + 10;
        } while (i <= f - 0x14);
    }
    if (f % 10 < 1)
    {
        g.DrawImageCentered(a, d, e, 0);
        g.DrawImageCentered(c, f - 10 + d, e, 0);
        return;
    }
    float scale = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetValue();
    g.DrawImageClipScaledAlt(b, 0, 0, f % 10, 0x18, 0, (f / 10) * 10 - 10 + d, e, 0, scale);
    g.DrawImageCentered(a, d, e, 0);
    g.DrawImageCentered(c, f - 10 + d, e, 0);
}
}


