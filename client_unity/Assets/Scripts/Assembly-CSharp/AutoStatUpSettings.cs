// AutoStatUpSettings — MOD X - H TEAM (Unity Mono Client).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AutoStatUpSettings : ModuleBase, ICommandHandler, ITextListener
{
// Fields
public static AutoStatUpSettings instance;
public static string storageKey;
public static string globalStorageKey;
public static string legacyGlobalStorageKey;
public static string[] statPromptLabels;
public Coroutine[] coroutines;
public StringHolder statListHolder;
public List<StatAllocationEntry> allocations;
public BoolHolder autoStatUpEnabled;
public TField statListInput;
private int pendingStatIdx = -1;
private int pendingPrevStat;
private long pendingPrevTn;
private long pendingSentMs;

// Methods

public string buildStatText() {
    if (allocations.Count < 1)
    {
        return string.Empty;
    }
    string result = allocations[0].text;
    for (int i = 1; i < allocations.Count; i++)
    {
        result = result + "-" + allocations[i].text;
    }
    return result;
}

public sbyte[] SaveSettings() {
    return StatUpMathHelper.SerializeSettings(autoStatUpEnabled.value, allocations);
}

public void ParseStatList(string rawList) {
    if (!StatUpMathHelper.ParseStatListEntries(rawList, allocations))
    {
        throw new FormatException("Invalid stat list");
    }
    statListHolder.value = buildStatText();
}

public int GetCurrentStatValue(Char me, int statIndex) {
    if (me == null) return 0;
    switch (statIndex)
    {
        case 0: return me.statPoint2;
        case 1: return me.statPoint3;
        case 2: return me.statPoint1;
        case 3: return me.statPoint4;
        case 4: return me.statPoint5;
        default: return 0;
    }
}

public int CalcAvailablePoints(int statIndex) {
    Char me = Char.GetChar();
    if (me == null) return 0;
    return StatUpMathHelper.CalcAvailableBatch(
        statIndex,
        me.expPercent,
        GetCurrentStatValue(me, statIndex),
        me.expForOneAdd,
        Panel.longArray_meq);
}

public int calcAvailableHpPoints() { return CalcAvailablePoints(0); }
public int calcAvailableMpPoints() { return CalcAvailablePoints(1); }
public int calcAvailableDamagePoints() { return CalcAvailablePoints(2); }
public int calcAvailableDefensePoints() { return CalcAvailablePoints(3); }
public int calcAvailableCritPoints() { return CalcAvailablePoints(4); }

public string GetTargetButtonCaption(int statIndex) {
    if (statIndex >= 0 && statIndex < coroutines.Length && coroutines[statIndex] != null)
    {
        return "Dừng Cộng";
    }
    return "Cộng\nTới Mức";
}

public void AddAllocation(int statIndex, int targetValue) {
    Char me = Char.GetChar();
    if (me == null || statIndex < 0 || statIndex >= coroutines.Length || Main.main == null)
    {
        return;
    }
    int cur = GetCurrentStatValue(me, statIndex);
    if (targetValue <= cur)
    {
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage(
                string.Concat(StatUpMathHelper.GetStatDisplayName(statIndex), " Đã Đạt Mức ", targetValue.ToString("N0"), "!"), 0);
        }
        return;
    }
    if (coroutines[statIndex] != null)
    {
        Main.main.StopCoroutine(coroutines[statIndex]);
        coroutines[statIndex] = null;
    }
    if (GameScr.ds_hvx != null)
    {
        GameScr.ds_hvx.HandleSystemMessage(
            string.Concat("Đang Cộng ", StatUpMathHelper.GetStatDisplayName(statIndex), " Tới ", targetValue.ToString("N0"), "..."), 0);
    }
    coroutines[statIndex] = Main.main.StartCoroutine(UpgradeRoutine(statIndex, targetValue));
}

public void SyncAutoTimer() {
    if (!autoStatUpEnabled.value)
    {
        DelayTimerManager.instance.RemoveTimer(AutoStatUpSettings.storageKey);
        pendingStatIdx = -1;
        return;
    }
    if (allocations.Count < 1)
    {
        autoStatUpEnabled.value = false;
        DelayTimerManager.instance.RemoveTimer(AutoStatUpSettings.storageKey);
        pendingStatIdx = -1;
        return;
    }
    pendingStatIdx = -1;
    DelayTimerManager.instance.ScheduleTimer(AutoStatUpSettings.storageKey, 120f, new Action(allocateStats));
}

private void CommitStatInputForSave() {
    if (statListInput == null)
    {
        return;
    }
    List<StatAllocationEntry> parsed = new List<StatAllocationEntry>();
    if (StatUpMathHelper.ParseStatListEntries(statListInput.text, parsed))
    {
        allocations.Clear();
        allocations.AddRange(parsed);
        statListHolder.value = buildStatText();
    }
}

public void perform(int actionId, object payload) {
    switch (actionId)
    {
        case 1:
        {
            int index;
            if (!StatUpMathHelper.TryExtractStatIndex(payload, out index)) break;
            if (index >= coroutines.Length) break;
            if (coroutines[index] == null)
            {
                AutoController controller = AutoController.instance;
                if (controller == null || controller.bh_jon == null) break;
                ChatTextField chatBox = controller.bh_jon;
                chatBox.strChat = AutoStatUpSettings.statPromptLabels[0];
                chatBox.tfChat.hintText = StatUpMathHelper.GetPromptHint(index);
                chatBox.tfChat.keyPressedAny(TField.TYPE_NUMERIC);
                chatBox.left.caption = mResources.OK;
                chatBox.right.caption = mResources.CLOSE;
                chatBox.object_gbg = index;
                chatBox.startChat2(this, string.Empty);
            }
            else
            {
                if (Main.main != null)
                {
                    Main.main.StopCoroutine(coroutines[index]);
                }
                coroutines[index] = null;
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Đã Dừng Cộng " + StatUpMathHelper.GetStatDisplayName(index) + "!", 0);
                }
            }
            break;
        }
        case 2:
            if (autoStatUpEnabled.value && allocations.Count < 1)
            {
                CommitStatInputForSave();
            }
            if (autoStatUpEnabled.value && allocations.Count < 1)
            {
                autoStatUpEnabled.value = false;
                DelayTimerManager.instance.RemoveTimer(AutoStatUpSettings.storageKey);
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Danh Sách Chỉ Số Cần Cộng Đang Trống!", 0);
                }
                return;
            }
            SyncAutoTimer();
            return;
        case 3:
            try
            {
                SubmitIconButton field = payload as SubmitIconButton;
                if (field == null) break;
                field.setFocused(false);
                ParseStatList(field.text);
                GameCanvas.ShowInfo("Chỉ Số Auto:\n" + buildStatText());
                break;
            }
            catch
            {
                allocations.Clear();
                statListHolder.value = string.Empty;
                statListInput.SetText(string.Empty);
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                }
            }
            break;
        case 4:
            CommitStatInputForSave();
            StorageUtil.WriteSBytes(BuildStatListText(), SaveSettings());
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Auto Cộng Chỉ Số Cho Tài Khoản!", 0);
            }
            break;
        case 5:
            CommitStatInputForSave();
            StorageUtil.WriteSBytes(AutoStatUpSettings.globalStorageKey, SaveSettings());
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage("Đã Lưu Auto Cộng Chỉ Số Cho Toàn Bộ!", 0);
            }
            break;
        case 6:
        {
            StorageUtil.SaveText(BuildStatListText());
            sbyte[] data = StorageUtil.ReadSBytes(AutoStatUpSettings.globalStorageKey);
            if (data == null)
            {
                data = StorageUtil.ReadSBytes(AutoStatUpSettings.legacyGlobalStorageKey);
            }
            if (data != null)
            {
                LoadSettings(data);
                UpdTouch_NewUI();
            }
            break;
        }
    }
}

public AutoStatUpSettings() {
    coroutines = new Coroutine[5];
    statListHolder = new StringHolder("20sd-200hp-120mp-500sd-1def");
    allocations = new List<StatAllocationEntry>();
    autoStatUpEnabled = new BoolHolder();
    SubmitIconButton btn = new SubmitIconButton(this, 3);
    btn.hintText = "chỉ số";
    btn.width = 0xa0;
    btn.height = mScreen.ITEM_HEIGHT + 2;
    btn.inputType = TField.TYPE_ANY;
    btn.maxLength = 500;
    statListInput = btn.SetText(statListHolder.value);
    ParseStatList(statListHolder.value);
}

public void stopAutoCrackBall() {
}

public void onChatFromMe(string text, string to) {
    ChatTextField chatBox = AutoController.instance != null ? AutoController.instance.bh_jon : null;
    if (chatBox == null || chatBox.tfChat == null)
    {
        return;
    }
    string raw = !string.IsNullOrWhiteSpace(text) ? text.Trim() : (chatBox.tfChat.text != null ? chatBox.tfChat.text.Trim() : string.Empty);
    if (raw.Length == 0)
    {
        chatBox.isShow = false;
        return;
    }
    if (!string.Equals(chatBox.strChat, AutoStatUpSettings.statPromptLabels[0]))
    {
        chatBox.isShow = false;
        return;
    }
    try
    {
        int typeIndex;
        if (!StatUpMathHelper.TryExtractStatIndex(chatBox.object_gbg, out typeIndex))
        {
            chatBox.isShow = false;
            return;
        }
        int value = int.Parse(raw);
        if (value <= 0 || ((typeIndex == 0 || typeIndex == 1) && (value % 20) != 0))
        {
            if (GameScr.ds_hvx != null)
            {
                string err = (typeIndex == 0 || typeIndex == 1)
                    ? "HP/KI Gốc Phải Lớn Hơn 0 Và Chia Hết Cho 20!"
                    : "Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!";
                GameScr.ds_hvx.HandleSystemMessage(err, 0);
            }
            return;
        }
        chatBox.isShow = false;
        AddAllocation(typeIndex, value);
    }
    catch
    {
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage("Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
        }
    }
}

public void Close() {
    pendingStatIdx = -1;
    for (int i = 0; i < coroutines.Length; i++)
    {
        if (coroutines[i] != null)
        {
            if (Main.main != null)
            {
                Main.main.StopCoroutine(coroutines[i]);
            }
            coroutines[i] = null;
        }
    }
}

[CompilerGenerated]
private void allocateStats() {
    if (allocations.Count < 1)
    {
        autoStatUpEnabled.value = false;
        DelayTimerManager.instance.RemoveTimer(AutoStatUpSettings.storageKey);
        return;
    }
    Char me = Char.GetChar();
    Service service = Service.GetInstance();
    if (me == null || service == null)
    {
        return;
    }
    long nowMs = TimeUtils.GetCurrentTimeMillis();
    if (pendingStatIdx >= 0)
    {
        int curPending = GetCurrentStatValue(me, pendingStatIdx);
        if (curPending == pendingPrevStat && me.expPercent == pendingPrevTn && nowMs - pendingSentMs < 1200L)
        {
            return;
        }
        pendingStatIdx = -1;
    }
    for (int i = 0; i < allocations.Count; i++)
    {
        StatAllocationEntry entry = allocations[i];
        int statIdx = entry.amount;
        int targetVal = entry.statType;
        if (statIdx < 0 || statIdx > 4)
        {
            continue;
        }
        int curVal = GetCurrentStatValue(me, statIdx);
        if (targetVal <= curVal)
        {
            continue;
        }
        int avail = CalcAvailablePoints(statIdx);
        int step = StatUpMathHelper.PickPotentialStep(statIdx, curVal, targetVal, avail);
        if (step < 1)
        {
            return;
        }
        pendingStatIdx = statIdx;
        pendingPrevStat = curVal;
        pendingPrevTn = me.expPercent;
        pendingSentMs = nowMs;
        service.sendUpPotential(statIdx, step);
        return;
    }
}

static AutoStatUpSettings() {
    instance = new AutoStatUpSettings();
    storageKey = "up-point";
    globalStorageKey = "auto_stat_up";
    legacyGlobalStorageKey = "auto_skill";
    statPromptLabels = new string[] { "Nhập Chỉ Số", "chỉ số" };
}

public override void UpdTouch_NewUI() {
    List<UIWidget> items = new List<UIWidget>();
    items.Add(new ToggleOptionItem("Trạng Thái", autoStatUpEnabled, 2, this, null));
    items.Add(new EditableValueItem("Chỉ Số:", statListInput));
    items.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 4));
    items.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 5));
    items.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 6));
    DialogWindow.instance.Show("Auto Cộng Chỉ Số", 220, 165, items);
}

public void LoadSettings(sbyte[] data) {
    try {
        bool hasEnabledFlag;
        bool loadedEnabled;
        if (!StatUpMathHelper.DeserializeSettings(data, allocations, out hasEnabledFlag, out loadedEnabled))
        {
            return;
        }
        statListHolder.value = buildStatText();
        if (statListInput != null)
        {
            statListInput.SetText(statListHolder.value);
        }
        if (hasEnabledFlag)
        {
            autoStatUpEnabled.value = loadedEnabled;
        }
        SyncAutoTimer();
    } catch { }
}

public string BuildStatListText() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return AutoStatUpSettings.globalStorageKey;
    }
    return me.GetIdText() + "_" + AutoStatUpSettings.globalStorageKey;
}

private string BuildLegacyAccountKey() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return AutoStatUpSettings.legacyGlobalStorageKey;
    }
    return me.GetIdText() + "_" + AutoStatUpSettings.legacyGlobalStorageKey;
}

public void reloadSavedSettings() {
    try {
        sbyte[] savedData = StorageUtil.ReadSBytes(BuildStatListText());
        if (savedData == null) {
            savedData = StorageUtil.ReadSBytes(AutoStatUpSettings.globalStorageKey);
        }
        if (savedData == null) {
            savedData = StorageUtil.ReadSBytes(BuildLegacyAccountKey());
        }
        if (savedData == null) {
            savedData = StorageUtil.ReadSBytes(AutoStatUpSettings.legacyGlobalStorageKey);
        }
        if (savedData == null) {
            return;
        }
        LoadSettings(savedData);
    } catch { }
}

private IEnumerator UpgradeRoutine(int statIndex, int targetValue) {
    StatUpCoroutineIterator iterator = new StatUpCoroutineIterator(0);
    iterator.owner = this;
    iterator.statIndex = statIndex;
    iterator.targetValue = targetValue;
    return iterator;
}
}
