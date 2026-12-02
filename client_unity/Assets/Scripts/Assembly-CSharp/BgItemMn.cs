// ImageHelper — MOD X - H TEAM (ModX_Game).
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


public class BgItemMn
{
// Methods

// RVA: 0x175B70 Offset: 0x174770 VA: 0x10175B70
public static void SetBlendLayer(short a, Image b) {
    for (int i = 0; i < TileMap.ll_nqw.Size(); i++)
    {
        BgItem li = (BgItem)TileMap.ll_nqw.Get(i);
        if (li != null && li.idImage == a)
        {
            if (!li.isNotBlend() && li.layer != 2 && li.layer != 4)
            {
                if (!BgItem.imgNew.ContainsKey(string.Concat(li.idImage.ToString(), "blend", li.layer.ToString())))
                {
                    string path = string.Concat(new string[6] { "x", mGraphics.zoomLevel.ToString(), "blend", a.ToString(), "layer", li.layer.ToString() });
                    sbyte[] data = StorageUtil.ReadSBytes(path);
                    if (data != null)
                    {
                        BgItem.imgNew.Put(string.Concat(li.idImage.ToString(), "blend", li.layer.ToString()), Image.FromSBytes(data, 0, data.Length));
                    }
                    else
                    {
                        BgItem.imgNew.Put(string.Concat(li.idImage.ToString(), "blend", li.layer.ToString()), BgItemMn.blendImage(b, li.layer, li.idImage));
                    }
                }
            }
        }
    }
}

// RVA: 0x175AC0 Offset: 0x1746C0 VA: 0x10175AC0
public static byte[] ToBytes(Image a) {
    try
    {
        return ImageConversion.EncodeToPNG(a.texture);
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x10175AC0): catch (Exception) { return null; } (handler 0x10175B32)
        return null;
    }
}

// RVA: 0x1753F0 Offset: 0x173FF0 VA: 0x101753F0
public static Image blendImage(Image a, int b, int c) {
    // IL2CPP (VA 0x101753F0): NO dynamic/DLR here — the binary is plain static
    // C#: int num3, Image var1, direct int compare for `num3 > 11`, direct
    // ToBytes(var1) call (0x10175AC0), direct return. The `dynamic` locals
    // and CallSite machinery were a decompiler artifact.
    int num3;
    Image var1;
  num3 = TileMap.tileSetId + -1;
  var1 = a;
  switch (num3) {
  case 0:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.3f, 0xc5414);
    }
    break;
  case 1:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.35f, 0xb480b);
    }
    break;
  case 2:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.1f, 0x3cb2f7);
    }
    break;
  case 3:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.2f, 0xe8f0c8);
    }
    if (b == 3) {
      var1 = mGraphics.blendImageColor(a, 0.1f, 0xe8f0c8);
    }
    break;
  case 4:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.3f, 0x144c02);
    }
    if (b == 3) {
      var1 = mGraphics.blendImageColor(a, 0.1f, 0x144c02);
    }
    break;
  case 5:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.35f, 0x31e8f7);
    }
    if (b == 3) {
      var1 = mGraphics.blendImageColor(a, 0.15f, 0x31e8f7);
    }
    break;
  case 6:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.3f, 0x66a1e);
    }
    if (b == 3) {
      var1 = mGraphics.blendImageColor(a, 0.15f, 0x66a1e);
    }
    break;
  case 8:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.3f, 0x6c4100);
    }
    if (b == 3) {
      var1 = mGraphics.blendImageColor(a, 0.15f, 0x6c4100);
    }
    break;
  case 9:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.3f, 0xb8d6db);
    }
    if (b == 3) {
      var1 = mGraphics.blendImageColor(a, 0.15f, 0xb8d6db);
    }
    break;
  case 10:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.2f, 0xe3f0c8);
    }
    break;
  case 11:
    if (b == 1) {
      var1 = mGraphics.blendImageColor(a, 0.3f, 0);
    }
    if (b == 3) {
      var1 = mGraphics.blendImageColor(a, 0.15f, 0);
    }
    break;
  default:
    if (num3 > 11) {
      if (b == 1 || b == 2) {
        var1 = mGraphics.blendImageColor(a, 0.3f, 0);
      }
      if (b == 3) {
        var1 = mGraphics.blendImageColor(a, 0.15f, 0);
      }
    }
    break;
  }
    LAB_10175905:
  byte[] png = BgItemMn.ToBytes(var1);
  if (png != null) {
    string path = string.Concat(new string[6] { "x", mGraphics.zoomLevel.ToString(), "blend", c.ToString(), "layer", b.ToString() });
    sbyte[] data = ByteConverter.ToSBytes(png);
    StorageUtil.WriteSBytes(path, data);
  }
  return var1;
}
}


