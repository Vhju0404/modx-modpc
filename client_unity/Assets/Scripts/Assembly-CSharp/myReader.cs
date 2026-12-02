// DataReader — MOD X - H TEAM (ModX_Game).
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


public class myReader
{
// Fields
public sbyte[] buffer; // 0x8
private int posRead; // 0xC
private int posMark; // 0x10

// Methods

// RVA: 0x210650 Offset: 0x20F250 VA: 0x10210650
public sbyte readSByte() {
    if (buffer != null && posRead < buffer.Length)
    {
        return buffer[posRead++];
    }
    posRead = buffer != null ? buffer.Length : 0;
    throw new Exception(" loi doc sbyte eof ");
}

// RVA: 0x2109C0 Offset: 0x20F5C0 VA: 0x102109C0
public int ReadBytes(ref sbyte[] a) {
    if (a == null)
    {
        return 0;
    }
    int count = 0;
    while (true)
    {
        if (a.Length <= count)
        {
            return count;
        }
        a[count] = readSByte();
        if (buffer.Length < posRead)
        {
            return -1;
        }
        count = count + 1;
    }
}

// RVA: 0x210B50 Offset: 0x20F750 VA: 0x10210B50
public void CopyBytes(ref sbyte[] a, int b, int c) {
    if (a != null)
    {
        int i = 0;
        if (0 < c)
        {
            while (true)
            {
                a[b + i] = readSByte();
                if (posRead <= buffer.Length)
                {
                    i = i + 1;
                    if (i < c)
                    {
                        continue;
                    }
                }
                break;
            }
        }
    }
}

// RVA: 0x2107C0 Offset: 0x20F3C0 VA: 0x102107C0
public int ReadInt() {
    if (buffer == null || posRead + 4 > buffer.Length)
    {
        posRead = buffer != null ? buffer.Length : 0;
        throw new Exception(" loi doc sbyte eof ");
    }
    int num = 0;
    int count = 0;
    while (true)
    {
        num = (num << 8) | (byte)buffer[posRead++];
        count = count + 1;
        if (3 < count)
        {
            return num;
        }
    }
}

// RVA: 0x210710 Offset: 0x20F310 VA: 0x10210710
public short ReadShort() {
    if (buffer == null || posRead + 2 > buffer.Length)
    {
        posRead = buffer != null ? buffer.Length : 0;
        throw new Exception(" loi doc sbyte eof ");
    }
    int num = 0;
    int count = 0;
    while (true)
    {
        num = (num << 8) | (byte)buffer[posRead++];
        count = count + 1;
        if (1 < count)
        {
            return (short)num;
        }
    }
}

// RVA: 0x2108A0 Offset: 0x20F4A0 VA: 0x102108A0
public string ReadString() {
    if (buffer == null || posRead + 2 > buffer.Length)
    {
        posRead = buffer != null ? buffer.Length : 0;
        throw new Exception(" loi doc sbyte eof ");
    }
    int len = ((byte)buffer[posRead++] << 8) | (byte)buffer[posRead++];
    if (posRead + len > buffer.Length)
    {
        posRead = buffer.Length;
        throw new Exception(" loi doc sbyte eof ");
    }
    byte[] bytes = new byte[len];
    for (int i = 0; i < len; i++)
    {
        bytes[i] = (byte)buffer[posRead++];
    }
    return Encoding.UTF8.GetString(bytes);
}

// RVA: 0x2109A0 Offset: 0x20F5A0 VA: 0x102109A0
public float ReadFloat() {
    return BitConverter.ToSingle(BitConverter.GetBytes(ReadInt()), 0);
}

// RVA: 0x2106F0 Offset: 0x20F2F0 VA: 0x102106F0
public void mark(int a) {
  posMark = posRead;
  return;
}

// RVA: 0x2108A0 Offset: 0x20F4A0 VA: 0x102108A0
public string ReadStringAlt() {
    return ReadString();
}

// RVA: 0x2106E0 Offset: 0x20F2E0 VA: 0x102106E0
public sbyte ReadByte() {
    return readSByte();
}

// RVA: 0x210A40 Offset: 0x20F640 VA: 0x10210A40
public void ReadBytesInto(ref sbyte[] a) {
    if (a == null || buffer == null)
    {
        return;
    }
    if (buffer.Length < a.Length + posRead)
    {
        return;
    }
    int i = 0;
    while (true)
    {
        if (a.Length <= i)
        {
            return;
        }
        if (buffer.Length <= posRead)
        {
            posRead = buffer.Length;
            throw new Exception(" loi doc sbyte eof ");
        }
        a[i] = buffer[posRead++];
        i = i + 1;
    }
}

// RVA: 0x210760 Offset: 0x20F360 VA: 0x10210760
public ushort readUnsignedShort() {
    if (buffer == null || posRead + 2 > buffer.Length)
    {
        posRead = buffer != null ? buffer.Length : 0;
        throw new Exception(" loi doc sbyte eof ");
    }
    int num = 0;
    int count = 0;
    while (true)
    {
        num = (num << 8) | (byte)buffer[posRead++];
        count = count + 1;
        if (1 < count)
        {
            return (ushort)num;
        }
    }
}

// RVA: 0x210880 Offset: 0x20F480 VA: 0x10210880
public bool ReadBool() {
    int ch1;
  ch1 = readSByte();
  return '\0' < ch1;
}

// RVA: 0x210810 Offset: 0x20F410 VA: 0x10210810
public long ReadLong() {
    if (buffer == null || posRead + 8 > buffer.Length)
    {
        posRead = buffer != null ? buffer.Length : 0;
        throw new Exception(" loi doc sbyte eof ");
    }
    long num = 0;
    int count = 0;
    while (true)
    {
        num = (num << 8) | (byte)buffer[posRead++];
        count = count + 1;
        if (7 < count)
        {
            return num;
        }
    }
}

// RVA: 0x210B20 Offset: 0x20F720 VA: 0x10210B20
public int readInt() {
    if (buffer == null)
    {
        return 0;
    }
    return buffer.Length - posRead;
}


// RVA: 0x210880 Offset: 0x20F480 VA: 0x10210880
public bool readBool() {
    int ch1;
  ch1 = readSByte();
  return '\0' < ch1;
}

// RVA: 0x210630 Offset: 0x20F230 VA: 0x10210630
public void Close() {
    int uStack00000008;
  buffer = null;
  uStack00000008 = 0;
  return;
}

// RVA: 0x210700 Offset: 0x20F300 VA: 0x10210700
public void close() {
  posRead = posMark;
  return;
}

// RVA: 0x2106E0 Offset: 0x20F2E0 VA: 0x102106E0
public byte ReadByteAlt() {
    return (byte)readSByte();
}

// RVA: 0x1E4660 Offset: 0x1E3260 VA: 0x101E4660
public myReader(sbyte[] a) {
  buffer = a;
  return;
}

// RVA: 0x210B40 Offset: 0x20F740 VA: 0x10210B40
public static byte ToUnsignedByte(sbyte a) {
  return (byte)a;
}
}


