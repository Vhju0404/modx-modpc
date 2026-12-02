// LuckySpinPanel — MOD X - H TEAM (ModX_Game).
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


public class CrackBallScr : mScreen, ICommandHandler, ITextListener // TypeDefIndex
{
// Fields
public static CrackBallScr instance; // 0x0
private MotionPoint[] listBall; // 0x18
private byte step; // 0x1C
private byte typePrice; // 0x1D
private int rO; // 0x20
private int xO; // 0x24
private int yO; // 0x28
private int angle; // 0x2C
private int iAngle; // 0x30
private int iDot; // 0x34
private int yTo; // 0x38
private int indexSelect; // 0x3C
private int indexSkillSelect; // 0x40
private int numTicket; // 0x44
private int xP; // 0x48
private int yP; // 0x4C
private int wP; // 0x50
private int hP; // 0x54
private int price; // 0x58
private int cost; // 0x5C
private int countFr; // 0x60
private int countKame; // 0x64
private int frame; // 0x68
private int vp; // 0x6C
private int[] intArray_gsh; // 0x70
private int[] intArray_gsi; // 0x74
private int[] intArray_gsj; // 0x78
private int[] intArray_gsk; // 0x7C
private short[] shortArray_gsl; // 0x80
private long timeStart; // 0x88
private long timeKame; // 0x90
private bool isKame; // 0x98
private bool isCanSkill; // 0x99
private bool isSendSv; // 0x9A
private short idTicket; // 0x9C
private static int ySkill; // 0x4
private static int[] intArray_gst; // 0x8
private static SpritePart fraImgKame; // 0xC
private static SpritePart fraImgKame_1; // 0x10
private static SpritePart fraImgKame_2; // 0x14
private static Image imgX; // 0x18
private static Image imgReplay; // 0x1C
private byte[] byteArray_gsz; // 0xA0
private byte[] byteArray_gta; // 0xA4
public static bool isAutoCrackBall; // 0x20
public static int autoSpinCount; // 0x24
public long lastTouchTime; // 0xA8
public string[] stringArray_gte; // 0xB0

// Methods

// RVA: 0x36D7D0 Offset: 0x36C3D0 VA: 0x1036D7D0
private byte NextPrize() {
    if (listBall == null)
    {
        return 0;
    }
    byte count = 0;
    int i = 0;
    while (listBall.Length > i)
    {
        byte prev = count;
        MotionPoint mp = listBall[i];
        i = i + 1;
        if (mp == null)
        {
            continue;
        }
        count = (byte)(prev + 1);
        if (!mp.isMoving)
        {
            count = prev;
        }
    }
    return (byte)(count - CurrentPrize());
}

// RVA: 0x36B030 Offset: 0x369C30 VA: 0x1036B030 Slot: 5
public override void Paint(mGraphics a) {
    try {
        int i = 0;
        int charX = 0;
        int partW = 0;
        int stripIdx = 0;
        GameScr gc = GameScr.getNpcTask();
        if (gc != null)
        {
            gc.Paint(a);
            if (a != null)
            {
                a.Translate(-GameScr.camX, -GameScr.camY);
                a.Translate(0, GameCanvas.transY);
                i = 0;
                while (listBall != null)
                {
                    if (listBall.Length <= i)
                    {
                        i = 0;
                        goto LAB_1036b2d0;
                    }
                    MotionPoint mp = listBall[i];
                    if (mp == null) break;
                    if (mp.isActive)
                    {
                        if (mp.targetY - 0x14 < mp.y)
                        {
                            a.DrawImageSimple(TileMap.image_nqz, mp.x, mp.targetY + 7, mGraphics.HCENTER | mGraphics.VCENTER);
                        }
                    }
                    i = i + 1;
                }
            }
        }
        goto LAB_1036c0d8;
        LAB_1036b2d0:
        {
            if (listBall == null) goto LAB_1036c0d8;
            if (listBall.Length <= i)
            {
                if (!isKame) goto LAB_1036b5df;
                if (fraImgKame == null) goto LAB_1036b52e;
                Char ch = Char.GetChar();
                if (ch != null)
                {
                    charX = ch.cx;
                    if (fraImgKame != null)
                    {
                        partW = fraImgKame.frameWidth;
                        stripIdx = 0;
                        goto LAB_1036b450;
                    }
                }
                goto LAB_1036c0d8;
            }
            MotionPoint mp = listBall[i];
            if (mp == null) goto LAB_1036c0d8;
            if (mp.isActive)
            {
                SmallImage.PaintPart(a, mp.range, mp.x, mp.y, 0, mGraphics.HCENTER | mGraphics.VCENTER);
            }
            i = i + 1;
            goto LAB_1036b2d0;
        }
        LAB_1036b450:
        {
            if (fraImgKame == null) goto LAB_1036c0d8;
            if (GameCanvas.w / fraImgKame.frameWidth + 1 <= stripIdx) goto LAB_1036b52e;
            Char ch = Char.GetChar();
            if (ch == null) goto LAB_1036c0d8;
            if (fraImgKame == null) goto LAB_1036c0d8;
            fraImgKame.Paint(frame, ((charX - partW) - 0x1c) - (partW - 1) * stripIdx, (ch.cy - fraImgKame.frameHeight / 2) - 10, 0, 0, a);
            stripIdx = stripIdx + 1;
            goto LAB_1036b450;
        }
        LAB_1036b52e:
        {
            if (fraImgKame_1 != null)
            {
                Char c1 = Char.GetChar();
                if (c1 == null) goto LAB_1036c0d8;
                int cx = c1.cx;
                if (fraImgKame_1 == null) goto LAB_1036c0d8;
                int pw = fraImgKame_1.frameWidth;
                Char c2 = Char.GetChar();
                if (c2 == null) goto LAB_1036c0d8;
                if (fraImgKame_1 == null) goto LAB_1036c0d8;
                fraImgKame_1.Paint(frame, (cx - pw) - 0xf, (c2.cy - fraImgKame_1.frameHeight / 2) - 0xc, 0, 0, a);
            }
        }
        LAB_1036b5df:
        {
            GameScr.preparePaintClip(a);
            int w = GameCanvas.w;
            a.SetGray(0xce5e0c);
            a.FillRect(w - 0xf0, 0, 0xf0, 0xf);
            a.DrawImageSimple(Panel.imgXu, w - 0xe5, 8, 3);
            a.DrawImageSimple(Panel.imgLuong, w - 0x96, 7, 3);
            mFont font = mFont.tahoma_7_yellow;
            Char ch = Char.GetChar();
            if (ch != null)
            {
                string s = string.Concat(ch.luongStr, string.Empty);
                if (font != null)
                {
                    font.drawStringBorder(a, s, w - 0xd8, 2, mFont.LEFT, mFont.tahoma_7_grey);
                    ch = Char.GetChar();
                    if (ch != null)
                    {
                        s = string.Concat(ch.luongKhoaStr, string.Empty);
                        if (font != null)
                        {
                            font.drawStringBorder(a, s, w - 0x8c, 2, mFont.LEFT, mFont.tahoma_7_grey);
                            a.DrawImageSimple(Panel.imgLuongKhoa, w - 0x5a, 8, 3);
                            ch = Char.GetChar();
                            if (ch != null)
                            {
                                s = string.Concat(ch.cName, string.Empty);
                                if (font != null)
                                {
                                    font.drawStringBorder(a, s, w - 0x50, 2, mFont.LEFT, mFont.tahoma_7_grey);
                                    a.DrawImageSimple(Panel.imgTicket, w - 0x28, 8, 3);
                                    s = string.Concat(numTicket.ToString(), string.Empty);
                                    if (font != null)
                                    {
                                        font.drawStringBorder(a, s, w - 0x1e, 2, mFont.LEFT, mFont.tahoma_7_grey);
                                        if (step < 4)
                                        {
                                            int w2 = GameCanvas.w;
                                            a.SetGray(0xb49f84);
                                            a.FillRect(w2 - 0x8c, 0xf, 0x8c, 0xf);
                                            Image img;
                                            int ix;
                                            int iy;
                                            if (typePrice == 0)
                                            {
                                                iy = 0x17;
                                                img = Panel.imgXu;
                                                ix = w2 - 0x77;
                                            }
                                            else
                                            {
                                                a.DrawImageSimple(Panel.imgLuongKhoa, w2 - 0x77, 0x16, 3);
                                                iy = 0x16;
                                                img = Panel.imgLuong;
                                                ix = w2 - 0x7a;
                                            }
                                            a.DrawImageSimple(img, ix, iy, 3);
                                            mFont font2 = mFont.tahoma_7_red;
                                            string s2 = string.Concat(" -", cost.ToString());
                                            if (font2 == null) goto LAB_1036c0d8;
                                            font2.drawStringBorder(a, s2, w2 - 0x6e, 0x11, mFont.LEFT, mFont.tahoma_7_grey);
                                            a.DrawImageSimple(Panel.imgTicket, w2 - 0x3c, 0x16, 3);
                                            byte cp = CurrentPrize();
                                            s2 = string.Concat(" -", cp.ToString());
                                            if (font2 == null) goto LAB_1036c0d8;
                                            font2.drawStringBorder(a, s2, w2 - 0x32, 0x11, mFont.LEFT, mFont.tahoma_7_grey);
                                        }
                                        if (intArray_gst != null)
                                        {
                                            a.DrawImageCentered(GameScr.dl_huz, intArray_gst[0], ySkill, 0);
                                            if (indexSkillSelect == 0)
                                            {
                                                if (intArray_gst == null) goto LAB_1036c0d8;
                                                a.DrawImageCentered(GameScr.dl_hva, intArray_gst[0], ySkill, 0);
                                            }
                                            if (step < 3)
                                            {
                                                if (intArray_gst == null) goto LAB_1036c0d8;
                                                SmallImage.PaintPart(a, 0x21c, intArray_gst[0] + 0xe, ySkill + 0xe, 0, GraphicsAnchors.anchorCenter);
                                            }
                                            else
                                            {
                                                if (intArray_gst == null) goto LAB_1036c0d8;
                                                a.DrawImageSimple(imgX, intArray_gst[0] + 4, ySkill + 4, 0);
                                            }
                                            if (intArray_gst != null)
                                            {
                                                a.DrawImageCentered(GameScr.dl_huz, intArray_gst[1], ySkill, 0);
                                                if (indexSkillSelect == 1)
                                                {
                                                    if (intArray_gst == null) goto LAB_1036c0d8;
                                                    a.DrawImageCentered(GameScr.dl_hva, intArray_gst[1], ySkill, 0);
                                                }
                                                if (intArray_gst != null)
                                                {
                                                    a.DrawImageSimple(imgReplay, intArray_gst[1] + 4, ySkill + 4, 0);
                                                    if (step < 4)
                                                    {
                                                        goto LAB_1036be3e;
                                                    }
                                                    else
                                                    {
                                                        if (GameCanvas.paintz != null)
                                                        {
                                                            GameCanvas.paintz.DrawBoxSmall(xP, yP, wP, hP, a);
                                                            int bx = GameCanvas.hw;
                                                            if (shortArray_gsl != null)
                                                            {
                                                                int j = 0;
                                                                while (shortArray_gsl != null)
                                                                {
                                                                    if (shortArray_gsl.Length <= j) goto LAB_1036be3e;
                                                                    short sv = shortArray_gsl[j];
                                                                    SmallImage.PaintPart(a, (int)sv, j * 0x1e + (bx - (shortArray_gsl.Length * 0x10 - shortArray_gsl.Length)) + 5, yP + 10, 0, 0);
                                                                    j = j + 1;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return;
        }
        LAB_1036be3e:
        {
            if (intArray_gst != null)
            {
                a.DrawImageCentered(GameScr.dl_huz, intArray_gst[2], ySkill, 0);
                if (indexSkillSelect == 2)
                {
                    if (intArray_gst == null) goto LAB_1036c0d8;
                    a.DrawImageCentered(GameScr.dl_hva, intArray_gst[2], ySkill, 0);
                }
                mFont font3 = mFont.tahoma_7b_red;
                string s3;
                if (!isAutoCrackBall)
                {
                    s3 = "Auto";
                }
                else
                {
                    s3 = "Stop";
                }
                if (intArray_gst != null)
                {
                    if (font3 != null)
                    {
                        font3.drawStringBorder(a, s3, intArray_gst[2] + 0x10, ySkill + 8, 2, mFont.tahoma_7b_dark);
                        if (autoSpinCount < 1)
                        {
                            return;
                        }
                        string s4 = NinjaUtil.getDate2(autoSpinCount);
                        if (intArray_gst != null)
                        {
                            if (font3 != null)
                            {
                                font3.drawStringBorder(a, s4, intArray_gst[2] + 0xf, ySkill - 0xc, 2, mFont.tahoma_7b_dark);
                                return;
                            }
                        }
                    }
                }
            }
            return;
        }
        LAB_1036c0d8:
        return;

    } catch (Exception) { }
}

// RVA: 0x369E00 Offset: 0x368A00 VA: 0x10369E00 Slot: 9
public override void unLoad() {
    try {
        cost = NextPrize() * price;
        checkNumTicket();
        GameScr.getNpcTask().unLoad();
        if (isAutoCrackBall)
        {
            if (GameCanvas.gameTick % 0x14 == 0)
            {
                Service svc = (Service)(object)Service.GetInstance();
                byte cnt = (byte)autoSpinCount;
                if (autoSpinCount >= 7)
                {
                    cnt = 7;
                }
                svc.sendCrackBall(2, cnt);
                autoSpinCount = autoSpinCount - 7;
                if (autoSpinCount < 1)
                {
                    isAutoCrackBall = false;
                }
            }
        }
        if (timeStart > GameCanvas.timeNow)
        {
            for (int i = 0; i < listBall.Length; i++)
            {
                MotionPoint mp = listBall[i];
                mp.speed = mp.speed + 2;
                if (iDot <= mp.speed)
                {
                    mp.speed = 0;
                }
                mp.x = intArray_gsj[mp.speed];
                mp.y = intArray_gsk[mp.speed];
            }
            return;
        }
        if (step == 0)
        {
            step = 1;
        }
        if (step == 1)
        {
            for (int i = 0; i < listBall.Length; i++)
            {
                MotionPoint mp = listBall[i];
                if (mp.targetY != -999)
                {
                    if (!mp.isMoving)
                    {
                        if (mp.y < mp.targetY)
                        {
                            if (mp.delay < 0)
                            {
                                mp.delay = 0;
                            }
                            if (mp.targetY < mp.y + mp.delay)
                            {
                                mp.y = mp.targetY;
                            }
                            else
                            {
                                mp.y = mp.delay + mp.y;
                            }
                            mp.delay = mp.delay + 1;
                        }
                        else
                        {
                            if (mp.delay > 0)
                            {
                                mp.delay = 0;
                            }
                            mp.y = mp.delay + mp.y;
                            mp.delay = mp.delay - 1;
                        }
                        if (mp.y == mp.targetY)
                        {
                            Effect effect = new Effect(0x13, mp.x - 5, mp.y + 0x19, 2, 1, -1);
                            EffecMn.addEff(effect);
                            SoundMn.GetInstance().CaseAnalog();
                            mp.isMoving = true;
                            if (!isCanSkill)
                            {
                                isCanSkill = true;
                            }
                        }
                    }
                }
            }
        }
        if (step == 2)
        {
            for (int i = 0; i < listBall.Length; i++)
            {
                MotionPoint mp = listBall[i];
                if (!mp.isMoving)
                {
                    if (mp.y > -10)
                    {
                        if (mp.delay > 0)
                        {
                            mp.delay = 0;
                        }
                        mp.y = mp.delay + mp.y;
                        mp.delay = mp.delay - 1;
                        mp.x = mp.x + mp.dir * mp.pointType;
                        mp.pointType = mp.pointType - 3;
                    }
                    if (mp.y == -10)
                    {
                        mp.isActive = false;
                    }
                }
            }
            countFr = countFr + 1;
            if (byteArray_gsz.Length - 1 < countFr)
            {
                isKame = true;
                countFr = byteArray_gsz.Length - 1;
                SoundMn.GetInstance().update();
                if (!isSendSv)
                {
                    if (timeKame < GameCanvas.timeNow)
                    {
                        Service svc2 = (Service)(object)Service.GetInstance();
                        svc2.sendCrackBall(2, (byte)(NextPrize() + CurrentPrize()));
                        isSendSv = true;
                    }
                }
            }
            Char ch = Char.GetChar();
                ch.cf = byteArray_gsz[countFr];
                countKame = countKame + 1;
                if (countKame > 5)
                {
                    countKame = 0;
                }
                frame = byteArray_gta[countKame];
        }
        if (step == 3)
        {
            if (countKame < 6)
            {
                countKame = 5;
            }
            countKame = countKame + 1;
            if (byteArray_gta.Length - 1 < countKame)
            {
                step = 4;
                countKame = byteArray_gta.Length - 1;
                isKame = false;
                int j = 0;
                for (int i = 0; i < listBall.Length; i++)
                {
                    MotionPoint mp = listBall[i];
                    if (mp != null && mp.isMoving)
                    {
                        if (!mp.isArrived)
                        {
                            if (shortArray_gsl != null && j < shortArray_gsl.Length)
                            {
                                mp.range = shortArray_gsl[j];
                            }
                            mp.isArrived = true;
                            j = j + 1;
                        }
                    }
                }
            }
            frame = byteArray_gta[countKame];
        }
        if (step == 4)
        {
            for (int i = 0; i < listBall.Length; i++)
            {
                MotionPoint mp = listBall[i];
                if (mp.isActive)
                {
                    mp.targetX = Char.GetChar().cx;
                }
            }
            step = 5;
        }
        if (step != 5)
        {
            return;
        }
        vp = vp + 1;
        if (yP < GameCanvas.hh / 3)
        {
            if (GameCanvas.hh / 3 < yP + vp)
            {
                yP = GameCanvas.hh / 3;
            }
            else
            {
                yP = yP + vp;
            }
        }
        for (int i = 0; i < listBall.Length; i++)
        {
            MotionPoint mp = listBall[i];
            if (mp.isActive)
            {
                if (mp.x < mp.targetX)
                {
                    if (mp.pointType < 0)
                    {
                        mp.pointType = 0;
                    }
                    if (mp.targetX < mp.x + mp.pointType)
                    {
                        mp.x = mp.targetX;
                    }
                    else
                    {
                        mp.x = mp.x + mp.pointType;
                    }
                    mp.pointType = mp.pointType + 1;
                }
                else
                {
                    if (mp.pointType > 0)
                    {
                        mp.pointType = 0;
                    }
                    mp.x = mp.pointType + mp.x;
                    mp.pointType = mp.pointType - 1;
                }
                if (mp.x == mp.targetX)
                {
                    mp.isActive = false;
                }
            }
        }

    } catch (Exception) { }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 10
public void perform(int a, object b) { }

// RVA: 0x36C140 Offset: 0x36AD40 VA: 0x1036C140 Slot: 4
public override void Update() {
    if (GameCanvas.isTouch)
    {
        if (!ChatTextField.Instance().isShow)
        {
            if (!GameCanvas.menu.showMenu)
            {
                updateKeyTouchControl();
            }
        }
    }
    for (int i = 1; i < 8; i++)
    {
        if (GameCanvas.boolArray_hfq[i])
        {
            GameCanvas.boolArray_hfq[i] = false;
            SetCount(i - 1);
        }
    }
    if (GameCanvas.boolArray_hfq[12])
    {
        GameCanvas.boolArray_hfq[12] = false;
        CalcCost(0);
    }
    if (GameCanvas.boolArray_hfq[13])
    {
        GameCanvas.boolArray_hfq[13] = false;
        if (indexSkillSelect != 1)
        {
            indexSkillSelect = 1;
        }
        else
        {
            GameScr.getNpcTask().fireEffectActive = false;
            GameScr.getNpcTask().UpdateAlt();
        }
    }
    GameCanvas.clearKeyPressed();
}

// RVA: 0x36CE20 Offset: 0x36BA20 VA: 0x1036CE20
private void updateKeyTouchControl() {
    if (GameCanvas.isPointerDown && intArray_gst != null)
    {
        int i = 0;
        while (true)
        {
            if (intArray_gst.Length <= i)
            {
                break;
            }
            if (GameCanvas.isPointer(intArray_gst[i], ySkill, 0x1e, 0x1e))
            {
                if (GameCanvas.isPointerDown)
                {
                    long now = mSystem.CurrentTimeMillis();
                    if (now - lastTouchTime > 1000)
                    {
                        lastTouchTime = mSystem.CurrentTimeMillis();
                        CalcCost(i);
                        return;
                    }
                }
            }
            i = i + 1;
        }
    }
    if (step == 1 && listBall != null)
    {
        if (GameCanvas.isPointerDown)
        {
            for (int i = 0; i < listBall.Length; i++)
            {
                MotionPoint mp = listBall[i];
                if (mp != null && GameCanvas.isPointer(mp.x - GameScr.camX - 0x14, mp.y - GameScr.camY - 10, 0x1e, 0x1e))
                {
                    if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                    {
                        SetCount(i);
                    }
                }
            }
        }
    }
}

// RVA: 0x36D730 Offset: 0x36C330 VA: 0x1036D730
public void SetRewards(short[] a) {
  shortArray_gsl = a;
  step = 3;
  return;
}

// RVA: 0x369D90 Offset: 0x368990 VA: 0x10369D90 Slot: 8
public override void UpdateAlt() {
    GameScr.hideBattleBar = true;
    GameScr.getNpcTask().fireEffectActive = true;
    base.UpdateAlt();
}

// RVA: 0x36D850 Offset: 0x36C450 VA: 0x1036D850
private void checkNumTicket() {
  Char ch = Char.GetChar();
  if (ch == null || ch.arrItemBag == null) {
    return;
  }
  for (int i = 0; i < ch.arrItemBag.Length; i++) {
    Item item = ch.arrItemBag[i];
    if (item != null && item.template != null && item.template.id == idTicket) {
      numTicket = item.quantity;
      return;
    }
  }
}

// RVA: 0x36CBC0 Offset: 0x36B7C0 VA: 0x1036CBC0
private void useSkillCrackBall() {
    int num1;
    int[] num3;
    int[] num4;
    int var2;
    int var5;
    int tmp;
  if (GameCanvas.lowGraphic != false) {
    return;
  }
  if (intArray_gsh == null || intArray_gsi == null || intArray_gsj == null || intArray_gsk == null) {
    return;
  }
  var5 = 0;
  num4 = intArray_gsi;
  while (num4 != null) {
    if (num4.Length <= var5) {
      return;
    }
    tmp = rO;
    num3 = intArray_gsi;
    var2 = angle;
    num1 = Res.cos(var2);
    num1 = num1 * tmp;
    var2 = Res.tan((int)(num1 + (num1 >> 0x1f & 0x3ffU)) >> 10);
    num3[var5] = var2;
    num4 = intArray_gsh;
    tmp = rO;
    num1 = Res.random_Am_0(angle);
    num1 = num1 * tmp;
    var2 = Res.tan((int)(num1 + (num1 >> 0x1f & 0x3ffU)) >> 10);
    num4[var5] = var2;
    num4 = intArray_gsj;
    if (angle < 0x5a) {
      num3 = intArray_gsh;
      tmp = num3[var5] + xO;
      num4[var5] = tmp;
      num3 = intArray_gsi;
      num4 = intArray_gsk;
      tmp = yO - num3[var5];
    }
    else {
      num3 = intArray_gsh;
      if (angle < 0xb4) {
        tmp = xO - num3[var5];
      }
      if (angle < 0x10e) {
        tmp = xO - num3[var5];
      }
      else {
        tmp = num3[var5] + xO;
      }
      num4[var5] = tmp;
      num3 = intArray_gsi;
      num4 = intArray_gsk;
      tmp = angle < 0xb4 ? yO - num3[var5] : num3[var5] + yO;
    }
    num4[var5] = tmp;
    var5 = var5 + 1;
    angle = angle + iAngle;
    num4 = intArray_gsi;
  }
}

// RVA: 0x36D9B0 Offset: 0x36C5B0 VA: 0x1036D9B0 Slot: 11
public void onChatFromMe(string a, string b) {
    try {
        AutoController ac = (AutoController)(object)AutoController.instance;
        string input = ac.bh_jon.tfChat.text;
        if (input == null || string.Equals(input, string.Empty) || string.Equals(a, string.Empty))
        {
            ac.hideChatDialog();
            return;
        }
        if (!string.Equals(ac.bh_jon.strChat, stringArray_gte[0]))
        {
            return;
        }
        int n;
        if (!int.TryParse(ac.bh_jon.tfChat.text, out n) || n < 1)
        {
            GameCanvas.ShowInfo("Số lượt quay không hợp lệ, vui lòng nhập lại!");
            return;
        }
        autoSpinCount = n;
        isAutoCrackBall = true;
        ac.hideChatDialog();

    } catch { GameCanvas.ShowInfo("Số lượt quay không hợp lệ, vui lòng nhập lại!"); }
}

// RVA: 0x36C4C0 Offset: 0x36B0C0 VA: 0x1036C4C0
public void SetPrizes(short[] a, byte b, int c, short d) {
    if (a == null || a.Length == 0)
    {
        return;
    }
        yTo = Char.GetChar().cy - 10;
        rO = GameCanvas.hh / 3 + 10;
        if (rO > 0x32)
        {
            rO = 0x32;
        }
        xO = 0x168;
        GameScr.camX = GameScr.camMaxX / 2;
        iDot = 0xaf;
        angle = 0;
        iAngle = 2;
        yO = GameCanvas.hh / 3 + 0x1e + GameScr.camY;
        intArray_gsh = new int[0xaf];
        intArray_gsi = new int[iDot];
        intArray_gsj = new int[iDot];
        intArray_gsk = new int[iDot];
        useSkillCrackBall();
        listBall = new MotionPoint[a.Length];
        for (int i = 0; i < listBall.Length; i++)
        {
            MotionPoint mp = new MotionPoint();
            listBall[i] = mp;
            mp.range = a[i];
            mp.speed = i * 0x19;
            mp.targetY = -999;
            mp.pointType = Res.random_Am(2, 5);
            mp.dir = Res.random_Am(-1, 2);
            mp.Update();
        }
        isKame = false;
        isCanSkill = false;
        isSendSv = false;
        timeStart = GameCanvas.timeNow + Res.random_Am(1000, 2000);
        step = 0;
        typePrice = b;
        indexSelect = -1;
        indexSkillSelect = -1;
        price = c;
        cost = 0;
        Char.GetChar().moveTo(0x1d6, 0x198, 1);
        Char.GetChar().cDir = 2;
        Char.GetChar().status = 1;
        countFr = 0;
        yP = -hP;
        countKame = 0;
        frame = 0;
        vp = 0;
        idTicket = d;
        numTicket = 0;
        checkNumTicket();
        UpdateAlt();
        SoundMn.GetInstance().hoisinh();
}

// RVA: 0x36CA40 Offset: 0x36B640 VA: 0x1036CA40
private void startAutoCrackBall() {
    int num1;
    int num2;
    int[] var3;
  num2 = GameCanvas.hh / 3 + 10;
  rO = num2;
  if (0x32 < num2) {
    rO = 0x32;
  }
  xO = 0x168;
  GameScr.camX = GameScr.camMaxX / 2;
  num2 = GameScr.camY;
  num1 = GameCanvas.hh;
  iDot = 0xaf;
  angle = 0;
  iAngle = 2;
  yO = num1 / 3 + 0x1e + num2;
  var3 = new int[0xaf];
  intArray_gsh = var3;
  var3 = new int[iDot];
  intArray_gsi = var3;
  var3 = new int[iDot];
  intArray_gsj = var3;
  var3 = new int[iDot];
  intArray_gsk = var3;
  useSkillCrackBall();
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 12
public void stopAutoCrackBall() {
  return;
}

// RVA: 0x36D100 Offset: 0x36BD00 VA: 0x1036D100
private void SetCount(int a) {
    if (listBall == null || a < 0 || a >= listBall.Length || listBall[a] == null)
    {
        return;
    }
    MotionPoint mp = listBall[a];
    if (mp.isMoving)
    {
        return;
    }
    SoundMn.GetInstance().backToRegister();
    long gold;
    if (typePrice == 0)
    {
        gold = Char.GetChar().xu;
    }
    else
    {
        gold = Char.GetChar().GetGold();
    }
    if (numTicket <= CurrentPrize())
    {
        long total = (long)cost + price;
        if (gold < total)
        {
            string msg = mResources.not_enough_money_1 + " " + (typePrice == 0 ? mResources.XU : mResources.LUONG);
            GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            return;
        }
    }
    indexSelect = a;
    mp.targetY = Res.random_Am(-3, 3) + yTo;
}

// RVA: 0x3699B0 Offset: 0x3685B0 VA: 0x103699B0
public CrackBallScr() {
    byteArray_gsz = new byte[] { 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x13, 0x14 };
    byteArray_gta = new byte[] { 0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3 };
    stringArray_gte = new string[] { "Nhập số lượt quay:", "" };
    intArray_gst = new int[3];
    intArray_gst[0] = 0x10;
    ySkill = GameCanvas.h - 0x29;
    intArray_gst[1] = GameCanvas.w - 0x28;
    intArray_gst[2] = intArray_gst[0] + 0x24;
    fraImgKame = new SpritePart(GameCanvas.LoadImage("/e/e_1.png"), 0x1e, 0x1e);
    fraImgKame_1 = new SpritePart(GameCanvas.LoadImage("/e/e_0.png"), 0x44, 0x41);
    fraImgKame_2 = new SpritePart(GameCanvas.LoadImage("/e/e_2.png"), 0x42, 0x46);
    imgReplay = GameCanvas.LoadImage("/e/nut2.png");
    imgX = GameCanvas.LoadImage("/e/nut3.png");
    wP = 0xe6;
    hP = 0x28;
    xP = GameCanvas.hw - 0x73;
    yP = -40;
}

// RVA: 0x36D380 Offset: 0x36BF80 VA: 0x1036D380
private void CalcCost(int a) {
    if (a == 2)
    {
        indexSkillSelect = 2;
        if (isAutoCrackBall)
        {
            isAutoCrackBall = false;
            return;
        }
        AutoController ac = (AutoController)(object)AutoController.instance;
        string title = stringArray_gte[0];
        string msg = NinjaUtil.getDate2(price) + (typePrice == 0 ? " vàng" : " ngọc") + "/1 lượt";
        ac.Connect(this, title, msg, TField.TYPE_NUMERIC);
        return;
    }
    if (indexSkillSelect != a)
    {
        indexSkillSelect = a;
        return;
    }
    if (a == 0)
    {
        if (step < 2)
        {
            byte cur = CurrentPrize();
            byte next = NextPrize();
            if ((next & 0xff) + (uint)cur == 0)
            {
                return;
            }
            step = 2;
            SoundMn.GetInstance().charFall();
            Char ch = Char.GetChar();
            ch.SetAutoSkill(GameScr.sks[13], 0);
            timeKame = GameCanvas.timeNow + Res.random_Am(2000, 3000);
            return;
        }
        if (yP != GameCanvas.hh / 3)
        {
            return;
        }
        Service svc = (Service)(object)Service.GetInstance();
        svc.sendCrackBall(typePrice, 0);
        return;
    }
    if (a != 1)
    {
        return;
    }
    GameScr.getNpcTask().fireEffectActive = false;
    GameScr.getNpcTask().UpdateAlt();
}

// RVA: 0x36D760 Offset: 0x36C360 VA: 0x1036D760
private byte CurrentPrize() {
    if (listBall == null)
    {
        return 0;
    }
    byte count = 0;
    int i = 0;
    while (listBall.Length > i)
    {
        MotionPoint mp = listBall[i];
        i = i + 1;
        if (mp == null)
        {
            continue;
        }
        byte next = (byte)(count + 1);
        if (!mp.isMoving)
        {
            next = count;
        }
        count = next;
    }
    if (numTicket < (int)(uint)count)
    {
        count = (byte)numTicket;
    }
    return count;
}

// RVA: 0x36C450 Offset: 0x36B050 VA: 0x1036C450
public static CrackBallScr Instance() {
    CrackBallScr piVar2;
    CrackBallScr var1;
  piVar2 = CrackBallScr.instance;
  if (piVar2 == null) {
    var1 = null; // ALLOC
    var1 = new CrackBallScr();
    CrackBallScr.instance = var1;
    piVar2 = CrackBallScr.instance;
  }
  return piVar2;
}
}


