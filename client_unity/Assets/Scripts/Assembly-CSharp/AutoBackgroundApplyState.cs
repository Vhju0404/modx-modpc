//  — MOD X - H TEAM (Assembly-CSharp).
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
public sealed class AutoBackgroundApplyState
{
// Fields
public byte[] imageBytes; // 0x8
public AutoBackgroundDownloadState downloadState; // 0xC

// Methods

// RVA: 0x3DC600 Offset: 0x3DB200 VA: 0x103DC600
internal void ApplyBackgroundImage() {
    // IL2CPP (VA 0x103DC600): try/catch {} around the whole body
    try
    {
        Image img = Image.FromBytes2(imageBytes);
        AutoBackgroundModule mod = (AutoBackgroundModule)(object)downloadState.module;
        for (int i = 0; i < mod.backgrounds.Count; i++)
        {
            Image.Release(mod.backgrounds[i]);
        }
        mod.backgrounds.Clear();
        mod.backgrounds.Add(img);
        StorageUtil.WriteSBytes("background_image", ByteConverter.ToSBytes(imageBytes));
    }
    catch
    {
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public AutoBackgroundApplyState() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


