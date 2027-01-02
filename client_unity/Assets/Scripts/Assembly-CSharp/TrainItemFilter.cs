// TrainItemFilter — MOD X - H TEAM (ModX_Game).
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


public class TrainItemFilter
{
// Fields
public BoolHolder boolSetting_jtj; // 0x8
public int sellStarThreshold; // 0xC
public int minEmptySlots; // 0x10
public HashSet<int> intSet_jtm; // 0x14
public bool sellingInProgress; // 0x18
public TField oh_jto; // 0x1C
public TField oh_jtp; // 0x20
public TField oh_jtq; // 0x24

// Methods

// RVA: 0x1B6150 Offset: 0x1B4D50 VA: 0x101B6150
public bool CheckState() {
    if (sellingInProgress)
    {
        return true;
    }
    if (boolSetting_jtj == null || !boolSetting_jtj.value)
    {
        return false;
    }
    Char me = Char.GetChar();
    if (me == null || me.arrItemBag == null)
    {
        return false;
    }
    Item[] bag = me.arrItemBag;
    int empty = 0;
    for (int i = 0; i < bag.Length; i++)
    {
        if (bag[i] == null)
        {
            empty = empty + 1;
        }
    }
    if (minEmptySlots <= empty)
    {
        return false;
    }
    for (int i = 0; i < bag.Length; i++)
    {
        Item item = bag[i];
        if (item != null && CheckItem(item))
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x1B6270 Offset: 0x1B4E70 VA: 0x101B6270
public bool CheckItem(Item a) {
    if (a == null || a.template == null)
    {
        return false;
    }
    if (AutoTrainShopHelper.IsProtectedFromTrashSell(a))
    {
        return false;
    }
    if (intSet_jtm != null && intSet_jtm.Contains((int)a.template.id))
    {
        return true;
    }
    if (a.template.type > 4 || a.template.id > 499 || sellStarThreshold <= a.CountOptions())
    {
        return false;
    }
    if (a.itemOption == null)
    {
        return true;
    }
    for (int i = 0; i < a.itemOption.Length; i++)
    {
        if (a.itemOption[i] != null && a.itemOption[i].optionTemplate != null && a.itemOption[i].optionTemplate.name != null && a.itemOption[i].optionTemplate.name.StartsWith("$"))
        {
            return false;
        }
    }
    return true;
}

// RVA: 0x1B5E50 Offset: 0x1B4A50 VA: 0x101B5E50
public TrainItemFilter(AutoTrainModule a) {
    boolSetting_jtj = new BoolHolder();
    sellStarThreshold = 3;
    minEmptySlots = 3;
    intSet_jtm = new HashSet<int>();
    intSet_jtm.Add(225);
    intSet_jtm.Add(20);
    intSet_jtm.Add(19);
    SubmitIconButton btn1 = new SubmitIconButton(a, 13);
    btn1.hintText = "sao";
    btn1.width = 100;
    btn1.height = mScreen.ITEM_HEIGHT + 2;
    btn1.inputType = TField.TYPE_NUMERIC;
    btn1.maxLength = 2;
    oh_jto = btn1.SetText(sellStarThreshold.ToString());
    SubmitIconButton btn2 = new SubmitIconButton(a, 18);
    btn2.hintText = "slot";
    btn2.width = 100;
    btn2.height = mScreen.ITEM_HEIGHT + 2;
    btn2.inputType = TField.TYPE_NUMERIC;
    btn2.maxLength = 2;
    oh_jtp = btn2.SetText(minEmptySlots.ToString());
    SubmitIconButton btn3 = new SubmitIconButton(a, 14);
    btn3.hintText = "mỗi ID cách nhau bằng dấu ','";
    btn3.width = 100;
    btn3.height = mScreen.ITEM_HEIGHT + 2;
    btn3.inputType = TField.TYPE_ANY;
    btn3.maxLength = 500;
    oh_jtq = btn3.SetText(string.Join(",", intSet_jtm));
}
}


