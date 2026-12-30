// FpsSettingsModule — MOD X - H TEAM (ModX_Game).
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


public class FpsSettingsModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static FpsSettingsModule instance = new FpsSettingsModule(); // 0x0
public static string moduleName = "auto_fps"; // 0x4
public Dictionary<string, int> fpsOptions = new Dictionary<string, int> { {"5 FPS", 5}, {"10 FPS", 10}, {"20 FPS", 20}, {"30 FPS", 30}, {"35 FPS", 35}, {"60 FPS", 60}, {"75 FPS", 75}, {"100 FPS", 100}, {"120 FPS", 120}, {"144 FPS", 144}, {"175 FPS", 175}, {"Không Giới Hạn", -1} }; // 0x8
public bool syncToDisplay; // 0xC

// Methods

// RVA: 0x3EBDD0 Offset: 0x3EA9D0 VA: 0x103EBDD0
public string GetCurrentFpsLabel() {
    Char me = Char.GetChar();
    return string.Concat(me != null ? me.GetIdText() : string.Empty, "_", FpsSettingsModule.moduleName);
}

// RVA: 0x3EB680 Offset: 0x3EA280 VA: 0x103EB680
public FpsSettingsModule() {
    return;
}

// RVA: 0x3EB5E0 Offset: 0x3EA1E0 VA: 0x103EB5E0
static FpsSettingsModule() { }

// RVA: 0x3EBF20 Offset: 0x3EAB20 VA: 0x103EBF20
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        Application.targetFrameRate = reader.read();
        QualitySettings.vSyncCount = reader.readByte();
        return;

    } catch { }
}

// RVA: 0x3EBA30 Offset: 0x3EA630 VA: 0x103EBA30 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> items = new List<UIWidget>();
    BoolHolder holder = new BoolHolder(QualitySettings.vSyncCount == 1);
    items.Add(new ToggleOptionItem("Đồng Bộ Theo Màn Hình", holder, 4, this, holder));
    foreach (KeyValuePair<string, int> pair in fpsOptions) {
        items.Add(new LabelValueItem(pair.Key, pair.Value));
    }
    items.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 1));
    items.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 2));
    items.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 3));
    DialogWindow.instance.Show("Cài Đặt FPS", -190, 195, items);
    return;
}

// RVA: 0x3EB840 Offset: 0x3EA440 VA: 0x103EB840 Slot: 5
public void perform(int a, object b) {
    switch (a) {
    case 1:
        StorageUtil.WriteSBytes(GetCurrentFpsLabel(), SerializeSettings());
        return;
    case 2:
        StorageUtil.WriteSBytes(FpsSettingsModule.moduleName, SerializeSettings());
        return;
    case 4:
        if (b is BoolHolder bh) {
            QualitySettings.vSyncCount = bh.value ? 1 : 0;
        }
        return;
    case 3:
        break;
    default:
        return;
    }
    StorageUtil.SaveText(GetCurrentFpsLabel());
    sbyte[] data = StorageUtil.ReadSBytes(FpsSettingsModule.moduleName);
    if (data != null) {
        LoadSettings(data);
        return;
    }
    int targetFps = 35;
    if ((int)Application.platform != 11 && (int)Application.platform != 8) {
        targetFps = 60;
    }
    Application.targetFrameRate = targetFps;
    QualitySettings.vSyncCount = 0;
    return;
}

// RVA: 0x3EBE90 Offset: 0x3EAA90 VA: 0x103EBE90
public sbyte[] SerializeSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteInt3(Application.targetFrameRate);
    writer.WriteInt(QualitySettings.vSyncCount);
    return writer.ToBytes();
}

// RVA: 0x3EC210 Offset: 0x3EAE10 VA: 0x103EC210
public void SetFpsIndex(int a) {
    syncToDisplay = true;
    Application.targetFrameRate = a;
    QualitySettings.vSyncCount = 0;
    return;
}

// RVA: 0x3EC040 Offset: 0x3EAC40 VA: 0x103EC040
public void ApplyFps() {
    try {
        if (syncToDisplay == false) {
            string label = GetCurrentFpsLabel();
            sbyte[] data = StorageUtil.ReadSBytes(label);
            if (data == null) {
                data = StorageUtil.ReadSBytes(FpsSettingsModule.moduleName);
            }
            if (data != null) {
                LoadSettings(data);
            }
        }
        return;
    } catch { }
}

// RVA: 0x3EC100 Offset: 0x3EAD00 VA: 0x103EC100
public void RefreshOptions() {
    sbyte[] data = StorageUtil.ReadSBytes(FpsSettingsModule.moduleName);
    if (data != null) {
        LoadSettings(data);
        return;
    }
    int targetFps = 60;
    if ((int)Application.platform != 11 && (int)Application.platform != 8) {
        targetFps = 120;
    }
    Application.targetFrameRate = targetFps;
    QualitySettings.vSyncCount = 0;
    return;
}
}


