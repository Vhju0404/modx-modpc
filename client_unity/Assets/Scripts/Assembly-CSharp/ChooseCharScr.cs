// MainMenuScreen — MOD X - H TEAM (ModX_Game).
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


public class ChooseCharScr : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public Command[] vc_players; // 0x18
public static PlayerData[] playerData; // 0x0
private int cf; // 0x1C
private int[] intArray_gcg; // 0x20
private int focus; // 0x24
private int[] intArray_gci; // 0x28
private int[] intArray_gcj; // 0x2C
private int offsetY; // 0x30
private int offsetX; // 0x34

// Methods

// RVA: 0x34D870 Offset: 0x34C470 VA: 0x1034D870 Slot: 5
public override void Paint(mGraphics a) {
    GameCanvas.PaintMenu(a);
    try
    {
        PopUp.paintPopUp(a, intArray_gcj[0] - 10, intArray_gcj[1], intArray_gcj[2] + 20, intArray_gcj[3], 0xFFFFFF, true);
        if (vc_players != null)
        {
            for (int i = 0; i < vc_players.Length; i++)
            {
                vc_players[i].paint(a);
            }
        }
        if (ChooseCharScr.playerData != null)
        {
            for (int i = 0; i < ChooseCharScr.playerData.Length; i++)
            {
                PlayerData rec = ChooseCharScr.playerData[i];
                PopUp.paintPopUp(a, intArray_gcg[i] - 20, offsetY + intArray_gci[i], intArray_gcj[2], 60, 0xFFFFFF, false);
                int[][] frameSet = Char.intArrayArrayArray_fqp[cf];
                PartImage entryA = GameScr.parts[rec.headId].entries_mjb[frameSet[0][0]];
                SmallImage.PaintPart(a, entryA.id, entryA.dx + frameSet[0][1] + intArray_gcg[i], (entryA.dy - frameSet[0][2]) + intArray_gci[i], 0, 0);
                PartImage entryB = GameScr.parts[rec.legId].entries_mjb[frameSet[1][0]];
                SmallImage.PaintPart(a, entryB.id, entryB.dx + frameSet[1][1] + intArray_gcg[i], (entryB.dy - frameSet[1][2]) + intArray_gci[i], 0, 0);
                PartImage entryC = GameScr.parts[rec.bodyId].entries_mjb[frameSet[2][0]];
                SmallImage.PaintPart(a, entryC.id, entryC.dx + frameSet[2][1] + intArray_gcg[i], (entryC.dy - frameSet[2][2]) + intArray_gci[i], 0, 0);
                mFont font = focus == i ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_dark;
                font.drawString(a, rec.name_mks, intArray_gcg[i] - 25 + intArray_gcj[2], offsetY + intArray_gci[i], 1);
                string levelText = string.Concat(mResources.power_point, " ", Res.FormatLong(rec.value_mkw));
                font.drawString(a, levelText, intArray_gcg[i] - 25 + intArray_gcj[2], intArray_gci[i] + offsetY + font.GetFontHeight(), 1);
                levelText = string.Concat(mResources.power_point, " ", Res.FormatLong(rec.value_mkw));
                font.drawString(a, levelText, intArray_gcg[i] - 25 + intArray_gcj[2], intArray_gci[i] + offsetY + font.GetFontHeight(), 1);
            }
        }
    }
    catch (Exception ex)
    {
        GameCanvas.debug(ex.StackTrace, 0);
    }
    base.Paint(a);
}

// RVA: 0x34D4C0 Offset: 0x34C0C0 VA: 0x1034D4C0 Slot: 8
public override void UpdateAlt() {
    ServerListScreen.isWait = false;
    Char.isLoadingMap = false;
    LoginScr.isContinueToLogin = false;
    ServerListScreen.waitToLogin = false;
    GameScr.getNpcTask().updateChatVip();
    base.UpdateAlt();
}

// RVA: 0x34D5B0 Offset: 0x34C1B0 VA: 0x1034D5B0 Slot: 9
public override void unLoad() {
    cf = 2 < GameCanvas.gameTick % 10 ? 1 : 0;
    for (int i = 0; i < vc_players.Length; i++)
    {
        Command cmd = vc_players[i];
        cmd.isFocus = false;
        if (GameCanvas.isPointer(cmd.x, cmd.y, cmd.w, cmd.h))
        {
            if (GameCanvas.bRun)
            {
                cmd.isFocus = true;
            }
            if (GameCanvas.isPointerClick)
            {
                cmd.setType();
            }
        }
    }
    for (int i = 0; i < intArray_gcg.Length; i++)
    {
        if (GameCanvas.isPointer(intArray_gcg[i] + offsetX, intArray_gci[i] + offsetY, intArray_gcj[2], 0x3C))
        {
            if (GameCanvas.bRun)
            {
                focus = i;
                break;
            }
            if (GameCanvas.isPointerClick)
            {
                GameCanvas.ClearDialog();
            }
        }
    }
    base.unLoad();
}

// RVA: 0x34D250 Offset: 0x34BE50 VA: 0x1034D250
public ChooseCharScr() {
    int[] num1;
    int[] var2;
    num1 = new int[2];
    if (num1 == null) return;
    num1[0] = GameCanvas.w / 2 - 100;
    num1[1] = GameCanvas.w / 2 - 100;
    intArray_gcg = num1;
    var2 = new int[2];
    intArray_gci = var2;
    num1 = new int[4];
    if (num1 == null) return;
    num1[0] = GameCanvas.w / 2 - 0x96;
    num1[1] = GameCanvas.h / 2 - 100;
    num1[2] = 300;
    num1[3] = 200;
    intArray_gcj = num1;
    offsetY = unchecked((int)0xffffffdd);
    offsetX = unchecked((int)0xffffffdd);
}

// RVA: 0x34D3E0 Offset: 0x34BFE0 VA: 0x1034D3E0 Slot: 10
public void perform(int a, object b) {
    if (a == 1) {
        if (focus != -1) {
            GameCanvas.CloseDialog();
            Service service = Service.GetInstance();
            PlayerData[] playerData = ChooseCharScr.playerData;
            if (playerData == null || focus < 0 || focus >= playerData.Length) return;
            PlayerData player = playerData[focus];
            if (player == null) return;
            if (service == null) return;
            service.addPartyAccept(player.id_mkr);
            return;
        }
    }
    else if (a == 2) {
        GameCanvas gameCanvas = GameCanvas.instance;
        if (gameCanvas == null) return;
        gameCanvas.doResetToLoginScr(GameCanvas.serverScr);
        return;
    }
    return;
}

// RVA: 0x34E9B0 Offset: 0x34D5B0 VA: 0x1034E9B0
internal void BuildCommands(byte a) {
    intArray_gcg = new int[a];
    intArray_gci = new int[a];
    for (int i = 0; i < a; i++)
    {
        intArray_gcg[i] = intArray_gcj[0] + 0x14;
        intArray_gci[i] = intArray_gcj[1] + 0x32 + i * 0x46;
    }
    vc_players = new Command[2];
    vc_players[1] = new Command("Vào game", this, 1, null, intArray_gcj[2] + intArray_gcj[0] - 0xA0, intArray_gcj[1] - 0x1E + intArray_gcj[3]);
    vc_players[0] = new Command("Trờ ra", this, 2, null, intArray_gcj[2] + intArray_gcj[0] - 0x50, intArray_gcj[1] - 0x1E + intArray_gcj[3]);
}
}


