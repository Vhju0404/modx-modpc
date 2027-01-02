// AutoSettingsPersistHelper — MOD X - H TEAM (ModX_Game).
// Backward-compatible binary trailer persistence & startup timer restoration across Auto modules.
using System;
using System.Collections.Generic;

public static class AutoSettingsPersistHelper
{
    public const sbyte MAGIC_PICKUP = 0x53; // 'S'
    public const sbyte MAGIC_PET = 0x50;    // 'P'
    public const sbyte MAGIC_FUSION = 0x46; // 'F'
    public const sbyte MAGIC_MAP = 0x4D;    // 'M'
    public const sbyte MAGIC_ATKCHR = 0x41; // 'A'
    public const sbyte MAGIC_STUN = 0x54;   // 'T'
    public const sbyte VERSION_1 = 1;
    public const sbyte VERSION_PICKUP_V2 = 2;

    // --- 1. ServerScr (Auto Nhặt) ---
    public static void CommitPickupInputs(ServerScr s)
    {
        if (s == null) return;
        ParseIntSetSafe(s.list != null ? s.list.text : null, s.includeIds);
        ParseIntSetSafe(s.cmdChooseArea != null ? s.cmdChooseArea.text : null, s.excludeIds);
        if (s.oh_jja != null)
        {
            try { s.ParseItemList(s.oh_jja.text); } catch { }
        }
    }

    public static void AppendPickupFlags(DataOutputStream writer, ServerScr s)
    {
        if (writer == null || s == null) return;
        writer.WriteSByte(MAGIC_PICKUP);
        writer.WriteSByte(VERSION_PICKUP_V2);
        writer.WriteBool(s.vecServer != null && s.vecServer.value);
        writer.WriteBool(s.cmdCheck != null && s.cmdCheck.value);
        writer.WriteBool(s.cmdGlobal != null && s.cmdGlobal.value);
        writer.WriteBool(s.cmdVietNam != null && s.cmdVietNam.value);
    }

    public static void ReadPickupFlags(DataInputStream reader, ServerScr s)
    {
        if (reader == null || s == null) return;
        if (reader.readInt() >= 6)
        {
            sbyte magic = reader.ReadSByte();
            sbyte ver = reader.ReadSByte();
            if (magic == MAGIC_PICKUP && ver >= 1)
            {
                if (s.vecServer != null) s.vecServer.value = reader.ReadBool();
                bool savedCheck = reader.ReadBool();
                if (s.cmdCheck != null) s.cmdCheck.value = ver >= VERSION_PICKUP_V2 ? savedCheck : true;
                if (s.cmdGlobal != null) s.cmdGlobal.value = reader.ReadBool();
                if (s.cmdVietNam != null) s.cmdVietNam.value = reader.ReadBool();
            }
        }
        s.perform(4, null);
    }

    // --- 2. AutoPetModule (Chức Năng Up Đệ) ---
    public static sbyte[] SerializePet(AutoPetModule p)
    {
        DataOutputStream w = new DataOutputStream();
        w.WriteSByte(MAGIC_PET);
        w.WriteSByte(VERSION_1);
        w.WriteBool(p.flagShowPetInfo != null && p.flagShowPetInfo.value);
        w.WriteBool(p.flagAttackForPet != null && p.flagAttackForPet.value);
        w.WriteBool(p.flagAutoBlackFlag != null && p.flagAutoBlackFlag.value);
        w.WriteBool(p.flagAutoUnflagWhenHit != null && p.flagAutoUnflagWhenHit.value);
        w.WriteBool(p.flagAutoSplitFusion != null && p.flagAutoSplitFusion.value);
        w.WriteBool(p.flagAutoBuffSelf != null && p.flagAutoBuffSelf.value);
        w.WriteBool(p.flagAskBeans != null && p.flagAskBeans.value);
        AutoMoveSettings mv = AutoMoveSettings.instance;
        bool jumpInPlace = mv != null && mv.toggles != null && mv.toggles.Length > 2 && mv.toggles[2] != null && mv.toggles[2].value;
        w.WriteBool(jumpInPlace);
        AutoCombatModule cm = AutoCombatModule.instance;
        bool atkForPet = cm != null && cm.boolSetting_jrg != null && cm.boolSetting_jrg.value;
        w.WriteBool(atkForPet);
        short petSkillId = (short)(p.petTemplate != null ? p.petTemplate.type : -1);
        w.WriteShort(petSkillId);
        return w.ToBytes();
    }

    public static void DeserializePet(AutoPetModule p, sbyte[] data)
    {
        if (p == null || data == null || data.Length < 11) return;
        try
        {
            DataInputStream r = new DataInputStream(data);
            sbyte magic = r.ReadSByte();
            sbyte ver = r.ReadSByte();
            if (magic != MAGIC_PET || ver < 1) return;
            p.flagShowPetInfo.value = r.ReadBool();
            p.flagAttackForPet.value = r.ReadBool();
            p.flagAutoBlackFlag.value = r.ReadBool();
            p.flagAutoUnflagWhenHit.value = r.ReadBool();
            p.flagAutoSplitFusion.value = r.ReadBool();
            p.flagAutoBuffSelf.value = r.ReadBool();
            p.flagAskBeans.value = r.ReadBool();
            bool jumpInPlace = r.readInt() >= 1 && r.ReadBool();
            bool atkForPet = r.readInt() >= 1 && r.ReadBool();
            short petSkillId = r.readInt() >= 2 ? r.ReadShort() : (short)-1;
            p.perform(1, null);
            AutoMoveSettings mv = AutoMoveSettings.instance;
            if (mv != null && mv.toggles != null && mv.toggles.Length > 2 && mv.toggles[2] != null)
            {
                mv.toggles[2].value = jumpInPlace;
                mv.perform(3, null);
            }
            RestorePetAttackSilent(AutoCombatModule.instance, p, atkForPet, petSkillId);
        }
        catch { }
    }

    public static void RestorePetAttackSilent(AutoCombatModule cm, AutoPetModule p, bool enabled, short skillTemplateId)
    {
        if (cm == null || cm.boolSetting_jrg == null) return;
        if (!enabled)
        {
            cm.boolSetting_jrg.value = false;
            cm.ArmPetAttackTimer(false);
            return;
        }
        Char me = Char.GetChar();
        Skill chosen = null;
        if (me != null)
        {
            if (skillTemplateId >= 0)
            {
                chosen = me.GetSkill(skillTemplateId);
            }
            if (chosen == null)
            {
                chosen = me.myskill;
            }
        }
        if (chosen == null || chosen.template == null)
        {
            cm.boolSetting_jrg.value = false;
            cm.ArmPetAttackTimer(false);
            return;
        }
        if (p != null)
        {
            p.petTemplate = chosen.template;
        }
        cm.boolSetting_jrg.value = true;
        cm.ArmPetAttackTimer(true);
    }

    // --- 3. AutoFusionModule (Auto Hợp Thể) ---
    public static void AppendFusionFlags(DataOutputStream w, AutoFusionModule m)
    {
        if (w == null || m == null) return;
        w.WriteSByte(MAGIC_FUSION);
        w.WriteSByte(VERSION_1);
        w.WriteBool(m.flagAutoFusion != null && m.flagAutoFusion.value);
    }

    public static void ReadFusionFlags(DataInputStream r, AutoFusionModule m)
    {
        if (r == null || m == null) return;
        if (r.readInt() >= 3)
        {
            sbyte magic = r.ReadSByte();
            sbyte ver = r.ReadSByte();
            if (magic == MAGIC_FUSION && ver >= 1 && m.flagAutoFusion != null)
            {
                m.flagAutoFusion.value = r.ReadBool();
            }
        }
        m.perform(1, null);
        m.perform(9, null);
    }

    // --- 4. AutoMapEngine (Auto Map / Xmap) ---
    public static void AppendMapFlags(DataOutputStream w, AutoMapEngine m)
    {
        if (w == null || m == null) return;
        w.WriteSByte(MAGIC_MAP);
        w.WriteSByte(VERSION_1);
        w.WriteBool(m.kb_jfa != null && m.kb_jfa.value);
        w.WriteBool(m.kb_jfb != null && m.kb_jfb.value);
    }

    public static void ReadMapFlags(DataInputStream r, AutoMapEngine m)
    {
        if (r == null || m == null) return;
        if (r.readInt() >= 4)
        {
            sbyte magic = r.ReadSByte();
            sbyte ver = r.ReadSByte();
            if (magic == MAGIC_MAP && ver >= 1)
            {
                if (m.kb_jfa != null) m.kb_jfa.value = r.ReadBool();
                if (m.kb_jfb != null) m.kb_jfb.value = r.ReadBool();
            }
        }
    }

    // --- 5. AutoAttackCharModule (Tàn Sát Người) ---
    public static void CommitAttackCharInputs(AutoAttackCharModule m)
    {
        if (m == null) return;
        long hpLim;
        if (m.charListInput != null && long.TryParse(m.charListInput.text, out hpLim) && hpLim >= 0) m.lastAttackTime = hpLim;
        long skipLim;
        if (m.hpSkipInput != null && long.TryParse(m.hpSkipInput.text, out skipLim) && skipLim >= 0) m.skipHpThreshold = skipLim;
        ParseIntSetSafe(m.clanListInput != null ? m.clanListInput.text : null, m.excludedCharIds);
        ParseIntSetSafe(m.hpBelowInput != null ? m.hpBelowInput.text : null, m.excludedClanIds);
    }

    public static void AppendAttackCharFlags(DataOutputStream w, AutoAttackCharModule m)
    {
        if (w == null || m == null) return;
        w.WriteSByte(MAGIC_ATKCHR);
        w.WriteSByte(VERSION_1);
        w.WriteBool(m.flagEnabled != null && m.flagEnabled.value);
        w.WriteBool(m.flagPrioritizeDisciple != null && m.flagPrioritizeDisciple.value);
        for (int i = 0; i < 4; i++)
        {
            bool pv = m.planetFlags != null && i < m.planetFlags.Length && m.planetFlags[i] != null && m.planetFlags[i].value;
            w.WriteBool(pv);
        }
        w.WriteLong(m.lastAttackTime);
        w.WriteLong(m.skipHpThreshold);
    }

    public static void ReadAttackCharFlags(DataInputStream r, AutoAttackCharModule m)
    {
        if (r == null || m == null) return;
        if (r.readInt() >= 24)
        {
            sbyte magic = r.ReadSByte();
            sbyte ver = r.ReadSByte();
            if (magic == MAGIC_ATKCHR && ver >= 1)
            {
                if (m.flagEnabled != null) m.flagEnabled.value = r.ReadBool();
                if (m.flagPrioritizeDisciple != null) m.flagPrioritizeDisciple.value = r.ReadBool();
                for (int i = 0; i < 4; i++)
                {
                    bool pv = r.ReadBool();
                    if (m.planetFlags != null && i < m.planetFlags.Length && m.planetFlags[i] != null) m.planetFlags[i].value = pv;
                }
                m.lastAttackTime = r.ReadLong();
                m.skipHpThreshold = r.ReadLong();
                if (m.charListInput != null) m.charListInput.SetText(m.lastAttackTime.ToString());
                if (m.hpSkipInput != null) m.hpSkipInput.SetText(m.skipHpThreshold.ToString());
            }
        }
        m.perform(2, null);
    }

    public static void LoadAttackCharGlobalFlagsOnly(AutoAttackCharModule m)
    {
        if (m == null) return;
        sbyte[] data = StorageUtil.ReadSBytes(AutoAttackCharModule.globalStorageKey);
        if (data == null) return;
        try
        {
            DataInputStream r = new DataInputStream(data);
            int c1 = r.ReadInt3();
            for (int i = 0; i < c1; i++) r.read();
            int c2 = r.ReadInt3();
            for (int i = 0; i < c2; i++) r.read();
            ReadAttackCharFlags(r, m);
        }
        catch { }
    }

    // --- 6. AutoCombatModule (Auto Stun) ---
    public static void AppendStunFlags(DataOutputStream w, AutoCombatModule m)
    {
        if (w == null || m == null) return;
        w.WriteSByte(MAGIC_STUN);
        w.WriteSByte(VERSION_1);
        w.WriteBool(m.flagAutoStun != null && m.flagAutoStun.value);
        w.WriteBool(m.flagTeleportToStunTarget != null && m.flagTeleportToStunTarget.value);
    }

    public static void ReadStunFlags(DataInputStream r, AutoCombatModule m)
    {
        if (r == null || m == null) return;
        if (r.readInt() >= 4)
        {
            sbyte magic = r.ReadSByte();
            sbyte ver = r.ReadSByte();
            if (magic == MAGIC_STUN && ver >= 1)
            {
                if (m.flagAutoStun != null) m.flagAutoStun.value = r.ReadBool();
                if (m.flagTeleportToStunTarget != null) m.flagTeleportToStunTarget.value = r.ReadBool();
            }
        }
    }

    public static void LoadStunFlagsFromGlobal(AutoCombatModule m)
    {
        if (m == null) return;
        sbyte[] data = StorageUtil.ReadSBytes(AutoCombatModule.settingsKey);
        if (data == null) return;
        try
        {
            DataInputStream r = new DataInputStream(data);
            int c1 = r.ReadInt3();
            for (int i = 0; i < c1; i++) r.read();
            int c2 = r.ReadInt3();
            for (int i = 0; i < c2; i++) r.ReadString();
            int c3 = r.ReadInt3();
            for (int i = 0; i < c3; i++) r.read();
            ReadStunFlags(r, m);
        }
        catch { }
    }

    public static void SafeReload(Action action)
    {
        if (action == null) return;
        try { action(); } catch { }
    }

    public static void CommitStunInputs(AutoCombatModule m)
    {
        if (m == null) return;
        ParseIntSetSafe(m.stunTargetCharIdInput != null ? m.stunTargetCharIdInput.text : null, m.stunTargetCharIds);
        ParseIntSetSafe(m.stunTargetClanIdInput != null ? m.stunTargetClanIdInput.text : null, m.stunTargetClanIds);
        if (m.stunTargetNameInput != null && m.stunTargetNames != null)
        {
            m.stunTargetNames.Clear();
            string raw = m.stunTargetNameInput.text ?? string.Empty;
            string[] parts = raw.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string t = parts[i].Trim();
                if (t.Length > 0) m.stunTargetNames.Add(t);
            }
        }
    }

    private static void ParseIntSetSafe(string text, HashSet<int> target)
    {
        if (target == null || text == null) return;
        HashSet<int> parsed = new HashSet<int>();
        if (!string.IsNullOrWhiteSpace(text))
        {
            string[] parts = text.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();
                if (trimmed.Length == 0) continue;
                int val;
                if (!int.TryParse(trimmed, out val)) return;
                parsed.Add(val);
            }
        }
        target.Clear();
        foreach (int v in parsed) target.Add(v);
    }

    // --- 7. ResVersion multi-server cache (chống tải lại dữ liệu khi đổi SV7 <-> Super 3) ---
    public static bool HasDownloadedResVersion(int expected, int zoomLevel)
    {
        if (expected <= 0) return false;
        string primary = StorageUtil.ReadText("ResVersion");
        if (string.IsNullOrEmpty(primary)) return false;
        int curVer;
        if (int.TryParse(primary.Trim(), out curVer) && curVer == expected)
        {
            RecordDownloadedResVersion(expected, zoomLevel);
            return true;
        }
        string histKey = "ResVersion_z" + (zoomLevel > 0 ? zoomLevel : 1).ToString();
        string hist = StorageUtil.ReadText(histKey);
        if (string.IsNullOrEmpty(hist)) return false;
        string target = expected.ToString();
        string[] parts = hist.Split(',');
        for (int i = 0; i < parts.Length; i++)
        {
            if (string.Equals(parts[i].Trim(), target, StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    public static void RecordDownloadedResVersion(int version, int zoomLevel)
    {
        if (version <= 0) return;
        string verStr = version.ToString();
        StorageUtil.WriteText("ResVersion", verStr);
        string histKey = "ResVersion_z" + (zoomLevel > 0 ? zoomLevel : 1).ToString();
        string hist = StorageUtil.ReadText(histKey);
        List<string> list = new List<string>();
        if (!string.IsNullOrEmpty(hist))
        {
            string[] parts = hist.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string t = parts[i].Trim();
                if (t.Length > 0 && !list.Contains(t))
                {
                    list.Add(t);
                }
            }
        }
        if (!list.Contains(verStr))
        {
            list.Add(verStr);
            if (list.Count > 16) list.RemoveAt(0);
            StorageUtil.WriteText(histKey, string.Join(",", list));
        }
    }

    // --- 8. Select Skill Persistence (icon_nes dùng chung Auto Train / Auto Boss / Tàn Sát Người) ---
    public const string SelectSkillStorageKey = "select_skill";
    private const sbyte MAGIC_SKILL_A = 0x53; // 'S'
    private const sbyte MAGIC_SKILL_B = 0x4B; // 'K'

    private sealed class SkillSelectPersistCommand : ICommandHandler
    {
        public void perform(int idAction, object p)
        {
            if (idAction == 1) SaveSelectedSkills(true);
            else if (idAction == 2) SaveSelectedSkills(false);
            else if (idAction == 3) LoadSelectedSkills(true);
        }
    }

    public static readonly ICommandHandler SkillSelectHandler = new SkillSelectPersistCommand();

    public static void SaveSelectedSkills(bool perAccount)
    {
        Dictionary<int, bool> states = new Dictionary<int, bool>();
        if (GameScr.nClasss != null)
        {
            for (int i = 0; i < GameScr.nClasss.Length; i++)
            {
                NClass nc = GameScr.nClasss[i];
                if (nc == null || nc.skillTemplates == null) continue;
                for (int j = 0; j < nc.skillTemplates.Length; j++)
                {
                    SkillTemplate st = nc.skillTemplates[j];
                    if (st != null && st.icon_nes != null) states[(int)st.type] = st.icon_nes.value;
                }
            }
        }
        Char me = Char.GetChar();
        if (me != null && me.vSkill != null)
        {
            for (int i = 0; i < me.vSkill.Size(); i++)
            {
                Skill sk = me.vSkill.Get(i) as Skill;
                if (sk != null && sk.template != null && sk.template.icon_nes != null)
                {
                    states[(int)sk.template.type] = sk.template.icon_nes.value;
                }
            }
        }
        DataOutputStream w = new DataOutputStream();
        sbyte[] payload;
        try
        {
            w.WriteSByte(MAGIC_SKILL_A);
            w.WriteSByte(MAGIC_SKILL_B);
            w.WriteSByte(VERSION_1);
            w.WriteInt(states.Count);
            foreach (KeyValuePair<int, bool> kv in states)
            {
                w.WriteInt(kv.Key);
                w.WriteBool(kv.Value);
            }
            payload = w.ToBytes();
        }
        finally { w.close(); }

        string key = SelectSkillStorageKey;
        if (perAccount && me != null && !string.IsNullOrEmpty(me.GetIdText()))
        {
            key = string.Concat(me.GetIdText(), "_", SelectSkillStorageKey);
        }
        StorageUtil.WriteSBytes(key, payload);
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage(
                perAccount ? "Đã lưu Cài Đặt Kỹ Năng (Select Skill) cho tài khoản!" : "Đã lưu Cài Đặt Kỹ Năng (Select Skill) cho toàn bộ!",
                0);
        }
    }

    public static void LoadSelectedSkills(bool forceGlobal)
    {
        sbyte[] raw = null;
        Char me = Char.GetChar();
        if (!forceGlobal && me != null && !string.IsNullOrEmpty(me.GetIdText()))
        {
            raw = StorageUtil.ReadSBytes(string.Concat(me.GetIdText(), "_", SelectSkillStorageKey));
        }
        if (raw == null)
        {
            raw = StorageUtil.ReadSBytes(SelectSkillStorageKey);
        }
        if (raw == null || raw.Length < 7) return;
        Dictionary<int, bool> states = new Dictionary<int, bool>();
        DataInputStream r = new DataInputStream(raw);
        try
        {
            if (r.ReadSByte() != MAGIC_SKILL_A || r.ReadSByte() != MAGIC_SKILL_B) return;
            sbyte ver = r.ReadSByte();
            if (ver < 1) return;
            int count = r.ReadInt();
            if (count < 0 || count > 256) return;
            for (int i = 0; i < count; i++)
            {
                int typeId = r.ReadInt();
                bool enabled = r.ReadBool();
                states[typeId] = enabled;
            }
        }
        catch { return; }
        finally { r.close(); }

        if (GameScr.nClasss != null)
        {
            for (int i = 0; i < GameScr.nClasss.Length; i++)
            {
                NClass nc = GameScr.nClasss[i];
                if (nc == null || nc.skillTemplates == null) continue;
                for (int j = 0; j < nc.skillTemplates.Length; j++)
                {
                    SkillTemplate st = nc.skillTemplates[j];
                    bool val;
                    if (st != null && st.icon_nes != null && states.TryGetValue((int)st.type, out val))
                    {
                        st.icon_nes.value = val;
                    }
                }
            }
        }
        if (me != null && me.vSkill != null)
        {
            for (int i = 0; i < me.vSkill.Size(); i++)
            {
                Skill sk = me.vSkill.Get(i) as Skill;
                bool val;
                if (sk != null && sk.template != null && sk.template.icon_nes != null && states.TryGetValue((int)sk.template.type, out val))
                {
                    sk.template.icon_nes.value = val;
                }
            }
        }
        if (forceGlobal && GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage("Đã tải lại Cài Đặt Kỹ Năng (Theo Toàn Bộ)!", 0);
        }
    }
}
