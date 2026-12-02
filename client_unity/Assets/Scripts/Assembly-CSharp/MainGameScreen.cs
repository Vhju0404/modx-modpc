// MainGameScreen — MOD X - H TEAM (ModX_Game).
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


public class MainGameScreen : Panel // TypeDefIndex
{
// Fields
public static Image[] dl_kak = new Image[80]; // 0x0
public static Image[] dl_kal = new Image[8]; // 0x4
public static Image[] dl_kam = new Image[50]; // 0x8
public static Image[] dl_kan = new Image[50]; // 0xC
public static Image dl_kao; // 0x10
public static Image dl_kap; // 0x14
public static Image dl_kaq; // 0x18
public static Image dl_kar; // 0x1C
public static int targetZoneIndex = -1; // 0x20
public static int activeZoneIndex = -1; // 0x24
public static bool autoChangeMapPending; // 0x28
public static long lastChangeMapTime; // 0x30
public static bool petStatusRefreshPending; // 0x38
public static bool showInfoPanel; // 0x39
public static long lastPetRequestTime; // 0x40
public static int markedZoneIndex = 6; // 0x48
public static bool closePanelOnMapLoad; // 0x4C

// Methods

// RVA: 0x1D5A10 Offset: 0x1D4610 VA: 0x101D5A10 Slot: 13
public override void initGiaoDichList(bool a) {
    Panel self = (Panel)(object)this;
    MyVector vec = a ? self.vMyGD : self.vFriendGD;
    self.currentListLength = vec.Size() + 3;
    self.ITEM_HEIGHT = 0x1a;
    self.selected = GameCanvas.isTouch ? -1 : 0;
    self.cmyLim = self.currentListLength * self.ITEM_HEIGHT - self.hScroll;
    if (self.cmyLim < 0)
    {
        self.cmyLim = 0;
    }
    int v = self.intArray_lxg[self.currentTabIndex];
    self.cmtoY = v;
    self.cmy = v;
    if (self.cmtoY < 0)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (self.cmyLim < self.cmy)
    {
        self.cmtoY = self.cmyLim;
        self.cmy = self.cmyLim;
    }
}

// RVA: 0x1DBD60 Offset: 0x1DA960 VA: 0x101DBD60
private MyVector BuildActionList() {
    Panel self = (Panel)(object)this;
    if (self.selected < 0)
    {
        return null;
    }
    self.currItem = null;
    MyVector vec = new MyVector();
    if (self.currentTabIndex == 0)
    {
        if (!Equals(GameCanvas.panel2))
        {
            Item[] boxArr = Char.GetChar().arrItemBox;
            Item item = (boxArr != null && self.selected < boxArr.Length) ? boxArr[self.selected] : null;
            if (item != null)
            {
                Command cmd;
                if (self.isBoxClan == false)
                {
                    item.isTypeBody();
                    cmd = new Command(mResources.GETOUT, (ICommandHandler)(object)this, 1000, item);
                }
                else
                {
                    Command cmd1 = new Command(mResources.GETOUT, (ICommandHandler)(object)this, 1000, item);
                    vec.Add(cmd1);
                    cmd = new Command(mResources.USE, (ICommandHandler)(object)this, 0x7da, item);
                }
                vec.Add(cmd);
                self.currItem = item;
            }
        }
    }
    bool s2 = (Equals(GameCanvas.panel) && self.currentTabIndex == 1) || (Equals(GameCanvas.panel2) && self.currentTabIndex == 0);
    if (s2)
    {
        Item[] bag = Char.GetChar().arrItemBag;
        int idx = self.selected - Char.GetChar().arrItemBody.Length;
        Item item = bag[idx];
        if (item != null)
        {
            Command cmd = new Command(mResources.move_to_chest, (ICommandHandler)(object)this, 0x3e9, item);
            vec.Add(cmd);
            Command cmd2;
            if (!item.isTypeBody())
            {
                cmd2 = new Command(mResources.USE, (ICommandHandler)(object)this, 0x7d1, item);
            }
            else
            {
                cmd2 = new Command(mResources.USE, (ICommandHandler)(object)this, 2000, item);
            }
            vec.Add(cmd2);
            self.currItem = item;
        }
    }
    bool s3 = (Equals(GameCanvas.panel2) && self.currentTabIndex == 1) || (Equals(GameCanvas.panel) && self.currentTabIndex == 2);
    if (s3)
    {
        Item item = Char.GetChar().arrItemBody[self.selected];
        if (item != null)
        {
            Command cmd = new Command(mResources.GETOUT, (ICommandHandler)(object)this, 0x7d2, item);
            vec.Add(cmd);
            self.currItem = item;
        }
    }
    if (self.currItem != null && self.isBoxClan)
    {
        Command cmd = new Command(mResources.MOVEOUT, (ICommandHandler)(object)this, 0x7db, self.currItem);
        vec.Add(cmd);
    }
    return vec;
}

// RVA: 0x1CE6F0 Offset: 0x1CD2F0 VA: 0x101CE6F0 Slot: 26
public override void paintShop(mGraphics a) {
    try {
    Panel self = (Panel)(object)this;
    if (self.type == 1 && self.currentTabIndex == self.stringArrayArray_lza.Length - 1 && GameCanvas.panel2 == null && self.typeShop != 2)
    {
        paintOverlayHook(a);
        return;
    }
    a.SetGray(0xff0000);
    a.setClip(self.xScroll, self.yScroll, self.wScroll, self.hScroll);
    bool toMain = false;
    if (self.typeShop == 2)
    {
        if (!Equals(GameCanvas.panel))
        {
            toMain = true;
        }
        else if (self.currentTabIndex < 4 && GameCanvas.isTouch)
        {
            if (self.cmy < -0x32)
            {
                GameCanvas.paintShukiren(self.wScroll / 2 + self.xScroll, self.yScroll + 30, a);
            }
            else if (self.cmy < 0)
            {
                mFont.tahoma_7_grey.drawString(a, mResources.getDown, self.wScroll / 2 + self.xScroll, self.yScroll + 0xf, 2);
            }
            else if (-1 < self.cmyLim)
            {
                if (self.cmyLim + 0x32 < self.cmy)
                {
                    GameCanvas.paintShukiren(self.wScroll / 2 + self.xScroll, self.yScroll - 0x1e + self.hScroll, a);
                }
                else if ((uint)self.cmyLim < (uint)self.cmy)
                {
                    mFont.tahoma_7_grey.drawString(a, mResources.getUp, self.wScroll / 2 + self.xScroll, self.hScroll + self.yScroll - 0x19, 2);
                }
            }
        }
    }
    Item[] sub;
    bool notYetSellEmpty = false;
    if (toMain)
    {
        sub = null;
    }
    else
    {
        sub = Char.GetChar().arrItemShop[self.currentTabIndex];
        if (sub.Length == 0 && self.type != 0x11)
        {
            notYetSellEmpty = true;
        }
    }
    if (!notYetSellEmpty)
    {
        a.Translate(0, -self.cmy);
        if (toMain)
        {
            sub = Char.GetChar().arrItemShop[self.currentTabIndex];
        }
        if (self.typeShop == 2 && (self.currentTabIndex == 4 || self.type == 0x11))
        {
            sub = Char.GetChar().arrItemShop[4];
            if (sub.Length == 0)
            {
                notYetSellEmpty = true;
            }
        }
    }
    if (notYetSellEmpty)
    {
        mFont.tahoma_7_grey.drawString(a, mResources.notYetSell, self.wScroll / 2 + self.xScroll, self.yScroll - 10 + self.hScroll / 2, 2);
        return;
    }
    for (int i = 0; i < sub.Length; i++)
    {
        int x1c = self.xScroll + 0x24;
        int w20 = self.wScroll - 0x24;
        int rowY = self.ITEM_HEIGHT * i + self.yScroll;
        if (self.hScroll + self.yScroll < rowY - self.cmy || rowY - self.cmy < self.yScroll - self.ITEM_HEIGHT)
        {
            continue;
        }
        int color = 0xe7dfd2;
        if (i == self.selected)
        {
            color = 0xf9ff4a;
        }
        a.SetGray(color);
        a.DrawRect(x1c, rowY, w20, self.ITEM_HEIGHT - 2, 3);
        a.DrawImage(dl_kap, self.xScroll - 2, rowY - 2);
        Item item = sub[i];
        if (item != null)
        {
            string text = "";
            int qty = 0;
            int exp = 0;
            if (item.itemOption != null)
            {
                for (int k = 0; k < item.itemOption.Length; k++)
                {
                    if (item.itemOption[k].optionTemplate.id == 0x48)
                    {
                        qty = item.itemOption[k].param;
                        text = string.Concat(" [+", qty.ToString(), "]");
                    }
                    if (item.itemOption[k].optionTemplate.id == 0x5d)
                    {
                        exp = item.itemOption[k].param;
                    }
                }
            }
            DrawIcon(a, self.xScroll, rowY, qty, true);
            if (0 < exp)
            {
                text = string.Concat(text, " [HSD ", exp.ToString(), "D]");
            }
            if (item.isMe != 0 && self.typeShop == 2 && self.currentTabIndex <= 3 && Equals(GameCanvas.panel2))
            {
            }
            mFont font;
            bool flag;
            string styledText;
            if (qty < 1)
            {
                font = mFont.tahoma_7b_green2;
                flag = false;
                styledText = string.Concat(item.template.name, text);
            }
            else
            {
                font = mFont.tahoma_7_green2;
                flag = true;
                styledText = string.Concat(item.template.name, text);
            }
            DrawStyledText(a, font, styledText, flag, x1c + 5, rowY + 2, 0, qty);
            if (item.itemOption != null && item.itemOption.Length > 0)
            {
                string text3 = "";
                if (item.itemOption[0] != null)
                {
                    if (item.itemOption[0].optionTemplate.id != 0x66 && item.itemOption[0].optionTemplate.id != 0x6b)
                    {
                        text3 = string.Concat(text3, item.itemOption[0].getOptionString());
                    }
                }
                mFont font2 = mFont.tahoma_7_blue;
                if (item.compare < 0)
                {
                    if (item.template.type != 5)
                    {
                        font2 = mFont.tahoma_7_red;
                    }
                }
                bool skipDraw = false;
                if (self.typeShop == 2)
                {
                    if (1 < item.itemOption.Length && item.buyType != -1 && text3 == null)
                    {
                        text3 = "";
                    }
                    if (item.buyType > 1)
                    {
                        skipDraw = true;
                    }
                }
                if (!skipDraw)
                {
                    font2.drawString(a, text3, x1c + 4, rowY + 0xd, 0);
                }
            }
            if (0 < item.buySpec)
            {
                SmallImage.PaintPart(a, (int)item.iconSpec, x1c + w20 - 7, rowY + 9, 0, 3);
                mFont.tahoma_7b_blue.drawString(a, Res.formatNumber((long)item.buySpec), x1c + w20 - 0xf, rowY + 2, mFont.RIGHT);
            }
            if ((item.buyCoin != 0 || item.buyGold != 0) && self.typeShop != 2 && item.powerRequire == 0)
            {
                bool drawIpu = false;
                string ipuText = null;
                int ipuY = 0;
                if (item.buyCoin >= 1 && item.buyGold >= 1)
                {
                    a.DrawImageSimple(Panel.imgXu, x1c - 7 + w20, rowY + 7, 3);
                    mFont.tahoma_7b_yellow.drawString(a, Res.formatNumber((long)item.buyCoin), x1c + w20 - 0xf, rowY + 2, mFont.RIGHT);
                    a.DrawImageSimple(Panel.imgLuong, x1c - 7 + w20, rowY + 0x12, 3);
                    drawIpu = true;
                    ipuText = Res.formatNumber((long)item.buyGold);
                    ipuY = rowY + 0xd;
                }
                else if (item.buyCoin >= 1)
                {
                    a.DrawImageSimple(Panel.imgXu, x1c - 7 + w20, rowY + 7, 3);
                    mFont.tahoma_7b_yellow.drawString(a, Res.formatNumber((long)item.buyCoin), x1c + w20 - 0xf, rowY + 2, mFont.RIGHT);
                }
                else if (item.buyGold >= 1)
                {
                    a.DrawImageSimple(Panel.imgLuong, x1c - 7 + w20, rowY + 7, 3);
                    drawIpu = true;
                    ipuText = Res.formatNumber((long)item.buyGold);
                    ipuY = rowY + 2;
                }
                if (drawIpu)
                {
                    mFont.tahoma_7b_green.drawString(a, ipuText, x1c + w20 - 0xf, ipuY, mFont.RIGHT);
                }
            }
            if (self.typeShop == 2 && self.currentTabIndex < 4 && !Equals(GameCanvas.panel2))
            {
                if (0 < item.buyCoin && 0 < item.buyGold)
                {
                    a.DrawImageSimple(Panel.imgXu, x1c - 7 + w20, rowY + 7, 3);
                    mFont.tahoma_7b_yellow.drawString(a, Res.FormatLong((long)item.buyCoin), x1c + w20 - 0xf, rowY + 2, mFont.RIGHT);
                    a.DrawImageSimple(Panel.imgLuong, x1c - 7 + w20, rowY + 0x12, 3);
                    mFont.tahoma_7b_green.drawString(a, Res.FormatLong((long)item.buyGold), x1c + w20 - 0xf, rowY + 0xd, mFont.RIGHT);
                }
                else if (0 < item.buyCoin)
                {
                    a.DrawImageSimple(Panel.imgXu, x1c - 7 + w20, rowY + 7, 3);
                    mFont.tahoma_7b_yellow.drawString(a, Res.FormatLong((long)item.buyCoin), x1c + w20 - 0xf, rowY + 2, mFont.RIGHT);
                }
                else if (0 < item.buyGold)
                {
                    a.DrawImageSimple(Panel.imgLuong, x1c - 7 + w20, rowY + 7, 3);
                    mFont.tahoma_7b_green.drawString(a, Res.FormatLong((long)item.buyGold), x1c + w20 - 0xf, rowY + 2, mFont.RIGHT);
                }
                if ((item.buyCoin != 0 || item.buyGold != 0) && !(0 < item.buyCoin && 0 < item.buyGold))
                {
                    try {
                    bool ownItem = Char.GetChar().currStrLevel.Equals(item.nameNguoiKyGui);
                    int fh = mFont.tahoma_7b_red.GetFontHeight();
                    mFont.tahoma_7b_green.drawString(a, item.nameNguoiKyGui, x1c + w20 - 2, rowY + 2 + fh, mFont.RIGHT);
                    } catch (Exception) { }
                }
            }
            SmallImage.PaintPart(a, (int)item.template.iconID, self.xScroll + 0x11, (self.ITEM_HEIGHT - 2) / 2 + rowY, 0, 3);
            DrawIcon(a, self.xScroll, rowY, qty, false);
            if (1 < item.quantity)
            {
                string cnt = item.quantity.ToString();
                if (cnt == null)
                {
                    cnt = "";
                }
                int fh2 = mFont.tahoma_7_yellow.GetFontHeight();
                mFont.tahoma_7b_yellow.drawStringBorder(a, cnt, self.xScroll + 0x22, (self.ITEM_HEIGHT - 2 - fh2) + rowY - 1, 1, mFont.tahoma_7b_dark);
            }
            if (item.newItem)
            {
                if (5 < GameCanvas.gameTick % 10)
                {
                    a.DrawImageSimple(Panel.imgNew, self.xScroll + 0x11, rowY + 0x13, 3);
                }
            }
        }
        if (self.typeShop == 2 && (Equals(GameCanvas.panel2) || self.currentTabIndex == 4))
        {
            long value = 0;
            mFont valueFont = null;
            int valueImgY = 0;
            bool drawXu = false;
            bool hasValue = false;
            if (item.buyType == 1)
            {
                mFont.tahoma_7_green.drawString(a, mResources.dangban, x1c + w20 - 5, rowY + 2, mFont.RIGHT);
                if (item.buyCoin == -1)
                {
                    if (item.buyGold != -1)
                    {
                        a.DrawImageSimple(Panel.imgLuongKhoa, x1c - 7 + w20, rowY + 0x11, 3);
                        value = item.buyGold;
                        valueFont = mFont.tahoma_7b_red;
                        hasValue = true;
                    }
                }
                else
                {
                    value = item.buyCoin;
                    valueFont = mFont.tahoma_7b_yellow;
                    valueImgY = rowY + 0x13;
                    drawXu = true;
                    hasValue = true;
                }
            }
            else if (item.buyType == 2)
            {
                mFont.tahoma_7b_blue.drawString(a, mResources.daban, x1c + w20 - 5, rowY + 2, mFont.RIGHT);
                if (item.buyCoin != -1)
                {
                    value = item.buyCoin;
                    valueFont = mFont.tahoma_7b_yellow;
                    valueImgY = rowY + 0x11;
                    drawXu = true;
                    hasValue = true;
                }
                else if (item.buyGold != -1)
                {
                    a.DrawImageSimple(Panel.imgLuongKhoa, x1c - 7 + w20, rowY + 0x11, 3);
                    value = item.buyGold;
                    valueFont = mFont.tahoma_7b_red;
                    hasValue = true;
                }
            }
            if (hasValue)
            {
                if (drawXu)
                {
                    a.DrawImageSimple(Panel.imgXu, x1c - 7 + w20, valueImgY, 3);
                }
                valueFont.drawString(a, Res.FormatLong(value), x1c + w20 - 0xf, rowY + 0xd, mFont.RIGHT);
            }
        }
    }
    self.paintScrollArrows(a);
    } catch (Exception) {
        return;
    }
}

// RVA: 0x1C8690 Offset: 0x1C7290 VA: 0x101C8690 Slot: 38
public override void paintCombineNPC(mGraphics a) {
    Panel self = (Panel)(object)this;
    string text1 = string.Concat("HP: ", NinjaUtil.getDate2(Char.GetMainChar().cHP), " / ", NinjaUtil.getDate2(Char.GetMainChar().cMaxHP));
    mFont.tahoma_7_yellow.drawStringBorder(a, text1, self.X + 0x3c, 4, mFont.LEFT, mFont.tahoma_7_grey);
    string text2 = string.Concat("MP: ", NinjaUtil.getDate2(Char.GetMainChar().cMP), " / ", NinjaUtil.getDate2(Char.GetMainChar().cMaxMP));
    mFont.tahoma_7_yellow.drawStringBorder(a, text2, self.X + 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
    string[] parts = new string[] { "SĐ: ", NinjaUtil.getDate2(Char.GetMainChar().attackPower), ", CM: ", NinjaUtil.getDate2((long)Char.GetMainChar().critRate), "% (STCM: ", NinjaUtil.getDate2((long)Char.GetMainChar().critDameRate), "%)" };
    mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(parts), self.X + 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
    string[] parts2 = new string[] { mResources.armor, ": ", NinjaUtil.getDate2(Char.GetMainChar().armor), ", GST: ", NinjaUtil.getDate2(Char.GetMainChar().damageReduceRate), "%" };
    mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(parts2), self.X + 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
    petStatusRefreshPending = false;
    if (AutoPetModule.instance.flagShowPetInfo.value == false)
    {
        long now = mSystem.CurrentTimeMillis();
        if (now - lastPetRequestTime > 100)
        {
            lastPetRequestTime = now;
            ((Service)(object)Service.GetInstance()).transportNow();
        }
    }
}

// RVA: 0x1D0440 Offset: 0x1CF040 VA: 0x101D0440 Slot: 35
public override void doFirePet() {
    Panel self = (Panel)(object)this;
    self.currItem = null;
    if (self.selected < 0)
    {
        return;
    }
    MyVector vec = new MyVector();
    if (self.stringArrayArray_lza != null && self.currentTabIndex < self.stringArrayArray_lza.Length - (GameCanvas.panel2 == null ? 1 : 0) && self.type != 0x11)
    {
        Item[][] shops = Char.GetChar().arrItemShop;
        if (shops == null || self.currentTabIndex < 0 || self.currentTabIndex >= shops.Length || shops[self.currentTabIndex] == null || self.selected >= shops[self.currentTabIndex].Length)
        {
            return;
        }
        Item item = shops[self.currentTabIndex][self.selected];
        self.currItem = item;
        if (self.currItem != null)
        {
            if (item.isBuySpec == false)
            {
                if (self.typeShop == 4)
                {
                    vec.Add(new Command(mResources.receive_upper, (ICommandHandler)(object)this, 0x7531, item));
                    vec.Add(new Command(mResources.DELETE, (ICommandHandler)(object)this, 0x7532, item));
                    vec.Add(new Command(mResources.receive_all, (ICommandHandler)(object)this, 0x7533, item));
                }
                else if (item.buyCoin == 0 && item.buyGold == 0)
                {
                    if (item.powerRequire == 0)
                    {
                        string cap = string.Concat(mResources.receive_upper, "\n", mResources.free);
                        vec.Add(new Command(cap, (ICommandHandler)(object)this, 3000, item));
                        vec.Add(new Command("Mua Nhiều", (AutoItemModule)(object)AutoItemModule.instance, 8, (object)(ushort)item.template.id));
                    }
                    else
                    {
                        string[] parts = new string[] { mResources.learn_with, "\n", Res.formatNumber(item.powerRequire), " \n", mResources.potential };
                        vec.Add(new Command(string.Concat(parts), (ICommandHandler)(object)this, 0xbbc, item));
                    }
                }
                else if (self.typeShop == 8)
                {
                    if (0 < item.buyCoin)
                    {
                        string[] parts = new string[] { mResources.buy_with, "\n", Res.FormatLong((long)item.buyCoin), "\n", mResources.XU };
                        vec.Add(new Command(string.Concat(parts), (ICommandHandler)(object)this, 0x7531, item));
                    }
                    if (0 < item.buyGold)
                    {
                        string[] parts = new string[] { mResources.buy_with, "\n", Res.FormatLong((long)item.buyGold), "\n", mResources.LUONG };
                        vec.Add(new Command(string.Concat(parts), (ICommandHandler)(object)this, 0x7532, item));
                    }
                }
                else if (self.typeShop == 2)
                {
                    if (item.buyCoin != -1)
                    {
                        string[] parts = new string[] { mResources.buy_with, "\n", Res.FormatLong((long)item.buyCoin), "\n", mResources.XU };
                        vec.Add(new Command(string.Concat(parts), (ICommandHandler)(object)this, 0x2720, item));
                    }
                    if (item.buyGold != -1)
                    {
                        string[] parts = new string[] { mResources.buy_with, "\n", Res.FormatLong((long)item.buyGold), "\n", mResources.LUONG };
                        vec.Add(new Command(string.Concat(parts), (ICommandHandler)(object)this, 0x2721, item));
                    }
                }
                else
                {
                    if (0 < item.buyCoin)
                    {
                        string[] parts = new string[] { mResources.buy_with, "\n", Res.FormatLong((long)item.buyCoin), "\n", mResources.XU };
                        vec.Add(new Command(string.Concat(parts), (ICommandHandler)(object)this, 3000, item));
                        string cap2 = string.Concat("Mua Nhiều\n", Res.FormatLong((long)item.buyCoin), " Vàng/1");
                        vec.Add(new Command(cap2, (AutoItemModule)(object)AutoItemModule.instance, 8, item));
                    }
                    if (0 < item.buyGold)
                    {
                        string[] parts = new string[] { mResources.buy_with, "\n", Res.FormatLong((long)item.buyGold), "\n", mResources.LUONG };
                        vec.Add(new Command(string.Concat(parts), (ICommandHandler)(object)this, 0xbb9, item));
                        string cap2 = string.Concat("Mua Nhiều\n", Res.FormatLong((long)item.buyGold), " Ngọc/1");
                        vec.Add(new Command(cap2, (AutoItemModule)(object)AutoItemModule.instance, 8, item));
                    }
                }
            }
            else if (0 < item.buySpec)
            {
                string cap = string.Concat(mResources.buy_with, "\n", Res.FormatLong((long)item.buySpec));
                vec.Add(new Command(cap, (ICommandHandler)(object)this, 0xbbd, item));
            }
        }
    }
    else if (self.typeShop == 0)
    {
        self.currItem = null;
        Item it = null;
        Item[] bodyArr = Char.GetChar().arrItemBody;
        Item[] bagArr = Char.GetChar().arrItemBag;
        int bodyLen = bodyArr != null ? bodyArr.Length : 0;
        if (self.selected < bodyLen)
        {
            it = bodyArr[self.selected];
        }
        else if (bagArr != null && self.selected - bodyLen < bagArr.Length)
        {
            it = bagArr[self.selected - bodyLen];
        }
        if (it != null)
        {
            self.currItem = it;
        }
        if (self.currItem != null)
        {
            vec.Add(new Command(mResources.SALE, (ICommandHandler)(object)this, 0xbba, self.currItem));
        }
    }
    else
    {
        Item[][] shops = Char.GetChar().arrItemShop;
        int tabIdx = self.type == 0x11 ? 4 : self.currentTabIndex;
        if (shops == null || tabIdx < 0 || tabIdx >= shops.Length || shops[tabIdx] == null || self.selected >= shops[tabIdx].Length)
        {
            return;
        }
        Item[] sub = shops[tabIdx];
        Item item = sub[self.selected];
        self.currItem = item;
        if (item != null)
        {
            if (item.buyType == 0)
            {
                if (!item.isHaveOption(0x57))
                {
                    vec.Add(new Command(mResources.kiguiXu, (ICommandHandler)(object)this, 0x271c, item));
                }
                else
                {
                    vec.Add(new Command(mResources.kiguiLuong, (ICommandHandler)(object)this, 0x271d, item));
                }
            }
            else if (item.buyType == 1)
            {
                vec.Add(new Command(mResources.huykigui, (ICommandHandler)(object)this, 0x271e, item));
                vec.Add(new Command(mResources.upTop, (ICommandHandler)(object)this, 0x2722, item));
            }
            else if (item.buyType == 2)
            {
                vec.Add(new Command(mResources.nhantien, (ICommandHandler)(object)this, 0x271f, item));
            }
        }
    }
    if (self.currItem == null)
    {
        self.cp = null;
        return;
    }
    Char.GetChar().setPartIds(self.currItem.headTemp, self.currItem.bodyTemp, self.currItem.legTemp, self.currItem.bagTemp);
    GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
    self.SetCurrentItem(self.currItem);
}

// RVA: 0x1D8390 Offset: 0x1D6F90 VA: 0x101D8390 Slot: 40
public override void setTypeSpeacialSkill() {
    Panel self = (Panel)(object)this;
    if (self.selected == -1)
    {
        return;
    }
    Char ch = Char.GetChar();
    if (ch.cHP <= 0)
    {
        return;
    }
    if (Char.GetChar().status == 0xe)
    {
        return;
    }
    closePanelOnMapLoad = true;
    if (self.wScroll + self.xScroll - 0x1e < GameCanvas.px)
    {
        if (GameCanvas.px < self.wScroll + self.xScroll)
        {
            if (activeZoneIndex == self.selected)
            {
                activeZoneIndex = -1;
                return;
            }
            activeZoneIndex = self.selected;
            return;
        }
    }
    int[] hti = GameScr.getNpcTask().intArray_hti;
    int[] hth = GameScr.getNpcTask().intArray_hth;
    if (hti != null && hth != null && self.selected >= 0 && self.selected < hti.Length && self.selected < hth.Length && hti[self.selected] <= hth[self.selected])
    {
        if (TileMap.zoneID != self.selected)
        {
            targetZoneIndex = self.selected;
            return;
        }
    }
    TopNotifyBanner.Start();
    ((Service)(object)Service.GetInstance()).requestItemInfo(self.selected, -1);
}

// RVA: 0x1CA870 Offset: 0x1C9470 VA: 0x101CA870
public void DrawImageRegion(mGraphics a, int b, int c, int d) {
    int x = b;
    int y = c;
    int count = d;
    int div = MathUtils.max((int)(UnityEngine.Time.timeScale * 3.0), 3);
    int n = count < 0 ? 0 : (count > 9 ? 9 : count);
    Image img = dl_kan[(GameCanvas.gameTick / div) % 5 + n * 5];
    a.DrawImageSimple(img, x, y + 1, GraphicsAnchors.anchorTopRight);
    mFont.tahoma_7b_yellow.drawStringBorder(a, count.ToString(), x - 10, y, 1, mFont.tahoma_7b_green2Small);
}

// RVA: 0x1CDF80 Offset: 0x1CCB80 VA: 0x101CDF80 Slot: 15
public override void updateKeySkill() {
    Panel self = (Panel)(object)this;
    self.currentListLength = Char.GetChar().arrItemBox.Length;
    self.ITEM_HEIGHT = 0x1a;
    self.cmyLim = self.currentListLength * self.ITEM_HEIGHT - self.hScroll;
    if (self.cmyLim < 0)
    {
        self.cmyLim = 9;
    }
    int v = self.intArray_lxg[self.currentTabIndex];
    self.cmtoY = v;
    self.cmy = v;
    if (self.cmtoY < 0)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (self.cmyLim < self.cmy)
    {
        self.cmtoY = self.cmyLim;
        self.cmy = self.cmyLim;
    }
    self.selected = GameCanvas.isTouch ? -1 : 0;
}

// RVA: 0x1C6FF0 Offset: 0x1C5BF0 VA: 0x101C6FF0
public static void DrawIcon(mGraphics a, int b, int c, int d, bool e) {
    try {
  if (d < 1) {
    return;
  }
  int num4 = 8;
  if (d < 8) {
    num4 = d;
  }
  if (e == false) {
    Image[] num2 = MainGameScreen.dl_kak;
    int var1 = (GameCanvas.gameTick / 4 % 10) + (num4 * 5 + -5) * 2;
    a.DrawImage(num2[var1], b + -2, c + -2);
    return;
  }
  else {
    Image[] num2 = MainGameScreen.dl_kal;
    a.DrawImage(num2[(num4 - 1)], b + -2, c + -2);
    return;
  }
    } catch {
    }
}

// RVA: 0x1CB950 Offset: 0x1CA550 VA: 0x101CB950
public void DrawCharacter(mGraphics a, Char b, bool c) {
    try {
    Panel self = (Panel)(object)this;
    Char ch = b;
    bool flag = c;
    if (showInfoPanel == false)
    {
        return;
    }
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    a.SetColorWithAlpha(new Color(0f, 0f, 0f, 1f), 0.7f);
    int w = 0x78;
    if (flag)
    {
        w = 0x6c;
    }
    int x = self.X + self.W + 2;
    a.FillRect(x, self.Y + 0x32, w, 0xb4);
    DrawTextBox(a, "HP:", NinjaUtil.getDate2(ch.cMaxHP), x, 0x32, w);
    DrawTextBox(a, "MP:", NinjaUtil.getDate2(ch.cMaxMP), x, 0x3c, w);
    DrawTextBox(a, "Sức Đánh:", NinjaUtil.getDate2(ch.attackPower), x, 0x46, w);
    DrawTextBox(a, "Chí Mạng:", string.Concat(NinjaUtil.getDate2((long)ch.critRate), "%"), x, 0x50, w);
    DrawTextBox(a, "STCM:", string.Concat(NinjaUtil.getDate2((long)ch.critDameRate), "%"), x, 0x5a, w);
    DrawTextBox(a, "Giáp:", NinjaUtil.getDate2(ch.armor), x, 100, w);
    DrawTextBox(a, "Giảm Sát Thương:", string.Concat(NinjaUtil.getDate2(ch.damageReduceRate), "%"), x, 0x6e, w);
    DrawTextBox(a, "Sát Thương Chuẩn:", string.Concat(NinjaUtil.getDate2((long)ch.optVal2), "%"), x, 0x78, w);
    DrawTextBox(a, "Sát Thương Boss:", string.Concat(NinjaUtil.getDate2((long)ch.optVal12), "%"), x, 0x82, w);
    DrawTextBox(a, "Né Đòn:", string.Concat(NinjaUtil.getDate2((long)ch.optVal13), "%"), x, 0x8c, w);
    DrawTextBox(a, "Hút Máu:", string.Concat(NinjaUtil.getDate2((long)ch.optVal3), "%"), x, 0x96, w);
    DrawTextBox(a, "Hút KI:", string.Concat(NinjaUtil.getDate2((long)ch.optVal4), "%"), x, 0xa0, w);
    int tnsm = ch.tnsmValue;
    if (flag)
    {
        tnsm = tnsm + Char.GetChar().optVal9;
    }
    DrawTextBox(a, "TNSM:", string.Concat(NinjaUtil.getDate2((long)tnsm), "%"), x, 0xaa, w);
    DrawTextBox(a, "Vàng Rơi Từ Quái:", string.Concat(NinjaUtil.getDate2((long)ch.goldDropRate), "%"), x, 0xb4, w);
    if (string.IsNullOrEmpty(ch.xuStr))
    {
        return;
    }
    string[] lines = mFont.tahoma_7_yellow.WrapText(ch.xuStr, w - 10);
    mFont font;
    if (GameCanvas.gameTick % 0x1e < 0xf)
    {
        font = mFont.tahoma_7_red;
    }
    else
    {
        font = mFont.tahoma_7_white;
    }
    int y = 0xb4;
    for (int i = 0; i < lines.Length; i++)
    {
        int xoff = 10;
        if (i == 0)
        {
            xoff = 5;
        }
        y = y + 10;
        font.drawString(a, lines[i], x + xoff, y, 0);
    }
    } catch {
    }
}

// RVA: 0x1C6570 Offset: 0x1C5170 VA: 0x101C6570
static MainGameScreen() { }

// RVA: 0x1D68E0 Offset: 0x1D54E0 VA: 0x101D68E0 Slot: 22
public override void paintClanHeader(mGraphics a) {
    Panel self = (Panel)(object)this;
    Char ch = Char.GetChar();
    if (ch.clan == null)
    {
        SmallImage.PaintPart(a, Char.GetChar().GetPower(), 0x19, 0x32, 0, 0x21);
        mFont.tahoma_7b_white.drawString(a, mResources.not_join_clan, (self.wScroll - 0x32) / 2 + 0x32, 0x14, mFont.CENTER);
        return;
    }
    if (self.isViewMember == false)
    {
        Clan clan = Char.GetChar().clan;
        if (clan == null)
        {
            return;
        }
        SmallImage.PaintPart(a, Char.GetChar().GetPower(), 0x19, 0x32, 0, 0x21);
        mFont.tahoma_7b_white.drawStringBorder(a, clan.name, 0x3c, 4, mFont.LEFT, mFont.tahoma_7b_dark);
        mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.achievement_point, ": ", clan.powerPoint), 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.clan_point, ": ", clan.clanPoint.ToString()), 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.level, ": ", clan.level.ToString()), 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
        ScrollingText.DrawText(a, clan.slogan, 0x3c, 0x26, self.wScroll - 0x46, self.ITEM_HEIGHT, mFont.tahoma_7_yellow);
        return;
    }
    Clan clan2;
    if (self.currClan == null)
    {
        clan2 = Char.GetChar().clan;
    }
    else
    {
        clan2 = self.currClan;
    }
    SmallImage.PaintPart(a, Char.GetChar().GetPower(), 0x19, 0x32, 0, 0x21);
    mFont.tahoma_7b_white.drawStringBorder(a, clan2.name, 0x3c, 4, mFont.LEFT, mFont.tahoma_7b_dark);
    string[] parts = new string[] { mResources.member, ": ", clan2.currMember.ToString(), "/", clan2.maxMember.ToString() };
    mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(parts), 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
    mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.clan_leader, ": ", clan2.text_gcv), 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
    ScrollingText.DrawText(a, clan2.slogan, 0x3c, 0x26, self.wScroll - 0x46, self.ITEM_HEIGHT, mFont.tahoma_7_yellow);
}

// RVA: 0x1CA810 Offset: 0x1C9410 VA: 0x101CA810 Slot: 37
public override void addFriend(mGraphics a) {
    base.addFriend(a);
    DrawCharacter(a, Char.GetMainChar(), true);
}

// RVA: 0x1C6EF0 Offset: 0x1C5AF0 VA: 0x101C6EF0
private static string FormatName(string a) {
    return string.Concat(a.Substring(a.Length - 0x32), a.Substring(0, a.Length - 0x32));
}

// RVA: 0x1D5B00 Offset: 0x1D4700 VA: 0x101D5B00 Slot: 29
public override void paintInventory(mGraphics a) {
    Panel self = (Panel)(object)this;
    a.SetGray(0xff0000);
    a.setClip(self.xScroll, self.yScroll, self.wScroll, self.hScroll);
    a.Translate(0, -self.cmy);
    if (self.vItemCombine.Size() == 0)
    {
        if (self.stringArray_mes == null)
        {
            return;
        }
        string[] arr = self.stringArray_mes;
        for (int i = 0; i < arr.Length; i++)
        {
            mFont.tahoma_7b_dark.drawString(a, arr[i], self.wScroll / 2 + self.xScroll, self.yScroll + 5 + (i * 2 - arr.Length) * 7 + self.hScroll / 2, 2);
        }
        return;
    }
    else
    {
        int idx = 0;
        while (true)
        {
            if (self.vItemCombine.Size() + 1 <= idx)
            {
                self.paintScrollArrows(a);
                return;
            }
            int x1c = self.xScroll + 0x24;
            int rowY = self.ITEM_HEIGHT * idx + self.yScroll;
            int h = self.ITEM_HEIGHT - 2;
            if (rowY - self.cmy <= self.hScroll + self.yScroll && self.yScroll - self.ITEM_HEIGHT <= rowY - self.cmy)
            {
                int sz = self.vItemCombine.Size();
                if (idx == sz)
                {
                    if (0 < self.vItemCombine.Size())
                    {
                        if (!GameCanvas.isTouch && idx == self.selected)
                        {
                            a.SetGray(0xf9ff4a);
                            a.FillRect(self.xScroll, rowY, self.wScroll, self.ITEM_HEIGHT);
                        }
                        bool toA;
                        if (idx == self.selected && self.keyTouchCombine == 1)
                        {
                            toA = true;
                        }
                        else if (!GameCanvas.isTouch && idx == self.selected)
                        {
                            toA = true;
                        }
                        else
                        {
                            toA = false;
                        }
                        Image img;
                        mFont fontAfter;
                        if (toA)
                        {
                            img = GameScr.dl_hvm;
                            fontAfter = mFont.tahoma_7b_green2;
                        }
                        else
                        {
                            img = GameScr.dl_hvl;
                            fontAfter = mFont.tahoma_7b_dark;
                        }
                        int hh = h;
                        if (hh < 0)
                        {
                            hh = self.ITEM_HEIGHT - 1;
                        }
                        a.DrawImageCentered(img, self.wScroll / 2 + self.xScroll, (hh >> 1) + rowY + 1, GraphicsAnchors.anchorCenter);
                        int hh2 = h;
                        if (hh2 < 0)
                        {
                            hh2 = self.ITEM_HEIGHT - 1;
                        }
                        fontAfter.drawString(a, mResources.UPGRADE, self.wScroll / 2 + self.xScroll, (hh2 >> 1) + rowY - 4, mFont.CENTER);
                    }
                }
                else
                {
                    int color = 0xf9ff4a;
                    if (idx != self.selected)
                    {
                        color = 0xe7dfd2;
                    }
                    a.SetGray(color);
                    a.DrawRect(self.xScroll + 0x24, rowY, self.wScroll - 0x24, h, 3);
                    a.DrawImage(dl_kap, self.xScroll - 2, rowY - 2);
                    Item item = (Item)self.vItemCombine.Get(idx);
                    if (item == null || item.template == null)
                    {
                        idx++;
                        continue;
                    }
                    string text = "";
                    int qty = 0;
                    if (item.itemOption != null)
                    {
                        for (int j = 0; j < item.itemOption.Length; j++)
                        {
                            if (item.itemOption[j] != null && item.itemOption[j].optionTemplate != null && item.itemOption[j].optionTemplate.id == 0x48)
                            {
                                qty = item.itemOption[j].param;
                                text = string.Concat(" [+", qty.ToString(), "]");
                            }
                        }
                    }
                    DrawIcon(a, self.xScroll, rowY, qty, true);
                    mFont font;
                    string text2;
                    bool flag;
                    if (qty < 1)
                    {
                        font = mFont.tahoma_7b_green2;
                        text2 = string.Concat(item.template.name, text);
                        flag = false;
                    }
                    else
                    {
                        font = mFont.tahoma_7_green2;
                        text2 = string.Concat(item.template.name, text);
                        flag = true;
                    }
                    DrawStyledText(a, font, text2, flag, x1c + 5, rowY + 2, 0, qty);
                    if (item.itemOption != null)
                    {
                        string text3 = "";
                        if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                        {
                            if (item.itemOption[0].optionTemplate.id != 0x66 && item.itemOption[0].optionTemplate.id != 0x6b)
                            {
                                text3 = string.Concat(text3, item.itemOption[0].getOptionString());
                            }
                        }
                        mFont font2 = mFont.tahoma_7_blue;
                        if (item.compare < 0)
                        {
                            if (item.template.type != 5)
                            {
                                font2 = mFont.tahoma_7_red;
                            }
                        }
                        int optCount = item.CountOptions();
                        bool found = false;
                        if (1 < item.itemOption.Length)
                        {
                            int j = 1;
                            while (true)
                            {
                                if (item.itemOption.Length <= j)
                                {
                                    break;
                                }
                                if (item.itemOption[j] != null && item.itemOption[j].optionTemplate != null && item.itemOption[j].optionTemplate.name != null && item.itemOption[j].optionTemplate.name.StartsWith("Set"))
                                {
                                    break;
                                }
                                j++;
                            }
                            if (j < item.itemOption.Length)
                            {
                                text3 = string.Concat(text3, ", ", item.itemOption[j].getOptionString());
                                found = true;
                            }
                        }
                        if (optCount == 0 && !found)
                        {
                            if (1 < item.itemOption.Length)
                            {
                                if (item.itemOption[1] != null)
                                {
                                    int oid = item.itemOption[1].optionTemplate.id;
                                    if (oid != 0x66 && oid != 0x6b && oid != 0x15 && oid != 0x56 && oid != 0x57)
                                    {
                                        text3 = string.Concat(text3, ", ", item.itemOption[1].getOptionString());
                                    }
                                }
                            }
                        }
                        if (text3 == string.Empty)
                        {
                            text3 = item.template.description;
                        }
                        font2.drawString(a, text3, x1c + 5, rowY + 0xc, mFont.LEFT);
                        if (0 < optCount)
                        {
                            DrawImageRegion(a, self.xScroll + self.wScroll - 1, rowY, optCount);
                            mFont.tahoma_7_blue.drawString(a, item.getLockstring(), self.xScroll + self.wScroll - 2, rowY + 0xd, 1);
                        }
                    }
                    SmallImage.PaintPart(a, (int)item.template.iconID, self.xScroll + 0x11, (self.ITEM_HEIGHT - 2) / 2 + rowY, 0, 3);
                    DrawIcon(a, self.xScroll, rowY, qty, false);
                    if (1 < item.quantity)
                    {
                        string cnt = item.quantity.ToString();
                        if (cnt == null)
                        {
                            cnt = "";
                        }
                        int fh = mFont.tahoma_7_yellow.GetFontHeight();
                        mFont.tahoma_7b_yellow.drawStringBorder(a, cnt, self.xScroll + 0x22, rowY - 1 + ((self.ITEM_HEIGHT - 2) - fh), 1, mFont.tahoma_7b_dark);
                    }
                }
            }
            idx++;
        }
    }
}

// RVA: 0x1C8CA0 Offset: 0x1C78A0 VA: 0x101C8CA0 Slot: 36
public override void paintMainCharHeader(mGraphics a) {
    Panel self = (Panel)(object)this;
    string text1 = string.Concat(mResources.power, ": ", NinjaUtil.getDate2(Char.GetMainChar().cPower));
    mFont.tahoma_7_yellow.drawStringBorder(a, text1, self.X + 0x3c, 4, mFont.LEFT, mFont.tahoma_7_grey);
    if (Char.GetMainChar().cPower > 0)
    {
        string text2;
        if (Char.GetMainChar().me == false)
        {
            text2 = Char.GetMainChar().strInfo;
        }
        else
        {
            text2 = Char.GetMainChar().GetLevelText();
        }
        mFont.tahoma_7_yellow.drawStringBorder(a, text2, self.X + 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
    }
    string text3 = string.Concat(mResources.status, ": ", self.stringArray_mem[(int)Char.GetMainChar().petStatus]);
    mFont.tahoma_7_yellow.drawStringBorder(a, text3, self.X + 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
    if (0 < Char.GetMainChar().cMaxStamina)
    {
        mFont.tahoma_7_yellow.drawStringBorder(a, mResources.vitality, self.X + 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
        a.DrawImageSimple(GameScr.dl_hwf, self.X + 100, 0x29, 0);
        int w = mGraphics.getImageWidth(GameScr.dl_hwc);
        a.setClip(100, self.X + 0x29, (w * Char.GetMainChar().skillStateTimer) / (int)Char.GetMainChar().cMaxStamina, 0x14);
        a.DrawImageSimple(GameScr.dl_hwc, self.X + 100, 0x29, 0);
    }
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
}

// RVA: 0x1CE080 Offset: 0x1CCC80 VA: 0x101CE080 Slot: 18
public override void openItemContextMenu() {
    Panel self = (Panel)(object)this;
    if (self.selected < 0)
    {
        return;
    }
    self.currItem = null;
    MyVector vec = new MyVector();
    bool openBox = self.currentTabIndex == 1;
    if (self.currentTabIndex == 0)
    {
        if (!Equals(GameCanvas.panel2))
        {
            Item[] boxArr = Char.GetChar().arrItemBox;
            Item item = (boxArr != null && self.selected < boxArr.Length) ? boxArr[self.selected] : null;
            if (item != null)
            {
                Command cmd;
                if (self.isBoxClan == false)
                {
                    item.isTypeBody();
                    cmd = new Command(mResources.GETOUT, (ICommandHandler)(object)this, 1000, item);
                }
                else
                {
                    Command cmd1 = new Command(mResources.GETOUT, (ICommandHandler)(object)this, 1000, item);
                    vec.Add(cmd1);
                    cmd = new Command(mResources.USE, (ICommandHandler)(object)this, 0x7da, item);
                }
                vec.Add(cmd);
                self.currItem = item;
            }
        }
        else
        {
            openBox = true;
        }
    }
    else if (self.currentTabIndex != 1)
    {
        if (Equals(GameCanvas.panel2))
        {
            openBox = true;
        }
    }
    if (openBox)
    {
        Item[] box = Char.GetChar().arrItemBody;
        if (self.selected < box.Length)
        {
            Item item = Char.GetChar().arrItemBody[self.selected];
            if (item != null)
            {
                Command cmd = new Command(mResources.move_to_chest2, (ICommandHandler)(object)this, 0x3ea, item);
                vec.Add(cmd);
                self.currItem = item;
            }
        }
        else
        {
            Item[] bag = Char.GetChar().arrItemBag;
            int idx = self.selected - box.Length;
            Item item = (bag != null && idx >= 0 && idx < bag.Length) ? bag[idx] : null;
            if (item != null)
            {
                Command cmd = new Command(mResources.move_to_chest, (ICommandHandler)(object)this, 0x3e9, item);
                vec.Add(cmd);
                Command cmd2;
                if (!item.isTypeBody())
                {
                    cmd2 = new Command(mResources.USE, (ICommandHandler)(object)this, 0x7d1, item);
                }
                else
                {
                    cmd2 = new Command(mResources.USE, (ICommandHandler)(object)this, 2000, item);
                }
                vec.Add(cmd2);
                self.currItem = item;
            }
        }
    }
    if (self.currItem == null)
    {
        self.cp = null;
        self.cmyLim = self.currentListLength * self.ITEM_HEIGHT - self.hScroll;
        return;
    }
    Char chr = Char.GetChar();
    Item cur = self.currItem;
    chr.setPartIds(cur.headTemp, cur.bodyTemp, cur.legTemp, cur.bagTemp);
    if (self.isBoxClan)
    {
        Command cmd = new Command(mResources.MOVEOUT, (ICommandHandler)(object)this, 0x7db, cur);
        vec.Add(cmd);
    }
    GameCanvas.menu.startAt(vec, self.X, ((self.selected + 1) * self.ITEM_HEIGHT - self.cmy) + self.yScroll);
    self.SetCurrentItem(self.currItem);
    self.cmyLim = self.currentListLength * self.ITEM_HEIGHT - self.hScroll;
    return;
}

// RVA: 0x1CD460 Offset: 0x1CC060 VA: 0x101CD460 Slot: 24
public override void paintDefaultBody(mGraphics a) {
    Panel self = (Panel)(object)this;
        a.SetGray(0xff0000);
        a.setClip(self.xScroll, self.yScroll, self.wScroll, self.hScroll);
        a.Translate(0, -self.cmy);
    try {
        Char ch = Char.GetChar();
            self.currentListLength = ch.arrItemBox.Length;
            int i = 0;
            while (true)
            {
                if (self.currentListLength <= i)
                {
                    break;
                }
                int x20 = self.xScroll + 0x24;
                int rowY = self.ITEM_HEIGHT * i + self.yScroll;
                if (rowY - self.cmy <= self.yScroll + self.hScroll && self.yScroll - self.ITEM_HEIGHT <= rowY - self.cmy)
                {
                    int color = 0xf9ff4a;
                    if (i != self.selected)
                    {
                        color = 0xe7dfd2;
                    }
                    a.SetGray(color);
                    a.DrawRect(x20, rowY, self.wScroll - 0x24, self.ITEM_HEIGHT - 2, 3);
                    a.DrawImage(dl_kao, self.xScroll - 2, rowY - 2);
                    Item item = ch.arrItemBox[i];
                    if (item == null)
                    {
                        int num = i + 1;
                        mFont.tahoma_7_red.drawString(a, num.ToString(), self.xScroll + 0x12, rowY + 7, 2);
                        i++;
                        continue;
                    }
                    string text = "";
                    int qty = 0;
                    if (item.itemOption != null)
                    {
                        for (int k = 0; k < item.itemOption.Length; k++)
                        {
                            if (item.itemOption[k].optionTemplate.id == 0x48)
                            {
                                qty = item.itemOption[k].param;
                                text = string.Concat(" [+", qty.ToString(), "]");
                            }
                        }
                    }
                    DrawIcon(a, self.xScroll, rowY, qty, true);
                    mFont font;
                    string text2;
                    bool flag;
                    if (qty < 1)
                    {
                        font = mFont.tahoma_7b_green2;
                        text2 = string.Concat(item.template.name, text);
                        flag = false;
                    }
                    else
                    {
                        font = mFont.tahoma_7_green2;
                        text2 = string.Concat(item.template.name, text);
                        flag = true;
                    }
                    DrawStyledText(a, font, text2, flag, x20 + 5, rowY + 2, 0, qty);
                    if (item.itemOption != null)
                    {
                        string text3 = "";
                        if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                        {
                            text3 = string.Concat(text3, item.itemOption[0].getOptionString());
                        }
                        mFont font2 = mFont.tahoma_7_blue;
                        if (item.compare < 0)
                        {
                            if (item.template.type != 5)
                            {
                                font2 = mFont.tahoma_7_red;
                            }
                        }
                        int optCount = item.CountOptions();
                        bool found = false;
                        if (1 < item.itemOption.Length)
                        {
                            int k = 1;
                            while (true)
                            {
                                if (item.itemOption.Length <= k)
                                {
                                    break;
                                }
                                if (item.itemOption[k].optionTemplate.name.StartsWith("Set"))
                                {
                                    break;
                                }
                                k++;
                            }
                            if (k < item.itemOption.Length)
                            {
                                text3 = string.Concat(text3, ", ", item.itemOption[k].getOptionString());
                                found = true;
                            }
                        }
                        if (optCount == 0 && !found)
                        {
                            if (1 < item.itemOption.Length)
                            {
                                if (item.itemOption[1] != null)
                                {
                                    int oid = item.itemOption[1].optionTemplate.id;
                                    if (oid != 0x66 && oid != 0x6b && oid != 0x15 && oid != 0x56 && oid != 0x57)
                                    {
                                        text3 = string.Concat(text3, ", ", item.itemOption[1].getOptionString());
                                    }
                                }
                            }
                        }
                        if (text3 == string.Empty)
                        {
                            text3 = item.template.description;
                        }
                        font2.drawString(a, text3, x20 + 5, rowY + 0xd, mFont.LEFT);
                        if (0 < optCount)
                        {
                            DrawImageRegion(a, self.wScroll + self.xScroll - 1, rowY, optCount);
                            mFont.tahoma_7_blue.drawString(a, item.getLockstring(), self.wScroll + self.xScroll - 2, rowY + 0xd, 1);
                        }
                    }
                    SmallImage.PaintPart(a, (int)item.template.iconID, self.xScroll + 0x11, (self.ITEM_HEIGHT - 2) / 2 + rowY, 0, 3);
                    DrawIcon(a, self.xScroll, rowY, qty, false);
                    if (1 < item.quantity)
                    {
                        string cnt = item.quantity.ToString();
                        if (cnt == null)
                        {
                            cnt = "";
                        }
                        int fh = mFont.tahoma_7_yellow.GetFontHeight();
                        mFont.tahoma_7b_yellow.drawStringBorder(a, cnt, self.xScroll + 0x22, (self.ITEM_HEIGHT - 2 - fh) + rowY - 1, 1, mFont.tahoma_7b_dark);
                    }
                }
                i++;
            }
    } catch (Exception) {
    }
    paintScrollArrows(a);
}

// RVA: 0x1D0150 Offset: 0x1CED50 VA: 0x101D0150 Slot: 11
public override void chatTFUpdateKey() {
    Panel self = (Panel)(object)this;
    self.ITEM_HEIGHT = 0x1a;
    int count;
    if (self.currentTabIndex == self.stringArrayArray_lza.Length - 1 && GameCanvas.panel2 == null && self.typeShop != 2)
    {
        count = Char.GetChar().arrItemBag.Length + Char.GetChar().arrItemBody.Length;
    }
    else
    {
        count = Char.GetChar().arrItemShop[self.currentTabIndex].Length;
    }
    self.currentListLength = count;
    self.cmyLim = self.currentListLength * self.ITEM_HEIGHT - self.hScroll;
    if (self.cmyLim < 0)
    {
        self.cmyLim = 0;
    }
    int v = self.intArray_lxg[self.currentTabIndex];
    self.cmtoY = v;
    self.cmy = v;
    if (self.cmtoY < 0)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (self.cmyLim < self.cmy)
    {
        self.cmtoY = self.cmyLim;
        self.cmy = self.cmyLim;
    }
    self.selected = GameCanvas.isTouch ? -1 : 0;
}

// RVA: 0x1CC100 Offset: 0x1CAD00 VA: 0x101CC100
public void DrawTextBox(mGraphics a, string b, string c, int d, int e, int f) {
    mFont num1;
  num1 = mFont.tahoma_7_yellow;
  num1.drawString(a, b, d + 5, e, 0);
  num1 = mFont.tahoma_7_yellow;
  num1.drawString(a, c, f + d + -5, e, 1);
  return;
}

// RVA: 0x1C9A50 Offset: 0x1C8650 VA: 0x101C9A50 Slot: 28
public override void paintCombine(mGraphics a) {
    Panel self = (Panel)(object)this;
    a.SetGray(0xff0000);
    a.setClip(self.xScroll, self.yScroll, self.wScroll, self.hScroll);
    a.Translate(0, -self.cmy);
    Char mc = Char.GetMainChar();
    Item[] box = mc.arrItemBody;
    Skill[] skills = Char.GetMainChar().arrPetSkill;
    for (int i = 0; i < box.Length + skills.Length; i++)
    {
        int x20 = self.xScroll + 0x24;
        int boxCount = box.Length;
        int j = i - boxCount;
        int rowY = self.ITEM_HEIGHT * i + self.yScroll;
        int rowHm1 = self.ITEM_HEIGHT - 1;
        if (self.hScroll + self.yScroll < rowY - self.cmy || rowY - self.cmy < self.yScroll - self.ITEM_HEIGHT)
        {
            continue;
        }
        Item item;
        if (i < boxCount)
        {
            item = box[i];
        }
        else
        {
            item = null;
        }
        int color;
        if (i == self.selected)
        {
            color = 0xf9ff4a;
        }
        else
        {
            color = 0xe7dfd2;
            if (boxCount <= i)
            {
                color = 0xefece7;
            }
        }
        a.SetGray(color);
        a.DrawRect(x20, rowY, self.wScroll - 0x24, self.ITEM_HEIGHT - 1, 3);
        if (i < boxCount)
        {
            a.DrawImage(dl_kap, self.xScroll - 2, rowY - 2);
        }
        else
        {
            int color2 = 0x919600;
            if (i != self.selected)
            {
                color2 = 0xb49f84;
            }
            a.SetGray(color2);
            a.DrawRect(self.xScroll, rowY, 0x22, rowHm1, 3);
        }
        if (item == null)
        {
            if (boxCount <= i)
            {
                Skill skill = skills[j];
                if (skill.template == null)
                {
                    mFont.tahoma_7b_green2.drawString(a, skill.moreInfo, x20 + 5, rowY + 7, 0);
                    int icon = GameScr.efs[98].arrEfInfo[0].idImg;
                    SmallImage.PaintPart(a, icon, self.xScroll + 0x11, rowHm1 / 2 + rowY, 0, 3);
                }
                else
                {
                    mFont.tahoma_7b_blue.drawString(a, skill.template.name, x20 + 5, rowY + 2, 0);
                    string lvText = string.Concat(mResources.level, ": ", skill.point.ToString(), string.Empty);
                    mFont.tahoma_7_green2.drawString(a, lvText, x20 + 5, rowY + 0xd, 0);
                    int icon = skill.template.iconId;
                    SmallImage.PaintPart(a, icon, self.xScroll + 0x11, rowHm1 / 2 + rowY, 0, 3);
                }
            }
        }
        else
        {
            string text = "";
            int qty = 0;
            int exp = 0;
            if (item.itemOption != null)
            {
                for (int k = 0; k < item.itemOption.Length; k++)
                {
                    if (item.itemOption[k].optionTemplate.id == 0x48)
                    {
                        qty = item.itemOption[k].param;
                        text = string.Concat(" [+", qty.ToString(), "]");
                    }
                    if (item.itemOption[k].optionTemplate.id == 0x5d)
                    {
                        exp = item.itemOption[k].param;
                    }
                }
            }
            DrawIcon(a, self.xScroll, rowY, qty, true);
            if (0 < exp)
            {
                text = string.Concat(text, " [HSD ", exp.ToString(), "D]");
            }
            mFont font;
            string text2;
            bool flag;
            if (qty < 1)
            {
                font = mFont.tahoma_7b_green2;
                text2 = string.Concat(item.template.name, text);
                flag = false;
            }
            else
            {
                font = mFont.tahoma_7_green2;
                text2 = string.Concat(item.template.name, text);
                flag = true;
            }
            DrawStyledText(a, font, text2, flag, x20 + 5, rowY + 2, 0, qty);
            if (item.itemOption != null)
            {
                string text3 = "";
                if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                {
                    if (item.itemOption[0].optionTemplate.id != 0x66 && item.itemOption[0].optionTemplate.id != 0x6b)
                    {
                        text3 = string.Concat(text3, item.itemOption[0].getOptionString());
                    }
                }
                mFont font2 = mFont.tahoma_7_blue;
                if (item.compare < 0)
                {
                    if (item.template.type != 5)
                    {
                        font2 = mFont.tahoma_7_red;
                    }
                }
                int optCount = item.CountOptions();
                bool found = false;
                if (1 < item.itemOption.Length)
                {
                    int k = 1;
                    while (true)
                    {
                        if (item.itemOption.Length <= k)
                        {
                            break;
                        }
                        if (item.itemOption[k].optionTemplate.name.StartsWith("Set"))
                        {
                            break;
                        }
                        k++;
                    }
                    if (k < item.itemOption.Length)
                    {
                        text3 = string.Concat(text3, ", ", item.itemOption[k].getOptionString());
                        found = true;
                    }
                }
                if (optCount == 0 && !found)
                {
                    if (1 < item.itemOption.Length)
                    {
                        if (item.itemOption[1] != null)
                        {
                            int oid = item.itemOption[1].optionTemplate.id;
                            if (oid != 0x66 && oid != 0x6b && oid != 0x15 && oid != 0x56 && oid != 0x57)
                            {
                                text3 = string.Concat(text3, ", ", item.itemOption[1].getOptionString());
                            }
                        }
                    }
                }
                font2.drawString(a, text3, x20 + 5, rowY + 0xd, mFont.LEFT);
                if (0 < optCount)
                {
                    DrawImageRegion(a, self.xScroll + self.wScroll - 1, rowY, optCount);
                    mFont.tahoma_7_blue.drawString(a, item.getLockstring(), self.xScroll + self.wScroll - 2, rowY + 0xd, 1);
                }
            }
            SmallImage.PaintPart(a, (int)item.template.iconID, self.xScroll + 0x10, rowHm1 / 2 + rowY, 0, 3);
            DrawIcon(a, self.xScroll, rowY, qty, false);
            if (1 < item.quantity)
            {
                string cnt = item.quantity.ToString();
                if (cnt == null)
                {
                    cnt = "";
                }
                int fh = mFont.tahoma_7_yellow.GetFontHeight();
                mFont.tahoma_7b_yellow.drawStringBorder(a, cnt, self.xScroll + 0x22, rowY - 1 + (rowHm1 - fh), 1, mFont.tahoma_7b_dark);
            }
        }
    }
    petStatusRefreshPending = false;
    if (AutoPetModule.instance.flagShowPetInfo.value == false)
    {
        long now = mSystem.CurrentTimeMillis();
        if (now - lastPetRequestTime > 100)
        {
            lastPetRequestTime = now;
            ((Service)(object)Service.GetInstance()).transportNow();
        }
    }
    self.paintScrollArrows(a);
    DrawCharacter(a, Char.GetMainChar(), true);
    return;
}

// RVA: 0x1CAA00 Offset: 0x1C9600 VA: 0x101CAA00 Slot: 21
public override void paintOverlayHook(mGraphics a) {
    Panel self = (Panel)(object)this;
        a.SetGray(0xff0000);
        Char ch = Char.GetChar();
            Item[] bag = ch.arrItemBag;
            Item[] box = Char.GetChar().arrItemBody;
                self.currentListLength = box.Length + bag.Length;
                a.setClip(self.xScroll, self.yScroll, self.wScroll, self.hScroll);
                a.Translate(0, -self.cmy);
    try {
                int i = 0;
                while (true)
                {
                    if (self.currentListLength <= i)
                    {
                        break;
                    }
                    int boxCount = box.Length;
                    int x1c = self.xScroll + 0x24;
                    int rowY = self.ITEM_HEIGHT * i + self.yScroll;
                    if (rowY - self.cmy <= self.yScroll + self.hScroll && self.yScroll - self.ITEM_HEIGHT <= rowY - self.cmy)
                    {
                        Item item;
                        if (i < boxCount)
                        {
                            item = box[i];
                        }
                        else
                        {
                            item = bag[i - boxCount];
                        }
                        int color;
                        if (i == self.selected)
                        {
                            color = 0xf9ff4a;
                        }
                        else
                        {
                            color = 0xefece7;
                            if (i < boxCount)
                            {
                                color = 0xe7dfd2;
                            }
                        }
                        a.SetGray(color);
                        a.DrawRect(self.xScroll + 0x24, rowY, self.wScroll - 0x24, self.ITEM_HEIGHT - 2, 3);
                        if (item != null && item.isSelect)
                        {
                            Panel scr = (Panel)(object)GameCanvas.panel;
                            if (scr.type == 0xc)
                            {
                                a.SetColor(new Color(1f, 0f, 0f, 1f));
                                a.DrawRect(self.xScroll - 1, rowY - 1, 0x24, self.ITEM_HEIGHT, 3);
                            }
                        }
                        Image iconImg;
                        if (i < boxCount)
                        {
                            iconImg = dl_kap;
                        }
                        else
                        {
                            iconImg = dl_kao;
                        }
                        a.DrawImage(iconImg, self.xScroll - 2, rowY - 2);
                        if (item != null)
                        {
                            string text = "";
                            int qty = 0;
                            int exp = 0;
                            if (item.itemOption != null)
                            {
                                for (int k = 0; k < item.itemOption.Length; k++)
                                {
                                    if (item.itemOption[k].optionTemplate.id == 0x48)
                                    {
                                        qty = item.itemOption[k].param;
                                        text = string.Concat(" [+", qty.ToString(), "]");
                                    }
                                    if (item.itemOption[k].optionTemplate.id == 0x5d)
                                    {
                                        exp = item.itemOption[k].param;
                                    }
                                }
                            }
                            DrawIcon(a, self.xScroll, rowY, qty, true);
                            if (0 < exp)
                            {
                                text = string.Concat(text, " [HSD ", exp.ToString(), "D]");
                            }
                            if (item.isTypeBody())
                            {
                                string acc = string.Empty;
                                var sets = ((AutoItemModule)(object)AutoItemModule.instance).itemNameSets;
                                for (int s = 0; s < sets.Length; s++)
                                {
                                    if (sets[s].Contains(item.getUpgradestring()))
                                    {
                                        acc = string.Concat(acc, "-", (s + 1).ToString());
                                    }
                                }
                                if (!string.IsNullOrEmpty(acc))
                                {
                                    text = string.Concat(text, " [S ", acc.Substring(1), "]");
                                }
                            }
                            mFont font;
                            string text2;
                            bool flag;
                            if (qty < 1)
                            {
                                font = mFont.tahoma_7b_green2;
                                text2 = string.Concat(item.template.name, text);
                                flag = false;
                            }
                            else
                            {
                                font = mFont.tahoma_7_green2;
                                text2 = string.Concat(item.template.name, text);
                                flag = true;
                            }
                            DrawStyledText(a, font, text2, flag, x1c + 5, rowY + 2, 0, qty);
                            if (item.itemOption != null)
                            {
                                string text3 = "";
                                if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                                {
                                    if (item.itemOption[0].optionTemplate.id != 0x66 && item.itemOption[0].optionTemplate.id != 0x6b)
                                    {
                                        text3 = string.Concat(text3, item.itemOption[0].getOptionString());
                                    }
                                }
                                mFont font2 = mFont.tahoma_7_blue;
                                if (item.compare < 0)
                                {
                                    if (item.template.type != 5)
                                    {
                                        font2 = mFont.tahoma_7_red;
                                    }
                                }
                                int optCount = item.CountOptions();
                                bool found = false;
                                if (1 < item.itemOption.Length)
                                {
                                    int k = 1;
                                    while (true)
                                    {
                                        if (item.itemOption.Length <= k)
                                        {
                                            break;
                                        }
                                        if (item.itemOption[k].optionTemplate.name.StartsWith("Set"))
                                        {
                                            break;
                                        }
                                        k++;
                                    }
                                    if (k < item.itemOption.Length)
                                    {
                                        text3 = string.Concat(text3, ", ", item.itemOption[k].getOptionString());
                                        found = true;
                                    }
                                }
                                if (optCount == 0 && !found)
                                {
                                    if (1 < item.itemOption.Length)
                                    {
                                        if (item.itemOption[1] != null)
                                        {
                                            int oid = item.itemOption[1].optionTemplate.id;
                                            if (oid != 0x66 && oid != 0x6b && oid != 0x15 && oid != 0x56 && oid != 0x57)
                                            {
                                                text3 = string.Concat(text3, ", ", item.itemOption[1].getOptionString());
                                            }
                                        }
                                    }
                                }
                                if (text3 == string.Empty)
                                {
                                    text3 = item.template.description;
                                }
                                font2.drawString(a, text3, x1c + 5, rowY + 0xd, mFont.LEFT);
                                if (0 < optCount)
                                {
                                    DrawImageRegion(a, self.xScroll + self.wScroll - 1, rowY, optCount);
                                    mFont.tahoma_7_blue.drawString(a, item.getLockstring(), self.xScroll + self.wScroll - 2, rowY + 0xd, 1);
                                }
                            }
                            SmallImage.PaintPart(a, (int)item.template.iconID, self.xScroll + 0x11, (self.ITEM_HEIGHT - 2) / 2 + rowY, 0, 3);
                            DrawIcon(a, self.xScroll, rowY, qty, false);
                            if (1 < item.quantity)
                            {
                                string cnt = item.quantity.ToString();
                                if (cnt == null)
                                {
                                    cnt = "";
                                }
                                int fh = mFont.tahoma_7_yellow.GetFontHeight();
                                mFont.tahoma_7b_yellow.drawStringBorder(a, cnt, self.xScroll + 0x22, (self.ITEM_HEIGHT - 2 - fh) + rowY - 1, 1, mFont.tahoma_7b_dark);
                            }
                        }
                        else if (boxCount <= i)
                        {
                            int num = (i - boxCount) + 1;
                            mFont.tahoma_7_red.drawString(a, num.ToString(), self.xScroll + 0x12, rowY + 7, 2);
                        }
                    }
                    i++;
                }
    } catch (Exception) {
    }
    self.paintScrollArrows(a);
    DrawCharacter(a, Char.GetChar(), false);
}

// RVA: 0x1DB570 Offset: 0x1DA170 VA: 0x101DB570
public MyVector BuildCommandList() {
    Panel self = (Panel)(object)this;
    if (self.selected == -1)
    {
        return null;
    }
    self.currItem = null;
    MyVector vec = new MyVector();
    if (self.selected < Char.GetChar().arrItemBody.Length)
    {
        Item item = Char.GetChar().arrItemBody[self.selected];
        if (item != null)
        {
            self.currItem = item;
            vec.Add(new Command(mResources.GETOUT, (ICommandHandler)(object)this, 0x7d2, item));
        }
    }
    else
    {
        int idx = self.selected - Char.GetChar().arrItemBody.Length;
        Item item = Char.GetChar().arrItemBag[idx];
        if (item != null)
        {
            self.currItem = item;
            Panel scr = (Panel)(object)GameCanvas.panel;
            if (scr.type == 0xc)
            {
                vec.Add(new Command(mResources.use_for_combine, (ICommandHandler)(object)this, 6000, item));
            }
            else if (scr.type == 0xd)
            {
                vec.Add(new Command(mResources.use_for_trade, (ICommandHandler)(object)this, 7000, item));
            }
            else if (item.isTypeBody())
            {
                vec.Add(new Command(mResources.USE, (ICommandHandler)(object)this, 2000, item));
                if (Char.GetChar().flagDefaultRx)
                {
                    vec.Add(new Command(mResources.MOVEFORPET, (ICommandHandler)(object)this, 0x7d5, item));
                }
            }
            else
            {
                vec.Add(new Command(mResources.USE, (ICommandHandler)(object)this, 0x7d1, item));
            }
        }
    }
    if (self.currItem == null)
    {
        self.cp = null;
        return vec;
    }
    Char.GetChar().setPartIds(self.currItem.headTemp, self.currItem.bodyTemp, self.currItem.legTemp, self.currItem.bagTemp);
    Panel scr2 = (Panel)(object)GameCanvas.panel;
    if (scr2.type != 0xc && scr2.type != 0xd)
    {
        if (self.position == 0)
        {
            vec.Add(new Command(mResources.MOVEOUT, (ICommandHandler)(object)this, 0x7d3, self.currItem));
        }
        if (self.position == 1)
        {
            vec.Add(new Command(mResources.SALE, (ICommandHandler)(object)this, 0xbba, self.currItem));
        }
    }
    return vec;
}

// RVA: 0x1C71C0 Offset: 0x1C5DC0 VA: 0x101C71C0 Slot: 41
public override void HandleClan(Clan a) {
    try {
    Panel self = (Panel)(object)this;
    string text = "|0|";
    text = string.Concat(text, a.name);
    text = string.Concat(text, "\n|0|(ClanID: ", a.ID.ToString(), ")");
    mFont font = mFont.tahoma_7_green;
    string[] lines = font.WrapText(a.slogan, self.wScroll - 0x3c);
    for (int i = 0; i < lines.Length; i++)
    {
        text = string.Concat(text, "\n|2|", lines[i]);
    }
    text = string.Concat(text, "\n--");
    string[] arr = new string[5];
    arr[0] = text;
    arr[1] = "\n|7|";
    arr[2] = mResources.clan_leader;
    arr[3] = ": ";
    arr[4] = a.text_gcv;
    text = string.Concat(arr);
    text = string.Concat(text, "\n|7|(CharID: ", a.leaderID.ToString(), ")");
    string[] arr2 = new string[5];
    arr2[0] = text;
    arr2[1] = "\n|1|";
    arr2[2] = mResources.power_point;
    arr2[3] = ": ";
    arr2[4] = a.powerPoint;
    text = string.Concat(arr2);
    string[] arr3 = new string[7];
    arr3[0] = text;
    arr3[1] = "\n|4|";
    arr3[2] = mResources.member;
    arr3[3] = ": ";
    arr3[4] = a.currMember.ToString();
    arr3[5] = "/";
    arr3[6] = a.maxMember.ToString();
    text = string.Concat(arr3);
    string[] arr4 = new string[5];
    arr4[0] = text;
    arr4[1] = "\n|4|";
    arr4[2] = mResources.level;
    arr4[3] = ": ";
    arr4[4] = a.level.ToString();
    text = string.Concat(arr4);
    string[] arr5 = new string[5];
    arr5[0] = text;
    arr5[1] = "\n|4|";
    arr5[2] = mResources.clan_birthday;
    arr5[3] = ": ";
    arr5[4] = NinjaUtil.getDate(a.date);
    text = string.Concat(arr5);
    self.cp = new ChatPopup();
    self.SetNamedEntity(self.cp, text);
    ItemImageTemplate tpl = ItemImageTemplate.GetById((short)a.imgID);
    self.idIcon = tpl.shortArray_gda[0];
    self.currItem = null;
    return;
    } catch (Exception e) {
    mSystem.println("Throw  exception " + e.StackTrace);
    }
}

// RVA: 0x1D0320 Offset: 0x1CEF20 VA: 0x101D0320 Slot: 12
public override void updateKey() {
    Panel self = (Panel)(object)this;
    self.ITEM_HEIGHT = 0x1c;
    self.currentListLength = Char.GetChar().arrItemShop[4].Length;
    self.cmyLim = self.ITEM_HEIGHT * self.currentListLength - self.hScroll;
    if (self.cmyLim < 0)
    {
        self.cmyLim = 0;
    }
    int v = self.intArray_lxg[self.currentTabIndex];
    self.cmtoY = v;
    self.cmy = v;
    if (self.cmtoY < 0)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (self.cmyLim < self.cmy)
    {
        self.cmtoY = self.cmyLim;
        self.cmy = self.cmyLim;
    }
    self.selected = GameCanvas.isTouch ? -1 : 0;
}

// RVA: 0x1C6670 Offset: 0x1C5270 VA: 0x101C6670
public MainGameScreen() {
}

// RVA: 0x1CC2D0 Offset: 0x1CAED0 VA: 0x101CC2D0 Slot: 8
public override void panelActionHook() {
    Panel self = (Panel)(object)this;
    Res.Log("fire inventory");
    if (self.selected == -1)
    {
        return;
    }
    self.currItem = null;
    MyVector vec = new MyVector();
    if (self.selected < Char.GetChar().arrItemBody.Length)
    {
        Item item = Char.GetChar().arrItemBody[self.selected];
        if (item != null)
        {
            self.currItem = item;
            vec.Add(new Command(mResources.GETOUT, (ICommandHandler)(object)this, 0x7d2, self.currItem));
            vec.Add(new Command("Chức Năng", (AutoItemModule)(object)AutoItemModule.instance, 0xf, this));
        }
    }
    else
    {
        Item[] bag = Char.GetChar().arrItemBag;
        int idx = self.selected - Char.GetChar().arrItemBody.Length;
        Item item = bag[idx];
        if (item != null)
        {
            self.currItem = item;
            Panel scr = (Panel)(object)GameCanvas.panel;
            if (scr.type == 0xc)
            {
                vec.Add(new Command(mResources.use_for_combine, (ICommandHandler)(object)this, 6000, self.currItem));
                string nm = scr.serverMessage;
                if (nm.Contains("trở thành trang bị pha lê"))
                {
                    var set = ((AutoController)(object)AutoController.instance).stringSet_jqq;
                    if (!set.Contains(self.currItem.GetFullName()))
                    {
                        vec.Add(new Command("Thêm Vào Danh Sách Auto", (AutoController)(object)AutoController.instance, 0xd, self.currItem));
                    }
                    else
                    {
                        vec.Add(new Command("Xóa Khỏi Danh Sách Auto", (AutoController)(object)AutoController.instance, 0xe, self.currItem));
                    }
                }
            }
            else if (scr.type == 0xd)
            {
                vec.Add(new Command(mResources.use_for_trade, (ICommandHandler)(object)this, 7000, self.currItem));
            }
            else
            {
                if (item.isTypeBody())
                {
                    vec.Add(new Command(mResources.USE, (ICommandHandler)(object)this, 2000, self.currItem));
                    if (Char.GetChar().flagDefaultRx)
                    {
                        vec.Add(new Command(mResources.MOVEFORPET, (ICommandHandler)(object)this, 0x7d5, self.currItem));
                    }
                    vec.Add(new Command("Chức Năng", (AutoItemModule)(object)AutoItemModule.instance, 0xf, this));
                }
                else
                {
                    vec.Add(new Command(mResources.USE, (ICommandHandler)(object)this, 0x7d1, self.currItem));
                    vec.Add(new Command("Chức Năng", (AutoItemModule)(object)AutoItemModule.instance, 0xf, this));
                    if (self.currItem.template.id != 0x1c9)
                    {
                        if (((AutoItemModule)(object)AutoItemModule.instance).IsItemEnabled((int)self.currItem.template.id))
                        {
                            vec.Add(new Command("Ngừng Auto", (AutoItemModule)(object)AutoItemModule.instance, 2, self.currItem));
                        }
                    }
                }
            }
        }
    }
    if (self.currItem == null)
    {
        self.cp = null;
        return;
    }
    Char chr = Char.GetChar();
    Item cur = self.currItem;
    chr.setPartIds(cur.headTemp, cur.bodyTemp, cur.legTemp, cur.bagTemp);
    Panel scr2 = (Panel)(object)GameCanvas.panel;
    if (scr2.type != 0xc)
    {
        if (scr2.type != 0xd)
        {
            if (self.position == 0)
            {
                vec.Add(new Command(mResources.MOVEOUT, (ICommandHandler)(object)this, 0x7d3, self.currItem));
            }
            if (self.position == 1)
            {
                vec.Add(new Command(mResources.SALE, (ICommandHandler)(object)this, 0xbba, self.currItem));
                if (self.currItem.template.id == 0x1c9)
                {
                    vec.Add(new Command("Bán Nhanh", (AutoController)(object)AutoController.instance, 3, self.currItem));
                }
            }
        }
    }
    GameCanvas.menu.startAt(vec, self.X, ((self.selected + 1) * self.ITEM_HEIGHT - self.cmy) + self.yScroll);
    self.SetCurrentItem(self.currItem);
    return;
}

// RVA: 0x1D6FC0 Offset: 0x1D5BC0 VA: 0x101D6FC0 Slot: 10
public override void show() {
    Panel self = (Panel)(object)this;
    if (GameCanvas.isTouch == false)
    {
        self.cmdClose.x = GameCanvas.w - 0x13;
        self.cmdClose.y = GameCanvas.h - 0x13;
    }
    else
    {
        self.cmdClose.x = Panel.WIDTH_PANEL + 3;
        self.cmdClose.y = 3;
    }
    self.cmdClose.isPlaySoundButton = false;
    ChatPopup.currChatPopup = null;
    TopNotifyBanner.Stop();
    self.timeShow = 0x14;
    self.isShow = true;
    self.isClose = false;
    SoundMn.GetInstance().eatPeans();
    if (self.IsBusy())
    {
        Char.GetChar().bagSort();
    }
}

// RVA: 0x1D4690 Offset: 0x1D3290 VA: 0x101D4690 Slot: 14
public override void paintGiaoDich(mGraphics a, bool b) {
    Panel self = (Panel)(object)this;
    a.SetGray(0xff0000);
    a.setClip(self.xScroll, self.yScroll, self.wScroll, self.hScroll);
    a.Translate(0, -self.cmy);
    MyVector vec = b ? self.vMyGD : self.vFriendGD;
    for (int i = 0; i < self.currentListLength; i++)
    {
        int x1c = self.xScroll + 0x24;
        int rowY = self.ITEM_HEIGHT * i + self.yScroll;
        if (rowY - self.cmy <= self.hScroll + self.yScroll && self.yScroll - self.ITEM_HEIGHT <= rowY - self.cmy)
        {
            if (i == self.currentListLength - 1)
            {
                if (b)
                {
                    a.SetGray(0xe7dfd2);
                    a.FillRect(self.xScroll, rowY, self.wScroll, self.ITEM_HEIGHT - 2);
                    if (self.isLock && self.isFriendLock)
                    {
                        a.SetGray(0xe7dfd2);
                        a.FillRect(self.xScroll, rowY, self.wScroll, self.ITEM_HEIGHT - 2);
                        Image img = i == self.selected ? GameScr.dl_hvo : GameScr.dl_hvn;
                        a.DrawImageCentered(img, self.xScroll + self.wScroll - 5, rowY + 2, GraphicsAnchors.anchorTopRight);
                        mFont font1 = i == self.selected ? mFont.tahoma_7b_green2 : mFont.tahoma_7b_dark;
                        font1.drawString(a, mResources.done, self.xScroll + self.wScroll - 0x16, rowY + 7, 2);
                        int hh = self.ITEM_HEIGHT - 2;
                        if (hh < 0)
                        {
                            hh = self.ITEM_HEIGHT - 1;
                        }
                        mFont.tahoma_7_grey.drawString(a, string.Concat(mResources.opponent, mResources.locked_trade), self.xScroll + 5, rowY - 4 + (hh >> 1), mFont.LEFT);
                    }
                    else
                    {
                        string suffix = mResources.not_lock_trade;
                        if (self.isLock == false && self.isFriendLock)
                        {
                            suffix = mResources.locked_trade;
                        }
                        int hh = self.ITEM_HEIGHT - 2;
                        if (hh < 0)
                        {
                            hh = self.ITEM_HEIGHT - 1;
                        }
                        mFont.tahoma_7_grey.drawString(a, string.Concat(mResources.opponent, suffix), self.wScroll / 2 + self.xScroll, rowY - 4 + (hh >> 1), mFont.CENTER);
                    }
                }
            }
            else if (i == self.currentListLength - 2)
            {
                if (b == false)
                {
                    string t = mResources.not_lock_trade_upper;
                    if (self.isFriendLock)
                    {
                        t = mResources.locked_trade_upper;
                    }
                    int hh = self.ITEM_HEIGHT - 2;
                    if (hh < 0)
                    {
                        hh = self.ITEM_HEIGHT - 1;
                    }
                    mFont.tahoma_7b_dark.drawString(a, t, self.wScroll / 2 + self.xScroll, rowY - 4 + (hh >> 1), mFont.CENTER);
                }
                else
                {
                    a.SetGray(0xe7dfd2);
                    a.FillRect(self.xScroll, rowY, self.wScroll, self.ITEM_HEIGHT - 2);
                    if (self.isAccept == false)
                    {
                        Image img = i == self.selected ? GameScr.dl_hvo : GameScr.dl_hvn;
                        a.DrawImageCentered(img, self.xScroll + self.wScroll - 5, rowY + 2, GraphicsAnchors.anchorTopRight);
                        mFont font1 = i == self.selected ? mFont.tahoma_7b_green2 : mFont.tahoma_7b_dark;
                        if (self.isLock)
                        {
                            font1.drawString(a, mResources.CANCEL, self.xScroll + self.wScroll - 0x16, rowY + 7, 2);
                            int hh = self.ITEM_HEIGHT - 2;
                            if (hh < 0)
                            {
                                hh = self.ITEM_HEIGHT - 1;
                            }
                            mFont.tahoma_7_grey.drawString(a, string.Concat(mResources.you, mResources.locked_trade), self.xScroll + 5, rowY - 4 + (hh >> 1), mFont.LEFT);
                        }
                        else
                        {
                            font1.drawString(a, mResources.mlock, self.xScroll + self.wScroll - 0x16, rowY + 7, 2);
                            int hh = self.ITEM_HEIGHT - 2;
                            if (hh < 0)
                            {
                                hh = self.ITEM_HEIGHT - 1;
                            }
                            mFont.tahoma_7_grey.drawString(a, string.Concat(mResources.you, mResources.not_lock_trade), self.xScroll + 5, rowY - 4 + (hh >> 1), mFont.LEFT);
                        }
                    }
                }
            }
            else if (i == self.currentListLength - 3)
            {
                int color1 = 0xe7dfd2;
                if (self.isLock)
                {
                    color1 = 0xd1c9bb;
                }
                else if (i == self.selected)
                {
                    color1 = 0xf9ff4a;
                }
                a.SetGray(color1);
                a.FillRect(self.xScroll + 0x24, rowY, self.wScroll - 0x24, self.ITEM_HEIGHT - 2);
                int color2 = 0x987b55;
                if (self.isLock)
                {
                    color2 = 0xd1c9bb;
                }
                else if (i == self.selected)
                {
                    color2 = 0x6f6455;
                }
                a.SetGray(color2);
                a.FillRect(self.xScroll, rowY, 0x22, self.ITEM_HEIGHT - 2);
                a.DrawImageSimple(Panel.imgXu, self.xScroll + 0x11, (self.ITEM_HEIGHT - 2) / 2 + rowY, 3);
                int val = b ? self.moneyGD : self.friendMoneyGD;
                string t = string.Concat(NinjaUtil.getDate2((long)val), " ", mResources.XU);
                mFont.tahoma_7_green2.drawString(a, t, x1c + 5, rowY + 0xd, 0);
                mFont.tahoma_7_green.drawString(a, mResources.money_trade, x1c + 5, rowY, 0);
            }
            else
            {
                if (vec.Size() == 0)
                {
                    return;
                }
                int color = 0xe7dfd2;
                if (self.isLock)
                {
                    color = 0xd1c9bb;
                }
                else if (i == self.selected)
                {
                    color = 0xf9ff4a;
                }
                a.SetGray(color);
                a.DrawRect(self.xScroll + 0x24, rowY, self.wScroll - 0x24, self.ITEM_HEIGHT - 2, 3);
                a.DrawImage(dl_kap, self.xScroll - 2, rowY - 2);
                if (self.isLock)
                {
                    a.SetGray(0xd1c9bb);
                    a.DrawRect(self.xScroll, rowY, 0x22, self.ITEM_HEIGHT - 2, 3);
                }
                Item item = (Item)vec.Get(i);
                if (item != null)
                {
                    string text = "";
                    int qty = 0;
                    if (item.itemOption != null)
                    {
                        for (int k = 0; k < item.itemOption.Length; k++)
                        {
                            if (item.itemOption[k].optionTemplate.id == 0x48)
                            {
                                qty = item.itemOption[k].param;
                                text = string.Concat(" [+", qty.ToString(), "]");
                            }
                        }
                    }
                    DrawIcon(a, self.xScroll, rowY, qty, true);
                    mFont font;
                    bool flag;
                    if (qty < 1)
                    {
                        font = mFont.tahoma_7b_green2;
                        flag = false;
                    }
                    else
                    {
                        font = mFont.tahoma_7_green2;
                        flag = true;
                    }
                    DrawStyledText(a, font, string.Concat(item.template.name, text), flag, x1c + 5, rowY + 2, 0, qty);
                    if (item.itemOption != null)
                    {
                        string text3 = "";
                        if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                        {
                            text3 = string.Concat(text3, item.itemOption[0].getOptionString());
                        }
                        mFont font2 = mFont.tahoma_7_blue;
                        if (item.compare < 0)
                        {
                            if (item.template.type != 5)
                            {
                                font2 = mFont.tahoma_7_red;
                            }
                        }
                        int optCount = item.CountOptions();
                        bool found = false;
                        if (1 < item.itemOption.Length)
                        {
                            int k = 1;
                            while (true)
                            {
                                if (item.itemOption.Length <= k)
                                {
                                    break;
                                }
                                if (item.itemOption[k].optionTemplate.name.StartsWith("Set"))
                                {
                                    break;
                                }
                                k++;
                            }
                            if (k < item.itemOption.Length)
                            {
                                text3 = string.Concat(text3, ", ", item.itemOption[k].getOptionString());
                                found = true;
                            }
                        }
                        if (optCount == 0 && !found)
                        {
                            if (1 < item.itemOption.Length)
                            {
                                if (item.itemOption[1] != null)
                                {
                                    int oid = item.itemOption[1].optionTemplate.id;
                                    if (oid != 0x66 && oid != 0x6b && oid != 0x15 && oid != 0x56 && oid != 0x57)
                                    {
                                        text3 = string.Concat(text3, ", ", item.itemOption[1].getOptionString());
                                    }
                                }
                            }
                        }
                        if (text3 == string.Empty)
                        {
                            text3 = item.template.description;
                        }
                        font2.drawString(a, text3, x1c + 5, rowY + 0xd, mFont.LEFT);
                        if (0 < optCount)
                        {
                            DrawImageRegion(a, self.xScroll + self.wScroll - 1, rowY, optCount);
                            mFont.tahoma_7_blue.drawString(a, item.getLockstring(), self.xScroll + self.wScroll - 2, rowY + 0xd, 1);
                        }
                    }
                    SmallImage.PaintPart(a, (int)item.template.iconID, self.xScroll + 0x11, (self.ITEM_HEIGHT - 2) / 2 + rowY, 0, 3);
                    DrawIcon(a, self.xScroll, rowY, qty, false);
                    if (1 < item.quantity)
                    {
                        string cnt = item.quantity.ToString();
                        if (cnt == null)
                        {
                            cnt = "";
                        }
                        int fh = mFont.tahoma_7_yellow.GetFontHeight();
                        mFont.tahoma_7b_yellow.drawStringBorder(a, cnt, self.xScroll + 0x22, rowY - 1 + (self.ITEM_HEIGHT - 2 - fh), 1, mFont.tahoma_7b_dark);
                    }
                }
            }
        }
    }
    self.paintScrollArrows(a);
}

// RVA: 0x1D7CA0 Offset: 0x1D68A0 VA: 0x101D7CA0 Slot: 23
public override void doFireAccountMenu() {
    Panel self = (Panel)(object)this;
    if (self.selected < 0)
    {
        return;
    }
    if (SoundMn.IsDelAcc && self.selected == Panel.stringArray_lzi.Length - 1)
    {
        ((Service)(object)Service.GetInstance()).requestPean();
        return;
    }
    if (Char.GetChar().flagDefaultRx)
    {
        switch (self.selected)
        {
            case 0:
                self.closePanel();
                self.doFireOption();
                return;
            case 1:
                ((Service)(object)Service.GetInstance()).requestMapSelect(0x36);
                return;
            case 2:
                self.chagenSlogan();
                return;
            case 3:
                petStatusRefreshPending = true;
                self.updateKeyPetStatus();
                return;
            case 4:
                ((Service)(object)Service.GetInstance()).sendFlag(0, -1);
                TopNotifyBanner.Start();
                return;
            case 5:
                autoChangeMapPending = true;
                ((Service)(object)Service.GetInstance()).requestChangeMap();
                return;
            case 6:
                GameCanvas.CloseMenu();
                if (Char.GetChar().GetGold() < 5)
                {
                    GameCanvas.ShowInfo(mResources.not_enough_luong_world_channel);
                    return;
                }
                if (self.chatTField == null)
                {
                    self.chatTField = new ChatTextField();
                    self.chatTField.tfChat.y = GameCanvas.h - ChatTextField.Instance().tfChat.height - 0x23;
                    self.chatTField.updateKey();
                    self.chatTField.parentScreen = (ITextListener)(object)GameCanvas.panel;
                }
                self.chatTField.strChat = mResources.world_channel_5_luong;
                self.chatTField.tfChat.hintText = mResources.CHAT;
                self.chatTField.to = string.Empty;
                self.chatTField.isShow = true;
                self.chatTField.tfChat.isFocused = true;
                self.chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
                if (Main.isPC)
                {
                    return;
                }
                self.chatTField.startChat2((ITextListener)(object)this, string.Empty);
                return;
            case 7:
                self.updateKeyPetSkill();
                return;
            case 8:
                self.initOptionPanel();
                return;
            case 9:
                GameCanvas.loginScr.OpenAccountManager();
                return;
            case 10:
                if (GameCanvas.loginScr.isLogin2 == false)
                {
                    return;
                }
                SoundMn.GetInstance().backToLogin();
                return;
            default:
                return;
        }
    }
    else
    {
        switch (self.selected)
        {
            case 0:
                self.closePanel();
                self.doFireOption();
                return;
            case 1:
                ((Service)(object)Service.GetInstance()).requestMapSelect(0x36);
                return;
            case 2:
                self.chagenSlogan();
                return;
            case 3:
                ((Service)(object)Service.GetInstance()).sendFlag(0, -1);
                TopNotifyBanner.Start();
                return;
            case 4:
                autoChangeMapPending = true;
                ((Service)(object)Service.GetInstance()).requestChangeMap();
                return;
            case 5:
                GameCanvas.CloseMenu();
                if (Char.GetChar().GetGold() < 5)
                {
                    GameCanvas.ShowInfo(mResources.not_enough_luong_world_channel);
                    return;
                }
                if (self.chatTField == null)
                {
                    self.chatTField = new ChatTextField();
                    self.chatTField.tfChat.y = GameCanvas.h - ChatTextField.Instance().tfChat.height - 0x23;
                    self.chatTField.updateKey();
                    self.chatTField.parentScreen = (ITextListener)(object)GameCanvas.panel;
                }
                self.chatTField.strChat = mResources.world_channel_5_luong;
                self.chatTField.tfChat.hintText = mResources.CHAT;
                self.chatTField.to = string.Empty;
                self.chatTField.isShow = true;
                self.chatTField.tfChat.isFocused = true;
                self.chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
                if (Main.isPC)
                {
                    return;
                }
                self.chatTField.startChat2((ITextListener)(object)this, string.Empty);
                return;
            case 6:
                self.updateKeyPetSkill();
                return;
            case 7:
                self.initOptionPanel();
                return;
            case 8:
                GameCanvas.loginScr.OpenAccountManager();
                return;
            case 9:
                if (GameCanvas.loginScr.isLogin2 == false)
                {
                    return;
                }
                SoundMn.GetInstance().backToLogin();
                return;
            default:
                return;
        }
    }
}

// RVA: 0x1C7A60 Offset: 0x1C6660 VA: 0x101C7A60 Slot: 19
public override void addMessageDetail(Member a) {
    Panel self = (Panel)(object)this;
    string text = "|0|1|";
    text = string.Concat(text, a.name);
    text = string.Concat(text, "\n|0|1|(CharID: ", a.ID.ToString(), ")");
    string s2 = "\n|2|1|";
    if (a.role == 0)
    {
        s2 = "\n|7|1|";
    }
    if (a.role == 1)
    {
        s2 = "\n|1|1|";
    }
    if (a.role == 2)
    {
        s2 = "\n|0|1|";
    }
    string rankName = Member.getRole((int)a.role);
    text = string.Concat(text, s2, rankName);
    string[] arr = new string[5];
    arr[0] = text;
    arr[1] = "\n|2|1|";
    arr[2] = mResources.power;
    arr[3] = ": ";
    arr[4] = a.powerPoint;
    text = string.Concat(arr);
    text = string.Concat(text, "\n--");
    string[] arr2 = new string[5];
    arr2[0] = text;
    arr2[1] = "\n|5|";
    arr2[2] = mResources.clan_capsuledonate;
    arr2[3] = ": ";
    arr2[4] = a.clanPoint.ToString();
    text = string.Concat(arr2);
    string[] arr3 = new string[5];
    arr3[0] = text;
    arr3[1] = "\n|5|";
    arr3[2] = mResources.clan_capsuleself;
    arr3[3] = ": ";
    arr3[4] = a.curClanPoint.ToString();
    text = string.Concat(arr3);
    string[] arr4 = new string[6];
    arr4[0] = text;
    arr4[1] = "\n|4|";
    arr4[2] = mResources.give_pea;
    arr4[3] = ": ";
    arr4[4] = a.donate.ToString();
    arr4[5] = mResources.time;
    text = string.Concat(arr4);
    string[] arr5 = new string[6];
    arr5[0] = text;
    arr5[1] = "\n|4|";
    arr5[2] = mResources.receive_pea;
    arr5[3] = ": ";
    arr5[4] = a.receive_donate.ToString();
    arr5[5] = mResources.time;
    text = string.Concat(arr5);
    string[] arr6 = new string[5];
    arr6[0] = text;
    arr6[1] = "\n|6|";
    arr6[2] = mResources.join_date;
    arr6[3] = ": ";
    arr6[4] = a.joinTime;
    text = string.Concat(arr6);
    self.cp = new ChatPopup();
    self.SetNamedEntity(self.cp, text);
    self.intArray_mcc = new int[] { a.head, a.leg, a.body };
    self.currItem = null;
    self.charInfo = null;
    return;
}

// RVA: 0x1D1780 Offset: 0x1D0380 VA: 0x101D1780 Slot: 34
public override void doFirePotential() {
    Panel self = (Panel)(object)this;
    ICommandHandler handler = (ICommandHandler)(object)this;
    if (self.selected < 0)
    {
        return;
    }
    if (Char.GetChar().status == 0xE)
    {
        GameCanvas.ShowInfo(mResources.can_not_do_when_die);
        return;
    }
    if (self.selected >= 6)
    {
        SkillTemplate template = Char.GetChar().nClass.skillTemplates[self.selected - 6];
        Skill skill = Char.GetChar().GetSkillByTemplate(template);
        MyVector vec = new MyVector(string.Empty);
        Skill userSkill = null;
        if (skill == null)
        {
            userSkill = template.skills[0];
            vec.Add(new Command(mResources.learn, handler, 0x232C, (object)userSkill));
        }
        else if (skill.point == template.maxPoint)
        {
            vec.Add(new Command(mResources.make_shortcut, handler, 0x232B, (object)skill.template));
            vec.Add(new Command(mResources.CLOSE, 2));
        }
        else
        {
            userSkill = template.skills[skill.point];
            vec.Add(new Command(mResources.UPGRADE, handler, 0x232A, (object)userSkill));
            vec.Add(new Command(mResources.make_shortcut, handler, 0x232B, (object)skill.template));
        }
        GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
        self.SetSkillPair(template, skill, userSkill);
        return;
    }
    long gold = Char.GetChar().expPercent;
    int statA = Char.GetChar().statPoint2;
    int statB = Char.GetChar().statPoint3;
    int statC = Char.GetChar().statPoint1;
    int statD = Char.GetChar().statPoint4;
    Char.GetChar();
    string infoText = null;
    string confirmText = null;
    if (self.selected == 0)
    {
        if (gold < (long)(Char.GetChar().statPoint2 + 1000))
        {
            string msg = string.Concat(mResources.not_enough_potential_point1, Char.GetChar().expPercent.ToString(), mResources.not_enough_potential_point2, (Char.GetChar().statPoint2 + 1000).ToString());
            GameCanvas.startOKDlg(msg, false);
            return;
        }
        if ((long)statA < gold)
        {
            int t = (statA + 1090) * 20 / 2;
            if (gold < (long)t)
            {
                string[] parts = new string[5];
                parts[0] = mResources.use_potential_point_for1;
                parts[1] = (statA + 1000).ToString();
                parts[2] = mResources.use_potential_point_for2;
                parts[3] = Char.GetChar().hpFrom1000TiemNang.ToString();
                parts[4] = mResources.for_HP;
                confirmText = string.Concat(parts);
                goto ShowConfirmTail;
            }
        }
        int tA = (statA + 1090) * 20 / 2;
        int tB = (statA + 1990) * 200 / 2;
        // Binary: middle range (tA<=gold<tB) shows 2 caps, top range (gold>=tB) shows 3.
        // Middle block @0x101D1E9A, top block @0x101D2405.
        if (gold >= tA && gold < tB)
        {
            MyVector vec = new MyVector(string.Empty);
            string cap1 = string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().hpFrom1000TiemNang.ToString(), mResources.HP, "\n-", Res.FormatLong((long)(statA + 1000)) });
            vec.Add(new Command(cap1, handler, 9000, null));
            string cap2 = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().hpFrom1000TiemNang * 10).ToString(), mResources.HP, "\n-", Res.FormatLong((long)((statA + 1090) * 20 / 2)) });
            vec.Add(new Command(cap2, handler, 0x232E, null));
            AutoStatUpSettings statUp = (AutoStatUpSettings)(object)AutoStatUpSettings.instance;
            string cap = statUp.coroutines[self.selected] == null ? "Cộng\nTới Mức" : "Dừng Cộng";
            vec.Add(new Command(cap, statUp, 1, (object)self.selected));
            GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
            self.addSkillDetail2(self.selected);
        }
        if (gold >= tB)
        {
            MyVector vec = new MyVector(string.Empty);
            string cap1 = string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().hpFrom1000TiemNang.ToString(), mResources.HP, "\n-", Res.FormatLong((long)(statA + 1000)) });
            vec.Add(new Command(cap1, handler, 9000, null));
            string cap2 = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().hpFrom1000TiemNang * 10).ToString(), mResources.HP, "\n-", Res.FormatLong((long)((statA + 1090) * 20 / 2)) });
            vec.Add(new Command(cap2, handler, 0x232E, null));
            string cap3 = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().hpFrom1000TiemNang * 100).ToString(), mResources.HP, "\n-", Res.FormatLong((long)((statA + 1990) * 200 / 2)) });
            vec.Add(new Command(cap3, handler, 0x232F, null));
            AutoStatUpSettings statUp = (AutoStatUpSettings)(object)AutoStatUpSettings.instance;
            string cap = statUp.coroutines[self.selected] == null ? "Cộng\nTới Mức" : "Dừng Cộng";
            vec.Add(new Command(cap, statUp, 1, (object)self.selected));
            GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
            self.addSkillDetail2(self.selected);
        }
    }
    if (self.selected == 1)
    {
        if (Char.GetChar().expPercent < (long)(Char.GetChar().statPoint3 + 1000))
        {
            string msg = string.Concat(mResources.not_enough_potential_point1, Char.GetChar().expPercent.ToString(), mResources.not_enough_potential_point2, (Char.GetChar().statPoint3 + 1000).ToString());
            infoText = msg;
            goto ShowInfoTail;
        }
        if ((long)statB < gold)
        {
            int t = (statB + 1090) * 20 / 2;
            if (gold < (long)t)
            {
                string[] parts = new string[5];
                parts[0] = mResources.use_potential_point_for1;
                parts[1] = (statB + 1000).ToString();
                parts[2] = mResources.use_potential_point_for2;
                parts[3] = Char.GetChar().mpFrom1000TiemNang.ToString();
                parts[4] = mResources.for_KI;
                confirmText = string.Concat(parts);
                goto ShowConfirmTail;
            }
        }
        int tA = (statB + 1090) * 20 / 2;
        int tB = (statB + 1990) * 200 / 2;
        // Binary: middle range (tA<=gold<tB) shows 2 caps, top range (gold>=tB) shows 3.
        // Middle block @0x101D2880, top block @0x101D2E0B.
        if (gold >= tA && gold < tB)
        {
            MyVector vec = new MyVector(string.Empty);
            string cap1 = string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().mpFrom1000TiemNang.ToString(), mResources.KI, "\n-", Res.FormatLong((long)(statB + 1000)) });
            vec.Add(new Command(cap1, handler, 9000, null));
            string cap2 = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().mpFrom1000TiemNang * 10).ToString(), mResources.KI, "\n-", Res.FormatLong((long)((statB + 1090) * 20 / 2)) });
            vec.Add(new Command(cap2, handler, 0x232E, null));
            AutoStatUpSettings statUp = (AutoStatUpSettings)(object)AutoStatUpSettings.instance;
            string cap = statUp.coroutines[self.selected] == null ? "Cộng\nTới Mức" : "Dừng Cộng";
            vec.Add(new Command(cap, statUp, 1, (object)self.selected));
            GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
            self.addSkillDetail2(self.selected);
        }
        if (gold >= tB)
        {
            MyVector vec = new MyVector(string.Empty);
            string cap1 = string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().mpFrom1000TiemNang.ToString(), mResources.KI, "\n-", Res.FormatLong((long)(statB + 1000)) });
            vec.Add(new Command(cap1, handler, 9000, null));
            string cap2 = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().mpFrom1000TiemNang * 10).ToString(), mResources.KI, "\n-", Res.FormatLong((long)((statB + 1090) * 20 / 2)) });
            vec.Add(new Command(cap2, handler, 0x232E, null));
            string cap3 = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().mpFrom1000TiemNang * 100).ToString(), mResources.KI, "\n-", Res.FormatLong((long)((statB + 1990) * 200 / 2)) });
            vec.Add(new Command(cap3, handler, 0x232F, null));
            AutoStatUpSettings statUp = (AutoStatUpSettings)(object)AutoStatUpSettings.instance;
            string cap = statUp.coroutines[self.selected] == null ? "Cộng\nTới Mức" : "Dừng Cộng";
            vec.Add(new Command(cap, statUp, 1, (object)self.selected));
            GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
            self.addSkillDetail2(self.selected);
        }
    }
    if (self.selected == 2)
    {
        if (Char.GetChar().expPercent < (long)(Char.GetChar().statPoint1 * Char.GetChar().expForOneAdd))
        {
            infoText = string.Concat(mResources.not_enough_potential_point1, Char.GetChar().expPercent.ToString(), mResources.not_enough_potential_point2, (statC * 100).ToString());
            goto ShowInfoTail;
        }
        if ((long)statC < gold)
        {
            int p2 = (statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd;
            if (gold < (long)p2)
            {
                string[] parts = new string[5];
                parts[0] = mResources.use_potential_point_for1;
                parts[1] = (statC + 1000).ToString();
                parts[2] = mResources.use_potential_point_for2;
                parts[3] = Char.GetChar().damFrom1000TiemNang.ToString();
                parts[4] = mResources.for_hit_point;
                confirmText = string.Concat(parts);
                goto ShowConfirmTail;
            }
        }
        int price2 = (statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd;
        int price3 = (statC * 200 + 9900) / 2 * (int)Char.GetChar().expForOneAdd;
        if ((long)price2 <= gold)
        {
            if (gold < (long)price3)
            {
                MyVector vec = new MyVector(string.Empty);
                string cap1 = string.Concat(new string[7] { mResources.increase_upper, "\n", Char.GetChar().damFrom1000TiemNang.ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)(statC * 100)) });
                vec.Add(new Command(cap1, handler, 9000, null));
                string cap2 = string.Concat(new string[7] { mResources.increase_upper, "\n", (Char.GetChar().damFrom1000TiemNang * 10).ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)((statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd)) });
                vec.Add(new Command(cap2, handler, 0x232E, null));
                AutoStatUpSettings statUp = (AutoStatUpSettings)(object)AutoStatUpSettings.instance;
                vec.Add(new Command("Cộng\nTới Mức", statUp, 1, (object)self.selected));
                GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
                self.addSkillDetail2(self.selected);
            }
        }
        if ((long)((statC * 200 + 9900) / 2 * (int)Char.GetChar().expForOneAdd) <= gold)
        {
            MyVector vec = new MyVector(string.Empty);
            string cap1 = string.Concat(new string[7] { mResources.increase_upper, "\n", Char.GetChar().damFrom1000TiemNang.ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)(statC * 100)) });
            vec.Add(new Command(cap1, handler, 9000, null));
            string cap2 = string.Concat(new string[7] { mResources.increase_upper, "\n", (Char.GetChar().damFrom1000TiemNang * 10).ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)((statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd)) });
            vec.Add(new Command(cap2, handler, 0x232E, null));
            string cap3 = string.Concat(new string[7] { mResources.increase_upper, "\n", (Char.GetChar().damFrom1000TiemNang * 100).ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)((statC * 200 + 9900) / 2 * (int)Char.GetChar().expForOneAdd)) });
            vec.Add(new Command(cap3, handler, 0x232F, null));
            AutoStatUpSettings statUp = (AutoStatUpSettings)(object)AutoStatUpSettings.instance;
            string cap = statUp.coroutines[self.selected] == null ? "Cộng\nTới Mức" : "Dừng Cộng";
            vec.Add(new Command(cap, statUp, 1, (object)self.selected));
            GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
            self.addSkillDetail2(self.selected);
        }
    }
    if (self.selected == 3)
    {
        if (Char.GetChar().expPercent < (long)((Char.GetChar().statPoint4 + 50) * 1000))
        {
            infoText = string.Concat(mResources.not_enough_potential_point1, NinjaUtil.getDate2(Char.GetChar().expPercent), mResources.not_enough_potential_point2, NinjaUtil.getDate2((long)((Char.GetChar().statPoint4 + 50) * 1000)));
            goto ShowInfoTail;
        }
        mResources.use_potential_point_for1 = mResources.increase_upper;
        long priceA = (long)(statD * 2 + 10) / 2 * 100000;
        long priceB = (long)((statD * 2 + 19) * 10) / 2 * 100000;
        long priceC = (long)((statD * 2 + 109) * 100) / 2 * 100000;
        MyVector vec = new MyVector(string.Empty);
        string cap1 = string.Concat(new string[5] { mResources.use_potential_point_for1, "\n1 ", mResources.armor, "\n", Res.FormatLong(priceA) });
        vec.Add(new Command(cap1, handler, 9000, null));
        string cap2 = string.Concat(new string[5] { mResources.use_potential_point_for1, "\n10 ", mResources.armor, "\n", Res.FormatLong(priceB) });
        vec.Add(new Command(cap2, handler, 0x232E, null));
        string cap3 = string.Concat(new string[5] { mResources.use_potential_point_for1, "\n100 ", mResources.armor, "\n", Res.FormatLong(priceC) });
        vec.Add(new Command(cap3, handler, 0x232F, null));
        AutoStatUpSettings statUp = (AutoStatUpSettings)(object)AutoStatUpSettings.instance;
        string cap = statUp.coroutines[self.selected] == null ? "Cộng\nTới Mức" : "Dừng Cộng";
        vec.Add(new Command(cap, statUp, 1, (object)self.selected));
        GameCanvas.menu.startAt(vec, self.X, (self.selected + 1) * self.ITEM_HEIGHT - self.cmy + self.yScroll);
        self.addSkillDetail2(self.selected);
        return;
    }
    else if (self.selected == 4)
    {
        int idx = Char.GetChar().statPoint5;
        long[] prices = Panel.longArray_meq;
        if (prices.Length - 1 < idx)
        {
            idx = prices.Length - 1;
        }
        long price = prices[idx];
        if (Char.GetChar().expPercent < price)
        {
            infoText = string.Concat(mResources.not_enough_potential_point1, Res.FormatLong(Char.GetChar().expPercent), mResources.not_enough_potential_point2, Res.FormatLong(price));
            goto ShowInfoTail;
        }
        string[] parts = new string[5];
        parts[0] = mResources.use_potential_point_for1;
        parts[1] = Res.formatNumber(price);
        parts[2] = mResources.use_potential_point_for2;
        parts[3] = Char.GetChar().criticalFrom1000Tiemnang.ToString();
        parts[4] = mResources.for_crit;
        confirmText = string.Concat(parts);
        goto ShowConfirmTail;
    }
    else
    {
        if (self.selected != 5)
        {
            return;
        }
        Service.GetInstance().openInfoAction(0);
        return;
    }
    return;
    ShowInfoTail:
    GameCanvas.ShowInfo(infoText);
    return;
    ShowConfirmTail:
    GameCanvas.ShowConfirm(confirmText, new Command(mResources.increase_upper, handler, 9000, null), new Command(mResources.CANCEL, handler, 0xFA7, null));
    return;
}

// RVA: 0x1D8E70 Offset: 0x1D7A70 VA: 0x101D8E70 Slot: 25
public override void moveCamera() {
    Panel self = (Panel)(object)this;
    if (self.currentListLength < 1)
    {
        return;
    }
    bool applyScroll = false;
    bool[] keys = GameCanvas.boolArray_hfq;
    if (keys[Main.isPC ? 0x15 : 2] == false)
    {
        if (keys[Main.isPC ? 0x16 : 8])
        {
            int old = self.selected;
            self.selected = old + 1;
            if (self.type == 0x18)
            {
                self.selected = old + 3;
                if (self.currentListLength - 1 < self.selected)
                {
                    self.selected = self.currentListLength - 1;
                }
            }
            else if (self.currentListLength - 1 < self.selected)
            {
                if (Equals(GameCanvas.panel) && self.typeShop == 2 && self.currentTabIndex < 4 && 1 < self.intArray_lzo[self.currentTabIndex])
                {
                    TopNotifyBanner.Start();
                    if (self.intArray_lzp[self.currentTabIndex] < self.intArray_lzo[self.currentTabIndex] - 1)
                    {
                        ((Service)(object)Service.GetInstance()).kigui(4, -1, (sbyte)self.currentTabIndex, self.intArray_lzp[self.currentTabIndex] + 1, -1);
                    }
                    else
                    {
                        ((Service)(object)Service.GetInstance()).kigui(4, -1, (sbyte)self.currentTabIndex, 0, -1);
                    }
                    return;
                }
                self.selected = 0;
            }
            applyScroll = true;
        }
    }
    else
    {
        int old = self.selected;
        self.selected = old - 1;
        if (self.type == 0x18)
        {
            self.selected = old - 3;
            if (self.selected < 0)
            {
                self.selected = 0;
            }
        }
        else if (self.selected < 0)
        {
            if (Equals(GameCanvas.panel) && self.typeShop == 2 && self.currentTabIndex < 4 && 1 < self.intArray_lzo[self.currentTabIndex])
            {
                TopNotifyBanner.Start();
                int val;
                if (self.intArray_lzp[self.currentTabIndex] < 1)
                {
                    val = self.intArray_lzo[self.currentTabIndex] - 1;
                }
                else
                {
                    val = self.intArray_lzp[self.currentTabIndex] - 1;
                }
                ((Service)(object)Service.GetInstance()).kigui(4, -1, (sbyte)self.currentTabIndex, val, -1);
                return;
            }
            self.selected = self.currentListLength - 1;
            if (self.isClanOption)
            {
                self.selected = -1;
            }
        }
        applyScroll = true;
    }
    if (applyScroll)
    {
        self.intArray_mai[self.currentTabIndex] = self.selected;
        self.cSelected = 0;
        self.updateKeyAuto();
        int v = self.selected * self.ITEM_HEIGHT - self.hScroll / 2;
        self.cmtoY = v;
        if (self.cmyLim < v)
        {
            self.cmtoY = self.cmyLim;
        }
        if (self.cmtoY < 0)
        {
            self.cmtoY = 0;
        }
        self.cmy = self.cmtoY;
    }
    if (GameCanvas.bRun)
    {
        self.justRelease = false;
        bool justPressed = false;
        if (self.pointerIsDowning == false)
        {
            if (GameCanvas.isPointerHoldIn(self.xScroll, self.yScroll, self.wScroll, self.hScroll))
            {
                for (int i = 0; i < self.intArray_mdq.Length; i++)
                {
                    self.intArray_mdq[i] = GameCanvas.py;
                }
                self.pointerDownFirstX = GameCanvas.py;
                self.pointerIsDowning = true;
                self.isDownWhenRunning = self.cmRun != 0;
                self.cmRun = 0;
                justPressed = true;
            }
        }
        if (self.pointerIsDowning && justPressed == false)
        {
            self.pointerDownTime = self.pointerDownTime + 1;
            if (self.pointerDownTime < 6)
            {
                self.indexMouse = -1;
            }
            else if (self.pointerDownFirstX != GameCanvas.py || self.isDownWhenRunning)
            {
                self.indexMouse = -1;
            }
            else
            {
                self.pointerDownFirstX = -1000;
                self.selected = self.ITEM_HEIGHT > 0 ? (GameCanvas.py - self.yScroll + self.cmtoY) / self.ITEM_HEIGHT : -1;
                if (self.currentListLength <= self.selected)
                {
                    self.selected = -1;
                }
                self.doFireCombine();
            }
            int diff = GameCanvas.py - self.intArray_mdq[0];
            if (diff != 0 && self.selected != -1)
            {
                self.selected = -1;
                self.cSelected = -1;
            }
            for (int k = self.intArray_mdq.Length - 1; 0 < k; k--)
            {
                self.intArray_mdq[k] = self.intArray_mdq[k - 1];
            }
            self.intArray_mdq[0] = GameCanvas.py;
            self.cmtoY = self.cmtoY - diff;
            if (self.cmtoY < 0)
            {
                self.cmtoY = 0;
            }
            if (self.cmyLim < self.cmtoY)
            {
                self.cmtoY = self.cmyLim;
            }
            if (self.cmy < 0 || self.cmyLim < self.cmy)
            {
                diff = diff / 2;
            }
            self.cmy = self.cmy - diff;
        }
    }
    if (GameCanvas.isPointerClick == false || self.pointerIsDowning == false)
    {
        return;
    }
    self.justRelease = true;
    int first = self.intArray_mdq[0];
    GameCanvas.isPointerClick = false;
    bool flick = false;
    if (Res.tan(GameCanvas.py - first) < 0x14)
    {
        if (0x13 < Res.tan(GameCanvas.py - self.pointerDownFirstX) || self.isDownWhenRunning)
        {
            flick = true;
        }
        else
        {
            self.cmRun = 0;
            self.cmtoY = self.cmy;
            self.pointerDownFirstX = -1000;
            self.selected = self.ITEM_HEIGHT > 0 ? (GameCanvas.py - self.yScroll + self.cmtoY) / self.ITEM_HEIGHT : -1;
            if (self.currentListLength <= self.selected)
            {
                self.selected = -1;
            }
            self.doFireCombine();
            self.pointerDownTime = 0;
            self.waitToPerform = 10;
            SoundMn.GetInstance().stopMove();
        }
    }
    else
    {
        flick = true;
    }
    if (flick)
    {
        if (self.selected == -1 || self.pointerDownTime < 6)
        {
            if (self.selected == -1 && self.isDownWhenRunning == false)
            {
                if (self.cmy < 0)
                {
                    self.cmtoY = 0;
                }
                else if (self.cmyLim < self.cmy)
                {
                    self.cmtoY = self.cmyLim;
                }
                else
                {
                    int fv = GameCanvas.py - self.intArray_mdq[2];
                    if (fv < 0xb)
                    {
                        self.cmRun = fv < -10 ? 1000 : 0;
                    }
                    else
                    {
                        self.cmRun = -1000;
                    }
                }
            }
        }
        else
        {
            self.pointerDownTime = 0;
            self.waitToPerform = 1;
        }
    }
    if (self.selected != -1 && GameCanvas.isPointerMove)
    {
        MyVector vec = null;
        bool built = false;
        if (self.type == 7 && self.currentTabIndex == 0 && Equals(GameCanvas.panel2) && ((Panel)(object)GameCanvas.panel).type == 2)
        {
            vec = BuildActionList();
            built = true;
        }
        else if (self.type == 7 && self.currentTabIndex == 0)
        {
            vec = BuildCommandList();
            built = true;
        }
        else if (self.type == 0x15 && self.currentTabIndex == 2)
        {
            vec = BuildCommandList();
            built = true;
        }
        else if (self.type == 0x15 && self.currentTabIndex == 0)
        {
            vec = BuildMenuList();
            built = true;
        }
        else if (self.type == 0x15)
        {
            vec = BuildCommandList();
            built = true;
        }
        else if (self.type == 0xd && self.currentTabIndex == 0 && Equals(GameCanvas.panel))
        {
            vec = BuildCommandList();
            built = true;
        }
        else if (self.type == 0xc && self.currentTabIndex == 1)
        {
            vec = BuildCommandList();
            built = true;
        }
        else if (self.type == 0 && self.currentTabIndex == 1)
        {
            vec = BuildCommandList();
            built = true;
        }
        else if (self.type == 2)
        {
            vec = BuildActionList();
            built = true;
        }
        else if (self.type == 7 && Equals(GameCanvas.panel2) && ((Panel)(object)GameCanvas.panel).type == 2)
        {
            vec = BuildActionList();
            built = true;
        }
        if (built && vec != null && 0 < vec.Size())
        {
            Command target = null;
            for (int i = 0; i < vec.Size(); i++)
            {
                Command c = (Command)vec.Get(i);
                if (c.caption.Contains(mResources.MOVEFORPET) && ((Panel)(object)GameCanvas.panel).type == 0x15)
                {
                    target = c;
                    break;
                }
                if (c.caption.Contains(mResources.use_for_trade) && ((Panel)(object)GameCanvas.panel).type == 0xd)
                {
                    target = c;
                    break;
                }
                if (c.caption.Contains(mResources.use_for_combine) && ((Panel)(object)GameCanvas.panel).type == 0xc)
                {
                    target = c;
                    break;
                }
            }
            if (target == null)
            {
                target = (Command)vec.Get(0);
            }
            target.setType();
        }
        self.selected = -1;
        GameCanvas.isPointerMove = false;
    }
    self.pointerIsDowning = false;
    self.pointerDownTime = 0;
    GameCanvas.isPointerClick = false;
}

// RVA: 0x1CD170 Offset: 0x1CBD70 VA: 0x101CD170 Slot: 17
public override void setTypeGiaoDich(mGraphics a) {
    string text1 = string.Concat(mResources.dragon_ball, " ", ServerConfig.text_hmo);
    mFont.tahoma_7b_white.drawStringBorder(a, text1, 0x3c, 4, mFont.LEFT, mFont.tahoma_7b_dark);
    string text2 = string.Concat(mResources.account_server, " ", ServerListScreen.serverNames_mwp[ServerListScreen.ipSelect]);
    mFont.tahoma_7_yellow.drawStringBorder(a, text2, 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
    string text3 = string.Concat(mResources.character, ": ", Char.GetChar().currStrLevel);
    mFont.tahoma_7_yellow.drawStringBorder(a, text3, 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
    AutoController hk = (AutoController)(object)AutoController.instance;
    string text4 = string.Concat("Online: ", TimeUtils.FormatDuration(TimeUtils.GetCurrentTimeMillis() - hk.sessionStartTime + hk.accumulatedOnlineTime));
    mFont.tahoma_7_yellow.drawStringBorder(a, text4, 0x3c, 0x27, mFont.LEFT, mFont.tahoma_7_grey);
}

// RVA: 0x1CCE10 Offset: 0x1CBA10 VA: 0x101CCE10 Slot: 30
public override void paintBottomMoneyInfo(mGraphics a) {
    Panel self = (Panel)(object)this;
    if (self.type == 0xd)
    {
        if (self.currentTabIndex == 2)
        {
            return;
        }
        if (Equals(GameCanvas.panel2))
        {
            return;
        }
    }
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    a.SetGray(0x52aa9d);
    a.FillRect(self.X + 1, self.H - 0xf, self.W - 2, 0xe);
    a.SetGray(0x165b56);
    a.FillRect(self.X + 1, self.H - 0xf, self.W - 2, 1);
    a.DrawImageSimple(Panel.imgXu, self.X + 10, self.H - 7, 3);
    a.DrawImageSimple(Panel.imgLuong, self.X + 0x5a, self.H - 8, 3);
    string text1 = string.Concat(NinjaUtil.getDate2(Char.GetChar().xu), string.Empty);
    mFont.tahoma_7_yellow.drawStringBorder(a, text1, self.X + 0x14, self.H - 0xd, mFont.LEFT, mFont.tahoma_7_grey);
    string text2 = string.Concat(NinjaUtil.getDate2((long)Char.GetChar().luong), string.Empty);
    mFont.tahoma_7_yellow.drawStringBorder(a, text2, self.X + 100, self.H - 0xd, mFont.LEFT, mFont.tahoma_7_grey);
    a.DrawImageSimple(Panel.imgLuongKhoa, self.X + 0x91, self.H - 8, 3);
    string text3 = string.Concat(NinjaUtil.getDate2((long)Char.GetChar().luongKhoa), string.Empty);
    mFont.tahoma_7_yellow.drawStringBorder(a, text3, self.X + 0x9b, self.H - 0xd, mFont.LEFT, mFont.tahoma_7_grey);
}

// RVA: 0x1CC1A0 Offset: 0x1CADA0 VA: 0x101CC1A0 Slot: 27
public override void updateKeyBoxBag(bool a) {
    Panel self = (Panel)(object)this;
    int count = Char.GetChar().arrItemBody.Length + Char.GetChar().arrItemBag.Length;
    self.currentListLength = count;
    self.ITEM_HEIGHT = 0x1a;
    self.cmyLim = count * self.ITEM_HEIGHT - self.hScroll;
    int v = self.intArray_lxg[self.currentTabIndex];
    self.cmtoY = v;
    self.cmy = v;
    if (self.cmyLim < 0)
    {
        self.cmyLim = 0;
    }
    if (self.cmtoY < 0)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (self.cmyLim < self.cmy)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (a)
    {
        self.selected = GameCanvas.isTouch ? -1 : 0;
    }
}

// RVA: 0x1C84C0 Offset: 0x1C70C0 VA: 0x101C84C0 Slot: 42
public override void addClanMemberDetail(ChatLine a) {
    Panel self = (Panel)(object)this;
    string text = "|0|1|";
    text = string.Concat(text, a.sender.currStrLevel);
    text = string.Concat(text, "\n|0|1|(CharID: ", a.sender.cID.ToString(), ")");
    text = string.Concat(text, "\n");
    string text2 = string.Concat(text, "\n--");
    string[] parts = Res.SplitString(a.text, "|", 0);
    string part2 = (parts != null && parts.Length > 2) ? parts[2] : (a.text ?? string.Empty);
    string text3 = string.Concat(text2, "\n|5|", part2);
    self.cp = new ChatPopup();
    self.SetNamedEntity(self.cp, text3);
    self.charInfo = a.sender;
    self.currItem = null;
    return;
}

// RVA: 0x1D71B0 Offset: 0x1D5DB0 VA: 0x101D71B0 Slot: 33
public override void paintZoneList(mGraphics a) {
    Panel self = (Panel)(object)this;
    a.SetGray(0xff0000);
    a.setClip(self.xScroll, self.yScroll, self.wScroll, self.hScroll);
    a.Translate(0, -self.cmy);
    GameScr cv = GameScr.getNpcTask();
    int[] arrF = cv.intArray_htf;
    int[] arrG = GameScr.getNpcTask().intArray_htg;
    if (arrG != null && arrF != null)
    {
        for (int i = 0; i < arrG.Length && i < arrF.Length; i++)
        {
            int x1c = self.xScroll + 0x24;
            int rowY = self.ITEM_HEIGHT * i + self.yScroll;
            if (rowY - self.cmy <= self.hScroll + self.yScroll && self.yScroll - self.ITEM_HEIGHT <= rowY - self.cmy)
            {
                int color = 0xf9ff4a;
                if (i != self.selected)
                {
                    color = 0xe7dfd2;
                }
                a.SetGray(color);
                a.FillRect(self.xScroll + 0x24, rowY, self.wScroll - 0x24, self.ITEM_HEIGHT - 1);
                int gi = arrG[i];
                if (self.intArray_mer != null && gi >= 0 && gi < self.intArray_mer.Length)
                {
                    a.SetGray(self.intArray_mer[gi]);
                }
                a.FillRect(self.xScroll, rowY, 0x22, self.ITEM_HEIGHT - 1);
                if (arrF[i] != -1)
                {
                    mFont font = arrG[i] == 1 ? mFont.tahoma_7_grey : mFont.tahoma_7_yellow;
                    string text = arrF[i].ToString();
                    if (text == null)
                    {
                        text = "";
                    }
                    font.drawString(a, text, self.xScroll + 0x11, rowY + 6, mFont.CENTER);
                    string s1 = GameScr.getNpcTask().intArray_hth[i].ToString();
                    string s3 = GameScr.getNpcTask().intArray_hti[i].ToString();
                    string text2 = string.Concat(s1, "/", s3);
                    mFont.tahoma_7_green2.drawString(a, text2, x1c + 5, rowY + 6, 0);
                    mFont font3;
                    string text3;
                    if (targetZoneIndex == -1 || targetZoneIndex != i)
                    {
                        font3 = mFont.tahoma_7_green2;
                        string t1 = GameScr.getNpcTask().intArray_hth[i].ToString();
                        string t3 = GameScr.getNpcTask().intArray_hti[i].ToString();
                        string suffix;
                        if (GameScr.getNpcTask().intArray_hth[i] < GameScr.getNpcTask().intArray_hti[i])
                        {
                            suffix = "";
                        }
                        else if ((uint)TileMap.zoneID == (uint)i)
                        {
                            suffix = "";
                        }
                        else
                        {
                            suffix = " [Chọn để auto vào khu]";
                        }
                        text3 = string.Concat(t1, "/", t3, suffix);
                    }
                    else
                    {
                        font3 = mFont.tahoma_7_red;
                        string t1 = GameScr.getNpcTask().intArray_hth[i].ToString();
                        string t3 = GameScr.getNpcTask().intArray_hti[i].ToString();
                        text3 = string.Concat(t1, "/", t3, " [Đang auto vào khu]");
                    }
                    font3.drawString(a, text3, x1c + 5, rowY + 6, 0);
                    a.SetGray(0x52aa9d);
                    a.FillRect(self.xScroll + 0x24 + self.wScroll - 0x42, rowY, 0x1e, self.ITEM_HEIGHT - 1);
                    if (activeZoneIndex == -1 || activeZoneIndex != i)
                    {
                        mFont.tahoma_7_red.drawString(a, "Auto", self.xScroll + 0x24 + self.wScroll - 0x32, rowY + 6, 2);
                    }
                    else
                    {
                        mFont.tahoma_7_red.drawString(a, "Đang", self.xScroll + 0x24 + self.wScroll - 0x32, rowY + 1, 2);
                        mFont.tahoma_7_red.drawString(a, "Auto", self.xScroll + 0x24 + self.wScroll - 0x32, rowY + 0xb, 2);
                    }
                    if (GameScr.getNpcTask().stringArray_htl[i] != null)
                    {
                        string u1 = GameScr.getNpcTask().stringArray_htl[i];
                        string v1 = GameScr.getNpcTask().intArray_htj[i].ToString();
                        string txt1 = string.Concat(u1, "(Top ", v1, ")");
                        mFont.tahoma_7_grey.drawString(a, txt1, self.xScroll + 0x24 + self.wScroll - 0x26, rowY + 1, mFont.RIGHT);
                        string u2 = GameScr.getNpcTask().stringArray_htm[i];
                        string v2 = GameScr.getNpcTask().intArray_htk[i].ToString();
                        string txt2 = string.Concat(u2, "(Top ", v2, ")");
                        mFont.tahoma_7_grey.drawString(a, txt2, self.xScroll + 0x24 + self.wScroll - 0x26, rowY + 0xb, mFont.RIGHT);
                    }
                }
            }
        }
    }
    autoChangeMapPending = false;
    self.paintScrollArrows(a);
    if (arrF != null && arrF.Length > 0)
    {
        int first = arrF[0];
        if (first != -1)
        {
            long now = mSystem.CurrentTimeMillis();
            if (now - lastChangeMapTime > 100)
            {
                lastChangeMapTime = now;
                ((Service)(object)Service.GetInstance()).requestChangeMap();
            }
        }
    }
    return;
}

// RVA: 0x1DBBB0 Offset: 0x1DA7B0 VA: 0x101DBBB0
private MyVector BuildMenuList() {
    Panel self = (Panel)(object)this;
    MyVector vec = new MyVector();
    if (self.currentTabIndex != 0)
    {
        return vec;
    }
    if (self.selected == -1)
    {
        return null;
    }
    if (Char.GetMainChar().arrItemBody.Length - 1 < self.selected)
    {
        return null;
    }
    self.currItem = Char.GetMainChar().arrItemBody[self.selected];
    if (self.currItem != null)
    {
        vec.Add(new Command(mResources.MOVEOUT, (ICommandHandler)(object)this, 0x7d6, self.currItem));
    }
    return vec;
}

// RVA: 0x1C9920 Offset: 0x1C8520 VA: 0x101C9920 Slot: 20
public override void getCurrClanOtion() {
    Panel self = (Panel)(object)this;
    self.ITEM_HEIGHT = 0x1a;
    int count = Char.GetMainChar().arrItemBody.Length + Char.GetMainChar().arrPetSkill.Length;
    self.currentListLength = count;
    self.cmyLim = self.ITEM_HEIGHT * count - self.hScroll;
    int v = self.intArray_lxg[self.currentTabIndex];
    self.cmtoY = v;
    self.cmy = v;
    if (self.cmyLim < 0)
    {
        self.cmyLim = 0;
    }
    if (self.cmtoY < 0)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (self.cmyLim < self.cmy)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    self.selected = GameCanvas.isTouch ? -1 : 0;
}

// RVA: 0x1D8650 Offset: 0x1D7250 VA: 0x101D8650 Slot: 16
public override void updateKeyClanIcon() {
    Panel self = (Panel)(object)this;
    if (0 < self.timeShow)
    {
        self.timeShow = self.timeShow - 1;
    }
    if (self.justRelease)
    {
        if (Equals(GameCanvas.panel) && self.typeShop == 2)
        {
            if (1 < self.intArray_lzo[self.currentTabIndex])
            {
                if (self.cmy < -0x32)
                {
                    TopNotifyBanner.Start();
                    self.justRelease = false;
                    int val;
                    if (self.intArray_lzp[self.currentTabIndex] < 1)
                    {
                        val = self.intArray_lzo[self.currentTabIndex] - 1;
                    }
                    else
                    {
                        val = self.intArray_lzp[self.currentTabIndex] - 1;
                    }
                    ((Service)(object)Service.GetInstance()).kigui(4, -1, (sbyte)self.currentTabIndex, val, -1);
                }
                else if (self.cmyLim + 0x32 < self.cmy)
                {
                    self.justRelease = false;
                    TopNotifyBanner.Start();
                    if (self.intArray_lzp[self.currentTabIndex] < self.intArray_lzo[self.currentTabIndex] - 1)
                    {
                        int val = self.intArray_lzp[self.currentTabIndex] + 1;
                        ((Service)(object)Service.GetInstance()).kigui(4, -1, (sbyte)self.currentTabIndex, val, -1);
                    }
                    else
                    {
                        ((Service)(object)Service.GetInstance()).kigui(4, -1, (sbyte)self.currentTabIndex, 0, -1);
                    }
                }
            }
        }
    }
    if (self.cmx != self.cmtoX && self.pointerIsDowning == false)
    {
        int d = (self.cmtoX - self.cmx) * 4;
        int acc = self.cmdx + d;
        self.cmvx = d;
        self.cmx = self.cmx + (acc >> 3);
        self.cmdx = acc & 0xf;
    }
    if (Res.tan(self.cmtoX - self.cmx) < 10)
    {
        self.cmx = self.cmtoX;
    }
    if (self.isClose)
    {
        self.isClose = false;
        self.cmtoX = self.wScroll;
    }
    if (self.wScroll - 10 <= self.cmtoX && self.wScroll - 10 <= self.cmx && self.position == 0)
    {
        self.isShow = false;
        self.doFireTool();
        if (self.isChangeZone)
        {
            self.isChangeZone = false;
            if (Char.GetChar().cHP > 0 && Char.GetChar().status != 0xe)
            {
                TopNotifyBanner.Start();
                if (self.type == 3)
                {
                    bool sent = false;
                    int[] hti = GameScr.getNpcTask().intArray_hti;
                    int[] hth = GameScr.getNpcTask().intArray_hth;
                    if (hti != null && hth != null && self.selected >= 0 && self.selected < hti.Length && self.selected < hth.Length && hti[self.selected] <= hth[self.selected])
                    {
                        if (TileMap.zoneID != self.selected)
                        {
                            targetZoneIndex = self.selected;
                            Panel scr = (Panel)(object)GameCanvas.panel;
                            scr.updateKeyClans();
                            scr.show();
                            sent = true;
                        }
                    }
                    if (!sent)
                    {
                        TopNotifyBanner.Start();
                        ((Service)(object)Service.GetInstance()).requestItemInfo(self.selected, -1);
                    }
                }
                else if (self.type == 0xe)
                {
                    ((Service)(object)Service.GetInstance()).setLockInventory(self.selected);
                }
            }
        }
        if (self.isSelectPlayerMenu)
        {
            self.isSelectPlayerMenu = false;
            int n1 = self.vPlayerMenu.Size();
            int n2 = self.vPlayerMenu_id.Size();
            if (Char.GetChar().charFocus!= null)
            {
                if (self.selected - (n1 - n2) < 0)
                {
                    Char.GetChar().charFocus.focusEditValue = self.selected;
                }
                else
                {
                    string s = (string)self.vPlayerMenu_id.Get(self.selected - (n1 - n2));
                    short parsedVal;
                    if (s != null && short.TryParse(s, out parsedVal))
                    {
                        Char.GetChar().charFocus.focusEditValue = parsedVal;
                    }
                }
            }
            Command cmd = (Command)self.vPlayerMenu.Get(self.selected);
            if (cmd != null)
            {
                cmd.setType();
            }
        }
        self.vPlayerMenu.removeAllElements();
        self.vPlayerMenu_id.removeAllElements();
        self.charMenu = null;
    }
    if (self.cmRun != 0 && self.pointerIsDowning == false)
    {
        int nl = self.cmtoY + self.cmRun / 100;
        self.cmtoY = nl;
        if (nl < 0)
        {
            self.cmtoY = 0;
        }
        else if (self.cmyLim < nl)
        {
            self.cmtoY = self.cmyLim;
        }
        else
        {
            self.cmy = nl;
        }
        self.cmRun = (self.cmRun * 9) / 10;
        if ((uint)(self.cmRun + 99) < 199)
        {
            self.cmRun = 0;
        }
    }
    if (self.cmy != self.cmtoY && self.pointerIsDowning == false)
    {
        int d = (self.cmtoY - self.cmy) * 4;
        int acc = self.cmdy + d;
        self.cmvy = d;
        self.cmy = self.cmy + (acc >> 4);
        self.cmdy = acc & 0xf;
    }
    self.intArray_lxg[self.currentTabIndex] = self.cmy;
}

// RVA: 0x1D6800 Offset: 0x1D5400 VA: 0x101D6800 Slot: 31
public override void updateKeyCombine() {
    Panel self = (Panel)(object)this;
    int n = self.vItemCombine.Size();
    self.ITEM_HEIGHT = 0x1a;
    self.currentListLength = n + 1;
    self.cmyLim = self.currentListLength * 0x1a - self.hScroll;
    if (self.cmyLim < 0)
    {
        self.cmyLim = 9;
    }
    int v = self.intArray_lxg[self.currentTabIndex];
    self.cmtoY = v;
    self.cmy = v;
    if (self.cmtoY < 0)
    {
        self.cmtoY = 0;
        self.cmy = 0;
    }
    if (self.cmyLim < self.cmy)
    {
        self.cmtoY = self.cmyLim;
        self.cmy = self.cmyLim;
    }
    self.selected = GameCanvas.isTouch ? -1 : 0;
}

// RVA: 0x1C66C0 Offset: 0x1C52C0 VA: 0x101C66C0
public static void InitStaticImages() {
    try {
    showInfoPanel = StorageUtil.ReadInt("show_info_panel") != 0;
    dl_kaq = GameCanvas.LoadImageRes("/mainImage/img_show.png");
    dl_kar = GameCanvas.LoadImageRes("/mainImage/img_hide.png");
    int i = 0;
    while (true)
    {
        if (dl_kak.Length <= i)
        {
            break;
        }
        string name = string.Concat("eff/", (i + 1).ToString());
        string s = TimeUtils.FormatNumberText(name);
        string rotated = string.Concat(s.Substring(s.Length - 0x32), s.Substring(0, s.Length - 0x32));
        byte[] bytes = System.Convert.FromBase64String(rotated);
        Image img = Image.FromBytes2(bytes);
        dl_kak[i] = img;
        i = i + 1;
    }
    int j = 0;
    while (true)
    {
        if (dl_kal.Length <= j)
        {
            break;
        }
        string name2 = string.Concat("bgr/", (j + 1).ToString());
        string s2 = TimeUtils.FormatNumberText(name2);
        string rotated2 = string.Concat(s2.Substring(s2.Length - 0x32), s2.Substring(0, s2.Length - 0x32));
        byte[] bytes2 = System.Convert.FromBase64String(rotated2);
        Image img2 = Image.FromBytes2(bytes2);
        dl_kal[j] = img2;
        j = j + 1;
    }
    string s3 = TimeUtils.FormatNumberText("bgr/inventory");
        string rotated3 = string.Concat(s3.Substring(s3.Length - 0x32), s3.Substring(0, s3.Length - 0x32));
        dl_kao = Image.FromBytes2(System.Convert.FromBase64String(rotated3));
        string s4 = TimeUtils.FormatNumberText("bgr/equip");
            string rotated4 = string.Concat(s4.Substring(s4.Length - 0x32), s4.Substring(0, s4.Length - 0x32));
            dl_kap = Image.FromBytes2(System.Convert.FromBase64String(rotated4));
            int k = 0;
            while (true)
            {
                if (dl_kam.Length <= k)
                {
                    break;
                }
                string name3 = string.Concat("/ue/star/", (k + 1).ToString());
                Image img3 = GameCanvas.LoadImageRes(name3);
                dl_kam[k] = img3;
                k = k + 1;
            }
            int m = 0;
            while (true)
            {
                if (dl_kam.Length <= m)
                {
                    return;
                }
                string name4 = string.Concat("/ue/star/mini/", (m + 1).ToString());
                Image img4 = GameCanvas.LoadImageRes(name4);
                dl_kan[m] = img4;
                m = m + 1;
            }
    } catch (Exception e) {
        UnityEngine.Debug.LogException(e);
    }
}

// RVA: 0x1C6F40 Offset: 0x1C5B40 VA: 0x101C6F40
public static void DrawStyledText(mGraphics a, mFont b, string c, bool d, int e, int f, int g, int h) {
  if (h < 1) {
    string var1 = string.Concat("<color=#532E25>", c, "</color>");
    b.drawString(a, var1, e, f, g);
    return;
  }
  BitmapFont.DrawTextWithStroke(a, c, h, e, f, g);
  return;
}

// RVA: 0x1C81C0 Offset: 0x1C6DC0 VA: 0x101C81C0 Slot: 32
public override void paintChatManager(ChatLine a) {
    Panel self = (Panel)(object)this;
    string text = "|0|1|";
    text = string.Concat(text, a.sender.currStrLevel);
    text = string.Concat(text, "\n|0|1|(CharID: ", a.sender.cID.ToString(), ")");
    text = string.Concat(text, "\n");
    if (a.isOnline == false)
    {
        text = string.Concat(text, "|3|1|", mResources.is_offline);
    }
    else
    {
        text = string.Concat(text, "|4|1|", mResources.is_online);
    }
    text = string.Concat(text, "\n--");
    string[] parts = new string[] { text, "\n|5|", mResources.power, ": ", a.text };
    string msg = string.Concat(parts);
    self.cp = new ChatPopup();
    self.SetNamedEntity(self.cp, msg);
    self.charInfo = a.sender;
    self.currItem = null;
    return;
}

// RVA: 0x1C91C0 Offset: 0x1C7DC0 VA: 0x101C91C0 Slot: 7
public override void paintStatHeader(mGraphics a) {
    Panel self = (Panel)(object)this;
    mFont font = mFont.tahoma_7_yellow;
    string[] arr = new string[5];
    arr[0] = mResources.HP;
    arr[1] = ": ";
    arr[2] = NinjaUtil.getDate2(Char.GetChar().cHP);
    arr[3] = " / ";
    arr[4] = NinjaUtil.getDate2(Char.GetChar().cMaxHP);
    string text = string.Concat(arr);
    font.drawStringBorder(a, text, self.X + 0x3c, 2, mFont.LEFT, mFont.tahoma_7_grey);
    string[] arr2 = new string[5];
    arr2[0] = mResources.KI;
    arr2[1] = ": ";
    arr2[2] = NinjaUtil.getDate2(Char.GetChar().cMP);
    arr2[3] = " / ";
    arr2[4] = NinjaUtil.getDate2(Char.GetChar().cMaxMP);
    string text2 = string.Concat(arr2);
    font.drawStringBorder(a, text2, self.X + 0x3c, 0xe, mFont.LEFT, mFont.tahoma_7_grey);
    string[] arr3 = new string[7];
    arr3[0] = "SĐ: ";
    arr3[1] = NinjaUtil.getDate2(Char.GetChar().attackPower);
    arr3[2] = ", CM: ";
    arr3[3] = NinjaUtil.getDate2((long)Char.GetChar().critRate);
    arr3[4] = "% (STCM ";
    arr3[5] = NinjaUtil.getDate2((long)Char.GetChar().critDameRate);
    arr3[6] = "%)";
    string text3 = string.Concat(arr3);
    font.drawStringBorder(a, text3, self.X + 0x3c, 0x1a, mFont.LEFT, mFont.tahoma_7_grey);
    string[] arr4 = new string[8];
    arr4[0] = mResources.armor;
    arr4[1] = ": ";
    arr4[2] = NinjaUtil.getDate2(Char.GetChar().armor);
    arr4[3] = ", GST: ";
    arr4[4] = NinjaUtil.getDate2(Char.GetChar().damageReduceRate);
    arr4[5] = "%, STC: ";
    arr4[6] = Char.GetChar().optVal2.ToString();
    arr4[7] = "%";
    string text4 = string.Concat(arr4);
    font.drawStringBorder(a, text4, self.X + 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
    Image img;
    if (showInfoPanel == false)
    {
        img = dl_kaq;
    }
    else
    {
        img = dl_kar;
    }
    a.DrawImageSimple(img, self.X - 3 + self.W, self.Y + 0x33, GraphicsAnchors.anchorBottomRight);
    return;
}
}


