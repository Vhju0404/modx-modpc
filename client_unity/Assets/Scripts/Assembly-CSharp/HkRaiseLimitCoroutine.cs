// HkRaiseLimitCoroutine — MOD X - H TEAM (ModX_Game).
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
public sealed class HkRaiseLimitCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public int targetMapId; // 0x10
public AutoController owner; // 0x14
public int currentLimit; // 0x18
public int targetMenuIndex; // 0x1C
private Npc lr_jmf; // 0x20
private int retryCount; // 0x24
private long lastRequestTime; // 0x28

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrent() {
  return current;
}

// RVA: 0x1A6560 Offset: 0x1A5160 VA: 0x101A6560 Slot: 6
public bool MoveNext() {
    try {
    AutoController ac = (AutoController)(object)owner;
    if (ac == null)
    {
        state = -1;
        return false;
    }
    int num = state;
    if (num == 0)
    {
        state = -1;
        state = -3;
        if (targetMapId == 50 || targetMapId == 43)
        {
            retryCount = 0;
            goto WaitMap;
        }
        state = -1;
        ac.coroutine_jpd = null;
        return false;
    }
    if (num == 3)
    {
        state = -3;
        goto WaitMap;
    }
    if (num == 1)
    {
        state = -3;
        lr_jmf = null;
        if (targetMapId == 43)
        {
            lr_jmf = GameScr.GetFont(42);
        }
        else if (targetMapId == 50)
        {
            lr_jmf = GameScr.GetFont(43);
        }
        Char me = Char.GetChar();
        if (lr_jmf == null || lr_jmf.template == null || me == null)
        {
            state = -1;
            ac.coroutine_jpd = null;
            return false;
        }
        me.npcFocus = lr_jmf;
        retryCount = 10;
        lastRequestTime = 0;
    }
    else if (num != 2)
    {
        return false;
    }
    else
    {
        state = -3;
    }
    if (retryCount < 1 || lr_jmf == null || lr_jmf.template == null)
    {
        lr_jmf = null;
        state = -1;
        ac.coroutine_jpd = null;
        return false;
    }
    retryCount = retryCount - 1;
    int npcX = lr_jmf.cx;
    ac.ResetMovement(npcX, ac.GetComputedValue(npcX));
    if (GameCanvas.menu == null || !GameCanvas.menu.showMenu)
    {
        if (mSystem.CurrentTimeMillis() - lastRequestTime > 1500)
        {
            lastRequestTime = mSystem.CurrentTimeMillis();
            Service svc = Service.GetInstance();
            if (svc != null)
            {
                svc.requestMapSelect(lr_jmf.template.npcTemplateId);
            }
        }
        goto YieldWait;
    }
    lastRequestTime = mSystem.CurrentTimeMillis();
    if (Char.chatPopup != null)
    {
        string text = Char.chatPopup.text_fzj;
        if (text != null && text.StartsWith("Ta sẽ truyền"))
        {
            string[] parts = text.Split('.');
            string[] words = parts[0].Split(' ');
            if (words.Length >= 2)
            {
                string[] pair = words[words.Length - 2].Split(',');
                int val;
                if (int.TryParse(pair[0], out val) && val <= currentLimit)
                {
                    ac.ClampStep(lr_jmf.template.npcTemplateId, targetMenuIndex);
                }
            }
            state = -1;
            ac.coroutine_jpd = null;
            return false;
        }
    }
    int idx = 0;
    if (GameCanvas.menu.menuItems == null)
    {
        goto YieldWait;
    }
    while (GameCanvas.menu.menuItems != null)
    {
        MyVector commands = GameCanvas.menu.menuItems;
        if (commands.Size() <= idx)
        {
            goto YieldWait;
        }
        Command cmd = (Command)commands.Get(idx);
        if (cmd == null || cmd.caption == null)
        {
            idx = idx + 1;
            continue;
        }
        string caption = cmd.caption;
        if (caption == "Bản thân")
        {
            ac.ClampStep(lr_jmf.template.npcTemplateId, idx);
            goto YieldWait;
        }
        if (caption.StartsWith("Nâng") && caption.Contains("Giới hạn"))
        {
            ac.ClampStep(lr_jmf.template.npcTemplateId, idx);
            goto YieldWait;
        }
        idx = idx + 1;
    }
    goto YieldWait;
    WaitMap:
    if (TileMap.mapID == targetMapId)
    {
        current = new WaitForSecondsRealtime(0.5f);
        state = 1;
        return true;
    }
    if (retryCount >= 240)
    {
        state = -1;
        ac.coroutine_jpd = null;
        return false;
    }
    retryCount = retryCount + 1;
    ((AutoMapEngine)(object)AutoMapEngine.instance).goToMap(targetMapId);
    current = new WaitForSecondsRealtime(0.5f);
    state = 3;
    return true;
    YieldWait: current = new WaitForSecondsRealtime(1.5f); state = 2; return true;
    } catch { Dispose(); throw; }
}

[DebuggerHidden]
// RVA: 0x1A6D80 Offset: 0x1A5980 VA: 0x101A6D80 Slot: 5
public void Dispose() {
    try {
    if (state == -3 || (uint)(state - 1) < 3)
    {
        state = -1;
        if (owner != null) ((AutoController)(object)owner).coroutine_jpd = null;
    }
    } catch { state = -1; if (owner != null) ((AutoController)(object)owner).coroutine_jpd = null; throw; }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrentGeneric() {
  return current;
}

// RVA: 0x1A6E30 Offset: 0x1A5A30 VA: 0x101A6E30
public void Reset() {
    state = -1;
    if (owner != null) ((AutoController)(object)owner).coroutine_jpd = null;
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkRaiseLimitCoroutine(int a) {
  state = a;
  return;
}
}


