// HkAutoRecallCoroutine — MOD X - H TEAM (ModX_Game).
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


[CompilerGenerated]
public sealed class HkAutoRecallCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public bool setRecallingFlag; // 0x10
public AutoController owner; // 0x14
private int stepCounter; // 0x18
private int returnMapId; // 0x1C

// Methods

[DebuggerHidden]
// RVA: 0x1A86D0 Offset: 0x1A72D0 VA: 0x101A86D0 Slot: 5
public void Dispose() {
    if ((state == -3) || (uint)(state - 1) < 6) {
        try { return; }
        finally { Reset(); }
    }
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 7 — IEnumerator.Current returns `current` (no backing field in the binary)
object IEnumerator.Current
{
    get { return current; }
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 4 — IEnumerator<object>.Current returns `current`
object IEnumerator<object>.Current
{
    get { return current; }
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkAutoRecallCoroutine(int a) {
  state = a;
  return;
}

// RVA: 0x1A7F50 Offset: 0x1A6B50 VA: 0x101A7F50 Slot: 6
public bool MoveNext() {
    try {
        AutoController ctrl = owner;
        if (ctrl == null)
        {
            state = -1;
            return false;
        }
        switch (state)
        {
            case 0:
                state = -1;
                state = -3;
                AutoMapEngine.instance.Close();
                if (setRecallingFlag)
                {
                    AutoMapEngine.instance.isRecalling = true;
                }
                GameScr.ds_hvx.HandleSystemMessage("Bắt Đầu Auto Hồi Chiêu", 0);
                ctrl.stringArray_jqm = null;
                stepCounter = 0;
                goto ScanBag;
            case 1:
                state = -3;
                returnMapId = 0;
                goto WaitList;
            case 2:
                state = -3;
                returnMapId = returnMapId + 1;
                goto WaitList;
            case 3:
                state = -3;
                goto ResetScan;
            case 4:
                state = -3;
                break;
            case 5:
                state = -3;
                goto TailCheck;
            case 6:
                state = -3;
                if (Service.GetInstance() != null)
                {
                    Service.GetInstance().requestMapSelect(0x17);
                    Service.GetInstance().confirmMenu(0x17, 2);
                }
                Reset();
                return false;
            default:
                return false;
        }
        goto PostSwitch;
        WaitList:
        if (returnMapId < 10)
        {

            if (ctrl.stringArray_jqm == null)
            {
                current = new UnityEngine.WaitForSecondsRealtime(0.1f);
                state = 2;
                return true;
            }
            goto ScanList;
        }

        goto ScanBag;
        ScanList:
        returnMapId = -1;
        if (ctrl.stringArray_jqm == null)
        {
            goto ResetScan;
        }
        uint idx = (uint)ctrl.stringArray_jqm.Length;
        while (true)
        {
            idx = idx - 1;
            if ((int)idx < 0)
            {
                goto ResetScan;
            }
            string raw = ctrl.stringArray_jqm[idx];
            if (raw == null)
            {
                continue;
            }
            string low = raw.ToLower();
            if (low.Contains("đại hội võ thuật"))
            {
                break;
            }
            if (low.Contains("làng kakarot"))
            {
                break;
            }
        }
        returnMapId = TileMap.mapID;
        if (Service.GetInstance() != null)
        {
            Service.GetInstance().setLockInventory((int)idx);
        }
        current = new UnityEngine.WaitForSecondsRealtime(0.2f);
        state = 3;
        return true;
        ScanBag:
        if (ctrl.stringArray_jqm != null)
        {
            goto ScanList;
        }
        int step = stepCounter;
        stepCounter = step + 1;
        if (step < 0x14)
        {
            Char chr = Char.GetChar();
            Item[] bag = chr != null ? chr.arrItemBag : null;
            if (bag == null)
            {
                current = new UnityEngine.WaitForSecondsRealtime(0.2f);
                state = 1;
                return true;
            }
            uint k = 0;
            while (true)
            {
                if ((int)bag.Length <= (int)k)
                {
                    current = new UnityEngine.WaitForSecondsRealtime(0.2f);
                    state = 1;
                    return true;
                }
                Item item = bag[k];
                if (item != null && item.template != null)
                {
                    if (item.template.id == 0xc1 || item.template.id == 0xc2)
                    {
                        if (Service.GetInstance() != null)
                        {
                            Service.GetInstance().useItem(0, 1, (sbyte)(item.indexUI & 0xff), -1);
                        }
                        current = new UnityEngine.WaitForSecondsRealtime(0.2f);
                        state = 1;
                        return true;
                    }
                }
                k = k + 1;
            }
        }
        if (ctrl.stringArray_jqm != null)
        {
            goto ScanList;
        }
        goto TailCheck;
        ResetScan:
        stepCounter = 0;
        PostSwitch:
        if (returnMapId != -1)
        {
            int m = returnMapId;
            if (m == TileMap.mapID)
            {
                int n = stepCounter;
                stepCounter = n + 1;
                if (n < 0x14)
                {
                    current = new UnityEngine.WaitForSecondsRealtime(0.1f);
                    state = 4;
                    return true;
                }
            }
        }
        TailCheck:
        if (TileMap.mapID == 0x81)
        {
            current = new UnityEngine.WaitForSecondsRealtime(0.5f);
            state = 6;
            return true;
        }
        AutoMapEngine.instance.goToMap(0x81);
        current = new UnityEngine.WaitForSecondsRealtime(0.1f);
        state = 5;
        return true;
    } catch { Dispose(); throw; }
}

// RVA: 0x1A8760 Offset: 0x1A7360 VA: 0x101A8760
public void Reset() {
    AutoController ctrl = owner;
    state = -1;
    if (ctrl != null)
    {
        ctrl.coroutine_jox = null;
    }
    if (setRecallingFlag && AutoMapEngine.instance != null)
    {
        AutoMapEngine.instance.isRecalling = false;
    }
}
}


