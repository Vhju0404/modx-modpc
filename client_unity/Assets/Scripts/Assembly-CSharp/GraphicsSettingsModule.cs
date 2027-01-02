// GraphicsSettingsModule — MOD X - H TEAM (ModX_Game).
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


public class GraphicsSettingsModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static GraphicsSettingsModule instance = new GraphicsSettingsModule(); // 0x0
public static string moduleName = "auto_graphic"; // 0x4
public int selectedPart; // 0x8
public int selectedColor; // 0xC
public bool enabled; // 0x10
public FloatHolder[] colorValuesA; // 0x14
public FloatHolder[] colorValuesB; // 0x18

// Methods

// RVA: 0x3EEF70 Offset: 0x3EDB70 VA: 0x103EEF70
public void ApplyColor(int a) {
  if (enabled == false) {
    selectedPart = a;
    GameCanvas.lowGraphic = 0 < a;
    Panel.graphics = (GameCanvas.lowGraphic ? 1 : 0);
  }
  return;
}

// RVA: 0x3EE9A0 Offset: 0x3ED5A0 VA: 0x103EE9A0
public string BuildSettingFileName() {
    Char me = Char.GetChar();
    return (me != null ? me.GetIdText() : string.Empty) + "_" + moduleName;
}

// RVA: 0x3EF430 Offset: 0x3EE030 VA: 0x103EF430
public float GetAlpha() {
    return colorValuesB[3].value;
}

// RVA: 0x3EF4C0 Offset: 0x3EE0C0 VA: 0x103EF4C0
public float GetBrightness() {
    return colorValuesB[6].value;
}

// RVA: 0x3EF010 Offset: 0x3EDC10 VA: 0x103EF010
public void SelectPart(int a) {
  selectedPart = a;
  GameCanvas.lowGraphic = 0 < a;
  Panel.graphics = (GameCanvas.lowGraphic ? 1 : 0);
  enabled = 1 != 0;
  return;
}

// RVA: 0x3EE100 Offset: 0x3ECD00 VA: 0x103EE100 Slot: 5
public void perform(int a, object b) {
    string var1;
    sbyte[] num2;
    sbyte[] var3;
  if (a == 1) {
    var1 = BuildSettingFileName();
    var3 = SerializeSettings();
    StorageUtil.WriteSBytes(var1, var3);
  }
  else {
    if (a == 2) {
      var1 = GraphicsSettingsModule.moduleName;
      var3 = SerializeSettings();
      StorageUtil.WriteSBytes(var1, var3);
      return;
    }
    if (a == 3) {
      var1 = BuildSettingFileName();
      StorageUtil.SaveText(var1);
      num2 = StorageUtil.ReadSBytes(GraphicsSettingsModule.moduleName);
      if (num2 == null) {
        selectedColor = 5;
        ApplyColor(0);
      }
      else {
        LoadSettings(num2);
      }
      if (Main.isResBase != false) {
        selectedColor = 6;
      }
      var1 = "Đổi Khu Vực Hoặc Lưu Cài Đặt Rồi Khởi Động Lại Game Để Load Dữ Liệu";
      GameCanvas.ShowInfo(var1);
      return;
    }
  }
  return;
}

// RVA: 0x3EF400 Offset: 0x3EE000 VA: 0x103EF400
public float GetBlue() {
    return colorValuesB[2].value;
}

// RVA: 0x3EF210 Offset: 0x3EDE10 VA: 0x103EF210
public float GetValue() {
    if (Main.isResBase || !Main.isPC) {
        return 0f;
    }
    switch (selectedColor) {
    case 1:
        return 0.55f;
    case 2:
        return 0.7f;
    case 3:
        return 0.1f;
    case 4:
        return 0.35f;
    case 5:
        return 0.95f;
    default:
        return 0f;
    }
}

// RVA: 0x3EEC00 Offset: 0x3ED800 VA: 0x103EEC00
public sbyte[] SerializeSettings() {
    DataOutputStream packetWriter = new DataOutputStream();
    packetWriter.WriteInt(selectedPart);
    packetWriter.WriteInt(selectedColor);
    packetWriter.WriteInt(colorValuesA.Length);
    for (int i = 0; i < colorValuesA.Length; i++) {
        packetWriter.WriteFloat(colorValuesA[i].value);
    }
    packetWriter.WriteInt(colorValuesB.Length);
    for (int j = 0; j < colorValuesB.Length; j++) {
        packetWriter.WriteFloat(colorValuesB[j].value);
    }
    return packetWriter.ToBytes();
}

// RVA: 0x3EEE50 Offset: 0x3EDA50 VA: 0x103EEE50
public void SaveAndApply() {
    try {
        sbyte[] num1;
      num1 = StorageUtil.ReadSBytes(GraphicsSettingsModule.moduleName);
      if (num1 != null) {
        LoadSettings(num1);
      }
      else {
        ApplyColor(0);
      }
    } catch { }
    if (Main.isResBase) {
        selectedColor = 6;
    }
}

// RVA: 0x3EF0B0 Offset: 0x3EDCB0 VA: 0x103EF0B0
public int GetColorIndex(int a) {
  if (Main.isResBase == false) {
    if (a == 0x165b56) {
      switch (selectedColor) {
      case 1:
        return 0xe77290;
      case 2:
        return 0x68228b;
      case 3:
        return 0x6400;
      case 4:
        return 0x664400;
      case 5:
        return 0x104e8b;
      default:
        return 0x165b56;
      }
    }
    if (a == 0x52aa9d) {
      switch (selectedColor) {
      case 1:
        return 0xda9fb5;
      case 2:
        return 0xb23aee;
      case 3:
        return 0x8b00;
      case 4:
        return 0x987b55;
      case 5:
        return 0x1c86ee;
      default:
        return 0x52aa9d;
      }
    }
    if (a == 0x5ac5bf) {
      switch (selectedColor) {
      case 1:
        return 0xff0099;
      case 2:
        return 0xbf3eff;
      case 3:
        return 0x228b22;
      case 4:
        return 0x664400;
      case 5:
    switchD_103ef11e_caseD_5:
        return 0x1c86ee;
      default:
        return 0x5ac5bf;
      }
    }
  }
  else if (a == 0x165b56) {
    switchD_103ef11e_caseD_4:
    a = 0x664400;
  }
  else if (a == 0x52aa9d) {
    return 0x987b55;
  }
  return a;
}

// RVA: 0x3EED50 Offset: 0x3ED950 VA: 0x103EED50
public void ReloadAndApply() {
    try {
        string var1;
        sbyte[] num2;
      var1 = BuildSettingFileName();
      num2 = StorageUtil.ReadSBytes(var1);
      if (num2 == null) {
        num2 = StorageUtil.ReadSBytes(GraphicsSettingsModule.moduleName);
        if (num2 == null) {
          return;
        }
      }
      LoadSettings(num2);
      return;

    } catch { }
}

// RVA: 0x3EF2E0 Offset: 0x3EDEE0 VA: 0x103EF2E0
public float GetChannel(int a) {
    try {
        if (a < 0) {
            return 0f;
        }
        return colorValuesA[a].value;

    } catch { }
    return 0f;
}

// RVA: 0x3EDF80 Offset: 0x3ECB80 VA: 0x103EDF80
public GraphicsSettingsModule() {
    bool isMobile = Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
    selectedColor = isMobile ? 0 : 5;
    colorValuesA = new FloatHolder[30];
    colorValuesB = new FloatHolder[8];
    for (int i = 0; i < colorValuesA.Length; i++) {
        colorValuesA[i] = new FloatHolder();
    }
    for (int j = 0; j < colorValuesB.Length; j++) {
        colorValuesB[j] = new FloatHolder();
    }
}

// RVA: 0x3EF3A0 Offset: 0x3EDFA0 VA: 0x103EF3A0
public float GetRed() {
    return colorValuesB[0].value;
}

// RVA: 0x3EE290 Offset: 0x3ECE90 VA: 0x103EE290 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new ConfigPickerItem());
    list.Add(new UiColorPickerItem());
    list.Add(new FloatValueItem("Màu Đầu Nhân Vật", colorValuesB[0]));
    list.Add(new FloatValueItem("Màu Thân Nhân Vật", colorValuesB[1]));
    list.Add(new FloatValueItem("Màu Chân Nhân Vật", colorValuesB[2]));
    list.Add(new FloatValueItem("Màu Aura Nhân Vật", colorValuesB[3]));
    list.Add(new FloatValueItem("Màu Hào Quang Nhân Vật", colorValuesB[4]));
    list.Add(new FloatValueItem("Màu Danh Hiệu Nhân Vật", colorValuesB[5]));
    list.Add(new FloatValueItem("Màu Thú Cưỡi Nhân Vật", colorValuesB[6]));
    list.Add(new FloatValueItem("Màu Đeo Lưng Nhân Vật", colorValuesB[7]));
    if (GameScr.templateById != null) {
        if (GraphicsSettingsClosure.cachedPredicate == null) {
            GraphicsSettingsClosure.cachedPredicate = new Func<SkillTemplate, bool>(GraphicsSettingsClosure.instance.MatchesEntry);
        }
        System.Collections.Generic.IEnumerable<SkillTemplate> filteredTemplates = System.Linq.Enumerable.Where(GameScr.templateById.Values, GraphicsSettingsClosure.cachedPredicate);
        if (GraphicsSettingsClosure.cachedSelector == null) {
            GraphicsSettingsClosure.cachedSelector = new Func<SkillTemplate, sbyte>(GraphicsSettingsClosure.instance.GetEntryKey);
        }
        List<SkillTemplate> templates = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderBy(filteredTemplates, GraphicsSettingsClosure.cachedSelector));
        for (int i = 0; i < templates.Count; i++) {
            SkillTemplate template = templates[i];
            if (template != null && template.type >= 0 && template.type < colorValuesA.Length) {
                list.Add(new FloatValueItem("Màu " + template.name, colorValuesA[template.type]));
            }
        }
    }
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 1));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 2));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 3));
    DialogWindow.instance.Show("Cài Đặt Đồ Họa", -220, 175, list);
}

// RVA: 0x3EDEE0 Offset: 0x3ECAE0 VA: 0x103EDEE0
static GraphicsSettingsModule() { }

// RVA: 0x3EF4F0 Offset: 0x3EE0F0 VA: 0x103EF4F0
public float GetScale() {
    return colorValuesB[7].value;
}

// RVA: 0x3EF490 Offset: 0x3EE090 VA: 0x103EF490
public float GetSaturation() {
    return colorValuesB[5].value;
}

// RVA: 0x3EEA60 Offset: 0x3ED660 VA: 0x103EEA60
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream num3;
        sbyte ch2;
        int var4;
      num3 = new DataInputStream(a);
      ch2 = num3.ReadSByte();
      ApplyColor((int)ch2);
      ch2 = num3.ReadSByte();
      selectedColor = (int)ch2;
      ch2 = num3.ReadSByte();
      for (var4 = 0; var4 < (int)ch2; var4 = var4 + 1) {
        float val = num3.ReadFloat();
        if (var4 < colorValuesA.Length) colorValuesA[var4].value = val;
      }
      ch2 = num3.ReadSByte();
      for (var4 = 0; var4 < (int)ch2; var4 = var4 + 1) {
        float val = num3.ReadFloat();
        if (var4 < colorValuesB.Length) colorValuesB[var4].value = val;
      }
    } catch { }
}

// RVA: 0x3EF460 Offset: 0x3EE060 VA: 0x103EF460
public float GetHue() {
    return colorValuesB[4].value;
}

// RVA: 0x3EF3D0 Offset: 0x3EDFD0 VA: 0x103EF3D0
public float GetGreen() {
    return colorValuesB[1].value;
}
}


