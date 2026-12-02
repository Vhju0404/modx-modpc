// UiColorPickerItem — MOD X - H TEAM (ModX_Game).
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


public class UiColorPickerItem : UIWidget // TypeDefIndex
{
// Methods

// RVA: 0x1C2700 Offset: 0x1C1300 VA: 0x101C2700
public UiColorPickerItem() {
    children = new UIWidget[7];
    children[0] = new RestartNoticeItem("Xanh No Hope", 0);
    children[1] = new RestartNoticeItem("Hồng Lãng Mạn", 1);
    children[2] = new RestartNoticeItem("Tím Mộng Mơ", 2);
    children[3] = new RestartNoticeItem("Xanh Lá Chuối", 3);
    children[4] = new RestartNoticeItem("Nầu Váng Vang", 4);
    children[5] = new RestartNoticeItem("Xanh Đại Dương", 5);
    children[6] = new RestartNoticeItem("UI Mặc Định", 6);
    enabled = true;
    height = mScreen.ITEM_HEIGHT * 8 - 0x23;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1C2AD0 Offset: 0x1C16D0 VA: 0x101C2AD0 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_dark.drawString(a, "Chọn Màu UI:", x + 2, mScreen.ITEM_HEIGHT / 2 + y - 5, 0);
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

// RVA: 0x1C2BF0 Offset: 0x1C17F0 VA: 0x101C2BF0 Slot: 10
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


