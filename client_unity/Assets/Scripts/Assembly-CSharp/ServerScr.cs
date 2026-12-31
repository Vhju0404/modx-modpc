// AutoPickupSettings — MOD X - H TEAM (ModX_Game).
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


public class ServerScr : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static ServerScr instance; // 0x0
public static string storageKey; // 0x4
public static string dropTimerKey; // 0x8
public BoolHolder vecServer = new BoolHolder(); // 0x8
public BoolHolder cmdCheck = new BoolHolder(); // 0xC
public BoolHolder cmdGlobal = new BoolHolder(); // 0x10
public BoolHolder cmdVietNam = new BoolHolder(); // 0x14
public HashSet<int> includeIds = new HashSet<int>(); // 0x18
public HashSet<int> excludeIds = new HashSet<int>(); // 0x1C
public Dictionary<int, int> idCounts = new Dictionary<int, int>() { { 0xe1, 0 }, { 0xe2, 0 } }; // 0x20
public List<PickupLogEntry> entries = new List<PickupLogEntry>(); // 0x24
public TField list; // 0x28
public TField cmdChooseArea; // 0x2C
public TField oh_jja; // 0x30
public long lastOpenMenuTime; // 0x38
public long lastMoveTime; // 0x40
private int lastPickItemMapId = -1;
private int sameItemPickCount;
private int skipItemMapId = -1;
private long skipItemUntil;

// Methods

public bool IsItemSkipped(int itemMapId) {
    return itemMapId == skipItemMapId && TimeUtils.GetCurrentTimeMillis() < skipItemUntil;
}

// RVA: 0x407110 Offset: 0x405D10 VA: 0x10407110
public string BuildListText() {
    string result = "";
    if (idCounts.Count == 0) {
        return result;
    }
    for (int i = 0; i < idCounts.Count; i++)
    {
        if (i == 0)
        {
            result = FormatEntry(System.Linq.Enumerable.ElementAt(idCounts, i));
        }
        else
        {
            result = string.Concat(result, ",", FormatEntry(System.Linq.Enumerable.ElementAt(idCounts, i)));
        }
    }
    return result;
}

[CompilerGenerated]
// RVA: 0x408840 Offset: 0x407440 VA: 0x10408840
private void switchToMe() {
    if (idCounts.Count < 1 || Char.isLoadingMap) return;
    Char ch = Char.GetChar();
    if (ch == null || ch.meDead || ch.arrItemBag == null) return;
    long nowMs = TimeUtils.GetCurrentTimeMillis();
    AutoSkhLootFilter.Shared.Prune(ch.arrItemBag, nowMs);
    for (int i = ch.arrItemBag.Length - 1; i >= 0; i--) {
        Item item = ch.arrItemBag[i];
        int minStars;
        if (item == null || item.template == null || !idCounts.TryGetValue(item.template.id, out minStars)) continue;
        if (!AutoSkhLootFilter.CanSafeDropByRule(item, minStars)) continue;
        if (AutoSkhLootFilter.Shared.IsDropBlacklisted(item, i, nowMs)) continue;
        AutoSkhLootFilter.Shared.RecordDropAttempt(item, i, nowMs);
        sbyte slot = (sbyte)(item.indexUI >= 0 ? item.indexUI : i);
        Service.GetInstance().useItem(2, 1, slot, -1);
        return;
    }
}

// RVA: 0x406E90 Offset: 0x405A90 VA: 0x10406E90
public void LoadSettings(sbyte[] a) {
    try {
    includeIds.Clear();
    excludeIds.Clear();
    DataInputStream reader = new DataInputStream(a);
    int count = reader.ReadInt();
    for (int i = 0; i < count; i++) {
        includeIds.Add(reader.readShort());
    }
    count = reader.ReadInt();
    for (int i = 0; i < count; i++) {
        excludeIds.Add(reader.readShort());
    }
    ParseItemList(reader.ReadString());
    AutoSettingsPersistHelper.ReadPickupFlags(reader, this);
    list.SetText(string.Join(",", includeIds));
    cmdChooseArea.SetText(string.Join(",", excludeIds));
    oh_jja.SetText(BuildListText());
    } catch {
    }
}

// RVA: 0x406B40 Offset: 0x405740 VA: 0x10406B40
public string getAccountStorageKey() {
    Char ch = Char.GetChar();
    if (ch == null) {
        return storageKey;
    }
    return string.Concat(ch.GetIdText(), "_", storageKey);
}

// RVA: 0x406A40 Offset: 0x405640 VA: 0x10406A40
public void sort() {
    try {
        sbyte[] num2 = StorageUtil.ReadSBytes(getAccountStorageKey()) ?? StorageUtil.ReadSBytes(ServerScr.storageKey);
        if (num2 != null) LoadSettings(num2);
    } catch { }
}

// RVA: 0x4074E0 Offset: 0x4060E0 VA: 0x104074E0
public void sort_newUI() {
    Char me = Char.GetChar();
    if (me == null || GameScr.ll_hqa == null) {
        return;
    }
    int limit = int.MaxValue;
    if (!cmdGlobal.value) {
        limit = 0x32;
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    AutoDailyTaskModule daily = AutoDailyTaskModule.instance;
    bool protectDailyGold = daily != null && daily.flagEnabled != null && daily.flagEnabled.value
        && daily.currentQuest != null && daily.currentQuest.questType == 2 && !daily.currentQuest.isDone;
    if (me.itemFocus != null) {
        ItemMap target = me.itemFocus;
        bool stillPresent = GameScr.ll_hqa.contains(target);
        bool isSkipped = target.itemMapID == skipItemMapId && now < skipItemUntil;
        if (protectDailyGold && stillPresent && !isSkipped && target.template != null && target.template.type == 9
            && (target.playerId == -1 || target.playerId == me.cID)) {
            return;
        }
        bool validTarget = stillPresent && target.template != null
            && !excludeIds.Contains(target.template.id)
            && (target.playerId == -1 || target.playerId == me.cID || cmdCheck.value)
            && !isSkipped;
        if (!validTarget) {
            me.itemFocus = null;
        }
        else if (cmdGlobal.value) {
            return;
        }
        else if (Math.Abs(me.cx - target.xEnd) <= limit && Res.tan(me.cy - target.yEnd) <= limit) {
            return;
        }
        else {
            me.itemFocus = null;
        }
    }
    for (int i = 0; i < GameScr.ll_hqa.Size(); i++) {
        ItemMap item = (ItemMap)GameScr.ll_hqa.Get(i);
        if (item == null || item.template == null) {
            continue;
        }
        if (item.itemMapID == skipItemMapId && now < skipItemUntil) {
            continue;
        }
        bool ok = includeIds.Count == 0 || includeIds.Contains(item.template.id);
        if (!ok) {
            continue;
        }
        if (excludeIds.Contains(item.template.id)) {
            continue;
        }
        if (item.playerId != -1 && item.playerId != me.cID && !cmdCheck.value) {
            continue;
        }
        if (Res.tan(me.cx - item.xEnd) > limit) {
            continue;
        }
        if (Res.tan(me.cy - item.yEnd) > limit) {
            continue;
        }
        me.itemFocus = item;
        return;
    }
}

// RVA: 0x4087D0 Offset: 0x4073D0 VA: 0x104087D0
public void addPickupEntry(int a, int b) {
    entries.Add(new PickupLogEntry(a, b));
}

// RVA: 0x404CE0 Offset: 0x4038E0 VA: 0x10404CE0 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
        {
            SubmitIconButton btn = b as SubmitIconButton;
            if (btn == null)
            {
                return;
            }
            btn.setFocused(false);
            try
            {
                includeIds.Clear();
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
                        includeIds.Add(int.Parse(trimmed));
                    }
                }
                GameCanvas.ShowInfo(string.Concat("Danh Sách ItemID:\n", string.Join(",", includeIds)));
            }
            catch
            {
                includeIds.Clear();
                btn.SetText(string.Empty);
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Danh Sách ItemID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                }
            }
            return;
        }
        case 2:
        {
            SubmitIconButton btn = b as SubmitIconButton;
            if (btn == null)
            {
                return;
            }
            btn.setFocused(false);
            try
            {
                excludeIds.Clear();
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
                        excludeIds.Add(int.Parse(trimmed));
                    }
                }
                GameCanvas.ShowInfo(string.Concat("Danh Sách ItemID Loại Trừ:\n", string.Join(",", excludeIds)));
            }
            catch
            {
                excludeIds.Clear();
                btn.SetText(string.Empty);
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Danh Sách ItemID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                }
            }
            return;
        }
        case 3:
        {
            SubmitIconButton btn = b as SubmitIconButton;
            if (btn == null)
            {
                return;
            }
            btn.setFocused(false);
            try
            {
                ParseItemList(btn.text);
                GameCanvas.ShowInfo(string.Concat("Danh Sách ItemID Vứt:\n", BuildListText()));
            }
            catch
            {
                idCounts.Clear();
                btn.SetText(BuildListText());
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Danh Sách ItemID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                }
            }
            return;
        }
        case 4:
        {
            if (!cmdVietNam.value)
            {
                DelayTimerManager.instance.RemoveTimer(dropTimerKey);
                return;
            }
            DelayTimerManager.instance.ScheduleTimer(dropTimerKey, 1000f, switchToMe);
            return;
        }
        case 5:
        {
            AutoSettingsPersistHelper.CommitPickupInputs(this);
            StorageUtil.WriteSBytes(getAccountStorageKey(), SaveSettings());
            if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Auto Nhặt Cho Tài Khoản!", 0);
            return;
        }
        case 6:
        {
            AutoSettingsPersistHelper.CommitPickupInputs(this);
            StorageUtil.WriteSBytes(storageKey, SaveSettings());
            if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Auto Nhặt Cho Toàn Bộ!", 0);
            return;
        }
        case 7:
        {
            StorageUtil.SaveText(getAccountStorageKey());
            sbyte[] data = StorageUtil.ReadSBytes(storageKey);
            if (data == null)
            {
                return;
            }
            LoadSettings(data);
            UpdTouch_NewUI();
            return;
        }
        case 8:
        {
            List<UIWidget> list_arg = new List<UIWidget>();
            list_arg.Add(new ToggleOptionItem("Tự Động Nhặt", vecServer));
            list_arg.Add(new ToggleOptionItem("Nhặt Vật Phẩm Của Người Khác", cmdCheck));
            list_arg.Add(new ToggleOptionItem("Nhặt Toàn Map", cmdGlobal));
            list_arg.Add(new ToggleOptionItem("Tự Động Vứt Vật Phẩm", cmdVietNam, 4, this, null));
            list_arg.Add(new EditableValueItem("D/S ItemID Nhặt:", list));
            list_arg.Add(new EditableValueItem("D/S ItemID Loại Trừ:", cmdChooseArea));
            list_arg.Add(new EditableValueItem("D/S ItemID Vứt Bỏ:", oh_jja));
            list_arg.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 5));
            list_arg.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 6));
            list_arg.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 7));
            DialogWindow.instance.Show("Auto Nhặt", 275, 165, list_arg);
            return;
        }
        case 9:
        {
            if (entries.Count == 0)
            {
                GameScr.ds_hvx.HandleSystemMessage("Danh Sách Nhặt Trống!", 0);
                return;
            }
            MyVector vec = new MyVector();
            vec.Add(new Command("Tất Cả", this, 10, null));
            vec.Add(new Command("Lọc Theo Tên Và Thời Gian", this, 11, null));
            vec.Add(new Command("Lọc Theo Tên Và Số Lượng", this, 12, null));
            GameCanvas.menu.OpenMenu(vec, 0);
            return;
        }
        case 10:
        {
            List<UIWidget> list_arg = new List<UIWidget>();
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                list_arg.Add(new GjWrapperItem(entries[i]));
            }
            DialogWindow.instance.Show("Lịch Sử Nhặt", 230, 165, list_arg);
            return;
        }
        case 11:
        {
            List<UIWidget> list_arg = new List<UIWidget>();
            List<PickupLogEntry> sorted = System.Linq.Enumerable.ToList(System.Linq.Enumerable.ThenBy(System.Linq.Enumerable.OrderBy(entries, e => e.itemId), e => e.time));
            for (int i = sorted.Count - 1; i >= 0; i--)
            {
                list_arg.Add(new GjWrapperItem(sorted[i]));
            }
            DialogWindow.instance.Show("Lịch Sử Nhặt", 230, 165, list_arg);
            return;
        }
        case 12:
        {
            List<UIWidget> items = new List<UIWidget>();
            Dictionary<int, long> counts = new Dictionary<int, long>();
            foreach (PickupLogEntry entry in entries)
            {
                AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
                if (train.trainStartTime <= entry.timeMillis)
                {
                    if (counts.ContainsKey(entry.itemId))
                    {
                        counts[entry.itemId] += entry.quantity;
                    }
                    else
                    {
                        counts.Add(entry.itemId, (long)entry.quantity);
                    }
                }
            }
            long elapsed = TimeUtils.GetCurrentTimeMillis() - ((AutoTrainModule)(object)AutoTrainModule.instance).trainStartTime;
            foreach (KeyValuePair<int, long> kvp in counts)
            {
                items.Add(new ProgressStatItem(kvp.Key, kvp.Value, elapsed));
            }
            DialogWindow.instance.Show(string.Concat("Lịch Sử Nhặt (", TimeUtils.FormatDurationCompact(elapsed), ")"), 230, 165, items);
            return;
        }
        case 13:
        {
            if (ItemTemplateRegistry.templates == null || ItemTemplateRegistry.templates.h == null)
            {
                return;
            }
            List<ItemTemplate> templates = new List<ItemTemplate>();
            foreach (ItemTemplate t in ItemTemplateRegistry.templates.h.Values)
            {
                if (t != null)
                {
                    templates.Add(t);
                }
            }
            List<ItemTemplate> sorted = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderByDescending(templates, t => t.id));
            List<UIWidget> items = new List<UIWidget>();
            foreach (ItemTemplate t in sorted)
            {
                items.Add(new EgDetailPanel(t));
            }
            DialogWindow.instance.Show(string.Concat("Danh Sách Item (", sorted.Count.ToString(), ")"), 200, 175, items);
            return;
        }
        case 14:
        {
            GameScr npcTask = GameScr.getNpcTask();
            if (npcTask == null || npcTask.iOptionTemplates == null)
            {
                return;
            }
            List<ItemOptionTemplate> templates = new List<ItemOptionTemplate>();
            ItemOptionTemplate[] arr = npcTask.iOptionTemplates;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null)
                {
                    templates.Add(arr[i]);
                }
            }
            List<UIWidget> items = new List<UIWidget>();
            foreach (ItemOptionTemplate t in templates)
            {
                items.Add(new EfDetailPanel(t));
            }
            DialogWindow.instance.Show(string.Concat("Danh Sách Chỉ Số (", items.Count.ToString(), ")"), 200, 175, items);
            return;
        }
        default:
            return;
    }
}

// RVA: 0x4085A0 Offset: 0x4071A0 VA: 0x104085A0
public bool IsItemAllowed(int a) {
  if (a < 0x174) {
    return false;
  }
  return a < 0x17b;
}

// RVA: 0x4085C0 Offset: 0x4071C0 VA: 0x104085C0
public bool isOnFieldMap() {
    return TileMap.mapID >= 0x55 && TileMap.mapID < 0x5c;
}

// RVA: 0x408630 Offset: 0x407230 VA: 0x10408630
private void teleportCharTo(int a, int b) {
    Char me = Char.GetChar();
    if (me == null) {
        return;
    }
    Service svc = null;
  if (GameScr.autoCombatOn == false) {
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
  else {
    me.cx = a;
    me.cy = b;
    svc = Service.GetInstance();
  }
  svc.petInfo();
}


// RVA: 0x407430 Offset: 0x406030 VA: 0x10407430
public string FormatEntry(KeyValuePair<int, int> a) {
    if (a.Value != 0) {
        return string.Concat(a.Key.ToString(), "-", a.Value.ToString());
    }
    return a.Key.ToString();
}

// RVA: 0x406C00 Offset: 0x405800 VA: 0x10406C00
public sbyte[] SaveSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteInt(includeIds.Count);
    foreach (int id in includeIds) {
        writer.WriteShort((short)id);
    }
    writer.WriteInt(excludeIds.Count);
    foreach (int id in excludeIds) {
        writer.WriteShort((short)id);
    }
    writer.WriteString(BuildListText());
    AutoSettingsPersistHelper.AppendPickupFlags(writer, this);
    return writer.ToBytes();
}

// RVA: 0x407B20 Offset: 0x406720 VA: 0x10407B20
public void update() {
    try {
    Char me = Char.GetChar();
    if (me == null || me.meDead) {
        return;
    }
    MyVector vec = GameScr.ll_hqa;
    if (vec == null) {
        return;
    }
    for (int i = vec.Size() - 1; i >= 0; i--) {
        ItemMap item = (ItemMap)vec.Get(i);
        if (item == null || item.template == null) {
            continue;
        }
        if (item.template.id < 0x174 || item.template.id > 0x17a) {
            continue;
        }
        if (Res.tan(me.cx - item.x) < 0x3d && Res.tan(me.cy - item.y) < 0x3d) {
            if (TimeUtils.GetCurrentTimeMillis() - lastOpenMenuTime < 0x227) {
                return;
            }
            lastOpenMenuTime = mSystem.CurrentTimeMillis();
            Service svc = (Service)(object)Service.GetInstance();
                svc.openMenu(item.itemMapID);
            return;
        }
        if (!me.isActionLocked) {
            long now = TimeUtils.GetCurrentTimeMillis();
            if (now - lastMoveTime > 100) {
                lastMoveTime = mSystem.CurrentTimeMillis();
                if (AutoRecallSettings.instance == null || AutoRecallSettings.instance.kb_jhk == null || !AutoRecallSettings.instance.kb_jhk.value) {
                    teleportCharTo(item.x, item.y);
                }
                else if (AutoController.instance != null) {
                    AutoController ctrl = (AutoController)(object)AutoController.instance;
                        ctrl.ConvertCoordinates(item.x, item.y);
                }
            }
        }
        return;
    }
    } catch {
    }
}

// RVA: 0x407240 Offset: 0x405E40 VA: 0x10407240
public void ParseItemList(string a) {
    Dictionary<int, int> next = new Dictionary<int, int>();
    if (!string.IsNullOrWhiteSpace(a)) {
        string[] parts = a.Split(',');
        for (int i = 0; i < parts.Length; i++) {
            string part = parts[i].Trim();
            if (part.Length == 0) continue;
            if (!part.Contains("-")) {
                next[int.Parse(part)] = 0;
            } else {
                string[] sub = part.Split('-');
                if (sub.Length != 2) throw new FormatException();
                int itemId = int.Parse(sub[0].Trim());
                int count = int.Parse(sub[1].Trim());
                next[itemId] = count < 1 ? 0 : count;
            }
        }
    }
    idCounts.Clear();
    foreach (KeyValuePair<int, int> kv in next) idCounts[kv.Key] = kv.Value;
}

// RVA: 0x404750 Offset: 0x403350 VA: 0x10404750
public void updateKey() {
    AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
    if (!train.boolSetting_juf.value) {
        if (vecServer.value) {
            if (isOnFieldMap()) {
                update();
            }
            else {
                sort_newUI();
                UpdTouch_NewUI_Popup();
            }
        }
    }
}

// RVA: 0x4080F0 Offset: 0x406CF0 VA: 0x104080F0
public void paintChooseArea(ItemMap a) {
    Char me = Char.GetChar();
    if (a == null || me == null) {
        return;
    }
    if (AutoRecallSettings.instance == null || AutoRecallSettings.instance.kb_jhl == null || !AutoRecallSettings.instance.kb_jhl.value) {
        if (me.meDead) {
            AutoController ctrl = (AutoController)(object)AutoController.instance;
            if (ctrl == null || !ctrl.autoRevive) {
                return;
            }
            if (me.luongKhoa + me.luong < 1) {
                return;
            }
            Service svc = (Service)(object)Service.GetInstance();
            svc.leaveClan();
            me.meDead = false;
            me.status = 1;
            me.updateSkillFall();
        }
        paintNewSelectMenu(a);
    }
    else {
        me.setMountIsEnd();
        paintNewSelectMenu(a);
    }
}

// RVA: 0x4047F0 Offset: 0x4033F0 VA: 0x104047F0
static ServerScr() {
    instance = new ServerScr();
    storageKey = "auto_pick";
    dropTimerKey = "throw-item";
}

// RVA: 0x407F20 Offset: 0x406B20 VA: 0x10407F20
public void processPickupItem(ItemMap a) {
    if (a == null || a.template == null || !vecServer.value || !isOnFieldMap()) {
        return;
    }
    if (a.template.id < 0x174) {
        return;
    }
    if (a.template.id > 0x17a) {
        return;
    }
    Char me = Char.GetChar();
    if (me == null) {
        return;
    }
    if (me.meDead) {
        AutoController ctrl = (AutoController)(object)AutoController.instance;
        if (ctrl == null || !ctrl.autoRevive) {
            return;
        }
        if (me.luongKhoa + me.luong < 1) {
            return;
        }
        Service svc = (Service)(object)Service.GetInstance();
        svc.leaveClan();
        me.meDead = false;
        me.status = 1;
        me.updateSkillFall();
    }
    paintNewSelectMenu(a);
}

// RVA: 0x4082E0 Offset: 0x406EE0 VA: 0x104082E0
public void paintNewSelectMenu(ItemMap a) {
    Char me = Char.GetChar();
    if (a == null || me == null) {
        return;
    }
    try {
    bool close = Math.Abs(me.cx - a.x) < 0x3d && Math.Abs(me.cy - a.y) < 0x3d;
    if (!close && !me.isActionLocked) {
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - lastMoveTime > 100) {
            lastMoveTime = now;
            if (AutoRecallSettings.instance == null || AutoRecallSettings.instance.kb_jhk == null || !AutoRecallSettings.instance.kb_jhk.value) {
                teleportCharTo(a.x, a.y);
            }
            else if (AutoController.instance != null) {
                AutoController ctrl = (AutoController)(object)AutoController.instance;
                ctrl.ConvertCoordinates(a.x, a.y);
            }
        }
    }
    } catch {
        Service.GetInstance();
    }
    Service svc = (Service)(object)Service.GetInstance();
    svc.openMenu(a.itemMapID);
}

// RVA: 0x3FC7C0 Offset: 0x3FB3C0 VA: 0x103FC7C0
private bool isCapsuleItem(ItemMap a) {
    return a != null && a.template != null && a.template.id >= 0x174 && a.template.id < 0x17b;
}

// RVA: 0x4068C0 Offset: 0x4054C0 VA: 0x104068C0 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector vec = new MyVector();
    vec.Add(new Command("Chức Năng", this, 8, null));
    vec.Add(new Command("Danh Sách\nVật Phẩm", this, 0xd, null));
    vec.Add(new Command("Danh Sách\nChỉ Số", this, 0xe, null));
    vec.Add(new Command("Lịch Sử\nNhặt", this, 9, null));
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x407900 Offset: 0x406500 VA: 0x10407900
public void UpdTouch_NewUI_Popup() {
    Char me = Char.GetChar();
    if (me == null || me.meDead) {
        return;
    }
    ItemMap target = me.itemFocus;
    if (target == null) {
        return;
    }
    if (GameScr.ll_hqa == null || !GameScr.ll_hqa.contains(target)) {
        me.itemFocus = null;
        lastPickItemMapId = -1;
        sameItemPickCount = 0;
        return;
    }
    if (Math.Abs(me.cx - target.xEnd) < 0x33 && Math.Abs(me.cy - target.yEnd) < 0x33) {
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - lastOpenMenuTime < 0x227) {
            return;
        }
        lastOpenMenuTime = now;
        if (lastPickItemMapId == target.itemMapID) {
            sameItemPickCount++;
            if (sameItemPickCount > 5) {
                skipItemMapId = target.itemMapID;
                skipItemUntil = now + 5000L;
                me.itemFocus = null;
                lastPickItemMapId = -1;
                sameItemPickCount = 0;
                return;
            }
        }
        else {
            lastPickItemMapId = target.itemMapID;
            sameItemPickCount = 1;
        }
        Service svc = (Service)(object)Service.GetInstance();
        svc.openMenu(target.itemMapID);
        return;
    }
    if (!me.isActionLocked) {
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - lastMoveTime > 100) {
            lastMoveTime = mSystem.CurrentTimeMillis();
            teleportCharTo(target.xEnd, target.yEnd);
            return;
        }
    }
}

// RVA: 0x4048B0 Offset: 0x4034B0 VA: 0x104048B0
public ServerScr() {
    SubmitIconButton btn1 = new SubmitIconButton(this, 1);
    btn1.hintText = "mỗi ItemID cách nhau bằng dấu ','";
    btn1.width = 0xa0;
    btn1.height = mScreen.ITEM_HEIGHT + 2;
    btn1.inputType = TField.TYPE_ANY;
    btn1.maxLength = 500;
    list = btn1.SetText(string.Join(",", includeIds));
    SubmitIconButton btn2 = new SubmitIconButton(this, 2);
    btn2.hintText = "mỗi ItemID cách nhau bằng dấu ','";
    btn2.width = 0xa0;
    btn2.height = mScreen.ITEM_HEIGHT + 2;
    btn2.inputType = TField.TYPE_ANY;
    btn2.maxLength = 500;
    cmdChooseArea = btn2.SetText(string.Join(",", excludeIds));
    SubmitIconButton btn3 = new SubmitIconButton(this, 3);
    btn3.hintText = "mỗi ItemID cách nhau bằng dấu ','";
    btn3.width = 0xa0;
    btn3.height = mScreen.ITEM_HEIGHT + 2;
    btn3.inputType = TField.TYPE_ANY;
    btn3.maxLength = 500;
    oh_jja = btn3.SetText(BuildListText());
}
}


