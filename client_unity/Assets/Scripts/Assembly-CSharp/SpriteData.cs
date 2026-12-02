// SpriteData — MOD X - H TEAM (ModX_Game).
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


public class SpriteData
{
// Fields
public Image image; // 0x8
public ImageInfo[] frames; // 0xC
public FrameTable[] parts; // 0x10
public short[] shortArray_gxv; // 0x14
public short[][] shortArrayArray_gxw = new short[0x10][]; // 0x18
public int id; // 0x1C
public int typeId; // 0x20
public int width; // 0x24
public int height; // 0x28

// Methods

// RVA: 0x377540 Offset: 0x376140 VA: 0x10377540
public void Load(sbyte[] a, sbyte b) {
  myReader var1 = new myReader(a);
  ReadFrame(var1, (sbyte)(b));
  return;
}

// RVA: 0x3767D0 Offset: 0x3753D0 VA: 0x103767D0
public void Read(myReader a) {
    try
    {
    
    sbyte frameCount = (sbyte)a.ReadByteAlt();
    frames = new ImageInfo[frameCount];
    for (uint fi = 0; (int)fi < frameCount; fi = fi + 1)
    {
        frames[(int)fi] = new ImageInfo();
        frames[(int)fi].ID = (sbyte)a.ReadByteAlt();
        frames[(int)fi].x0 = a.ReadByteAlt();
        frames[(int)fi].y0 = a.ReadByteAlt();
        frames[(int)fi].w = a.ReadByteAlt();
        frames[(int)fi].h = a.ReadByteAlt();
    }
    short tableCount = a.ReadShort();
    parts = new FrameTable[tableCount];
    int minX = 0;
    int minY = 0;
    int maxX = 0;
    int maxY = 0;
    for (uint pi = 0; (int)pi < tableCount; pi = pi + 1)
    {
        parts[(int)pi] = new FrameTable();
        sbyte n = (sbyte)a.ReadByteAlt();
        parts[(int)pi].shortArray_hes = new short[n];
        parts[(int)pi].shortArray_het = new short[n];
        parts[(int)pi].sbyteArray_heu = new sbyte[n];
        for (uint j = 0; (int)j < n; j = j + 1)
        {
            parts[(int)pi].shortArray_hes[(int)j] = a.ReadShort();
            parts[(int)pi].shortArray_het[(int)j] = a.ReadShort();
            parts[(int)pi].sbyteArray_heu[(int)j] = (sbyte)a.ReadByteAlt();
            if (pi == 0)
            {
                if (parts[0].shortArray_hes[(int)j] < minX)
                {
                    minX = parts[0].shortArray_hes[(int)j];
                }
                if (parts[0].shortArray_het[(int)j] < minY)
                {
                    minY = parts[0].shortArray_het[(int)j];
                }
                if (maxX < parts[0].shortArray_hes[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].w)
                {
                    maxX = parts[0].shortArray_hes[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].w;
                }
                if (maxY < parts[0].shortArray_het[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].h)
                {
                    maxY = parts[0].shortArray_het[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].h;
                }
                width = maxX - minX;
                height = maxY - minY;
            }
        }
    }
    short count = a.ReadShort();
    shortArray_gxv = new short[count];
    if (id < 0xC9)
    {
        for (uint i = 0; (int)i < count; i = i + 1)
        {
            shortArray_gxv[(int)i] = a.ReadShort();
        }
    }
    else
    {
        short[] temp = new short[count];
        string acc = string.Empty;
        uint idx = 0;
        sbyte flag = 0;
        uint run = 0;
        int key = 0;
        while ((int)idx < count)
        {
            uint val = (uint)a.ReadShort() & 0xFFFF;
            acc = string.Concat(acc, ((short)val).ToString(), ",");
            shortArray_gxv[(int)idx] = (short)val;
            if ((short)val < 0)
            {
                key = Res.tan((short)val + 500) & 0xFFFF;
                shortArrayArray_gxw[(short)key] = new short[(int)run];
                Array.Copy(temp, 0, shortArrayArray_gxw[(short)key], 0, (int)run);
                idx = idx + 1;
                run = 0;
            }
            else
            {
                temp[(int)run] = (short)val;
                flag = 1;
                idx = idx + 1;
                run = run + 1;
            }
        }
        if (flag == 0)
        {
            
            shortArrayArray_gxw[0] = new short[(int)run];
            Array.Copy(temp, 0, shortArrayArray_gxw[(short)key], 0, (int)run);
            return;
        }
        for (uint i = 0; (int)i < 0x10; i = i + 1)
        {
            if (shortArrayArray_gxw[(int)i] == null)
            {
                shortArrayArray_gxw[(int)i] = shortArrayArray_gxw[2];
            }
        }
    }
    }
    catch (Exception ex)
    {
        string text = "LOI TAI readData cua EffectDAta" + ex.ToString();
    }
}

// RVA: 0x375B20 Offset: 0x374720 VA: 0x10375B20
public void LoadByName(string a) {
    DataInputStream num1 = null;
  try
  {
    num1 = ResourceStreamFactory.openStream(a);
  }
  catch (Exception)
  {
  }
  if (num1 == null || num1.r == null)
  {
    throw new System.IO.FileNotFoundException("Sprite resource not found: " + a);
  }
  Read(num1.r);
  return;
}

// RVA: 0x3774F0 Offset: 0x3760F0 VA: 0x103774F0
public void LoadData(sbyte[] a) {
  myReader var1 = new myReader(a);
  Read(var1);
  return;
}

// RVA: 0x377590 Offset: 0x376190 VA: 0x10377590
public void Paint(mGraphics a, int b, int c, int d, int e, int f) {
    if (a == null || parts == null || b < 0 || b >= parts.Length)
    {
        return;
    }
    FrameTable table = parts[b];
    if (table == null || table.shortArray_hes == null || table.shortArray_het == null || table.sbyteArray_heu == null)
    {
        return;
    }
    uint j = 0;
        while (true)
        {
            if (table.shortArray_hes.Length <= (int)j)
            {
                return;
            }
            ImageInfo frame = GetFrame(table.sbyteArray_heu[(int)j]);
            if (frame == null)
            {
                j = j + 1;
                continue;
            }
            try
            {
            switch (e)
            {
                case 0:
                {
                    
                    short sx = table.shortArray_hes[(int)j];
                    short sy = table.shortArray_het[(int)j];
                    int adj = 0;
                    if (f < 4 && 0 < f)
                    {
                        adj = GameCanvas.transY;
                    }
                    
                    a.DrawImageClipFlipped(image, frame.x0, frame.y0, frame.w, frame.h, 0, sx + c, (d + sy) - adj, 0);
                    break;
                }
                case 1:
                {
                    
                    short sy = table.shortArray_het[(int)j];
                    int adj = 0;
                    if (f < 4 && 0 < f)
                    {
                        adj = GameCanvas.transY;
                    }
                    
                    a.DrawImageClipFlipped(image, frame.x0, frame.y0, frame.w, frame.h, 2, c - table.shortArray_hes[(int)j], (d + sy) - adj, GraphicsAnchors.anchorTopRight);
                    break;
                }
                case 2:
                {
                    
                    short sy = table.shortArray_het[(int)j];
                    int adj = 0;
                    if (f < 4 && 0 < f)
                    {
                        adj = GameCanvas.transY;
                    }
                    
                    a.DrawImageClipFlipped(image, frame.x0, frame.y0, frame.w, frame.h, 7, c - table.shortArray_hes[(int)j], (d + sy) - adj, GraphicsAnchors.anchorCenter);
                    break;
                }
                case -1:
                {
                    short sx = table.shortArray_hes[(int)j];
                    short sy = table.shortArray_het[(int)j];
                    a.DrawImageClipFlipped(image, frame.x0, frame.y0, frame.w, frame.h, 0, sx + c, sy + d, 0);
                    break;
                }
                default:
                    break;
            }
            }
            catch (Exception)
            {
            }
            j = j + 1;
        }
}

// RVA: 0x375CA0 Offset: 0x3748A0 VA: 0x10375CA0
public void ReadHeader(myReader a) {
    try
    {
        sbyte frameCount = (sbyte)a.ReadByteAlt();
        mSystem.println("size IMG==========" + frameCount);
        frames = new ImageInfo[frameCount];
        for (uint fi = 0; (int)fi < frameCount; fi = fi + 1)
        {
        frames[(int)fi] = new ImageInfo();
        frames[(int)fi].ID = (sbyte)a.ReadByteAlt();
        frames[(int)fi].x0 = a.ReadByteAlt();
        frames[(int)fi].y0 = a.ReadByteAlt();
        frames[(int)fi].w = a.ReadByteAlt();
        frames[(int)fi].h = a.ReadByteAlt();
        }
        short tableCount = a.ReadShort();
        parts = new FrameTable[tableCount];
        int minX = 0;
        int minY = 0;
        int maxX = 0;
        int maxY = 0;
    for (uint pi = 0; (int)pi < parts.Length; pi = pi + 1)
    {
        parts[(int)pi] = new FrameTable();
        sbyte n = (sbyte)a.ReadByteAlt();
        parts[(int)pi].shortArray_hes = new short[n];
        parts[(int)pi].shortArray_het = new short[n];
        parts[(int)pi].sbyteArray_heu = new sbyte[n];
        for (uint j = 0; (int)j < n; j = j + 1)
        {
            parts[(int)pi].shortArray_hes[(int)j] = a.ReadShort();
            parts[(int)pi].shortArray_het[(int)j] = a.ReadShort();
            parts[(int)pi].sbyteArray_heu[(int)j] = (sbyte)a.ReadByteAlt();
            if (pi == 0)
            {
                if (parts[0].shortArray_hes[(int)j] < minX)
                {
                    minX = parts[0].shortArray_hes[(int)j];
                }
                if (parts[0].shortArray_het[(int)j] < minY)
                {
                    minY = parts[0].shortArray_het[(int)j];
                }
                if (maxX < parts[0].shortArray_hes[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].w)
                {
                    maxX = parts[0].shortArray_hes[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].w;
                }
                if (maxY < parts[0].shortArray_het[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].h)
                {
                    maxY = parts[0].shortArray_het[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].h;
                }
                width = maxX - minX;
                height = maxY - minY;
            }
        }
    }
    short gxvCount = a.ReadShort();
    shortArray_gxv = new short[gxvCount];
    for (uint gi = 0; (int)gi < shortArray_gxv.Length; gi = gi + 1)
    {
        shortArray_gxv[(int)gi] = a.ReadShort();
    }
    }
    catch (Exception ex)
    {
        ex.StackTrace.ToString();
        mSystem.println("1");
    }
}

// RVA: 0x375AA0 Offset: 0x3746A0 VA: 0x10375AA0
public short[] GetFrameRect() {
  return shortArray_gxv;
}

// RVA: 0x375A40 Offset: 0x374640 VA: 0x10375A40
public ImageInfo GetFrame(sbyte a) {
    uint i = 0;
    if (frames != null)
    {
        while (true)
        {
            if (frames.Length <= (int)i)
            {
                return null;
            }
            ImageInfo frame = frames[(int)i];
            if (frame != null && frame.ID == a)
            {
                return frame;
            }
            i = i + 1;
        }
    }
    return null;
}

// RVA: 0x375BE0 Offset: 0x3747E0 VA: 0x10375BE0
public void LoadByName2(string a) {
    DataInputStream num1 = null;
  try
  {
    num1 = ResourceStreamFactory.openStream(a);
  }
  catch (Exception)
  {
  }
  if (num1 == null || num1.r == null)
  {
    throw new System.IO.FileNotFoundException("Sprite resource not found: " + a);
  }
  ReadHeader(num1.r);
  return;
}

// RVA: 0x377A70 Offset: 0x376670 VA: 0x10377A70
public void PaintScaled(mGraphics a, int b, int c, int d, int e, int f, float g) {
    if (a == null || parts == null || b < 0 || b >= parts.Length)
    {
        return;
    }
    FrameTable table = parts[b];
    if (table == null || table.shortArray_hes == null || table.shortArray_het == null || table.sbyteArray_heu == null)
    {
        return;
    }
    uint j = 0;
        while (true)
        {
            if (table.shortArray_hes.Length <= (int)j)
            {
                return;
            }
            ImageInfo frame = GetFrame(table.sbyteArray_heu[(int)j]);
            if (frame == null)
            {
                j = j + 1;
                continue;
            }
            try
            {
            switch (e)
            {
                case 0:
                {
                    
                    short sx = table.shortArray_hes[(int)j];
                    short sy = table.shortArray_het[(int)j];
                    int adj = 0;
                    if (f < 4 && 0 < f)
                    {
                        adj = GameCanvas.transY;
                    }
                    
                    a.DrawImageClipScaledAlt(image, frame.x0, frame.y0, frame.w, frame.h, 0, sx + c, (d + sy) - adj, 0, g);
                    break;
                }
                case 1:
                {
                    
                    short sy = table.shortArray_het[(int)j];
                    int adj = 0;
                    if (f < 4 && 0 < f)
                    {
                        adj = GameCanvas.transY;
                    }
                    
                    a.DrawImageClipScaledAlt(image, frame.x0, frame.y0, frame.w, frame.h, 2, c - table.shortArray_hes[(int)j], (d + sy) - adj, GraphicsAnchors.anchorTopRight, g);
                    break;
                }
                case 2:
                {
                    
                    short sy = table.shortArray_het[(int)j];
                    int adj = 0;
                    if (f < 4 && 0 < f)
                    {
                        adj = GameCanvas.transY;
                    }
                    
                    a.DrawImageClipScaledAlt(image, frame.x0, frame.y0, frame.w, frame.h, 7, c - table.shortArray_hes[(int)j], (d + sy) - adj, GraphicsAnchors.anchorCenter, g);
                    break;
                }
                case -1:
                {
                    short sx = table.shortArray_hes[(int)j];
                    short sy = table.shortArray_het[(int)j];
                    a.DrawImageClipScaledAlt(image, frame.x0, frame.y0, frame.w, frame.h, 0, sx + c, sy + d, 0, g);
                    break;
                }
                default:
                    break;
            }
            }
            catch (Exception)
            {
            }
            j = j + 1;
        }
}

// RVA: 0x375AB0 Offset: 0x3746B0 VA: 0x10375AB0
public short[] GetPartRect(int a) {
    if (shortArrayArray_gxw != null && shortArrayArray_gxw.Length > 0)
    {
        int idx = (a >= 0 && a < shortArrayArray_gxw.Length) ? a : 0;
        if (shortArrayArray_gxw[idx] != null)
        {
            return shortArrayArray_gxw[idx];
        }
    }
    return new short[1];
}

// RVA: 0x377F80 Offset: 0x376B80 VA: 0x10377F80
public void ReadFrame(myReader a, sbyte b) {
    try
    {
        sbyte frameCount = (sbyte)a.ReadByteAlt();
        frames = new ImageInfo[frameCount];
        for (uint fi = 0; (int)fi < frameCount; fi = fi + 1)
        {
            frames[(int)fi] = new ImageInfo();
            frames[(int)fi].ID = (sbyte)a.ReadByteAlt();
            if (b == 1)
            {
                frames[(int)fi].x0 = a.ReadByteAlt();
                frames[(int)fi].y0 = a.ReadByteAlt();
            }
            else
            {
                frames[(int)fi].x0 = a.ReadShort();
                frames[(int)fi].y0 = a.ReadShort();
            }
            frames[(int)fi].w = a.ReadByteAlt();
            frames[(int)fi].h = a.ReadByteAlt();
        }
        short tableCount = a.ReadShort();
        parts = new FrameTable[tableCount];
        int minX = 0;
        int minY = 0;
        int maxX = 0;
        int maxY = 0;
    for (uint pi = 0; (int)pi < parts.Length; pi = pi + 1)
    {
        parts[(int)pi] = new FrameTable();
        sbyte n = (sbyte)a.ReadByteAlt();
        parts[(int)pi].shortArray_hes = new short[n];
        parts[(int)pi].shortArray_het = new short[n];
        parts[(int)pi].sbyteArray_heu = new sbyte[n];
        for (uint j = 0; (int)j < n; j = j + 1)
        {
            parts[(int)pi].shortArray_hes[(int)j] = a.ReadShort();
            parts[(int)pi].shortArray_het[(int)j] = a.ReadShort();
            parts[(int)pi].sbyteArray_heu[(int)j] = (sbyte)a.ReadByteAlt();
            if (pi == 0)
            {
                if (parts[0].shortArray_hes[(int)j] < minX)
                {
                    minX = parts[0].shortArray_hes[(int)j];
                }
                if (parts[0].shortArray_het[(int)j] < minY)
                {
                    minY = parts[0].shortArray_het[(int)j];
                }
                if (maxX < parts[0].shortArray_hes[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].w)
                {
                    maxX = parts[0].shortArray_hes[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].w;
                }
                if (maxY < parts[0].shortArray_het[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].h)
                {
                    maxY = parts[0].shortArray_het[(int)j] + frames[parts[0].sbyteArray_heu[(int)j]].h;
                }
                width = maxX - minX;
                height = maxY - minY;
            }
        }
    }
    short gxvCount = a.ReadShort();
    shortArray_gxv = new short[gxvCount];
    for (uint gi = 0; (int)gi < shortArray_gxv.Length; gi = gi + 1)
    {
        shortArray_gxv[(int)gi] = a.ReadShort();
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x3759F0 Offset: 0x3745F0 VA: 0x103759F0
public SpriteData() {
}
}


