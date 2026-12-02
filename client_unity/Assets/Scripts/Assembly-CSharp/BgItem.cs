// LayeredImage — MOD X - H TEAM (ModX_Game).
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


public class BgItem
{
// Fields
public int id; // 0x8
public int trans; // 0xC
public short idImage; // 0x10
public int x; // 0x14
public int y; // 0x18
public int dx; // 0x1C
public int dy; // 0x20
public sbyte layer; // 0x24
public int[] intArray_fcl; // 0x28
public int[] intArray_fcm; // 0x2C
public static MyHashTable imgNew = new MyHashTable(); // 0x0
public static MyVector vKeysNew; // 0x4
public static MyVector vKeysLast; // 0x8
public int nTilenotMove; // 0x30
public int transX; // 0x34
public static int[] intArray_fct; // 0xC
public static int[] intArray_fcu; // 0x10
public static sbyte[] sbyteArray_fcv; // 0x14

// Methods

// RVA: 0x174450 Offset: 0x173050 VA: 0x10174450
public bool isNotBlend() {
    if (mGraphics.zoomLevel != 1)
    {
        if (!TileMap.isNoPkMap())
        {
            for (int i = 0; i < BgItem.intArray_fct.Length; i++)
            {
                if ((int)idImage == BgItem.intArray_fct[i])
                {
                    return true;
                }
            }
            return false;
        }
    }
    return true;
}

// RVA: 0x174A60 Offset: 0x173660 VA: 0x10174A60
public void paint(mGraphics a) {
    if (!Char.isLoadingMap)
    {
        if (idImage == 0x117)
        {
            if (0x6d < GameScr.getNpcTask().eventIntroTick)
            {
                return;
            }
        }
        int camX = GameScr.camX;
        int camY = GameScr.camY;
        Image img;
        if (layer == 2 || layer == 4)
        {
            img = (Image)BgItem.imgNew.get(string.Concat(idImage.ToString(), string.Empty));
        }
        else if (!isNotBlend())
        {
            img = (Image)BgItem.imgNew.get(string.Concat(idImage.ToString(), "blend", layer.ToString()));
        }
        else
        {
            img = (Image)BgItem.imgNew.get(string.Concat(idImage.ToString(), string.Empty));
        }
        if (img == null)
        {
            return;
        }
        if (idImage == 0x60)
        {
            return;
        }
        if (layer == 4)
        {
            nTilenotMove = 100 - camX / 2;
        }
        if (idImage == 0x1c && layer == 3)
        {
            nTilenotMove = 200 - camX / 3;
        }
        if ((idImage == 0x43 || idImage == 0x44 || idImage == 0x45 || idImage == 0x46) && layer == 3)
        {
            nTilenotMove = 200 - camX / 3;
        }
        bool found = false;
        for (int i = 0; i < BgItem.intArray_fcu.Length; i++)
        {
            if ((int)idImage == BgItem.intArray_fcu[i])
            {
                found = true;
                break;
            }
        }
        if (found && layer < 4)
        {
            nTilenotMove = 0x32 - (camX >> 4);
            transX = (camY >> 5) - 0xf;
        }
        int drawX = nTilenotMove + dx + x;
        int drawY = transX + dy + y;
        if (camX <= nTilenotMove + img.getHeight() + dx + x)
        {
            if (nTilenotMove + dx + x <= GameCanvas.w + camX && camY <= img.getWidth() + transX + dy + y && transX + dy + y <= GameCanvas.h + camY)
            {
                a.DrawImageClipFlipped(img, 0, 0, mGraphics.getImageWidth(img), mGraphics.GetImageHeight(img), trans, drawX, drawY, 0);
                if (idImage == 0xb && TileMap.mapID != 0x7a)
                {
                    a.setClip(drawX, drawY + 0x18, 0x30, 0xe);
                    for (int off = 0; off != 0x30; off = off + 0x18)
                    {
                        uint m = (uint)GameCanvas.gameTick & 0x80000007;
                        if ((int)m < 0)
                        {
                            m = (m - 1 | 0xfffffff8) + 1;
                        }
                        a.DrawImageClipFlipped(TileMap.image_nps, 0, ((int)m >> 2) * 0x18, 0x18, 0x18, 0, off + drawX, drawY + 0x18, 0);
                    }
                    a.setClip(GameScr.camX, GameScr.camY, GameScr.screenWidth, GameScr.screenHeight);
                }
            }
        }
        if (TileMap.isMirroredBgMap() && 0x89 < idImage && idImage != 0x9c && idImage != 0x9f && idImage != 0x9d && idImage != 0xa5 && idImage != 0xa7 && idImage != 0xa8 && idImage != 0xa9 && idImage != 0xaa && idImage != 0xee)
        {
            if (camX <= (TileMap.mapPixelWidth - nTilenotMove) - dx - x)
            {
                if ((TileMap.mapPixelWidth - img.getHeight() - nTilenotMove - dx - x) <= GameCanvas.w + camX && camY <= img.getWidth() + transX + dy + y && transX + dy + y <= GameCanvas.h + camY && (idImage < 0xf1 || 0x109 < (ushort)idImage))
                {
                    a.DrawImageClipFlipped(img, 0, 0, mGraphics.getImageWidth(img), mGraphics.GetImageHeight(img), 2, (TileMap.mapPixelWidth - nTilenotMove) - dx - x, dy + transX + y, GraphicsAnchors.anchorTopRight);
                }
            }
        }
    }
}

// RVA: 0x174610 Offset: 0x173210 VA: 0x10174610
public void Load() {
    try
    {
    if (!isNotBlend() && layer != 2 && layer != 4)
    {
        if (!BgItem.imgNew.ContainsKey(string.Concat(idImage.ToString(), "blend", layer.ToString())))
        {
            Image img = (Image)BgItem.imgNew.get(string.Concat(idImage.ToString(), string.Empty));
            if (img != null && 4 < img.w)
            {
                string[] parts = new string[6];
                parts[0] = "x";
                parts[1] = mGraphics.zoomLevel.ToString();
                parts[2] = "blend";
                parts[3] = idImage.ToString();
                parts[4] = "layer";
                parts[5] = layer.ToString();
                string path = string.Concat(parts);
                sbyte[] data = StorageUtil.ReadSBytes(path);
                Image result;
                if (data == null)
                {
                    result = BgItemMn.blendImage(img, (int)layer, (int)idImage);
                }
                else
                {
                    result = Image.FromSBytes(data, 0, data.Length);
                }
                BgItem.imgNew.Put(string.Concat(idImage.ToString(), "blend", layer.ToString()), result);
            }
        }
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public BgItem() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x1741E0 Offset: 0x172DE0 VA: 0x101741E0
static BgItem()
{
    vKeysNew = new MyVector();
    vKeysLast = new MyVector();
    intArray_fct = new int[] { 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 95, 144, 99, 100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 117, 118, 119, 120, 121, 122, 123, 124, 125, 126, 127, 132, 133, 134, 139, 140, 141, 142, 143, 144, 145, 146, 147, 171, 121, 122, 229, 218 };
    intArray_fcu = new int[] { 79, 80, 81, 85, 86, 90, 91, 92, 99, 100, 101, 102, 103, 104, 105, 106, 107, 108 };
}

// RVA: 0x174360 Offset: 0x172F60 VA: 0x10174360
public static bool Exists(string a) {
    if (a == null || BgItem.vKeysNew == null) return false;
    for (int i = 0; i < BgItem.vKeysNew.Size(); i++)
    {
        string s = (string)BgItem.vKeysNew.Get(i);
        if (s != null && s.Equals(a))
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x174560 Offset: 0x173160 VA: 0x10174560
public bool IsReady() {
    for (int i = 0; i < BgItem.intArray_fcu.Length; i++)
    {
        if ((int)idImage == BgItem.intArray_fcu[i])
        {
            return true;
        }
    }
    return false;
}
}


