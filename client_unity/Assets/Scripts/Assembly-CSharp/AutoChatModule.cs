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


public class AutoChatModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoChatModule instance = new AutoChatModule(); // 0x0
public static string moduleName = "chat-public"; // 0x4
public static string globalTimerKey = "chat-global"; // 0x8
public static string settingsKey = "auto_chat"; // 0xC
public BoolHolder flagPublicChat = new BoolHolder(); // 0x8
public BoolHolder flagGlobalChat = new BoolHolder(); // 0xC
public StringHolder publicText = new StringHolder("Dũng Đẹp Trai"); // 0x10
public StringHolder globalText = new StringHolder("Dũng Đẹp Trai"); // 0x14
public IntHolder publicDelayMs = new IntHolder(5000); // 0x18
public IntHolder globalDelayMs = new IntHolder(60000); // 0x1C
public TField publicTextRow; // 0x20
public TField publicDelayRow; // 0x24
public TField globalTextRow; // 0x28
public TField globalDelayRow; // 0x2C
public int lastPublicTime; // 0x30
public int lastGlobalTime; // 0x34

// Methods

// RVA: 0x3E0050 Offset: 0x3DEC50 VA: 0x103E0050
public void UpdateTimers() {
    if (!flagGlobalChat.value)
    {
        ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(globalTimerKey);
        return;
    }
    ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(globalTimerKey, (float)globalDelayMs.value, new Action(doGlobalChat));
}

[CompilerGenerated]
// RVA: 0x3E0240 Offset: 0x3DEE40 VA: 0x103E0240
private void doGlobalChat() {
    Service service = (Service)(object)Service.GetInstance();
    if (service == null) return;
    string text = "#";
    int count = lastGlobalTime;
    lastGlobalTime = count + 1;
    text = string.Concat(text, count.ToString(), "dp ", globalText.value);
    service.addFriend(text);
}

// RVA: 0x3DFBC0 Offset: 0x3DE7C0 VA: 0x103DFBC0
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        flagPublicChat.value = reader.ReadBool();
        flagGlobalChat.value = reader.ReadBool();
        publicText.value = reader.ReadString();
        publicDelayMs.value = reader.read();
        globalText.value = reader.ReadString();
        globalDelayMs.value = reader.read();
        if (publicText != null && publicTextRow != null)
        {
            publicTextRow.SetText(publicText.value);
        }
        if (publicDelayMs != null && globalTextRow != null)
        {
            globalTextRow.SetText(publicDelayMs.value.ToString());
        }
        if (globalText != null && publicDelayRow != null)
        {
            publicDelayRow.SetText(globalText.value);
        }
        if (globalDelayMs != null && globalDelayRow != null)
        {
            globalDelayRow.SetText(globalDelayMs.value.ToString());
        }
        SendGlobalChat();
        UpdateTimers();

    } catch { }
}

// RVA: 0x3DF710 Offset: 0x3DE310 VA: 0x103DF710 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    ToggleOptionItem item1 = new ToggleOptionItem("Tự Động Chat Khu Vực", flagPublicChat, 1, this, null);
    item1.enabled = true;
    list.Add(item1);
    ToggleOptionItem item2 = new ToggleOptionItem("Tự Động Chat Thế Giới", flagGlobalChat, 2, this, null);
    item2.enabled = true;
    list.Add(item2);
    list.Add(new EditableValueItem("Nội Dung Chat Khu Vực:", publicTextRow));
    list.Add(new EditableValueItem("Delay Chat Khu Vực (Mili Giây):", globalTextRow));
    list.Add(new EditableValueItem("Nội Dung Chat Thế Giới:", publicDelayRow));
    list.Add(new EditableValueItem("Delay Chat Thế Giới (Mili Giây):", globalDelayRow));
    list.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 7));
    list.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 8));
    list.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 9));
    DialogWindow.instance.Show("Auto Chat", -250, 235, list);
}

// RVA: 0x3DEBE0 Offset: 0x3DD7E0 VA: 0x103DEBE0
static AutoChatModule() { }

// RVA: 0x3DF0F0 Offset: 0x3DDCF0 VA: 0x103DF0F0 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
            SendGlobalChat();
            return;
        case 2:
            UpdateTimers();
            return;
        case 3:
            publicText.value = ((SubmitIconButton)b).text;
            ((TField)b).setFocused(false);
            GameScr.ds_hvx.HandleSystemMessage(string.Concat("Nội Dung Chat Khu Vực: ", publicText.value), 0);
            return;
            break;
        case 4:
            {
            SubmitIconButton btn = b as SubmitIconButton;
            if (btn == null) return;
            btn.setFocused(false);
            int parsed;
            if (!int.TryParse(btn.text, out parsed))
            {
                GameScr.ds_hvx.HandleSystemMessage("Delay Không Hợp Lệ!", 0);
                return;
            }
            publicDelayMs.value = parsed;
            string msg = string.Concat("Delay Chat Khu Vực: ", publicDelayMs.value.ToString(), " Mili Giây");
            GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            SendGlobalChat();
            return;
            }
        case 5:
            globalText.value = ((SubmitIconButton)b).text;
            ((TField)b).setFocused(false);
            GameScr.ds_hvx.HandleSystemMessage(string.Concat("Nội Dung Chat Thế Giới: ", globalText.value), 0);
            return;
        case 6:
            {
            SubmitIconButton btn = b as SubmitIconButton;
            if (btn == null) return;
            btn.setFocused(false);
            int parsed;
            if (!int.TryParse(btn.text, out parsed))
            {
                GameScr.ds_hvx.HandleSystemMessage("Delay Không Hợp Lệ!", 0);
                return;
            }
            globalDelayMs.value = parsed;
            string msg = string.Concat("Delay Chat Thế Giới: ", globalDelayMs.value.ToString(), " Mili Giây");
            GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            UpdateTimers();
            return;
            }
        case 7:
            {
            if (publicTextRow != null) publicText.value = publicTextRow.text ?? string.Empty;
            int pDelay, gDelay;
            if (globalTextRow != null && int.TryParse(globalTextRow.text, out pDelay)) publicDelayMs.value = pDelay;
            if (publicDelayRow != null) globalText.value = publicDelayRow.text ?? string.Empty;
            if (globalDelayRow != null && int.TryParse(globalDelayRow.text, out gDelay)) globalDelayMs.value = gDelay;
            StorageUtil.WriteSBytes(BuildStatusText(), SerializeSettings());
            return;
            }
        case 8:
            {
            if (publicTextRow != null) publicText.value = publicTextRow.text ?? string.Empty;
            int pDelay, gDelay;
            if (globalTextRow != null && int.TryParse(globalTextRow.text, out pDelay)) publicDelayMs.value = pDelay;
            if (publicDelayRow != null) globalText.value = publicDelayRow.text ?? string.Empty;
            if (globalDelayRow != null && int.TryParse(globalDelayRow.text, out gDelay)) globalDelayMs.value = gDelay;
            StorageUtil.WriteSBytes(settingsKey, SerializeSettings());
            return;
            }
        case 9:
            StorageUtil.SaveText(BuildStatusText());
            sbyte[] data = StorageUtil.ReadSBytes(settingsKey);
            if (data != null)
            {
                LoadSettings(data);
                UpdTouch_NewUI();
            }
            return;
        default:
            return;
    }
}

[CompilerGenerated]
// RVA: 0x3E0190 Offset: 0x3DED90 VA: 0x103E0190
private void doPublicChat() {
    Service service = (Service)(object)Service.GetInstance();
    if (service == null) return;
    string text = "#";
    int count = lastPublicTime;
    lastPublicTime = count + 1;
    text = string.Concat(text, count.ToString(), "dp ", publicText.value);
    service.chatPublic(text);
}

// RVA: 0x3DECD0 Offset: 0x3DD8D0 VA: 0x103DECD0
public AutoChatModule() {
    SubmitIconButton row1 = new SubmitIconButton(this, 3);
    row1.hintText = "nội dung";
    row1.width = 120;
    row1.height = mScreen.ITEM_HEIGHT + 2;
    row1.inputType = TField.TYPE_ANY;
    row1.maxLength = 500;
    publicTextRow = row1.SetText(publicText.value.ToString());
    SubmitIconButton row2 = new SubmitIconButton(this, 4);
    row2.hintText = "mili giây";
    row2.width = 80;
    row2.height = mScreen.ITEM_HEIGHT + 2;
    row2.inputType = TField.TYPE_NUMERIC;
    row2.maxLength = 9;
    globalTextRow = row2.SetText(publicDelayMs.value.ToString());
    SubmitIconButton row3 = new SubmitIconButton(this, 5);
    row3.hintText = "nội dung";
    row3.width = 120;
    row3.height = mScreen.ITEM_HEIGHT + 2;
    row3.inputType = TField.TYPE_ANY;
    row3.maxLength = 500;
    publicDelayRow = row3.SetText(globalText.value.ToString());
    SubmitIconButton row4 = new SubmitIconButton(this, 6);
    row4.hintText = "mili giây";
    row4.width = 80;
    row4.height = mScreen.ITEM_HEIGHT + 2;
    row4.inputType = TField.TYPE_NUMERIC;
    row4.maxLength = 9;
    globalDelayRow = row4.SetText(globalDelayMs.value.ToString());
}

// RVA: 0x3DFA20 Offset: 0x3DE620 VA: 0x103DFA20
public string BuildStatusText() {
    Char me = Char.GetChar();
    if (me == null)
    {
        return settingsKey;
    }
    return string.Concat(me.GetIdText(), "_", settingsKey);
}

// RVA: 0x3DFF00 Offset: 0x3DEB00 VA: 0x103DFF00
public void SendGlobalChat() {
    if (!flagPublicChat.value)
    {
        ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(moduleName);
        return;
    }
    float delay = (float)publicDelayMs.value;
    float clamped = 5000f;
    if (5000f <= delay)
    {
        clamped = delay;
    }
    ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(moduleName, clamped, new Action(doPublicChat));
}

// RVA: 0x3DFE00 Offset: 0x3DEA00 VA: 0x103DFE00
public void SendPublicChat() {
    try {
        sbyte[] data = StorageUtil.ReadSBytes(BuildStatusText());
        if (data == null)
        {
            data = StorageUtil.ReadSBytes(settingsKey);
            if (data == null)
            {
                return;
            }
        }
        LoadSettings(data);

    } catch { }
}

// RVA: 0x3DFAE0 Offset: 0x3DE6E0 VA: 0x103DFAE0
public sbyte[] SerializeSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteBool(flagPublicChat.value);
    writer.WriteBool(flagGlobalChat.value);
    writer.WriteString(publicText.value);
    writer.WriteInt3(publicDelayMs.value);
    writer.WriteString(globalText.value);
    writer.WriteInt3(globalDelayMs.value);
    return writer.ToBytes();
}
}


