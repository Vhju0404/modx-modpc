// Class278InfoSprite — MOD X - H TEAM (ModX_Game).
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


public class FollowSprite
{
// Fields
public short imageId; // 0x8
public Info info = new Info(); // 0xC
public int dir; // 0x10
public int currentFrame; // 0x14
public int yStart; // 0x18
public int targetY; // 0x1C
public int y; // 0x20
public int yFrac; // 0x24
public int yDelta; // 0x28
public int xStart; // 0x2C
public int targetX; // 0x30
public int x; // 0x34
public int xFrac; // 0x38
public int xDelta; // 0x3C
public int moveTicks; // 0x40
public int duration = unchecked((int)0xffffffff); // 0x44
public int width; // 0x48
public int height; // 0x4C
private int[] frames_mjx = new int[] { 0, 1, 2, 1 }; // 0x50
private int frameIndex; // 0x54

// Methods

// RVA: 0x250410 Offset: 0x24F010 VA: 0x10250410
public void spawnEffect() {
    ServerEffect.addServerEffect(0x3c, x, (5 < GameCanvas.gameTick % 10 ? 1 : 0) + y + 3, 1);
}

// RVA: 0x2501B0 Offset: 0x24EDB0 VA: 0x102501B0
public void initAnimation(int a, int[] b, int c, int d) {
  if (0 < a) {
    duration = a;
    frames_mjx = b;
    width = c;
    height = d;
  }
  return;
}

// RVA: 0x2504A0 Offset: 0x24F0A0 VA: 0x102504A0
public void updateMove() {
    int num1;
    uint var2;
  if (y != targetY) {
    num1 = (targetY - y) * 4;
    var2 = (uint)(yFrac + num1);
    yDelta = num1;
    y = y + ((int)var2 >> 4);
    yFrac = (int)(var2 & 0xf);
  }
  if (x != targetX) {
    num1 = (targetX - x) * 4;
    var2 = (uint)(xFrac + num1);
    xDelta = num1;
    x = x + ((int)var2 >> 4);
    xFrac = (int)(var2 & 0xf);
  }
  return;
}

// RVA: 0x2501F0 Offset: 0x24EDF0 VA: 0x102501F0
public void paint(mGraphics a) {
    int w = 0x20;
    int h = 0x20;
    int u8 = 5 < GameCanvas.gameTick % 10 ? 1 : 0;
    if (0 < duration)
    {
        w = width;
        u8 = 0;
        h = height;
    }
    int mode = 2;
    if (dir == 1)
    {
        mode = 0;
    }
    SmallImage.PaintBigImage(a, imageId, currentFrame, x, y + 3 + u8, w, h, mode, GraphicsAnchors.anchorCenter);
}

// RVA: 0x250320 Offset: 0x24EF20 VA: 0x10250320
public void update() {
    int num2;
    int var3;
  if (y != targetY) {
    num2 = (targetY - y) * 4;
    var3 = yFrac + num2;
    yDelta = num2;
    y = y + (var3 >> 4);
    yFrac = var3 & 0xf;
  }
  if (x != targetX) {
    num2 = (targetX - x) * 4;
    var3 = xFrac + num2;
    xDelta = num2;
    x = x + (var3 >> 4);
    xFrac = var3 & 0xf;
  }
  num2 = GameCanvas.gameTick;
  if (frames_mjx != null && frames_mjx.Length > 0) {
    if (frameIndex < 0 || frames_mjx.Length <= frameIndex) {
      frameIndex = 0;
    }
    if (num2 == (num2 / 3) * 3) {
      currentFrame = frames_mjx[frameIndex];
      frameIndex = frameIndex + 1;
    }
    if (frames_mjx.Length <= frameIndex) {
      frameIndex = 0;
    }
  }
  return;
}

// RVA: 0x2500A0 Offset: 0x24ECA0 VA: 0x102500A0
public FollowSprite() {
  currentFrame = Res.r.nextInt(3);
  return;
}
}


