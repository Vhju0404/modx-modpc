// BackgroundEffects — MOD X - H TEAM (ModX_Game).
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


public class BackgroudEffect
{
// Fields
public static MyVector vBgEffect = new MyVector(); // 0x0
private int[] intArray_eyx; // 0x8
private int[] intArray_eyy; // 0xC
private int[] intArray_eyz; // 0x10
private int[] intArray_eza; // 0x14
public static int[] intArray_ezb; // 0x4
private int num; // 0x18
private int xShip; // 0x1C
private int yShip; // 0x20
private int way; // 0x24
private int trans; // 0x28
private int frameFire; // 0x2C
private int tFire; // 0x30
private int tStart; // 0x34
private int speed; // 0x38
private bool isFly; // 0x3C
public static Image imgFog0; // 0x8
public static Image imgHatMua; // 0xC
public static Image imgMua1; // 0x10
public static Image imgMua2; // 0x14
private static Image imgSao; // 0x18
private static bool ownsImgSao;
private static Image imgLacay; // 0x1C
private static Image imgShip; // 0x20
private static Image imgFire1; // 0x24
private int[] intArray_ezv; // 0x40
private int sum; // 0x44
public int typeEff; // 0x48
private bool[] boolArray_faa; // 0x4C
private int[] intArray_fab; // 0x50
private int[] intArray_fac; // 0x54
private bool[] boolArray_fad; // 0x58
private int xx; // 0x5C
private int waterY; // 0x60
public static int frameHeight = 16; // 0x28
public static Image imgFire2; // 0x2C
public static Image water1; // 0x30
public static Image water2; // 0x34
public static Image imgChamTron1; // 0x38
public static short circleImageId; // 0x3C
public static Image imgChamTron2; // 0x40
public static bool isFog; // 0x44
public static bool isPaintFar; // 0x45
public static int effectTimer; // 0x48
public static Image water3; // 0x4C
public static Image imgCloud1; // 0x50
public static int cloudw; // 0x54
public static int xfog; // 0x58
public static int yfog; // 0x5C
public static int fogw; // 0x60
private int[] intArray_fbn; // 0x64
private int[] intArray_fbo; // 0x68

// Methods

// RVA: 0x186740 Offset: 0x185340 VA: 0x10186740
public static void PaintBackground(mGraphics a) {
    for (int i = 0; i < vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)vBgEffect.Get(i);
        layer.PaintGround(a);
    }
}

// RVA: 0x182FF0 Offset: 0x181BF0 VA: 0x10182FF0
public static void InitEffects() {
  TileMap.bgEffectY = 0;
  return;
}

// RVA: 0x183120 Offset: 0x181D20 VA: 0x10183120
public static void initCloud() {
  if (mSystem.clientType != 1) {
    if (GameCanvas.lowGraphic == false) {
      if (BackgroudEffect.effectTimer < 1) {
        Image.Release(BackgroudEffect.water3);
        BackgroudEffect.water3 = null;
      }
      else {
        if (BackgroudEffect.water3 == null) {
          BackgroudEffect.water3 = GameCanvas.LoadImage("/bg/fog1.png");
          if (BackgroudEffect.water3 != null) {
            BackgroudEffect.cloudw = BackgroudEffect.water3.getHeight();
          }
        }
      }
      if (BackgroudEffect.isFog == false) {
        Image.Release(BackgroudEffect.imgCloud1);
        BackgroudEffect.imgCloud1 = null;
        return;
      }
      if (BackgroudEffect.imgCloud1 == null) {
        BackgroudEffect.imgCloud1 = GameCanvas.LoadImage("/bg/fog0.png");
      }
      BackgroudEffect.fogw = 0x11f;
      return;
    }
  }
  Image.Release(BackgroudEffect.water3);
  BackgroudEffect.water3 = null;
  Image.Release(BackgroudEffect.imgCloud1);
  BackgroudEffect.imgCloud1 = null;
  return;
}

// RVA: 0x1862F0 Offset: 0x184EF0 VA: 0x101862F0
public static void SetEffect(int a, int b) {
  BackgroudEffect num1 = new BackgroudEffect(10);
  num1.waterY = a;
  num1.xx = b;
  BackgroudEffect.vBgEffect.Add(num1);
}

// RVA: 0x186380 Offset: 0x184F80 VA: 0x10186380
public static void paintCloud2(mGraphics a) {
    for (int i = 0; i < vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)vBgEffect.Get(i);
        layer.paintBehindTile(a);
    }
}

// RVA: 0x183910 Offset: 0x182510 VA: 0x10183910
public static void paintFog(mGraphics a) {
    if (mSystem.clientType != 1)
    {
        if (!GameCanvas.lowGraphic)
        {
            if (BackgroudEffect.isFog)
            {
                if (BackgroudEffect.imgCloud1 != null && BackgroudEffect.fogw > 0)
                {
                    int i = BackgroudEffect.xfog;
                    while (true)
                    {
                        if (TileMap.mapPixelWidth <= i)
                        {
                            break;
                        }
                        if (GameScr.camX - BackgroudEffect.fogw <= i)
                        {
                            a.DrawImageAnchored(BackgroudEffect.imgCloud1, i, BackgroudEffect.yfog, 0);
                        }
                        i = i + BackgroudEffect.fogw;
                    }
                }
            }
        }
    }
}

// RVA: 0x186250 Offset: 0x184E50 VA: 0x10186250
public static void SetWeather(int a) {
    BackgroudEffect var1;
  if (GameCanvas.lowGraphic == false) {

    var1 = new BackgroudEffect(a);
    if (BackgroudEffect.vBgEffect == null) {
    }
    BackgroudEffect.vBgEffect.Add(var1);
  }
  return;
}

// RVA: 0x181510 Offset: 0x180110 VA: 0x10181510
static BackgroudEffect() { imgFire2 = GameCanvas.LoadImage("/mainImage/myTexture2dwater1.png"); water1 = GameCanvas.LoadImage("/mainImage/myTexture2dwater2.png"); imgChamTron2 = null; }

// RVA: 0x185C70 Offset: 0x184870 VA: 0x10185C70
public void paintFront(mGraphics a) {
    if (typeEff != 8)
    {
        if (typeEff == 13)
        {
            if (BackgroudEffect.isPaintFar)
            {
                paintWaterAll(a);
            }
        }
        return;
    }
    if (imgLacay == null)
    {
        return;
    }
    int width = imgLacay.getHeight();
    int height = imgLacay.getWidth();
    a.DrawImageClipFlipped(imgLacay, 0, 0, width, height, trans, xShip, yShip, 3);
    if (way != 1 && way != 2)
    {
        int off = -11;
        if (trans == 0)
        {
            off = 11;
        }
        a.DrawImageClipFlipped(imgFire1, 0, frameFire * 0x12, 8, 0x12, trans, xShip + off, yShip + 0x16, 3);
        return;
    }
    int off2 = 0x19;
    if (trans == 0)
    {
        off2 = -0x19;
    }
    a.DrawImageClipFlipped(imgShip, 0, frameFire << 3, 0x14, 8, trans, xShip + off2, yShip + 5, 3);
    return;
}

// RVA: 0x186470 Offset: 0x185070 VA: 0x10186470
public static void PaintWater(mGraphics a) {
    for (int i = 0; i < vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)vBgEffect.Get(i);
        layer.paintFront(a);
    }
}

// RVA: 0x183040 Offset: 0x181C40 VA: 0x10183040
public static bool IsActive() {
    for (int i = 0; i < vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)vBgEffect.Get(i);
        if (layer.typeEff == 0 || layer.typeEff == 12)
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x186650 Offset: 0x185250 VA: 0x10186650
public static void PaintLeaves(mGraphics a) {
    for (int i = 0; i < vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)vBgEffect.Get(i);
        layer.PaintOverlay(a);
    }
}

// RVA: 0x1859E0 Offset: 0x1845E0 VA: 0x101859E0
public void paintLacay1(mGraphics a, Image b) {
    if (typeEff == 11)
    {
        BackgroudEffect.frameHeight = 5;
    }
    for (int i = 0; i < sum; i++)
    {
        if (i % 3 != 0)
        {
            if (GameScr.camX <= intArray_eyx[i] && intArray_eyx[i] <= GameScr.camX + GameCanvas.w && GameScr.camY <= intArray_eyy[i] && intArray_eyy[i] <= GameScr.camY + GameCanvas.h && b != null)
            {
                a.DrawImageClipFlipped(b, 0, intArray_fab[i] * BackgroudEffect.frameHeight, b.getHeight(), BackgroudEffect.frameHeight, 0, intArray_eyx[i], intArray_eyy[i], 0);
            }
        }
    }
}

// RVA: 0x183FE0 Offset: 0x182BE0 VA: 0x10183FE0
public void PaintOverlay(mGraphics a) {
    int clipHeight = a.getClipY();
    int translateX = a.GetTranslateX();
    a.Translate(-clipHeight, -translateX);
    if (typeEff == 4)
    {
        for (int i = 0; i < sum; i++)
        {
            a.DrawImageClipFlipped(BackgroudEffect.imgMua2, 0, intArray_fab[i] << 4, 0x10, 0x10, 0, intArray_eyx[i], intArray_eyy[i], 0);
        }
    }
    if (typeEff == 9)
    {
        a.SetGray(0xffffff);
        if (BackgroudEffect.intArray_ezb != null && intArray_eyx != null && intArray_eyy != null)
        {
            int limit = num;
            if (BackgroudEffect.intArray_ezb.Length < limit) limit = BackgroudEffect.intArray_ezb.Length;
            if (intArray_eyx.Length < limit) limit = intArray_eyx.Length;
            if (intArray_eyy.Length < limit) limit = intArray_eyy.Length;
            for (int i = 0; i < limit; i++)
            {
                Image img;
                if (BackgroudEffect.intArray_ezb[i] == 1)
                {
                    img = BackgroudEffect.water2;
                }
                else
                {
                    img = BackgroudEffect.imgChamTron1;
                }
                a.DrawImageSimple(img, intArray_eyx[i], intArray_eyy[i], 3);
            }
        }
    }
}

// RVA: 0x186830 Offset: 0x185430 VA: 0x10186830
public static void UpdateEffects() {
    for (int i = 0; i < vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)vBgEffect.Get(i);
        layer.Stop();
    }
}

// RVA: 0x185750 Offset: 0x184350 VA: 0x10185750
public void paintLacay2(mGraphics a, Image b) {
    if (typeEff == 11)
    {
        BackgroudEffect.frameHeight = 5;
    }
    for (int i = 0; i < sum; i++)
    {
        if (i % 3 == 0)
        {
            if (GameScr.camX <= intArray_eyx[i] && intArray_eyx[i] <= GameScr.camX + GameCanvas.w && GameScr.camY <= intArray_eyy[i] && intArray_eyy[i] <= GameScr.camY + GameCanvas.h && b != null)
            {
                a.DrawImageClipFlipped(b, 0, intArray_fab[i] * BackgroudEffect.frameHeight, b.getHeight(), BackgroudEffect.frameHeight, 0, intArray_eyx[i], intArray_eyy[i], 0);
            }
        }
    }
}

// RVA: 0x183D70 Offset: 0x182970 VA: 0x10183D70
public void paintBehindTile(mGraphics a) {
    if (typeEff == 10)
    {
        a.SetGray(waterY);
        for (int i = 0; i < num; i++)
        {
            Image img;
            if (i < num / 2)
            {
                img = BackgroudEffect.water1;
            }
            else
            {
                img = BackgroudEffect.imgFire2;
            }
            a.DrawImageSimple(img, intArray_eyx[i], intArray_eyy[i] + xx, 0);
        }
        if (BackgroudEffect.circleImageId != 0)
        {
            if ((BackgroudEffect.imgChamTron2 == null || BackgroudEffect.imgChamTron2.texture == null) && SmallImage.imgNew != null && BackgroudEffect.circleImageId >= 0 && BackgroudEffect.circleImageId < SmallImage.imgNew.Length && SmallImage.imgNew[BackgroudEffect.circleImageId] != null)
            {
                BackgroudEffect.imgChamTron2 = SmallImage.imgNew[BackgroudEffect.circleImageId].img;
            }
        }
        for (int i = 0; i < num / 2; i++)
        {
            a.DrawImageSimple(BackgroudEffect.imgChamTron2, intArray_eyx[i], intArray_eyy[i] + xx, 0);
        }
    }
}

// RVA: 0x186560 Offset: 0x185160 VA: 0x10186560
public static void PaintStars(mGraphics a) {
    for (int i = 0; i < vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)vBgEffect.Get(i);
        layer.paintBack(a);
    }
}

// RVA: 0x1851B0 Offset: 0x183DB0 VA: 0x101851B0
public void paintBack(mGraphics a) {
    try {
    switch (typeEff)
    {
        case 0:
        case 12:
            for (int i = 0; i < sum; i++)
            {
                if (intArray_ezv[i] == 2)
                {
                    if (intArray_eyx[i] < GameScr.camX)
                    {
                        continue;
                    }
                    if (GameScr.camX + GameCanvas.w < intArray_eyx[i])
                    {
                        continue;
                    }
                    if (intArray_eyy[i] < GameScr.camY)
                    {
                        continue;
                    }
                    if (GameScr.camY + GameCanvas.h < intArray_eyy[i])
                    {
                        continue;
                    }
                    if (boolArray_fad[i])
                    {
                        a.DrawImageClipFlipped(BackgroudEffect.imgFog0, 0, intArray_fab[i] * 10, 13, 10, 0, intArray_eyx[i], intArray_eyy[i] - 10, 0);
                    }
                    else
                    {
                        a.DrawImageSimple(BackgroudEffect.imgHatMua, intArray_eyx[i], intArray_eyy[i], 0);
                    }
                }
            }
            break;
        case 1:
        case 2:
        case 5:
        case 6:
        case 7:
        case 11:
        case 15:
            if (typeEff == 15)
            {
                if (SmallImage.imgNew != null && 11120 < SmallImage.imgNew.Length && SmallImage.imgNew[11120] != null && SmallImage.imgNew[11120].img != null)
                {
                    if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); ownsImgSao = false; }
                    BackgroudEffect.imgSao = SmallImage.imgNew[11120].img;
                }
                if (BackgroudEffect.imgSao == null)
                {
                    return;
                }
            }
            paintLacay2(a, BackgroudEffect.imgSao);
            break;
        case 13:
            if (!BackgroudEffect.isPaintFar)
            {
                paintWaterAll(a);
            }
            break;
        default:
            break;
    }
    } catch (Exception) { }
}

// RVA: 0x183790 Offset: 0x182390 VA: 0x10183790
public static void paintWaterAll(mGraphics a) {
  if (mSystem.clientType != 1) {
    if (GameCanvas.lowGraphic == false) {
      if (BackgroudEffect.effectTimer != 0) {
        if (BackgroudEffect.water3 != null && GameCanvas.intArray_hjd != null && GameCanvas.intArray_hje != null) {
          int limit = BackgroudEffect.effectTimer;
          if (GameCanvas.intArray_hjd.Length < limit) limit = GameCanvas.intArray_hjd.Length;
          if (GameCanvas.intArray_hje.Length < limit) limit = GameCanvas.intArray_hje.Length;
          for (int i = 0; i < limit; i++)
          {
            a.DrawImageSimple(BackgroudEffect.water3, GameCanvas.intArray_hjd[i], GameCanvas.intArray_hje[i], 3);
          }
        }
      }
    }
  }
  return;
}

// RVA: 0x183AE0 Offset: 0x1826E0 VA: 0x10183AE0
private void UpdateWeather() {
    int num1;
    int num3;
    int var2;
  num3 = GameScr.camX;
  num1 = GameScr.camY;
  var2 = Res.random_Am(1, 3);
  way = var2;
  isFly = 0 != 0;
  var2 = Res.random_Am(3, 5);
  speed = var2;
  if (way == 1) {
    xShip = unchecked((int)0xffffffce);
    num3 = GameCanvas.h;
    var2 = Res.random_Am(num1, num1 + -100 + num3);
    trans = 0;
    yShip = var2;
  }
  else {
    if (way == 2) {
      xShip = TileMap.mapPixelWidth + 0x32;
      num3 = GameCanvas.h;
      var2 = Res.random_Am(num1, num1 + -100 + num3);
      trans = 2;
      yShip = var2;
      return;
    }
    if (way == 3) {
      num1 = GameCanvas.w;
      var2 = Res.random_Am(num3 + 0x32, num3 + -0x32 + num1);
      xShip = var2;
      yShip = unchecked((int)0xffffffce);
      num3 = Res.random_Am(0, 2);
      trans = -(num3 != 0 ? 1 : 0) & 2;
      return;
    }
    if (way == 4) {
      num1 = GameCanvas.w;
      var2 = Res.random_Am(num3 + 0x32, num3 + -0x32 + num1);
      xShip = var2;
      yShip = TileMap.mapPixelHeight + 0x32;
      num3 = Res.random_Am(0, 2);
      trans = -(num3 != 0 ? 1 : 0) & 2;
      return;
    }
  }
  return;
}

// RVA: 0x181640 Offset: 0x180240 VA: 0x10181640
public BackgroudEffect(int a) {
    intArray_fbn = new int[] { 0, 1, 2, 1, 0, 0 };
    BackgroudEffect.isFog = true;
    initCloud();
    typeEff = a;
    switch (a)
    {
        case 0:
        case 12:
            if (BackgroudEffect.imgFog0 == null)
            {
                BackgroudEffect.imgFog0 = GameCanvas.LoadImageX("/bg/mua.png");
            }
            if (BackgroudEffect.imgHatMua == null)
            {
                BackgroudEffect.imgHatMua = GameCanvas.LoadImageX("/bg/mua1.png");
            }
            if (BackgroudEffect.imgMua1 == null)
            {
                BackgroudEffect.imgMua1 = GameCanvas.LoadImageX("/bg/mua2.png");
            }
            sum = Res.random_Am(GameCanvas.w / 3, GameCanvas.w / 2);
            intArray_eyx = new int[sum];
            intArray_eyy = new int[sum];
            intArray_eyz = new int[sum];
            intArray_eza = new int[sum];
            intArray_ezv = new int[sum];
            intArray_fac = new int[sum];
            intArray_fab = new int[sum];
            boolArray_faa = new bool[sum];
            boolArray_fad = new bool[sum];
            for (int i = 0; i < sum; i++)
            {
                intArray_eyy[i] = GameScr.camY + Res.random_Am(-10, GameCanvas.h + 100);
                intArray_eyx[i] = GameScr.camX + Res.random_Am(-10, GameCanvas.w + 300);
                intArray_fac[i] = Res.random_Am(0, 1);
                intArray_eyz[i] = -12;
                intArray_eza[i] = 12;
                intArray_ezv[i] = Res.random_Am(1, 3);
                boolArray_faa[i] = false;
                if (intArray_ezv[i] == 2 && (i & 1) == 0)
                {
                    boolArray_faa[i] = true;
                }
                boolArray_fad[i] = false;
                intArray_fab[i] = Res.random_Am(1, 2);
            }
            break;
        case 1:
            if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); }
            BackgroudEffect.imgSao = GameCanvas.LoadImageX("/bg/lacay.png");
            ownsImgSao = true;
            BackgroudEffect.frameHeight = 10;
            goto case 2;
        case 2:
        case 5:
        case 6:
        case 7:
        case 11:
        case 15:
            if (typeEff == 2)
            {
                if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); }
                BackgroudEffect.imgSao = GameCanvas.LoadImageX("/bg/lacay2.png");
                ownsImgSao = true;
                BackgroudEffect.frameHeight = 0x12;
            }
            if (typeEff == 5)
            {
                if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); }
                BackgroudEffect.imgSao = GameCanvas.LoadImageX("/bg/lacay3.png");
                ownsImgSao = true;
                BackgroudEffect.frameHeight = 0xe;
            }
            if (typeEff == 6)
            {
                if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); }
                BackgroudEffect.imgSao = GameCanvas.LoadImageX("/bg/lacay4.png");
                ownsImgSao = true;
                BackgroudEffect.frameHeight = 0xe;
            }
            if (typeEff == 7)
            {
                if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); }
                BackgroudEffect.imgSao = GameCanvas.LoadImageX("/bg/lacay5.png");
                ownsImgSao = true;
                BackgroudEffect.frameHeight = 0xc;
            }
            if (typeEff == 11)
            {
                if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); }
                BackgroudEffect.imgSao = GameCanvas.LoadImageX("/bg/tuyet.png");
                ownsImgSao = true;
            }
            if (typeEff == 15)
            {
                if (SmallImage.imgNew != null && 11120 < SmallImage.imgNew.Length && SmallImage.imgNew[11120] == null)
                {
                    SmallImage.createImage(11120);
                }
                BackgroudEffect.frameHeight = 0x10;
            }
            sum = Res.random_Am(15, 25);
            if (typeEff == 11)
            {
                sum = 100;
            }
            intArray_eyx = new int[sum];
            intArray_eyy = new int[sum];
            intArray_eyz = new int[sum];
            intArray_eza = new int[sum];
            intArray_fac = new int[sum];
            intArray_fab = new int[sum];
            boolArray_fad = new bool[sum];
            for (int i = 0; i < sum; i++)
            {
                intArray_eyx[i] = Res.random_Am(-10, TileMap.mapPixelWidth + 10);
                intArray_eyy[i] = Res.random_Am(0, TileMap.mapPixelHeight);
                intArray_fab[i] = Res.random_Am(0, 1);
                intArray_fac[i] = Res.random_Am(0, 1);
                intArray_eyz[i] = Res.random_Am(-3, 3);
                intArray_eza[i] = Res.random_Am(1, 4);
                if (typeEff == 11)
                {
                    intArray_fab[i] = Res.random_Am(0, 2);
                    intArray_eyz[i] = MathUtils.abs(Res.random_Am(1, 3));
                    intArray_eza[i] = MathUtils.abs(Res.random_Am(1, 3));
                }
                if (typeEff == 15)
                {
                    intArray_fab[i] = Res.random_Am(0, 2);
                    intArray_eyz[i] = MathUtils.abs(Res.random_Am(1, 3));
                    intArray_eza[i] = MathUtils.abs(Res.random_Am(1, 3));
                }
            }
            break;
        case 3:
            GameCanvas.isBoltEff = true;
            break;
        case 4:
            sum = Res.random_Am(5, 10);
            if (BackgroudEffect.imgMua2 == null)
            {
                BackgroudEffect.imgMua2 = GameCanvas.LoadImageX("/bg/sao.png");
            }
            intArray_eyx = new int[sum];
            intArray_eyy = new int[sum];
            intArray_fab = new int[sum];
            intArray_fac = new int[sum];
            intArray_fbo = new int[sum];
            for (int i = 0; i < sum; i++)
            {
                intArray_eyx[i] = Res.random_Am(0, GameCanvas.w);
                intArray_eyy[i] = Res.random_Am(0, 50);
                if ((i & 1) == 0)
                {
                    intArray_fbo[i] = 0;
                }
                else if (i % 3 == 0)
                {
                    intArray_fbo[i] = 1;
                }
                else if (i % 4 == 0)
                {
                    intArray_fbo[i] = 2;
                }
                else
                {
                    intArray_fbo[i] = 3;
                }
                intArray_fac[i] = Res.random_Am(0, 10);
            }
            break;
        case 8:
            tStart = Res.random_Am(100, 300);
            if (BackgroudEffect.imgLacay == null)
            {
                BackgroudEffect.imgLacay = GameCanvas.LoadImageX("/bg/ship.png");
            }
            if (BackgroudEffect.imgShip == null)
            {
                BackgroudEffect.imgShip = GameCanvas.LoadImageX("/bg/fire1.png");
            }
            if (BackgroudEffect.imgFire1 == null)
            {
                BackgroudEffect.imgFire1 = GameCanvas.LoadImageX("/bg/fire2.png");
            }
            isFly = false;
            UpdateWeather();
            break;
        case 9:
            if (BackgroudEffect.water2 == null)
            {
                BackgroudEffect.water2 = GameCanvas.LoadImageX("/bg/cham-tron1.png");
            }
            if (BackgroudEffect.imgChamTron1 == null)
            {
                BackgroudEffect.imgChamTron1 = GameCanvas.LoadImageX("/bg/cham-tron2.png");
            }
            num = 0x14;
            intArray_eyx = new int[0x14];
            intArray_eyy = new int[num];
            BackgroudEffect.intArray_ezb = new int[num];
            intArray_eyz = new int[num];
            for (int i = 0; i < num; i++)
            {
                intArray_eyx[i] = MathUtils.abs(Res.random_Am(0, GameCanvas.w));
                intArray_eyy[i] = MathUtils.abs(Res.random_Am(10, 0x50));
                BackgroudEffect.intArray_ezb[i] = MathUtils.abs(Res.random_Am(1, 3));
                intArray_eyz[i] = BackgroudEffect.intArray_ezb[i];
            }
            break;
        case 10:
            num = 0x1e;
            intArray_eyx = new int[0x1e];
            intArray_eyy = new int[num];
            BackgroudEffect.intArray_ezb = new int[num];
            intArray_eyz = new int[num];
            for (int i = 0; i < num; i++)
            {
                intArray_eyx[i] = GameScr.camX + MathUtils.abs(Res.random_Am(0, GameCanvas.w));
                if (num / 2 < i + 1)
                {
                    intArray_eyy[i] = MathUtils.abs(Res.random_Am(0x14, 0x3c));
                    BackgroudEffect.intArray_ezb[i] = 10;
                }
                else
                {
                    intArray_eyy[i] = MathUtils.abs(Res.random_Am(0, 0x14));
                    BackgroudEffect.intArray_ezb[i] = 7;
                }
                intArray_eyz[i] = BackgroudEffect.intArray_ezb[i] / 2 - 2;
            }
            break;
        case 13:
            if (MathUtils.abs(Res.random_Am(0, 2)) != 0)
            {
                break;
            }
            if (MathUtils.abs(Res.random_Am(0, 2)) == 0)
            {
                BackgroudEffect.isPaintFar = true;
            }
            else
            {
                BackgroudEffect.isPaintFar = false;
            }
            BackgroudEffect.effectTimer = MathUtils.abs(Res.random_Am(2, 5));
            initCloud();
            break;
        case 14:
            if (MathUtils.abs(Res.random_Am(0, 2)) == 0)
            {
                BackgroudEffect.isFog = true;
                initCloud();
            }
            break;
        default:
            break;
    }
}

// RVA: 0x185E50 Offset: 0x184A50 VA: 0x10185E50
public void PaintGround(mGraphics a) {
    switch (typeEff)
    {
        case 0:
            a.SetGray(0xa3ebcb);
            for (int i = 0; i < sum; i++)
            {
                if (intArray_ezv[i] != 2)
                {
                    if (GameScr.camX <= intArray_eyx[i] && intArray_eyx[i] <= GameScr.camX + GameCanvas.w && GameScr.camY <= intArray_eyy[i] && intArray_eyy[i] <= GameScr.camY + GameCanvas.h)
                    {
                        a.DrawImageSimple(BackgroudEffect.imgMua1, intArray_eyx[i], intArray_eyy[i], 0);
                    }
                }
            }
            break;
        case 1:
        case 2:
        case 5:
        case 6:
        case 7:
        case 11:
        case 15:
            if (typeEff == 15)
            {
                if (SmallImage.imgNew != null && 11120 < SmallImage.imgNew.Length && SmallImage.imgNew[11120] != null && SmallImage.imgNew[11120].img != null)
                {
                    if (ownsImgSao) { Image.Release(BackgroudEffect.imgSao); ownsImgSao = false; }
                    BackgroudEffect.imgSao = SmallImage.imgNew[11120].img;
                }
                if (BackgroudEffect.imgSao == null)
                {
                    break;
                }
            }
            paintLacay1(a, BackgroudEffect.imgSao);
            break;
        default:
            break;
    }
}

// RVA: 0x183450 Offset: 0x182050 VA: 0x10183450
public static void updateEff() {
  if (mSystem.clientType != 1) {
    if (GameCanvas.lowGraphic == false) {
      if (0 < BackgroudEffect.effectTimer && GameCanvas.intArray_hjd != null) {
        int limit;
        if (GameCanvas.currentScreen == GameScr.getNpcTask()) {
          limit = TileMap.mapPixelWidth;
        }
        else {
          limit = GameScr.camX + GameCanvas.w;
        }
        int cnt = BackgroudEffect.effectTimer;
        if (GameCanvas.intArray_hjd.Length < cnt) cnt = GameCanvas.intArray_hjd.Length;
        for (int i = 0; i < cnt; i++)
        {
          GameCanvas.intArray_hjd[i] -= (i + 1);
          if (GameCanvas.intArray_hjd[i] < -BackgroudEffect.cloudw) {
            GameCanvas.intArray_hjd[i] = limit + 100;
          }
        }
      }
    }
  }
  return;
}

// RVA: 0x1841C0 Offset: 0x182DC0 VA: 0x101841C0
public void Stop() {
    try
    {
    switch (typeEff)
    {
        case 0:
        case 12:
            for (int i = 0; i < sum; i++)
            {
                if (i % 3 == 0)
                {
                    if (GameScr.camY + GameCanvas.h < intArray_eyy[i])
                    {
                        intArray_eyx[i] = GameScr.camX + Res.random_Am(-10, GameCanvas.w + 300);
                        intArray_eyy[i] = Res.random_Am(-100, 0) + GameScr.camY;
                    }
                }
                else if (typeEff != 12)
                {
                    if (TileMap.hasTileFlag(intArray_eyx[i], intArray_eyy[i] - GameCanvas.transY, 2))
                    {
                        boolArray_fad[i] = true;
                    }
                }
                if (!boolArray_fad[i])
                {
                    intArray_eyy[i] = intArray_eyy[i] + intArray_eza[i];
                    intArray_eyx[i] = intArray_eyx[i] + intArray_eyz[i];
                }
                if (boolArray_fad[i])
                {
                    intArray_fac[i] = intArray_fac[i] + 1;
                    if (intArray_fac[i] > 2)
                    {
                        intArray_fab[i] = intArray_fab[i] + 1;
                        intArray_fac[i] = 0;
                        if (intArray_fab[i] > 1)
                        {
                            intArray_fab[i] = 0;
                            boolArray_fad[i] = false;
                            intArray_eyx[i] = GameScr.camX + Res.random_Am(-10, GameCanvas.w + 300);
                            intArray_eyy[i] = Res.random_Am(-100, 0) + GameScr.camY;
                        }
                    }
                }
            }
            break;
        case 1:
        case 2:
        case 5:
        case 6:
        case 7:
        case 11:
        case 15:
            for (int i = 0; i < sum; i++)
            {
                if (i % 3 == 0)
                {
                    if (TileMap.mapPixelHeight < intArray_eyy[i])
                    {
                        intArray_eyx[i] = Res.random_Am(-10, TileMap.mapPixelWidth + 0x32);
                        intArray_eyy[i] = Res.random_Am(-50, 0);
                    }
                }
                else
                {
                    int offset = 0;
                    if (TileMap.tileSetId == 15)
                    {
                        offset = 10;
                    }
                    if (TileMap.hasTileFlag(intArray_eyx[i], intArray_eyy[i] + offset, 2))
                    {
                        boolArray_fad[i] = true;
                    }
                }
                if (!boolArray_fad[i])
                {
                    intArray_eyy[i] = intArray_eyy[i] + intArray_eza[i];
                    intArray_eyx[i] = intArray_eyx[i] + intArray_eyz[i];
                    intArray_fac[i] = intArray_fac[i] + 1;
                    int threshold = 2;
                    if (typeEff == 2)
                    {
                        threshold = 4;
                    }
                    if (threshold < intArray_fac[i])
                    {
                        if (typeEff != 11 && typeEff != 15)
                        {
                            intArray_fab[i] = intArray_fab[i] + 1;
                        }
                        intArray_fac[i] = 0;
                        if (intArray_fab[i] > 3)
                        {
                            intArray_fab[i] = 0;
                        }
                    }
                }
                else
                {
                    intArray_fac[i] = intArray_fac[i] + 1;
                    if (intArray_fac[i] == 100)
                    {
                        intArray_fac[i] = 0;
                        intArray_eyx[i] = Res.random_Am(-10, TileMap.mapPixelWidth + 0x32);
                        intArray_eyy[i] = Res.random_Am(-50, 0);
                        boolArray_fad[i] = false;
                    }
                }
            }
            break;
        case 4:
            for (int i = 0; i < sum; i++)
            {
                intArray_fac[i] = intArray_fac[i] + 1;
                if (intArray_fac[i] > 10)
                {
                    intArray_fbo[i] = intArray_fbo[i] + 1;
                    intArray_fac[i] = 0;
                    if (intArray_fbo[i] > 5)
                    {
                        intArray_fbo[i] = 0;
                    }
                    intArray_fab[i] = intArray_fbn[intArray_fbo[i]];
                }
            }
            break;
        case 8:
            tFire = tFire + 1;
            if (tFire == 3)
            {
                frameFire = frameFire + 1;
                tFire = 0;
                if (frameFire > 1)
                {
                    frameFire = 0;
                }
            }
            if (tStart > 0 && GameCanvas.gameTick % tStart == 0)
            {
                isFly = true;
            }
            if (!isFly)
            {
                break;
            }
            if (way == 1)
            {
                xShip = xShip + speed;
                if (xShip <= TileMap.mapPixelWidth + 0x32)
                {
                    break;
                }
            }
            else if (way == 2)
            {
                xShip = xShip - speed;
                if (-0x33 < xShip)
                {
                    break;
                }
            }
            else if (way == 3)
            {
                yShip = yShip + speed;
                if (yShip <= TileMap.mapPixelHeight + 0x32)
                {
                    break;
                }
            }
            else if (way == 4)
            {
                yShip = yShip - speed;
                if (-0x33 < yShip)
                {
                    break;
                }
            }
            else
            {
                break;
            }
            UpdateWeather();
            break;
        case 9:
            for (int i = 0; i < num; i++)
            {
                intArray_eyx[i] = intArray_eyx[i] - intArray_eyz[i];
                if (intArray_eyx[i] < -intArray_eyz[i])
                {
                    BackgroudEffect.intArray_ezb[i] = MathUtils.abs(Res.random_Am(1, 3));
                    intArray_eyz[i] = BackgroudEffect.intArray_ezb[i];
                    intArray_eyx[i] = intArray_eyz[i] + GameCanvas.w;
                }
            }
            break;
        case 10:
            for (int i = 0; i < num; i++)
            {
                intArray_eyx[i] = intArray_eyx[i] - intArray_eyz[i];
                if (intArray_eyx[i] < GameScr.camX - intArray_eyz[i])
                {
                    intArray_eyx[i] = GameScr.camX + intArray_eyz[i] + GameCanvas.w;
                }
            }
            break;
        case 13:
            updateEff();
            break;
        case 14:
            if (mSystem.clientType != 1)
            {
                if (!GameCanvas.lowGraphic)
                {
                    if (BackgroudEffect.isFog)
                    {
                        BackgroudEffect.xfog = BackgroudEffect.xfog - 1;
                        if (BackgroudEffect.xfog < -BackgroudEffect.fogw)
                        {
                            BackgroudEffect.xfog = 0;
                        }
                    }
                }
            }
            break;
        default:
            break;
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x1836A0 Offset: 0x1822A0 VA: 0x101836A0
public static void StopWeather() {
  if (mSystem.clientType != 1) {
    if (GameCanvas.lowGraphic == false) {
      if (BackgroudEffect.isFog != false) {
        BackgroudEffect.xfog = BackgroudEffect.xfog + -1;
        if (BackgroudEffect.xfog < -BackgroudEffect.fogw) {
          BackgroudEffect.xfog = 0;
        }
      }
    }
  }
  return;
}
}


