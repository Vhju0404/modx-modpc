// ImageCache — MOD X - H TEAM (ModX_Game).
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


public class ImgByName
{
// Fields
public static MyHashTable hashImagePath = new MyHashTable(); // 0x0

// Methods

// RVA: 0x3CE600 Offset: 0x3CD200 VA: 0x103CE600
public static void SetImage(string a, Image b, sbyte c) {
    ImageCacheEntry rec = (ImageCacheEntry)hashImagePath.get(string.Concat(string.Empty, a));
    if (rec != null)
    {
        rec.kind = c;
        rec.image = b;
    }
}

// RVA: 0x3CE5A0 Offset: 0x3CD1A0 VA: 0x103CE5A0
static ImgByName() { }

// RVA: 0x3CE6D0 Offset: 0x3CD2D0 VA: 0x103CE6D0
public static ImageCacheEntry getImagePath(string a, MyHashTable b) {
    if (b == null) return null;
    ImageCacheEntry rec = (ImageCacheEntry)b.get(string.Concat(string.Empty, a));
    if (rec == null)
    {
        rec = new ImageCacheEntry();
        b.Put(string.Concat(string.Empty, a), rec);
        if (Socks5Session.stringQueue_nbj != null)
        {
            Socks5Session.stringQueue_nbj.Enqueue(a);
        }
    }
    return rec;
}

// RVA: 0x3CE7F0 Offset: 0x3CD3F0 VA: 0x103CE7F0
public static void Load(string a, sbyte b, sbyte[] c) {
    string var1 = null;
    string var2;
    sbyte[] bytes;
    DataOutputStream num3;
    int var4 = 0;
  try {
  var1 = mGraphics.zoomLevel.ToString();
  var2 = "ImgByName_";
  var1 = string.Concat(var1, var2, a);
  num3 = new DataOutputStream(c.Length + 1);
  num3.WriteInt(b);
  var4 = 0;
  while (var4 < c.Length) {
    num3.WriteInt(c[var4]);
    var4 = var4 + 1;
  }
  bytes = num3.ToBytes();
  StorageUtil.WriteSBytes(var1, bytes);
  num3.close();
  } catch (Exception ex) {
      UnityEngine.Debug.LogError(string.Concat(new object[] {
          var4.ToString(),
          ">>Errr save rms: ",
          var1,
          "  ",
          ex.ToString()}));
  }
}
}


