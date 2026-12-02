// EffectBase — MOD X - H TEAM (ModX_Game).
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


public abstract class Effect2
{
// Fields
public static MyVector vEffect3 = new MyVector(); // 0x0
public static MyVector vEffect2 = new MyVector(); // 0x4
public static MyVector vRemoveEffect2 = new MyVector(); // 0x8
public static MyVector vEffect2Outside = new MyVector(); // 0xC
public static MyVector vAnimateEffect = new MyVector(); // 0x10
public static MyVector vEffectFeet = new MyVector(); // 0x14

// Methods

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 4
public virtual void update() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 5
public virtual void paint(mGraphics a) {
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
protected Effect2() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x3757C0 Offset: 0x3743C0 VA: 0x103757C0
static Effect2() { }
}


