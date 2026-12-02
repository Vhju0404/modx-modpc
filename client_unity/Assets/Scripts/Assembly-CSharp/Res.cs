// MathUtil — MOD X - H TEAM (ModX_Game).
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


public class Res
{
// Fields
private static short[] sinTable_mud = new short[] { (short)0, (short)18, (short)36, (short)54, (short)71, (short)89, (short)107, (short)125, (short)143, (short)160, (short)178, (short)195, (short)213, (short)230, (short)248, (short)265, (short)282, (short)299, (short)316, (short)333, (short)350, (short)367, (short)384, (short)400, (short)416, (short)433, (short)449, (short)465, (short)481, (short)496, (short)512, (short)527, (short)543, (short)558, (short)573, (short)587, (short)602, (short)616, (short)630, (short)644, (short)658, (short)672, (short)685, (short)698, (short)711, (short)724, (short)737, (short)749, (short)761, (short)773, (short)784, (short)796, (short)807, (short)818, (short)828, (short)839, (short)849, (short)859, (short)868, (short)878, (short)887, (short)896, (short)904, (short)912, (short)920, (short)928, (short)935, (short)943, (short)949, (short)956, (short)962, (short)968, (short)974, (short)979, (short)984, (short)989, (short)994, (short)998, (short)1002, (short)1005, (short)1008, (short)1011, (short)1014, (short)1016, (short)1018, (short)1020, (short)1022, (short)1023, (short)1023, (short)1024, (short)1024 }; // 0x0
private static short[] cosTable_mue; // 0x4
private static int[] intArray_muf; // 0x8
public static string[] words_mug = new string[] { "<color=#ff0000ff>[  LOG_CAT  ]</color>", "<color=#ff0000ff>[LOG_SESSION]</color>", "<color=#ffff00ff>[LOG_SESSION]</color>", "<color=#ff0000ff>[LOG_MOBILE ]</color>", string.Empty }; // 0xC
public static MyVector debug = new MyVector(); // 0x10
public static MyRandom r = new MyRandom(); // 0x14

// Methods

// RVA: 0x25CC10 Offset: 0x25B810 VA: 0x1025CC10
public static int sin(int a) {
    if (intArray_muf == null) InitTables();
    int i = 0;
    while (a > intArray_muf[i])
    {
        i++;
        if (0x5a < i)
        {
            return 0;
        }
    }
    return i;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void Log(string a) { }
public static void outz(string a) { }
public static void err(string a) { }

// RVA: 0x25C950 Offset: 0x25B550 VA: 0x1025C950
public static int cos(int a) {
    int i = a % 0x168;
    if (i < 0)
    {
        i += 0x168;
    }
    if (i >= 0)
    {
        if (i < 0x5a)
        {
            return sinTable_mud[i];
        }
        if (i < 0xb4)
        {
            return sinTable_mud[0xb4 - i];
        }
        if (i < 0x10e)
        {
            return -sinTable_mud[i - 0xb4];
        }
    }
    return -sinTable_mud[0x168 - i];
}

// RVA: 0x160AC0 Offset: 0x15F6C0 VA: 0x10160AC0
public static int tan(int a) {
  if (a < 1) {
    a = -a;
  }
  return a;
}

// RVA: 0x25CE50 Offset: 0x25BA50 VA: 0x1025CE50
public static int atan(int a) {
    // IL2CPP (VA 0x1025CE50): return Res.r.nextInt(a); r==null -> THROW NRE.
    // The intArray_muf loop was sin's body, copied by the decompiler — the
    // binary method at this VA is a random helper (all 14 call sites in
    // Char.boxSort / Char.searchItem / Effect_End.* use it for randomness,
    // e.g. `Res.atan(2) == 0` as a coin flip, `Res.atan(10)` as a tick).
    MyRandom r = Res.r;
    return r.nextInt(a);
}

// RVA: 0x25C790 Offset: 0x25B390 VA: 0x1025C790
public static void InitTables() {
    cosTable_mue = new short[0x5b];
    intArray_muf = new int[0x5b];
    for (int i = 0; i <= 0x5a; i++) {
        cosTable_mue[i] = sinTable_mud[0x5a - i];
        if (cosTable_mue[i] == 0) intArray_muf[i] = 0x7fffffff;
        else intArray_muf[i] = (sinTable_mud[i] << 10) / cosTable_mue[i];
    }
}

// RVA: 0x25C580 Offset: 0x25B180 VA: 0x1025C580
static Res() { }

// RVA: 0x25D050 Offset: 0x25BC50 VA: 0x1025D050
public static int angle(int a, int b) {
  // IL2CPP (VA 0x1025D050): return Res.sqrt(a * a + b * b). No binary method
  // implements the atan-branch body (no angle-shaped caller of atan exists
  // anywhere; the intArray loop has no callers). The name is the metadata's;
  // the body is the binary's.
  return Res.sqrt(a * a + b * b);
}

// RVA: 0x25CDA0 Offset: 0x25B9A0 VA: 0x1025CDA0
public static int fixangle(int a) {
    int num = a % 0x168;
    if (num < 0) num += 0x168;
    return num;
}

// RVA: 0x25CDD0 Offset: 0x25B9D0 VA: 0x1025CDD0
public static string changeString(string a) {
  return a;
}

// RVA: 0x25D0F0 Offset: 0x25BCF0 VA: 0x1025D0F0
public static bool RangesOverlap(int a, int b, int c, int d, int e, int f) {
    return a <= e && e <= a + c && b <= f && f <= b + d;
}

// RVA: 0x25CFE0 Offset: 0x25BBE0 VA: 0x1025CFE0
public static int distance(int a, int b, int c, int d) {
  return Res.sqrt((a - c) * (a - c) + (b - d) * (b - d));
}

// RVA: 0x25CF70 Offset: 0x25BB70 VA: 0x1025CF70
public static int randomExceptZero(int a) {
    if (a == 0 || a == 1 || a == -1) return 0;
    while (true)
    {
        int r_arg = r.NextInt();
        if (r_arg % a != 0)
        {
            return r_arg % a;
        }
    }
}

// RVA: 0x25D470 Offset: 0x25C070 VA: 0x1025D470
public static string FormatLong(long a) {
    // IL2CPP (VA 0x1025D470): headStr via Int64.ToString()+Concat(string,string) (0x106E8B70+0x105DB920), NOT box+Concat(object,object); frac tail Concat4.
    if (a < 0 || a < 10000)
    {
        return string.Concat(a.ToString(), string.Empty);
    }
    if (a < 1000000)
    {
        string suffix = "k";
        long frac = (a % 1000) / 10;
        long head = a / 1000;
        string headStr = string.Concat(head.ToString(), string.Empty);
        if (frac < 1)
        {
            return headStr + suffix;
        }
        if (frac < 10)
        {
            return headStr + ",0" + frac.ToString() + suffix;
        }
        if (frac % 10 == 0)
        {
            frac /= 10;
        }
        return headStr + "," + frac.ToString() + suffix;
    }
    else if (a < 1000000000)
    {
        string suffix = mResources.million;
        long frac = (a % 1000000) / 10000;
        long head = a / 1000000;
        string headStr = string.Concat(head.ToString(), string.Empty);
        if (frac < 1)
        {
            return headStr + suffix;
        }
        if (frac < 10)
        {
            return headStr + ",0" + frac.ToString() + suffix;
        }
        if (frac % 10 == 0)
        {
            frac /= 10;
        }
        return headStr + "," + frac.ToString() + suffix;
    }
    else
    {
        string suffix = mResources.billion;
        long frac = (a % 1000000000) / 10000000;
        long head = a / 1000000000;
        string headStr = string.Concat(head.ToString(), string.Empty);
        if (frac < 1)
        {
            return headStr + suffix;
        }
        if (frac < 10)
        {
            return headStr + ",0" + frac.ToString() + suffix;
        }
        if (frac % 10 == 0)
        {
            frac /= 10;
        }
        return headStr + "," + frac.ToString() + suffix;
    }
}

// RVA: 0x213820 Offset: 0x212420 VA: 0x10213820
public static string replace(string a, string b, string c) {
    if (a == null || string.IsNullOrEmpty(b)) return a;
    return a.Replace(b, c);
}

// RVA: 0x25D0A0 Offset: 0x25BCA0 VA: 0x1025D0A0
public static int sqrt(int a) {
  if (0 < a) {
    long num3 = ((long)a + 1L) / 2L;
    long num1;
    long num2;
    do {
      if (num3 <= 0) break;
      num1 = num3 / 2L + (long)a / (num3 * 2L);
      num2 = num3 - num1;
      if (num2 < 0) num2 = -num2;
      num3 = num1;
    } while (1 < num2);
    return (int)num3;
  }
  return 0;
}

// RVA: 0x25CDE0 Offset: 0x25B9E0 VA: 0x1025CDE0
public static int random_Am(int a, int b) {
  if (a != b) {
    MyRandom r = Res.r;
    return r.nextInt(b - a) + a;
  }
  return a;
}

// RVA: 0x25D120 Offset: 0x25BD20 VA: 0x1025D120
public static string[] SplitString(string a, string b, int c) {
    if (c < 0) c = 0;
    if (a == null)
    {
        string[] empty = new string[c + 1];
        empty[c] = string.Empty;
        return empty;
    }
    if (string.IsNullOrEmpty(b))
    {
        string[] single = new string[c + 1];
        single[c] = a;
        return single;
    }
    int idx = a.IndexOf(b);
    string[] arr;
    if (idx < 0)
    {
        arr = new string[c + 1];
        idx = a.Length;
    }
    else
    {
        arr = SplitString(a.Substring(idx + b.Length), b, c + 1);
    }
    arr[c] = a.Substring(0, idx);
    return arr;
}

// RVA: 0x25CAB0 Offset: 0x25B6B0 VA: 0x1025CAB0
public static int random_Am_0(int a) {
    if (cosTable_mue == null) InitTables();
    int i = a % 0x168;
    if (i < 0)
    {
        i += 0x168;
    }
    if (i < 0x5a)
    {
        return cosTable_mue[i];
    }
    if (i < 0xb4)
    {
        return -cosTable_mue[0xb4 - i];
    }
    if (i < 0x10e)
    {
        return -cosTable_mue[i - 0xb4];
    }
    return cosTable_mue[0x168 - i];
}

// RVA: 0x25D210 Offset: 0x25BE10 VA: 0x1025D210
public static string formatNumber(long a) {
    // IL2CPP (VA 0x1025D210): headStr via Int64.ToString()+Concat(string,string); tail is Concat4(headStr,",",frac.ToString(),suffix) (0x105DB3F0), NOT Concat(object[]).
    long frac;
    long head;
    string suffix;
    string headStr;
    if (a < 1000000)
    {
        return string.Concat(a.ToString(), string.Empty);
    }
    if (a < 1000000000)
    {
        suffix = mResources.million;
        frac = (a % 1000000) / 100000;
        head = a / 1000000;
        headStr = string.Concat(head.ToString(), string.Empty);
        if (frac < 1)
        {
            return headStr + suffix;
        }
        return string.Concat(headStr, ",", frac.ToString(), suffix);
    }
    suffix = mResources.billion;
    frac = (a % 1000000000) / 100000000;
    head = a / 1000000000;
    headStr = string.Concat(head.ToString(), string.Empty);
    if (frac < 1)
    {
        return headStr + suffix;
    }
    return string.Concat(headStr, ",", frac.ToString(), suffix);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void Print(string a) { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void PrintAlt(string a) {
  return;
}

// RVA: 0x25CC90 Offset: 0x25B890 VA: 0x1025CC90
public static int atan2(int a, int b) {
    if (intArray_muf == null) InitTables();
    if (a == 0)
    {
        return b > 0 ? 0x5a : 0x10e;
    }
    int t = tan((b << 10) / a);
    int idx = 0;
    while (t > intArray_muf[idx])
    {
        idx++;
        if (0x5b <= idx)
        {
            idx = 0;
            break;
        }
    }
    if (b < 0)
    {
        if (-1 < a)
        {
            return 0x168 - idx;
        }
        return idx + 0xb4;
    }
    if (-1 < a)
    {
        return idx;
    }
    return 0xb4 - idx;
}

// RVA: 0x25CEB0 Offset: 0x25BAB0 VA: 0x1025CEB0
public static int randomSigned(int a, int b) {
    int r_arg = r.nextInt(b - a);
    int s = r.nextInt(2);
    if (s != 0)
    {
        return a + r_arg;
    }
    return -(a + r_arg);
}
}


