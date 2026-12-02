// Class330TemplateRecord — MOD X - H TEAM (ModX_Game).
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


public class TaskOrder
{
// Fields
public int taskId; // 0x8
public int count; // 0xC
public short maxCount; // 0x10
public string name; // 0x14
public string description; // 0x18
public int killId; // 0x1C
public int mapId; // 0x20

// Methods

// RVA: 0x346140 Offset: 0x344D40 VA: 0x10346140
public TaskOrder(sbyte a, short b, short c, string d, string e, sbyte f, sbyte g) {
  count = (int)b;
  maxCount = c;
  taskId = (int)a;
  name = d;
  description = e;
  killId = (int)f;
  mapId = (int)g;
  return;
}
}


