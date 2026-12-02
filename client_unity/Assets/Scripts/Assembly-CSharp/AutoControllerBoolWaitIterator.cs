//  — MOD X - H TEAM (Assembly-CSharp).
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
public sealed class AutoControllerBoolWaitIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
public bool flagParam; // 0x14
private long longLocal; // 0x18
private int intLocal1; // 0x20
private int intLocal2; // 0x24

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

// RVA: 0x1A9300 Offset: 0x1A7F00 VA: 0x101A9300 Slot: 6
public bool MoveNext() {
    try {
    AutoController ac = (AutoController)(object)owner;
    if (ac == null)
    {
        state = -1;
        return false;
    }
    InfoMe chat;
    string msg;
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            if (!ac.IsAutoActive())
            {
                chat = GameScr.ds_hvx;
                msg = "Cần Phải Vào Trong Map Ngọc Rồng Đen!";
                goto ShowMsg;
            }
            goto MainPhase;
        case 1:
            state = -3;
            goto MainPhase;
        case 2:
            state = -3;
            goto Phase1;
        case 3:
            state = -3;
            goto Phase2;
        case 4:
            state = -3;
            if (Char.GetChar() == null)
            {
                Dispose();
                return false;
            }
            if (longLocal == Char.GetChar().cMaxHP)
            {
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Lỗi!", 0);
                }
                intLocal2 = 0;
                goto CheckRetry;
            }
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage("Xhp xong!", 0);
            }
            goto AfterCheck;
        case 5:
            state = -3;
            intLocal2 = intLocal2 + 1;
            goto CheckRetry;
        case 6:
            state = -3;
            if (ac.coroutine_joz == null && Main.main != null)
            {
                ac.coroutine_joz = Main.main.StartCoroutine(ac.RunStatusLoop());
            }
            goto Finish;
        default:
            return false;
    }
    MainPhase:
    Char me = Char.GetChar();
    if (me == null)
    {
        Dispose();
        return false;
    }
    if (!me.isUseSkillSpec())
    {
        if (ServerScr.instance != null)
        {
            ((ServerScr)(object)ServerScr.instance).update();
        }
        if (ac.IsAutoActive())
        {
            current = new WaitForSecondsRealtime(0.1f);
            state = 1;
            return true;
        }
        chat = GameScr.ds_hvx;
        msg = "Cần Phải Vào Trong Map Ngọc Rồng Đen!";
        goto ShowMsg;
    }
    if (GameScr.ll_hqe == null || GameScr.ll_hqe.Size() == 0)
    {
        chat = GameScr.ds_hvx;
        msg = "Không Tìm Thấy NPC XHP";
        goto ShowMsg;
    }
    int mapId = ac.getMapSymbol();
    Npc npc = GameScr.GetFont((short)mapId);
    if (npc == null)
    {
        Dispose();
        return false;
    }
    if (Math.Abs(npc.cx - me.cx) < 61 && Math.Abs(npc.cy - me.cy) <= 60)
    {
        goto Arrived;
    }
    if (me.holdEffID == 0 && !me.hasStatusEff2 && !me.hasStatusEff1 && !me.isVisible)
    {
        ac.ResetMovement(npc.cx, npc.cy - 3);
        goto Arrived;
    }
    chat = GameScr.ds_hvx;
    msg = "Không Thể Di Chuyển Khi Đang Bị Khống Chế";
    goto ShowMsg;
    Arrived:
    longLocal = me.cMaxHP;
    if (GameCanvas.menu != null && GameCanvas.menu.menuItems != null)
    {
        GameCanvas.menu.menuItems.removeAllElements();
    }
    ((Service)(object)Service.GetInstance()).requestMapSelect(mapId);
    intLocal1 = 200;
    Phase1:
    if (GameCanvas.menu == null || GameCanvas.menu.menuItems == null || GameCanvas.menu.menuItems.Size() == 0)
    {
        intLocal1 = intLocal1 - 1;
        if (intLocal1 > 0)
        {
            current = new WaitForSecondsRealtime(0.05f);
            state = 2;
            return true;
        }
        Dispose();
        return false;
    }
    Command cmd1 = (Command)GameCanvas.menu.menuItems.Get(0);
    if (cmd1 == null)
    {
        Dispose();
        return false;
    }
    ac.RunCommandWithArg(cmd1, 0);
    if (GameCanvas.menu.menuItems != null)
    {
        GameCanvas.menu.menuItems.removeAllElements();
    }
    intLocal1 = 200;
    Phase2:
    if (GameCanvas.menu == null || GameCanvas.menu.menuItems == null || GameCanvas.menu.menuItems.Size() == 0)
    {
        intLocal1 = intLocal1 - 1;
        if (intLocal1 > 0)
        {
            current = new WaitForSecondsRealtime(0.05f);
            state = 3;
            return true;
        }
        Dispose();
        return false;
    }
    if (GameCanvas.menu.menuItems.Size() > 2)
    {
        Command cmd2 = (Command)GameCanvas.menu.menuItems.Get(2);
        if (cmd2 == null)
        {
            Dispose();
            return false;
        }
        ac.RunCommandWithArg(cmd2, 2);
        // IL2CPP (VA 0x101A9300, batch 22 P1-2): raw immediate 0x3dcccccd at 0x101A9C24 = 0.1f, not 0.05f
        current = new WaitForSecondsRealtime(0.1f);
        state = 4;
        return true;
    }
    Dispose();
    return false;
    CheckRetry:
    if (Char.GetChar() != null && intLocal2 < 10 && longLocal == Char.GetChar().cMaxHP)
    {
        current = new WaitForSecondsRealtime(0.1f);
        state = 5;
        return true;
    }
    AfterCheck:
    if (Char.GetChar() != null && longLocal != Char.GetChar().cMaxHP)
    {
        ((Service)(object)Service.GetInstance()).requestItemInfo(TileMap.zoneID, -1);
        if (flagParam)
        {
            current = new WaitForSecondsRealtime(1f);
            state = 6;
            return true;
        }
    }
    Finish:
    state = -1;
    ac.coroutine_joy = null;
    return false;
    ShowMsg:
    if (chat != null)
    {
        chat.HandleSystemMessage(msg, 0);
    }
    Dispose();
    return false;
    } catch { Reset(); throw; }
}

// RVA: 0x1A92C0 Offset: 0x1A7EC0 VA: 0x101A92C0
public void Dispose() {
    state = -1;
    if (owner != null)
    {
        ((AutoController)(object)owner).coroutine_joy = null;
    }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentGeneric() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public AutoControllerBoolWaitIterator(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x1AA010 Offset: 0x1A8C10 VA: 0x101AA010 Slot: 5
public void Reset() {
    try {
    if (state == -3 || (uint)(state - 1) < 6)
    {
        state = -1;
        if (owner != null)
        {
            ((AutoController)(object)owner).coroutine_joy = null;
        }
    }
    } catch { state = -1; if (owner != null) { ((AutoController)(object)owner).coroutine_joy = null; } throw; }
}
}


