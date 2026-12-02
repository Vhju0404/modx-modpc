// BombingCharEntry — MOD X - H TEAM (ModX_Game).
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


public class BombingCharEntry : UIWidget // TypeDefIndex
{
// Fields
public Char targetChar; // 0x20
public int charId; // 0x24
public long startTime; // 0x28
public long endTime; // 0x30

// Methods

// RVA: 0x1BF1C0 Offset: 0x1BDDC0 VA: 0x101BF1C0
public BombingCharEntry(int a, int b) {
    charId = a;
    width = 0x8c;
    height = 10;
    x = 0x19;
    startTime = TimeUtils.GetCurrentTimeMillis();
    endTime = startTime + b;
}

// RVA: 0x1BF640 Offset: 0x1BE240 VA: 0x101BF640
public long GetRemainingSeconds() {
    if (targetChar == null)
    {
        return 0;
    }
    return targetChar.cMaxHP;
}

// RVA: 0x1BF210 Offset: 0x1BDE10 VA: 0x101BF210 Slot: 8
public override void Draw(mGraphics a) {
    long remaining = endTime - startTime;
    if (remaining <= 0)
    {
        return;
    }
    string timerText = string.Concat("<color=red>(", TimeUtils.FormatDurationFull(remaining), "s) </color>");
    string s1;
    string s2;
    string s3;
    string s4;
    if (targetChar != null)
    {
        if (targetChar.cFlag != 0 && targetChar.cFlag != -1)
        {
            if (targetChar.cFlag < CharStatusPanel.statusColors.Length)
            {
                a.SetColorWithAlpha(CharStatusPanel.statusColors[(int)targetChar.cFlag], 255.0f);
                a.FillRect((x - height) - 1, y + 1, height - 2, height - 2);
            }
        }
        string mid = string.Concat(timerText, " <color=yellow>", targetChar.currStrLevel, "</color>");
        string line2 = string.Concat(mid, " <color=red>bom ", NinjaUtil.getDate2(targetChar.cMaxHP), " HP</color>");
        string range;
        if (System.Math.Abs(Char.GetChar().cx - targetChar.cx) <= 900)
        {
            range = "- trong tầm";
        }
        else
        {
            range = "- ngoài tầm";
        }
        s1 = line2;
        s2 = " <color=yellow>";
        s3 = range;
        s4 = "</color>";
    }
    else
    {
        s1 = timerText;
        s2 = " <color=yellow> CharID ";
        s3 = charId.ToString();
        s4 = "</color> <color=red> đang bom</color>";
    }
    string text = string.Concat(s1, s2, s3, s4);
    string cleaned = System.Text.RegularExpressions.Regex.Replace(text, "<.*?>", "");
    mFont.tahoma_7_grey.drawString(a, cleaned, x, y + 1, 0);
    mFont.tahoma_7_red.drawString(a, text, x, y, 0);
}

// RVA: 0x1BF150 Offset: 0x1BDD50 VA: 0x101BF150
public BombingCharEntry(Char a, int b) {
    targetChar = a;
    charId = a.cID;
    width = 0x8c;
    height = 10;
    x = 0x19;
    startTime = TimeUtils.GetCurrentTimeMillis();
    endTime = startTime + b;
}

// RVA: 0x1BF670 Offset: 0x1BE270 VA: 0x101BF670 Slot: 7
public override void OnAction() {
    Char ch = Char.GetChar();
    ch.eProtect = null;
    GameCanvas.resetBg();
    Char target = GameScr.GetCharById(charId);
    if (target != null)
    {
        Char self = Char.GetChar();
        if (self.charFocus != target)
        {
            ((AutoController)(object)AutoController.instance).UntrackChar(target);
            return;
        }
        else
        {
            ((AutoController)(object)AutoController.instance).TrackChar(target);
            return;
        }
    }
}
}


