// EntityView — MOD X - H TEAM (ModX_Game).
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


public class EffectPaint
{
// Fields
public int index; // 0x8
public Mob eMob; // 0xC
public Char eChar; // 0x10
public EffectCharPaint effCharPaint; // 0x14
public bool isFly; // 0x18

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public EffectPaint() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x379020 Offset: 0x377C20 VA: 0x10379020
public int getImgId() {
    if (effCharPaint == null || effCharPaint.arrEfInfo == null || index < 0 || index >= effCharPaint.arrEfInfo.Length || effCharPaint.arrEfInfo[index] == null) {
        return 0;
    }
    return effCharPaint.arrEfInfo[index].idImg;
}
}


