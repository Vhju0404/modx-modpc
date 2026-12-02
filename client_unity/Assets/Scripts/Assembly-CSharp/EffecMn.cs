// EffectPainter — MOD X - H TEAM (ModX_Game).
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


public class EffecMn
{
// Fields
public static MyVector vEff = new MyVector(); // 0x0

// Methods

// RVA: 0x3737F0 Offset: 0x3723F0 VA: 0x103737F0
public static void addEff(Effect a) {
  EffecMn.vEff.Add(a);
  return;
}

// RVA: 0x373F60 Offset: 0x372B60 VA: 0x10373F60
public static void paintLayer1(mGraphics a) {
    int i = 0;
    while (true)
    {
        if (EffecMn.vEff.Size() <= i)
        {
            return;
        }
        if (((Effect)EffecMn.vEff.Get(i)).layer == 4)
        {
            ((Effect)EffecMn.vEff.Get(i)).Paint(a);
        }
        i = i + 1;
    }
}

// RVA: 0x373E00 Offset: 0x372A00 VA: 0x10373E00
public static void paintLayer2(mGraphics a) {
    int i = 0;
    while (true)
    {
        if (EffecMn.vEff.Size() <= i)
        {
            return;
        }
        if (((Effect)EffecMn.vEff.Get(i)).layer == 3)
        {
            ((Effect)EffecMn.vEff.Get(i)).Paint(a);
        }
        i = i + 1;
    }
}

// RVA: 0x373B40 Offset: 0x372740 VA: 0x10373B40
public static void paintLayer3(mGraphics a) {
    int i = 0;
    while (true)
    {
        if (EffecMn.vEff.Size() <= i)
        {
            return;
        }
        if (((Effect)EffecMn.vEff.Get(i)).layer == 1)
        {
            ((Effect)EffecMn.vEff.Get(i)).Paint(a);
        }
        i = i + 1;
    }
}

// RVA: 0x373850 Offset: 0x372450 VA: 0x10373850
public static void RemoveEffect(int a) {
    MyVector num1;
    Effect var2;
  var2 = EffecMn.GetEffect(a);
  if (var2 != null) {
    num1 = EffecMn.vEff;
    var2 = EffecMn.GetEffect(a);
    if (num1 == null) {
    }
    num1.addElement(var2);
  }
  return;
}

// RVA: 0x3738E0 Offset: 0x3724E0 VA: 0x103738E0
public static Effect GetEffect(int a) {
    int i = 0;
    while (true)
    {
        if (EffecMn.vEff.Size() <= i)
        {
            return null;
        }
        Effect effect = (Effect)EffecMn.vEff.Get(i);
        if (effect.effId == a)
        {
            return effect;
        }
        i = i + 1;
    }
}

// RVA: 0x373790 Offset: 0x372390 VA: 0x10373790
static EffecMn() { }

public static void bio() {
    int i = 0;
    while (true)
    {
        if (EffecMn.vEff.Size() <= i)
        {
            return;
        }
        Effect effect = (Effect)EffecMn.vEff.Get(i);
        effect.getFrameKhangia();
        i = i + 1;
    }
}

// RVA: 0x373CA0 Offset: 0x3728A0 VA: 0x10373CA0
public static void paintLayer4(mGraphics a) {
    int i = 0;
    while (true)
    {
        if (EffecMn.vEff.Size() <= i)
        {
            return;
        }
        if (((Effect)EffecMn.vEff.Get(i)).layer == 2)
        {
            ((Effect)EffecMn.vEff.Get(i)).Paint(a);
        }
        i = i + 1;
    }
}

// RVA: 0x3739D0 Offset: 0x3725D0 VA: 0x103739D0
public static void PaintAt(mGraphics a, int b, int c, int d) {
    int i = 0;
    while (true)
    {
        if (EffecMn.vEff.Size() <= i)
        {
            return;
        }
        if (((Effect)EffecMn.vEff.Get(i)).layer == -d)
        {
            ((Effect)EffecMn.vEff.Get(i)).PaintAt(a, b, c);
        }
        i = i + 1;
    }
}
}


