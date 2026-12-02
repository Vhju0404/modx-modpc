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
public static string[] statPromptLabels;
public Coroutine[] coroutines;
public StringHolder statListHolder;
public List<StatAllocationEntry> allocations;
public BoolHolder autoStatUpEnabled;
public TField statListInput;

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
    DataOutputStream writer = new DataOutputStream();
    foreach (StatAllocationEntry entry in allocations)
    {
        writer.WriteInt(entry.amount);
        writer.WriteInt3(entry.statType);
    }
    return writer.ToBytes();
}

public void ParseStatList(string rawList) {
    allocations.Clear();
    if (string.IsNullOrEmpty(rawList))
    {
        statListHolder.value = string.Empty;
        return;
    }
    string[] parts = rawList.Split('-');
    for (int i = 0; i < parts.Length; i++)
    {
        string part = parts[i];
        if (part.EndsWith("hp"))
        {
            allocations.Add(new StatAllocationEntry(0, int.Parse(part.Substring(0, part.Length - 2))));
        }
        else if (part.EndsWith("mp"))
        {
            allocations.Add(new StatAllocationEntry(1, int.Parse(part.Substring(0, part.Length - 2))));
        }
        else if (part.EndsWith("sd"))
        {
            allocations.Add(new StatAllocationEntry(2, int.Parse(part.Substring(0, part.Length - 2))));
        }
        else if (part.EndsWith("def"))
        {
            allocations.Add(new StatAllocationEntry(3, int.Parse(part.Substring(0, part.Length - 3))));
        }
    }
    statListHolder.value = buildStatText();
}

public int calcAvailableDamagePoints() {
    Char me = Char.GetChar();
    if (me == null) return 0;
    long value = me.expPercent;
    int stat = me.statPoint1;
    long limit1 = (long)(stat * 2 + 9) * 10 / 2 * me.expForOneAdd;
    long limit2 = (long)(stat * 2 + 99) * 100 / 2 * me.expForOneAdd;
    int highValue = (int)(value >> 32);
    int highStat = stat >> 31;
    int highLimit2 = (int)(limit2 >> 32);
    if (highValue < highStat || (highValue <= highStat && (uint)value <= (uint)stat))
    {
        if (value < limit1)
        {
            if (highLimit2 < highValue)
            {
                return 100;
            }
            if (highLimit2 <= highValue && (uint)limit2 <= (uint)value)
            {
                return 100;
            }
            return 0;
        }
    }
    else if (value < limit1)
    {
        return 1;
    }
    if (value < limit2)
    {
        return 10;
    }
    return 100;
}

public void AddAllocation(int statIndex, int targetValue) {
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    if (statIndex == 0)
    {
        if (targetValue <= me.statPoint2)
        {
            return;
        }
    }
    else if (statIndex == 1)
    {
        if (targetValue <= me.statPoint3)
        {
            return;
        }
    }
    else if (statIndex == 2)
    {
        if (targetValue <= me.statPoint1)
        {
            return;
        }
    }
    else if (statIndex == 3)
    {
        if (targetValue <= me.statPoint4)
        {
            return;
        }
    }
    else if (statIndex == 4)
    {
        if (targetValue <= me.statPoint5)
        {
            return;
        }
        Service service = Service.GetInstance();
        if (service != null)
        {
            service.sendUpPotential(4, targetValue - me.statPoint5);
        }
        return;
    }
    if (statIndex < 0 || statIndex >= coroutines.Length || Main.main == null)
    {
        return;
    }
    if (coroutines[statIndex] != null)
    {
        Main.main.StopCoroutine(coroutines[statIndex]);
        coroutines[statIndex] = null;
    }
    coroutines[statIndex] = Main.main.StartCoroutine(UpgradeRoutine(statIndex, targetValue));
}

public void perform(int actionId, object payload) {
    switch (actionId)
    {
        case 1:
            if (payload == null) break;
            uint index = (uint)payload;
            if (index >= coroutines.Length) break;
            if (coroutines[index] == null)
            {
                AutoController controller = AutoController.instance;
                string titleText = AutoStatUpSettings.statPromptLabels[0];
                string hintText = AutoStatUpSettings.statPromptLabels[1];
                int numericType = TField.TYPE_NUMERIC;
                ChatTextField chatBox = controller.bh_jon;
                chatBox.strChat = titleText;
                chatBox.tfChat.hintText = hintText;
                chatBox.tfChat.keyPressedAny(numericType);
                chatBox.left.caption = mResources.OK;
                chatBox.right.caption = mResources.CLOSE;
                chatBox.object_gbg = payload;
                chatBox.startChat2(this, string.Empty);
            }
            else
            {
                if (Main.main != null)
                {
                    Main.main.StopCoroutine(coroutines[index]);
                }
                coroutines[index] = null;
            }
            break;
        case 2:
            if (!autoStatUpEnabled.value)
            {
                DelayTimerManager.instance.RemoveTimer(AutoStatUpSettings.storageKey);
                return;
            }
            if (allocations.Count < 1)
            {
                autoStatUpEnabled.value = false;
                GameScr.ds_hvx.HandleSystemMessage("Danh Sách Chỉ Số Cần Cộng Đang Trống!", 0);
                return;
            }
            DelayTimerManager.instance.ScheduleTimer(AutoStatUpSettings.storageKey, 100f, new Action(allocateStats));
            return;
        case 3:
            try
            {
                SubmitIconButton field = (SubmitIconButton)payload;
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
                GameScr.ds_hvx.HandleSystemMessage("Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
            }
            break;
        case 4:
            StorageUtil.WriteSBytes(BuildStatListText(), SaveSettings());
            break;
        case 5:
            StorageUtil.WriteSBytes(AutoStatUpSettings.globalStorageKey, SaveSettings());
            break;
        case 6:
            StorageUtil.SaveText(BuildStatListText());
            sbyte[] data = StorageUtil.ReadSBytes(AutoStatUpSettings.globalStorageKey);
            if (data != null)
            {
                LoadSettings(data);
                UpdTouch_NewUI();
            }
            break;
    }
}

public int calcAvailableMpPoints() {
    Char me = Char.GetChar();
    if (me == null) return 0;
    long value = me.expPercent;
    int stat = me.statPoint3;
    long limit1 = (long)(stat * 2 + 0x884) * 10 / 2;
    long limit2 = (long)(stat * 2 + 0xF8C) * 100 / 2;
    int highValue = (int)(value >> 32);
    int highStat = stat >> 31;
    int highLimit2 = (int)(limit2 >> 32);
    if (highValue < highStat || (highValue <= highStat && (uint)value <= (uint)stat))
    {
        if (value < limit1)
        {
            if (highLimit2 < highValue)
            {
                return 100;
            }
            if (highLimit2 <= highValue && (uint)limit2 <= (uint)value)
            {
                return 100;
            }
            return 0;
        }
    }
    else if (value < limit1)
    {
        return 1;
    }
    if (value < limit2)
    {
        return 10;
    }
    return 100;
}

public AutoStatUpSettings() {
    coroutines = new Coroutine[4];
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
    ChatTextField chatBox = AutoController.instance.bh_jon;
    TField field = chatBox.tfChat;
    if (field.text == null || field.text.Equals(string.Empty))
    {
        chatBox.isShow = false;
        return;
    }
    if (text.Equals(string.Empty))
    {
        chatBox.isShow = false;
        return;
    }
    if (!chatBox.strChat.Equals(AutoStatUpSettings.statPromptLabels[0]))
    {
        chatBox.isShow = false;
        return;
    }
    try
    {
        int typeIndex = (int)(uint)chatBox.object_gbg;
        int value = int.Parse(field.text);
        if (value < 0 || ((typeIndex == 0 || typeIndex == 1) && value != (value / 20) * 20))
        {
            GameScr.ds_hvx.HandleSystemMessage("Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
            return;
        }
        AddAllocation(typeIndex, value);
        AutoController.instance.bh_jon.isShow = false;
    }
    catch
    {
        GameScr.ds_hvx.HandleSystemMessage("Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
    }
}

public int calcAvailableDefensePoints() {
    Char me = Char.GetChar();
    if (me == null) return 0;
    long value = me.expPercent;
    int stat = me.statPoint4;
    long limit1 = (long)(stat * 2 + 0x13) * 10 / 2 * 100000;
    long limit2 = (long)(stat * 2 + 0x6D) * 100 / 2 * 100000;
    int highValue = (int)(value >> 32);
    int highStat = stat >> 31;
    int highLimit2 = (int)(limit2 >> 32);
    if (highValue < highStat || (highValue <= highStat && (uint)value <= (uint)stat))
    {
        if (value < limit1)
        {
            if (highLimit2 < highValue)
            {
                return 100;
            }
            if (highLimit2 <= highValue && (uint)limit2 <= (uint)value)
            {
                return 100;
            }
            return 0;
        }
    }
    else if (value < limit1)
    {
        return 1;
    }
    if (value < limit2)
    {
        return 10;
    }
    return 100;
}

public void Close() {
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
        return;
    }
    Char me = Char.GetChar();
    Service service = Service.GetInstance();
    if (me == null || service == null)
    {
        return;
    }
    foreach (StatAllocationEntry entry in allocations)
    {
        if (entry.amount == 0)
        {
            if (entry.statType <= me.statPoint2)
            {
                continue;
            }
            int available = calcAvailableHpPoints();
            if (available < 1)
            {
                return;
            }
            int points = (entry.statType - me.statPoint2) / 20;
            if (available < points)
            {
                points = available;
            }
            service.sendUpPotential(0, points);
            return;
        }
        else if (entry.amount == 1)
        {
            if (me.statPoint3 < entry.statType)
            {
                int available = calcAvailableMpPoints();
                if (available < 1)
                {
                    return;
                }
                int points = (entry.statType - me.statPoint3) / 20;
                if (available < points)
                {
                    points = available;
                }
                service.sendUpPotential(1, points);
                return;
            }
        }
        else if (entry.amount == 2)
        {
            if (me.statPoint1 < entry.statType)
            {
                int available = calcAvailableDamagePoints();
                if (available < 1)
                {
                    return;
                }
                int points = entry.statType - me.statPoint1;
                if (available < points)
                {
                    points = available;
                }
                service.sendUpPotential(2, points);
                return;
            }
        }
        else if (entry.amount == 3)
        {
            if (me.statPoint4 < entry.statType)
            {
                int available = calcAvailableDefensePoints();
                if (available < 1)
                {
                    return;
                }
                int points = entry.statType - me.statPoint4;
                if (available < points)
                {
                    points = available;
                }
                service.sendUpPotential(3, points);
                return;
            }
        }
    }
}

static AutoStatUpSettings() {
    instance = new AutoStatUpSettings();
    storageKey = "up-point";
    globalStorageKey = "auto_skill";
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

public int calcAvailableHpPoints() {
    Char me = Char.GetChar();
    if (me == null) return 0;
    long value = me.expPercent;
    int stat = me.statPoint2;
    long limit1 = (long)(stat * 2 + 0x884) * 10 / 2;
    long limit2 = (long)(stat * 2 + 0xF8C) * 100 / 2;
    int highValue = (int)(value >> 32);
    int highStat = stat >> 31;
    int highLimit2 = (int)(limit2 >> 32);
    if (highValue < highStat || (highValue <= highStat && (uint)value <= (uint)stat))
    {
        if (value < limit1)
        {
            if (highLimit2 < highValue)
            {
                return 100;
            }
            if (highLimit2 <= highValue && (uint)limit2 <= (uint)value)
            {
                return 100;
            }
            return 0;
        }
    }
    else if (value < limit1)
    {
        return 1;
    }
    if (value < limit2)
    {
        return 10;
    }
    return 100;
}

public void LoadSettings(sbyte[] data) {
    try {
        allocations.Clear();
        DataInputStream reader = new DataInputStream(data);
        while (true)
        {
            int remaining = reader.readInt();
            if (remaining < 1)
            {
                break;
            }
            sbyte typeCode = reader.ReadSByte();
            int value = reader.read();
            allocations.Add(new StatAllocationEntry((int)typeCode, value));
        }
        statListHolder.value = buildStatText();
        statListInput.SetText(statListHolder.value);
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

public void reloadSavedSettings() {
    try {
        string accountKey = BuildStatListText();
        sbyte[] savedData = StorageUtil.ReadSBytes(accountKey);
        if (savedData == null) {
            savedData = StorageUtil.ReadSBytes(AutoStatUpSettings.globalStorageKey);
            if (savedData == null) {
                return;
            }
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
