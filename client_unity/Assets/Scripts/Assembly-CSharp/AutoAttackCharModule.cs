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


public class AutoAttackCharModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoAttackCharModule instance = new AutoAttackCharModule(); // 0x0
public static string moduleName = "auto-attack-char"; // 0x4
public static string globalStorageKey = "auto-attack-char"; // 0x8
public BoolHolder flagEnabled; // 0x8
public BoolHolder[] planetFlags; // 0xC
public BoolHolder flagPrioritizeDisciple; // 0x10
public TField charListInput; // 0x14
public HashSet<int> excludedCharIds; // 0x18
public HashSet<int> excludedClanIds; // 0x1C
public TField clanListInput; // 0x20
public TField hpBelowInput; // 0x24
public TField hpSkipInput; // 0x28
public long lastAttackTime; // 0x30
public long skipHpThreshold; // 0x38
public int tickCounter; // 0x40

// Methods

// RVA: 0x3D8850 Offset: 0x3D7450 VA: 0x103D8850
public AutoAttackCharModule() {
    flagEnabled = new BoolHolder();
    planetFlags = new BoolHolder[4];
    flagPrioritizeDisciple = new BoolHolder();
    excludedCharIds = new HashSet<int>();
    excludedClanIds = new HashSet<int>();
    lastAttackTime = 5000000000L;
    skipHpThreshold = 200000L;
    SubmitIconButton row1 = new SubmitIconButton(this, 4);
    row1.hintText = "hp";
    row1.width = 140;
    row1.height = mScreen.ITEM_HEIGHT + 2;
    row1.inputType = TField.TYPE_NUMERIC;
    row1.maxLength = 12;
    charListInput = row1.SetText(lastAttackTime.ToString());
    SubmitIconButton row2 = new SubmitIconButton(this, 10);
    row2.hintText = "hp";
    row2.width = 140;
    row2.height = mScreen.ITEM_HEIGHT + 2;
    row2.inputType = TField.TYPE_NUMERIC;
    row2.maxLength = 12;
    hpSkipInput = row2.SetText(skipHpThreshold.ToString());
    SubmitIconButton row3 = new SubmitIconButton(this, 5);
    row3.hintText = "mỗi CharID cách nhau bằng dấu ','";
    row3.width = 140;
    row3.height = mScreen.ITEM_HEIGHT + 2;
    row3.inputType = TField.TYPE_ANY;
    row3.maxLength = 500;
    clanListInput = row3.SetText(string.Join(',', excludedCharIds));
    SubmitIconButton row4 = new SubmitIconButton(this, 6);
    row4.hintText = "mỗi ClanID cách nhau bằng dấu ','";
    row4.width = 140;
    row4.height = mScreen.ITEM_HEIGHT + 2;
    row4.inputType = TField.TYPE_ANY;
    row4.maxLength = 500;
    hpBelowInput = row4.SetText(string.Join(',', excludedClanIds));
    for (int i = 0; i < planetFlags.Length; i++)
    {
        planetFlags[i] = new BoolHolder(true);
    }
    flagPrioritizeDisciple.value = true;
}

// RVA: 0x3DA730 Offset: 0x3D9330 VA: 0x103DA730
public void Start() {
    sbyte[] data = StorageUtil.ReadSBytes(BuildListText());
    if (data != null)
    {
        LoadSettings(data);
        return;
    }
    if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
    {
    try {
    try {
            excludedCharIds.Clear();
            string text = CrossProcessFileIo.ReadTextSafe("Data\\char_id_exclusion.ini") ?? string.Empty;
            string[] parts = text.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                int parsed;
                if (System.Int32.TryParse(parts[i].Trim(), out parsed))
                {
                    excludedCharIds.Add(parsed);
                }
            }

    } catch { excludedCharIds.Clear(); }
    try {
            excludedClanIds.Clear();
            string text2 = CrossProcessFileIo.ReadTextSafe("Data\\clan_id_exclusion.ini") ?? string.Empty;
            string[] parts2 = text2.Split(',');
            for (int i = 0; i < parts2.Length; i++)
            {
                int parsed2;
                if (System.Int32.TryParse(parts2[i].Trim(), out parsed2))
                {
                    excludedClanIds.Add(parsed2);
                }
            }

    } catch { excludedClanIds.Clear(); }
        clanListInput.SetText(string.Join(",", excludedCharIds));
        hpBelowInput.SetText(string.Join(",", excludedClanIds));
        AutoSettingsPersistHelper.LoadAttackCharGlobalFlagsOnly(this);
    } catch { }
        return;
    }
    sbyte[] data2 = StorageUtil.ReadSBytes(globalStorageKey);
    if (data2 != null)
    {
        LoadSettings(data2);
        UpdTouch_NewUI();
    }
}

// RVA: 0x3DA290 Offset: 0x3D8E90 VA: 0x103DA290
public sbyte[] SerializeSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteInt(excludedCharIds.Count);
    foreach (int id in excludedCharIds)
    {
        writer.WriteInt3(id);
    }
    writer.WriteInt(excludedClanIds.Count);
    foreach (int id in excludedClanIds)
    {
        writer.WriteInt3(id);
    }
    AutoSettingsPersistHelper.AppendAttackCharFlags(writer, this);
    return writer.ToBytes();
}

// RVA: 0x3D8CA0 Offset: 0x3D78A0 VA: 0x103D8CA0 Slot: 5
public void perform(int a, object b) {
    List<UIWidget> list;
    ToggleOptionItem item;
    switch (a)
    {
        case 1:
            list = new List<UIWidget>();
            item = new ToggleOptionItem("Tự Đánh Người", flagEnabled, 2, this, null);
            item.enabled = true;
            list.Add(item);
            item = new ToggleOptionItem("Tối Ưu Góc Lag", flagPrioritizeDisciple);
            item.enabled = true;
            list.Add(item);
            item = new ToggleOptionItem("Triệt Hạ Trái Đất", planetFlags[0]);
            item.enabled = true;
            list.Add(item);
            item = new ToggleOptionItem("Triệt Hạ Namếc", planetFlags[1]);
            item.enabled = true;
            list.Add(item);
            item = new ToggleOptionItem("Triệt Hạ Xayda", planetFlags[2]);
            item.enabled = true;
            list.Add(item);
            item = new ToggleOptionItem("Ưu Tiên Đệ Tử", planetFlags[3]);
            item.enabled = true;
            list.Add(item);
            list.Add(new EditableValueItem("Đánh Người HP Dưới:", charListInput));
            list.Add(new EditableValueItem("Loại Người Có Khiên HP Trên:", hpSkipInput));
            list.Add(new EditableValueItem("Danh Sách CharID Loại Trừ:", clanListInput));
            list.Add(new EditableValueItem("Danh Sách ClanID Loại Trừ:", hpBelowInput));
            list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 7));
            list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 8));
            list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 9));
            DialogWindow.instance.Show("Tàn Sát Người", -290, 230, list);
            return;
        case 2:
            if (flagEnabled.value)
            {
                AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.AttackChar);
                ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(moduleName, 100f, new Action(onAttackTick));
            }
            else
            {
                ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(moduleName);
            }
            return;
        case 3:
            list = new List<UIWidget>();
            if (Char.GetChar() != null && Char.GetChar().vSkill != null)
            {
                for (int i = 0; i < Char.GetChar().vSkill.Size(); i++)
                {
                    Skill skill = (Skill)Char.GetChar().vSkill.Get(i);
                    if (skill != null && skill.template != null)
                    {
                        list.Add(new ToggleOptionItem(skill.template.name, skill.template.icon_nes));
                    }
                }
            }
            DialogWindow.instance.Show("Select Skill", 150, 165, list);
            return;
        case 4:
        {
            TField btn = b as TField;
            if (btn == null)
            {
                return;
            }
            try {
                btn.setFocused(false);
                lastAttackTime = System.Int64.Parse(btn.text);
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage(string.Concat("HP Giới Hạn: ", NinjaUtil.getDate2(lastAttackTime)), 0);
                }
                return;
            } catch { if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("HP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 5:
        {
            TField btn = b as TField;
            if (btn == null)
            {
                return;
            }
            try {
                btn.setFocused(false);
                excludedCharIds.Clear();
                if (!string.IsNullOrWhiteSpace(btn.text))
                {
                    string[] parts = btn.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length == 0)
                        {
                            continue;
                        }
                        excludedCharIds.Add(System.Int32.Parse(trimmed));
                    }
                }
                GameCanvas.ShowInfo(string.Concat("Danh Sách CharID:\n", string.Join(",", excludedCharIds)));
                return;
            } catch { excludedCharIds.Clear(); btn.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Danh Sách CharID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 6:
        {
            TField btn = b as TField;
            if (btn == null)
            {
                return;
            }
            try {
                btn.setFocused(false);
                excludedClanIds.Clear();
                if (!string.IsNullOrWhiteSpace(btn.text))
                {
                    string[] parts = btn.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length == 0)
                        {
                            continue;
                        }
                        excludedClanIds.Add(System.Int32.Parse(trimmed));
                    }
                }
                GameCanvas.ShowInfo(string.Concat("Danh Sách ClanID:\n", string.Join(",", excludedClanIds)));
                return;
            } catch { excludedClanIds.Clear(); btn.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Danh Sách ClanID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 7:
            AutoSettingsPersistHelper.CommitAttackCharInputs(this);
            StorageUtil.WriteSBytes(BuildListText(), SerializeSettings());
            return;
        case 8:
            try {
                AutoSettingsPersistHelper.CommitAttackCharInputs(this);
                if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
                {
                    CrossProcessFileIo.WriteTextAtomic("Data\\char_id_exclusion.ini", string.Join(",", excludedCharIds));
                    CrossProcessFileIo.WriteTextAtomic("Data\\clan_id_exclusion.ini", string.Join(",", excludedClanIds));
                }
                StorageUtil.WriteSBytes(globalStorageKey, SerializeSettings());
                return;
            } catch { }
            break;
        case 9:
            StorageUtil.SaveText(BuildListText());
            if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
            {
                try {
                excludedCharIds.Clear();
                string text = CrossProcessFileIo.ReadTextSafe("Data\\char_id_exclusion.ini") ?? string.Empty;
                foreach (string p in text.Split(',')) { int v; if (int.TryParse(p.Trim(), out v)) excludedCharIds.Add(v); }
                } catch { excludedCharIds.Clear(); }
                try {
                excludedClanIds.Clear();
                string text2 = CrossProcessFileIo.ReadTextSafe("Data\\clan_id_exclusion.ini") ?? string.Empty;
                foreach (string p in text2.Split(',')) { int v; if (int.TryParse(p.Trim(), out v)) excludedClanIds.Add(v); }
                } catch { excludedClanIds.Clear(); }
                clanListInput.SetText(string.Join(",", excludedCharIds));
                hpBelowInput.SetText(string.Join(",", excludedClanIds));
                AutoSettingsPersistHelper.LoadAttackCharGlobalFlagsOnly(this);
                UpdTouch_NewUI();
                return;
            }
            {
                sbyte[] data = StorageUtil.ReadSBytes(globalStorageKey);
                if (data == null)
                {
                    return;
                }
                LoadSettings(data);
                UpdTouch_NewUI();
            }
            return;
        case 10:
        {
            TField btn = b as TField;
            if (btn == null)
            {
                return;
            }
            try {
                {
                    btn.setFocused(false);
                    skipHpThreshold = System.Int64.Parse(btn.text);
                    if (GameScr.ds_hvx != null)
                    {
                        GameScr.ds_hvx.HandleSystemMessage(string.Concat("HP Bỏ Qua: ", NinjaUtil.getDate2(skipHpThreshold)), 0);
                    }
                }
                return;
            } catch { if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("HP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        default:
            return;
    }
}

// RVA: 0x3DA0B0 Offset: 0x3D8CB0 VA: 0x103DA0B0 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector vec = new MyVector();
    vec.Add(new Command("Chức Năng", this, 1, null));
    vec.Add(new Command("Cài Đặt\nKỹ Năng\nTàn Sát", this, 3, null));
    GameCanvas.menu.OpenMenu(vec, 0);
}

[CompilerGenerated]
// RVA: 0x3DBE90 Offset: 0x3DAA90 VA: 0x103DBE90
private void onAttackTick() {
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.AttackChar)) return;
    Stop();
}

// RVA: 0x3D8790 Offset: 0x3D7390 VA: 0x103D8790
static AutoAttackCharModule() { }

// RVA: 0x3DB9B0 Offset: 0x3DA5B0 VA: 0x103DB9B0
public bool IsValidTarget(Char a) {
    if (a == null)
    {
        return false;
    }
    Char me = Char.GetChar();
    if (me == null)
    {
        return false;
    }
    if (a.cHP <= 0)
    {
        return false;
    }
    if (lastAttackTime < a.cMaxHP)
    {
        return false;
    }
    if (a.status == 0xe)
    {
        return false;
    }
    if (a.status == 5)
    {
        return false;
    }
    if (me.cID == Math.Abs(a.cID))
    {
        return false;
    }
    if (a.hasRedName)
    {
        return false;
    }
    if (a.isAutoTarget)
    {
        return false;
    }
    if (excludedCharIds.Contains(a.cID))
    {
        return false;
    }
    if (excludedClanIds.Contains(a.clanId))
    {
        return false;
    }
    if (a.planet == 0)
    {
        if (planetFlags[0].value)
        {
            goto LAB_103dbb96;
        }
    }
    if (a.planet == 1)
    {
        if (planetFlags[1].value)
        {
            goto LAB_103dbb96;
        }
    }
    if (a.planet != 2)
    {
        return false;
    }
    if (!planetFlags[2].value)
    {
        return false;
    }
    LAB_103dbb96:
    if (a.protectEff)
    {
        if (skipHpThreshold <= a.cMaxHP)
        {
            return false;
        }
    }
    if (a.returnY > 0x32)
    {
        if (((AutoCombatModule)(object)AutoCombatModule.instance).IsStunTarget(a))
        {
            long now = TimeUtils.GetCurrentTimeMillis();
            if (a.monkeyEndTime < now)
            {
                return ((AutoTrainModule)(object)AutoTrainModule.instance).FindTargetsNear(a.cx, a.cy) != null;
            }
        }
    }
    return false;
}

// RVA: 0x3DA500 Offset: 0x3D9100 VA: 0x103DA500
public void LoadSettings(sbyte[] a) {
    try {
        excludedCharIds.Clear();
        excludedClanIds.Clear();
        DataInputStream reader = new DataInputStream(a);
        int count1 = reader.ReadInt3();
        for (int i = 0; i < count1; i++)
        {
            excludedCharIds.Add(reader.read());
        }
        int count2 = reader.ReadInt3();
        for (int i = 0; i < count2; i++)
        {
            excludedClanIds.Add(reader.read());
        }
        clanListInput.SetText(string.Join(",", excludedCharIds));
        hpBelowInput.SetText(string.Join(",", excludedClanIds));
        AutoSettingsPersistHelper.ReadAttackCharFlags(reader, this);

    } catch { }
}

// RVA: 0x3DA1D0 Offset: 0x3D8DD0 VA: 0x103DA1D0
public string BuildListText() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return globalStorageKey;
    }
    return string.Concat(me.GetIdText(), "_", globalStorageKey);
}

// RVA: 0x3DABB0 Offset: 0x3D97B0 VA: 0x103DABB0
public void Stop() {
    tickCounter = tickCounter + 1;
    Char me = Char.GetChar();
    if (me == null || me.meDead)
    {
        return;
    }
    if (planetFlags[3].value && GameScr.ll_hpz != null)
    {
        bool needScan = false;
        if (me.charFocus == null)
        {
            needScan = true;
        }
        else if (!me.charFocus.nameFlagDollar && !me.charFocus.nameFlagHash)
        {
            needScan = true;
        }
        if (needScan)
        {
            for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
            {
                Char ch = (Char)GameScr.ll_hpz.Get(i);
                if (ch != null && (ch.nameFlagHash || ch.nameFlagDollar) && IsValidTarget(ch))
                {
                    me.charFocus = ch;
                    break;
                }
            }
        }
    }
    if (me.charFocus == null)
    {
        if (GameScr.ll_hpz != null)
        {
            for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
            {
                Char ch = (Char)GameScr.ll_hpz.Get(i);
                if (ch != null && IsValidTarget(ch))
                {
                    me.charFocus = ch;
                    break;
                }
            }
        }
    }
    else
    {
        bool inMap = GameScr.ll_hpz != null && GameScr.GetCharById(me.charFocus.cID) == me.charFocus;
        if (!inMap || !IsValidTarget(me.charFocus))
        {
            me.charFocus = null;
        }
    }
    if (me.charFocus == null)
    {
        return;
    }
    ((AutoCombatModule)(object)AutoCombatModule.instance).boolSetting_jrf.value = true;
    me.mobFocus = null;
    if (me.isResetMove)
    {
        return;
    }
    if (me.skillStateY)
    {
        return;
    }
    GameScr npcTask = GameScr.getNpcTask();
    if (npcTask == null || npcTask.isCharging())
    {
        return;
    }
    if (me.hasStatusEff1)
    {
        return;
    }
    if (me.hasStatusEff2)
    {
        return;
    }
    if (me.holdEffID != 0)
    {
        return;
    }
    me.mobFocus = null;
    Skill best = null;
    if (GameScr.keySkill != null)
    {
        for (int idx = 0; idx < GameScr.keySkill.Length; idx++)
        {
            Skill skill = GameScr.keySkill[idx];
            if (skill == null || skill.paintCanNotUseSkill || skill.template == null || skill.template.icon_nes == null)
            {
                continue;
            }
            if (!skill.template.icon_nes.value)
            {
                continue;
            }
            if (me.cMP < skill.GetRemainCooldown())
            {
                continue;
            }
            if (skill.template.type == 0x13 && me.protectEff)
            {
                continue;
            }
            if (skill.template.type == 0x0d && me.isMonkey > 0)
            {
                continue;
            }
            if (skill.template.type == 0x0c && me.bossTimerEnd > 0)
            {
                continue;
            }
            if (best != null && skill.coolDown <= best.coolDown)
            {
                continue;
            }
            best = skill;
        }
    }
    if (best != null)
    {
        if (me.myskill == best)
        {
            if (best.template.isBuffToPlayer())
            {
                npcTask.UseSkill(best, true);
            }
            else if (me.myskill != null && me.myskill.template != null && me.myskill.template.icon_nes != null && !me.myskill.template.icon_nes.value)
            {
                npcTask.UseSkill(best, true);
            }
        }
        else
        {
            npcTask.UseSkill(best, true);
        }
    }
    if (me.isActionLocked)
    {
        return;
    }
    if ((tickCounter & 1) != 0)
    {
        return;
    }
    Skill cur = me.myskill;
    if (cur == null || cur.template == null)
    {
        return;
    }
    if (!cur.template.isUseAlone())
    {
        return;
    }
    Char target = me.charFocus;
    if (target == null)
    {
        return;
    }
    int dx = Math.Abs(target.cx - me.cx);
    if (dx < (cur.dx * 3) / 2)
    {
        int dy = Math.Abs(target.cy - me.cy);
        if (dy < (cur.dy * 3) / 2)
        {
            return;
        }
    }
    int tx = target.cx;
    if (tx < 0x23)
    {
        tx = 0x23;
    }
    else if (TileMap.mapPixelWidth - 0x23 < tx)
    {
        tx = TileMap.mapPixelWidth - 0x23;
    }
    if (!flagPrioritizeDisciple.value)
    {
        AttackTarget(target.returnX, target.returnY);
        int dy2 = Math.Abs(target.returnY - me.cy);
        if (dy2 < (cur.dy * 3) / 2)
        {
            return;
        }
        me.cy = target.cy;
    }
    else
    {
        me.isSetPos = false;
        me.eProtect = null;
        if (me.currentMovePoint != null)
        {
            me.currentMovePoint.removeAllElements();
        }
        int ty = target.cy;
        int cnt = ty > 1 ? ty : 1;
        AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
        System.Collections.Generic.List<Part> found = train != null ? train.FindTargetsNear(tx, cnt) : null;
        if (found == null || found.Count == 0 || TileMap.mapTileWidth <= 0)
        {
            if (AutoController.instance != null)
            {
                ((AutoController)(object)AutoController.instance).ConvertCoordinates(tx, ty);
            }
            return;
        }
        if (!GameScr.autoCombatOn)
        {
            int y2 = ((AutoController)(object)AutoController.instance).ComputeValueByPair(tx, target.cy);
            AttackTarget(tx, y2);
            int dy3 = Math.Abs(ty - me.cy);
            if (dy3 < (cur.dy * 3) / 2)
            {
                return;
            }
            me.cy = target.cy;
        }
        else
        {
            Part last = found[found.Count - 1];
            int v = last.type;
            me.cx = (v % TileMap.mapTileWidth) * TileMap.size + TileMap.size / 2;
            me.cy = (v / TileMap.mapTileWidth + 1) * TileMap.size;
        }
    }
    ((Service)(object)Service.GetInstance()).petInfo();
}

// RVA: 0x3DBC70 Offset: 0x3DA870 VA: 0x103DBC70
public void AttackTarget(int a, int b) {
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    me.isSetPos = false;
    me.eProtect = null;
    if (me.currentMovePoint != null)
    {
        me.currentMovePoint.removeAllElements();
    }
    Service service;
    if (GameScr.autoCombatOn == false) {
        me.cx = a;
        me.cy = b;
        Service.GetInstance().petInfo();
        me.cx = a;
        me.cy = b + 1;
        Service.GetInstance().petInfo();
        me.cx = a;
        me.cy = b;
        service = Service.GetInstance();
    }
    else {
        me.cx = a;
        me.cy = b;
        service = Service.GetInstance();
    }
    service.petInfo();
}
}


