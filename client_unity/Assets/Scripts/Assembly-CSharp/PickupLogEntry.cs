// PickupLogEntry — MOD X - H TEAM (ModX_Game).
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


public class PickupLogEntry
{
// Fields
public int itemId; // 0x8
public int quantity; // 0xC
public DateTime time; // 0x10
public long timeMillis; // 0x18

// Methods

// RVA: 0x186C10 Offset: 0x185810 VA: 0x10186C10
public PickupLogEntry(int a, int b) {
    itemId = a;
    quantity = b;
    time = System.DateTime.Now;
    timeMillis = TimeUtils.GetCurrentTimeMillis();
}

// RVA: 0x186C80 Offset: 0x185880 VA: 0x10186C80
public string FormatEntry() {
    // IL2CPP (VA 0x10186C80, batch 11 F10): bare catch {} fallback — on exception (e.g. unknown
    // itemId, GetTemplate returns null) re-runs the format with itemId.ToString() instead of
    // the template name, returning "[time] 123 (x5)".
    try
    {
        string[] parts = new string[7];
        parts[0] = "[";
        parts[1] = time.ToString("HH:mm:ss dd/MM");
        parts[2] = "] ";
        parts[3] = ItemTemplateRegistry.GetTemplate((short)itemId).name;
        parts[4] = " (x";
        parts[5] = NinjaUtil.getDate2(quantity);
        parts[6] = ")";
        return string.Concat(parts);
    }
    catch
    {
        string[] parts = new string[7];
        parts[0] = "[";
        parts[1] = time.ToString("HH:mm:ss dd/MM");
        parts[2] = "] ";
        parts[3] = itemId.ToString();
        parts[4] = " (x";
        parts[5] = NinjaUtil.getDate2(quantity);
        parts[6] = ")";
        return string.Concat(parts);
    }
}
}


