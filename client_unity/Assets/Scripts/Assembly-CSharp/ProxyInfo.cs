// Class224TextRecord — MOD X - H TEAM (ModX_Game).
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


public class ProxyInfo
{
// Fields
public string name; // 0x8
public string value; // 0xC
public int number; // 0x10
public string text; // 0x14
public string extra; // 0x18
public bool isConfigured;
public bool isValid;

// Methods

// RVA: 0x1E3A00 Offset: 0x1E2600 VA: 0x101E3A00
public ProxyInfo(string a) {
    string trimmed = a != null ? a.Trim() : string.Empty;
    isConfigured = trimmed.Length > 0 && !string.Equals(trimmed, "null", StringComparison.OrdinalIgnoreCase);
    isValid = ProxyTunnelHelper.ParseProxy(trimmed, out name, out value, out number, out text, out extra);
}
}


