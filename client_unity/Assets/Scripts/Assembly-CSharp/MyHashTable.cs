// SyncHashtable — MOD X - H TEAM (ModX_Game).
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


public class MyHashTable
{
// Fields
public Hashtable h; // 0x8

// Methods

// RVA: 0x20EDE0 Offset: 0x20D9E0 VA: 0x1020EDE0
public object get(object a) {
    if (a == null) return null;
    return h[a];
}

// RVA: 0x20EE70 Offset: 0x20DA70 VA: 0x1020EE70
public void Put(object a, object b) {
    if (a == null) return;
    if (h.ContainsKey(a))
    {
        h.Remove(a);
    }
    h.Add(a, b);
}

// RVA: 0x20EE40 Offset: 0x20DA40 VA: 0x1020EE40
public int Size() {
    return h.Count;
}

// RVA: 0x20EF10 Offset: 0x20DB10 VA: 0x1020EF10
public bool ContainsKey(object a) {
    if (a == null) return false;
    return h.ContainsKey(a);
}

// RVA: 0x20EE10 Offset: 0x20DA10 VA: 0x1020EE10
public void clear() {
    h.Clear();
}

// RVA: 0x20ED80 Offset: 0x20D980 VA: 0x1020ED80
public MyHashTable() {
    h = new Hashtable();
}

// RVA: 0x20EEE0 Offset: 0x20DAE0 VA: 0x1020EEE0
public void remove(object a) {
    if (a == null) return;
    h.Remove(a);
}
}


