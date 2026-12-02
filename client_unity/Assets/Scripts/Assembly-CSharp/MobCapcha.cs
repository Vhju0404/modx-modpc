// CaptchaMobDisplay — MOD X - H TEAM (ModX_Game).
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


public class MobCapcha
{
// Fields
public static Image imgMob; // 0x0
public static int cmtoY; // 0x4
public static int cmy; // 0x8
public static int cmdy; // 0xC
public static int cmvy; // 0x10
public static int cmyLim; // 0x14
public static int cmtoX; // 0x18
public static int cmx; // 0x1C
public static int cmdx; // 0x20
public static bool explode; // 0x24
public static int cmvx; // 0x28
public static bool isCreateMob; // 0x2C
public static int cmxLim; // 0x30
public static int delay; // 0x34
public static int tF; // 0x38
public static bool isAttack; // 0x3C

// Methods

// RVA: 0x202010 Offset: 0x200C10 VA: 0x10202010
public static void init() {
    MobCapcha.imgMob = GameCanvas.LoadImage("/mainImage/myTexture2dmobCapcha.png");
    return;
}

// RVA: 0x2020A0 Offset: 0x200CA0 VA: 0x102020A0
public static void paint(mGraphics a, int b, int c) {
    if (!isAttack)
    {
        if (GameCanvas.gameTick % 3 == 0)
        {
            if (Char.GetChar().cDir == 1)
            {
                cmyLim = (b - GameScr.camX) - 0x14;
            }
            if (Char.GetChar().cDir == -1)
            {
                cmyLim = (b - GameScr.camX) + 0x14;
            }
        }
        cmtoY = (Char.GetChar().cy - GameScr.camY) - 0x28;
    }
    else
    {
        cmvx = cmvx + 1;
        if (cmvx == 5)
        {
            isAttack = false;
            cmvx = 0;
        }
        cmyLim = b - GameScr.camX;
        cmtoY = c - GameScr.camY;
    }
    if (b - GameScr.camX < cmtoX)
    {
        tF = -1;
    }
    else
    {
        tF = 1;
    }
        a.DrawImageSimple(GameScr.dl_hzy, cmtoX, cmy - 0x28, 3);
        PopUp.paintPopUp(a, cmtoX - 0x19, cmy - 0x46, 0x32, 0x14, 0xffffff, false);
        GameScr inst = GameScr.getNpcTask();
            mFont.tahoma_7b_dark.drawString(a, inst.strCapcha, cmtoX, cmy - 0x41, 2);
            if (isCreateMob)
            {
                isCreateMob = false;
                Effect eff = new Effect(0x12, cmtoX + GameScr.camX, GameScr.camY + cmy, 2, 10, -1);
                EffecMn.addEff(eff);
            }
            if (explode)
            {
                explode = false;
                Effect eff = new Effect(0x12, cmtoX + GameScr.camX, GameScr.camY + cmy, 2, 10, -1);
                EffecMn.addEff(eff);
                GameScr.getNpcTask().ku_hwj = null;
                cmyLim = -GameScr.camX;
                cmtoY = -GameScr.camY;
            }
            a.DrawImageClipFlipped(imgMob, 0, delay * 0x28, 0x28, 0x28, tF != 1 ? 2 : 0, cmtoX, (5 < GameCanvas.gameTick % 10 ? 1 : 0) + 3 + cmy, 3);
            if (cmy != cmtoY)
            {
                cmvy = (cmtoY - cmy) * 4;
                cmdy = cmvy + cmdy;
                cmy = (cmdy >> 4) + cmy;
                cmdy = cmdy & 0xf;
            }
            if (cmtoX != cmyLim)
            {
                cmdx = (cmyLim - cmtoX) * 4;
                cmx = cmdx + cmx;
                cmtoX = (cmx >> 4) + cmtoX;
                cmx = cmx & 0xf;
            }
            cmxLim = cmxLim + 1;
            if (cmxLim == 5)
            {
                cmxLim = 0;
                delay = delay + 1;
                if (2 < delay)
                {
                    delay = 0;
                }
            }
            return;
}

// RVA: 0x202790 Offset: 0x201390 VA: 0x10202790
public static void moveCamera() {
    if (cmy != cmtoY)
    {
        cmvy = (cmtoY - cmy) * 4;
        cmdy = cmvy + cmdy;
        cmy = (cmdy >> 4) + cmy;
        cmdy = cmdy & 0xf;
    }
    if (cmtoX != cmyLim)
    {
        cmdx = (cmyLim - cmtoX) * 4;
        cmx = cmdx + cmx;
        cmtoX = (cmx >> 4) + cmtoX;
        cmx = cmx & 0xf;
    }
    cmxLim = cmxLim + 1;
    if (cmxLim == 5)
    {
        cmxLim = 0;
        delay = delay + 1;
        if (2 < delay)
        {
            delay = 0;
        }
    }
}
}


