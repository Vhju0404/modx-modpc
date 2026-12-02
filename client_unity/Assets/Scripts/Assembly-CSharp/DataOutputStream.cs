// PacketWriter — MOD X - H TEAM (ModX_Game).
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


public class DataOutputStream
{
// Fields
public myWriter w; // 0x8

// Methods

// RVA: 0x372E50 Offset: 0x371A50 VA: 0x10372E50
public void WriteShort(short a) {
    w.writeShort(a);
}

// RVA: 0x372F40 Offset: 0x371B40 VA: 0x10372F40
public void WriteSByte(sbyte a) { w.WriteByteValue(a); }

// RVA: 0x372F40 Offset: 0x371B40 VA: 0x10372F40
public void WriteInt(int a) {
    w.WriteByteValue(a);
}

// RVA: 0x372D70 Offset: 0x371970 VA: 0x10372D70
public DataOutputStream() {
  w = new myWriter();
  return;
}

// RVA: 0x372F70 Offset: 0x371B70 VA: 0x10372F70
public void WriteFloat(float a) {
  w.WriteFloat(a);
}

// RVA: 0x372FD0 Offset: 0x371BD0 VA: 0x10372FD0
public void WriteBool(bool a) {
    w.WriteBool(a);
}

// RVA: 0x372DD0 Offset: 0x3719D0 VA: 0x10372DD0
public DataOutputStream(int a) {
  w = new myWriter();
  w = new myWriter(a);
  return;
}

// RVA: 0x372EE0 Offset: 0x371AE0 VA: 0x10372EE0
public void WriteLong(long a) {
  w.WriteLong(a);
}

// RVA: 0x372E80 Offset: 0x371A80 VA: 0x10372E80
public void WriteInt2(int a) {
    w.checkLenght(a);
}

// RVA: 0x372FA0 Offset: 0x371BA0 VA: 0x10372FA0
public void WriteString(string a) {
    w.writeUTF(a);
}

// RVA: 0x372EB0 Offset: 0x371AB0 VA: 0x10372EB0
public void WriteInt3(int a) {
    w.writeByte(a);
}

// RVA: 0x372F10 Offset: 0x371B10 VA: 0x10372F10
public sbyte[] ToBytes() {
    return w.ToByteArray();
}

// RVA: 0x372C20 Offset: 0x371820 VA: 0x10372C20
public void close() {
    w.Method_Close();
}
}


