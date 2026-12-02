// SkinModModule — MOD X - H TEAM (ModX_Game).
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


public class SkinModModule : ModuleBase, ICommandHandler, ITextListener // TypeDefIndex
{
// Fields
public static SkinModModule instance = new SkinModModule(); // 0x0
public static string storageKey = "auto_skin"; // 0x4
public static string[] stringArray_jsk = new string[] { "Nhập Chỉ Số Nội Tại", "chỉ số" }; // 0x8
public BoolHolder boolSetting_jsl; // 0x8
public BoolHolder boolSetting_jsm; // 0xC
public IntHolder[] intSettings; // 0x10
public GenericPair228<int, string> partNameMap; // 0x14

// Methods

// RVA: 0x1B3C60 Offset: 0x1B2860 VA: 0x101B3C60
public SkinModModule() {
    boolSetting_jsl = new BoolHolder();
    boolSetting_jsm = new BoolHolder();
    intSettings = new IntHolder[30];
    for (int i = 0; i < intSettings.Length; i++)
    {
        intSettings[i] = new IntHolder(-1);
    }
}

// RVA: 0x1B4F40 Offset: 0x1B3B40 VA: 0x101B4F40
public void BuildSkinMenu() {
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new ToggleOptionItem("Mod Skin", boolSetting_jsl));
    list.Add(new ToggleOptionItem("Mod Skin Đệ Tử", boolSetting_jsm));
    list.Add(new IntValueItem("Đầu Nhân Vật", intSettings[0]));
    list.Add(new IntValueItem("Thân Nhân Vật", intSettings[1]));
    list.Add(new IntValueItem("Chân Nhân Vật", intSettings[2]));
    list.Add(new IntValueItem("Aura Nhân Vật", intSettings[3]));
    list.Add(new IntValueItem("Hiệu Ứng Nâng Item", intSettings[4]));
    list.Add(new IntValueItem("Thú Cưỡi Nhân Vật", intSettings[5]));
    list.Add(new IntValueItem("Đeo Lưng Nhân Vật", intSettings[6]));
    list.Add(new IntValueItem("Đầu Đệ Tử", intSettings[10]));
    list.Add(new IntValueItem("Thân Đệ Tử", intSettings[11]));
    list.Add(new IntValueItem("Chân Đệ Tử", intSettings[12]));
    list.Add(new IntValueItem("Aura Đệ Tử", intSettings[13]));
    list.Add(new IntValueItem("Hiệu Ứng Nâng Item Đệ", intSettings[14]));
    list.Add(new IntValueItem("Thú Cưỡi Đệ Tử", intSettings[15]));
    list.Add(new IntValueItem("Đeo Lưng Đệ Tử", intSettings[16]));
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 1));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 2));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 3));
    DialogWindow.instance.Show("Mod Skin", -200, 175, list);
}

// RVA: 0x1B5740 Offset: 0x1B4340 VA: 0x101B5740
public sbyte[] SaveSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteBool(boolSetting_jsl.value);
    writer.WriteBool(boolSetting_jsm.value);
    writer.WriteInt(intSettings.Length);
    for (int i = 0; i < intSettings.Length; i++)
    {
        writer.WriteInt3(intSettings[i].value);
    }
    return writer.ToBytes();
}

// RVA: 0x1B3DA0 Offset: 0x1B29A0 VA: 0x101B3DA0 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
            StorageUtil.WriteSBytes(GetCharKey(), SaveSettings());
            break;
        case 2:
            StorageUtil.WriteSBytes(SkinModModule.storageKey, SaveSettings());
            return;
        case 3:
            StorageUtil.SaveText(GetCharKey());
            sbyte[] savedData = StorageUtil.ReadSBytes(SkinModModule.storageKey);
            if (savedData != null)
            {
                LoadSettings(savedData);
                return;
            }
            break;
        case 4:
            BuildSkinMenu();
            return;
        case 5:
            List<ItemTemplate> list = new List<ItemTemplate>();
            foreach (ItemTemplate item in ItemTemplateRegistry.templates.h.Values)
            {
                if (item.part >= 0)
                {
                    list.Add(item);
                }
            }
            if (HrSelectorCache.cachedDelegate15_0 == null)
            {
                HrSelectorCache.cachedDelegate15_0 = HrSelectorCache.instance.GetEgShort;
            }
            List<ItemTemplate> sorted = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderByDescending(list, HrSelectorCache.cachedDelegate15_0));
            List<UIWidget> panels = new List<UIWidget>();
            foreach (ItemTemplate item in sorted)
            {
                ItemTemplateItem panel = new ItemTemplateItem(item);
                panels.Add(panel);
            }
            DialogWindow.instance.Show(string.Concat("Danh Sách Part Theo Item (", sorted.Count.ToString(), ")"), 200, 175, panels);
            return;
        case 6:
            if (HrSelectorCache.cachedDelegate15_1 == null)
            {
                HrSelectorCache.cachedDelegate15_1 = HrSelectorCache.instance.FilterLw;
            }
            if (HrSelectorCache.cachedDelegate15_2 == null)
            {
                HrSelectorCache.cachedDelegate15_2 = HrSelectorCache.instance.GetLwInt;
            }
            List<BodyPartSet> sorted6 = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderByDescending(System.Linq.Enumerable.Where(GameScr.parts, HrSelectorCache.cachedDelegate15_1), HrSelectorCache.cachedDelegate15_2));
            List<UIWidget> panels6 = new List<UIWidget>();
            foreach (BodyPartSet entry in sorted6)
            {
                if (entry != null)
                {
                    LwDetailPanel panel = new LwDetailPanel(entry);
                    if (SmallImage.imgNew != null && panel.entityId >= 1 && panel.entityId < SmallImage.imgNew.Length)
                    {
                        panels6.Add(panel);
                    }
                }
            }
            DialogWindow.instance.Show(string.Concat("Danh Sách Part (", sorted6.Count.ToString(), ")"), 150, 175, panels6);
            return;
        case 7:
            AutoController.instance.ConnectWithData(this, SkinModModule.stringArray_jsk[0], SkinModModule.stringArray_jsk[1], TField.TYPE_NUMERIC, b);
            return;
    }
}

// RVA: 0x1B5830 Offset: 0x1B4430 VA: 0x101B5830
public void PersistSettings() {
    // IL2CPP (VA 0x101B5830): typed direct calls — GetCharKey, StorageUtil.ReadSBytes x2
    // (char key, then storageKey static), null -> return, else LoadSettings(data);
    // try/catch swallowing. No DLR anywhere in native.
    try {
        sbyte[] data = StorageUtil.ReadSBytes(GetCharKey());
        if (data == null) {
            data = StorageUtil.ReadSBytes(SkinModModule.storageKey);
        }
        if (data == null) {
            return;
        }
        LoadSettings(data);
    } catch { }
}

// RVA: 0x1B4E80 Offset: 0x1B3A80 VA: 0x101B4E80
public string GetCharKey() {
    Char me = Char.GetChar();
    return string.Concat(me != null ? me.GetIdText() : string.Empty, "_", storageKey);
}

// RVA: 0x1B3580 Offset: 0x1B2180 VA: 0x101B3580
public void Update() {
    if (boolSetting_jsl.value)
    {
        Char me = Char.GetChar();
        if (me == null)
        {
            return;
        }
        if (intSettings[0].value != -1)
        {
            me.headPartId = intSettings[0].value;
        }
        if (intSettings[1].value != -1)
        {
            me.legPartId = intSettings[1].value;
        }
        if (intSettings[2].value != -1)
        {
            me.bodyPartId = intSettings[2].value;
        }
        if (intSettings[3].value != -1)
        {
            me.setItemEffId = intSettings[3].value;
        }
        if (intSettings[4].value != -1)
        {
            me.hatBehindId = intSettings[4].value;
        }
        if (intSettings[5].value != -1)
        {
            me.auraEffId = Char.ID_NEW_MOUNT + intSettings[5].value;
        }
        if (intSettings[6].value != -1)
        {
            if (!me.isUseSkillSpec())
            {
                me.modPartId = intSettings[6].value;
            }
        }
    }
    if (!boolSetting_jsm.value)
    {
        return;
    }
    Char me2 = Char.GetChar();
    if (me2 == null || !me2.flagDefaultRx)
    {
        return;
    }
    Char target = me2.vMovePoints;
    if (target == null)
    {
        return;
    }
    if (intSettings[10].value != -1)
    {
        target.headPartId = intSettings[10].value;
    }
    if (intSettings[11].value != -1)
    {
        target.legPartId = intSettings[11].value;
    }
    if (intSettings[12].value != -1)
    {
        target.bodyPartId = intSettings[12].value;
    }
    if (intSettings[13].value != -1)
    {
        target.setItemEffId = intSettings[13].value;
    }
    if (intSettings[14].value != -1)
    {
        target.hatBehindId = intSettings[14].value;
    }
    if (intSettings[15].value != -1)
    {
        target.canJumpNow = true;
        target.auraEffId = Char.ID_NEW_MOUNT + intSettings[15].value;
    }
    if (intSettings[16].value == -1)
    {
        return;
    }
    if (target.isUseSkillSpec())
    {
        return;
    }
    target.modPartId = intSettings[16].value;
}

// RVA: 0x1B4D30 Offset: 0x1B3930 VA: 0x101B4D30 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector vec = new MyVector();
    vec.Add(new Command("Chức Năng", this, 4, null));
    vec.Add(new Command("Danh Sách Part Theo Item", this, 5, null));
    vec.Add(new Command("Danh Sách Part", this, 6, null));
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x1B5600 Offset: 0x1B4200 VA: 0x101B5600
public void LoadSettings(sbyte[] a) {
    // IL2CPP (VA 0x101B5600): typed direct calls — new DataInputStream(a), ReadBool x2 into
    // boolSetting_jsl/jsm .value, ReadSByte (movsx) as loop count, loop intSettings[i].value
    // = stream.read(); try/catch swallowing (handler -> ret). No DLR anywhere in native.
    try {
        DataInputStream stream = new DataInputStream(a);
        boolSetting_jsl.value = stream.ReadBool();
        boolSetting_jsm.value = stream.ReadBool();
        int count = stream.ReadSByte();
        for (int i = 0; i < count; i++) {
            intSettings[i].value = stream.read();
        }
    } catch { }
}

// RVA: 0x1B48F0 Offset: 0x1B34F0 VA: 0x101B48F0 Slot: 6
public void onChatFromMe(string a, string b) {
    // IL2CPP (VA 0x101B48F0): the original dereferences directly — null ctrl / bh_jon /
    // tfChat / a / key all THROW NRE (null checks jump to the shared throw block); the
    // src null guards were decompiler inventions. Catch handler (0x101B4C54) shows
    // epq "Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!" (decrypted-strings idx 3110) and
    // returns directly (no gpq, no hideChatDialog).
    AutoController ctrl = AutoController.instance;
    if (ctrl == null) return;
    ChatTextField box = ctrl.bh_jon;
    if (box == null || box.tfChat == null) return;
    if (box.tfChat.text == null || box.tfChat.text.Equals(string.Empty))
    {
        box.isShow = false;
        return;
    }
    if (string.IsNullOrEmpty(a))
    {
        box.isShow = false;
        return;
    }
    string key = box.strChat;
    if (key == null || !key.Equals(stringArray_jsk[0]))
    {
        return;
    }
    try {
        int parsed = System.Int32.Parse(box.tfChat.text);
        int clamped = parsed > -1 ? parsed : 0;
        uint u = (uint)(int)box.object_gbg;
        short s = Char.GetChar().shortArrayArray_fmy[0][u];
        string text = ParsePercentRange(Char.GetChar().stringArrayArray_fmx[0][u], clamped);
        partNameMap = new GenericPair228<int, string>((int)s, text);
    } catch {
        GameScr.ds_hvx.HandleSystemMessage("Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
        return;
    }
    GameScr.ds_hvx.HandleSystemMessage("Đã Fake Xong", 0);
    ctrl.hideChatDialog();
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public void stopAutoCrackBall() {
  return;
}

// RVA: 0x1B5930 Offset: 0x1B4530 VA: 0x101B5930
public int getMountSkinId() {
    return intSettings[5].value;
}

// RVA: 0x1B5960 Offset: 0x1B4560 VA: 0x101B5960
public string ParsePercentRange(string a, int b) {
    if (string.IsNullOrEmpty(a)) return a;
    HrMatchEvaluator evaluator = new HrMatchEvaluator();
    evaluator.capturedValue = b;
    MatchCollection matches = Regex.Matches(a, "(-?\\d+)%\\s*đến\\s*(-?\\d+)%");
    if (matches.Count < 1)
    {
        return a;
    }
    int minVal = int.MaxValue;
    int maxVal = int.MinValue;
    foreach (Match match in matches)
    {
        int g1;
        int g2;
        if (!int.TryParse(match.Groups[1].ToString(), out g1) || !int.TryParse(match.Groups[2].ToString(), out g2))
        {
            continue;
        }
        int pairMin = g1 < g2 ? g1 : g2;
        if (pairMin <= minVal)
        {
            minVal = pairMin;
        }
        minVal = Math.Abs(minVal);
        int pairMax = g2 < g1 ? g1 : g2;
        if (maxVal <= pairMax)
        {
            maxVal = pairMax;
        }
        maxVal = Math.Abs(maxVal);
    }
    string result = Regex.Replace(a, "(\\d+)%\\s*đến\\s*(\\d+)%", new MatchEvaluator(evaluator.EvaluateMatchAlt));
    result = Regex.Replace(result, "-(\\d+)%\\s*đến\\s*(\\d+)%", new MatchEvaluator(evaluator.EvaluateMatch));
    return string.Concat(result, string.Format(" [{0} đến {1}]", minVal, maxVal));
}

// RVA: 0x1B3A10 Offset: 0x1B2610 VA: 0x101B3A10
static SkinModModule() { }
}


