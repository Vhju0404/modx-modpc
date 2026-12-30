// AutoPetModule — MOD X - H TEAM (Unity Mono Client).
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AutoPetModule : ModuleBase, ICommandHandler
{
// Fields
public static AutoPetModule instance = new AutoPetModule(); // 0x0
public static string moduleName = "auto-up-pet"; // 0x4
public static string accountStorageKey = "auto-drop-flag-pet"; // 0x8
public static string globalStorageKey = "auto-flag-pet"; // 0xC
public BoolHolder flagShowPetInfo = new BoolHolder(); // 0x8
public BoolHolder flagAttackForPet = new BoolHolder(); // 0xC
public BoolHolder flagAutoBlackFlag = new BoolHolder(); // 0x10
public BoolHolder flagAutoUnflagWhenHit = new BoolHolder(); // 0x14
public BoolHolder flagAutoSplitFusion = new BoolHolder(); // 0x18
public BoolHolder flagAutoBuffSelf = new BoolHolder(); // 0x1C
public BoolHolder flagAskBeans = new BoolHolder(); // 0x20
public bool isTraining; // 0x24
public long startTime; // 0x28
public int flagTickCounter; // 0x30
public int fusionTickCounter; // 0x34
public int splitTickCounter; // 0x38
public int nearTargetTicks; // 0x3C
public SkillTemplate petTemplate; // 0x40

// Methods

[CompilerGenerated]
// RVA: 0x3EAA10 Offset: 0x3E9610 VA: 0x103EAA10
private void autoTick() {
    Auto();
}

// RVA: 0x3E9390 Offset: 0x3E7F90 VA: 0x103E9390
public void Auto() {
    Char me = Char.GetChar();
    Service svc = Service.GetInstance();
    if (me == null || svc == null)
    {
        return;
    }
    if (AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Train))
    {
    if (flagAttackForPet.value && isTraining)
    {
        if (me.cFlag < 1)
        {
            isTraining = false;
        }
        else
        {
            if (flagTickCounter % 10 == 0)
            {
                flagTickCounter = 0;
                svc.sendFlag(1, 0);
            }
            flagTickCounter = flagTickCounter + 1;
        }
    }
    if (flagAutoBlackFlag.value)
    {
        if (me.cFlag == 0)
        {
            if (TimeUtils.GetCurrentTimeMillis() - startTime > 300000)
            {
                isTraining = false;
                if (flagTickCounter % 10 == 0)
                {
                    flagTickCounter = 0;
                    svc.sendFlag(1, 8);
                }
                flagTickCounter = flagTickCounter + 1;
            }
        }
    }
    if (flagAutoUnflagWhenHit.value)
    {
        if (me.isMoving)
        {
            if (fusionTickCounter % 0x14 == 0)
            {
                fusionTickCounter = 0;
                AutoFusionModule.instance.ShouldFusion();
            }
            fusionTickCounter = fusionTickCounter + 1;
        }
    }
    if (flagAutoSplitFusion.value)
    {
        if (splitTickCounter % 0x32 == 0)
        {
            splitTickCounter = 0;
            Skill skill = me.GetSkill(7);
            if (skill != null)
            {
                if (me.myskill == skill)
                {
                    skill.lastTimeUseThisSkill = TimeUtils.GetCurrentTimeMillis();
                    AutoCombatModule acm = (AutoCombatModule)(object)AutoCombatModule.instance;
                    if (acm != null)
                    {
                        acm.SendSkillPacket(me);
                    }
                }
                else
                {
                    splitTickCounter = 0x2c;
                    GameScr scr = GameScr.getNpcTask();
                    if (scr != null)
                    {
                        scr.UseSkill(skill, false);
                    }
                }
            }
        }
        splitTickCounter = splitTickCounter + 1;
    }
    Char mc = Char.GetMainChar();
    if (mc != null)
    {
        if (!flagAutoBuffSelf.value)
        {
            if (mc.petStatus != 1)
            {
                svc.setPetStatus(1);
            }
        }
        else
        {
            if (mc.petStatus != 2)
            {
                svc.setPetStatus(2);
            }
        }
    }
    if (flagAskBeans.value)
    {
        if (GameScr.autoCombatOn)
        {
            AutoMapEngine ame = (AutoMapEngine)(object)AutoMapEngine.instance;
            if (ame != null && ame.targetMapId == -1)
            {
                if (me.mobFocus == null)
                {
                    Mob map = ((AutoTrainModule)(object)AutoTrainModule.instance).GetMapById(0);
                    if (map != null)
                    {
                        me.mobFocus = map;
                    }
                }
                else
                {
                    bool refetch = false;
                    if (me.mobFocus != null)
                    {
                        if (me.mobFocus.isMobMe)
                        {
                            refetch = true;
                        }
                    }
                    if (refetch)
                    {
                        Mob map = ((AutoTrainModule)(object)AutoTrainModule.instance).GetMapById(0);
                        if (map != null)
                        {
                            me.mobFocus = map;
                        }
                    }
                    else
                    {
                        Mob m = me.mobFocus;
                        bool keep = false;
                        if (m.mp > 0)
                        {
                            if (m.status != 1)
                            {
                                if (m.status != 0)
                                {
                                    keep = true;
                                }
                            }
                        }
                        if (!keep)
                        {
                            me.mobFocus = null;
                        }
                    }
                }
                if (me.mobFocus != null)
                {
                    if (!me.isActionLocked)
                    {
                        Mob m = me.mobFocus;
                        int dx = System.Math.Abs(me.cx - m.xFirst);
                        bool skip = false;
                        if (dx < 0x79)
                        {
                            int dy = System.Math.Abs(me.cy - m.yFirst);
                            if (dy < 0x79)
                            {
                                int cnt = nearTargetTicks;
                                nearTargetTicks = cnt + 1;
                                if (cnt < 0xb)
                                {
                                    skip = true;
                                }
                            }
                        }
                        if (!skip)
                        {
                            nearTargetTicks = 0;
                            if (me.currentMovePoint != null)
                            {
                                me.currentMovePoint.removeAllElements();
                            }
                            me.eProtect = null;
                            me.isSetPos = false;
                            MobTemplate sk = m.GetSkill();
                            int targetX;
                            int targetY;
                            if (sk != null && sk.element == 4)
                            {
                                int baseY = m.ySd;
                                int d = System.Math.Abs(m.yFirst - baseY);
                                targetY = baseY;
                                if (0x78 < d)
                                {
                                    targetY = m.yFirst + 0x78;
                                }
                                targetX = Res.random_Am(-5, 5) + m.xFirst;
                            }
                            else
                            {
                                targetX = Res.random_Am(-5, 5) + m.xFirst;
                                targetY = m.yFirst - 0x32;
                            }
                            ((AutoController)(object)AutoController.instance).ResetMovement(targetX, targetY);
                        }
                    }
                }
            }
        }
    }
    }
    MainGameScreen.petStatusRefreshPending = false;
    svc.transportNow();
}

// RVA: 0x3EA1E0 Offset: 0x3E8DE0 VA: 0x103EA1E0 Slot: 4
public override void UpdTouch_NewUI() {
    System.Collections.Generic.List<UIWidget> list = new System.Collections.Generic.List<UIWidget>();
    list.Add(new ToggleOptionItem("Hiển Thị Thông Tin Đệ Tử", flagShowPetInfo, 1, this, null));
    list.Add(new ToggleOptionItem("Đánh Khi Đệ Cần", ((AutoCombatModule)(object)AutoCombatModule.instance).boolSetting_jrg, 3, (AutoCombatModule)(object)AutoCombatModule.instance, null));
    list.Add(new ToggleOptionItem("Tự Động Bật Cờ Đen (5 Phút Kể Từ Lúc Tắt)", flagAutoBlackFlag, 1, this, null));
    list.Add(new ToggleOptionItem("Tự Động Tắt Cờ Khi Bị Đánh", flagAttackForPet, 1, this, null));
    list.Add(new ToggleOptionItem("Tự Tách Hợp Thể", flagAutoUnflagWhenHit, 1, this, null));
    list.Add(new ToggleOptionItem("Tự Buff Vào Bản Thân (Dành Cho Namếc)", flagAutoSplitFusion, 1, this, null));
    list.Add(new ToggleOptionItem("Cho Đệ Tấn Công (Cần Bật Thông Tin Đệ)", flagAutoBuffSelf, 1, this, null));
    list.Add(new ToggleOptionItem("Tự Động Xin Đậu", ((AutoBeanSettings)(object)AutoBeanSettings.instance).kb_jhw, 1, (AutoBeanSettings)(object)AutoBeanSettings.instance, null));
    list.Add(new ToggleOptionItem("Dịch Quái TDLT (Chiêu 2 - Chọn Quái Ở Dưới)", flagAskBeans, 1, this, null));
    list.Add(new ZoneChangeNoticeItem("Cấu Hình Up Đệ (Mức 2 - Thấp)", 2));
    list.Add(new ZoneChangeNoticeItem("Cấu Hình Up Đệ (Mức 5 - Siêu Thấp", 5));
    list.Add(new LabelValueItem("FPS Up Đệ (30 FPS)", 0x1e));
    list.Add(new LabelValueItem("FPS Up Đệ (5 FPS)", 5));
    list.Add(new ToggleOptionItem("Nhảy Tại Chỗ (Hỗ Trợ Up Đệ Kaioken)", AutoMoveSettings.instance.toggles[2], 3, AutoMoveSettings.instance, null));
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 2));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 3));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 4));
    list.AddRange(((AutoItemModule)(object)AutoItemModule.instance).BuildItemList());
    Char me = Char.GetChar();
    if (me != null && me.vSkill != null)
    {
        int i = 0;
        while (i < me.vSkill.Size())
        {
            Skill skill = (Skill)me.vSkill.Get(i);
            if (skill != null && skill.template != null && (skill.template.type == 0x13 || skill.template.type == 8))
            {
                SkillAutoUsePanel panel = new SkillAutoUsePanel(skill.template, 2, (AutoCombatModule)(object)AutoCombatModule.instance);
                panel.enabled = true;
                list.Add(panel);
            }
            i = i + 1;
        }
    }
    list.Add(new TextEditItem());
    list.Add(new MonsterByNamePickerItem());
    list.Add(new MonsterByPositionPickerItem());
    DialogWindow.instance.Show("Chức Năng Up Đệ", 0xdc, 0xa5, list);
}
// RVA: 0x3EA920 Offset: 0x3E9520 VA: 0x103EA920
public void CheckPetState(Char a, Char b) {
    if (flagAttackForPet.value)
    {
        Char ch = Char.GetChar();
        if (ch != null && ch.cFlag != 0 && b != null && (a == null || a.cFlag != 0))
        {
            if (!b.me)
            {
                if (!b.nameFlagDollar && !b.nameFlagHash)
                {
                    return;
                }
                if (b.cID != -ch.cID)
                {
                    return;
                }
            }
            startTime = TimeUtils.GetCurrentTimeMillis();
            isTraining = true;
        }
    }
}

// RVA: 0x3E9F10 Offset: 0x3E8B10 VA: 0x103E9F10
public AutoPetModule() {
    return;
}

// RVA: 0x3E9D10 Offset: 0x3E8910 VA: 0x103E9D10
static AutoPetModule() { }

public string GetAccountStorageKey() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return globalStorageKey;
    }
    return string.Concat(me.GetIdText(), "_", globalStorageKey);
}

public sbyte[] SaveSettings() {
    return AutoSettingsPersistHelper.SerializePet(this);
}

public void LoadSettings(sbyte[] data) {
    AutoSettingsPersistHelper.DeserializePet(this, data);
}

public void ReloadSavedSettings() {
    try {
        sbyte[] data = StorageUtil.ReadSBytes(GetAccountStorageKey());
        if (data == null)
        {
            data = StorageUtil.ReadSBytes(globalStorageKey);
        }
        if (data != null)
        {
            LoadSettings(data);
        }
    } catch { }
}

// RVA: 0x3EA040 Offset: 0x3E8C40 VA: 0x103EA040 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
            if (!flagShowPetInfo.value && !flagAttackForPet.value && !flagAutoBlackFlag.value && !flagAutoUnflagWhenHit.value && !flagAutoSplitFusion.value && !flagAutoBuffSelf.value && !flagAskBeans.value)
            {
                ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoPetModule.moduleName);
                return;
            }
            ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoPetModule.moduleName, 100.0f, new System.Action(autoTick));
            return;
        case 2:
            StorageUtil.WriteSBytes(GetAccountStorageKey(), SaveSettings());
            if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Up Đệ Cho Tài Khoản!", 0);
            return;
        case 3:
            StorageUtil.WriteSBytes(globalStorageKey, SaveSettings());
            if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Up Đệ Cho Toàn Bộ!", 0);
            return;
        case 4:
        {
            StorageUtil.SaveText(GetAccountStorageKey());
            sbyte[] data = StorageUtil.ReadSBytes(globalStorageKey);
            if (data != null)
            {
                LoadSettings(data);
                UpdTouch_NewUI();
            }
            return;
        }
    }
}
}


