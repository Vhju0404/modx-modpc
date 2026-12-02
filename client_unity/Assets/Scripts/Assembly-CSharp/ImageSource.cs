// ImageSource — MOD X - H TEAM (ModX_Game).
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


public class ImageSource
{
// Fields
public sbyte version; // 0x8
public string id; // 0xC
public static MyVector vSource = new MyVector(); // 0x0
public static MyVector vRms = new MyVector(); // 0x4

// Methods

// RVA: 0x3C8220 Offset: 0x3C6E20 VA: 0x103C8220
public ImageSource(string ID, sbyte version_arg) {
  id = ID;
  version = version_arg;
  return;
}

// RVA: 0x3C8250 Offset: 0x3C6E50 VA: 0x103C8250
public static void checkRMS() {
    MyVector vec = new MyVector();
    // IL2CPP (VA 0x103C8250, batch 7 + batch 11 F1): Exception catch (filter 0x103C84F6) that
    // builds a Concat log -> println (no-op in the MOD) and falls through to the same
    // getImgByName(vec) tail as the normal path — the binary ALWAYS calls getImgByName(vec)
    // at the end, even with a successfully loaded (empty) vec; src only called it on the null path.
    try
    {
        sbyte[] data = StorageUtil.ReadSBytes("ImageSource");
        if (data == null)
        {
            ((Service)(object)Service.GetInstance()).getImgByName(vec);
            return;
        }
        vRms = new MyVector();
        DataInputStream reader = new DataInputStream(data);
        short count = reader.ReadShort();
        string[] names = new string[count];
        sbyte[] vers = new sbyte[count];
        for (int i = 0; i < count; i++)
        {
            names[i] = reader.ReadString();
            vers[i] = reader.ReadSByte();
            vRms.Add(new ImageSource(names[i], vers[i]));
        }
        reader.close();
    }
    catch (Exception ex)
    {
        ex.StackTrace.ToString();
    }
    Res.outz("vS size= " + vSource.Size() + " vRMS size= " + vRms.Size());
    ((Service)(object)Service.GetInstance()).getImgByName(vec);
}

// RVA: 0x3C8690 Offset: 0x3C7290 VA: 0x103C8690
public static void saveRMS() {
    // IL2CPP (VA 0x103C8690, batch 7): Exception catch (filter 0x103C88CB): catch is ex.StackTrace.ToString(); (results discarded, no println)
    DataOutputStream writer = new DataOutputStream();
    try
    {
        writer.WriteShort((short)vSource.Size());
        for (int i = 0; i < vSource.Size(); i++)
        {
            ImageSource src = (ImageSource)vSource.Get(i);
            writer.WriteString(src.id);
            writer.WriteInt((char)((ImageSource)vSource.Get(i)).version);
        }
        StorageUtil.WriteSBytes("ImageSource", writer.ToBytes());
        writer.close();
    }
    catch (Exception ex)
    {
        ex.StackTrace.ToString();
    }
}

// RVA: 0x3C8190 Offset: 0x3C6D90 VA: 0x103C8190
static ImageSource() { }
}


