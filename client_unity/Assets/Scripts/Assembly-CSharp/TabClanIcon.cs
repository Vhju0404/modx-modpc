// Class328PopupPanel — MOD X - H TEAM (ModX_Game).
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


public class TabClanIcon : ICommandHandler // TypeDefIndex
{
// Fields
private int x; // 0x8
private int y; // 0xC
private int w; // 0x10
private int h; // 0x14
private Command left; // 0x18
private Command right; // 0x1C
private Command center; // 0x20
private int WIDTH; // 0x24
public int nItem; // 0x28
private int disStart; // 0x2C
public static Scroll scrMain; // 0x0
public int cmtoX; // 0x30
public int cmx; // 0x34
public int cmvx; // 0x38
public int cmdx; // 0x3C
public bool isShow; // 0x40
public bool isGetName; // 0x41
public string text; // 0x44
private bool isRequest; // 0x48
private bool isUpdate; // 0x49
public MyVector vItems; // 0x4C
private int msgID; // 0x50
private int select; // 0x54
private int lastSelect; // 0x58
private ScrollResult sr; // 0x5C

// Methods

// RVA: 0x345110 Offset: 0x343D10 VA: 0x10345110
public void init() {
    w = 0xaa;
    if (!isGetName)
    {
        h = 0xaa;
    }
    else
    {
        h = 0x76;
    }
    x = GameCanvas.w / 2 - w / 2;
    y = GameCanvas.h / 2 - h / 2;
    if (!isGetName && GameCanvas.h < 0xf0)
    {
        y = y - 10;
    }
    cmx = x;
    cmtoX = 0;
    MyVector vec = vItems;
    if (!isRequest)
    {
        vec = ItemImageTemplate.ll_gdd;
    }
    nItem = vec.Size();
    if (GameCanvas.isTouch)
    {
        left.x = x;
        left.y = y + 5 + h;
        right.x = x - 0x44 + w;
        right.y = y + 5 + h;
    }
    TabClanIcon.scrMain = new Scroll();
    TabClanIcon.scrMain.setStyle(nItem, WIDTH, x, disStart + y, w, h - disStart, true, 1);
}

// RVA: 0x3453F0 Offset: 0x343FF0 VA: 0x103453F0
public void Paint(mGraphics a) {
    a.Translate(-cmx, 0);
    PopUp.paintPopUp(a, x, y - 0x11, w, h + 0x11, -1, true);
        mFont.tahoma_7b_dark.drawString(a, mResources.select_clan_icon, w / 2 + x, y - 7, 2);
        if (-1 < lastSelect && lastSelect <= ItemImageTemplate.ll_gdd.Size() - 1)
        {
            ItemImageTemplate item = (ItemImageTemplate)ItemImageTemplate.ll_gdd.Get(lastSelect);
            if (item.shortArray_gda != null)
            {
                Char.GetChar().paintCharFrame(a, item.shortArray_gda, GameCanvas.w / 2, y + 0x2d, 1, false);
            }
        }
        Char ch = Char.GetChar();
        int gmW = GameCanvas.w;
        Char ch2 = Char.GetChar();
            ch.paintBodyParts(a, gmW / 2, y + 0x2d, 1, ch2.cf, false);
            a.setClip(x, disStart + y, w, (h - disStart) - 10);
            if (TabClanIcon.scrMain != null)
            {
                a.Translate(0, -TabClanIcon.scrMain.cmy);
            }
            for (int i = 0; i < nItem; i++)
            {
                int rowY = WIDTH * i + y + disStart;
                int scroll = 0;
                if (TabClanIcon.scrMain != null)
                {
                    scroll = TabClanIcon.scrMain.cmy;
                }
                if (disStart + y <= (WIDTH - scroll) + rowY && rowY - scroll <= disStart + h + y)
                {
                    if (ItemImageTemplate.ll_gdd == null || i >= ItemImageTemplate.ll_gdd.Size())
                    {
                        continue;
                    }
                    ItemImageTemplate item = (ItemImageTemplate)ItemImageTemplate.ll_gdd.Get(i);
                    if (item == null)
                    {
                        continue;
                    }
                    mFont font = mFont.tahoma_7_grey;
                    if (i == lastSelect)
                    {
                        font = mFont.tahoma_7_blue;
                    }
                    if (item.text_gcz != null)
                    {
                        font.drawString(a, item.text_gcz, x + 0x1e, rowY, 0);
                    }
                    string text_arg = null;
                    if (item.priceXu < 1)
                    {
                        if (0 < item.priceLuong)
                        {
                            text_arg = string.Concat(item.priceLuong.ToString(), " ", mResources.LUONG);
                        }
                    }
                    else
                    {
                        text_arg = string.Concat(item.priceXu.ToString(), " ", mResources.XU);
                    }
                    if (text_arg != null)
                    {
                        font.drawString(a, text_arg, w + x - 10, rowY, mFont.RIGHT);
                    }
                    if (item.shortArray_gda != null && item.shortArray_gda.Length > 0)
                    {
                        SmallImage.PaintPart(a, (int)item.shortArray_gda[0], x + 10, rowY, 0, 0);
                    }
                }
            }
            a.Translate(0, -a.GetTranslateX());
            a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                GameCanvas.paintz.DrawPanel(a, left, center, right);
                return;
}

// RVA: 0x3453D0 Offset: 0x343FD0 VA: 0x103453D0
public void hide() {
  cmtoX = w + x;
  return;
}

// RVA: 0x344E00 Offset: 0x343A00 VA: 0x10344E00
public TabClanIcon() {
    WIDTH = 0x18;
    disStart = 0x32;
    vItems = new MyVector();
    left = new Command(mResources.SELECT, this, 1, null);
    right = new Command(mResources.CLOSE, this, 2, null);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void paintPeans(mGraphics a) {
  return;
}

// RVA: 0x344F00 Offset: 0x343B00 VA: 0x10344F00 Slot: 4
public void perform(int a, object b) {
    if (a != 2)
    {
        if (a != 1 || isGetName || lastSelect < 0)
        {
            return;
        }
        if (!isRequest)
        {
            cmtoX = w + x;
            if (ItemImageTemplate.ll_gdd == null || lastSelect >= ItemImageTemplate.ll_gdd.Size())
            {
                return;
            }
            ItemImageTemplate selectedIcon = (ItemImageTemplate)ItemImageTemplate.ll_gdd.Get(lastSelect);
            Char ch = Char.GetChar();
            if (selectedIcon == null || ch == null)
            {
                return;
            }
            if (ch.clan == null)
            {
                ((Service)(object)Service.GetInstance()).clanAction(2, selectedIcon.id, text);
                return;
            }
            ((Service)(object)Service.GetInstance()).clanAction(4, selectedIcon.id, string.Empty);
            return;
        }
        else
        {
            if (vItems != null && select >= 0 && select < vItems.Size())
            {
                vItems.Get(select);
            }
            return;
        }
    }
    cmtoX = w + x;
}

// RVA: 0x345360 Offset: 0x343F60 VA: 0x10345360
public void SetVisible(bool a) {
    Char num1;
  num1 = Char.GetChar();
    if (num1.clan != null) {
      isUpdate = true;
    }
    isShow = true;
    isGetName = a;
    init();
    return;
}

// RVA: 0x345AB0 Offset: 0x3446B0 VA: 0x10345AB0
public void paintIcon(mGraphics a) {
    if (!isRequest)
    {
        Paint(a);
    }
}

// RVA: 0x345AD0 Offset: 0x3446D0 VA: 0x10345AD0
public void update() {
    int num1;
    uint var2;
  if (TabClanIcon.scrMain != null) {
    TabClanIcon.scrMain.Update();
  }
  if (cmx != cmtoX) {
    num1 = (cmtoX - cmx) * 4;
    var2 = (uint)(cmdx + num1);
    cmvx = num1;
    cmx = cmx + ((int)var2 >> 3);
    cmdx = (int)(var2 & 0xf);
  }
  num1 = Res.tan(cmtoX - cmx);
  if (num1 < 10) {
    cmx = cmtoX;
  }
  if ((x + -10 + w <= cmx) && (x + -10 + w <= cmtoX)) {
    isShow = 0 != 0;
  }
  return;
}

// RVA: 0x345B80 Offset: 0x344780 VA: 0x10345B80
public void updateKey() {
    if (left != null)
    {
        if (GameCanvas.boolArray_hfq[12] || mScreen.ContainsButton(left))
        {
            left.setType();
        }
    }
    if (right != null)
    {
        if (GameCanvas.boolArray_hfq[13] || mScreen.ContainsButton(right))
        {
            right.setType();
        }
    }
    if (center != null)
    {
        int tIdx = 5;
        if (Main.isPC)
        {
            tIdx = 0x19;
        }
        if (GameCanvas.boolArray_hfq[tIdx] || mScreen.ContainsButton(center))
        {
            center.setType();
        }
    }
    if (!isGetName)
    {
        if (TabClanIcon.scrMain == null)
        {
            return;
        }
        if (GameCanvas.isTouch)
        {
            TabClanIcon.scrMain.GetRange();
            select = TabClanIcon.scrMain.selectedItem;
        }
        int upIdx = 2;
        if (Main.isPC)
        {
            upIdx = 0x15;
        }
        if (GameCanvas.boolArray_hfq[upIdx])
        {
            GameCanvas.boolArray_hfq[upIdx] = false;
            select = select - 1;
            if (select < 0)
            {
                select = nItem - 1;
            }
            TabClanIcon.scrMain.moveTo(TabClanIcon.scrMain.ITEM_SIZE * select);
        }
        int downIdx = 8;
        if (Main.isPC)
        {
            downIdx = 0x16;
        }
        if (GameCanvas.boolArray_hfq[downIdx])
        {
            GameCanvas.boolArray_hfq[downIdx] = false;
            select = select + 1;
            if (nItem - 1 < select)
            {
                select = 0;
            }
            TabClanIcon.scrMain.moveTo(TabClanIcon.scrMain.ITEM_SIZE * select);
        }
        if (select != -1)
        {
            lastSelect = select;
        }
    }
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
}
}


