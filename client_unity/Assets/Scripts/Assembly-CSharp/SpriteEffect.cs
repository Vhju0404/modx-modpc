// SpriteEffect — MOD X - H TEAM (ModX_Game).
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


public class SpriteEffect
{
// Fields
public sbyte targetType; // 0x8
public int x; // 0xC
public int y; // 0x10
public int startX; // 0x14
public int startY; // 0x18
public int speed; // 0x1C
public int rangeX; // 0x20
public int rangeY; // 0x24
public int limitX; // 0x28
public int limitY; // 0x2C
public int velocityX; // 0x30
public int velocityY; // 0x34
public int accelX; // 0x38
public int accelY; // 0x3C
public int targetX; // 0x40
public int targetY; // 0x44
public int baseFrame; // 0x48
public int tickCount; // 0x4C
public int tickInterval; // 0x50
public int startTick; // 0x54
public int currentFrame; // 0x58
public int endFrame; // 0x5C
public int frameCount; // 0x60
public int loopCount; // 0x64
public int delayTicks; // 0x68
public int spawnDelay; // 0x6C
public int effectType; // 0x70
public int transform; // 0x74
public int transformAlt; // 0x78
public int rotation; // 0x7C
public int targetId; // 0x80
public int ownerId; // 0x84
public int phase; // 0x88
public int damage; // 0x8C
public int skillId; // 0x90
public int knockbackX; // 0x94
public int knockbackY; // 0x98
public int bounceCount; // 0x9C
public int chainCount; // 0xA0
public int spreadAngle; // 0xA4
public int fadeTicks; // 0xA8
public int glowColor; // 0xAC
public long startTime; // 0xB0
public long endTime; // 0xB8
public MyVector ll_mnd; // 0xC0
public string name; // 0xC4
public string imagePath; // 0xC8
public bool isFinished; // 0xCC
public bool isLooping; // 0xCD
public bool isStarted; // 0xCE
public bool hasReachedTarget; // 0xCF
public static SpritePart[] sprites_mnk; // 0x0
public SpritePart sprite_mnl; // 0xD0
public SpritePart spriteAlt_mnm; // 0xD4
public short level; // 0xD8
public byte[] frameData_mno; // 0xDC
public byte[] frameDataAlt_mnp; // 0xE0
public byte[] frameData2_mnq; // 0xE4

// Methods

// RVA: 0x2519C0 Offset: 0x2505C0 VA: 0x102519C0
public SpriteEffect() {
    dynamic var1;
  phase = 1;
  frameData_mno = new byte[] { 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13 };
  frameDataAlt_mnp = new byte[] { 0, 0, 2, 1, 1, 2, 0, 0, 2, 1, 1, 2, 0, 0, 2, 1, 1, 2, 0, 0, 2, 1, 1, 2 };
  frameData2_mnq = new byte[] { 2, 2, 3, 3, 3, 4, 5, 5, 5, 5, 5, 1, 0, 0, 0, 0, 0, 7, 6, 6, 6, 6, 6, 2 };
  return;
}

// RVA: 0x251D30 Offset: 0x250930 VA: 0x10251D30
public void SetPosition(int a, int b) {
    int num2;
    int num4;
    int var1;
    uint var3;
  num4 = a - x;
  if (1 < num4) {
    num2 = y;
    var1 = Res.atan2(num4, b - num2);
    var1 = GetFrame(var1);
    currentFrame = var1;
  }
  num4 = velocityX;
  num2 = -num4;
  if (0 < num4) {
    num2 = num4;
  }
  if (0 < num2) {
    num4 = x;
    num2 = num4 - a;
    num4 = a - num4;
    if (0 < num2) {
      num4 = num2;
    }
    var3 = (uint)((int)velocityX >> 0x1f);
    if ((int)((velocityX ^ var3) - var3) <= num4) {
      x = x + velocityX;
      goto LAB_10251e07;
    }
  }
  velocityX = 0;
  x = a;
    LAB_10251e07:
  num4 = velocityY;
  num2 = -num4;
  if (0 < num4) {
    num2 = num4;
  }
  if (num2 < 1) {
    y = b;
    velocityY = 0;
    return;
  }
  num4 = y;
  num2 = num4 - b;
  num4 = b - num4;
  if (0 < num2) {
    num4 = num2;
  }
  var3 = (uint)((int)velocityY >> 0x1f);
  if ((int)((velocityY ^ var3) - var3) <= num4) {
    y = y + velocityY;
    return;
  }
  y = b;
  velocityY = 0;
  return;
}

// RVA: 0x251F80 Offset: 0x250B80 VA: 0x10251F80
public void PaintScaled(mGraphics a, SpritePart b, int c, bool d, float e) {
    if (b == null || b.frameCount <= 0)
    {
        return;
    }
    int div = b.frameCount / 3;
    if (div < 1)
    {
        div = 1;
    }
    int rem;
    if (b.frameCount < 4)
    {
        rem = tickCount % div;
    }
    else if ((tickCount / 3) % 2 != 0)
    {
        rem = 3;
    }
    else
    {
        rem = 0;
    }
    int cf = (currentFrame >= 0 && currentFrame < frameDataAlt_mnp.Length) ? currentFrame : 0;
    int frameIndex = frameDataAlt_mnp[cf] * div + rem;
    if (b.frameCount < 3)
    {
        frameIndex = (tickCount / 3) % b.frameCount;
    }
    if (d)
    {
        frameIndex = (tickCount / 3) % b.frameCount;
    }
    b.Paint(frameIndex, x, y, frameData2_mnq[cf], c, a);
}

// RVA: 0x251AB0 Offset: 0x2506B0 VA: 0x10251AB0
public void Update() {
  x = x + velocityX;
  tickCount = tickCount + 1;
  y = y + velocityY;
  return;
}

// RVA: 0x251B30 Offset: 0x250730 VA: 0x10251B30
public void SetDirection(int a) {
    int var1;
    int var2;
  speed = a;
  var1 = 0;
  var2 = 2;
  if (targetX < x) {
    var1 = 2;
  }
  transform = var1;
  if (targetX < x) {
    var2 = 0;
  }
  transformAlt = var2;
  SetFrame(targetX - x, targetY - y);
  return;
}

// RVA: 0x251AD0 Offset: 0x2506D0 VA: 0x10251AD0
public int GetFrame(int a) {
    if (0x149 < (uint)(a - 0x10))
    {
        return 0xc;
    }
    int index = (a - 0xf) / 0xf + 1;
    if (index < 0)
    {
        index = 0;
    }
    else if (index >= frameData_mno.Length)
    {
        index = frameData_mno.Length - 1;
    }
    return frameData_mno[index];
}

// RVA: 0x251B90 Offset: 0x250790 VA: 0x10251B90
public void SetFrame(int a, int b) {
    int angle = Res.atan2(a, b);
    int frame;
    if ((uint)(angle - 0x10) < 0x14a)
    {
        int index = (angle - 0xf) / 0xf + 1;
        if (index < 0)
        {
            index = 0;
        }
        else if (index >= frameData_mno.Length)
        {
            index = frameData_mno.Length - 1;
        }
        frame = frameData_mno[index];
    }
    else
    {
        frame = 0xc;
    }
    currentFrame = frame;
    int spd = speed != 0 ? speed : 1;
    int dist = Res.sqrt(a * a + b * b) / spd;
    if (dist == 0)
    {
        dist = 1;
    }
    int vx = a / dist;
    if (vx == 0 && a < dist)
    {
        vx = a < 0 ? -1 : 1;
    }
    int vy = b / dist;
    if (vy == 0 && b < dist)
    {
        vy = b < 0 ? -1 : 1;
    }
    if (Res.tan(a) < Res.tan(vx))
    {
        vx = a;
    }
    if (Res.tan(b) < Res.tan(vy))
    {
        vy = b;
    }
    velocityX = vx;
    velocityY = vy;
}

// RVA: 0x251E90 Offset: 0x250A90 VA: 0x10251E90
public void Paint(mGraphics a, SpritePart b, int c, bool d) {
    if (b == null || b.frameCount <= 0)
    {
        return;
    }
    int div = b.frameCount / 3;
    if (div < 1)
    {
        div = 1;
    }
    int rem;
    if (b.frameCount < 4)
    {
        rem = tickCount % div;
    }
    else if ((tickCount / 3) % 2 != 0)
    {
        rem = 3;
    }
    else
    {
        rem = 0;
    }
    int cf = (currentFrame >= 0 && currentFrame < frameDataAlt_mnp.Length) ? currentFrame : 0;
    int frameIndex = frameDataAlt_mnp[cf] * div + rem;
    if (b.frameCount < 3)
    {
        frameIndex = (tickCount / 3) % b.frameCount;
    }
    if (d)
    {
        frameIndex = (tickCount / 3) % b.frameCount;
    }
    b.Paint(frameIndex, x, y, frameData2_mnq[cf], c, a);
}
}


