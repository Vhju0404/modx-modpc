// TextMatchPredicate — MOD X - H TEAM (ModX_Game).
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


[CompilerGenerated]
public sealed class TextMatchPredicate
{
// Fields
public string firstText; // 0x8
public string secondText; // 0xC

// Methods

// RVA: 0x1DC400 Offset: 0x1DB000 VA: 0x101DC400
internal bool Matches(AccountManagerPanel a) {
    if (a.displayName == firstText && a.subText == secondText)
    {
        return a.starRating == ServerListScreen.ipSelect + 1;
    }
    return false;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public TextMatchPredicate() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


