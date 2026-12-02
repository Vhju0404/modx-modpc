// Class331TextUtil — MOD X - H TEAM (ModX_Game).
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


public static class ScrollingText
{
// Fields
public static int scrollOffset; // 0x0
public static int scrollDelayCount; // 0x4
public static int cachedTextWidth; // 0x8
public static bool scrollReturning; // 0xC
public static string lastText = string.Empty; // 0x10

// Methods

// RVA: 0x346200 Offset: 0x344E00 VA: 0x10346200
public static void resetScroll() {
  ScrollingText.scrollOffset = 0;
  ScrollingText.scrollDelayCount = 0;
  ScrollingText.scrollReturning = 0 != 0;
  return;
}

// RVA: 0x346260 Offset: 0x344E60 VA: 0x10346260
public static void DrawText(mGraphics a, string b, int c, int d, int e, int f, mFont g) {
    if (g == null) return;
    if (b == null) b = string.Empty;
    if (lastText == null) lastText = string.Empty;
    int textWidth = g.GetTextWidth(b);
    if (cachedTextWidth != textWidth || !lastText.Equals(b))
    {
        lastText = b;
        scrollOffset = 0;
        cachedTextWidth = g.GetTextWidth(b);
        scrollReturning = false;
        scrollDelayCount = 0;
    }
    a.setClip(c, d, e, f);
    int drawX;
    int align;
    if (e < cachedTextWidth)
    {
        drawX = -scrollOffset;
        align = 0;
    }
    else
    {
        align = 2;
        drawX = e / 2;
    }
    g.drawString(a, b, drawX + c, d, align);
    GameCanvas.PaintShadow(a);
    if (e < cachedTextWidth)
    {
        if (!scrollReturning)
        {
            scrollDelayCount = scrollDelayCount + 1;
            if (0x32 < scrollDelayCount)
            {
                scrollOffset = scrollOffset + 1;
                if (cachedTextWidth <= scrollOffset)
                {
                    scrollDelayCount = 0;
                    scrollOffset = 0x1e - e;
                    scrollReturning = true;
                    return;
                }
            }
        }
        else
        {
            if (scrollOffset < 0)
            {
                scrollOffset = ((scrollOffset + e) >> 1) + scrollOffset;
            }
            if (0 < scrollOffset)
            {
                scrollOffset = 0;
            }
            if (scrollOffset == 0)
            {
                scrollDelayCount = scrollDelayCount + 1;
                if (scrollDelayCount == 0x32)
                {
                    scrollDelayCount = 0;
                    scrollReturning = false;
                }
            }
        }
    }
}

// RVA: 0x3461A0 Offset: 0x344DA0 VA: 0x103461A0
static ScrollingText() { }
}


