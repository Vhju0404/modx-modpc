// StatUpCoroutineIterator — MOD X - H TEAM (ModX_Game).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;


[CompilerGenerated]
public sealed class StatUpCoroutineIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state;
private object current;
public int statIndex;
public AutoStatUpSettings owner;
public int targetValue;
private bool waitingAck;
private int prevStatVal;
private long prevTn;
private long sentAtMs;
private int stallCount;

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

public void Reset() {
    if (state == -3 || (uint)(state - 1) < 5)
    {
        try { return; }
        finally { ClearSlot(); }
    }
}

[DebuggerHidden]
public StatUpCoroutineIterator(int a) {
    state = a;
}

[DebuggerHidden]
public void Dispose() {
    ClearSlot();
}

private void ClearSlot() {
    state = -1;
    waitingAck = false;
    if (owner != null && owner.coroutines != null && statIndex >= 0 && statIndex < owner.coroutines.Length)
    {
        owner.coroutines[statIndex] = null;
    }
}

public bool MoveNext() {
    try
    {
        AutoStatUpSettings settings = owner;
        if (settings == null || statIndex < 0 || statIndex > 4)
        {
            Dispose();
            return false;
        }
        Char me = Char.GetChar();
        Service svc = Service.GetInstance();
        if (me == null || svc == null)
        {
            Dispose();
            return false;
        }

        if (state == 0)
        {
            waitingAck = false;
            stallCount = 0;
            state = statIndex + 1;
        }

        int curVal = settings.GetCurrentStatValue(me, statIndex);
        if (curVal >= targetValue)
        {
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage(
                    string.Concat("Đã Cộng Xong ", StatUpMathHelper.GetStatDisplayName(statIndex), " Tới ", curVal.ToString("N0"), "!"), 0);
            }
            Dispose();
            return false;
        }

        long nowMs = TimeUtils.GetCurrentTimeMillis();
        if (waitingAck)
        {
            if (curVal == prevStatVal && me.expPercent == prevTn)
            {
                if (nowMs - sentAtMs < 1200L)
                {
                    current = new WaitForSecondsRealtime(0.08f);
                    return true;
                }
                stallCount++;
                if (stallCount >= 3)
                {
                    if (GameScr.ds_hvx != null)
                    {
                        GameScr.ds_hvx.HandleSystemMessage(
                            string.Concat("Dừng Cộng ", StatUpMathHelper.GetStatDisplayName(statIndex), " (Đạt Giới Hạn Hoặc Mạng Chậm)!"), 0);
                    }
                    Dispose();
                    return false;
                }
            }
            else
            {
                stallCount = 0;
            }
            waitingAck = false;
        }

        int avail = settings.CalcAvailablePoints(statIndex);
        int step = StatUpMathHelper.PickPotentialStep(statIndex, curVal, targetValue, avail);
        if (step <= 0)
        {
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage(
                    string.Concat("Không Đủ Tiềm Năng Để Nâng ", StatUpMathHelper.GetStatDisplayName(statIndex), "!"), 0);
            }
            Dispose();
            return false;
        }

        prevStatVal = curVal;
        prevTn = me.expPercent;
        sentAtMs = nowMs;
        waitingAck = true;
        svc.sendUpPotential(statIndex, step);
        current = new WaitForSecondsRealtime(0.12f);
        state = statIndex + 1;
        return true;
    }
    catch
    {
        Reset();
        throw;
    }
}

[DebuggerHidden]
private object GetCurrent() {
    return current;
}

[DebuggerHidden]
private object GetCurrentGeneric() {
    return current;
}
}
