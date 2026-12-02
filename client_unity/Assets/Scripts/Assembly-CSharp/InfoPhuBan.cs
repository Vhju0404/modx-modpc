// BattlefieldInfo — MOD X - H TEAM (ModX_Game).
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


public class InfoPhuBan
{
// Fields
public int type_PB; // 0x8
public int maxPoint; // 0xC
public int pointTeam1; // 0x10
public int pointTeam2; // 0x14
public int color_1; // 0x18
public int color_2; // 0x1C
public int maxLife; // 0x20
public int lifeTeam1; // 0x24
public int lifeTeam2; // 0x28
public string nameTeam1; // 0x2C
public string nameTeam2; // 0x30
public short idmapPaint; // 0x34
public short timeSecond; // 0x36
public short timepaintSecond; // 0x38
public byte owner; // 0x3A
public long timeStart; // 0x40
public MyVector vecInfo; // 0x48

// Methods

// RVA: 0x3D1100 Offset: 0x3CFD00 VA: 0x103D1100
public void updatePoint(int a, int b, int c) {
  type_PB = a;
  pointTeam1 = b;
  pointTeam2 = c;
  return;
}

// RVA: 0x3D0F70 Offset: 0x3CFB70 VA: 0x103D0F70
public InfoPhuBan(int a, short b, string c, string d, int e, short f) {
    maxLife = 1;
    timepaintSecond = 1;
    vecInfo = new MyVector("vecInfo chientruong");
    type_PB = a;
    idmapPaint = b;
    nameTeam1 = c;
    nameTeam2 = d;
    timeSecond = f;
    timeStart = GameCanvas.timeNow;
    maxPoint = e;
    if (e < 1)
    {
        maxPoint = 1;
    }
    pointTeam1 = 0;
    pointTeam2 = 0;
    owner = 0;
    color_1 = 4;
    color_2 = 6;
}

// RVA: 0x3D1120 Offset: 0x3CFD20 VA: 0x103D1120
public void updateLife(int a, int b, int c) {
  type_PB = a;
  lifeTeam1 = b;
  lifeTeam2 = c;
  return;
}

// RVA: 0x3D10A0 Offset: 0x3CFCA0 VA: 0x103D10A0
public void SetCoord(int a, short b) {
    type_PB = a;
    timeSecond = b;
    timeStart = GameCanvas.timeNow;
}
}


