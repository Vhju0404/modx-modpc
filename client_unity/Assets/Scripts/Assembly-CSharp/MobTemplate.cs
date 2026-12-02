// SkillInfo — MOD X - H TEAM (ModX_Game).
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


public class MobTemplate
{
// Fields
public int mobTemplateId; // 0x8
public sbyte rangeMove; // 0xC
public sbyte speed; // 0xD
public sbyte element; // 0xE
public long hp; // 0x10
public string name; // 0x18
public SpriteData data; // 0x1C
public sbyte dartType; // 0x20
public BoolHolder flag; // 0x24
public Dictionary<int, Dictionary<int, BoolHolder>> levelFlags; // 0x28

// Methods

// RVA: 0x2028C0 Offset: 0x2014C0 VA: 0x102028C0
public MobTemplate() {
    flag = new BoolHolder(true);
    levelFlags = new Dictionary<int, Dictionary<int, BoolHolder>>();
}
}


