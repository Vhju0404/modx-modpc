// KeyCodeMap — MOD X - H TEAM (ModX_Game).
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


public class KeyCodeMap
{
// Fields
private static Hashtable keyMap = new Hashtable(); // 0x0

// Methods

// RVA: 0x210480 Offset: 0x20F080 VA: 0x10210480
public static int MapKeyCode(KeyCode a) {
    object value = keyMap[a];
    if (value == null)
    {
        return 0;
    }
    return (int)value;
}

// RVA: 0x20EF40 Offset: 0x20DB40 VA: 0x1020EF40
// IL2CPP cctor (0x1020EF40, pass-2 re-sweep): the binary is 55 EXPLICIT
// Hashtable.Add calls in straight-line order — NO loops (native 0x1020EF40 has
// 1,412 instructions, 55 Add virtual calls, no loop back-edge). The loops in the
// recovered source produce the same 55 (key,value) pairs but in a different
// order and as loop code, which is not the binary. The singles/non-identity
// order below is the native order (boxed values read in file order from the
// native: 0x20, 0x11a/-21, 0x11b/-22, 0x3d/-25, 0x2d, 0x11c/-23, 0x111/-1,
// 0x112/-2, 0x114/-3, 0x113/-4, 8/-8, 0xd/-5, 0x2e, 0x40, 9/-26, 0x2c, 0x2f,
// 0x3b, 0x27).
static KeyCodeMap() {
    keyMap.Add((KeyCode)0x61, 0x61);
    keyMap.Add((KeyCode)0x62, 0x62);
    keyMap.Add((KeyCode)0x63, 0x63);
    keyMap.Add((KeyCode)0x64, 0x64);
    keyMap.Add((KeyCode)0x65, 0x65);
    keyMap.Add((KeyCode)0x66, 0x66);
    keyMap.Add((KeyCode)0x67, 0x67);
    keyMap.Add((KeyCode)0x68, 0x68);
    keyMap.Add((KeyCode)0x69, 0x69);
    keyMap.Add((KeyCode)0x6a, 0x6a);
    keyMap.Add((KeyCode)0x6b, 0x6b);
    keyMap.Add((KeyCode)0x6c, 0x6c);
    keyMap.Add((KeyCode)0x6d, 0x6d);
    keyMap.Add((KeyCode)0x6e, 0x6e);
    keyMap.Add((KeyCode)0x6f, 0x6f);
    keyMap.Add((KeyCode)0x70, 0x70);
    keyMap.Add((KeyCode)0x71, 0x71);
    keyMap.Add((KeyCode)0x72, 0x72);
    keyMap.Add((KeyCode)0x73, 0x73);
    keyMap.Add((KeyCode)0x74, 0x74);
    keyMap.Add((KeyCode)0x75, 0x75);
    keyMap.Add((KeyCode)0x76, 0x76);
    keyMap.Add((KeyCode)0x77, 0x77);
    keyMap.Add((KeyCode)0x78, 0x78);
    keyMap.Add((KeyCode)0x79, 0x79);
    keyMap.Add((KeyCode)0x7a, 0x7a);
    keyMap.Add((KeyCode)0x30, 0x30);
    keyMap.Add((KeyCode)0x31, 0x31);
    keyMap.Add((KeyCode)0x32, 0x32);
    keyMap.Add((KeyCode)0x33, 0x33);
    keyMap.Add((KeyCode)0x34, 0x34);
    keyMap.Add((KeyCode)0x35, 0x35);
    keyMap.Add((KeyCode)0x36, 0x36);
    keyMap.Add((KeyCode)0x37, 0x37);
    keyMap.Add((KeyCode)0x38, 0x38);
    keyMap.Add((KeyCode)0x39, 0x39);
    keyMap.Add(KeyCode.Keypad0, 0x30);
    keyMap.Add(KeyCode.Keypad1, 0x31);
    keyMap.Add(KeyCode.Keypad2, 0x32);
    keyMap.Add(KeyCode.Keypad3, 0x33);
    keyMap.Add(KeyCode.Keypad4, 0x34);
    keyMap.Add(KeyCode.Keypad5, 0x35);
    keyMap.Add(KeyCode.Keypad6, 0x36);
    keyMap.Add(KeyCode.Keypad7, 0x37);
    keyMap.Add(KeyCode.Keypad8, 0x38);
    keyMap.Add(KeyCode.Keypad9, 0x39);
    keyMap.Add(KeyCode.KeypadEnter, -5);
    keyMap.Add((KeyCode)0x20, 0x20);
    keyMap.Add((KeyCode)0x11a, -21);
    keyMap.Add((KeyCode)0x11b, -22);
    keyMap.Add((KeyCode)0x3d, -25);
    keyMap.Add((KeyCode)0x2d, 0x2d);
    keyMap.Add((KeyCode)0x11c, -23);
    keyMap.Add((KeyCode)0x111, -1);
    keyMap.Add((KeyCode)0x112, -2);
    keyMap.Add((KeyCode)0x114, -3);
    keyMap.Add((KeyCode)0x113, -4);
    keyMap.Add((KeyCode)8, -8);
    keyMap.Add((KeyCode)0xd, -5);
    keyMap.Add((KeyCode)0x2e, 0x2e);
    keyMap.Add((KeyCode)0x40, 0x40);
    keyMap.Add((KeyCode)9, -26);
    keyMap.Add((KeyCode)0x2c, 0x2c);
    keyMap.Add((KeyCode)0x2f, 0x2f);
    keyMap.Add((KeyCode)0x3b, 0x3b);
    keyMap.Add((KeyCode)0x27, 0x27);
}
}


