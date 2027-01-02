// Main — MOD X - H TEAM (ModX_Game).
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


public class Main : MonoBehaviour // TypeDefIndex
{
// Fields
public static Main main; // 0x0
public static mGraphics g; // 0x4
public static ServerConfig midlet; // 0x8
public static string res = "res"; // 0xC
public static bool isResBase = false; // 0x10
public static string mainThreadName; // 0x14
public static bool started; // 0x18
public static bool isPC; // 0x19
public static int typeClient = 4; // 0x1C
public const sbyte PC_VERSION = 4;
public const sbyte IP_APPSTORE = 5;
public const sbyte WINDOWSPHONE = 6;
public const sbyte IP_JB = 3;
private int updateTick; // 0x10
private int paintTick; // 0x14
private int fixedTick; // 0x18
private bool isRun; // 0x1C
public static int waitTick; // 0x20
public static bool isResume; // 0x24
public static bool isQuitApp; // 0x25
public static string IMEI; // 0x28
private int frameCount; // 0x20
private float deltaTime; // 0x24
private float fpsInterval; // 0x28
public int fps; // 0x2C
private int lastMousePollFrame = -1;
private int lastWheelEventFrame = -1;
private int lastPumpFrame = -1;
private int lastFixedFrame = -1;
private int fixedCallsInFrame = 0;
private int mobileDesiredHeight = 0;
private float mobileStartRealtime = 0f;

// Methods

// RVA: 0x1EEDD0 Offset: 0x1ED9D0 VA: 0x101EEDD0
private void Start() {
    if (Main.started)
    {
        return;
    }
    if (Thread.CurrentThread.Name != "Main")
    {
        Thread.CurrentThread.Name = "Main";
    }
    Application.runInBackground = true;
    Time.maximumDeltaTime = 0.06f;
    useGUILayout = false;
    Main.mainThreadName = Thread.CurrentThread.Name;
    Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("vi-VN");
    if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
    {
        Main.IMEI = Application.persistentDataPath;
    }
    else
    {
        string exeRoot = null;
        try
        {
            string dp = Application.dataPath;
            if (!string.IsNullOrEmpty(dp))
            {
                DirectoryInfo parent = Directory.GetParent(dp);
                if (parent != null) exeRoot = parent.FullName;
            }
        }
        catch { }
        if (string.IsNullOrEmpty(exeRoot)) exeRoot = AppDomain.CurrentDomain.BaseDirectory;
        Main.IMEI = !string.IsNullOrEmpty(exeRoot) ? Path.Combine(exeRoot, "Data\\Rms") : "Data\\Rms";
    }
    Main.isPC = (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer);
    Main.isResBase = StorageUtil.ReadInt("ui_default") == 1;
    GlassUiTheme.WarmUpResources();
    FpsSettingsModule.instance.RefreshOptions();
    ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).SaveAndApply();
    if (Main.isPC)
    {
        Time.timeScale = 2.5f;
        Main.started = true;
        int width = 1024;
        int height = 600;
        try
        {
            string[] args = Environment.GetCommandLineArgs();
            width = int.Parse(args[1]);
            height = int.Parse(args[2]);
            int part = int.Parse(args[3]);
            if (part != -1)
            {
                ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).SelectPart(part);
            }
            int fpsIndex = int.Parse(args[4]);
            if (fpsIndex != -2)
            {
                FpsSettingsModule.instance.SetFpsIndex(fpsIndex);
            }
            MotherCanvas.zoomLevelOverride = int.Parse(args[5]);
            ((GameSocketClient)(object)GameSocketClient.instance).Start(args);
            ((GameSocketClient)(object)GameSocketClient.instanceAlt).Connect(args);
        }
        catch
        {
        }
        Screen.SetResolution(width, height, false);
        return;
    }
    Main.started = true;
    Main.typeClient = (Application.platform == RuntimePlatform.Android) ? 2 : 5;
    mSystem.clientType = Main.typeClient;
    // Tắt mô phỏng chuột đè lên touch; MobileTouchBridge tự đọc Input.touches + fallback chuột Emulator
    Input.simulateMouseWithTouches = false;
    Input.multiTouchEnabled = true;
    // Tắt stacktrace & spam log Warning/Log trên Android để giữ mượt trong OnGUI
    Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
    Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
    UnityEngine.Debug.unityLogger.filterLogType = LogType.Error;
    // Mobile tối ưu CPU/GPU: mức Fast (mipmapLimit=0 sắc nét, shadows=0, AA=0, vSync=0), tắt Directional Light thừa
    QualitySettings.SetQualityLevel(1, false);
    QualitySettings.vSyncCount = 0;
    Application.targetFrameRate = 60;
    DisableUnused3DSceneOverhead();
    // Giảm tải pixel fillrate cho màn hình FHD+/2K (2400x1080 -> 1600x720, zoomLevel=3, giảm ~55% tải GPU Mali)
    Screen.autorotateToPortrait = false;
    Screen.autorotateToPortraitUpsideDown = false;
    Screen.autorotateToLandscapeLeft = true;
    Screen.autorotateToLandscapeRight = true;
    Screen.orientation = ScreenOrientation.LandscapeLeft;
    Screen.sleepTimeout = SleepTimeout.NeverSleep;
    mobileStartRealtime = Time.realtimeSinceStartup;
    int longSide = Mathf.Max(Screen.width, Screen.height);
    int shortSide = Mathf.Min(Screen.width, Screen.height);
    if (StorageUtil.ReadInt("zoom_tool") <= 0 && shortSide > 720)
    {
        int targetH = 720;
        int targetW = Mathf.Max(960, Mathf.RoundToInt(longSide * (targetH / (float)shortSide)));
        targetW = (targetW / 2) * 2;
        mobileDesiredHeight = targetH;
        Screen.SetResolution(targetW, targetH, true);
    }
    // Mobile dùng nhịp mượt (~38 tick/s với FixedTimestep=0.03), tránh vòng xoáy FixedUpdate 66.7Hz của PC
    Time.timeScale = 1.15f;
}

private static void DisableUnused3DSceneOverhead()
{
    try
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.cullingMask = 0;
            cam.allowMSAA = false;
            cam.allowHDR = false;
            cam.useOcclusionCulling = false;
            Behaviour flare = cam.GetComponent("FlareLayer") as Behaviour;
            if (flare != null) flare.enabled = false;
        }
        Light[] lights = UnityEngine.Object.FindObjectsOfType<Light>();
        if (lights != null)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null) lights[i].enabled = false;
            }
        }
    }
    catch { }
}

// RVA: 0x1EF410 Offset: 0x1EE010 VA: 0x101EF410
// Binary VA 0x101EF410 is Main.Update (Unity per-frame callback); clean Mono
// agrees. src-2022 misnamed it SetInit, so Unity never called it and fps
// stayed 0. Rename only -- body untouched, binary governs.
private int lastEscapeHandledFrame = -1;

private bool HandleEscapeBack()
{
    int curFrame = Time.frameCount;
    if (lastEscapeHandledFrame == curFrame) return true;
    if (ChatTextField.Instance() != null && ChatTextField.Instance().isShow)
    {
        ChatTextField.Instance().update();
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    if (AutoController.instance != null && AutoController.instance.bh_jon != null && AutoController.instance.bh_jon.isShow)
    {
        AutoController.instance.bh_jon.update();
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    if (GameCanvas.currentDialog != null && GameCanvas.currentDialog.center != null && GameCanvas.currentDialog.center.idAction == 0x22b2)
    {
        GameCanvas.CloseMenu();
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    if (GameDialog.instance != null && GameDialog.instance.isVisible)
    {
        GameDialog.instance.Method_Close();
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    if (DialogWindow.instance != null && DialogWindow.instance.isShown)
    {
        DialogWindow.instance.Close();
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    if (GameCanvas.menu != null && GameCanvas.menu.showMenu)
    {
        GameCanvas.menu.showMenu = false;
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    if (GlassAutoMenu.instance != null && GlassAutoMenu.instance.IsShown)
    {
        GlassAutoMenu.instance.Close();
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    if (!Main.isPC && GameCanvas.panel != null && GameCanvas.panel.isShow)
    {
        GameCanvas.panel.closePanel();
        lastEscapeHandledFrame = curFrame;
        return true;
    }
    return false;
}

private void Update() {
    if (!Main.isPC)
    {
        MobileTouchBridge.PollInUpdate();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleEscapeBack();
        }
    }
    GlassIconAtlas.PrewarmTexturesImmediate(4);
    frameCount = frameCount + 1;
    deltaTime = deltaTime + Time.unscaledDeltaTime;
    if (fpsInterval <= deltaTime)
    {
        fps = (int)(frameCount / deltaTime);
        frameCount = 0;
        deltaTime = 0f;
    }
}

// RVA: 0x1EF510 Offset: 0x1EE110 VA: 0x101EF510
private void EnableSelf() {
    enabled = true;
}

// RVA: 0x1EF530 Offset: 0x1EE130 VA: 0x101EF530
private void OnHideUnity(bool a) {
    if (a) Time.timeScale = 1f; else Time.timeScale = 0f;
}

// RVA: 0x1EEB50 Offset: 0x1ED750 VA: 0x101EEB50
// Native try scope (Rizin + objdump agree): SEH state 0 is set only at
// 0x101EECAF, AFTER the fixedTick check (0x101EEBC3), checkInput,
// MainThreadDispatcher.Update, Socks5Session.SendLoop,
// processReceivedMessages, Event.current + Repaint check (0x101EEC9E)
// and the paintTick/updateTick compare (0x101EEC9E-0x101EECA4).
// Only PaintTop (0x101EECFA) + paintTick++ (0x101EECFF) + inlined
// CreateLineMaterial (0x101EED18-0x101EED25) run inside the native try.
// Catch (native handler 0x101EED67): Debug.LogException(e) via 0x1087BBF0.
private void PumpMainThreadQueues() {
    MainThreadDispatcher.instance.Update();
    Socks5Session.SendLoop();
    Session_ME2.processReceivedMessages();
}

private void OnGUI() {
    if (9 < fixedTick)
    {
        Event current = Event.current;
        if (current != null && current.type == EventType.Layout)
        {
            return;
        }
        if (!Main.isPC && current != null && current.type != EventType.Repaint && current.type != EventType.KeyDown && current.type != EventType.KeyUp)
        {
            return;
        }
        checkInput();
        int curFrame = Time.frameCount;
        if (lastPumpFrame != curFrame)
        {
            lastPumpFrame = curFrame;
            PumpMainThreadQueues();
        }
        if (current != null && current.type.Equals(EventType.Repaint))
        {
            if (updateTick - paintTick > 4)
            {
                paintTick = updateTick - 1;
            }
            if (!Main.isPC || updateTick >= paintTick)
            {
                try
                {
                    ServerConfig.manager.PaintTop(Main.g);
                    paintTick = Main.isPC ? (paintTick + 1) : updateTick;
                    Main.g.CreateLineMaterial();
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogException(e);
                }
            }
        }
    }
}

// RVA: 0x1EF570 Offset: 0x1EE170 VA: 0x101EF570
public void setsizeChange() {
    try
    {
        if (isRun)
        {
            return;
        }
        if (Main.main == null)
        {
            Main.main = this;
        }
        isRun = true;
        ScreenScaler.ApplyScale();
        Main.isPC = (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer);
        if (Main.isPC)
        {
            Main.typeClient = 4;
        }
        else
        {
            Main.typeClient = (Application.platform == RuntimePlatform.Android) ? 2 : 5;
            mSystem.clientType = Main.typeClient;
        }
        Main.g = new mGraphics();
        Main.midlet = new ServerConfig();
        ((AutoController)(object)AutoController.instance).GetDeviceFingerprint();
        TileMap.loadBg();
        DrawUtil.InitImages();
        PopUp.loadBg();
        GameScr.LoadImages();
        InfoMe chatManager = InfoMe.GetInstance();
        chatManager.update();
        Panel.InitScreenStatics();
        Menu.imgMenu1 = GameCanvas.LoadImage("/mainImage/myTexture2dbtMenu1.png");
        Menu.imgMenu2 = GameCanvas.LoadImage("/mainImage/myTexture2dbtMenu2.png");
        SequenceConstants.Setup();
        SoundMn.GetInstance().mobKame(TileMap.mapID);
    }
    catch (Exception e)
    {
        UnityEngine.Debug.Log(e);
    }
}

// RVA: 0x1EFA90 Offset: 0x1EE690 VA: 0x101EFA90
public void ApplySavedSettings() {
    if (Main.isPC)
    {
        int saved = StorageUtil.ReadInt("lastZoomlevel");
        if (saved != mGraphics.zoomLevel)
        {
            StorageUtil.SaveValue("lastZoomlevel", mGraphics.zoomLevel);
        }
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void closeKeyBoard() {
  return;
}

// RVA: 0x1EE640 Offset: 0x1ED240 VA: 0x101EE640
private void FixedUpdate() {
    int curFrame = Time.frameCount;
    if (lastFixedFrame != curFrame)
    {
        lastFixedFrame = curFrame;
        fixedCallsInFrame = 0;
    }
    int maxFixedPerFrame = Main.isPC ? 2 : 1;
    if (fixedCallsInFrame >= maxFixedPerFrame && 9 < fixedTick)
    {
        return;
    }
    // Chờ xoay ngang & Screen.SetResolution(<=720p) ổn định trước khi khởi tạo ScreenScaler/MotherCanvas (tối đa 0.65s)
    if (!Main.isPC && !isRun && mobileDesiredHeight > 0 && fixedTick >= 9)
    {
        if ((Screen.width < Screen.height || Screen.height > mobileDesiredHeight + 8) && (Time.realtimeSinceStartup - mobileStartRealtime) < 0.65f)
        {
            return;
        }
    }
    fixedCallsInFrame++;
    fixedTick = fixedTick + 1;
    if (9 < fixedTick)
    {
        setsizeChange();
        if (fixedCallsInFrame == 1) PumpMainThreadQueues();
        if (!Main.isPC) MobileTouchBridge.DispatchOneStepForTick();
        updateTick = updateTick + 1;
        ServerConfig.manager.OpenMenu();
    }
}

private void OnApplicationFocus(bool hasFocus) {
    if (!hasFocus)
    {
        try
        {
            MobileTouchBridge.Reset();
            GameCanvas.updateBG();
            GameCanvas.clearKeyPressed();
            GameCanvas.keyAsciiPress = 0;
            GameCanvas.isPointerDown = false;
            GameCanvas.isPointerJustRelease = false;
            GameCanvas.isPointerClick = false;
        }
        catch { }
    }
}

// RVA: 0x1EFB90 Offset: 0x1EE790 VA: 0x101EFB90
private void checkInput() {
    Event ev = Event.current;
    int curFrame = Time.frameCount;
    if (Main.isPC && lastMousePollFrame != curFrame)
    {
        lastMousePollFrame = curFrame;
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 pos = Input.mousePosition;
            ServerConfig.manager.handlePointerPress((int)(pos.x / mGraphics.zoomLevel), (int)((Screen.height - pos.y) / mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
        }
        if (Input.GetMouseButton(0))
        {
            Vector3 pos = Input.mousePosition;
            ServerConfig.manager.handlePointerMove((int)(pos.x / mGraphics.zoomLevel), (int)((Screen.height - pos.y) / mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
        }
        if (Input.GetMouseButtonUp(0))
        {
            Vector3 pos = Input.mousePosition;
            ServerConfig.manager.pointerDragged((int)(pos.x / mGraphics.zoomLevel), (int)((Screen.height - pos.y) / mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
        }
        if (Input.GetMouseButtonDown(1))
        {
            Vector3 pos = Input.mousePosition;
            ServerConfig.manager.pointerMouse((int)(pos.x / mGraphics.zoomLevel), (int)((Screen.height - pos.y) / mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
        }
        if (Input.GetMouseButton(1))
        {
            Vector3 pos = Input.mousePosition;
            ServerConfig.manager.handlePointerDrag((int)(pos.x / mGraphics.zoomLevel), (int)((Screen.height - pos.y) / mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
        }
        if (Input.GetMouseButtonUp(1))
        {
            Vector3 pos = Input.mousePosition;
            ServerConfig.manager.pointerPressed((int)(pos.x / mGraphics.zoomLevel), (int)((Screen.height - pos.y) / mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
        }
        if (Main.isPC)
        {
            Vector3 pos = Input.mousePosition;
            ServerConfig.manager.updateMousePosition((int)pos.x / mGraphics.zoomLevel, (Screen.height - (int)pos.y) / mGraphics.zoomLevel);
        }
    }
    if (Main.isPC && ev != null && ev.type == EventType.ScrollWheel)
    {
        float dy = ev.delta.y;
        if (dy != 0f)
        {
            int step = dy < 0f ? 1 : -1;
            int mag = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(dy) / 3f), 1, 4);
            lastWheelEventFrame = curFrame;
            ServerConfig.manager.scrollMouse(step * mag);
            ev.Use();
            return;
        }
    }
    if (ev != null && ev.type == EventType.KeyDown)
    {
        TField activeTf = TField.ResolveActiveFocusedField();
        if (activeTf != null && activeTf.HandleUnityKeyDown(ev))
        {
            ev.Use();
            return;
        }
        if (ev.keyCode == KeyCode.Escape)
        {
            if (HandleEscapeBack()) return;
        }
        else if (ev.keyCode == KeyCode.Insert)
        {
            if (AutoController.instance != null) AutoController.instance.OpenMenu();
            return;
        }
        else if (AutoTrainHotkey.TryHandleKeyDown(ev, activeTf != null))
        {
            ev.Use();
            return;
        }
    }
    if (Input.anyKeyDown)
    {
        if (ev != null && ev.type == EventType.KeyDown)
        {
            int key = KeyCodeMap.MapKeyCode(ev.keyCode);
            if (Input.GetKey((KeyCode)0x130) || Input.GetKey((KeyCode)0x12f))
            {
                KeyCode keyCode = ev.keyCode;
                if (keyCode == (KeyCode)0x2d)
                {
                    key = 0x5f;
                }
                else if (keyCode == (KeyCode)0x32)
                {
                    key = 0x40;
                }
            }
            if (key != 0)
            {
                ServerConfig.manager.keyReleasedz(key);
            }
        }
    }
    if (ev != null && ev.type == EventType.KeyUp)
    {
        int key = KeyCodeMap.MapKeyCode(ev.keyCode);
        if (key != 0)
        {
            ServerConfig.manager.keyReleased(key);
        }
    }
    if (Main.isPC && lastWheelEventFrame != curFrame)
    {
        float axis = Input.GetAxis("Mouse ScrollWheel");
        if (axis != 0f)
        {
            lastWheelEventFrame = curFrame;
            int step = axis > 0f ? Math.Max(1, Mathf.RoundToInt(axis * 10f)) : Math.Min(-1, Mathf.RoundToInt(axis * 10f));
            ServerConfig.manager.scrollMouse(step);
        }
    }
}

// RVA: 0x1EE7C0 Offset: 0x1ED3C0 VA: 0x101EE7C0
private void OnApplicationQuit() {
    try
    {
        Socks5Session session = (Socks5Session)(object)Socks5Session.GetInstance();
        if (session.IsConnected())
        {
            if (GameCanvas.currentScreen is GameScr)
            {
                if (((AutoController)(object)AutoController.instance).isPcPlatform == false)
                {
                    StorageUtil.SaveValue(((AutoController)(object)AutoController.instance).serverKey, (int)((TimeUtils.GetCurrentTimeMillis() + 31000) / 1000));
                }
                else
                {
                    CrossProcessFileIo.WriteTextAtomic(((AutoController)(object)AutoController.instance).lockFilePath, (TimeUtils.GetCurrentTimeMillis() + 31000).ToString());
                }
            }
        }
    }
    catch
    {
    }
    try
    {
        ((GameSocketClient)(object)GameSocketClient.instance).Close();
        ((GameSocketClient)(object)GameSocketClient.instanceAlt).Close();
    }
    catch
    {
    }
    try
    {
        ((Socks5Session)(object)Socks5Session.GetInstance()).Close();
    }
    catch
    {
    }
    try
    {
        ((Session_ME2)(object)Session_ME2.GetInstance()).close();
    }
    catch
    {
    }
    if (Main.isPC)
    {
        Application.Quit();
    }
}

// RVA: 0x1EE6C0 Offset: 0x1ED2C0 VA: 0x101EE6C0
private void OnApplicationPause(bool paused) {
    Main.isResume = false;
    if (paused == false)
    {
        Main.isResume = true;
    }
    else if (GameCanvas.isWaiting())
    {
        Main.isQuitApp = true;
    }
    if (Main.isQuitApp)
    {
        Application.Quit();
    }
}

// RVA: 0x1F03C0 Offset: 0x1EEFC0 VA: 0x101F03C0
public static void exit() {
  if (Main.main != null) {
    Main.main.OnApplicationQuit();
    if (!Main.isPC) {
      Application.Quit();
    }
  } else {
    Application.Quit();
  }
  return;
}

// RVA: 0x1EF4F0 Offset: 0x1EE0F0 VA: 0x101EF4F0
public Main() {
    fpsInterval = 1f;
}

// RVA: 0x1EF470 Offset: 0x1EE070 VA: 0x101EF470
static Main() { }
}


