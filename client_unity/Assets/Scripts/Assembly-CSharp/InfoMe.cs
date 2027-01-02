// ChatManager — MOD X - H TEAM (ModX_Game).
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


public class InfoMe
{
// Fields
public static InfoMe me; // 0x0
public int[][] intGrid_ikg; // 0x8
public Info info; // 0xC
public int animPhase; // 0x10
public int blinkState; // 0x14
public int frameCounter; // 0x18
public int targetY; // 0x1C
public int bubbleY; // 0x20
public int yFraction; // 0x24
public int yDelta; // 0x28
public int targetX; // 0x2C
public int bubbleX; // 0x30
public int xFraction; // 0x34
public int xDelta; // 0x38
public bool infoDone; // 0x3C
public bool updateEnabled; // 0x3D
public int showDelay; // 0x40
public int charId; // 0x44
public Command cmdChat; // 0x48

// Methods

// RVA: 0x3CF940 Offset: 0x3CE540 VA: 0x103CF940
public void loadCharId() {
    info.wrappedLines = null;
    info.infoWaitToShow.removeAllElements();
}

// RVA: 0x3CF990 Offset: 0x3CE590 VA: 0x103CF990
public void hide() {
    int num1;
    uint var2;
  if (bubbleY != targetY) {
    num1 = (targetY - bubbleY) * 4;
    var2 = (uint)(yFraction + num1);
    yDelta = num1;
    bubbleY = bubbleY + ((int)var2 >> 4);
    yFraction = (int)(var2 & 0xf);
  }
  if (bubbleX != targetX) {
    num1 = (targetX - bubbleX) * 4;
    var2 = (uint)(xFraction + num1);
    xDelta = num1;
    bubbleX = bubbleX + ((int)var2 >> 4);
    xFraction = (int)(var2 & 0xf);
  }
  num1 = frameCounter + 1;
  frameCounter = num1;
  if (num1 == 5) {
    frameCounter = 0;
    blinkState = (blinkState == 0 ? 1 : 0);
  }
  return;
}

// RVA: 0x3D06B0 Offset: 0x3CF2B0 VA: 0x103D06B0
public void HandleSystemMessage(string a, int b) {
    if (a == null) {
        return;
    }
    MaintenanceGuard.OnServerNotice(a);
    AutoPickupHelper.Shared.OnServerInfo(a);
    if (a.Contains("Hệ thống sẽ bảo trì sau")) {
        if (AutoCloseModule.instance != null) {
            AutoCloseModule.instance.anyItemMode = true;
        }
    }
    AutoController ac = (AutoController)(object)AutoController.instance;
    
    if (ac != null && ac.IsAutoActive()) {
        if (a.StartsWith("Chưa thể nhặt")) {
            try
            {
                System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(a, "\\d+");
                if (m.Success) {
                    long now = TimeUtils.GetCurrentTimeMillis();
                    int secs;
                    if (int.TryParse(m.ToString(), out secs)) {
                        ac.expireTime = now + (long)secs * 1000L;
                    }
                }
            }
            catch
            {
            }
        }
        else if (a.StartsWith("Cố giữ ngọc thêm")) {
            try
            {
                System.Text.RegularExpressions.Match m2 = System.Text.RegularExpressions.Regex.Match(a, "\\d+");
                if (m2.Success) {
                    Char ch = Char.GetChar();
                    long now2 = TimeUtils.GetCurrentTimeMillis();
                    int secs2;
                    if (ch != null && int.TryParse(m2.ToString(), out secs2)) {
                        ch.buffEndTime = now2 + (long)secs2 * 1000L;
                    }
                }
            }
            catch
            {
            }
        }
    }
    AutoDailyTaskModule daily = (AutoDailyTaskModule)(object)AutoDailyTaskModule.instance;
    
    if (daily != null && daily.flagEnabled != null && daily.flagEnabled.value) {
        if (a.Contains("Đã hết nhiệm vụ")) {
            daily.Done();
        }
        else if (!a.StartsWith("Nhiệm vụ đã hoàn thành")
            && a.IndexOf("Nhiệm vụ cấp độ", StringComparison.OrdinalIgnoreCase) < 0
            && (a.IndexOf("nhận thưởng", StringComparison.OrdinalIgnoreCase) >= 0
                || a.IndexOf("đã bị hủy bỏ", StringComparison.OrdinalIgnoreCase) >= 0
                || a.IndexOf("đã hủy nhiệm vụ", StringComparison.OrdinalIgnoreCase) >= 0)) {
            daily.currentQuest = null;
        }
        else {
            if (daily.currentQuest != null) {
                DailyQuestInfo quest = daily.currentQuest;
                if (a.StartsWith("Nhiệm vụ đã hoàn thành")) {
                    bool hasNpc = a.IndexOf("Bò Mộng", StringComparison.OrdinalIgnoreCase) >= 0;
                    
                    if (hasNpc) {
                        quest.isDone = true;
                        quest.curCount = quest.needCount;
                    }
                    else {
                        try {
                            System.Text.RegularExpressions.Match pm = System.Text.RegularExpressions.Regex.Match(a, "(\\d[\\d.,]*)\\s*/\\s*(\\d[\\d.,]*)");
                            if (pm.Success) {
                                long p0 = 0;
                                long p1 = 0;
                                if (long.TryParse(pm.Groups[1].Value.Replace(".", "").Replace(",", ""), out p0) &&
                                    long.TryParse(pm.Groups[2].Value.Replace(".", "").Replace(",", ""), out p1)) {
                                    if (p1 == 100 && quest.needCount > 0 && quest.needCount != 100) {
                                        quest.curCount = (int)((p0 * (long)quest.needCount) / 100L);
                                    }
                                    else {
                                        quest.curCount = (int)p0;
                                        if (p1 > 0 && quest.needCount <= 0) {
                                            quest.needCount = (int)p1;
                                        }
                                    }
                                    if (p1 > 0 && p0 >= p1) {
                                        quest.isDone = true;
                                        if (quest.needCount > 0) {
                                            quest.curCount = quest.needCount;
                                        }
                                    }
                                }
                            }
                            else {
                                System.Text.RegularExpressions.Match pctm = System.Text.RegularExpressions.Regex.Match(a, "(\\d+)\\s*%");
                                long pct = 0;
                                if (pctm.Success && long.TryParse(pctm.Groups[1].Value, out pct)) {
                                    if (quest.needCount > 0) {
                                        quest.curCount = (int)((pct * (long)quest.needCount) / 100L);
                                    }
                                    if (pct >= 100) {
                                        quest.isDone = true;
                                        if (quest.needCount > 0) {
                                            quest.curCount = quest.needCount;
                                        }
                                    }
                                }
                            }
                        } catch { }
                    }
                }
                if (a.Contains("Khu vực đã đầy")) {
                    quest.zoneId = -1;
                }
            }
        }
    }
    if (info == null || info.infoWaitToShow == null) {
        return;
    }
    string cleaned = Res.changeString(a);
    
    if (0 < info.infoWaitToShow.Size()) {
        
        ChatLine last = (ChatLine)info.infoWaitToShow.LastElement();
        
        
        if (last != null && cleaned.Equals(last.text)) {
            return;
        }
    }
    if (10 < info.infoWaitToShow.Size()) {
        for (int k = 0; k < 5; k++) {
            
            info.infoWaitToShow.RemoveAt(0);
        }
    }
    info.addInfo(cleaned, b, null, false);
    if (info.infoWaitToShow.Size() == 1) {
        bubbleY = 0;
        Char chA = Char.GetChar();
        if (chA != null) {
            int chX = chA.cx;
            int camX = GameScr.camX;
            int dir = 0x14;
            if (chA.cDir == 1) {
                dir = -0x14;
            }
            bubbleX = (dir - camX) + chX;
        }
    }
    infoDone = false;
    return;
}

// RVA: 0x3CFA20 Offset: 0x3CE620 VA: 0x103CFA20
public void moveCamera() {
    if (info != null && info.infoWaitToShow != null && info.infoWaitToShow.Size() == 0 && bubbleY != -0x28) {
        info.timeW = info.timeW - 1;
        
        if (info.timeW < 1) {
            bubbleY = -0x28;
            
            info.time = 0;
            
            info.infoWaitToShow.removeAllElements();
            
            info.wrappedLines = null;
            
            info.timeW = 200;
        }
    }
    if (Equals(GameScr.ds_hvy)) {
        GameScr gc = GameScr.getNpcTask();
        
        if (gc.mh_ies != null) {
            return;
        }
    }
    if (updateEnabled == false) {
        return;
    }
    if (bubbleY != targetY) {
        int num1 = (targetY - bubbleY) * 4;
        uint var2 = (uint)(yFraction + num1);
        yDelta = num1;
        bubbleY = bubbleY + ((int)var2 >> 4);
        yFraction = (int)(var2 & 0xf);
    }
    if (bubbleX != targetX) {
        int num1 = (targetX - bubbleX) * 4;
        uint var2 = (uint)(xFraction + num1);
        xDelta = num1;
        bubbleX = bubbleX + ((int)var2 >> 4);
        xFraction = (int)(var2 & 0xf);
    }
    frameCounter = frameCounter + 1;
    if (frameCounter == 5) {
        frameCounter = 0;
        blinkState = blinkState == 0 ? 1 : 0;
    }
    if (info == null) {
        return;
    }
    if (info.info == null) {
        return;
    }
    if (infoDone == false) {
        if (0 < showDelay) {
            showDelay = showDelay - 1;
            if (showDelay == 0) {
                Panel gs = (Panel)(object)GameCanvas.panel;
                
                gs.setTypeMessage();
                gs.show();
            }
        }
        if (GameCanvas.gameTick % 3 == 0) {
            Char ch1 = Char.GetChar();
            
            if (ch1.cDir == 1) {
                Char ch2 = Char.GetChar();
                
                targetX = (ch2.cx - GameScr.camX) - 0x14;
            }
            Char ch3 = Char.GetChar();
            
            if (ch3.cDir == -1) {
                Char ch4 = Char.GetChar();
                
                targetX = (ch4.cx - GameScr.camX) + 0x14;
            }
            if (targetX < 0x19) {
                
                targetX = targetX + info.sayWidth / 2;
            }
            if (GameCanvas.w - 0x18 <= targetX) {
                
                targetX = targetX - info.sayWidth / 2;
            }
            Char ch5 = Char.GetChar();
            
            int newY = (ch5.cy - GameScr.camY) - 0x28;
            targetY = newY;
            
            if (info.wrappedLines != null && newY < info.wrappedLines.Length * 0xc + 0x16) {
                targetY = info.wrappedLines.Length * 0xc + 0x16;
            }
            
            if (info.info.sender != null) {
                if (info.W + 0x9b < GameCanvas.w - 0x32) {
                    targetX = (GameCanvas.w - info.W / 2) - 0x3c;
                    targetY = info.H + 10;
                }
                else {
                    targetX = (GameCanvas.w - info.W / 2) - 0x14;
                    targetY = info.H + 0x2d;
                    if ((GameCanvas.w <= GameCanvas.h && 0xdb < GameCanvas.w) == false) {
                        targetX = (GameCanvas.w - info.W / 2) - 0x14;
                        targetY = info.H + 10;
                    }
                }
            }
        }
    }
    Char chT = Char.GetChar();
    
    animPhase = bubbleX <= chT.cx - GameScr.camX ? 1 : -1;
    
    if (info.info == null) {
        return;
    }
    
    int vecSize = info.infoWaitToShow.Size();
    if (vecSize < 2) {
        if (info.infoWaitToShow.Size() != 1) {
            return;
        }
        if (info.info.scrollLength == 0) {
            info.time = info.time + 1;
            if (info.info.showTime <= info.time) {
                infoDone = true;
            }
            if (info.time == info.info.showTime) {
                targetY = -0x28;
                Char chA = Char.GetChar();
                
                int dirA = 0x14;
                if (chA.cDir == 1) {
                    dirA = -0x14;
                }
                Char chA2 = Char.GetChar();
                
                targetX = (dirA - GameScr.camX) + chA2.cx;
            }
            if (info.time < info.info.showTime + 0x14) {
                return;
            }
            info.time = 0;
            
            info.infoWaitToShow.removeAllElements();
            info.wrappedLines = null;
            info.timeW = 200;
            return;
        }
        else {
            info.info.endTime = mSystem.CurrentTimeMillis();
            if (999 < info.info.endTime - info.info.startTime) {
                info.info.startTime = mSystem.CurrentTimeMillis();
                info.info.scrollLength = info.info.scrollLength - 1;
            }
            if (info.info.scrollLength != 0) {
                return;
            }
            infoDone = true;
            targetY = -0x28;
            Char chB = Char.GetChar();
            
            int dirB = 0x14;
            if (chB.cDir == 1) {
                dirB = -0x14;
            }
            Char chB2 = Char.GetChar();
            
            targetX = (dirB - GameScr.camX) + chB2.cx;
            info.time = 0;
            
            info.infoWaitToShow.removeAllElements();
            info.wrappedLines = null;
            cmdChat = null;
            return;
        }
    }
    else {
        if (info.info.scrollLength == 0) {
            info.time = info.time + 1;
            if (info.time < info.info.showTime) {
                return;
            }
            info.time = 0;
            
            info.infoWaitToShow.RemoveAt(0);
            
            object firstC = info.infoWaitToShow.FirstElement();
            info.info = (ChatLine)firstC;
            info.getInfo();
            return;
        }
        else {
            info.info.endTime = mSystem.CurrentTimeMillis();
            if (999 < info.info.endTime - info.info.startTime) {
                info.info.startTime = mSystem.CurrentTimeMillis();
                info.info.scrollLength = info.info.scrollLength - 1;
            }
            if (info.info.scrollLength != 0) {
                return;
            }
            
            info.infoWaitToShow.RemoveAt(0);
            
            if (info.infoWaitToShow.Size() == 0) {
                return;
            }
            object firstD = info.infoWaitToShow.FirstElement();
            info.info = (ChatLine)firstD;
            info.getInfo();
            return;
        }
    }
}

// RVA: 0x3CF470 Offset: 0x3CE070 VA: 0x103CF470
public void Paint(mGraphics a) {
    if (Equals(GameScr.ds_hvy)) {
        GameScr gc = GameScr.getNpcTask();
        
        if (gc.isBagFull()) {
            return;
        }
    }
    if (Equals(GameScr.ds_hvy)) {
        GameScr gc2 = GameScr.getNpcTask();
        
        if (gc2.mh_ies != null) {
            return;
        }
    }
    if (GameScr.isPaintReady == false) {
        return;
    }
    if (GameCanvas.currentScreen != (object)GameScr.getNpcTask()) {
        if (GameCanvas.currentScreen != (object)CrackBallScr.Instance()) {
            return;
        }
    }
    if (ChatPopup.serverChatPopUp != null) {
        return;
    }
    if (updateEnabled == false) {
        return;
    }
    if (Char.ischangingMap) {
        return;
    }
    Panel gs = (Panel)(object)GameCanvas.panel;
    
    if (gs.isShow) {
        if (Equals(GameScr.ds_hvy)) {
            return;
        }
    }
    
    int h1 = a.getClipY();
    int x1 = a.GetTranslateX();
    a.Translate(-h1, -x1);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    
    info.Paint(a, bubbleX, bubbleY, animPhase);
    
    if (info.info != null && info.info.sender == null && intGrid_ikg != null) {
        Char ch = Char.GetChar();
        if (ch != null && ch.planet >= 0 && ch.planet < intGrid_ikg.Length) {
            int[] row = intGrid_ikg[ch.planet];
            if (row != null && blinkState >= 0 && blinkState < row.Length) {
                int partId = row[blinkState];
                SmallImage.PaintPart(a, partId, bubbleX, (GameCanvas.gameTick % 10 > 5 ? 1 : 0) + 3 + bubbleY, animPhase != 1 ? 2 : 0, GraphicsAnchors.anchorCenter);
            }
        }
    }
    int h2 = a.getClipY();
    int x2 = a.GetTranslateX();
    a.Translate(-h2, -x2);
    return;
}

// RVA: 0x3CF3E0 Offset: 0x3CDFE0 VA: 0x103CF3E0
public void update() {
  int var3 = 0;
  while (true) {
    if (intGrid_ikg.Length <= var3) {
      return;
    }
    intGrid_ikg[var3] = new int[3];
    var3 = var3 + 1;
  }
}

// RVA: 0x3CF0F0 Offset: 0x3CDCF0 VA: 0x103CF0F0
public InfoMe() {
    intGrid_ikg = new int[3][];
    info = new Info();
    info.infoWaitToShow = new MyVector();
    updateEnabled = true;
    for (int i = 0; i < intGrid_ikg.Length; i++) {
        intGrid_ikg[i] = new int[3];
    }
}

// RVA: 0x3D0670 Offset: 0x3CF270 VA: 0x103D0670
public void addInfoWithChar(string a, Char b, bool c) {
  charId = b.cID;
  info.addInfo(a, 3, b, c);
  infoDone = 0 != 0;
  return;
}

// RVA: 0x3CFA10 Offset: 0x3CE610 VA: 0x103CFA10
public void SetChannel(int a) {
  showDelay = a;
  return;
}

// RVA: 0x3CF240 Offset: 0x3CDE40 VA: 0x103CF240
public static InfoMe GetInstance() {
    if (me != null) {
        return me;
    }
    me = new InfoMe();
    return me;
}
}


