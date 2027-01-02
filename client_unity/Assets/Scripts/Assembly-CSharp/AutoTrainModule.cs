// AutoTrainModule — MOD X - H TEAM (Unity Mono Client).
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AutoTrainModule : ModuleBase, ICommandHandler
{
// Fields
public static AutoTrainModule instance = new AutoTrainModule();
public static string trainTimerKey = "auto-play";
public static HashSet<int> defaultAttackSkillTypes = new HashSet<int> { 0, 2, 4, 6, 8, 12, 13, 17, 19 };
public BoolHolder boolSetting_juf = new BoolHolder();
public BoolHolder skipSuperMob = new BoolHolder(true);
public BoolHolder boolSetting_juh = new BoolHolder();
public BoolHolder teleportToMobDuringAuto = new BoolHolder();
public BoolHolder showAnimDuringAuto = new BoolHolder();
public BoolHolder ksGoldSkipDamaged = new BoolHolder();
public BoolHolder boolSetting_juk = new BoolHolder();
public BoolHolder useColdItem = new BoolHolder();
public BoolHolder usePrivateTicket = new BoolHolder();
private long lastPrivateTicketUseMs;
public TField amuletIntervalInput;
public TField minHpInput;
public TField maxHpInput;
public int amuletBuyInterval;
public int amuletTickCounter;
public Goback gobackState;
public TrainItemFilter itemFilter;
public TrainProgressTracker progressTracker;
public TrainConditionChecker conditionChecker;
public List<Part> targetRefs;
public bool zoneChangeRequested;
public bool skillsRefreshed;
public int mapChangeCounter;
public int shopActionCounter;
public long maxTargetHp = 0x2540BE401;
public long minTargetHp;
public long trainStartTime;
public long startGold;
private long lastMoveTime;
public Dictionary<int, List<Part>> targetsByZone = new Dictionary<int, List<Part>>();

// Methods

// RVA: 0x1BD940 Offset: 0x1BC540 VA: 0x101BD940
private bool IsMapValid(Mob a) {
    if (a == null) return false;
    if (GameScr.autoCombatOn) return true;
    if (!a.isBigBoss()) return true;
    return skipSuperMob.value == false;
}

// RVA: 0x1BD220 Offset: 0x1BBE20 VA: 0x101BD220
internal void SetRange(int a, int b) {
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
    Service svc;
    if (GameScr.autoCombatOn == false) {
        me.cx = a;
        me.cy = b;
        Service.GetInstance().petInfo();
        me.cx = a;
        me.cy = b + 1;
        Service.GetInstance().petInfo();
        me.cx = a;
        me.cy = b;
        svc = Service.GetInstance();
    }
    else {
        me.cx = a;
        me.cy = b;
        svc = Service.GetInstance();
    }
    svc.petInfo();
}

internal void MarkFastMoved(long nowMs) { lastMoveTime = nowMs; targetRefs = null; }
internal long LastNonTdltMoveMs { get { return lastMoveTime; } }

// RVA: 0x1B6AA0 Offset: 0x1B56A0 VA: 0x101B6AA0
static AutoTrainModule() { }

public static bool IsInPrivateTicketMap()
{
    return (TileMap.ll_nqu == null || TileMap.ll_nqu.Size() <= 0)
        && (TileMap.mapID == 3 || TileMap.mapID == 11 || TileMap.mapID == 17);
}

public static bool ShouldUsePrivateTicket(bool enabled, bool inPrivateMap, bool hasTicket, bool isDead, long nowMs, long lastUseMs)
{
    if (!enabled || inPrivateMap || !hasTicket || isDead) return false;
    return (nowMs - lastUseMs) >= 5000L;
}

// RVA: 0x1BD9D0 Offset: 0x1BC5D0 VA: 0x101BD9D0
public bool CanTrainOnMap(Mob a) {
    if (a == null)
    {
        return false;
    }
    if (minTargetHp < a.mp && a.mp < maxTargetHp)
    {
        if (Mob.arrMobTemplate == null || a.templateId < 0 || a.templateId >= Mob.arrMobTemplate.Length)
        {
            return false;
        }
        MobTemplate skill = a.GetSkill();
        if (skill == null || skill.flag == null || skill.flag.value == false || skill.levelFlags == null)
        {
            return false;
        }
        Dictionary<int, BoolHolder> inner;
        if (skill.levelFlags.TryGetValue(TileMap.mapID, out inner) == false)
        {
            inner = new Dictionary<int, BoolHolder>();
            skill.levelFlags[TileMap.mapID] = inner;
        }
        BoolHolder holder;
        if (inner.TryGetValue(a.mobId, out holder) == false)
        {
            holder = new BoolHolder(true);
            inner.Add(a.mobId, holder);
        }
        return holder.value;
    }
    return false;
}

// RVA: 0x1BDEF0 Offset: 0x1BCAF0 VA: 0x101BDEF0
public void SetZoneRange(int a, int b) {
    if (targetsByZone.ContainsKey(a))
    {
        List<Part> list = targetsByZone[a];
        list.Add(new Part(b));
    }
    else
    {
        List<Part> list = new List<Part>();
        list.Add(new Part(b));
        targetsByZone.Add(a, list);
    }
}

// RVA: 0x1BE6D0 Offset: 0x1BD2D0 VA: 0x101BE6D0
public int GetCountInRange(int a, int b) {
    if (TileMap.size <= 0)
    {
        return 0;
    }
    return a / (int)TileMap.size + (b / (int)TileMap.size) * TileMap.mapTileWidth;
}

// RVA: 0x1B6C20 Offset: 0x1B5820 VA: 0x101B6C20
public AutoTrainModule() {
    gobackState = new Goback(this);
    itemFilter = new TrainItemFilter(this);
    progressTracker = new TrainProgressTracker(this);
    conditionChecker = new TrainConditionChecker(this);
    SubmitIconButton button1 = new SubmitIconButton(this, 0xf);
    button1.hintText = "hp";
    button1.width = 0x6e;
    button1.height = mScreen.ITEM_HEIGHT + 2;
    button1.inputType = TField.TYPE_NUMERIC;
    button1.maxLength = 0xb;
    minHpInput = button1.SetText(minTargetHp.ToString());
    SubmitIconButton button2 = new SubmitIconButton(this, 0x10);
    button2.hintText = "hp";
    button2.width = 0x6e;
    button2.height = mScreen.ITEM_HEIGHT + 2;
    button2.inputType = TField.TYPE_NUMERIC;
    button2.maxLength = 0xb;
    maxHpInput = button2.SetText(maxTargetHp.ToString());
    SubmitIconButton button3 = new SubmitIconButton(this, 0xb);
    button3.hintText = "phút";
    button3.width = 0x6e;
    button3.height = mScreen.ITEM_HEIGHT + 2;
    button3.inputType = TField.TYPE_NUMERIC;
    button3.maxLength = 5;
    amuletIntervalInput = button3.SetText(amuletBuyInterval.ToString());
}

[CompilerGenerated]
private void OnTrainTimerTick() {
    InitTrainData();
}

public void RefreshTrainState() {
    if (skillsRefreshed == false && GameScr.nClasss != null)
    {
        skillsRefreshed = true;
        for (int i = 0; i < GameScr.nClasss.Length; i++)
        {
            NClass record = GameScr.nClasss[i];
            if (record == null || record.skillTemplates == null)
            {
                continue;
            }
            SkillTemplate[] entries = record.skillTemplates;
            for (int j = 0; j < entries.Length; j++)
            {
                SkillTemplate entry = entries[j];
                if (entry == null || entry.icon_nes == null)
                {
                    continue;
                }
                if (AutoTrainModule.defaultAttackSkillTypes.Contains((int)entry.type))
                {
                    entry.icon_nes.value = true;
                    if (entry.type == 2)
                    {
                        if (((AutoCombatModule)(object)AutoCombatModule.instance).GetSkillByIndex(0x11) != null)
                        {
                            entry.icon_nes.value = false;
                        }
                    }
                }
            }
        }
    }
}

// RVA: 0x1BE040 Offset: 0x1BCC40 VA: 0x101BE040
public void ResetTrain() {
    targetsByZone.Clear();
    if (TileMap.intArray_npm == null || TileMap.mapTileWidth <= 0 || TileMap.mapTileHeight <= 0
        || TileMap.intArray_npm.Length < TileMap.mapTileWidth * TileMap.mapTileHeight)
    {
        return;
    }
    int y = 0;
    while (TileMap.mapTileHeight > y)
    {
        int x = 0;
        while (TileMap.mapTileWidth > x)
        {
            int cell = TileMap.mapTileWidth * y + x;
            if (TileMap.intArray_npm[cell] < 1)
            {
                if (0 < x)
                {
                    if (TileMap.intArray_npm[cell - 1] == 0)
                    {
                        SetZoneRange(cell, cell - 1);
                    }
                }
                if (x < TileMap.mapTileWidth - 1)
                {
                    if (TileMap.intArray_npm[cell + 1] == 0)
                    {
                        SetZoneRange(cell, cell + 1);
                    }
                }
                if (0 < y)
                {
                    if (TileMap.intArray_npm[cell - TileMap.mapTileWidth] == 0)
                    {
                        SetZoneRange(cell, cell - TileMap.mapTileWidth);
                    }
                }
                if (y < TileMap.mapTileHeight - 1)
                {
                    if (TileMap.intArray_npm[cell + TileMap.mapTileWidth] == 0)
                    {
                        SetZoneRange(cell, cell + TileMap.mapTileWidth);
                    }
                }
                if (0 < y)
                {
                    if (0 < x)
                    {
                        if (TileMap.intArray_npm[cell - TileMap.mapTileWidth - 1] == 0 && TileMap.intArray_npm[cell - TileMap.mapTileWidth] == 0 && TileMap.intArray_npm[cell - 1] == 0)
                        {
                            SetZoneRange(cell, cell - TileMap.mapTileWidth - 1);
                        }
                    }
                    if (x < TileMap.mapTileWidth - 1)
                    {
                        if (TileMap.intArray_npm[cell - TileMap.mapTileWidth + 1] == 0 && TileMap.intArray_npm[cell - TileMap.mapTileWidth] == 0 && TileMap.intArray_npm[cell + 1] == 0)
                        {
                            SetZoneRange(cell, cell - TileMap.mapTileWidth + 1);
                        }
                    }
                }
                if (y < TileMap.mapTileHeight - 1)
                {
                    if (0 < x)
                    {
                        if (TileMap.intArray_npm[cell + TileMap.mapTileWidth - 1] == 0 && TileMap.intArray_npm[cell + TileMap.mapTileWidth] == 0 && TileMap.intArray_npm[cell - 1] == 0)
                        {
                            SetZoneRange(cell, cell + TileMap.mapTileWidth - 1);
                        }
                    }
                    if (x < TileMap.mapTileWidth - 1)
                    {
                        if (TileMap.intArray_npm[cell + TileMap.mapTileWidth + 1] == 0 && TileMap.intArray_npm[cell + TileMap.mapTileWidth] == 0 && TileMap.intArray_npm[cell + 1] == 0)
                        {
                            SetZoneRange(cell, cell + TileMap.mapTileWidth + 1);
                        }
                    }
                }
            }
            x++;
        }
        y++;
    }
}

// RVA: 0x1BE740 Offset: 0x1BD340 VA: 0x101BE740
public List<Part> FindTargetsNear(int a, int b) {
    Char me = Char.GetChar();
    if (me == null)
    {
        return null;
    }
    int start = GetCountInRange(me.cx, me.cy - 1);
    int end = GetCountInRange(a, b - 1);
    return FindTargetsInZone(start, end);
}

// RVA: 0x1BDBD0 Offset: 0x1BC7D0 VA: 0x101BDBD0
public List<UIWidget> BuildTargetList() {
    gobackState.GoBack();
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new ToggleOptionItem("Trạng Thái", gobackState.kb_jsq, 2, this, null));
    list.Add(new ToggleOptionItem("Sử Dụng Tọa Độ", gobackState.kb_jsz));
    list.Add(new ToggleOptionItem("Về Nhà Khi Hết KI", gobackState.kb_jsy));
    list.Add(new EditableValueItem("Map:", gobackState.oh_jtc));
    list.Add(new EditableValueItem("Khu Vực:", gobackState.oh_jtd));
    list.Add(new EditableValueItem("Tọa Độ X:", gobackState.oh_jte));
    list.Add(new EditableValueItem("Tọa Độ Y:", gobackState.oh_jtf));
    list.Add(new EditableValueItem("Về Nhà Khi MP Dưới:", gobackState.oh_jtg));
    list.Add(new EditableValueItem("Về Nhà Khi %MP Dưới:", gobackState.oh_jth));
    return list;
}

// RVA: 0x1BD440 Offset: 0x1BC040 VA: 0x101BD440
public Mob GetMapById(int a) {
    Char me = Char.GetChar();
    if (me == null || GameScr.ll_hqd == null)
    {
        return null;
    }
    Mob best = null;
    if (a == 1)
    {
        return TrainFarmOptimizer.SelectNextRespawningMob(this);
    }
    if (a == 0)
    {
        return TrainFarmOptimizer.SelectBestMob(this, me);
    }
    int bestDist = 0x7fffffff;
    if (GameScr.autoCombatOn)
    {
        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
        {
            Mob mob = (Mob)GameScr.ll_hqd.Get(i);
            if (mob != null && mob.status != 0 && mob.status != 1 && 0 < mob.mp && mob.isMobMe == false && IsMapValid(mob) && CanTrainOnMap(mob))
            {
                int dist = Math.Abs(me.cx - mob.xFirst) + Math.Abs(me.cy - mob.yFirst);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = mob;
                }
            }
        }
        return best;
    }
    for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
    {
        Mob mob = (Mob)GameScr.ll_hqd.Get(i);
        if (mob != null && mob.status != 0 && mob.status != 1 && 0 < mob.mp && mob.isMobMe == false && IsMapValid(mob) && CanTrainOnMap(mob))
        {
            int from = GetCountInRange(me.cx, me.cy - 1);
            int to = GetCountInRange(mob.xFirst, mob.yFirst - 1);
            List<Part> path = FindTargetsInZone(from, to);
            if (path != null && path.Count < bestDist)
            {
                bestDist = path.Count;
                best = mob;
            }
        }
    }
    return best;
}

// RVA: 0x1B7180 Offset: 0x1B5D80 VA: 0x101B7180 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
        {
            ItemTemplate template = ItemTemplateRegistry.GetTemplate(0x209);
            ToggleOptionItem itemTuDung = null;
            if (template != null)
            {
                if (template.flag_itf == null)
                {
                    template.flag_itf = new BoolHolder(((AutoItemModule)(object)AutoItemModule.instance).IsItemEnabled((int)template.id));
                }
                else
                {
                    template.flag_itf.value = ((AutoItemModule)(object)AutoItemModule.instance).IsItemEnabled((int)template.id);
                }
                itemTuDung = new ToggleOptionItem(string.Concat("Tự Dùng ", template.name), template.flag_itf, 3, (ICommandHandler)(object)AutoItemModule.instance, template);
            }
            List<UIWidget> list = new List<UIWidget>();
            ToggleOptionItem item1 = new ToggleOptionItem(AutoTrainHotkey.FormatTrainToggleLabel(), boolSetting_juf, 2, this, null);
            item1.enabled = true;
            list.Add(item1);
            ToggleOptionItem item2 = new ToggleOptionItem("Đổi Khu Khi Hết Quái", boolSetting_juh, 0x11, this, null);
            item2.enabled = true;
            list.Add(item2);
            ToggleOptionItem item3 = new ToggleOptionItem("Bỏ Qua Siêu Quái", skipSuperMob);
            item3.enabled = true;
            list.Add(item3);
            ToggleOptionItem item4 = new ToggleOptionItem("Đóng Băng Quái", boolSetting_juk);
            item4.enabled = true;
            list.Add(item4);
            if (Main.isPC)
            {
                list.Add(new ModuleCommandItem(AutoTrainHotkey.FormatHotkeyButtonLabel(), this, 0x19));
            }
            if (itemTuDung != null)
            {
                list.Add(itemTuDung);
            }
            ItemTemplate template2 = ItemTemplateRegistry.GetTemplate(0x7e5);
            if (template2 != null)
            {
                list.Add(new ToggleOptionItem(string.Concat("Sử Dụng ", template2.name), useColdItem));
            }
            ItemTemplate templatePrivate = ItemTemplateRegistry.GetTemplate(AutoSkhLootFilter.ItemTicketPrivate);
            string privateLabel = templatePrivate != null ? string.Concat("Sử Dụng ", templatePrivate.name) : "Sử Dụng Vé riêng tư";
            list.Add(new ToggleOptionItem(privateLabel, usePrivateTicket));
            list.Add(new ToggleOptionItem("Dịch Đến Quái Khi TDLT (Bị Giảm Tốc Độ Train)", teleportToMobDuringAuto));
            list.Add(new ToggleOptionItem("Hiển Thị Anim Khi TDLT (Bị Giảm Tốc Độ Train)", showAnimDuringAuto));
            TrainAntiKsHelper.SyncKsGoldFromPref(ksGoldSkipDamaged);
            list.Add(new ToggleOptionItem("KS Vàng (Né Quái <70% HP Khi Có Người)", ksGoldSkipDamaged, 0x1a, this, null));
            list.Add(new EditableValueItem("Đánh Quái HP Trên:", minHpInput));
            list.Add(new EditableValueItem("Đánh Quái HP Dưới:", maxHpInput));
            list.Add(new EditableValueItem("Mua Bùa Hỗ Trợ Kilis:", amuletIntervalInput));
            list.Add(new MonsterByNamePickerItem());
            list.Add(new MonsterByPositionPickerItem());
            DialogWindow.instance.Show("Auto Train", -230, 0xa5, list);
            break;
        }
        case 2:
        {
            if (boolSetting_juf.value || gobackState.kb_jsq.value)
            {
                AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.Train);
                if (trainStartTime <= 0L)
                {
                    trainStartTime = TimeUtils.GetCurrentTimeMillis();
                    Char me = Char.GetChar();
                    startGold = me != null ? me.xu : 0;
                    TrainSessionTracker.Shared.StartTrain(trainStartTime);
                }
                ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoTrainModule.trainTimerKey, 100f, new Action(OnTrainTimerTick));
            }
            else
            {
                trainStartTime = 0;
                TrainSessionTracker.Shared.StopTrain();
                ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoTrainModule.trainTimerKey);
            }
            break;
        }
        case 3:
        {
            List<UIWidget> list = new List<UIWidget>();
            Char me = Char.GetChar();
            if (me != null && me.vSkill != null)
            {
                for (int i = 0; i < me.vSkill.Size(); i++)
                {
                    Skill skill = (Skill)me.vSkill.Get(i);
                    if (skill != null && skill.template != null)
                    {
                        list.Add(new ToggleOptionItem(skill.template.name, skill.template.icon_nes));
                    }
                }
            }
            DialogWindow.instance.Show("Select Skill", 0x96, 0xa5, list);
            break;
        }
        case 4:
        {
            gobackState.GoBack();
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", gobackState.kb_jsq, 2, this, null));
            list.Add(new ToggleOptionItem("Sử Dụng Tọa Độ", gobackState.kb_jsz));
            list.Add(new ToggleOptionItem("Về Nhà Khi Hết KI", gobackState.kb_jsy));
            list.Add(new EditableValueItem("Map:", gobackState.oh_jtc));
            list.Add(new EditableValueItem("Khu Vực:", gobackState.oh_jtd));
            list.Add(new EditableValueItem("Tọa Độ X:", gobackState.oh_jte));
            list.Add(new EditableValueItem("Tọa Độ Y:", gobackState.oh_jtf));
            list.Add(new EditableValueItem("Về Nhà Khi MP Dưới:", gobackState.oh_jtg));
            list.Add(new EditableValueItem("Về Nhà Khi %MP Dưới:", gobackState.oh_jth));
            DialogWindow.instance.Show("Goback", 0xbe, 0xa5, list);
            break;
        }
        case 5:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                gobackState.savedMapId = value;
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("MapID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 6:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                gobackState.savedZoneId = value;
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("ZoneID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 7:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                gobackState.savedX = value;
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Tọa Độ X Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 8:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                gobackState.savedY = value;
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Tọa Độ Y Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 9:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                long value = long.Parse(field.text);
                gobackState.mpThreshold = value;
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("MP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 10:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                gobackState.mpPercent = value;
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("%MP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0xb:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                amuletBuyInterval = int.Parse(field.text);
                GameCanvas.ShowInfo(string.Concat("Tự Động Mua Bùa Hỗ Trợ: ", amuletBuyInterval.ToString(), " Phút"));
            } catch { amuletBuyInterval = 0; field.SetText(amuletBuyInterval.ToString()); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Số Phút Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0xc:
        {
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", itemFilter.boolSetting_jtj));
            list.Add(new EditableValueItem("Túi Đồ Còn Dưới Ô Trống:", itemFilter.oh_jtp));
            list.Add(new EditableValueItem("Bán Vật Phẩm Rác Sao Dưới:", itemFilter.oh_jto));
            list.Add(new EditableValueItem("Danh Sách ItemID Cần Bán:", itemFilter.oh_jtq));
            DialogWindow.instance.Show("Dọn Rác", 0xf0, 0x96, list);
            break;
        }
        case 0xd:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                itemFilter.sellStarThreshold = value;
                GameCanvas.ShowInfo(string.Concat("Bán Vật Phẩm Rác Dưới ", itemFilter.sellStarThreshold.ToString(), " Sao"));
            } catch { field.SetText(itemFilter.sellStarThreshold.ToString()); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Số Sao Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0xe:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                itemFilter.intSet_jtm.Clear();
                if (!string.IsNullOrWhiteSpace(field.text))
                {
                    string[] parts = field.text.Split(',');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string trimmed = parts[i].Trim();
                        if (trimmed.Length == 0)
                        {
                            continue;
                        }
                        itemFilter.intSet_jtm.Add(int.Parse(trimmed));
                    }
                }
                GameCanvas.ShowInfo(string.Concat("Danh Sách ItemID Bán:\n", string.Join(",", itemFilter.intSet_jtm)));
            } catch { itemFilter.intSet_jtm.Clear(); field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Danh Sách ItemID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0xf:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                minTargetHp = long.Parse(field.text);
                if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("Đánh Quái Trên ", NinjaUtil.getDate2(minTargetHp), " HP"), 0);
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("HP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0x10:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                maxTargetHp = long.Parse(field.text);
                if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("Đánh Quái Dưới ", NinjaUtil.getDate2(maxTargetHp), " HP"), 0);
            } catch { field.SetText(string.Empty); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("HP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0x11:
        {
            if (boolSetting_juh.value)
            {
                GameCanvas.ShowInfo("Cảnh Báo:\nKhông Thể Goback Về Khu Cũ Nếu Bật Tính Năng Này!!!");
            }
            break;
        }
        case 0x12:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                itemFilter.minEmptySlots = value;
                GameCanvas.ShowInfo(string.Concat("Bán Vật Phẩm Rác Khi Còn Dưới ", itemFilter.minEmptySlots.ToString(), " Ô Trống"));
            } catch { field.SetText(itemFilter.minEmptySlots.ToString()); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Số Ô Trống Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0x13:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                progressTracker.targetItemId = value;
                GameCanvas.ShowInfo(string.Concat("Mua TLDT ID: ", progressTracker.targetItemId.ToString()));
            } catch { field.SetText(progressTracker.targetItemId.ToString()); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("ItemID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0x14:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                progressTracker.itemQuantity = value;
                GameCanvas.ShowInfo(string.Concat("Số Lượng Mua TLDT: ", progressTracker.itemQuantity.ToString()));
            } catch { field.SetText(progressTracker.itemQuantity.ToString()); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Số Lượng Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0x15:
        {
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", progressTracker.boolSetting_jtr));
            list.Add(new EditableValueItem("TDLT ItemID:", progressTracker.oh_jtx));
            list.Add(new EditableValueItem("Số Lượng Mua:", progressTracker.oh_jtw));
            DialogWindow.instance.Show("Mua TDLT", 200, 0x6e, list);
            break;
        }
        case 0x16:
        {
            SubmitIconButton field = b as SubmitIconButton;
            if (field == null) break;
            try {
                field.setFocused(false);
                int value = int.Parse(field.text);
                conditionChecker.minGold = value;
                GameCanvas.ShowInfo(string.Concat("Mua Thỏi Vàng Khi Có Ít Nhất: ", NinjaUtil.getDate2((long)conditionChecker.minGold), " Vàng"));
            } catch { field.SetText(conditionChecker.minGold.ToString()); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Vàng Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); }
            break;
        }
        case 0x17:
        {
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new ToggleOptionItem("Trạng Thái", conditionChecker.boolSetting_jty));
            list.Add(new EditableValueItem("Mua Thỏi Vàng Khi Có Ít Nhất:", conditionChecker.oh_jub));
            DialogWindow.instance.Show("Mua Thỏi Vàng", 0x104, 0x50, list);
            break;
        }
        case 0x18:
        {
            List<UIWidget> list = new List<UIWidget>();
            list.Add(new TrainStatsItem());
            DialogWindow.instance.Show("Log Up Vàng", 0xd2, 0x78, list);
            break;
        }
        case 0x19:
        {
            AutoTrainHotkey.CycleNextPreset();
            perform(1, null);
            break;
        }
        case 0x1a:
        {
            TrainAntiKsHelper.SaveKsGoldPref(ksGoldSkipDamaged != null && ksGoldSkipDamaged.value);
            break;
        }
    }
}

// RVA: 0x1BE7E0 Offset: 0x1BD3E0 VA: 0x101BE7E0
public List<Part> FindTargetsInZone(int a, int b) {
    if (targetsByZone.Count == 0)
    {
        ResetTrain();
    }
    HashSet<int> visited = new HashSet<int>();
    Queue<List<Part>> queue = new Queue<List<Part>>();
    List<Part> seed = new List<Part>();
    seed.Add(new Part(a));
    queue.Enqueue(seed);
    while (true)
    {
        if (queue.Count < 1)
        {
            return null;
        }
        List<Part> path = queue.Dequeue();
        Part last = path[path.Count - 1];
        int id = last.type;
        if (id == b)
        {
            return path;
        }
        if (visited.Contains(id) == false)
        {
            visited.Add(id);
            if (targetsByZone.ContainsKey(last.type))
            {
                List<Part> neighbors = targetsByZone[last.type];
                foreach (Part neighbor in neighbors)
                {
                    List<Part> newPath = new List<Part>(path);
                    newPath.Add(neighbor);
                    queue.Enqueue(newPath);
                }
            }
        }
    }
}

// RVA: 0x1B9850 Offset: 0x1B8450 VA: 0x101B9850 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector gameVector = new MyVector(null);
    gameVector.Add(new Command("Chức Năng", this, 1, null));
    gameVector.Add(new Command("Cài Đặt\nKỹ Năng\nTàn Sát", this, 3, null));
    gameVector.Add(new Command("Auto\nCaptcha", (ICommandHandler)(object)AutoController.instance, 1, AutoCaptchaModule.instance));
    gameVector.Add(new Command("Goback", this, 4, null));
    gameVector.Add(new Command("Dọn Rác", this, 0xc, null));
    gameVector.Add(new Command("Mua TDLT", this, 0x15, null));
    gameVector.Add(new Command("Mua Thỏi Vàng", this, 0x17, null));
    gameVector.Add(new Command("Log Up Vàng", this, 0x18, null));
    GameCanvas.menu.OpenMenu(gameVector, 0);
}

// RVA: 0x1B9CA0 Offset: 0x1B88A0 VA: 0x101B9CA0
private void InitTrainData() {
    Char me = Char.GetChar();
    if (me == null) return;
    if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Train)) return;
    int i = 0;
    int j = 0;
    Command cmd = null;
    Npc npc = null;
    Mob target = null;
    if (!itemFilter.boolSetting_jtj.value)
    {
        itemFilter.sellingInProgress = false;
    }
    if (!progressTracker.boolSetting_jtr.value)
    {
        progressTracker.isReady = false;
    }
    if (!conditionChecker.boolSetting_jty.value)
    {
        conditionChecker.alwaysPass = false;
    }
    if (!itemFilter.sellingInProgress)
    {
        if (itemFilter.boolSetting_jtj.value && me.arrItemBag != null)
        {
            Item[] bag = me.arrItemBag;
            int empty = 0;
            for (i = 0; i < bag.Length; i++)
            {
                if (bag[i] == null)
                {
                    empty++;
                }
            }
            if (empty < itemFilter.minEmptySlots)
            {
                for (i = 0; i < bag.Length; i++)
                {
                    if (bag[i] != null && itemFilter.CheckItem(bag[i]))
                    {
                        goto FilterMatched;
                    }
                }
            }
        }
        if (!progressTracker.isReady)
        {
            if (progressTracker.boolSetting_jtr.value && !GameScr.autoCombatOn && progressTracker.GetElapsed() <= 0)
            {
                goto ProgressDone;
            }
            if (conditionChecker.CheckCondition())
            {
                goto ItemFound;
            }
            if (useColdItem.value)
            {
                if (TileMap.ll_nqu != null && TileMap.ll_nqu.Size() > 0)
                {
                    goto ZoneBlock;
                }
                if (TileMap.mapID != 0xA5 && TileMap.mapID != 0xA6)
                {
                    goto ZoneBlock;
                }
            }
            if (usePrivateTicket.value && !IsInPrivateTicketMap() && AutoSkhShopManager.HasInBag(me, AutoSkhLootFilter.ItemTicketPrivate))
            {
                if (me.meDead)
                {
                    if (gobackState.kb_jsq.value)
                    {
                        goto ReturnTownFromDead;
                    }
                    return;
                }
                long nowTicket = TimeUtils.GetCurrentTimeMillis();
                if (ShouldUsePrivateTicket(true, false, true, false, nowTicket, lastPrivateTicketUseMs))
                {
                    lastPrivateTicketUseMs = nowTicket;
                    AutoController.instance.ActOnTarget(AutoSkhLootFilter.ItemTicketPrivate);
                    return;
                }
            }
            if (!gobackState.kb_jsq.value)
            {
                goto MainBlock;
            }
            gobackState.tickCount++;
            if (me.meDead)
            {
                if (TileMap.mapID == gobackState.savedMapId && gobackState.targetZoneId == -1)
                {
                    gobackState.targetZoneId = TileMap.zoneID;
                }
                goto ReturnTownFromDead;
            }
            if (!gobackState.CanGoBack())
            {
                goto CheckGobackReturn;
            }
            {
                int mapPlus = me.planet + 0x15;
                long now = TimeUtils.GetCurrentTimeMillis();
                if (TileMap.mapID == mapPlus)
                {
                    if (now - gobackState.lastActionTime < 1001)
                    {
                        return;
                    }
                    gobackState.ignoreMpCheck = false;
                    Service.GetInstance().openMenu(-1);
                    if (AutoMapEngine.instance != null)
                    {
                        AutoMapEngine.instance.goToMap(me.planet * 7);
                    }
                    return;
                }
                gobackState.ignoreMpCheck = true;
                gobackState.lastActionTime = now;
                if (AutoMapEngine.instance != null)
                {
                    AutoMapEngine.instance.goToMap(mapPlus);
                }
                return;
            }
        CheckGobackReturn:
            if (useColdItem.value)
            {
                bool onColdMap = (TileMap.ll_nqu == null || TileMap.ll_nqu.Size() <= 0)
                    && (TileMap.mapID == 0x9B || TileMap.mapID == 0xA6);
                if (!onColdMap)
                {
                    if (gobackState.tickCount % 20 != 0)
                    {
                        return;
                    }
                    goto UseColdItemAction;
                }
            }
            if (usePrivateTicket.value && IsInPrivateTicketMap())
            {
                goto MainBlock;
            }
            if (TileMap.mapID != gobackState.savedMapId)
            {
                if (AutoMapEngine.instance != null)
                {
                    AutoMapEngine.instance.goToMap(gobackState.savedMapId);
                }
                return;
            }
            if (!boolSetting_juh.value)
            {
                if (TileMap.zoneID != gobackState.savedZoneId && gobackState.tickCount % 20 == 0)
                {
                    Service.GetInstance().requestItemInfo(gobackState.savedZoneId, -1);
                }
            }
            else if (gobackState.targetZoneId != -1)
            {
                if (TileMap.zoneID == gobackState.targetZoneId)
                {
                    gobackState.targetZoneId = -1;
                }
                else if (gobackState.tickCount % 20 == 0)
                {
                    Service.GetInstance().requestItemInfo(gobackState.targetZoneId, -1);
                }
            }
            if (gobackState.kb_jsz.value && gobackState.savedX != -1 && gobackState.savedY != -1)
            {
                if (Char.GetChar().cx == gobackState.savedX && Char.GetChar().cy == gobackState.savedY)
                {
                    goto MainBlock;
                }
                if (gobackState.tickCount % 10 == 0)
                {
                    SetRange(gobackState.savedX, gobackState.savedY);
                }
            }
        MainBlock:
            if (!boolSetting_juf.value)
            {
                return;
            }
            if (Char.GetChar().meDead)
            {
                return;
            }
            if (Char.GetChar().status == 14)
            {
                return;
            }
            if (Char.GetChar().status == 5 || TileMap.mapID == Char.GetChar().planet + 0x15) return;
            if (TileMap.mapID == 0xB5 && amuletBuyInterval > 0 && !ItemTime.HasBuff(0x3BFF))
            {
                if (amuletTickCounter % 5 == 0)
                {
                    if (GameCanvas.menu.showMenu && GameCanvas.menu.menuItems != null)
                    {
                        for (i = 0; i < GameCanvas.menu.menuItems.Size(); i++)
                        {
                            cmd = (Command)GameCanvas.menu.menuItems.Get(i);
                            if (cmd == null || cmd.caption == null)
                            {
                                continue;
                            }
                            if (cmd.caption.Contains("Bùa") && cmd.caption.Contains("hỗ trợ"))
                            {
                                goto BuffCmd;
                            }
                            if (cmd.caption.Contains("Amulet"))
                            {
                                goto BuffCmd;
                            }
                            if (cmd.caption.Contains(amuletBuyInterval.ToString()))
                            {
                                goto BuffCmd;
                            }
                        }
                    }
                    if (amuletTickCounter % 20 == 0 && amuletTickCounter > 0)
                    {
                        amuletTickCounter = 0;
                        AutoController.instance.closeAllPopups();
                        Service.GetInstance().requestMapSelect(0x2C);
                    }
                }
                amuletTickCounter++;
            }
            if (AutoControlArbiter.CanWriteFastCombatFlag(AutoControlArbiter.ControlMode.Train)) AutoCombatModule.instance.boolSetting_jrf.value = !showAnimDuringAuto.value;
            if (me.currentMovePoint != null)
            {
                me.currentMovePoint.removeAllElements();
            }
            me.eProtect = null;
            me.isSetPos = false;
            target = null;
            if (me.mobFocus != null)
            {
                if (me.mobFocus.isMobMe)
                {
                    goto PickupBlock;
                }
                bool mobInMap = GameScr.ll_hqd != null && GameScr.ll_hqd.contains(me.mobFocus);
                if (mobInMap && me.mobFocus.mp > 0 && me.mobFocus.status != 1 && me.mobFocus.status != 0
                    && IsMapValid(me.mobFocus) && CanTrainOnMap(me.mobFocus))
                {
                    goto TargetBlock;
                }
                me.mobFocus = null;
                goto TargetBlock;
            }
        PickupBlock:
            if (!((ServerScr)(object)ServerScr.instance).vecServer.value)
            {
                me.itemFocus = null;
            }
            else
            {
                ((ServerScr)(object)ServerScr.instance).sort_newUI();
                if (me.itemFocus != null)
                {
                    ((ServerScr)(object)ServerScr.instance).UpdTouch_NewUI_Popup();
                    ((ServerScr)(object)ServerScr.instance).sort_newUI();
                }
            }
            if (me.itemFocus == null || GameScr.autoCombatOn)
            {
                target = GetMapById(0);
                if (target == null)
                {
                    if (me.mobFocus == null && boolSetting_juh.value)
                    {
                        if (me.flagDefaultRx && AutoFusionModule.instance != null && AutoFusionModule.instance.flagAutoFusion != null && AutoFusionModule.instance.flagAutoFusion.value && !me.isMoving)
                        {
                            goto AfterPickup;
                        }
                        if (GameScr.ll_hqd == null)
                        {
                            goto AfterPickup;
                        }
                        int mi = 0;
                        while (true)
                        {
                            if (mi >= GameScr.ll_hqd.Size())
                            {
                                goto AfterPickup;
                            }
                            Mob mm = (Mob)GameScr.ll_hqd.Get(mi);
                            if (mm != null && !mm.isMobMe)
                            {
                                break;
                            }
                            mi++;
                        }
                        if (mapChangeCounter % 10 == 0)
                        {
                            zoneChangeRequested = true;
                            Service.GetInstance().requestChangeMap();
                        }
                        mapChangeCounter++;
                    }
                AfterPickup:
                    if (!GameScr.autoCombatOn)
                    {
                        target = GetMapById(1);
                    }
                }
                else
                {
                    me.mobFocus = target;
                    mapChangeCounter = 0;
                }
            }
        TargetBlock:
            if (me.isResetMove || me.skillStateY) return;
            GameScr npcTask = GameScr.getNpcTask();
            if (npcTask == null || npcTask.isCharging()) return;
            if (me.hasStatusEff1 || me.hasStatusEff2 || me.holdEffID != 0) return;
            Skill best = TrainFarmOptimizer.PickBestTrainSkill(me);
            bool castOwnsRot = AutoCombatModule.instance != null && AutoCombatModule.instance.boolSetting_jrf != null && AutoCombatModule.instance.boolSetting_jrf.value;
            if (best != null && (best.template.isBuffToPlayer() || GameScr.autoCombatOn || !castOwnsRot || !TrainFarmOptimizer.IsSelectedAttackSkill(me.myskill)))
            {
                bool didSwitch = me.myskill != best;
                npcTask.UseSkill(best, true);
                if (didSwitch && !GameScr.autoCombatOn && AutoCombatModule.instance != null) AutoCombatModule.instance.NoteSkillSwitched(TimeUtils.GetCurrentTimeMillis());
            }
            if (!GameScr.autoCombatOn)
            {
                if (me.mobFocus != null)
                {
                    target = me.mobFocus;
                }
                if (target == null)
                {
                    TrainFarmOptimizer.StepAirHoverKeep(me);
                    return;
                }
                if (me.isActionLocked)
                {
                    return;
                }
                me.cDir = me.cx < target.x ? 1 : -1;
                if (Mob.arrMobTemplate == null || target.templateId < 0 || target.templateId >= Mob.arrMobTemplate.Length)
                {
                    return;
                }
                MobTemplate skInfo = target.GetSkill();
                if (skInfo == null)
                {
                    return;
                }
                {
                int standX, standY;
                TrainFarmOptimizer.ComputeStandPosition(this, me, target, out standX, out standY);
                if (!TrainFarmOptimizer.NeedsResync(target) && TrainFarmOptimizer.IsWithinAttackRange(me, target, me.myskill))
                {
                    TrainFarmOptimizer.StepAirHoverKeep(me);
                    return;
                }
                int range = skInfo.rangeMove;
                long now2 = TimeUtils.GetCurrentTimeMillis();
                if (TrainFarmOptimizer.IsNonTdltBackingOff(now2) || now2 - lastMoveTime < TrainFarmOptimizer.NonTdltMoveGateMs) return;
                lastMoveTime = now2;
                if (TrainFarmOptimizer.IsFlyingMob(target) || TrainFarmOptimizer.NeedsResync(target)) { TrainFarmOptimizer.StepBoundedToward(me, standX, standY, TrainFarmOptimizer.NonTdltMaxHopPx, TrainFarmOptimizer.IsFlyingMob(target)); return; }
                bool moved = false;
                int tries = 0;
            ZoneSearch:
                if (Math.Abs(standX - me.cx) > range || Math.Abs(standY - me.cy) > range)
                {
                    if (TileMap.mapTileWidth <= 0)
                    {
                        goto ZoneCheck;
                    }
                    if (targetRefs == null || targetRefs.Count == 0)
                    {
                        int start = GetCountInRange(me.cx, me.cy - 1);
                        int end = GetCountInRange(standX, standY - 1);
                        targetRefs = FindTargetsInZone(start, end);
                        if (targetRefs == null || targetRefs.Count == 0)
                        {
                            targetRefs = null;
                            TrainFarmOptimizer.StepBoundedToward(me, standX, standY, TrainFarmOptimizer.NonTdltMaxHopPx, false);
                            return;
                        }
                        int v = targetRefs[0].type;
                        me.cx = (v % TileMap.mapTileWidth) * TileMap.size + TileMap.size / 2;
                        me.cy = (v / TileMap.mapTileWidth + 1) * TileMap.size;
                        goto ZoneMoved;
                    }
                    Part last = targetRefs[targetRefs.Count - 1];
                    if (last.type == GetCountInRange(standX, standY - 1))
                    {
                        for (int s = 0; s < targetRefs.Count - 1; s++)
                        {
                            int cell = targetRefs[s].type;
                            if (me.cx == (cell % TileMap.mapTileWidth) * TileMap.size + TileMap.size / 2
                                && me.cy == (cell / TileMap.mapTileWidth + 1) * TileMap.size)
                            {
                                int nv = targetRefs[s + 1].type;
                                me.cx = (nv % TileMap.mapTileWidth) * TileMap.size + TileMap.size / 2;
                                me.cy = (nv / TileMap.mapTileWidth + 1) * TileMap.size;
                                goto ZoneMoved;
                            }
                        }
                    }
                    targetRefs = null;
                    goto ZoneCheck;
                }
            ZoneCheck:
                if (!moved)
                {
                    return;
                }
                goto ZoneDone;
            ZoneMoved:
                moved = true;
                tries++;
                if (tries > 3)
                {
                    goto ZoneDone;
                }
                goto ZoneSearch;
            ZoneDone:
                me.isSetPos = false;
                me.eProtect = null;
                if (me.currentMovePoint != null)
                {
                    me.currentMovePoint.removeAllElements();
                }
                Service.GetInstance().petInfo();
                return;
                }
            }
            if (me.mobFocus == null)
            {
                TrainFarmOptimizer.StepAirHoverKeep(me);
                return;
            }
            me.cDir = me.cx < me.mobFocus.x ? 1 : -1;
            if (!teleportToMobDuringAuto.value)
            {
                goto HandleAutoAnim;
            }
            if (!TrainFarmOptimizer.NeedsResync(me.mobFocus) && TrainFarmOptimizer.IsWithinAttackRange(me, me.mobFocus, me.myskill))
            {
                TrainFarmOptimizer.StepAirHoverKeep(me);
                goto HandleAutoAnim;
            }
            int blinkX, blinkY;
            TrainFarmOptimizer.ComputeStandPosition(this, me, me.mobFocus, out blinkX, out blinkY);
            SetRange(blinkX, blinkY);
            return;
        HandleAutoAnim:
            if (!showAnimDuringAuto.value)
            {
                return;
            }
            npcTask.onCancelChat();
            return;
        }
        else
        {
            goto ProgressDone;
        }
    }
    else
    {
        goto FilterMatched;
    }
    return;
    ZoneBlock:
    gobackState.tickCount++;
    if (Char.GetChar().meDead)
    {
        goto ReturnTownFromDead;
    }
    if (gobackState.tickCount % 20 != 0)
    {
        return;
    }
    DialogWindow.instance.Close();
    goto UseColdItemAction;
    UseColdItemAction:
    AutoController.instance.ActOnTarget(0x7E5);
    return;
    ReturnTownFromDead:
    Service.GetInstance().getQuayso();
    return;
    BuffCmd:
    GameCanvas.menu.menuSelectedItem = i;
    amuletTickCounter = 0;
    AutoController.instance.RunCommand(cmd);
    return;
    ItemFound:
    DialogWindow.instance.Close();
    conditionChecker.alwaysPass = true;
    if (me.meDead)
    {
        if (gobackState.kb_jsq.value)
        {
            goto ReturnTownFromDead;
        }
        return;
    }
    if (TileMap.mapID == 5)
    {
        npc = GameScr.GetFont((short)0x27);
        if (npc == null)
        {
            return;
        }
        me.npcFocus = npc;
        if (Math.Abs(npc.cx - me.cx) > 0x3C || Math.Abs(npc.cy - me.cy) > 0x3C)
        {
            goto SetRangeTail;
        }
        shopActionCounter++;
        if (shopActionCounter % 0xC != 0)
        {
            return;
        }
        if (me.xu < 37000000)
        {
            conditionChecker.alwaysPass = false;
            shopActionCounter = 0;
            return;
        }
        if (me.arrItemShop != null)
        {
            for (i = 0; i < me.arrItemShop.Length; i++)
            {
                if (me.arrItemShop[i] == null)
                {
                    continue;
                }
                for (j = 0; j < me.arrItemShop[i].Length; j++)
                {
                    Item shopItem = me.arrItemShop[i][j];
                    if (shopItem != null && shopItem.template != null && shopItem.template.id == 0x1C9)
                    {
                        Service.GetInstance().buyItem(0, 0x1C9, 0);
                        return;
                    }
                }
            }
        }
        if (GameCanvas.menu.showMenu && GameCanvas.menu.menuItems != null && GameCanvas.menu.menuItems.Size() > 0)
        {
            for (i = 0; i < GameCanvas.menu.menuItems.Size(); i++)
            {
                cmd = (Command)GameCanvas.menu.menuItems.Get(i);
                if (cmd == null || cmd.caption == null)
                {
                    continue;
                }
                string cap = cmd.caption.ToLower();
                if ((cap.Contains("cửa") && cap.Contains("hàng")) || cap.Contains("shop"))
                {
                    GameCanvas.menu.menuSelectedItem = i;
                    AutoController.instance.RunCommand(cmd);
                    return;
                }
            }
            goto ShopExhaust;
        }
        if (npc.template != null)
        {
            Service.GetInstance().requestMapSelect(npc.template.npcTemplateId);
        }
        return;
    }
    if (AutoMapEngine.instance != null)
    {
        AutoMapEngine.instance.goToMap(5);
    }
    return;
    ProgressDone:
    if (!progressTracker.isReady)
    {
        progressTracker.trainCount = progressTracker.itemQuantity;
    }
    DialogWindow.instance.Close();
    progressTracker.isReady = true;
    if (me.meDead)
    {
        if (gobackState.kb_jsq.value)
        {
            goto ReturnTownFromDead;
        }
        return;
    }
    if (TileMap.mapID == 5)
    {
        npc = GameScr.GetFont((short)0x27);
        if (npc == null)
        {
            return;
        }
        me.npcFocus = npc;
        if (Math.Abs(npc.cx - me.cx) > 0x3C || Math.Abs(npc.cy - me.cy) > 0x3C)
        {
            goto SetRangeTail;
        }
        shopActionCounter++;
        if (shopActionCounter % 0xC != 0)
        {
            return;
        }
        if (progressTracker.trainCount < 1)
        {
            progressTracker.isReady = false;
            shopActionCounter = 0;
            return;
        }
        if (me.arrItemShop != null)
        {
            for (i = 0; i < me.arrItemShop.Length; i++)
            {
                if (me.arrItemShop[i] == null)
                {
                    continue;
                }
                for (j = 0; j < me.arrItemShop[i].Length; j++)
                {
                    Item shopItem = me.arrItemShop[i][j];
                    if (shopItem != null && shopItem.template != null && shopItem.template.id == 0x209)
                    {
                        if (progressTracker.targetItemId == 0x209)
                        {
                            Service.GetInstance().buyItem(1, 0x209, 0);
                        }
                        else if (!AutoController.instance.IsTargetValid(0x209))
                        {
                            Service.GetInstance().buyItem(1, 0x209, 0);
                            return;
                        }
                        else
                        {
                            Service.GetInstance().buyItem(1, progressTracker.targetItemId, 0);
                        }
                        progressTracker.trainCount--;
                        return;
                    }
                }
            }
        }
        if (GameCanvas.menu.showMenu && GameCanvas.menu.menuItems != null && GameCanvas.menu.menuItems.Size() > 0)
        {
            for (i = 0; i < GameCanvas.menu.menuItems.Size(); i++)
            {
                cmd = (Command)GameCanvas.menu.menuItems.Get(i);
                if (cmd == null || cmd.caption == null)
                {
                    continue;
                }
                string cap = cmd.caption.ToLower();
                if ((cap.Contains("cửa") && cap.Contains("hàng")) || cap.Contains("shop"))
                {
                    GameCanvas.menu.menuSelectedItem = i;
                    AutoController.instance.RunCommand(cmd);
                    return;
                }
            }
            goto ShopExhaust;
        }
        if (npc.template != null)
        {
            Service.GetInstance().requestMapSelect(npc.template.npcTemplateId);
        }
        return;
    }
    if (AutoMapEngine.instance != null)
    {
        AutoMapEngine.instance.goToMap(5);
    }
    return;
    FilterMatched:
    itemFilter.sellingInProgress = true;
    if (me.meDead)
    {
        if (gobackState.kb_jsq.value)
        {
            goto ReturnTownFromDead;
        }
        return;
    }
    {
        if (TileMap.mapID == 0)
        {
            npc = GameScr.GetFont((short)7);
            if (npc == null)
            {
                return;
            }
            me.npcFocus = npc;
            if (Math.Abs(npc.cx - me.cx) > 0x3C || Math.Abs(npc.cy - me.cy) > 0x3C)
            {
                SetRange(npc.cx, npc.cy - 3);
                return;
            }
            shopActionCounter++;
            if (shopActionCounter % 0xC != 0)
            {
                return;
            }
            if (me.arrItemBag != null)
            {
                for (i = me.arrItemBag.Length - 1; i >= 0; i--)
                {
                    if (me.arrItemBag[i] != null && itemFilter.CheckItem(me.arrItemBag[i]))
                    {
                        Service.GetInstance().SendShortData(0, 1, (short)me.arrItemBag[i].indexUI);
                        Service.GetInstance().SendShortData(1, 1, (short)me.arrItemBag[i].indexUI);
                        return;
                    }
                }
            }
            itemFilter.sellingInProgress = false;
            shopActionCounter = 0;
            return;
        }
        if (AutoMapEngine.instance != null)
        {
            AutoMapEngine.instance.goToMap(0);
        }
        return;
    }
    SetRangeTail:
    SetRange(npc.cx, npc.cy - 3);
    return;
    ShopExhaust:
    AutoController.instance.closeAllPopups();
    return;
}
}


