// HkClosure145 — MOD X - H TEAM (ModX_Game).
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
public sealed class ShowDialogClosure
{
// Fields
public string dialogText; // 0x8
public ICommandHandler screen; // 0xC
public int dialogId; // 0x10
public object object_jkq; // 0x14

// Methods

// RVA: 0x1A1F70 Offset: 0x1A0B70 VA: 0x101A1F70
internal void Invoke() {
  GameCanvas.ShowDialog(dialogText, screen, dialogId, object_jkq);
  return;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ShowDialogClosure() {
}
}


