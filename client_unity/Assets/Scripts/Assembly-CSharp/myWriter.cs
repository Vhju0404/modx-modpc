// DataWriter — MOD X - H TEAM (ModX_Game).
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


public class myWriter
{
// Fields
public sbyte[] buffer; // 0x8
private int posWrite; // 0xC
private int lenght; // 0x10

// Methods

// RVA: 0x2111C0 Offset: 0x20FDC0 VA: 0x102111C0
public void WriteSByte(sbyte a) {
    WriteIntValue(1);
    int pos = posWrite;
    sbyte[] buf = buffer;
    posWrite = pos + 1;
    buf[pos] = (sbyte)a;
}

// RVA: 0x211750 Offset: 0x210350 VA: 0x10211750
public sbyte[] ToByteArray() {
    if (posWrite < 1 || buffer == null) {
        return null;
    }
    sbyte[] num2 = new sbyte[posWrite];
    for (int var3 = 0; var3 < posWrite; var3++) {
        num2[var3] = buffer[var3];
    }
    return num2;
}

// RVA: 0x2111C0 Offset: 0x20FDC0 VA: 0x102111C0
public void WriteByte(sbyte a) {
    WriteIntValue(1);
    int pos = posWrite;
    sbyte[] buf = buffer;
    posWrite = pos + 1;
    buf[pos] = (sbyte)a;
}

// RVA: 0x2111C0 Offset: 0x20FDC0 VA: 0x102111C0
public void WriteByteValue(int a) {
    WriteIntValue(1);
    int pos = posWrite;
    sbyte[] buf = buffer;
    posWrite = pos + 1;
    buf[pos] = (sbyte)a;
}

// RVA: 0x2110E0 Offset: 0x20FCE0 VA: 0x102110E0
public myWriter() {
  buffer = new sbyte[0x800];
  lenght = 0x800;
  return;
}

// RVA: 0x211460 Offset: 0x210060 VA: 0x10211460
public void WriteLong(long a) {
    WriteIntValue(8);
    int shift = 7;
    while (true)
    {
        int pos = posWrite;
        sbyte[] buf = buffer;
        posWrite = pos + 1;
        sbyte value = (sbyte)(a >> (shift * 8));
        shift = shift - 1;
        buf[pos] = value;
        if (shift < 0)
        {
            return;
        }
    }
}

// RVA: 0x211200 Offset: 0x20FE00 VA: 0x10211200
public void writeSByte(sbyte a) {
    WriteIntValue(1);
    int pos = posWrite;
    sbyte[] buf = buffer;
    posWrite = pos + 1;
    buf[pos] = (sbyte)a;
}

// RVA: 0x211520 Offset: 0x210120 VA: 0x10211520
public void WriteFloat(float a) {
    WriteIntValue(4);
    byte[] bytes = BitConverter.GetBytes(a);
    Array.Reverse(bytes);
    int i = 0;
    while (true)
    {
        int pos = posWrite;
        sbyte value = (sbyte)bytes[i];
        sbyte[] buf = buffer;
        posWrite = pos + 1;
        buf[pos] = value;
        i = i + 1;
        if (3 < i)
        {
            return;
        }
    }
}

// RVA: 0x211240 Offset: 0x20FE40 VA: 0x10211240
public void WriteChar(char a) {
    WriteIntValue(2);
    int pos = posWrite;
    sbyte[] buf = buffer;
    posWrite = pos + 1;
    buf[pos] = 0;
    pos = posWrite;
    buf = buffer;
    posWrite = pos + 1;
    buf[pos] = (sbyte)a;
}

// RVA: 0x211400 Offset: 0x210000 VA: 0x10211400
public void writeByte(int a) {
    WriteIntValue(4);
    int shift = 3;
    while (true)
    {
        int pos = posWrite;
        sbyte[] buf = buffer;
        posWrite = pos + 1;
        sbyte value = (sbyte)(a >> (shift * 8));
        shift = shift - 1;
        buf[pos] = value;
        if (shift < 0)
        {
            return;
        }
    }
}

// RVA: 0x211320 Offset: 0x20FF20 VA: 0x10211320
public void writeShort(short a) {
    WriteIntValue(2);
    int shift = 1;
    while (true)
    {
        int pos = posWrite;
        sbyte[] buf = buffer;
        posWrite = pos + 1;
        sbyte value = (sbyte)(a >> (shift * 8));
        shift = shift - 1;
        buf[pos] = value;
        if (shift < 0)
        {
            return;
        }
    }
}

// RVA: 0x2117D0 Offset: 0x2103D0 VA: 0x102117D0
public void WriteIntValue(int a) {
    if (buffer == null) {
        int cap = a > 0x800 ? a : 0x800;
        buffer = new sbyte[cap];
        lenght = cap;
        posWrite = 0;
    }
    if (lenght < posWrite + a) {
        sbyte[] num2 = new sbyte[lenght + 0x400 + a];
        for (int i = 0; i < lenght; i++) {
            num2[i] = buffer[i];
        }
        buffer = num2;
        lenght = lenght + 0x400 + a;
    }
}

// RVA: 0x2115C0 Offset: 0x2101C0 VA: 0x102115C0
public void writeUTF(string a) {
    if (a == null) {
        a = string.Empty;
    }
    Encoding unicode = Encoding.Unicode;
    Encoding utf8 = Encoding.GetEncoding(65001);
    byte[] utf16Bytes = unicode.GetBytes(a);
    byte[] bytes = Encoding.Convert(unicode, utf8, utf16Bytes);
    short length = (short)bytes.Length;
    WriteIntValue(2);
    int shift = 1;
    do
    {
        buffer[posWrite] = (sbyte)(length >> ((shift & 3) << 3));
        posWrite = posWrite + 1;
        shift = shift - 1;
    } while (-1 < shift);
    WriteIntValue(bytes.Length);
    for (int i = 0; i < bytes.Length; i++)
    {
        buffer[posWrite] = (sbyte)bytes[i];
        posWrite = posWrite + 1;
    }
}

// RVA: 0x2114D0 Offset: 0x2100D0 VA: 0x102114D0
public void WriteBool(bool a) {
    WriteIntValue(1);
    int pos = posWrite;
    sbyte[] buf = buffer;
    posWrite = pos + 1;
    buf[pos] = (sbyte)(a ? 1 : 0);
}

// RVA: 0x211140 Offset: 0x20FD40 VA: 0x10211140
public myWriter(int a) {
  if (a < 0) a = 0;
  buffer = new sbyte[a];
  lenght = a;
  return;
}

// RVA: 0x2116D0 Offset: 0x2102D0 VA: 0x102116D0
public void WriteBytesRange(ref sbyte[] a, int b, int c) {
    if (a != null && 0 < c && b >= 0)
    {
        int maxLen = a.Length - b;
        if (c > maxLen) c = maxLen;
        if (c <= 0) return;
        WriteIntValue(c);
        for (int i = 0; i < c; i++)
        {
            buffer[posWrite] = a[b + i];
            posWrite = posWrite + 1;
        }
    }
}

// RVA: 0x2112B0 Offset: 0x20FEB0 VA: 0x102112B0
public void WriteBytes(sbyte[] a) {
    if (a == null) return;
    WriteIntValue(a.Length);
    for (int i = 0; i < a.Length; i++) {
        buffer[posWrite] = a[i];
        posWrite = posWrite + 1;
    }
}

// RVA: 0x2112B0 Offset: 0x20FEB0 VA: 0x102112B0
public void WriteBytesAlt(sbyte[] a) {
    if (a == null) return;
    WriteIntValue(a.Length);
    for (int i = 0; i < a.Length; i++) {
        buffer[posWrite] = a[i];
        posWrite = posWrite + 1;
    }
}

// RVA: 0x210630 Offset: 0x20F230 VA: 0x10210630
public void Method_Close() {
  buffer = null;
}

// RVA: 0x211390 Offset: 0x20FF90 VA: 0x10211390
public void checkLenght(int a) {
    WriteIntValue(2);
    int shift = 1;
    while (true)
    {
        int pos = posWrite;
        sbyte[] buf = buffer;
        posWrite = pos + 1;
        sbyte value = (sbyte)((ushort)a >> (shift * 8));
        shift = shift - 1;
        buf[pos] = value;
        if (shift < 0)
        {
            return;
        }
    }
}
}


