// GameVector — MOD X - H TEAM (ModX_Game).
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


public class MyVector
{
// Fields
private ArrayList a; // 0x8

// Methods

// RVA: 0x210DD0 Offset: 0x20F9D0 VA: 0x10210DD0
public MyVector(string a_arg) {
    a = new ArrayList();
}

// RVA: 0x210E90 Offset: 0x20FA90 VA: 0x10210E90
public int Size() {
    if (a != null)
    {
        return a.Count;
    }
    return 0;
}

// RVA: 0x210F80 Offset: 0x20FB80 VA: 0x10210F80
public void RemoveAt(int a_arg) {
    if (a_arg > -1)
    {
        if (a_arg < a.Count)
        {
            a.RemoveAt(a_arg);
        }
    }
}

// RVA: 0x210D70 Offset: 0x20F970 VA: 0x10210D70
public MyVector() {
    a = new ArrayList();
}

// RVA: 0x210FE0 Offset: 0x20FBE0 VA: 0x10210FE0
public void addElement(object a_arg) {
    a.Remove(a_arg);
}

// RVA: 0x210E60 Offset: 0x20FA60 VA: 0x10210E60
public bool contains(object a_arg) {
    return a.Contains(a_arg);
}

// RVA: 0x211070 Offset: 0x20FC70 VA: 0x10211070
public object FirstElement() {
    if (a == null || a.Count == 0) return null;
    return a[0];
}

// RVA: 0x210E30 Offset: 0x20FA30 VA: 0x10210E30
public void Add(object a_arg) {
    a.Add(a_arg);
}

// RVA: 0x211040 Offset: 0x20FC40 VA: 0x10211040
public void setElementAt(object a_arg, int b) {
    if (a != null && b >= 0 && b <= a.Count)
    {
        a.Insert(b, a_arg);
    }
}

// RVA: 0x211010 Offset: 0x20FC10 VA: 0x10211010
public void removeAllElements() {
    a.Clear();
}

// RVA: 0x2110A0 Offset: 0x20FCA0 VA: 0x102110A0
public object LastElement() {
    if (a == null || a.Count == 0) return null;
    return a[a.Count - 1];
}

// RVA: 0x210F20 Offset: 0x20FB20 VA: 0x10210F20
public void insertElementAt(object a_arg, int b) {
    if (b > -1)
    {
        if (b < a.Count)
        {
            a[b] = a_arg;
        }
    }
}

// RVA: 0x210EC0 Offset: 0x20FAC0 VA: 0x10210EC0
public object Get(int a_arg) {
    if (a_arg > -1)
    {
        if (a_arg < a.Count)
        {
            return a[a_arg];
        }
    }
    return null;
}
}


