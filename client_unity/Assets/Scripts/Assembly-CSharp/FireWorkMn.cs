// Particle — MOD X - H TEAM (ModX_Game).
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


public class FireWorkMn
{
// Fields
private int x; // 0x8
private int y; // 0xC
private int goc; // 0x10
private int n; // 0x14
private MyRandom rd; // 0x18
internal MyVector fw; // 0x1C
private int[] intArray_heq; // 0x20

// Methods

// RVA: 0x381480 Offset: 0x380080 VA: 0x10381480
public void paint(mGraphics a) {
    for (int i = 0; i < fw.Size(); i++)
    {
        Firework p = (Firework)fw.Get(i);
        if (p == null)
        {
            fw.RemoveAt(i);
            i--;
            continue;
        }
        if (p.y < -200)
        {
            fw.RemoveAt(i);
            i--;
        }
        p.PaintTrail(a);
    }
}

// RVA: 0x381160 Offset: 0x37FD60 VA: 0x10381160
public FireWorkMn(int a, int b, int c, int d) {
    goc = 1;
    n = 0x168;
    rd = new MyRandom();
    fw = new MyVector();
    intArray_heq = new int[8] { 16711680, 16776960, 65280, 16777215, 255, 65535, 15790320, 12632256 };
    x = a;
    goc = c;
    y = b;
    n = d;
    for (int i = 0; i < d; i++)
    {
        int speed = Res.tan(rd.NextInt() % 8);
        int color = intArray_heq[Res.tan(rd.NextInt() % intArray_heq.Length)];
        Firework p = new Firework(a, b, speed + 3, i * c, color);
        fw.Add(p);
    }
}
}


