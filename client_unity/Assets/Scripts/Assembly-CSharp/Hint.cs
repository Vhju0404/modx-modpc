// Class054Statics — MOD X - H TEAM (ModX_Game).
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


public static class Hint
{
// Fields
public static int x; // 0x0
public static int y; // 0x4
public static int type; // 0x8
public static int t; // 0xC
public static bool isShow; // 0x10
public static bool activeClick; // 0x11
public static bool isViewMap; // 0x12
public static bool isCloseMap; // 0x13
public static bool isViewPotential; // 0x14
public static bool isPaint; // 0x15
public static bool isCamera; // 0x16
public static int xF; // 0x18
public static bool paintFlare; // 0x1C
public static bool isPaintArrow; // 0x1D

// Methods

// RVA: 0x3CBA80 Offset: 0x3CA680 VA: 0x103CBA80
public static void clickNpc() {
    type = 1;
    // IL2CPP (VA 0x103CBA80): panel null -> NRE (0x103CBAEE); loop-2 ll_hqd null / Get(i) null
    // -> NRE (0x103CBBF4 / 0x103CBC49). Src's guards were invented (loop-2 ones dead/unreachable
    // in practice — loop 1 throws first — but removed for fidelity).
    Panel screen = (Panel)(object)GameCanvas.panel;
    if (screen != null && screen.isShow)
    {
        isPaint = false;
    }
    if (GameScr.ll_hqd == null)
    {
        return;
    }
    bool found = false;
    int i = 0;
    while (true)
    {
        if (GameScr.ll_hqd.Size() <= i)
        {
            break;
        }
        Mob mob = (Mob)GameScr.ll_hqd.Get(i);
        if (mob != null && mob.isHintFocus)
        {
            found = true;
            break;
        }
        i = i + 1;
    }
    i = 0;
    while (true)
    {
        if (GameScr.ll_hqd.Size() <= i)
        {
            return;
        }
        Mob mob = (Mob)GameScr.ll_hqd.Get(i);
        if (mob == null)
        {
            i = i + 1;
            continue;
        }
        if (mob.isHintFocus)
        {
            x = mob.x;
            y = mob.y + 5;
            isCamera = true;
            if (mob.status != 0)
            {
                return;
            }
            mob.isHintFocus = false;
            return;
        }
        if (!found)
        {
            if (mob.status != 0)
            {
                mob.isHintFocus = true;
                return;
            }
            mob.isHintFocus = false;
        }
        i = i + 1;
    }
}

// RVA: 0x3CBEB0 Offset: 0x3CAAB0 VA: 0x103CBEB0
public static void paintArrowPointToHint(mGraphics a) {
  if (Hint.isPaintArrow == false) {
    return;
  }
  if (GameScr.camX < Hint.x) {
    if (Hint.x < GameScr.screenWidth + GameScr.camX) {
      if (GameScr.camY < Hint.y) {
        if (Hint.y < GameScr.screenHeight + GameScr.camY) {
          return;
        }
      }
    }
  }
  if (GameCanvas.gameTick % 10 < 5) {
    return;
  }
  if (ChatPopup.currChatPopup != null) {
    return;
  }
  if (ChatPopup.serverChatPopUp != null) {
    return;
  }
  try
  {
    Panel panel = (Panel)(object)GameCanvas.panel;
    if (panel.isShow != false) {
      return;
    }
    if (Hint.isCamera == false) {
      return;
    }
    int dx = Hint.x;
    Char chr = Char.GetChar();
    dx = dx - chr.cx;
    int dy = Hint.y;
    Char chr2 = Char.GetChar();
    dy = dy - chr2.cy;
    int num3 = 0;
    int num5 = 0;
    int local_18 = 0;
    if (dx > 0 && dy >= 0) {
      if (MathUtils.abs(dx) < MathUtils.abs(dy)) {
        num3 = GameScr.screenWidth / 2;
        num5 = GameScr.screenHeight - 10;
        local_18 = 5;
      } else {
        num3 = GameScr.screenWidth - 10;
        num5 = GameScr.screenHeight / 2 + 30;
        if (GameCanvas.isTouch != false) {
          num5 = GameScr.screenHeight / 2 + 10;
        }
        local_18 = 0;
      }
    }
    if (dx >= 0 && dy < 0) {
      if (MathUtils.abs(dx) < MathUtils.abs(dy)) {
        num3 = GameScr.screenWidth / 2;
        num5 = 10;
        local_18 = 6;
      } else {
        num3 = GameScr.screenWidth - 10;
        num5 = GameScr.screenHeight / 2 + 30;
        if (GameCanvas.isTouch != false) {
          num5 = GameScr.screenHeight / 2 + 10;
        }
        local_18 = 0;
      }
    }
    if (dx < 0 && dy >= 0) {
      if (MathUtils.abs(dx) < MathUtils.abs(dy)) {
        num3 = GameScr.screenWidth / 2;
        num5 = GameScr.screenHeight - 10;
        local_18 = 5;
      } else {
        num3 = 10;
        num5 = GameScr.screenHeight / 2 + 30;
        if (GameCanvas.isTouch != false) {
          num5 = GameScr.screenHeight / 2 + 10;
        }
        local_18 = 3;
      }
    }
    if (dx <= 0 && dy < 0) {
      if (MathUtils.abs(dx) < MathUtils.abs(dy)) {
        num3 = GameScr.screenWidth / 2;
        num5 = 10;
        local_18 = 6;
      } else {
        num3 = 10;
        num5 = GameScr.screenHeight / 2 + 30;
        if (GameCanvas.isTouch != false) {
          num5 = GameScr.screenHeight / 2 + 10;
        }
        local_18 = 3;
      }
    }
    GameScr.preparePaintClip(a);
    Image var1 = GameScr.dl_iag;
    a.DrawImageClipFlipped(var1, 0, 0, 0xd, 0x10, local_18, num3, num5, GraphicsAnchors.anchorCenter);
  }
  catch (Exception)
  {
  }
}

// RVA: 0x3CD830 Offset: 0x3CC430 VA: 0x103CD830
public static void clickMob() {
    hint();
    int step = xF == 0 ? 2 : -2;
    if (!activeClick)
    {
        paintFlare = false;
        t = t + 1;
        if (t == 0x32)
        {
            t = 0;
            activeClick = true;
            return;
        }
    }
    else
    {
        t = t + 1;
        if (type == 0)
        {
            if (t == 2)
            {
                x = x + step * 2;
                y = y - 4;
                paintFlare = true;
            }
            if (t == 4)
            {
                x = x + step * -2;
                y = y + 4;
                activeClick = false;
                paintFlare = false;
                t = 0;
            }
            if (4 < t)
            {
                activeClick = false;
            }
        }
        if (type == 1)
        {
            if (t == 2)
            {
                if (GameCanvas.isTouch)
                {
                    GameScr.addFlyText(mResources.press_twice, x, y + 10, 0, 0x14, mFont.MISS_ME);
                }
                paintFlare = true;
                x = x + step * 2;
                y = y - 4;
            }
            if (t == 4)
            {
                paintFlare = false;
                x = x - step;
                y = y + 2;
            }
            if (t == 6)
            {
                paintFlare = true;
                x = x + step;
                y = y - 2;
            }
            if (t == 8)
            {
                paintFlare = false;
                x = x - step;
                y = y + 2;
            }
            if (t == 10)
            {
                x = x - step;
                y = y + 2;
                activeClick = false;
                t = 0;
            }
        }
    }
}

// RVA: 0x3CB6A0 Offset: 0x3CA2A0 VA: 0x103CB6A0
public static bool isOnTask(int a, int b) {
    Char chr = Char.GetChar();
    if (chr != null)
    {
        if (chr.taskMaint == null)
        {
            return false;
        }
        Char chr2 = Char.GetChar();
        if (chr2 != null && chr2.taskMaint != null)
        {
            if (chr2.taskMaint.id != a)
            {
                return false;
            }
            Char chr3 = Char.GetChar();
            if (chr3 != null && chr3.taskMaint != null)
            {
                return chr3.taskMaint.type == b;
            }
        }
    }
    return false;
}

// RVA: 0x3CBCE0 Offset: 0x3CA8E0 VA: 0x103CBCE0
public static bool isHaveItem() {
    Panel screen = (Panel)(object)GameCanvas.panel;
    if (screen != null && screen.isShow)
    {
        isPaint = false;
    }
    if (GameScr.ll_hqa == null || Char.GetChar() == null)
    {
        return false;
    }
    int i = 0;
    while (true)
    {
        if (GameScr.ll_hqa.Size() <= i)
        {
            return false;
        }
        ItemMap item = (ItemMap)GameScr.ll_hqa.Get(i);
        if (item != null && item.playerId == Char.GetChar().cID)
        {
            if (item.template != null && item.template.id == 0x49)
            {
                type = 1;
                x = item.x;
                y = item.y + 5;
                isCamera = true;
                return true;
            }
        }
        i = i + 1;
    }
}

// RVA: 0x3CC900 Offset: 0x3CB500 VA: 0x103CC900
public static void hint() {
    Char chr = Char.GetChar();
        if (chr == null || chr.taskMaint == null)
        {
            isPaint = false;
            isPaintArrow = false;
            return;
        }
        if (GameCanvas.currentScreen != GameScr.instance)
        {
            isPaint = false;
            isPaintArrow = false;
            return;
        }
        chr = Char.GetChar();
        
        int typeId = chr.taskMaint.id;
        chr = Char.GetChar();
        
        int subId = chr.taskMaint.type;
        isCamera = false;
        xF = 0;
        type = 0;
        isPaint = true;
        isPaintArrow = true;
        Menu menu = GameCanvas.menu;
        
        if (menu != null && menu.showMenu && 0 < typeId)
        {
            isPaint = false;
        }
        switch (typeId)
        {
            case 0:
            {
                if (ChatPopup.currChatPopup == null)
                {
                    chr = Char.GetChar();
                    
                    if (chr.status != 0xE)
                    {
                        if (subId == 0)
                        {
                            MyVector vec = TileMap.ll_nqu;
                            if (vec != null)
                            {
                                if (vec.Size() == 0)
                                {
                                    return;
                                }
                                Waypoint elem = (Waypoint)vec.Get(0);
                                if (elem != null)
                                {
                                    x = elem.minX - 100;
                                    vec = TileMap.ll_nqu;
                                    
                                    Waypoint elem2 = (Waypoint)vec.Get(0);
                                    if (elem2 != null)
                                    {
                                        y = elem2.minY + 0x28;
                                        isCamera = true;
                                    }
                                    return;
                                }
                            }
                            return;
                        }
                        if (subId == 1)
                        {
                            nextMap(0);
                            return;
                        }
                        if (subId == 2)
                        {
                            update();
                            return;
                        }
                        if (subId == 3)
                        {
                            Panel screen = (Panel)(object)GameCanvas.panel;
                            if (screen != null)
                            {
                                if (!screen.isShow)
                                {
                                    update();
                                    return;
                                }
                                screen = (Panel)(object)GameCanvas.panel;
                                if (screen != null)
                                {
                                    if (screen.currentTabIndex == 0)
                                    {
                                        screen = (Panel)(object)GameCanvas.panel;
                                        if (screen != null)
                                        {
                                            if (screen.cp == null)
                                            {
                                                screen = (Panel)(object)GameCanvas.panel;
                                                if (screen != null)
                                                {
                                                    x = screen.wScroll / 2 + screen.xScroll;
                                                    screen = (Panel)(object)GameCanvas.panel;
                                                    if (screen != null)
                                                    {
                                                        y = screen.yScroll + 0x14;
                                                        return;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Menu menu2 = GameCanvas.menu;
                                                if (menu2 != null)
                                                {
                                                    if (menu2.tDelay == 0)
                                                    {
                                                        return;
                                                    }
                                                    screen = (Panel)(object)GameCanvas.panel;
                                                    if (screen != null)
                                                    {
                                                        x = screen.xScroll + 0x19;
                                                        screen = (Panel)(object)GameCanvas.panel;
                                                        if (screen != null)
                                                        {
                                                            y = screen.yScroll + 0x3C;
                                                            return;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        screen = (Panel)(object)GameCanvas.panel;
                                        if (screen != null)
                                        {
                                            if (screen.currentTabIndex != 1)
                                            {
                                                return;
                                            }
                                            screen = (Panel)(object)GameCanvas.panel;
                                            if (screen != null)
                                            {
                                                x = screen.startTabPos + 10;
                                                y = 0x41;
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                            return;
                        }
                        if (subId == 4)
                        {
                            Panel screen = (Panel)(object)GameCanvas.panel;
                            if (screen != null)
                            {
                                if (!screen.isShow)
                                {
                                    Menu menu2 = GameCanvas.menu;
                                    if (menu2 != null)
                                    {
                                        if (menu2.showMenu)
                                        {
                                            x = GameCanvas.w / 2;
                                            y = GameCanvas.h - 0x14;
                                            return;
                                        }
                                        update();
                                        return;
                                    }
                                }
                                else
                                {
                                    screen = (Panel)(object)GameCanvas.panel;
                                    if (screen != null && screen.cmdClose != null)
                                    {
                                        x = screen.cmdClose.x + 5;
                                        screen = (Panel)(object)GameCanvas.panel;
                                        if (screen != null && screen.cmdClose != null)
                                        {
                                            y = screen.cmdClose.y + 5;
                                            return;
                                        }
                                    }
                                }
                            }
                            return;
                        }
                        if (subId == 5)
                        {
                            update();
                            return;
                        }
                        return;
                    }
                }
                x = GameCanvas.w / 2;
                y = GameCanvas.h - 0xF;
                return;
            }
            case 1:
            {
                if (ChatPopup.currChatPopup == null)
                {
                    chr = Char.GetChar();
                    
                    if (chr.status != 0xE)
                    {
                        if (subId == 0)
                        {
                            if (!TileMap.isInAirMap())
                            {
                                clickNpc();
                                return;
                            }
                            nextMap(0);
                            return;
                        }
                        if (subId == 1)
                        {
                            if (!TileMap.isInAirMap())
                            {
                                nextMap(1);
                                return;
                            }
                            update();
                            return;
                        }
                        return;
                    }
                }
                x = GameCanvas.w / 2;
                y = GameCanvas.h - 0xF;
                return;
            }
            case 2:
            {
                if (ChatPopup.currChatPopup != null)
                {
                    x = GameCanvas.w / 2;
                    y = GameCanvas.h - 0xF;
                    return;
                }
                chr = Char.GetChar();
                
                if (chr.status == 0xE)
                {
                    x = GameCanvas.w / 2;
                    y = GameCanvas.h - 0xF;
                    return;
                }
                if (subId != 0)
                {
                    if (subId == 1)
                    {
                        isPaint = false;
                        isPaintArrow = false;
                    }
                    return;
                }
                if (!TileMap.isInAirMap())
                {
                    isViewMap = true;
                }
                Panel screen = (Panel)(object)GameCanvas.panel;
                if (screen == null)
                {
                    return;
                }
                if (!screen.isShow)
                {
                    if (!isViewMap)
                    {
                        GameScr canvas = GameScr.getNpcTask();
                        if (canvas != null && canvas.cmdMenu != null)
                        {
                            x = canvas.cmdMenu.x;
                            y = canvas.cmdMenu.y + 0xD;
                            xF = 1;
                        }
                    }
                    else
                    {
                        if (GameScr.CountEntities() == TileMap.mapID)
                        {
                            if (!isHaveItem())
                            {
                                clickNpc();
                            }
                        }
                        else
                        {
                            nextMap(0);
                        }
                        if (isViewMap)
                        {
                            isCloseMap = true;
                        }
                    }
                }
                else if (!isViewMap)
                {
                    screen = (Panel)(object)GameCanvas.panel;
                    
                    if (screen.currentTabIndex != 0)
                    {
                        screen = (Panel)(object)GameCanvas.panel;
                        
                        x = screen.startTabPos + 10;
                        y = 0x41;
                    }
                    else
                    {
                        int tmp = 10;
                        if (300 < GameCanvas.h)
                        {
                            tmp = 0xF;
                        }
                        screen = (Panel)(object)GameCanvas.panel;
                        
                        x = screen.wScroll / 2 + screen.xScroll;
                        screen = (Panel)(object)GameCanvas.panel;
                        
                        y = (screen.hScroll + screen.yScroll) - tmp;
                    }
                }
                else if (!isCloseMap)
                {
                    screen = (Panel)(object)GameCanvas.panel;
                    if (screen != null && screen.cmdClose != null)
                    {
                        x = screen.cmdClose.x + 5;
                        y = screen.cmdClose.y + 5;
                    }
                }
                else
                {
                    isPaint = false;
                }
                break;
            }
            case 3:
            {
                if (ChatPopup.currChatPopup != null)
                {
                    x = GameCanvas.w / 2;
                    y = GameCanvas.h - 0xF;
                    return;
                }
                chr = Char.GetChar();
                
                if (chr.status == 0xE)
                {
                    x = GameCanvas.w / 2;
                    y = GameCanvas.h - 0xF;
                    return;
                }
                if (subId != 0)
                {
                    isPaint = false;
                    isPaintArrow = false;
                    return;
                }
                Panel screen = (Panel)(object)GameCanvas.panel;
                if (screen == null)
                {
                    return;
                }
                if (!screen.isShow)
                {
                    if (!isViewPotential)
                    {
                        GameScr canvas = GameScr.getNpcTask();
                        if (canvas != null && canvas.cmdMenu != null)
                        {
                            x = canvas.cmdMenu.x;
                            y = canvas.cmdMenu.y + 0xD;
                            xF = 1;
                        }
                    }
                    else
                    {
                        if (GameScr.CountEntities() == TileMap.mapID)
                        {
                            if (!isHaveItem())
                            {
                                clickNpc();
                            }
                        }
                        else
                        {
                            nextMap(0);
                        }
                        if (isViewMap)
                        {
                            isCloseMap = true;
                        }
                    }
                }
                else if (!isViewPotential)
                {
                    screen = (Panel)(object)GameCanvas.panel;
                    
                    x = screen.xScroll + 100;
                    y = 0x41;
                }
                else if (!isCloseMap)
                {
                    screen = (Panel)(object)GameCanvas.panel;
                    if (screen != null && screen.cmdClose != null)
                    {
                        x = screen.cmdClose.x + 5;
                        y = screen.cmdClose.y + 5;
                    }
                }
                else
                {
                    isPaint = false;
                }
                break;
            }
            default:
            {
                Char chr2 = Char.GetChar();
                if (chr2 != null && chr2.taskMaint != null)
                {
                    if (chr2.taskMaint.id != 9)
                    {
                        isPaint = false;
                        isPaintArrow = false;
                        return;
                    }
                    Char chr3 = Char.GetChar();
                    if (chr3 != null && chr3.taskMaint != null)
                    {
                        if (chr3.taskMaint.type != 2)
                        {
                            isPaint = false;
                            isPaintArrow = false;
                            return;
                        }
                        int i = 0;
                        while (true)
                        {
                            if (PopUp.vPopups == null)
                            {
                                break;
                            }
                            if (PopUp.vPopups.Size() <= i)
                            {
                                isPaint = false;
                                isPaintArrow = false;
                                return;
                            }
                            PopUp box = (PopUp)PopUp.vPopups.Get(i);
                            if (box == null)
                            {
                                break;
                            }
                            if (box.cy < 0x19)
                            {
                                x = box.sayWidth / 2 + box.cx;
                                y = box.cy + 0x1E;
                                isCamera = true;
                                isPaint = false;
                                isPaintArrow = true;
                                return;
                            }
                            i = i + 1;
                        }
                    }
                }
                return;
            }
        }
        chr = Char.GetChar();
        if (chr != null)
        {
            if (chr.cMP <= 0)
            {
                x = GameScr.skillBtnX + 5;
                y = GameScr.skillBtnY + 0xD;
                isCamera = false;
                return;
            }
            return;
        }
}

// RVA: 0x3CC590 Offset: 0x3CB190 VA: 0x103CC590
public static void paint(mGraphics a) {
    if (ChatPopup.serverChatPopUp == null)
    {
        paintArrowPointToHint(a);
        Menu menu = GameCanvas.menu;
        
        if (menu != null && menu.tDelay == 0 && isPaint)
        {
            if (ChatPopup.scr == null)
            {
                if (!Char.ischangingMap)
                {
                    if (GameCanvas.currentScreen == GameScr.getNpcTask())
                    {
                        Panel screen = (Panel)(object)GameCanvas.panel;
                        
                        if (screen != null && screen.isShow)
                        {
                            if (screen.cmx != 0)
                            {
                                return;
                            }
                        }
                        if (isCamera)
                        {
                            a.Translate(-GameScr.camX, -GameScr.camY);
                        }
                        if (xF == 0)
                        {
                            a.DrawImageSimple(Panel.imgBantay, x - 0xF, y, 0);
                        }
                        if (xF == 1)
                        {
                            a.DrawImageClipFlipped(Panel.imgBantay, 0, 0, 0xE, 0x10, 2, x + 0xF, y, GraphicsAnchors.anchorTopRight);
                        }
                        if (paintFlare)
                        {
                            a.DrawImageSimple(ItemMap.imageFlare, x, y, 3);
                        }
                    }
                }
            }
        }
    }
}

// RVA: 0x3CB770 Offset: 0x3CA370 VA: 0x103CB770
public static void update() {
    Npc num1;
  // IL2CPP (VA 0x103CB770): panel null -> NRE (jmp 0x100bdbd0 at 0x103CB8A1); 2nd/3rd
  // GetSmallFont null -> NRE. The 1st GetSmallFont null -> plain return is REAL in both — kept.
  Panel screen = (Panel)(object)GameCanvas.panel;
  if (screen != null && screen.isShow != false) {
    Hint.isPaint = 0 != 0;
  }
  num1 = GameScr.GetSmallFont();
  if (num1 == null) {
    return;
  }
  Hint.x = num1.cx;
  Hint.y = num1.cy;
  Hint.xF = 0;
  Hint.isCamera = 1 != 0;
  Hint.type = (GameCanvas.isTouch != false ? 1 : 0);
  return;
}

// RVA: 0x3CB8B0 Offset: 0x3CA4B0 VA: 0x103CB8B0
public static void nextMap(int a) {
    Panel screen = (Panel)(object)GameCanvas.panel;
    if (screen != null && !screen.isShow)
    {
        if (PopUp.vPopups != null && a >= 0 && a <= PopUp.vPopups.Size() - 1)
        {
            PopUp box = (PopUp)PopUp.vPopups.Get(a);
            if (box == null)
            {
                return;
            }
            x = box.sayWidth / 2 + box.cx;
            y = box.cy + 0x1E;
            isPaint = !box.isHide && box.isPaint;
            type = 0;
            isCamera = true;
            xF = 0;
            if (!GameCanvas.isTouch)
            {
                isPaint = false;
            }
        }
    }
    return;
}
}


