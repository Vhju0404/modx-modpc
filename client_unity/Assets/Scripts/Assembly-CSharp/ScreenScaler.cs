// ScreenScaler — MOD X - H TEAM (ModX_Game).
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


public class ScreenScaler
{
// Fields
public static bool enabled_mum; // 0x0
public static float scaleX_mun; // 0x4
public static float scaleY_muo; // 0x8
private static List<Matrix4x4> matrixStack = new List<Matrix4x4>(); // 0xC

// Methods

// RVA: 0x25E120 Offset: 0x25CD20 VA: 0x1025E120
static ScreenScaler() { }

// RVA: 0x25E190 Offset: 0x25CD90 VA: 0x1025E190
public static void ApplyScale() {
    mSystem.println("Init Scale GUI: Screen.w=" + Screen.width + " Screen.h=" + Screen.height);
    scaleX_mun = Screen.width;
    scaleY_muo = Screen.height;
    enabled_mum = false;
    _ = Screen.width;
}
}


