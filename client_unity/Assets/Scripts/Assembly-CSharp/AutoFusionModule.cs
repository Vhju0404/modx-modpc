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


public class AutoFusionModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoFusionModule instance = new AutoFusionModule(); // 0x0
public static string moduleName = "fusion-time"; // 0x4
public static string autoFusionTimerKey = "auto-fusion"; // 0x8
public static string globalStorageKey = "auto_fusion"; // 0xC
public BoolHolder flagAutoFusion; // 0x8
public BoolHolder flagPetGoHome; // 0xC
public BoolHolder flagHideFusionEffect; // 0x10
public BoolHolder flagFusionByHp; // 0x14
public IntHolder hpThreshold; // 0x18
public LongHolder lastFusionTime; // 0x1C
public BoolHolder flagFusionByTime; // 0x20
public IntHolder fusionDelaySec; // 0x24
public IntHolder splitDelaySec; // 0x28
public TField hpInput; // 0x2C
public TField fusionDelayInput; // 0x30
public TField splitDelayInput; // 0x34
public TField unfuseDelayInput; // 0x38
public float lastFusionActionTime; // 0x3C

// Methods

// RVA: 0x3ED6D0 Offset: 0x3EC2D0 VA: 0x103ED6D0
public bool ShouldFusion() {
    Char c = Char.GetChar();
    Service svc = Service.GetInstance();
    if (c == null || c.arrItemBag == null || svc == null) {
        return false;
    }
    Item[] items = c.arrItemBag;
    for (int i = 0; i < items.Length; i++) {
        Item item = items[i];
        if (item != null && item.template != null) {
            if (item.template.id == 454 || item.template.id == 921 || item.template.id == 1884) {
                lastFusionActionTime = Time.unscaledTime;
                svc.useItem(0, 1, (sbyte)item.indexUI, -1);
                return true;
            }
        }
    }
    return false;
}

// RVA: 0x3ED640 Offset: 0x3EC240 VA: 0x103ED640
public void DoFusion() {
    Char c = Char.GetChar();
    if (c == null) {
        return;
    }
    bool fused = c.isMoving;
    bool should = ShouldFusion();
    if (fused && should) {
        if (flagPetGoHome.value) {
            Service svc = Service.GetInstance();
            if (svc != null) {
                svc.setPetStatus(3);
            }
        }
    }
}

// RVA: 0x3ED910 Offset: 0x3EC510 VA: 0x103ED910
public sbyte[] SerializeSettings() {
    DataOutputStream packetWriter = new DataOutputStream();
    packetWriter.WriteBool(flagPetGoHome.value);
    packetWriter.WriteBool(flagHideFusionEffect.value);
    packetWriter.WriteInt3(hpThreshold.value);
    packetWriter.WriteLong(lastFusionTime.value);
    packetWriter.WriteBool(flagFusionByTime.value);
    packetWriter.WriteInt3(fusionDelaySec.value);
    packetWriter.WriteInt3(splitDelaySec.value);
    packetWriter.WriteBool(flagFusionByHp.value);
    AutoSettingsPersistHelper.AppendFusionFlags(packetWriter, this);
    return packetWriter.ToBytes();
}

// RVA: 0x3ED1B0 Offset: 0x3EBDB0 VA: 0x103ED1B0 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    ToggleOptionItem item1 = new ToggleOptionItem("Cho Đệ Về Nhà", flagPetGoHome);
    item1.enabled = true;
    list.Add(item1);
    ToggleOptionItem item2 = new ToggleOptionItem("Tự Động Hợp Thể", flagAutoFusion, 9, this, null);
    item2.enabled = true;
    list.Add(item2);
    ToggleOptionItem item3 = new ToggleOptionItem("Ẩn Hiệu Ứng HT", flagFusionByHp);
    item3.enabled = true;
    list.Add(item3);
    ToggleOptionItem item4 = new ToggleOptionItem("Hợp Thể Theo HP", flagHideFusionEffect);
    item4.enabled = true;
    list.Add(item4);
    list.Add(new ToggleOptionItem("Hợp Thể Theo Thời Gian", flagFusionByTime, 1, this, null));
    list.Add(new EditableValueItem("Hợp Thể Khi HP Dưới:", hpInput));
    list.Add(new EditableValueItem("Hợp Thể Khi %HP Dưới:", fusionDelayInput));
    list.Add(new EditableValueItem("Hợp Thể Sau (Giây):", splitDelayInput));
    list.Add(new EditableValueItem("Tách Hợp Thể Sau (Giây):", unfuseDelayInput));
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 6));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 7));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 8));
    DialogWindow.instance.Show("Auto Hợp Thể", -200, 220, list);
}

// RVA: 0x3ED890 Offset: 0x3EC490 VA: 0x103ED890
public void CheckTimers() {
  DelayTimerManager.instance.RemoveTimer(moduleName);
}

// RVA: 0x3ED7C0 Offset: 0x3EC3C0 VA: 0x103ED7C0
public void DoSplit() {
    ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(moduleName, 1000f, new Action(onFusionTimerTick));
}

// RVA: 0x3EC270 Offset: 0x3EAE70 VA: 0x103EC270
public void Update() {
    if (!flagHideFusionEffect.value) {
        return;
    }
    Char c = Char.GetChar();
    if (c == null || c.isMoving) {
        return;
    }
    if (Time.unscaledTime < lastFusionActionTime + 1f) {
        return;
    }
    if (c.cHP < lastFusionTime.value) {
        ShouldFusion();
        return;
    }
    if (c.cMaxHP <= 0) {
        return;
    }
    long hpPercent = c.cHP * 100 / c.cMaxHP;
    if (hpThreshold.value <= hpPercent) {
        return;
    }
    ShouldFusion();
}

// RVA: 0x3EDCC0 Offset: 0x3EC8C0 VA: 0x103EDCC0
public void RefreshSettings() {
    try {
        sbyte[] data = StorageUtil.ReadSBytes(BuildStatusText());
        if (data == null) {
            data = StorageUtil.ReadSBytes(globalStorageKey);
            if (data == null) {
                return;
            }
        }
        LoadSettings(data);

    } catch { }
}

// RVA: 0x3EC3F0 Offset: 0x3EAFF0 VA: 0x103EC3F0
static AutoFusionModule() { }

// RVA: 0x3EC270 Offset: 0x3EAE70 VA: 0x103EC270
public void OnUpdate() {
    Update();
}

[CompilerGenerated]
// RVA: 0x3EDDC0 Offset: 0x3EC9C0 VA: 0x103EDDC0
private void onFusionTimerTick() {
    Char c = Char.GetChar();
    if (c == null) {
        return;
    }
    if (!c.isMoving) {
        if ((float)fusionDelaySec.value < Time.unscaledTime - lastFusionActionTime) {
            ShouldFusion();
        }
    }
    else {
        if ((float)splitDelaySec.value < Time.unscaledTime - lastFusionActionTime) {
            ShouldFusion();
        }
    }
}

// RVA: 0x3EC950 Offset: 0x3EB550 VA: 0x103EC950 Slot: 5
public void perform(int a, object b) {
    switch (a) {
    case 1:
        if (!flagFusionByTime.value) {
            ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(moduleName);
            return;
        }
        ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(moduleName, 1000f, new Action(onFusionTimerTick));
        return;
    case 2: {
        SubmitIconButton input = b as SubmitIconButton;
        if (input == null) return;
        input.setFocused(false);
        long parsed;
        if (!long.TryParse(input.text, out parsed)) {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        lastFusionTime.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Hợp Thể Khi HP Dưới: " + lastFusionTime.value.ToString("N0"), 0);
        return;
    }
    case 3: {
        SubmitIconButton input = b as SubmitIconButton;
        if (input == null) return;
        input.setFocused(false);
        int parsed;
        if (!int.TryParse(input.text, out parsed)) {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        hpThreshold.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Hợp Thể Khi HP Dưới: " + hpThreshold.value.ToString() + "%", 0);
        return;
    }
    case 4: {
        SubmitIconButton input = b as SubmitIconButton;
        if (input == null) return;
        input.setFocused(false);
        int parsed;
        if (!int.TryParse(input.text, out parsed)) {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        fusionDelaySec.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Hợp Thể Sau " + fusionDelaySec.value.ToString() + " Giây (Kể Từ Lần Tách Hợp Thể Gần Nhất)", 0);
        return;
    }
    case 5: {
        SubmitIconButton input = b as SubmitIconButton;
        if (input == null) return;
        input.setFocused(false);
        int parsed;
        if (!int.TryParse(input.text, out parsed)) {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        splitDelaySec.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Tách Hợp Thể Sau " + splitDelaySec.value.ToString() + " Giây (Kể Từ Lần Hợp Thể Gần Nhất)", 0);
        return;
    }
    case 6: {
        long hpVal;
        int hpPct, fDelay, sDelay;
        if (hpInput != null && long.TryParse(hpInput.text, out hpVal)) lastFusionTime.value = hpVal;
        if (fusionDelayInput != null && int.TryParse(fusionDelayInput.text, out hpPct)) hpThreshold.value = hpPct;
        if (splitDelayInput != null && int.TryParse(splitDelayInput.text, out fDelay)) fusionDelaySec.value = fDelay;
        if (unfuseDelayInput != null && int.TryParse(unfuseDelayInput.text, out sDelay)) splitDelaySec.value = sDelay;
        StorageUtil.WriteSBytes(BuildStatusText(), SerializeSettings());
        return;
    }
    case 7: {
        long hpVal;
        int hpPct, fDelay, sDelay;
        if (hpInput != null && long.TryParse(hpInput.text, out hpVal)) lastFusionTime.value = hpVal;
        if (fusionDelayInput != null && int.TryParse(fusionDelayInput.text, out hpPct)) hpThreshold.value = hpPct;
        if (splitDelayInput != null && int.TryParse(splitDelayInput.text, out fDelay)) fusionDelaySec.value = fDelay;
        if (unfuseDelayInput != null && int.TryParse(unfuseDelayInput.text, out sDelay)) splitDelaySec.value = sDelay;
        StorageUtil.WriteSBytes(globalStorageKey, SerializeSettings());
        return;
    }
    case 8: {
        StorageUtil.SaveText(BuildStatusText());
        sbyte[] data = StorageUtil.ReadSBytes(globalStorageKey);
        if (data == null) {
            return;
        }
        LoadSettings(data);
        UpdTouch_NewUI();
        return;
    }
    case 9:
        if (!flagAutoFusion.value) {
            ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(autoFusionTimerKey);
            return;
        }
        ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(autoFusionTimerKey, 2000f, new Action(onAutoFusionTick));
        return;
    }
}

// RVA: 0x3EDA30 Offset: 0x3EC630 VA: 0x103EDA30
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream packetReader = new DataInputStream(a);
        flagPetGoHome.value = packetReader.ReadBool();
        flagHideFusionEffect.value = packetReader.ReadBool();
        hpThreshold.value = packetReader.read();
        lastFusionTime.value = packetReader.ReadLong();
        flagFusionByTime.value = packetReader.ReadBool();
        fusionDelaySec.value = packetReader.read();
        splitDelaySec.value = packetReader.read();
        hpInput.SetText(lastFusionTime.value.ToString());
        fusionDelayInput.SetText(hpThreshold.value.ToString());
        splitDelayInput.SetText(fusionDelaySec.value.ToString());
        unfuseDelayInput.SetText(splitDelaySec.value.ToString());
        flagFusionByHp.value = packetReader.ReadBool();
        AutoSettingsPersistHelper.ReadFusionFlags(packetReader, this);

    } catch { }
}

// RVA: 0x3EC4E0 Offset: 0x3EB0E0 VA: 0x103EC4E0
public AutoFusionModule() {
    flagAutoFusion = new BoolHolder();
    flagPetGoHome = new BoolHolder(true);
    flagHideFusionEffect = new BoolHolder();
    flagFusionByHp = new BoolHolder(true);
    hpThreshold = new IntHolder(10);
    lastFusionTime = new LongHolder(10);
    flagFusionByTime = new BoolHolder();
    fusionDelaySec = new IntHolder(60);
    splitDelaySec = new IntHolder(60);
    SubmitIconButton hpButton = new SubmitIconButton(this, 2);
    hpButton.hintText = "hp";
    hpButton.width = 80;
    hpButton.height = mScreen.ITEM_HEIGHT + 2;
    hpButton.inputType = TField.TYPE_NUMERIC;
    hpButton.maxLength = 11;
    hpInput = hpButton.SetText(lastFusionTime.value.ToString());
    SubmitIconButton hpThresholdButton = new SubmitIconButton(this, 3);
    hpThresholdButton.hintText = "%hp";
    hpThresholdButton.width = 60;
    hpThresholdButton.height = mScreen.ITEM_HEIGHT + 2;
    hpThresholdButton.inputType = TField.TYPE_NUMERIC;
    hpThresholdButton.maxLength = 3;
    fusionDelayInput = hpThresholdButton.SetText(hpThreshold.value.ToString());
    SubmitIconButton fusionDelayButton = new SubmitIconButton(this, 4);
    fusionDelayButton.hintText = "giây";
    fusionDelayButton.width = 60;
    fusionDelayButton.height = mScreen.ITEM_HEIGHT + 2;
    fusionDelayButton.inputType = TField.TYPE_NUMERIC;
    fusionDelayButton.maxLength = 5;
    splitDelayInput = fusionDelayButton.SetText(fusionDelaySec.value.ToString());
    SubmitIconButton splitDelayButton = new SubmitIconButton(this, 5);
    splitDelayButton.hintText = "giây";
    splitDelayButton.width = 60;
    splitDelayButton.height = mScreen.ITEM_HEIGHT + 2;
    splitDelayButton.inputType = TField.TYPE_NUMERIC;
    splitDelayButton.maxLength = 5;
    unfuseDelayInput = splitDelayButton.SetText(splitDelaySec.value.ToString());
}

[CompilerGenerated]
// RVA: 0x3EDE80 Offset: 0x3ECA80 VA: 0x103EDE80
private void onAutoFusionTick() {
    Char c = Char.GetChar();
    if (c != null && !c.isMoving) {
        ShouldFusion();
    }
}

// RVA: 0x3ED580 Offset: 0x3EC180 VA: 0x103ED580
public string BuildStatusText() {
    Char c = Char.GetChar();
    if (c == null) {
        return globalStorageKey;
    }
    return c.GetIdText() + "_" + globalStorageKey;
}
}


