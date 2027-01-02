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


public class AutoCombatModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoCombatModule instance = new AutoCombatModule(); // 0x0
public static string charStateTimerKey = "use-skill"; // 0x4
public static string stunTimerKey = "pet-request"; // 0x8
public static string settingsKey = "auto-skill"; // 0xC
public static string skillSettingsKey = "auto_screen-skill"; // 0x10
public BoolHolder boolSetting_jrf; // 0x8
public BoolHolder boolSetting_jrg; // 0xC
public bool stunListDirty; // 0x10
public BoolHolder flagAntiShockDamage; // 0x14
public LongHolder antiShockDamageThreshold; // 0x18
public TField antiShockThresholdInput; // 0x1C
public Coroutine coroutine_jrl; // 0x20
public BoolHolder flagAutoStun; // 0x24
public BoolHolder flagTeleportToStunTarget; // 0x28
public BoolHolder boolSetting_jro; // 0x2C
public BoolHolder boolSetting_jrp; // 0x30
public BoolHolder boolSetting_jrq; // 0x34
public BoolHolder boolSetting_jrr; // 0x38
public BoolHolder flagSelfHealOnHealSkill; // 0x3C
public HashSet<int> stunTargetCharIds; // 0x40
public HashSet<string> stunTargetNames; // 0x44
public HashSet<int> stunTargetClanIds; // 0x48
public TField stunTargetNameInput; // 0x4C
public TField stunTargetCharIdInput; // 0x50
public TField stunTargetClanIdInput; // 0x54
public long lastSkillSendTime; // 0x58
public long lastMoveTime; // 0x60
public long lastGotoTime; // 0x68
public BoolHolder flagAutoTrainSpecialSkill; // 0x70
public BoolHolder flagExitWhenTrainingSkill; // 0x74
public long lastGuardCheckTime; // 0x78
private long cooldownEndTime; // 0x80
public long lastSpecialSkillTime; // 0x88
private long lastAttackPacketSentMs;
private long lastSkillSwitchMs;
private const long MinInterSkillGapMs = 90L;

internal void NoteSkillSwitched(long nowMs) { lastSkillSwitchMs = nowMs; }

// Methods

// RVA: 0x1AE660 Offset: 0x1AD260 VA: 0x101AE660 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector vec = new MyVector();
    vec.Add(new Command("Chức Năng", this, 1, null));
    vec.Add(new Command("Chống\nSock Damage\n(Xayda)", this, 4, null));
    vec.Add(new Command("Auto\nKhống Chế", this, 6, null));
    vec.Add(new Command("Luyện Chiêu\nĐặc Biệt", this, 14, null));
    vec.Add(new Command("Cài Đặt\nGán Chiêu", this, 15, null));
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x1B13B0 Offset: 0x1AFFB0 VA: 0x101B13B0
public void SetTimestamp(long a) {
    if (flagAntiShockDamage == null || !flagAntiShockDamage.value || coroutine_jrl != null || Main.main == null)
    {
        return;
    }
    if (antiShockDamageThreshold == null || a < antiShockDamageThreshold.value)
    {
        return;
    }
    Skill sk = GetSkillByIndex(0x19);
    if (sk == null)
    {
        return;
    }
    if (sk.paintCanNotUseSkill)
    {
        return;
    }
    flagAntiShockDamage.value = false;
    CombatLoopIterator it = new CombatLoopIterator(0);
    it.owner = this;
    coroutine_jrl = Main.main.StartCoroutine(it);
}

// RVA: 0x1ABED0 Offset: 0x1AAAD0 VA: 0x101ABED0
public void Update() {
    long now = mSystem.CurrentTimeMillis();
    Skill[] skills = GameScr.keySkill;
    if (skills != null)
    {
        for (int i = 0; i < skills.Length; i++)
        {
            Skill sk = skills[i];
            if (sk == null)
            {
                continue;
            }
            sk.paintCanNotUseSkill = !(sk.GetCooldownDuration() + sk.lastTimeUseThisSkill <= now);
        }
    }
    if (boolSetting_jrf.value)
    {
        CastSkill();
    }
    if (flagAutoStun.value)
    {
        MoveToTarget();
    }
    AutoControlArbiter.SyncSpecialTrainEdge(flagAutoTrainSpecialSkill.value);
    if (flagAutoTrainSpecialSkill.value)
    {
        RefreshCombatState();
    }
    return;
}

// RVA: 0x1AE810 Offset: 0x1AD410 VA: 0x101AE810
public string GetCharKey() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return settingsKey;
    }
    return me.GetIdText() + "_" + settingsKey;
}

// RVA: 0x1AC120 Offset: 0x1AAD20 VA: 0x101AC120
public AutoCombatModule() {
    boolSetting_jrf = new BoolHolder();
    boolSetting_jrg = new BoolHolder();
    flagAntiShockDamage = new BoolHolder();
    antiShockDamageThreshold = new LongHolder(2500000000L);
    flagAutoStun = new BoolHolder();
    flagTeleportToStunTarget = new BoolHolder();
    boolSetting_jro = new BoolHolder();
    boolSetting_jrp = new BoolHolder();
    boolSetting_jrq = new BoolHolder();
    boolSetting_jrr = new BoolHolder();
    flagSelfHealOnHealSkill = new BoolHolder();
    stunTargetCharIds = new HashSet<int>();
    stunTargetNames = new HashSet<string>();
    stunTargetClanIds = new HashSet<int>();
    flagAutoTrainSpecialSkill = new BoolHolder();
    flagExitWhenTrainingSkill = new BoolHolder(true);
    SubmitIconButton btn = new SubmitIconButton(this, 5);
    btn.hintText = "hp";
    btn.width = 0x50;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_NUMERIC;
    btn.maxLength = 0xC;
    antiShockThresholdInput = btn.SetText(antiShockDamageThreshold.value.ToString());
    btn = new SubmitIconButton(this, 7);
    btn.hintText = "mỗi CharID cách nhau bằng dấu ','";
    btn.width = 0xA0;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_ANY;
    btn.maxLength = 500;
    stunTargetCharIdInput = btn.SetText(string.Join(',', stunTargetCharIds));
    btn = new SubmitIconButton(this, 8);
    btn.hintText = "mỗi Name cách nhau bằng dấu ','";
    btn.width = 0xA0;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_ANY;
    btn.maxLength = 500;
    stunTargetNameInput = btn.SetText(string.Join(',', stunTargetNames));
    btn = new SubmitIconButton(this, 9);
    btn.hintText = "mỗi ClanID cách nhau bằng dấu ','";
    btn.width = 0xA0;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_ANY;
    btn.maxLength = 500;
    stunTargetClanIdInput = btn.SetText(string.Join(',', stunTargetClanIds));
}

// RVA: 0x1AFC40 Offset: 0x1AE840 VA: 0x101AFC40
public void RefreshCharState() {
    Char me = Char.GetChar();
    if (me == null) return;
    if (me.status == 14)
    {
        return;
    }
    if (me.status == 5)
    {
        return;
    }
    if (me.isResetMove)
    {
        return;
    }
    if (me.skillStateY)
    {
        return;
    }
    if (me.isPunchKickSkill())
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
    if (me.getSkillPaintFrames() != null)
    {
        return;
    }
    if (me.vSkill == null)
    {
        return;
    }
    Skill best = null;
    for (int i = 0; i < me.vSkill.Size(); i++)
    {
        Skill sk = (Skill)me.vSkill.Get(i);
        if (sk == null || sk.paintCanNotUseSkill || sk.template == null || sk.template.icon_ner == null)
        {
            continue;
        }
        if (sk.template.icon_ner.value)
        {
            if (sk.GetRemainCooldown() <= me.cMP)
            {
                if (sk.template.type == 0x13 && me.protectEff)
                {
                    continue;
                }
                if (sk.template.type == 0x0D && me.isMonkey > 0)
                {
                    continue;
                }
                if (sk.template.type == 0x0C && me.bossTimerEnd > 0)
                {
                    continue;
                }
                if (best == null || best.coolDown < sk.coolDown)
                {
                    best = sk;
                }
            }
        }
    }
    if (best == null)
    {
        return;
    }
    if (best.template.type == 7)
    {
        if (me.myskill == best)
        {
            if (boolSetting_jrf.value)
            {
                return;
            }
            long now = TimeUtils.GetCurrentTimeMillis();
            if (now - lastSpecialSkillTime < 1000)
            {
                return;
            }
            best.lastTimeUseThisSkill = now;
            SendSkillPacket(me);
            return;
        }
    }
    npcTask.UseSkill(best, true);
}

// RVA: 0x1B14E0 Offset: 0x1B00E0 VA: 0x101B14E0
public IEnumerator RunSkillLoop() {
    CombatLoopIterator it = new CombatLoopIterator(0);
    it.owner = this;
    return it;
}

// RVA: 0x1B0790 Offset: 0x1AF390 VA: 0x101B0790
public bool IsStunTarget(Char a) {
    if (a == null)
    {
        return false;
    }
    Char me = Char.GetChar();
    if (me == null || me.myskill == null)
    {
        return false;
    }
    if (TileMap.mapID == 0x71)
    {
        if (a.cTypePk == 5)
        {
            return true;
        }
        return a.cTypePk == 3;
    }
    if (me.myskill.template == null)
    {
        return false;
    }
    if (a.status != 0xE && a.status != 5)
    {
        if (me.myskill.template.skillKind != 2)
        {
            if (me.cFlag == 8 && a.cFlag != 0)
            {
                return true;
            }
            if (me.cFlag != 0 && a.cFlag == 8)
            {
                return true;
            }
            if (me.cFlag != a.cFlag && me.cFlag != 0 && a.cFlag != 0)
            {
                return true;
            }
            if (a.cTypePk == 3 && me.cTypePk == 3)
            {
                return true;
            }
            if (me.cTypePk == 5)
            {
                return true;
            }
            if (a.cTypePk == 5)
            {
                return true;
            }
            if (me.cTypePk == 1 && a.cTypePk == 1)
            {
                return true;
            }
            if (me.cTypePk == 4 && a.cTypePk == 4)
            {
                return true;
            }
        }
    }
    if (me.myskill.template.skillKind == 2)
    {
        return a.cTypePk != 5;
    }
    return false;
}

// RVA: 0x1AEA50 Offset: 0x1AD650 VA: 0x101AEA50
public sbyte[] SaveSettings() {
    DataOutputStream w = new DataOutputStream();
    w.WriteInt(stunTargetCharIds.Count);
    foreach (int v in stunTargetCharIds)
    {
        w.WriteInt3(v);
    }
    w.WriteInt(stunTargetNames.Count);
    foreach (string v in stunTargetNames)
    {
        w.WriteString(v);
    }
    w.WriteInt(stunTargetClanIds.Count);
    foreach (int v in stunTargetClanIds)
    {
        w.WriteInt3(v);
    }
    AutoSettingsPersistHelper.AppendStunFlags(w, this);
    return w.ToBytes();
}

// RVA: 0x1AF0B0 Offset: 0x1ADCB0 VA: 0x101AF0B0
public void SaveStunLists() {
    sbyte[] data = StorageUtil.ReadSBytes(GetCharKey());
    if (data != null)
    {
        LoadSkillSettings(data);
        goto fallback;
    }
    try {
        if ((int)Application.platform != 11 && (int)Application.platform != 8)
        {
        string text = null;
        string[] parts = null;
        try {
                stunTargetCharIds.Clear();
                text = CrossProcessFileIo.ReadTextSafe("Data\\stun_char_id.ini") ?? string.Empty;
                parts = text.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    int parsed;
                    if (int.TryParse(parts[i].Trim(), out parsed))
                    {
                        stunTargetCharIds.Add(parsed);
                    }
                }

        } catch { stunTargetCharIds.Clear(); }
        try {
                stunTargetNames.Clear();
                text = CrossProcessFileIo.ReadTextSafe("Data\\stun_char_name.ini") ?? string.Empty;
                parts = text.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    string trimmed = parts[i].Trim();
                    if (trimmed.Length > 0)
                    {
                        stunTargetNames.Add(trimmed);
                    }
                }

        } catch { stunTargetNames.Clear(); }
        try {
                stunTargetClanIds.Clear();
                text = CrossProcessFileIo.ReadTextSafe("Data\\stun_clan_id.ini") ?? string.Empty;
                parts = text.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    int parsed;
                    if (int.TryParse(parts[i].Trim(), out parsed))
                    {
                        stunTargetClanIds.Add(parsed);
                    }
                }

        } catch { stunTargetClanIds.Clear(); }
            stunTargetCharIdInput.SetText(string.Join(",", stunTargetCharIds));
            stunTargetNameInput.SetText(string.Join(",", stunTargetNames));
            stunTargetClanIdInput.SetText(string.Join(",", stunTargetClanIds));
            AutoSettingsPersistHelper.LoadStunFlagsFromGlobal(this);
            goto fallback;
        }

    } catch { }
    data = StorageUtil.ReadSBytes(settingsKey);
    if (data != null)
    {
        LoadSkillSettings(data);
        goto fallback;
    }
    fallback:
    try {
        data = StorageUtil.ReadSBytes(GetConfigKey());
        if (data == null)
        {
            data = StorageUtil.ReadSBytes(GetSkillKey());
            if (data == null)
            {
                Char me = Char.GetChar();
                if (me == null || me.nClass == null || me.nClass.skillTemplates == null || GameScr.keySkill == null)
                {
                    return;
                }
                for (int u = 0; u < me.nClass.skillTemplates.Length && u < GameScr.keySkill.Length; u++)
                {
                    GameScr.keySkill[u] = me.GetSkillByTemplate(me.nClass.skillTemplates[u]);
                }
                GameScr npcTask = GameScr.getNpcTask();
                if (npcTask != null)
                {
                    npcTask.checkDoubleClick();
                }
                return;
            }
        }
        LoadSettings(data);

    } catch { }
}

// RVA: 0x1B0DF0 Offset: 0x1AF9F0 VA: 0x101B0DF0
private void BuildStunList() {
    if (!stunListDirty)
    {
        return;
    }
    MyVector vec = GameScr.ll_hqd;
    if (vec == null || vec.Size() == 0)
    {
        return;
    }
    Char me = Char.GetChar();
    if (me == null || me.myskill == null || me.myskill.template == null)
    {
        return;
    }
    GameScr npcTask = GameScr.getNpcTask();
    if (npcTask == null)
    {
        return;
    }
    Skill cur = me.myskill;
    if (AutoPetModule.instance != null && AutoPetModule.instance.petTemplate != null)
    {
        if (cur.template.type != AutoPetModule.instance.petTemplate.type)
        {
            Skill sk = me.GetSkillByTemplate(AutoPetModule.instance.petTemplate);
            if (sk == null)
            {
                return;
            }
            npcTask.UseSkill(sk, true);
        }
    }
    if (cur.template.skillKind == 3)
    {
        return;
    }
    if (cur.paintCanNotUseSkill)
    {
        return;
    }
    Mob target = null;
    int bestDist = -1;
    for (int i = 0; i < vec.Size(); i++)
    {
        Mob mob = (Mob)vec.Get(i);
        if (mob == null || !npcTask.isMobAttackable(mob))
        {
            continue;
        }
        int dx = me.cx - mob.xFirst;
        int dy = me.cy - mob.yFirst;
        int dist = dy * dy + dx * dx;
        if (target == null || dist > bestDist)
        {
            target = mob;
            bestDist = dist;
        }
    }
    if (target == null)
    {
        return;
    }
    me.mobFocus = target;
    if (npcTask.isMobAttackable(me.mobFocus))
    {
        cur.lastTimeUseThisSkill = mSystem.CurrentTimeMillis();
        SendSkillPacket(target);
        stunListDirty = false;
        return;
    }
}

[CompilerGenerated]
// RVA: 0x1B2980 Offset: 0x1B1580 VA: 0x101B2980
private void TickCombatSkills() {
    RefreshCharState();
}

// RVA: 0x1B12A0 Offset: 0x1AFEA0 VA: 0x101B12A0
public Skill GetSkillByIndex(int a) {
    Char me = Char.GetChar();
    if (me == null || me.vSkill == null)
    {
        return null;
    }
    for (int i = 0; i < me.vSkill.Size(); i++)
    {
        Skill skill = (Skill)me.vSkill.Get(i);
        if (skill != null && skill.template != null && skill.template.type == a)
        {
            return skill;
        }
    }
    return null;
}

// RVA: 0x1AF840 Offset: 0x1AE440 VA: 0x101AF840
public void LoadSettings(sbyte[] a) {
    Char me = Char.GetChar();
    if (a == null || me == null || GameScr.keySkill == null)
    {
        return;
    }
    DataInputStream reader = new DataInputStream(a);
    sbyte count = reader.ReadSByte();
    for (int i = 0; i < count && i < GameScr.keySkill.Length; i++)
    {
        short id = reader.ReadShort();
        Skill skill = null;
        if (id != -1)
        {
            skill = me.GetSkill(id);
        }
        GameScr.keySkill[i] = skill;
    }
    GameScr npcTask = GameScr.getNpcTask();
    if (npcTask != null)
    {
        npcTask.checkDoubleClick();
    }
}

// RVA: 0x1AF9D0 Offset: 0x1AE5D0 VA: 0x101AF9D0
public sbyte[] SaveSkillSettings() {
    DataOutputStream w = new DataOutputStream();
    Skill[] arr = GameScr.keySkill;
    if (arr == null)
    {
        w.WriteInt(0);
        return w.ToBytes();
    }
    w.WriteInt(arr.Length);
    for (int i = 0; i < arr.Length; i++)
    {
        Skill sk = arr[i];
        if (sk == null || sk.template == null)
        {
            w.WriteInt2(-1);
            continue;
        }
        w.WriteShort((short)sk.template.type);
    }
    return w.ToBytes();
}

// RVA: 0x1AC690 Offset: 0x1AB290 VA: 0x101AC690 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
        {
            List<UIWidget> list = new List<UIWidget>();
            ToggleOptionItem item1 = new ToggleOptionItem("Tự Động Đánh", boolSetting_jrf, 1, this, null);
            item1.enabled = true;
            list.Add(item1);
            ToggleOptionItem item2 = new ToggleOptionItem("Đánh Khi Đệ Cần", boolSetting_jrg, 3, this, null);
            item2.enabled = true;
            list.Add(item2);
            ToggleOptionItem item3 = new ToggleOptionItem("Sử Dụng Khiên Khi Bom", boolSetting_jro);
            item3.enabled = true;
            list.Add(item3);
            ToggleOptionItem item4 = new ToggleOptionItem("Bom Nhanh (Ẩn Anim)", boolSetting_jrp);
            item4.enabled = true;
            list.Add(item4);
            ToggleOptionItem item5 = new ToggleOptionItem("Bom Ẩn HP (Ẩn xHP)", boolSetting_jrq);
            item5.enabled = true;
            list.Add(item5);
            ToggleOptionItem item6 = new ToggleOptionItem("Đổi Khu Trước Khi Bom", boolSetting_jrr);
            item6.enabled = true;
            list.Add(item6);
            ToggleOptionItem item7 = new ToggleOptionItem("Buff Vào Bản Thân Khi Dùng Chiêu Trị Thương", flagSelfHealOnHealSkill);
            list.Add(item7);
            if (Char.GetChar() != null && Char.GetChar().vSkill != null)
            {
                for (int i = 0; i < Char.GetChar().vSkill.Size(); i++)
                {
                    Skill skill = (Skill)Char.GetChar().vSkill.Get(i);
                    if (skill != null && skill.template != null)
                    {
                        SkillAutoUsePanel panel = new SkillAutoUsePanel(skill.template, 2, this);
                        panel.enabled = true;
                        list.Add(panel);
                    }
                }
            }
            DialogWindow.instance.Show("Auto Skill", -300, 165, list);
            return;
        }
        case 2:
        {
            Char me = Char.GetChar();
            if (me == null || me.vSkill == null)
            {
                (DelayTimerManager.instance).RemoveTimer(charStateTimerKey);
                return;
            }
            int i = 0;
            while (true)
            {
                if (me.vSkill.Size() <= i)
                {
                    (DelayTimerManager.instance).RemoveTimer(charStateTimerKey);
                    return;
                }
                Skill skill = (Skill)me.vSkill.Get(i);
                if (skill != null && skill.template != null && skill.template.icon_ner != null && skill.template.icon_ner.value)
                {
                    break;
                }
                i++;
            }
            DelayTimerManager dtm = DelayTimerManager.instance;
            if (dtm.HasTimer(charStateTimerKey))
            {
                return;
            }
            dtm.ScheduleTimer(charStateTimerKey, 100f, new Action(TickCombatSkills));
            return;
        }
        case 3:
        {
            if (!boolSetting_jrg.value)
            {
                DelayTimerManager dtm = DelayTimerManager.instance;
                dtm.RemoveTimer(stunTimerKey);
                return;
            }
            else
            {
                Char me = Char.GetChar();
                if (me == null || me.myskill == null || me.myskill.template == null)
                {
                    GameCanvas.ShowInfo("Vui lòng chọn một chiêu trước!");
                    boolSetting_jrg.value = false;
                    return;
                }
                {
                if (AutoPetModule.instance != null)
                {
                    AutoPetModule.instance.petTemplate = me.myskill.template;
                }
                GameCanvas.ShowInfo("Đã auto bằng " + me.myskill.template.name + ".\nĐể thay đổi chiêu hãy auto và chọn lại chiêu đánh mới!");
                DelayTimerManager dtm = DelayTimerManager.instance;
                dtm.ScheduleTimer(stunTimerKey, 1000f, new Action(TickAutoStun));
                return;
                }
            }
        }
        case 4:
        {
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", flagAntiShockDamage));
            list.Add(new EditableValueItem("Dùng Chiêu Đặc Biệt Khi HP Dưới:", antiShockThresholdInput));
            DialogWindow.instance.Show("Auto Anti Sock Damage", 245, 80, list);
            return;
        }
        case 5:
        {
            SubmitIconButton input = b as SubmitIconButton;
            if (input == null)
            {
                return;
            }
            input.setFocused(false);
            long value;
            if (!long.TryParse(input.text, out value) || value < 0)
            {
                if (InfoMe.me != null)
                {
                    InfoMe.me.HandleSystemMessage("HP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                }
                return;
            }
            antiShockDamageThreshold.value = value;
            InfoMe cm = InfoMe.me;
            if (cm != null)
            {
                cm.HandleSystemMessage("Dùng Chiêu Đặc Biệt Khi HP Dưới: " + antiShockDamageThreshold.value.ToString("N0"), 0);
            }
            return;
        }
        case 6:
        {
            stunTargetCharIdInput.SetText(string.Join(",", stunTargetCharIds));
            stunTargetNameInput.SetText(string.Join(",", stunTargetNames));
            {
            stunTargetClanIdInput.SetText(string.Join(",", stunTargetClanIds));
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", flagAutoStun));
            list.Add(new ToggleOptionItem("Tự Động Dịch Chuyển Tức Thời Theo Mục Tiêu", flagTeleportToStunTarget));
            list.Add(new EditableValueItem("Danh Sách CharID:", stunTargetCharIdInput));
            list.Add(new EditableValueItem("Danh Sách Tên:", stunTargetNameInput));
            list.Add(new EditableValueItem("Danh Sách ClanID:", stunTargetClanIdInput));
            list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 10));
            list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 11));
            list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 12));
            DialogWindow.instance.Show("Auto Stun", 270, 230, list);
            return;
            }
            break;
        }
        case 7:
        {
            SubmitIconButton input = b as SubmitIconButton;
            if (input == null)
            {
                break;
            }
            try {
                input.setFocused(false);
                if (stunTargetCharIds == null)
                {
                    break;
                }
                stunTargetCharIds.Clear();
                if (!string.IsNullOrWhiteSpace(input.text))
                {
                    string[] parts = input.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length == 0)
                        {
                            continue;
                        }
                        stunTargetCharIds.Add(int.Parse(trimmed));
                    }
                }
                GameCanvas.ShowInfo("Danh Sách CharID:\n" + string.Join(",", stunTargetCharIds));
            } catch { if (stunTargetCharIds != null) stunTargetCharIds.Clear(); input.SetText(string.Empty); if (InfoMe.me != null) InfoMe.me.HandleSystemMessage("Danh Sách CharID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 8:
        {
            SubmitIconButton input = b as SubmitIconButton;
            if (input == null)
            {
                break;
            }
            try {
                input.setFocused(false);
                if (stunTargetNames == null)
                {
                    break;
                }
                stunTargetNames.Clear();
                if (!string.IsNullOrWhiteSpace(input.text))
                {
                    string[] parts = input.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length > 0)
                        {
                            stunTargetNames.Add(trimmed);
                        }
                    }
                }
                GameCanvas.ShowInfo("Danh Sách Name:\n" + string.Join(",", stunTargetNames));
            } catch { if (stunTargetNames != null) stunTargetNames.Clear(); input.SetText(string.Empty); if (InfoMe.me != null) InfoMe.me.HandleSystemMessage("Danh Sách Name Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 9:
        {
            SubmitIconButton input = b as SubmitIconButton;
            if (input == null)
            {
                break;
            }
            try {
                input.setFocused(false);
                if (stunTargetClanIds == null)
                {
                    break;
                }
                stunTargetClanIds.Clear();
                if (!string.IsNullOrWhiteSpace(input.text))
                {
                    string[] parts = input.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length == 0)
                        {
                            continue;
                        }
                        stunTargetClanIds.Add(int.Parse(trimmed));
                    }
                }
                GameCanvas.ShowInfo("Danh Sách ClanID:\n" + string.Join(",", stunTargetClanIds));
            } catch { if (stunTargetClanIds != null) stunTargetClanIds.Clear(); input.SetText(string.Empty); if (InfoMe.me != null) InfoMe.me.HandleSystemMessage("Danh Sách ClanID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 10:
        {
            AutoSettingsPersistHelper.CommitStunInputs(this);
            StorageUtil.WriteSBytes(GetCharKey(), SaveSettings());
            if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Auto Stun Cho Tài Khoản!", 0);
            return;
        }
        case 11:
            try {
                AutoSettingsPersistHelper.CommitStunInputs(this);
                if ((int)Application.platform != 11 && (int)Application.platform != 8)
                {
                    CrossProcessFileIo.WriteTextAtomic("Data\\stun_char_id.ini", string.Join(",", stunTargetCharIds));
                    CrossProcessFileIo.WriteTextAtomic("Data\\stun_char_name.ini", string.Join(",", stunTargetNames));
                    CrossProcessFileIo.WriteTextAtomic("Data\\stun_clan_id.ini", string.Join(",", stunTargetClanIds));
                }
                StorageUtil.WriteSBytes(settingsKey, SaveSettings());
                if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Auto Stun Cho Toàn Bộ!", 0);
                return;
            } catch { }
            break;
        case 12:
            StorageUtil.SaveText(GetCharKey());
            if ((int)Application.platform != 11 && (int)Application.platform != 8)
            {
                try { stunTargetCharIds.Clear(); foreach (string p in (CrossProcessFileIo.ReadTextSafe("Data\\stun_char_id.ini") ?? "").Split(',')) { int v; if (int.TryParse(p.Trim(), out v)) stunTargetCharIds.Add(v); } } catch { stunTargetCharIds.Clear(); }
                try { stunTargetNames.Clear(); foreach (string p in (CrossProcessFileIo.ReadTextSafe("Data\\stun_char_name.ini") ?? "").Split(',')) { string t = p.Trim(); if (t.Length > 0) stunTargetNames.Add(t); } } catch { stunTargetNames.Clear(); }
                try { stunTargetClanIds.Clear(); foreach (string p in (CrossProcessFileIo.ReadTextSafe("Data\\stun_clan_id.ini") ?? "").Split(',')) { int v; if (int.TryParse(p.Trim(), out v)) stunTargetClanIds.Add(v); } } catch { stunTargetClanIds.Clear(); }
                stunTargetCharIdInput.SetText(string.Join(",", stunTargetCharIds));
                stunTargetNameInput.SetText(string.Join(",", stunTargetNames));
                stunTargetClanIdInput.SetText(string.Join(",", stunTargetClanIds));
                AutoSettingsPersistHelper.LoadStunFlagsFromGlobal(this);
                UpdTouch_NewUI();
                return;
            }
            sbyte[] data = StorageUtil.ReadSBytes(settingsKey);
            if (data == null)
            {
                return;
            }
            LoadSkillSettings(data);
            UpdTouch_NewUI();
            return;
        case 13:
        {
            if (b is int)
            {
                stunTargetCharIds.Add((int)b);
            }
            return;
        }
        case 14:
        {
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", flagAutoTrainSpecialSkill));
            list.Add(new ToggleOptionItem("Thoát Game Khi Luyện", flagExitWhenTrainingSkill));
            DialogWindow.instance.Show("Luyện Kỹ Năng", 180, 80, list);
            return;
        }
        case 15:
        {
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 16));
            list.Add(new ModuleCommandItem("Lưu Cho Hành Tinh", this, 17));
            list.Add(new ModuleCommandItem("Xóa Toàn Bộ Cài Đặt", this, 18));
            DialogWindow.instance.Show("Save Skill", 160, 120, list);
            return;
        }
        case 16:
        {
            StorageUtil.WriteSBytes(GetConfigKey(), SaveSkillSettings());
            return;
        }
        case 17:
        {
            StorageUtil.WriteSBytes(GetSkillKey(), SaveSkillSettings());
            return;
        }
        case 18:
        {
            StorageUtil.SaveText(GetConfigKey());
            StorageUtil.SaveText(GetSkillKey());
            Char me = Char.GetChar();
            if (me != null && me.nClass != null && me.nClass.skillTemplates != null && GameScr.keySkill != null)
            {
                for (int i = 0; i < me.nClass.skillTemplates.Length && i < GameScr.keySkill.Length; i++)
                {
                    GameScr.keySkill[i] = me.GetSkillByTemplate(me.nClass.skillTemplates[i]);
                }
            }
            GameScr npcTask = GameScr.getNpcTask();
            if (npcTask != null)
            {
                npcTask.checkDoubleClick();
            }
            return;
        }
    }
}

// RVA: 0x1AEDD0 Offset: 0x1AD9D0 VA: 0x101AEDD0
public void LoadSkillSettings(sbyte[] a) {
    try {
        if (stunTargetCharIds != null)
        {
            stunTargetCharIds.Clear();
            if (stunTargetNames != null)
            {
                stunTargetNames.Clear();
                if (stunTargetClanIds != null)
                {
                    stunTargetClanIds.Clear();
                    DataInputStream reader = new DataInputStream(a);
                    int count = reader.ReadInt3();
                    for (int i = 0; i < count; i++)
                    {
                        stunTargetCharIds.Add(reader.read());
                    }
                    count = reader.ReadInt3();
                    for (int i = 0; i < count; i++)
                    {
                        stunTargetNames.Add(reader.ReadString());
                    }
                    count = reader.ReadInt3();
                    for (int i = 0; i < count; i++)
                    {
                        stunTargetClanIds.Add(reader.read());
                    }
                    stunTargetCharIdInput.SetText(string.Join(",", stunTargetCharIds));
                    stunTargetNameInput.SetText(string.Join(",", stunTargetNames));
                    stunTargetClanIdInput.SetText(string.Join(",", stunTargetClanIds));
                    AutoSettingsPersistHelper.ReadStunFlags(reader, this);
                    return;
                }
            }
        }

    } catch { }
}

// RVA: 0x1AE990 Offset: 0x1AD590 VA: 0x101AE990
public string GetSkillKey() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return skillSettingsKey;
    }
    return me.planet.ToString() + "_" + skillSettingsKey;
}

// RVA: 0x1B1EC0 Offset: 0x1B0AC0 VA: 0x101B1EC0
private void RefreshCombatState() {
    if (GameScr.keySkill == null || GameScr.keySkill.Length <= 7)
    {
        flagAutoTrainSpecialSkill.setFalse();
        return;
    }
    Skill s = GameScr.keySkill[7];
    if (s == null)
    {
        flagAutoTrainSpecialSkill.setFalse();
        return;
    }
    Char me = Char.GetChar();
    if (me == null) return;
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.SpecialTrain)) return;
    if (TileMap.mapID == 0x81)
    {
    bool found = false;
    long now = mSystem.CurrentTimeMillis();
    try {
            found = false;
            if (Char.vItemTime != null)
            {
                for (int i = 0; i < Char.vItemTime.Size(); i++)
                {
                    ItemTime bf = (ItemTime)Char.vItemTime.Get(i);
                    if (bf != null && bf.idIcon == 0xEC3 && (bf.second > -1 || bf.minute > -1))
                    {
                        found = true;
                        break;
                    }
                }
            }
            now = mSystem.CurrentTimeMillis();
            if (flagExitWhenTrainingSkill.value)
            {
                if (found)
                {
                    if (!me.isPaintNewSkill)
                    {
                        if (now - lastGuardCheckTime < 2001)
                        {
                            return;
                        }
                        AutoController ac = AutoController.instance;
                        if (ac != null)
                        {
                            CrossProcessFileIo.WriteTextAtomic(ac.lockFilePath, (now + 30000).ToString());
                            if (ac.coroutine_jpb == null && Main.main != null)
                            {
                                ac.coroutine_jpb = Main.main.StartCoroutine(ac.RunGuardLoop());
                            }
                        }
                        if (GameCanvas.loginScr != null)
                        {
                            GameCanvas.loginScr.OpenAccountManager();
                        }
                        return;
                    }
                }
                lastGuardCheckTime = now;
            }

    } catch { }
    try {
            if (me.charFocus == null)
            {
                if (!s.paintCanNotUseSkill)
                {
                    if (GameCanvas.gameTick % 20 != 0)
                    {
                        return;
                    }
                    GameScr npcTask = GameScr.getNpcTask();
                    if (npcTask != null)
                    {
                        npcTask.UseSkill(s, true);
                    }
                    return;
                }
                if (!me.isPaintNewSkill)
                {
                    if (!found)
                    {
                        if (!me.hasStatusEff1)
                        {
                            if (now - cooldownEndTime < 1000)
                            {
                                return;
                            }
                            cooldownEndTime = now + 5000;
                            (Service.GetInstance()).requestMapSelect(0x17);
                            (Service.GetInstance()).confirmMenu(0x17, 2);
                            return;
                        }
                    }
                    cooldownEndTime = now + 2000;
                }
                else
                {
                    cooldownEndTime = now;
                }
                return;
            }
            Char target = GameScr.GetCharById(me.charFocus.cID);
            if (target == null)
            {
                me.charFocus = null;
            }
            if (me.charFocus != null && AutoController.instance != null)
            {
                int val = (AutoController.instance).GetComputedValue(100);
                me.eProtect = new MovePoint(100, val);
            }

    } catch { me.charFocus = null; }
        return;
    }
    if (AutoMapEngine.instance != null && AutoControlArbiter.CanGoToMap81()) (AutoMapEngine.instance).goToMap(0x81);
    return;
}

// RVA: 0x1AC010 Offset: 0x1AAC10 VA: 0x101AC010
static AutoCombatModule() { }

// RVA: 0x1AE8D0 Offset: 0x1AD4D0 VA: 0x101AE8D0
public string GetConfigKey() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return skillSettingsKey;
    }
    return me.GetIdText() + "_" + skillSettingsKey;
}

[CompilerGenerated]
public void ArmPetAttackTimer(bool enable) {
    if (!enable) { DelayTimerManager.instance.RemoveTimer(stunTimerKey); return; }
    DelayTimerManager.instance.ScheduleTimer(stunTimerKey, 1000f, new Action(TickAutoStun));
}

// RVA: 0x1B2990 Offset: 0x1B1590 VA: 0x101B2990
private void TickAutoStun() {
    BuildStunList();
}

// RVA: 0x1B01B0 Offset: 0x1AEDB0 VA: 0x101B01B0
public void CastSkill() {
    Char me = Char.GetChar();
    if (me == null || me.meDead || me.cHP <= 0 || me.status == 14 || me.status == 5) return;
    GameScr npcTask = GameScr.getNpcTask();
    if (npcTask == null) return;

    long now = TimeUtils.GetCurrentTimeMillis();
    AutoTrainModule trMod = AutoTrainModule.instance;
    if (AutoTrainShopHelper.Shared.IsBusy && !AutoControlArbiter.HasLiveBossInZone() && !AutoControlArbiter.HasLivePvpTargetInZone()) return;
    bool trainActive = trMod != null && trMod.boolSetting_juf != null && trMod.boolSetting_juf.value
        && AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Train);

    Mob target = me.mobFocus;
    bool targetValid = npcTask.isMobAttackable(target) && (!trainActive || TrainFarmOptimizer.IsMobAliveValid(trMod, target));
    if (!targetValid && trainActive && !me.isActionLocked && (GameScr.autoCombatOn || me.itemFocus == null))
    {
        Mob fastPre = TrainFarmOptimizer.SelectBestMob(trMod, me);
        if (fastPre != null && npcTask.isMobAttackable(fastPre))
        {
            me.mobFocus = fastPre;
            target = fastPre;
            targetValid = true;
        }
        else
        {
            target = null;
            targetValid = false;
        }
    }

    if (trainActive && !npcTask.isCharging() && !me.skillStateY)
    {
        TrainFarmOptimizer.TryFastPositionForTrain(trMod, me, targetValid ? target : null, me.myskill, now);
        if (!GameScr.autoCombatOn && trMod != null && (now - trMod.LastNonTdltMoveMs) < TrainFarmOptimizer.NonTdltMoveSettleMs) return;
        if (!GameScr.autoCombatOn && (now - lastSkillSwitchMs) < TrainFarmOptimizer.NonTdltSkillSwitchSettleMs) return;
        bool hasSelectedAtk;
        Skill readyAtk = TrainFarmOptimizer.PickBestReadyAttackSkill(me, target, now, out hasSelectedAtk);
        if (!GameScr.autoCombatOn && (now - lastSkillSwitchMs) < 500L
            && TrainFarmOptimizer.IsSelectedAttackSkill(me.myskill)
            && TrainFarmOptimizer.IsSkillReadyForAuto(me.myskill, now)
            && me.cMP >= me.myskill.GetRemainCooldown())
        {
            readyAtk = me.myskill;
        }
        bool willSwitch = readyAtk != null && me.myskill != readyAtk;
        long minGap = TrainFarmOptimizer.ComputeMinAttackGapMs(GameScr.autoCombatOn, willSwitch, TrainSessionTracker.Shared.DynamicFloorMs);
        if ((now - lastAttackPacketSentMs) < minGap) return;
        if (readyAtk != null)
        {
            if (willSwitch)
            {
                npcTask.UseSkill(readyAtk, true);
                lastSkillSwitchMs = now;
                if (!GameScr.autoCombatOn) return;
            }
        }
        else if (hasSelectedAtk)
        {
            return;
        }
    }

    Skill cur = me.myskill;
    if (cur == null || cur.template == null) return;
    SkillTemplate tmpl = cur.template;
    if (tmpl.skillKind == 3 || tmpl.type == 10 || tmpl.type == 11) return;
    if (!trainActive && cur.paintCanNotUseSkill) return;

    if (tmpl.type == 7 && flagSelfHealOnHealSkill.value)
    {
        if (now - lastSpecialSkillTime < 1000) return;
        cur.lastTimeUseThisSkill = now;
        cur.paintCanNotUseSkill = true;
        SendSkillPacket(me);
        return;
    }

    long cd = (tmpl.type == 0x14 || tmpl.type == 0x16 || tmpl.type == 7 || tmpl.type == 0x12 || tmpl.type == 0x17)
        ? (TrainFarmOptimizer.GetTrueSkillCooldownMs(cur) + 500L)
        : GetSkillCooldown(cur);
    if (now - cur.lastTimeUseThisSkill < cd) return;

    if (!npcTask.isMobAttackable(target) && trainActive && !me.isActionLocked && (GameScr.autoCombatOn || me.itemFocus == null))
    {
        Mob fastNext = TrainFarmOptimizer.SelectBestMob(trMod, me);
        if (fastNext != null && npcTask.isMobAttackable(fastNext) && (GameScr.autoCombatOn || TrainFarmOptimizer.IsWithinAttackRange(me, fastNext, cur)))
        {
            me.mobFocus = fastNext;
            target = fastNext;
        }
    }
    if (!npcTask.isMobAttackable(target))
    {
        Char other = me.charFocus;
        if (other == null || !IsStunTarget(other)) return;
        if (cur.coolDown >= 1000 && (cur.dx * 5 / 3 <= Math.Abs(other.cx - me.cx) || cur.dx * 5 / 3 <= Math.Abs(other.cy - me.cy))) return;
        cur.lastTimeUseThisSkill = now;
        lastAttackPacketSentMs = now;
        SendSkillPacket(other);
        return;
    }
    if (!GameScr.autoCombatOn && !TrainFarmOptimizer.IsWithinAttackRange(me, target, cur)) return;
    if (!TrainFarmOptimizer.OnAttackMob(target, now)) return;
    cur.lastTimeUseThisSkill = now;
    lastAttackPacketSentMs = now;
    SendSkillPacket(target);
}

// RVA: 0x1B2740 Offset: 0x1B1340 VA: 0x101B2740
public void MoveToPosition(int a, int b) {
    Char me = Char.GetChar();
    if (me == null) return;
    Service svc;
    if (GameScr.autoCombatOn == false)
    {
        me.cx = a;
        me.cy = b;
        svc = Service.GetInstance();
        svc.petInfo();
        me.cx = a;
        me.cy = b + 1;
        svc = Service.GetInstance();
        svc.petInfo();
        me.cx = a;
        me.cy = b;
        svc = Service.GetInstance();
    }
    else
    {
        me.cx = a;
        me.cy = b;
        svc = Service.GetInstance();
    }
    svc.petInfo();
}

// RVA: 0x1B0700 Offset: 0x1AF300 VA: 0x101B0700
private long GetSkillCooldown(Skill a) {
    return TrainSessionTracker.Shared.ComputeAdaptiveCooldown(a.template != null ? a.template.type : 0, TrainFarmOptimizer.GetTrueSkillCooldownMs(a));
}

// RVA: 0x1B28E0 Offset: 0x1B14E0 VA: 0x101B28E0
public int GetComputedValue(int a) {
    int num2 = 0x32;
    int num3 = 0;
    bool ch1;
    do
    {
        if (0x1d < num3)
        {
            return num2;
        }
        num3 = num3 + 1;
        num2 = num2 + 0x18;
        ch1 = TileMap.hasTileFlag(a, num2, 2);
    } while (ch1 == false);
    if (num2 == (num2 / 0x18) * 0x18)
    {
        return num2;
    }
    return (num2 / 0x18) * 0x18;
}

// RVA: 0x1B1540 Offset: 0x1B0140 VA: 0x101B1540
public void MoveToTarget() {
    Char me = Char.GetChar();
    if (me == null || me.meDead) return;
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Stun)) return;
    if (stunTargetCharIds.Count == 0 && stunTargetClanIds.Count == 0 && stunTargetNames.Count == 0)
    {
        return;
    }
    if (me.cFlag == 0)
    {
        (Service.GetInstance()).sendFlag((sbyte)1, (sbyte)8);
    }
    AutoController ac = AutoController.instance;
    if (ac == null)
    {
        return;
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    Char target = null;
    if (!flagTeleportToStunTarget.value)
    {
        if (ac.charsById == null)
        {
            return;
        }
        foreach (KeyValuePair<int, Char> kv in ac.charsById)
        {
            Char c = kv.Value;
            if (c == null || c.cHP <= 0 || c.status == 14 || c.status == 5 || now <= c.monkeyEndTime)
            {
                continue;
            }
            if (!stunTargetCharIds.Contains(kv.Key))
            {
                if (c.clanId == -1 || !stunTargetClanIds.Contains(c.clanId))
                {
                    if (!stunTargetNames.Contains(c.GetIdText()))
                    {
                        continue;
                    }
                }
            }
            if (IsStunTarget(c))
            {
                target = c;
                break;
            }
        }
        if (target == null)
        {
            return;
        }
    }
    else
    {
        if (stunTargetCharIds.Count == 0)
        {
            return;
        }
        int firstId = System.Linq.Enumerable.First(stunTargetCharIds);
        target = ac.GetCharById(firstId);
        if (target == null)
        {
            if (AutoMapEngine.instance != null && AutoMapEngine.instance.IsMapLoadingSafe())
            {
                return;
            }
            if (now - lastGotoTime < 2001)
            {
                return;
            }
            lastGotoTime = now;
            (Service.GetInstance()).gotoPlayer(firstId);
            return;
        }
        if (target.cHP <= 0 || target.status == 14 || target.status == 5 || !IsStunTarget(target))
        {
            return;
        }
    }
    if (target.CanRide())
    {
        return;
    }
    if (now < target.monkeyEndTime)
    {
        return;
    }
    ac.UntrackChar(target);
    Skill skill;
    if (me.planet == 2)
    {
        skill = GetSkillByIndex(0x17);
        if (skill == null)
        {
            return;
        }
        if (skill.paintCanNotUseSkill)
        {
            return;
        }
    }
    else
    {
        skill = GetSkillByIndex(0x14);
        if (skill == null || skill.paintCanNotUseSkill)
        {
            skill = GetSkillByIndex(0x16);
            if (skill == null || skill.paintCanNotUseSkill)
            {
                skill = GetSkillByIndex(6);
                if (skill == null)
                {
                    return;
                }
                if (skill.paintCanNotUseSkill)
                {
                    return;
                }
            }
        }
    }
    if (skill.template == null)
    {
        return;
    }
    if (me.mobHold != null)
    {
        return;
    }
    int dx = Math.Abs(me.cx - target.cx);
    if (dx < skill.dx * 5 / 3)
    {
        int dy = Math.Abs(me.cy - target.cy);
        if (dy < skill.dx * 5 / 3)
        {
            if (me.myskill == skill)
            {
                if (skill.template.type != 6)
                {
                    if (now - lastSkillSendTime < 151)
                    {
                        return;
                    }
                    lastSkillSendTime = now + 1350;
                    skill.lastTimeUseThisSkill = now;
                    skill.paintCanNotUseSkill = true;
                    SendSkillPacket(target);
                    return;
                }
                if (now - lastSkillSendTime < 151)
                {
                    return;
                }
                lastSkillSendTime = now;
            }
            else
            {
                if (now - lastSkillSendTime < 151)
                {
                    return;
                }
                lastSkillSendTime = now;
            }
            GameScr npcTask = GameScr.getNpcTask();
            if (npcTask != null)
            {
                npcTask.UseSkill(skill, false);
            }
            return;
        }
    }
    if (!Char.isLockKey)
    {
        if (now - lastMoveTime > 300)
        {
            lastMoveTime = now;
            int gx = GetComputedValue(target.cx);
            MoveToPosition(target.cx, gx);
            me.cy = target.cy;
            (Service.GetInstance()).petInfo();
            return;
        }
    }
}

// RVA: 0x1B0B00 Offset: 0x1AF700 VA: 0x101B0B00
public void SendSkillPacket(IEntity a) {
    lastSpecialSkillTime = TimeUtils.GetCurrentTimeMillis();
    if (a == null)
    {
        return;
    }
    Message msg = null;
    Char ch = a as Char;
    if (ch != null)
    {
    try {
                msg = new Message((sbyte)-60);
                msg.writer().writeByte(ch.cID);

    } catch { return; }
    }
    else
    {
    try {
                Mob mob = a as Mob;
                if (mob == null)
                {
                    return;
                }
                msg = new Message((sbyte)0x36);
                if (mob.isMobMe) { msg.writer().WriteByteValue(-1); msg.writer().writeByte(mob.mobId); TrainSessionTracker.Shared.BeginAttackMobBatch(mob.mobId, lastSpecialSkillTime); }
                else { msg.writer().WriteByteValue(mob.mobId); TrainSessionTracker.Shared.BeginAttackMobBatch(mob.mobId, lastSpecialSkillTime); TrainFarmOptimizer.AppendAoEMobs(msg.writer(), Char.GetChar(), mob); }

    } catch { return; }
    }
    Char gc = Char.GetChar();
    Socks5Session sess = Socks5Session.GetInstance();
    if (msg == null || gc == null || sess == null)
    {
        return;
    }
    msg.writer().WriteByteValue(gc.cDir & 0xff);
    sess.SendMessageQueued(msg);
}

// RVA: 0x1AFAC0 Offset: 0x1AE6C0 VA: 0x101AFAC0
public UIWidget BuildStatusPanel() {
    UIWidget[] arr = new UIWidget[2];
    arr[0] = new ToggleOptionItem("Trạng Thái", flagAntiShockDamage);
    arr[1] = new EditableValueItem("Dùng Chiêu Đặc Biệt Khi HP Dưới:", antiShockThresholdInput);
    return new SubMenuItem("Chống Sock Damage", arr);
}
}


