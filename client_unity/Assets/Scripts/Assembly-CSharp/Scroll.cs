// GridScrollHelper — MOD X - H TEAM (ModX_Game).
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


public class Scroll
{
// Fields
public int cmtoX; // 0x8
public int cmtoY; // 0xC
public int cmx; // 0x10
public int cmy; // 0x14
public int cmvx; // 0x18
public int cmvy; // 0x1C
public int cmdx; // 0x20
public int cmdy; // 0x24
public int xPos; // 0x28
public int yPos; // 0x2C
public int width; // 0x30
public int height; // 0x34
public int cmxLim; // 0x38
public int cmyLim; // 0x3C
public static Scroll gI; // 0x0
private int pointerDownTime; // 0x40
private int pointerDownFirstX; // 0x44
private int[] rowHeights_mvh; // 0x48
public bool pointerIsDowning; // 0x4C
public bool isDownWhenRunning; // 0x4D
private int cmRun; // 0x50
public int selectedItem; // 0x54
public int ITEM_SIZE; // 0x58
public int nITEM; // 0x5C
public int ITEM_PER_LINE; // 0x60
public bool styleUPDOWN; // 0x64

// Methods

// RVA: 0x25E380 Offset: 0x25CF80 VA: 0x1025E380
private ScrollResult updateKeyScrollUpDown(bool a) {
    bool resultFlag = false;
    if (GameCanvas.bRun)
    {
        if (pointerIsDowning == false)
        {
            if (GameCanvas.isPointerHoldIn(xPos, yPos, width, height))
            {
                for (int i = 0; i < rowHeights_mvh.Length; i++)
                {
                    rowHeights_mvh[0] = GameCanvas.py;
                }
                pointerDownFirstX = GameCanvas.py;
                pointerIsDowning = true;
                if (a == false)
                {
                    selectedItem = -1;
                }
                isDownWhenRunning = cmRun != 0;
                cmRun = 0;
                goto BuildResult;
            }
        }
        if (pointerIsDowning)
        {
            pointerDownTime = pointerDownTime + 1;
            if (5 < pointerDownTime)
            {
                if (pointerDownFirstX == GameCanvas.py && isDownWhenRunning == false)
                {
                    int savedMur = cmtoY;
                    pointerDownFirstX = -1000;
                    if (ITEM_SIZE > 0)
                    {
                        if (ITEM_PER_LINE < 2)
                        {
                            selectedItem = ((GameCanvas.py - yPos) + savedMur) / ITEM_SIZE;
                        }
                        else
                        {
                            selectedItem = (((GameCanvas.py - yPos) + savedMur) / ITEM_SIZE) * ITEM_PER_LINE + ((GameCanvas.px + cmtoX) - xPos) / ITEM_SIZE;
                        }
                    }
                }
            }
            int diff = GameCanvas.py - rowHeights_mvh[0];
            if (a == false)
            {
                if (diff != 0 && selectedItem != -1)
                {
                    selectedItem = -1;
                }
            }
            else if (ITEM_SIZE > 0)
            {
                selectedItem = ((GameCanvas.py - yPos) + cmtoY) / ITEM_SIZE;
            }
            for (int k = rowHeights_mvh.Length - 1; 0 < k; k--)
            {
                rowHeights_mvh[k] = rowHeights_mvh[k - 1];
            }
            rowHeights_mvh[0] = GameCanvas.py;
            cmtoY = cmtoY - diff;
            if (cmtoY < 0)
            {
                cmtoY = 0;
            }
            if (cmyLim < cmtoY)
            {
                cmtoY = cmyLim;
            }
            if (cmy < 0 || cmyLim < cmy)
            {
                diff = diff / 2;
            }
            cmy = cmy - diff;
        }
    }
    BuildResult:
    if (GameCanvas.isPointerClick && pointerIsDowning)
    {
        GameCanvas.isPointerClick = false;
        int head = rowHeights_mvh[0];
        int d1 = Res.tan(GameCanvas.py - head);
        bool doSnap = false;
        if (d1 < 0x14)
        {
            int d2 = Res.tan(GameCanvas.py - pointerDownFirstX);
            if (d2 <= 0x13 && isDownWhenRunning == false)
            {
                doSnap = true;
            }
        }
        if (doSnap)
        {
            cmRun = 0;
            cmtoY = cmy;
            pointerDownFirstX = -1000;
            if (ITEM_SIZE > 0)
            {
                if (ITEM_PER_LINE < 2)
                {
                    selectedItem = ((GameCanvas.py - yPos) + cmy) / ITEM_SIZE;
                }
                else
                {
                    selectedItem = (((GameCanvas.py - yPos) + cmy) / ITEM_SIZE) * ITEM_PER_LINE + ((GameCanvas.px + cmtoX) - xPos) / ITEM_SIZE;
                }
            }
            resultFlag = true;
        }
        else if (selectedItem == -1 || pointerDownTime < 6)
        {
            if ((selectedItem == -1 && isDownWhenRunning == false) || (a && selectedItem != -1 && isDownWhenRunning == false))
            {
                if (cmy < 0)
                {
                    cmtoY = 0;
                }
                else if (cmyLim < cmy)
                {
                    cmtoY = cmyLim;
                }
                else
                {
                    int v = GameCanvas.py - rowHeights_mvh[2];
                    if (v < 0xb)
                    {
                        cmRun = 0;
                        if (v < -10)
                        {
                            cmRun = 1000;
                        }
                    }
                    else
                    {
                        cmRun = -1000;
                    }
                }
            }
        }
        else
        {
            resultFlag = true;
        }
        pointerIsDowning = false;
        pointerDownTime = 0;
        GameCanvas.isPointerClick = false;
    }
    ScrollResult result = new ScrollResult();
    result.isFinish = resultFlag;
    result.selected = selectedItem;
    result.isDowning = pointerIsDowning;
    return result;
}

// RVA: 0x25E2F0 Offset: 0x25CEF0 VA: 0x1025E2F0
public void updatecm() {
  cmtoX = 0;
  cmtoY = 0;
  cmx = 0;
  cmy = 0;
  cmvx = 0;
  cmvy = 0;
  cmdx = 0;
  cmdy = 0;
  cmxLim = 0;
  cmyLim = 0;
  width = 0;
  height = 0;
  return;
}

// RVA: 0x25F020 Offset: 0x25DC20 VA: 0x1025F020
public void setStyle(int a, int b, int c, int d, int e, int f, bool g, int h) {
  xPos = c;
  yPos = d;
  ITEM_SIZE = b;
  nITEM = a;
  width = e;
  height = f;
  styleUPDOWN = g;
  if (h <= 0) {
    h = 1;
  }
  ITEM_PER_LINE = h;
  string.Concat(new string[6] { "nItem= ", a.ToString(), " ITEMSIZE= ", b.ToString(), " heghit= ", f.ToString() });
  if (g == false) {
    cmxLim = b * h - e;
  }
  else {
    int num = a / h + 1;
    if (a % h == 0) {
      num = a / h;
    }
    cmyLim = num * b - f;
  }
  if (cmyLim < 0) {
    cmyLim = 0;
  }
  if (cmxLim < 0) {
    cmxLim = 0;
  }
}

// RVA: 0x25E2A0 Offset: 0x25CEA0 VA: 0x1025E2A0
public Scroll() {
    int[] var1;
  var1 = new int[3];
  rowHeights_mvh = var1;
  styleUPDOWN = 1 != 0;
  return;
}

// RVA: 0x25E350 Offset: 0x25CF50 VA: 0x1025E350
public ScrollResult GetRange() {
    if (styleUPDOWN == false)
    {
        return ComputeRange();
    }
    return updateKeyScrollUpDown(false);
}

// RVA: 0x25E9D0 Offset: 0x25D5D0 VA: 0x1025E9D0
private ScrollResult ComputeRange() {
    bool resultFlag = false;
    if (GameCanvas.bRun)
    {
        if (pointerIsDowning == false)
        {
            if (GameCanvas.isPointerHoldIn(xPos, yPos, width, height))
            {
                for (int i = 0; i < rowHeights_mvh.Length; i++)
                {
                    rowHeights_mvh[0] = GameCanvas.px;
                }
                pointerDownFirstX = GameCanvas.px;
                pointerIsDowning = true;
                selectedItem = -1;
                isDownWhenRunning = cmRun != 0;
                cmRun = 0;
                goto BuildResult;
            }
        }
        if (pointerIsDowning)
        {
            pointerDownTime = pointerDownTime + 1;
            if (5 < pointerDownTime)
            {
                if (pointerDownFirstX == GameCanvas.px && isDownWhenRunning == false)
                {
                    pointerDownFirstX = -1000;
                    if (ITEM_SIZE > 0)
                    {
                        selectedItem = ((GameCanvas.px - xPos) + cmtoX) / ITEM_SIZE;
                    }
                }
            }
            int diff = GameCanvas.px - rowHeights_mvh[0];
            if (diff != 0 && selectedItem != -1)
            {
                selectedItem = -1;
            }
            for (int k = rowHeights_mvh.Length - 1; 0 < k; k--)
            {
                rowHeights_mvh[k] = rowHeights_mvh[k - 1];
            }
            rowHeights_mvh[0] = GameCanvas.px;
            cmtoX = cmtoX - diff;
            if (cmtoX < 0)
            {
                cmtoX = 0;
            }
            if (cmxLim < cmtoX)
            {
                cmtoX = cmxLim;
            }
            if (cmx < 0 || cmxLim < cmx)
            {
                diff = diff / 2;
            }
            cmx = cmx - diff;
        }
    }
    BuildResult:
    if (GameCanvas.isPointerClick && pointerIsDowning)
    {
        GameCanvas.isPointerClick = false;
        int head = rowHeights_mvh[0];
        int d1 = Res.tan(GameCanvas.px - head);
        bool doSnap = false;
        if (d1 < 0x14)
        {
            int d2 = Res.tan(GameCanvas.px - pointerDownFirstX);
            if (d2 <= 0x13 && isDownWhenRunning == false)
            {
                doSnap = true;
            }
        }
        if (doSnap)
        {
            cmRun = 0;
            cmtoX = cmx;
            pointerDownFirstX = -1000;
            if (ITEM_SIZE > 0)
            {
                selectedItem = ((GameCanvas.px - xPos) + cmx) / ITEM_SIZE;
            }
            resultFlag = true;
        }
        else if (selectedItem == -1 || pointerDownTime < 6)
        {
            if (selectedItem == -1 && isDownWhenRunning == false)
            {
                if (cmx < 0)
                {
                    cmtoX = 0;
                }
                else if (cmxLim < cmx)
                {
                    cmtoX = cmxLim;
                }
                else
                {
                    int v = GameCanvas.px - rowHeights_mvh[2];
                    if (v < 0xb)
                    {
                        cmRun = 0;
                        if (v < -10)
                        {
                            cmRun = 1000;
                        }
                    }
                    else
                    {
                        cmRun = -1000;
                    }
                }
            }
        }
        else
        {
            resultFlag = true;
        }
        pointerIsDowning = false;
        pointerDownTime = 0;
        GameCanvas.isPointerClick = false;
    }
    ScrollResult result = new ScrollResult();
    result.isFinish = resultFlag;
    result.selected = selectedItem;
    result.isDowning = pointerIsDowning;
    return result;
}

// RVA: 0x25F200 Offset: 0x25DE00 VA: 0x1025F200
public void moveTo(int a) {
  if (styleUPDOWN == false) {
    a = a - (width - ITEM_SIZE) / 2;
    cmtoX = a;
    if (a < 0) {
      cmtoX = 0;
    }
    if (cmxLim < cmtoX) {
      cmtoX = cmxLim;
      return;
    }
  }
  else {
    a = a - (height - ITEM_SIZE) / 2;
    cmtoY = a;
    if (a < 0) {
      cmtoY = 0;
    }
    if (cmyLim < cmtoY) {
      cmtoY = cmyLim;
    }
  }
  return;
}

// RVA: 0x25EF10 Offset: 0x25DB10 VA: 0x1025EF10
public void Update() {
    int num1;
    uint var2;
  if ((cmRun != 0) && (pointerIsDowning == false)) {
    num1 = cmRun / 100;
    if (styleUPDOWN == false) {
      num1 = cmtoX + num1;
      cmtoX = num1;
      if (num1 < 0) {
        cmtoX = 0;
      }
      else if (cmxLim < num1) {
        cmtoX = cmxLim;
      }
      else {
        cmx = num1;
      }
    }
    else {
      num1 = cmtoY + num1;
      cmtoY = num1;
      if (num1 < 0) {
        cmtoY = 0;
      }
      else if (cmyLim < num1) {
        cmtoY = cmyLim;
      }
      else {
        cmy = num1;
      }
    }
    num1 = (cmRun * 9) / 10;
    cmRun = num1;
    if ((uint)num1 + 99U < 199U) {
      cmRun = 0;
    }
  }
  if ((cmx != cmtoX) && (pointerIsDowning == false)) {
    num1 = (cmtoX - cmx) * 4;
    var2 = (uint)(cmdx + num1);
    cmvx = num1;
    cmx = cmx + ((int)var2 >> 4);
    cmdx = (int)(var2 & 0xf);
  }
  if ((cmy != cmtoY) && (pointerIsDowning == false)) {
    num1 = (cmtoY - cmy) * 4;
    var2 = (uint)(cmdy + num1);
    cmvy = num1;
    cmy = cmy + ((int)var2 >> 4);
    cmdy = (int)(var2 & 0xf);
  }
  return;
}
}


