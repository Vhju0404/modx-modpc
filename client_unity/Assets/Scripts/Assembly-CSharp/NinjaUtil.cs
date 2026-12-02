// MessageUtil — MOD X - H TEAM (ModX_Game).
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
using Random = System.Random;


public static class NinjaUtil
{
// Methods

// RVA: 0x213F50 Offset: 0x212B50 VA: 0x10213F50
public static string FormatMoney(long a) {
    if (a < 1000) {
        if (a > -10000 && a < 10000) {
            return a.ToString();
        }
        return a.ToString("N0");
    }
    string suffix;
    long q;
    long frac;
    string text;
    if (a < 1000000) {
        suffix = "K";
        frac = (a - a / 100000 * 100000) / 100000;
        q = a / 1000;
        text = string.Concat(q.ToString(), string.Empty);
    }
    else if (a < 1000000000) {
        suffix = "Tr";
        frac = (a - a / 1000000 * 1000000) / 100000;
        q = a / 1000000;
        text = string.Concat(q.ToString(), string.Empty);
    }
    else {
        suffix = "Tỉ";
        frac = (a - a / 1000000000 * 1000000000) / 100000000;
        q = a / 1000000000;
        text = string.Concat(q.ToString(), string.Empty);
    }
    if (frac < 1) {
        return string.Concat(text, suffix);
    }
    return string.Concat(text, ",", frac.ToString(), suffix);
}

// RVA: 0x213820 Offset: 0x212420 VA: 0x10213820
public static string ConcatText(string a, string b, string c) {
    if (a == null || string.IsNullOrEmpty(b)) return a;
    return a.Replace(b, c);
}

// RVA: 0x213550 Offset: 0x212150 VA: 0x10213550
public static int randomNumber(int a) {
    if (a <= 0) return 0;
    MyRandom gr = new MyRandom();
    gr.r = new Random();
    return gr.r.Next(a);
}

// RVA: 0x214300 Offset: 0x212F00 VA: 0x10214300
public static string FormatValue(int a) {
    int local_8;
    int local_c;
    int var1;
    string var2;
    string var3;
    string var4;
  var1 = a;
  a = 0;
  if (0x3c < (int)var1) {
    a = var1 / 0x3c;
  }
  local_8 = 0;
  if (0x3c < a) {
    local_8 = a / 0x3c;
    a = a % 0x3c;
  }
  local_c = 0;
  if (0x18 < local_8) {
    local_c = local_8 / 0x18;
    local_8 = local_8 % 0x18;
  }
  var3 = string.Empty;
  if (local_c == 0) {
    if (local_8 == 0) {
      if (a == 0) {
        a = 1;
      }
      var2 = a.ToString();
      var3 = string.Concat(var3, var2);
      var2 = "ph";
      return string.Concat(var3, var2);
    }
    var2 = local_8.ToString();
    var3 = string.Concat(var3, var2);
    var2 = "h";
    var3 = string.Concat(var3, var2);
    var2 = a.ToString();
    var4 = "'";
    return string.Concat(var3, var2, var4);
  }
  var2 = local_c.ToString();
  var3 = string.Concat(var3, var2);
  var2 = "d";
  var3 = string.Concat(var3, var2);
  var2 = local_8.ToString();
  var4 = "h";
  return string.Concat(var3, var2, var4);
}

// RVA: 0x213C10 Offset: 0x212810 VA: 0x10213C10
public static string FormatInt(int a) {
    int local_10;
    int local_8;
    int local_c;
    string var1;
    string var2;
    string var3;
  local_8 = 0;
  if (0x3c < a) {
    local_8 = a / 0x3c;
    a = a % 0x3c;
  }
  local_c = 0;
  if (0x3c < local_8) {
    local_c = local_8 / 0x3c;
    local_8 = local_8 % 0x3c;
  }
  local_10 = 0;
  if (0x18 < local_c) {
    local_10 = local_c / 0x18;
    local_c = local_c % 0x18;
  }
  var3 = string.Empty;
  if (0 < local_10) {
    var1 = local_10.ToString();
    var3 = string.Concat(var3, var1);
    var1 = "d";
    var3 = string.Concat(var3, var1);
    var1 = local_c.ToString();
    var2 = "h";
    return string.Concat(var3, var1, var2);
  }
  if (0 < local_c) {
    var1 = local_c.ToString();
    var3 = string.Concat(var3, var1);
    var1 = "h";
    var3 = string.Concat(var3, var1);
    var1 = local_8.ToString();
    var2 = "'";
    return string.Concat(var3, var1, var2);
  }
  if (local_8 < 10) {
    var1 = "0";
    var2 = local_8.ToString();
    var3 = string.Concat(var3, var1, var2);
  }
  else {
    var1 = local_8.ToString();
    var3 = string.Concat(var3, var1);
  }
  var1 = ":";
  var3 = string.Concat(var3, var1);
  if (a < 10) {
    var1 = "0";
    var2 = a.ToString();
    return string.Concat(var3, var1, var2);
  }
  var1 = a.ToString();
  return string.Concat(var3, var1);
}

// RVA: 0x213700 Offset: 0x212300 VA: 0x10213700
public static sbyte[] SerializeReader(myReader a) {
    try {
    int len = a.ReadInt();
    sbyte[] arr = new sbyte[len];
    a.ReadBytes(ref arr);
    return arr;
    } catch (Exception) {
        mSystem.println("LOI DOC readByteArray dos  NINJAUTIL");
        return null;
    }
}

// RVA: 0x213840 Offset: 0x212440 VA: 0x10213840
public static string getDate(int a) {
    DateTime dt = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Add(new TimeSpan((long)a * 1000 * 10000)).ToUniversalTime();
    _ = dt.Minute;
    return string.Concat(new string[] { dt.Day.ToString(), "/", dt.Month.ToString(), "/", dt.Year.ToString(), " ", dt.Hour.ToString(), "h" });
}

// RVA: 0x213ED0 Offset: 0x212AD0 VA: 0x10213ED0
public static string getDate2(long a) {
    if (a > -10000 && a < 10000) {
        return a.ToString();
    }
    return a.ToString("N0");
}

// RVA: 0x213AC0 Offset: 0x2126C0 VA: 0x10213AC0
public static string getMoneys(long a) {
    DateTime dt = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Add(new TimeSpan((a + 25200000) * 10000)).ToUniversalTime();
    return string.Concat(dt.Hour.ToString(), "h", dt.Minute.ToString(), "m");
}

// RVA: 0x213600 Offset: 0x212200 VA: 0x10213600
public static sbyte[] SerializeMessage(Message a) {
    try {
    myReader reader = a.reader();
    int len = reader.ReadInt();
    if (len < 2) {
        return null;
    }
    sbyte[] arr = new sbyte[len];
    reader.ReadBytes(ref arr);
    return arr;
    } catch (Exception) {
    return null;
    }
}
}


