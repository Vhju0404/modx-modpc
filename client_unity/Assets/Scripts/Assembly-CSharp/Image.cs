// GameImage — MOD X - H TEAM (ModX_Game).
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


public class Image
{
// Fields
public Texture2D texture; // 0x8
public int w; // 0xC
public int h; // 0x10
public Color colorBlend; // 0x14
private bool ownsTexture;

private Image(Texture2D existingTex, bool ownsTex) {
    texture = existingTex;
    ownsTexture = ownsTex;
    colorBlend = new Color(0f, 0f, 0f, 1f);
}

internal static void Release(Image img) {
    if (img != null && img.ownsTexture && img.texture != null) {
        UnityEngine.Object.Destroy(img.texture);
        img.texture = null;
        img.ownsTexture = false;
    }
}

// Methods

// RVA: 0x3CDC00 Offset: 0x3CC800 VA: 0x103CDC00
public static Image createImage(string a) {
    Texture2D tex = Resources.Load(a) as Texture2D;
    if (tex == null)
    {
    }
    else
    {
        Image img = new Image(tex, false);
        img.w = tex.width;
        img.h = tex.height;
        tex.anisoLevel = 0;
        tex.filterMode = (FilterMode)0;
        tex.mipMapBias = 0f;
        tex.wrapMode = (TextureWrapMode)1;
        return img;
    }
    return null;
}

// RVA: 0x3CDD40 Offset: 0x3CC940 VA: 0x103CDD40
public static Image FromBytes(byte[] a) {
    return FromBytes2(a);
}

// RVA: 0x1F3760 Offset: 0x1F2360 VA: 0x101F3760
public int GetWidth() {
  return h;
}

// RVA: 0x1F5AA0 Offset: 0x1F46A0 VA: 0x101F5AA0
public static Color setColorFromRBG(int a) {
    return new Color(((a >> 16) & 0xff) * (1f / 256f), ((a >> 8) & 0xff) * (1f / 256f), (a & 0xff) * (1f / 256f), 1f);
}

// RVA: 0x3CDD50 Offset: 0x3CC950 VA: 0x103CDD50
public static Image Create(int a, int b) {
    if (a <= 0) a = 1;
    if (b <= 0) b = 1;
    Image img = new Image(new Texture2D(a, b, (TextureFormat)4, false), true);
    img.texture.anisoLevel = 0;
    img.texture.filterMode = (FilterMode)0;
    img.texture.mipMapBias = 0f;
    img.texture.wrapMode = (TextureWrapMode)1;
    img.w = a;
    img.h = b;
    img.texture.Apply();
    return img;
}

// RVA: 0x3CE480 Offset: 0x3CD080 VA: 0x103CE480
public static void SetTexture(Texture2D a) {
    if (a == null) return;
    a.anisoLevel = 0;
    a.filterMode = (FilterMode)0;
    a.mipMapBias = 0f;
    a.wrapMode = (TextureWrapMode)1;
}

// RVA: 0x3CE430 Offset: 0x3CD030 VA: 0x103CE430
private static void Dispose(Image a) {
    if (a == null || a.texture == null) return;
    a.texture.anisoLevel = 0;
    a.texture.filterMode = (FilterMode)0;
    a.texture.mipMapBias = 0f;
    a.texture.wrapMode = (TextureWrapMode)1;
}

// RVA: 0x210B40 Offset: 0x20F740 VA: 0x10210B40
public static byte ToByte(sbyte a) {
  return (byte)a;
}

// RVA: 0x3CE4D0 Offset: 0x3CD0D0 VA: 0x103CE4D0
public void SetPixels(ref int[] a, int b, int c, int d, int e, int f, int g) {
    if (a == null || texture == null) return;
    Color[] pixels = texture.GetPixels(d, h - e - 1, f, g);
    int len = pixels.Length < a.Length ? pixels.Length : a.Length;
    for (int i = 0; i < len; i++)
    {
        a[i] = mGraphics.getIntByColor(pixels[i]);
    }
}

// RVA: 0x3CE1F0 Offset: 0x3CCDF0 VA: 0x103CE1F0
public static Image FromBytes2(byte[] a) {
    if (a != null && a.Length != 0)
    {
        Image img = new Image();
        try {
            ImageConversion.LoadImage(img.texture, a);
            img.w = img.texture.width;
            img.h = img.texture.height;
            img.texture.anisoLevel = 0;
            img.texture.filterMode = (FilterMode)0;
            img.texture.mipMapBias = 0f;
            img.texture.wrapMode = (TextureWrapMode)1;
        } catch (Exception) {
            return img;
        }
        return img;
    }
    return null;
}

// RVA: 0x3CE0B0 Offset: 0x3CCCB0 VA: 0x103CE0B0
public static Image _createImage(string a) {
    Texture2D tex = Resources.Load(a) as Texture2D;
    if (tex == null)
    {
    }
    else
    {
        Image img = new Image(tex, false);
        img.w = tex.width;
        img.h = tex.height;
        tex.anisoLevel = 0;
        tex.filterMode = (FilterMode)0;
        tex.mipMapBias = 0f;
        tex.wrapMode = (TextureWrapMode)1;
        return img;
    }
    return null;
}

// RVA: 0x3CDB80 Offset: 0x3CC780 VA: 0x103CDB80
public Image() {
    texture = new Texture2D(1, 1);
    ownsTexture = true;
    colorBlend = new Color(0f, 0f, 0f, 1f);
}

// RVA: 0x3CDD50 Offset: 0x3CC950 VA: 0x103CDD50
public static Image CreateSized(int a, int b) {
    if (a <= 0) a = 1;
    if (b <= 0) b = 1;
    Image img = new Image(new Texture2D(a, b, (TextureFormat)4, false), true);
    img.texture.anisoLevel = 0;
    img.texture.filterMode = (FilterMode)0;
    img.texture.mipMapBias = 0f;
    img.texture.wrapMode = (TextureWrapMode)1;
    img.w = a;
    img.h = b;
    img.texture.Apply();
    return img;
}

// RVA: 0x3CE3E0 Offset: 0x3CCFE0 VA: 0x103CE3E0
public int getWidth() {
    int num1 = h;
    int z = mGraphics.zoomLevel;
    return z > 0 ? num1 / z : num1;
}

// RVA: 0x3CE390 Offset: 0x3CCF90 VA: 0x103CE390
public int getHeight() {
    int num1 = w;
    int z = mGraphics.zoomLevel;
    return z > 0 ? num1 / z : num1;
}

// RVA: 0x3CDEC0 Offset: 0x3CCAC0 VA: 0x103CDEC0
public static Image FromPixels(int[] a, int b, int c, bool d) {
    if (a == null || b <= 0 || c <= 0) return null;
    Image img = new Image(new Texture2D(b, c, (TextureFormat)4, false), true);
    img.texture.anisoLevel = 0;
    img.texture.filterMode = (FilterMode)0;
    img.texture.mipMapBias = 0f;
    img.texture.wrapMode = (TextureWrapMode)1;
    img.w = b;
    img.h = c;
    img.texture.Apply();
    Color[] colors = new Color[a.Length];
    for (int i = 0; i < colors.Length; i++)
    {
        colors[i] = new Color(((a[i] >> 16) & 0xff) * (1f / 256f), ((a[i] >> 8) & 0xff) * (1f / 256f), (a[i] & 0xff) * (1f / 256f), 1f);
    }
    img.texture.SetPixels(0, 0, b, c, colors);
    img.texture.Apply();
    return img;
}


// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0
public int getRealImageWidth() {
  return w;
}

// RVA: 0x3CDE30 Offset: 0x3CCA30 VA: 0x103CDE30
public static Image FromSBytes(sbyte[] a, int b, int c) {
    if (a == null || b < 0 || c <= 0 || b > a.Length - c)
    {
        return null;
    }
    byte[] data = new byte[c];
    for (int i = 0; i < c; i++)
    {
        data[i] = (byte)a[b + i];
    }
    return FromBytes2(data);
}
}


