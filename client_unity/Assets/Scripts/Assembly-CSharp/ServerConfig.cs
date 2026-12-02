// ServerConfig — MOD X - H TEAM (ModX_Game).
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


public class ServerConfig
{
// Fields
public static string version; // 0x0
public static int serverPort; // 0x4
public static string serverIp; // 0x8
public static int loginPort; // 0xC
public static sbyte serverProvider; // 0x10
public static int languageId; // 0x14
public static string text_hmo; // 0x18
public static int dataVersion; // 0x1C
public static GameCanvas manager; // 0x20
public static ServerConfig dd_hmr; // 0x24
public static bool hasBackupAddress; // 0x28

// Methods

// RVA: 0x397930 Offset: 0x396530 VA: 0x10397930
public void Exit() {
  mSystem.exitGame();
  return;
}

// RVA: 0x397590 Offset: 0x396190 VA: 0x10397590
static ServerConfig() {
    version = "112.213.94.23";
    serverPort = 14445;
    text_hmo = "2.5.0";
    dataVersion = 250;
}

// RVA: 0x3978B0 Offset: 0x3964B0 VA: 0x103978B0
public void SendPlatformRequest(string a) {
    mSystem.println("PLATFORM REQUEST: " + a);
    Application.OpenURL(a);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void Connect() {
  return;
}

// RVA: 0x397660 Offset: 0x396260 VA: 0x10397660
public void Init() {
  ServerConfig.dd_hmr = this;
  MotherCanvas motherCanvas = new MotherCanvas();
  MotherCanvas.instance = motherCanvas;
  Socks5Session socks5 = Socks5Session.GetInstance();
  Controller controller = Controller.gI();
  socks5.SetMessageHandler(controller);
  Session_ME2 session = Session_ME2.GetInstance();
  controller = Controller.gI();
  session.SetMessageHandler(controller);
  Session_ME2.isMainSession = false;
  ServerConfig.dd_hmr = this;
  GameCanvas gameCanvas = new GameCanvas();
  ServerConfig.manager = gameCanvas;
  SplashScr.loadImg();
  SplashScr.loadSplashScr();
  SplashScr splashScr = new SplashScr();
  GameCanvas.currentScreen = splashScr;
  return;
}

// RVA: 0x397640 Offset: 0x396240 VA: 0x10397640
public ServerConfig() {
    Init();
}
}


