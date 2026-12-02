// ByteConverter — MOD X - H TEAM (ModX_Game).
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


public class ByteConverter
{
// Methods

// RVA: 0x17F190 Offset: 0x17DD90 VA: 0x1017F190
public static sbyte[] ToSBytes(byte[] a) {
    if (a == null) return null;
    sbyte[] result = new sbyte[a.Length];
    for (int i = 0; i < result.Length; i++)
    {
        result[i] = (sbyte)a[i];
    }
    return result;
}

// RVA: 0x17F200 Offset: 0x17DE00 VA: 0x1017F200
public static byte[] ToBytes(sbyte[] a) {
    if (a == null) return null;
    byte[] result = new byte[a.Length];
    for (int i = 0; i < result.Length; i++)
    {
        result[i] = (byte)a[i];
    }
    return result;
}
}


