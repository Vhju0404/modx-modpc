// Class334StaticState — MOD X - H TEAM (ModX_Game).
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


public static class NpcActionScheduler
{
// Fields
public static int actionId; // 0x0
public static long executeTime; // 0x8
public static bool isScheduled; // 0x10

// Methods

// RVA: 0x34B920 Offset: 0x34A520 VA: 0x1034B920
public static void processScheduledAction() {
    long now = mSystem.CurrentTimeMillis();
    if (isScheduled)
    {
        if (executeTime < now)
        {
            isScheduled = false;
            try
            {
                if (0 < actionId)
                {
                    GameScr.getNpcTask().actionPerform(actionId, null);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
}


