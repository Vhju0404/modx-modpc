// NpcEntity — MOD X - H TEAM (ModX_Game).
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


public class BigBoss : Mob, IEntity // TypeDefIndex
{
// Fields
public static Image shadowBig; // 0x0
public static SpriteData data; // 0x4
public int homeX; // 0x178
public int homeY; // 0x17C
public bool altForm; // 0x180
public int shadowX; // 0x184
public int shadowY; // 0x188
private bool foundGround; // 0x18C
private int groundStep; // 0x190
public bool showShadow; // 0x194
private int frameIndex; // 0x198
private int currentFrame; // 0x19C
private int paintYOffset; // 0x1A0
private bool isRising; // 0x1A4
private bool isFalling; // 0x1A5
private int flyStep; // 0x1A8
private int effectCounter; // 0x1AC
public bool isActive; // 0x1B0
private Char[] charAttack; // 0x1B4
private long[] longArray_fdx; // 0x1B8
private sbyte type; // 0x1BC
public int[] intArray_fdz; // 0x1C0
public int[] intArray_fea; // 0x1C4
public int[] intArray_feb; // 0x1C8
public int[] intArray_fec; // 0x1CC
public int[] intArray_fed; // 0x1D0
public int[] intArray_fee; // 0x1D4
public int[] intArray_fef; // 0x1D8
public int[] intArray_feg; // 0x1DC
public int[] intArray_feh; // 0x1E0
public int[] intArray_fei; // 0x1E4
public int[] intArray_fej; // 0x1E8
private bool trailActive; // 0x1EC
private sbyte[] sbyteArray_fel; // 0x1F0
public int attackPhase; // 0x1F4

// Methods

// RVA: 0x176410 Offset: 0x175010 VA: 0x10176410 Slot: 10
public override void SetDirection(short a) {
  changBody = 1 != 0;
  smallBody = a;
  return;
}

// RVA: 0x176430 Offset: 0x175030 VA: 0x10176430 Slot: 11
public override void UpdateAlt() {
  changBody = 0 != 0;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
private void UpdateTarget() { }

// RVA: 0x176D40 Offset: 0x175940 VA: 0x10176D40 Slot: 4
public int getX() {
  return x;
}

// RVA: 0x1777D0 Offset: 0x1763D0 VA: 0x101777D0
private void PaintShadow(mGraphics a) {
    int num2;
    int var1;
  a.DrawImageSimple(BigBoss.shadowBig, shadowX, yFirst, 3);
  var1 = GameScr.camX;
  num2 = GameScr.camY;
  a.setClip(var1, num2 - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
  return;
}

// RVA: 0x176DF0 Offset: 0x1759F0 VA: 0x10176DF0
public void getDataB2() {
    int n100;
    SpriteData sprite;
    string text;
    string[] parts;
    SpriteData spr;
    string var4;
    string var5;
    BigBoss.data = null;
    sprite = new SpriteData();
    BigBoss.data = sprite;
    parts = new string[5];
    parts[0] = "/x";
    parts[1] = mGraphics.zoomLevel.ToString();
    parts[2] = "/effectdata/";
    n100 = 0x64;
    parts[3] = n100.ToString();
    parts[4] = "/data";
    text = string.Concat(parts);
  try
  {
    spr = BigBoss.data;
    spr.LoadByName2(text);
    spr = BigBoss.data;
    n100 = 0x64;
    var4 = n100.ToString();
    var5 = "/img.png";
    text = string.Concat("/effectdata/", var4, var5);
    spr.image = GameCanvas.LoadImage(text);
  }
  catch (Exception)
  {
      Service.GetInstance().clearAccProtect(templateId);
  }
  status = 2;
  w = data.width;
  h = data.height;
}

// RVA: 0x177190 Offset: 0x175D90 VA: 0x10177190
public void getDataB() {
    int n101;
    SpriteData sprite;
    string text;
    string[] parts;
    SpriteData spr;
    string var4;
    string var5;
    BigBoss.data = null;
    sprite = new SpriteData();
    BigBoss.data = sprite;
    parts = new string[5];
    parts[0] = "/x";
    parts[1] = mGraphics.zoomLevel.ToString();
    parts[2] = "/effectdata/";
    n101 = 0x65;
    parts[3] = n101.ToString();
    parts[4] = "/data";
    text = string.Concat(parts);
  try
  {
    spr = BigBoss.data;
    spr.LoadByName2(text);
    spr = BigBoss.data;
    n101 = 0x65;
    var4 = n101.ToString();
    var5 = "/img.png";
    text = string.Concat("/effectdata/", var4, var5);
    spr.image = GameCanvas.LoadImage(text);
    Res.Log("read xong data");
  }
  catch (Exception)
  {
      Service.GetInstance().clearAccProtect(templateId);
  }
  w = data.width;
  h = data.height;
}

// RVA: 0x176D80 Offset: 0x175980 VA: 0x10176D80 Slot: 6
public int GetH() {
  return 0x3c;
}

// RVA: 0x176D70 Offset: 0x175970 VA: 0x10176D70 Slot: 7
public int GetW() {
  return 0x28;
}

// RVA: 0x176D90 Offset: 0x175990 VA: 0x10176D90 Slot: 8
void IEntity.Update() { if (status == 5) { status = 2; p1 = 0; p2 = 0; p3 = 0; attackPhase = 50; } }

// RVA: 0x176440 Offset: 0x175040 VA: 0x10176440 Slot: 12
public override void UpdateMovement() {
    if (status != 0)
    {
        startDie();
        switch (status)
        {
            case 1:
                stopMoving();
                return;
            case 2:
            {
                int[] array = altForm ? intArray_fea : intArray_fdz;
                frameIndex++;
                if (array.Length - 1 < frameIndex)
                {
                    frameIndex = 0;
                }
                currentFrame = array[frameIndex];
                if (x != xFirst || y != yFirst)
                {
                    x += (xFirst - x) / 4;
                    y += (yFirst - y) / 4;
                    return;
                }
                break;
            }
            case 3:
                update();
                return;
            case 4:
            {
                timeStatus = 0;
                if (isRising)
                {
                    int step = flyStep + 1;
                    int newY = y - step;
                    flyStep = step;
                    y = newY;
                    frameIndex++;
                    if (intArray_fei.Length - 1 < frameIndex)
                    {
                        frameIndex = 0;
                    }
                    currentFrame = intArray_fei[frameIndex];
                    if (newY < -499)
                    {
                        isRising = false;
                        isFalling = true;
                        flyStep = 0;
                    }
                }
                if (isFalling)
                {
                    int step2 = flyStep + 2;
                    int newY2 = y + step2;
                    frameIndex++;
                    flyStep = step2;
                    x = homeX;
                    y = newY2;
                    if (intArray_fej.Length - 1 < frameIndex)
                    {
                        frameIndex = 0;
                    }
                    currentFrame = intArray_fej[frameIndex];
                    if (yFirst < newY2)
                    {
                        y = yFirst;
                        isFalling = false;
                        flyStep = 0;
                        status = 2;
                        GameScr.shakeTicks = 10;
                        trailActive = true;
                        return;
                    }
                }
                break;
            }
            case 5:
                timeStatus = 0;
                return;
            case 6:
            {
                int step3 = p1 + 1;
                int newY3 = y + step3;
                timeStatus = 0;
                p1 = step3;
                y = newY3;
                if (yFirst <= newY3)
                {
                    y = yFirst;
                    p1 = 0;
                    status = 5;
                }
                break;
            }
        }
    }
}

// RVA: 0x176D50 Offset: 0x175950 VA: 0x10176D50 Slot: 5
public int GetY() {
    int num1;
  num1 = y + -0x14;
  if (altForm == false) {
    num1 = y + -0x3c;
  }
  return num1;
}

// RVA: 0x177A50 Offset: 0x176650 VA: 0x10177A50
private void updateShadown() {
    int num1;
    int[] num2;
    int num3;
    int num4;
    int num5;
  if (isRising != false) {
    num1 = flyStep + 1;
    num3 = y - num1;
    num2 = intArray_fei;
    num4 = frameIndex + 1;
    flyStep = num1;
    y = num3;
    frameIndex = num4;
    if (num2.Length + -1 < num4) {
      frameIndex = 0;
    }
    currentFrame = num2[frameIndex];
    if (num3 < -499) {
      isRising = false;
      isFalling = true;
      flyStep = 0;
    }
  }
  if (isFalling != false) {
    num5 = flyStep + 2;
    num3 = y + num5;
    num1 = frameIndex + 1;
    flyStep = num5;
    num2 = intArray_fej;
    x = homeX;
    y = num3;
    frameIndex = num1;
    if (num2.Length + -1 < num1) {
      frameIndex = 0;
    }
    currentFrame = num2[frameIndex];
    if (yFirst < num3) {
      y = yFirst;
      isFalling = false;
      flyStep = 0;
      status = 2;
      GameScr.shakeTicks = 10;
      trailActive = true;
    }
  }
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void updateSuperEff() {
  return;
}

// RVA: 0x177C90 Offset: 0x176890 VA: 0x10177C90
public void SetTargets(Char[] a, long[] b, sbyte c) {
  charAttack = a;
  longArray_fdx = b;
  type = c;
  frameIndex = 0;
  if ('\x02' < c) {
    if (c == '\x03') {
      isRising = 1 != 0;
      status = 4;
      return;
    }
    if (c != '\a') {
      return;
    }
  }
  status = 3;
  return;
}

// RVA: 0x177D00 Offset: 0x176900 VA: 0x10177D00
public void update() {
    if (type == 7)
    {
        if (frameIndex > 8)
        {
            frameIndex = 8;
        }
        frameIndex++;
        if (intArray_fed.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        currentFrame = intArray_fed[frameIndex];
        if (GameCanvas.gameTick % 4 == 0)
        {
            int num = -15;
            if (dir == 1)
            {
                num = 15;
            }
            ServerEffect.addServerEffect(70, num + x, y - 40, 1);
        }
    }
    if (type == 0)
    {
        if (frameIndex == intArray_fed.Length - 1)
        {
            status = 2;
        }
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            dir = x < charAttack[0].cx ? 1 : -1;
        }
        frameIndex++;
        if (intArray_fed.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        currentFrame = intArray_fed[frameIndex];
        if (frameIndex == 8 && charAttack != null && longArray_fdx != null)
        {
            for (int i = 0; i < charAttack.Length && i < longArray_fdx.Length; i++)
            {
                if (charAttack[i] == null) continue;
                int num2 = -45;
                if (dir == 1)
                {
                    num2 = 45;
                }
                MonsterDart.addMonsterDart(x + num2, y - 30, true, longArray_fdx[i], 0L, charAttack[i], 24);
            }
        }
    }
    if (type == 1)
    {
        int[] array = altForm ? intArray_feg : intArray_fee;
        if (frameIndex == array.Length - 1)
        {
            status = 2;
        }
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            dir = x < charAttack[0].cx ? 1 : -1;
        }
        frameIndex++;
        if (array.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        currentFrame = array[frameIndex];
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            x += (charAttack[0].cx - x) / 4;
            y += (charAttack[0].cy - y) / 4;
        }
        if (frameIndex == 18 && charAttack != null)
        {
            for (int i = 0; i < charAttack.Length; i++)
            {
                if (charAttack[i] == null) continue;
                ServerEffect.addServerEffect(102, charAttack[i].cx, charAttack[i].cy, 1);
            }
        }
    }
    if (type == 2)
    {
        int[] array2 = altForm ? intArray_feh : intArray_fef;
        if (frameIndex == array2.Length - 1)
        {
            status = 2;
        }
        if (charAttack != null && charAttack.Length > 0 && charAttack[0] != null)
        {
            dir = x < charAttack[0].cx ? 1 : -1;
        }
        frameIndex++;
        if (array2.Length - 1 < frameIndex)
        {
            frameIndex = 0;
        }
        currentFrame = array2[frameIndex];
        if (frameIndex == 13)
        {
            GameScr.shakeTicks = 10;
            trailActive = true;
        }
    }
}

// RVA: 0x176000 Offset: 0x174C00 VA: 0x10176000
public BigBoss(int a, short b, short c, int d, long e, long f, int g) {
    showShadow = true;
    isActive = true;
    intArray_fdz = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
    intArray_fea = new int[] { 37, 37, 37, 38, 38, 38, 39, 39, 40, 40, 40, 39, 39, 39, 38, 38, 38 };
    intArray_feb = new int[] { 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 2, 2, 2 };
    intArray_fec = new int[] { 1, 1, 2, 2, 3, 3, 2 };
    intArray_fed = new int[] { 0, 0, 34, 34, 35, 35, 36, 36, 2, 2, 1, 1 };
    intArray_fee = new int[] { 0, 0, 0, 4, 4, 6, 6, 9, 9, 10, 10, 13, 13, 15, 15, 17, 17, 19, 19, 21, 21, 23, 23 };
    intArray_fef = new int[] { 0, 0, 1, 1, 4, 4, 6, 6, 8, 8, 25, 25, 26, 26, 28, 28, 30, 30, 32, 32, 2, 2, 1, 1 };
    intArray_feg = new int[] { 37, 37, 5, 5, 7, 7, 11, 11, 14, 14, 16, 16, 18, 18, 20, 20, 22, 22, 24, 24 };
    intArray_feh = new int[] { 37, 37, 37, 38, 38, 5, 5, 7, 7, 11, 11, 27, 27, 29, 29, 31, 31, 33, 33, 38, 38 };
    intArray_fei = new int[] { 8, 8, 9, 9, 10, 10, 12, 12 };
    intArray_fej = new int[] { 0, 0, 1, 1, 4, 4, 6, 6, 8, 8, 25, 25, 26, 26, 28, 28, 30, 30, 32, 32, 2, 2, 1, 1 };
    sbyteArray_fel = new sbyte[] { -1, 1 };
    x = b + 20;
    xFirst = b + 20;
    y = c;
    yFirst = c;
    mobId = a;
    mp = e;
    hpInjure = f;
    templateId = d;
    w_hp_bar = 100;
    h_hp_bar = 6;
    len = 100;
    setInjure();
    if (g == 0)
    {
        getDataB();
        status = 2;
        return;
    }
    if (g == 1)
    {
        getDataB2();
        status = 2;
        return;
    }
    if (g == 2)
    {
        getDataB2();
        altForm = true;
    }
    status = 2;
}

// RVA: 0x177560 Offset: 0x176160 VA: 0x10177560
public void SetFrames(int[] a) {
    if (a == null || a.Length == 0) {
        return;
    }
    int num1;
  num1 = frameIndex + 1;
  frameIndex = num1;
  if (a.Length + -1 < num1) {
    frameIndex = 0;
  }
  if (frameIndex < a.Length) {
    currentFrame = a[frameIndex];
    return;
  }
}

// RVA: 0x177C70 Offset: 0x176870 VA: 0x10177C70
public void UpdateAi() {
  status = 4;
  isRising = 1 != 0;
  return;
}

// RVA: 0x177BD0 Offset: 0x1767D0 VA: 0x10177BD0
private void updateMobFly() {
    int[] array = altForm ? intArray_fea : intArray_fdz;
    frameIndex++;
    if (array.Length - 1 < frameIndex)
    {
        frameIndex = 0;
    }
    currentFrame = array[frameIndex];
    if (x != xFirst || y != yFirst)
    {
        x += (xFirst - x) / 4;
        y += (yFirst - y) / 4;
    }
}

// RVA: 0x178250 Offset: 0x176E50 VA: 0x10178250
public bool isSpecial() {
  return status != 0;
}

// RVA: 0x175F70 Offset: 0x174B70 VA: 0x10175F70
static BigBoss() { shadowBig = GameCanvas.LoadImage("/mainImage/shadowBig.png"); }

// RVA: 0x176DD0 Offset: 0x1759D0 VA: 0x10176DD0 Slot: 9
public bool IsAlive() {
  if (status == 0) {
    return true;
  }
  return status == 1;
}

// RVA: 0x176720 Offset: 0x175320 VA: 0x10176720 Slot: 13
public override void Paint(mGraphics a) {
    if (BigBoss.data == null || isHide)
    {
        return;
    }
    if (!isMafuba)
    {
        if (showShadow && status != 0)
        {
            a.DrawImageSimple(BigBoss.shadowBig, shadowX, yFirst, 3);
            a.setClip(GameScr.camX, GameScr.camY - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
        }
            a.Translate(0, GameCanvas.transY);
            if (!changBody)
            {
                BigBoss.data.Paint(a, currentFrame, x, paintYOffset + y, dir != 1 ? 1 : 0, 2);
            }
            else
            {
                int flip = 2;
                if (dir == 1)
                {
                    flip = 0;
                }
                SmallImage.PaintPart(a, (int)smallBody, x, paintYOffset - 9 + y, flip, mGraphics.HCENTER | mGraphics.BOTTOM);
            }
            a.Translate(0, -GameCanvas.transY);
            a.SetArgbWithAlpha(0, 0.7f);
            a.FillRect(x - 27, y - h - 5, 54, 6);
            a.SetColor(new Color(1f, 0f, 0f, 1f));
            a.FillRect(x - 26, y - h - 4, per * 52 / 100, 4);
            if (!trailActive)
            {
                return;
            }
            mSystem.println("type= " + type);
            effectCounter++;
            int effectType = 22;
            if (type == 2)
            {
                effectType = 19;
            }
            EffecMn.addEff(new Effect(effectType, effectCounter * 50 + x, y + 25, 2, 1, -1));
            int effectType2 = 22;
            if (type == 2)
            {
                effectType2 = 19;
            }
            EffecMn.addEff(new Effect(effectType2, x - effectCounter * 50, y + 25, 2, 1, -1));
            if (effectCounter != 50)
            {
                return;
            }
            effectCounter = 0;
            trailActive = false;
            return;
    }
    if (changBody)
    {
        SmallImage.PaintPart(a, (int)smallBody, xMFB, yMFB, dir != 1 ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM);
        return;
    }
    BigBoss.data.Paint(a, currentFrame, xMFB, yMFB, dir != 1 ? 1 : 0, 2);
}

// RVA: 0x1775B0 Offset: 0x1761B0 VA: 0x101775B0
private void startDie() {
    int num3;
    int num4;
    int num5;
    int var1;
    int var2;
  var1 = x;
  num4 = (int)TileMap.size;
  if (num4 <= 0) {
    return;
  }
  shadowX = var1;
  groundStep = 0;
  num5 = num4;
  if (0 < shadowY) {
    var2 = shadowY;
    bool flag = TileMap.hasTileFlag(var1, var2, 2);
    if (!flag) {
      num5 = shadowX;
      num3 = shadowY;
      num5 = TileMap.getTileType(num5 / num4, num3 / num4);
      if (num5 == 0) {
        foundGround = 1 != 0;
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
            foundGround = 0 != 0;
          }
        }
      }
      do {
        if (foundGround == false) {
          return;
        }
        if (9 < groundStep) {
          return;
        }
        groundStep = groundStep + 1;
        num5 = shadowY + 0x18;
        var1 = shadowX;
        shadowY = num5;
      } while (!TileMap.hasTileFlag(var1, num5, 2));
      if (shadowY % 0x18 != 0) {
        shadowY = (shadowY / 0x18) * 0x18;
      }
    }
  }
  return;
}

// RVA: 0x1778E0 Offset: 0x1764E0 VA: 0x101778E0
private void stopMoving() {
    int[] array = altForm ? intArray_fea : intArray_fdz;
    frameIndex++;
    if (array.Length - 1 < frameIndex)
    {
        frameIndex = 0;
    }
    currentFrame = array[frameIndex];
    if (GameCanvas.gameTick % 5 == 0)
    {
        int x_arg = Res.random_Am(x - 30, x + 30);
        int yLo, yHi;
        if (!altForm)
        {
            yLo = y - 40;
            yHi = y - 20;
        }
        else
        {
            yLo = y;
            yHi = y + 20;
        }
        int y_arg = Res.random_Am(yLo, yHi);
        ServerEffect.addServerEffect(167, x_arg, y_arg, 1);
    }
    if (x != xFirst || y != yFirst)
    {
        x += (xFirst - x) / 4;
        y += (yFirst - y) / 4;
    }
}
}


