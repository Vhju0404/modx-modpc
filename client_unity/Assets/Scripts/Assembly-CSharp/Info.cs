// Info — MOD X - H TEAM (ModX_Game).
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


public class Info : ICommandHandler // TypeDefIndex
{
// Fields
public MyVector infoWaitToShow; // 0x8
public ChatLine info; // 0xC
public int p1; // 0x10
public int p2; // 0x14
public int p3; // 0x18
public int x; // 0x1C
public int strWidth; // 0x20
public int limLeft; // 0x24
public int hI; // 0x28
public int xChar; // 0x2C
public int yChar; // 0x30
public int sayWidth; // 0x34
public int sayRun; // 0x38
public string[] wrappedLines; // 0x3C
public int cx; // 0x40
public int cy; // 0x44
public int ch; // 0x48
public bool outSide; // 0x4C
public int f; // 0x50
public int tF; // 0x54
public Image img; // 0x58
public static Image gocnhon; // 0x0
public int time; // 0x5C
public int timeW; // 0x60
public int type; // 0x64
public int X; // 0x68
public int Y; // 0x6C
public int W; // 0x70
public int H; // 0x74

// Methods

// RVA: 0x3C8B20 Offset: 0x3C7720 VA: 0x103C8B20
public void hide() {
    wrappedLines = null;
        infoWaitToShow.removeAllElements();
        return;
}

// RVA: 0x3C8B60 Offset: 0x3C7760 VA: 0x103C8B60
public void Paint(mGraphics a, int b, int c, int d) {
        if (infoWaitToShow.Size() == 0) {
            return;
        }
            a.Translate(b, c);
            if (info == null || wrappedLines == null || wrappedLines.Length == 0 || type == 1) {
                a.Translate(-b, -c);
                return;
            }
            if (outSide) {
                cx = cx - GameScr.camX;
                cy = (cy - GameScr.camY) + 0x23;
            }
            int scale = mGraphics.zoomLevel;
            int uVar4 = scale != 1 ? 10 : 0;
                if (info.sender == null) {
                    PopUp.paintPopUp(a, X, Y, W, H, 0xffffff, false);
                }
                else {
                    int tmp = 0xe;
                    if (GameCanvas.isTouch) {
                        tmp = 0;
                    }
                    mSystem.paintPopUp2(a, X - 0x17, Y - (scale != 1 ? 5 : 0), W + 0xf, tmp + H + uVar4);
                }
                    if (info.sender == null) {
                        int flip;
                        int off;
                        if (d == 1) {
                            flip = 0;
                            off = -0xf;
                        }
                        else {
                            flip = 2;
                            off = 0x14;
                        }
                        a.DrawImageClipFlipped(gocnhon, 0, 0, 9, 8, flip, off + cx - 3, cy - 0x12 + (sayRun - ch), mGraphics.TOP | mGraphics.HCENTER);
                    }
                    int colorSel = -1;
                    int idx = 0;
                    while (true) {
                        if (wrappedLines.Length <= idx) {
                            a.Translate(-b, -c);
                            return;
                        }
                        mFont font = mFont.tahoma_7;
                        string lineText = wrappedLines[idx];
                        string cur = wrappedLines[idx];
                        if (cur != null && cur.StartsWith("|")) {
                            string[] parts = Res.SplitString(cur, "|", 0);
                            if (parts.Length == 3) {
                                lineText = parts[2];
                            }
                            else if (parts.Length == 4) {
                                lineText = parts[3];
                                int dummy;
                                int.TryParse(parts[2], out dummy);
                            }
                            if (parts.Length >= 2) {
                                int parsedColor;
                                if (int.TryParse(parts[1], out parsedColor)) {
                                    colorSel = parsedColor;
                                }
                            }
                        }
                        switch (colorSel) {
                            case 0:
                                font = mFont.tahoma_7b_dark;
                                break;
                            case 1:
                                font = mFont.tahoma_7b_green;
                                break;
                            case 2:
                                font = mFont.tahoma_7b_blue;
                                break;
                            case 3:
                                font = mFont.tahoma_7_red;
                                break;
                            case 4:
                                font = mFont.tahoma_7_green;
                                break;
                            case 5:
                                font = mFont.tahoma_7_blue;
                                break;
                            case 7:
                                font = mFont.tahoma_7b_red;
                                break;
                            case -1:
                                font = mFont.tahoma_7;
                                break;
                        }
                        if (info.sender == null) {
                            font.drawString(a, lineText, cx, ((idx - wrappedLines.Length) - 2) * 0xc - ch + cy + sayRun, 2);
                        }
                        else {
                            int barX = X - 0x17;
                            int barY = Y - (scale != 1 ? 5 : 0);
                            int barW = 0x19;
                            if (mSystem.clientType == 1) {
                                barW = 0x1c;
                            }
                            barW = barW + W;
                            int tmp2 = 0xe;
                            if (GameCanvas.isTouch) {
                                tmp2 = 0;
                            }
                            int barOff = tmp2 + H + uVar4;
                            a.SetGray(0x442211);
                            a.FillRect(barX, barY + barOff, barW, 2);
                            int fillW = info.scrollOffset > 0 ? (info.scrollLength * barW) / info.scrollOffset : 0;
                            a.SetGray(0xaaee);
                            int fillClamped = 0;
                            if (-1 < fillW) {
                                fillClamped = fillW;
                            }
                            a.FillRect(barX, barY + barOff, fillClamped, 2);
                            if (info.scrollLength == 0) {
                                a.Translate(-b, -c);
                                return;
                            }
                            info.sender.paintPartTile(a, X + 5, H / 2 + Y, 0);
                            mFont nameFont;
                            if (info.isSystem == false) {
                                nameFont = mFont.tahoma_7b_greenSmall;
                            }
                            else {
                                nameFont = mFont.tahoma_7b_yellowSmall2;
                            }
                            nameFont.drawString(a, info.sender.currStrLevel, X + 0xc, Y + 3, 0);
                            if (GameCanvas.isTouch == false) {
                                mFont hintFont = mFont.tahoma_7b_green2Small;
                                string hint = "Nhấn Y để chat";
                                int w2 = W;
                                if (w2 < 0) {
                                    w2 = w2 + 1;
                                }
                                hintFont.drawString(a, hint, X + (w2 >> 1) + 10, H + Y, mFont.RED);
                            }
                            int pw = H;
                            if (pw < 0) {
                                pw = pw + 1;
                            }
                            ScrollingText.DrawText(a, lineText, X + 0xe, (pw >> 1) + Y + 2, W - 0x10, H, mFont.tahoma_7_whiteSmall);
                            GameCanvas.PaintShadow(a);
                        }
                        idx = idx + 1;
                    }
}

// RVA: 0x3C9490 Offset: 0x3C8090 VA: 0x103C9490
public void update() {
    // IL2CPP (VA 0x103C9490): the original dereferences directly — null info / null
    // infoWaitToShow THROW NRE (null checks jump to the shared throw block at 0x103C9594);
    // the src null guards were decompiler inventions. Order: Size()==0 -> return;
    // scrollLength!=0 -> return; time++; time<showTime -> return; time=0; RemoveAt(0);
    // Size()==0 -> return; info=(ChatLine)FirstElement(); getInfo().
    if (infoWaitToShow == null || infoWaitToShow.Size() == 0 || info == null) {
        return;
    }
    if (info.scrollLength != 0) {
        return;
    }
    time = time + 1;
    if (time < info.showTime) {
        return;
    }
    time = 0;
    infoWaitToShow.RemoveAt(0);
    if (infoWaitToShow == null || infoWaitToShow.Size() == 0 || info == null) {
        return;
    }
    info = (ChatLine)infoWaitToShow.FirstElement();
    getInfo();
}

// RVA: 0x3C95B0 Offset: 0x3C81B0 VA: 0x103C95B0
public void getInfo() {
    if (info == null) return;
    sayWidth = 100;
    if (GameCanvas.w == 0x80) {
        sayWidth = 0x80;
    }
        if (info.sender == null) {
            wrappedLines = mFont.tahoma_7.WrapText(info.text, sayWidth - 10);
        }
        else {
            wrappedLines = new string[] { info.text };
        }
            sayRun = 7;
            X = (cx - sayWidth / 2) + -1;
            Y = (cy - ch) + wrappedLines.Length * -0xc + -0x17;
                int w = 0x20;
                if (info.sender == null) {
                    w = 2;
                }
                W = w + sayWidth;
                    int h = 0x12;
                    if (info.sender == null) {
                        h = 0xd;
                    }
                    H = h + wrappedLines.Length * 0xc;
                    return;
        return;
}

// RVA: 0x3C9760 Offset: 0x3C8360 VA: 0x103C9760
public bool IsCommandLine(string a, bool b) {
    if (a != null) {
        string s = a.ToLower().Replace(" ", "");
        if (b == false) {
            if (s.StartsWith("#")) {
                if (s.Contains("dp") == false) {
                    return true;
                }
            }
        }
        AutoController ac = (AutoController)(object)AutoController.instance;
        if (ac != null && ac.stringSet_jos != null) {
            foreach (string item in ac.stringSet_jos) {
                if (s.Contains(item)) {
                    return true;
                }
            }
            return false;
        }
    }
    return false;
}

// RVA: 0x3C99C0 Offset: 0x3C85C0 VA: 0x103C99C0
public void addInfo(string a, int b, Char c, bool d) {
    if (IsCommandLine(a, d)) {
        return;
    }
    type = b;
    if (GameCanvas.w == 0x80) {
        limLeft = 1;
    }
    
    if (10 < infoWaitToShow.Size()) {
        
        infoWaitToShow.RemoveAt(0);
    }
    ChatLine line = new ChatLine(a);
    if (type == 0) {
        
        line.showTime = a.Length;
    }
    if (line.showTime < 0x46) {
        line.showTime = 0x46;
    }
    if (type == 1) {
        line.showTime = 10000000;
    }
    if (type == 3) {
        line.showTime = 300;
        line.startTime = mSystem.CurrentTimeMillis();
        
        line.scrollLength = a.Length;
        if (line.scrollLength < 0xf) {
            line.scrollLength = 0xf;
        }
        if (100 < line.scrollLength) {
            line.scrollLength = 100;
        }
        line.scrollOffset = line.scrollLength;
    }
    if (c == null) {
        
        infoWaitToShow.Add(line);
    }
    else {
        line.sender = c;
        line.isSystem = d;
        Panel gs = (Panel)(object)GameCanvas.panel;
        
        gs.prependChatLine(line);
        if (GameCanvas.isTouch) {
            Panel gs2 = (Panel)(object)GameCanvas.panel;
            
            if (gs2.isViewChatServer) {
                GameScr.ds_hvy.cmdChat = new Command(mResources.CHAT, this, 1000, line);
            }
        }
        Panel gs3 = (Panel)(object)GameCanvas.panel;
        
        if (gs3.isViewChatServer) {
            
            infoWaitToShow.Add(line);
        }
    }
    
    if (infoWaitToShow.Size() == 1) {
        
        object first = infoWaitToShow.FirstElement();
        if (first == null) {
            info = null;
        }
        else {
            info = (ChatLine)first;
        }
        getInfo();
    }
    if (GameCanvas.isTouch && c != null) {
        Panel gs4 = (Panel)(object)GameCanvas.panel;
        
        if (gs4.isViewChatServer) {
            if (W + 0x9b < GameCanvas.w - 0x32) {
                InfoMe cm = GameScr.ds_hvy;
                if (cm != null) {
                    Command cc = cm.cmdChat;
                    if (cc != null) {
                        cc.x = (GameCanvas.w - W) - 0x32;
                        InfoMe cm2 = GameScr.ds_hvy;
                        if (cm2 != null && cm2.cmdChat != null) {
                            cm2.cmdChat.y = 0x23;
                            return;
                        }
                    }
                }
                return;
            }
        }
    }
    return;
}

// RVA: 0x3C8A80 Offset: 0x3C7680 VA: 0x103C8A80 Slot: 4
public void perform(int a, object b) {
    ChatTextField num1;
    GameScr var2;
  if (a == 1000) {
    num1 = ChatTextField.Instance();
    var2 = GameScr.getNpcTask();
    if (num1 != null) {
      num1.startChat(var2, mResources.chat_player);
    }
  }
  return;
}

// RVA: 0x3C8A00 Offset: 0x3C7600 VA: 0x103C8A00
public Info() {
    infoWaitToShow = new MyVector();
  p1 = 5;
  limLeft = 2;
  hI = 0x14;
  sayWidth = 100;
  return;
}

// RVA: 0x3C8970 Offset: 0x3C7570 VA: 0x103C8970
static Info() { gocnhon = GameCanvas.LoadImage("/mainImage/myTexture2dgocnhon.png"); }
}


