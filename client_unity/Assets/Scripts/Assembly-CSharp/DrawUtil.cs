// DrawUtil — MOD X - H TEAM (ModX_Game).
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


public class DrawUtil
{
// Fields
public static int boxFillColor = 15787715; // 0x0
public static int boxBorderColor = 16383818; // 0x4
public static int boxShadowColor = 3937280; // 0x8
public static int boxHighlightColor = 15224576; // 0xC
public static int boxTitleColor = 16777215; // 0x10
public static Image dl_lvw; // 0x14
public static Image dl_lvx; // 0x18
public static Image dl_lvy; // 0x1C
public static Image dl_lvz; // 0x20
public static Image dl_lwa; // 0x24
public static Image dl_lwb; // 0x28
public static Image dl_lwc; // 0x2C
public static Image dl_lwd; // 0x30
public static Image dl_lwe; // 0x34
public static Image dl_lwf; // 0x38
public static Image dl_lwg; // 0x3C
public static Image[] dlArray_lwh = new Image[2]; // 0x40
public static Image[] dlArray_lwi = new Image[2]; // 0x44
public static Image[] dlArray_lwj = new Image[6]; // 0x48
public static int bottomMargin = 24; // 0x4C
public static int tempTextWidth = 0; // 0x50
public int[] intArray_lwm; // 0x8
public static Image dl_lwn = GameCanvas.LoadImage("/mainImage/myTexture2dcheck.png"); // 0x54

// Methods

// RVA: 0x24EEF0 Offset: 0x24DAF0 VA: 0x1024EEF0
public void DrawPanel(mGraphics a, Command b, Command c, Command d) {
    if (b != null)
    {
        DrawUtil.tempTextWidth = mFont.tahoma_7b_dark.GetTextWidth(b.caption);
        if (0 < DrawUtil.tempTextWidth)
        {
            if (b.x < 0 || b.y < 1)
            {
                Image imgB = mScreen.keyTouch == 0 ? GameScr.dl_hvm : GameScr.dl_hvl;
                a.DrawImageCentered(imgB, 1, GameCanvas.h - mScreen.cmdH - 1, 0);
                mFont.tahoma_7b_dark.drawString(a, b.caption, 0x23, GameCanvas.h - mScreen.cmdH + 6, 2);
            }
            else
            {
                b.paint(a);
            }
        }
    }
    if (c != null)
    {
        DrawUtil.tempTextWidth = mFont.tahoma_7b_dark.GetTextWidth(c.caption);
        if (0 < DrawUtil.tempTextWidth)
        {
            if (c.x < 1 || c.y < 1)
            {
                Image imgC = mScreen.keyTouch == 1 ? GameScr.dl_hvm : GameScr.dl_hvl;
                a.DrawImageCentered(imgC, GameCanvas.hw - 0x23, GameCanvas.h - mScreen.cmdH - 1, 0);
                mFont.tahoma_7b_dark.drawString(a, c.caption, GameCanvas.hw, GameCanvas.h - mScreen.cmdH + 6, 2);
            }
            else
            {
                c.paint(a);
            }
        }
    }
    if (d != null)
    {
        DrawUtil.tempTextWidth = mFont.tahoma_7b_dark.GetTextWidth(d.caption);
        if (0 < DrawUtil.tempTextWidth)
        {
            if (d.x < 1 || d.y < 1)
            {
                Image imgD = mScreen.keyTouch == 2 ? GameScr.dl_hvm : GameScr.dl_hvl;
                a.DrawImageCentered(imgD, GameCanvas.w - 0x47, GameCanvas.h - mScreen.cmdH - 1, 0);
                mFont.tahoma_7b_dark.drawString(a, d.caption, GameCanvas.w - 0x23, GameCanvas.h - mScreen.cmdH + 6, 2);
            }
            else
            {
                d.paint(a);
            }
        }
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void paintDefaultBg(mGraphics a) {
  return;
}

// RVA: 0x24F3E0 Offset: 0x24DFE0 VA: 0x1024F3E0
public void DrawTextLines(mGraphics a, int b, int c, int d, int e, string[] f) {
    DrawBoxAlt(b, c, d, e, a);
    int var3 = 0;
    int num1 = mFont.tahoma_8b.GetFontHeight();
    num1 = (c - num1) + 0x14;
    while (true) {
        if (f.Length <= var3) {
            return;
        }
        mFont.tahoma_8b.drawString(a, f[var3], d / 2 + b, num1, 2);
        var3 = var3 + 1;
        num1 = num1 + mFont.tahoma_8b.GetFontHeight();
    }
}

// RVA: 0x24ED20 Offset: 0x24D920 VA: 0x1024ED20
public DrawUtil() {
  intArray_lwm = new int[7] { 15970400, 13479911, 2250052, 16374659, 15906669, 12931125, 3108954 };
  return;
}

// RVA: 0x24ED90 Offset: 0x24D990 VA: 0x1024ED90
public static void InitImages() {
    for (int i = 0; i < DrawUtil.dlArray_lwj.Length; i++)
    {
        int num = i + 1;
        DrawUtil.dlArray_lwj[i] = GameCanvas.LoadImage(string.Concat("/mainImage/myTexture2dgoc", num.ToString(), ".png"));
    }
}

// RVA: 0x24FFB0 Offset: 0x24EBB0 VA: 0x1024FFB0
public void DrawBoxSmall(int a, int b, int c, int d, mGraphics e) {
    e.SetGray(0x165b56);
    e.FillRect(a, b, c, d);
    e.SetGray(0xdac9b4);
    e.FillRect(a + 1, b + 1, c + -2, d + -2);
}

// RVA: 0x24FD20 Offset: 0x24E920 VA: 0x1024FD20
public void DrawBoxAlt(int a, int b, int c, int d, mGraphics e) {
    e.SetGray(0xce5e0c);
    e.DrawLine(a + 6, b, c + -0xc, d);
    e.DrawLine(a, b + 6, c, d + -0xc);
    e.DrawLine(a + 7, b + 1, c + -0xe, d + -2);
    e.DrawLine(a + 1, b + 7, c + -2, d + -0xe);
    e.SetGray(0xdac9b4);
    e.FillRect(a + 8, b + 2, c + -0x10, d + -3);
    e.FillRect(a + 2, b + 8, c + -3, d + -0xe);
    e.DrawImageSimple(GameCanvas.imgBorder[2], a, b, mGraphics.TOP | mGraphics.LEFT);
    e.DrawImageClipFlipped(GameCanvas.imgBorder[2], 0, 0, 0x10, 0x10, 2, c + 1 + a, b, GraphicsAnchors.anchorTopRight);
    e.DrawImageClipFlipped(GameCanvas.imgBorder[2], 0, 0, 0x10, 0x10, 1, a, d + 1 + b, GraphicsAnchors.anchorBottomLeft);
    e.DrawImageClipFlipped(GameCanvas.imgBorder[2], 0, 0, 0x10, 0x10, 3, c + a + 1, d + b + 1, GraphicsAnchors.anchorBottomRight);
}

// RVA: 0x24F4F0 Offset: 0x24E0F0 VA: 0x1024F4F0
public void DrawBox(int a, int b, int c, int d, mGraphics e) {
    if (Main.isResBase == false)
    {
        e.SetGray(0x5d908d);
        e.DrawRectOutline(a + 0x12, b, (c - 0x24) / 2 - 0x20, d);
        e.DrawRectOutline((c - 0x24) / 2 + 0x32 + a, b, (c - 0x24) / 2 - 0x16, d);
        e.DrawRectOutline(a, b + 8, c, d - 0x11);
        e.SetGray(0xc6f3f0);
        e.DrawRectOutline(a + 0x12, b + 3, (c - 0x24) / 2 - 0x20, d - 4);
        e.DrawRectOutline((c - 0x24) / 2 + 0x31 + a, b + 3, (c - 0x26) / 2 - 0x16, d - 4);
        e.DrawRectOutline(a + 1, b + 6, c - 1, d - 0xb);
        e.SetGray(0x96e6e1);
        e.DrawRectOutline(a + 0x12, b + 1, (c - 0x24) / 2 - 0x20, 2);
        e.DrawRectOutline((c - 0x24) / 2 + 0x32 + a, b + 1, (c - 0x24) / 2 - 0xc, 2);
        e.DrawRectOutline(a + 0x12, d - 2 + b, (c - 0x24) / 2 - 0x1f, 2);
        e.DrawRectOutline((c - 0x24) / 2 + 0x32 + a, d - 2 + b, (c - 0x24) / 2 - 0x1f, 2);
        e.DrawRectOutline(a + 1, b + 0xb, 2, d - 0x12);
        e.DrawRectOutline(c - 2 + a, b + 0xb, 2, d - 0x12);
        e.drawImage(DrawUtil.dlArray_lwj[0], a - 3, b - 2, mGraphics.TOP | mGraphics.LEFT);
        e.drawImage(DrawUtil.dlArray_lwj[2], c + 3 + a, b - 2, GraphicsAnchors.anchorTopRight);
        e.drawImage(DrawUtil.dlArray_lwj[1], a - 3, d + 3 + b, GraphicsAnchors.anchorBottomLeft);
        e.drawImage(DrawUtil.dlArray_lwj[3], c + 4 + a, d + 2 + b, GraphicsAnchors.anchorBottomRight);
        e.drawImage(DrawUtil.dlArray_lwj[4], c / 2 + a, b, GraphicsAnchors.anchorTopCenter);
        e.drawImage(DrawUtil.dlArray_lwj[5], c / 2 + a, d + 1 + b, GraphicsAnchors.anchorBottomCenter);
    }
    else
    {
        e.SetGray(0x8e855b);
        e.DrawLine(a + 0x12, b, (c - 0x24) / 2 - 0x20, d);
        e.DrawLine((c - 0x24) / 2 + 0x32 + a, b, (c - 0x24) / 2 - 0x16, d);
        e.DrawLine(a, b + 8, c, d - 0x11);
        e.SetGray(DrawUtil.boxFillColor);
        e.FillRect(a + 0x12, b + 3, (c - 0x24) / 2 - 0x20, d - 4);
        e.FillRect((c - 0x24) / 2 + 0x31 + a, b + 3, (c - 0x26) / 2 - 0x16, d - 4);
        e.FillRect(a + 1, b + 6, c - 1, d - 0xb);
        e.SetGray(0xdfd08f);
        e.FillRect(a + 0x12, b + 1, (c - 0x24) / 2 - 0x20, 2);
        e.FillRect((c - 0x24) / 2 + 0x32 + a, b + 1, (c - 0x24) / 2 - 0xc, 2);
        e.FillRect(a + 0x12, d - 2 + b, (c - 0x24) / 2 - 0x1f, 2);
        e.FillRect((c - 0x24) / 2 + 0x32 + a, d - 2 + b, (c - 0x24) / 2 - 0x1f, 2);
        e.FillRect(a + 1, b + 0xb, 2, d - 0x12);
        e.FillRect(c - 2 + a, b + 0xb, 2, d - 0x12);
        e.DrawImageSimple(DrawUtil.dlArray_lwj[0], a - 3, b - 2, mGraphics.TOP | mGraphics.LEFT);
        e.DrawImageSimple(DrawUtil.dlArray_lwj[2], c + 3 + a, b - 2, GraphicsAnchors.anchorTopRight);
        e.DrawImageSimple(DrawUtil.dlArray_lwj[1], a - 3, d + 3 + b, GraphicsAnchors.anchorBottomLeft);
        e.DrawImageSimple(DrawUtil.dlArray_lwj[3], c + 4 + a, d + 2 + b, GraphicsAnchors.anchorBottomRight);
        e.DrawImageSimple(DrawUtil.dlArray_lwj[4], c / 2 + a, b, GraphicsAnchors.anchorTopCenter);
        e.DrawImageSimple(DrawUtil.dlArray_lwj[5], c / 2 + a, d + 1 + b, GraphicsAnchors.anchorBottomCenter);
    }
}

// RVA: 0x24EB90 Offset: 0x24D790 VA: 0x1024EB90
static DrawUtil() { }
}


