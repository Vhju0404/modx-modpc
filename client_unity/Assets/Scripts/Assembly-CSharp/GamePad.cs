// InputState — MOD X - H TEAM (ModX_Game).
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


public class GamePad
{
// Fields
private int xC; // 0x8
private int yC; // 0xC
private int xM; // 0x10
private int yM; // 0x14
private int xMLast; // 0x18
private int yMLast; // 0x1C
private int R; // 0x20
private int r; // 0x24
private int d; // 0x28
private int xTemp; // 0x2C
private int yTemp; // 0x30
private int deltaX; // 0x34
private int deltaY; // 0x38
private int delta; // 0x3C
public int angle; // 0x40
public int xZone; // 0x44
public int yZone; // 0x48
public int wZone; // 0x4C
public bool isGamePad; // 0x50
public bool isSmallGamePad; // 0x51
public bool isMediumGamePad; // 0x52
public bool isLargeGamePad; // 0x53

// Methods

// RVA: 0x398E40 Offset: 0x397A40 VA: 0x10398E40
public bool IsPressed() {
    try
    {
    if (GameScr.platformType != 0)
    {
        if (angle <= GameCanvas.px && GameCanvas.px <= yZone + angle && xZone <= GameCanvas.py && GameCanvas.py <= wZone + xZone)
        {
            return true;
        }
        if (angle <= GameCanvas.px && GameCanvas.px <= GameCanvas.w && xZone <= GameCanvas.py && GameCanvas.py <= wZone + xZone)
        {
            return true;
        }
        if (GameCanvas.w - 0x32 <= GameCanvas.px)
        {
            return true;
        }
    }
    return false;
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x10398E40): catch (Exception) { return false; } (filter 0x1039900A)
        return false;
    }
}

// RVA: 0x398DD0 Offset: 0x3979D0 VA: 0x10398DD0
public bool IsHeld() {
    if (GameScr.platformType != 0)
    {
        return isGamePad;
    }
    return false;
}

// RVA: 0x398C60 Offset: 0x397860 VA: 0x10398C60
public void Paint(mGraphics a) {
    if (GameScr.platformType != 0)
    {
        angle = 0;
        xZone = (GameCanvas.h >> 1) + 0x28;
        yZone = ((GameCanvas.hw + ((GameCanvas.hw >> 31) & 3)) >> 2) * 3 - 0x28;
        wZone = GameCanvas.h;
        a.DrawImageCentered(GameScr.dl_hvp, xC, yC, mGraphics.VCENTER | mGraphics.HCENTER);
        a.DrawImageCentered(GameScr.dl_hvq, xM, yM, mGraphics.VCENTER | mGraphics.HCENTER);
    }
}

// RVA: 0x397970 Offset: 0x396570 VA: 0x10397970
public GamePad() {
    int num1;
  R = 0x1c;
  if (GameCanvas.w < 300) {
    isSmallGamePad = 1 != 0;
    isMediumGamePad = false;
    isLargeGamePad = 0 != 0;
  }
  if (299 < GameCanvas.w) {
    if (GameCanvas.w < 0x17d) {
      // IL2CPP (VA 0x10397970): `mov word [esi+0x51], 0x100` at 0x10397A29 sets
      // isSmallGamePad=false, isMediumGamePad=true (was misread as isSmallGamePad = 0x100 != 0).
      isSmallGamePad = false;
      isMediumGamePad = true;
      isLargeGamePad = false;
    }
  }
  if (0x17c < GameCanvas.w) {
    isSmallGamePad = 0 != 0;
    isMediumGamePad = false;
    isLargeGamePad = 1 != 0;
  }
  angle = 0;
  if (isLargeGamePad == false) {
    yZone = GameCanvas.hw;
    xZone = GameCanvas.hh >> 1;
    wZone = GameCanvas.h + -0x50;
  }
  else {
    num1 = GameCanvas.hw;
    yZone = ((int)(num1 + (num1 >> 0x1f & 3U)) >> 2) * 3 + -0x14;
    xZone = GameCanvas.hh >> 1;
    wZone = GameCanvas.h;
    if (mSystem.clientType == 2) {
      angle = 0;
      xZone = (GameCanvas.h >> 1) + 0x28;
      num1 = GameCanvas.hw;
      yZone = ((int)(num1 + (num1 >> 0x1f & 3U)) >> 2) * 3 + -0x28;
      wZone = GameCanvas.h;
      return;
    }
  }
  return;
}

// RVA: 0x398C20 Offset: 0x397820 VA: 0x10398C20
private void update() {
  GameCanvas.updateBG();
  return;
}

// RVA: 0x3989C0 Offset: 0x3975C0 VA: 0x103989C0
private bool checkPointerMove(int a) {
  try
  {
  if (GameScr.platformType == 0) {
    return false;
  }
  Char num4 = Char.GetChar();
  if (num4.status != 3) {
    for (int var5 = 2; 0 < var5; var5 = var5 - 1) {
      int dy = GameCanvas.arrPos[var5].y - GameCanvas.arrPos[var5 - 1].y;
      if (a < Res.tan(GameCanvas.arrPos[var5].x - GameCanvas.arrPos[var5 - 1].x)) {
        if (a < Res.tan(dy)) {
          return false;
        }
      }
    }
  }
  return true;
  }
  catch (Exception)
  {
    return true;
  }
}

// RVA: 0x397BA0 Offset: 0x3967A0 VA: 0x10397BA0
public void resetHold() {
    try
    {
    if (GameScr.platformType == 0)
    {
        return;
    }
    if (!GameCanvas.bRun || GameCanvas.isPointerClick)
    {
        xC = 0x2D;
        xM = 0x2D;
        yC = isLargeGamePad ? GameCanvas.h - 0x2D : GameCanvas.h - 0x5A;
        yM = yC;
        isGamePad = false;
        update();
        return;
    }
    d = GameCanvas.pxFirst;
    xTemp = GameCanvas.pyFirst;
    if (d < angle)
    {
        return;
    }
    if (yZone < d)
    {
        return;
    }
    if (xTemp < xZone)
    {
        return;
    }
    if (wZone < xTemp)
    {
        return;
    }
    if (!isGamePad)
    {
        xM = d;
        xC = d;
        yM = xTemp;
        yC = xTemp;
    }
    isGamePad = true;
    yTemp = GameCanvas.px - xC;
    deltaX = GameCanvas.py - yC;
    deltaY = MathUtils.pow(yTemp, 2) + MathUtils.pow(deltaX, 2);
    r = Res.sqrt(deltaY);
    if (Res.tan(yTemp) < 5 && Res.tan(deltaX) < 5)
    {
        return;
    }
    delta = Res.atan2(yTemp, deltaX);
    int relX = xC - R;
    int relY = yC - R;
    bool placed = false;
    if (GameCanvas.bRun || GameCanvas.isPointerClick)
    {
        if (GameCanvas.px >= relX && R * 2 + relX >= GameCanvas.px && GameCanvas.py >= relY && R * 2 + relY >= GameCanvas.py)
        {
            xM = GameCanvas.px;
            yM = GameCanvas.py;
            placed = true;
        }
    }
    if (!placed)
    {
        if (r == 0)
        {
            xM = xMLast;
            yM = yMLast;
        }
        else
        {
            int newX = R * yTemp / r + xC;
            xM = newX;
            int newY = R * deltaX / r + yC;
            yM = newY;
            if (!Res.RangesOverlap(xC - R, yC - R, R * 2, R * 2, newX, newY))
            {
                xM = xMLast;
                yM = yMLast;
            }
            else
            {
                xMLast = xM;
                yMLast = yM;
            }
        }
    }
    update();
    if (!checkPointerMove(2))
    {
        update();
        return;
    }
    if ((0x153 < delta && delta < 0x169) || (-1 < delta && delta < 0x15))
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x18 : 6] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6] = true;
        return;
    }
    if (0x29 <= delta && delta < 0x46)
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x18 : 6] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6] = true;
        return;
    }
    if (0x46 <= delta && delta < 0x6F)
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x16 : 8] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x16 : 8] = true;
        return;
    }
    if (0x6F <= delta && delta < 0x78)
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x17 : 4] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4] = true;
        return;
    }
    if (0x78 <= delta && delta < 0xC9)
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x17 : 4] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4] = true;
        return;
    }
    if (0xC9 <= delta && delta < 0xFA)
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x15 : 2] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x15 : 2] = true;
        GameCanvas.boolArray_hfs[Main.isPC ? 0x17 : 4] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4] = true;
        return;
    }
    if (0xFA <= delta && delta < 0x123)
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x15 : 2] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x15 : 2] = true;
        return;
    }
    if (0x122 < delta && delta < 0x154)
    {
        GameCanvas.boolArray_hfs[Main.isPC ? 0x15 : 2] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x15 : 2] = true;
        GameCanvas.boolArray_hfs[Main.isPC ? 0x18 : 6] = true;
        GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6] = true;
        return;
    }
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x10397BA0): missing catch (Exception) swallow
    }
}
}


