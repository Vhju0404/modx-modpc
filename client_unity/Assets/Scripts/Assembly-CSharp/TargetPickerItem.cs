// TargetPickerItem — MOD X - H TEAM (ModX_Game).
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


public class TargetPickerItem : UIWidget // TypeDefIndex
{
// Methods

// RVA: 0x1C2D20 Offset: 0x1C1920 VA: 0x101C2D20
public TargetPickerItem() {
    System.Collections.Generic.List<Char> picked = new System.Collections.Generic.List<Char>();
    for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
    {
        Char ch = (Char)GameScr.ll_hpz.Get(i);
        if (ch.hasRedName)
        {
            picked.Add(ch);
        }
    }
    if (1 <= picked.Count)
    {
        children = new UIWidget[picked.Count];
        for (int u = 0; u < children.Length; u++)
        {
            CharNameItem item = new CharNameItem(picked[u]);
            item.charRef = picked[u];
            item.height = mScreen.ITEM_HEIGHT;
            children[u] = item;
        }
    }
    height = (picked.Count + 1) * mScreen.ITEM_HEIGHT + picked.Count * -5;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1C3010 Offset: 0x1C1C10 VA: 0x101C3010 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_dark.drawString(a, "Chọn Mục Tiêu:", x + 2, mScreen.ITEM_HEIGHT / 2 + y - 5, 0);
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].Draw(a);
        }
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}

// RVA: 0x1C3130 Offset: 0x1C1D30 VA: 0x101C3130 Slot: 10
public override void OnKeyPressed(int a) {
    y = a;
    if (children == null)
    {
        return;
    }
    for (int i = 0; i < children.Length; i++)
    {
        children[i].OnKeyPressed((mScreen.ITEM_HEIGHT - 5) * (i + 1) + a);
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

// RVA: 0x1C2CB0 Offset: 0x1C18B0 VA: 0x101C2CB0 Slot: 11
public override void OnCommandKey(int a) {
    width = a;
    if (children == null)
    {
        return;
    }
    for (int i = 0; i < children.Length; i++)
    {
        children[i].OnCommandKey(a);
    }
}
}


