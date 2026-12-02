// TimeUtils — MOD X - H TEAM (ModX_Game).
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


public class TimeUtils
{
// Methods

// RVA: 0x1E3D10 Offset: 0x1E2910 VA: 0x101E3D10
public static void RunActionDelayed(Action a) {
    ActionClosure closure = new ActionClosure();
    closure.action = a;
    Thread thread = new Thread(new ThreadStart(closure.Invoke));
    thread.IsBackground = true;
    thread.Start();
}

// RVA: 0x1E3F10 Offset: 0x1E2B10 VA: 0x101E3F10
public static string FormatDurationFull(long a) {
    if (a < 10001)
    {
        double num = (double)a / 1000.0;
        string text;
        if (a < 1001)
        {
            text = num.ToString("0.00");
        }
        else
        {
            text = num.ToString("0.0");
        }
        return text.Replace(",", ".");
    }
    return (a / 1000).ToString();
}

// RVA: 0x1E3C40 Offset: 0x1E2840 VA: 0x101E3C40
public static void RunActionAfter(Action a, int b) {
    TimedActionClosure closure = new TimedActionClosure();
    closure.action = a;
    closure.delay = b;
    Thread thread = new Thread(new ThreadStart(closure.Invoke));
    thread.IsBackground = true;
    thread.Start();
}

// RVA: 0x1E41C0 Offset: 0x1E2DC0 VA: 0x101E41C0
public static long GetCurrentTimeMillis() {
    return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}

// RVA: 0x1E3DE0 Offset: 0x1E29E0 VA: 0x101E3DE0
public static string FormatNumberText(string a) {
    string path = "res/x" + mGraphics.zoomLevel.ToString() + "/ue/" + a;
    TextAsset asset = (TextAsset)Resources.Load(path, typeof(TextAsset));
    return asset != null ? asset.ToString() : string.Empty;
}

// RVA: 0x1E4080 Offset: 0x1E2C80 VA: 0x101E4080
public static string FormatDuration(long a) {
    if (a > 299999)
    {
        return (a / 60000).ToString() + " phút";
    }
    return (a / 1000).ToString() + " giây";
}

// RVA: 0x1E4230 Offset: 0x1E2E30 VA: 0x101E4230
public static string FormatDurationCompact(long a) {
    TimeSpan timeSpan = TimeSpan.FromMilliseconds((double)a);
    if (timeSpan.Days > 0)
    {
        string text = string.Format("{0}d", timeSpan.Days);
        if (timeSpan.Hours > 0)
        {
            text = string.Concat(text, string.Format(" {0}h", timeSpan.Hours));
        }
        return text;
    }
    if (a > 3599999)
    {
        return string.Format("{0}h {1}m", timeSpan.Hours, timeSpan.Minutes);
    }
    if (a > 59999)
    {
        if (timeSpan.Seconds != 0)
        {
            return string.Format("{0}m {1}s", timeSpan.Minutes, timeSpan.Seconds);
        }
        return string.Format("{0}m", timeSpan.Minutes);
    }
    return string.Format("{0}s", timeSpan.Seconds);
}
}


