// Mob269 — MOD X - H TEAM (ModX_Game).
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


public class NewBoss : Mob, IEntity // TypeDefIndex
{
// Fields
public static Image shadowBig; // 0x0
public int xTo; // 0x178
public int yTo; // 0x17C
public int xSd; // 0x180
public int ySd; // 0x184
public bool isShadown; // 0x188
private int tick; // 0x18C
private int frame; // 0x190
public static Image imgHP; // 0x4
private int offset; // 0x194
private bool injureThenDie; // 0x198
public bool changePos; // 0x199
private Char[] charAttack; // 0x19C
private long[] damages_ltg; // 0x1A0
private sbyte type; // 0x1A4
private int xTempRight; // 0x1A8
private int xTempLeft; // 0x1AC
private int yTemp; // 0x1B0
private sbyte[] sbyteArray_ltn; // 0x1B4
public int typeSuperEff; // 0x1B8
private int[][] intArrayArray_ltu; // 0x1BC

// Methods

// RVA: 0x201FB0 Offset: 0x200BB0 VA: 0x10201FB0 Slot: 7
public int GetW() {
  return h;
}

// RVA: 0x211FC0 Offset: 0x210BC0 VA: 0x10211FC0
public void clearBody() {
    bool num3;
    int num4;
    int var1;
    int var2;
  num4 = 0;
  var1 = x;
  xSd = var1;
  var2 = y;
  num3 = TileMap.hasTileFlag(var1, var2, 2);
  ySd = y;
  if ((num3 ? 1 : 0) == '\0') {
    do {
      if (0x1d < num4) {
        return;
      }
      num4 = num4 + 1;
      var1 = xSd;
      ySd = ySd + 0x18;
      num3 = TileMap.hasTileFlag(var1, ySd, 2);
    } while ((num3 ? 1 : 0) == '\0');
    if (ySd % 0x18 != 0) {
      ySd = (ySd / 0x18) * 0x18;
    }
  }
  return;
}

// RVA: 0x2120D0 Offset: 0x210CD0 VA: 0x102120D0
private void paintShadow(mGraphics a) {
    bool ch3;
    int num1;
    int num4;
    int num5;
    int num6;
    int var2;
  num5 = (int)TileMap.size;
  if (num5 <= 0) {
    return;
  }
  if ((TileMap.mapID >= 0x72 && TileMap.mapID <= 0x78) || TileMap.mapID == 0x7f || TileMap.mapID == 0x80) {
  }
  else {
    num6 = xSd;
    num4 = ySd;
    ch3 = TileMap.hasTileFlag(num5 / 2 + num6, num4 + 1, 4);
    num6 = num5;
    if (ch3 == false) {
      num4 = ySd;
      num1 = xSd;
      num4 = TileMap.getTileType((num1 - num5 / 2) / num5, (num4 + 1) / num5);
      if (num4 == 0) {
        num6 = 100;
        num4 = ySd + -0x1e;
        num4 = num4 - num4 % num5;
        num5 = xSd - xSd % num5;
        a.setClip(num5, num4, num6, 100);
      }
      else {
        num4 = xSd;
        num1 = ySd;
        num4 = TileMap.getTileType((num5 / 2 + num4) / num5, (num1 + 1) / num5);
        if (num4 == 0) {
          num4 = ySd + -0x1e;
          num4 = num4 - num4 % num5;
          num5 = xSd - xSd % num5;
          a.setClip(num5, num4, num6, 100);
        }
        else {
          num4 = ySd;
          num1 = xSd;
          ch3 = TileMap.hasTileFlag(num1 - num5 / 2, num4 + 1, 8);
          if (ch3 != false) {
            num4 = ySd + -0x1e;
            num4 = num4 - num4 % num5;
            num5 = (xSd / 0x18) * num5;
            a.setClip(num5, num4, num6, 100);
          }
        }
      }
    }
    else {
      num4 = ySd + -0x1e;
      num4 = num4 - num4 % num5;
      num5 = xSd - xSd % num5;
      a.setClip(num5, num4, num6, 100);
    }
  }
  a.DrawImageSimple(NewBoss.shadowBig, xSd, ySd + -5, 3);
  var2 = GameScr.camX;
  num5 = GameScr.camY;
  a.setClip(var2, num5 - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
  return;
}

// RVA: 0x2125D0 Offset: 0x2111D0 VA: 0x102125D0
public void SetTargets(Char[] a, long[] b, sbyte c, sbyte d) {
    int num1;
  charAttack = a;
  damages_ltg = b;
  type = c;
  dir = (int)d;
  status = 3;
  if ((x != xTo) || (y != yTo)) {
    num1 = xTo - x;
    x = x + ((int)(num1 + (num1 >> 0x1f & 3U)) >> 2);
    num1 = yTo - y;
    y = y + ((int)(num1 + (num1 >> 0x1f & 3U)) >> 2);
  }
  return;
}

// RVA: 0x176410 Offset: 0x175010 VA: 0x10176410 Slot: 10
public override void SetDirection(short a) {
  changBody = 1 != 0;
  smallBody = a;
  return;
}

// RVA: 0x201FA0 Offset: 0x200BA0 VA: 0x10201FA0 Slot: 5
public int GetY() {
  return y;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
private void bossEffHook() { }

// RVA: 0x178250 Offset: 0x176E50 VA: 0x10178250
public bool isUpdate() {
  return status != 0;
}

// RVA: 0x212990 Offset: 0x211590 VA: 0x10212990
public void move(short a, short b) {
    int num5;
    int var1;
    int var2;
    int var3;
    int var4;
  if (b == -1) {
    xTo = (int)a;
    status = 5;
    return;
  }
  var1 = x;
  var2 = y;
  var3 = xTo;
  var4 = yTo;
  num5 = Res.distance(var1, var2, var3, var4);
  if (num5 < 0x65) {
    xTo = (int)a;
    yTo = (int)b;
    status = 5;
    return;
  }
  x = (int)a;
  y = (int)b;
  status = 2;
  return;
}

// RVA: 0x2127D0 Offset: 0x2113D0 VA: 0x102127D0
public void updateSuperEff() {
    int[] arr = intArrayArray_ltu[1];
    tick = tick + 1;
    if (arr.Length - 1 < tick)
    {
        tick = 0;
    }
    frame = arr[tick];
    if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length || Mob.arrMobTemplate[templateId] == null)
    {
        return;
    }
    MobTemplate skill = Mob.arrMobTemplate[templateId];
    int step = (int)skill.speed;
    if (Res.tan(x - xTo) < step)
    {
        step = Res.tan(x - xTo);
    }
    y = yTo;
    int move = -step;
    if (x < xTo)
    {
        move = step;
    }
    move = move + x;
    x = move;
    if (move < xTo)
    {
        dir = 1;
    }
    else if (xTo < move)
    {
        dir = -1;
    }
    if (Res.tan(move - xTo) < 2)
    {
        x = xTo;
        status = 2;
    }
}

// RVA: 0x201FC0 Offset: 0x200BC0 VA: 0x10201FC0 Slot: 6
public int GetH() {
  return w;
}

// RVA: 0x176D40 Offset: 0x175940 VA: 0x10176D40 Slot: 4
public int getX() {
  return x;
}

// RVA: 0x212660 Offset: 0x211260 VA: 0x10212660
public void update() {
  if (intArrayArray_ltu == null || type + 1 < 0 || type + 1 >= intArrayArray_ltu.Length || intArrayArray_ltu[type + 1] == null || intArrayArray_ltu[type + 1].Length == 0) {
    status = 2;
    return;
  }
  int[] num4 = intArrayArray_ltu[type + 1];
  if (tick == num4.Length - 1) {
    status = 2;
  }
  tick = tick + 1;
  if (tick > num4.Length - 1) {
    tick = 0;
  }
  frame = num4[tick];
  if (intArrayArray_ltu.Length <= 16 || intArrayArray_ltu[15] == null || intArrayArray_ltu[16] == null || type - 1 < 0 || type - 1 >= intArrayArray_ltu[15].Length || type - 1 >= intArrayArray_ltu[16].Length) {
    return;
  }
  if (tick != intArrayArray_ltu[15][type - 1]) {
    return;
  }
  if (charAttack == null) {
    return;
  }
  for (int i = 0; i < charAttack.Length; i++)
  {
    if (charAttack[i] == null) continue;
    ServerEffect.addServerEffect(intArrayArray_ltu[16][type - 1], charAttack[i].cx, charAttack[i].cy, 1);
  }
}

// RVA: 0x212CA0 Offset: 0x2118A0 VA: 0x10212CA0 Slot: 12
public override void UpdateMovement() {
    if (intArrayArray_ltu == null)
    {
        if (Mob.arrMobTemplate != null && templateId >= 0 && templateId < Mob.arrMobTemplate.Length && Mob.arrMobTemplate[templateId] != null && Mob.arrMobTemplate[templateId].data != null)
        {
            updateMobWalk();
        }
        if (intArrayArray_ltu == null)
        {
            return;
        }
    }
    if (status == 0)
    {
        return;
    }
    xSd = x;
    ySd = y;
    if (!TileMap.hasTileFlag(xSd, ySd, 2))
    {
        int n = 0;
        bool landed = false;
        while (true)
        {
            if (0x1d < n)
            {
                break;
            }
            n = n + 1;
            ySd = ySd + 0x18;
            if (TileMap.hasTileFlag(xSd, ySd, 2))
            {
                landed = true;
                break;
            }
        }
        if (landed && ySd != (ySd / 0x18) * 0x18)
        {
            ySd = (ySd / 0x18) * 0x18;
        }
    }
    switch (status)
    {
    case 0:
    case 1:
        tick = tick + 1;
        int[] arr13 = intArrayArray_ltu[13];
        if (arr13.Length - 1 < tick)
        {
            tick = arr13.Length - 1;
        }
        frame = arr13[tick];
        if ((x != xTo) || (y != yTo))
        {
            int diff = xTo - x;
            x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
            diff = yTo - y;
            y = y + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        }
        break;
    case 2:
        int[] arr0 = intArrayArray_ltu[0];
        tick = tick + 1;
        if (arr0.Length - 1 < tick)
        {
            tick = 0;
        }
        frame = arr0[tick];
        if ((x != xTo) || (y != yTo))
        {
            int diff = xTo - x;
            x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
            diff = yTo - y;
            y = y + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        }
        break;
    case 3:
        update();
        break;
    case 5:
        timeStatus = 0;
        updateSuperEff();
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
    case 7:
        base.UpdateMovement();
        break;
    }
}

// RVA: 0x212430 Offset: 0x211030 VA: 0x10212430
private void updateMobFly() {
    tick = tick + 1;
    int[] arr = intArrayArray_ltu[13];
    if (arr.Length - 1 < tick)
    {
        tick = arr.Length - 1;
    }
    frame = arr[tick];
    if ((x != xTo) || (y != yTo))
    {
        int diff = xTo - x;
        x = x + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
        diff = yTo - y;
        y = y + ((int)(diff + (diff >> 0x1f & 3U)) >> 2);
    }
}

// RVA: 0x2125B0 Offset: 0x2111B0 VA: 0x102125B0
public void updateInjure() {
  status = 4;
  injureThenDie = 1 != 0;
  return;
}

// RVA: 0x176430 Offset: 0x175030 VA: 0x10176430 Slot: 11
public override void UpdateAlt() {
  changBody = 0 != 0;
  return;
}

// RVA: 0x176DD0 Offset: 0x1759D0 VA: 0x10176DD0 Slot: 9
public bool IsAlive() {
  if (status == 0) {
    return true;
  }
  return status == 1;
}

// RVA: 0x212C90 Offset: 0x211890 VA: 0x10212C90
public void setFly() {
  status = 0;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
private void updateMobAttack() {
  return;
}

// RVA: 0x2119C0 Offset: 0x2105C0 VA: 0x102119C0
public NewBoss(int a, short b, short c, int d, long e, long f, int g) {
    isShadown = true;
    changePos = true;
    xTempRight = -1;
    xTempLeft = -1;
    yTemp = -1;
    sbyteArray_ltn = new sbyte[2] { -1, 1 };
    intArrayArray_ltu = new int[17][];
    intArrayArray_ltu[0] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[1] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[2] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[3] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[4] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[5] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[6] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[7] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[8] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[9] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[10] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[11] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[12] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[13] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[14] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[15] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    intArrayArray_ltu[16] = new int[8] { 0, 0, 0, 0, 1, 1, 1, 1 };
    mobId = a;
    yFirst = c;
    y = c;
    yTo = c;
    hpInjure = f;
    mp = e;
    xFirst = b + 0x14;
    x = b + 0x14;
    xTo = b + 0x14;
    templateId = d;
    h_hp_bar = 6;
    w_hp_bar = 100;
    len = 100;
    setInjure();
    if (Mob.arrMobTemplate != null && templateId >= 0 && templateId < Mob.arrMobTemplate.Length && Mob.arrMobTemplate[templateId] != null && Mob.arrMobTemplate[templateId].data == null)
    {
        ((Service)(object)Service.GetInstance()).clearAccProtect(templateId);
    }
    status = 2;
    intArrayArray_ltu = null;
}

// RVA: 0x211890 Offset: 0x210490 VA: 0x10211890
static NewBoss() { shadowBig = GameCanvas.LoadImage("/mainImage/shadowBig.png"); imgHP = GameCanvas.LoadImage("/mainImage/myTexture2dmobHP.png"); }

// RVA: 0x212A60 Offset: 0x211660 VA: 0x10212A60
public void updateMobWalk() {
    try
    {
    intArrayArray_ltu = (int[][])Controller.lg_gqz.get(string.Concat(templateId.ToString(), string.Empty));
    w = Mob.arrMobTemplate[templateId].data.width;
    h = Mob.arrMobTemplate[templateId].data.height;
    }
    catch (Exception)
    {
    }
}

// RVA: 0x213010 Offset: 0x211C10 VA: 0x10213010 Slot: 13
public override void Paint(mGraphics a) {
    if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length || Mob.arrMobTemplate[templateId] == null)
    {
        return;
    }
    MobTemplate skill = Mob.arrMobTemplate[templateId];
    if (skill.data == null || isHide)
    {
        return;
    }
    if (!isMafuba)
    {
        if (isShadown)
        {
            paintShadow(a);
        }
        a.Translate(0, GameCanvas.transY);
        if (changBody)
        {
            int flip = 2;
            if (dir == 1)
            {
                flip = 0;
            }
            SmallImage.PaintPart(a, (int)smallBody, x, offset - 9 + y, flip, mGraphics.HCENTER | mGraphics.BOTTOM);
        }
        else
        {
        if (yTemp == -1)
        {
            yTemp = y;
        }
        if (TileMap.hasTileFlag(x + 0x21, y + offset, 4))
        {
            xTempLeft = TileMap.snapXToTile(x + 0x21) - 0x21;
            xTempRight = TileMap.snapXToTile(x + 0x21);
            if (xTempLeft < x && x < xTempRight && xTempRight != -1)
            {
                x = xTempLeft;
            }
        }
        if (y < yTemp && yTemp != -1)
        {
            x = x + 0x21;
            yTemp = y;
        }
        if (yTemp < y)
        {
            x = x - 0x21;
            yTemp = y;
        }
        skill.data.Paint(a, frame, x, offset + y, (dir != 1) ? 1 : 0, 2);
        }
        a.Translate(0, -GameCanvas.transY);
        if (mp <= 0)
        {
            return;
        }
        a.SetArgbWithAlpha(0, 0.7f);
        a.FillRect(x - 0x1b, y - h - 5, 0x36, 6);
        a.SetColor(Color.red);
        a.FillRect(x - 0x1a, y - h - 4, (per * 0x34) / 100, 4);
        return;
    }
    if (changBody)
    {
        SmallImage.PaintPart(a, (int)smallBody, xMFB, yMFB, (dir != 1) ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM);
        return;
    }
    skill.data.Paint(a, frame, xMFB, yMFB, (dir != 1) ? 1 : 0, 2);
}

// RVA: 0x211F70 Offset: 0x210B70 VA: 0x10211F70
public void SetPath(int[] a) {
    if (a == null || a.Length == 0) {
        return;
    }
    int num1;
  num1 = tick + 1;
  tick = num1;
  if (a.Length + -1 < num1) {
    tick = 0;
  }
  frame = a[tick];
}

// RVA: 0x213510 Offset: 0x212110 VA: 0x10213510 Slot: 8
void IEntity.Update() { if (status == 5) { status = 2; p1 = 0; p2 = 0; p3 = 0; typeSuperEff = 50; } }

// RVA: 0x212500 Offset: 0x211100 VA: 0x10212500
private void startDie() {
    int[] num1;
    int num2;
  num1 = intArrayArray_ltu[0];
  num2 = tick + 1;
  tick = num2;
  if (num1.Length - 1 < num2) {
    tick = 0;
  }
  frame = num1[tick];
  if (x != xTo || y != yTo) {
    num2 = xTo - x;
    x = x + ((num2 + (num2 >> 0x1f & 3)) >> 2);
    num2 = yTo - y;
    y = y + ((num2 + (num2 >> 0x1f & 3)) >> 2);
  }
  return;
}
}


