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
public sealed class AutoBackgroundDownloadState
{
// Fields
public AutoBackgroundModule module; // 0x8
public string url; // 0xC

// Methods

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public AutoBackgroundDownloadState() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

private sealed class TimeoutWebClient : WebClient
{
    private readonly int timeoutMs;
    public TimeoutWebClient(int timeoutMs) { this.timeoutMs = timeoutMs; }
    protected override WebRequest GetWebRequest(Uri address)
    {
        WebRequest req = base.GetWebRequest(address);
        if (req != null)
        {
            req.Timeout = timeoutMs;
            HttpWebRequest httpReq = req as HttpWebRequest;
            if (httpReq != null)
            {
                httpReq.ReadWriteTimeout = timeoutMs;
            }
        }
        return req;
    }
}

// RVA: 0x3DC2A0 Offset: 0x3DAEA0 VA: 0x103DC2A0
internal void DownloadBackgroundImage() {
    WebClient client = new TimeoutWebClient(10000);
    try
    {
        AutoBackgroundApplyState applyState = new AutoBackgroundApplyState();
        applyState.downloadState = this;
        applyState.imageBytes = client.DownloadData(string.Concat("https://drive.google.com/uc?export=download&id=", url));
        MainThreadDispatcher.instance.Enqueue(new Action(applyState.ApplyBackgroundImage));
    }
    catch
    {
        // IL2CPP (VA 0x103DC2A0): catch enqueues ShowImageLoadError on the main dispatcher
        // (handler 0x103DC4A6, lazily cached Action, method-info 0x10AC16A4)
        MainThreadDispatcher.instance.Enqueue(AutoBackgroundClosure.cachedAction ?? (AutoBackgroundClosure.cachedAction = new Action(AutoBackgroundClosure.instance.ShowImageLoadError)));
    }
    finally
    {
        // IL2CPP (VA 0x103DC2A0): finally disposes the WebClient (helper 0x103DBFE0)
        client.Dispose();
    }
}
}


