// GameDialog — MOD X - H TEAM (ModX_Game).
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


public class GameDialog : ICommandHandler // TypeDefIndex
{
// Fields
public static GameDialog instance = new GameDialog(); // 0x0
public bool isVisible; // 0x8
public TField[] buttons; // 0xC
private int x; // 0x10
private int y; // 0x14
private int width; // 0x18
private int height; // 0x1C
private string[] lines; // 0x20
private int scrollIndex; // 0x24
private int selectedIndex; // 0x28
public Command okCommand; // 0x2C
public Command cancelCommand; // 0x30
public Command extraCommand; // 0x34
public ICommandHandler parent; // 0x38
public int commandId; // 0x3C
public object tag; // 0x40

// Methods

// RVA: 0x1DE6B0 Offset: 0x1DD2B0 VA: 0x101DE6B0
static GameDialog() { }

// RVA: 0x1DE650 Offset: 0x1DD250 VA: 0x101DE650
public void Update() {
    TField[] num1 = buttons;
    if (num1 == null) {
        return;
    }
    int var2 = 0;
    int i = 0;
    while (true) {
        if (num1.Length <= var2) {
            return;
        }
        num1 = buttons;
        if (num1[i] != null) {
            num1[i].setPasswordTest();
        }
        i = i + 1;
        var2 = i;
        num1 = buttons;
    }
}

// RVA: 0x1DEF50 Offset: 0x1DDB50 VA: 0x101DEF50
public void show() {
    isVisible = true;
    scrollIndex = 0;
    if (buttons != null && buttons.Length > 0 && buttons[0] != null)
    {
        if (Main.isPC || !GameCanvas.isTouch)
        {
            buttons[0].setFocus(true);
            for (int i = 1; i < buttons.Length; i++)
            {
                if (buttons[i] != null) buttons[i].setFocus(false);
            }
        }
    }
    GameCanvas.keyAsciiPress = 0;
    GameCanvas.clearKeyPressed();
}

// RVA: 0x1DF140 Offset: 0x1DDD40 VA: 0x101DF140
public void SelectOption(int a) {
    if (buttons == null)
    {
        return;
    }
    for (int i = 0; i < buttons.Length; i++)
    {
        if (buttons[i] != null && buttons[i].isFocused)
        {
            buttons[i].keyPressed(a);
            return;
        }
    }
}

// RVA: 0x1DEE20 Offset: 0x1DDA20 VA: 0x101DEE20
public void ShowDialog(int a, ICommandHandler b, string c, object d, List<KeyValuePair<string, int>> e) {
    if (e == null)
    {
        return;
    }
    commandId = a;
    parent = b;
    tag = d;
    selectedIndex = e.Count;
    SetTextAndWidth(c, 200);
    scrollIndex = 0;
    for (int i = 0; i < selectedIndex; i++)
    {
        buttons[i].hintText = e[i].Key;
        buttons[i].keyPressedAny(e[i].Value);
    }
    show();
}

// RVA: 0x1DEDF0 Offset: 0x1DD9F0 VA: 0x101DEDF0
public void ShowMessage(int a, string b) {
    parent = null;
    commandId = 0;
    tag = null;
    selectedIndex = a;
    SetTextAndWidth(b, 0);
    scrollIndex = 0;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public GameDialog() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x1DE5A0 Offset: 0x1DD1A0 VA: 0x101DE5A0
public void Method_Close() {
    isVisible = false;
    parent = null;
    commandId = 0;
    tag = null;
    scrollIndex = 0;
    try {
        if (buttons != null)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] != null)
                {
                    buttons[i].SetText(string.Empty);
                    buttons[i].setFocus(false);
                }
            }
        }
    } catch { }
}

// RVA: 0x1DE880 Offset: 0x1DD480 VA: 0x101DE880
private void SetTextAndWidth(string a, int b) {
    if (b == 0)
    {
        width = GameCanvas.w - 20;
        if (320 < width)
        {
            width = 320;
        }
    }
    else
    {
        width = b;
    }
    if (GameCanvas.w - 20 < width)
    {
        width = GameCanvas.w - 20;
    }
    lines = mFont.tahoma_7b_dark.WrapText(a, width - 20);
    x = (GameCanvas.w - width) / 2;
    buttons = new TField[selectedIndex];
    height = buttons.Length * 35 + (lines.Length + 1) * 20;
    y = GameCanvas.h - (lines.Length + 1) * 20 - height;
    for (int i = 0; i < buttons.Length; i++)
    {
        buttons[i] = new TField();
        buttons[i].hintText = string.Empty;
        buttons[i].x = x + 10;
        buttons[i].y = y + 15 + i * 35 + lines.Length * 20;
        buttons[i].width = width - 20;
        buttons[i].height = mScreen.ITEM_HEIGHT + 2;
        if (i == 0 && (Main.isPC || !GameCanvas.isTouch))
        {
            buttons[0].setFocus(true);
            if (!GameCanvas.isTouch)
            {
                cancelCommand = buttons[0].button_noc;
            }
        }
        else
        {
            buttons[i].setFocus(false);
        }
    }
    okCommand = new Command(mResources.CLOSE, this, 1, null);
    extraCommand = new Command(mResources.OK, this, 2, null);
    if (GameCanvas.isTouch)
    {
        extraCommand.x = GameCanvas.w / 2 + 18;
        okCommand.x = GameCanvas.w / 2 - 85;
        int num = y + 5 + height;
        okCommand.y = num;
        extraCommand.y = num;
    }
}

// RVA: 0x1DEF60 Offset: 0x1DDB60 VA: 0x101DEF60
public void Paint(mGraphics a) {
    PopUp.paintPopUp(a, x, y, width, height, -1, true);
    if (lines != null)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            mFont.tahoma_7b_green2.drawString(a, lines[i], GameCanvas.w / 2, y + i * 20 + 15, mFont.CENTER);
        }
    }
    if (buttons != null)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null)
            {
                buttons[i].DrawIcon(a);
            }
        }
    }
    GameCanvas.paintz.DrawPanel(a, okCommand, extraCommand, cancelCommand);
}

// RVA: 0x1DF1A0 Offset: 0x1DDDA0 VA: 0x101DF1A0
public void Hide() {
    if (buttons != null && buttons.Length > 0)
    {
        if (GameCanvas.boolArray_hfq[2])
        {
            scrollIndex--;
            if (scrollIndex < 0)
            {
                scrollIndex = buttons.Length - 1;
            }
        }
        else if (GameCanvas.boolArray_hfq[8])
        {
            scrollIndex++;
            if (buttons.Length - 1 < scrollIndex)
            {
                scrollIndex = 0;
            }
        }
        if (GameCanvas.boolArray_hfq[2] || GameCanvas.boolArray_hfq[8])
        {
            GameCanvas.clearKeyPressed();
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] == null) continue;
                bool active = (scrollIndex == i);
                buttons[i].setFocus(active);
                if (active && !GameCanvas.isTouch)
                {
                    cancelCommand = buttons[i].button_noc;
                }
            }
        }
        else if (GameCanvas.isPointerClick)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] != null && GameCanvas.isPointer(buttons[i].x, buttons[i].y, buttons[i].width, buttons[i].height))
                {
                    scrollIndex = i;
                    for (int j = 0; j < buttons.Length; j++)
                    {
                        if (buttons[j] != null) buttons[j].setFocus(j == i);
                    }
                    break;
                }
            }
        }
    }
    if (okCommand != null && (GameCanvas.boolArray_hfq[12] || mScreen.ContainsButton(okCommand)))
    {
        okCommand.setType();
        GameCanvas.keyAsciiPress = 0;
        GameCanvas.updateBG();
        GameCanvas.clearKeyPressed();
        return;
    }
    if (cancelCommand != null && (GameCanvas.boolArray_hfq[13] || mScreen.ContainsButton(cancelCommand)))
    {
        cancelCommand.setType();
    }
    if (extraCommand != null)
    {
        int keyIndex = Main.isPC ? 25 : 5;
        if (GameCanvas.boolArray_hfq[keyIndex] || mScreen.ContainsButton(extraCommand))
        {
            extraCommand.setType();
            GameCanvas.keyAsciiPress = 0;
            GameCanvas.updateBG();
            GameCanvas.clearKeyPressed();
            return;
        }
    }
    if (GameCanvas.keyAsciiPress == 0)
    {
        GameCanvas.updateBG();
        GameCanvas.clearKeyPressed();
        return;
    }
    if (buttons != null)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null && buttons[i].isFocused)
            {
                buttons[i].keyPressed(GameCanvas.keyAsciiPress);
                break;
            }
        }
    }
    GameCanvas.keyAsciiPress = 0;
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
}

// RVA: 0x1DE710 Offset: 0x1DD310 VA: 0x101DE710 Slot: 4
public void perform(int a, object b) {
    if (a == 1)
    {
        Method_Close();
        return;
    }
    if (a != 2)
    {
        return;
    }
    if (buttons == null)
    {
        Method_Close();
        return;
    }
    for (int i = 0; i < buttons.Length; i++)
    {
        if (buttons[i] == null) continue;
        string trimmed = buttons[i].text != null ? buttons[i].text.Trim() : string.Empty;
        if (string.IsNullOrEmpty(trimmed))
        {
            GameCanvas.ShowInfo(mResources.vuilongnhapduthongtin);
            return;
        }
        if (buttons[i].inputType == TField.TYPE_NUMERIC)
        {
            long val;
            if (!long.TryParse(trimmed, out val) || val <= 0)
            {
                GameCanvas.ShowInfo(mResources.vuilongnhapduthongtin);
                return;
            }
        }
        buttons[i].text = trimmed;
    }
    if (parent != null)
    {
        parent.perform(commandId, this);
        return;
    }
    ((Service)(object)Service.GetInstance()).sendClientInput(buttons);
    Method_Close();
}
}


