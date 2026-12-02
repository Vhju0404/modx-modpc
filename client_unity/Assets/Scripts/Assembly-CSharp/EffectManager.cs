// EffectList — MOD X - H TEAM (ModX_Game).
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


public class EffectManager : MyVector // TypeDefIndex
{
// Fields
public static EffectManager lowEffects = new EffectManager(); // 0x0
public static EffectManager mid_2Effects = new EffectManager(); // 0x4
public static EffectManager midEffects = new EffectManager(); // 0x8
public static EffectManager hiEffects = new EffectManager(); // 0xC

// Methods

// RVA: 0x378E00 Offset: 0x377A00 VA: 0x10378E00
public static void update() {
    EffectManager.hiEffects.Reset();
    EffectManager.lowEffects.Reset();
    EffectManager.midEffects.Reset();
    EffectManager.mid_2Effects.Reset();
    return;
}

// RVA: 0x378EA0 Offset: 0x377AA0 VA: 0x10378EA0
public static void Add(Effect_End a_arg) {
    ((MyVector)EffectManager.hiEffects).Add(a_arg);
    return;
}

// RVA: 0x378FC0 Offset: 0x377BC0 VA: 0x10378FC0
public static void RemoveTop(Effect_End a_arg) {
    ((MyVector)EffectManager.lowEffects).Add(a_arg);
    return;
}

// RVA: 0x378B10 Offset: 0x377710 VA: 0x10378B10
public void removeAll() {
    int iVar1 = Size();
    while (true) {
        Effect_End e;
        do {
            iVar1 = iVar1 - 1;
            if (iVar1 < 0) {
                return;
            }
            e = (Effect_End)Get(iVar1);
        } while (e == null);
        e.update();
        if (e.isRemove) {
            RemoveAt(iVar1);
        }
    }
}

// RVA: 0x378BC0 Offset: 0x3777C0 VA: 0x10378BC0
public static void remove() {
    EffectManager.hiEffects.removeAll();
    EffectManager.mid_2Effects.removeAll();
    EffectManager.midEffects.removeAll();
    EffectManager.lowEffects.removeAll();
    return;
}

// RVA: 0x378F00 Offset: 0x377B00 VA: 0x10378F00
public static void addHiEffect(Effect_End a_arg) {
  ((MyVector)EffectManager.midEffects).Add(a_arg);
  return;
}

// RVA: 0x378F60 Offset: 0x377B60 VA: 0x10378F60
public static void addMidEffects(Effect_End a_arg) {
  ((MyVector)EffectManager.mid_2Effects).Add(a_arg);
  return;
}

// RVA: 0x378B00 Offset: 0x377700 VA: 0x10378B00
public EffectManager() {
    return;
}

// RVA: 0x378D60 Offset: 0x377960 VA: 0x10378D60
public void Reset() {
    int iVar1 = Size();
    while (true) {
        Effect_End e;
        do {
            iVar1 = iVar1 - 1;
            if (iVar1 < 0) {
                return;
            }
            e = (Effect_End)Get(iVar1);
        } while (e == null);
        e.isRemove = true;
        RemoveAt(iVar1);
    }
}

// RVA: 0x378A10 Offset: 0x377610 VA: 0x10378A10
static EffectManager() { }

// RVA: 0x378C60 Offset: 0x377860 VA: 0x10378C60
public void Paint(mGraphics a_arg) {
    int iVar5 = 0;
    int iVar1 = Size();
    if (0 < iVar1) {
        do {
            Effect_End e = (Effect_End)Get(iVar5);
            if (e != null) {
                if (!e.isRemove) {
                    ((Effect_End)Get(iVar5)).Paint(a_arg);
                }
            }
            iVar5 = iVar5 + 1;
            iVar1 = Size();
        } while (iVar5 < iVar1);
    }
    return;
}
}


