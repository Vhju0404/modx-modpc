// ItemMap — MOD X - H TEAM (ModX_Game).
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


public class ItemMap : IEntity // TypeDefIndex
{
// Fields
public int x; // 0x8
public int y; // 0xC
public int xEnd; // 0x10
public int yEnd; // 0x14
public int f; // 0x18
public int vx; // 0x1C
public int vy; // 0x20
public int playerId; // 0x24
public int itemMapID; // 0x28
public int IdCharMove; // 0x2C
public ItemTemplate template; // 0x30
public sbyte status; // 0x34
public bool isHintFocus; // 0x35
public int rO; // 0x38
public int xO; // 0x3C
public int yO; // 0x40
public int angle; // 0x44
public int iAngle; // 0x48
public int iDot; // 0x4C
public int[] intArray_irs; // 0x50
public int[] intArray_irt; // 0x54
public int[] intArray_iru; // 0x58
public int[] dotYs; // 0x5C
public int count; // 0x60
public int countAura; // 0x64
public static Image imageFlare; // 0x0
public static Image imageAuraItem1; // 0x4
public static Image imageAuraItem2; // 0x8
public static Image imageAuraItem3; // 0xC

// Methods

// RVA: 0x3D3380 Offset: 0x3D1F80 VA: 0x103D3380
private void UpdateEffect() {
    xO = x;
    yO = y;
    iDot = 0x78;
    angle = 0;
    if (!GameCanvas.lowGraphic)
    {
        iAngle = 0x168 / iDot;
        intArray_irs = new int[iDot];
        intArray_irt = new int[iDot];
        intArray_iru = new int[iDot];
        dotYs = new int[iDot];
        setAuraItem();
    }
}

// RVA: 0x3D2BE0 Offset: 0x3D17E0 VA: 0x103D2BE0
public void setPoint(int a, int b) {
  xEnd = a;
  yEnd = b;
  vx = a - x >> 2;
  vy = b - y >> 2;
  status = 2;
  return;
}

// RVA: 0x3D2A90 Offset: 0x3D1690 VA: 0x103D2A90
public ItemMap(short a, short b, int c, int d, int e, int f_arg) {
    ItemTemplate var1t;
    string var1;
    string var2;
    string var3;
    string var5;
  itemMapID = (int)a;
  var1t = ItemTemplateRegistry.GetTemplate((short)(b));
  template = var1t;
  x = e;
  xEnd = e;
  y = d;
  yEnd = f_arg;
  vx = e - c >> 2;
  vy = 5;
  var1 = "playerid=  ";
  var2 = playerId.ToString();
  var3 = " myid= ";
  var5 = Char.GetChar().cID.ToString();
  var1 = string.Concat(var1, var2, var3, var5);
  GameCanvas.debug(var1, 0);
  return;
}

// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0 Slot: 5
public int GetY() {
  return y;
}

// RVA: 0x3D39A0 Offset: 0x3D25A0 VA: 0x103D39A0 Slot: 7
public int GetW() {
  return 0x14;
}

// RVA: 0x3D2C10 Offset: 0x3D1810 VA: 0x103D2C10
public void update() {
    if (status == 2 && x == xEnd && y == yEnd)
    {
        GameScr.ll_hqa.addElement(this);
        if (Char.GetChar().itemFocus == null)
        {
            return;
        }
        if (Char.GetChar().itemFocus != this)
        {
            return;
        }
        Char.GetChar().itemFocus = null;
        return;
    }
    if (status > 0)
    {
        if (vx == 0)
        {
            x = xEnd;
        }
        if (vy == 0)
        {
            y = yEnd;
        }
        if (x != xEnd)
        {
            int newX = x + vx;
            x = newX;
            if (vx > 0 && newX > xEnd)
            {
                x = xEnd;
            }
            else if (vx < 0 && newX < xEnd)
            {
                x = xEnd;
            }
        }
        if (y != yEnd)
        {
            int newY = y + vy;
            y = newY;
            if (vy > 0 && newY > yEnd)
            {
                y = yEnd;
            }
            else if (vy < 0 && newY < yEnd)
            {
                y = yEnd;
            }
        }
    }
    else
    {
        status = (sbyte)(status - 4);
        if (status < -12)
        {
            y = y - 12;
            status = 1;
        }
    }
    if (template != null && template.type == 0x16)
    {
        int num1 = countAura + 1;
        int num2 = count + 1;
        countAura = num1;
        count = num2;
        if (num1 >= 40)
        {
            countAura = 0;
        }
        if (iDot <= num2)
        {
            count = 0;
        }
        if (count % 10 == 0 && !GameCanvas.lowGraphic) { ServerEffect.addServerEffect(0x72, x - 5, y - 0x1e, 1); }
    }
}

// RVA: 0x3D25C0 Offset: 0x3D11C0 VA: 0x103D25C0
static ItemMap() { imageFlare = GameCanvas.LoadImage("/mainImage/myTexture2dflare.png"); imageAuraItem1 = GameCanvas.LoadImage("/mainImage/myTexture2ditemaura1.png"); imageAuraItem2 = GameCanvas.LoadImage("/mainImage/myTexture2ditemaura2.png"); imageAuraItem3 = GameCanvas.LoadImage("/mainImage/myTexture2ditemaura3.png"); }

// RVA: 0x3D3360 Offset: 0x3D1F60 VA: 0x103D3360
private bool isAuraItem() {
    return template != null && template.type == 0x16;
}

// RVA: 0x1E45F0 Offset: 0x1E31F0 VA: 0x101E45F0 Slot: 4
public int getX() {
  return x;
}

// RVA: 0x3D39A0 Offset: 0x3D25A0 VA: 0x103D39A0 Slot: 6
public int GetH() {
  return 0x14;
}

// RVA: 0x1557D0 Offset: 0x1543D0 VA: 0x101557D0 Slot: 9
public bool IsAlive() {
  return false;
}

// RVA: 0x3D3740 Offset: 0x3D2340 VA: 0x103D3740
private void setAuraItem() {
  if (GameCanvas.lowGraphic) {
    return;
  }
  for (int i = 0; i < intArray_irt.Length; i++) {
    int cosAngle = Res.cos(angle);
    int randAngle = Res.random_Am_0(angle);
    intArray_irt[i] = Res.tan((cosAngle * rO + ((cosAngle * rO >> 31) & 0x3FF)) >> 10);
    intArray_irs[i] = Res.tan((randAngle * rO + ((randAngle * rO >> 31) & 0x3FF)) >> 10);
    if (angle < 0x5a) {
      intArray_iru[i] = intArray_irs[i] + xO;
      dotYs[i] = yO - intArray_irt[i];
    }
    else if (angle < 0xb4) {
      intArray_iru[i] = xO - intArray_irs[i];
      dotYs[i] = yO - intArray_irt[i];
    }
    else if (angle < 0x10e) {
      intArray_iru[i] = xO - intArray_irs[i];
      dotYs[i] = intArray_irt[i] + yO;
    }
    else {
      intArray_iru[i] = intArray_irs[i] + xO;
      dotYs[i] = intArray_irt[i] + yO;
    }
    angle = angle + iAngle;
  }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 8
void IEntity.Update() { }

// RVA: 0x3D3480 Offset: 0x3D2080 VA: 0x103D3480
private void updateAuraItemEff() {
    int num1;
    int num2;
  num1 = countAura + 1;
  num2 = count + 1;
  countAura = num1;
  count = num2;
  if (num1 >= 40) {
    countAura = 0;
  }
  if (iDot <= num2) {
    count = 0;
  }
  if (count % 10 == 0) {
    if (GameCanvas.lowGraphic == false) {
      ServerEffect.addServerEffect(0x72, x - 5, y - 0x1e, 1);
    }
  }
  return;
}

// RVA: 0x3D2EB0 Offset: 0x3D1AB0 VA: 0x103D2EB0
public void paintAuraItemEff(mGraphics a) {
    if (template == null)
    {
        return;
    }
    if (template != null && template.type == 0x16)
    {
        a.DrawImageSimple(TileMap.image_nqz, x + 3, y, mGraphics.VCENTER | mGraphics.HCENTER);
        Image auraImg;
        if (countAura < 10)
        {
            auraImg = imageAuraItem1;
        }
        else
        {
            auraImg = imageAuraItem2;
        }
        if (status < 1)
        {
            a.DrawImageSimple(auraImg, x, y + (int)status + 3, mGraphics.BOTTOM | mGraphics.HCENTER);
        }
        else
        {
            a.DrawImageSimple(auraImg, x, y + 3, mGraphics.BOTTOM | mGraphics.HCENTER);
        }
        return;
    }
    if (GameCanvas.gameTick % 4 == 0)
    {
        a.DrawImageSimple(imageFlare, x, y + (int)status + 0xd, mGraphics.BOTTOM | mGraphics.HCENTER);
    }
    SmallImage.PaintPart(a, (int)template.iconID, x, y + (status < 1 ? (int)status : 0) + 3, 0, mGraphics.HCENTER | mGraphics.BOTTOM);
    if (Char.GetChar().itemFocus != null && Char.GetChar().itemFocus == this && status != 2)
    {
        a.DrawImageClipFlipped(Mob.imgHP, 0, 0x18, 9, 6, 0, x, y - 0x11, 3);
    }
}

// RVA: 0x3D26E0 Offset: 0x3D12E0 VA: 0x103D26E0
public ItemMap(int a, short b, short c, int d, int e, short f_arg) {
    string debugText = string.Concat(new string[] { "item map item= ", b.ToString(), " template= ", c.ToString(), " x= ", d.ToString(), " y= ", e.ToString() });
    GameCanvas.debug(debugText, 0);
    itemMapID = (int)b;
    template = ItemTemplateRegistry.GetTemplate(c);
    string ownerText = string.Concat("playerid=  ", a.ToString(), " myid= ", Char.GetChar().cID.ToString());
    GameCanvas.debug(ownerText, 0);
    xEnd = d;
    x = d;
    yEnd = e;
    y = e;
    playerId = a;
    status = 1;
    if (template != null && template.type == 0x16)
    {
        rO = (int)f_arg;
        xO = x;
        yO = y;
        iDot = 0x78;
        angle = 0;
        if (!GameCanvas.lowGraphic)
        {
            iAngle = 0x168 / iDot;
            intArray_irs = new int[iDot];
            intArray_irt = new int[iDot];
            intArray_iru = new int[iDot];
            dotYs = new int[iDot];
            setAuraItem();
        }
    }
}

// RVA: 0x3D3530 Offset: 0x3D2130 VA: 0x103D3530
public void PaintAura(mGraphics a) {
    if (GameCanvas.lowGraphic)
    {
        return;
    }
    if (template == null || template.type != 0x16)
    {
        return;
    }
    if (intArray_irt == null || intArray_iru == null || dotYs == null)
    {
        return;
    }
    for (int i = 0; i < intArray_irt.Length; i++)
    {
        if (count == i)
        {
            if (countAura < 0x15)
            {
                a.DrawImageSimple(imageAuraItem3, intArray_iru[i], dotYs[i] + 3, mGraphics.BOTTOM | mGraphics.HCENTER);
            }
            else
            {
                SmallImage.PaintPart(a, (int)template.iconID, intArray_iru[i], dotYs[i] + 3, 0, mGraphics.HCENTER | mGraphics.BOTTOM);
            }
        }
    }
}
}


