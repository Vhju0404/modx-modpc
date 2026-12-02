// PanelBase — MOD X - H TEAM (ModX_Game).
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


public abstract class Dialog
{
// Fields
public Command left; // 0x8
public Command center; // 0xC
public Command right; // 0x10
private int lenCaption; // 0x14

// Methods

// RVA: 0x373000 Offset: 0x371C00 VA: 0x10373000 Slot: 4
public virtual void paint(mGraphics a) {
    int num1;
    int num2;
    num1 = a.getClipY();
    num2 = a.GetTranslateX();
    a.Translate(-num1, -num2);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    GameCanvas.paintz.paintDefaultBg(a);
    GameCanvas.paintz.DrawPanel(a, left, center, right);
}

// RVA: 0x3730E0 Offset: 0x371CE0 VA: 0x103730E0 Slot: 5
public virtual void keyPress(int a) {
    if (a == -22 || a == -7)
    {
        GameCanvas.boolArray_hfs[13] = true;
        GameCanvas.boolArray_hfq[13] = true;
        return;
    }
    if (a == -21 || a == -6)
    {
        GameCanvas.boolArray_hfs[12] = true;
        GameCanvas.boolArray_hfq[12] = true;
        return;
    }
    if (a == -4 || a == -3)
    {
        return;
    }
    int idx;
    if (a == -39 || a == -2)
    {
        idx = Main.isPC ? 0x16 : 8;
    }
    else if (a == -38 || a == -1)
    {
        idx = Main.isPC ? 0x15 : 2;
    }
    else if (a == -5 || a == 10)
    {
        idx = Main.isPC ? 0x19 : 5;
    }
    else
    {
        return;
    }
    GameCanvas.boolArray_hfs[idx] = true;
    GameCanvas.boolArray_hfq[idx] = true;
}

// RVA: 0x373370 Offset: 0x371F70 VA: 0x10373370 Slot: 6
public virtual void Update() {
    if (center != null) {
        int idx = 5;
        if (Main.isPC) {
            idx = 0x19;
        }
        if (GameCanvas.boolArray_hfq[idx] || mScreen.ContainsButton(center)) {
            GameCanvas.boolArray_hfq[idx] = false;
            GameCanvas.isPointerDown = false;
            mScreen.keyTouch = -1;
            GameCanvas.isPointerClick = false;
            if (center != null) {
                center.setType();
            }
            mScreen.keyTouch = -1;
        }
    }
    if (left != null) {
        if (GameCanvas.boolArray_hfq[12] || mScreen.ContainsButton(left)) {
            GameCanvas.boolArray_hfq[12] = false;
            GameCanvas.isPointerDown = false;
            mScreen.keyTouch = -1;
            GameCanvas.isPointerClick = false;
            if (left != null) {
                left.setType();
            }
            mScreen.keyTouch = -1;
        }
    }
    if (right != null) {
        if (GameCanvas.boolArray_hfq[13] || mScreen.ContainsButton(right)) {
            GameCanvas.boolArray_hfq[13] = false;
            GameCanvas.isPointerDown = false;
            mScreen.keyTouch = -1;
            GameCanvas.isPointerClick = false;
            if (right != null) {
                right.setType();
            }
            mScreen.keyTouch = -1;
        }
    }
    GameCanvas.clearKeyPressed();
    GameCanvas.updateBG();
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public virtual void show() {
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
protected Dialog() {
  return;
}
}


