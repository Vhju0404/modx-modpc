// HkSkillCoroutine — MOD X - H TEAM (ModX_Game).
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
public sealed class HkSkillCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
private Skill skill; // 0x14
private Char target; // 0x18
private int waitCount; // 0x1C


// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkSkillCoroutine(int a) {
  state = a;
  return;
}

// RVA: 0x1A2110 Offset: 0x1A0D10 VA: 0x101A2110 Slot: 6
public bool MoveNext() {
    try {
    Char me = Char.GetChar();
    AutoCombatModule acm = (AutoCombatModule)(object)AutoCombatModule.instance;
    if (me == null || acm == null)
    {
        Reset();
        return false;
    }
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            skill = acm.GetSkillByIndex(20);
            if (skill == null)
            {
                Reset();
                return false;
            }
            if (me.myskill != skill)
            {
                GameScr scr0 = GameScr.getNpcTask();
                if (scr0 != null)
                {
                    scr0.UseSkill(skill, true);
                }
                current = new WaitForSecondsRealtime(0.1f);
                state = 1;
                return true;
            }
            break;
        case 1:
            state = -3;
            break;
        case 2:
            state = -3;
            waitCount = waitCount + 1;
            goto WaitLoop;
        case 3:
            state = -3;
            if (skill != null)
            {
                skill.lastTimeUseThisSkill = mSystem.CurrentTimeMillis();
            }
            acm.SendSkillPacket(target);
            skill = null;
            target = null;
            Reset();
            return false;
        default:
            return false;
    }
    if (skill != null)
    {
        skill.lastTimeUseThisSkill = mSystem.CurrentTimeMillis();
    }
    target = me.charFocus;
    if (target != null)
    {
        me.cx = target.cx;
        me.cy = target.cy;
        me.eProtect = null;
    }
    me.autoBlockFlagA = true;
    acm.SendSkillPacket(target);
    waitCount = 0;
    WaitLoop:
    if (waitCount < 5 && target != null && !target.hasStatusEff1)
    {
        current = new WaitForSecondsRealtime(0.1f);
        state = 2;
        return true;
    }
    skill = acm.GetSkillByIndex(1);
    if (skill == null)
    {
        Reset();
        return false;
    }
    if (me.myskill == skill)
    {
        skill.lastTimeUseThisSkill = mSystem.CurrentTimeMillis();
        acm.SendSkillPacket(target);
        skill = null;
        target = null;
        Reset();
        return false;
    }
    GameScr scr = GameScr.getNpcTask();
    if (scr != null)
    {
        scr.UseSkill(skill, true);
    }
    current = new WaitForSecondsRealtime(0.1f);
    state = 3;
    return true;
    } catch { Dispose(); throw; }
}

[DebuggerHidden]
// RVA: 0x1A2750 Offset: 0x1A1350 VA: 0x101A2750 Slot: 5
public void Dispose() {
    if (state == -3 || (uint)(state - 1) < 3)
    {
        try { }
        finally
        {
            state = -1;
            AutoController ac = (AutoController)(object)owner;
            if (ac != null)
            {
                ac.coroutine_jpu = null;
                ac.HandleMenuCommand(122);
            }
        }
    }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
object IEnumerator.Current
{
  get { return current; }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
object IEnumerator<object>.Current
{
  get { return current; }
}

// RVA: 0x1A2820 Offset: 0x1A1420 VA: 0x101A2820
public void Reset() {
    state = -1;
    AutoController ac = (AutoController)(object)owner;
    if (ac != null)
    {
        ac.coroutine_jpu = null;
        ac.HandleMenuCommand(122);
    }
}
}


