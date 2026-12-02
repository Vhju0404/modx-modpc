// BoolHolder — MOD X - H TEAM (ModX_Game).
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


public class BoolHolder
{
// Fields
public bool value; // 0x8

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public BoolHolder() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x1E4590 Offset: 0x1E3190 VA: 0x101E4590 Slot: 4
public virtual void OnChanged() {
  value = value == false;
  return;
}

// RVA: 0x1E4580 Offset: 0x1E3180 VA: 0x101E4580
public void SetValue(bool a) {
  value = a;
  return;
}

// RVA: 0x1E45B0 Offset: 0x1E31B0 VA: 0x101E45B0
public bool GetValue() {
    return value;
}

// RVA: 0x1DEF50 Offset: 0x1DDB50 VA: 0x101DEF50
public void setTrue() {
  value = 1 != 0;
  return;
}

// RVA: 0x176430 Offset: 0x175030 VA: 0x10176430
public void setFalse() {
  value = 0 != 0;
  return;
}

// RVA: 0x1E4560 Offset: 0x1E3160 VA: 0x101E4560
public BoolHolder(bool a) {
  value = a;
  return;
}
}


