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


public class AutoBackgroundModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoBackgroundModule instance = new AutoBackgroundModule(); // 0x0
public static string moduleName = "auto_background"; // 0x4
public BoolHolder flagHideGameBackground = new BoolHolder(); // 0x8
public TField linkInput; // 0xC
public List<Image> backgrounds = new List<Image>(); // 0x10
public string currentLink; // 0x14
public long lastCheckTime; // 0x18
public int backgroundIndex; // 0x20

// Methods

// RVA: 0x3DD040 Offset: 0x3DBC40 VA: 0x103DD040
public void StartDownload() {
    try {
    sbyte[] saved = StorageUtil.ReadSBytes(moduleName);
    if (saved != null)
    {
        LoadSettings(saved);
    }
    if (!((AutoController)(object)AutoController.instance).isPcPlatform)
    {
        sbyte[] bgData = StorageUtil.ReadSBytes("background_image");
        if (bgData != null)
        {
            Image img = Image.FromBytes2(ByteConverter.ToBytes(bgData));
            if (img != null)
            {
                backgrounds.Add(img);
            }
        }
        return;
    }
    DirectoryInfo dir = new DirectoryInfo("Backgrounds");
    if (!dir.Exists)
    {
        return;
    }
    FileInfo[] files = dir.GetFiles();
    for (int i = 0; i < files.Length; i++)
    {
        try
        {
            Image img = Image.FromBytes2(File.ReadAllBytes(string.Concat("Backgrounds\\", files[i].Name)));
            if (img != null)
            {
                backgrounds.Add(img);
            }
        }
        catch
        {
        }
    }
    } catch {
    }
}

// RVA: 0x3DCE70 Offset: 0x3DBA70 VA: 0x103DCE70 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new ToggleOptionItem("Ẩn Background Của Game", flagHideGameBackground, 1, this, flagHideGameBackground));
    if (!((AutoController)(object)AutoController.instance).isPcPlatform)
    {
        list.Add(new EditableValueItem("Link Drive:", linkInput));
    }
    DialogWindow.instance.Show("Background Setting", 0xff, 0x50, list);
}

// RVA: 0x3DD350 Offset: 0x3DBF50 VA: 0x103DD350
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        flagHideGameBackground.value = reader.ReadBool();
        linkInput.SetText(reader.ReadString());
    } catch {}
}

// RVA: 0x3DC780 Offset: 0x3DB380 VA: 0x103DC780
static AutoBackgroundModule() { }

// RVA: 0x3DCB00 Offset: 0x3DB700 VA: 0x103DCB00 Slot: 5
public void perform(int a, object b) {
    AutoBackgroundDownloadState state = new AutoBackgroundDownloadState();
    state.module = this;
    if (a == 1)
    {
        StorageUtil.WriteSBytes(moduleName, SerializeSettings());
        return;
    }
    if (a == 2)
    {
        SubmitIconButton button = (SubmitIconButton)b;
        button.setFocused(false);
        try {
            string[] parts = button.text.Trim().Split('/', StringSplitOptions.None);
            state.url = parts[parts.Length - 2];
            TimeUtils.RunActionDelayed(new Action(state.DownloadBackgroundImage));
            GameCanvas.ShowInfo("Đã Bắt Đầu Tài Hình Ảnh. Vui Lòng Chờ Trong Giây Lát!");
            StorageUtil.WriteSBytes(moduleName, SerializeSettings());
        } catch {
            button.SetText(string.Empty);
            GameScr.ds_hvx.HandleSystemMessage("Link Tải Ảnh Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
        }
        return;
    }
    if (a == 3)
    {
        flagHideGameBackground.OnChanged();
        StorageUtil.WriteSBytes(moduleName, SerializeSettings());
        return;
    }
}

// RVA: 0x3DC980 Offset: 0x3DB580 VA: 0x103DC980
public AutoBackgroundModule() {
    SubmitIconButton button = new SubmitIconButton(this, 2);
    button.hintText = "link drive";
    button.width = 0xb4;
    button.height = mScreen.ITEM_HEIGHT + 2;
    button.inputType = TField.TYPE_ANY;
    button.maxLength = 500;
    linkInput = button.SetText(currentLink);
}

// RVA: 0x3DD460 Offset: 0x3DC060 VA: 0x103DD460
public Image GetBackgroundImage() {
    if (backgrounds.Count == 0)
    {
        return null;
    }
    if (backgrounds.Count == 1)
    {
        return backgrounds[0];
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    if (lastCheckTime < now)
    {
        int idx = backgroundIndex + 1;
        lastCheckTime = now + 60000;
        backgroundIndex = idx;
        if (backgrounds.Count <= idx)
        {
            backgroundIndex = 0;
        }
    }
    if (backgroundIndex < 0 || backgroundIndex >= backgrounds.Count)
    {
        backgroundIndex = 0;
    }
    return backgrounds[backgroundIndex];
}

// RVA: 0x3DD2D0 Offset: 0x3DBED0 VA: 0x103DD2D0
public sbyte[] SerializeSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteBool(flagHideGameBackground.value);
    writer.WriteString(linkInput != null && linkInput.text != null ? linkInput.text : string.Empty);
    return writer.ToBytes();
}
}


