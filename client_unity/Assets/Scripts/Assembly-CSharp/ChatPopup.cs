// QuestDialog — MOD X - H TEAM (ModX_Game).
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


public class ChatPopup : Effect2, ICommandHandler // TypeDefIndex
{
// Fields
public int sayWidth; // 0x8
public int delay; // 0xC
public int sayRun; // 0x10
public string[] stringArray_fzi; // 0x14
public string text_fzj; // 0x18
public int cx; // 0x1C
public int cy; // 0x20
public int ch; // 0x24
public int cmx; // 0x28
public int cmy; // 0x2C
public int lim; // 0x30
public Npc c; // 0x34
private bool outSide; // 0x38
public static long curr; // 0x0
public static long last; // 0x8
private int currentLine; // 0x3C
private string[] stringArray_fzv; // 0x40
public Command cmdNextLine; // 0x44
public Command cmdMsg1; // 0x48
public Command cmdMsg2; // 0x4C
public static ChatPopup currChatPopup; // 0x10
public static ChatPopup serverChatPopUp; // 0x14
public static string nextMultiChatPopUp; // 0x18
public static Npc nextChar; // 0x1C
public bool isShopDetail; // 0x50
public sbyte starSlot; // 0x51
public sbyte maxStarSlot; // 0x52
public int mH; // 0x54
public static Scroll scr; // 0x20
public static bool isHavePetNpc; // 0x24
public int dx; // 0x58
public static int performDelay; // 0x28
public int dy; // 0x5C
public int indexStar; // 0x60
public int second; // 0x64
private SpriteEffect[] saoPoint; // 0x68
private int indexStar2; // 0x6C
private int nMaxslot_duoi; // 0x70
public bool[] boolArray_gar; // 0x74
public static int numSlot = 7; // 0x2C
private int nMaxslot_tren; // 0x78
private int nslot_duoi; // 0x7C
private int strY; // 0x80
private Image imgStar; // 0x84
public int iconID; // 0x88
private int pxx; // 0x8C
public bool isClip; // 0x90
public static int cmyText; // 0x30
private int pyy; // 0x94
private int dragStartY; // 0x98
public bool isDragging; // 0x9C

// Methods

// RVA: 0x17ABD0 Offset: 0x1797D0 VA: 0x1017ABD0 Slot: 4
public override void update() {
    if (ChatPopup.scr == null)
    {
        InfoMe cm0 = GameScr.ds_hvx;
        
        cm0.updateEnabled = true;
    }
    else
    {
        ChatPopup.scr.Update();
    }
    Menu menu = GameCanvas.menu;
    
    bool showing = menu.showMenu;
    iconID = 0;
    if (!showing)
    {
        GameScr canvas = GameScr.getNpcTask();
        
        if (canvas.right == null && GameScr.getNpcTask().left == null && GameScr.getNpcTask().center == null && cmdNextLine == null && cmdMsg1 == null)
        {
            cx = GameCanvas.w / 2 - sayWidth / 2 - 1;
            cy = (GameCanvas.h - ch) - 5;
        }
        else
        {
            iconID = 5;
            cx = GameCanvas.w / 2 - sayWidth / 2 - 1;
            cy = (GameCanvas.h - ch) - 0x14;
        }
    }
    else
    {
        cx = GameCanvas.w / 2 - sayWidth / 2 - 1;
        menu = GameCanvas.menu;
        
        cy = (menu.menuWidth - ch) - 2;
    }
    if (0 < delay)
    {
        delay = delay - 1;
    }
    if (ChatPopup.performDelay < 1)
    {
        InfoMe cm = GameScr.ds_hvx;
        cm.info.time = 0;
        int i = 0;
        while (i < GameScr.ds_hvx.info.infoWaitToShow.Size())
        {
            ChatLine elem = (ChatLine)GameScr.ds_hvx.info.infoWaitToShow.Get(i);
            if (elem.showTime != 0x46)
            {
                ChatLine elem2 = (ChatLine)GameScr.ds_hvx.info.infoWaitToShow.Get(i);
                elem2.showTime = 10;
            }
            i = i + 1;
        }
    }
    else
    {
        ChatPopup.performDelay = ChatPopup.performDelay - 1;
    }
    if (1 < sayRun)
    {
        sayRun = sayRun - 1;
    }
    bool keep = 0 < delay && (c == null || Char.chatPopup == this);
    if (keep)
    {
        return;
    }
    // PIN (VA 0x1017B0EB/0x1017B127): native has NO silent-return guards here —
    // both vEffect2Outside and vEffect2 null go to the shared NRE-throw stub
    // (je 0x1017B138 = call 0x100BDBD0). The original called addElement
    // unconditionally (callvirt implicit NRE); the `if (vec != null)` guards
    // were invented by recovery. Removed (F3).
    MyVector vec = Effect2.vEffect2Outside;
    vec.addElement(this);
    MyVector vec2 = Effect2.vEffect2;
    vec2.addElement(this);
}

// RVA: 0x17A430 Offset: 0x179030 VA: 0x1017A430
public static ChatPopup Create(string a, int b, Npc c_arg, int d) {
    if (a == null)
    {
        a = string.Empty;
    }
    ChatPopup.performDelay = 10;
    ChatPopup dialog = new ChatPopup();
    Menu menu = GameCanvas.menu;
    int w = GameCanvas.w;
    int menuAdjust = 0;
    if (menu.showMenu)
    {
        menu = GameCanvas.menu;
        menuAdjust = menu.menuY;
    }
    dialog.sayWidth = (w - 0x1E) - menuAdjust;
    dialog.text_fzj = a;
    if (0x140 < dialog.sayWidth)
    {
        dialog.sayWidth = 0x140;
    }
    if (a.Length < 10)
    {
        dialog.sayWidth = 0x40;
    }
    if (GameCanvas.w == 0x80)
    {
        dialog.sayWidth = 0x80;
    }
    mFont font = mFont.tahoma_7_red;
    dialog.stringArray_fzi = font.WrapText(a, dialog.sayWidth - 10);
    dialog.delay = b;
    dialog.c = c_arg;
    dialog.pxx = d;
    Char.chatPopup = dialog;
    dialog.ch = dialog.stringArray_fzi.Length * 0xC - dialog.sayRun + 0x19;
    if (GameCanvas.h - 0x50 < dialog.ch)
    {
        dialog.ch = GameCanvas.h - 0x50;
    }
    dialog.dx = 10;
    menu = GameCanvas.menu;
    if (menu.showMenu)
    {
        dialog.dx = 0;
    }
    MyVector vec = Effect2.vEffect2;
    vec.Add(dialog);
    ChatPopup.isHavePetNpc = false;
    if (c_arg != null && c_arg.cID == 5)
    {
        ChatPopup.isHavePetNpc = true;
        InfoMe cm = GameScr.ds_hvx;
        cm.HandleSystemMessage(string.Empty, 1);
    }
    long now = mSystem.CurrentTimeMillis();
    ChatPopup.last = now;
    ChatPopup.curr = now;
    dialog.ch = dialog.ch + 0xF;
    return dialog;
}

// RVA: 0x17A810 Offset: 0x179410 VA: 0x1017A810
public static ChatPopup CreateSimple(string a, int b, Npc c_arg) {
    if (a == null)
    {
        a = string.Empty;
    }
    if (a.Contains("Nhiệm vụ cấp độ"))
    {
        AutoDailyTaskModule module = (AutoDailyTaskModule)(object)AutoDailyTaskModule.instance;
        if (module != null && module.flagEnabled != null && module.flagEnabled.value)
        {
            try {
                module.SetStatusText(a);
            } catch { }
        }
    }
    ChatPopup.performDelay = 10;
    ChatPopup dialog = new ChatPopup();
    Menu menu = GameCanvas.menu;
    int w = GameCanvas.w;
    int menuAdjust = 0;
    if (menu.showMenu)
    {
        menu = GameCanvas.menu;
        menuAdjust = menu.menuY;
    }
    dialog.sayWidth = (w - 0x1E) - menuAdjust;
    if (0x140 < dialog.sayWidth)
    {
        dialog.sayWidth = 0x140;
    }
    if (a.Length < 10)
    {
        dialog.sayWidth = 0x40;
    }
    if (GameCanvas.w == 0x80)
    {
        dialog.sayWidth = 0x80;
    }
    mFont font = mFont.tahoma_7_red;
    dialog.stringArray_fzi = font.WrapText(a, dialog.sayWidth - 10);
    dialog.delay = b;
    dialog.c = c_arg;
    Char.chatPopup = dialog;
    dialog.ch = dialog.stringArray_fzi.Length * 0xC - dialog.sayRun + 0x19;
    if (GameCanvas.h - 0x50 < dialog.ch)
    {
        dialog.ch = GameCanvas.h - 0x50;
    }
    dialog.dx = 10;
    menu = GameCanvas.menu;
    if (menu.showMenu)
    {
        dialog.dx = 0;
    }
    MyVector vec = Effect2.vEffect2;
    vec.Add(dialog);
    ChatPopup.isHavePetNpc = false;
    if (c_arg != null && c_arg.cID == 5)
    {
        ChatPopup.isHavePetNpc = true;
        InfoMe cm = GameScr.ds_hvx;
        cm.HandleSystemMessage(string.Empty, 1);
    }
    long now = mSystem.CurrentTimeMillis();
    ChatPopup.last = now;
    ChatPopup.curr = now;
    return dialog;
}

// RVA: 0x17A190 Offset: 0x178D90 VA: 0x1017A190
public static void addNextPopUpMultiLine(string a, Npc b) {
  ChatPopup.nextMultiChatPopUp = a;
  ChatPopup.nextChar = b;
  if (ChatPopup.currChatPopup == null) {
    ChatPopup.addBigMessage(ChatPopup.nextMultiChatPopUp, 100000, ChatPopup.nextChar);
    ChatPopup.nextMultiChatPopUp = null;
    ChatPopup.nextChar = null;
  }
  return;
}

// RVA: 0x17BEE0 Offset: 0x17AAE0 VA: 0x1017BEE0
public void PaintText(mGraphics a, int b) {
    int x = cx;
    int y = cy;
    int w = sayWidth;
    if (a != null)
    {
        int clipH = a.getClipY();
        int transX = a.GetTranslateX();
        a.Translate(0, -b);
        if (x < 1 || y < 1)
        {
            Panel screen = (Panel)(object)GameCanvas.panel;
            
            if (!screen.isShow)
            {
                return;
            }
        }
        int colorCode = -1;
        uint i = 0;
        while (true)
        {
            if (stringArray_fzi.Length <= (int)i)
            {
                GameCanvas.PaintShadow(a);
                a.Translate(clipH, transX);
                return;
            }
            string line = stringArray_fzi[(int)i];
            if (line == null)
            {
                i = i + 1;
                continue;
            }
            if (!line.StartsWith("--"))
            {
                int align = 2;
                mFont font = mFont.tahoma_7_white;
                string text = stringArray_fzi[(int)i];
                if (text == null)
                {
                    i = i + 1;
                    continue;
                }
                if (text.StartsWith("|"))
                {
                    string[] parts = Res.SplitString(text, "|", 0);
                    if (parts != null && parts.Length >= 2)
                    {
                        if (parts.Length == 3)
                        {
                            text = parts[2];
                        }
                        else if (parts.Length >= 4)
                        {
                            text = parts[3];
                            int parsedAlign;
                            if (int.TryParse(parts[2], out parsedAlign))
                            {
                                align = parsedAlign;
                            }
                        }
                        int parsedColor;
                        if (int.TryParse(parts[1], out parsedColor))
                        {
                            colorCode = parsedColor;
                        }
                    }
                }
                switch (colorCode)
                {
                    case 0:
                        font = mFont.tahoma_7b_white;
                        break;
                    case 1:
                        font = mFont.tahoma_7b_green;
                        break;
                    case 2:
                        font = mFont.tahoma_7b_red;
                        break;
                    case -1:
                        font = mFont.tahoma_7_white;
                        break;
                }
                string line2 = stringArray_fzi[(int)i];
                if (line2 == null)
                {
                    i = i + 1;
                    continue;
                }
                if (!line2.StartsWith("<"))
                {
                    if (align == 2)
                    {
                        if (font == null)
                        {
                            i = i + 1;
                            continue;
                        }
                        font.drawString(a, text, w / 2 + x, (int)(i * 0xC - iconID) + y + sayRun, 2);
                    }
                    else if (align == 1)
                    {
                        if (font == null)
                        {
                            i = i + 1;
                            continue;
                        }
                        font.drawString(a, text, w + x - 5, (int)(i * 0xC - iconID) + y + sayRun, 1);
                    }
                }
                else
                {
                    string[] parts = Res.SplitString(line2, "<", 0);
                    string[] parts2 = (parts != null && parts.Length >= 2) ? Res.SplitString(parts[1], ">", 1) : null;
                    if (parts2 != null && parts2.Length >= 3)
                    {
                        if (second == 0)
                        {
                            int parsedSec;
                            if (int.TryParse(parts2[1], out parsedSec))
                            {
                                second = parsedSec;
                            }
                        }
                        else
                        {
                            ChatPopup.curr = mSystem.CurrentTimeMillis();
                            if (ChatPopup.curr - ChatPopup.last > 999)
                            {
                                ChatPopup.last = ChatPopup.curr;
                                second = second - 1;
                            }
                        }
                        string text2 = string.Concat(second.ToString(), " ", parts2[2]);
                        if (font != null)
                        {
                            font.drawString(a, text2, w / 2 + x, (int)(i * 0xC - iconID) + y + sayRun, align);
                        }
                    }
                    else if (font != null)
                    {
                        font.drawString(a, text, w / 2 + x, (int)(i * 0xC - iconID) + y + sayRun, align);
                    }
                }
            }
            else
            {
                a.SetGray(0xFFFFFF);
                a.FillRect(x + 10, sayRun + y + (int)i * 0xC - 6, w - 0x14, 1);
            }
            i = i + 1;
        }
    }
    else
    {
        return;
    }
}

// RVA: 0x17A290 Offset: 0x178E90 VA: 0x1017A290
public static void addBigMessage(string a, int b, Npc c_arg) {
    // PIN (VA 0x1017A358, Rizin+Capstone): native EH TryLevel is set to 0 only
    // at 0x1017A358, immediately before SetStatusText — the try covers ONLY
    // that call. a.StartsWith (0x1017A305 jz NRE 0x1017A41C) and the
    // module/flagEnabled checks run with TryLevel=-1, i.e. their NREs propagate
    // uncaught. The wide try in recovery was invented. Fixed (F5).
    if (a != null && a.Contains("Nhiệm vụ cấp độ"))
    {
        AutoDailyTaskModule module = (AutoDailyTaskModule)(object)AutoDailyTaskModule.instance;
        if (module != null && module.flagEnabled != null && module.flagEnabled.value)
        {
            try {
                module.SetStatusText(a);
            } catch { }
        }
    }
    InfoMe cm = GameScr.ds_hvx;
    if (cm != null)
    {
        cm.HandleSystemMessage(a, 0);
    }
}

// RVA: 0x17D240 Offset: 0x17BE40 VA: 0x1017D240 Slot: 6
public void perform(int a, object b) {
    if (a == 1000)
    {
        // PIN (VA 0x1017D2FB/0x1017D3AE, Rizin+Capstone): native throws NRE when
        // dd_hmr is null (je 0x1017D9AA = call 0x100BDBD0) — the `if (cfg != null)`
        // guard was invented by recovery; the try wraps the cfg load (EH TryLevel
        // set to 0 at 0x1017D2D8 before the load), so a null cfg throws inside the
        // try and is swallowed by catch(Exception), then CloseMenu still runs.
        // Also the original calls cfg2.Connect() (0x1014FDD0, empty `return;`)
        // on the !isPC path after the cfg2 null check — missing in recovery.
        // (The dis label "SoundMn::newKame()" at 0x1014FDD0 is the shared empty
        // stub's arbitrary representative name; the receiver here is a
        // ServerConfig, and dump.cs + ServerConfig.cs pin VA 0x1014FDD0 to
        // ServerConfig.Connect().) Fixed (F4).
        try {
            ServerConfig cfg = ServerConfig.dd_hmr;
            string s = null;
            if (b != null)
            {
                s = (string)b;
            }
            cfg.SendPlatformRequest(s);
        } catch (Exception) { }
        if (!Main.isPC)
        {
            ServerConfig cfg2 = ServerConfig.dd_hmr;
            if (cfg2 != null)
            {
                cfg2.Connect();
            }
        }
        else
        {
            a = 1001;
        }
        GameCanvas.CloseMenu();
    }
    if (a == 1001)
    {
        // PIN (VA 0x1017D46F-0x1017D526, Rizin+Capstone): native has no `cm`
        // local and no explicit throw — it dereferences GameScr.ds_hvx directly,
        // NRE-ing implicitly at each null (je 0x1017D9AA). The `if (cm != null)`
        // wrapper, the `if (ds_hvx != null && info != null)` guards and the
        // trailing `throw new NRE()` were invented by recovery. Fixed (F8).
        ChatPopup.scr = null;
        Char.chatPopup = null;
        ChatPopup.serverChatPopUp = null;
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.updateEnabled = true;
        }
        Char.isLockKey = false;
        if (!ChatPopup.isHavePetNpc)
        {
            return;
        }
        if (GameScr.ds_hvx != null && GameScr.ds_hvx.info != null)
        {
            GameScr.ds_hvx.info.time = 0;
            if (GameScr.ds_hvx.info.info != null)
            {
                GameScr.ds_hvx.info.info.showTime = 10;
            }
        }
        return;
    }
    if (a == 8000)
    {
        if (ChatPopup.performDelay < 1)
        {
            if (ChatPopup.currChatPopup == null)
            {
                return;
            }
            string[] arr = ChatPopup.currChatPopup.stringArray_fzv;
            uint next = (uint)(ChatPopup.currChatPopup.currentLine + 1);
            if (arr != null && (int)next < arr.Length)
            {
                ChatPopup newDlg = ChatPopup.CreateSimple(arr[(int)next], ChatPopup.currChatPopup.delay, ChatPopup.currChatPopup.c);
                newDlg.currentLine = (int)next;
                newDlg.stringArray_fzv = arr;
                newDlg.cmdNextLine = ChatPopup.currChatPopup.cmdNextLine;
                ChatPopup.currChatPopup = newDlg;
                return;
            }
            else
            {
                Char.chatPopup = null;
                ChatPopup.currChatPopup = null;
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.updateEnabled = true;
                }
                Char.isLockKey = false;
                if (ChatPopup.nextMultiChatPopUp != null)
                {
                    ChatPopup.addBigMessage(ChatPopup.nextMultiChatPopUp, 100000, ChatPopup.nextChar);
                    ChatPopup.nextMultiChatPopUp = null;
                    ChatPopup.nextChar = null;
                    return;
                }
                if (!ChatPopup.isHavePetNpc)
                {
                    return;
                }
                if (GameScr.ds_hvx == null || GameScr.ds_hvx.info == null || GameScr.ds_hvx.info.infoWaitToShow == null)
                {
                    return;
                }
                GameScr.ds_hvx.info.time = 0;
                int i = 0;
                while (true)
                {
                    if (GameScr.ds_hvx.info.infoWaitToShow.Size() <= i)
                    {
                        return;
                    }
                    ChatLine elem = (ChatLine)GameScr.ds_hvx.info.infoWaitToShow.Get(i);
                    if (elem != null && elem.showTime == 10000000)
                    {
                        elem.showTime = 10;
                    }
                    i = i + 1;
                }
            }
        }
    }
}

// RVA: 0x17B160 Offset: 0x179D60 VA: 0x1017B160 Slot: 5
public override void paint(mGraphics a) {
    GameScr canvas = GameScr.getNpcTask();
    if (canvas != null)
    {
        if (canvas.fireEventActive)
        {
            canvas = GameScr.getNpcTask();
            
            if (canvas.fireRefreshPending)
            {
                return;
            }
        }
        GameCanvas.PaintShadow(a);
        int w = sayWidth;
        int x = cx;
        int w2 = w + 2;
        int y = cy;
        int h = ch;
        if (x < 1 || y < 1)
        {
            Panel screen = (Panel)(object)GameCanvas.panel;
            
            if (!screen.isShow)
            {
                return;
            }
        }
        if (c != null)
        {
            SmallImage.PaintPart(a, c.avatar, x + 0xE, y + (GameCanvas.gameTick % 10 < 3 ? 1 : 0), 0, GraphicsAnchors.anchorBottomLeft);
        }
        if (pxx != 0)
        {
            SmallImage.PaintPart(a, pxx, w2 / 2 + x, ((GameCanvas.gameTick % 10 < 3 ? 1 : 0) - 0xF) + y + h, 0, GraphicsAnchors.anchorCenter);
        }
        PopUp.paintPopUp(a, x, y, w2, h, 0xFFFFFF, false);
        if (ChatPopup.scr != null)
        {
            
            a.setClip(x, y, w2, h - 0x10);
            a.Translate(0, -ChatPopup.scr.cmy);
        }
        int clipH = 0;
        int transX = 0;
        if (isClip)
        {
            
            clipH = a.getClipY();
            transX = a.GetTranslateX();
            a.setClip(x, y + 1, w2, h - 0x11);
            a.Translate(0, -ChatPopup.cmyText);
        }
        int colorCode = -1;
        uint i = 0;
        while (stringArray_fzi != null)
        {
            if (stringArray_fzi.Length <= (int)i)
            {
                if (isClip)
                {
                    GameCanvas.PaintShadow(a);
                    if (a == null)
                    {
                        break;
                    }
                    a.Translate(clipH, transX);
                }
                if (1 <= maxStarSlot)
                {
                    int divisor = MathUtils.max((int)(UnityEngine.Time.timeScale * 3.0), 3);
                    int total = maxStarSlot;
                    int frameIdx = (GameCanvas.gameTick / divisor) % 5;
                    if (9 < total)
                    {
                        total = 9;
                    }
                    int starIdx = 0;
                    while (true)
                    {
                        Image img;
                        if (starIdx < starSlot)
                        {
                            img = MainGameScreen.dl_kam[frameIdx + total * 5];
                        }
                        else
                        {
                            img = MainGameScreen.dl_kam[frameIdx];
                        }
                        
                        // PIN (VA 0x1017BD43-0x1017BD4F, Capstone): native computes w2/2
                        // with the signed-division idiom (test/jns/add 1/sar), NOT a
                        // shift — the `ww` local and the `if (w2 < 0) ww = w + 3;`
                        // conditional were invented by recovery. Fixed (F9b).
                        a.DrawImageSimple(img, (w2 / 2) + 0xC + (starIdx * 0x15 - (maxStarSlot * 0x15) / 2) + x, y + h - 0xF, 3);
                        starIdx = starIdx + 1;
                        if (maxStarSlot <= starIdx)
                        {
                            break;
                        }
                    }
                }
                goto Restore;
            }
            string line = stringArray_fzi[(int)i];
            if (line == null)
            {
                break;
            }
            if (!line.StartsWith("--"))
            {
                int align = 2;
                mFont font = mFont.tahoma_7;
                string text = stringArray_fzi[(int)i];
                if (text == null)
                {
                    break;
                }
                if (text.StartsWith("|"))
                {
                    string[] parts = Res.SplitString(text, "|", 0);
                    if (parts == null)
                    {
                        break;
                    }
                    if (parts.Length >= 2)
                    {
                        if (parts.Length == 3)
                        {
                            text = parts[2];
                        }
                        else if (parts.Length >= 4)
                        {
                            text = parts[3];
                            int parsedAlign;
                            if (int.TryParse(parts[2], out parsedAlign))
                            {
                                align = parsedAlign;
                            }
                        }
                        int parsedColor;
                        if (int.TryParse(parts[1], out parsedColor))
                        {
                            colorCode = parsedColor;
                        }
                    }
                }
                switch (colorCode)
                {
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
                    case 8:
                        font = mFont.tahoma_7b_yellow;
                        break;
                    case -1:
                        font = mFont.tahoma_7;
                        break;
                }
                string line2 = stringArray_fzi[(int)i];
                if (line2 == null)
                {
                    break;
                }
                if (!line2.StartsWith("<"))
                {
                    if (align == 2)
                    {
                        if (font == null)
                        {
                            break;
                        }
                        font.drawString(a, text, w / 2 + x, (int)((i + 1) * 0xC - iconID) + y + sayRun, 2);
                    }
                    else if (align == 1)
                    {
                        if (font == null)
                        {
                            break;
                        }
                        font.drawString(a, text, w + x - 5, (int)((i + 1) * 0xC - iconID) + y + sayRun, 1);
                    }
                }
                else
                {
                    string[] parts = Res.SplitString(line2, "<", 0);
                    if (parts == null)
                    {
                        break;
                    }
                    string[] parts2 = (parts.Length >= 2) ? Res.SplitString(parts[1], ">", 1) : null;
                    if (parts2 != null && parts2.Length >= 3)
                    {
                        if (second == 0)
                        {
                            int parsedSec;
                            if (int.TryParse(parts2[1], out parsedSec))
                            {
                                second = parsedSec;
                            }
                        }
                        else
                        {
                            ChatPopup.curr = mSystem.CurrentTimeMillis();
                            if (ChatPopup.curr - ChatPopup.last > 999)
                            {
                                ChatPopup.last = ChatPopup.curr;
                                second = second - 1;
                            }
                        }
                        string text2 = string.Concat(second.ToString(), " ", parts2[2]);
                        if (font == null)
                        {
                            break;
                        }
                        font.drawString(a, text2, w / 2 + x, (int)((i + 1) * 0xC - iconID) + y + sayRun, align);
                    }
                    else if (font != null)
                    {
                        font.drawString(a, text, w / 2 + x, (int)((i + 1) * 0xC - iconID) + y + sayRun, align);
                    }
                }
            }
            else
            {
                if (a == null)
                {
                    break;
                }
                a.SetGray(0);
                a.FillRect(x + 10, sayRun + y + (int)i * 0xC + 6, w - 0x12, 1);
            }
            i = i + 1;
        }
    Restore:
        if (a != null)
        {
            int ch_arg = a.getClipY();
            int tx = a.GetTranslateX();
            a.Translate(-ch_arg, -tx);
            a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            // PIN (VA 0x1017BE03-0x1017BE15, Capstone + DrawUtil.cs): native calls
            // GameCanvas.paintz.paintDefaultBg(a) (0x1014FDD0, empty `return;`)
            // before the cmdNextLine check — missing in recovery. Also native
            // reloads GameCanvas.paintz from statics for each use (no `panel`
            // local). Fixed (F10).
            GameCanvas.paintz.paintDefaultBg(a);
            if (cmdNextLine != null)
            {
                GameCanvas.paintz.DrawPanel(a, null, cmdNextLine, null);
            }
            if (cmdMsg1 != null)
            {
                GameCanvas.paintz.DrawPanel(a, cmdMsg1, null, cmdMsg2);
            }
            return;
        }
    }
    return;
}

// RVA: 0x17A0C0 Offset: 0x178CC0 VA: 0x1017A0C0
static ChatPopup() { }

// RVA: 0x17A0F0 Offset: 0x178CF0 VA: 0x1017A0F0
public ChatPopup() {
  sayWidth = 100;
  saoPoint = new SpriteEffect[0xe];
  boolArray_gar = new bool[0x14];
  ;
  return;
}

// RVA: 0x17C590 Offset: 0x17B190 VA: 0x1017C590
private void doKeyText(int a) {
    int var1;
  ChatPopup.cmyText = ChatPopup.cmyText + a * 0xc;
  if (ChatPopup.cmyText < 0) {
    ChatPopup.cmyText = 0;
  }
  if (lim < ChatPopup.cmyText) {
    var1 = lim;
    ChatPopup.cmyText = var1;
  }
  return;
}

// RVA: 0x17C660 Offset: 0x17B260 VA: 0x1017C660
public void updateKey() {
    bool ch4;
    bool[] arr7;
    int num7i;
    Scroll scr7;
    mScreen scrn7;
    Command cmd7;
    int var2i;
    Command var2c;
    int var3;
    int var5;
    int var6;
  if (isClip != false) {
    arr7 = GameCanvas.boolArray_hfq;
    if (arr7 == null) return;
    var5 = 8;
    if (Main.isPC != false) {
      var5 = 0x16;
    }
    if (arr7[var5]) {
      arr7 = GameCanvas.boolArray_hfq;
      var5 = 8;
      if (Main.isPC != false) {
        var5 = 0x16;
      }
      if (arr7 == null) return;
      arr7[var5] = false;
      doKeyText(1);
    }
    arr7 = GameCanvas.boolArray_hfq;
    if (arr7 == null) return;
    var5 = 2;
    if (Main.isPC != false) {
      var5 = 0x15;
    }
    if (arr7[var5]) {
      arr7 = GameCanvas.boolArray_hfq;
      var5 = 2;
      if (Main.isPC != false) {
        var5 = 0x15;
      }
      if (arr7 == null) return;
      arr7[var5] = false;
      doKeyText(unchecked((int)unchecked((int)0xffffffff)));
    }
    var2i = ch;
    var3 = cx;
    num7i = sayWidth;
    ch4 = GameCanvas.isPointer(var3, 0, num7i + 2, var2i);
    if (ch4 != false) {
      if (GameCanvas.isPointerSelect == false) {
        dragStartY = 0;
      }
      else {
        if (dragStartY == 0) {
          dragStartY = GameCanvas.py;
        }
        num7i = dragStartY;
        num7i = num7i - GameCanvas.py;
        pyy = num7i;
        if (num7i != 0) {
          ChatPopup.cmyText = ChatPopup.cmyText + pyy;
          dragStartY = GameCanvas.py;
        }
        if (ChatPopup.cmyText < 0) {
          ChatPopup.cmyText = 0;
        }
        if (lim < ChatPopup.cmyText) {
          var2i = lim;
          ChatPopup.cmyText = var2i;
        }
      }
    }
  }
  var5 = 8;
  if (ChatPopup.scr != null) {
    if (GameCanvas.isTouch != false) {
      scr7 = ChatPopup.scr;
      if (scr7 == null) return;
      scr7.GetRange();
    }
    arr7 = GameCanvas.boolArray_hfs;
    if (arr7 == null) return;
    var6 = 2;
    if (Main.isPC != false) {
      var6 = 0x15;
    }
    if (arr7[var6]) {
      scr7 = ChatPopup.scr;
      if (scr7 == null) return;
      scr7.cmtoY -= 12;
      scr7 = ChatPopup.scr;
      if (scr7 == null) return;
      if (scr7.cmtoY < 0) {
        scr7 = ChatPopup.scr;
        if (scr7 == null) return;
        scr7.cmtoY = 0;
      }
    }
    arr7 = GameCanvas.boolArray_hfs;
    if (arr7 == null) return;
    var6 = 8;
    if (Main.isPC != false) {
      var6 = 0x16;
    }
    if (arr7[var6]) {
      arr7 = GameCanvas.boolArray_hfq;
      if (Main.isPC != false) {
        var5 = 0x16;
      }
      if (arr7 == null) return;
      arr7[var5] = false;
      scr7 = ChatPopup.scr;
      if (scr7 == null) return;
      scr7.cmtoY += 12;
      scr7 = ChatPopup.scr;
      if (scr7 == null) return;
      if (scr7.cmyLim < scr7.cmtoY) {
        scr7 = ChatPopup.scr;
        if (scr7 == null) return;
        scr7.cmtoY = scr7.cmyLim;
      }
    }
  }
  arr7 = GameCanvas.boolArray_hfq;
  if (arr7 == null) return;
  var6 = 5;
  var5 = 5;
  if (Main.isPC != false) {
    var5 = 0x19;
  }
  if (!arr7[var5]) {
    scrn7 = GameCanvas.currentScreen;
    if (scrn7 == null) goto LAB_1017cdf6;
    var2c = scrn7.center;
    ch4 = mScreen.ContainsButton(var2c);
    if (ch4 == false) goto LAB_1017cdf6;
  }
  LAB_1017cd40:
  arr7 = GameCanvas.boolArray_hfq;
  var5 = 5;
  if (Main.isPC != false) {
    var5 = 0x19;
  }
  if (arr7 == null) return;
  arr7[var5] = false;
  mScreen.keyTouch = unchecked((int)0xffffffff);
  if (cmdNextLine != null) {
    cmd7 = cmdNextLine;
  }
  else if (cmdMsg1 != null) {
    cmd7 = cmdMsg1;
  }
  else if (cmdMsg2 != null) {
    cmd7 = cmdMsg2;
  }
  else {
    goto LAB_1017cdf6;
  }
  if (cmd7 == null) goto LAB_1017cdf6;
  cmd7.setType();
  LAB_1017cdf6:
  if (ChatPopup.scr != null) {
    scr7 = ChatPopup.scr;
    if (scr7 == null) return;
    if (scr7.pointerIsDowning != false) {
      return;
    }
  }
  if (cmdMsg1 != null) {
    arr7 = GameCanvas.boolArray_hfq;
    if (arr7 == null) return;
    if (!arr7[12]) {
      arr7 = GameCanvas.boolArray_hfq;
      if (arr7 == null) return;
      var5 = 5;
      if (Main.isPC != false) {
        var5 = 0x19;
      }
      if (!arr7[var5]) {
        var2c = cmdMsg1;
        ch4 = mScreen.ContainsButton(var2c);
        if (ch4 == false) goto LAB_1017d001;
      }
    }
    arr7 = GameCanvas.boolArray_hfq;
    if (arr7 == null) return;
    arr7[12] = false;
    arr7 = GameCanvas.boolArray_hfq;
    if (Main.isPC != false) {
      var6 = 0x19;
    }
    if (arr7 == null) return;
    arr7[var6] = false;
    GameCanvas.isPointerDown = 0 != 0;
    GameCanvas.isPointerClick = 0 != 0;
    if (cmdMsg1 == null) goto LAB_1017d001;
    cmdMsg1.setType();
    mScreen.keyTouch = unchecked((int)0xffffffff);
  }
    LAB_1017d001:
  if (cmdMsg2 == null) {
    return;
  }
  // PIN (VA 0x1017D02C/0x1017D08B/0x1017D0B4, Capstone): native throws NRE on
  // null arr7 at both loads (je 0x1017D0EB) and on null cmdMsg2 at setType
  // (je 0x1017D0EB) — the two `if (arr7 != null)` wrappers and the
  // `if (cmdMsg2 != null)` wrapper were invented by recovery (they skip
  // silently where native throws). The `if (arr7.Length < 0xe)` block with
  // its empty LAB_1017d0f0 label is a decompiler artifact for the
  // compiler-generated arr7[13] bounds check (`cmp Length, 13; jbe
  // 0x1017D0F0` = IndexOutOfRange stub) — it has no counterpart in the
  // original source. Fixed (F11).
  arr7 = GameCanvas.boolArray_hfq;
  if (!arr7[13]) {
    var2c = cmdMsg2;
    ch4 = mScreen.ContainsButton(var2c);
    if (ch4 == false) {
      return;
    }
  }
  arr7 = GameCanvas.boolArray_hfq;
  arr7[13] = false;
  GameCanvas.isPointerDown = 0 != 0;
  GameCanvas.isPointerClick = 0 != 0;
  cmdMsg2.setType();
  mScreen.keyTouch = unchecked((int)0xffffffff);
  return;
}

// RVA: 0x17D100 Offset: 0x17BD00 VA: 0x1017D100
public void paintCmd(mGraphics a) {
    int num1 = a.getClipY();
    int num2 = a.GetTranslateX();
    a.Translate(-num1, -num2);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    GameCanvas.paintz.paintDefaultBg(a);
    if (cmdNextLine != null) {
        GameCanvas.paintz.DrawPanel(a, null, cmdNextLine, null);
    }
    if (cmdMsg1 != null) {
        GameCanvas.paintz.DrawPanel(a, cmdMsg1, null, cmdMsg2);
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void ShowInfo(string a, int b, Npc c_arg) {
  return;
}
}


