// MonsterByPositionPickerItem — MOD X - H TEAM (ModX_Game).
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


public class MonsterByPositionPickerItem : UIWidget // TypeDefIndex
{
// Methods

// RVA: 0x1C3E70 Offset: 0x1C2A70 VA: 0x101C3E70
public MonsterByPositionPickerItem() {
    List<Mob> list = new List<Mob>();
    for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
    {
        Mob mob = (Mob)GameScr.ll_hqd.Get(i);
        if (!mob.isMobMe)
        {
            MobTemplate skill = mob.GetSkill();
            if (!skill.levelFlags.ContainsKey(TileMap.mapID))
            {
                skill.levelFlags.Add(TileMap.mapID, new Dictionary<int, BoolHolder>());
            }
            Dictionary<int, BoolHolder> inner = skill.levelFlags[TileMap.mapID];
            if (!inner.ContainsKey(mob.mobId))
            {
                inner.Add(mob.mobId, new BoolHolder(true));
            }
            list.Add(mob);
        }
    }
    if (list.Count >= 1)
    {
        list = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderBy(list, m => m.GetSkill().mobTemplateId));
        children = new UIWidget[list.Count];
        for (int i = 0; i < list.Count; i++)
        {
            Mob mob = list[i];
            MobTemplate skill = mob.GetSkill();
            string label = string.Concat(new string[] { skill.name, " (", mob.mobId.ToString(), " - ", mob.xFirst.ToString(), " - ", mob.yFirst.ToString(), ")" });
            BoolHolder holder = skill.levelFlags[TileMap.mapID][mob.mobId];
            children[i] = new ToggleOptionItem(label, holder);
        }
    }
    height = (list.Count + 1) * mScreen.ITEM_HEIGHT - list.Count * 5;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1C4630 Offset: 0x1C3230 VA: 0x101C4630 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_dark.drawString(a, "Chọn Quái Theo Vị Trí:", x + 2, mScreen.ITEM_HEIGHT / 2 + y - 5, 0);
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].Draw(a);
        }
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}

// RVA: 0x1C4750 Offset: 0x1C3350 VA: 0x101C4750 Slot: 10
public override void OnKeyPressed(int a) {
    y = a;
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].OnKeyPressed((mScreen.ITEM_HEIGHT - 5) * (i + 1) + a);
        }
    }
}

// RVA: 0x1C06E0 Offset: 0x1BF2E0 VA: 0x101C06E0 Slot: 9
public override void OnKeyReleased(int a) {
    x = a;
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].OnKeyReleased(a + 10);
        }
    }
}

// RVA: 0x1C2CB0 Offset: 0x1C18B0 VA: 0x101C2CB0 Slot: 11
public override void OnCommandKey(int a) {
    width = a;
    if (children != null)
    {
        for (int i = 0; i < children.Length; i++)
        {
            children[i].OnCommandKey(a);
        }
    }
}
}


