// Class336ShipScreen — MOD X - H TEAM (ModX_Game).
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


public class TransportScr : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public static TransportScr instance; // 0x0
public static Image ship; // 0x4
public static Image taungam; // 0x8
public sbyte type; // 0x18
public int speed; // 0x1C
public int[] intArray_ntb; // 0x20
public int[] intArray_ntc; // 0x24
public int[] intArray_ntd; // 0x28
public int[] intArray_nte; // 0x2C
private int cmx; // 0x30
private int n; // 0x34
public short time; // 0x38
public short maxTime; // 0x3A
public long last; // 0x40
public long curr; // 0x48
private bool isSpeed; // 0x50
private bool transNow; // 0x51
private int currSpeed; // 0x54

// Methods

// RVA: 0x34BE30 Offset: 0x34AA30 VA: 0x1034BE30 Slot: 8
public override void UpdateAlt() {
    if (TransportScr.ship == null)
    {
        TransportScr.ship = GameCanvas.LoadImage("/mainImage/myTexture2dfutherShip.png");
    }
    if (TransportScr.taungam == null)
    {
        TransportScr.taungam = GameCanvas.LoadImage("/mainImage/taungam.png");
    }
    isSpeed = false;
    transNow = false;
    Char chr = Char.GetChar();
    if (chr == null || chr.GetGold() < 1 || type != 0)
    {
        center = null;
    }
    else
    {
        center = new Command(mResources.faster, this, 1, null);
        AutoMapEngine mapEngine = (AutoMapEngine)(object)AutoMapEngine.instance;
        if (mapEngine != null && mapEngine.kb_jez != null && mapEngine.kb_jez.value)
        {
            isSpeed = true;
            GameCanvas.CloseMenu();
            center = null;
        }
    }
    currSpeed = 0;
    base.UpdateAlt();
}

// RVA: 0x34C5E0 Offset: 0x34B1E0 VA: 0x1034C5E0
public static TransportScr GetInstance() {
    TransportScr piVar2;
    TransportScr var1;
  piVar2 = TransportScr.instance;
  if (piVar2 == null) {
    var1 = new TransportScr();
    TransportScr.instance = var1;
    piVar2 = TransportScr.instance;
  }
  return piVar2;
}

// RVA: 0x34C390 Offset: 0x34AF90 VA: 0x1034C390 Slot: 5
public override void Paint(mGraphics a) {
  int color;
  int i;
  Image img;
  color = 0x2ea4ff;
  if (type == '\0') {
    color = 0;
  }
  a.SetGray(color);
  a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
  i = 0;
  if (0 < n) {
    do {
      color = 0xa9feff;
      if (type == '\0') {
        color = 0xe1dede;
      }
      a.SetGray(color);
      a.FillRect(intArray_ntb[i], intArray_ntc[i], 10, 2);
      i = i + 1;
    } while (i < n);
  }
  if (type == '\0') {
    img = TransportScr.ship;
    a.DrawImageClipFlipped(img, 0, 0, 0x48, 0x5f, 7, cmx + currSpeed, GameCanvas.h / 2, 3);
  }
  if (type == '\x01') {
    img = TransportScr.taungam;
    a.DrawImageClipFlipped(img, 0, 0, 0x90, 0x4f, 2, cmx + currSpeed, GameCanvas.h / 2, 3);
  }
  i = 0;
  if (0 < n) {
    do {
      color = 0x72fdff;
      if (type == '\0') {
        color = 0xe3e3e3;
      }
      a.SetGray(color);
      a.FillRect(intArray_ntd[i], intArray_nte[i], 0x12, 3);
      i = i + 1;
    } while (i < n);
  }
  base.Paint(a);
  return;
}

// RVA: 0x34BA70 Offset: 0x34A670 VA: 0x1034BA70
public TransportScr() {
    int[] var2;
    int var3;
  speed = 5;
  n = 0x14;
  ;
  var2 = new int[n];
  intArray_ntb = var2;
  var2 = new int[n];
  intArray_ntc = var2;
  var3 = 0;
  if (0 < n) {
    do {
      intArray_ntb[var3] = Res.random_Am(0, GameCanvas.w);
      intArray_ntc[var3] = (GameCanvas.h / n) * var3;
      var3 = var3 + 1;
    } while (var3 < n);
  }
  var2 = new int[n];
  intArray_ntd = var2;
  var2 = new int[n];
  intArray_nte = var2;
  var3 = 0;
  if (0 < n) {
    do {
      intArray_ntd[var3] = Res.random_Am(0, GameCanvas.w);
      intArray_nte[var3] = (GameCanvas.h / n) * var3;
      var3 = var3 + 1;
    } while (var3 < n);
  }
  return;
}

// RVA: 0x34C5D0 Offset: 0x34B1D0 VA: 0x1034C5D0 Slot: 4
public override void Update() {
    base.Update();
}

// RVA: 0x34BC90 Offset: 0x34A890 VA: 0x1034BC90 Slot: 10
public void perform(int a, object b) {
    if (a == 1)
    {
        Command cmd1 = new Command(mResources.YES, this, 2, null);
        Command cmd2 = new Command(mResources.NO, this, 3, null);
        GameCanvas.ShowConfirm(mResources.fasterQuestion, cmd1, cmd2);
        return;
    }
    if (a == 2)
    {
        Char chr = Char.GetChar();
        if (chr != null && 0 < chr.GetGold())
        {
            isSpeed = true;
            GameCanvas.CloseMenu();
            center = null;
            return;
        }
    }
    else if (a == 3)
    {
        GameCanvas.CloseMenu();
    }
}

// RVA: 0x34C0A0 Offset: 0x34ACA0 VA: 0x1034C0A0 Slot: 9
public override void unLoad() {
    if (type == 0)
    {
        if (!isSpeed)
        {
            currSpeed = maxTime > 0 ? (GameCanvas.w / 2 * time) / maxTime : GameCanvas.w / 2 + 0x1e;
        }
    }
    else
    {
        currSpeed = currSpeed + 2;
    }
    cmx = (((GameCanvas.w / 2 + cmx) / 2 + cmx) / 2 + cmx) / 2;
    if (type == 1)
    {
        cmx = 0;
    }
    for (int i = 0; i < n; i++)
    {
        intArray_ntb[i] = intArray_ntb[i] - speed / 2;
        if (intArray_ntb[i] < -0x14)
        {
            intArray_ntb[i] = GameCanvas.w;
        }
    }
    for (int i = 0; i < n; i++)
    {
        intArray_ntd[i] = intArray_ntd[i] - speed;
        if (intArray_ntd[i] < -0x14)
        {
            intArray_ntd[i] = GameCanvas.w;
        }
    }
    if (GameCanvas.gameTick % 3 == 0)
    {
        speed = speed + (isSpeed ? 1 : 0) + 1;
    }
    int limit = 0x19;
    if (isSpeed)
    {
        limit = 0x50;
    }
    if (limit < speed)
    {
        speed = limit;
    }
    curr = mSystem.CurrentTimeMillis();
    if (curr - last > 999)
    {
        time++;
        last = curr;
    }
    if (isSpeed)
    {
        currSpeed = currSpeed + 3;
    }
    if (GameCanvas.w / 2 + 0x1e <= currSpeed && !transNow)
    {
        transNow = true;
        ((Service)(object)Service.GetInstance()).testJoint();
    }
    base.unLoad();
}
}


