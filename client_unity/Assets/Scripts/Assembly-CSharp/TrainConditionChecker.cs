// TrainConditionChecker — MOD X - H TEAM (ModX_Game).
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


public class TrainConditionChecker
{
// Fields
public BoolHolder boolSetting_jty; // 0x8
public int minGold; // 0xC
public bool alwaysPass; // 0x10
public TField oh_jub; // 0x14

// Methods

// RVA: 0x1B69A0 Offset: 0x1B55A0 VA: 0x101B69A0
public bool CheckCondition() {
    if (alwaysPass)
    {
        return true;
    }
    if (boolSetting_jty == null || !boolSetting_jty.value)
    {
        return false;
    }
    Char ch = Char.GetChar();
    if (ch == null || ch.xu < minGold || ch.arrItemBag == null)
    {
        return false;
    }
    Item[] items = ch.arrItemBag;
    for (int i = 0; i < items.Length; i++)
    {
        Item item = items[i];
        if (item == null)
        {
            return true;
        }
        if (item.template != null && item.template.id == 0x1c9)
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x1B6840 Offset: 0x1B5440 VA: 0x101B6840
public TrainConditionChecker(AutoTrainModule a) {
    boolSetting_jty = new BoolHolder();
    minGold = 500000000;
    SubmitIconButton button = new SubmitIconButton(a, 0x16);
    button.hintText = "vàng";
    button.width = 100;
    button.height = mScreen.ITEM_HEIGHT + 2;
    button.inputType = TField.TYPE_NUMERIC;
    button.maxLength = 0xd;
    oh_jub = button.SetText(minGold.ToString());
    return;
}
}


