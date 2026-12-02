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


public class AutoItemModule : ModuleBase, ICommandHandler, ITextListener // TypeDefIndex
{
// Fields
public static AutoItemModule instance = new AutoItemModule(); // 0x0
public static string moduleName = "use-item-"; // 0x4
public static string settingsKey = "auto_item"; // 0x8
public static string statusTextKey = "auto_equip_item"; // 0xC
public static string[] nameListA = new string[] { "Nhập Delay", "mili giây (tối thiểu 100ms)" }; // 0x10
public static string[] nameListB = new string[] { "Nhập Số Lượng", "số lượng" }; // 0x14
public static string[] nameListC = new string[] { "Thay Đổi Chỉ Số", "chỉ số" }; // 0x18
public static string[] nameListD = new string[] { "Nhập Số Lượng Mua", "số lượng" }; // 0x1C
public static int[] defaultBuffItemIds = new int[] { 381, 1150, 384, 1153, 382, 1152, 383, 1151, 1517, 1518, 663, 664, 665, 666, 667, 880, 881, 882, 385, 1154, 211, 212, 521, 1628 }; // 0x20
public HashSet<int> selectedItemIds; // 0x8
public HashSet<int> excludedItemIds; // 0xC
public HashSet<string>[] itemNameSets; // 0x10
public bool isRunning; // 0x14
public TField statusRow; // 0x18

// Methods

// RVA: 0x3EF960 Offset: 0x3EE560 VA: 0x103EF960
public AutoItemModule() {
    selectedItemIds = new HashSet<int>();
    selectedItemIds.Add(0x299);
    selectedItemIds.Add(0x29a);
    selectedItemIds.Add(0x298);
    selectedItemIds.Add(0x29b);
    selectedItemIds.Add(0x297);
    selectedItemIds.Add(0x181);
    selectedItemIds.Add(0x17e);
    selectedItemIds.Add(0x180);
    selectedItemIds.Add(0x17d);
    selectedItemIds.Add(0x47e);
    selectedItemIds.Add(0x480);
    selectedItemIds.Add(0x481);
    selectedItemIds.Add(0x482);
    selectedItemIds.Add(0x5ed);
    selectedItemIds.Add(0x5ee);
    selectedItemIds.Add(0x372);
    selectedItemIds.Add(0x371);
    selectedItemIds.Add(0x370);
    excludedItemIds = new HashSet<int>();
    itemNameSets = new HashSet<string>[2];
    int i = 0;
    while (true)
    {
        if (itemNameSets.Length <= i)
        {
            SubmitIconButton btn = new SubmitIconButton(this, 0xe);
            btn.hintText = "các id cách nhau bằng dấu ','";
            btn.width = 0xbe;
            btn.height = mScreen.ITEM_HEIGHT + 2;
            btn.inputType = TField.TYPE_ANY;
            btn.maxLength = 5000;
            statusRow = btn.SetText(string.Join(",", selectedItemIds));
            return;
        }
        itemNameSets[i] = new HashSet<string>();
        i = i + 1;
    }
}

// RVA: 0x3F2230 Offset: 0x3F0E30 VA: 0x103F2230 Slot: 4
public override void UpdTouch_NewUI() {
    statusRow.SetText(string.Join(",", selectedItemIds));
    List<UIWidget> items = new List<UIWidget>();
    for (int i = 0; i < AutoItemModule.defaultBuffItemIds.Length; i++)
    {
        ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)AutoItemModule.defaultBuffItemIds[i]);
        if (tpl != null)
        {
            if (tpl.flag_itf == null)
            {
                tpl.flag_itf = new BoolHolder(IsItemEnabled((int)tpl.id));
            }
            else
            {
                tpl.flag_itf.value = IsItemEnabled((int)tpl.id);
            }
            ToggleOptionItem toggle = new ToggleOptionItem(tpl.name, tpl.flag_itf, 3, this, tpl);
            toggle.enabled = true;
            items.Add(toggle);
        }
    }
    items.Add(new EditableValueItem("Item Đứng Nhà:", statusRow));
    items.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 5));
    items.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 6));
    items.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 7));
    DialogWindow.instance.Show("Auto Item", -280, 200, items);
}

// RVA: 0x3F2660 Offset: 0x3F1260 VA: 0x103F2660
public string BuildStatusText() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return AutoItemModule.statusTextKey;
    }
    return string.Concat(me.GetIdText(), "_", AutoItemModule.statusTextKey);
}

// RVA: 0x3F2720 Offset: 0x3F1320 VA: 0x103F2720
public sbyte[] SerializeSettings() {
    DataOutputStream writer = new DataOutputStream();
    HashSet<int> set = new HashSet<int>();
    int[] ids = AutoItemModule.defaultBuffItemIds;
    for (int i = 0; i < ids.Length; i++)
    {
        ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)ids[i]);
        if (tpl != null && tpl.flag_itf != null && tpl.flag_itf.value)
        {
            set.Add((int)tpl.id);
        }
    }
    writer.WriteInt2(set.Count);
    foreach (int id in set)
    {
        writer.WriteInt2(id);
    }
    writer.WriteInt2(selectedItemIds.Count);
    foreach (int id in selectedItemIds)
    {
        writer.WriteInt2(id);
    }
    return writer.ToBytes();
}

// RVA: 0x3F4440 Offset: 0x3F3040 VA: 0x103F4440
public IEnumerator UseItemRoutine(Item a, int b) {
    AutoItemUseIterator iter = new AutoItemUseIterator(0);
    iter.item = a;
    iter.count = b;
    return iter;
}

// RVA: 0x3F3000 Offset: 0x3F1C00 VA: 0x103F3000
public void LoadSettingsAlt(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        int n1 = reader.ReadInt3();
        for (int i = 0; i < n1; i++)
        {
            itemNameSets[0].Add(reader.ReadString());
        }
        int n2 = reader.ReadInt3();
        for (int i = 0; i < n2; i++)
        {
            itemNameSets[1].Add(reader.ReadString());
        }

    } catch { }
}

// RVA: 0x3EF520 Offset: 0x3EE120 VA: 0x103EF520
public void Close() {
    int local_8;
    int[] num1;
    DelayTimerManager num2;
    string var3;
    string var4;
    int var5;
  var5 = 0;
  num1 = AutoItemModule.defaultBuffItemIds;
  while (true) {
    if (num1.Length <= (int)var5) {
      return;
    }
    if (num1.Length <= var5) {
    }
    local_8 = num1[var5];
    num2 = DelayTimerManager.instance;
    var4 = AutoItemModule.moduleName;
    var3 = local_8.ToString();
    var4 = string.Concat(var4, var3);
    num2.RemoveTimer(var4);
    var5 = var5 + 1;
  }
}

// RVA: 0x3EF640 Offset: 0x3EE240 VA: 0x103EF640
static AutoItemModule() { }

// RVA: 0x3F3180 Offset: 0x3F1D80 VA: 0x103F3180
public void Reload() {
    AutoItemSelectionClosure closure = new AutoItemSelectionClosure();
    closure.module = this;
    for (int i = 0; i < itemNameSets.Length; i++)
    {
        itemNameSets[i].Clear();
    }
try {
        sbyte[] data = StorageUtil.ReadSBytes(BuildStatusText());
        if (data != null)
        {
            LoadSettingsAlt(data);
        }
    } catch { }
try {
        sbyte[] data2 = StorageUtil.ReadSBytes(GetModuleTitle());
        if (data2 == null)
        {
            data2 = StorageUtil.ReadSBytes(AutoItemModule.settingsKey);
        }
        if (data2 != null)
        {
            LoadSettings(data2);
            closure.itemIds = new HashSet<int>();
            for (int i = 0; i < AutoItemModule.defaultBuffItemIds.Length; i++)
            {
                ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)AutoItemModule.defaultBuffItemIds[i]);
                if (tpl != null && tpl.flag_itf != null && tpl.flag_itf.value)
                {
                    closure.itemIds.Add((int)tpl.id);
                }
            }
            if (closure.itemIds.Count > 0)
            {
                TimeUtils.RunActionAfter(new Action(closure.RunUseItems), 2000);
            }
        }
    } catch { }
try {
        excludedItemIds.Clear();
        foreach (int id in selectedItemIds)
        {
            ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)id);
            if (tpl != null)
            {
                excludedItemIds.Add((int)tpl.iconID);
            }
        }
    } catch { }
}

// RVA: 0x3F4210 Offset: 0x3F2E10 VA: 0x103F4210
public void UseItem(int a) {
    if (isRunning || a < 0 || a >= itemNameSets.Length || Main.main == null)
    {
        return;
    }
    HashSet<string> set = itemNameSets[a];
    if (set == null || set.Count < 1)
    {
        return;
    }
    Main.main.StartCoroutine(UseItemsRoutine(set));
}

// RVA: 0x3F38B0 Offset: 0x3F24B0 VA: 0x103F38B0
public int GetItemCount(int a) {
    int count = 0;
    Char me = Char.GetChar();
    if (me == null || me.arrItemBag == null)
    {
        return 0;
    }
    Item[] arr = me.arrItemBag;
    for (int i = 0; i < arr.Length; i++)
    {
        Item elem = arr[i];
        if (elem != null && elem.template != null)
        {
            if (elem.template.id == a)
            {
                count += elem.quantity;
            }
        }
    }
    return count;
}

// RVA: 0x3F3650 Offset: 0x3F2250 VA: 0x103F3650
public void AddItem(int a, int b) {
    AutoItemIndexClosure closure = new AutoItemIndexClosure();
    closure.module = this;
    closure.index = a;
    (DelayTimerManager.instance).ScheduleTimer(string.Concat(AutoItemModule.moduleName, a.ToString()), (float)b, new Action(closure.RunIndexedAction));
}

// RVA: 0x3F3DA0 Offset: 0x3F29A0 VA: 0x103F3DA0
public bool OnValuesEntered(int[] values) {
    if (values == null)
    {
        return false;
    }
    HashSet<int> set = new HashSet<int>();
    for (int i = 0; i < values.Length; i++)
    {
        ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)values[i]);
        if (tpl != null)
        {
            set.Add((int)tpl.iconID);
        }
    }
    if (set.Count != 0)
    {
        return ItemTime.HasAnyBuff(set);
    }
    return false;
}

// RVA: 0x3F4320 Offset: 0x3F2F20 VA: 0x103F4320
private IEnumerator UseItemsRoutine(HashSet<string> a) {
    AutoItemBatchIterator iter = new AutoItemBatchIterator(0);
    iter.module = this;
    iter.nameSet = a;
    return iter;
}

// RVA: 0x3F2A70 Offset: 0x3F1670 VA: 0x103F2A70
public sbyte[] SerializeQuickUse() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteInt(itemNameSets[0].Count);
    foreach (string s in itemNameSets[0])
    {
        writer.WriteString(s);
    }
    writer.WriteInt(itemNameSets[1].Count);
    foreach (string s in itemNameSets[1])
    {
        writer.WriteString(s);
    }
    return writer.ToBytes();
}

// RVA: 0x3F1840 Offset: 0x3F0440 VA: 0x103F1840 Slot: 6
public void onChatFromMe(string a, string b) {
    AutoController ac = AutoController.instance;
    if (ac == null || ac.bh_jon == null || ac.bh_jon.tfChat == null)
    {
        return;
    }
    ChatTextField chatBox = ac.bh_jon;
    TField input = chatBox.tfChat;
    if (input.text == null || input.text.Equals(string.Empty))
    {
        chatBox.isShow = false;
        return;
    }
    if (string.IsNullOrEmpty(a))
    {
        chatBox.isShow = false;
        return;
    }
    string name = chatBox.strChat;
    if (name == null)
    {
        chatBox.isShow = false;
        return;
    }
    if (!name.Equals(AutoItemModule.nameListA[0]))
    {
        if (!name.Equals(AutoItemModule.nameListB[0]))
        {
            if (!name.Equals(AutoItemModule.nameListD[0]))
            {
                if (!name.Equals(AutoItemModule.nameListC[0]))
                {
                    return;
                }
try {
                    Item itemC = (Item)chatBox.object_gbg;
                    itemC.ParseFromString(input.text);
                    ac.hideChatDialog();
                    Char.GetChar().checkDelayFallIfTooHigh();
                    return;
    } catch { GameScr.ds_hvx.HandleSystemMessage("Chỉ Số Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); return; }
            }
try {
                int parsed = int.Parse(input.text);
                int count = 1;
                if (1 < parsed)
                {
                    count = parsed;
                }
                Item itemD = (Item)chatBox.object_gbg;
                ac.hideChatDialog();
                StartUseItem(itemD, count);
                return;
    } catch { GameScr.ds_hvx.HandleSystemMessage("Số Lượng Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); return; }
        }
try {
            int amount = int.Parse(input.text);
            if (amount < 0)
            {
                amount = 1;
            }
            Item item = (Item)chatBox.object_gbg;
            int qty = item.quantity;
            if (qty < amount)
            {
                amount = qty;
            }
            AddItemWithDelay((int)item.template.id, 100, qty - amount);
            string[] parts = new string[5];
            parts[0] = "Auto '";
            parts[1] = item.template.id.ToString();
            parts[2] = "': x";
            parts[3] = amount.ToString();
            parts[4] = "\n(100 Mili Giây)";
            GameScr.ds_hvx.HandleSystemMessage(string.Concat(parts), 0);
            ac.hideChatDialog();
            return;
    } catch { GameScr.ds_hvx.HandleSystemMessage("Số Lượng Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); return; }
    }
    try {
        int delay = int.Parse(input.text);
        if (delay < 100)
        {
            delay = 100;
        }
        Item item2 = (Item)chatBox.object_gbg;
        AddItem((int)item2.template.id, delay);
        string[] parts2 = new string[5];
        parts2[0] = "Auto '";
        parts2[1] = item2.template.id.ToString();
        parts2[2] = "': ";
        parts2[3] = delay.ToString();
        parts2[4] = " Mili Giây";
        GameScr.ds_hvx.HandleSystemMessage(string.Concat(parts2), 0);
        ac.hideChatDialog();

    } catch { GameScr.ds_hvx.HandleSystemMessage("Delay Không Hợp Lệ, Vui Lòng Nhập Lại!", 0); return; }}

// RVA: 0x3F3950 Offset: 0x3F2550 VA: 0x103F3950
public bool HasItem(int a) {
    if (a == 0x209)
    {
        if (GameScr.autoCombatOn)
        {
            return true;
        }
        return OnValuesEntered(new int[] { 0x209 });
    }
    if (a == 0x65c)
    {
        return OnValuesEntered(new int[] { 0x65c });
    }
    if (a != 0xd3 && a != 0xd4)
    {
        if (a == 0x181 || a == 0x482)
        {
            return OnValuesEntered(new int[] { 0x181, 0x482 });
        }
        if (a == 0x5ed || a == 0x5ee)
        {
            return OnValuesEntered(new int[] { 0x5ed, 0x5ee });
        }
        if (a == 0x17d || a == 0x47e)
        {
            return OnValuesEntered(new int[] { 0x17d, 0x47e });
        }
        if (a == 0x180 || a == 0x481)
        {
            return OnValuesEntered(new int[] { 0x180, 0x481 });
        }
        if (a == 0x17e || a == 0x480)
        {
            return OnValuesEntered(new int[] { 0x17e, 0x480 });
        }
        if (a == 0x297 || a == 0x298 || a == 0x299 || a == 0x29a || a == 0x29b)
        {
            return OnValuesEntered(new int[] { 0x297, 0x298, 0x299, 0x29a, 0x29b });
        }
        if (a == 0x370)
        {
            return OnValuesEntered(new int[] { 0x370 });
        }
        if (a == 0x371)
        {
            return OnValuesEntered(new int[] { 0x371 });
        }
        if (a == 0x372)
        {
            return OnValuesEntered(new int[] { 0x372 });
        }
        return false;
    }
    Char me = Char.GetChar();
    return me != null && 5 < me.skillStateTimer;
}

// RVA: 0x3F4000 Offset: 0x3F2C00 VA: 0x103F4000
public List<UIWidget> BuildItemList() {
    List<UIWidget> list = new List<UIWidget>();
    int[] ids = new int[] { 0x209, 0x65c };
    int i = 0;
    while (true)
    {
        if (ids.Length <= i)
        {
            return list;
        }
        ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)ids[i]);
        if (tpl == null)
        {
            i++;
        }
        else
        {
            if (tpl.flag_itf == null)
            {
                tpl.flag_itf = new BoolHolder(IsItemEnabled((int)tpl.id));
            }
            else
            {
                tpl.flag_itf.value = IsItemEnabled((int)tpl.id);
            }
            ToggleOptionItem toggle = new ToggleOptionItem(string.Concat("Tự Dùng: ", tpl.name), tpl.flag_itf, 3, this, tpl);
            toggle.enabled = true;
            list.Add(toggle);
            i++;
        }
    }
}

// RVA: 0x3F3780 Offset: 0x3F2380 VA: 0x103F3780
public void AddItemWithDelay(int a, int b, int c) {
    AutoItemPairClosure closure = new AutoItemPairClosure();
    closure.module = this;
    closure.itemId = a;
    closure.count = c;
    (DelayTimerManager.instance).ScheduleTimer(string.Concat(AutoItemModule.moduleName, a.ToString()), (float)b, new Action(closure.RunPairAction));
}

// RVA: 0x3F25A0 Offset: 0x3F11A0 VA: 0x103F25A0
public string GetModuleTitle() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return AutoItemModule.settingsKey;
    }
    return string.Concat(me.GetIdText(), "_", AutoItemModule.settingsKey);
}

// RVA: 0x3EFD20 Offset: 0x3EE920 VA: 0x103EFD20 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
        {
            MyVector vec = new MyVector();
            vec.Add(new Command("Sử Dụng Theo Thời Gian", this, 9, b));
            vec.Add(new Command("Sử Dụng Theo Số Lượng", this, 10, b));
            vec.Add(new Command("Sử Dụng Nâng Cao", this, 11, b));
            GameCanvas.menu.OpenMenu(vec, 0);
            return;
        }
        case 2:
        {
            Item item = b as Item;
            if (item == null || item.template == null) return;
            RemoveItem((int)item.template.id);
            return;
        }
        case 3:
        {
            ItemTemplate tpl = b as ItemTemplate;
            if (tpl == null || tpl.flag_itf == null) return;
            int id = (int)tpl.id;
            if (tpl.flag_itf.value)
            {
                AddItem(id, 1000);
                return;
            }
            RemoveItem(id);
            return;
        }
        case 4:
        {
            Item item = b as Item;
            if (item == null) return;
            string itemName = item.getUpgradestring();
            MyVector vec = new MyVector();
            for (int i = 0; i < itemNameSets.Length; i++)
            {
                string prefix;
                if (itemNameSets[i].Contains(itemName))
                {
                    prefix = "Xóa Khỏi\n";
                }
                else
                {
                    prefix = "Thêm Vào\n";
                }
                string caption = string.Concat(prefix, "Set ", (i + 1).ToString(), "\nSư Phụ");
                vec.Add(new Command(caption, this, i + 100, b));
            }
            vec.Add(new Command("Xóa Dữ Liệu", this, 99, null));
            GameCanvas.menu.OpenMenu(vec, 3);
            return;
        }
        case 5:
        {
            StorageUtil.WriteSBytes(GetModuleTitle(), SerializeSettings());
            return;
        }
        case 6:
        {
            StorageUtil.WriteSBytes(AutoItemModule.settingsKey, SerializeSettings());
            return;
        }
        case 7:
        {
            StorageUtil.SaveText(GetModuleTitle());
            sbyte[] data = StorageUtil.ReadSBytes(AutoItemModule.settingsKey);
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
            string s0 = AutoItemModule.nameListD[0];
            string s1 = AutoItemModule.nameListD[1];
            AutoController ac = AutoController.instance;
            ac.ConnectWithData(this, s0, s1, TField.TYPE_NUMERIC, b);
            return;
        }
        case 9:
        {
            string s0 = AutoItemModule.nameListA[0];
            string s1 = AutoItemModule.nameListA[1];
            AutoController ac = AutoController.instance;
            ac.ConnectWithData(this, s0, s1, TField.TYPE_NUMERIC, b);
            return;
        }
        case 10:
        {
            string s0 = AutoItemModule.nameListB[0];
            string s1 = AutoItemModule.nameListB[1];
            AutoController ac = AutoController.instance;
            ac.ConnectWithData(this, s0, s1, TField.TYPE_NUMERIC, b);
            return;
        }
        case 11:
        {
            List<KeyValuePair<string, int>> fields = new List<KeyValuePair<string, int>>();
            fields.Add(new KeyValuePair<string, int>("số lượng sử dụng", TField.TYPE_NUMERIC));
            fields.Add(new KeyValuePair<string, int>("delay sử dụng (mili giây - tối thiểu 100ms)", TField.TYPE_NUMERIC));
            GameDialog.instance.ShowDialog(0xc, this, "Sử Dụng Theo Số Lượng", b, fields);
            return;
        }
        case 12:
        {
            try
            {
                GameDialog dialog = (GameDialog)b;
                TField[] fields = dialog.buttons;
                int count = int.Parse(fields[0].text);
                if (count < 0)
                {
                    count = 1;
                }
                int delay = int.Parse(fields[1].text);
                if (delay < 100)
                {
                    delay = 100;
                }
                Item item = (Item)dialog.tag;
                int qty = item.quantity;
                if (qty < count)
                {
                    count = qty;
                }
                AddItemWithDelay((int)item.template.id, delay, qty - count);
                string[] parts = new string[7];
                parts[0] = "Auto '";
                parts[1] = item.template.id.ToString();
                parts[2] = "': x";
                parts[3] = count.ToString();
                parts[4] = "\n(";
                parts[5] = delay.ToString();
                parts[6] = " Mili Giây)";
                GameScr.ds_hvx.HandleSystemMessage(string.Concat(parts), 0);
                dialog.Method_Close();
                return;
            }
            catch
            {
                GameScr.ds_hvx.HandleSystemMessage("Số Lượng Hoặc Delay Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                return;
            }
        }
        case 13:
        {
            string s0 = AutoItemModule.nameListC[0];
            string s1 = AutoItemModule.nameListC[1];
            AutoController ac = AutoController.instance;
            ac.ConnectWithData(this, s0, s1, TField.TYPE_ANY, b);
            Item item = (Item)b;
            ac.bh_jon.tfChat.SetText(item.GetInfoLine());
            return;
        }
        case 14:
        {
            SubmitIconButton field = (SubmitIconButton)b;
            field.setFocused(false);
            try
            {
                excludedItemIds.Clear();
                selectedItemIds.Clear();
                List<string> lines = new List<string>();
                string[] parts = field.text.Split(',');
                int i = 0;
                while (true)
                {
                    if (parts.Length <= i)
                    {
                        field.SetText(string.Join(",", selectedItemIds));
                        GameCanvas.ShowInfo(string.Concat("Danh Sách ItemID: ", string.Join(", ", lines)));
                        return;
                    }
                    int id = int.Parse(parts[i]);
                    ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)id);
                    if (tpl != null)
                    {
                        excludedItemIds.Add((int)tpl.iconID);
                        selectedItemIds.Add(id);
                        lines.Add(string.Concat(tpl.name, " (", id.ToString(), ")"));
                    }
                    i++;
                }
            }
            catch
            {
                excludedItemIds.Clear();
                selectedItemIds.Clear();
                field.SetText("");
                GameScr.ds_hvx.HandleSystemMessage("Danh Sách ItemID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                return;
            }
        }
        case 15:
        {
            Panel screen = b as Panel;
            Char me = Char.GetChar();
            if (screen == null || me == null || me.arrItemBody == null || me.arrItemBag == null)
            {
                return;
            }
            MyVector vec = new MyVector();
            int selIndex = screen.selected;
            if (selIndex >= 0 && selIndex < me.arrItemBody.Length)
            {
                if (me.arrItemBody[selIndex] != null && screen.currItem != null)
                {
                    vec.Add(new Command("Sử Dụng\nNhanh", this, 4, screen.currItem));
                    if (screen.Equals(GameCanvas.panel))
                    {
                        if (screen.currItem.itemOption != null)
                        {
                            vec.Add(new Command("Fake\nChỉ Số", this, 13, screen.currItem));
                        }
                    }
                }
            }
            else if (selIndex >= me.arrItemBody.Length)
            {
                Item[] bag = me.arrItemBag;
                int bagIdx = selIndex - me.arrItemBody.Length;
                Item item = (bagIdx >= 0 && bagIdx < bag.Length) ? bag[bagIdx] : null;
                if (item != null && screen.currItem != null && screen.currItem.template != null)
                {
                    Panel cur = GameCanvas.panel;
                    if (cur != null && cur.type != 12 && cur.type != 13)
                    {
                        if (!item.isTypeBody())
                        {
                            Command cmd;
                            if (screen.currItem.template.id == 0x1c9)
                            {
                                cmd = new Command("Bán Nhanh", AutoController.instance, 3, screen.currItem);
                            }
                            else if (screen.currItem.template.type == 0x12)
                            {
                                cmd = new Command("Sử Dụng\nNhanh", this, 4, screen.currItem);
                            }
                            else if (!IsItemEnabled((int)screen.currItem.template.id))
                            {
                                cmd = new Command("Auto\nSử Dụng", this, 1, screen.currItem);
                            }
                            else
                            {
                                cmd = new Command("Ngừng Auto", this, 2, screen.currItem);
                            }
                            vec.Add(cmd);
                            if (screen.Equals(GameCanvas.panel))
                            {
                                if (screen.currItem.itemOption != null)
                                {
                                    vec.Add(new Command("Fake\nChỉ Số", this, 13, screen.currItem));
                                }
                            }
                        }
                        else
                        {
                            if (!screen.Equals(GameCanvas.panel2))
                            {
                                vec.Add(new Command("Sử Dụng\nNhanh", this, 4, screen.currItem));
                            }
                            if (screen.Equals(GameCanvas.panel))
                            {
                                if (screen.currItem.itemOption != null)
                                {
                                    vec.Add(new Command("Fake\nChỉ Số", this, 13, screen.currItem));
                                }
                            }
                        }
                    }
                }
            }
            if (screen.currItem != null && screen.currItem.template != null)
            {
                Panel cur = GameCanvas.panel;
                if (cur != null && cur.type != 12 && cur.type != 13 && screen.position == 1)
                {
                    if (screen.currItem.template.id == 0x1c9)
                    {
                        vec.Add(new Command("Bán Nhanh", AutoController.instance, 3, screen.currItem));
                    }
                }
            }
            GameCanvas.menu.OpenMenu(vec, 0);
            return;
        }
        default:
        {
            if (a == 99)
            {
                for (int i = 0; i < itemNameSets.Length; i++)
                {
                    itemNameSets[i].Clear();
                }
                StorageUtil.SaveText(BuildStatusText());
                return;
            }
            else if (100 <= a && a - 100 < itemNameSets.Length)
            {
                Item item = b as Item;
                if (item == null || item.template == null) return;
                string itemName = item.getUpgradestring();
                HashSet<string> set = itemNameSets[a - 100];
                string msg;
                if (!set.Contains(itemName))
                {
                    set.Add(itemName);
                    msg = "Đã Thêm ";
                }
                else
                {
                    set.Remove(itemName);
                    msg = "Đã Xóa ";
                }
                msg = string.Concat(msg, item.template.name);
                GameScr.ds_hvx.HandleSystemMessage(msg, 0);
                StorageUtil.WriteSBytes(BuildStatusText(), SerializeQuickUse());
                return;
            }
            break;
        }
    }
}

// RVA: 0x3F4390 Offset: 0x3F2F90 VA: 0x103F4390
public void StartUseItem(Item a, int b) {
    if (Main.main == null || a == null) return;
    Main.main.StartCoroutine(UseItemRoutine(a, b));
}

// RVA: 0x3F3EC0 Offset: 0x3F2AC0 VA: 0x103F3EC0
public void RemoveItem(int a) {
    (DelayTimerManager.instance).RemoveTimer(string.Concat(AutoItemModule.moduleName, a.ToString()));
}

// RVA: 0x3F3F60 Offset: 0x3F2B60 VA: 0x103F3F60
public bool IsItemEnabled(int a) {
    return (DelayTimerManager.instance).HasTimer(string.Concat(AutoItemModule.moduleName, a.ToString()));
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public void stopAutoCrackBall() {
  return;
}

// RVA: 0x3F2D40 Offset: 0x3F1940 VA: 0x103F2D40
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        HashSet<int> set = new HashSet<int>();
        short count = reader.readShort();
        for (int i = 0; i < count; i++)
        {
            set.Add(reader.readShort());
        }
        int[] ids = AutoItemModule.defaultBuffItemIds;
        for (int idx = 0; idx < ids.Length; idx++)
        {
            ItemTemplate tpl = ItemTemplateRegistry.GetTemplate((short)ids[idx]);
            if (tpl != null)
            {
                if (!set.Contains(ids[idx]))
                {
                    tpl.flag_itf = null;
                }
                else if (tpl.flag_itf != null)
                {
                    tpl.flag_itf.value = true;
                }
                else
                {
                    tpl.flag_itf = new BoolHolder(true);
                }
            }
        }
        short count2 = reader.readShort();
        if (count2 >= 0)
        {
            selectedItemIds.Clear();
        }
        for (int i = 0; i < count2; i++)
        {
            selectedItemIds.Add(reader.readShort());
        }

    } catch { }
}
}


