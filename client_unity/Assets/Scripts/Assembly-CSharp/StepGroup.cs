// StepGroup — MOD X - H TEAM (ModX_Game).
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


public class StepGroup
{
// Fields
public List<StepBase> steps; // 0x8
public bool loop; // 0xC

// Methods

// RVA: 0x3F67A0 Offset: 0x3F53A0 VA: 0x103F67A0
public StepGroup(List<StepBase> a, bool b) {
  steps = a;
  loop = b;
  return;
}
}


