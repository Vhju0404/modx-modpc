// Message — MOD X - H TEAM (ModX_Game).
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


public class Message
{
// Fields
public sbyte command; // 0x8
public myReader dis; // 0xC
public myWriter dos; // 0x10
public object[] @params; // 0x14
public bool flag; // 0x18

// Methods

// RVA: 0x1F36D0 Offset: 0x1F22D0 VA: 0x101F36D0
public Message(int command) {
  this.command = (sbyte)command;
  dos = new myWriter();
  return;
}

// RVA: 0x1F3610 Offset: 0x1F2210 VA: 0x101F3610
public Message(sbyte command) {
  this.command = command;
  dos = new myWriter();
  return;
}

// RVA: 0x1F3670 Offset: 0x1F2270 VA: 0x101F3670
public Message(sbyte command, sbyte[] data) {
  this.command = command;
  // IL2CPP (VA 0x101F3670): NO myWriter here — the binary only allocates the
  // myReader (prologue type-inits myReader only); dos stays null.
  dis = new myReader(data);
  return;
}

// RVA: 0x1F3730 Offset: 0x1F2330 VA: 0x101F3730
public sbyte[] ToByteArray() {
    return dos == null ? null : dos.ToByteArray();
}

// RVA: 0x187BD0 Offset: 0x1867D0 VA: 0x10187BD0
public myReader reader() {
  return dis;
}

// RVA: 0x1F3760 Offset: 0x1F2360 VA: 0x101F3760
public myWriter writer() {
  return dos;
}

// RVA: 0x1F3770 Offset: 0x1F2370 VA: 0x101F3770
public int readInt3Byte() {
    return dis == null ? 0 : dis.ReadInt();
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void cleanup() {
  return;
}
}


