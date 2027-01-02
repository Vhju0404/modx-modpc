// TrainProgressTracker — MOD X - H TEAM (ModX_Game).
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


public class TrainProgressTracker
{
// Fields
public BoolHolder boolSetting_jtr; // 0x8
public int itemQuantity; // 0xC
public int trainCount; // 0x10
public int targetItemId; // 0x14
public bool isReady; // 0x18
public TField oh_jtw; // 0x1C
public TField oh_jtx; // 0x20

// Methods

// RVA: 0x1B65F0 Offset: 0x1B51F0 VA: 0x101B65F0
public long GetElapsed() {
    long total = 0;
    try
    {
        Char me = Char.GetChar();
        if (me != null && me.arrItemBag != null)
        {
            Item[] bag = me.arrItemBag;
            for (int i = 0; i < bag.Length; i++)
            {
                Item item = bag[i];
                if (item != null && item.template != null
                    && (item.template.id == AutoTrainShopHelper.ItemTdltBase
                        || item.template.id == AutoTrainShopHelper.ItemTdltPack300
                        || item.template.id == AutoTrainShopHelper.ItemTdltPack2000)
                    && item.itemOption != null && item.itemOption.Length > 0)
                {
                    int mins = 0;
                    for (int k = 0; k < item.itemOption.Length; k++)
                    {
                        ItemOption opt = item.itemOption[k];
                        if (opt != null && opt.optionTemplate != null && opt.optionTemplate.id == 1 && opt.param > 0)
                        {
                            mins = opt.param;
                            break;
                        }
                    }
                    if (mins <= 0)
                    {
                        for (int k = 0; k < item.itemOption.Length; k++)
                        {
                            if (item.itemOption[k] != null && item.itemOption[k].param > 0)
                            {
                                mins = item.itemOption[k].param;
                                break;
                            }
                        }
                    }
                    if (mins > 0)
                    {
                        total += mins * 60000L;
                    }
                }
            }
        }
        MyVector vec = Char.vItemTime;
        if (vec != null)
        {
            long now = TimeUtils.GetCurrentTimeMillis();
            for (int j = 0; j < vec.Size(); j++)
            {
                ItemTime buff = (ItemTime)vec.Get(j);
                if (buff != null && buff.idIcon == 0x1123)
                {
                    long remain = buff.curr - now;
                    if (remain > 0)
                    {
                        total += remain;
                    }
                }
            }
        }
    }
    catch (Exception)
    {
    }
    return total;
}

// RVA: 0x1B6390 Offset: 0x1B4F90 VA: 0x101B6390
public TrainProgressTracker(AutoTrainModule a) {
  boolSetting_jtr = new BoolHolder();
  itemQuantity = 1;
  targetItemId = 0x5f4;
  SubmitIconButton row = new SubmitIconButton(a, 0x13);
  row.hintText = "itemID";
  row.width = 100;
  row.height = mScreen.ITEM_HEIGHT + 2;
  row.inputType = TField.TYPE_NUMERIC;
  row.maxLength = 5;
  oh_jtx = row.SetText(targetItemId.ToString());
  SubmitIconButton row2 = new SubmitIconButton(a, 0x14);
  row2.hintText = "số lượng";
  row2.width = 100;
  row2.height = mScreen.ITEM_HEIGHT + 2;
  row2.inputType = TField.TYPE_NUMERIC;
  row2.maxLength = 1000;
  oh_jtw = row2.SetText(itemQuantity.ToString());
}

// RVA: 0x1B6570 Offset: 0x1B5170 VA: 0x101B6570
public bool CheckReady() {
    if (isReady)
    {
        return true;
    }
    if (boolSetting_jtr != null && boolSetting_jtr.value)
    {
        if (!GameScr.autoCombatOn && GetElapsed() <= 0)
        {
            return true;
        }
    }
    return false;
}
}


