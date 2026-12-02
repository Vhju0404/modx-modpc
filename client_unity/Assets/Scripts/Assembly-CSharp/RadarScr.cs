// RadarScreen — MOD X - H TEAM (ModX_Game).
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


public class RadarScr : mScreen // TypeDefIndex
{
// Fields
public static RadarScr instance; // 0x0
public static bool TYPE_UI; // 0x4
public static SpritePart fraImgFocus; // 0x8
public static SpritePart fraImgFocusNone; // 0xC
public static SpritePart fraEff; // 0x10
private static Image imgUI; // 0x14
private static Image imgUIText; // 0x18
private static Image imgArrow_Left; // 0x1C
private static Image imgArrow_Right; // 0x20
private static Image imgArrow_Down; // 0x24
private static Image imgLock; // 0x28
private static Image imgUse_0; // 0x2C
private static Image imgUse; // 0x30
private static Image imgBack; // 0x34
private static Image imgChange; // 0x38
private static Image imgBar_0; // 0x3C
private static Image imgBar_1; // 0x40
private static Image imgPro_0; // 0x44
private static Image imgPro_1; // 0x48
private static Image[] imgRank; // 0x4C
public static int xUi; // 0x50
public static int yUi; // 0x54
public static int wUi; // 0x58
public static int hUi; // 0x5C
public static int xMon; // 0x60
public static int yMon; // 0x64
public static int xText; // 0x68
public static int yText; // 0x6C
public static int wText; // 0x70
public static int cmyText; // 0x74
public static int hText; // 0x78
public static int yCmd; // 0x7C
public static int[] intArray_mqv; // 0x80
public static int[] intArray_mqw; // 0x84
private static int[][] intArrayArray_mqx; // 0x88
private static int[][] intArrayArray_mqy; // 0x8C
private static int[] intArray_mqz; // 0x90
private int dyArrow; // 0x18
private int[] intArray_mrb; // 0x1C
private int page; // 0x20
private int maxpage; // 0x24
private int indexFocus; // 0x28
public static MyVector list; // 0x94
public static MyVector listUse; // 0x98
private static int num; // 0x9C
private static int numMax; // 0xA0
private Info_RadaScr focus_card; // 0x2C
private int pxx; // 0x30
private int pyy; // 0x34
private int xClip; // 0x38
private int wClip; // 0x3C
private int yClip; // 0x40

// Methods

// RVA: 0x2542F0 Offset: 0x252EF0 VA: 0x102542F0
static RadarScr() { intArray_mqv = new int[0]; intArray_mqw = new int[0]; intArray_mqz = new int[] { -2, -1, 0, 1, 2 }; }

// RVA: 0x2572B0 Offset: 0x255EB0 VA: 0x102572B0
public void SetRadarScr(MyVector a, int b, int c) {
    if (a == null)
    {
        a = new MyVector();
    }
    RadarScr.list = a;
    RadarScr.num = b;
    RadarScr.numMax = c;
    page = 1;
    indexFocus = 2;
    listIndex();
    RadarScr.TYPE_UI = true;
    RadarScr.listUse = new MyVector(string.Empty);
    for (int i = 0; i < RadarScr.list.Size(); i++)
    {
        Info_RadaScr card = (Info_RadaScr)RadarScr.list.Get(i);
        if (card != null)
        {
            if (card.isUse == 1)
            {
                RadarScr.listUse.Add(card);
            }
        }
    }
    if (TYPE_UI)
        maxpage = a.Size() / 5 + (a.Size() % 5 > 0 ? 1 : 0);
    else
        maxpage = RadarScr.listUse.Size() / 5 + (RadarScr.listUse.Size() % 5 > 0 ? 1 : 0);
    if (maxpage < 1)
        maxpage = 1;
}

// RVA: 0x258720 Offset: 0x257320 VA: 0x10258720
private void moveFocus(int a) {
    int[] num1;
    int num2;
    int num3;
  num3 = page;
  num2 = (a == 0 ? 1 : 0) * 2 + -1 + indexFocus;
  num1 = RadarScr.intArray_mqz;
  if (num1.Length <= num2) {
    if (page < maxpage) {
      num2 = 0;
      num3 = num3 + 1;
      goto LAB_102587f8;
    }
    num2 = RadarScr.intArray_mqz.Length - 1;
  }
  if (num2 < 0) {
    if (page < 2) {
      num2 = 0;
    }
    else {
      num2 = RadarScr.intArray_mqz.Length - 1;
      num3 = num3 + -1;
    }
  }
  LAB_102587f8:
  if (num2 != indexFocus) {
    indexFocus = num2;
    RadarScr.cmyText = 0;
    RadarScr.hText = 0;
  }
  if (num3 != page) {
    page = num3;
    listIndex();
  }
  return;
}


// RVA: 0x2577E0 Offset: 0x2563E0 VA: 0x102577E0
public void listIndex() {
    MyVector list_arg = RadarScr.listUse;
    if (RadarScr.TYPE_UI)
    {
        list_arg = RadarScr.list;
    }
    if (list_arg == null)
    {
        return;
    }
    int end = page * 5;
    for (int i = end - 5; i < end; i++)
    {
        if (i >= 0 && i < list_arg.Size())
        {
            object obj = list_arg.Get(i);
            if (obj == null)
            {
                continue;
            }
            RadarScr.intArray_mqz[i - (end - 5)] = ((Info_RadaScr)obj).id;
        }
        else
        {
            RadarScr.intArray_mqz[i - (end - 5)] = -1;
        }
    }
    RadarScr.cmyText = 0;
    RadarScr.hText = 0;
    SoundMn.GetInstance().chatVipToolOption();
}

// RVA: 0x256AC0 Offset: 0x2556C0 VA: 0x10256AC0 Slot: 4
public override void Update() {
    if (TopNotifyBanner.active)
    {
        return;
    }
    if (GameCanvas.isTouch)
    {
        ChatTextField chatBox = ChatTextField.Instance();
        if (chatBox.isShow == false)
        {
            if (GameCanvas.menu.showMenu == false)
            {
                switchToMe();
            }
        }
    }
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x16 : 8])
    {
        GameCanvas.boolArray_hfq[Main.isPC ? 0x16 : 8] = false;
        doKeyText(1);
    }
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x15 : 2])
    {
        GameCanvas.boolArray_hfq[Main.isPC ? 0x15 : 2] = false;
        doKeyText(-1);
    }
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4])
    {
        GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4] = false;
        moveFocus(1);
    }
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6])
    {
        GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6] = false;
        moveFocus(0);
    }
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x19 : 5])
    {
        GameCanvas.boolArray_hfq[Main.isPC ? 0x19 : 5] = false;
        if (focus_card != null)
        {
            ((Service)(object)Service.GetInstance()).requestItemPlayer(1, focus_card.id);
        }
        SoundMn.GetInstance().airShip();
    }
    if (GameCanvas.boolArray_hfq[13])
    {
        GameScr.getNpcTask().UpdateAlt();
        SoundMn.GetInstance().airShip();
    }
    if (GameCanvas.boolArray_hfq[12])
    {
        GameCanvas.boolArray_hfq[12] = false;
        toggleUiMode();
        SoundMn.GetInstance().airShip();
    }
    GameCanvas.clearKeyPressed();
}

// RVA: 0x257200 Offset: 0x255E00 VA: 0x10257200
public static RadarScr GetInstance() {
    if (RadarScr.instance == null)
    {
        RadarScr.instance = new RadarScr();
    }
    return RadarScr.instance;
}

// RVA: 0x2543D0 Offset: 0x252FD0 VA: 0x102543D0
public RadarScr() {
    RadarScr.TYPE_UI = true;
    RadarScr.fraImgFocus = new SpritePart(mSystem.loadImage("/radar/17.png"), 0x1c, 0x1c);
    RadarScr.fraImgFocusNone = new SpritePart(mSystem.loadImage("/radar/3.png"), 0x1e, 0x1e);
    RadarScr.fraEff = new SpritePart(mSystem.loadImage("/radar/23.png"), 0xb, 0xb);
    RadarScr.imgUI = mSystem.loadImage("/radar/0.png");
    RadarScr.imgArrow_Left = mSystem.loadImage("/radar/1.png");
    RadarScr.imgArrow_Right = mSystem.loadImage("/radar/2.png");
    RadarScr.imgUIText = mSystem.loadImage("/radar/17.png");
    RadarScr.imgArrow_Down = mSystem.loadImage("/radar/4.png");
    RadarScr.imgLock = mSystem.loadImage("/radar/5.png");
    RadarScr.imgUse_0 = mSystem.loadImage("/radar/6.png");
    RadarScr.imgRank = new Image[7];
    for (int i = 0; i < 7; i++)
    {
        RadarScr.imgRank[i] = mSystem.loadImage("/radar/" + (i + 7).ToString() + ".png");
    }
    RadarScr.imgUse = mSystem.loadImage("/radar/14.png");
    RadarScr.imgBack = mSystem.loadImage("/radar/15.png");
    RadarScr.imgChange = mSystem.loadImage("/radar/16.png");
    RadarScr.imgUIText = mSystem.loadImage("/radar/18.png");
    RadarScr.imgBar_1 = mSystem.loadImage("/radar/19.png");
    RadarScr.imgPro_0 = mSystem.loadImage("/radar/20.png");
    RadarScr.imgPro_1 = mSystem.loadImage("/radar/21.png");
    RadarScr.imgBar_0 = mSystem.loadImage("/radar/22.png");
    RadarScr.wUi = 200;
    RadarScr.hUi = 0xdb;
    RadarScr.xUi = GameCanvas.hw - (RadarScr.wUi + 0x28) / 2;
    RadarScr.yUi = GameCanvas.hh - RadarScr.hUi / 2;
    RadarScr.xText = RadarScr.xUi + RadarScr.wUi - 0x51;
    RadarScr.yText = RadarScr.yUi + 0x1d;
    RadarScr.wText = 0x78;
    RadarScr.hText = 0x50;
    RadarScr.intArrayArray_mqx = new int[3][];
    RadarScr.intArrayArray_mqx[0] = new int[] { RadarScr.xUi + 0x22, RadarScr.yUi - 0x2a + RadarScr.hUi };
    RadarScr.intArrayArray_mqx[1] = new int[] { (RadarScr.wUi / 2 - RadarScr.imgArrow_Down.getHeight() / 2) + RadarScr.xUi, RadarScr.hUi / 2 + RadarScr.yUi + 0x21 };
    RadarScr.intArrayArray_mqx[2] = new int[] { RadarScr.xUi - 0x29 + RadarScr.wUi, RadarScr.yUi - 0x2a + RadarScr.hUi };
    RadarScr.intArrayArray_mqy = new int[5][];
    RadarScr.intArrayArray_mqy[0] = new int[] { RadarScr.xUi + 0x19, RadarScr.yUi - 0x52 + RadarScr.hUi };
    RadarScr.intArrayArray_mqy[1] = new int[] { RadarScr.xUi + 0x39, RadarScr.yUi - 0x3e + RadarScr.hUi };
    RadarScr.intArrayArray_mqy[2] = new int[] { RadarScr.wUi / 2 + RadarScr.xUi - 0xe, RadarScr.yUi - 0x66 + RadarScr.hUi };
    RadarScr.intArrayArray_mqy[3] = new int[] { RadarScr.xUi - 0x55 + RadarScr.wUi, RadarScr.yUi - 0x3e + RadarScr.hUi };
    RadarScr.intArrayArray_mqy[4] = new int[] { RadarScr.xUi - 0x35 + RadarScr.wUi, RadarScr.yUi - 0x52 + RadarScr.hUi };
    intArray_mrb = new int[2];
    dyArrow = 0;
    RadarScr.xMon = RadarScr.xUi + 0x49;
    RadarScr.yMon = RadarScr.yUi + 5 + RadarScr.hUi / 2;
    RadarScr.yCmd = RadarScr.yUi + RadarScr.hUi - 0x16;
    RadarScr.intArray_mqv = new int[] { RadarScr.wUi / 2 + RadarScr.xUi - 0x58, RadarScr.wUi / 2 + RadarScr.xUi - 8, RadarScr.wUi / 2 + RadarScr.xUi + 0x48 };
    RadarScr.intArray_mqw = new int[3];
    yClip = 0;
    wClip = RadarScr.yText + 0x50;
    RadarScr.list = new MyVector();
    RadarScr.listUse = new MyVector();
    page = 1;
    maxpage = 2;
}

// RVA: 0x258610 Offset: 0x257210 VA: 0x10258610
private void doClickUse(int a) {
  indexFocus = a;
  listIndex();
  return;
}

// RVA: 0x258630 Offset: 0x257230 VA: 0x10258630
private void doKeyText(int a) {
    if (focus_card == null || focus_card.cp == null)
    {
        RadarScr.cmyText = 0;
        return;
    }
    RadarScr.cmyText = RadarScr.cmyText + a * 12;
    if (RadarScr.cmyText < 0)
    {
        RadarScr.cmyText = 0;
    }
    if (focus_card.cp.lim < RadarScr.cmyText)
    {
        RadarScr.cmyText = focus_card.cp.lim;
    }
}

// RVA: 0x258490 Offset: 0x257090 VA: 0x10258490
private void doKeyItem(int a) {
    int num1;
    MyVector vec;
    int num2;
  if (RadarScr.TYPE_UI == false) {
    vec = RadarScr.listUse;
    if (vec == null) return;
    num1 = vec.Size();
    vec = RadarScr.listUse;
  }
  else {
    vec = RadarScr.list;
    if (vec == null) return;
    num1 = vec.Size();
    vec = RadarScr.list;
  }
  if (vec != null) {
    num2 = vec.Size();
    maxpage = (num2 != (num2 / 5) * 5 && -1 < num2 % 5 ? 1 : 0) + num1 / 5;
    if (maxpage < 1) {
      maxpage = 1;
    }
    num2 = page;
    if (a == 0) {
      if (num2 == 1) {
        return;
      }
      num1 = num2 + -1;
      if (num1 < 1) {
        page = 1;
        listIndex();
        return;
      }
    }
    else {
      if (num2 == maxpage) {
        return;
      }
      num1 = num2 + 1;
      if (maxpage < num1) {
        num1 = maxpage;
      }
    }
    if (num1 != num2) {
      page = num1;
      listIndex();
    }
    return;
  }
}

// RVA: 0x2550A0 Offset: 0x253CA0 VA: 0x102550A0 Slot: 8
public override void UpdateAlt() {
    GameScr.hideBattleBar = true;
    base.UpdateAlt();
}

// RVA: 0x2550F0 Offset: 0x253CF0 VA: 0x102550F0 Slot: 9
public override void unLoad() {
    try {
        if (RadarScr.hText < 0x50)
        {
            RadarScr.hText = RadarScr.hText + 4;
            if (0x50 < RadarScr.hText)
            {
                RadarScr.hText = 0x50;
            }
        }
        if (RadarScr.intArray_mqz != null && indexFocus >= 0 && indexFocus < RadarScr.intArray_mqz.Length)
        {
            focus_card = Info_RadaScr.GetInfo(RadarScr.listUse, RadarScr.intArray_mqz[indexFocus]);
            if (RadarScr.TYPE_UI)
            {
                focus_card = Info_RadaScr.GetInfo(RadarScr.list, RadarScr.intArray_mqz[indexFocus]);
            }
        }
        else
        {
            focus_card = null;
        }
        GameScr.getNpcTask().unLoad();
        if (GameCanvas.gameTick % 10 < 6)
        {
            if ((GameCanvas.gameTick & 1) == 0)
            {
                dyArrow = dyArrow - 1;
            }
        }
        else
        {
            dyArrow = 0;
        }
        if (focus_card == null)
        {
            return;
        }
        yClip = focus_card.max_amount > 0 ? RadarScr.imgBar_1.getWidth() * ((focus_card.amount * 100) / focus_card.max_amount) / 100 : 0;
        xClip = (RadarScr.list != null && RadarScr.list.Size() > 0) ? RadarScr.imgPro_1.getHeight() * ((RadarScr.num * 100) / RadarScr.list.Size()) / 100 : 0;

    } catch (Exception e) { UnityEngine.Debug.LogError("-upd-radaScr-null: " + e.ToString()); }
}

// RVA: 0x2554F0 Offset: 0x2540F0 VA: 0x102554F0 Slot: 5
public override void Paint(mGraphics a) {
    try {
        GameScr.getNpcTask().Paint(a);
        a.Translate(-GameScr.camX, -GameScr.camY);
        a.Translate(0, GameCanvas.transY);
        GameScr.preparePaintClip(a);
        a.DrawImageSimple(RadarScr.imgUI, RadarScr.xUi, RadarScr.yUi, 0);
        a.DrawImageSimple(RadarScr.imgPro_0, (RadarScr.wUi / 2 - RadarScr.imgPro_0.getHeight() / 2) + RadarScr.xUi, (RadarScr.yUi - RadarScr.imgPro_0.getWidth() / 2) + -2, 0);
        a.setClip((RadarScr.wUi / 2 - RadarScr.imgPro_0.getHeight() / 2) + RadarScr.xUi + 0xd, (RadarScr.yUi - RadarScr.imgPro_0.getWidth() / 2) + 3, xClip, RadarScr.imgPro_0.getWidth());
        a.DrawImageSimple(RadarScr.imgPro_1, (RadarScr.wUi / 2 - RadarScr.imgPro_0.getHeight() / 2) + RadarScr.xUi + 0xd, (RadarScr.yUi - RadarScr.imgPro_0.getWidth() / 2) + 3, 0);
        GameScr.preparePaintClip(a);
        a.DrawImageSimple(RadarScr.imgChange, RadarScr.intArray_mqv[0], RadarScr.intArray_mqw[0] + RadarScr.yCmd, 0);
        a.DrawImageSimple(RadarScr.imgUse_0, RadarScr.intArray_mqv[1], RadarScr.intArray_mqw[1] + RadarScr.yCmd, 0);
        a.DrawImageSimple(RadarScr.imgBack, RadarScr.intArray_mqv[2], RadarScr.intArray_mqw[2] + RadarScr.yCmd, 0);
        if (RadarScr.TYPE_UI == false)
        {
            a.DrawImageClipFlipped(RadarScr.imgUse, 0, 0, 0x11, 0x11, 1, RadarScr.intArray_mqv[1], RadarScr.intArray_mqw[1] + RadarScr.yCmd, 0);
        }
        else
        {
            a.DrawImageClipFlipped(RadarScr.imgUse, 0, 0, 0x11, 0x11, 0, RadarScr.intArray_mqv[1], RadarScr.intArray_mqw[1] + RadarScr.yCmd, 0);
        }
        if (focus_card != null)
        {
            a.setClip(RadarScr.xUi + 0x1e, RadarScr.yUi + 0xd, RadarScr.wUi + -0x3c, RadarScr.hUi / 2);
            focus_card.paintInfo(a, RadarScr.xMon, RadarScr.yMon);
            GameScr.preparePaintClip(a);
            string text;
            if (focus_card.level < 1)
            {
                text = " ";
            }
            else
            {
                text = "Lv." + focus_card.level.ToString() + " ";
            }
            text = text + focus_card.name;
            mFont.tahoma_7b_yellow.drawString(a, text, RadarScr.wUi / 2 + RadarScr.xUi, RadarScr.yUi + 0xf, 2);
            string text2 = string.Concat(new string[] { "(", focus_card.amount.ToString(), "/", focus_card.max_amount.ToString(), ")" });
            mFont.tahoma_7b_yellow.drawString(a, text2, RadarScr.wUi / 2 + RadarScr.xUi, RadarScr.yUi + 0x1b, 2);
            string text3 = "no." + focus_card.no.ToString();
            mFont.tahoma_7_white.drawString(a, text3, RadarScr.xUi + 0x1e, RadarScr.yText + -2, 0);
            a.DrawImageSimple(RadarScr.imgBar_0, RadarScr.xUi + 0x24, RadarScr.yText + 10, 0);
            a.setClip(RadarScr.xUi + 0x24, wClip - yClip, 7, yClip);
            a.DrawImageSimple(RadarScr.imgBar_1, RadarScr.xUi + 0x24, RadarScr.yText + 10, 0);
            GameScr.preparePaintClip(a);
            if (RadarScr.imgRank != null && focus_card.rank >= 0 && focus_card.rank < RadarScr.imgRank.Length)
            {
                a.DrawImageSimple(RadarScr.imgRank[focus_card.rank], RadarScr.xUi + 0x30, RadarScr.yText + 0xc, 0);
            }
        }
        a.setClip(RadarScr.xText, RadarScr.yText, RadarScr.wText + 5, RadarScr.hText + 8);
        if (focus_card != null)
        {
            a.DrawImageSimple(RadarScr.imgUIText, RadarScr.xText, RadarScr.yText, 0);
        }
        GameScr.preparePaintClip(a);
        a.setClip(RadarScr.xText, RadarScr.yText + 1, RadarScr.wText, RadarScr.hText + 5);
        if (focus_card != null && focus_card.cp != null)
        {
            if (focus_card.cp.stringArray_fzi == null)
            {
                return;
            }
            focus_card.cp.PaintText(a, RadarScr.cmyText);
        }
        GameScr.preparePaintClip(a);
        if (RadarScr.TYPE_UI || RadarScr.listUse.Size() >= 6)
        {
            if (1 < page)
            {
                a.DrawImageSimple(RadarScr.imgArrow_Left, RadarScr.intArrayArray_mqx[0][0], intArray_mrb[0] + RadarScr.intArrayArray_mqx[0][1], 0);
            }
            if (maxpage > page)
            {
                a.DrawImageSimple(RadarScr.imgArrow_Right, RadarScr.intArrayArray_mqx[2][0], intArray_mrb[1] + RadarScr.intArrayArray_mqx[2][1], 0);
            }
        }
        for (int i = 0; ; i++)
        {
            if (RadarScr.intArray_mqz.Length <= i)
            {
                return;
            }
            int yOff = 0;
            int extra = 0;
            int frame = 0;
            if (i == indexFocus)
            {
                yOff = dyArrow;
                extra = -10;
                frame = 1;
                a.DrawImageSimple(RadarScr.imgArrow_Down, RadarScr.intArrayArray_mqy[i][0] + 10, RadarScr.intArrayArray_mqy[i][1] + dyArrow + 0x13, 0);
            }
            Info_RadaScr card = Info_RadaScr.GetInfo(RadarScr.listUse, RadarScr.intArray_mqz[i]);
            if (RadarScr.TYPE_UI)
            {
                card = Info_RadaScr.GetInfo(RadarScr.list, RadarScr.intArray_mqz[i]);
            }
            if (card == null)
            {
                yOff = yOff + -1 + extra + RadarScr.intArrayArray_mqy[i][1];
                RadarScr.fraImgFocusNone.Paint(frame, RadarScr.intArrayArray_mqy[i][0] - 1, yOff, 0, 0, a);
            }
            else
            {
                RadarScr.fraImgFocus.Paint(card.rank, RadarScr.intArrayArray_mqy[i][0], extra + RadarScr.intArrayArray_mqy[i][1] + yOff, 0, 0, a);
                SmallImage.PaintPart(a, card.idIcon, RadarScr.intArrayArray_mqy[i][0] + 0xe, yOff + 0xe + extra + RadarScr.intArrayArray_mqy[i][1], 0, GraphicsAnchors.anchorCenter);
                card.PaintCard(a, RadarScr.intArrayArray_mqy[i][0], RadarScr.intArrayArray_mqy[i][1] + extra + yOff);
                if (card.level == 0)
                {
                    a.DrawImageSimple(RadarScr.imgLock, RadarScr.intArrayArray_mqy[i][0], RadarScr.intArrayArray_mqy[i][1] + extra + yOff, 0);
                }
                if (i == indexFocus)
                {
                    RadarScr.fraImgFocus.Paint(7, RadarScr.intArrayArray_mqy[i][0], extra + RadarScr.intArrayArray_mqy[i][1] + yOff, 0, 0, a);
                }
                if (card.isUse == 1)
                {
                    yOff = extra + RadarScr.intArrayArray_mqy[i][1] + yOff;
                    frame = 8;
                    RadarScr.fraImgFocus.Paint(frame, RadarScr.intArrayArray_mqy[i][0], yOff, 0, 0, a);
                }
            }
        }

    } catch (Exception e) { UnityEngine.Debug.LogError("-pnt-radaScr-null: " + e.ToString()); }
}

// RVA: 0x257B90 Offset: 0x256790 VA: 0x10257B90
private void switchToMe() {
    if (GameCanvas.isPointerDown == false)
    {
        RadarScr.intArray_mqw[0] = 0;
        RadarScr.intArray_mqw[1] = 0;
        RadarScr.intArray_mqw[2] = 0;
        intArray_mrb[0] = 0;
        intArray_mrb[1] = 0;
    }
    else
    {
        for (int i = 0; i < 5; i++)
        {
            if (GameCanvas.isPointer(RadarScr.intArrayArray_mqy[i][0], RadarScr.intArrayArray_mqy[i][1], 0x1e, 0x1e))
            {
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick && i != indexFocus)
                {
                    indexFocus = i;
                    listIndex();
                }
            }
        }
        if (GameCanvas.isPointer(RadarScr.intArrayArray_mqx[0][0] - 5, RadarScr.intArrayArray_mqx[0][1] - 5, 0x14, 0x14))
        {
            if (GameCanvas.bRun)
            {
                intArray_mrb[0] = 1;
            }
            if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
            {
                doKeyItem(0);
                intArray_mrb[0] = 0;
            }
        }
        if (GameCanvas.isPointer(RadarScr.intArrayArray_mqx[2][0] - 5, RadarScr.intArrayArray_mqx[2][1] - 5, 0x14, 0x14))
        {
            if (GameCanvas.bRun)
            {
                intArray_mrb[1] = 1;
            }
            if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
            {
                doKeyItem(1);
                intArray_mrb[1] = 0;
            }
        }
        for (int i = 0; ; i++)
        {
            if (RadarScr.intArray_mqv.Length <= i)
            {
                break;
            }
            if (GameCanvas.isPointer(RadarScr.intArray_mqv[i] - 5, RadarScr.yCmd - 5, 0x14, 0x14))
            {
                if (GameCanvas.bRun)
                {
                    RadarScr.intArray_mqw[i] = 1;
                }
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                {
                    doCommandAction(i);
                    RadarScr.intArray_mqw[i] = 0;
                }
            }
        }
    }
    if (GameCanvas.isPointer(RadarScr.xText, 0, RadarScr.wText, RadarScr.yText + RadarScr.hText))
    {
        if (GameCanvas.isPointerSelect == false)
        {
            pyy = 0;
        }
        else
        {
            if (pyy == 0)
            {
                pyy = GameCanvas.py;
            }
            pxx = pyy - GameCanvas.py;
            if (pxx != 0)
            {
                RadarScr.cmyText = RadarScr.cmyText + pxx;
                pyy = GameCanvas.py;
            }
            if (RadarScr.cmyText < 0)
            {
                RadarScr.cmyText = 0;
            }
            if (focus_card != null && focus_card.cp != null && focus_card.cp.lim < RadarScr.cmyText)
            {
                RadarScr.cmyText = focus_card.cp.lim;
            }
        }
    }
}

// RVA: 0x2583A0 Offset: 0x256FA0 VA: 0x102583A0
private void doCommandAction(int a) {
    if (a == 0)
    {
        toggleUiMode();
    }
    else if (a == 1)
    {
        if (focus_card != null)
        {
            ((Service)(object)Service.GetInstance()).requestItemPlayer(1, focus_card.id);
        }
    }
    else if (a == 2)
    {
        GameScr.getNpcTask().UpdateAlt();
    }
    SoundMn.GetInstance().airShip();
}

// RVA: 0x2575F0 Offset: 0x2561F0 VA: 0x102575F0
public static void SetMode(int a, int b) {
  RadarScr.num = a;
  RadarScr.numMax = b;
  return;
}

// RVA: 0x257650 Offset: 0x256250 VA: 0x10257650
public static void Refresh() {
    RadarScr.listUse = new MyVector(string.Empty);
    if (RadarScr.list == null)
    {
        return;
    }
    int i = 0;
    while (true)
    {
        if (RadarScr.list.Size() <= i)
        {
            return;
        }
        Info_RadaScr card = (Info_RadaScr)RadarScr.list.Get(i);
        if (card != null)
        {
            if (card.isUse == 1)
            {
                RadarScr.listUse.Add(card);
            }
        }
        i = i + 1;
    }
}

// RVA: 0x2579F0 Offset: 0x2565F0 VA: 0x102579F0
private void toggleUiMode() {
    int num1;
    MyVector num2v;
    int num2i;
  RadarScr.TYPE_UI = RadarScr.TYPE_UI == false;
  page = 1;
  indexFocus = 0;
  if (RadarScr.TYPE_UI == false) {
    num2v = RadarScr.listUse;
      num1 = num2v.Size();
      num2v = RadarScr.listUse;
        num2i = num2v.Size();
    LAB_10257b2a:
        maxpage = num1 / 5 + (num1 % 5 > 0 ? 1 : 0);
        listIndex();
        RadarScr.hText = 0;
        return;
  }
  else {
    num2v = RadarScr.list;
      num1 = num2v.Size();
      num2v = RadarScr.list;
        num2i = num2v.Size();
        maxpage = num1 / 5 + (num1 % 5 > 0 ? 1 : 0);
        listIndex();
        RadarScr.hText = 0;
        return;
  }
}

}


