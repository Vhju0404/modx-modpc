// CharEntity — MOD X - H TEAM (ModX_Game).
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


public class BigBoss2 : Mob, IEntity // TypeDefIndex
{
// Fields
public static Image shadowBig; // 0x0
public static SpriteData data; // 0x4
public int targetX; // 0x178
public int targetY; // 0x17C
public int shadowX; // 0x180
public int shadowY; // 0x184
private bool foundGround; // 0x188
private int snapSteps; // 0x18C
public bool showShadow = true; // 0x190
private int frameIndex; // 0x194
private int curFrame; // 0x198
public static Image imgHP; // 0x8
private int paintOffY; // 0x19C
private int effSpread; // 0x1A0
public bool isBigBoss = true; // 0x1A4
private Char[] charAttack; // 0x1A8
private long[] longArray_eyh; // 0x1AC
private sbyte type; // 0x1B0
public int[] intArray_eyj = new int[12] { 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1 }; // 0x1B4
public int[] intArray_eyk = new int[12] { 0, 0, 0, 2, 2, 2, 3, 3, 3, 4, 4, 4 }; // 0x1B8
public int[] intArray_eyl = new int[12] { 0, 0, 0, 4, 4, 4, 5, 5, 5, 6, 6, 6 }; // 0x1BC
public int[] intArray_eym = new int[17] { 0, 0, 0, 7, 7, 7, 8, 8, 8, 9, 9, 9, 10, 10, 10, 11, 11 }; // 0x1C0
public int[] intArray_eyn = new int[4] { 1, 1, 7, 7 }; // 0x1C4
private bool effSpreading; // 0x1C8
private sbyte[] sbyteArray_eyp = new sbyte[2] { -1, 1 }; // 0x1CC
public int bossLevel; // 0x1D0

// Methods

// RVA: 0x17FEB0 Offset: 0x17EAB0 VA: 0x1017FEB0
public void getDataB() {
    int n108;
    SpriteData sprite;
    string text;
    string[] parts;
    SpriteData spr;
    string var4;
    string var5;
    BigBoss2.data = null;
    sprite = new SpriteData();
    BigBoss2.data = sprite;
    parts = new string[5];
    parts[0] = "/x";
    parts[1] = mGraphics.zoomLevel.ToString();
    parts[2] = "/effectdata/";
    n108 = 0x6c;
    parts[3] = n108.ToString();
    parts[4] = "/data";
    text = string.Concat(parts);
  try
  {
    spr = BigBoss2.data;
    spr.LoadByName2(text);
    spr = BigBoss2.data;
    n108 = 0x6c;
    var4 = n108.ToString();
    var5 = "/img.png";
    text = string.Concat("/effectdata/", var4, var5);
    spr.image = GameCanvas.LoadImage(text);
  }
  catch (Exception)
  {
      Service.GetInstance().clearAccProtect(templateId);
  }
  w = data.width;
  h = data.height;
}

// RVA: 0x17FC40 Offset: 0x17E840 VA: 0x1017FC40
public BigBoss2(int a, short b, short c, int d, long e, long f, int g) {
    mobId = a;
    yFirst = c;
    y = c;
    targetY = c;
    hpInjure = f;
    mp = e;
    x = b + 0x14;
    xFirst = b + 0x14;
    targetX = b + 0x14;
    templateId = d;
    w_hp_bar = 100;
    h_hp_bar = 6;
    len = 100;
    setInjure();
    getDataB();
    status = 2;
}

// RVA: 0x176430 Offset: 0x175030 VA: 0x10176430 Slot: 11
public override void UpdateAlt() {
  changBody = 0 != 0;
  return;
}

// RVA: 0x180A10 Offset: 0x17F610 VA: 0x10180A10
private void updateShadown() {
    int[] num1;
    int num2;
    int num3;
  num1 = intArray_eyj;
  num2 = frameIndex + 1;
  frameIndex = num2;
  if (num1.Length + -1 < num2) {
    frameIndex = 0;
  }
  curFrame = num1[frameIndex];
  if ((x != targetX) || (y != targetY)) {
    num3 = targetX - x;
    x = x + ((int)(num3 + (num3 >> 0x1f & 3U)) >> 2);
    num3 = targetY - y;
    y = y + ((int)(num3 + (num3 >> 0x1f & 3U)) >> 2);
  }
}

// RVA: 0x180B00 Offset: 0x17F700 VA: 0x10180B00
public void updateSuperEff() {
    int[] arr;
    int num1;
    int num2;
  if (type == '\x03') {
    if (frameIndex == intArray_eyl.Length + -1) {
      status = 2;
    }
    dir = (x < charAttack[0].cx ? 1 : 0) * 2 + -1;
    arr = intArray_eyl;
    num2 = frameIndex + 1;
    frameIndex = num2;
    if (arr.Length + -1 < num2) {
      frameIndex = 0;
    }
    curFrame = arr[frameIndex];
    num1 = charAttack[0].cx - x;
    x = x + ((int)(num1 + (num1 >> 0x1f & 3U)) >> 2);
    num1 = charAttack[0].cy - y;
    y = y + ((int)(num1 + (num1 >> 0x1f & 3U)) >> 2);
    targetX = x;
    if (frameIndex == 8) {
      for (int i = 0; i < charAttack.Length; i++) {
        Char c = charAttack[i];
          ServerEffect.addServerEffect(0x66, c.cx, c.cy, 1);
      }
    }
  }
  if (type != '\x04') {
    return;
  }
  if (frameIndex == intArray_eym.Length + -1) {
    status = 2;
  }
  dir = (x < charAttack[0].cx ? 1 : 0) * 2 + -1;
  arr = intArray_eym;
  num2 = frameIndex + 1;
  frameIndex = num2;
  if (arr.Length + -1 < num2) {
    frameIndex = 0;
  }
  curFrame = arr[frameIndex];
  if (frameIndex == 8) {
    for (int i = 0; i < charAttack.Length; i++) {
      Char c = charAttack[i];
        ServerEffect.addServerEffect(0x66, c.cx, c.cy, 1);
    }
  }
}

// RVA: 0x1814A0 Offset: 0x1800A0 VA: 0x101814A0 Slot: 5
public int GetY() {
  return y + -0x28;
}

// RVA: 0x178250 Offset: 0x176E50 VA: 0x10178250
public bool IsVisible() {
  return status != 0;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
private void update() {
  return;
}

// RVA: 0x180ED0 Offset: 0x17FAD0 VA: 0x10180ED0 Slot: 13
public override void Paint(mGraphics a) {
    if (BigBoss2.data == null || isHide)
    {
        return;
    }
    if (!isMafuba)
    {
        if (showShadow && status != 0)
        {
            a.DrawImageSimple(BigBoss2.shadowBig, shadowX, yFirst, 3);
            a.setClip(GameScr.camX, GameScr.camY - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
        }
        a.Translate(0, GameCanvas.transY);
        if (!changBody)
        {
            BigBoss2.data.Paint(a, curFrame, x, paintOffY + y, (dir != 1) ? 1 : 0, 2);
        }
        else
        {
            int flip = 2;
            if (dir == 1)
            {
                flip = 0;
            }
            SmallImage.PaintPart(a, (int)smallBody, x, paintOffY - 9 + y, flip, mGraphics.HCENTER | mGraphics.BOTTOM);
        }
        a.Translate(0, -GameCanvas.transY);
        a.SetArgbWithAlpha(0, 0.7f);
        a.FillRect(x - 0x1b, y - h - 5, 0x36, 6);
        a.SetColor(Color.red);
        a.FillRect(x - 0x1a, y - h - 4, (per * 0x34) / 100, 4);
        if (!effSpreading)
        {
            return;
        }
        effSpread = effSpread + 1;
        int typeId = 0x16;
        if (type == 2)
        {
            typeId = 0x13;
        }
        EffecMn.addEff(new Effect(typeId, effSpread * 0x32 + x, y + 0x19, 2, 1, -1));
        typeId = 0x16;
        if (type == 2)
        {
            typeId = 0x13;
        }
        EffecMn.addEff(new Effect(typeId, x - effSpread * 0x32, y + 0x19, 2, 1, -1));
        if (effSpread == 0x32)
        {
            effSpread = 0;
            effSpreading = false;
        }
        return;
    }
    if (changBody)
    {
        SmallImage.PaintPart(a, (int)smallBody, xMFB, yMFB, (dir != 1) ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM);
        return;
    }
    BigBoss2.data.Paint(a, curFrame, xMFB, yMFB, (dir != 1) ? 1 : 0, 2);
}

// RVA: 0x180DD0 Offset: 0x17F9D0 VA: 0x10180DD0
public void updateDead() {
    frameIndex = frameIndex + 1;
    if (intArray_eyk.Length - 1 < frameIndex)
    {
        frameIndex = 0;
    }
    curFrame = intArray_eyk[frameIndex];
    int newX = ((x < targetX) ? 1 : 0) * 4 - 2 + x;
    x = newX;
    y = targetY;
    dir = ((newX < targetX) ? 1 : 0) * 2 - 1;
    if (Res.tan(x - targetX) < 2)
    {
        x = targetX;
        status = 2;
    }
}

// RVA: 0x176DD0 Offset: 0x1759D0 VA: 0x10176DD0 Slot: 9
public bool IsAlive() {
  if (status == 0) {
    return true;
  }
  return status == 1;
}

// RVA: 0x17FB80 Offset: 0x17E780 VA: 0x1017FB80
static BigBoss2() { shadowBig = GameCanvas.LoadImage("/mainImage/shadowBig.png"); imgHP = GameCanvas.LoadImage("/mainImage/myTexture2dmobHP.png"); }

// RVA: 0x1808C0 Offset: 0x17F4C0 VA: 0x101808C0
private void updateInjure() {
    frameIndex = frameIndex + 1;
    if (intArray_eyj.Length - 1 < frameIndex)
    {
        frameIndex = 0;
    }
    curFrame = intArray_eyj[frameIndex];
    if (GameCanvas.gameTick == (GameCanvas.gameTick / 5) * 5)
    {
        int rx = Res.random_Am(x - 0x14, x + 0x14);
        int ry = Res.random_Am(y - 0x14, y);
        ServerEffect.addServerEffect(0xa7, rx, ry, 1);
    }
    if ((x != targetX) || (y != targetY))
    {
        int diff = targetX - x;
        x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        diff = targetY - y;
        y = y + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
    }
}

// RVA: 0x180470 Offset: 0x17F070 VA: 0x10180470
private void PaintShadow(mGraphics a) {
    int num2;
    int var1;
  a.DrawImageSimple(BigBoss2.shadowBig, shadowX, yFirst, 3);
  var1 = GameScr.camX;
  num2 = GameScr.camY;
  a.setClip(var1, num2 - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
  return;
}

// RVA: 0x1805A0 Offset: 0x17F1A0 VA: 0x101805A0 Slot: 12
public override void UpdateMovement() {
    if (status == 0)
    {
        return;
    }
    stopMoving();
    switch (status)
    {
    case 1:
        frameIndex = frameIndex + 1;
        if (intArray_eyj.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_eyj[frameIndex];
        if (GameCanvas.gameTick == (GameCanvas.gameTick / 5) * 5)
        {
            int rx = Res.random_Am(x - 0x14, x + 0x14);
            int ry = Res.random_Am(y - 0x14, y);
            ServerEffect.addServerEffect(0xa7, rx, ry, 1);
        }
        if ((x != targetX) || (y != targetY))
        {
            int diff = targetX - x;
            x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
            diff = targetY - y;
            y = y + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        }
        break;
    case 2:
        frameIndex = frameIndex + 1;
        if (intArray_eyj.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_eyj[frameIndex];
        if ((x != targetX) || (y != targetY))
        {
            int diff = targetX - x;
            x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
            diff = targetY - y;
            y = y + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        }
        break;
    case 3:
        updateSuperEff();
        break;
    case 5:
        timeStatus = 0;
        frameIndex = frameIndex + 1;
        if (intArray_eyk.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_eyk[frameIndex];
        int newX = ((x < targetX) ? 1 : 0) * 4 - 2 + x;
        x = newX;
        y = targetY;
        dir = ((newX < targetX) ? 1 : 0) * 2 - 1;
        if (Res.tan(x - targetX) < 2)
        {
            x = targetX;
            status = 2;
        }
        break;
    case 6:
        int stepY = p1 + 1;
        int newY = y + stepY;
        timeStatus = 0;
        p1 = stepY;
        y = newY;
        if (yFirst <= newY)
        {
            y = yFirst;
            p1 = 0;
            status = 5;
        }
        break;
    }
}

// RVA: 0x176D70 Offset: 0x175970 VA: 0x10176D70 Slot: 6
public int GetH() {
  return 0x28;
}

// RVA: 0x1814B0 Offset: 0x1800B0 VA: 0x101814B0 Slot: 8
void IEntity.Update() { if (status == 5) { status = 2; p1 = 0; p2 = 0; p3 = 0; bossLevel = 50; } }

// RVA: 0x176D40 Offset: 0x175940 VA: 0x10176D40 Slot: 4
public int getX() {
  return x;
}

// RVA: 0x1814F0 Offset: 0x1800F0 VA: 0x101814F0
public void SetType(short a) {
  targetX = (int)a;
  status = 5;
  return;
}

// RVA: 0x176D70 Offset: 0x175970 VA: 0x10176D70 Slot: 7
public int GetW() {
  return 0x28;
}

// RVA: 0x176410 Offset: 0x175010 VA: 0x10176410 Slot: 10
public override void SetDirection(short a) {
  changBody = 1 != 0;
  smallBody = a;
  return;
}

// RVA: 0x180250 Offset: 0x17EE50 VA: 0x10180250
private void stopMoving() {
    int num3;
    int num4;
    int num5;
    int var1;
    int var2;
    bool flag;
  var1 = x;
  num4 = (int)TileMap.size;
  shadowX = var1;
  snapSteps = 0;
  num5 = num4;
  if (0 < shadowY) {
    var2 = shadowY;
    flag = TileMap.hasTileFlag(var1, var2, 2);
    if (!flag) {
      num5 = shadowX;
      num3 = shadowY;
      num5 = TileMap.getTileType(num5 / num4, num3 / num4);
      if (num5 == 0) {
        foundGround = true;
        num5 = 0;
      }
      else {
        num5 = shadowY;
        num3 = shadowX;
        num4 = TileMap.getTileType(num3 / num4, num5 / num4);
        num5 = 0;
        if (num4 != 0) {
          var1 = shadowX;
          var2 = shadowY;
          flag = TileMap.hasTileFlag(var1, var2, 2);
          if (!flag) {
            shadowX = x;
            num5 = y;
            shadowY = num5;
            foundGround = false;
          }
        }
      }
      do {
        if (foundGround == false) {
          return;
        }
        if (9 < snapSteps) {
          return;
        }
        snapSteps = snapSteps + 1;
        num5 = shadowY + 0x18;
        var1 = shadowX;
        shadowY = num5;
        flag = TileMap.hasTileFlag(var1, num5, 2);
      } while (!flag);
      if (shadowY % 0x18 != 0) {
        shadowY = (shadowY / 0x18) * 0x18;
      }
    }
  }
  return;
}

// RVA: 0x179480 Offset: 0x178080 VA: 0x10179480
public void SetFrames(int[] a) {
    int num1;
  num1 = frameIndex + 1;
  frameIndex = num1;
  if (a.Length + -1 < num1) {
    frameIndex = 0;
  }
  curFrame = a[frameIndex];
}

// RVA: 0x180AB0 Offset: 0x17F6B0 VA: 0x10180AB0
public void SetTargets(Char[] a, long[] b, sbyte c) {
  charAttack = a;
  longArray_eyh = b;
  type = c;
  status = 3;
  return;
}
}


