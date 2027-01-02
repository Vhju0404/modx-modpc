// SubmitIconButton — MOD X - H TEAM (ModX_Game).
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


public class SubmitIconButton : TField // TypeDefIndex
{
// Fields
public static Image submitIcon; // 0x0
public ICommandHandler owner; // 0x48
public int buttonId; // 0x4C

// Methods

// RVA: 0x1E32C0 Offset: 0x1E1EC0 VA: 0x101E32C0
public SubmitIconButton(ICommandHandler a, int b) {
  ;
  height = mScreen.ITEM_HEIGHT + 2;
  owner = a;
  buttonId = b;
  return;
}

// RVA: 0x1E3350 Offset: 0x1E1F50 VA: 0x101E3350 Slot: 5
public override void Paint(mGraphics a, bool b, int c, int d, int e, int f) {
    int var1;
    a.SetGray(0x664400);
    a.DrawRect(c, d, e, f, 5);
    var1 = 0xeec385;
    if (b != false) {
      var1 = 0xa7f2ac;
    }
    a.SetGray(var1);
    a.DrawRect(c + 1, d + 1, e + -2, f + -2, 4);
    return;
}

// RVA: 0x1E33D0 Offset: 0x1E1FD0 VA: 0x101E33D0 Slot: 7
public override void DrawIcon(mGraphics a) {
    Paint(a, isFocused, x, y - 1, width, height);
    int fh = mFont.tahoma_8b.GetFontHeight();
    mFont font;
    string text_arg;
    if (!string.IsNullOrEmpty(displayText))
    {
        font = mFont.tahoma_8b;
        text_arg = displayText;
    }
    else if (!isFocused)
    {
        font = mFont.tahoma_7b_unfocus;
        text_arg = hintText;
    }
    else
    {
        font = mFont.tahoma_7b_focus;
        text_arg = hintText;
    }
    DrawSelectionHighlight(a, y + 2, height - 6);
    font.drawString(a, text_arg, x + 5, (height - fh) / 2 + y - 1, 0);
    if (isFocused && showCaret)
    {
        if (0xf < GameCanvas.gameTick % 0x1e)
        {
            a.SetGray(0x7a1125);
            a.FillRect(textWidth + x + 5, y + 3, 1, height - 8);
        }
        a.DrawImageSimple(submitIcon, x + width - 10, height / 2 + y, mGraphics.HCENTER | mGraphics.VCENTER);
    }
}

// RVA: 0x1E3660 Offset: 0x1E2260 VA: 0x101E3660 Slot: 6
public override void clear() {
    if (finishedDragThisFrame)
    {
        finishedDragThisFrame = false;
        if (HasSelection())
        {
            setFocus(true);
            return;
        }
    }
    if (!Main.isPC && (Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 14 || Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 14))
    {
        return;
    }
    bool submitTap = Main.isPC ? GameCanvas.isPointerJustRelease : true;
    int submitHitX = Main.isPC ? (x - 0x14 + width) : (x + width - 26);
    int submitHitW = Main.isPC ? 0x28 : 34;
    if (submitTap && isFocused && GameCanvas.isPointer(submitHitX, y - 2, submitHitW, height + 4))
    {
        setDau();
        setFocus(false);
        return;
    }
    if (GameCanvas.isPointer(x, y, width - (Main.isPC ? 0x14 : 18), height))
    {
        HandlePointerFocusAndSelect(GameCanvas.px);
        return;
    }
    setFocus(false);
    selAnchor = -1;
}

protected override void OnMobileKeyboardDone() {
    setDau();
}

// RVA: 0x1E3810 Offset: 0x1E2410 VA: 0x101E3810 Slot: 8
public override void setDau() {
  if (owner != null) owner.perform(buttonId, this);
}

// RVA: 0x1E3230 Offset: 0x1E1E30 VA: 0x101E3230
static SubmitIconButton() { submitIcon = GameCanvas.LoadImage("/mainImage/icon-submit.png"); }
}


