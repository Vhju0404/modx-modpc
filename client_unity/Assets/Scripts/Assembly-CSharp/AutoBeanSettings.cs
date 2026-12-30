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


public class AutoBeanSettings : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoBeanSettings instance = new AutoBeanSettings(); // 0x0
public static string storageKey = "request-pean"; // 0x4
public static string giveBeanTimerKey = "send-pean"; // 0x8
public static string collectBeanTimerKey = "colect-pean"; // 0xC
public static string globalSettingsKey = "auto_pean"; // 0x10
public BoolHolder kb_jhw; // 0x8
public BoolHolder flagAutoGiveBean; // 0xC
public BoolHolder flagAutoCollectBean; // 0x10
public IntHolder eatBeanHpPercent; // 0x14
public LongHolder eatBeanHpValue; // 0x18
public BoolHolder flagAutoEatBean; // 0x1C
public IntHolder eatBeanMpPercent; // 0x20
public LongHolder eatBeanMpValue; // 0x24
public TField eatBeanHpInput; // 0x28
public TField eatBeanHpPercentInput; // 0x2C
public TField eatBeanMpInput; // 0x30
public TField eatBeanMpPercentInput; // 0x34
public float lastCheckTime; // 0x38

// Methods

// RVA: 0x403E10 Offset: 0x402A10 VA: 0x10403E10 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    ToggleOptionItem item1 = new ToggleOptionItem("Tự Động Xin Đậu", kb_jhw, 1, this, null);
    item1.enabled = true;
    list.Add(item1);
    ToggleOptionItem item2 = new ToggleOptionItem("Tự Động Cho Đậu", flagAutoGiveBean, 2, this, null);
    item2.enabled = true;
    list.Add(item2);
    ToggleOptionItem item3 = new ToggleOptionItem("Tự Động Thu Đậu", flagAutoCollectBean, 3, this, null);
    item3.enabled = true;
    list.Add(item3);
    ToggleOptionItem item4 = new ToggleOptionItem("Tự Động Ăn Đậu", flagAutoEatBean);
    item4.enabled = true;
    list.Add(item4);
    list.Add(new EditableValueItem("Ăn Đậu Khi HP Dưới:", eatBeanHpInput));
    list.Add(new EditableValueItem("Ăn Đậu Khi MP Dưới:", eatBeanMpInput));
    list.Add(new EditableValueItem("Ăn Đậu Khi %HP Dưới:", eatBeanHpPercentInput));
    list.Add(new EditableValueItem("Ăn Đậu Khi %MP Dưới:", eatBeanMpPercentInput));
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 8));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 9));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 10));
    DialogWindow.instance.Show("Auto Đậu Thần", -220, 255, list);
}

// RVA: 0x404280 Offset: 0x402E80 VA: 0x10404280
public sbyte[] SaveSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteBool(kb_jhw.value);
    writer.WriteBool(flagAutoCollectBean.value);
    writer.WriteBool(flagAutoGiveBean.value);
    writer.WriteBool(flagAutoEatBean.value);
    writer.WriteInt3(eatBeanHpPercent.value);
    writer.WriteLong(eatBeanHpValue.value);
    writer.WriteInt3(eatBeanMpPercent.value);
    writer.WriteLong(eatBeanMpValue.value);
    return writer.ToBytes();
}

// RVA: 0x404630 Offset: 0x403230 VA: 0x10404630
public void loadSavedSettings() {
    try {
        sbyte[] array = StorageUtil.ReadSBytes(getCharKey());
        if (array == null)
        {
            array = StorageUtil.ReadSBytes(AutoBeanSettings.globalSettingsKey);
        }
        if (array != null)
        {
            LoadSettings(array);
        }
        else
        {
            perform(1, null);
            perform(2, null);
            perform(3, null);
        }

    } catch { }
}

// RVA: 0x4043A0 Offset: 0x402FA0 VA: 0x104043A0
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        kb_jhw.value = reader.ReadBool();
        flagAutoCollectBean.value = reader.ReadBool();
        flagAutoGiveBean.value = reader.ReadBool();
        flagAutoEatBean.value = reader.ReadBool();
        eatBeanHpPercent.value = reader.read();
        eatBeanHpValue.value = reader.ReadLong();
        eatBeanMpPercent.value = reader.read();
        eatBeanMpValue.value = reader.ReadLong();
        eatBeanHpInput.SetText(eatBeanHpValue.value.ToString());
        eatBeanHpPercentInput.SetText(eatBeanHpPercent.value.ToString());
        eatBeanMpInput.SetText(eatBeanMpValue.value.ToString());
        eatBeanMpPercentInput.SetText(eatBeanMpPercent.value.ToString());
        perform(1, null);
        perform(2, null);
        perform(3, null);

    } catch { }
}

// RVA: 0x403390 Offset: 0x401F90 VA: 0x10403390 Slot: 5
public void perform(int a, object b) {
    if (a == 1)
    {
        if (!kb_jhw.value)
        {
            ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoBeanSettings.storageKey);
            return;
        }
        if (GiActionCache.action26_0 == null)
        {
            GiActionCache.action26_0 = new System.Action(GiActionCache.instance.Invoke);
        }
        ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoBeanSettings.storageKey, 305000f, GiActionCache.action26_0);
        return;
    }
    if (a == 2)
    {
        if (!flagAutoGiveBean.value)
        {
            ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoBeanSettings.giveBeanTimerKey);
            return;
        }
        if (GiActionCache.action26_1 == null)
        {
            GiActionCache.action26_1 = new System.Action(GiActionCache.instance.InvokeSecond);
        }
        ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoBeanSettings.giveBeanTimerKey, 500f, GiActionCache.action26_1);
        return;
    }
    if (a == 3)
    {
        if (!flagAutoCollectBean.value)
        {
            ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoBeanSettings.collectBeanTimerKey);
            return;
        }
        if (GiActionCache.action26_2 == null)
        {
            GiActionCache.action26_2 = new System.Action(GiActionCache.instance.InvokeThird);
        }
        ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoBeanSettings.collectBeanTimerKey, 1000f, GiActionCache.action26_2);
        return;
    }
    if (a == 4)
    {
        SubmitIconButton field = b as SubmitIconButton;
        if (field == null) return;
        field.setFocused(false);
        long parsed;
        if (!long.TryParse(field.text, out parsed))
        {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        eatBeanHpValue.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Ăn Đậu Khi HP Dưới: " + eatBeanHpValue.value.ToString("N0"), 0);
        return;
    }
    if (a == 5)
    {
        SubmitIconButton field = b as SubmitIconButton;
        if (field == null) return;
        field.setFocused(false);
        int parsed;
        if (!int.TryParse(field.text, out parsed))
        {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        eatBeanHpPercent.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Ăn Đậu Khi HP Dưới: " + eatBeanHpPercent.value.ToString() + "%", 0);
        return;
    }
    if (a == 6)
    {
        SubmitIconButton field = b as SubmitIconButton;
        if (field == null) return;
        field.setFocused(false);
        long parsed;
        if (!long.TryParse(field.text, out parsed))
        {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        eatBeanMpValue.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Ăn Đậu Khi MP Dưới: " + eatBeanMpValue.value.ToString("N0"), 0);
        return;
    }
    if (a == 7)
    {
        SubmitIconButton field = b as SubmitIconButton;
        if (field == null) return;
        field.setFocused(false);
        int parsed;
        if (!int.TryParse(field.text, out parsed))
        {
            GameScr.ds_hvx.HandleSystemMessage("Giá Trị Không Hợp Lệ!", 0);
            return;
        }
        eatBeanMpPercent.value = parsed;
        GameScr.ds_hvx.HandleSystemMessage("Ăn Đậu Khi MP Dưới: " + eatBeanMpPercent.value.ToString() + "%", 0);
        return;
    }
    if (a == 8)
    {
        long hpVal, mpVal;
        int hpPct, mpPct;
        if (eatBeanHpInput != null && long.TryParse(eatBeanHpInput.text, out hpVal)) eatBeanHpValue.value = hpVal;
        if (eatBeanHpPercentInput != null && int.TryParse(eatBeanHpPercentInput.text, out hpPct)) eatBeanHpPercent.value = hpPct;
        if (eatBeanMpPercentInput != null && int.TryParse(eatBeanMpPercentInput.text, out mpPct)) eatBeanMpPercent.value = mpPct;
        if (eatBeanMpInput != null && long.TryParse(eatBeanMpInput.text, out mpVal)) eatBeanMpValue.value = mpVal;
        StorageUtil.WriteSBytes(getCharKey(), SaveSettings());
        return;
    }
    if (a == 9)
    {
        long hpVal, mpVal;
        int hpPct, mpPct;
        if (eatBeanHpInput != null && long.TryParse(eatBeanHpInput.text, out hpVal)) eatBeanHpValue.value = hpVal;
        if (eatBeanHpPercentInput != null && int.TryParse(eatBeanHpPercentInput.text, out hpPct)) eatBeanHpPercent.value = hpPct;
        if (eatBeanMpPercentInput != null && int.TryParse(eatBeanMpPercentInput.text, out mpPct)) eatBeanMpPercent.value = mpPct;
        if (eatBeanMpInput != null && long.TryParse(eatBeanMpInput.text, out mpVal)) eatBeanMpValue.value = mpVal;
        StorageUtil.WriteSBytes(AutoBeanSettings.globalSettingsKey, SaveSettings());
        return;
    }
    if (a == 10)
    {
        StorageUtil.SaveText(getCharKey());
        sbyte[] array = StorageUtil.ReadSBytes(AutoBeanSettings.globalSettingsKey);
        if (array != null)
        {
            LoadSettings(array);
            UpdTouch_NewUI();
        }
        return;
    }
}

// RVA: 0x402F30 Offset: 0x401B30 VA: 0x10402F30
public AutoBeanSettings() {
    kb_jhw = new BoolHolder(true);
    flagAutoGiveBean = new BoolHolder();
    flagAutoCollectBean = new BoolHolder();
    eatBeanHpPercent = new IntHolder(10);
    eatBeanHpValue = new LongHolder(10L);
    flagAutoEatBean = new BoolHolder();
    eatBeanMpPercent = new IntHolder(10);
    eatBeanMpValue = new LongHolder(10L);
    SubmitIconButton btn = new SubmitIconButton(this, 4);
    btn.hintText = "hp";
    btn.width = 0x50;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_NUMERIC;
    btn.maxLength = 0xb;
    eatBeanHpInput = btn.SetText(eatBeanHpValue.value.ToString());
    btn = new SubmitIconButton(this, 5);
    btn.hintText = "%hp";
    btn.width = 0x50;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_NUMERIC;
    btn.maxLength = 3;
    eatBeanHpPercentInput = btn.SetText(eatBeanHpPercent.value.ToString());
    btn = new SubmitIconButton(this, 6);
    btn.hintText = "mp";
    btn.width = 0x50;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_NUMERIC;
    btn.maxLength = 0xb;
    eatBeanMpInput = btn.SetText(eatBeanMpValue.value.ToString());
    btn = new SubmitIconButton(this, 7);
    btn.hintText = "%mp";
    btn.width = 0x50;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_NUMERIC;
    btn.maxLength = 5;
    eatBeanMpPercentInput = btn.SetText(eatBeanMpPercent.value.ToString());
}

// RVA: 0x4041B0 Offset: 0x402DB0 VA: 0x104041B0
public string getCharKey() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return AutoBeanSettings.globalSettingsKey;
    }
    return me.GetIdText() + "_" + AutoBeanSettings.globalSettingsKey;
}

// RVA: 0x402B90 Offset: 0x401790 VA: 0x10402B90
public void Update() {
    if (!flagAutoEatBean.value)
    {
        return;
    }
    Char me = Char.GetChar();
    if (me == null || me.meDead)
    {
        return;
    }
    if (Time.unscaledTime < lastCheckTime + 0.1f)
    {
        return;
    }
    if (eatBeanHpValue.value <= me.cHP && eatBeanMpValue.value <= me.cMP)
    {
        if (me.cMaxHP <= 0 || me.cMaxMP <= 0)
        {
            return;
        }
        long hpPct = me.cHP * 100 / me.cMaxHP;
        if (eatBeanHpPercent.value <= hpPct)
        {
            long mpPct = me.cMP * 100 / me.cMaxMP;
            if (eatBeanMpPercent.value <= mpPct)
            {
                return;
            }
        }
    }
    lastCheckTime = Time.unscaledTime;
    GameScr scr = GameScr.getNpcTask();
    if (scr != null)
    {
        scr.loadInforBar();
    }
}

// RVA: 0x402E20 Offset: 0x401A20 VA: 0x10402E20
static AutoBeanSettings() { }

// RVA: 0x404270 Offset: 0x402E70 VA: 0x10404270
public void onUpdate() {
    Update();
}
}


