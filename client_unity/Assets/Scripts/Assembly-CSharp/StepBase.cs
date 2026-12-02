// Class109StepBase — MOD X - H TEAM (ModX_Game).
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


public class StepBase
{
// Fields
public int state; // 0x8

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public StepBase() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public StepBase(int a) {
  state = a;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 4
public virtual void Next() {
  return;
}

// RVA: 0x1557D0 Offset: 0x1543D0 VA: 0x101557D0 Slot: 5
public virtual bool IsComplete() {
  return false;
}
}


