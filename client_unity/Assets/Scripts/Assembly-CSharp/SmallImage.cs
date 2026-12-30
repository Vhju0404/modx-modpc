// Class320BigImagePainter — MOD X - H TEAM (ModX_Game).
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


public class SmallImage
{
// Fields
public static int[] intArray_nez = new int[] { 2138, 2139, 2140, 2141, 2143, 2145, 2146, 2147, 2148, 2149, 2150, 2151, 2152, 2153, 2154, 2155, 2156, 2157, 2159, 2161, 2162, 2163, 2164, 2165, 2166, 2167, 2168, 2169, 2170, 2171, 2172, 2173, 2174, 2175, 2176, 2177, 2178, 2179, 2180, 2181, 2182, 2183, 2184, 2185, 2186, 2187, 2188, 2189, 2190, 2191, 2192, 2193, 2194, 2195, 2196, 2198, 2199, 2244, 2245, 2246, 2247, 2290, 2291, 2292, 2293, 273, 274, 275, 276, 277, 278, 279, 280, 282, 283, 284, 285, 286, 287, 288, 289, 290, 291, 292, 293, 295, 296, 297, 298, 300, 301, 302, 303, 304, 305, 306, 307, 308, 309, 310, 311, 312, 313, 314, 315, 316, 317, 318, 319, 320, 321, 322, 323, 324, 325, 326, 327, 328, 329, 330, 331, 332, 333, 334, 335, 336, 337, 338, 339, 340, 341, 342, 343, 344, 345, 346, 35, 352, 353, 354, 356, 357, 36, 363, 364, 365, 366, 367, 368, 369, 37, 370, 38, 385, 386, 387, 388, 39, 40, 41, 426, 427, 429, 43, 430, 431, 436, 437, 438, 439, 44, 440, 441, 442, 443, 444, 445, 446, 447, 448, 449, 450, 451, 452, 453, 454, 455, 456, 457, 458, 459, 460, 461, 462, 464, 465, 466, 467, 468, 469, 470, 471, 472, 473, 474, 475, 476, 477, 478, 479, 48, 481, 482, 483, 484, 485, 486, 487, 488, 489, 49, 490, 491, 492, 493, 494, 495, 496, 497, 498, 499, 50, 500, 501, 502, 503, 504, 505, 506, 507, 508, 509, 51, 53, 54, 55, 59, 60, 61, 62, 63, 64, 66, 67, 68, 69, 693, 694, 695, 70, 706, 707, 708, 709, 710, 730, 731, 732, 733, 738, 739, 740, 741, 742, 743, 744, 745, 746, 75, 76, 77, 78, 7958, 7959, 7960, 835, 836, 837, 838, 964, 965, 967, 968, 969, 970, 971, 972, 973, 974, 975, 976, 977, 978, 979, 980, 981, 982, 983, 984, 985, 986, 539, 540, 567, 568, 569, 711, 716, 717, 718, 719, 720, 721, 722, 723, 724, 2248, 3778, 3779, 3780, 3781, 3782, 3783, 3784, 5222, 11161, 11193, 11194 }; // 0x0
public static int[][] intMatrix_nfa; // 0x4
public static SmallImage instance; // 0x8
public static Image[] imgbig; // 0xC
public static Small[] imgNew; // 0x10
public static MyVector vKeys = new MyVector(); // 0x14
public static Image imgEmpty = null; // 0x18
public static sbyte[] sbyteArray_nfg; // 0x1C
public static short maxSmall; // 0x20
public static HashSet<int> loadedIds = new HashSet<int>(); // 0x24

// Methods

// RVA: 0x2A2C70 Offset: 0x2A1870 VA: 0x102A2C70
public SmallImage() {
    readImage();
}

// RVA: 0x2A44E0 Offset: 0x2A30E0 VA: 0x102A44E0
public static void PaintBigImage(mGraphics a, int b, int c, int d, int e, int f, int g, int h, int i) {
    GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;

    if (a == null || (settings != null && 4 < settings.selectedPart))
    {
        return;
    }
    if (b < 0)
    {
        return;
    }
    try {
    if (!loadedIds.Contains(b))
    {
        if (imgbig == null)
        {
            if (imgNew == null || b >= imgNew.Length) return;
            Small sm0 = imgNew[b];
            if (sm0 == null)
            {
                createImage(b);
                return;
            }
            Image img0 = sm0.img;
            
            a.DrawImageClipFlipped(img0, 0, c * f, f, g, h, d, e, i);
            return;
        }
        if (intMatrix_nfa == null)
        {
            if (GameCanvas.currentScreen == GameScr.getNpcTask())
            {
                return;
            }
        }
        else if (b < intMatrix_nfa.Length)
        {
            int[] row = intMatrix_nfa[b];
            if (row != null && row.Length >= 5 && row[1] < 0x100 && row[3] < 0x100 && row[2] < 0x100 && row[4] < 0x100 && row[0] != 4 && row[0] >= 0 && row[0] < imgbig.Length && imgbig[row[0]] != null)
            {
                Image img = imgbig[row[0]];
                
                a.DrawImageClipFlipped(img, 0, c * f, f, g, h, d, e, i);
                return;
            }
        }
    }
    if (imgNew == null || b >= imgNew.Length) return;
    Small sm = imgNew[b];
    if (sm != null)
    {
        sm.PaintFrame(a, h, c, d, e, f, g, i);
        return;
    }
    createImage(b);
    } catch { }
}

// RVA: 0x2A2F20 Offset: 0x2A1B20 VA: 0x102A2F20
public static void createEmptyImage() {
    int[] var1a;
    Image var1b;
  var1a = new int[1];
  var1b = Image.FromPixels(var1a, 1, 1, true);
  SmallImage.imgEmpty = var1b;
  return;
}

// RVA: 0x2A2FA0 Offset: 0x2A1BA0 VA: 0x102A2FA0
public static void initInstance() {
    SmallImage var1;
  SmallImage.instance = null;
  var1 = null; // ALLOC
  var1 = new SmallImage();
  SmallImage.instance = var1;
  return;
}

// RVA: 0x2A2AF0 Offset: 0x2A16F0 VA: 0x102A2AF0
static SmallImage() {
    for (int i = 0; i < intArray_nez.Length; i++)
    {
        loadedIds.Add(intArray_nez[i]);
    }
}

// RVA: 0x2A4E10 Offset: 0x2A3A10 VA: 0x102A4E10
public static void DrawTexture(Rect a, Texture b) {
    if (b == null || b.width <= 0 || b.height <= 0 || a.width <= 0f || a.height <= 0f) return;
    float aspect = (float)b.width / (float)b.height;
    Rect dst;
    if (a.width / a.height < aspect)
    {
        dst = new Rect(a.x, (a.height - a.width / aspect) * 0.5f + a.y, a.width, a.width / aspect);
    }
    else
    {
        dst = new Rect((a.width - a.height * aspect) * 0.5f + a.x, a.y, a.height * aspect, a.height);
    }
    Graphics.DrawTexture(dst, b);
}




// RVA: 0x2A36C0 Offset: 0x2A22C0 VA: 0x102A36C0
public static void PaintPart(mGraphics a, int b, int c, int d, int e, int f) {
    GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;

    if (a == null || (settings != null && 4 < settings.selectedPart))
    {
        return;
    }
    if (b < 0)
    {
        return;
    }
    try {
    if (!loadedIds.Contains(b))
    {
        if (imgbig == null)
        {
            if (imgNew == null || b >= imgNew.Length) return;
            Small sm0 = imgNew[b];
            if (sm0 != null)
            {
                a.drawSmallRegion(sm0, 0, 0, mGraphics.getImageWidth(sm0.img), mGraphics.GetImageHeight(sm0.img), e, c, d, f);
                return;
            }
            createImage(b);
            return;
        }
        if (intMatrix_nfa == null)
        {
            if (GameCanvas.currentScreen == GameScr.getNpcTask())
            {
                return;
            }
        }
        else if (b < intMatrix_nfa.Length)
        {
            int[] row = intMatrix_nfa[b];

            if (row != null && row.Length >= 5 && row[1] < 0x100 && row[3] < 0x100 && row[2] < 0x100 && row[4] < 0x100)
            {
                if (row[0] < 0 || row[0] >= imgbig.Length || imgbig[row[0]] == null)
                {
                    return;
                }

                a.DrawImageClipFlipped(imgbig[row[0]], row[1], row[2], row[3], row[4], e, c, d, f);
                return;
            }
        }
    }
    if (imgNew == null || b >= imgNew.Length) return;
    Small sm = imgNew[b];
    if (sm != null)
    {
        sm.paint(a, e, c, d, f);
        return;
    }
    createImage(b);
    } catch { }
}

// RVA: 0x2A2C90 Offset: 0x2A1890 VA: 0x102A2C90
public static void loadBigRMS() {
    if (imgbig == null)
    {
        Image[] arr = new Image[5];
        arr[0] = GameCanvas.LoadImageX("/img/Big0.png");
        arr[1] = GameCanvas.LoadImageX("/img/Big1.png");
        arr[2] = GameCanvas.LoadImageX("/img/Big2.png");
        arr[3] = GameCanvas.LoadImageX("/img/Big3.png");
        arr[4] = GameCanvas.LoadImageX("/img/Big4.png");
        imgbig = arr;
        return;
    }
}

// RVA: 0x2A3DD0 Offset: 0x2A29D0 VA: 0x102A3DD0
public static void PaintPartRotated(mGraphics a, int b, int c, int d, int e, int f, float g) {
    try {
    GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
    
    if (a == null || (settings != null && 4 < settings.selectedPart))
    {
        return;
    }
    if (b < 0)
    {
        return;
    }
    
    if (!loadedIds.Contains(b))
    {
        if (imgbig == null)
        {
            if (imgNew == null || b >= imgNew.Length) return;
            Small sm0 = imgNew[b];
            if (sm0 != null)
            {
                a.drawSmallRegion(sm0, 0, 0, mGraphics.getImageWidth(sm0.img), mGraphics.GetImageHeight(sm0.img), e, c, d, f);
                return;
            }
            createImage(b);
            return;
        }
        if (intMatrix_nfa == null)
        {
            if (GameCanvas.currentScreen == GameScr.getNpcTask())
            {
                return;
            }
        }
        else if (b < intMatrix_nfa.Length)
        {
            int[] row = intMatrix_nfa[b];
            
            if (row != null && row.Length >= 5 && row[1] < 0x100 && row[3] < 0x100 && row[2] < 0x100 && row[4] < 0x100)
            {
                if (row[0] < 0 || row[0] >= imgbig.Length || imgbig[row[0]] == null)
                {
                    return;
                }
                
                a.DrawImageClipScaledAlt(imgbig[row[0]], row[1], row[2], row[3], row[4], e, c, d, f, g);
                return;
            }
        }
    }
    if (imgNew == null || b >= imgNew.Length) return;
    Small sm = imgNew[b];
    if (sm != null)
    {
        sm.PaintRotated(a, e, c, d, f, g);
        return;
    }
    createImage(b);
    } catch { }
}

// RVA: 0x2A3040 Offset: 0x2A1C40 VA: 0x102A3040
public void readImage() {
    int i = 0;
  try {
  sbyte[] data = StorageUtil.ReadSBytes("NR_image");
  if (data == null) return;
  DataInputStream dis = new DataInputStream(data);
    short sh2 = dis.ReadShort();
    if (sh2 < 0) return;
    int[][] matrix = new int[(int)sh2][];
    SmallImage.intMatrix_nfa = matrix;
    int var6 = 0;
    while (true) {
      int[] row;
      if (SmallImage.intMatrix_nfa.Length <= var6) break;
      row = new int[5];
      SmallImage.intMatrix_nfa[var6] = row;
      var6 = var6 + 1;
    }
    var6 = 0;
    while (true) {
      if (sh2 <= var6) {
        return;
      }
      i = i + 1;
      int[] row = SmallImage.intMatrix_nfa[var6];
      row[0] = dis.ReadInt3();
      row = SmallImage.intMatrix_nfa[var6];
      short sh3 = dis.ReadShort();
      row[1] = sh3;
      row = SmallImage.intMatrix_nfa[var6];
      sh3 = dis.ReadShort();
      row[2] = sh3;
      row = SmallImage.intMatrix_nfa[var6];
      sh3 = dis.ReadShort();
      row[3] = sh3;
      row = SmallImage.intMatrix_nfa[var6];
      sh3 = dis.ReadShort();
      var6 = var6 + 1;
      row[4] = sh3;
    }
  } catch (System.Exception ex) {
    string msg = string.Concat("Loi readImage: ", ex.ToString(), "i= ", i.ToString());
    mSystem.println(msg);
  }
}

// RVA: 0x2A4B20 Offset: 0x2A3720 VA: 0x102A4B20
public static void PaintPartFlipped(mGraphics a, int b, int c, int d, int e, int f) {
    try {
    if (imgNew == null || b < 0 || b >= imgNew.Length) return;
    int scale = mGraphics.zoomLevel;
    c = scale * c;
    d = scale * d;
    Small sm = imgNew[b];
    if (sm == null)
    {
        createImage(b);
        return;
    }
    Image img = sm.img;
    if (img == null) return;
    Texture2D tex = img.texture;
    if (tex == null || tex.width <= 0 || tex.height <= 0)
    {
        return;
    }
    float aspect = (float)tex.width / (float)tex.height;
        float w2 = (float)(scale * e);
        float h2 = (float)(scale * f);
        if (w2 <= 0f || h2 <= 0f) return;
        float x;
        float y;
        float w;
        float h;
        if (w2 / h2 < aspect)
        {
            h = w2 / aspect;
            x = (float)c;
            y = (float)d + (h2 - h) * 0.5f;
            w = w2;
        }
        else
        {
            x = (float)c + (w2 - h2 * aspect) * 0.5f;
            y = (float)d;
            w = h2 * aspect;
            h = h2;
        }
    Graphics.DrawTexture(new Rect(x, y, w, h), tex);
    } catch { }
}

// RVA: 0x2A3480 Offset: 0x2A2080 VA: 0x102A3480
public static void createImage(int a) {
    if (imgNew == null || a < 0 || a >= imgNew.Length) return;
    string path = string.Concat("/smallimage/Small", a.ToString(), ".png");
    Image img = GameCanvas.LoadImageRes(path);
    if (img == null)
    {
        img = GameCanvas.LoadImageRes(string.Concat("/SmallImage/Small", a.ToString(), ".png"));
    }
    if (img == null)
    {
        Small sm = new Small(imgEmpty, a);
        sm.img = imgEmpty;
        sm.timeUpdate = a;
        
        if (imgNew[a] != null && imgNew[a].img != null && imgNew[a].img != imgEmpty) {
            Image.Release(imgNew[a].img);
        }
        imgNew[a] = sm;
        if (Socks5Session.intQueue_nbg != null)
        {
            Socks5Session.intQueue_nbg.Enqueue(a);
        }
        return;
    }
    Small sm2 = new Small(img, a);
    sm2.img = img;
    sm2.timeUpdate = a;
    if (imgNew[a] != null && imgNew[a].img != null && imgNew[a].img != imgEmpty && imgNew[a].img != img) {
        Image.Release(imgNew[a].img);
    }
    imgNew[a] = sm2;
}
}


