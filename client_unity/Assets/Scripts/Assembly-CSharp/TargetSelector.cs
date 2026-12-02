// TargetSelector — MOD X - H TEAM (ModX_Game).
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


public class TargetSelector : ModuleBase // TypeDefIndex
{
// Fields
public static TargetSelector instance = new TargetSelector(); // 0x0
public BoolHolder[] typeFlags; // 0x8

// Methods

// RVA: 0x3EB1C0 Offset: 0x3E9DC0 VA: 0x103EB1C0
public bool HasAnySelection() {
    return typeFlags[0].value;
}

// RVA: 0x3EB350 Offset: 0x3E9F50 VA: 0x103EB350
public bool IsEntityTargetable(IEntity a) {
    if (a == null)
    {
        return false;
    }
    if (a is Npc)
    {
        return typeFlags[0].value;
    }
    if (a is Mob)
    {
        return typeFlags[1].value;
    }
    if (a is ItemMap)
    {
        return typeFlags[2].value;
    }
    Char c = a as Char;
    if (c == null)
    {
        return false;
    }
    if (typeFlags[6].value)
    {
        return Char.GetChar().EqualsChar(c);
    }
    if (!c.nameFlagDollar && !c.nameFlagHash)
    {
        if (c.cTypePk == 0 && string.IsNullOrEmpty(c.currStrLevel))
        {
            return typeFlags[5].value;
        }
        return typeFlags[3].value;
    }
    return typeFlags[4].value;
}

// RVA: 0x3EB250 Offset: 0x3E9E50 VA: 0x103EB250
public bool IsCharTargetable(Char a) {
    if (typeFlags[6].value)
    {
        return Char.GetChar().EqualsChar(a);
    }
    if (!a.nameFlagDollar && !a.nameFlagHash)
    {
        if (a.cTypePk == 0 && string.IsNullOrEmpty(a.currStrLevel))
        {
            return typeFlags[5].value;
        }
        return typeFlags[3].value;
    }
    return typeFlags[4].value;
}

// RVA: 0x3EB220 Offset: 0x3E9E20 VA: 0x103EB220
public bool IsNpcEnabled() {
    return typeFlags[1].value;
}

// RVA: 0x3EAD60 Offset: 0x3E9960 VA: 0x103EAD60
public TargetSelector() {
    typeFlags = new BoolHolder[7];
    for (int i = 0; i < typeFlags.Length; i++)
    {
        typeFlags[i] = new BoolHolder(i < typeFlags.Length - 2);
    }
}

// RVA: 0x3EB1F0 Offset: 0x3E9DF0 VA: 0x103EB1F0
public bool IsMonsterEnabled() {
    return typeFlags[2].value;
}

// RVA: 0x3EAE60 Offset: 0x3E9A60 VA: 0x103EAE60 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    ToggleOptionItem item = new ToggleOptionItem("Chọn NPC", typeFlags[0]);
    item.enabled = true;
    list.Add(item);
    ToggleOptionItem item2 = new ToggleOptionItem("Chọn Quái", typeFlags[1]);
    item2.enabled = true;
    list.Add(item2);
    ToggleOptionItem item3 = new ToggleOptionItem("Chọn Vật Phẩm", typeFlags[2]);
    item3.enabled = true;
    list.Add(item3);
    ToggleOptionItem item4 = new ToggleOptionItem("Chọn Nhân Vật", typeFlags[3]);
    item4.enabled = true;
    list.Add(item4);
    ToggleOptionItem item5 = new ToggleOptionItem("Chọn Đệ Tử", typeFlags[4]);
    item5.enabled = true;
    list.Add(item5);
    ToggleOptionItem item6 = new ToggleOptionItem("Chọn Pet", typeFlags[5]);
    item6.enabled = true;
    list.Add(item6);
    ToggleOptionItem item7 = new ToggleOptionItem("Chỉ Chọn Nhân Vật Có Thể Tấn Công", typeFlags[6]);
    list.Add(item7);
    DialogWindow.instance.Show("Cài Đặt Mục Tiêu", -200, 120, list);
}

// RVA: 0x3EAC10 Offset: 0x3E9810 VA: 0x103EAC10
static TargetSelector() { }
}


