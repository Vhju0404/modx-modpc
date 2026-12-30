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


public class AutoCloseModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoCloseModule instance = new AutoCloseModule(); // 0x0
public static string moduleName = "auto-close"; // 0x4
public BoolHolder[] conditionFlags = new BoolHolder[10]; // 0x8
public IntHolder disciplePowerThreshold = new IntHolder(180); // 0xC
public LongHolder onlineTimeLimit = new LongHolder(149000000L); // 0x10
public IntHolder hourMilestone = new IntHolder(3); // 0x14
public IntHolder minuteMilestone = new IntHolder(20); // 0x18
public bool anyItemMode; // 0x1C
public TField itemListInput; // 0x20
public List<KeyValuePair<int, int>> itemRequirements = new List<KeyValuePair<int, int>>(); // 0x24

// Methods

// RVA: 0x3E42E0 Offset: 0x3E2EE0 VA: 0x103E42E0
public void ParseSchedule(string a) {
    itemRequirements.Clear();
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    string[] parts = a.Split(',');
    for (int i = 0; i < parts.Length; i++)
    {
        string[] pair = parts[i].Split('-');
        itemRequirements.Add(new KeyValuePair<int, int>(int.Parse(pair[0]), int.Parse(pair[1])));
    }
}

[CompilerGenerated]
// RVA: 0x3E4830 Offset: 0x3E3430 VA: 0x103E4830
private void autoCheckTick() {
    Auto();
}

// RVA: 0x3E4490 Offset: 0x3E3090 VA: 0x103E4490
public bool CheckDisciplePower() {
    if (itemRequirements.Count == 0)
    {
        return false;
    }
    foreach (KeyValuePair<int, int> pair in itemRequirements)
    {
        if (pair.Value > ((AutoController)(object)AutoController.instance).GetCharValue(pair.Key))
        {
            return false;
        }
    }
    return true;
}

// RVA: 0x3E3570 Offset: 0x3E2170 VA: 0x103E3570
public AutoCloseModule() {
    for (int i = 0; i < conditionFlags.Length; i++)
    {
        conditionFlags[i] = new BoolHolder();
    }
    itemRequirements.Add(new KeyValuePair<int, int>(1868, 100));
    SubmitIconButton btn = new SubmitIconButton(this, 2);
    btn.hintText = "mỗi ItemID-SL cách nhau bằng dấu ','";
    btn.width = 0xa0;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_ANY;
    btn.maxLength = 500;
    itemListInput = btn.SetText(BuildScheduleText());
}

// RVA: 0x3E38A0 Offset: 0x3E24A0 VA: 0x103E38A0 Slot: 5
public void perform(int a, object b) {
    if (a == 1)
    {
        for (int i = 0; i < conditionFlags.Length; i++)
        {
            if (conditionFlags[i].value)
            {
                ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoCloseModule.moduleName, 1000f, new System.Action(autoCheckTick));
                return;
            }
        }
        ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoCloseModule.moduleName);
        return;
    }
    if (a == 5)
    {
        MaintenanceGuard.SaveToRms(this, true);
        return;
    }
    if (a == 6)
    {
        MaintenanceGuard.SaveToRms(this, false);
        return;
    }
    if (a == 7)
    {
        MaintenanceGuard.LoadFromRms(this, true);
        UpdTouch_NewUI();
        return;
    }
    SubmitIconButton field = null;
try {
        if (a == 2)
        {
            field = (SubmitIconButton)b;
            field.setFocused(false);
            ParseSchedule(field.text);
            GameCanvas.ShowInfo("Danh Sách ItemID:\n" + BuildScheduleText());
            return;
        }
    } catch {
        itemRequirements.Clear();
        if (field != null)
        {
            field.SetText(BuildScheduleText());
        }
        GameScr.ds_hvx.HandleSystemMessage("Danh Sách ItemID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
    }
}

// RVA: 0x3E3C30 Offset: 0x3E2830 VA: 0x103E3C30 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new SectionHeaderItem("Theo Bảo Trì"));
    list.Add(new ToggleOptionItem("Thoát Khi Sắp Bảo Trì", MaintenanceGuard.flagExitBeforeMaintenance));
    list.Add(new StepperIntItem("Còn Dưới (Phút) Thì Thoát", MaintenanceGuard.exitBeforeMinutes, MaintenanceGuard.MinExitBeforeMinutes, MaintenanceGuard.MaxExitBeforeMinutes, 1));
    list.Add(new StepperIntItem("Online Lại Sau Bảo Trì (Phút)", MaintenanceGuard.reloginAfterMinutes, MaintenanceGuard.MinReloginAfterMinutes, MaintenanceGuard.MaxReloginAfterMinutes, 1));
    list.Add(new SectionHeaderItem("Điều Kiện Tắt Game Khác"));
    list.Add(new ToggleOptionItem("Thoát Game Theo Sức Mạnh Đệ", conditionFlags[0], 1, this, null));
    list.Add(new ToggleOptionItem("Thoát Game Theo Thời Gian Online", conditionFlags[1], 1, this, null));
    list.Add(new ToggleOptionItem("Thoát Game Theo Mốc Thời Gian", conditionFlags[2], 1, this, null));
    list.Add(new ToggleOptionItem("Thoát Game Ngay Khi Có TB Bảo Trì", conditionFlags[3], 1, this, null));
    list.Add(new ToggleOptionItem("Thoát Game Khi Đủ Số Lượng Item (Tất Cả Cùng Đủ)", conditionFlags[4], 1, this, null));
    list.Add(new ToggleOptionItem("Thoát Game Khi Đủ Số Lượng Item (Chỉ Cần Đủ 1 Loại)", conditionFlags[5], 1, this, null));
    list.Add(new LongValueItem("Sức Mạnh Đệ Tử Vượt", 100, onlineTimeLimit));
    list.Add(new IntValueItem("Thời Gian Online (Phút)", 100, disciplePowerThreshold));
    list.Add(new IntValueItem("Mốc Giờ (theo 24h)", 100, hourMilestone));
    list.Add(new IntValueItem("Mốc Phút", 100, minuteMilestone));
    list.Add(new EditableValueItem("D/S ItemID", itemListInput));
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 5));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 6));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 7));
    DialogWindow.instance.Show("Tự Động Tắt Game", 275, 220, list);
}

// RVA: 0x3E34D0 Offset: 0x3E20D0 VA: 0x103E34D0
static AutoCloseModule() { }

// RVA: 0x3E4660 Offset: 0x3E3260 VA: 0x103E4660
public bool CheckOnlineTime() {
    if (itemRequirements.Count <= 0)
    {
        return false;
    }
    foreach (KeyValuePair<int, int> pair in itemRequirements)
    {
        if (pair.Value <= ((AutoController)(object)AutoController.instance).GetCharValue(pair.Key))
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x3E4480 Offset: 0x3E3080 VA: 0x103E4480
public void Refresh() {
  anyItemMode = 0 != 0;
  MaintenanceGuard.LoadFromRms(this, false);
  return;
}

// RVA: 0x3E3180 Offset: 0x3E1D80 VA: 0x103E3180
public void Auto() {
    if (conditionFlags[0].value)
    {
        Char me = Char.GetChar();
        if (me != null && me.flagDefaultRx)
        {
            if (TimeUtils.GetCurrentTimeMillis() - Service.timer_mzm > 3000)
            {
                Service svc = Service.GetInstance();
                if (svc != null)
                {
                    svc.transportNow();
                }
            }
            else
            {
                Char main = Char.GetMainChar();
                if (main != null && onlineTimeLimit.value <= main.cPower)
                {
                    Application.Quit();
                    return;
                }
            }
        }
    }
    if (conditionFlags[1].value)
    {
        AutoController controller = (AutoController)(object)AutoController.instance;
        if (controller != null)
        {
            long now = TimeUtils.GetCurrentTimeMillis();
            if ((long)disciplePowerThreshold.value * 60000 < (now - controller.sessionStartTime) + controller.accumulatedOnlineTime)
            {
                Application.Quit();
                return;
            }
        }
    }
    if (conditionFlags[2].value)
    {
        DateTime dateTime = DateTime.Now;
        if (dateTime.Hour == hourMilestone.value)
        {
            if (minuteMilestone.value <= dateTime.Minute)
            {
                Application.Quit();
                return;
            }
        }
    }
    if (conditionFlags[3].value && anyItemMode)
    {
        Application.Quit();
        return;
    }
    if (conditionFlags[4].value && CheckDisciplePower())
    {
        Application.Quit();
        return;
    }
    if (!conditionFlags[5].value)
    {
        return;
    }
    if (!CheckOnlineTime())
    {
        return;
    }
    Application.Quit();
    return;
}

// RVA: 0x3E4050 Offset: 0x3E2C50 VA: 0x103E4050
public string BuildScheduleText() {
    if (itemRequirements.Count == 0)
    {
        return string.Empty;
    }
    List<string> list = new List<string>();
    foreach (KeyValuePair<int, int> pair in itemRequirements)
    {
        list.Add(pair.Key.ToString() + "-" + pair.Value.ToString());
    }
    return string.Join(",", list);
}
}


