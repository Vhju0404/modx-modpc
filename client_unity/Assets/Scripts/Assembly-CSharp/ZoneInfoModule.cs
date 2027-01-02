// ZoneInfoModule — MOD X - H TEAM (ModX_Game).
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


public class ZoneInfoModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static ZoneInfoModule instance = new ZoneInfoModule(); // 0x0
public static string settingsKey = "auto_screen"; // 0x4
public BoolHolder[] boolSettings; // 0x8
public int panelX; // 0xC
public int panelY; // 0x10

// Methods

// RVA: 0x1AB630 Offset: 0x1AA230 VA: 0x101AB630
public void LoadSettings(sbyte[] a) {
    try
    {
    DataInputStream reader = new DataInputStream(a);
    for (int i = 0; i < boolSettings.Length; i++) {
        boolSettings[i].value = reader.ReadBool();
    }
    return;
    }
    catch (Exception)
    {
    }
}

// RVA: 0x1AAAF0 Offset: 0x1A96F0 VA: 0x101AAAF0
static ZoneInfoModule() { }

// RVA: 0x1AADD0 Offset: 0x1A99D0 VA: 0x101AADD0 Slot: 5
public void perform(int a, object b) {
    switch (a) {
    case 1:
        BuildZoneList();
        break;
    case 2:
        StorageUtil.WriteSBytes(GetCharKey(), SaveSettings());
        return;
    case 3:
        StorageUtil.WriteSBytes(ZoneInfoModule.settingsKey, SaveSettings());
        return;
    case 4:
        StorageUtil.SaveText(GetCharKey());
        sbyte[] data = StorageUtil.ReadSBytes(ZoneInfoModule.settingsKey);
        if (data != null) {
            LoadSettings(data);
            return;
        }
        break;
    case 5:
        try
        {
            foreach (CharStatusPanel item in ((AutoController)(object)AutoController.instance).jlItems) {
                item.BuildStatusText();
            }
        }
        finally
        {
        }
        return;
    }
    return;
}

// RVA: 0x1AB8D0 Offset: 0x1AA4D0 VA: 0x101AB8D0
public void BuildZoneList() {
    List<CharStatusPanel> items = new List<CharStatusPanel>();
    int i = 0;
    while (true) {
        if (GameScr.ll_hpz.Size() <= i) {
            break;
        }
        Char ch = (Char)GameScr.ll_hpz.Get(i);
        if (!ch.hasRedName) {
            if (ch.nameFlagDollar || ch.nameFlagHash) {
                if (boolSettings[4].value) {
                    items.Add(new CharStatusPanel(ch));
                }
            }
            else if (!ch.isAutoTarget) {
                bool add = false;
                if (ch.planet == 0) {
                    if (boolSettings[1].value) {
                        add = true;
                    }
                }
                else if (ch.planet == 1) {
                    if (boolSettings[2].value) {
                        add = true;
                    }
                }
                else if (ch.planet == 2) {
                    if (boolSettings[3].value) {
                        if (!boolSettings[8].value) {
                            add = true;
                        }
                        else {
                            if (Char.GetChar().clan == null) {
                                add = true;
                            }
                            else if (Char.GetChar().clan.ID != ch.clanId) {
                                add = true;
                            }
                        }
                    }
                }
                if (add) {
                    items.Add(new CharStatusPanel(ch));
                }
            }
        }
        else if (boolSettings[0].value) {
            items.Add(new CharStatusPanel(ch));
        }
        i = i + 1;
    }
    if (JlSelectorCache.cachedDelegate12_0 == null) {
        JlSelectorCache.cachedDelegate12_0 = JlSelectorCache.instance.JlMatches;
    }
    System.Linq.IOrderedEnumerable<CharStatusPanel> sorted = System.Linq.Enumerable.OrderByDescending(items, JlSelectorCache.cachedDelegate12_0);
    if (JlSelectorCache.cachedDelegate12_1 == null) {
        JlSelectorCache.cachedDelegate12_1 = JlSelectorCache.instance.GetJlIntKey;
    }
    sorted = System.Linq.Enumerable.ThenByDescending(sorted, JlSelectorCache.cachedDelegate12_1);
    if (JlSelectorCache.cachedDelegate12_2 == null) {
        JlSelectorCache.cachedDelegate12_2 = JlSelectorCache.instance.GetJlLongKey;
    }
    sorted = System.Linq.Enumerable.ThenByDescending(sorted, JlSelectorCache.cachedDelegate12_2);
    ((AutoController)(object)AutoController.instance).jlItems = System.Linq.Enumerable.ToList(sorted);
    return;
}

// RVA: 0x1AB730 Offset: 0x1AA330 VA: 0x101AB730
public sbyte[] SaveSettings() {
    DataOutputStream writer = new DataOutputStream();
    for (int i = 0; i < boolSettings.Length; i++) {
        writer.WriteBool(boolSettings[i].value);
    }
    return writer.ToBytes();
}

// RVA: 0x1AB060 Offset: 0x1A9C60 VA: 0x101AB060 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> items = new List<UIWidget>();
    items.Add(new ToggleOptionItem("Danh Sách Boss Trong Khu", boolSettings[0], 1, this, null));
    items.Add(new ToggleOptionItem("Danh Sách Trái Đất Trong Khu", boolSettings[1], 1, this, null));
    items.Add(new ToggleOptionItem("Danh Sách Namếc Trong Khu", boolSettings[2], 1, this, null));
    items.Add(new ToggleOptionItem("Danh Sách Xayda Trong Khu", boolSettings[3], 1, this, null));
    items.Add(new ToggleOptionItem("Danh Sách Đệ Tử Trong Khu", boolSettings[4], 1, this, null));
    items.Add(new ToggleOptionItem("Ẩn Danh Sách Bang Trong Khu", boolSettings[8], 1, this, null));
    items.Add(new ToggleOptionItem("Ẩn Người Chơi Khác", boolSettings[5]));
    items.Add(new ToggleOptionItem("Ẩn Pet", boolSettings[6]));
    items.Add(new ToggleOptionItem("Font Chữ Lớn", boolSettings[7], 5, this, null));
    items.Add(new ToggleOptionItem("Hiển thị thời gian", boolSettings[9]));
    items.Add(new ToggleOptionItem("Chuyển sang thanh mục tiêu mới", boolSettings[10]));
    items.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 2));
    items.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 3));
    items.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 4));
    DialogWindow.instance.Show("Cài Đặt Hiển Thị", -200, 190, items);
    return;
}

// RVA: 0x1ABE60 Offset: 0x1AAA60 VA: 0x101ABE60
public bool IsTrackedBoss(Char a) {
    if (boolSettings[5].value) {
        return !a.me;
    }
    if (!boolSettings[6].value) {
        return false;
    }
    return a.isAutoTarget;
}

// RVA: 0x1AB7D0 Offset: 0x1AA3D0 VA: 0x101AB7D0
public void PersistSettings() {
    try
    {
        sbyte[] num2 = StorageUtil.ReadSBytes(GetCharKey());
        if (num2 == null)
        {
            num2 = StorageUtil.ReadSBytes(ZoneInfoModule.settingsKey);
            if (num2 == null)
            {
                return;
            }
        }
        LoadSettings(num2);
    }
    catch (Exception)
    {
    }
}

// RVA: 0x1AB570 Offset: 0x1AA170 VA: 0x101AB570
public string GetCharKey() {
    return string.Concat(Char.GetChar().GetIdText(), "_", ZoneInfoModule.settingsKey);
}

// RVA: 0x1AACB0 Offset: 0x1A98B0 VA: 0x101AACB0
public ZoneInfoModule() {
    boolSettings = new BoolHolder[11];
    panelX = 140;
    panelY = 7;
    bool isMobile = Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
    for (int i = 0; i < boolSettings.Length; i++) {
        boolSettings[i] = new BoolHolder(isMobile ? (i == 0) : (i < 5));
    }
    boolSettings[9].value = !isMobile;
    return;
}
}


