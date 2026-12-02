// Mabu — MOD X - H TEAM (ModX_Game).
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


public class Mabu : Char // TypeDefIndex
{
// Fields
public static SpriteData data1; // 0x0
public static SpriteData data2; // 0x4
private int tick; // 0x648
private int lastDir; // 0x64C
private bool addFoot; // 0x650
private Effect effEat; // 0x654
private Char focus; // 0x658
public int xTo; // 0x65C
public int yTo; // 0x660
private Char[] charAttack; // 0x664
private long[] minionHps; // 0x668
private int dx; // 0x66C
public static int[] frameStand; // 0x8
public static int[] frameMove; // 0xC
public static int[] frameAttack; // 0x10
public static int[] frameHit; // 0x14
public static int[][] skillFrames; // 0x18
public sbyte skillID; // 0x670
private int frame; // 0x674
private int pIndex; // 0x678

// Methods

// RVA: 0x1ED340 Offset: 0x1EBF40 VA: 0x101ED340
public Mabu() {
    skillID = -1;
    getData1();
    getData2();
}

// RVA: 0x1ED3A0 Offset: 0x1EBFA0 VA: 0x101ED3A0
public void eat(int a) {
  effEat = new Effect(0x69, cx, cy + 0x14, 2, 1, -1);
  EffecMn.addEff(effEat);
  if (a != Char.GetChar().cID) {
    focus = GameScr.GetCharById(a);
    return;
  }
  focus = Char.GetChar();
  return;
}

// RVA: 0x1ED4F0 Offset: 0x1EC0F0 VA: 0x101ED4F0
public void SetWaypoints(int[] a) {
    int num3;
    int var1;
    Effect var2;
  if (skillID == '\0') {
    if (tick == 0xb) {
      num3 = cy;
      var1 = cx;
      addFoot = 1 != 0;
      var2 = null; // ALLOC
      var2 = new Effect(0x13, var1, num3 + 0x14, 2, 1, unchecked((int)unchecked((int)0xffffffff)));
      EffecMn.addEff(var2);
    }
    if (a.Length + -1 <= tick) {
      skillID = 2;
      return;
    }
  }
  if (skillID == '\x01') {
    if (tick == a.Length + -1) {
      cy = cy + -0xf;
      skillID = 3;
      return;
    }
  }
  num3 = tick + 1;
  tick = num3;
  if (a.Length + -1 < num3) {
    tick = 0;
  }
  frame = a[tick];
  return;
}

// RVA: 0x1ED630 Offset: 0x1EC230 VA: 0x101ED630
public void getData1() {
  Mabu.data1 = null;
  Mabu.data1 = new SpriteData();
  string path = string.Concat(new string[5] { "/x", mGraphics.zoomLevel.ToString(), "/effectdata/", 102.ToString(), "/data" });
  try
  {
    Mabu.data1.LoadByName2(path);
    Mabu.data1.image = GameCanvas.LoadImage("/effectdata/" + 102.ToString() + "/img.png");
  }
  catch (Exception)
  {
  }
}

// RVA: 0x1ED950 Offset: 0x1EC550 VA: 0x101ED950
public void InitFromData(sbyte a, short b, short c, Char[] d, long[] e) {
    skillID = a;
    yTo = c;
    xTo = b;
    lastDir = cDir;
    cDir = (cx < b) ? 1 : -1;
    charAttack = d;
    minionHps = e;
}

// RVA: 0x1ED9D0 Offset: 0x1EC5D0 VA: 0x101ED9D0
public void getData2() {
  Mabu.data2 = null;
  Mabu.data2 = new SpriteData();
  string path = string.Concat(new string[5] { "/x", mGraphics.zoomLevel.ToString(), "/effectdata/", 103.ToString(), "/data" });
  try
  {
    Mabu.data2.LoadByName2(path);
    Mabu.data2.image = GameCanvas.LoadImage("/effectdata/" + 103.ToString() + "/img.png");
    Res.outz("read xong data");
  }
  catch (Exception)
  {
  }
}

// RVA: 0x1EDD30 Offset: 0x1EC930 VA: 0x101EDD30 Slot: 11
public override void searchItem() {
    if (focus != null)
    {
        if (effEat.t < 0x1e)
        {
            effEat.trans = (focus.cx < effEat.x) ? 1 : 0;
            effEat.x = effEat.x + (focus.cx - effEat.x) / 3;
            effEat.y = effEat.y + (focus.cy - effEat.y) / 3;
        }
        else
        {
            int dx_arg = cx - effEat.x;
            effEat.x = effEat.x + ((dx_arg + ((dx_arg >> 0x1f) & 3)) >> 2);
            int dy = cy - effEat.y;
            effEat.y = effEat.y + ((dy + ((dy >> 0x1f) & 3)) >> 2);
            focus.cx = effEat.x;
            focus.cy = effEat.y;
            focus.hideShadow = true;
        }
    }
    if (skillID == -1)
    {
        base.searchItem();
    }
    else
    {
        if (skillID == 0 && addFoot)
        {
            if ((GameCanvas.gameTick & 1) == 0)
            {
                int step = -0x1e;
                if (cx < xTo)
                {
                    step = 0x1e;
                }
                dx = step + dx;
                Effect eff_arg = new Effect(0x67, cx + dx, cy + 0x14, 2, 1, -1);
                eff_arg.trans = (xTo <= cx) ? 1 : 0;
                EffecMn.addEff(eff_arg);
                if ((cDir == 1 && xTo <= dx + cx) || (cDir == -1 && dx + cx <= xTo))
                {
                    cDir = lastDir;
                    addFoot = false;
                    skillID = -1;
                    dx = 0;
                    tick = 0;
                    for (int i = 0; i < charAttack.Length; i++)
                    {
                        charAttack[i].ApplyDamage(minionHps[i], 0, false, false);
                    }
                }
            }
        }
        if (skillID == 3)
        {
            uint idx = (uint)pIndex;
            Char ch_arg = charAttack[idx];
            xTo = ch_arg.cx;
            Char ch2 = charAttack[idx];
            int cy_arg = ch2.cy;
            yTo = cy_arg;
            cx = cx + (xTo - cx) / 3;
            cy = cy + (cy_arg - cy) / 3;
            if (GameCanvas.gameTick % 5 == 0)
            {
                EffecMn.addEff(new Effect(0x13, cx, cy, 2, 1, -1));
            }
            if (Res.tan(cx - xTo) > 0x14)
            {
                return;
            }
            if (Res.tan(cy - yTo) > 0x14)
            {
                return;
            }
            cx = xTo;
            cy = yTo;
            Char ch3 = charAttack[idx];
            ch3.ApplyDamage(minionHps[idx], 0, false, false);
            pIndex = pIndex + 1;
            if (pIndex == charAttack.Length)
            {
                skillID = -1;
                pIndex = 0;
            }
            return;
        }
    }
}

// RVA: 0x1EE300 Offset: 0x1ECF00 VA: 0x101EE300 Slot: 10
public override void paint(mGraphics a) {
  if (skillID == -1) {
    base.paint(a);
    return;
  }
  paintReturnMarker(a);
  a.Translate(0, GameCanvas.transY);
  int[] frames = Mabu.skillFrames[skillID];
  if (skillID == 0) {
    if (tick == 11) {
      addFoot = true;
      EffecMn.addEff(new Effect(0x13, cx, cy + 0x14, 2, 1, -1));
    }
    if (tick >= frames.Length - 1) {
      skillID = 2;
      goto PAINT;
    }
  }
  if (skillID == 1) {
    if (tick == frames.Length - 1) {
      cy -= 0xF;
      skillID = 3;
      goto PAINT;
    }
  }
  tick++;
  if (tick > frames.Length - 1) {
    tick = 0;
  }
  frame = frames[tick];
PAINT:
  SpriteData sprData;
  if (skillID == 0 || skillID == 1) {
    sprData = Mabu.data1;
  } else {
    sprData = Mabu.data2;
  }
  sprData.Paint(a, frame, cx, bobOffsetY + cy, (cDir != 1) ? 1 : 0, 2);
  a.Translate(0, -GameCanvas.transY);
}

// RVA: 0x1ED120 Offset: 0x1EBD20 VA: 0x101ED120
static Mabu()
{
    frameStand = new int[] { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 };
    frameMove = new int[] { 0, 0, 6, 6, 7, 7, 8, 8, 9, 9, 9, 9, 9, 10, 10 };
    frameAttack = new int[] { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9, 10, 10, 11, 11, 12, 12 };
    frameHit = new int[] { 13, 13, 14, 14, 15, 15, 16, 16 };
    skillFrames = new int[4][] { frameStand, frameMove, frameAttack, frameHit };
}
}


