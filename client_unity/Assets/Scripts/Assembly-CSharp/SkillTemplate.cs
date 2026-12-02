// SkillTemplate — MOD X - H TEAM (ModX_Game).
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


public class SkillTemplate
{
// Fields
public sbyte type; // 0x8
public int classId; // 0xC
public string name; // 0x10
public int maxPoint; // 0x14
public int manaUseType; // 0x18
public int skillKind; // 0x1C
public int iconId; // 0x20
public string[] descriptions; // 0x24
public Skill[] skills; // 0x28
public string damInfo; // 0x2C
public BoolHolder icon_ner; // 0x30
public BoolHolder icon_nes; // 0x34
public BoolHolder icon_net; // 0x38

// Methods

// RVA: 0x2A2A90 Offset: 0x2A1690 VA: 0x102A2A90
public bool isBuffToPlayer() {
  return skillKind == 3;
}

// RVA: 0x2A2AA0 Offset: 0x2A16A0 VA: 0x102A2AA0
public bool isUseAlone() {
  return skillKind == 1;
}

// RVA: 0x2A2A80 Offset: 0x2A1680 VA: 0x102A2A80
public bool isAttackSkill() {
  return skillKind == 2;
}

// RVA: 0x2A29E0 Offset: 0x2A15E0 VA: 0x102A29E0
public SkillTemplate() {
    // IL2CPP (VA 0x102A29E0, batch 11 F11): binary constructs BoolHolder() x3 (class 0x10ab79dc,
    // ctor 0x10174350); src's `new SoundMn()` x3 into BoolHolder fields did not compile.
    icon_ner = new BoolHolder();
    icon_nes = new BoolHolder();
    icon_net = new BoolHolder();
    return;
}

// RVA: 0x2A2AB0 Offset: 0x2A16B0 VA: 0x102A2AB0
public bool isSkillSpec() {
  return skillKind == 4;
}
}


