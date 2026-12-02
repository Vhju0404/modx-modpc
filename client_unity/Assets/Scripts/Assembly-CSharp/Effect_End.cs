// EffectEntity — MOD X - H TEAM (ModX_Game).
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


public class Effect_End
{
// Fields
private MyVector VecEffEnd = new MyVector("EffectEnd VecEffEnd"); // 0x8
public SpritePart fraImgEff; // 0xC
public byte[] byteArray_hai = new byte[10]; // 0x10
public byte[] byteArray_haj = new byte[10]; // 0x14
public int skillId; // 0x18
public int effectType; // 0x1C
public float scale; // 0x20
public int subType; // 0x24
public int randRange; // 0x28
public int duration; // 0x2C
public int interval; // 0x30
public int ticksPerFrame; // 0x34
public int x; // 0x38
public int y; // 0x3C
public int width; // 0x40
public int height; // 0x44
public int direction; // 0x48
public int flip; // 0x4C
public int effId; // 0x50
public int tick; // 0x54
public int frameIdxSub; // 0x58
public int frameIdxSub2; // 0x5C
public int offsetY; // 0x60
public int posX; // 0x64
public int posY; // 0x68
public int riseStep; // 0x6C
public int maxHeight; // 0x70
public int maxValue; // 0x74
public int minY; // 0x78
public int phase; // 0x7C
public int yOffset; // 0x80
public short liveTime; // 0x84
public long time; // 0x88
public bool isRemove; // 0x90
public bool isAddSub; // 0x91
public Char charUse; // 0x94
public SpriteEffect[] listObj; // 0x98
public SpriteEffect target; // 0x9C
public static short[][] shortArrayArray_hbx; // 0x0
public byte[] byteArray_hcc = new byte[] { 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13 }; // 0xA0
public byte[] byteArray_hcd = new byte[] { 0, 0, 2, 1, 1, 2, 0, 0, 2, 1, 1, 2, 0, 0, 2, 1, 1, 2, 0, 0, 2, 1, 1, 2 }; // 0xA4
public byte[] byteArray_hce = new byte[] { 2, 2, 3, 3, 3, 4, 5, 5, 5, 5, 5, 1, 0, 0, 0, 0, 0, 7, 6, 6, 6, 6, 6, 2 }; // 0xA8
private int radius; // 0xAC
private int angle; // 0xB0
private int startAngle; // 0xB4
private int angleStep; // 0xB8
private int pointCount; // 0xBC
private int[] intArray_hck; // 0xC0
private int[] intArray_hcl; // 0xC4
private int[] intArray_hcm; // 0xC8
private int[] intArray_hcn; // 0xCC
public static int[][] intArrayArray_hco; // 0x4
private int[] intArray_hcp; // 0xD0
private int starPattern; // 0xD4
private int minDist; // 0xD8
private int maxDist; // 0xDC
private SpritePart[] fra_skill; // 0xE0

// Methods

// RVA: 0x37A190 Offset: 0x378D90 VA: 0x1037A190
public Effect_End(int a, int b, int c, Char d, SpriteEffect e, int f, short g, short h, float i) {
    tick = 0;
    phase = 0;
    effectType = a;
    subType = b;
    skillId = c;
    scale = i;
    charUse = d;
    if (d != null)
    {
        if (d.FindCostume(0x4F1))
        {
            if (effectType == 0x15 || effectType == 0x16 || effectType == 0x17)
            {
                d.cx = d.cx + d.cDir * 10;
            }
            else if (effectType == 0x12 || effectType == 0x13 || effectType == 0x14)
            {
                d.cx = d.cx + d.cDir * -15;
            }
            else
            {
                d.cx = d.cx + d.cDir * 15;
            }
        }
        x = d.cx;
        y = d.cy;
        direction = d.cDir;
        flip = d.cDir != -1 ? 0 : 2;
    }
    target = e;
    effId = f;
    time = mSystem.CurrentTimeMillis();
    liveTime = g;
    randRange = h;
    isRemove = false;
    isAddSub = false;
    ticksPerFrame = 4;
    upd_End_String();
    setDotStar();
}

// RVA: 0x37C920 Offset: 0x37B520 VA: 0x1037C920
private void InitFrames() {
    x = charUse.cx + charUse.cDir * 20;
    interval = liveTime / 15;
    if (target == null)
    {
        isRemove = true;
        return;
    }
    int i = 0;
    while (true)
    {
        SpriteEffect eff = new SpriteEffect();
        eff.sprite_mnl = fra_skill[0];
        eff.spriteAlt_mnm = fra_skill[2];
        eff.x = x;
        eff.y = y;
        eff.targetX = target.x;
        eff.targetY = target.y;
        if (0 < randRange)
        {
            eff.targetX = Res.randomSigned(0, randRange) + eff.targetX;
            eff.targetY = Res.randomSigned(0, randRange) + eff.targetY;
        }
        maxValue = Res.random_Am(9, 12);
        if (i == 14)
        {
            eff.sprite_mnl = fra_skill[1];
            eff.spriteAlt_mnm = fra_skill[3];
            eff.targetX = target.x;
            eff.targetY = target.y;
            maxValue = 9;
        }
        eff.isStarted = false;
        eff.hasReachedTarget = false;
        eff.isFinished = false;
        eff.SetDirection(maxValue);
        VecEffEnd.Add(eff);
        i = i + 1;
        if (14 < i)
        {
            return;
        }
    }
}

// RVA: 0x37A620 Offset: 0x379220 VA: 0x1037A620
public static void setSoundSkill_END(int a, int b, int c) {
    try {
        Res.atan(3);
    } catch (Exception ex) {
        Res.err("ERR setSoundSkill_END: " + ex.ToString());
    }
  return;
}

// RVA: 0x37ADB0 Offset: 0x3799B0 VA: 0x1037ADB0
public void update() {
    tick++;
    try
    {
    switch (effectType)
    {
        case 0:
        case 1:
        case 2:
        {
            int oldBg = posY;
            x = GameCanvas.hw;
            y = oldBg;
            if (duration < tick) isRemove = true;
            offsetY++;
            if (offsetY > 0xF) offsetY = 0xF;
            if (offsetY + posY < maxHeight)
            {
                posY += offsetY;
                return;
            }
            posY = maxHeight;
            if (!isAddSub)
            {
                isAddSub = true;
                if (subType != -1)
                {
                    GameScr.SpawnEffect(subType, 0, 0, x, y, effId, 0, -1, null, scale);
                    return;
                }
            }
            return;
        }
        case 3:
            upd_LINE_IN();
            return;
        case 9:
            upd_End_Rock();
            return;
        case 10:
        case 11:
        {
            int i = 0;
            while (VecEffEnd != null)
            {
                if (VecEffEnd.Size() <= i)
                {
                    if (tick < duration) return;
                    isRemove = true;
                    return;
                }
                SpriteEffect se = (SpriteEffect)VecEffEnd.Get(i);
                if (se == null) break;
                se.Update();
                if (se.y < minY)
                {
                    VecEffEnd.RemoveAt(i);
                    i--;
                }
                i++;
            }
            break;
        }
        case 16:
        case 17:
                if (liveTime > 0)
                {
                    if (GameCanvas.timeNow - time < (long)liveTime) return;
                    isRemove = true;
                    return;
                }
                if (fra_skill != null && fra_skill[0] != null)
                {
                    if (tick < fra_skill[0].frameCount * ticksPerFrame) return;
                    isRemove = true;
                    return;
                }
                break;
        case 18:
        case 19:
        case 20:
        {
            if (charUse != null)
            {
                x = charUse.cx;
                y = charUse.cy + 0xD;
            }
            if (liveTime < 1)
            {
                if (byteArray_hai == null)
                {
                    if (fra_skill != null && fra_skill[0] != null)
                    {
                        if (tick < fra_skill[0].frameCount * ticksPerFrame) return;
                        isRemove = true;
                        return;
                    }
                    break;
                }
                if (tick <= byteArray_hai.Length) return;
                isRemove = true;
                return;
            }
            if (GameCanvas.timeNow - time < (long)liveTime) return;
            isRemove = true;
            return;
        }
        case 21:
        case 22:
        case 23:
        {
            if (charUse != null)
            {
                if (effectType == 0x15)
                {
                    x = charUse.cx + charUse.cDir * -3;
                    y = charUse.cy;
                }
                else if (effectType == 0x16)
                {
                    x = charUse.cx + charUse.cDir * 0x14;
                    y = charUse.cy - 4;
                }
                else
                {
                    x = charUse.cx;
                    y = effectType == 0x17 ? charUse.cy - 0x32 : charUse.cy;
                }
            }
                if (liveTime > 0)
                {
                    if (GameCanvas.timeNow - time < (long)liveTime) return;
                    isRemove = true;
                    return;
                }
                if (fra_skill != null && fra_skill[0] != null)
                {
                    if (tick < fra_skill[0].frameCount * ticksPerFrame) return;
                    isRemove = true;
                    return;
                }
                break;
        }
        case 24:
        {
            frameIdxSub2++;
            width += 0x14;
            if (maxValue < width) width = maxValue;
            if (charUse != null)
            {
                x = charUse.cx + 10;
                y = charUse.cy - 3;
                if (direction == -1)
                {
                    x = charUse.cx - width - 10;
                }
                if (!isAddSub)
                {
                    if (GameCanvas.timeNow - time >= (long)liveTime)
                    {
                        tick = 0;
                        byteArray_hai = new byte[] { 2, 2, 2, 3, 3, 3 };
                        isAddSub = true;
                    }
                }
                if (byteArray_hai != null)
                {
                    if (tick <= byteArray_hai.Length - 1) return;
                    if (!isAddSub)
                    {
                        tick = 0;
                        return;
                    }
                    isRemove = true;
                    return;
                }
            }
            break;
        }
        case 25:
            upd_Gong();
            return;
        case 26:
            upd_Sub();
            return;
    }
    }
    catch (Exception ex)
    {
        Res.Log("ERR update: " + ex.ToString());
        isRemove = true;
    }
}

// RVA: 0x37BC90 Offset: 0x37A890 VA: 0x1037BC90
public void removeEff() {
  isRemove = 1 != 0;
  return;
}

// RVA: 0x37F180 Offset: 0x37DD80 VA: 0x1037F180
private void upd_End_String() {
    int imgId = 0;
    int[] arrA = null;
    int[] arrB = null;
    switch (effectType)
    {
        case 0x10:
            imgId = 0x1A;
            if (subType == 0)
            {
                arrA = new int[] { 7 };
                arrB = new int[] { 0x1C };
            }
            if (subType == 1)
            {
                arrA = new int[] { 2 };
                arrB = new int[] { 0x17 };
            }
            break;
        case 0x11:
            imgId = 0x19;
            arrA = new int[] { 2 };
            arrB = new int[] { 0x10 };
            break;
        case 0x12:
            imgId = 0x18;
            arrA = new int[1];
            arrB = new int[] { 9 };
            break;
        case 0x13:
            imgId = 0x19;
            arrA = new int[1];
            arrB = new int[] { 0xE };
            break;
        case 0x14:
            imgId = 0x1A;
            arrA = new int[1];
            arrB = new int[] { 0x15 };
            break;
        case 0x15:
            imgId = 0x18;
            arrA = new int[] { 1 };
            arrB = new int[] { 10 };
            break;
        case 0x16:
            imgId = 0x19;
            arrA = new int[] { 1 };
            arrB = new int[] { 0xF };
            break;
        case 0x17:
            imgId = 0x1A;
            arrA = new int[] { 1 };
            arrB = new int[] { 0x16 };
            break;
        case 0x18:
            imgId = 0x18;
            arrA = new int[] { 2, 3, 4 };
            arrB = new int[] { 11, 12, 13 };
            break;
        case 0x19:
            imgId = 0x19;
            arrA = new int[] { 3, 4, 5, 6 };
            arrB = new int[] { 17, 18, 19, 20 };
            break;
        case 0x1A:
        {
            imgId = 0x1A;
            int v = 0;
            int lv = 0;
            if (subType == 0)
            {
                v = 4;
                lv = 0x19;
            }
            else if (subType == 1)
            {
                v = 5;
                lv = 0x1A;
            }
            else if (subType == 2)
            {
                v = 6;
                lv = 0x1B;
            }
            arrA = new int[] { v, 3 };
            arrB = new int[] { lv, 0x18 };
            break;
        }
    }
    if (arrA == null || arrB == null) return;
    fra_skill = new SpritePart[arrA.Length];
    for (int i = 0; i < arrA.Length; i++)
    {
        string[] parts = new string[6];
        parts[0] = "Skills_";
        parts[1] = imgId.ToString();
        parts[2] = "_";
        parts[3] = skillId.ToString();
        parts[4] = "_";
        parts[5] = arrA[i].ToString();
        string path = string.Concat(parts);
        SpritePart sp = mSystem.getFraImage(path);
        sp = new SpritePart(arrB[i]);
        fra_skill[i] = sp;
    }
}

// RVA: 0x37EDA0 Offset: 0x37D9A0 VA: 0x1037EDA0
private void applyMafubaSeal(bool a) {
    if (listObj == null || intArray_hcm == null || intArray_hcn == null)
    {
        return;
    }
    int u = 0;
    while (u < listObj.Length && u < intArray_hcm.Length && u < intArray_hcn.Length)
    {
        if (listObj[u] != null)
        {
            if (listObj[u].targetType == 0)
            {
                Mob mob = GameScr.GetEntityById(listObj[u].targetId);
                if (mob != null)
                {
                    mob.isMafuba = a;
                    mob.isHide = false;
                    mob.xMFB = intArray_hcm[u];
                    mob.yMFB = intArray_hcn[u];
                }
            }
            else
            {
                Char chr = Char.GetChar();
                if (chr == null || chr.cID != listObj[u].targetId)
                {
                    chr = GameScr.GetCharById(listObj[u].targetId);
                }
                if (chr != null)
                {
                    chr.useAltPaintPos = a;
                    chr.canPaintName = false;
                    chr.altPaintX = intArray_hcm[u];
                    chr.altPaintY = intArray_hcn[u];
                }
            }
        }
        u = u + 1;
    }
}

// RVA: 0x3795E0 Offset: 0x3781E0 VA: 0x103795E0
static Effect_End() {
    shortArrayArray_hbx = new short[29][]
    {
        new short[3] { 68, 264, 4 },
        new short[3] { 30, 120, 4 },
        new short[3] { 66, 280, 4 },
        new short[3] { 0, 0, 1 },
        new short[3] { 111, 68, 2 },
        new short[3] { 90, 68, 2 },
        new short[3] { 125, 68, 2 },
        new short[3] { 47, 282, 6 },
        new short[3] { 10, 40, 4 },
        new short[3] { 92, 525, 7 },
        new short[3] { 62, 372, 6 },
        new short[3] { 80, 352, 4 },
        new short[3] { 80, 352, 4 },
        new short[3] { 80, 352, 4 },
        new short[3] { 72, 240, 3 },
        new short[3] { 20, 42, 3 },
        new short[3] { 65, 160, 4 },
        new short[3] { 50, 300, 6 },
        new short[3] { 84, 168, 2 },
        new short[3] { 90, 540, 6 },
        new short[3] { 180, 900, 6 },
        new short[3] { 62, 186, 3 },
        new short[3] { 34, 80, 4 },
        new short[3] { 140, 560, 4 },
        new short[3] { 64, 600, 6 },
        new short[3] { 36, 200, 5 },
        new short[3] { 35, 200, 5 },
        new short[3] { 50, 250, 5 },
        new short[3] { 50, 240, 6 }
    };
    intArrayArray_hco = new int[3][]
    {
        new int[3] { 0xF8E020, 0xF8B048, 0xFFFFFF },
        new int[3] { 0x6B8000, 0xC0EE78, 0xFFFFFF },
        new int[3] { 0x24BBFF, 0xB6E8FF, 0xFFFFFF }
    };
}

// RVA: 0x37C3B0 Offset: 0x37AFB0 VA: 0x1037C3B0
private void pnt_End_String(mGraphics a) {
    int i = 0;
    while (i < VecEffEnd.Size())
    {
        SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
        if (eff != null && (-1 < eff.tickCount - eff.startTick) && (eff.sprite_mnl != null) && (eff.sprite_mnl.frameCount > 0))
        {
            eff.sprite_mnl.PaintTransformed(((eff.tickCount - eff.startTick) / 3) % eff.sprite_mnl.frameCount, eff.x, eff.y, 0, 3, a, scale);
        }
        i = i + 1;
    }
}

// RVA: 0x37C770 Offset: 0x37B370 VA: 0x1037C770
private void pnt_FireWork(mGraphics a) {
    if (fra_skill == null || fra_skill.Length < 3 || byteArray_hai == null || tick < 0 || tick >= byteArray_hai.Length)
    {
        return;
    }
    a.setClip(x, y - height / 2, width, height);
    paintBeam(a, fra_skill[0], fra_skill[1], fra_skill[2], byteArray_hai[tick], x, y, maxValue);
    GameCanvas.paint_ios_bg(a);
    if (direction != -1)
    {
        return;
    }
    if (fra_skill[0] == null)
    {
        return;
    }
    fra_skill[0].PaintTransformed(byteArray_hai[tick], (width - fra_skill[0].frameWidth) + x, (y - fra_skill[0].frameHeight / 2) + -1, 2, 0, a, scale);
    return;
}

// RVA: 0x37D470 Offset: 0x37C070 VA: 0x1037D470
private void upd_Skill_Kamex10() {
    int var5 = 0;
    while (true)
    {
        if (intArray_hcl.Length <= var5)
        {
            return;
        }
        if (0x167 < angle)
        {
            angle = angle + -0x168;
        }
        if (angle < 0)
        {
            angle = angle + 0x168;
        }
        intArray_hcl[var5] = Res.tan(Res.cos(angle) * radius / 1024);
        intArray_hck[var5] = Res.tan(Res.random_Am_0(angle) * radius / 1024);
        if (angle < 0x5A)
        {
            intArray_hcm[var5] = intArray_hck[var5] + x;
            intArray_hcn[var5] = y - intArray_hcl[var5];
        }
        else if (angle < 0xB4)
        {
            intArray_hcm[var5] = x - intArray_hck[var5];
            intArray_hcn[var5] = y - intArray_hcl[var5];
        }
        else if (angle < 0x10E)
        {
            intArray_hcm[var5] = x - intArray_hck[var5];
            intArray_hcn[var5] = intArray_hcl[var5] + y;
        }
        else
        {
            intArray_hcm[var5] = intArray_hck[var5] + x;
            intArray_hcn[var5] = intArray_hcl[var5] + y;
        }
        var5++;
        angle -= angleStep;
    }
}

// RVA: 0x37C610 Offset: 0x37B210 VA: 0x1037C610
private void set_Skill_Destroy() {
    frameIdxSub2++;
    width += 0x14;
    if (maxValue < width) width = maxValue;
    x = charUse.cx + 10;
    y = charUse.cy - 3;
    if (direction == -1)
    {
        x = charUse.cx - width - 10;
    }
    if (!isAddSub)
    {
        if (GameCanvas.timeNow - time >= (long)liveTime)
        {
            tick = 0;
            byteArray_hai = new byte[] { 2, 2, 2, 3, 3, 3 };
            isAddSub = true;
        }
    }
    if (byteArray_hai.Length - 1 < tick)
    {
        if (isAddSub)
        {
            isRemove = true;
            return;
        }
        tick = 0;
    }
    return;
}

// RVA: 0x37BEF0 Offset: 0x37AAF0 VA: 0x1037BEF0
private void upd_Skill_Destroy() {
    int count = Res.random_Am(3, 5);
    duration = 90;
    int i = 0;
    if (0 < count)
    {
        do
        {
            SpriteEffect eff = new SpriteEffect();
            eff.x = Res.randomExceptZero(4) + x;
            eff.y = Res.randomExceptZero(5) + y;
            if (subType == 0)
            {
                eff.startTick = Res.atan(10);
                eff.x = ((i & 1) * 2 + -1) * Res.atan(Effect_End.shortArrayArray_hbx[5][0] / 2) + x;
                eff.y = y - Res.atan(Effect_End.shortArrayArray_hbx[5][1] / 2);
                eff.sprite_mnl = new SpritePart(7);
            }
            VecEffEnd.Add(eff);
            i = i + 1;
        }
        while (i < count);
    }
}

// RVA: 0x37DDC0 Offset: 0x37C9C0 VA: 0x1037DDC0
private void paintBeam(mGraphics a, SpritePart b, SpritePart c, SpritePart d, int e, int f, int g, int h) {
    bool flag1;
    int local_c;
    int num2;
    int num3;
    int num4;
  flag1 = false;
  num2 = h;
  if ((b != null) && (d != null)) {
    num2 = (h - b.frameWidth) - d.frameWidth;
    flag1 = true;
  }
  if (0 < num2 && c != null && c.frameWidth > 0) {
    num3 = num2 / c.frameWidth;
    num4 = num3 + 1;
    if (num2 % c.frameWidth < 1) {
      num4 = num3;
    }
    if (direction == -1) {
      local_c = 0;
      if (0 < num4) {
        do {
          if (local_c == num4 + -1) {
            if (flag1) {
              num2 = d.frameWidth + f;
            }
            else {
              num2 = (f - c.frameWidth) + h;
            }
          }
          else {
            if (flag1) {
              num2 = (local_c + 1) * c.frameWidth + d.frameWidth;
            }
            else {
              num2 = c.frameWidth * local_c;
            }
    LAB_1037dfa9:
            num2 = num2 + f;
          }
          c.PaintTransformed(e, num2, g - c.frameHeight / 2, 2, 0, a, scale);
          local_c = local_c + 1;
        } while (local_c < num4);
      }
    }
    else {
      local_c = 0;
      if (0 < num4) {
        do {
          if (local_c == num4 + -1) {
            if (flag1) {
              num2 = (f - c.frameWidth) - d.frameWidth;
            }
            else {
              num2 = f - c.frameWidth;
            }
            num2 = num2 + h;
          }
          else if (flag1) {
            num2 = c.frameWidth * local_c + b.frameWidth + f;
          }
          else {
            num2 = c.frameWidth * local_c + f;
          }
          c.PaintTransformed(e, num2, g - c.frameHeight / 2, 0, 0, a, scale);
          local_c = local_c + 1;
        } while (local_c < num4);
      }
    }
  }
  if (direction == -1) {
    if (b != null) {
      b.PaintTransformed(e, (f - b.frameWidth) + h, g - b.frameHeight / 2, 2, 0, a, scale);
    }
    if (d != null) {
      d.PaintTransformed(e, f, g - d.frameHeight / 2, 2, 0, a, scale);
    }
  }
  else {
    if (b != null) {
      b.PaintTransformed(e, f, g - b.frameHeight / 2, 0, 0, a, scale);
    }
    if (d != null) {
      d.PaintTransformed(e, (f - d.frameWidth) + -1 + h, g - d.frameHeight / 2, 0, 0, a, scale);
      return;
    }
  }
  return;
}

// RVA: 0x37EC70 Offset: 0x37D870 VA: 0x1037EC70
private void pnt_Skill_Destroy(mGraphics a) {
    int i = 0;
    while (i < VecEffEnd.Size())
    {
        SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
        if (fraImgEff != null)
        {
            fraImgEff.PaintTransformed(eff.currentFrame, eff.x, eff.y, 0, mGraphics.VCENTER | mGraphics.HCENTER, a, scale);
        }
        i = i + 1;
    }
}

// RVA: 0x379EB0 Offset: 0x378AB0 VA: 0x10379EB0
public Effect_End(int a, int b, int c, int d, int e, int f, int g, short h, SpriteEffect[] i) {
    tick = 0;
    effectType = a;
    subType = b;
    skillId = c;
    x = d;
    y = e;
    phase = 0;
    effId = f;
    direction = g;
    flip = g != -1 ? 0 : 2;
    time = mSystem.CurrentTimeMillis();
    liveTime = h;
    isRemove = false;
    isAddSub = false;
    ticksPerFrame = 4;
    if (i == null)
    {
        upd_End_String();
        setDotStar();
        return;
    }
    listObj = new SpriteEffect[i.Length];
    for (int idx = 0; idx < i.Length; idx++)
    {
        listObj[idx] = i[idx];
    }
    upd_End_String();
    setDotStar();
}

// RVA: 0x37F8D0 Offset: 0x37E4D0 VA: 0x1037F8D0
private void set_Skill_MaFuba() {
    if (charUse == null)
    {
        return;
    }
    if (effectType == 0x15)
    {
        x = charUse.cx + charUse.cDir * -3;
        y = charUse.cy;
        SoundMn.playSoundById(x, y, SoundMn.KAMEX10_0, SoundMn.volume);
        return;
    }
    if (effectType == 0x16)
    {
        x = charUse.cx + charUse.cDir * 0x14;
        y = charUse.cy + -4;
        SoundMn.playSoundById(x, y, SoundMn.DESTROY_2, SoundMn.volume);
        return;
    }
    x = charUse.cx;
    if (effectType == 0x17)
    {
        y = charUse.cy + -0x32;
        SoundMn.playSoundById(x, y, SoundMn.MAFUBA_2, SoundMn.volume);
        return;
    }
    y = charUse.cy;
}

// RVA: 0x37FA80 Offset: 0x37E680 VA: 0x1037FA80
private void changeAngleStar() {
    if (charUse != null)
    {
        if (effectType == 0x15)
        {
            x = charUse.cx + charUse.cDir * -3;
            y = charUse.cy;
        }
        else if (effectType == 0x16)
        {
            x = charUse.cx + charUse.cDir * 0x14;
            y = charUse.cy + -4;
        }
        else
        {
            x = charUse.cx;
            if (effectType == 0x17)
            {
                y = charUse.cy + -0x32;
            }
            else
            {
                y = charUse.cy;
            }
        }
    }
    if (liveTime < 1)
    {
        if (tick < fra_skill[0].frameCount * ticksPerFrame)
        {
            return;
        }
        isRemove = true;
        return;
    }
    if (GameCanvas.timeNow - time < (long)liveTime)
    {
        return;
    }
    isRemove = true;
}

// RVA: 0x37A770 Offset: 0x379370 VA: 0x1037A770
public void setDotStar() {
    try
    {
    setSoundSkill_END(x, y, effectType);
    switch (effectType)
    {
        case 0:
        case 1:
        case 2:
            fraImgEff = new SpritePart(effectType + 4);
            duration = 100;
            offsetY = 10;
            posY = 0;
            isAddSub = false;
            maxHeight = GameCanvas.h / 3 + 10;
            return;
        case 3:
            upd_Skill_Destroy();
            return;
        case 9:
            starPattern = subType;
            posX = x * 1000;
            posY = y * 1000;
            duration = Res.random_Am(4, 6);
            maxValue = 5;
            minDist = 10;
            maxDist = 0x14;
            create_Star_Line_In(5, 10, 0x14, 0);
            return;
        case 10:
        case 11:
            set_End_Rock();
            return;
        case 16:
        case 17:
            if (effectType == 0x11)
            {
                if (direction != 0)
                {
                    x = x - fra_skill[0].frameWidth;
                }
                return;
            }
            return;
        case 18:
        case 19:
        case 20:
            byteArray_hai = null;
            ticksPerFrame = 3;
            if (effectType == 0x12)
            {
                if (subType == 0) byteArray_hai = new byte[] { 0, 0, 0, 1, 1, 1, 2, 2, 2 };
                else byteArray_hai = new byte[] { 3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6 };
                return;
            }
            return;
        case 21:
        case 22:
        case 23:
            set_Skill_MaFuba();
            return;
        case 24:
            width = fra_skill[0].frameWidth;
            height = fra_skill[0].frameHeight;
            maxValue = Res.tan(x - target.x);
            byteArray_hai = new byte[] { 0, 0, 0, 1, 1, 1 };
            isAddSub = false;
            SoundMn.playSoundById(x, y, SoundMn.KAMEX10_1, SoundMn.volume);
            return;
        case 25:
            InitFrames();
            return;
        case 26:
            set_Pow();
            return;
    }
    }
    catch (Exception ex)
    {
        Res.Log("ERR create_Effect: " + ex.ToString());
        isRemove = true;
    }
}

// RVA: 0x37FF10 Offset: 0x37EB10 VA: 0x1037FF10
private void upd_Skill_MaFuba() {
    if (0 < liveTime)
    {
        if (GameCanvas.timeNow - time < (long)liveTime)
        {
            return;
        }
        isRemove = true;
        return;
    }
    if (tick < fra_skill[0].frameCount * ticksPerFrame)
    {
        return;
    }
    isRemove = true;
}

// RVA: 0x37FBD0 Offset: 0x37E7D0 VA: 0x1037FBD0
private void paintSkillFrame(mGraphics a, int b) {
  if (fra_skill == null || fra_skill.Length == 0 || fra_skill[0] == null || fra_skill[0].frameCount <= 0 || ticksPerFrame <= 0) {
    return;
  }
  fra_skill[0].PaintTransformed((tick / ticksPerFrame) % fra_skill[0].frameCount, x, y, flip, b, a, scale);
}

// RVA: 0x37FFC0 Offset: 0x37EBC0 VA: 0x1037FFC0
private void paintSkillFrameDir(mGraphics a, int b) {
  if (fra_skill == null || fra_skill.Length == 0 || fra_skill[0] == null || fra_skill[0].frameCount <= 0 || ticksPerFrame <= 0) {
    return;
  }
  fra_skill[0].PaintTransformed((tick / ticksPerFrame) % fra_skill[0].frameCount, x, y, direction, b, a, scale);
}

// RVA: 0x37C4C0 Offset: 0x37B0C0 VA: 0x1037C4C0
private void set_LINE_IN() {
    width = fra_skill[0].frameWidth;
    height = fra_skill[0].frameHeight;
    maxValue = Res.tan(x - target.x);
    byteArray_hai = new byte[] { 0, 0, 0, 1, 1, 1 };
    isAddSub = false;
    SoundMn.playSoundById(x, y, SoundMn.KAMEX10_1, SoundMn.volume);
}

// RVA: 0x37C130 Offset: 0x37AD30 VA: 0x1037C130
private void upd_LINE_IN() {
    int i = 0;
    while (i < VecEffEnd.Size())
    {
        SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
        eff.Update();
        if (eff.tickCount == eff.startTick)
        {
            SoundMn.playSoundById(eff.x, eff.y, SoundMn.FIREWORK, SoundMn.volume);
        }
        if (eff.sprite_mnl.frameCount * 3 + -1 < eff.tickCount - eff.startTick)
        {
            eff.tickCount = 0;
            if (subType == 0)
            {
                eff.startTick = Res.atan(10);
                eff.x = ((i & 1) * 2 + -1) * Res.atan(Effect_End.shortArrayArray_hbx[5][0] / 2) + x;
                eff.y = y - Res.atan(Effect_End.shortArrayArray_hbx[5][1] / 2);
            }
        }
        i = i + 1;
    }
    if (duration <= tick)
    {
        isRemove = true;
    }
}

// RVA: 0x37E2D0 Offset: 0x37CED0 VA: 0x1037E2D0
private void create_Star_Line_In(int a, int b, int c, int d) {
    if (tick == -1) {
        VecEffEnd.removeAllElements();
    }
    intArray_hcp = new int[4];
    if (c <= b) {
        c = b + 1;
    }
    int patIdx = (starPattern >= 0 && starPattern < intArrayArray_hco.Length) ? starPattern : 0;
    for (int i = 0; i < 4; i++) {
        if (Res.atan(2) == 0) {
            intArray_hcp[i] = intArrayArray_hco[patIdx][Res.atan(3)];
        } else {
            intArray_hcp[i] = intArrayArray_hco[patIdx][2];
        }
    }
    for (int j = 0; j < 4; j++) {
        RectBounds r1 = new RectBounds();
        int lo = j * 0x2d + 5;
        int hi = j * 0x2d + 0x28;
        int up = j * 0x2d + 6;
        if (lo < hi) {
            up = hi;
        }
        int v6 = Res.random_Am(b, c);
        int v7 = Res.random_Am(a, a + 3);
        int ang = Res.random_Am(lo, up);
        int v9 = Res.random_Am(0xd, 0x17);
        bool flag = (Res.atan(4) == 0);
        int angle = Res.fixangle(ang % 0x168);
        r1.SetBounds(posX - Res.cos(angle) * (v6 + v9), posY - Res.random_Am_0(angle) * (v6 + v9), posX - Res.cos(angle) * v9, posY - Res.random_Am_0(angle) * v9, Res.cos(angle) * v7, Res.random_Am_0(angle) * v7, flag);
        if (0 < d) {
            r1.shiftLimit = Res.atan(d);
        }
        VecEffEnd.Add(r1);
        RectBounds r2 = new RectBounds();
        int angle2 = Res.fixangle((angle + 0xb4 + Res.randomSigned(2, 5)) % 0x168);
        r2.SetBounds(posX - Res.cos(angle2) * (v6 + v9), posY - Res.random_Am_0(angle2) * (v6 + v9), posX - Res.cos(angle2) * v9, posY - Res.random_Am_0(angle2) * v9, Res.cos(angle2) * v7, Res.random_Am_0(angle2) * v7, flag);
        if (0 < d) {
            r2.shiftLimit = Res.atan(d);
        }
        VecEffEnd.Add(r2);
    }
}

// RVA: 0x37E990 Offset: 0x37D590 VA: 0x1037E990
private void set_End_Rock() {
    fraImgEff = new SpritePart(8);
    duration = Res.random_Am(0x17, 0x1b);
    int count = Res.random_Am(1, 3);
    minY = y + -0x28;
    int i = 0;
    if (0 < count)
    {
        do
        {
            SpriteEffect eff = new SpriteEffect();
            eff.x = Res.randomSigned(0, 0x14) + x;
            eff.y = Res.randomExceptZero(7) + y;
            int lo;
            int hi;
            if (effectType == 10)
            {
                lo = 0;
                hi = fraImgEff.frameCount + -2;
            }
            else if (effectType == 11)
            {
                lo = 2;
                hi = fraImgEff.frameCount;
            }
            else
            {
                lo = 0;
                hi = fraImgEff.frameCount;
            }
            eff.currentFrame = Res.random_Am(lo, hi);
            eff.baseFrame = Res.atan(2);
            eff.velocityY = -Res.random_Am(1, 4);
            VecEffEnd.Add(eff);
            i = i + 1;
        }
        while (i < count);
    }
}

// RVA: 0x37E120 Offset: 0x37CD20 VA: 0x1037E120
private void upd_End_Rock() {
    int i = 0;
    while (true)
    {
        if (VecEffEnd.Size() <= i)
        {
            if (duration <= tick)
            {
                if (GameCanvas.timeNow - time >= (long)liveTime)
                {
                    VecEffEnd.removeAllElements();
                    isRemove = true;
                    return;
                }
                duration = Res.random_Am(4, 6);
                tick = 0;
                create_Star_Line_In(maxValue, minDist, maxDist, 0);
            }
            return;
        }
        RectBounds item = (RectBounds)VecEffEnd.Get(i);
        item.Reset();
        if (duration <= tick)
        {
            VecEffEnd.addElement(item);
            i = i - 1;
        }
        i = i + 1;
    }
}

// RVA: 0x37D410 Offset: 0x37C010 VA: 0x1037D410
private void advanceSpiralAngle() {
    int num1;
  if (maxValue < 0x28) {
    maxValue = maxValue + 2;
  }
  num1 = startAngle - maxValue;
  angle = num1;
  if (0x167 < num1) {
    angle = num1 + -0x168;
  }
  if (angle < 0) {
    angle = angle + 0x168;
  }
  startAngle = angle;
  return;
}

// RVA: 0x37DC00 Offset: 0x37C800 VA: 0x1037DC00
private void pnt_End_Rock(mGraphics a) {
    if (fra_skill != null)
    {
        if (byteArray_hai != null && fra_skill.Length > 0 && fra_skill[0] != null && frameIdxSub >= 0 && frameIdxSub < byteArray_hai.Length)
        {
            fra_skill[0].PaintTransformed(byteArray_hai[frameIdxSub], posX, posY, 0, mGraphics.BOTTOM | mGraphics.HCENTER, a, scale);
        }
        if ((phase == 1 || phase == 2) && fra_skill.Length > 1 && fra_skill[1] != null && byteArray_haj != null && frameIdxSub2 >= 0 && frameIdxSub2 < byteArray_haj.Length)
        {
            int anchor = mGraphics.BOTTOM | mGraphics.HCENTER;
            int yOff = yOffset;
            if (byteArray_haj[frameIdxSub2] == 0 || byteArray_haj[frameIdxSub2] == 1)
            {
                yOff = 0;
                anchor = mGraphics.VCENTER | mGraphics.HCENTER;
            }
            fra_skill[1].PaintTransformed(byteArray_haj[frameIdxSub2], x, offsetY + y + yOff, 0, anchor, a, scale);
            return;
        }
    }
}

// RVA: 0x37E080 Offset: 0x37CC80 VA: 0x1037E080
private void get_Img_Skill() {
    int var1;
  starPattern = subType;
  posX = x * 1000;
  posY = y * 1000;
  var1 = Res.random_Am(4, 6);
  duration = var1;
  maxValue = 5;
  minDist = 10;
  maxDist = 0x14;
  create_Star_Line_In(5, 10, 0x14, 0);
  return;
}

// RVA: 0x37A4E0 Offset: 0x3790E0 VA: 0x1037A4E0
public static Image LoadImage(int a) {
    int local_8;
    string var1;
    string var2;
    string var3;
  local_8 = unchecked((int)0xffffffff);
  if (-1 < a) {
    var1 = "/e/e_";
    var2 = a.ToString();
    var3 = ".png";
    var1 = string.Concat(var1, var2, var3);
    local_8 = 0;
    try { return mSystem.loadImage(var1); } catch (Exception) { return null; }
  }
  return null;
}

// RVA: 0x37BD80 Offset: 0x37A980 VA: 0x1037BD80
private void set_Gong() {
    x = GameCanvas.hw;
    y = posY;
    if (duration < tick)
    {
        isRemove = true;
    }
    offsetY = offsetY + 1;
    if (0xf < offsetY)
    {
        offsetY = 0xf;
    }
    if (posY + offsetY < maxHeight)
    {
        posY = posY + offsetY;
    }
    else
    {
        posY = maxHeight;
        if (isAddSub == false)
        {
            isAddSub = true;
            if (subType != -1)
            {
                GameScr.SpawnEffect(subType, 0, 0, x, y, effId, 0, -1, null, scale);
                return;
            }
        }
    }
}

// RVA: 0x37CBC0 Offset: 0x37B7C0 VA: 0x1037CBC0
private void upd_Gong() {
    int count = 0;
    int i = 0;
    while (true)
    {
        int prevCount = count;
        if (VecEffEnd.Size() <= i)
        {
            if (prevCount == VecEffEnd.Size())
            {
                isRemove = true;
            }
            return;
        }
        SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
        if (eff.isStarted == false)
        {
            if (GameCanvas.timeNow - time >= (long)(interval * i))
            {
                eff.isStarted = true;
                GameScr.SpawnEffectFull(0x11, 0, skillId, charUse.cx, charUse.cy + -3, 2, flip, -1, null);
                if (i == VecEffEnd.Size() + -1)
                {
                    SoundMn.playSoundById(eff.x, eff.y, SoundMn.DESTROY_1, SoundMn.volume);
                }
                else
                {
                    SoundMn.playSoundById(eff.x, eff.y, SoundMn.DESTROY_0, SoundMn.volume);
                }
            }
        }
        if (eff.isStarted != false)
        {
            if (eff.isFinished == false)
            {
                int old = eff.tickCount;
                eff.tickCount = old + 1;
                if (eff.hasReachedTarget == false)
                {
                    if (old + 1 < 10)
                    {
                        if ((i == VecEffEnd.Size() + -1) && (charUse != null))
                        {
                            if (TileMap.hasTileFlag(charUse.cx - (charUse.chw + 1) * charUse.cDir, charUse.cy, (charUse.cDir == 1) ? 8 : 4) == false)
                            {
                                charUse.cx = charUse.cx - charUse.cDir;
                            }
                        }
                    }
                    eff.SetPosition(eff.targetX, eff.targetY);
                    if (eff.x == eff.targetX)
                    {
                        eff.hasReachedTarget = true;
                        eff.tickCount = 0;
                    }
                }
                if (eff.hasReachedTarget != false)
                {
                    if (eff.spriteAlt_mnm.frameCount * ticksPerFrame <= eff.tickCount)
                    {
                        eff.isFinished = true;
                    }
                }
            }
        }
        i = i + 1;
        count = prevCount + ((eff.isFinished != false) ? 1 : 0);
    }
}

// RVA: 0x37FDF0 Offset: 0x37E9F0 VA: 0x1037FDF0
private void pnt_Gong(mGraphics a, int b) {
  if (fra_skill == null || fra_skill.Length == 0 || fra_skill[0] == null) {
    return;
  }
  if (byteArray_hai != null && byteArray_hai.Length > 0) {
    fra_skill[0].PaintTransformed(byteArray_hai[tick % byteArray_hai.Length], x, y, flip, b, a, scale);
  }
  else {
    if (fra_skill[0].frameCount <= 0 || ticksPerFrame <= 0) {
      return;
    }
    fra_skill[0].PaintTransformed((tick / ticksPerFrame) % fra_skill[0].frameCount, x, y, flip, b, a, scale);
  }
}

// RVA: 0x37CF90 Offset: 0x37BB90 VA: 0x1037CF90
private void paintGong(mGraphics a) {
    int i = 0;
    while (i < VecEffEnd.Size())
    {
        SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
        if (eff != null && (eff.isStarted != false) && (eff.isFinished == false))
        {
            if (eff.hasReachedTarget == false)
            {
                eff.PaintScaled(a, eff.sprite_mnl, mGraphics.VCENTER | mGraphics.HCENTER, false, scale);
                if (eff.hasReachedTarget == false)
                {
                    i = i + 1;
                    continue;
                }
            }
            if (eff.spriteAlt_mnm != null && eff.spriteAlt_mnm.frameCount > 0 && ticksPerFrame > 0)
            {
                eff.spriteAlt_mnm.PaintTransformed((eff.tickCount / ticksPerFrame) % eff.spriteAlt_mnm.frameCount, eff.x, eff.y, flip, mGraphics.VCENTER | mGraphics.HCENTER, a, scale);
            }
        }
        i = i + 1;
    }
}

// RVA: 0x37D170 Offset: 0x37BD70 VA: 0x1037D170
private void set_Pow() {
    byteArray_hai = new byte[] { 0, 0, 0, 1, 1, 1, 2, 2, 2 };
    int newY = y + 0xC;
    isAddSub = false;
    interval = 10;
    posX = x;
    posY = newY;
    yOffset = 0x19;
    maxHeight = 0x13;
    if (subType == 1)
    {
        maxHeight = 0x15;
    }
    else if (subType == 2)
    {
        maxHeight = 0x1F;
    }
    SpritePart part1 = fra_skill[1];
    if (part1 != null)
    {
        int dy = part1.frameHeight - maxHeight + 0x32;
        offsetY = 1;
        height = dy;
        riseStep = 1;
        y = newY - dy;
        radius = 0x5A;
        maxValue = 1;
        startAngle = 0x19;
        angle = 0x19;
        pointCount = 1;
        if (listObj != null && listObj.Length != 0)
        {
            pointCount = listObj.Length;
        }
        angleStep = (int)(0x168 / (long)pointCount);
        intArray_hck = new int[pointCount];
        intArray_hcl = new int[pointCount];
        intArray_hcm = new int[pointCount];
        intArray_hcn = new int[pointCount];
        GameScr.SpawnEffect(0x10, 0, skillId, posX, posY, 1, 0, -1, null, scale);
        SoundMn.playSoundById(x, y, SoundMn.MAFUBA_0, SoundMn.volume);
        return;
    }
}

// RVA: 0x37EB90 Offset: 0x37D790 VA: 0x1037EB90
private void upd_Pow() {
    int i = 0;
    while (i < VecEffEnd.Size())
    {
        SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
        eff.Update();
        if (eff.y < minY)
        {
            VecEffEnd.RemoveAt(i);
            i = i - 1;
        }
        i = i + 1;
    }
    if (duration <= tick)
    {
        isRemove = true;
    }
}

// RVA: 0x37FED0 Offset: 0x37EAD0 VA: 0x1037FED0
private void set_Sub() {
    if (effectType == 0x11)
    {
        int num = x;
        if (direction != 0)
        {
            num = num - fra_skill[0].frameWidth;
        }
        x = num;
    }
}

// RVA: 0x37D710 Offset: 0x37C310 VA: 0x1037D710
private void upd_Sub() {
    if (phase == 0)
    {
        if (tick == 3)
        {
            SoundMn.playSoundById(x, y, SoundMn.MAFUBA_1, SoundMn.volume);
        }
        frameIdxSub++;
            if (byteArray_hai.Length - 1 < frameIdxSub)
            {
                frameIdxSub = byteArray_hai.Length - 1;
            }
            if (tick == interval + 4)
            {
                GameScr.SpawnEffect(0x10, 1, skillId, x, y, 3, 0, 0xB81, null, scale);
            }
            if (tick <= interval + 4) return;
            radius--;
            if (radius < 0)
            {
                radius = 0;
                tick = 0;
                frameIdxSub2 = 0;
                byteArray_haj = new byte[] { 1, 1, 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 0, 0, 1, 1, 1, 2 };
                setTargetsHidden(true);
                phase = 1;
                return;
            }
            if (maxValue < 0x28) maxValue += 2;
            angle = startAngle - maxValue;
            if (angle > 0x167) angle -= 0x168;
            if (angle < 0) angle += 0x168;
            startAngle = angle;
            upd_Skill_Kamex10();
            applyMafubaSeal(true);
            return;
    }
    else if (phase == 1)
    {
        frameIdxSub2++;
            if (frameIdxSub2 <= byteArray_haj.Length - 1) return;
            frameIdxSub2 = byteArray_haj.Length - 1;
            if ((GameCanvas.gameTick & 1) == 0) riseStep++;
            offsetY = riseStep + offsetY;
            SpritePart part0 = fra_skill[0];
                int limit = maxHeight - part0.frameHeight - yOffset + height;
                if (offsetY < limit) return;
                offsetY = limit;
                tick = 0;
                frameIdxSub2 = 0;
                phase = 2;
                byteArray_haj = new byte[] { 3, 3, 3, 3, 3, 4, 4, 4, 5, 5, 5 };
                return;
    }
    else if (phase == 2)
    {
        frameIdxSub2++;
            if (frameIdxSub2 <= byteArray_haj.Length - 1) return;
            phase = 3;
            frameIdxSub = 0;
            byteArray_hai = new byte[] { 2, 2, 1, 1, 0, 0, 3, 3, 3, 0, 0, 0, 4, 4, 4, 0, 0 };
            return;
    }
    else
    {
        frameIdxSub++;
        if (phase == 3)
        {
            if (frameIdxSub == 3)
            {
                SoundMn.playSoundById(x, y, SoundMn.MAFUBA_1, SoundMn.volume);
            }
                if (frameIdxSub <= byteArray_hai.Length - 1) return;
                frameIdxSub = 0;
                phase = 4;
                byteArray_hai = new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 3, 3, 0, 0, 0, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 3, 0, 0, 4, 4 };
                return;
        }
            if (byteArray_hai.Length - 1 < frameIdxSub)
            {
                frameIdxSub = 0;
            }
            if (GameCanvas.timeNow - time < (long)liveTime) return;
            GameScr.SpawnEffect(0x10, 0, skillId, posX, posY, 1, 0, -1, null, scale);
            applyMafubaSeal(false);
            isRemove = true;
            return;
    }
}

// RVA: 0x37BE90 Offset: 0x37AA90 VA: 0x1037BE90
private void paintImgEff(mGraphics a) {
    if (fraImgEff != null && fraImgEff.frameCount > 0)
    {
        fraImgEff.PaintTransformed((tick / 5) % fraImgEff.frameCount, x, y, 0, 0x21, a, scale);
    }
}

// RVA: 0x37BCA0 Offset: 0x37A8A0 VA: 0x1037BCA0
private void setFallImg(int a) {
    int num1;
    SpritePart var2;
    int var3;
  if (a == 0) {

    var3 = 4;
  }
  else if (a == 1) {

    var3 = 5;
  }
  else {
    if (a != 2) goto LAB_1037bd2a;

    var3 = 6;
  }
  var2 = new SpritePart(var3);
  fraImgEff = var2;
    LAB_1037bd2a:
  duration = 100;
  num1 = GameCanvas.h;
  offsetY = 10;
  posY = 0;
  isAddSub = 0 != 0;
  maxHeight = num1 / 3 + 10;
  return;
}

// RVA: 0x37B5A0 Offset: 0x37A1A0 VA: 0x1037B5A0
public void Paint(mGraphics a) {
    try
    {
    if (isRemove)
    {
        return;
    }
    if (tick < 0)
    {
        return;
    }
    if (effectType == 0 || effectType == 1 || effectType == 2)
    {
        if (fraImgEff == null || fraImgEff.frameCount <= 0)
        {
            return;
        }
        fraImgEff.PaintTransformed((tick / 5) % fraImgEff.frameCount, x, y, 0, 0x21, a, scale);
        return;
    }
    if (effectType == 3)
    {
        int i = 0;
        while (i < VecEffEnd.Size())
        {
            SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
            if (eff != null && (-1 < eff.tickCount - eff.startTick) && (eff.sprite_mnl != null) && (eff.sprite_mnl.frameCount > 0))
            {
                eff.sprite_mnl.PaintTransformed(((eff.tickCount - eff.startTick) / 3) % eff.sprite_mnl.frameCount, eff.x, eff.y, 0, 3, a, scale);
            }
            i = i + 1;
        }
        return;
    }
    if (effectType == 9)
    {
        paintStars(a);
        return;
    }
    if (effectType == 10 || effectType == 11)
    {
        int i = 0;
        while (i < VecEffEnd.Size())
        {
            SpriteEffect eff = (SpriteEffect)VecEffEnd.Get(i);
            if (fraImgEff != null)
            {
                fraImgEff.PaintTransformed(eff.currentFrame, eff.x, eff.y, 0, mGraphics.HCENTER | mGraphics.VCENTER, a, scale);
            }
            i = i + 1;
        }
        return;
    }
    if (effectType == 16)
    {
        int b;
        if (subType == 0)
        {
            b = mGraphics.HCENTER | mGraphics.BOTTOM;
        }
        else
        {
            b = mGraphics.HCENTER | mGraphics.VCENTER;
        }
        paintSkillFrameDir(a, b);
        return;
    }
    if (effectType == 17)
    {
        paintSkillFrameDir(a, mGraphics.VCENTER);
        return;
    }
    if (effectType == 18 || effectType == 19 || effectType == 20)
    {
        if (fra_skill == null || fra_skill.Length == 0 || fra_skill[0] == null)
        {
            return;
        }
        SpritePart part = fra_skill[0];
        int frame;
        if (byteArray_hai == null || byteArray_hai.Length == 0)
        {
            if (part.frameCount <= 0 || ticksPerFrame <= 0) return;
            frame = (tick / ticksPerFrame) % part.frameCount;
        }
        else
        {
            frame = byteArray_hai[tick % byteArray_hai.Length];
        }
        part.PaintTransformed(frame, x, y, flip, mGraphics.HCENTER | mGraphics.BOTTOM, a, scale);
        return;
    }
    if (effectType == 21 || effectType == 22 || effectType == 23)
    {
        if (fra_skill == null || fra_skill.Length == 0 || fra_skill[0] == null || fra_skill[0].frameCount <= 0 || ticksPerFrame <= 0)
        {
            return;
        }
        SpritePart part = fra_skill[0];
        part.PaintTransformed((tick / ticksPerFrame) % part.frameCount, x, y, flip, mGraphics.HCENTER | mGraphics.VCENTER, a, scale);
        return;
    }
    if (effectType == 24)
    {
        pnt_FireWork(a);
        return;
    }
    if (effectType == 25)
    {
        paintGong(a);
        return;
    }
    if (effectType == 26)
    {
        pnt_End_Rock(a);
        return;
    }
    }
    catch (Exception ex)
    {
        Res.Log(ex.ToString());
        isRemove = true;
    }
}

// RVA: 0x37FCF0 Offset: 0x37E8F0 VA: 0x1037FCF0
private void set_() {
    if (charUse != null)
    {
        x = charUse.cx;
        y = charUse.cy + 0xd;
    }
    if (liveTime < 1)
    {
        if (byteArray_hai == null)
        {
            if (tick < fra_skill[0].frameCount * ticksPerFrame)
            {
                return;
            }
            isRemove = true;
            return;
        }
        if (tick <= byteArray_hai.Length)
        {
            return;
        }
        isRemove = true;
        return;
    }
    if (GameCanvas.timeNow - time < (long)liveTime)
    {
        return;
    }
    isRemove = true;
}

// RVA: 0x37E7C0 Offset: 0x37D3C0 VA: 0x1037E7C0
private void paintStars(mGraphics a) {
    int i = 0;
    while (i < VecEffEnd.Size())
    {
        RectBounds item = (RectBounds)VecEffEnd.Get(i);
        if (item != null)
        {
            int color;
            if (i / 2 < intArray_hcp.Length)
            {
                color = intArray_hcp[i / 2];
            }
            else
            {
                color = 0;
            }
            a.SetGray(color);
            a.FillRectClipped(item.x / 1000, item.y / 1000, item.width / 1000, item.height / 1000);
            if (item.active)
            {
                a.FillRectClipped(item.x / 1000 + 1, item.y / 1000, item.width / 1000 + 1, item.height / 1000);
            }
        }
        i = i + 1;
    }
}

// RVA: 0x37EFE0 Offset: 0x37DBE0 VA: 0x1037EFE0
private void setTargetsHidden(bool a) {
    if (listObj == null)
    {
        return;
    }
    int u = 0;
    while (u < listObj.Length)
    {
        if (listObj[u] != null)
        {
            if (listObj[u].targetType == 0)
            {
                Mob mob = GameScr.GetEntityById(listObj[u].targetId);
                if (mob != null)
                {
                    mob.isHide = a;
                }
            }
            else
            {
                Char chr = Char.GetChar();
                if (chr == null || chr.cID != listObj[u].targetId)
                {
                    chr = GameScr.GetCharById(listObj[u].targetId);
                }
                if (chr != null)
                {
                    chr.canPaintName = a;
                }
            }
        }
        u = u + 1;
    }
}

// RVA: 0x37FC40 Offset: 0x37E840 VA: 0x1037FC40
private void upd_() {
    byteArray_hai = null;
    ticksPerFrame = 3;
    if (effectType == 0x12)
    {
        if (subType == 0)
        {
            byteArray_hai = new byte[] { 0, 0, 0, 1, 1, 1, 2, 2, 2 };
        }
        else
        {
            byteArray_hai = new byte[] { 3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6 };
        }
    }
}
}


