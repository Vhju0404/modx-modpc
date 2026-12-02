// TextInputDialog — MOD X - H TEAM (ModX_Game).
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


public class InputDlg : Dialog // TypeDefIndex
{
// Fields
protected string[] promptLines; // 0x18
public TField tfInput; // 0x1C
private int padLeft; // 0x20

// Methods

// RVA: 0x3D2350 Offset: 0x3D0F50 VA: 0x103D2350 Slot: 5
public override void keyPress(int a) {
    if (tfInput != null) {
        tfInput.keyPressed(a);
    }
    base.keyPress(a);
}

// RVA: 0x3D2410 Offset: 0x3D1010 VA: 0x103D2410
public void show(string a, Command b, int c) {
    tfInput.SetText(string.Empty);
    tfInput.keyPressedAny(c);
    promptLines = mFont.tahoma_8b.WrapText(a, GameCanvas.w - padLeft * 2);
    left = new Command(mResources.CLOSE, GameCanvas.instance, 0x22b2, null);
    center = b;
    show();
}

// RVA: 0x3D23B0 Offset: 0x3D0FB0 VA: 0x103D23B0 Slot: 7
public override void show() {
  GameCanvas.currentDialog = this;
  return;
}

// RVA: 0x3D2260 Offset: 0x3D0E60 VA: 0x103D2260 Slot: 4
public override void paint(mGraphics a) {
    if (promptLines != null) {
        GameCanvas.paintz.DrawTextLines(a, padLeft, GameCanvas.h - mScreen.cmdH - 0x4d, GameCanvas.w - padLeft * 2, 0x45, promptLines);
    }
    if (tfInput != null) {
        tfInput.DrawIcon(a);
    }
    base.paint(a);
}

// RVA: 0x3D2380 Offset: 0x3D0F80 VA: 0x103D2380 Slot: 6
public override void Update() {
    if (tfInput != null) {
        tfInput.setPasswordTest();
    }
    base.Update();
}

// RVA: 0x3D20F0 Offset: 0x3D0CF0 VA: 0x103D20F0
public InputDlg() {
    padLeft = 0x28;
    if (GameCanvas.w < 0xb1) {
        padLeft = 10;
    }
    tfInput = new TField();
    tfInput.x = padLeft + 10;
    tfInput.y = GameCanvas.h - mScreen.ITEM_HEIGHT - 0x2b;
    tfInput.width = GameCanvas.w - (padLeft * 2 + 0x14);
    tfInput.height = mScreen.ITEM_HEIGHT + 2;
    tfInput.isFocused = true;
    right = tfInput.button_noc;
}
}


