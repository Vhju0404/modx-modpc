// GoHomeStep — MOD X - H TEAM (ModX_Game).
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


public class GoHomeStep : StepBase // TypeDefIndex
{
// Fields
public string text; // 0xC

// Methods

// RVA: 0x3F6230 Offset: 0x3F4E30 VA: 0x103F6230
public GoHomeStep(int a, string b) {
  state = a;
  text = b;
  return;
}

// RVA: 0x3F5E20 Offset: 0x3F4A20 VA: 0x103F5E20 Slot: 4
public override void Next() {
    AutoMapEngine eng = (AutoMapEngine)(object)AutoMapEngine.instance;
    if (eng.captions == null)
    {
        if (eng.useItemByTemplateId(0xc2) == false)
        {
            return;
        }
        if (eng.useItemByTemplateId(0xc1))
        {
            return;
        }
        eng.steps = null;
        return;
    }
    string[] arr = eng.captions;
    eng.captions = null;
    for (int i = 0; i < arr.Length; i++)
    {
        bool matched = arr[i].EndsWith(text);
        if (matched == false)
        {
            if (text.StartsWith("Nhà"))
            {
                if (arr[i].Equals("Về nhà"))
                {
                    matched = true;
                }
            }
            if (matched == false && text.EndsWith("house"))
            {
                if (arr[i].Equals("Pulang"))
                {
                    matched = true;
                }
                else if (arr[i].EndsWith("house"))
                {
                    matched = true;
                }
                else if (arr[i].EndsWith("home"))
                {
                    matched = true;
                }
            }
        }
        if (matched)
        {
            ((Service)(object)Service.GetInstance()).setLockInventory(i);
            return;
        }
    }
    if (eng.visitedTracker == null)
    {
        return;
    }
    eng.visitedTracker.ids.Clear();
    return;
}

// RVA: 0x3F6260 Offset: 0x3F4E60 VA: 0x103F6260 Slot: 5
public override bool IsComplete() {
    return ((AutoMapEngine)(object)AutoMapEngine.instance).captions != null;
}
}


