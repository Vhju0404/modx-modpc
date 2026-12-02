// Class240CharEntity — MOD X - H TEAM (ModX_Game).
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


public class MagicTree : Npc, ICommandHandler // TypeDefIndex
{
// Fields
public static Image pea; // 0x0
public int id; // 0x688
public int level; // 0x68C
public int x; // 0x690
public int y; // 0x694
public int currPeas; // 0x698
public int remainPeas; // 0x69C
public int maxPeas; // 0x6A0
public string strInfo; // 0x6A4
public string displayName; // 0x6A8
public int timeToRecieve; // 0x6AC
public bool isUpdate; // 0x6B0
public int[] peaOffsetsX; // 0x6B4
public int[] peaOffsetsY; // 0x6B8
private int num; // 0x6BC
public PopUp p; // 0x6C0
public bool isUpdateTree; // 0x6C4
public static bool isPaint; // 0x4
public bool isPeasEffect; // 0x6C5
public int seconds; // 0x6C8
public long last; // 0x6D0
public long cur; // 0x6D8
private bool waitToUpdate; // 0x6E0
private int wPopUp; // 0x6E4

// Methods

// RVA: 0x1F3840 Offset: 0x1F2440 VA: 0x101F3840
public MagicTree(int a, int b, int c, int d, int e, int f) : base(a, b, c, d, e, f) {
    p = new PopUp(string.Empty, 0, 0);
    p.command = new Command(null, this, 1, null);
    PopUp.Register(p);
}

// RVA: 0x1F3FF0 Offset: 0x1F2BF0 VA: 0x101F3FF0 Slot: 10
public override void paint(mGraphics a) {
    if (id == 0)
    {
        return;
    }
    SmallImage.PaintPart(a, id, cx, cy, 0, GraphicsAnchors.anchorBottomCenter);
    bool drawIcon = false;
    bool showName = false;
    if (Char.GetChar().npcFocus == null)
    {
        showName = true;
    }
    else if (!Char.GetChar().npcFocus.Equals(this))
    {
        showName = true;
    }
    else
    {
        drawIcon = true;
    }
    if (drawIcon)
    {
        a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, cx, cy - SmallImage.intMatrix_nfa[id][4] - 1, mGraphics.HCENTER | mGraphics.BOTTOM);
    }
    if (showName && displayName != null)
    {
        int baseY = cy - SmallImage.intMatrix_nfa[id][4];
        mFont.tahoma_7b_white.DrawTextAligned(a, displayName, cx, baseY - 0x10, mFont.CENTER, mFont.tahoma_7_grey.id);
        mFont.tahoma_7b_white.DrawTextAligned(a, displayName, cx, baseY - 0x11, mFont.CENTER, 0);
    }
    if (drawIcon && displayName != null)
    {
        int baseY2 = cy - SmallImage.intMatrix_nfa[id][4];
        mFont.tahoma_7b_white.DrawTextAligned(a, displayName, cx, baseY2 - 0x13, mFont.CENTER, mFont.tahoma_7_grey.id);
        mFont.tahoma_7b_white.DrawTextAligned(a, displayName, cx, baseY2 - 0x14, mFont.CENTER, 0);
    }
    try
    {
        for (int i = 0; i < currPeas; i++)
        {
            a.DrawImageSimple(MagicTree.pea, cx + peaOffsetsX[i] - SmallImage.intMatrix_nfa[id][3] / 2, peaOffsetsY[i] + cy - SmallImage.intMatrix_nfa[id][4], 0);
        }
    }
    catch (Exception)
    {
    }
    if (eff0Frame < 0)
    {
        return;
    }
    if (eff0 == null)
    {
        return;
    }
    if (cTypePk != 0)
    {
        return;
    }
    EffectInfoPaint part = eff0.arrEfInfo[eff0Frame];
    SmallImage.PaintPart(a, part.idImg, cx + part.dx, part.dy + cy - 0xf, 0, mGraphics.HCENTER | mGraphics.VCENTER);
    if ((GameCanvas.gameTick & 1) == 0)
    {
        eff0Frame = eff0Frame + 1;
        if (eff0.arrEfInfo.Length <= eff0Frame)
        {
            eff0Frame = 0;
        }
    }
}

// RVA: 0x1F3990 Offset: 0x1F2590 VA: 0x101F3990 Slot: 11
public override void searchItem() {
    p.isPaint = isPaint;
    cur = mSystem.CurrentTimeMillis();
    if (cur - last > 999)
    {
        seconds = seconds - 1;
        last = cur;
        if (seconds < 0)
        {
            seconds = 0;
        }
    }
    if (isUpdate == false)
    {
        if (currPeas < maxPeas && seconds == 0)
        {
            waitToUpdate = true;
        }
    }
    else if (seconds == 0)
    {
        isUpdate = false;
        waitToUpdate = true;
    }
    if (waitToUpdate && (wPopUp = wPopUp + 1) == 0x14)
    {
        wPopUp = 0;
        waitToUpdate = false;
        ((Service)(object)Service.GetInstance()).sendTreeUpdate((sbyte)2);
    }
    if (peaOffsetsX == null)
    {
        num = 0;
    }
    else
    {
        num = peaOffsetsX.Length * currPeas / maxPeas;
    }
    if (isUpdateTree)
    {
        isUpdateTree = false;
        if ((seconds < 0 || (maxPeas <= currPeas && (seconds < 0 || isUpdate == false))) && isPeasEffect == false)
        {
            if (currPeas == maxPeas && isUpdate == false)
            {
                p.SetLines(new string[2] { mResources.can_harvest, string.Concat(currPeas.ToString(), "/", maxPeas.ToString()) }, cx, cy - SmallImage.intMatrix_nfa[id][4] - 0x14);
            }
        }
        else
        {
            p.SetLines(new string[2]
            {
                (isUpdate == false) ? string.Concat(currPeas.ToString(), "/", maxPeas.ToString()) : mResources.UPGRADING,
                NinjaUtil.FormatInt(seconds)
            }, cx, cy - SmallImage.intMatrix_nfa[id][4] - 0x14);
        }
    }
    if (seconds >= 0 && (currPeas < maxPeas || isUpdate))
    {
        string[] curLines = p.lines;
        curLines[curLines.Length - 1] = NinjaUtil.FormatInt(seconds);
    }
    if (isPeasEffect)
    {
        p.isPaint = false;
        uint idx = (uint)(currPeas - 1);
        int elem = peaOffsetsX[idx];
        int[] mat = SmallImage.intMatrix_nfa[id];
        
        if (idx >= (uint)peaOffsetsY.Length)
        {
        }
        int[] mat2 = SmallImage.intMatrix_nfa[id];
        
        ServerEffect.addServerEffect(0x62, elem - mat[3] / 2 + cx, peaOffsetsY[idx] - mat2[4] + cy, 1);
        currPeas = currPeas - 1;
        if ((GameCanvas.gameTick & 1) == 0)
        {
            SoundMn.GetInstance().stopFly();
        }
        if (currPeas == remainPeas)
        {
            p.isPaint = true;
            isUpdateTree = true;
            isPeasEffect = false;
        }
    }
    base.searchItem();
}

// RVA: 0x1F3960 Offset: 0x1F2560 VA: 0x101F3960 Slot: 12
public void perform(int a, object b) {
  if (a == 1) {
    Service.GetInstance().updateCaption((sbyte)(1));
  }
  return;
}

// RVA: 0x1F37A0 Offset: 0x1F23A0 VA: 0x101F37A0
static MagicTree() { pea = GameCanvas.LoadImage("/mainImage/myTexture2dhatdau.png"); isPaint = true; }
}


