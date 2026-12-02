// Goback — MOD X - H TEAM (ModX_Game).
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


public class Goback
{
// Fields
public long tickCount; // 0x8
public BoolHolder kb_jsq = new BoolHolder(); // 0x10
public int savedMapId; // 0x14
public int savedZoneId; // 0x18
public int targetZoneId = -1; // 0x1C
public int savedX = -1; // 0x20
public int savedY = -1; // 0x24
public long mpThreshold = 10; // 0x28
public int mpPercent = 5; // 0x30
public BoolHolder kb_jsy = new BoolHolder(false); // 0x34
public BoolHolder kb_jsz = new BoolHolder(false); // 0x38
public bool ignoreMpCheck; // 0x3C
public long lastActionTime; // 0x40
public TField oh_jtc; // 0x48
public TField oh_jtd; // 0x4C
public TField oh_jte; // 0x50
public TField oh_jtf; // 0x54
public TField oh_jtg; // 0x58
public TField oh_jth; // 0x5C

// Methods

// RVA: 0x1B29E0 Offset: 0x1B15E0 VA: 0x101B29E0
public Goback(AutoTrainModule autoTrain) {
    SubmitIconButton btn1 = new SubmitIconButton(autoTrain, 5);
    btn1.hintText = "mapID";
    btn1.width = 70;
    btn1.height = mScreen.ITEM_HEIGHT + 2;
    btn1.inputType = TField.TYPE_NUMERIC;
    btn1.maxLength = 3;
    oh_jtc = btn1.SetText(savedMapId.ToString());
    SubmitIconButton btn2 = new SubmitIconButton(autoTrain, 6);
    btn2.hintText = "zoneID";
    btn2.width = 70;
    btn2.height = mScreen.ITEM_HEIGHT + 2;
    btn2.inputType = TField.TYPE_NUMERIC;
    btn2.maxLength = 3;
    oh_jtd = btn2.SetText(savedZoneId.ToString());
    SubmitIconButton btn3 = new SubmitIconButton(autoTrain, 7);
    btn3.hintText = "x";
    btn3.width = 70;
    btn3.height = mScreen.ITEM_HEIGHT + 2;
    btn3.inputType = TField.TYPE_NUMERIC;
    btn3.maxLength = 5;
    oh_jte = btn3.SetText(savedX.ToString());
    SubmitIconButton btn4 = new SubmitIconButton(autoTrain, 8);
    btn4.hintText = "y";
    btn4.width = 70;
    btn4.height = mScreen.ITEM_HEIGHT + 2;
    btn4.inputType = TField.TYPE_NUMERIC;
    btn4.maxLength = 5;
    oh_jtf = btn4.SetText(savedY.ToString());
    SubmitIconButton btn5 = new SubmitIconButton(autoTrain, 9);
    btn5.hintText = "mp";
    btn5.width = 70;
    btn5.height = mScreen.ITEM_HEIGHT + 2;
    btn5.inputType = TField.TYPE_NUMERIC;
    btn5.maxLength = 9;
    oh_jtg = btn5.SetText(mpThreshold.ToString());
    SubmitIconButton btn6 = new SubmitIconButton(autoTrain, 10);
    btn6.hintText = "%mp";
    btn6.width = 70;
    btn6.height = mScreen.ITEM_HEIGHT + 2;
    btn6.inputType = TField.TYPE_NUMERIC;
    btn6.maxLength = 3;
    oh_jth = btn6.SetText(mpPercent.ToString());
}

// RVA: 0x1B2E40 Offset: 0x1B1A40 VA: 0x101B2E40
public void GoBack() {
    if (!kb_jsq.value)
    {
        savedMapId = TileMap.mapID;
        savedZoneId = TileMap.zoneID;
        if (!kb_jsz.value)
        {
            savedX = Char.GetChar().cx;
            savedY = Char.GetChar().cy;
        }
    }
    oh_jtc.SetText(savedMapId.ToString());
    oh_jtd.SetText(savedZoneId.ToString());
    oh_jte.SetText(savedX.ToString());
    oh_jtf.SetText(savedY.ToString());
    oh_jtg.SetText(mpThreshold.ToString());
    oh_jth.SetText(mpPercent.ToString());
}

// RVA: 0x1B2FE0 Offset: 0x1B1BE0 VA: 0x101B2FE0
public bool CanGoBack() {
    if (!kb_jsy.value)
    {
        return false;
    }
    if (ignoreMpCheck)
    {
        return true;
    }
    if (Char.GetChar().cMP < mpThreshold)
    {
        return true;
    }
    long threshold = (long)mpPercent * Char.GetChar().cMaxMP / 100;
    return Char.GetChar().cMP < threshold;
}
}


