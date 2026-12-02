// SkillRegistry — MOD X - H TEAM (ModX_Game).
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


public static class SkillRegistry
{
// Fields
public static MyHashTable skillList = new MyHashTable(); // 0x0

// Methods

// RVA: 0x2A2820 Offset: 0x2A1420 VA: 0x102A2820
static SkillRegistry() { }

// RVA: 0x2A2880 Offset: 0x2A1480 VA: 0x102A2880
public static void AddSkill(Skill a) {
    SkillRegistry.skillList.Put((uint)(ushort)a.skillId, a);
}

// RVA: 0x2A2910 Offset: 0x2A1510 VA: 0x102A2910
public static Skill GetSkill(short a) {
    return (Skill)SkillRegistry.skillList.get((uint)(ushort)a);
}
}


