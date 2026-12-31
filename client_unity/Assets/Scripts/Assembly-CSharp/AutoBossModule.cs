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


public class AutoBossModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoBossModule instance = new AutoBossModule(); // 0x0
public static string moduleName = "auto-attack-boss"; // 0x4
public static string excludeListTimerKey = "auto-whis"; // 0x8
public static string statusTimerKey = "auto-attack-focus"; // 0xC
public BoolHolder flagAutoAttack = new BoolHolder(); // 0x8
public BoolHolder flagSwitchTarget = new BoolHolder(); // 0xC
public BoolHolder flagOptimizeCoords = new BoolHolder(); // 0x10
public BoolHolder flagUseSelectedList = new BoolHolder(); // 0x14
public HashSet<string> selectedBossNames = new HashSet<string>(); // 0x18
public HashSet<string> excludedBossNames = new HashSet<string> { "Ăn Trộm", "Thỏ Đại Ca", "Ở Dơ", "Virus" }; // 0x1C
public Dictionary<int, string> bossNamesById = new Dictionary<int, string>(); // 0x20
public TField bossListInput; // 0x24
public TField excludeListInput; // 0x28
public TField hpBelowInput; // 0x2C
public TField hpAboveInput; // 0x30
public long lastAttackTime = 5000000000L; // 0x38
public long minHp; // 0x40
public bool isRunning; // 0x48
public int tickCount; // 0x4C
public int bossNameIndex; // 0x50
public int startCount; // 0x54

// Methods

// RVA: 0x3D6C60 Offset: 0x3D5860 VA: 0x103D6C60
public void BuildSettings() {
    Char ch = null;
    Command cmd = null;
    int i = 0;
    Char me = Char.GetChar();
    if (me == null) return;
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Whis)) return;
    if (me.meDead)
    {
        ((Service)(object)Service.GetInstance()).getQuayso();
        return;
    }
    AutoMapEngine engine = (AutoMapEngine)(object)AutoMapEngine.instance;
    if (engine == null)
    {
        return;
    }
    if (TileMap.mapID == 0x9a)
    {
        if (TimeUtils.GetCurrentTimeMillis() - engine.lastMapLoadTime > 1999)
        {
            Npc font = GameScr.GetFont(0x38);
            if (font != null)
            {
                if (font.currStrLevel == null || !font.currStrLevel.Contains("LV"))
                {
                    i = 0;
                    while (true)
                    {
                        if (GameScr.ll_hpz == null || GameScr.ll_hpz.Size() <= i)
                        {
                            if (tickCount % 5 != 0)
                            {
                                goto LAB_103d72d6;
                            }
                            if (!GameCanvas.menu.showMenu)
                            {
                                goto LAB_103d7268;
                            }
                            if (GameCanvas.menu.menuItems == null)
                            {
                                goto LAB_103d7268;
                            }
                            i = 0;
                            goto LAB_103d6fd0;
                        }
                        ch = (Char)GameScr.ll_hpz.Get(i);
                        if (ch != null && ch.cHP > 0 && ch.status != 0xe && ch.status != 5)
                        {
                            if (ch.currStrLevel != null && ch.currStrLevel.Contains("Whis"))
                            {
                                goto LAB_103d6ef3;
                            }
                        }
                        i++;
                    }
                }
            }
        }
        return;
    }
    else
    {
        engine.goToMap(0x9a);
        return;
    }
    LAB_103d6fd0:
    if (GameCanvas.menu.menuItems.Size() <= i)
    {
        goto LAB_103d7268;
    }
    cmd = (Command)GameCanvas.menu.menuItems.Get(i);
    if (cmd == null || cmd.caption == null)
    {
        i++;
        goto LAB_103d6fd0;
    }
    if (cmd.caption.Contains("Tặng") && cmd.caption.Contains("đồ ăn"))
    {
        goto LAB_103d71ba;
    }
    if (cmd.caption.Contains("Tặng") && cmd.caption.Contains("Tôm tẩm"))
    {
        goto LAB_103d71ba;
    }
    if (cmd.caption.Contains("[LV"))
    {
        goto LAB_103d71ba;
    }
    i++;
    goto LAB_103d6fd0;
    LAB_103d71ba:
    GameCanvas.menu.menuSelectedItem = i;
    tickCount = cmd.caption.Contains("[LV") ? -80 : 0;
    ((AutoController)(object)AutoController.instance).RunCommand(cmd);
    return;
    LAB_103d6ef3:
    Char.GetChar().charFocus = ch;
    tickCount = -30;
    Start();
    return;
    LAB_103d7268:
    if (tickCount % 20 != 0 || tickCount < 1)
    {
        goto LAB_103d72d6;
    }
    tickCount = 0;
    ((AutoController)(object)AutoController.instance).closeAllPopups();
    ((Service)(object)Service.GetInstance()).requestMapSelect(0x38);
    goto LAB_103d72d6;
    LAB_103d72d6:
    tickCount = tickCount + 1;
    return;
}

// RVA: 0x3D86C0 Offset: 0x3D72C0 VA: 0x103D86C0
public int SelectSkill(int a) {
    bool ch1;
    int num2;
    int num3;
  num2 = 0x32;
  num3 = 0;
  do {
    if (0x1d < num3) {
      return num2;
    }
    num3 = num3 + 1;
    num2 = num2 + 0x18;
    ch1 = TileMap.hasTileFlag(a, num2, 2);
  } while (ch1 == false);
  if (num2 == (num2 / 0x18) * 0x18) {
    return num2;
  }
  return (num2 / 0x18) * 0x18;
}

// RVA: 0x3D84A0 Offset: 0x3D70A0 VA: 0x103D84A0
public void SetHpRange(int a, int b) {
    Char num1;
    Service svc;
  num1 = Char.GetChar();
  if (num1 == null) {
    return;
  }
  num1.isSetPos = 0 != 0;
  num1.eProtect = null;
  if (num1.currentMovePoint != null) {
    num1.currentMovePoint.removeAllElements();
  }
  if (GameScr.autoCombatOn == false) {
    num1.cx = a;
    num1.cy = b;
    Service.GetInstance().petInfo();
    num1.cx = a;
    num1.cy = b + 1;
    Service.GetInstance().petInfo();
    num1.cx = a;
    num1.cy = b;
    svc = Service.GetInstance();
  }
  else {
    num1.cx = a;
    num1.cy = b;
    svc = Service.GetInstance();
  }
  svc.petInfo();
}

// RVA: 0x3D81A0 Offset: 0x3D6DA0 VA: 0x103D81A0
public bool IsBossTarget(Char a) {
    if (a == null || string.IsNullOrEmpty(a.currStrLevel))
    {
        return false;
    }
    string name = a.currStrLevel.ToLower();
    if (flagSwitchTarget.value)
    {
        if (selectedBossNames.Count == 0)
        {
            return false;
        }
        foreach (string entry in selectedBossNames)
        {
            if (string.IsNullOrWhiteSpace(entry))
            {
                continue;
            }
            if (name.Contains(entry.ToLower().Trim()))
            {
                return true;
            }
        }
        return false;
    }
    if (excludedBossNames.Count < 1)
    {
        return true;
    }
    foreach (string entry in excludedBossNames)
    {
        if (string.IsNullOrWhiteSpace(entry))
        {
            continue;
        }
        if (name.Contains(entry.ToLower().Trim()))
        {
            return false;
        }
    }
    return true;
}

// RVA: 0x3D4FB0 Offset: 0x3D3BB0 VA: 0x103D4FB0
public AutoBossModule() {
    SubmitIconButton row1 = new SubmitIconButton(this, 4);
    row1.hintText = "hp";
    row1.width = 160;
    row1.height = mScreen.ITEM_HEIGHT + 2;
    row1.inputType = TField.TYPE_NUMERIC;
    row1.maxLength = 15;
    bossListInput = row1.SetText(lastAttackTime.ToString());
    SubmitIconButton row2 = new SubmitIconButton(this, 10);
    row2.hintText = "hp";
    row2.width = 160;
    row2.height = mScreen.ITEM_HEIGHT + 2;
    row2.inputType = TField.TYPE_NUMERIC;
    row2.maxLength = 15;
    excludeListInput = row2.SetText(minHp.ToString());
    SubmitIconButton row3 = new SubmitIconButton(this, 6);
    row3.hintText = "tên boss cách nhau bằng dấu ','";
    row3.width = 160;
    row3.height = mScreen.ITEM_HEIGHT + 2;
    row3.inputType = TField.TYPE_ANY;
    row3.maxLength = 500;
    hpBelowInput = row3.SetText(string.Join(",", selectedBossNames));
    SubmitIconButton row4 = new SubmitIconButton(this, 7);
    row4.hintText = "tên boss cách nhau bằng dấu ','";
    row4.width = 160;
    row4.height = mScreen.ITEM_HEIGHT + 2;
    row4.inputType = TField.TYPE_ANY;
    row4.maxLength = 500;
    hpAboveInput = row4.SetText(string.Join(",", excludedBossNames));
}

// RVA: 0x3D7350 Offset: 0x3D5F50 VA: 0x103D7350
public void Start() {
    startCount = startCount + 1;
    Char me = Char.GetChar();
    if (me == null || me.meDead) return;
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Boss)) return;
    if (me.charFocus == null)
    {
        if (GameScr.ll_hpz != null)
        {
            for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
            {
                Char ch = (Char)GameScr.ll_hpz.Get(i);
                if (ch != null && ch.hasRedName && ch.cHP <= lastAttackTime && minHp < ch.cHP && ch.cHP > 0 && ch.status != 0xe && ch.status != 5 && IsBossTarget(ch) && ((AutoCombatModule)(object)AutoCombatModule.instance).IsStunTarget(ch))
                {
                    me.charFocus = ch;
                    break;
                }
            }
        }
    }
    else
    {
        Char target = me.charFocus;
        bool inMap = GameScr.ll_hpz != null && GameScr.GetCharById(target.cID) == target;
        bool valid = inMap && target.cHP > 0 && lastAttackTime >= target.cHP && target.cHP > minHp && target.hasRedName && target.status != 0xe && target.status != 5 && IsBossTarget(target) && ((AutoCombatModule)(object)AutoCombatModule.instance).IsStunTarget(target);
        if (!valid)
        {
            me.charFocus = null;
        }
    }
    if (me.charFocus == null) return;
    ((AutoCombatModule)(object)AutoCombatModule.instance).boolSetting_jrf.value = true;
    if (me.isResetMove || me.skillStateY) return;
    GameScr npcTask = GameScr.getNpcTask();
    if (npcTask == null || npcTask.isCharging()) return;
    if (me.hasStatusEff1 || me.hasStatusEff2 || me.holdEffID != 0) return;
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
    Skill cur = me.myskill;
    if (cur == null || cur.template == null)
    {
        return;
    }
    if (!cur.template.isUseAlone())
    {
        return;
    }
    if (me.isActionLocked)
    {
        return;
    }
    if ((startCount & 1) != 0)
    {
        return;
    }
    Char focus = me.charFocus;
    if (focus == null)
    {
        return;
    }
    int dx = Math.Abs(focus.cx - me.cx);
    if (dx < (cur.dx * 3) / 2)
    {
        int dy = Math.Abs(focus.cy - me.cy);
        if (dy < (cur.dy * 3) / 2)
        {
            return;
        }
    }
    int tx = focus.cx;
    if (tx < 0x23)
    {
        tx = 0x23;
    }
    else if (TileMap.mapPixelWidth - 0x23 < tx)
    {
        tx = TileMap.mapPixelWidth - 0x23;
    }
    if (flagUseSelectedList.value)
    {
        if (GameScr.autoCombatOn)
        {
            me.eProtect = null;
            if (me.currentMovePoint != null)
            {
                me.currentMovePoint.removeAllElements();
            }
            int ty = focus.cy;
            int cnt = ty > 1 ? ty : 1;
            AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
            System.Collections.Generic.List<Part> found = train != null ? train.FindTargetsNear(tx, cnt) : null;
            if (found == null || found.Count == 0 || TileMap.mapTileWidth <= 0)
            {
                AutoController ctrl = (AutoController)(object)AutoController.instance;
                if (ctrl != null)
                {
                    ctrl.ConvertCoordinates(tx, ty);
                }
                return;
            }
            else
            {
                Part last = found[found.Count - 1];
                int v = last.type;
                me.cx = (v % TileMap.mapTileWidth) * TileMap.size + TileMap.size / 2;
                me.cy = (v / TileMap.mapTileWidth + 1) * TileMap.size;
                Service service = (Service)(object)Service.GetInstance();
                service.petInfo();
                return;
            }
        }
    }
    int yy = 0x32;
    int n = 0;
    while (true)
    {
        if (0x1d < n)
        {
            SetHpRange(tx, yy);
            return;
        }
        n++;
        yy += 0x18;
        if (TileMap.hasTileFlag(tx, yy, 2))
        {
            break;
        }
    }
    if (yy != (yy / 0x18) * 0x18)
    {
        yy = (yy / 0x18) * 0x18;
    }
    SetHpRange(tx, yy);
    return;
}

// RVA: 0x3D4EC0 Offset: 0x3D3AC0 VA: 0x103D4EC0
static AutoBossModule() { }

// RVA: 0x3D63B0 Offset: 0x3D4FB0 VA: 0x103D63B0 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector vec = new MyVector();
    vec.Add(new Command("Chức Năng", this, 1, null));
    vec.Add(new Command("Cài Đặt\nKỹ Năng\nTàn Sát", this, 3, null));
    vec.Add(new Command("Đánh Chuyển\nMục Tiêu\n(Up Yardrat)", this, 8, null));
    string caption = "Tự Động\nThách Đấu\nWhis\n" + (isRunning ? "[Status: ON]" : "[Status: OFF]");
    vec.Add(new Command(caption, this, 5, null));
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x3D5410 Offset: 0x3D4010 VA: 0x103D5410 Slot: 5
public void perform(int a, object b) {
    List<UIWidget> list;
    switch (a)
    {
        case 1:
            list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", flagAutoAttack, 2, this, null));
            list.Add(new ToggleOptionItem("Đánh Theo Danh Sách Lựa Chọn", flagSwitchTarget, 2, this, null));
            list.Add(new ToggleOptionItem("Tối Ưu Tọa Độ Người Và Boss", AutoMoveSettings.instance.kb_jgy));
            list.Add(new ToggleOptionItem("Tối Ưu Tọa Độ Khi Boss Vào Góc Lag (Cần Bật TDLT)", flagUseSelectedList));
            list.Add(new EditableValueItem("Đánh Boss HP Dưới:", bossListInput));
            list.Add(new EditableValueItem("Đánh Boss HP Trên:", excludeListInput));
            list.Add(new EditableValueItem("D/S Boss Loại Trừ:", hpAboveInput));
            list.Add(new EditableValueItem("D/S Boss Lựa Chọn:", hpBelowInput));
            DialogWindow.instance.Show("Tự Đánh Boss", -280, 180, list);
            return;
        case 2:
            if (flagAutoAttack.value)
            {
                AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.Boss);
                ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(moduleName, 100f, new Action(RefreshSelectedList));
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
            isRunning = !isRunning;
            if (isRunning)
            {
                AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.Whis);
                ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(excludeListTimerKey, 100f, new Action(RefreshExcludeList));
            }
            else
            {
                ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(excludeListTimerKey);
            }
            return;
        case 6:
        {
            TField btn = b as TField;
            if (btn == null)
            {
                return;
            }
            try {
                btn.setFocused(false);
                selectedBossNames.Clear();
                if (!string.IsNullOrWhiteSpace(btn.text))
                {
                    string[] parts = btn.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length > 0)
                        {
                            selectedBossNames.Add(trimmed);
                        }
                    }
                }
                GameCanvas.ShowInfo(string.Concat("Danh Sách Boss Lựa Chọn:\n", string.Join(",", selectedBossNames)));
                return;
            } catch { selectedBossNames.Clear(); btn.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Danh Sách Boss Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 7:
        {
            TField btn = b as TField;
            if (btn == null)
            {
                return;
            }
            try {
                btn.setFocused(false);
                excludedBossNames.Clear();
                if (!string.IsNullOrWhiteSpace(btn.text))
                {
                    string[] parts = btn.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length > 0)
                        {
                            excludedBossNames.Add(trimmed);
                        }
                    }
                }
                GameCanvas.ShowInfo(string.Concat("Danh Sách Boss Loại Trừ:\n", string.Join(",", excludedBossNames)));
                return;
            } catch { excludedBossNames.Clear(); btn.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Danh Sách Boss Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 8:
            list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", flagOptimizeCoords, 9, this, null));
            list.Add(new TargetPickerItem());
            DialogWindow.instance.Show("Đánh Chuyển Mục Tiêu", 200, 130, list);
            return;
        case 9:
            if (flagOptimizeCoords.value)
            {
                AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.Yardrat);
                ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(statusTimerKey, 100f, new Action(RefreshStatus));
            }
            else
            {
                ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(statusTimerKey);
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
                btn.setFocused(false);
                minHp = System.Int64.Parse(btn.text);
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage(string.Concat("HP Tối Thiểu: ", NinjaUtil.getDate2(minHp)), 0);
                }
                return;
            } catch { if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("HP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        default:
            return;
    }
}

[CompilerGenerated]
// RVA: 0x3D8780 Offset: 0x3D7380 VA: 0x103D8780
private void RefreshStatus() {
    Init();
}

// RVA: 0x3D6580 Offset: 0x3D5180 VA: 0x103D6580
public void Init() {
    try {
        if (bossNamesById == null || bossNamesById.Count == 0) return;
        if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Yardrat)) return;
        Char me = Char.GetChar();
        if (me == null || me.meDead)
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
                if (best != null && skill.coolDown <= best.coolDown)
                {
                    continue;
                }
                best = skill;
            }
        }
        if (best != null)
        {
            if (me.myskill != best || best.template.isBuffToPlayer() || (me.myskill != null && me.myskill.template != null && me.myskill.template.icon_nes != null && !me.myskill.template.icon_nes.value))
            {
                npcTask.UseSkill(best, true);
            }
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
        if (cur.paintCanNotUseSkill)
        {
            return;
        }
        int[] keys = new int[bossNamesById.Count];
        bossNamesById.Keys.CopyTo(keys, 0);
        if (bossNameIndex < 0 || keys.Length <= bossNameIndex)
        {
            bossNameIndex = 0;
        }
        Char target = null;
        while (bossNameIndex < keys.Length)
        {
            int idx = bossNameIndex;
            bossNameIndex = idx + 1;
            Char cand = GameScr.GetCharById(keys[idx]);
            if (cand == null || cand.cHP <= 0 || cand.status == 0xe || cand.status == 5)
            {
                continue;
            }
            if (((AutoCombatModule)(object)AutoCombatModule.instance).IsStunTarget(cand))
            {
                target = cand;
                break;
            }
        }
        if (target == null)
        {
            return;
        }
        me.charFocus = target;
        Skill cur2 = me.myskill;
        if (cur2 == null)
        {
            return;
        }
        cur2.lastTimeUseThisSkill = mSystem.CurrentTimeMillis() + 100;
        cur2.paintCanNotUseSkill = true;
        ((AutoCombatModule)(object)AutoCombatModule.instance).SendSkillPacket(target);
        return;

    } catch { }
}

[CompilerGenerated]
// RVA: 0x3D8760 Offset: 0x3D7360 VA: 0x103D8760
private void RefreshSelectedList() {
    Start();
}

[CompilerGenerated]
// RVA: 0x3D8770 Offset: 0x3D7370 VA: 0x103D8770
private void RefreshExcludeList() {
    BuildSettings();
}
}


