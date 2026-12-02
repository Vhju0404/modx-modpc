// Class242TimedRecord — MOD X - H TEAM (ModX_Game).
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


public class ImageCacheEntry
{
// Fields
public Image image; // 0x8
public long expireTime; // 0x10
public int width; // 0x18
public int height; // 0x1C
public long lastAccessTime; // 0x20
public sbyte kind; // 0x28
public long createTime; // 0x30

// Methods

// RVA: 0x1F4780 Offset: 0x1F3380 VA: 0x101F4780
public ImageCacheEntry() {
    expireTime = -1L;
    kind = 1;
    createTime = mSystem.CurrentTimeMillis();
}
}


