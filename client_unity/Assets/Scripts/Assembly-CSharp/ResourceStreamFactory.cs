// Class265ResourceFactory — MOD X - H TEAM (ModX_Game).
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


public class ResourceStreamFactory
{
// Methods

// RVA: 0x210BB0 Offset: 0x20F7B0 VA: 0x10210BB0
public static DataInputStream openStream(string a) {
    try
    {
        return DataInputStream.Create(string.Concat(Main.res, a));
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x10210BB0): catch (Exception) { return null; }
        return null;
    }
}

// RVA: 0x210C90 Offset: 0x20F890 VA: 0x10210C90
public static DataInputStream openMapStream(string a) {
    try
    {
        return DataInputStream.Create(string.Concat("res", a));
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x10210C90): catch (Exception) { return null; }
        return null;
    }
}
}


