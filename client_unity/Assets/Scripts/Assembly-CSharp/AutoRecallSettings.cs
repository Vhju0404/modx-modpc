// AutoRecallSettings — MOD X - H TEAM (Unity Mono Client).
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AutoRecallSettings : ModuleBase, ICommandHandler
{
// Fields
public static AutoRecallSettings instance = new AutoRecallSettings();
public static string storageKey = "auto_nrd";
public static string reviveTimerKey = "auto-tdhs";
public static string recallTimerKey = "auto-huyt-sao";

// External cross-file toggle holders (referenced by AutoController, Controller, ServerScr, Char, GameScr, AutoMoveSettings)
public BoolHolder kb_jhd = new BoolHolder();
public BoolHolder kb_jhj = new BoolHolder();
public BoolHolder kb_jhk = new BoolHolder();
public BoolHolder kb_jhl = new BoolHolder();
public BoolHolder kb_jhm = new BoolHolder(true);
public BoolHolder kb_jhn = new BoolHolder();
public BoolHolder kb_jho = new BoolHolder(true);

// Internal NRD & whistle settings
public BoolHolder autoReviveTiming = new BoolHolder();
public BoolHolder autoWhistleEnabled = new BoolHolder();
public BoolHolder autoGoCooldown = new BoolHolder();
public BoolHolder useShieldBeforeCapsule = new BoolHolder();
public BoolHolder returnMapOnCooldownReady = new BoolHolder();
public long lastRecallTime;
public bool recallPending;

// Methods

public UIWidget buildWhistleMenu() {
    UIWidget[] array = new UIWidget[4];
    array[0] = new ToggleOptionItem("Trạng Thái", autoWhistleEnabled, 2, this, null);
    array[1] = new ToggleOptionItem("Tự Động Đi Hồi Chiêu", autoGoCooldown);
    array[2] = new ToggleOptionItem("Sử Dụng Khiên Trước Khi Capsule Về", useShieldBeforeCapsule);
    array[3] = new ToggleOptionItem("Về Map Ngay Khi Hồi Chiêu", returnMapOnCooldownReady);
    return new SubMenuItem("Tự Động Huýt Sáo", array);
}

public void LoadSettings(sbyte[] data) {
    try {
        DataInputStream reader = new DataInputStream(data);
        kb_jhl.value = reader.ReadBool();
        kb_jhk.value = reader.ReadBool();
        kb_jhd.value = reader.ReadBool();
        AutoMoveSettings.instance.toggles[3].value = reader.ReadBool();
        AutoMoveSettings.instance.kb_jgy.value = reader.ReadBool();
        AutoMoveSettings.instance.perform(4, null);
    } catch { }
}

public AutoRecallSettings() {
}

public void perform(int actionId, object payload) {
    if (actionId == 1)
    {
        if (!autoReviveTiming.value)
        {
            DelayTimerManager.instance.RemoveTimer(AutoRecallSettings.reviveTimerKey);
            return;
        }
        DelayTimerManager.instance.ScheduleTimer(AutoRecallSettings.reviveTimerKey, 100f, new Action(autoReviveTick));
        return;
    }
    if (actionId == 2)
    {
        if (!autoWhistleEnabled.value)
        {
            DelayTimerManager.instance.RemoveTimer(AutoRecallSettings.recallTimerKey);
            recallPending = false;
            if (AutoMapEngine.instance != null && AutoMapEngine.instance.isRecalling)
            {
                if (AutoController.instance != null && AutoController.instance.coroutine_jox != null && Main.main != null)
                {
                    Main.main.StopCoroutine(AutoController.instance.coroutine_jox);
                    AutoController.instance.coroutine_jox = null;
                }
                AutoMapEngine.instance.isRecalling = false;
            }
            return;
        }
        if (!AutoController.instance.IsAutoActive())
        {
            GameScr.ds_hvx.HandleSystemMessage("Cần Phải Vào Map Ngọc Rồng Đen", 0);
            autoWhistleEnabled.value = false;
            recallPending = false;
            return;
        }
        AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.NrdRecall);
        DelayTimerManager.instance.ScheduleTimer(AutoRecallSettings.recallTimerKey, 100f, new Action(doAutoRecall));
        return;
    }
    if (actionId == 3)
    {
        if (!kb_jhj.value)
        {
            return;
        }
        GameScr.ll_hpz.removeAllElements();
        GameScr.ll_hqd.removeAllElements();
        AutoController.instance.ClearAllData();
        return;
    }
    if (actionId == 4)
    {
        StorageUtil.WriteSBytes(getAccountStorageKey(), SaveSettings());
        return;
    }
    if (actionId == 5)
    {
        StorageUtil.WriteSBytes(AutoRecallSettings.storageKey, SaveSettings());
        return;
    }
    if (actionId == 6)
    {
        StorageUtil.SaveText(getAccountStorageKey());
        sbyte[] array = StorageUtil.ReadSBytes(AutoRecallSettings.storageKey);
        if (array != null)
        {
            LoadSettings(array);
            UpdTouch_NewUI();
        }
        return;
    }
}

[CompilerGenerated]
private void onRecallTimer() {
    doAutoRecall();
}

public void doAutoRecall() {
    int matchIndex = 0;
    Char me = Char.GetChar();
    Service svc = Service.GetInstance();
    if (me == null || svc == null)
    {
        return;
    }
    if (AutoMapEngine.instance != null && AutoMapEngine.instance.IsMapLoadingSafe())
    {
        recallPending = true;
        return;
    }
    if (me.hasStatusEff1)
    {
        recallPending = true;
        return;
    }
    Skill skill = AutoCombatModule.instance.GetSkillByIndex(0x15);
    if (skill == null)
    {
        DelayTimerManager.instance.StopTimer(AutoRecallSettings.recallTimerKey);
        autoWhistleEnabled.value = false;
        recallPending = false;
        if (AutoMapEngine.instance != null) AutoMapEngine.instance.isRecalling = false;
        return;
    }
    if (me.meDead)
    {
        recallPending = true;
        if (!AutoController.instance.IsAutoActive())
        {
            svc.getQuayso();
            return;
        }
        svc.leaveClan();
        return;
    }
    if (!AutoController.instance.IsAutoActive())
    {
        if (skill.paintCanNotUseSkill)
        {
            if (!autoGoCooldown.value)
            {
                int target = me.planet + 0x15;
                if (TileMap.mapID != target)
                {
                    AutoMapEngine.instance.goToMap(target);
                }
                return;
            }
            if (TileMap.mapID == 0x81)
            {
                return;
            }
            if (AutoController.instance.coroutine_jox != null)
            {
                return;
            }
            if (Main.main == null)
            {
                return;
            }
            recallPending = true;
            AutoController.instance.coroutine_jox = Main.main.StartCoroutine(AutoController.instance.RunFlagWaitLoop(true));
            return;
        }
        if (AutoController.instance.coroutine_jox != null)
        {
            if (Main.main != null)
            {
                Main.main.StopCoroutine(AutoController.instance.coroutine_jox);
            }
            AutoController.instance.coroutine_jox = null;
            AutoMapEngine.instance.isRecalling = false;
        }
        if (!returnMapOnCooldownReady.value)
        {
            if (TimeUtils.GetCurrentTimeMillis() - lastRecallTime <= 27000)
            {
                return;
            }
        }
        AutoMapEngine.instance.Close();
        if (!recallPending)
        {
            string[] arr = GameCanvas.panel != null ? GameCanvas.panel.stringArray_lzg : null;
            if (arr == null)
            {
                return;
            }
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null && arr[i].Contains("chỗ cũ"))
                {
                    matchIndex = i;
                    goto ReturnOldPlace;
                }
            }
            return;
        }
        recallPending = false;
        goto OpenCapsuleMenu;
    }
    if (!skill.paintCanNotUseSkill)
    {
        recallPending = true;
        GameScr scr = GameScr.getNpcTask();
        if (scr != null)
        {
            scr.UseSkill(skill, true);
        }
        return;
    }
    if (autoGoCooldown.value)
    {
        recallPending = true;
        if (AutoController.instance.coroutine_jox != null || Main.main == null)
        {
            return;
        }
        AutoController.instance.coroutine_jox = Main.main.StartCoroutine(AutoController.instance.RunFlagWaitLoop(true));
        return;
    }
    if (recallPending)
    {
        recallPending = false;
        goto OpenCapsuleMenu;
    }
    string[] arr2 = GameCanvas.panel != null ? GameCanvas.panel.stringArray_lzg : null;
    if (arr2 == null)
    {
        return;
    }
    for (int i = 0; i < arr2.Length; i++)
    {
        if (arr2[i] == null)
        {
            continue;
        }
        if (arr2[i].Contains("Về nhà"))
        {
            svc.setLockInventory(i);
            return;
        }
        if (arr2[i].ToLower().Contains("home"))
        {
            svc.setLockInventory(i);
            return;
        }
    }
    return;

    ReturnOldPlace:
    if (useShieldBeforeCapsule.value && TileMap.mapID != me.planet + 0x15)
    {
        Skill shieldSkill = AutoCombatModule.instance.GetSkillByIndex(0x13);
        if (shieldSkill != null && !shieldSkill.paintCanNotUseSkill)
        {
            GameScr scr2 = GameScr.getNpcTask();
            if (scr2 != null)
            {
                scr2.UseSkill(shieldSkill, true);
            }
            return;
        }
    }
    if (me.myskill == skill)
    {
        svc.setLockInventory(matchIndex);
        return;
    }
    GameScr scr3 = GameScr.getNpcTask();
    if (scr3 != null)
    {
        scr3.UseSkill(skill, true);
    }
    return;

    OpenCapsuleMenu:
    if (GameCanvas.panel != null)
    {
        GameCanvas.panel.stringArray_lzg = null;
    }
    AutoController.instance.HandleMenuCommand(99);
}

public void loadSavedSettings() {
    try {
        sbyte[] data = StorageUtil.ReadSBytes(getAccountStorageKey());
        if (data == null) {
            data = StorageUtil.ReadSBytes(AutoRecallSettings.storageKey);
        }
        if (data != null) {
            LoadSettings(data);
        }
    } catch {
    }
    Char me = Char.GetChar();
    if (me != null && me.planet != 2) {
        kb_jhn.setTrue();
    }
}

public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new ToggleOptionItem("<!> Tăng Tốc Độ Nhặt NRD (Cần Bật Auto Hồi Sinh)", kb_jhl));
    list.Add(new ToggleOptionItem("<!> Tối Ưu Góc Lag Khi Nhặt Ngọc Rồng Đen", kb_jhk));
    list.Add(new ToggleOptionItem("<!> Tự Động x7 HP Khi Ôm Ngọc Rồng", kb_jhd));
    list.Add(new ToggleOptionItem("Tự Động TDHS (Canh Time Hồi Sinh)", autoReviveTiming, 1, this, null));
    list.Add(new ToggleOptionItem("Đổi Phím H Từ XHP Sang X Sức Đánh", kb_jhn));
    list.Add(new ToggleOptionItem("Loại Bỏ Hiệu Ứng Ma Phong Ba Lên Bản Thân", kb_jho));
    ToggleOptionItem item1 = new ToggleOptionItem("Dịch Đến Mục Tiêu Khi Bom", kb_jhm);
    item1.enabled = true;
    list.Add(item1);
    ToggleOptionItem item2 = new ToggleOptionItem("Hiển thị thời gian", ZoneInfoModule.instance.boolSettings[9]);
    item2.enabled = true;
    list.Add(item2);
    bool hasTimer = DelayTimerManager.instance.HasTimer(AutoController.timerAutoUseItem);
    ToggleOptionItem item3 = new ToggleOptionItem("Tự Động Tắt Cờ Khi Rời Map", new BoolHolder(hasTimer), 9, AutoController.instance, 0);
    item3.enabled = true;
    list.Add(item3);
    ZoneChangeNoticeItem item4 = new ZoneChangeNoticeItem("Cấu Hình NRD (Mức 2 - Thấp)", 2);
    item4.enabled = true;
    list.Add(item4);
    ToggleOptionItem item5 = new ToggleOptionItem("<!> Chống Mất Kết Nối", AutoMoveSettings.instance.toggles[3], 4, AutoMoveSettings.instance, null);
    item5.enabled = true;
    list.Add(item5);
    ToggleOptionItem item6 = new ToggleOptionItem("<!> Tối Ưu Tọa Độ Nhân Vật", AutoMoveSettings.instance.kb_jgy);
    item6.enabled = true;
    list.Add(item6);
    ToggleOptionItem item7 = new ToggleOptionItem("Sử Dụng Khiên Khi Bom", AutoCombatModule.instance.boolSetting_jro);
    item7.enabled = true;
    list.Add(item7);
    ToggleOptionItem item8 = new ToggleOptionItem("Bom Nhanh (Ẩn Anim)", AutoCombatModule.instance.boolSetting_jrp);
    item8.enabled = true;
    list.Add(item8);
    ToggleOptionItem item9 = new ToggleOptionItem("Bom Ẩn HP (Ẩn xHP)", AutoCombatModule.instance.boolSetting_jrq);
    item9.enabled = true;
    list.Add(item9);
    ToggleOptionItem item10 = new ToggleOptionItem("Đổi Khu Trước Khi Bom", AutoCombatModule.instance.boolSetting_jrr);
    item10.enabled = true;
    list.Add(item10);
    Char me = Char.GetChar();
    if (me != null && me.vSkill != null)
    {
        for (int i = 0; i < me.vSkill.Size(); i++)
        {
            Skill skill = (Skill)me.vSkill.Get(i);
            if (skill != null && skill.template != null && (skill.template.type == 19 || skill.template.type == 8))
            {
                SkillAutoUsePanel panel = new SkillAutoUsePanel(skill.template, 2, AutoCombatModule.instance);
                panel.enabled = true;
                list.Add(panel);
            }
        }
    }
    list.Add(AutoCombatModule.instance.BuildStatusPanel());
    list.Add(buildWhistleMenu());
    list.Add(AutoCoverModule.instance.GetStatus());
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản <!>", this, 4));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ <!>", this, 5));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 6));
    DialogWindow.instance.Show("Ngọc Rồng Sao Đen", -295, 260, list);
}

static AutoRecallSettings() { }

[CompilerGenerated]
private void autoReviveTick() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    Skill skill = AutoCombatModule.instance.GetSkillByIndex(6);
    if (skill == null)
    {
        DelayTimerManager.instance.StopTimer(AutoRecallSettings.reviveTimerKey);
        autoReviveTiming.value = false;
        return;
    }
    if (!me.meDead)
    {
        GameScr scr = GameScr.getNpcTask();
        if (scr != null)
        {
            scr.UseSkill(skill, true);
        }
        return;
    }
    if (!skill.paintCanNotUseSkill)
    {
        Service svc = Service.GetInstance();
        if (svc != null)
        {
            svc.leaveClan();
        }
    }
}

public sbyte[] SaveSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteBool(kb_jhl.value);
    writer.WriteBool(kb_jhk.value);
    writer.WriteBool(kb_jhd.value);
    writer.WriteBool(AutoMoveSettings.instance.toggles[3].value);
    writer.WriteBool(AutoMoveSettings.instance.kb_jgy.value);
    return writer.ToBytes();
}

public string getAccountStorageKey() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return AutoRecallSettings.storageKey;
    }
    return me.GetIdText() + "_" + AutoRecallSettings.storageKey;
}
}
