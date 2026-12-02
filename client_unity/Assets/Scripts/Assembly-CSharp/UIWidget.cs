// UIWidget — MOD X - H TEAM (ModX_Game).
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


public class UIWidget
{
// Fields
public int x; // 0x8
public int y; // 0xC
public int width; // 0x10
public int height; // 0x14
public bool visible; // 0x18
public bool enabled; // 0x19
public UIWidget[] children; // 0x1C

// Methods

// RVA: 0x1E3140 Offset: 0x1E1D40 VA: 0x101E3140 Slot: 4
public virtual bool IsActive() {
    visible = false;
    bool hit = GameCanvas.isPointer(x, y, width, height);
    if (hit)
    {
        if (GameCanvas.bRun)
        {
            visible = true;
        }
        if (GameCanvas.isPointerClick)
        {
            return GameCanvas.isPointerJustRelease;
        }
    }
    return false;
}

// RVA: 0x1557D0 Offset: 0x1543D0 VA: 0x101557D0 Slot: 5
public virtual bool HitTest(int a, int b) {
  return false;
}

// RVA: 0x1E30D0 Offset: 0x1E1CD0 VA: 0x101E30D0 Slot: 6
public virtual void Update() {
    if (IsActive())
    {
        OnAction();
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public virtual void OnAction() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 8
public virtual void Draw(mGraphics a) { }

// RVA: 0x1E3120 Offset: 0x1E1D20 VA: 0x101E3120 Slot: 9
public virtual void OnKeyReleased(int a) {
  x = a;
  return;
}

// RVA: 0x1E3110 Offset: 0x1E1D10 VA: 0x101E3110 Slot: 10
public virtual void OnKeyPressed(int a) {
  y = a;
  return;
}

// RVA: 0x1E3130 Offset: 0x1E1D30 VA: 0x101E3130 Slot: 11
public virtual void OnCommandKey(int a) {
  width = a;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 12
public virtual void OnPointerPressed(int a) {
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public UIWidget() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


