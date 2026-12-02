// Effect — MOD X - H TEAM (ModX_Game).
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


public class Effect
{
// Fields
public int effId; // 0x8
public int typeEff; // 0xC
public int indexFrom; // 0x10
public int indexTo; // 0x14
public bool isNearPlayer; // 0x18
public const int NEAR_PLAYER = 0;
public const int LOOP_NORMAL = 1;
public const int LOOP_TRANS = 2;
public const int BACKGROUND = 3;
public const int CHAR = 4;
public const int CHAR_PET_EFF = 5;
public const int FIRE_TD = 0;
public const int BIRD = 1;
public const int FIRE_NAMEK = 2;
public const int FIRE_SAYAI = 3;
public const int FROG = 5;
public const int CA = 4;
public const int ECH = 6;
public const int TACKE = 7;
public const int RAN = 8;
public const int KHI = 9;
public const int GACON = 10;
public const int DANONG = 11;
public const int DANBUOM = 12;
public const int QUA = 13;
public const int THIENTHACH = 14;
public const int CAVOI = 15;
public const int NAM = 16;
public const int RONGTHAN = 17;
public const int BUOMBAY = 26;
public const int KHUCGO = 27;
public const int DOIBAY = 28;
public const int CONMEO = 29;
public const int LUATAT = 30;
public const int ONGCONG = 31;
public const int KHANGIA1 = 42;
public const int KHANGIA2 = 43;
public const int KHANGIA3 = 44;
public const int KHANGIA4 = 45;
public const int KHANGIA5 = 46;
public Char c; // 0x1C
public int t; // 0x20
public int currFrame; // 0x24
public int x; // 0x28
public int y; // 0x2C
public int loop; // 0x30
public int tLoop; // 0x34
public int tLoopCount; // 0x38
private bool isPaint = true; // 0x3C
public int layer; // 0x40
public int isStand; // 0x44
public static MyHashTable vEffData = new MyHashTable(); // 0x0
public int trans; // 0x48
public long timeExist; // 0x50
private int[] intArray_gwt = new int[] { 0, 0, 0, 0, 0, 1, 1, 1, 1, 1 }; // 0x58
private int[] intArray_gwu = new int[] { 2, 2, 2, 2, 2, 3, 3, 3, 3, 3 }; // 0x5C
private int[] intArray_gwv = new int[] { 4, 4, 4, 4, 4, 5, 5, 5, 5, 5 }; // 0x60
private int[] intArray_gww = new int[] { 6, 6, 6, 6, 6, 7, 7, 7, 7, 7 }; // 0x64
private int[] intArray_gwx = new int[] { 8, 8, 8, 8, 8, 9, 9, 9, 9, 9 }; // 0x68
private bool isGetTime; // 0x6C
private short[] shortArray_gwz; // 0x70
public int cLastStatusMe; // 0x74
public long cur_time_cLastStatusMe; // 0x78
public float scale; // 0x80

// Methods

// RVA: 0x374350 Offset: 0x372F50 VA: 0x10374350
public Effect(int a, int b, int c_arg, int d, int e, int f) {
    dynamic var1;
  x = b;
  y = c_arg;
  layer = d;
  effId = a;
  loop = e;
  tLoop = f;
  initCommon(a);
  indexFrom = unchecked((int)0xffffffff);
  indexTo = unchecked((int)0xffffffff);
  typeEff = (a == 0x4e ? 1 : 0) * 4 + 1;
  return;
}

// RVA: 0x374200 Offset: 0x372E00 VA: 0x10374200
public Effect() {
    dynamic var1;
  return;
}

// RVA: 0x374D20 Offset: 0x373920 VA: 0x10374D20
public bool IsFinished() {
  return isPaint != false;
}

// RVA: 0x374EC0 Offset: 0x373AC0 VA: 0x10374EC0
public void Paint(mGraphics a) {
    if (isPaint)
    {
        try
        {
            SpriteData tpl = GetTemplate(effId);
            if (tpl != null && tpl.image != null)
            {
                if (0f < scale)
                {
                    tpl.PaintScaled(a, currFrame, x, y, trans, layer, scale);
                }
                else
                {
                    tpl.Paint(a, currFrame, x, y, trans, layer);
                }
            }
        }
        catch (Exception)
        {
        }
    }
}

// RVA: 0x3741A0 Offset: 0x372DA0 VA: 0x103741A0
static Effect() { }

// RVA: 0x3744F0 Offset: 0x3730F0 VA: 0x103744F0
public Effect(int a, Char b, int c_arg, int d, int e, sbyte f) {
    dynamic var1;
  c = b;
  layer = c_arg;
  loop = d;
  tLoop = e;
  effId = a;
  isStand = (int)f;
  initCommon(a);
  indexFrom = unchecked((int)0xffffffff);
  indexTo = unchecked((int)0xffffffff);
  trans = unchecked((int)0xffffffff);
  typeEff = 4;
  if (a == 0x4e) {
    typeEff = 5;
  }
  return;
}

// RVA: 0x374D30 Offset: 0x373930 VA: 0x10374D30
public void PaintAt(mGraphics a, int b, int c_arg) {
    if (isPaint)
    {
        SpriteData tpl = GetTemplate(effId);
        if (tpl != null && tpl.image != null)
        {
            if (scale <= 0f)
            {
                tpl.Paint(a, currFrame, x + b, y + c_arg, trans, layer);
            }
            else
            {
                tpl.PaintScaled(a, currFrame, x, y, trans, layer, scale);
            }
        }
    }
}

// RVA: 0x374840 Offset: 0x373440 VA: 0x10374840
public void initCommon(int a) {
    if (GetTemplate(a) != null)
    {
        return;
    }
    SpriteData tpl = new SpriteData();
    tpl.id = a;
    int id = a;
    if ((uint)(id - 0x2a) < 5)
    {
        id = 0x6a;
    }
    string[] parts = new string[5];
    parts[0] = "/x";
    parts[1] = mGraphics.zoomLevel.ToString();
    parts[2] = "/effectdata/";
    parts[3] = id.ToString();
    parts[4] = "/data";
    string path = string.Concat(parts);
    if (ResourceStreamFactory.openStream(path) == null)
    {
        if (Socks5Session.ciQueue_nbi != null)
        {
            Socks5Session.ciQueue_nbi.Enqueue(tpl);
        }
    }
    else
    {
        if (id < 0x65 || 199 < id)
        {
            tpl.LoadByName(path);
        }
        else
        {
            tpl.LoadByName2(path);
        }
        string imgPath = string.Concat("/effectdata/", id.ToString(), "/img.png");
        tpl.image = GameCanvas.LoadImage(imgPath);
    }
    vEffData.Put(tpl.id, tpl);
}

// RVA: 0x3746A0 Offset: 0x3732A0 VA: 0x103746A0
public Effect(int a, int b, int c_arg, int d, int e, int f, float g) {
    dynamic var1;
  x = b;
  y = c_arg;
  layer = d;
  effId = a;
  loop = e;
  tLoop = f;
  initCommon(a);
  indexFrom = unchecked((int)0xffffffff);
  indexTo = unchecked((int)0xffffffff);
  typeEff = (a == 0x4e ? 1 : 0) * 4 + 1;
  scale = g;
  return;
}

// RVA: 0x375010 Offset: 0x373C10 VA: 0x10375010
public void getFrameKhangia() {
    try
    {
    if (0x29 < effId && (uint)effId < 0x2f)
    {
        if (effId == 0x2a)
        {
            currFrame = intArray_gwt[t];
        }
        if (effId == 0x2b)
        {
            currFrame = intArray_gwu[t];
        }
        if (effId == 0x2c)
        {
            currFrame = intArray_gwv[t];
        }
        if (effId == 0x2d)
        {
            currFrame = intArray_gww[t];
        }
        if (effId == 0x2e)
        {
            currFrame = intArray_gwx[t];
        }
        t = t + 1;
        if (t <= intArray_gwt.Length - 1)
        {
            return;
        }
        t = 0;
        return;
    }
    SpriteData tpl = GetTemplate(effId);
    if (tpl == null)
    {
        return;
    }
    if (tpl.image == null)
    {
        return;
    }
    short[] seq;
    if (typeEff == 5)
    {
        short[][] rects = tpl.shortArrayArray_gxw;
        uint idx = (uint)c.status;
        uint sel = 0;
        if ((int)idx < rects.Length)
        {
            sel = idx;
        }
        if (rects[(int)sel] == null)
        {
            seq = new short[1];
        }
        else
        {
            seq = rects[(int)sel];
        }
    }
    else
    {
        seq = tpl.shortArray_gxv;
    }
    shortArray_gwz = seq;
    if (seq == null || seq.Length == 0)
    {
        return;
    }
    if (seq != null)
    {
        if (isGetTime == false)
        {
            isGetTime = true;
            int last = seq.Length - 1;
            if (0 < last && typeEff != 1)
            {
                t = Res.random_Am(0, last);
            }
            if (typeEff == 0)
            {
                t = Res.random_Am(indexFrom, indexTo);
            }
        }
        switch (typeEff)
        {
            case 0:
            {
                bool overlap = Res.RangesOverlap(x - 0x32, y - 0x32, 100, 100, Char.GetChar().cx, Char.GetChar().cy);
                if (overlap && indexFrom < t && t < indexTo)
                {
                    t = indexTo;
                    isNearPlayer = true;
                }
                if (isNearPlayer == false)
                {
                    t = t + 1;
                    if (t == indexTo)
                    {
                        t = indexFrom;
                    }
                }
                else if (t < seq.Length)
                {
                    t = t + 1;
                }
                break;
            }
            case 1:
            case 3:
            {
                if (t < seq.Length)
                {
                    t = t + 1;
                }
                break;
            }
            case 2:
            {
                if (t < seq.Length)
                {
                    t = t + 1;
                }
                tLoopCount = tLoopCount + 1;
                if (tLoopCount == tLoop)
                {
                    tLoopCount = 0;
                    trans = Res.random_Am(0, 2);
                }
                break;
            }
            case 4:
            {
                x = c.cx;
                y = c.cy;
                if (t < seq.Length)
                {
                    t = t + 1;
                }
                break;
            }
            case 5:
            {
                trans = c.cDir != 1 ? 1 : 0;
                if (c.cDir == 1)
                {
                    x = c.cx - 0xf;
                }
                else
                {
                    x = c.cx + 0xf;
                }
                int ny = c.cy;
                if (c.isMonkey == 0)
                {
                    ny = ny - 0x19;
                }
                else
                {
                    ny = ny - 0x23;
                }
                y = ny;
                if (t < seq.Length)
                {
                    t = t + 1;
                }
                break;
            }
        }
        if (t == seq.Length / 2 && (effId == 0x3e || effId == 0x3f || effId == 0x40 || effId == 0x41))
        {
            SoundMn.playSoundById(x, y, SoundMn.FIREWORK, SoundMn.volume);
        }
        if (t <= seq.Length - 1)
        {
            currFrame = (int)seq[t];
        }
    }
    
    if (t < seq.Length - 1)
    {
        isPaint = true;
        return;
    }
    if (typeEff == 0 || typeEff == 3)
    {
        isPaint = false;
    }
    if (tLoop == -1)
    {
        EffecMn.vEff.addElement(this);
    }
    if (typeEff != 2)
    {
        if (typeEff == 1 && loop == 1)
        {
            isPaint = false;
        }
        if (typeEff == 4 || typeEff == 5)
        {
            if (loop == -1)
            {
                t = 0;
                return;
            }
            tLoopCount = tLoopCount + 1;
            if (tLoopCount == tLoop)
            {
                loop = loop - 1;
                tLoopCount = 0;
                t = 0;
                if (loop == 0)
                {
                    c.refreshFrameEffect(0, effId);
                    return;
                }
            }
        }
        else
        {
            isNearPlayer = false;
            t = 0;
            tLoopCount = tLoopCount + 1;
            if (loop == -1)
            {
                if (tLoopCount == tLoop)
                {
                    tLoopCount = 0;
                    if (1 < tLoop)
                    {
                        trans = Res.random_Am(0, 2);
                        return;
                    }
                }
            }
            else if (tLoopCount == tLoop)
            {
                loop = loop - 1;
                tLoopCount = 0;
                if (loop == 0)
                {
                    EffecMn.vEff.addElement(this);
                }
            }
        }
        return;
    }
    t = 0;
    return;
    }
    catch (Exception)
    {
        EffecMn.vEff.addElement(this);
    }
}

// RVA: 0x374BC0 Offset: 0x3737C0 VA: 0x10374BC0
public static void RegisterTemplate(SpriteData a) {
    vEffData.Put(a.id, a);
}

// RVA: 0x374C50 Offset: 0x373850 VA: 0x10374C50
public static SpriteData GetTemplate(int a) {
    return (SpriteData)vEffData.get(a);
}

// RVA: 0x374DF0 Offset: 0x3739F0 VA: 0x10374DF0
public void update() {
  if (t < 0 || t >= intArray_gwt.Length) {
    t = 0;
  }
  if (effId == 0x2a) {
    currFrame = intArray_gwt[t];
  }
  if (effId == 0x2b) {
    currFrame = intArray_gwu[t];
  }
  if (effId == 0x2c) {
    currFrame = intArray_gwv[t];
  }
  if (effId == 0x2d) {
    currFrame = intArray_gww[t];
  }
  if (effId == 0x2e) {
    currFrame = intArray_gwx[t];
  }
  t = t + 1;
  if (intArray_gwt.Length - 1 < t) {
    t = 0;
  }
  return;
}
}


