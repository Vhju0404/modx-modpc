// ProgressStatItem — MOD X - H TEAM (ModX_Game).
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


public class ProgressStatItem : UIWidget // TypeDefIndex
{
// Fields
private int currentAmount; // 0x20
private long totalAmount; // 0x28
private double percent; // 0x30
private string formattedText; // 0x38

// Methods

// RVA: 0x1C1640 Offset: 0x1C0240 VA: 0x101C1640
public ProgressStatItem(int a, long b, long c) {
    totalAmount = b;
    height = mScreen.ITEM_HEIGHT + 0x18;
    currentAmount = a;
    long secs = c / 1000;
    percent = secs > 0 ? ((double)b / (double)secs * 3600.0) : 0.0;
    if (percent >= 10.0)
    {
        formattedText = ((long)percent).ToString("N0");
    }
    else
    {
        formattedText = Math.Round(percent, 2).ToString();
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1C17D0 Offset: 0x1C03D0 VA: 0x101C17D0 Slot: 8
public override void Draw(mGraphics a) {
    mFont num1 = mFont.tahoma_7b_green2;
    ItemTemplate num2 = ItemTemplateRegistry.GetTemplate((short)currentAmount);
    if (num2 != null && num1 != null) {
        num1.drawString(a, string.Concat(num2.name, ": "), x, y + 3, 0);
    } else if (num1 != null) {
        num1.drawString(a, string.Concat(currentAmount.ToString(), ": "), x, y + 3, 0);
    }
    // PIN (VA 0x101C18CC/0x101C198D, Capstone + Rizin): the try's normal exit
    // jumps to 0x101C198D (the shared stack-cleanup) and runs the two
    // tahoma_7b_dark lines, and the catch handler falls through to the same
    // point — the dark lines run on BOTH paths, i.e. AFTER the try-catch,
    // not inside it. The recovered source had them inside the catch, so on
    // try-success they were skipped (IL `leave IL_00e6` jumped straight to
    // `ret`). Fixed (F12): dark lines moved out of the catch.
    mFont.tahoma_7b_dark.drawString(a, "Tổng Số Lượng Nhặt: " + NinjaUtil.getDate2(totalAmount), x + 15, y + 15, 0);
    mFont.tahoma_7b_dark.drawString(a, "Trung Bình: " + formattedText + "/h", x + 15, y + 27, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


