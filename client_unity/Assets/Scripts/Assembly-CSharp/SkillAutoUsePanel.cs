// SkillAutoUsePanel — MOD X - H TEAM (ModX_Game).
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


public class SkillAutoUsePanel : UIWidget // TypeDefIndex
{
// Fields
public ToggleOptionItem iconA; // 0x20
public ToggleOptionItem iconB; // 0x24
public SkillTemplate skill; // 0x28

// Methods

// RVA: 0x1DDAE0 Offset: 0x1DC6E0 VA: 0x101DDAE0
public SkillAutoUsePanel(SkillTemplate a, int b, ICommandHandler c) {
    skill = a;
    iconA = new ToggleOptionItem("Tự Động Dùng", a.icon_ner, b, c, a);
    iconB = new ToggleOptionItem("Đóng Băng", a.icon_net, b, c, a);
    children = new UIWidget[] { iconA, iconB };
    height = mScreen.ITEM_HEIGHT * 3 - 10;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1DDCC0 Offset: 0x1DC8C0 VA: 0x101DDCC0 Slot: 8
public override void Draw(mGraphics a) {
    mFont.tahoma_7b_dark.drawString(a, skill.name + ":", x + 2, mScreen.ITEM_HEIGHT / 2 + y - 5, 0);
    iconA.Draw(a);
    iconB.Draw(a);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}

// RVA: 0x1DDDF0 Offset: 0x1DC9F0 VA: 0x101DDDF0 Slot: 10
public override void OnKeyPressed(int a) {
    y = a;
    iconA.y = mScreen.ITEM_HEIGHT - 5 + a;
    iconB.y = a - 10 + mScreen.ITEM_HEIGHT * 2;
}

// RVA: 0x1DDE70 Offset: 0x1DCA70 VA: 0x101DDE70 Slot: 9
public override void OnKeyReleased(int a) {
    x = a;
    iconA.x = a + 10;
    iconB.x = a + 10;
}

// RVA: 0x1DDEA0 Offset: 0x1DCAA0 VA: 0x101DDEA0 Slot: 11
public override void OnCommandKey(int a) {
    width = a;
    iconA.OnCommandKey(a);
    iconB.OnCommandKey(a);
}
}


