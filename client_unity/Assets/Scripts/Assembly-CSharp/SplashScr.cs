// LogoScreen — MOD X - H TEAM (ModX_Game).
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


public class SplashScr : mScreen // TypeDefIndex
{
// Fields
public static int splashScrStat; // 0x0
private bool isSwitchToLogin; // 0x18
public static int nData = -1; // 0x4
public static int maxData = -1; // 0x8
public static SplashScr instance; // 0xC
public static Image imgLogo; // 0x10
private int timeLoading = 10; // 0x1C

// Methods

// RVA: 0x2A9410 Offset: 0x2A8010 VA: 0x102A9410
public static void loadSplashScr() {
  SplashScr.splashScrStat = 0;
  return;
}

// RVA: 0x2A8E20 Offset: 0x2A7A20 VA: 0x102A8E20 Slot: 9
public override void unLoad() {
    SplashScr.splashScrStat = SplashScr.splashScrStat + 1;
    if (SplashScr.splashScrStat == 0x1e && !isSwitchToLogin)
    {
        isSwitchToLogin = true;
        AutoController.instance.LoadEncodedConfig();
        GameCanvas.isPlaySound = StorageUtil.ReadInt("isPlaySound") == 1;
        if (GameCanvas.isPlaySound)
        {
            SoundMn.GetInstance().mobKame(TileMap.mapID);
        }
        SoundMn.GetInstance().getStrOption();
        ServerListScreen.ConnectIP();
    }
    ServerListScreen.LoadRMS_ExtraLink();
}

// RVA: 0x2A9450 Offset: 0x2A8050 VA: 0x102A9450
public static void loadIP() {
    int var1;
  var1 = StorageUtil.ReadInt(ServerListScreen.RMS_svselect);
  ServerListScreen.SetConnected(var1, 0 != 0);
  if (ServerListScreen.ipSelect == -1) {
    ServerListScreen.SetConnected((int)ServerListScreen.serverPriority, 1 != 0);
  }
  ServerListScreen.updateDeleteData();
  return;
}

// RVA: 0x2A9020 Offset: 0x2A7C20 VA: 0x102A9020 Slot: 5
public override void Paint(mGraphics a) {
    if (SplashScr.imgLogo != null)
    {
        if (SplashScr.splashScrStat < 0x1e)
        {
            a.SetGray(0xffffff);
            a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
            a.DrawImageSimple(SplashScr.imgLogo, GameCanvas.w / 2, GameCanvas.h / 2, 3);
        }
    }
    if (SplashScr.nData == -1)
    {
        if (0x1d < SplashScr.splashScrStat)
        {
            a.SetGray(0);
            a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
            GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.hh, a);
            ServerListScreen.paintDeleteData(a);
        }
        return;
    }
    a.SetGray(0);
    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
    a.DrawImageSimple(LoginScr.imgTitle, GameCanvas.w / 2, GameCanvas.h / 2 - 0x18, GraphicsAnchors.anchorBottomCenter);
    GameCanvas.paintShukiren(GameCanvas.hw, GameCanvas.h / 2 + 0x18, a);
    int pct = SplashScr.maxData > 0 ? SplashScr.nData * 100 / SplashScr.maxData : 0;
    mFont.tahoma_7b_white.drawString(a, string.Concat(mResources.downloading_data, pct.ToString(), "%"), GameCanvas.w / 2, GameCanvas.h / 2, 2);
}

// RVA: 0x2A8D50 Offset: 0x2A7950 VA: 0x102A8D50
static SplashScr() { }

// RVA: 0x2A8D90 Offset: 0x2A7990 VA: 0x102A8D90
public SplashScr() {
  ;
  SplashScr.instance = this;
  return;
}

// RVA: 0x2A9520 Offset: 0x2A8120 VA: 0x102A9520
public static void loadImg() {
  SplashScr.imgLogo = GameCanvas.LoadImage("/gamelogo.png");
  return;
}
}


