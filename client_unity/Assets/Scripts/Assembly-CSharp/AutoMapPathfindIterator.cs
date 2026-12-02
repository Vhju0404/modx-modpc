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
public sealed class AutoMapPathfindIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoMapEngine owner; // 0x10
public int targetMapId; // 0x14
private long startTime; // 0x18
private int stepWaitMillis; // 0x20
private StepBase currentStep; // 0x24
private List<StepBase> steps; // 0x28
private int stepMapId; // 0x2C
private int waitTicks; // 0x30

// Properties
public object Current { get { return current; } }
private object CurrentAlt { get { return current; } }

// Methods

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public AutoMapPathfindIterator(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// RVA: 0x3F7C70 Offset: 0x3F6870 VA: 0x103F7C70 Slot: 5
public void Dispose() {
    try {
    int local_10;
    int local_8;
    int puStack_c;
  if ((state == -3) || (uint)(state - 1) < 7) {
    local_8 = unchecked((int)0xffffffff);
    Reset();
  }
  return;
    } catch { Reset(); throw; }
}

// RVA: 0x3F7D00 Offset: 0x3F6900 VA: 0x103F7D00
public void Reset() {
    state = -1;
    AutoMapEngine eng = owner;
    if (eng != null && eng.targetMapId == targetMapId)
    {
        eng.targetMapId = -1;
        eng.runningCoroutine = null;
        eng.steps = null;
    }
    if (GameCanvas.panel != null && ((Panel)(object)GameCanvas.panel).isShow)
    {
        ((Panel)(object)GameCanvas.panel).doFireMapTrans();
    }
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 4
private object GetCurrent() {
  return current;
}

[DebuggerHidden]
// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 7
private object GetCurrentGeneric() {
  return current;
}

// RVA: 0x3F6AB0 Offset: 0x3F56B0 VA: 0x103F6AB0 Slot: 6
public bool MoveNext() {
    try {
    AutoMapEngine eng = owner;
    if (eng == null)
    {
        Reset();
        return false;
    }
    switch (state)
    {
        case 0:
            state = -1;
            state = -3;
            eng.steps = null;
            eng.captions = null;
            eng.labels = null;
            eng.visitedTracker = null;
            startTime = TimeUtils.GetCurrentTimeMillis();
            break;
        case 1:
            state = -3;
            goto AfterRemain;
        case 2:
            state = -3;
            goto YieldIntJen;
        case 3:
            state = -3;
            goto StepsSection;
        case 4:
            state = -3;
            waitTicks = 0;
            goto WaitCaptions;
        case 5:
            state = -3;
            waitTicks = waitTicks + 1;
            goto WaitCaptions;
        case 6:
            state = -3;
            waitTicks = waitTicks + 1;
            goto CheckStep6;
        case 7:
            state = -3;
            break;
        default:
            return false;
    }
    if (TileMap.mapID == targetMapId)
    {
        Reset();
        return false;
    }
    if (eng.targetMapId != targetMapId)
    {
        Reset();
        return false;
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    if (now - startTime > 120000)
    {
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage("Đã Hủy Tìm Đường Do Quá 180 Giây Không Thể Đến Đích", 0);
        }
        Reset();
        return false;
    }
    stepWaitMillis = eng.mapLoadDelayMs != null ? eng.mapLoadDelayMs.value : 500;
    if (stepWaitMillis < 100)
    {
        stepWaitMillis = 100;
    }
    Char me = Char.GetChar();
    if (me == null)
    {
        goto YieldIntJen;
    }
    if (me.currentMovePoint != null)
    {
        me.currentMovePoint.removeAllElements();
    }
    me.eProtect = null;
    GameScr gs = GameScr.getNpcTask();
    if (gs != null)
    {
        gs.autoFireState = 0;
    }
    GameScr.focusAttackActive = false;
    long remain = eng.lastMapLoadTime + stepWaitMillis - now;
    if (remain > 0)
    {
        float secs = (float)remain / 1000f;
        if (0f < secs)
        {
            current = new WaitForSecondsRealtime(secs);
            state = 1;
            return true;
        }
    }
    AfterRemain:
    if (eng.IsMapLoadingSafe())
    {
        goto YieldIntJen;
    }
    if (GameCanvas.currentScreen is TransportScr)
    {
        goto YieldIntJen;
    }
    Char meNow = Char.GetChar();
    if (meNow == null)
    {
        goto YieldIntJen;
    }
    if (meNow.meDead)
    {
        if (Service.GetInstance() != null)
        {
            Service.GetInstance().getQuayso();
        }
        eng.steps = null;
        eng.captions = null;
        if (eng.visitedTracker != null && eng.visitedTracker.ids != null)
        {
            eng.visitedTracker.ids.Clear();
        }
        current = new WaitForSecondsRealtime(1f);
        state = 2;
        return true;
    }
    if (TileMap.mapID == meNow.planet + 0x15)
    {
        if (AutoController.instance != null && !AutoController.instance.stunTargetsActive)
        {
            bool skip = false;
            if (AutoDailyTaskModule.instance != null && AutoDailyTaskModule.instance.flagEnabled != null && AutoDailyTaskModule.instance.flagEnabled.value)
            {
                if (AutoDailyTaskModule.instance.currentQuest != null && AutoDailyTaskModule.instance.currentQuest.questType == 3)
                {
                    skip = true;
                }
            }
            if (!skip)
            {
                if (eng.pathElapsedTime <= Time.time)
                {
                    if (Service.GetInstance() != null)
                    {
                        Service.GetInstance().openMenu(-1);
                    }
                    eng.pathElapsedTime = Time.time + 0.55f;
                    current = new WaitForSecondsRealtime(0.5f);
                    state = 3;
                    return true;
                }
            }
        }
    }
    StepsSection:
    if (eng.steps == null)
    {
        if (!eng.flagUseNormalCapsule.value && !eng.flagUseSpecialCapsule.value)
        {
            eng.steps = eng.GetSteps(TileMap.mapID, eng.targetMapId, false);
            goto StepsReady;
        }
        if (eng.pathfindAllowed)
        {
            eng.steps = eng.GetSteps(TileMap.mapID, eng.targetMapId, false);
            goto StepsReady;
        }
        steps = null;
        if (!eng.isFutureMap())
        {
            steps = eng.GetSteps(TileMap.mapID, eng.targetMapId, false);
        }
        if (eng.isFutureMap() || steps == null || steps.Count > 3)
        {
            if (eng.visitedTracker == null)
            {
                eng.visitedTracker = new VisitedPlaceTracker();
            }
            if (eng.visitedTracker.ids.Count == 0)
            {
                stepMapId = 0;
                goto CmaCheck;
            }
            goto GetStepsTrue;
        }
        goto StepsFallback;
    }
    goto StepsReady;
    CmaCheck:
    if (eng.captions == null && stepMapId++ < 20)
    {
        if (eng.flagUseSpecialCapsule.value && eng.useItemByTemplateId(0xc2))
        {
            current = new WaitForSecondsRealtime(0.2f);
            state = 4;
            return true;
        }
        if (eng.flagUseNormalCapsule.value && eng.useItemByTemplateId(0xc1))
        {
            current = new WaitForSecondsRealtime(0.2f);
            state = 4;
            return true;
        }
    }
    GetStepsTrue:
    eng.steps = eng.GetSteps(TileMap.mapID, eng.targetMapId, true);
    StepsFallback:
    if (eng.steps == null)
    {
        eng.steps = steps;
    }
    steps = null;
    StepsReady:
    if (eng.steps == null)
    {
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage("Không Tìm Thấy Đường Đi!!!", 0);
        }
        if (eng.futureMapIds == null || !eng.futureMapIds.Contains(targetMapId))
        {
            Reset();
            return false;
        }
        try {
        if (eng.waypointPairs != null)
        {
            for (int i = 0; i < eng.waypointPairs.Length; i++)
            {
                GenericPair<int, WaypointZoneStep> pair = eng.waypointPairs[i];
                if (pair != null && eng.stepsByMap.ContainsKey(pair.jed))
                {
                    eng.stepsByMap[pair.jed].Remove(pair.jee);
                }
            }
        }
        eng.waypointPairs = new GenericPair<int, WaypointZoneStep>[3];
        for (int i = 0; i < eng.waypointPairs.Length; i++)
        {
            WaypointZoneStep step = new WaypointZoneStep(i + 0x1b, 0x66, 0x26, 1);
            GenericPair<int, WaypointZoneStep> pair = new GenericPair<int, WaypointZoneStep>(i + 0x1b, step);
            eng.waypointPairs[i] = pair;
            if (!eng.stepsByMap.ContainsKey(pair.jed))
            {
                eng.stepsByMap.Add(pair.jed, new List<StepBase>());
            }
            eng.stepsByMap[pair.jed].Add(pair.jee);
        }
        } catch { }
        Reset();
        return false;
    }
    currentStep = null;
    int idx = 0;
    List<StepBase> curSteps = eng.steps;
    ScanLoop:
    if (curSteps == null || curSteps.Count - 1 <= idx)
    {
        goto StepPicked;
    }
    StepBase scanStep = curSteps[idx];
    if (scanStep != null && scanStep.state == TileMap.mapID)
    {
        currentStep = curSteps[idx + 1];
        goto StepPicked;
    }
    idx = idx + 1;
    goto ScanLoop;
    StepPicked:
    if (currentStep == null)
    {
        eng.steps = null;
        eng.captions = null;
        if (eng.visitedTracker != null && eng.visitedTracker.ids != null)
        {
            eng.visitedTracker.ids.Clear();
        }
        currentStep = null;
        goto YieldIntJen;
    }
    stepMapId = TileMap.mapID;
    currentStep.Next();
    waitTicks = 0;
    CheckStep6:
    if (waitTicks < 10 && TileMap.mapID == stepMapId && eng.steps != null && currentStep != null && TimeUtils.GetCurrentTimeMillis() - startTime <= 120000)
    {
        if (currentStep.IsComplete())
        {
            currentStep.Next();
            waitTicks = 0;
        }
        current = new WaitForSecondsRealtime(0.1f);
        state = 6;
        return true;
    }
    currentStep = null;
    goto YieldIntJen;
    WaitCaptions:
    if (waitTicks > 9)
    {
        goto CmaCheck;
    }
    if (eng.captions == null)
    {
        current = new WaitForSecondsRealtime(0.1f);
        state = 5;
        return true;
    }
    goto GetStepsTrue;
    YieldIntJen:
    current = new WaitForSecondsRealtime((float)stepWaitMillis / 1000f);
    state = 7;
    return true;
    } catch { Dispose(); throw; }
}
}


