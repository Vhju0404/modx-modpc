// SubMenuItem — MOD X - H TEAM (ModX_Game).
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


public class SubMenuItem : UIWidget // TypeDefIndex
{
// Fields
public string title; // 0x20

// Methods

// RVA: 0x1C03C0 Offset: 0x1BEFC0 VA: 0x101C03C0
public SubMenuItem(string a, UIWidget[] b) {
  // IL2CPP (VA 0x101C03C0): base .ctor (empty stub), title/children, height = ITEM_HEIGHT,
  // for (i = 0; i < b.Length; i++) height += b[i].height; null b / null child -> NRE throw.
  // No DLR anywhere in native.
  title = a;
  children = b;
  height = mScreen.ITEM_HEIGHT;
  for (int i = 0; i < b.Length; i++) {
    height = height + b[i].height;
  }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() {
  return;
}

// RVA: 0x1C0470 Offset: 0x1BF070 VA: 0x101C0470 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_green2.drawString(a, title, x + 2, mScreen.ITEM_HEIGHT / 2 + y - 5, 0);
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].Draw(a);
        }
    }
}

// RVA: 0x1C0320 Offset: 0x1BEF20 VA: 0x101C0320 Slot: 6
public override void Update() {
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            EditableValueItem item = children[i] as EditableValueItem;
            if (item != null)
            {
                item.Update();
            }
        }
    }
}

// RVA: 0x1C0570 Offset: 0x1BF170 VA: 0x101C0570 Slot: 12
public override void OnPointerPressed(int a) {
    base.OnPointerPressed(a);
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            EditableValueItem item = children[i] as EditableValueItem;
            if (item != null)
            {
                item.OnPointerPressed(a);
            }
        }
    }
}

// RVA: 0x1C0620 Offset: 0x1BF220 VA: 0x101C0620 Slot: 10
public override void OnKeyPressed(int a) {
    y = a;
    if (children == null)
    {
        return;
    }
    int num = mScreen.ITEM_HEIGHT;
    for (int i = 0; i < children.Length; i++)
    {
        children[i].OnKeyPressed(a + num);
        num += children[i].height;
    }
}

// RVA: 0x1C06E0 Offset: 0x1BF2E0 VA: 0x101C06E0 Slot: 9
public override void OnKeyReleased(int a) {
    x = a;
    if (children == null)
    {
        return;
    }
    for (int i = 0; i < children.Length; i++)
    {
        children[i].OnKeyReleased(a + 10);
    }
}

// RVA: 0x1C0750 Offset: 0x1BF350 VA: 0x101C0750 Slot: 11
public override void OnCommandKey(int a) {
    width = a;
    if (children == null)
    {
        return;
    }
    for (int i = 0; i < children.Length; i++)
    {
        children[i].OnCommandKey(a - 10);
    }
}
}


