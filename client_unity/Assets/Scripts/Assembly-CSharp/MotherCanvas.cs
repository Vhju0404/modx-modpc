// DisplayConfig — MOD X - H TEAM (ModX_Game).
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


public class MotherCanvas
{
// Fields
public static MotherCanvas instance; // 0x0
public GameCanvas config_db; // 0x8
public static int zoomLevelOverride; // 0x4

// Methods

// RVA: 0x204E70 Offset: 0x203A70 VA: 0x10204E70
public MotherCanvas() {
    float flt1;
    float flt2;
    int num4;
    string key;
    int zl;
  flt1 = ScreenScaler.scaleX_mun;
  flt2 = ScreenScaler.scaleY_muo;
  if (MotherCanvas.zoomLevelOverride == -1) {
    key = "zoom_tool";
    num4 = StorageUtil.ReadInt(key);
    if (num4 > 0) {
      mGraphics.zoomLevel = num4;
      return;
    }
    num4 = (int)flt2 * (int)flt1;
    if (0x1fa3ff < num4) {
      mGraphics.zoomLevel = 4;
      return;
    }
    if (num4 < 0xa8c00) {
      mGraphics.zoomLevel = 2;
      if (num4 < 480000) {
        mGraphics.zoomLevel = 1;
      }
      return;
    }
    mGraphics.zoomLevel = 3;
    return;
  }
  zl = MotherCanvas.zoomLevelOverride;
  mGraphics.zoomLevel = zl;
  return;
}

// RVA: 0x205280 Offset: 0x203E80 VA: 0x10205280
public int getWidth() {
  return (int)ScreenScaler.scaleY_muo;
}

// RVA: 0x204E30 Offset: 0x203A30 VA: 0x10204E30
static MotherCanvas() {
  MotherCanvas.zoomLevelOverride = -1;
}

// RVA: 0x205230 Offset: 0x203E30 VA: 0x10205230
public int getHeight() {
  return (int)ScreenScaler.scaleX_mun;
}

// RVA: 0x1E4690 Offset: 0x1E3290 VA: 0x101E4690
public void setChildCanvas(GameCanvas a) {
  config_db = a;
  return;
}

// RVA: 0x2050B0 Offset: 0x203CB0 VA: 0x102050B0
public void pointerDragged(int a, int b) {
    int num2;
    string var1;
  if (MotherCanvas.zoomLevelOverride == -1) {
    var1 = "zoom_tool";
    num2 = StorageUtil.ReadInt(var1);
    if (num2 <= 0) {
      a = a * b;
      if (0x1fa3ff < a) {
        mGraphics.zoomLevel = 4;
        return;
      }
      if (a < 0xa8c00) {
        mGraphics.zoomLevel = 2;
        if (479999 < a) {
          return;
        }
        mGraphics.zoomLevel = 1;
        return;
      }
      mGraphics.zoomLevel = 3;
      return;
    }
  }
  else {
    num2 = MotherCanvas.zoomLevelOverride;
  }
  if (num2 > 0) mGraphics.zoomLevel = num2;
  return;
}

// RVA: 0x2052D0 Offset: 0x203ED0 VA: 0x102052D0
public int getWidthz() {
    int num2 = (int)ScreenScaler.scaleX_mun;
    int num1 = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
    return num2 / num1 + num2 % num1;
}

// RVA: 0x205360 Offset: 0x203F60 VA: 0x10205360
public int getHeightz() {
    int num2 = (int)ScreenScaler.scaleY_muo;
    int num1 = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
    return num2 / num1 + num2 % num1;
}
}


