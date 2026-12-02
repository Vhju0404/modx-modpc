// MobEntity — MOD X - H TEAM (ModX_Game).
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


public class BachTuoc : Mob, IEntity // TypeDefIndex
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
public bool showShadow; // 0x190
private int frameIndex; // 0x194
private int curFrame; // 0x198
public static Image imgHP; // 0x8
private int paintOffY; // 0x19C
private bool isRising; // 0x1A0
private bool isFalling; // 0x1A1
private int flySpeed; // 0x1A4
private int effSpread; // 0x1A8
public bool isBigBoss; // 0x1AC
private Char[] charAttack; // 0x1B0
private long[] longArray_ffw; // 0x1B4
private sbyte type; // 0x1B8
public int[] intArray_ffy; // 0x1BC
public int[] intArray_ffz; // 0x1C0
public int[] intArray_fga; // 0x1C4
public int[] intArray_fgb; // 0x1C8
public int[] intArray_fgc; // 0x1CC
public int[] intArray_fgd; // 0x1D0
public int[] intArray_fge; // 0x1D4
public int[] intArray_fgf; // 0x1D8
private bool effSpreading; // 0x1DC
private sbyte[] sbyteArray_fgh; // 0x1E0
public int bossLevel; // 0x1E4

// Methods

// RVA: 0x176D40 Offset: 0x175940 VA: 0x10176D40 Slot: 4
public int getX() {
  return x;
}

// RVA: 0x1796F0 Offset: 0x1782F0 VA: 0x101796F0
private void PaintShadow(mGraphics a) {
    int num2;
    int var1;
  a.DrawImageSimple(BachTuoc.shadowBig, shadowX, yFirst, 3);
  var1 = GameScr.camX;
  num2 = GameScr.camY;
  a.setClip(var1, num2 - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
  return;
}

// RVA: 0x176410 Offset: 0x175010 VA: 0x10176410 Slot: 10
public override void SetDirection(short a) {
  changBody = 1 != 0;
  smallBody = a;
  return;
}

// RVA: 0x179AF0 Offset: 0x1786F0 VA: 0x10179AF0
private void UpdateAi() {
    int[] num1;
    int num2;
  // IL2CPP pin VA 0x10179AF0: native has NO frameIndex<Length guard here — direct
  // index (cmp frameIndex,Length; jae IndexOutOfRange raise at 0x10179B7D); pass-1
  // guard was decompiler noise. num1.Length throws NRE on null (native je NRE 0x10179B78).
  num1 = intArray_ffy;
  num2 = frameIndex + 1;
  frameIndex = num2;
  if (num1.Length + -1 < num2) {
    frameIndex = 0;
  }
  curFrame = num1[frameIndex];
  if ((x != targetX) || (y != targetY)) {
    num2 = targetX - x;
    x = x + ((int)(num2 + (num2 >> 0x1f & 3U)) >> 2);
    num2 = targetY - y;
    y = y + ((int)(num2 + (num2 >> 0x1f & 3U)) >> 2);
  }
}

// RVA: 0x179B90 Offset: 0x178790 VA: 0x10179B90
public void SetTargets(Char[] a, long[] b, sbyte c) {
  charAttack = a;
  status = 3;
  longArray_ffw = b;
  type = c;
  frameIndex = 0;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void ResetState() { }

// RVA: 0x1790E0 Offset: 0x177CE0 VA: 0x101790E0
public void getDataB() {
    int n109;
    SpriteData sprite;
    string text;
    string[] parts;
    SpriteData spr;
    string var4;
    string var5;
  BachTuoc.data = null;
  sprite = new SpriteData();
  BachTuoc.data = sprite;
  parts = new string[5];
  parts[0] = "/x";
  parts[1] = mGraphics.zoomLevel.ToString();
  parts[2] = "/effectdata/";
  n109 = 0x6d;
  parts[3] = n109.ToString();
  parts[4] = "/data";
  text = string.Concat(parts);
  try
  {
  spr = BachTuoc.data;
  spr.LoadByName2(text);
  spr = BachTuoc.data;
  n109 = 0x6d;
  var4 = n109.ToString();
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

// RVA: 0x1790A0 Offset: 0x177CA0 VA: 0x101790A0 Slot: 8
void IEntity.Update() { if (status == 5) { status = 2; p1 = 0; p2 = 0; p3 = 0; bossLevel = 50; } }

// RVA: 0x179080 Offset: 0x177C80 VA: 0x10179080 Slot: 5
public int GetY() {
  return y + -0x32;
}

// RVA: 0x176DD0 Offset: 0x1759D0 VA: 0x10176DD0 Slot: 9
public bool IsAlive() {
  if (status == 0) {
    return true;
  }
  return status == 1;
}

// RVA: 0x179480 Offset: 0x178080 VA: 0x10179480
public void SetFrames(int[] a) {
    int num1;
  num1 = frameIndex + 1;
  // IL2CPP pin VA 0x10179480: native has NO frameIndex<Length guard here — direct
  // index (cmp frameIndex,Length; jae IndexOutOfRange raise at 0x101794CA); pass-1
  // guard was decompiler noise. a.Length throws NRE on null (native je NRE 0x101794C5).
  frameIndex = num1;
  if (a.Length + -1 < num1) {
    frameIndex = 0;
  }
  curFrame = a[frameIndex];
}

// RVA: 0x178260 Offset: 0x176E60 VA: 0x10178260
static BachTuoc() { imgHP = GameCanvas.LoadImage("/mainImage/myTexture2dmobHP.png"); }

// RVA: 0x179820 Offset: 0x178420 VA: 0x10179820
private void updateShadown() {
    frameIndex = frameIndex + 1;
    if (intArray_ffy.Length - 1 < frameIndex)
    {
        frameIndex = 0;
    }
    curFrame = intArray_ffy[frameIndex];
    if (GameCanvas.gameTick == (GameCanvas.gameTick / 5) * 5)
    {
        int rx = Res.random_Am(x - 0x19, x + 0x19);
        int ry = Res.random_Am(y - 0x1e, y - 10);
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

// RVA: 0x179BF0 Offset: 0x1787F0 VA: 0x10179BF0
public void updateSuperEff() {
    if (type == 0)
    {
        if (frameIndex == intArray_fgb.Length - 1)
        {
            status = 2;
        }
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            dir = ((x < charAttack[0].cx) ? 1 : 0) * 2 - 1;
        }
        frameIndex = frameIndex + 1;
        if (intArray_fgb.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_fgb[frameIndex];
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            int diff = charAttack[0].cx - x;
            x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
            diff = charAttack[0].cy - y;
            y = y + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        }
        targetX = x;
        if (frameIndex == 8 && charAttack != null)
        {
            for (int i = 0; i < charAttack.Length; i++)
            {
                if (charAttack[i] == null) continue;
                ServerEffect.addServerEffect(0x66, charAttack[i].cx, charAttack[i].cy, 1);
            }
        }
    }
    if (type == 1)
    {
        if (frameIndex == intArray_fgc.Length - 1)
        {
            status = 2;
        }
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            dir = ((x < charAttack[0].cx) ? 1 : 0) * 2 - 1;
        }
        frameIndex = frameIndex + 1;
        if (intArray_fgc.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_fgc[frameIndex];
        if (frameIndex == 8 && charAttack != null && longArray_ffw != null)
        {
            for (int i = 0; i < charAttack.Length && i < longArray_ffw.Length; i++)
            {
                if (charAttack[i] == null) continue;
                int dir_arg = -0x2d;
                if (dir == 1)
                {
                    dir_arg = 0x2d;
                }
                MonsterDart.addMonsterDart(x + dir_arg, y - 0x19, true, longArray_ffw[i], 0L, charAttack[i], 0x18);
            }
        }
    }
    if (type == 2)
    {
        if (frameIndex == intArray_fge.Length - 1)
        {
            status = 2;
        }
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            dir = ((x < charAttack[0].cx) ? 1 : 0) * 2 - 1;
        }
        frameIndex = frameIndex + 1;
        if (intArray_fge.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_fge[frameIndex];
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            int diff = charAttack[0].cx - x;
            x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        }
        targetX = x;
        targetY = y;
        if (frameIndex == 0xc && charAttack != null)
        {
            for (int i = 0; i < charAttack.Length; i++)
            {
                if (charAttack[i] == null) continue;
                ServerEffect.addServerEffect(0x66, charAttack[i].cx, charAttack[i].cy, 1);
            }
        }
    }
}

// RVA: 0x1786F0 Offset: 0x1772F0 VA: 0x101786F0 Slot: 12
public override void UpdateMovement() {
    if (status == 0)
    {
        return;
    }
    updateInjure();
    switch (status)
    {
    case 1:
        frameIndex = frameIndex + 1;
        if (intArray_ffy.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_ffy[frameIndex];
        if (GameCanvas.gameTick == (GameCanvas.gameTick / 5) * 5)
        {
            int rx = Res.random_Am(x - 0x19, x + 0x19);
            int ry = Res.random_Am(y - 0x1e, y - 10);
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
        if (intArray_ffy.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        curFrame = intArray_ffy[frameIndex];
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
    case 4:
        timeStatus = 0;
        if (isRising)
        {
            flySpeed = flySpeed + 1;
            y = y - flySpeed;
            frameIndex = frameIndex + 1;
            if (intArray_fge.Length - 1 < frameIndex)
            {
                frameIndex = 0;
            }
            curFrame = intArray_fge[frameIndex];
            if (y < -499)
            {
                isRising = false;
                isFalling = true;
                flySpeed = 0;
            }
        }
        if (isFalling)
        {
            flySpeed = flySpeed + 2;
            y = y + flySpeed;
            frameIndex = frameIndex + 1;
            x = targetX;
            if (intArray_fgf.Length - 1 < frameIndex)
            {
                frameIndex = 0;
            }
            curFrame = intArray_fgf[frameIndex];
            if (yFirst < y)
            {
                y = yFirst;
                isFalling = false;
                flySpeed = 0;
                status = 2;
                GameScr.shakeTicks = 10;
                effSpreading = true;
                return;
            }
        }
        break;
    case 5:
        timeStatus = 0;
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

// RVA: 0x176430 Offset: 0x175030 VA: 0x10176430 Slot: 11
public override void UpdateAlt() {
  changBody = 0 != 0;
  return;
}

// RVA: 0x179090 Offset: 0x177C90 VA: 0x10179090 Slot: 6
public int GetH() {
  return 0x32;
}

// RVA: 0x178300 Offset: 0x176F00 VA: 0x10178300
public BachTuoc(int a, short b, short c, int d, long e, long f, int g) {
    showShadow = true;
    isBigBoss = true;
    intArray_ffy = new int[12] { 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1 };
    intArray_ffz = new int[15] { 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 2, 2, 2 };
    intArray_fga = new int[7] { 1, 1, 2, 2, 3, 3, 2 };
    intArray_fgb = new int[12] { 0, 0, 0, 7, 7, 7, 8, 8, 8, 9, 9, 9 };
    intArray_fgc = new int[12] { 0, 0, 0, 10, 10, 10, 11, 11, 11, 12, 12, 12 };
    intArray_fgd = new int[24] { 0, 0, 1, 1, 4, 4, 6, 6, 8, 8, 25, 25, 26, 26, 28, 28, 30, 30, 32, 32, 2, 2, 1, 1 };
    intArray_fge = new int[21] { 4, 4, 4, 5, 5, 5, 6, 6, 6, 6, 6, 6, 3, 3, 3, 2, 2, 2, 1, 1, 1 };
    intArray_fgf = new int[12] { 6, 6, 6, 3, 3, 3, 2, 2, 2, 1, 1, 1 };
    sbyteArray_fgh = new sbyte[2] { -1, 1 };
    if (BachTuoc.shadowBig == null)
    {
        BachTuoc.shadowBig = GameCanvas.LoadImage("/mainImage/shadowBig.png");
    }
    mobId = a;
    w_hp_bar = 100;
    x = b + 0x14;
    targetX = b + 0x14;
    y = c;
    targetY = c;
    yFirst = c;
    mp = e;
    hpInjure = f;
    templateId = d;
    h_hp_bar = 6;
    len = 100;
    setInjure();
    getDataB();
    status = 2;
}

// RVA: 0x178AB0 Offset: 0x1776B0 VA: 0x10178AB0 Slot: 13
public override void Paint(mGraphics a) {
    if (BachTuoc.data == null || isHide)
    {
        return;
    }
    if (!isMafuba)
    {
        if (showShadow && status != 0)
        {
            a.DrawImageSimple(BachTuoc.shadowBig, shadowX, yFirst, 3);
            a.setClip(GameScr.camX, GameScr.camY - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
        }
        a.Translate(0, GameCanvas.transY);
        if (!changBody)
        {
            BachTuoc.data.Paint(a, curFrame, x, paintOffY + y, (dir != 1) ? 1 : 0, 2);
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
    BachTuoc.data.Paint(a, curFrame, xMFB, yMFB, (dir != 1) ? 1 : 0, 2);
}

// RVA: 0x1794D0 Offset: 0x1780D0 VA: 0x101794D0
private void updateInjure() {
    int num3;
    int num4;
    int var1;
    int var2;
    int n5i;
    bool n5b;
  var1 = x;
  num4 = (int)TileMap.size;
  if (num4 <= 0) {
    return;
  }
  shadowX = var1;
  snapSteps = 0;
  n5i = num4;
  if (0 < shadowY) {
    var2 = shadowY;
    n5b = TileMap.hasTileFlag(var1, var2, 2);
    if ((n5b ? 1 : 0) == '\0') {
      n5i = shadowX;
      num3 = shadowY;
      n5i = TileMap.getTileType(n5i / num4, num3 / num4);
      if (n5i == 0) {
        foundGround = 1 != 0;
        n5i = 0;
      }
      else {
        n5i = shadowY;
        num3 = shadowX;
        num4 = TileMap.getTileType(num3 / num4, n5i / num4);
        n5i = 0;
        if (num4 != 0) {
          var1 = shadowX;
          var2 = shadowY;
          n5b = TileMap.hasTileFlag(var1, var2, 2);
          if ((n5b ? 1 : 0) == '\0') {
            shadowX = x;
            n5i = y;
            shadowY = n5i;
            foundGround = 0 != 0;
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
        n5i = shadowY + 0x18;
        var1 = shadowX;
        shadowY = n5i;
        n5b = TileMap.hasTileFlag(var1, n5i, 2);
      } while ((n5b ? 1 : 0) == '\0');
      if (shadowY % 0x18 != 0) {
        shadowY = (shadowY / 0x18) * 0x18;
      }
    }
  }
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
private void updateMobStandWait() {
  return;
}

// RVA: 0x179970 Offset: 0x178570 VA: 0x10179970
private void setFly() {
    int num1;
    int num3;
    int num4;
    int num2i;
    int[] num2arr;
  if (isRising != false) {
    num1 = flySpeed + 1;
    num3 = y - num1;
    num2arr = intArray_fge;
    num4 = frameIndex + 1;
    flySpeed = num1;
    y = num3;
    frameIndex = num4;
    if (num2arr.Length + -1 < num4) {
      frameIndex = 0;
    }
    curFrame = num2arr[frameIndex];
    if (num3 < -499) {
      isRising = false;
      isFalling = true;
      flySpeed = 0;
    }
  }
  if (isFalling != false) {
    num2i = flySpeed + 2;
    num3 = y + num2i;
    num1 = frameIndex + 1;
    flySpeed = num2i;
    num2arr = intArray_fgf;
    x = targetX;
    y = num3;
    frameIndex = num1;
    if (num2arr != null && num2arr.Length > 0) {
      if (num2arr.Length + -1 < num1) {
        frameIndex = 0;
      }
      if (frameIndex >= 0 && frameIndex < num2arr.Length) {
        curFrame = num2arr[frameIndex];
      }
    }
    if (yFirst < num3) {
      y = yFirst;
      isFalling = 0 != 0;
      flySpeed = 0;
      status = 2;
      GameScr.shakeTicks = 10;
      effSpreading = 1 != 0;
    }
  }
  return;
}

// RVA: 0x176D70 Offset: 0x175970 VA: 0x10176D70 Slot: 7
public int GetW() {
  return 0x28;
}

// RVA: 0x178250 Offset: 0x176E50 VA: 0x10178250
public bool isInvisible() {
  return status != 0;
}
}


