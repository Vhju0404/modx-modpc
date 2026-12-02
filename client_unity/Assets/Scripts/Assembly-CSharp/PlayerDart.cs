// Class280EntityVisual — MOD X - H TEAM (ModX_Game).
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


public class PlayerDart
{
// Fields
public Char charBelong; // 0x8
public TileSetData info; // 0xC
public MyVector darts = new MyVector(); // 0x10
public int angle; // 0x14
public int vx; // 0x18
public int vy; // 0x1C
public int va; // 0x20
public int x; // 0x24
public int y; // 0x28
public int z; // 0x2C
private int life; // 0x30
private int dx; // 0x34
private int dy; // 0x38
public bool isActive = true; // 0x3C
public bool isSpeedUp; // 0x3D
public SkillPaint skillPaint; // 0x40

// Methods

// RVA: 0x250500 Offset: 0x24F100 VA: 0x10250500
public PlayerDart(Char a, int b, SkillPaint c, int d, int e) {
    skillPaint = c;
    charBelong = a;
    if (GameScr.darts == null || b < 0 || b >= GameScr.darts.Length || GameScr.darts[b] == null)
    {
        isActive = false;
        return;
    }
    info = GameScr.darts[b];
    va = info.speed;
    x = d;
    y = e;
    IEntity target = null;
    if (a != null)
    {
        target = a.mobFocus != null ? (IEntity)a.mobFocus : (IEntity)a.charFocus;
    }
    if (target == null)
    {
        isActive = false;
        return;
    }
    angle = Res.atan2(target.getX() - d, target.GetY() - e);
    vx = Res.random_Am_0(angle) * va >> 10;
    vy = Res.cos(angle) * va >> 10;
}

// RVA: 0x250710 Offset: 0x24F310 VA: 0x10250710
public void setAngle(int a) {
    int num1;
    int num2;
    int num3;
  num3 = va;
  angle = a;
  num2 = Res.random_Am_0(a);
  num1 = va;
  vx = num2 * num3 >> 10;
  num3 = Res.cos(a);
  vy = num3 * num1 >> 10;
  return;
}

// RVA: 0x250780 Offset: 0x24F380 VA: 0x10250780
public void update() {
    if (!isActive || charBelong == null || info == null)
    {
        return;
    }
    if (charBelong.mobFocus == null && charBelong.charFocus == null)
    {
        endMe();
        return;
    }
    IEntity target;
    if (charBelong.mobFocus == null)
    {
        target = charBelong.charFocus;
    }
    else
    {
        target = charBelong.mobFocus;
    }
    int i = 0;
    while (i < info.frameCount)
    {
        if (info.shortArray_guc.Length != 0)
        {
            darts.Add(new SmallDart(x, y));
        }
        int stepX = -10;
        if (target.getX() < charBelong.cx)
        {
            stepX = 10;
        }
        dx = (stepX - x) + target.getX();
        life = life + 1;
        dy = (-y - target.GetW() / 2) + target.GetY();
        int absMkm = dx;
        if (absMkm < 0)
        {
            absMkm = -absMkm;
        }
        if (absMkm < 20)
        {
            int absMkn = dy;
            if (absMkn < 0)
            {
                absMkn = -absMkn;
            }
            if (absMkn < 20)
            {
                endMe();
                return;
            }
        }
        int angle_arg = Res.atan2(dx, dy);
        if (MathUtils.abs(angle_arg - angle) < 90 || 0x1000 < dy * dy + dx * dx)
        {
            if (MathUtils.abs(angle_arg - angle) < 15)
            {
                angle = angle_arg;
            }
            else if ((angle_arg - angle < 0 || 0xb3 < (uint)(angle_arg - angle)) && -0xb5 < angle_arg - angle)
            {
                int delta = 0x177;
                if (angle - 0xf < 0x168)
                {
                    delta = 0xf;
                }
                int v = angle - delta;
                int r = v + 0x168;
                if (-1 < v)
                {
                    r = v;
                }
                angle = r;
            }
            else
            {
                int v = angle + 0xf;
                if (0x167 < v)
                {
                    v = angle - 0x159;
                }
                int r = v + 0x168;
                if (-1 < v)
                {
                    r = v;
                }
                angle = r;
            }
        }
        if (!isSpeedUp && va < 0x2000)
        {
            va = va + 0x400;
        }
        vx = Res.random_Am_0(angle) * va >> 10;
        int sumX = dx + vx;
        x = x + (sumX >> 10);
        dx = sumX & 0x3ff;
        vy = Res.cos(angle) * va >> 10;
        int sumY = dy + vy;
        y = y + (sumY >> 10);
        i = i + 1;
        dy = sumY & 0x3ff;
    }
    int j = 0;
    while (darts.Size() > j)
    {
        SmallDart pt = (SmallDart)darts.Get(j);
        if (pt == null)
        {
            darts.RemoveAt(j);
            continue;
        }
        int oldX = pt.index;
        pt.index = oldX + 1;
        if (info.shortArray_guc == null || info.shortArray_guc.Length <= oldX + 1)
        {
            darts.RemoveAt(j);
            continue;
        }
        j = j + 1;
    }
}

// RVA: 0x250EB0 Offset: 0x24FAB0 VA: 0x10250EB0
public void Paint(mGraphics a) {
    if (!isActive || charBelong == null || info == null || info.shortArrayArray_gub == null || info.shortArrayArray_gub.Length == 0)
    {
        return;
    }
    uint index = (uint)MonsterDart.ComputeValue(0x168 - angle);
    uint frame = (uint)MonsterDart.frameByAngle[index];
    int part = MonsterDart.frameFlips[index];
    float channel = GraphicsSettingsModule.instance.GetChannel(charBelong.GetPoint());
    int headIndex = GameCanvas.gameTick % info.shortArrayArray_gub.Length;
    if (channel == 0.0f)
    {
        for (int i = darts.Size() / 2; i < darts.Size(); i++)
        {
            SmallDart pt = (SmallDart)darts.Get(i);
            SmallImage.PaintPart(a, info.shortArray_gud[pt.index], pt.y, pt.yPos, 0, 3);
        }
        SmallImage.PaintPart(a, info.shortArrayArray_gub[headIndex][frame], x, y, part, 3);
        for (int i = 0; i < darts.Size(); i++)
        {
            SmallDart pt = (SmallDart)darts.Get(i);
            SmallImage.PaintPart(a, info.shortArray_guc[pt.index], pt.y, pt.yPos, 0, 3);
        }
        SmallImage.PaintPart(a, info.shortArrayArray_gua[headIndex][frame], x, y, part, 3);
        for (int i = 0; i < darts.Size(); i++)
        {
            SmallDart pt = (SmallDart)darts.Get(i);
            int r = MonsterDart.r.nextInt(100);
            if (r < 1)
            {
                r = -r;
            }
            if (r < info.sparkPercent)
            {
                short[] arr;
                if ((GameCanvas.gameTick & 1) == 0)
                {
                    arr = info.shortArray_gue;
                }
                else
                {
                    arr = info.shortArray_guf;
                }
                SmallImage.PaintPart(a, arr[pt.index], pt.y, pt.yPos, 0, 3);
            }
        }
    }
    else
    {
        for (int i = darts.Size() / 2; i < darts.Size(); i++)
        {
            SmallDart pt = (SmallDart)darts.Get(i);
            SmallImage.PaintPartRotated(a, info.shortArray_gud[pt.index], pt.y, pt.yPos, 0, 3, channel);
        }
        SmallImage.PaintPartRotated(a, info.shortArrayArray_gub[headIndex][frame], x, y, part, 3, channel);
        for (int i = 0; i < darts.Size(); i++)
        {
            SmallDart pt = (SmallDart)darts.Get(i);
            SmallImage.PaintPartRotated(a, info.shortArray_guc[pt.index], pt.y, pt.yPos, 0, 3, channel);
        }
        SmallImage.PaintPartRotated(a, info.shortArrayArray_gua[headIndex][frame], x, y, part, 3, channel);
        for (int i = 0; i < darts.Size(); i++)
        {
            SmallDart pt = (SmallDart)darts.Get(i);
            int r = MonsterDart.r.nextInt(100);
            if (r < 1)
            {
                r = -r;
            }
            if (r < info.sparkPercent)
            {
                short[] arr;
                if ((GameCanvas.gameTick & 1) == 0)
                {
                    arr = info.shortArray_gue;
                }
                else
                {
                    arr = info.shortArray_guf;
                }
                SmallImage.PaintPartRotated(a, arr[pt.index], pt.y, pt.yPos, 0, 3, channel);
            }
        }
    }
    a.SetGray(0xff0000);
}

// RVA: 0x250BF0 Offset: 0x24F7F0 VA: 0x10250BF0
private void endMe() {
    if (!charBelong.isPunchKick)
    {
        if (GameScr.camX <= x && x <= GameCanvas.w + GameScr.camX)
        {
            SoundMn.GetInstance().radarItem();
        }
    }
    charBelong.updateFHead();
    if (charBelong.me)
    {
        charBelong.stopMoving();
    }
    if (charBelong.isPunchKick)
    {
        charBelong.isPunchKick = false;
        if (charBelong.isActionLocked && charBelong.me && charBelong.status != 14 && charBelong.status != 5)
        {
            charBelong.isActionLocked = false;
        }
        bool skip = false;
        if (charBelong.planet == 2)
        {
            int v;
            if (!charBelong.me)
            {
                v = charBelong.skillTemplateId;
            }
            else
            {
                Char me = Char.GetChar();
                v = (me != null && me.myskill != null) ? me.myskill.skillId : 0;
            }
            if (0x4c < v && v < 0x54)
            {
                skip = true;
            }
        }
        if (!skip)
        {
            GameScr.getNpcTask().startChargeBall(x, y);
        }
    }
    charBelong.skillPaint = null;
    charBelong.autoRunning = false;
    charBelong.skillPaintRandomPaint = null;
    charBelong.imgHPtem = null;
    charBelong.resetPartTemp();
}
}


