// ItemTemplateRegistry — MOD X - H TEAM (ModX_Game).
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


public class ItemTemplateRegistry
{
// Fields
public static MyHashTable templates = new MyHashTable(); // 0x0

// Methods

// RVA: 0x3D3CF0 Offset: 0x3D28F0 VA: 0x103D3CF0
public static void RegisterTemplate(ItemTemplate a) {
    templates.Put((short)(ushort)a.id, a);
}

// RVA: 0x3D3D80 Offset: 0x3D2980 VA: 0x103D3D80
public static ItemTemplate GetTemplate(short a) {
    return (ItemTemplate)templates.get((short)(ushort)a);
}

// RVA: 0x3D3C90 Offset: 0x3D2890 VA: 0x103D3C90
static ItemTemplateRegistry() { }
}


