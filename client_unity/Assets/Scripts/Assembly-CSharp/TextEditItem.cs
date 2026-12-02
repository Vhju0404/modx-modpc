// TextEditItem — MOD X - H TEAM (ModX_Game).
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


public class TextEditItem : UIWidget // TypeDefIndex
{
// Fields
public string text; // 0x20

// Methods

// RVA: 0x1C0A70 Offset: 0x1BF670 VA: 0x101C0A70
public TextEditItem() {
    text = "Goback";
    children = ((AutoTrainModule)(object)AutoTrainModule.instance).BuildTargetList().ToArray();
    height = mScreen.ITEM_HEIGHT;
    for (int i = 0; i < children.Length; i++)
    {
        height += children[i].height;
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() {
  return;
}

// RVA: 0x1C0BA0 Offset: 0x1BF7A0 VA: 0x101C0BA0 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_green2.drawString(a, text, x + 2, mScreen.ITEM_HEIGHT / 2 + y - 5, 0);
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].Draw(a);
        }
    }
}

// RVA: 0x1C09D0 Offset: 0x1BF5D0 VA: 0x101C09D0 Slot: 6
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

// RVA: 0x1C0CA0 Offset: 0x1BF8A0 VA: 0x101C0CA0 Slot: 12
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

// RVA: 0x1C0D50 Offset: 0x1BF950 VA: 0x101C0D50 Slot: 10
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


