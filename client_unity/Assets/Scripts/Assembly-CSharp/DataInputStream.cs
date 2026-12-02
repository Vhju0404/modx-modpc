// PacketReader — MOD X - H TEAM (ModX_Game).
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


public class DataInputStream
{
// Fields
public myReader r; // 0x8

// Methods

// RVA: 0x372BC0 Offset: 0x3717C0 VA: 0x10372BC0
public int ReadInt() {
    return r.ReadByteAlt();
}

// RVA: 0x372B60 Offset: 0x371760 VA: 0x10372B60
public short ReadShort() {
    return r.ReadShort();
}

public short readShort() {
    return ReadShort();
}

// RVA: 0x372BF0 Offset: 0x3717F0 VA: 0x10372BF0
public void ReadBytes(ref sbyte[] a) {
    r.ReadBytes(ref a);
}

// RVA: 0x372C50 Offset: 0x371850 VA: 0x10372C50
public string ReadString() {
    return r.ReadStringAlt();
}

// RVA: 0x372920 Offset: 0x371520 VA: 0x10372920
public DataInputStream(sbyte[] a) {
  r = new myReader(a);
  return;
}

// RVA: 0x372D40 Offset: 0x371940 VA: 0x10372D40
public int readInt() {
    return r.readInt();
}

// RVA: 0x372820 Offset: 0x371420 VA: 0x10372820
public DataInputStream(string a) {
    TextAsset textAsset = (TextAsset)Resources.Load(a, typeof(TextAsset));
    r = new myReader(ByteConverter.ToSBytes(textAsset.bytes));
}

// RVA: 0x372B90 Offset: 0x371790 VA: 0x10372B90
public int read() {
    return r.ReadInt();
}

// RVA: 0x372D10 Offset: 0x371910 VA: 0x10372D10
public bool ReadBool() {
    return r.readBool();
}

// RVA: 0x372990 Offset: 0x371590 VA: 0x10372990
private static DataInputStream Parse(string a) {
    try
    {
        return new DataInputStream(a);
    }
    catch (Exception)
    {
        return null;
    }
}

// RVA: 0x372BC0 Offset: 0x3717C0 VA: 0x10372BC0
public int ReadInt3() {
    return r.ReadByteAlt();
}

// RVA: 0x372980 Offset: 0x371580 VA: 0x10372980
public static DataInputStream Create(string a) {
    return Parse(a);
}

// RVA: 0x372CE0 Offset: 0x3718E0 VA: 0x10372CE0
public long ReadLong() {
    return r.ReadLong();
}

// RVA: 0x372C20 Offset: 0x371820 VA: 0x10372C20
public void close() {
    r.Close();
}

// RVA: 0x372C80 Offset: 0x371880 VA: 0x10372C80
public sbyte ReadSByte() {
    return r.ReadByte();
}

public sbyte readByte() {
    return ReadSByte();
}

// RVA: 0x372CB0 Offset: 0x3718B0 VA: 0x10372CB0
public float ReadFloat() {
    return r.ReadFloat();
}
}


