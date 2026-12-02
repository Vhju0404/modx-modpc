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


public class AutoCoverModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoCoverModule instance = new AutoCoverModule(); // 0x0
public static string moduleName = "auto-cover"; // 0x4
public BoolHolder flagAutoCover; // 0x8
public TField charListInput; // 0xC
public HashSet<int> coverCharIds; // 0x10
public HashSet<int> coverClanIds; // 0x14
public TField clanListInput; // 0x18
public TField hpLimitInput; // 0x1C
public long lastWhistleTime; // 0x20

// Methods

// RVA: 0x3E6660 Offset: 0x3E5260 VA: 0x103E6660
public UIWidget GetStatus() {
    UIWidget[] items = new UIWidget[4];
    items[0] = new ToggleOptionItem("Trạng Thái", flagAutoCover, 1, this, null);
    items[1] = new EditableValueItem("Huýt Sáo Khi %HP Dưới:", charListInput);
    items[2] = new EditableValueItem("Danh Sách CharID:", clanListInput);
    items[3] = new EditableValueItem("Danh Sách ClanID:", hpLimitInput);
    return new SubMenuItem("Tự Động Cover Sáo", items);
}

// RVA: 0x3E68F0 Offset: 0x3E54F0 VA: 0x103E68F0
public void StopCover() {
    if (coverCharIds == null || coverClanIds == null)
    {
        return;
    }
    if (coverCharIds.Count == 0 && coverClanIds.Count == 0)
    {
        return;
    }
    AutoController autoController = (AutoController)(object)AutoController.instance;
    if (autoController == null || autoController.charsById == null)
    {
        return;
    }
    Char found = null;
    foreach (KeyValuePair<int, Char> pair in autoController.charsById)
    {
        Char chr = pair.Value;
        if (chr == null || chr.modPartId != 0x1E || chr.cMaxHP <= 0)
        {
            continue;
        }
        if (!coverCharIds.Contains(chr.cID))
        {
            if (!coverClanIds.Contains(chr.clanId))
            {
                continue;
            }
        }
        long percent = chr.cHP * 100 / chr.cMaxHP;
        if (percent <= lastWhistleTime)
        {
            found = chr;
            break;
        }
    }
    if (found == null)
    {
        return;
    }
    Service service = (Service)(object)Service.GetInstance();
    Char self = Char.GetChar();
    if (service == null || self == null)
    {
        return;
    }
    service.leaveClan();
    if (!self.isActionLocked)
    {
        if (300 < Math.Abs(found.cx - self.cx))
        {
            SetTarget(found.cx, found.cy);
        }
    }
    if ((AutoCombatModule)(object)AutoCombatModule.instance != null)
    {
        Skill skill = ((AutoCombatModule)(object)AutoCombatModule.instance).GetSkillByIndex(0x15);
        if (skill != null)
        {
            if (self.myskill != skill)
            {
                GameScr canvas = GameScr.getNpcTask();
                if (canvas != null)
                {
                    canvas.UseSkill(skill, true);
                }
            }
            service.sendAction(10);
        }
    }
}

[CompilerGenerated]
// RVA: 0x3E6EA0 Offset: 0x3E5AA0 VA: 0x103E6EA0
private void coverTick() {
    StopCover();
}

// RVA: 0x3E5990 Offset: 0x3E4590 VA: 0x103E5990
static AutoCoverModule() { }

// RVA: 0x3E5D10 Offset: 0x3E4910 VA: 0x103E5D10 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
        case 1:
            
            if (!flagAutoCover.value)
            {
                ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoCoverModule.moduleName);
                return;
            }
            ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoCoverModule.moduleName, 100f, new Action(coverTick));
            return;
        case 2:
        {
        try {                    SubmitIconButton input = (SubmitIconButton)b;
                    input.setFocused(false);
                    lastWhistleTime = int.Parse(input.text);
            
                    GameScr.ds_hvx.HandleSystemMessage(string.Concat("%HP Giới Hạn: ", lastWhistleTime.ToString()), 0);
                    return;
        } catch {
            // IL2CPP: catch handler at 0x103E5FB3 loads ds_hvx + ldstr
            // '%HP Không Hợp Lệ, Vui Lòng Nhập Lại!' (0x102D8740) and falls
            // into the shared HandleSystemMessage tail at 0x103E600C.
            GameScr.ds_hvx.HandleSystemMessage("%HP Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
        }
        }
        break;
        case 3:
        {
        // IL2CPP: the cast + setFocused are OUTSIDE the try (EH state 2 is set
        // at 0x103E607F, after the cast at 0x103E6036 and setFocused at
        // 0x103E6074; the try starts at coverCharIds.Clear()). They must be
        // outside because the catch references `input` (C# scoping).
        SubmitIconButton input = (SubmitIconButton)b;
        input.setFocused(false);
        try {
                    coverCharIds.Clear();
                    string[] parts = input.text.Split(',');
                    for (uint i = 0; (int)i < parts.Length; i = i + 1)
                    {
                        coverCharIds.Add(int.Parse(parts[(int)i]));
                    }
                    GameCanvas.ShowInfo(string.Concat("Danh Sách CharID:\n", string.Join(",", coverCharIds)));
                    return;
        } catch {
            // IL2CPP: catch handler at 0x103E61A8: coverCharIds.Clear()
            // (generic stub 0x10561BE0, type arg [0x10ABC608]); input.SetText
            // (string.Empty) — the SetText arg loads the FIRST static field of
            // type handle 0x10AB6280, pinned = string.Empty because the same
            // handle+field is the proven string.Empty load in
            // Info_RadaScr.addItemDetail (0x103D16EA-0x103D16F5); ldstr
            // 'Danh Sách CharID Không Hợp Lệ, Vui Lòng Nhập Lại!' (0x102D3700);
            // falls into the shared HandleSystemMessage tail at 0x103E600C.
            coverCharIds.Clear();
            input.SetText(string.Empty);
            GameScr.ds_hvx.HandleSystemMessage("Danh Sách CharID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
        }
        }
        break;
        case 4:
        {
        // IL2CPP: the cast + setFocused are OUTSIDE the try (EH state 4 is set
        // at 0x103E6293, after the cast at 0x103E624A and setFocused at
        // 0x103E6288; the try starts at coverClanIds.Clear()). They must be
        // outside because the catch references `input` (C# scoping).
        SubmitIconButton input = (SubmitIconButton)b;
        input.setFocused(false);
        try {
                    coverClanIds.Clear();
                    string[] parts = input.text.Split(',');
                    for (uint i = 0; (int)i < parts.Length; i = i + 1)
                    {
                        coverClanIds.Add(int.Parse(parts[(int)i]));
                    }
                    GameCanvas.ShowInfo(string.Concat("Danh Sách ClanID:\n", string.Join(",", coverClanIds)));
                    return;
        } catch {
            // IL2CPP: catch handler at 0x103E6375: coverClanIds.Clear()
            // (generic stub 0x10561BE0, type arg [0x10ABC608]); input.SetText
            // (string.Empty) — same string.Empty pin as case 3 (type handle
            // 0x10AB6280, first static field); ldstr 'Danh Sách ClanID Không
            // Hợp Lệ, Vui Lòng Nhập Lại!' (0x102D3820); falls into the shared
            // HandleSystemMessage tail at 0x103E600C.
            coverClanIds.Clear();
            input.SetText(string.Empty);
            GameScr.ds_hvx.HandleSystemMessage("Danh Sách ClanID Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
        }
        }
        break;
        default:
            return;
    }
}

// RVA: 0x3E5A30 Offset: 0x3E4630 VA: 0x103E5A30
public AutoCoverModule() {
    flagAutoCover = new BoolHolder();
    coverCharIds = new HashSet<int>();
    coverClanIds = new HashSet<int>();
    lastWhistleTime = 80;
    SubmitIconButton btn1 = new SubmitIconButton(this, 2);
    btn1.hintText = "%hp";
    btn1.width = 0x96;
    btn1.height = mScreen.ITEM_HEIGHT + 2;
    btn1.inputType = TField.TYPE_NUMERIC;
    btn1.maxLength = 3;
    charListInput = btn1.SetText(lastWhistleTime.ToString());
    SubmitIconButton btn2 = new SubmitIconButton(this, 3);
    btn2.hintText = "mỗi CharID cách nhau bằng dấu ','";
    btn2.width = 0x96;
    btn2.height = mScreen.ITEM_HEIGHT + 2;
    btn2.inputType = TField.TYPE_ANY;
    btn2.maxLength = 500;
    // IL2CPP: native 0x103E5A30 passes the separator as the CHAR 0x2c
    // (push 0x2c at 0x103E5C53 / 0x103E5CD7) to the generic Join stub
    // 0x1043F500 — the original used the char overload, not the string one.
    clanListInput = btn2.SetText(string.Join(',', coverCharIds));
    SubmitIconButton btn3 = new SubmitIconButton(this, 4);
    btn3.hintText = "mỗi ClanID cách nhau bằng dấu ','";
    btn3.width = 0x96;
    btn3.height = mScreen.ITEM_HEIGHT + 2;
    btn3.inputType = TField.TYPE_ANY;
    btn3.maxLength = 500;
    hpLimitInput = btn3.SetText(string.Join(',', coverClanIds));
}

// RVA: 0x3E6480 Offset: 0x3E5080 VA: 0x103E6480 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> items = new List<UIWidget>();
    items.Add(new ToggleOptionItem("Tự Động Cover Sáo", flagAutoCover, 1, this, null));
    items.Add(new EditableValueItem("Huýt Sáo Khi %HP Dưới:", charListInput));
    items.Add(new EditableValueItem("Danh Sách CharID:", clanListInput));
    items.Add(new EditableValueItem("Danh Sách ClanID:", hpLimitInput));
    DialogWindow.instance.Show("Auto Cover", -290, 130, items);
}

// RVA: 0x3E6D00 Offset: 0x3E5900 VA: 0x103E6D00
public void SetTarget(int a, int b) {
    Char me = Char.GetChar();
    Service service = Service.GetInstance();
    if (me == null || service == null) {
        return;
    }
  if (GameScr.autoCombatOn == false) {
    me.cx = a;
    me.cy = b;
    service.petInfo();
    me.cx = a;
    me.cy = b + 1;
    service.petInfo();
    me.cx = a;
    me.cy = b;
  }
  else {
    me.cx = a;
    me.cy = b;
  }
  service.petInfo();
}

// RVA: 0x3E68C0 Offset: 0x3E54C0 VA: 0x103E68C0
public void StartCover() {
    if (flagAutoCover.value)
    {
        StopCover();
    }
}
}


