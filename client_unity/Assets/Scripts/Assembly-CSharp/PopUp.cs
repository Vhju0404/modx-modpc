// TextBoxWidget — MOD X - H TEAM (ModX_Game).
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


public class PopUp
{
// Fields
public static MyVector vPopups = new MyVector(); // 0x0
public int sayWidth; // 0x8
public int sayRun; // 0xC
public string[] lines; // 0x10
public int cx; // 0x14
public int cy; // 0x18
public int cw; // 0x1C
public int ch; // 0x20
public bool isWayPoint; // 0x24
public int tDelay; // 0x28
public int timeDelay; // 0x2C
public Command command; // 0x30
public bool isPaint; // 0x34
public bool isHide; // 0x35
public static Image goc; // 0x4
public static Image imgPopUp; // 0x8
public static Image imgPopUp2; // 0xC

// Methods

// RVA: 0x252590 Offset: 0x251190 VA: 0x10252590
public void SetLines(string[] a, int b, int c) {
    int num1;
    int num3;
  sayWidth = 0;
  for (int i = 0; i < a.Length; i++) {
    int w = mFont.tahoma_7b_dark.GetTextWidth(a[i]);
    if (sayWidth < w) sayWidth = w;
  }
    lines = a;
    sayWidth = sayWidth + 0x14;
    sayRun = 7;
    num3 = (b - sayWidth / 2) + -1;
    cx = num3;
      cy = c + lines.Length * -0xc + -0x12;
      num1 = sayWidth + 2;
      cw = num1;
        ch = lines.Length * 0xc + 0xd;
        if (num1 != (num1 / 10) * 10) {
          num1 = cw;
          do {
            num1 = num1 + 1;
          } while (num1 != (num1 / 10) * 10);
          cw = num1;
        }
        if (ch != (ch / 10) * 10) {
          num1 = ch;
          do {
            num1 = num1 + 1;
          } while (num1 != (num1 / 10) * 10);
          ch = num1;
        }
        if ((uint)b < 0x19) {
          cx = cw / 2 + 0x1e + num3;
        }
        if ((int)b <= TileMap.mapTileWidth * 0x18) {
          if (TileMap.mapTileWidth * 0x18 + -0x18 <= (int)b) {
            cx = (cx - cw / 2) + -6;
          }
        }
        if (cx < 0x1f) {
          num3 = cx;
          do {
            num3 = num3 + 2;
          } while (num3 < 0x1f);
          cx = num3;
        }
        while (true) {
          num3 = cx;
          num1 = cw;
          if (num1 + num3 < TileMap.mapTileWidth * 0x18 + -0x1e) break;
          cx = cx + -2;
        }
        return;
}

// RVA: 0x252380 Offset: 0x250F80 VA: 0x10252380
public static void loadBg() {
    if (PopUp.goc == null)
    {
        PopUp.goc = GameCanvas.LoadImage("/mainImage/myTexture2dbd3.png");
    }
    if (PopUp.imgPopUp == null)
    {
        PopUp.imgPopUp = GameCanvas.LoadImage("/mainImage/myTexture2dimgPopup.png");
    }
    if (PopUp.imgPopUp2 == null)
    {
        PopUp.imgPopUp2 = GameCanvas.LoadImage("/mainImage/myTexture2dimgPopup2.png");
    }
}

// RVA: 0x2538F0 Offset: 0x2524F0 VA: 0x102538F0
public static void addPopUp(mGraphics a) {
    for (int i = 0; i < PopUp.vPopups.Size(); i++)
    {
        ((PopUp)PopUp.vPopups.Get(i)).PaintContent(a);
    }
}

// RVA: 0x2531A0 Offset: 0x251DA0 VA: 0x102531A0
public void PaintContent(mGraphics a) {
    if (!isPaint || lines == null)
    {
        return;
    }
    if (ChatPopup.currChatPopup != null)
    {
        return;
    }
    if (isHide)
    {
        return;
    }
    int fill;
    int alpha;
    if (timeDelay == 0)
    {
        fill = 0;
        alpha = 0x4d;
    }
    else
    {
        fill = 0xffffff;
        alpha = 0x5a;
    }
    a.FillRectBordered(cx, cy - GameCanvas.transY, cw, ch, fill, alpha);
    for (int i = 0; i < lines.Length; i++)
    {
        mFont font;
        if (timeDelay == 0)
        {
            font = mFont.tahoma_7b_white;
        }
        else
        {
            font = mFont.tahoma_7b_green2;
        }
        font.drawString(a, lines[i], cw / 2 + cx, ch / 2 + ((i * 2 - lines.Length) * 6 - GameCanvas.transY) + cy, 2);
    }
}

// RVA: 0x2539E0 Offset: 0x2525E0 VA: 0x102539E0
public static void ClearAll() {
    for (int i = 0; i < PopUp.vPopups.Size(); i++)
    {
        ((PopUp)PopUp.vPopups.Get(i)).update();
    }
}

// RVA: 0x252080 Offset: 0x250C80 VA: 0x10252080
static PopUp() { }

// RVA: 0x2528F0 Offset: 0x2514F0 VA: 0x102528F0
public static void paintPopUp(mGraphics a, int b, int c, int d, int e, int f, bool g) {
    if (!Main.isResBase)
    {
        if (!g)
        {
            a.SetGray(0);
            a.DrawRectOutline(b + 6, c, d - 0xd, e);
            a.DrawRectOutline(b, c + 6, d, e - 0xb);
            a.SetGray(f);
            a.DrawRectOutline(b + 6, c + 1, d - 0xc, e - 2);
            a.DrawRectOutline(b + 1, c + 6, d - 2, e - 0xc);
            a.DrawImageClipAlt(PopUp.goc, 0, 0, 7, 6, 0, b, c, 0);
            a.DrawImageClipAlt(PopUp.goc, 0, 0, 7, 6, 2, d - 7 + b, c, 0);
            a.DrawImageClipAlt(PopUp.goc, 0, 0, 7, 6, 1, b, e - 6 + c, 0);
            a.DrawImageClipAlt(PopUp.goc, 0, 0, 7, 6, 3, d - 7 + b, e - 6 + c, 0);
            return;
        }
        Image img = (f == 1) ? PopUp.imgPopUp2 : PopUp.imgPopUp;
        a.DrawImageClipAlt(img, 0, 0, 10, 10, 0, b, c, 0);
        a.DrawImageClipAlt(img, 0, 0x14, 10, 10, 0, d - 10 + b, c, 0);
        a.DrawImageClipAlt(img, 0, 0x32, 10, 10, 0, b, e - 10 + c, 0);
        a.DrawImageClipAlt(img, 0, 0x46, 10, 10, 0, d - 10 + b, e - 10 + c, 0);
        int nx = (d - 0x14) / 10;
        int countX = nx + 1;
        if (d - 0x14 == nx * 10)
        {
            countX = nx;
        }
        int ny = (e - 0x14) / 10;
        int countY = ny + 1;
        if (e - 0x14 == ny * 10)
        {
            countY = ny;
        }
        for (int i = 0; i < countX; i++)
        {
            a.DrawImageClipAlt(img, 0, 10, 10, 10, 0, b + 10 + i * 10, c, 0);
        }
        for (int i = 0; i < countY; i++)
        {
            a.DrawImageClipAlt(img, 0, 0x1e, 10, 10, 0, b, c + 10 + i * 10, 0);
        }
        for (int i = 0; i < countX; i++)
        {
            a.DrawImageClipAlt(img, 0, 0x3c, 10, 10, 0, b + 10 + i * 10, e - 10 + c, 0);
        }
        for (int i = 0; i < countY; i++)
        {
            a.DrawImageClipAlt(img, 0, 0x28, 10, 10, 0, d - 10 + b, c + 10 + i * 10, 0);
        }
        int color = 0xd0f5f3;
        if (f == 1)
        {
            color = 0xd9c9ff;
        }
        a.SetGray(color);
        a.DrawRectOutline(b + 10, c + 10, d - 0x14, e - 0x14);
        return;
    }
    if (!g)
    {
        a.SetGray(0);
        a.FillRect(b + 6, c, d - 0xd, e);
        a.FillRect(b, c + 6, d, e - 0xb);
        a.SetGray(f);
        a.FillRect(b + 6, c + 1, d - 0xc, e - 2);
        a.FillRect(b + 1, c + 6, d - 2, e - 0xc);
        a.DrawImageClipFlipped(PopUp.goc, 0, 0, 7, 6, 0, b, c, 0);
        a.DrawImageClipFlipped(PopUp.goc, 0, 0, 7, 6, 2, d - 7 + b, c, 0);
        a.DrawImageClipFlipped(PopUp.goc, 0, 0, 7, 6, 1, b, e - 6 + c, 0);
        a.DrawImageClipFlipped(PopUp.goc, 0, 0, 7, 6, 3, d - 7 + b, e - 6 + c, 0);
        return;
    }
    Image img2 = (f == 1) ? PopUp.imgPopUp2 : PopUp.imgPopUp;
    a.DrawImageClipFlipped(img2, 0, 0, 10, 10, 0, b, c, 0);
    a.DrawImageClipFlipped(img2, 0, 0x14, 10, 10, 0, d - 10 + b, c, 0);
    a.DrawImageClipFlipped(img2, 0, 0x32, 10, 10, 0, b, e - 10 + c, 0);
    a.DrawImageClipFlipped(img2, 0, 0x46, 10, 10, 0, d - 10 + b, e - 10 + c, 0);
    int nx2 = (d - 0x14) / 10;
    int countX2 = nx2 + 1;
    if (d - 0x14 == nx2 * 10)
    {
        countX2 = nx2;
    }
    int ny2 = (e - 0x14) / 10;
    int countY2 = ny2 + 1;
    if (e - 0x14 == ny2 * 10)
    {
        countY2 = ny2;
    }
    for (int k = 0; k < countX2; k++)
    {
        a.DrawImageClipFlipped(img2, 0, 10, 10, 10, 0, b + 10 + k * 10, c, 0);
    }
    for (int k = 0; k < countY2; k++)
    {
        a.DrawImageClipFlipped(img2, 0, 0x1e, 10, 10, 0, b, c + 10 + k * 10, 0);
    }
    for (int k = 0; k < countX2; k++)
    {
        a.DrawImageClipFlipped(img2, 0, 0x3c, 10, 10, 0, b + 10 + k * 10, e - 10 + c, 0);
    }
    for (int k = 0; k < countY2; k++)
    {
        a.DrawImageClipFlipped(img2, 0, 0x28, 10, 10, 0, d - 10 + b, c + 10 + k * 10, 0);
    }
    int color2 = 0xffe5c7;
    if (f == 1)
    {
        color2 = 0xb7e8b0;
    }
    a.SetGray(color2);
    a.FillRect(b + 10, c + 10, d - 0x14, e - 0x14);
}

// RVA: 0x2528B0 Offset: 0x2514B0 VA: 0x102528B0
public void Paint(mGraphics a, int b, int c, int d, int e, int f, bool g) {
    int var1;
    int var2;
    if (f == 1) {
      var2 = 0x5a;
      var1 = 0xffffff;
    }
    else {
      var2 = 0x4d;
      var1 = 0;
    }
    a.FillRectBordered(b, c, d, e, var1, var2);
    return;
}

// RVA: 0x252850 Offset: 0x251450 VA: 0x10252850
public static void Register(PopUp a) {
    PopUp.vPopups.Add(a);
    return;
}

// RVA: 0x2520E0 Offset: 0x250CE0 VA: 0x102520E0
public PopUp(string a, int b, int c) {
  isPaint = 1 != 0;
  sayWidth = 100;
    if (a.Length < 10) {
      sayWidth = 0x3c;
    }
    if (GameCanvas.w == 0x80) {
      sayWidth = 0x80;
    }
    mFont font = mFont.tahoma_7b_dark;
    lines = font.WrapText(a, sayWidth - 10);
    sayRun = 7;
    int num2 = b - sayWidth / 2;
    cx = num2 - 1;
    cy = c + lines.Length * -0xc + -0x12;
    int num3 = sayWidth + 2;
    cw = num3;
    ch = lines.Length * 0xc + 0xd;
          if (num3 != (num3 / 10) * 10) {
            num3 = cw;
            do {
              num3 = num3 + 1;
            } while (num3 != (num3 / 10) * 10);
            cw = num3;
          }
          if (ch != (ch / 10) * 10) {
            num3 = ch;
            do {
              num3 = num3 + 1;
            } while (num3 != (num3 / 10) * 10);
            ch = num3;
          }
          if ((uint)b < 0x19) {
            cx = cw / 2 + num2 + 0x1d;
          }
          if ((int)b <= TileMap.mapTileWidth * 0x18) {
            if (TileMap.mapTileWidth * 0x18 + -0x18 <= (int)b) {
              cx = (cx - cw / 2) + -6;
            }
          }
          if (cx < 0x1f) {
            num2 = cx;
            do {
              num2 = num2 + 2;
            } while (num2 < 0x1f);
            cx = num2;
          }
          while (true) {
            num2 = cx;
            num3 = cw;
            if (num3 + num2 < TileMap.mapTileWidth * 0x18 + -0x1e) break;
            cx = cx + -2;
          }
          return;
}

// RVA: 0x2538E0 Offset: 0x2524E0 VA: 0x102538E0
public void SetScroll(int a) {
  timeDelay = a;
  return;
}

// RVA: 0x2533B0 Offset: 0x251FB0 VA: 0x102533B0
private void update() {
    if (Char.GetChar().taskMaint != null)
    {
        if (Char.GetChar().taskMaint.id == 0)
        {
            isHide = true;
            if (GameScr.camX <= cw + cx && cx <= GameScr.camX + GameCanvas.w && GameScr.camY <= ch + cy && cy <= GameScr.camY + GameCanvas.h)
            {
                isHide = false;
            }
        }
    }
    if (Char.GetChar().taskMaint == null || Char.GetChar().taskMaint.id != 0)
    {
        isHide = true;
        if (Char.GetChar().cx - 100 <= cw / 2 + cx && cw / 2 + cx <= Char.GetChar().cx + 100 && GameScr.camY <= ch + cy && cy <= GameScr.camY + GameCanvas.h)
        {
            isHide = false;
        }
    }
    if (0 < timeDelay)
    {
        timeDelay = timeDelay - 1;
        if (timeDelay == 0 && command != null)
        {
            command.setType();
        }
    }
    if (!isWayPoint)
    {
        return;
    }
    if (Char.GetChar().taskMaint == null)
    {
        if (isPaint)
        {
            return;
        }
        Hint.isPaint = false;
        tDelay = tDelay + 1;
        if (tDelay != 0x32)
        {
            return;
        }
        isPaint = true;
        Hint.isPaint = true;
        return;
    }
    if (Char.GetChar().taskMaint.id != 0)
    {
        if (isPaint)
        {
            return;
        }
        tDelay = tDelay + 1;
        if (tDelay != 0x32)
        {
            return;
        }
        isPaint = true;
        return;
    }
    if (Char.GetChar().taskMaint.type == 0)
    {
        isPaint = false;
    }
    if (Char.GetChar().taskMaint.type == 1)
    {
        isPaint = true;
    }
    if (Char.GetChar().taskMaint.type < 2)
    {
        return;
    }
    if (5 < Char.GetChar().taskMaint.type)
    {
        return;
    }
    isPaint = false;
}
}


