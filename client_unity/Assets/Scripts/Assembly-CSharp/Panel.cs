// GameScreen — MOD X - H TEAM (ModX_Game).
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


public class Panel : ICommandHandler, ITextListener // TypeDefIndex
{
// Fields
public bool isShow; // 0x8
public int X; // 0xC
public int Y; // 0x10
public int W; // 0x14
public int H; // 0x18
public int ITEM_HEIGHT; // 0x1C
public int TAB_W; // 0x20
public int TAB_W_NEW; // 0x24
public int cmtoY; // 0x28
public int cmy; // 0x2C
public int cmdy; // 0x30
public int cmvy; // 0x34
public int cmyLim; // 0x38
public int xc; // 0x3C
public int[] intArray_lxg; // 0x40
public int cmtoX; // 0x44
public int cmx; // 0x48
public int cmxLim; // 0x4C
public int cmxMap; // 0x50
public int cmyMap; // 0x54
public int cmxMapLim; // 0x58
public int cmyMapLim; // 0x5C
public int cmyQuest; // 0x60
public static Image imgBantay; // 0x0
public static Image imgX; // 0x4
public static Image imgMap; // 0x8
public TabClanIcon tabIcon; // 0x64
public MyVector vItemCombine; // 0x68
public int moneyGD; // 0x6C
public int friendMoneyGD; // 0x70
public bool isLock; // 0x74
public bool isFriendLock; // 0x75
public bool isAccept; // 0x76
public bool isFriendAccep; // 0x77
public string topName; // 0x78
public ChatTextField chatTField; // 0x7C
public static string specialInfo; // 0xC
public static short spearcialImage; // 0x10
public static Image imgStar; // 0x14
public static Image imgMaxStar; // 0x18
public static Image imgStar8; // 0x1C
public static Image imgStar9; // 0x20
public static Image imgStarCuongHoa; // 0x24
public static Image imgNew; // 0x28
public static Image imgXu; // 0x2C
public static Image imgTicket; // 0x30
public static Image imgLuong; // 0x34
public static Image imgLuongKhoa; // 0x38
public static Image imgUp; // 0x3C
public static Image imgDown; // 0x40
public int pa1; // 0x80
public int pa2; // 0x84
public bool trans; // 0x88
public int pX; // 0x8C
public int pY; // 0x90
public Command left; // 0x94
public int type; // 0x98
public int currentTabIndex; // 0x9C
public int startTabPos; // 0xA0
public int[] intArray_lyz; // 0xA4
public string[][] stringArrayArray_lza; // 0xA8
public int[] intArray_lzb; // 0xAC
public int mainTabPos; // 0xB0
public int shopTabPos; // 0xB4
public int boxTabPos; // 0xB8
public string[][] stringArrayArray_lzf; // 0xBC
public string[] stringArray_lzg; // 0xC0
public string[] stringArray_lzh; // 0xC4
public static string[] stringArray_lzi; // 0x44
public static string[] stringArray_lzj; // 0x48
public static string[] stringArray_lzk; // 0x4C
public static string[] stringArray_lzl; // 0x50
public static int graphics; // 0x54
public string[][] stringArrayArray_lzn; // 0xC8
public int[] intArray_lzo; // 0xCC
public int[] intArray_lzp; // 0xD0
public static string[][] stringArrayArray_lzq; // 0x58
public static string[][] stringArrayArray_lzr; // 0x5C
public static string[][] stringArrayArray_lzs; // 0x60
public static string[][] stringArrayArray_lzt; // 0x64
public static string[][] stringArrayArray_lzu; // 0x68
public static string[][] stringArrayArray_lzv; // 0x6C
public string[][][] stringArrayArrayArray_lzw; // 0xD4
public static sbyte BOX_BAG; // 0x70
public static sbyte BAG_BOX; // 0x71
public static sbyte BOX_BODY; // 0x72
public static sbyte BODY_BOX; // 0x73
public static sbyte BAG_BODY; // 0x74
public static sbyte BODY_BAG; // 0x75
public static sbyte BAG_PET; // 0x76
public static sbyte PET_BAG; // 0x77
public int hasUse; // 0xD8
public int hasUseBag; // 0xDC
public int currentListLength; // 0xE0
public int[] intArray_mai; // 0xE4
public static int[] intArray_maj; // 0x78
public static int[] intArray_mak; // 0x7C
public static int[] intArray_mal; // 0x80
public static int[] intArray_mam; // 0x84
public static int[] intArray_man; // 0x88
public static int[] intArray_mao; // 0x8C
public static int[] intArray_maq; // 0x90
public static int[] intArray_mar; // 0x94
public static int[] intArray_mas; // 0x98
public static int[][] intArrayArray_mat; // 0x9C
public static int[][] intArrayArray_mau; // 0xA0
public static int[][] intArrayArray_mav; // 0xA4
public Item currItem; // 0xE8
public Clan currClan; // 0xEC
public ClanMessage currMess; // 0xF0
public Member currMem; // 0xF4
public Clan[] clans; // 0xF8
public MyVector member; // 0xFC
public MyVector myMember; // 0x100
public MyVector logChat; // 0x104
public MyVector vPlayerMenu; // 0x108
public MyVector vFriend; // 0x10C
public MyVector vMyGD; // 0x110
public MyVector vFriendGD; // 0x114
public MyVector vTop; // 0x118
public MyVector vEnemy; // 0x11C
public MyVector vFlag; // 0x120
public MyVector vPlayerMenu_id; // 0x124
public Command cmdClose; // 0x128
public static bool CanNapTien; // 0xA8
public static int WIDTH_PANEL; // 0xAC
public int position; // 0x12C
public string playerChat; // 0x130
public Dictionary<string, ChatChannelEntry> channelsByName; // 0x134
public Char charMenu; // 0x138
public bool isThachDau; // 0x13C
public int typeShop; // 0x140
public int xScroll; // 0x144
public int yScroll; // 0x148
public int wScroll; // 0x14C
public int hScroll; // 0x150
public ChatPopup cp; // 0x154
public int idIcon; // 0x158
public int[] intArray_mcc; // 0x15C
public int timeShow; // 0x160
public bool isBoxClan; // 0x164
public int w; // 0x168
public int pa; // 0x16C
public int selected; // 0x170
public int cSelected; // 0x174
public int newSelected; // 0x178
public bool isClanOption; // 0x17C
public bool isSearchClan; // 0x17D
public bool isMessage; // 0x17E
public bool isViewMember; // 0x17F
public const int TYPE_MAIN = 0;
public const int TYPE_SHOP = 1;
public const int TYPE_BOX = 2;
public const int TYPE_ZONE = 3;
public const int TYPE_MAP = 4;
public const int TYPE_CLANS = 5;
public const int TYPE_INFOMATION = 6;
public const int TYPE_BODY = 7;
public const int TYPE_MESS = 8;
public const int TYPE_ARCHIVEMENT = 9;
public const int PLAYER_MENU = 10;
public const int TYPE_FRIEND = 11;
public const int TYPE_COMBINE = 12;
public const int TYPE_GIAODICH = 13;
public const int TYPE_MAPTRANS = 14;
public const int TYPE_TOP = 15;
public const int TYPE_ENEMY = 16;
public const int TYPE_KIGUI = 17;
public const int TYPE_FLAG = 18;
public const int TYPE_OPTION = 19;
public const int TYPE_ACCOUNT = 20;
public const int TYPE_PET_MAIN = 21;
public const int TYPE_AUTO = 22;
public const int TYPE_GAMEINFO = 23;
public const int TYPE_GAMEINFOSUB = 24;
public const int TYPE_SPEACIALSKILL = 25;
public int pointerDownTime; // 0x180
public int pointerDownFirstX; // 0x184
public int[] intArray_mdq; // 0x188
public bool pointerIsDowning; // 0x18C
public bool isDownWhenRunning; // 0x18D
public bool wantUpdateList; // 0x18E
public int waitToPerform; // 0x190
public int cmRun; // 0x194
public int keyTouchLock; // 0x198
public int keyToundGD; // 0x19C
public int keyTouchCombine; // 0x1A0
public int keyTouchMapButton; // 0x1A4
public int indexMouse; // 0x1A8
public bool justRelease; // 0x1AC
public int keyTouchTab; // 0x1B0
public int nTableItem; // 0x1B4
public string[][] stringArrayArray_mee; // 0x1B8
public string clanInfo; // 0x1BC
public string clanReport; // 0x1C0
public bool isHaveClan; // 0x1C4
public Scroll scroll; // 0x1C8
public int cmvx; // 0x1CC
public int cmdx; // 0x1D0
public bool isSelectPlayerMenu; // 0x1D4
public string[] stringArray_mem; // 0x1D8
public static string log; // 0xB0
public int tt; // 0x1DC
public int currentButtonPress; // 0x1E0
public static long[] longArray_meq; // 0xB4
public int[] intArray_mer; // 0x1E4
public string[] stringArray_mes; // 0x1E8
public string serverMessage; // 0x1EC
public string[] stringArray_meu; // 0x1F0
public static int[] intArray_mev; // 0xB8
public static int[] intArray_mew; // 0xBC
public int sellectInventory; // 0x1F4
public Item itemInvenNew; // 0x1F8
public Effect eBanner; // 0x1FC
public static SpritePart screenTab6; // 0xC0
public bool isUp; // 0x200
public int compare; // 0x204
public static string strWantToBuy; // 0xC4
public int xstart; // 0x208
public int ystart; // 0x20C
public int popupW; // 0x210
public int popupH; // 0x214
public int cmySK; // 0x218
public int cmtoYSK; // 0x21C
public int cmdySK; // 0x220
public int cmvySK; // 0x224
public int cmyLimSK; // 0x228
public int popupY; // 0x22C
public int popupX; // 0x230
public int isborderIndex; // 0x234
public int isselectedRow; // 0x238
public int indexSize; // 0x23C
public int indexTitle; // 0x240
public int indexSelect; // 0x244
public int indexRow; // 0x248
public int indexRowMax; // 0x24C
public int indexMenu; // 0x250
public int columns; // 0x254
public int rows; // 0x258
public int inforX; // 0x25C
public int inforY; // 0x260
public int inforW; // 0x264
public int inforH; // 0x268
public int yPaint; // 0x26C
public int xMap; // 0x270
public int yMap; // 0x274
public int xMapTask; // 0x278
public int yMapTask; // 0x27C
public int xMove; // 0x280
public int yMove; // 0x284
public static bool isPaintMap; // 0xC8
public bool isClose; // 0x288
public int infoSelect; // 0x28C
public static MyVector vGameInfo; // 0xCC
public static string[] stringArray_mgo; // 0xD0
public bool isViewChatServer; // 0x290
public int currInfoItem; // 0x294
public Char charInfo; // 0x298
public bool isChangeZone; // 0x29C
public bool isKiguiXu; // 0x29D
public bool isKiguiLuong; // 0x29E
public int delayKigui; // 0x2A0
public sbyte combineSuccess; // 0x2A4
public int idNPC; // 0x2A8
public int xS; // 0x2AC
public int yS; // 0x2B0
public int rS; // 0x2B4
public int angleS; // 0x2B8
public int angleO; // 0x2BC
public int iAngleS; // 0x2C0
public int iDotS; // 0x2C4
public int speed; // 0x2C8
public int[] intArray_mhg; // 0x2CC
public int[] intArray_mhh; // 0x2D0
public int[] intArray_mhi; // 0x2D4
public int[] intArray_mhj; // 0x2D8
public int time; // 0x2DC
public int typeCombine; // 0x2E0
public int countUpdate; // 0x2E4
public int countR; // 0x2E8
public int countWait; // 0x2EC
public bool isSpeedCombine; // 0x2F0
public bool isCompleteEffCombine; // 0x2F1
public bool isPaintCombine; // 0x2F2
public bool isDoneCombine; // 0x2F3
public short iconID1; // 0x2F4
public short iconID2; // 0x2F6
public short iconID3; // 0x2F8
public short[] shortArray_mhw; // 0x2FC
public string[][] stringArrayArray_mhx; // 0x300
public static int[] intArray_mhy; // 0xD4
public static int nsize; // 0xD8
public const sbyte COLOR_WHITE = 0;
public const sbyte COLOR_GREEN = 1;
public const sbyte COLOR_PURPLE = 2;
public const sbyte COLOR_ORANGE = 3;
public const sbyte COLOR_BLUE = 4;
public const sbyte COLOR_YELLOW = 5;
public const sbyte COLOR_RED = 6;
public const sbyte COLOR_BLACK = 7;
public static int[][] intArrayArray_mii; // 0xDC
public const int color_item_white = 15987701;
public const int color_item_green = 2786816;
public const int color_item_purple = 7078041;
public const int color_item_orange = 12537346;
public const int color_item_blue = 1269146;
public const int color_item_yellow = 13279744;
public const int color_item_red = 11599872;
public const int color_item_black = 2039326;
public Image imgo_0; // 0x304
public Image imgo_1; // 0x308
public Image imgo_2; // 0x30C
public Image imgo_3; // 0x310
public MyVector ll_miw; // 0x314
public static string[] stringArray_mix; // 0xE0
public static int numItem; // 0xE4

// Methods

// RVA: 0x22DE20 Offset: 0x22CA20 VA: 0x1022DE20
public void init() {
    type = 21;
    stringArrayArray_lzv = GameCanvas.panel2 == null ? mResources.stringArrayArray_lcu : mResources.stringArrayArray_lcv;
    stringArrayArrayArray_lzw[21] = stringArrayArray_lzv;
    Char chr = Char.GetChar();
    if (chr.planet == 1)
    {
        stringArray_mem = new string[] { mResources.follow, mResources.defend, mResources.attack, mResources.gohome, mResources.fusion, mResources.fusionForever };
    }
    else
    {
        stringArray_mem = new string[] { mResources.follow, mResources.defend, mResources.attack, mResources.gohome, mResources.fusion };
    }
    SetIndex(2);
    if (currentTabIndex == 0)
    {
        getCurrClanOtion();
    }
    if (currentTabIndex == 1)
    {
        doFireEnemy();
    }
    if (currentTabIndex == 2)
    {
        updateKeyBoxBag(true);
    }
}

// RVA: 0x21C320 Offset: 0x21AF20 VA: 0x1021C320 Slot: 5
public void onChatFromMe(string a, string b) {
    if (chatTField.tfChat.text == null || chatTField.tfChat.text.Equals(string.Empty) || a.Equals(string.Empty))
    {
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.input_clan_name))
    {
        TopNotifyBanner.Start();
        chatTField.isShow = false;
        Service.GetInstance().getImgByName(a);
        return;
    }
    if (chatTField.strChat.Equals(stringArray_mix[0]))
    {
        try
        {
            int parsed = int.Parse(chatTField.tfChat.text);
            chatTField.isShow = false;
            chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
            currClan = null;
            numItem = parsed;
            TopNotifyBanner.Start();
            Service.GetInstance().checkMMove(parsed);
        }
        catch (Exception)
        {
            GameCanvas.ShowInfo("ClanID Không Hợp Lệ. Vui Lòng Nhập Lại!");
            return;
        }
        return;
    }
    if (chatTField.strChat.Equals(mResources.chat_clan))
    {
        TopNotifyBanner.Start();
        chatTField.isShow = false;
        Service.GetInstance().clanMessage(0, a, -1);
        return;
    }
    if (chatTField.strChat.Equals(mResources.input_clan_name_to_create))
    {
        if (chatTField.tfChat.text == string.Empty)
        {
            GameScr.ds_hvx.HandleSystemMessage(mResources.clan_name_blank, 0);
            return;
        }
        if (tabIcon == null)
        {
            tabIcon = new TabClanIcon();
        }
        tabIcon.text = chatTField.tfChat.text;
        tabIcon.SetVisible(false);
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.input_clan_slogan))
    {
        if (chatTField.tfChat.text == string.Empty)
        {
            GameScr.ds_hvx.HandleSystemMessage(mResources.clan_slogan_blank, 0);
            return;
        }
        Char chSlogan = Char.GetChar();
        if (chSlogan != null && chSlogan.clan != null)
        {
            Service.GetInstance().clanAction(4, chSlogan.clan.imgID, chatTField.tfChat.text);
        }
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.input_Inventory_Pass))
    {
        try
        {
            int parsed = int.Parse(chatTField.tfChat.text);
            chatTField.isShow = false;
            chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
            closePanel();
            string s = chatTField.tfChat.text;
            if (s.Length != 6 || s.Equals(string.Empty))
            {
                GameCanvas.ShowInfo(mResources.input_Inventory_Pass_wrong);
                return;
            }
            Service.GetInstance().requestBagImage(parsed);
            chatTField.isShow = false;
            chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
            closePanel();
        }
        catch (Exception)
        {
            GameCanvas.ShowInfo(mResources.ALERT_PRIVATE_PASS_2);
            return;
        }
        return;
    }
    if (chatTField.strChat.Equals(mResources.world_channel_5_luong))
    {
        string s = chatTField.tfChat.text;
        if (s.Equals(string.Empty))
        {
            return;
        }
        Service.GetInstance().addFriend(s);
        chatTField.isShow = false;
        closePanel();
        return;
    }
    if (chatTField.strChat.Equals(mResources.chat_player))
    {
        chatTField.isShow = false;
        ChatLine line = null;
        if (type == 8 && logChat != null && currInfoItem >= 0 && currInfoItem < logChat.Size())
        {
            line = (ChatLine)logChat.Get(currInfoItem);
        }
        else if (type == 0xb && vFriend != null && currInfoItem >= 0 && currInfoItem < vFriend.Size())
        {
            line = (ChatLine)vFriend.Get(currInfoItem);
        }
        if (line == null || line.sender == null || Char.GetChar() == null || line.sender.cID == Char.GetChar().cID)
        {
            return;
        }
        Service.GetInstance().chatToPlayer(a, line.sender.cID);
        return;
    }
    if (chatTField.strChat.Equals(mResources.input_quantity_to_trade))
    {
        int parsed;
        try
        {
            parsed = int.Parse(chatTField.tfChat.text);
        }
        catch (Exception)
        {
            GameCanvas.ShowInfo(mResources.input_quantity_wrong);
            chatTField.isShow = false;
            chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
            return;
        }
        if (currItem == null || parsed < 1 || currItem.quantity < parsed)
        {
            GameCanvas.ShowInfo(mResources.input_quantity_wrong);
        }
        else
        {
            currItem.isSelect = true;
            Item ni = new Item();
            ni.template = currItem.template;
            ni.quantity = parsed;
            ni.indexUI = currItem.indexUI;
            ni.itemOption = currItem.itemOption;
            GameCanvas.panel.vMyGD.Add(ni);
            Service.GetInstance().giaodich(2, -1, (sbyte)ni.indexUI, ni.quantity);
        }
        chatTField.isShow = false;
        chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
        return;
    }
    if (chatTField.strChat == mResources.input_money_to_trade)
    {
        int parsed;
        try
        {
            parsed = int.Parse(chatTField.tfChat.text);
        }
        catch (Exception)
        {
            GameCanvas.ShowInfo(mResources.input_money_wrong);
            chatTField.isShow = false;
            chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
            return;
        }
        Char chr = Char.GetChar();
        if ((long)parsed <= chr.xu)
        {
            moneyGD = parsed;
            Service.GetInstance().giaodich(2, -1, -1, parsed);
        }
        else
        {
            GameCanvas.ShowInfo(mResources.not_enough_money);
        }
        chatTField.isShow = false;
        chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
        return;
    }
    if (chatTField.strChat.Equals(mResources.kiguiXuchat))
    {
        try
        {
            Service svc = Service.GetInstance();
            int parsed = int.Parse(chatTField.tfChat.text);
            svc.kigui(0, currItem.itemId, 0, parsed, 1);
        }
        catch (Exception)
        {
            GameCanvas.ShowInfo(mResources.input_money_wrong);
            chatTField.isShow = false;
            return;
        }
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.kiguiXuchat + " "))
    {
        try
        {
            Service svc = Service.GetInstance();
            int parsed = int.Parse(chatTField.tfChat.text);
            svc.kigui(0, currItem.itemId, 0, parsed, currItem.quantilyToBuy);
        }
        catch (Exception)
        {
            GameCanvas.ShowInfo(mResources.input_money_wrong);
            chatTField.isShow = false;
            return;
        }
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.kiguiLuongchat))
    {
        confirmBuyRuby(0);
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.kiguiLuongchat + "  "))
    {
        confirmBuyRuby(1);
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.input_quantity + " "))
    {
        int parsed;
        if (currItem == null || !int.TryParse(chatTField.tfChat.text, out parsed) || parsed < 1 || currItem.quantity < parsed)
        {
            GameCanvas.ShowInfo(mResources.input_quantity_wrong);
            return;
        }
        currItem.quantilyToBuy = parsed;
        isKiguiXu = true;
        chatTField.isShow = false;
        return;
    }
    if (chatTField.strChat.Equals(mResources.input_quantity + "  "))
    {
        int parsed;
        if (currItem == null || !int.TryParse(chatTField.tfChat.text, out parsed) || parsed < 1 || currItem.quantity < parsed)
        {
            GameCanvas.ShowInfo(mResources.input_quantity_wrong);
            return;
        }
        currItem.quantilyToBuy = parsed;
        isKiguiLuong = true;
        chatTField.isShow = false;
        return;
    }
}

// RVA: 0x234630 Offset: 0x233230 VA: 0x10234630
public void setTypeMapTrans() {
    if (!isPaintMap)
    {
        return;
    }
    if (TileMap.lastPlanetId != TileMap.planetID)
    {
        Res.Log("LOAD TAM HINH");
        Image.Release(imgMap);
        imgMap = GameCanvas.LoadImageX(string.Concat("/img/map", TileMap.planetID.ToString(), ".png"));
        TileMap.lastPlanetId = TileMap.planetID;
    }
    cmxMap = GetIntValueAlt() - wScroll / 2;
    pa1 = cmxMap;
    int tmpY = 220 - hScroll;
    int scroll_arg = GetScrollValue() - hScroll / 2;
    cmyMap = scroll_arg;
    int tmpX = 250 - wScroll;
    pa2 = scroll_arg;
    cmxMapLim = tmpX;
    cmyMapLim = tmpY;
    if (cmxMapLim < 0)
    {
        cmxMapLim = 0;
    }
    if (cmyMapLim < 0)
    {
        cmyMapLim = 0;
    }
    int idx = 0;
    bool found = false;
    while (true)
    {
        int[] row = intArrayArray_mat[TileMap.planetID];
        if (row.Length <= idx)
        {
            break;
        }
        if (TileMap.mapID == row[idx])
        {
            found = true;
            break;
        }
        idx++;
    }
    if (found)
    {
        xMove = intArrayArray_mau[TileMap.planetID][idx] + xScroll;
        yMove = yScroll + 5 + intArrayArray_mav[TileMap.planetID][idx];
    }
    xMap = xScroll + GetIntValueAlt();
    yMap = yScroll + GetScrollValue();
    xMapTask = xScroll + GetIntValue();
    yMapTask = yScroll + GetMaxScroll();
}

// RVA: 0x2318F0 Offset: 0x2304F0 VA: 0x102318F0
public void setTypeHook() { moveCamera(); }

// RVA: 0x22C820 Offset: 0x22B420 VA: 0x1022C820
public void setTypeKiGuiOnly() {
    type = 17;
    SetIndex(1);
    updateKey();
    typeShop = 2;
    currentTabIndex = 0;
}

// RVA: 0x236920 Offset: 0x235520 VA: 0x10236920
public void paintPotential(mGraphics a) {
    a.SetGray(0xff0000);
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    Char ch0 = Char.GetChar();
    int count = ch0.nClass.skillTemplates.Length + 6;
    if (count < 1)
    {
        paintScrollArrows(a);
        return;
    }
    for (int i = 0; i < count; i++)
    {
        int rowX = xScroll + 0x1a;
        int rowH = ITEM_HEIGHT;
        int rowW = wScroll - 0x1a;
        int rowY = ITEM_HEIGHT * i + yScroll;
        if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy)
        {
            int color = 0xe7dfd2;
            if (i == selected)
            {
                color = 0xf9ff4a;
            }
            a.SetGray(color);
            if (i == 5)
            {
                int color2 = 0xffd084;
                if (selected == 5)
                {
                    color2 = 0xfffb84;
                }
                a.SetGray(color2);
            }
            a.FillRect(rowX, rowY, rowW, rowH - 1);
            a.DrawImageCentered(GameScr.dl_huz, xScroll, rowY, 0);
            if (i == 0)
            {
                SmallImage.PaintPart(a, 0x237, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                string[] arr = new string[5];
                arr[0] = mResources.HP;
                arr[1] = " ";
                arr[2] = mResources.root;
                arr[3] = ": ";
                Char ch = Char.GetChar();
                arr[4] = NinjaUtil.getDate2(ch.statPoint2);
                string text = string.Concat(arr);
                mFont.tahoma_7b_blue.drawString(a, text, rowX + 5, rowY + 2, 0);
                string[] arr2 = new string[7];
                Char ch2 = Char.GetChar();
                int val = ch2.statPoint2 + 1000;
                arr2[0] = NinjaUtil.getDate2(val);
                arr2[1] = " ";
                arr2[2] = mResources.potential;
                arr2[3] = ": ";
                arr2[4] = mResources.increase;
                arr2[5] = " ";
                Char ch3 = Char.GetChar();
                arr2[6] = ch3.hpFrom1000TiemNang.ToString();
                string text2 = string.Concat(arr2);
                mFont.tahoma_7_green2.drawString(a, text2, rowX + 5, rowY + 0xd, 0);
            }
            else if (i == 1)
            {
                SmallImage.PaintPart(a, 0x239, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                string[] arr = new string[5];
                arr[0] = mResources.KI;
                arr[1] = " ";
                arr[2] = mResources.root;
                arr[3] = ": ";
                Char ch = Char.GetChar();
                arr[4] = NinjaUtil.getDate2(ch.statPoint3);
                string text = string.Concat(arr);
                mFont.tahoma_7b_blue.drawString(a, text, rowX + 5, rowY + 2, 0);
                string[] arr2 = new string[7];
                Char ch2 = Char.GetChar();
                int val = ch2.statPoint3 + 1000;
                arr2[0] = NinjaUtil.getDate2(val);
                arr2[1] = " ";
                arr2[2] = mResources.potential;
                arr2[3] = ": ";
                arr2[4] = mResources.increase;
                arr2[5] = " ";
                Char ch3 = Char.GetChar();
                arr2[6] = ch3.mpFrom1000TiemNang.ToString();
                string text2 = string.Concat(arr2);
                mFont.tahoma_7_green2.drawString(a, text2, rowX + 5, rowY + 0xd, 0);
            }
            else if (i == 2)
            {
                SmallImage.PaintPart(a, 0x238, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                string[] arr = new string[5];
                arr[0] = mResources.hit_point;
                arr[1] = " ";
                arr[2] = mResources.root;
                arr[3] = ": ";
                Char ch = Char.GetChar();
                arr[4] = NinjaUtil.getDate2(ch.statPoint1);
                string text = string.Concat(arr);
                mFont.tahoma_7b_blue.drawString(a, text, rowX + 5, rowY + 2, 0);
                string[] arr2 = new string[7];
                Char ch2 = Char.GetChar();
                int val = ch2.statPoint1 * 100;
                arr2[0] = NinjaUtil.getDate2(val);
                arr2[1] = " ";
                arr2[2] = mResources.potential;
                arr2[3] = ": ";
                arr2[4] = mResources.increase;
                arr2[5] = " ";
                Char ch3 = Char.GetChar();
                arr2[6] = ch3.damFrom1000TiemNang.ToString();
                string text2 = string.Concat(arr2);
                mFont.tahoma_7_green2.drawString(a, text2, rowX + 5, rowY + 0xd, 0);
            }
            else if (i == 3)
            {
                SmallImage.PaintPart(a, 0x2d1, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                string[] arr = new string[5];
                arr[0] = mResources.armor;
                arr[1] = " ";
                arr[2] = mResources.root;
                arr[3] = ": ";
                Char ch = Char.GetChar();
                arr[4] = NinjaUtil.getDate2(ch.statPoint4);
                string text = string.Concat(arr);
                mFont.tahoma_7b_blue.drawString(a, text, rowX + 5, rowY + 2, 0);
                string[] arr2 = new string[7];
                Char ch2 = Char.GetChar();
                int val = (ch2.statPoint4 + 5) * 100000;
                arr2[0] = NinjaUtil.getDate2(val);
                arr2[1] = " ";
                arr2[2] = mResources.potential;
                arr2[3] = ": ";
                arr2[4] = mResources.increase;
                arr2[5] = " ";
                Char ch3 = Char.GetChar();
                arr2[6] = ch3.defFrom1000TiemNang.ToString();
                string text2 = string.Concat(arr2);
                mFont.tahoma_7_green2.drawString(a, text2, rowX + 5, rowY + 0xd, 0);
            }
            else if (i == 4)
            {
                SmallImage.PaintPart(a, 0x2cf, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                string[] arr = new string[6];
                arr[0] = mResources.critical;
                arr[1] = " ";
                arr[2] = mResources.root;
                arr[3] = ": ";
                Char ch = Char.GetChar();
                arr[4] = ch.statPoint5.ToString();
                arr[5] = "%";
                string text = string.Concat(arr);
                Char ch2 = Char.GetChar();
                uint idx = (uint)ch2.statPoint5;
                if (Panel.longArray_meq.Length - 1 < (int)idx)
                {
                    idx = (uint)(Panel.longArray_meq.Length - 1);
                }
                long longVal = Panel.longArray_meq[idx];
                mFont.tahoma_7b_blue.drawString(a, text, rowX + 5, rowY + 2, 0);
                string[] arr2 = new string[7];
                arr2[0] = Res.FormatLong(longVal);
                arr2[1] = " ";
                arr2[2] = mResources.potential;
                arr2[3] = ": ";
                arr2[4] = mResources.increase;
                arr2[5] = " ";
                Char ch3 = Char.GetChar();
                arr2[6] = ch3.criticalFrom1000Tiemnang.ToString();
                string text2 = string.Concat(arr2);
                mFont.tahoma_7_green2.drawString(a, text2, rowX + 5, rowY + 0xd, 0);
            }
            else if (i == 5)
            {
                if (Panel.specialInfo == null)
                {
                    mFont.tahoma_7_green2.drawString(a, string.Empty, rowX + 5, rowY + 8, 0);
                }
                else if (((SkinModModule)(object)SkinModModule.instance).partNameMap != null)
                {
                    SmallImage.PaintPart(a, ((SkinModModule)(object)SkinModModule.instance).partNameMap.kce, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                    string[] lines = mFont.tahoma_7.WrapText(((SkinModModule)(object)SkinModModule.instance).partNameMap.kcf, 0x78);
                    for (int j = 0; j < lines.Length; j++)
                    {
                        mFont.tahoma_7_green2.drawString(a, lines[j], rowX + 5, j * 0xb + rowY + 2, 0);
                    }
                }
                else
                {
                    SmallImage.PaintPart(a, Panel.spearcialImage, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                    string[] lines = mFont.tahoma_7.WrapText(Panel.specialInfo, 0x78);
                    for (int j = 0; j < lines.Length; j++)
                    {
                        mFont.tahoma_7_green2.drawString(a, lines[j], rowX + 5, j * 0xb + rowY + 2, 0);
                    }
                }
            }
            else
            {
                int sIdx = i - 6;
                Char ch = Char.GetChar();
                SkillTemplate tmpl = ch.nClass.skillTemplates[sIdx];
                SmallImage.PaintPart(a, tmpl.iconId, xScroll + 0xc, rowY + 0xc, 0, GraphicsAnchors.anchorCenter);
                Char ch2 = Char.GetChar();
                Skill skill = ch2.GetSkillByTemplate(tmpl);
                if (skill == null)
                {
                    Skill skill0 = tmpl.skills[0];
                    string[] arr = new string[5];
                    arr[0] = mResources.need_upper;
                    arr[1] = " ";
                    arr[2] = Res.FormatLong(skill0.powRequire);
                    arr[3] = " ";
                    arr[4] = mResources.potential_to_learn;
                    string text = string.Concat(arr);
                    if (skill0.template.type == 0x18 || skill0.template.type == 0x19 || skill0.template.type == 0x1a)
                    {
                        string[] arrB = new string[5];
                        arrB[0] = mResources.need_upper;
                        arrB[1] = " ";
                        arrB[2] = Res.FormatLong(skill0.powRequire);
                        arrB[3] = " ";
                        arrB[4] = mResources.potential_to_learn_tuyetKi;
                        text = string.Concat(arrB);
                    }
                    mFont.tahoma_7b_green.drawString(a, tmpl.name, rowX + 5, rowY + 2, 0);
                    mFont.tahoma_7_green2.drawString(a, text, rowX + 5, rowY + 0xd, 0);
                }
                else
                {
                    mFont.tahoma_7b_blue.drawString(a, tmpl.name, rowX + 5, rowY + 2, 0);
                    string lvlText = string.Concat(mResources.level, ": ", skill.point.ToString());
                    mFont.tahoma_7_blue.drawString(a, lvlText, rowW + rowX - 5, rowY + 2, mFont.RIGHT);
                    if (skill.point == tmpl.maxPoint)
                    {
                        mFont.tahoma_7_green2.drawString(a, mResources.max_level_reach, rowX + 5, rowY + 0xd, 0);
                    }
                    else if (!skill.template.isSkillSpec())
                    {
                        Skill nextSkill = tmpl.skills[skill.point];
                        string[] arr = new string[9];
                        arr[0] = mResources.level;
                        arr[1] = " ";
                        int nextLvl = skill.point + 1;
                        arr[2] = nextLvl.ToString();
                        arr[3] = " ";
                        arr[4] = mResources.need;
                        arr[5] = " ";
                        arr[6] = Res.FormatLong(nextSkill.powRequire);
                        arr[7] = " ";
                        arr[8] = mResources.potential;
                        string text = string.Concat(arr);
                        mFont.tahoma_7_green2.drawString(a, text, rowX + 5, rowY + 0xd, 0);
                    }
                    else
                    {
                        string textA = string.Concat(mResources.proficiency, ": ");
                        int textX = mFont.tahoma_7_green2.GetTextWidthTrimmed(textA) + 5 + rowX;
                        int textY = rowY + 0xd;
                        mFont.tahoma_7_green2.drawString(a, textA, rowX + 5, textY, 0);
                        string textB = string.Concat("(", skill.strCurExp(), ")");
                        mFont.tahoma_7_green2.drawString(a, textB, rowW + rowX - 5, textY, mFont.RIGHT);
                        a.SetGray(0x6d646e);
                        a.FillRect(textX, rowY + 0x11, 0x32, 5);
                        a.SetGray(0xb6fd36);
                        a.FillRect(textX, rowY + 0x11, (skill.curExp * 0x32) / 1000, 5);
                    }
                }
            }
        }
    }
    paintScrollArrows(a);
}

// RVA: 0x22C870 Offset: 0x22B470 VA: 0x1022C870
public void setTabChatManager() {
    type = 7;
    SetIndex(1);
    updateKeyBoxBag(true);
    currentTabIndex = 0;
}

// RVA: 0x23EB40 Offset: 0x23D740 VA: 0x1023EB40
public void addChatMessage(mGraphics a) {
    string text = string.Concat("Top ", Char.GetChar().rank.ToString());
    mFont.tahoma_7_white.drawString(a, text, (W - 50) / 2 + X + 45, 2, mFont.CENTER);
    mFont.tahoma_7_yellow.drawString(a, mResources.potential_point, (W - 50) / 2 + X + 45, 14, mFont.CENTER);
    string money = string.Empty + NinjaUtil.getDate2(Char.GetChar().expPercent);
    int blink = 0;
    if (GameCanvas.gameTick % 20 >= 11)
    {
        blink = (GameCanvas.gameTick % 4) / 2;
    }
    mFont.tahoma_7_white.drawString(a, money, (W - 50) / 2 + 45 + X + blink, 26, mFont.CENTER);
    string money2 = string.Concat(mResources.active_point, ": ", NinjaUtil.getDate2(Char.GetChar().activePoint));
    int blink2 = 0;
    if (GameCanvas.gameTick % 20 >= 11)
    {
        blink2 = (GameCanvas.gameTick % 4) / 2;
    }
    mFont.tahoma_7_yellow.drawString(a, money2, (W - 50) / 2 + 45 + X + blink2, 38, mFont.CENTER);
}

// RVA: 0x234560 Offset: 0x233160 VA: 0x10234560
public void setTabPlayerMenu() {
  ITEM_HEIGHT = 0x18;
  GameScr task = GameScr.getNpcTask();
  int num1 = task.intArray_htf.Length;
  currentListLength = num1;
  cmtoY = 0;
  cmy = 0;
  cmyLim = ITEM_HEIGHT * num1 - hScroll;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  if (cmyLim < 0) {
    cmyLim = 0;
  }
}

// RVA: 0x2462B0 Offset: 0x244EB0 VA: 0x102462B0
public void setTypeFlag() {
    chatTField.strChat = stringArray_mix[0];
    chatTField.tfChat.hintText = stringArray_mix[1];
    chatTField.to = string.Empty;
    chatTField.isShow = true;
    chatTField.tfChat.isFocused = true;
    chatTField.tfChat.keyPressedAny(TField.TYPE_NUMERIC);
    if (!Main.isPC)
    {
        chatTField.startChat2(this, string.Empty);
    }
}

// RVA: 0x249960 Offset: 0x248560 VA: 0x10249960
public void addSkillDetail2(int a) {
    int local_8 = 0;
    string var3 = string.Empty;
    string var4;
    string var5;
    if (selected == 0) {
        local_8 = Char.GetChar().statPoint2 + 1000;
    }
    if (selected == 1) {
        local_8 = Char.GetChar().statPoint3 + 1000;
    }
    if (selected == 2) {
        local_8 = Char.GetChar().statPoint1 * Char.GetChar().expForOneAdd;
    }
    if (selected == 3) {
        local_8 = (Char.GetChar().statPoint4 + 5) * 100000;
    }
    string[] num1 = new string[7];
    num1[0] = var3;
    var3 = "|5|2|";
    num1[1] = var3;
    var3 = mResources.USE;
    num1[2] = var3;
    var3 = " ";
    num1[3] = var3;
    var3 = local_8.ToString();
    num1[4] = var3;
    var3 = " ";
    num1[5] = var3;
    var3 = mResources.potential;
    num1[6] = var3;
    var3 = string.Concat(num1);
    if (a == 0) {
        var4 = "\n|5|2|";
        var5 = mResources.to_gain_20hp;
    }
    else if (a == 1) {
        var4 = "\n|5|2|";
        var5 = mResources.to_gain_20mp;
    }
    else {
        if ((a != 2) && (a != 3)) goto LAB_10249d0e;
        var4 = "\n|5|2|";
        var5 = mResources.to_gain_1pow;
    }
    var3 = string.Concat(var3, var4, var5);
    LAB_10249d0e:
    currItem = null;
    intArray_mcc = null;
    charInfo = null;
    idIcon = -1;
    ChatPopup popup = new ChatPopup();
    cp = popup;
    SetNamedEntity(cp, var3);
}

// RVA: 0x231A10 Offset: 0x230610 VA: 0x10231A10
public void setTypePlayerMenu(Char a) {
    type = 13;
    stringArrayArrayArray_lzw[13] = stringArrayArray_lzu;
    isLock = false;
    isFriendLock = false;
    isAccept = false;
    vMyGD.removeAllElements();
    vFriendGD.removeAllElements();
    moneyGD = 0;
    friendMoneyGD = 0;
    if (GameCanvas.w > WIDTH_PANEL * 2)
    {
        MainGameScreen created = new MainGameScreen();
        GameCanvas.panel2 = (Panel)(object)created;
        GameCanvas.panel2.type = 13;
        GameCanvas.panel2.stringArrayArrayArray_lzw[type] = new string[][] { mResources.stringArray_lgq };
        GameCanvas.panel2.SetIndex(1);
        GameCanvas.panel2.initGiaoDichList(false);
        ((Panel)(object)GameCanvas.panel).stringArrayArrayArray_lzw[type] = new string[][] { mResources.stringArray_lgm, mResources.stringArray_lgp };
        GameCanvas.panel2.show();
        GameCanvas.panel2.charMenu = a;
    }
    if (Equals(GameCanvas.panel))
    {
        SetIndex(0);
    }
    if (currentTabIndex == 0)
    {
        updateKeyBoxBag(true);
    }
    if (currentTabIndex == 1)
    {
        initGiaoDichList(true);
    }
    if (currentTabIndex == 2)
    {
        initGiaoDichList(false);
    }
    charMenu = a;
}

// RVA: 0x2322C0 Offset: 0x230EC0 VA: 0x102322C0
public void setTypeFriend() {
    if (currentTabIndex == 0)
    {
        moveCamera();
        int saved = selected;
        keyTouchCombine = -1;
        if (saved == vItemCombine.Size())
        {
            if (GameCanvas.isPointerDown)
            {
                GameCanvas.isPointerDown = false;
                keyTouchCombine = 1;
            }
        }
    }
    if (currentTabIndex == 1)
    {
        moveCamera();
    }
}

// RVA: 0x22CF20 Offset: 0x22BB20 VA: 0x1022CF20
public void SetType(sbyte a) {
    int num1;
    int num2;
    type = 0xf;
    SetIndex(0);
    ITEM_HEIGHT = 0x18;
    selected = -(GameCanvas.isTouch != false ? 1 : 0);
    num1 = vTop.Size();
    currentListLength = num1;
    num2 = ITEM_HEIGHT * num1 - hScroll;
    cmyLim = num2;
    if (num2 < 0) {
        cmyLim = 0;
    }
    num2 = intArray_lxg[currentTabIndex];
    cmtoY = num2;
    cmy = num2;
    if (num2 < 0) {
        cmtoY = 0;
        cmy = 0;
    }
    if (cmyLim < cmy) {
        cmtoY = cmyLim;
        cmy = cmyLim;
    }
    if (num1 + -1 < selected) {
        selected = num1 + -1;
    }
    cmtoX = 0;
    cmx = 0;
    isThachDau = a != '\0';
}

// RVA: 0x235810 Offset: 0x234410 VA: 0x10235810
public void addItemDetail(mGraphics a) {
    int clipH = a.getClipY();
    int transX = a.GetTranslateX();
    a.Translate(-clipH, mGraphics.addYWhenOpenKeyBoard - transX);
    a.Translate(-cmx, 0);
    a.Translate(X, Y);
    if (GameCanvas.panel.combineSuccess != -1)
    {
        if (Equals(GameCanvas.panel))
        {
            paintClans(a);
        }
        if (GameCanvas.panel.type != 0 && GameCanvas.panel.currentTabIndex != 1)
        {
            return;
        }
    }
    GameCanvas.paintz.DrawBoxSmall(X, Y, W, H, a);
    try
    {
        paintPanelHeader(a);
    }
    catch (System.Exception)
    {
    }
    paintBottomMoneyInfo(a);
    paintPanelTitle(a);
    switch (type)
    {
        case 0:
            if (currentTabIndex == 0)
            {
                paintTaskInfo(a);
            }
            if (currentTabIndex == 1)
            {
                paintOverlayHook(a);
            }
            if (currentTabIndex == 2)
            {
                paintPotential(a);
            }
            if (currentTabIndex == 3)
            {
                if (stringArrayArray_lzf.Length == 4)
                {
                    paintChatPlayer(a);
                }
                else
                {
                    paintClanChat(a);
                }
            }
            if (currentTabIndex == 4)
            {
                paintChatPlayer(a);
            }
            break;
        case 1:
            paintShop(a);
            break;
        case 2:
            if (currentTabIndex == 0)
            {
                paintDefaultBody(a);
            }
            if (currentTabIndex == 1)
            {
                paintOverlayHook(a);
            }
            break;
        case 3:
            paintZoneList(a);
            break;
        case 4:
            paintWorldMap(a);
            break;
        case 7:
            paintOverlayHook(a);
            break;
        case 8:
            paintMessageLog(a);
            break;
        case 9:
            paintArchivement(a);
            break;
        case 10:
            paintPlayerMenu(a);
            break;
        case 11:
            paintFriendList(a);
            break;
        case 12:
            if (currentTabIndex == 0)
            {
                paintInventory(a);
            }
            if (currentTabIndex == 1)
            {
                paintOverlayHook(a);
            }
            break;
        case 13:
            if (currentTabIndex == 0)
            {
                if (Equals(GameCanvas.panel))
                {
                    paintOverlayHook(a);
                }
                else
                {
                    paintGiaoDich(a, false);
                }
            }
            if (currentTabIndex == 1)
            {
                paintGiaoDich(a, true);
            }
            if (currentTabIndex == 2)
            {
                paintGiaoDich(a, false);
            }
            break;
        case 14:
            paintMapTransList(a);
            break;
        case 15:
            paintTopList(a);
            break;
        case 16:
            paintTopInfo(a);
            break;
        case 17:
            paintShop(a);
            break;
        case 18:
            paintFlagChange(a);
            break;
        case 19:
            paintOptionList(a);
            break;
        case 20:
            addLogMessage(a);
            break;
        case 21:
            if (currentTabIndex == 0)
            {
                paintCombine(a);
            }
            if (currentTabIndex == 1)
            {
                addFriend(a);
            }
            if (currentTabIndex == 2)
            {
                paintOverlayHook(a);
            }
            break;
        case 23:
            paintGameInfo(a);
            break;
        case 24:
            a.setClip(xScroll, yScroll, wScroll, hScroll);
            a.Translate(0, -cmy);
            for (int i = 0; i < Panel.stringArray_mgo.Length; i++)
            {
                int y = i * 15 + yScroll;
                if (y - cmy <= hScroll + yScroll && y - cmy >= yScroll - ITEM_HEIGHT)
                {
                    mFont.tahoma_7b_dark.drawString(a, Panel.stringArray_mgo[i], xScroll + 5, y + 6, mFont.LEFT);
                }
            }
            paintScrollArrows(a);
            break;
        case 25:
            paintSpecialSkill(a);
            break;
    }
    GameScr.preparePaintClip(a);
    paintItemBodyBagInfo(a);
    if (cmtoX == cmx)
    {
        if (!GameCanvas.menu.showMenu)
        {
            cmdClose.paint(a);
        }
    }
    if (tabIcon != null && tabIcon.isShow)
    {
        tabIcon.paintIcon(a);
    }
    int clipH2 = a.getClipY();
    int transX2 = a.GetTranslateX();
    a.Translate(-clipH2, -transX2);
    a.Translate(X, Y);
    a.Translate(-cmx, 0);
    return;
}

// RVA: 0x217270 Offset: 0x215E70 VA: 0x10217270
static Panel()
{
    // Binary cctor 0x10217270: ~30 static fields; blob values from round3-gAB §4 (init-blobs-by-dat.json, keyed by .data slot).
    stringArray_lzi = new string[] { mResources.gameInfo, mResources.change_flag, mResources.change_zone, mResources.chat_world, mResources.account, mResources.option, mResources.change_account };
    stringArray_lzj = new string[] { GameCanvas.isPlaySound ? mResources.turnOffSound : mResources.turnOnSound, mResources.increase_vga, mResources.analog, (mGraphics.zoomLevel > 1) ? mResources.x1Screen : mResources.x2Screen };
    stringArray_lzk = new string[] { mResources.inventory_Pass, mResources.friend, mResources.enemy, mResources.msg, mResources.charger };
    stringArray_lzl = new string[] { mResources.useGem };
    graphics = 0;
    stringArrayArray_lzq = new string[][] { mResources.stringArray_lgl, mResources.stringArray_lgm };
    stringArrayArray_lzr = new string[][] { mResources.stringArray_lgn, mResources.stringArray_lgm };
    stringArrayArray_lzs = new string[][] { mResources.stringArray_lgr };
    stringArrayArray_lzt = new string[][] { mResources.stringArray_lgo };
    stringArrayArray_lzu = new string[][] { mResources.stringArray_lgm, mResources.stringArray_lgp, mResources.stringArray_lgq };
    stringArrayArray_lzv = mResources.stringArrayArray_lcu;
    BOX_BAG = 0;
    BAG_BOX = 1;
    BOX_BODY = 2;
    BODY_BOX = 3;
    BAG_BODY = 4;
    BODY_BAG = 5;
    BAG_PET = 6;
    PET_BAG = 7;
    intArray_maj = new int[] { 21, 0, 1, 2, 24, 3, 4, 5, 6, 27, 28, 29, 30, 42, 47, 46 };
    intArray_mak = new int[] { 39, 42, 105, 93, 61, 93, 142, 165, 210, 100, 165, 220, 233, 10, 125, 125 };
    intArray_mal = new int[] { 28, 60, 48, 96, 88, 131, 136, 95, 32, 200, 189, 167, 120, 110, 20, 20 };
    intArray_mam = new int[] { 22, 7, 8, 9, 25, 11, 12, 13, 10, 31, 32, 33, 34, 43 };
    intArray_man = new int[] { 55, 30, 93, 80, 24, 149, 219, 220, 233, 170, 148, 195, 148, 10 };
    intArray_mao = new int[] { 136, 84, 69, 34, 25, 42, 32, 110, 192, 70, 106, 156, 210, 57 };
    intArray_maq = new int[] { 23, 14, 15, 16, 26, 17, 18, 20, 19, 35, 36, 37, 38, 44 };
    intArray_mar = new int[] { 90, 95, 144, 234, 231, 122, 176, 158, 205, 54, 105, 159, 231, 27 };
    intArray_mas = new int[] { 10, 43, 20, 36, 69, 87, 112, 167, 160, 151, 173, 207, 194, 29 };
    intArrayArray_mat = new int[][] { intArray_maj, intArray_mam, intArray_maq };
    intArrayArray_mau = new int[][] { intArray_mak, intArray_man, intArray_mar };
    intArrayArray_mav = new int[][] { intArray_mal, intArray_mao, intArray_mas };
    CanNapTien = false;
    WIDTH_PANEL = 240;
    longArray_meq = new long[] { 50000000L, 250000000L, 1250000000L, 5000000000L, 15000000000L, 30000000000L, 45000000000L, 60000000000L, 75000000000L, 90000000000L, 110000000000L, 130000000000L, 150000000000L, 170000000000L };
    intArray_mev = new int[] { 2327248, 8982199, 16713222 };
    intArray_mew = new int[] { 4583423, 16719103, 16714764 };
    strWantToBuy = string.Empty;
    isPaintMap = true;
    vGameInfo = new MyVector("");
    intArray_mhy = new int[] { 2, 1, 1 };
    nsize = 1;
    intArrayArray_mii = new int[][] {
        new int[] { 16777215, 15000805, 13487823, 11711155, 9671828, 7895160 },
        new int[] { 61952, 58624, 52224, 45824, 39168, 32768 },
        new int[] { 13500671, 12058853, 10682572, 9371827, 7995545, 6684800 },
        new int[] { 16744192, 15037184, 13395456, 11753728, 10046464, 8404992 },
        new int[] { 37119, 33509, 28108, 24499, 21145, 17536 },
        new int[] { 16776192, 15063040, 12635136, 11776256, 10063872, 8290304 },
        new int[] { 16711680, 15007744, 13369344, 11730944, 10027008, 8388608 }
    };
    stringArray_mix = new string[] { "Nhập ClanID", "clanID" };
}

// RVA: 0x21F800 Offset: 0x21E400 VA: 0x1021F800 Slot: 7
public virtual void paintStatHeader(mGraphics a) {
    mFont font = mFont.tahoma_7_yellow;
    string text = string.Concat(new string[] { mResources.HP, ": ", Char.GetChar().cHP.ToString(), " / ", Char.GetChar().cMaxHP.ToString() });
    font.drawStringBorder(a, text, X + 0x3c, 2, mFont.LEFT, mFont.tahoma_7_grey);
    text = string.Concat(new string[] { mResources.KI, ": ", Char.GetChar().cMP.ToString(), " / ", Char.GetChar().cMaxMP.ToString() });
    font.drawStringBorder(a, text, X + 0x3c, 0xe, mFont.LEFT, mFont.tahoma_7_grey);
    text = string.Concat(new string[] { mResources.hit_point, ": ", Char.GetChar().attackPower.ToString(), ", ", mResources.critical, ": ", Char.GetChar().critRate.ToString(), "%" });
    font.drawStringBorder(a, text, X + 0x3c, 0x1a, mFont.LEFT, mFont.tahoma_7_grey);
    text = string.Concat(new string[] { mResources.giamsatthuong, ": ", Char.GetChar().damageReduceRate.ToString(), "%, ", mResources.critdame, ": ", Char.GetChar().critDameRate.ToString(), "%" });
    font.drawStringBorder(a, text, X + 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 8
public virtual void panelActionHook() { }

// RVA: 0x2318F0 Offset: 0x2304F0 VA: 0x102318F0 Slot: 9
public virtual void panelUpdateHook() { moveCamera(); }

// RVA: 0x23BE50 Offset: 0x23AA50 VA: 0x1023BE50
public void paintPanelTitle(mGraphics a) {
    if (type == 0x17 || type == 0x18)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.gameInfo, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0x14)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.account, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0x16)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.autoFunction, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0x13)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.option, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0x12)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.change_flag, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0xd && Equals(GameCanvas.panel2))
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.item_receive2, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0xc && GameCanvas.panel2 != null)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.UPGRADE, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0xb)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.friend, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0x10)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.enemy, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0xf)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, topName, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 2 && GameCanvas.panel2 != null)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.chest, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 9)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.achievement_mission, wScroll / 2 + xScroll, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 3)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.select_zone, TAB_W / 2 + startTabPos, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 0xe)
    {
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        mFont.tahoma_7b_dark.drawString(a, mResources.select_map, TAB_W / 2 + startTabPos, 0x3b, mFont.CENTER);
        return;
    }
    else if (type == 4)
    {
        mFont.tahoma_7b_dark.drawString(a, mResources.map, TAB_W / 2 + startTabPos, 0x3b, mFont.CENTER);
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        return;
    }
    else if (type == 7)
    {
        mFont.tahoma_7b_dark.drawString(a, mResources.trangbi, TAB_W / 2 + startTabPos, 0x3b, mFont.CENTER);
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        return;
    }
    else if (type == 0x11)
    {
        mFont.tahoma_7b_dark.drawString(a, mResources.kigui, TAB_W / 2 + startTabPos, 0x3b, mFont.CENTER);
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        return;
    }
    else if (type == 8)
    {
        mFont.tahoma_7b_dark.drawString(a, mResources.msg, TAB_W / 2 + startTabPos, 0x3b, mFont.CENTER);
        a.SetGray(0x165b56);
        a.FillRect(X + 1, 0x4e, W - 2, 1);
        return;
    }
    else if (type == 10)
    {
        mFont.tahoma_7b_dark.drawString(a, mResources.wat_do_u_want, TAB_W / 2 + startTabPos, 0x3b, mFont.CENTER);
        if (a != null)
        {
            a.SetGray(0x165b56);
            a.FillRect(X + 1, 0x4e, W - 2, 1);
            return;
        }
    }
    else
    {
        if (currentTabIndex == 3)
        {
            if (stringArrayArray_lzf.Length != 4)
            {
                a.Translate(-cmtoX, 0);
            }
        }
        int idx = 0;
        while (true)
        {
            if (stringArrayArray_lza.Length <= idx)
            {
                a.SetGray(0x165b56);
                a.FillRect(1, 0x4e, W - 2, 1);
                return;
                break;
            }
            int color = 0xfff0b0;
            if (idx == currentTabIndex)
            {
                color = 0x67d988;
            }
            a.SetGray(color);
            PopUp.paintPopUp(a, startTabPos + TAB_W * idx, 0x34, TAB_W - 1, 0x19, (idx == currentTabIndex ? 1 : 0), true);
            if (idx == keyTouchTab)
            {
                a.DrawImageSimple(ItemMap.imageFlare, TAB_W * idx + TAB_W / 2 + startTabPos, 0x3e, 3);
            }
            mFont font = mFont.tahoma_7_grey;
            if (idx == currentTabIndex)
            {
                font = mFont.tahoma_7_green2;
            }
            string[] tab = stringArrayArray_lza[idx];
            if (tab[1].Equals(string.Empty))
            {
                font.drawString(a, tab[0], TAB_W / 2 + TAB_W * idx + startTabPos, 0x3b, mFont.CENTER);
            }
            else
            {
                font.drawString(a, tab[0], TAB_W / 2 + TAB_W * idx + startTabPos, 0x35, mFont.CENTER);
                font.drawString(a, tab[1], TAB_W * idx + TAB_W / 2 + startTabPos, 0x40, mFont.CENTER);
            }
            if (type == 0 && stringArrayArray_lza.Length == 5 && GameScr.hasNewNotice && GameCanvas.gameTick % 4 == 0)
            {
                a.DrawImageSimple(ItemMap.imageFlare, TAB_W * 3 + TAB_W / 2 + startTabPos, 0x4d, mGraphics.BOTTOM | mGraphics.HCENTER);
            }
            idx++;
        }
    }
}

// RVA: 0x2411E0 Offset: 0x23FDE0 VA: 0x102411E0
public void paintTaskInfo(mGraphics a) {
    int lineStep = 0xf;
    if (GameCanvas.h > 300)
    {
        lineStep = 0x14;
    }
    if (Panel.isPaintMap)
    {
        GameScr canvas = GameScr.getNpcTask();
        if (!canvas.isMapDocNhan() && !canvas.isAdvancedMap())
        {
            Image img;
            if (keyTouchMapButton == 1)
            {
                img = GameScr.dl_hvm;
            }
            else
            {
                img = GameScr.dl_hvl;
            }
            a.DrawImageCentered(img, wScroll / 2 + xScroll, hScroll + yScroll - lineStep, 3);
            mFont.tahoma_7b_dark.drawString(a, mResources.map, wScroll / 2 + xScroll, hScroll + yScroll - lineStep - 5, mFont.CENTER);
        }
    }
    xstart = xScroll + 5;
    ystart = yScroll + 0xe;
    yPaint = ystart;
    a.setClip(xScroll, yScroll, wScroll, hScroll - 0x23);
    if (scroll != null)
    {
        if (scroll.cmy > 0)
        {
            a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 1, xScroll + wScroll - 0xc, yScroll + 3, 0);
        }
        if (scroll.cmy < scroll.cmyLim)
        {
            a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, xScroll + wScroll - 0xc, yScroll + hScroll - 0x2d, 0);
        }
        a.Translate(0, -scroll.cmy);
    }
    indexRowMax = 0;
    if (indexMenu == 0)
    {
        bool bVar2 = false;
        Char chr = Char.GetChar();
        if (chr != null && chr.taskMaint != null)
        {
            uint idx = 0;
            if (chr.taskMaint.stringArray_nmq != null)
            {
                while (true)
                {
                    if (chr.taskMaint.stringArray_nmq.Length <= (int)idx)
                    {
                        break;
                    }
                    mFont.tahoma_7_grey.drawString(a, chr.taskMaint.stringArray_nmq[idx], wScroll / 2 + xScroll, yPaint + (int)idx * 0xc - 5, mFont.CENTER);
                    indexRowMax = indexRowMax + 1;
                    idx = idx + 1;
                }
                int savedY = yPaint;
                int lineCount = chr.taskMaint.stringArray_nmq.Length;
                yPaint = savedY + (lineCount * 3 - 3) * 4;
            }
            idx = 0;
            uint prev = 0;
            if (chr.taskMaint.stringArray_nms != null && chr.taskMaint.shortArray_nmo != null)
            {
                while (true)
                {
                    if (chr.taskMaint.stringArray_nms.Length <= (int)idx || chr.taskMaint.shortArray_nmo.Length <= (int)idx)
                    {
                        yPaint = yPaint + 5;
                        idx = 0;
                        break;
                    }
                    if (chr.taskMaint.stringArray_nms[idx] == null)
                    {
                        if ((int)idx < chr.taskMaint.type)
                        {
                            idx = idx + 1;
                            continue;
                        }
                        string text0 = string.Concat("- ", chr.taskMaint.stringArray_nms[prev]);
                        mFont font0 = mFont.tahoma_7_grey;
                        if (!bVar2)
                        {
                            bVar2 = true;
                            font0 = mFont.tahoma_7_blue;
                        }
                        int blink0 = 0;
                        if (font0 == mFont.tahoma_7_blue && GameCanvas.gameTick % 0x14 >= 0xb)
                        {
                            blink0 = (GameCanvas.gameTick % 4) / 2;
                        }
                        int yy0 = yPaint + 0xc;
                        yPaint = yy0;
                        font0.drawString(a, text0, xstart + 5 + blink0, yy0, 0);
                        idx = idx + 1;
                        continue;
                    }
                    string local_c = string.Concat("- ", chr.taskMaint.stringArray_nms[idx]);
                    mFont drawFont;
                    string drawText = local_c;
                    int drawX;
                    if (chr.taskMaint.shortArray_nmo[idx] != -1 && chr.taskMaint.type == (int)idx && chr.taskMaint.shortArray_nmo[idx] != 1)
                    {
                        drawText = string.Concat(new string[] { local_c, " (", chr.taskMaint.iconId.ToString(), "/", chr.taskMaint.shortArray_nmo[idx].ToString(), ")" });
                    }
                    if (chr.taskMaint.shortArray_nmo[idx] == -1 && chr.taskMaint.type > (int)idx)
                    {
                        drawFont = mFont.tahoma_7_white;
                        drawX = xstart + 5;
                    }
                    else if (chr.taskMaint.shortArray_nmo[idx] != -1 && chr.taskMaint.type == (int)idx && chr.taskMaint.iconId == chr.taskMaint.shortArray_nmo[idx])
                    {
                        drawFont = mFont.tahoma_7;
                        drawX = xstart + 5;
                    }
                    else if (chr.taskMaint.shortArray_nmo[idx] != -1 && chr.taskMaint.type > (int)idx)
                    {
                        if (chr.taskMaint.shortArray_nmo[idx] != 1)
                        {
                            drawText = string.Concat(new string[] { local_c, " (", chr.taskMaint.shortArray_nmo[idx].ToString(), "/", chr.taskMaint.shortArray_nmo[idx].ToString(), ")" });
                        }
                        drawFont = mFont.tahoma_7_white;
                        drawX = xstart + 5;
                    }
                    else
                    {
                        if (chr.taskMaint.shortArray_nmo[idx] != -1 && chr.taskMaint.type < (int)idx)
                        {
                            if (chr.taskMaint.shortArray_nmo[idx] != 1)
                            {
                                drawText = string.Concat(local_c, " 0/", chr.taskMaint.shortArray_nmo[idx].ToString());
                            }
                        }
                        drawFont = mFont.tahoma_7_grey;
                        if (bVar2)
                        {
                            drawText = "- ...";
                        }
                        else
                        {
                            bVar2 = true;
                            drawFont = mFont.tahoma_7_blue;
                        }
                        int blink = 0;
                        if (drawFont == mFont.tahoma_7_blue && GameCanvas.gameTick % 0x14 >= 0xb)
                        {
                            blink = (GameCanvas.gameTick % 4) / 2;
                        }
                        drawX = xstart + 5 + blink;
                    }
                    int drawY = yPaint + 0xc;
                    yPaint = drawY;
                    drawFont.drawString(a, drawText, drawX, drawY, 0);
                    indexRowMax = indexRowMax + 1;
                    prev = idx;
                    idx = idx + 1;
                }
            }
            idx = 0;
            if (chr.taskMaint.stringArray_nmr != null)
            {
                while (true)
                {
                    if (chr.taskMaint.stringArray_nmr.Length <= (int)idx)
                    {
                        break;
                    }
                    int yy = yPaint + 0xc;
                    yPaint = yy;
                    mFont.tahoma_7_green2.drawString(a, chr.taskMaint.stringArray_nmr[idx], xstart + 5, yy, 0);
                    indexRowMax = indexRowMax + 1;
                    idx = idx + 1;
                }
            }
        }
        else
        {
            int count = GameScr.CountEntities();
            sbyte serverType = GameScr.GetServerType();
            string infoText = null;
            if (count == -3 || serverType == -3)
            {
                infoText = mResources.stringArray_ldb[3];
            }
            else if (Char.GetChar().taskMaint == null && Char.GetChar().taskProgress == 9 && Char.GetChar().nClass.classId == 0)
            {
                infoText = mResources.TASK_INPUT_CLASS;
            }
            else
            {
                if (serverType < 0)
                {
                    return;
                }
                if (count < 0)
                {
                    return;
                }
                string[] parts = new string[5];
                parts[0] = mResources.stringArray_ldb[0];
                parts[1] = Npc.arrNpcTemplate[(int)serverType].name;
                parts[2] = mResources.stringArray_ldb[1];
                parts[3] = TileMap.stringArray_nqx[count];
                parts[4] = mResources.stringArray_ldb[2];
                infoText = string.Concat(parts);
            }
            if (infoText != null)
            {
                string[] wrapped = mFont.tahoma_7_white.WrapText(infoText, 0x96);
                for (int k = 0; k < wrapped.Length; k++)
                {
                    int yy;
                    if (k == 0)
                    {
                        yy = ystart;
                    }
                    else
                    {
                        yy = yPaint + 0xc;
                    }
                    yPaint = yy;
                    mFont.tahoma_7_white.drawString(a, wrapped[k], xstart + 5, yy, 0);
                }
            }
        }
    }
    else if (indexMenu == 1)
    {
        int iVar4 = 0;
        yPaint = ystart - 0xc;
        while (true)
        {
            Char chr = Char.GetChar();
            int size = chr.taskOrders.Size();
            if (size <= iVar4)
            {
                break;
            }
            TaskOrder rec = (TaskOrder)Char.GetChar().taskOrders.Get(iVar4);
            int yy1 = yPaint + 0xc;
            yPaint = yy1;
            mFont.tahoma_7_white.drawString(a, rec.name, xstart + 5, yy1, 0);
            mFont font;
            if (rec.count == (int)rec.maxCount)
            {
                font = mFont.tahoma_7_white;
            }
            else
            {
                font = mFont.tahoma_7_blue;
            }
            string[] arr = new string[8];
            if (rec.taskId == 0)
            {
                arr[0] = mResources.KILL;
            }
            else
            {
                arr[0] = mResources.KILLBOSS;
            }
            arr[1] = " ";
            arr[2] = Mob.arrMobTemplate[rec.killId].name;
            arr[3] = " (";
            arr[4] = rec.count.ToString();
            arr[5] = "/";
            arr[6] = rec.maxCount.ToString();
            arr[7] = ")";
            string text = string.Concat(arr);
            int yy2 = yPaint + 0xc;
            yPaint = yy2;
            font.drawString(a, text, xstart + 5, yy2, 0);
            indexRowMax = indexRowMax + 3;
            inforW = popupW - 0x19;
            int yy3 = yPaint + 0xc;
            yPaint = yy3;
            drawWrappedText(a, mFont.tahoma_7_grey, rec.description, xstart + 5, yy3, 0);
            yPaint = yPaint + 0xc;
            iVar4 = iVar4 + 1;
        }
    }
    if (scroll == null)
    {
        scroll = new Scroll();
        scroll.setStyle(indexRowMax, 0xc, xScroll, yScroll, wScroll, hScroll - lineStep - 0x28, true, 1);
    }
}

// RVA: 0x22FE00 Offset: 0x22EA00 VA: 0x1022FE00
public void addClanDetail(TopInfo a) {
    string text = "|0|1|";
    text = string.Concat(text, a.name);
    text = string.Concat(text, "\n|0|1|(CharID: ", a.pId.ToString(), ")");
    text = string.Concat(text, "\n|1|Top ", a.rank.ToString());
    text = string.Concat(text, "\n|1|", a.info);
    text = string.Concat(text, "\n|2|", a.info2);
    cp = new ChatPopup();
    SetNamedEntity(cp, text);
    intArray_mcc = new int[] { a.headID, a.leg, a.body };
    currItem = null;
    charInfo = null;
}

// RVA: 0x2290F0 Offset: 0x227CF0 VA: 0x102290F0 Slot: 10
public virtual void show() {
    if (!GameCanvas.isTouch)
    {
        cmdClose.x = GameCanvas.w - 19;
        cmdClose.y = GameCanvas.h - 19;
    }
    else
    {
        cmdClose.x = 156;
        cmdClose.y = 3;
    }
    cmdClose.isPlaySoundButton = false;
    ChatPopup.currChatPopup = null;
    TopNotifyBanner.Stop();
    timeShow = 20;
    isShow = true;
    isClose = false;
    SoundMn.GetInstance().eatPeans();
    if (type == 1)
    {
        Char.GetChar().bagSort();
    }
}

// RVA: 0x2318F0 Offset: 0x2304F0 VA: 0x102318F0
public void showHook() { moveCamera(); }

// RVA: 0x2344C0 Offset: 0x2330C0 VA: 0x102344C0
public void updateKeyMapTrans() {
    int num1;
  ITEM_HEIGHT = 0x18;
  num1 = stringArray_lzg.Length;
  currentListLength = num1;
  cmtoY = 0;
  cmy = 0;
  cmyLim = num1 * 0x18 - hScroll;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  if (cmyLim < 0) {
    cmyLim = 0;
  }
}

// RVA: 0x223850 Offset: 0x222450 VA: 0x10223850 Slot: 11
public virtual void chatTFUpdateKey() {
    ITEM_HEIGHT = 24;
    Char chr = Char.GetChar();
    int total = 0;
    if (chr != null)
    {
        if (currentTabIndex == stringArrayArray_lza.Length - 1 && GameCanvas.panel2 == null && typeShop != 2)
        {
            total = (chr.arrItemBag != null ? chr.arrItemBag.Length : 0) + (chr.arrItemBody != null ? chr.arrItemBody.Length : 0);
        }
        else if (chr.arrItemShop != null && currentTabIndex >= 0 && currentTabIndex < chr.arrItemShop.Length && chr.arrItemShop[currentTabIndex] != null)
        {
            total = chr.arrItemShop[currentTabIndex].Length;
        }
    }
    currentListLength = total;
    cmyLim = total * ITEM_HEIGHT - hScroll;
    if (cmyLim < 0)
    {
        cmyLim = 0;
    }
    int sel = intArray_lxg[currentTabIndex];
    cmtoY = sel;
    cmy = sel;
    if (sel < 0)
    {
        cmtoY = 0;
        cmy = 0;
    }
    if (cmyLim < cmy)
    {
        cmtoY = cmyLim;
        cmy = cmyLim;
    }
    selected = GameCanvas.isTouch ? -1 : 0;
}

// RVA: 0x2318F0 Offset: 0x2304F0 VA: 0x102318F0
public void chatUpdateHook() { moveCamera(); }

// RVA: 0x223A20 Offset: 0x222620 VA: 0x10223A20 Slot: 12
public virtual void updateKey() {
  ITEM_HEIGHT = 0x18;
  Char chr = Char.GetChar();
  Item[][] shop = chr != null ? chr.arrItemShop : null;
  int len = (shop != null && shop.Length > 4 && shop[4] != null) ? shop[4].Length : 0;
  currentListLength = len;
  int num1 = ITEM_HEIGHT * len - hScroll;
  cmyLim = num1;
  if (num1 < 0) {
    cmyLim = 0;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  return;
}

// RVA: 0x227A40 Offset: 0x226640 VA: 0x10227A40 Slot: 13
public virtual void initGiaoDichList(bool a) {
    MyVector num1v;
    int num1i;
    int[] num1a;
  if (a == false) {
    num1v = vFriendGD;
  }
  else {
    num1v = vMyGD;
  }
  num1i = num1v.Size();
  currentListLength = num1i + 3;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  num1i = currentListLength * ITEM_HEIGHT - hScroll;
  cmyLim = num1i;
  if (num1i < 0) {
    cmyLim = 0;
  }
  num1a = intArray_lxg;
  num1i = num1a[currentTabIndex];
  cmtoY = num1i;
  cmy = num1i;
  if (num1i < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  return;
}


// RVA: 0x2265C0 Offset: 0x2251C0 VA: 0x102265C0 Slot: 14
public virtual void paintGiaoDich(mGraphics a, bool b) {
    a.SetGray(0xff0000);
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    int i = 0;
    MyVector vec = b ? vMyGD : vFriendGD;
    if (0 < currentListLength)
    {
        do
        {
            int rowX = xScroll;
            int rowH = ITEM_HEIGHT;
            int h1 = rowH - 1;
            int rowY = ITEM_HEIGHT * i + yScroll;
            int h2 = ITEM_HEIGHT - 1;
            if (rowY - cmy <= yScroll + hScroll && yScroll - ITEM_HEIGHT <= rowY - cmy)
            {
                if (i == currentListLength - 1)
                {
                    if (b)
                    {
                        a.SetGray(0xe7dfd2);
                        a.FillRect(rowX, rowY, wScroll, h1);
                        if (!isLock)
                        {
                            string part = mResources.not_lock_trade;
                            if (isFriendLock)
                            {
                                part = mResources.locked_trade;
                            }
                            string text = string.Concat(mResources.opponent, part);
                            int hh = h1;
                            if (hh < 0)
                            {
                                hh = rowH;
                            }
                            mFont.tahoma_7_grey.drawString(a, text, wScroll / 2 + xScroll, rowY - 4 + (hh >> 1), mFont.CENTER);
                        }
                        else if (isFriendLock)
                        {
                            a.SetGray(0xe7dfd2);
                            a.FillRect(rowX, rowY, wScroll, h1);
                            Image img = GameScr.dl_hvn;
                            if (i == selected)
                            {
                                img = GameScr.dl_hvo;
                            }
                            a.DrawImageCentered(img, wScroll - 5 + xScroll, rowY + 2, GraphicsAnchors.anchorTopRight);
                            mFont f1 = mFont.tahoma_7b_dark;
                            if (i == selected)
                            {
                                f1 = mFont.tahoma_7b_green2;
                            }
                            f1.drawString(a, mResources.done, xScroll + wScroll - 0x16, rowY + 7, 2);
                            string text = string.Concat(mResources.opponent, mResources.locked_trade);
                            int hh = h1;
                            if (hh < 0)
                            {
                                hh = rowH;
                            }
                            mFont.tahoma_7_grey.drawString(a, text, xScroll + 5, rowY - 4 + (hh >> 1), mFont.LEFT);
                        }
                        else
                        {
                            string text = string.Concat(mResources.opponent, mResources.not_lock_trade);
                            int hh = h1;
                            if (hh < 0)
                            {
                                hh = rowH;
                            }
                            mFont.tahoma_7_grey.drawString(a, text, wScroll / 2 + xScroll, rowY - 4 + (hh >> 1), mFont.CENTER);
                        }
                    }
                }
                else if (i == currentListLength - 2)
                {
                    if (!b)
                    {
                        string part = mResources.not_lock_trade_upper;
                        if (isFriendLock)
                        {
                            part = mResources.locked_trade_upper;
                        }
                        int hh = h1;
                        if (hh < 0)
                        {
                            hh = rowH;
                        }
                        mFont.tahoma_7b_dark.drawString(a, part, wScroll / 2 + xScroll, (hh >> 1) + rowY - 4, mFont.CENTER);
                    }
                    else
                    {
                        a.SetGray(0xe7dfd2);
                        a.FillRect(rowX, rowY, wScroll, h1);
                        if (!isAccept)
                        {
                            if (isLock)
                            {
                                Image img = GameScr.dl_hvn;
                                if (i == selected)
                                {
                                    img = GameScr.dl_hvo;
                                }
                                a.DrawImageCentered(img, wScroll - 5 + xScroll, rowY + 2, GraphicsAnchors.anchorTopRight);
                                mFont f1 = mFont.tahoma_7b_dark;
                                if (i == selected)
                                {
                                    f1 = mFont.tahoma_7b_green2;
                                }
                                f1.drawString(a, mResources.CANCEL, xScroll + wScroll - 0x16, rowY + 7, 2);
                                string text = string.Concat(mResources.you, mResources.locked_trade);
                                int hh = h1;
                                if (hh < 0)
                                {
                                    hh = rowH;
                                }
                                mFont.tahoma_7_grey.drawString(a, text, xScroll + 5, rowY - 4 + (hh >> 1), mFont.LEFT);
                            }
                            else
                            {
                                Image img = GameScr.dl_hvn;
                                if (i == selected)
                                {
                                    img = GameScr.dl_hvo;
                                }
                                a.DrawImageCentered(img, wScroll - 5 + xScroll, rowY + 2, GraphicsAnchors.anchorTopRight);
                                mFont f1 = mFont.tahoma_7b_dark;
                                if (i == selected)
                                {
                                    f1 = mFont.tahoma_7b_green2;
                                }
                                f1.drawString(a, mResources.mlock, xScroll + wScroll - 0x16, rowY + 7, 2);
                                string text = string.Concat(mResources.you, mResources.not_lock_trade);
                                int hh = h1;
                                if (hh < 0)
                                {
                                    hh = rowH;
                                }
                                mFont.tahoma_7_grey.drawString(a, text, xScroll + 5, rowY - 4 + (hh >> 1), mFont.LEFT);
                            }
                        }
                    }
                }
                else if (i == currentListLength - 3)
                {
                    int bg = 0xd1c9bb;
                    if (!isLock)
                    {
                        bg = 0xe7dfd2;
                        if (i == selected)
                        {
                            bg = 0xf9ff4a;
                        }
                    }
                    a.SetGray(bg);
                    a.FillRect(rowX + 0x24, rowY, wScroll - 0x24, h1);
                    int fg = 0xd1c9bb;
                    if (!isLock)
                    {
                        fg = 0x987b55;
                        if (i == selected)
                        {
                            fg = 0x6f6455;
                        }
                    }
                    a.SetGray(fg);
                    a.FillRect(rowX, rowY, 0x22, h2);
                    a.DrawImageSimple(Panel.imgXu, rowX + 0x11, h2 / 2 + rowY, 3);
                    int money = b ? moneyGD : friendMoneyGD;
                    string text = string.Concat(NinjaUtil.getDate2(money), " ", mResources.XU);
                    mFont.tahoma_7_green2.drawString(a, text, rowX + 0x29, rowY + 0xb, 0);
                    mFont.tahoma_7_green.drawString(a, mResources.money_trade, rowX + 0x29, rowY, 0);
                }
                else
                {
                    if (vec.Size() == 0)
                    {
                        return;
                    }
                    int bg = 0xd1c9bb;
                    if (!isLock)
                    {
                        bg = 0xe7dfd2;
                        if (i == selected)
                        {
                            bg = 0xf9ff4a;
                        }
                    }
                    a.SetGray(bg);
                    a.FillRect(rowX + 0x24, rowY, wScroll - 0x24, h1);
                    int fg = 0xd1c9bb;
                    if (!isLock)
                    {
                        fg = 0x987b55;
                        if (i == selected)
                        {
                            fg = 0x919600;
                        }
                    }
                    a.SetGray(fg);
                    Item item = (Item)vec.Get(i);
                    if (item == null)
                    {
                        a.FillRect(rowX, rowY, 0x22, h2);
                    }
                    else
                    {
                        for (int j = 0; j < item.itemOption.Length; j++)
                        {
                            ItemOption opt = item.itemOption[j];
                            if (opt.optionTemplate.id == 0x48 && 0 < opt.param)
                            {
                                sbyte dir = Panel.ComputeDirection(opt.param);
                                int off = Panel.ComputeOffset(dir);
                                if (off != -1)
                                {
                                    if (isLock)
                                    {
                                        a.SetGray(0xd1c9bb);
                                    }
                                    else
                                    {
                                        a.SetGray(Panel.ComputeOffset(dir));
                                    }
                                }
                            }
                        }
                        a.FillRect(rowX, rowY, 0x22, h2);
                        string suffix = string.Empty;
                        mFont font = mFont.tahoma_7_green2;
                        if (item.itemOption != null)
                        {
                            for (int j = 0; j < item.itemOption.Length; j++)
                            {
                                ItemOption opt = item.itemOption[j];
                                if (opt.optionTemplate.id == 0x48)
                                {
                                    suffix = string.Concat(" [+", opt.param.ToString(), "]");
                                }
                                if (opt.optionTemplate.id == 0x29)
                                {
                                    if (opt.param == 1)
                                    {
                                        font = Panel.CreateKrAt(0);
                                    }
                                    else if (opt.param == 2)
                                    {
                                        font = mFont.tahoma_7b_blue;
                                    }
                                    else if (opt.param == 3)
                                    {
                                        font = mFont.tahoma_7b_yellow;
                                    }
                                    else if (opt.param == 4)
                                    {
                                        font = mFont.tahoma_7b_red;
                                    }
                                }
                            }
                        }
                        string nameText = string.Concat(item.template.name, suffix);
                        font.drawString(a, nameText, rowX + 0x29, rowY + 1, 0);
                        string desc = string.Empty;
                        mFont font2;
                        if (item.itemOption != null)
                        {
                            if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                            {
                                desc = string.Concat(desc, item.itemOption[0].getOptionString());
                            }
                            font2 = mFont.tahoma_7_blue;
                            if (item.compare < 0 && item.template.type != 5)
                            {
                                font2 = mFont.tahoma_7_red;
                            }
                            if (item.itemOption.Length > 1)
                            {
                                for (int j = 1; j < item.itemOption.Length; j++)
                                {
                                    ItemOption opt = item.itemOption[j];
                                    if (opt.optionTemplate.id != 0x66 && opt.optionTemplate.id != 0x6b)
                                    {
                                        desc = string.Concat(desc, ",", opt.getOptionString());
                                    }
                                }
                            }
                            font2.drawString(a, desc, rowX + 0x29, rowY + 0xb, mFont.LEFT);
                        }
                        SmallImage.PaintPart(a, item.template.iconID, rowX + 0x11, h2 / 2 + rowY, 0, 3);
                        for (int j = 0; j < item.itemOption.Length; j++)
                        {
                            ItemOption opt = item.itemOption[j];
                            DrawLayeredAlt(a, opt.optionTemplate.id, opt.param, rowX, rowY, 0x22, h2);
                        }
                        for (int j = 0; j < item.itemOption.Length; j++)
                        {
                            ItemOption opt = item.itemOption[j];
                            DrawLayered(a, opt.optionTemplate.id, opt.param, rowX, rowY, 0x22, h2);
                        }
                        if (1 < item.quantity)
                        {
                            string qty = string.Concat(string.Empty, item.quantity.ToString());
                            int fh = mFont.tahoma_7_yellow.GetFontHeight();
                            mFont.tahoma_7_yellow.drawString(a, qty, rowX + 0x22, (h2 - fh) + rowY, 1);
                        }
                    }
                }
            }
            i++;
        }
        while (i < currentListLength);
    }
    paintScrollArrows(a);
 }

// RVA: 0x232710 Offset: 0x231310 VA: 0x10232710
public void updateKeyAuto() {
  isClanOption = false;
  if (type != 0) {
    return;
  }
  if (stringArrayArray_lzf.Length != 5) {
    return;
  }
  if (currentTabIndex != 3) {
    return;
  }
  if (selected == 0) {
    int[] var2 = new int[stringArrayArray_mee.Length];
    intArray_lzb = var2;
    int var3 = 0;
    int[] num1 = intArray_lzb;
    while (true) {
      if (num1.Length <= var3) {
        if (isViewMember != false) {
          return;
        }
        isClanOption = true;
        return;
      }
      num1[var3] = var3;
      var3 = var3 + 1;
    }
  }
  else {
    if (selected == 1) {
      return;
    }
    if (isSearchClan != false) {
      return;
    }
    if (selected < 1) {
      return;
    }
    int[] var2 = new int[1];
    intArray_lzb = var2;
    int var3 = 0;
    int[] num1 = intArray_lzb;
    while (true) {
      if (num1.Length <= var3) {
        isClanOption = true;
        return;
      }
      num1[var3] = var3;
      var3 = var3 + 1;
    }
  }
}

// RVA: 0x2460F0 Offset: 0x244CF0 VA: 0x102460F0
public void updateKeyPetStatus() {
    Service num1;
  TopNotifyBanner.Start();
  num1 = Service.GetInstance();
  num1.transportNow();
  timeShow = 0x14;
  return;
}

// RVA: 0x22D370 Offset: 0x22BF70 VA: 0x1022D370
public void updateScroolMouse(int a) {
    type = 1;
    SetIndex(0);
    chatTFUpdateKey();
    currentTabIndex = 0;
    typeShop = a;
}

// RVA: 0x239420 Offset: 0x238020 VA: 0x10239420
public void paintFlagChange(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    a.SetGray(0);
    for (int i = 0; i < currentListLength; i++)
    {
        int y = ITEM_HEIGHT * i + yScroll;
        if (y - cmy <= yScroll + hScroll && yScroll - ITEM_HEIGHT <= y - cmy)
        {
            a.SetGray(i == selected ? 0xf9ff4a : 0xe7dfd2);
            a.FillRect(xScroll + 26, y, wScroll - 26, ITEM_HEIGHT - 1);
            a.SetGray(i == selected ? 0x919600 : 0x987b55);
            a.FillRect(xScroll, y, 24, ITEM_HEIGHT - 1);
            Item item = (Item)vFlag.Get(i);
            if (item != null)
            {
                mFont.tahoma_7_green2.drawString(a, item.template.name, xScroll + 31, y + 1, 0);
                string optText = string.Empty;
                if (item.itemOption != null && item.itemOption.Length > 0 && item.itemOption[0] != null && item.itemOption[0].optionTemplate.id != 102 && item.itemOption[0].optionTemplate.id != 107)
                {
                    optText = string.Concat(optText, item.itemOption[0].getOptionString());
                }
                mFont.tahoma_7_blue.drawString(a, optText, xScroll + 31, y + 11, 0);
                SmallImage.PaintPart(a, item.template.iconID, xScroll + 12, (ITEM_HEIGHT - 1) / 2 + y, 0, 3);
            }
        }
    }
    paintScrollArrows(a);
}

// RVA: 0x23D330 Offset: 0x23BF30 VA: 0x1023D330
public void paintCharInfo(mGraphics a, Char b) {
    string text = GameScr.mabuPercent == 1 ? "       " : string.Empty;
    text = string.Concat(text, b.currStrLevel);
    mFont.tahoma_7b_white.drawStringBorder(a, text, X + 60, 4, mFont.LEFT, mFont.tahoma_7b_dark);
    if (GameScr.mabuPercent == 1)
    {
        SmallImage.PaintPart(a, 5427, X + 55, 4, 0, 0);
    }
    if (b.cMaxStamina > 0)
    {
        mFont.tahoma_7_yellow.drawStringBorder(a, mResources.vitality, X + 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
        a.DrawImageSimple(GameScr.dl_hwf, X + 95, 19, 0);
        int w_arg = mGraphics.getImageWidth(GameScr.dl_hwc);
        a.setClip(95, X + 19, w_arg * b.skillStateTimer / b.cMaxStamina, 20);
        a.DrawImageSimple(GameScr.dl_hwc, X + 95, 19, 0);
    }
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    if (b.cPower > 0)
    {
        string levelText = b.me ? b.GetLevelText() : b.strInfo;
        mFont.tahoma_7_yellow.drawStringBorder(a, levelText, X + 60, 27, mFont.LEFT, mFont.tahoma_7_grey);
    }
    string moneyText = string.Concat(mResources.power, ": ", NinjaUtil.getDate2(b.cPower));
    mFont.tahoma_7_yellow.drawStringBorder(a, moneyText, X + 60, 38, mFont.LEFT, mFont.tahoma_7_grey);
}

// RVA: 0x24C850 Offset: 0x24B450 VA: 0x1024C850
public void updateKeyPetSkill() {
  type = 0x14;
  SetIndex(0);
  initMenuTitles();
  cmtoX = 0;
  cmx = 0;
  return;
}

// RVA: 0x23A240 Offset: 0x238E40 VA: 0x1023A240
public void paintPlayerMenu(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    int i = 0;
    while (true)
    {
        if (vPlayerMenu.Size() <= i)
        {
            paintScrollArrows(a);
            return;
        }
        int y = ITEM_HEIGHT * i + yScroll;
        if (y - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= y - cmy)
        {
            Command cmd = (Command)vPlayerMenu.Get(i);
            a.SetGray(i == selected ? 0xf9ff4a : 0xe7dfd2);
            a.FillRect(xScroll, y, wScroll - 1, ITEM_HEIGHT - 1);
            if (!cmd.caption2.Equals(string.Empty))
            {
                mFont.tahoma_7b_dark.DrawText(a, cmd.caption, wScroll / 2 + xScroll, y + 1, mFont.CENTER);
                mFont.tahoma_7b_dark.DrawText(a, cmd.caption2, wScroll / 2 + xScroll, y + 11, mFont.CENTER);
            }
            else
            {
                mFont.tahoma_7b_dark.DrawText(a, cmd.caption, wScroll / 2 + xScroll, y + 6, mFont.CENTER);
            }
        }
        i++;
    }
}

// RVA: 0x2343B0 Offset: 0x232FB0 VA: 0x102343B0
public void keyGiaodich() {
  ITEM_HEIGHT = 0x1a;
  int total = Char.GetChar().nClass.skillTemplates.Length + 6;
  currentListLength = total;
  cmyLim = ITEM_HEIGHT * total - hScroll;
  if (cmyLim < 0)
  {
    cmyLim = 0;
  }
  int[] tab = intArray_lxg;
  int v = tab[currentTabIndex];
  cmtoY = v;
  cmy = v;
  if (v < 0)
  {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmy > cmyLim)
  {
    cmy = cmyLim;
  }
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
}

// RVA: 0x232E60 Offset: 0x231A60 VA: 0x10232E60
public void updateKeyGiaoDich() {
    int num1;
  num1 = selected * ITEM_HEIGHT - hScroll / 2;
  cmtoY = num1;
  if (cmyLim < num1) {
    cmtoY = cmyLim;
  }
  if (cmtoY < 0) {
    cmtoY = 0;
  }
  cmy = cmtoY;
  return;
}

// RVA: 0x245230 Offset: 0x243E30 VA: 0x10245230
public void updateKeyTool() {
    if (currentTabIndex == 0)
    {
        if (Equals(GameCanvas.panel))
        {
            panelActionHook();
            return;
        }
    }
    bool enterShow = false;
    if (currentTabIndex == 0)
    {
        if (Equals(GameCanvas.panel2))
        {
            enterShow = true;
        }
    }
    else if (currentTabIndex == 2)
    {
        enterShow = true;
    }
    if (enterShow)
    {
        MyVector vec;
        if (!Equals(GameCanvas.panel2))
        {
            vec = ((Panel)GameCanvas.panel).vFriendGD;
        }
        else
        {
            vec = ((Panel)GameCanvas.panel2).vFriendGD;
        }
        if (vec == null || selected < 0 || selected >= vec.Size())
        {
            currItem = null;
        }
        else
        {
            currItem = (Item)vec.Get(selected);
        }
        Res.outz("toi day select= " + selected);
        MyVector commands = new MyVector();
        Command command = new Command(mResources.CLOSE, this, 8000, currItem);
        commands.Add(command);
        if (currItem == null)
        {
            cp = null;
        }
        else
        {
            GameCanvas.menu.startAt(commands, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            SetCurrentItem(currItem);
        }
    }
    if (currentTabIndex == 1)
    {
        if (selected == currentListLength - 3)
        {
            if (!isLock)
            {
                showTradeMoneyInput();
            }
        }
        else if (selected == currentListLength - 2)
        {
            if (!isAccept)
            {
                bool oldValue = isLock;
                isLock = !oldValue;
                if (!oldValue)
                {
                    Service svc = Service.GetInstance();
                    svc.giaodich((sbyte)5, -1, (sbyte)-1, -1);
                }
                else
                {
                    closePanel();
                    TopNotifyBanner.Start();
                    Service svc = Service.GetInstance();
                    svc.giaodich((sbyte)3, -1, (sbyte)-1, -1);
                }
            }
            else
            {
                isAccept = false;
            }
        }
        else if (selected == currentListLength - 1)
        {
            if (isLock && !isAccept && isFriendLock)
            {
                Command cmd1 = new Command(mResources.YES, this, 0x1b5a, null);
                Command cmd2 = new Command(mResources.NO, this, 0xfa5, null);
                GameCanvas.ShowConfirm(mResources.do_u_sure_to_trade, cmd1, cmd2);
            }
        }
        else
        {
            if (isLock)
            {
                return;
            }
            MyVector vec = ((Panel)GameCanvas.panel).vMyGD;
            if (vec == null || selected < 0 || selected >= vec.Size())
            {
                currItem = null;
            }
            else
            {
                currItem = (Item)vec.Get(selected);
            }
            MyVector commands = new MyVector();
            Command command = new Command(mResources.CLOSE, this, 8000, currItem);
            commands.Add(command);
            if (currItem == null)
            {
                cp = null;
            }
            else
            {
                GameCanvas.menu.startAt(commands, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                SetCurrentItem(currItem);
            }
        }
    }
    if (GameCanvas.isTouch)
    {
        selected = -1;
    }
}

// RVA: 0x2216B0 Offset: 0x2202B0 VA: 0x102216B0 Slot: 15
public virtual void updateKeySkill() {
    Char chr; int num1; int[] intArr;
  chr = Char.GetChar();
  num1 = chr.arrItemBox.Length;
  currentListLength = num1;
  num1 = num1 * 0x18 - hScroll;
  ITEM_HEIGHT = 0x18;
  cmyLim = num1;
  if (num1 < 0) {
    cmyLim = 9;
  }
  intArr = intArray_lxg;
  if (currentTabIndex < intArr.Length) {
    num1 = intArr[currentTabIndex];
    cmtoY = num1;
    cmy = num1;
    if (num1 < 0) {
      cmtoY = 0;
      cmy = 0;
    }
    if (cmyLim < cmy) {
      cmtoY = cmyLim;
      cmy = cmyLim;
    }
    selected = -(GameCanvas.isTouch != false ? 1 : 0);
    return;
  }
}

// RVA: 0x22A030 Offset: 0x228C30 VA: 0x1022A030 Slot: 16
public virtual void updateKeyClanIcon() {
    if (timeShow > 0)
    {
        timeShow = timeShow - 1;
    }
    if (justRelease)
    {
        if (Equals(GameCanvas.panel) && typeShop == 2)
        {
            if (intArray_lzo != null && intArray_lzp != null && currentTabIndex >= 0 && currentTabIndex < intArray_lzo.Length && currentTabIndex < intArray_lzp.Length && intArray_lzo[currentTabIndex] > 1)
            {
                if (cmy < -0x32)
                {
                    TopNotifyBanner.Start();
                    justRelease = false;
                    int[] arr = intArray_lzp[currentTabIndex] < 1 ? intArray_lzo : intArray_lzp;
                    Service svc = Service.GetInstance();
                    svc.kigui(4, -1, (sbyte)currentTabIndex, arr[currentTabIndex] - 1, -1);
                }
                else if (cmyLim + 0x32 < cmy)
                {
                    justRelease = false;
                    TopNotifyBanner.Start();
                    Service svc = Service.GetInstance();
                    if (intArray_lzp[currentTabIndex] < intArray_lzo[currentTabIndex] - 1)
                    {
                        svc.kigui(4, -1, (sbyte)currentTabIndex, intArray_lzp[currentTabIndex] + 1, -1);
                    }
                    else
                    {
                        svc.kigui(4, -1, (sbyte)currentTabIndex, 0, -1);
                    }
                }
            }
        }
    }
    if (cmtoX != cmx && !pointerIsDowning)
    {
        int diff = (cmtoX - cmx) * 4;
        uint u = (uint)(cmdx + diff);
        cmvx = diff;
        cmx = cmx + ((int)u >> 3);
        cmdx = (int)(u & 0xf);
    }
    if (Char.abs(cmtoX - cmx) < 10)
    {
        cmx = cmtoX;
    }
    if (isClose)
    {
        isClose = false;
        cmtoX = wScroll;
    }
    if (wScroll - 10 <= cmtoX && wScroll - 10 <= cmx && position == 0)
    {
        isShow = false;
        doFireTool();
        if (isChangeZone)
        {
            isChangeZone = false;
            if (Char.GetChar().cHP > 0)
            {
                if (Char.GetChar().status != 0xe)
                {
                    TopNotifyBanner.Start();
                    if (type == 3)
                    {
                        Service svc = Service.GetInstance();
                        svc.requestItemInfo(selected, -1);
                    }
                    else if (type == 0xe)
                    {
                        Service svc = Service.GetInstance();
                        svc.setLockInventory(selected);
                    }
                }
            }
        }
        if (isSelectPlayerMenu)
        {
            isSelectPlayerMenu = false;
            int size1 = vPlayerMenu.Size();
            int size2 = vPlayerMenu_id.Size();
            if (selected >= 0 && selected < size1)
            {
                if (Char.GetChar() != null && Char.GetChar().charFocus != null)
                {
                    int idIdx = selected - (size1 - size2);
                    if (idIdx < 0)
                    {
                        Char.GetChar().charFocus.focusEditValue = selected;
                    }
                    else if (idIdx < size2)
                    {
                        short parsed;
                        if (short.TryParse(vPlayerMenu_id.Get(idIdx) as string, out parsed))
                        {
                            Char.GetChar().charFocus.focusEditValue = parsed;
                        }
                    }
                }
                Command cmd = (Command)vPlayerMenu.Get(selected);
                if (cmd != null)
                {
                    cmd.setType();
                }
            }
        }
        vPlayerMenu.removeAllElements();
        vPlayerMenu_id.removeAllElements();
        charMenu = null;
    }
    if (cmRun != 0 && !pointerIsDowning)
    {
        int v = cmtoY + cmRun / 100;
        cmtoY = v;
        if (v < 0)
        {
            cmtoY = 0;
        }
        else if (cmyLim < v)
        {
            cmtoY = cmyLim;
        }
        else
        {
            cmy = v;
        }
        int nv = (cmRun * 9) / 10;
        cmRun = nv;
        if ((uint)(nv + 99) < 199)
        {
            cmRun = 0;
        }
    }
    if (cmy != cmtoY && !pointerIsDowning)
    {
        int diff = (cmtoY - cmy) * 4;
        uint u = (uint)(cmdy + diff);
        cmvy = diff;
        cmy = cmy + ((int)u >> 4);
        cmdy = (int)(u & 0xf);
    }
    intArray_lxg[currentTabIndex] = cmy;
}

// RVA: 0x22B4F0 Offset: 0x22A0F0 VA: 0x1022B4F0
public static void InitScreenStatics() {
    string path;
    string var2;
    string var3;
    Image img;
  path = "/img/map";
  var2 = TileMap.planetID.ToString();
  var3 = ".png";
  path = string.Concat(path, var2, var3);
  img = GameCanvas.LoadImage(path);
  Panel.imgMap = img;
  path = "/mainImage/myTexture2dbantay.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgBantay = img;
  path = "/mainImage/myTexture2dbtX.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgX = img;
  path = "/mainImage/myTexture2dimgMoney.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgXu = img;
  path = "/mainImage/myTexture2dimgDiamond.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgLuong = img;
  path = "/mainImage/luongkhoa.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgLuongKhoa = img;
  path = "/mainImage/myTexture2dup.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgUp = img;
  path = "/mainImage/myTexture2ddown.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgDown = img;
  path = "/mainImage/star.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgStar = img;
  path = "/mainImage/starE.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgMaxStar = img;
  path = "/mainImage/star8.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgStar8 = img;
  path = "/mainImage/star9.png";
  img = mSystem.loadImage(path);
  Panel.imgStar9 = img;
  path = "/mainImage/starCH.png";
  img = mSystem.loadImage(path);
  Panel.imgStarCuongHoa = img;
  path = "/mainImage/new.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgNew = img;
  path = "/mainImage/ticket12.png";
  img = GameCanvas.LoadImage(path);
  Panel.imgTicket = img;
  return;
}

// RVA: 0x2212E0 Offset: 0x21FEE0 VA: 0x102212E0 Slot: 17
public virtual void setTypeGiaoDich(mGraphics a) {
    string text = string.Concat(mResources.dragon_ball, " ", ServerConfig.text_hmo);
    mFont.tahoma_7b_white.drawStringBorder(a, text, 60, 4, mFont.LEFT, mFont.tahoma_7b_dark);
    string text2 = string.Concat(mResources.character, ": ", Char.GetChar().currStrLevel);
    mFont.tahoma_7_yellow.drawStringBorder(a, text2, 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
    string serverName = GameCanvas.loginScr.tfUser.text;
    string text3 = serverName.Equals(string.Empty) ? mResources.not_register_yet : serverName;
    string text4 = string.Concat(new string[] { mResources.account_server, " ", ServerListScreen.serverNames_mwp[ServerListScreen.ipSelect], ": ", text3 });
    mFont.tahoma_7_yellow.drawStringBorder(a, text4, 60, 27, mFont.LEFT, mFont.tahoma_7_grey);
}

// RVA: 0x2217C0 Offset: 0x2203C0 VA: 0x102217C0 Slot: 18
public virtual void openItemContextMenu() {
    if (selected < 0)
    {
        return;
    }
    currItem = null;
    MyVector vec = new MyVector();
    if (currentTabIndex == 0)
    {
        if (!Equals(GameCanvas.panel2))
        {
            Char chrBox = Char.GetChar();
            if (chrBox != null && chrBox.arrItemBox != null && selected < chrBox.arrItemBox.Length)
            {
                Item item = chrBox.arrItemBox[selected];
                if (item != null)
                {
                    if (!isBoxClan)
                    {
                        item.isTypeBody();
                        vec.Add(new Command(mResources.GETOUT, this, 1000, item));
                    }
                    else
                    {
                        vec.Add(new Command(mResources.GETOUT, this, 1000, item));
                        vec.Add(new Command(mResources.USE, this, 2010, item));
                    }
                    currItem = item;
                }
            }
        }
    }
    if (currentTabIndex == 1 || Equals(GameCanvas.panel2))
    {
        Char chr = Char.GetChar();
        if (chr != null && chr.arrItemBody != null)
        {
            if (selected < chr.arrItemBody.Length)
            {
                Item item = chr.arrItemBody[selected];
                if (item != null)
                {
                    vec.Add(new Command(mResources.move_to_chest2, this, 1002, item));
                    currItem = item;
                }
            }
            else if (chr.arrItemBag != null)
            {
                int idx = selected - chr.arrItemBody.Length;
                if (idx >= 0 && idx < chr.arrItemBag.Length)
                {
                    Item item = chr.arrItemBag[idx];
                    if (item != null)
                    {
                        vec.Add(new Command(mResources.move_to_chest, this, 1001, item));
                        vec.Add(new Command(mResources.USE, this, item.isTypeBody() ? 2000 : 2001, item));
                        currItem = item;
                    }
                }
            }
        }
    }
    if (currItem == null)
    {
        cp = null;
    }
    else
    {
        Char chr2 = Char.GetChar();
        chr2.setPartIds(currItem.headTemp, currItem.bodyTemp, currItem.legTemp, currItem.bagTemp);
        if (isBoxClan)
        {
            vec.Add(new Command(mResources.MOVEOUT, this, 2011, currItem));
        }
        GameCanvas.menu.startAt(vec, X, PanelBagLayout.GetPopupY(this));
        SetCurrentItem(currItem);
    }
    PanelBagLayout.RecalcScrollLimits(this);
}

// RVA: 0x22BC90 Offset: 0x22A890 VA: 0x1022BC90
public int GetIntValue() {
    Char chr = Char.GetChar();
    if (chr == null || chr.taskMaint == null || intArrayArray_mat == null || intArrayArray_mau == null || GameScr.intArray_htx == null)
    {
        return -1;
    }
    if (TileMap.planetID < 0 || TileMap.planetID >= intArrayArray_mat.Length || TileMap.planetID >= intArrayArray_mau.Length)
    {
        return -1;
    }
    if (chr.taskMaint.type < 0 || chr.taskMaint.type >= GameScr.intArray_htx.Length)
    {
        return -1;
    }
    int[] row = intArrayArray_mat[TileMap.planetID];
    int[] outRow = intArrayArray_mau[TileMap.planetID];
    if (row == null || outRow == null)
    {
        return -1;
    }
    int val = GameScr.intArray_htx[chr.taskMaint.type];
    int idx = 0;
    while (true)
    {
        if (row.Length <= idx)
        {
            return -1;
        }
        if (val == row[idx])
        {
            break;
        }
        idx++;
    }
    return idx < outRow.Length ? outRow[idx] : -1;
}


// RVA: 0x24DE10 Offset: 0x24CA10 VA: 0x1024DE10
public static void DrawEffect(int a, int b, int c, int d, int e, int f, mGraphics g) {
    try
    {
    int step = (c + d) * 2 / e;
    nsize = intArray_mhy.Length;
    if (e > 4)
    {
        nsize = 2;
    }
    for (int i = 0; i < e; i++)
    {
        for (int j = 0; j < nsize; j++)
        {
            int v = intArray_mhy[j];
            int size = v < 2 ? 1 : (v >> 1) + 1;
            int x = ComputePosition(i * step, GameCanvas.gameTick - j * 4, c, d, size);
            int y = ComputePositionAlt(i * step, GameCanvas.gameTick - j * 4, c, d, size);
            g.SetGray(intArrayArray_mii[f][j]);
            g.FillRect(x + a, y + b, intArray_mhy[j], intArray_mhy[j]);
        }
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x231E80 Offset: 0x230A80 VA: 0x10231E80
public void updateKeyMap() {
    bool[] boolArr; int num2;
    int var1;
  boolArr = GameCanvas.boolArray_hfs;
  var1 = 2;
  if (Main.isPC != false) {
    var1 = 0x15;
  }
  if (var1 < boolArr.Length) {
    if (boolArr[var1]) {
      num2 = yMove + -5;
      yMove = num2;
      cmyMap = (num2 - hScroll / 2) - yScroll;
      if (num2 < yScroll) {
        yMove = yScroll;
      }
    }
    boolArr = GameCanvas.boolArray_hfs;
    var1 = 8;
    if (Main.isPC != false) {
      var1 = 0x16;
    }
    if (var1 < boolArr.Length) {
      if (boolArr[var1]) {
        num2 = yMove + 5;
        yMove = num2;
        cmyMap = (num2 - hScroll / 2) - yScroll;
        if (yScroll + 200 < num2) {
          yMove = yScroll + 200;
        }
      }
      boolArr = GameCanvas.boolArray_hfs;
      var1 = 4;
      if (Main.isPC != false) {
        var1 = 0x17;
      }
      if (var1 < boolArr.Length) {
        if (boolArr[var1]) {
          num2 = xMove + -5;
          xMove = num2;
          cmxMap = num2 - wScroll / 2;
          if (num2 < 0x10) {
            xMove = 0x10;
          }
        }
        boolArr = GameCanvas.boolArray_hfs;
        var1 = 6;
        if (Main.isPC != false) {
          var1 = 0x18;
        }
        if (var1 < boolArr.Length) {
          if (boolArr[var1]) {
            num2 = xMove + 5;
            xMove = num2;
            cmxMap = num2 - wScroll / 2;
            if (0xfa < num2) {
              xMove = 0xfa;
            }
          }
          if (GameCanvas.bRun != false) {
            pointerIsDowning = 1 != 0;
            if (trans == false) {
              pa1 = cmxMap;
              pa2 = cmyMap;
              trans = 1 != 0;
            }
            num2 = pa1;
            cmxMap = (GameCanvas.pxLast - GameCanvas.px) + num2;
            cmyMap = (GameCanvas.pyLast - GameCanvas.py) + pa2;
          }
          if (GameCanvas.isPointerClick != false) {
            trans = 0 != 0;
            GameCanvas.pxLast = GameCanvas.px;
            GameCanvas.pyLast = GameCanvas.py;
            pX = GameCanvas.pxLast + cmxMap;
            pY = GameCanvas.pyLast + cmyMap;
          }
          if (GameCanvas.isPointerDown != false) {
            pointerIsDowning = 0 != 0;
          }
          if (cmxMap < 0) {
            cmxMap = 0;
          }
          if (cmxMapLim < cmxMap) {
            cmxMap = cmxMapLim;
          }
          if (cmyMap < 0) {
            cmyMap = 0;
          }
          if (cmyMapLim < cmyMap) {
            cmyMap = cmyMapLim;
          }
          return;
        }
      }
    }
  }
}

// RVA: 0x24C890 Offset: 0x24B490 VA: 0x1024C890
public void initMenuTitles() {
    string[] num2a;
    int num2i;
  Panel.stringArray_lzk = new string[] { mResources.inventory_Pass, mResources.friend, mResources.enemy, mResources.msg, mResources.charger };
  if (GameScr.autoCombatOn != false) {
    Panel.stringArray_lzk = new string[] { mResources.inventory_Pass, mResources.friend, mResources.enemy, mResources.msg, mResources.charger, mResources.autoFunction };
  }
  if (mSystem.clientType == 2 || mSystem.clientType == 7) {
    LAB_1024cbcb:
    if (mResources.INDONESIA != '\x02') {
      Panel.stringArray_lzk = new string[] { mResources.inventory_Pass, mResources.friend, mResources.enemy, mResources.msg, mResources.charger };
      if (GameScr.autoCombatOn != false) {
        Panel.stringArray_lzk = new string[] { mResources.inventory_Pass, mResources.friend, mResources.enemy, mResources.msg, mResources.charger, mResources.autoFunction };
      }
    }
  }
  num2a = Panel.stringArray_lzk;
  currentListLength = num2a.Length;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  num2i = currentListLength * ITEM_HEIGHT - hScroll;
  cmyLim = num2i;
  if (num2i < 0) {
    cmyLim = 0;
  }
  int[] num2b = intArray_lxg;
  num2i = num2b[currentTabIndex];
  cmtoY = num2i;
  cmy = num2i;
  if (num2i < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  return;
LAB_1024cf5d:
;
    LAB_1024cf58:
    ;
}


// RVA: 0x21E320 Offset: 0x21CF20 VA: 0x1021E320 Slot: 19
public virtual void addMessageDetail(Member a) {
  string s = string.Concat("|0|1|", a.name);
  string s2 = "\n|2|1|";
  if (a.role == 0) {
    s2 = "\n|7|1|";
  }
  if (a.role == 1) {
    s2 = "\n|1|1|";
  }
  if (a.role == 2) {
    s2 = "\n|0|1|";
  }
  s = string.Concat(s, s2, Member.getRole((int)a.role));
  s = string.Concat(s, "\n|2|1|", mResources.power, ": ", a.powerPoint);
  s = string.Concat(s, "\n--");
  s = string.Concat(s, "\n|5|", mResources.clan_capsuledonate, ": ", a.clanPoint.ToString());
  s = string.Concat(s, "\n|5|", mResources.clan_capsuleself, ": ", a.curClanPoint.ToString());
  s = string.Concat(s, "\n|4|", mResources.give_pea, ": ", a.donate.ToString(), mResources.time);
  s = string.Concat(s, "\n|4|", mResources.receive_pea, ": ", a.receive_donate.ToString(), mResources.time);
  s = string.Concat(s, "\n|6|", mResources.join_date, ": ", a.joinTime);
  ChatPopup popup = new ChatPopup();
  cp = popup;
  SetNamedEntity(cp, s);
  intArray_mcc = new int[] { (int)a.head, (int)a.leg, (int)a.body };
  currItem = null;
  charInfo = null;
}

// RVA: 0x2472A0 Offset: 0x245EA0 VA: 0x102472A0
public void updateKeyQuest() {
    if (selected < 0)
    {
        return;
    }
    if (vFriend == null || selected < 0 || selected >= vFriend.Size())
    {
        return;
    }
    ChatLine line = (ChatLine)vFriend.Get(selected);
    if (line == null || line.sender == null)
    {
        return;
    }
    MyVector vec = new MyVector();
    currInfoItem = selected;
    vec.Add(new Command(mResources.CHAT, this, 8001, line));
    vec.Add(new Command(mResources.DELETE, this, 8002, line));
    vec.Add(new Command("Auto Giảm\nSức Mạnh", (ICommandHandler)(object)AutoController.instance, 8, line.sender.cID));
    vec.Add(new Command("Thêm Vào\nDanh Sách\nKhống Chế", (ICommandHandler)(object)AutoCombatModule.instance, 13, line));
    vec.Add(new Command(mResources.den, this, 8004, line.sender.cID));
    GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
    paintChatManager(line);
}

// RVA: 0x238A80 Offset: 0x237680 VA: 0x10238A80
public ClanMessage GetCurrentBm() {
    if (selected < 2)
    {
        return null;
    }
    if (ClanMessage.vMessage.Size() + 1 < selected)
    {
        return null;
    }
    object obj = ClanMessage.vMessage.Get(selected - 2);
    if (obj == null)
    {
        return null;
    }
    return (ClanMessage)obj;
}

// RVA: 0x23A510 Offset: 0x239110 VA: 0x1023A510
public void paintClanChat(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(-cmx, -cmy);
    a.SetGray(0);
    int iVar4 = (wScroll / 2 - (stringArrayArray_mee.Length * TAB_W) / 2) + xScroll;
    bool recompute = false;
    if (currentListLength == 2)
    {
        mFont.tahoma_7_green2.drawString(a, clanReport, wScroll / 2 + xScroll, yScroll + 0x18 + (hScroll / 2 - mFont.tahoma_7.GetFontHeight() / 2), 2);
        if (isMessage)
        {
            if (myMember.Size() == 1)
            {
                uint uVar18 = 0;
                while (true)
                {
                    string[] arrLjm = mResources.stringArray_ljm;
                    if (arrLjm.Length <= (int)uVar18)
                    {
                        recompute = true;
                        break;
                    }
                    mFont.tahoma_7b_dark.drawString(a, arrLjm[uVar18], wScroll / 2 + xScroll, (hScroll / 2) + ((int)(uVar18 * 2 + 4) - arrLjm.Length) * 6 + yScroll, mFont.CENTER);
                    uVar18 = uVar18 + 1;
                }
            }
            else
            {
                recompute = true;
            }
        }
    }
    else
    {
        recompute = true;
    }
    if (recompute && isMessage)
    {
        currentListLength = ClanMessage.vMessage.Size() + 2;
    }
    int local_c = 0;
    while (true)
    {
        int iVar6 = xScroll;
        int iVar16 = ITEM_HEIGHT - 1;
        int iVar8 = iVar6 + 0x18;
        int iVar9 = yScroll + ITEM_HEIGHT * local_c;
        int iVar15 = wScroll;
        int iVar5 = ITEM_HEIGHT * local_c + yScroll;
        int iVar7 = ITEM_HEIGHT - 1;
        if (iVar9 - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= iVar9 - cmy)
        {
            if (local_c == 0)
            {
                uint uVar18 = 0;
                while (true)
                {
                    if (stringArrayArray_mee.Length <= (int)uVar18)
                    {
                        break;
                    }
                    int cellColor = 0xefece7;
                    if (uVar18 == (uint)cSelected && selected == 0)
                    {
                        cellColor = 0xf9ff4a;
                    }
                    a.SetGray(cellColor);
                    a.FillRect(TAB_W * (int)uVar18 + iVar4, iVar9, TAB_W - 1, 0x17);
                    uint uVar14 = 0;
                    while (true)
                    {
                        if (stringArrayArray_mee[uVar18].Length <= (int)uVar14)
                        {
                            break;
                        }
                        mFont.tahoma_7_grey.drawString(a, stringArrayArray_mee[uVar18][uVar14], TAB_W / 2 + TAB_W * (int)uVar18 + iVar4, (int)(uVar14 * 0xb) + yScroll, mFont.CENTER);
                        uVar14 = uVar14 + 1;
                    }
                    uVar18 = uVar18 + 1;
                }
            }
            else if (local_c == 1)
            {
                int titleColor = 0xe7dfd2;
                if (selected == 1)
                {
                    titleColor = 0xf9ff4a;
                }
                a.SetGray(titleColor);
                a.FillRect(xScroll, iVar9, wScroll, iVar7);
                if (clanInfo != null)
                {
                    mFont.tahoma_7b_dark.drawString(a, clanInfo, wScroll / 2 + xScroll, iVar9 + 6, mFont.CENTER);
                }
            }
            else
            {
                if (!isSearchClan)
                {
                    if (!isViewMember)
                    {
                        if (isMessage && ClanMessage.vMessage.Size() != 0)
                        {
                            ClanMessage line = (ClanMessage)ClanMessage.vMessage.Get(local_c - 2);
                            int rowColor = 0xe7dfd2;
                            if (local_c == selected && line.stringArray_gdt == null)
                            {
                                rowColor = 0xf9ff4a;
                            }
                            a.SetGray(rowColor);
                            a.FillRect(iVar6, iVar5, iVar15, iVar7);
                            line.paint(a, iVar6, iVar5);
                            if (line.stringArray_gdt != null)
                            {
                                int baseX = xScroll + wScroll + line.stringArray_gdt.Length * -0x28;
                                uint u6 = 0;
                                while (true)
                                {
                                    if (line.stringArray_gdt.Length <= (int)u6)
                                    {
                                        break;
                                    }
                                    mFont cellFont;
                                    if (u6 == (uint)cSelected && local_c == selected)
                                    {
                                        a.DrawImageCentered(GameScr.dl_hvo, (int)(u6 * 0x28) + 0x12 + baseX, iVar7 / 2 + iVar9, GraphicsAnchors.anchorCenter);
                                        cellFont = mFont.tahoma_7b_green2;
                                    }
                                    else
                                    {
                                        a.DrawImageCentered(GameScr.dl_hvn, (int)(u6 * 0x28) + 0x12 + baseX, iVar7 / 2 + iVar9, GraphicsAnchors.anchorCenter);
                                        cellFont = mFont.tahoma_7b_dark;
                                    }
                                    cellFont.drawString(a, line.stringArray_gdt[u6], (int)(u6 * 0x28) + 0x12 + baseX, iVar9 + 6, mFont.CENTER);
                                    u6 = u6 + 1;
                                }
                            }
                        }
                    }
                    else
                    {
                        int rowColor = 0xe7dfd2;
                        if (local_c == selected)
                        {
                            rowColor = 0xf9ff4a;
                        }
                        a.SetGray(rowColor);
                        a.FillRect(iVar8, iVar9, iVar15 - 0x18, iVar7);
                        int barColor = 0x987b55;
                        if (local_c == selected)
                        {
                            barColor = 0x919600;
                        }
                        a.SetGray(barColor);
                        a.FillRect(iVar6, iVar5, 0x18, iVar16);
                        MyVector srcVec = myMember;
                        if (member != null)
                        {
                            srcVec = member;
                        }
                        Member member_arg = (Member)srcVec.Get(local_c - 2);
                        int partId;
                        int paintX;
                        int paintY = iVar5;
                        if (member_arg.headICON == -1)
                        {
                            BodyPartSet pair = GameScr.parts[member_arg.head];
                            int idx0 = Char.intArrayArrayArray_fqp[0][0][0];
                            PartImage tile = pair.entries_mjb[idx0];
                            short sVar17 = tile.id;
                            PartImage tile2 = pair.entries_mjb[idx0];
                            sbyte cVar3 = tile2.dx;
                            sbyte cVar1 = tile2.dy;
                            paintY = iVar5 + cVar1 + 3;
                            partId = (int)sVar17;
                            paintX = cVar3 + iVar6;
                        }
                        else
                        {
                            partId = (int)member_arg.headICON;
                            paintX = iVar6;
                        }
                        SmallImage.PaintPart(a, partId, paintX, paintY, 0, 0);
                        a.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
                        mFont nameFont = mFont.tahoma_7b_dark;
                        if (member_arg.role == 0)
                        {
                            nameFont = mFont.tahoma_7b_red;
                        }
                        else if (member_arg.role == 1)
                        {
                            nameFont = mFont.tahoma_7b_green;
                        }
                        else if (member_arg.role == 2)
                        {
                            nameFont = mFont.tahoma_7b_green2;
                        }
                        nameFont.drawString(a, member_arg.name, iVar6 + 0x1d, iVar9, 0);
                        string secondText = string.Concat(mResources.power, ": ", member_arg.powerPoint);
                        mFont.tahoma_7_blue.drawString(a, secondText, iVar6 + 0x1d, iVar9 + 0xb, 0);
                        SmallImage.PaintPart(a, 0x1c37, iVar8 + iVar15 - 0x1f, iVar9 + 0xc, 0, 3);
                        string badgeText = string.Concat(string.Empty, member_arg.clanPoint.ToString());
                    }
                }
                else
                {
                    if (clans != null && clans.Length != 0)
                    {
                        int rowColor = 0xe7dfd2;
                        if (local_c == selected)
                        {
                            rowColor = 0xf9ff4a;
                        }
                        a.SetGray(rowColor);
                        a.FillRect(iVar8, iVar9, iVar15 - 0x18, iVar7);
                        int barColor = 0x987b55;
                        if (local_c == selected)
                        {
                            barColor = 0x919600;
                        }
                        a.SetGray(barColor);
                        a.FillRect(iVar6, iVar5, 0x18, iVar16);
                        Clan clan = clans[local_c - 2];
                        int iconIdVal = clan.imgID;
                        bool exists = ItemImageTemplate.Exists(iconIdVal);
                        if (!exists)
                        {
                            ItemImageTemplate tpl = new ItemImageTemplate();
                            Clan clanB = clans[local_c - 2];
                            tpl.id = clanB.imgID;
                            if (!ItemImageTemplate.Exists(tpl.id))
                            {
                                ItemImageTemplate.Add(tpl);
                            }
                        }
                        else
                        {
                            Clan clanC = clans[local_c - 2];
                            ItemImageTemplate tpl2 = ItemImageTemplate.GetById((short)clanC.imgID);
                            if (tpl2.shortArray_gda != null)
                            {
                                Clan clanD = clans[local_c - 2];
                                ItemImageTemplate tpl3 = ItemImageTemplate.GetById((short)clanD.imgID);
                                short[] sArr = tpl3.shortArray_gda;
                                short sVar17 = sArr[0];
                                SmallImage.PaintPart(a, (int)sVar17, iVar6 + 0xc, iVar16 / 2 + iVar5, 0, GraphicsAnchors.anchorCenter);
                            }
                        }
                        Clan clanE = clans[local_c - 2];
                        string nameText;
                        if (clanE.name.Length < 0x18)
                        {
                            nameText = clanE.name;
                        }
                        else
                        {
                            nameText = string.Concat(clanE.name.Substring(0, 0x17), "...");
                        }
                        mFont.tahoma_7b_green2.drawString(a, nameText, iVar6 + 0x1d, iVar9, 0);
                        a.setClip(iVar8, iVar9, iVar15 - 0x22, iVar7);
                        Clan clanF = clans[local_c - 2];
                        mFont.tahoma_7_blue.drawString(a, clanF.slogan, iVar6 + 0x1d, iVar9 + 0xb, 0);
                        a.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
                        Clan clanG = clans[local_c - 2];
                        string lastText = string.Concat(clanG.currMember.ToString(), "/", clanG.maxMember.ToString());
                        mFont.tahoma_7_green2.drawString(a, lastText, iVar8 + iVar15 - 0x1d, iVar9 + 6, mFont.RIGHT);
                    }
                }
            }
        }
        local_c = local_c + 1;
        if (currentListLength <= local_c)
        {
            paintScrollArrows(a);
            return;
        }
    }
}

// RVA: 0x239CE0 Offset: 0x2388E0 VA: 0x10239CE0
public void paintFriendList(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    a.SetGray(0);
    if (currentListLength != 0)
    {
        for (int i = 0; i < currentListLength; i++)
        {
            int y = ITEM_HEIGHT * i + yScroll;
            a.SetGray(i == selected ? 0xf9ff4a : 0xe7dfd2);
            a.FillRect(xScroll + 24, y, wScroll - 24, ITEM_HEIGHT - 1);
            a.SetGray(i == selected ? 0x919600 : 0x987b55);
            a.FillRect(xScroll, y, 24, ITEM_HEIGHT - 1);
            ChatLine line = (ChatLine)vFriend.Get(i);
            Char chr = line.sender;
            int iconId;
            int ix = xScroll;
            int iy = y;
            if (chr.indexSpareSs == -1)
            {
                BodyPartSet pair = GameScr.parts[chr.headPartId];
                int sel = Char.intArrayArrayArray_fqp[0][0][0];
                iconId = pair.entries_mjb[sel].id;
                PartImage tile = pair.entries_mjb[sel];
                ix = tile.dx + xScroll;
                iy = y + 3 + tile.dy;
            }
            else
            {
                iconId = chr.indexSpareSs;
            }
            SmallImage.PaintPart(a, iconId, ix, iy, 0, 0);
            a.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
            if (!line.isOnline)
            {
                mFont.tahoma_7_grey.drawString(a, chr.currStrLevel, xScroll + 29, y, 0);
            }
            else
            {
                mFont.tahoma_7b_green.drawString(a, chr.currStrLevel, xScroll + 29, y, 0);
            }
            mFont.tahoma_7_blue.drawString(a, line.text, xScroll + 29, y + 11, 0);
        }
        paintScrollArrows(a);
        return;
    }
    int h = mFont.tahoma_7.GetFontHeight();
    mFont.tahoma_7_green2.drawString(a, mResources.no_friend, wScroll / 2 + xScroll, hScroll / 2 - h / 2 + yScroll, 2);
}

// RVA: 0x238B70 Offset: 0x237770 VA: 0x10238B70
public Clan GetCurrentClan() {
    if (selected > 1 && clans != null)
    {
        if (selected <= clans.Length + 1)
        {
            return clans[selected - 2];
        }
    }
    return null;
}

// RVA: 0x21FE60 Offset: 0x21EA60 VA: 0x1021FE60 Slot: 20
public virtual void getCurrClanOtion() {
  ITEM_HEIGHT = 0x1e;
  Item[] arrBody = Char.GetMainChar().arrItemBody;
  Char ch = Char.GetMainChar();
  int total = arrBody.Length + ch.arrPetSkill.Length;
  int[] tab = intArray_lxg;
  currentListLength = total;
  cmyLim = ITEM_HEIGHT * total - hScroll;
  int v = tab[currentTabIndex];
  cmtoY = v;
  cmy = v;
  if (cmyLim < 0)
  {
    cmyLim = 0;
  }
  if (v < 0)
  {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmy > cmyLim)
  {
    cmtoY = 0;
    cmy = 0;
  }
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
}

// RVA: 0x2497B0 Offset: 0x2483B0 VA: 0x102497B0
public void updateKeyClansOption() {
    try
    {
    if (currentTabIndex == 0)
    {
        doFireGiaoDich();
    }
    if (currentTabIndex == 1)
    {
        panelActionHook();
    }
    if (currentTabIndex == 2)
    {
        doFirePotential();
    }
    if (currentTabIndex == 3)
    {
        if (stringArrayArray_lzf.Length == 4)
        {
            doFireAccountMenu();
        }
        else
        {
            doFireClan();
        }
    }
    if (currentTabIndex == 4)
    {
        doFireAccountMenu();
    }
    }
    catch (Exception ex)
    {
        Res.Log("Throw ex " + ex.StackTrace);
    }
}

// RVA: 0x238BC0 Offset: 0x2377C0 VA: 0x10238BC0
public void paintMessageLog(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    a.SetGray(0);
    if (logChat.Size() == 0)
    {
        mFont.tahoma_7_green2.drawString(a, mResources.no_msg, wScroll / 2 + xScroll, yScroll + 0x18 + (hScroll / 2 - mFont.tahoma_7.GetFontHeight() / 2), 2);
    }
    int local_10 = 0;
    if (0 < currentListLength)
    {
        do
        {
            int iVar5 = xScroll;
            int iVar9 = ITEM_HEIGHT;
            int iVar10 = wScroll;
            int iVar13 = ITEM_HEIGHT * local_10 + yScroll;
            int iVar6 = ITEM_HEIGHT * local_10 + yScroll;
            int iVar11 = ITEM_HEIGHT;
            int iVar7 = iVar11 - 1;
            if (iVar13 - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= iVar13 - cmy)
            {
                if (local_10 == 0)
                {
                    a.SetGray(0xe7dfd2);
                    a.FillRect(iVar5, iVar6, wScroll, iVar7);
                    Image img0;
                    if (selected == 0)
                    {
                        img0 = GameScr.dl_hvo;
                    }
                    else
                    {
                        img0 = GameScr.dl_hvn;
                    }
                    a.DrawImageCentered(img0, wScroll - 5 + xScroll, iVar6 + 2, GraphicsAnchors.anchorTopRight);
                    mFont font0;
                    if (selected == 0)
                    {
                        font0 = mFont.tahoma_7b_green2;
                    }
                    else
                    {
                        font0 = mFont.tahoma_7b_dark;
                    }
                    string text0;
                    if (!isViewChatServer)
                    {
                        text0 = mResources.on;
                    }
                    else
                    {
                        text0 = mResources.off;
                    }
                    font0.drawString(a, text0, xScroll + wScroll - 0x16, iVar6 + 7, 2);
                    mFont font1 = mFont.tahoma_7_grey;
                    string text1;
                    if (!isViewChatServer)
                    {
                        text1 = mResources.onPlease;
                    }
                    else
                    {
                        text1 = mResources.offPlease;
                    }
                    int align1 = mFont.LEFT;
                    if (iVar7 < 0)
                    {
                        iVar7 = iVar11;
                    }
                    font1.drawString(a, text1, xScroll + 5, (iVar7 >> 1) + iVar6 - 4, align1);
                }
                else
                {
                    int color1 = 0xe7dfd2;
                    if (local_10 == selected)
                    {
                        color1 = 0xf9ff4a;
                    }
                    a.SetGray(color1);
                    a.FillRect(iVar5 + 0x18, iVar6, iVar10 - 0x18, iVar7);
                    int color2 = 0x987b55;
                    if (local_10 == selected)
                    {
                        color2 = 0x919600;
                    }
                    a.SetGray(color2);
                    a.FillRect(iVar5, iVar13, 0x18, iVar9 - 1);
                    ChatLine chatLine = (ChatLine)logChat.Get(local_10 - 1);
                    Char sender = chatLine.sender;
                    int partId = sender.indexSpareSs;
                    int paintX = iVar5;
                    int paintY = iVar13;
                    if (partId == -1)
                    {
                        BodyPartSet pair = GameScr.parts[sender.headPartId];
                        int idx0 = Char.intArrayArrayArray_fqp[0][0][0];
                        PartImage tile = pair.entries_mjb[idx0];
                        short sVar3 = tile.id;
                        PartImage tile2 = pair.entries_mjb[idx0];
                        sbyte cVar1 = tile2.dx;
                        sbyte cVar2 = tile2.dy;
                        paintY = cVar2 + iVar13;
                        partId = (int)sVar3;
                        paintX = cVar1 + iVar5;
                    }
                    SmallImage.PaintPart(a, partId, paintX, paintY, 0, 0);
                    a.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
                    mFont.tahoma_7b_green2.drawString(a, sender.currStrLevel, iVar5 + 0x1d, iVar6, 0);
                    mFont font2;
                    if (chatLine.isSystem == false)
                    {
                        font2 = mFont.tahoma_7_blue;
                    }
                    else
                    {
                        font2 = mFont.tahoma_7_red;
                    }
                    string[] parts = Res.SplitString(chatLine.text, "|", 0);
                    font2.drawString(a, parts[2], iVar5 + 0x1d, iVar6 + 0xb, 0);
                }
            }
            local_10 = local_10 + 1;
        } while (local_10 < currentListLength);
    }
    paintScrollArrows(a);
}

// RVA: 0x220E60 Offset: 0x21FA60 VA: 0x10220E60 Slot: 21
public virtual void paintOverlayHook(mGraphics a) {
    paintScrollArrows(a);
}

// RVA: 0x22E2B0 Offset: 0x22CEB0 VA: 0x1022E2B0
public void updateKeyClans() {
  type = 3;
  SetIndex(0);
  setTabPlayerMenu();
  cmtoX = 0;
  cmx = 0;
  return;
}

// RVA: 0x249EF0 Offset: 0x248AF0 VA: 0x10249EF0
public void updateReceiveInfo(int a, int b) {
    string[] arr = cp.stringArray_fzi;
    string text = string.Concat(new string[] { mResources.received, " ", a.ToString(), "/", b.ToString() });
    arr[arr.Length - 1] = text;
}

// RVA: 0x24C280 Offset: 0x24AE80 VA: 0x1024C280
public void checkOptionSelect() {
    SoundMn snd;
    string[] arr;
    int[] lxg;
    int sel;
  snd = SoundMn.GetInstance();
  snd.getStrOption();
  arr = Panel.stringArray_lzj;
  currentListLength = arr.Length;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
  if (cmyLim < 0) {
    cmyLim = 0;
  }
  lxg = intArray_lxg;
  sel = lxg[currentTabIndex];
  cmtoY = sel;
  cmy = sel;
  if (sel < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
}

// RVA: 0x21DA80 Offset: 0x21C680 VA: 0x1021DA80 Slot: 6
public void stopAutoCrackBall() {
    chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
}

// RVA: 0x228A10 Offset: 0x227610 VA: 0x10228A10 Slot: 22
public virtual void paintClanHeader(mGraphics a) {
    Char chr = Char.GetChar();
    if (chr.clan == null)
    {
        Char chr2 = Char.GetChar();
        int power = chr2.GetPower();
        SmallImage.PaintPart(a, power, 0x19, 0x32, 0, 0x21);
        mFont.tahoma_7b_white.drawString(a, mResources.not_join_clan, (wScroll - 0x32) / 2 + 0x32, 0x14, mFont.CENTER);
        return;
    }
    else if (!isViewMember)
    {
        Char chr3 = Char.GetChar();
        Clan clan = chr3.clan;
        if (clan != null)
        {
            Char chr4 = Char.GetChar();
            int power = chr4.GetPower();
            SmallImage.PaintPart(a, power, 0x19, 0x32, 0, 0x21);
            mFont.tahoma_7b_white.drawStringBorder(a, clan.name, 0x3c, 4, mFont.LEFT, mFont.tahoma_7b_dark);
            mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.achievement_point, ": ", clan.powerPoint), 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.clan_point, ": ", clan.clanPoint.ToString()), 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.level, ": ", clan.level.ToString()), 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
            ScrollingText.DrawText(a, clan.slogan, 0x3c, 0x26, wScroll - 0x46, ITEM_HEIGHT, mFont.tahoma_7_yellow);
        }
    }
    else
    {
        Clan clan;
        if (currClan == null)
        {
            Char chr5 = Char.GetChar();
            clan = chr5.clan;
        }
        else
        {
            clan = currClan;
        }
        Char chr6 = Char.GetChar();
        int power = chr6.GetPower();
        SmallImage.PaintPart(a, power, 0x19, 0x32, 0, 0x21);
        mFont.tahoma_7b_white.drawStringBorder(a, clan.name, 0x3c, 4, mFont.LEFT, mFont.tahoma_7b_dark);
        string[] arr = new string[5];
        arr[0] = mResources.member;
        arr[1] = ": ";
        arr[2] = clan.currMember.ToString();
        arr[3] = "/";
        arr[4] = clan.maxMember.ToString();
        string text = string.Concat(arr);
        mFont.tahoma_7_yellow.drawStringBorder(a, text, 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(mResources.clan_leader, ": ", clan.text_gcv), 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
        ScrollingText.DrawText(a, clan.slogan, 0x3c, 0x26, wScroll - 0x46, ITEM_HEIGHT, mFont.tahoma_7_yellow);
    }
}

// RVA: 0x232890 Offset: 0x231490 VA: 0x10232890
public void updateKeyInTabBar() {
    bool[] boolArr; int sel; ClanMessage msg;
    int var1;
    ClanMessage var2;
  if (intArray_lzb == null) {
    return;
  }
  boolArr = GameCanvas.boolArray_hfq;
  if (boolArr == null) {
    LAB_10232aca:
    ;
  }
  var1 = 4;
  if (Main.isPC != false) {
    var1 = 0x17;
  }
  if (boolArr.Length <= var1) {
    LAB_10232acf:
    ;
  }
  if (!boolArr[var1]) {
    var1 = 6;
    if (Main.isPC != false) {
      var1 = 0x18;
    }
    if (!boolArr[var1]) {
      return;
    }
    var2 = GetCurrentBm();
    currMess = var2;
    sel = cSelected + 1;
    cSelected = sel;
    if (selected == 0) {
      if (intArray_lzb.Length + -1 < sel) {
        cSelected = 0;
      }
    }
    if ((1 < selected) && (isMessage != false)) {
      msg = currMess;
      if ((msg.stringArray_gdt != null) && (msg.stringArray_gdt.Length + -1 < cSelected)) {
        cSelected = 0;
      }
    }
  }
  else {
    var2 = GetCurrentBm();
    currMess = var2;
    sel = cSelected + -1;
    cSelected = sel;
    if ((selected == 0) && (sel < 0)) {
      cSelected = intArray_lzb.Length + -1;
    }
    if ((1 < selected) && (isMessage != false)) {
      msg = currMess;
      if ((msg.stringArray_gdt!= null) && (cSelected < 0)) {
        cSelected = msg.stringArray_gdt.Length + -1;
      }
    }
  }
  return;
}

// RVA: 0x22D3C0 Offset: 0x22BFC0 VA: 0x1022D3C0
public void setTabPetStatus() {
    type = 2;
    string[][] arr;
    if (GameCanvas.w > WIDTH_PANEL * 2)
    {
        arr = new string[][] { mResources.stringArray_lgl };
    }
    else
    {
        arr = new string[][] { mResources.stringArray_lgl, mResources.stringArray_lgm };
    }
    stringArrayArray_lzq = arr;
    stringArrayArrayArray_lzw[2] = stringArrayArray_lzq;
    SetIndex(0);
    if (currentTabIndex == 0)
    {
        updateKeySkill();
    }
    if (currentTabIndex == 1)
    {
        updateKeyBoxBag(true);
    }
    if (GameCanvas.w > WIDTH_PANEL * 2)
    {
        GameCanvas.panel2 = (Panel)(object)new MainGameScreen();
        Panel ns = (Panel)(object)GameCanvas.panel2;
        ns.stringArrayArrayArray_lzw[7] = new string[][] { new string[] { string.Empty } };
        ns.type = 7;
        ns.SetIndex(1);
        ns.updateKeyBoxBag(true);
        ns.currentTabIndex = 0;
        ns.show();
    }
}

// RVA: 0x22B890 Offset: 0x22A490 VA: 0x1022B890
public void setTabPetSkill() {
  pX = GameCanvas.pxLast + cmxMap;
  pY = GameCanvas.pyLast + cmyMap;
  int[] var2 = new int[stringArrayArrayArray_lzw.Length];
  intArray_lyz = var2;
  int var3 = 0;
  int[] num1 = intArray_lyz;
  while (true) {
    if (num1.Length <= var3) {
      return;
    }
    num1[var3] = unchecked((int)0xffffffff);
    var3 = var3 + 1;
  }
}

// RVA: 0x233650 Offset: 0x232250 VA: 0x10233650
public void setTabTool() {
  SoundMn snd = SoundMn.GetInstance();
  snd.charJump();
  string[] strings = Panel.stringArray_lzi;
  currentListLength = strings.Length;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  int num1 = currentListLength * ITEM_HEIGHT - hScroll;
  cmyLim = num1;
  if (num1 < 0) {
    cmyLim = 0;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  return;
}

// RVA: 0x22C470 Offset: 0x22B070 VA: 0x1022C470
public void initTabClans() {
  type = 0xe;
  SetIndex(0);
  ITEM_HEIGHT = 0x18;
  currentListLength = stringArray_lzg.Length;
  cmtoY = 0;
  cmy = 0;
  cmyLim = currentListLength * 0x18 - hScroll;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  if (cmyLim < 0)
  {
    cmyLim = 0;
  }
  cmtoX = 0;
  cmx = 0;
}

// RVA: 0x22F780 Offset: 0x22E380 VA: 0x1022F780
public void SetCurrentBm(ClanMessage a) {
    cp = new ChatPopup();
    string text = "|0|";
    text = string.Concat(text, a.playerName);
    text = string.Concat(text, "\n|1|", Member.getRole(a.role));
    int i = 0;
    while (true)
    {
        if (myMember.Size() <= i)
        {
            break;
        }
        Member elem = (Member)myMember.Get(i);
        if (a.playerId == elem.ID)
        {
            text = string.Concat(new string[] { text, "\n|5|", mResources.clan_capsuledonate, ": ", elem.clanPoint.ToString() });
            text = string.Concat(new string[] { text, "\n|5|", mResources.clan_capsuleself, ": ", elem.curClanPoint.ToString() });
            text = string.Concat(new string[] { text, "\n|4|", mResources.give_pea, ": ", elem.donate.ToString(), mResources.time });
            text = string.Concat(new string[] { text, "\n|4|", mResources.receive_pea, ": ", elem.receive_donate.ToString(), mResources.time });
            intArray_mcc = new int[] { elem.head, elem.leg, elem.body };
            break;
        }
        i++;
    }
    text = string.Concat(text, "\n--");
    int j = 0;
    while (true)
    {
        if (a.stringArray_gdn.Length <= j)
        {
            if (a.type == 1)
            {
                text = string.Concat(new string[] { text, "\n|6|", mResources.received, " ", a.recieve.ToString(), "/", a.maxCap.ToString() });
            }
            SetNamedEntity(cp, text);
            charInfo = null;
            return;
        }
        text = string.Concat(text, "\n", a.stringArray_gdn[j]);
        j++;
    }
}

// RVA: 0x22E2F0 Offset: 0x22CEF0 VA: 0x1022E2F0
public void SetCurrentItem(Item a) {
    try
    {
    cp = new ChatPopup();
    string local_1c = string.Empty;
    sbyte gender = a.template.gender;
    Char ch = Char.GetChar();
    if ((int)gender != ch.planet)
    {
        if (gender == 0)
        {
            local_1c = string.Concat(local_1c, "\n|7|1|", mResources.from_earth);
        }
        else if (gender == 1)
        {
            local_1c = string.Concat(local_1c, "\n|7|1|", mResources.from_namec);
        }
        else if (gender == 2)
        {
            local_1c = string.Concat(local_1c, "\n|7|1|", mResources.from_sayda);
        }
    }
    string local_20 = string.Empty;
    string uVar4 = local_1c;
    bool bVar2 = false;
    if (a.itemOption != null)
    {
        uint uVar10 = 0;
        while (true)
        {
            if (a.itemOption.Length <= (int)uVar10)
            {
                break;
            }
            ItemOption optS = a.itemOption[uVar10];
            if (optS.optionTemplate.id == 0x48)
            {
                local_20 = string.Concat(" [+", a.itemOption[uVar10].param.ToString(), "]");
            }
            uVar10 = uVar10 + 1;
        }
        bVar2 = false;
        uint u2 = 0;
        while (true)
        {
            if (a.itemOption.Length <= (int)u2)
            {
                break;
            }
            ItemOption optT = a.itemOption[u2];
            if (optT.optionTemplate.id == 0x29)
            {
                bVar2 = true;
                if (optT.param == 1)
                {
                    uVar4 = string.Concat(uVar4, "|0|1|", a.template.name, local_20);
                    local_1c = uVar4;
                }
                if (optT.param == 2)
                {
                    uVar4 = string.Concat(uVar4, "|2|1|", a.template.name, local_20);
                    local_1c = uVar4;
                }
                if (optT.param == 3)
                {
                    uVar4 = string.Concat(uVar4, "|8|1|", a.template.name, local_20);
                    local_1c = uVar4;
                }
                if (optT.param == 4)
                {
                    uVar4 = string.Concat(uVar4, "|7|1|", a.template.name, local_20);
                    local_1c = uVar4;
                }
            }
            u2 = u2 + 1;
        }
        if (!bVar2)
        {
            string[] nameArr = new string[7];
            nameArr[0] = uVar4;
            nameArr[1] = "|0|1|";
            nameArr[2] = a.template.name;
            nameArr[3] = local_20;
            nameArr[4] = " [";
            nameArr[5] = a.template.id.ToString();
            nameArr[6] = "]";
            local_1c = string.Concat(nameArr);
        }
    }
    else
    {
        string[] nameArr = new string[7];
        nameArr[0] = uVar4;
        nameArr[1] = "|0|1|";
        nameArr[2] = a.template.name;
        nameArr[3] = local_20;
        nameArr[4] = " [";
        nameArr[5] = a.template.id.ToString();
        nameArr[6] = "]";
        local_1c = string.Concat(nameArr);
    }
    if (a.itemOption != null)
    {
        uint uVar10 = 0;
        while (a.itemOption.Length > (int)uVar10)
        {
            ItemOption opt = a.itemOption[uVar10];
            string tmplName = opt.optionTemplate.name;
            if (tmplName.StartsWith("$"))
            {
                string shortStr = opt.getOptionName();
                if (opt.param == 1)
                {
                    local_1c = string.Concat(local_1c, "\n|1|1|", shortStr);
                }
                if (opt.param == 0)
                {
                    local_1c = string.Concat(local_1c, "\n|0|1|", shortStr);
                }
            }
            else
            {
                string disp = opt.getOptionString();
                if (!disp.Equals(string.Empty))
                {
                    if (opt.optionTemplate.id == 0x48)
                    {
                        uVar10 = uVar10 + 1;
                        continue;
                    }
                    if (opt.optionTemplate.id == 0x66)
                    {
                        cp.starSlot = (sbyte)a.itemOption[uVar10].param;
                    }
                    else if (opt.optionTemplate.id == 0x6b)
                    {
                        cp.maxStarSlot = (sbyte)a.itemOption[uVar10].param;
                    }
                    else if (0 < opt.optionTemplate.color)
                    {
                        string[] arr2 = new string[5];
                        arr2[0] = local_1c;
                        arr2[1] = "\n|";
                        arr2[2] = opt.optionTemplate.color.ToString();
                        arr2[3] = "|1|";
                        arr2[4] = disp;
                        local_1c = string.Concat(arr2);
                    }
                    else
                    {
                        local_1c = string.Concat(local_1c, "\n|1|1|", disp);
                    }
                }
            }
            if (opt.optionTemplate.id == 0xe4)
            {
                mSystem.println(string.Concat("========>>> ", opt.optionTemplate.name, "_", opt.param.ToString()));
                if (opt.param > 7)
                {
                    int cnt = 0;
                    while (cnt < a.itemOption[uVar10].param - 7)
                    {
                        cp.boolArray_gar[cnt + 7] = true;
                        cnt = cnt + 1;
                    }
                }
            }
            uVar10 = uVar10 + 1;
        }
    }
    string resultText;
    if (currItem.template.strRequire < 2)
    {
        resultText = string.Concat(local_1c, "\n|6|1|");
    }
    else
    {
        string pricePart = string.Concat(mResources.pow_request, ": ", currItem.template.strRequire.ToString());
        int priceVal = currItem.template.strRequire;
        Char ch2 = Char.GetChar();
        if (ch2.cPower < (long)priceVal)
        {
            string mid = string.Concat(local_1c, "\n|3|1|", pricePart);
            string[] arr3 = new string[5];
            arr3[0] = mid;
            arr3[1] = "\n|3|1|";
            arr3[2] = mResources.your_pow;
            arr3[3] = ": ";
            arr3[4] = Char.GetChar().cPower.ToString();
            resultText = string.Concat(arr3);
        }
        else
        {
            resultText = string.Concat(local_1c, "\n|6|1|", pricePart);
        }
    }
    currItem.compare = CountItem(currItem);
    resultText = string.Concat(resultText, "\n--");
    resultText = string.Concat(resultText, "\n|6|", a.template.description);
    if (!a.reason.Equals(string.Empty))
    {
        if (!a.template.description.Equals(string.Empty))
        {
            resultText = string.Concat(resultText, "\n--");
        }
        resultText = string.Concat(resultText, "\n|2|", a.reason);
    }
    if (0 < cp.maxStarSlot)
    {
        resultText = string.Concat(resultText, "\n\n");
    }
    SetNamedEntity(cp, resultText);
    idIcon = (int)a.template.iconID;
    intArray_mcc = null;
    charInfo = null;
    return;
    }
    catch (Exception ex)
    {
        mSystem.println("ex " + ex.StackTrace);
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void paintClanTabHook(mGraphics a) { }

// RVA: 0x245A00 Offset: 0x244600 VA: 0x10245A00
public void setTabClans() {
    if (currentTabIndex != 0)
    {
        if (currentTabIndex == 1)
        {
            panelActionHook();
        }
        return;
    }
    if (selected == -1)
    {
        return;
    }
    if (vItemCombine.Size() == 0)
    {
        return;
    }
    if (selected == vItemCombine.Size())
    {
        keyTouchCombine = -1;
        selected = GameCanvas.isTouch ? -1 : 0;
        TopNotifyBanner.Start();
        ((Service)(object)Service.GetInstance()).getResource(1, vItemCombine);
        return;
    }
    if (selected > vItemCombine.Size() - 1)
    {
        return;
    }
    currItem = (Item)((Panel)(object)GameCanvas.panel).vItemCombine.Get(selected);
    MyVector vec = new MyVector();
    vec.Add(new Command(mResources.GETOUT, this, 6001, currItem));
    if (currItem == null)
    {
        cp = null;
    }
    else
    {
        GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
        SetCurrentItem(currItem);
    }
}

// RVA: 0x231910 Offset: 0x230510 VA: 0x10231910
public void initLogMessage() {
    if (currentTabIndex == 0)
    {
        if (Equals(GameCanvas.panel))
        {
            panelUpdateHook();
        }
        if (Equals(GameCanvas.panel2))
        {
            moveCamera();
        }
    }
    if (currentTabIndex == 1 || currentTabIndex == 2)
    {
        moveCamera();
    }
}

// RVA: 0x22D7D0 Offset: 0x22C3D0 VA: 0x1022D7D0
public void setTabMessage() {
    type = 12;
    string[][] arr;
    if (GameCanvas.w > WIDTH_PANEL * 2)
    {
        arr = new string[][] { mResources.stringArray_lgn };
    }
    else
    {
        arr = new string[][] { mResources.stringArray_lgn, mResources.stringArray_lgm };
    }
    stringArrayArray_lzr = arr;
    stringArrayArrayArray_lzw[type] = stringArrayArray_lzr;
    SetIndex(0);
    if (currentTabIndex == 0)
    {
        updateKeyCombine();
    }
    if (currentTabIndex == 1)
    {
        updateKeyBoxBag(true);
    }
    if (GameCanvas.w > WIDTH_PANEL * 2)
    {
        GameCanvas.panel2 = (Panel)(object)new MainGameScreen();
        Panel ns = (Panel)(object)GameCanvas.panel2;
        ns.stringArrayArrayArray_lzw[7] = new string[][] { new string[] { string.Empty } };
        ns.type = 7;
        ns.SetIndex(1);
        ns.updateKeyBoxBag(true);
        ns.currentTabIndex = 0;
        ns.show();
    }
    combineSuccess = -1;
    isDoneCombine = true;
}

// RVA: 0x2298B0 Offset: 0x2284B0 VA: 0x102298B0 Slot: 23
public virtual void doFireAccountMenu() {
    if (selected < 0)
    {
        return;
    }
    if (SoundMn.IsDelAcc)
    {
        if (selected == Panel.stringArray_lzi.Length - 1)
        {
            Service svc = Service.GetInstance();
            svc.requestPean();
            return;
        }
    }
    Char chr = Char.GetChar();
    if (!chr.flagDefaultRx)
    {
        switch (selected)
        {
            case 0:
                closePanel();
                doFireOption();
                return;
            case 1:
            {
                Service svc = Service.GetInstance();
                svc.requestMapSelect(0x36);
                return;
                break;
            }
            case 2:
                chagenSlogan();
                return;
            case 3:
            {
                Service svc = Service.GetInstance();
                svc.sendFlag((sbyte)0, (sbyte)-1);
                TopNotifyBanner.Start();
                return;
                break;
            }
            case 4:
            {
                Service svc = Service.GetInstance();
                svc.requestChangeMap();
                return;
                break;
            }
            case 5:
            GameCanvas.CloseMenu();
            Char chr2 = Char.GetChar();
            int gold = chr2.GetGold();
            if (gold < 5)
            {
                GameCanvas.ShowInfo(mResources.not_enough_luong_world_channel);
                return;
            }
            if (chatTField == null)
            {
                chatTField = new ChatTextField();
                TField field = chatTField.tfChat;
                ChatTextField inst = ChatTextField.Instance();
                field.y = (GameCanvas.h - inst.tfChat.height) - 0x23;
            }
            chatTField.updateKey();
            chatTField.parentScreen = GameCanvas.panel;
            chatTField.strChat = mResources.world_channel_5_luong;
            chatTField.tfChat.hintText = mResources.CHAT;
            chatTField.to = string.Empty;
            chatTField.isShow = true;
            chatTField.tfChat.isFocused = true;
            chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
            if (!Main.isPC)
            {
                chatTField.startChat2(this, string.Empty);
            }
            return;
            case 6:
                updateKeyPetSkill();
                return;
            case 7:
                initOptionPanel();
                return;
            case 8:
                GameCanvas.loginScr.OpenAccountManager();
                return;
                break;
            case 9:
                if (!GameCanvas.loginScr.isLogin2)
                {
                    return;
                }
                {
                    SoundMn settings = SoundMn.GetInstance();
                    settings.backToLogin();
                    return;
                }
                break;
            default:
                return;
        }
        return;
    }
    switch (selected)
    {
        case 0:
            closePanel();
            doFireOption();
            return;
        case 1:
        {
            Service svc = Service.GetInstance();
            svc.requestMapSelect(0x36);
            return;
            break;
        }
        case 2:
            chagenSlogan();
            return;
        case 3:
        {
            TopNotifyBanner.Start();
            Service svc = Service.GetInstance();
            svc.transportNow();
            timeShow = 0x14;
            return;
            break;
        }
        case 4:
        {
            Service svc = Service.GetInstance();
            svc.sendFlag((sbyte)0, (sbyte)-1);
            TopNotifyBanner.Start();
            return;
            break;
        }
        case 5:
        {
            Char chr2 = Char.GetChar();
            if (chr2.status == 0xe)
            {
                GameCanvas.ShowInfo(mResources.can_not_do_when_die);
                return;
            }
            Service svc = Service.GetInstance();
            svc.requestChangeMap();
            return;
            break;
        }
        case 6:
            GameCanvas.CloseMenu();
            Char chr2b = Char.GetChar();
            int gold = chr2b.GetGold();
            if (gold < 5)
            {
                GameCanvas.ShowInfo(mResources.not_enough_luong_world_channel);
                return;
            }
            if (chatTField == null)
            {
                chatTField = new ChatTextField();
                TField field = chatTField.tfChat;
                ChatTextField inst = ChatTextField.Instance();
                field.y = (GameCanvas.h - inst.tfChat.height) - 0x23;
            }
            chatTField.updateKey();
            chatTField.parentScreen = GameCanvas.panel;
            chatTField.strChat = mResources.world_channel_5_luong;
            chatTField.tfChat.hintText = mResources.CHAT;
            chatTField.to = string.Empty;
            chatTField.isShow = true;
            chatTField.tfChat.isFocused = true;
            chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
            if (!Main.isPC)
            {
                chatTField.startChat2(this, string.Empty);
            }
            return;
        case 7:
            updateKeyPetSkill();
            return;
        case 8:
            initOptionPanel();
            return;
        case 9:
            GameCanvas.loginScr.OpenAccountManager();
            return;
            break;
        case 10:
            if (!GameCanvas.loginScr.isLogin2)
            {
                return;
            }
            {
                SoundMn settings = SoundMn.GetInstance();
                settings.backToLogin();
                return;
            }
            break;
        default:
            return;
    }
}

// RVA: 0x235250 Offset: 0x233E50 VA: 0x10235250
public void paintTopList(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    a.SetGray(0);
    if (currentListLength != 0)
    {
        int count = (hScroll + cmy) / 24 + 1;
        int minCount = hScroll / 24 + 1;
        if (count < minCount)
        {
            count = minCount;
        }
        if (currentListLength < count)
        {
            count = currentListLength;
        }
        int first = cmy / 24;
        if (count - 1 < first)
        {
            first = count - 1;
        }
        if (first < 0)
        {
            first = 0;
        }
        for (int i = first; i < count; i++)
        {
            int y = ITEM_HEIGHT * i + yScroll;
            a.SetGray(i == selected ? 0xf9ff4a : 0xe7dfd2);
            a.FillRect(xScroll + 24, y, wScroll - 24, ITEM_HEIGHT - 1);
            a.SetGray(i == selected ? 0x919600 : 0x987b55);
            a.FillRect(xScroll, y, 24, ITEM_HEIGHT - 1);
            TopInfo rec = (TopInfo)vTop.Get(i);
            int iconId;
            int ix = xScroll;
            int iy = y;
            int flip = 0;
            if (rec.headICON == -1)
            {
                BodyPartSet pair = GameScr.parts[rec.headID];
                int sel = Char.intArrayArrayArray_fqp[0][0][0];
                iconId = pair.entries_mjb[sel].id;
                PartImage tile = pair.entries_mjb[sel];
                ix = tile.dx + xScroll;
                iy = y + ITEM_HEIGHT - 2;
                flip = mGraphics.LEFT | mGraphics.BOTTOM;
            }
            else
            {
                iconId = rec.headICON;
            }
            SmallImage.PaintPart(a, iconId, ix, iy, 0, flip);
            a.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
            mFont font = rec.pId == Char.GetChar().cID ? mFont.tahoma_7b_red : mFont.tahoma_7b_green;
            font.drawString(a, rec.name, xScroll + 29, y, 0);
            mFont.tahoma_7_blue.drawString(a, rec.info, xScroll + 24 + wScroll - 29, y + 11, 1);
            string text = string.Concat(mResources.rank, ": ", rec.rank.ToString(), string.Empty);
            mFont.tahoma_7_green2.drawString(a, text, xScroll + 29, y + 11, 0);
        }
        paintScrollArrows(a);
    }
}

// RVA: 0x22C700 Offset: 0x22B300 VA: 0x1022C700
public void setTabSkill() {
  Char chr = Char.GetChar();
  currentListLength = chr.arrArchive.Length;
  SetIndex(0);
  int[] arr = intArray_lxg;
  type = 9;
  int num2 = currentListLength * ITEM_HEIGHT - hScroll;
  cmyLim = num2;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (num2 < 0) {
    cmyLim = 0;
  }
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = 0;
    cmy = 0;
  }
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  return;
}

// RVA: 0x249DB0 Offset: 0x2489B0 VA: 0x10249DB0
public void setTabMapTrans() {
    if (Panel.imgMap != null)
    {
        Image.Release(Panel.imgMap);
        Panel.imgMap = null;
    }
    TileMap.lastPlanetId = -1;
    TileMap.ensureLoaded();
    SmallImage.loadBigRMS();
    doRada();
    cmtoX = 0;
    cmx = 0;
}

// RVA: 0x2465E0 Offset: 0x2451E0 VA: 0x102465E0
public void setTabZone() {
    chatTField.strChat = mResources.input_clan_name_to_create;
    chatTField.tfChat.hintText = mResources.input_clan_name;
    chatTField.to = string.Empty;
    chatTField.isShow = true;
    chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
    if (!Main.isPC)
    {
        chatTField.startChat2(this, string.Empty);
    }
}

// RVA: 0x220E60 Offset: 0x21FA60 VA: 0x10220E60 Slot: 24
public virtual void paintDefaultBody(mGraphics a) {
    paintScrollArrows(a);
}

// RVA: 0x246C10 Offset: 0x245810 VA: 0x10246C10
public void setTabBox() {
    chatTField.strChat = mResources.input_clan_slogan;
    chatTField.tfChat.hintText = mResources.input_clan_slogan;
    chatTField.to = string.Empty;
    chatTField.isShow = true;
    chatTField.tfChat.isFocused = true;
    chatTField.tfChat.keyPressedAny(TField.TYPE_ANY);
    if (!Main.isPC)
    {
        chatTField.startChat2(this, string.Empty);
    }
}

// RVA: 0x246E40 Offset: 0x245A40 VA: 0x10246E40
public void setTabPetInventory() {
    if (selected < 0)
    {
        return;
    }
    if (vEnemy == null || selected < 0 || selected >= vEnemy.Size())
    {
        return;
    }
    ChatLine line = (ChatLine)vEnemy.Get(selected);
    if (line == null || line.sender == null)
    {
        return;
    }
    MyVector vec = new MyVector();
    currInfoItem = selected;
    vec.Add(new Command(mResources.REVENGE, this, 10000, line));
    vec.Add(new Command(mResources.DELETE, this, 10001, line));
    vec.Add(new Command("Thêm Vào\nDanh Sách\nKhống Chế", (ICommandHandler)(object)AutoCombatModule.instance, 13, line));
    vec.Add(new Command(mResources.den, this, 8004, line.sender.cID));
    GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
    paintChatManager(line);
}

// RVA: 0x2477E0 Offset: 0x2463E0 VA: 0x102477E0
public void showInfoItemMenu() {
    if (selected < 0)
    {
        return;
    }
    MyVector vec = new MyVector();
    currInfoItem = selected;
    vec.Add(new Command(mResources.change_flag, this, 10030, null));
    bool hasTimer = ((DelayTimerManager)(object)DelayTimerManager.instance).HasTimer(AutoController.timerAutoUseItem);
    vec.Add(new Command(hasTimer ? "Dừng Auto" : "Auto", (ICommandHandler)(object)AutoController.instance, 9, selected));
    vec.Add(new Command(mResources.BACK, this, 10031, null));
    GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
}

// RVA: 0x22F4F0 Offset: 0x22E0F0 VA: 0x1022F4F0
public void SetNamedEntity(ChatPopup a, string b) {
    int num4;
    int num2;
    string[] var3;
    a.isClip = false;
    num4 = Panel.WIDTH_PANEL;
    if (8 < a.maxStarSlot)
    {
        num4 = num4 + (a.maxStarSlot - 8) * 10;
    }
    a.sayWidth = num4;
    a.cx = X + 3;
    mFont mf = mFont.tahoma_7_red;
    var3 = mf.WrapText(b, a.sayWidth + -10);
    a.stringArray_fzi = var3;
    a.delay = 10000000;
    a.c = null;
    a.sayRun = 7;
    num4 = 0x17;
    if (a.maxStarSlot < 1)
    {
        num4 = 0x12;
    }
    num4 = a.stringArray_fzi.Length * 0xc + num4;
    a.ch = num4;
    if (GameCanvas.h + -0x50 < num4)
    {
        num4 = GameCanvas.h + -0x50;
        a.ch = num4;
        num4 = (a.stringArray_fzi.Length * 0xc - num4) + 0x11;
        a.lim = num4;
        if (num4 < 0)
        {
            a.lim = 0;
        }
        ChatPopup.cmyText = 0;
        a.isClip = true;
    }
    Menu num4m = GameCanvas.menu;
    a.cy = (num4m.menuWidth - a.ch) + -2;
    while (true)
    {
        if (9 < a.cy)
        {
            while (true)
            {
                num4 = a.cx;
                num2 = a.sayWidth;
                if (num2 + num4 <= GameCanvas.w + -5) break;
                a.cx = a.cx + -1;
            }
            a.dx = 0;
            a.iconID = 10;
            return;
        }
        a.cy = a.cy + 1;
        num4m = GameCanvas.menu;
        num4m.menuWidth = num4m.menuWidth + 1;
    }
}


// RVA: 0x232AE0 Offset: 0x2316E0 VA: 0x10232AE0
public void setTabTask() {
    moveCamera();
    updateKeyInTabBar();
}

// RVA: 0x22A6F0 Offset: 0x2292F0 VA: 0x1022A6F0 Slot: 25
public virtual void moveCamera() {
    if (currentListLength < 1)
    {
        return;
    }
    int keyIdx = 2;
    if (Main.isPC)
    {
        keyIdx = 0x15;
    }
    if (GameCanvas.boolArray_hfq[keyIdx])
    {
        int oldSel = selected;
        int newSel = oldSel - 1;
        selected = newSel;
        if (type == 0x18)
        {
            selected = oldSel - 3;
            if (selected < 0)
            {
                selected = 0;
            }
        }
        else if (newSel < 0)
        {
            if (Equals(GameCanvas.panel) && typeShop == 2 && currentTabIndex < 4 && intArray_lzo[currentTabIndex] > 1)
            {
                TopNotifyBanner.Start();
                Service svc = Service.GetInstance();
                int[] arr = intArray_lzp[currentTabIndex] < 1 ? intArray_lzo : intArray_lzp;
                svc.kigui(4, -1, (sbyte)currentTabIndex, arr[currentTabIndex] - 1, -1);
                return;
            }
            selected = currentListLength - 1;
            if (isClanOption)
            {
                selected = -1;
            }
        }
        intArray_mai[currentTabIndex] = selected;
        cSelected = 0;
        isClanOption = false;
        if (type == 0 && stringArrayArray_lzf.Length == 5 && currentTabIndex == 3)
        {
            if (selected == 0)
            {
                intArray_lzb = new int[stringArrayArray_mee.Length];
                for (int i = 0; i < intArray_lzb.Length; i++)
                {
                    intArray_lzb[i] = i;
                }
                if (isViewMember)
                {
                    goto LAB_ae82;
                }
                goto LAB_ae7b;
            }
            if (selected != 1 && !isSearchClan && selected > 0)
            {
                intArray_lzb = new int[1];
                for (int i = 0; i < intArray_lzb.Length; i++)
                {
                    intArray_lzb[i] = i;
                }
                goto LAB_ae7b;
            }
        }
        goto LAB_ae82;
    }
    keyIdx = 8;
    if (Main.isPC)
    {
        keyIdx = 0x16;
    }
    if (GameCanvas.boolArray_hfq[keyIdx])
    {
        int oldSel = selected;
        int newSel = oldSel + 1;
        selected = newSel;
        if (type == 0x18)
        {
            selected = oldSel + 3;
            if (currentListLength - 1 < selected)
            {
                selected = currentListLength - 1;
            }
        }
        else if (currentListLength - 1 < newSel)
        {
            if (Equals(GameCanvas.panel) && typeShop == 2 && currentTabIndex < 4 && intArray_lzo[currentTabIndex] > 1)
            {
                TopNotifyBanner.Start();
                if (intArray_lzp[currentTabIndex] < intArray_lzo[currentTabIndex] - 1)
                {
                    Service svc = Service.GetInstance();
                    svc.kigui(4, -1, (sbyte)currentTabIndex, intArray_lzp[currentTabIndex] + 1, -1);
                    return;
                }
                else
                {
                    Service svc = Service.GetInstance();
                    svc.kigui(4, -1, (sbyte)currentTabIndex, 0, -1);
                    return;
                }
            }
            selected = 0;
        }
        intArray_mai[currentTabIndex] = selected;
        cSelected = 0;
        isClanOption = false;
        if (type == 0 && stringArrayArray_lzf.Length == 5 && currentTabIndex == 3)
        {
            if (selected == 0)
            {
                intArray_lzb = new int[stringArrayArray_mee.Length];
                for (int i = 0; i < intArray_lzb.Length; i++)
                {
                    intArray_lzb[i] = i;
                }
                if (isViewMember)
                {
                    goto LAB_ae82;
                }
                goto LAB_ae7b;
            }
            if (selected != 1 && !isSearchClan && selected > 0)
            {
                intArray_lzb = new int[1];
                for (int i = 0; i < intArray_lzb.Length; i++)
                {
                    intArray_lzb[i] = i;
                }
                goto LAB_ae7b;
            }
        }
        goto LAB_ae82;
    }
    goto LAB_aeba;
    LAB_ae7b:
    isClanOption = true;
    LAB_ae82:
    cmtoY = selected * ITEM_HEIGHT - hScroll / 2;
    if (cmyLim < cmtoY)
    {
        cmtoY = cmyLim;
    }
    if (cmtoY < 0)
    {
        cmtoY = 0;
    }
    cmy = cmtoY;
    LAB_aeba:
    if (GameCanvas.bRun)
    {
        justRelease = false;
        if (!pointerIsDowning)
        {
            if (GameCanvas.isPointerHoldIn(xScroll, yScroll, wScroll, hScroll))
            {
                for (int i = 0; i < intArray_mdq.Length; i++)
                {
                    intArray_mdq[i] = GameCanvas.py;
                }
                pointerDownFirstX = GameCanvas.py;
                pointerIsDowning = true;
                isDownWhenRunning = cmRun != 0;
                cmRun = 0;
            }
            goto LAB_b1f3;
        }
        pointerDownTime = pointerDownTime + 1;
        if (pointerDownTime < 6)
        {
            indexMouse = -1;
        }
        else
        {
            if (pointerDownFirstX == GameCanvas.py && !isDownWhenRunning)
            {
                pointerDownFirstX = -1000;
                int sel = ITEM_HEIGHT > 0 ? (GameCanvas.py - yScroll + cmtoY) / ITEM_HEIGHT : -1;
                selected = sel;
                if (sel < 0 || currentListLength <= sel)
                {
                    selected = -1;
                }
                doFireCombine();
            }
            indexMouse = -1;
        }
        int diff = GameCanvas.py - intArray_mdq[0];
        if (diff != 0 && selected != -1)
        {
            selected = -1;
            cSelected = -1;
        }
        for (int u = intArray_mdq.Length; (u = u - 1) > 0;)
        {
            intArray_mdq[u] = intArray_mdq[u - 1];
        }
        intArray_mdq[0] = GameCanvas.py;
        cmtoY = cmtoY - diff;
        if (cmtoY < 0)
        {
            cmtoY = 0;
        }
        if (cmyLim < cmtoY)
        {
            cmtoY = cmyLim;
        }
        if (cmy < 0 || cmyLim < cmy)
        {
            diff = diff / 2;
        }
        int oldLxb = cmy;
        cmy = oldLxb - diff;
        int t = (int)(((ulong)((long)GameCanvas.h * 0x55555555L)) >> 0x20) - GameCanvas.h;
        wantUpdateList = oldLxb - diff < (t >> 1) - (t >> 0x1f);
    }
    LAB_b1f3:
    if (!GameCanvas.isPointerClick || !pointerIsDowning)
    {
        return;
    }
    justRelease = true;
    int first = intArray_mdq[0];
    GameCanvas.isPointerClick = false;
    if (Res.tan(GameCanvas.py - first) < 0x14 && Res.tan(GameCanvas.py - pointerDownFirstX) < 0x14 && !isDownWhenRunning)
    {
        cmtoY = cmy;
        cmRun = 0;
        pointerDownFirstX = -1000;
        selected = ITEM_HEIGHT > 0 ? (GameCanvas.py - yScroll + cmtoY) / ITEM_HEIGHT : -1;
        if (selected < 0 || currentListLength <= selected)
        {
            selected = -1;
        }
        doFireCombine();
        pointerDownTime = 0;
        waitToPerform = 10;
        SoundMn.GetInstance().stopMove();
        goto LAB_b4a1;
    }
    if (selected == -1 || pointerDownTime < 6)
    {
        if (selected == -1 && !isDownWhenRunning)
        {
            if (cmy < 0)
            {
                cmtoY = 0;
            }
            else if (cmy <= cmyLim)
            {
                int v = intArray_mdq[1] - intArray_mdq[2] - intArray_mdq[1] + GameCanvas.py;
                if (v < 0xb)
                {
                    cmRun = v < -10 ? 1000 : 0;
                }
                else
                {
                    cmRun = -1000;
                }
            }
            else
            {
                cmtoY = cmyLim;
            }
        }
    }
    else
    {
        waitToPerform = 1;
    }
    LAB_b4a1:
    pointerIsDowning = false;
    pointerDownTime = 0;
    GameCanvas.isPointerClick = false;
    return;
}

// RVA: 0x221E30 Offset: 0x220A30 VA: 0x10221E30 Slot: 26
public virtual void paintShop(mGraphics a) {
    try
    {
    if (type == 1)
    {
        if (currentTabIndex == stringArrayArray_lza.Length - 1)
        {
            if (GameCanvas.panel2 == null && typeShop != 2)
            {
                paintOverlayHook(a);
                return;
            }
        }
    }
    a.SetGray(0xff0000);
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    if (typeShop == 2)
    {
        if (Equals(GameCanvas.panel))
        {
            if (currentTabIndex < 4 && GameCanvas.isTouch)
            {
                if (cmy < -0x32)
                {
                    GameCanvas.paintShukiren(wScroll / 2 + xScroll, yScroll + 0x1e, a);
                }
                else if (cmy < 0)
                {
                    mFont.tahoma_7_grey.drawString(a, mResources.getDown, wScroll / 2 + xScroll, yScroll + 0xf, 2);
                }
                else if (-1 < cmyLim)
                {
                    if (cmyLim + 0x32 < cmy)
                    {
                        GameCanvas.paintShukiren(wScroll / 2 + xScroll, yScroll - 0x1e + hScroll, a);
                    }
                    else if ((uint)cmyLim < (uint)cmy)
                    {
                        mFont.tahoma_7_grey.drawString(a, mResources.getUp, wScroll / 2 + xScroll, hScroll + yScroll - 0x19, 2);
                    }
                }
            }
        }
        Char chShop = Char.GetChar();
        Item[] items = (chShop != null && chShop.arrItemShop != null && currentTabIndex >= 0 && currentTabIndex < chShop.arrItemShop.Length) ? chShop.arrItemShop[currentTabIndex] : null;
        if ((items == null || items.Length == 0) && type != 0x11)
        {
            mFont.tahoma_7_grey.drawString(a, mResources.notYetSell, wScroll / 2 + xScroll, hScroll / 2 + yScroll - 10, 2);
            return;
        }
    }
    a.Translate(0, -cmy);
    Char chShop2 = Char.GetChar();
    Item[] list = (chShop2 != null && chShop2.arrItemShop != null && currentTabIndex >= 0 && currentTabIndex < chShop2.arrItemShop.Length) ? chShop2.arrItemShop[currentTabIndex] : null;
    if (typeShop == 2 && (currentTabIndex == 4 || type == 0x11))
    {
        list = (chShop2 != null && chShop2.arrItemShop != null && chShop2.arrItemShop.Length > 4) ? chShop2.arrItemShop[4] : null;
        if (list == null || list.Length == 0)
        {
            mFont.tahoma_7_grey.drawString(a, mResources.notYetSell, wScroll / 2 + xScroll, hScroll / 2 + yScroll - 10, 2);
            return;
        }
    }
    if (list == null)
    {
        return;
    }
    int count = list.Length;
    for (int idx = 0; idx < count; idx++)
    {
        int baseX = xScroll;
        int baseY = yScroll;
        int rowX = baseX + 0x1a;
        int w_arg = wScroll;
        int innerW = w_arg - 0x1a;
        int rowY = idx * ITEM_HEIGHT + baseY;
        if (baseY + hScroll < rowY - cmy || rowY - cmy < baseY - ITEM_HEIGHT)
        {
            continue;
        }
        int bg = 0xe7dfd2;
        if (idx == selected)
        {
            bg = 0xf9ff4a;
        }
        a.SetGray(bg);
        a.FillRect(rowX, rowY, innerW, ITEM_HEIGHT - 1);
        int bg2 = 0x987b55;
        if (idx == selected)
        {
            bg2 = 0x919600;
        }
        a.SetGray(bg2);
        a.FillRect(baseX, rowY, 0x18, ITEM_HEIGHT - 1);
        Item item = list[idx];
        if (item != null)
        {
            string suffix = string.Empty;
            mFont font = mFont.tahoma_7_green2;
            if (item.isMe != 0 && typeShop == 2 && currentTabIndex < 4)
            {
                if (!Equals(GameCanvas.panel2))
                {
                    if (item.template.name.Length < 0x14)
                    {
                        font = mFont.tahoma_7b_green;
                    }
                }
            }
            if (item.itemOption != null)
            {
                int j = 0;
                while (j < item.itemOption.Length)
                {
                    ItemOption opt = item.itemOption[j];
                    if (opt.optionTemplate.id == 0x48)
                    {
                        suffix = string.Concat(" [+", opt.param.ToString(), "]");
                    }
                    opt = item.itemOption[j];
                    if (opt.optionTemplate.id == 0x29)
                    {
                        if (opt.param == 1)
                        {
                            font = Panel.CreateKrAt(0);
                        }
                        else if (opt.param == 2)
                        {
                            j++;
                            font = mFont.tahoma_7b_blue;
                        }
                        else if (opt.param == 3)
                        {
                            j++;
                            font = mFont.tahoma_7b_yellow;
                        }
                        else if (opt.param == 4)
                        {
                            font = mFont.tahoma_7b_red;
                            j++;
                        }
                    }
                    j++;
                }
            }
            string title = string.Concat(item.template.name, suffix);
            font.drawString(a, title, baseX + 0x1f, rowY + 1, 0);
            if (item.itemOption != null && item.itemOption.Length > 0)
            {
                string desc = string.Empty;
                if (item.itemOption[0] != null && item.itemOption[0].optionTemplate.id != 0x66 && item.itemOption[0].optionTemplate.id != 0x6b)
                {
                    desc = string.Concat(desc, item.itemOption[0].getOptionString());
                }
                mFont font2 = mFont.tahoma_7_blue;
                if (item.compare < 0 && item.template.type != 5)
                {
                    font2 = mFont.tahoma_7_red;
                }
                bool skipDraw = false;
                if (typeShop == 2)
                {
                    if (item.itemOption.Length > 1 && item.buyType != -1)
                    {
                        desc = string.Concat(desc, string.Empty);
                    }
                    if (item.buyType > 1)
                    {
                        skipDraw = true;
                    }
                }
                if (!skipDraw)
                {
                    font2.drawString(a, desc, baseX + 0x1f, rowY + 0xb, 0);
                }
            }
            if (item.buySpec > 0)
            {
                SmallImage.PaintPart(a, item.iconSpec, rowX + w_arg - 0x21, rowY + 9, 0, 3);
                mFont.tahoma_7b_blue.drawString(a, Res.formatNumber(item.buySpec), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
            }
            if (item.buyCoin != 0 || item.buyGold != 0)
            {
                if (typeShop != 2 && item.powerRequire == 0)
                {
                    if (item.buyCoin >= 1 && item.buyGold >= 1)
                    {
                        a.DrawImageSimple(Panel.imgXu, baseX + 0x13 + innerW, rowY + 7, 3);
                        mFont.tahoma_7b_yellow.drawString(a, Res.formatNumber(item.buyCoin), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
                        a.DrawImageSimple(Panel.imgLuong, baseX + 0x13 + innerW, rowY + 0x12, 3);
                        mFont.tahoma_7b_red.drawString(a, Res.formatNumber(item.buyGold), rowX + w_arg - 0x29, rowY + 0xc, mFont.RIGHT);
                    }
                    else if (item.buyCoin >= 1)
                    {
                        a.DrawImageSimple(Panel.imgXu, baseX + 0x13 + innerW, rowY + 7, 3);
                        mFont.tahoma_7b_yellow.drawString(a, Res.formatNumber(item.buyCoin), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
                        if (item.buyGold >= 1)
                        {
                            a.DrawImageSimple(Panel.imgLuong, baseX + 0x13 + innerW, rowY + 7, 3);
                            mFont.tahoma_7b_red.drawString(a, Res.formatNumber(item.buyGold), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
                        }
                    }
                    else if (item.buyGold >= 1)
                    {
                        a.DrawImageSimple(Panel.imgLuong, baseX + 0x13 + innerW, rowY + 7, 3);
                        mFont.tahoma_7b_red.drawString(a, Res.formatNumber(item.buyGold), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
                    }
                }
                if (typeShop == 2 && currentTabIndex < 4 && !Equals(GameCanvas.panel2))
                {
                    bool done = false;
                    if (item.buyCoin > 0 && item.buyGold > 0)
                    {
                        a.DrawImageSimple(Panel.imgXu, baseX + 0x13 + innerW, rowY + 7, 3);
                        mFont.tahoma_7b_yellow.drawString(a, Res.FormatLong(item.buyCoin), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
                        a.DrawImageSimple(Panel.imgLuong, baseX + 0x13 + innerW, rowY + 0x12, 3);
                        mFont.tahoma_7b_red.drawString(a, Res.FormatLong(item.buyGold), rowX + w_arg - 0x29, rowY + 0xc, mFont.RIGHT);
                        done = true;
                    }
                    if (!done)
                    {
                        if (item.buyCoin > 0)
                        {
                            a.DrawImageSimple(Panel.imgXu, baseX + 0x13 + innerW, rowY + 7, 3);
                            mFont.tahoma_7b_yellow.drawString(a, Res.FormatLong(item.buyCoin), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
                        }
                        if (item.buyGold > 0)
                        {
                            a.DrawImageSimple(Panel.imgLuong, baseX + 0x13 + innerW, rowY + 7, 3);
                            mFont.tahoma_7b_red.drawString(a, Res.FormatLong(item.buyGold), rowX + w_arg - 0x29, rowY + 1, mFont.RIGHT);
                        }
                        try
                        {
                            mFont.tahoma_7b_dark.drawString(a, item.nameNguoiKyGui, rowX + innerW, rowY + 1 + mFont.tahoma_7b_red.GetFontHeight(), mFont.RIGHT);
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
            }
            SmallImage.PaintPart(a, item.template.iconID, baseX + 0xc, (ITEM_HEIGHT - 1) / 2 + rowY, 0, 3);
            if (item.quantity > 1)
            {
                string lvl = string.Concat(string.Empty, item.quantity.ToString());
                mFont.tahoma_7_yellow.drawString(a, lvl, baseX + 0x18, (ITEM_HEIGHT - 1 - mFont.tahoma_7_yellow.GetFontHeight()) + rowY, 1);
            }
            if (item.newItem && GameCanvas.gameTick % 10 > 5)
            {
                a.DrawImageSimple(Panel.imgNew, baseX + 0xc, rowY + 0x13, 3);
            }
        }
        if (typeShop == 2 && (Equals(GameCanvas.panel2) || currentTabIndex == 4))
        {
            Item cur = list[idx];
            sbyte t = cur.buyType;
            if (t == 1)
            {
                mFont.tahoma_7_green.drawString(a, mResources.dangban, rowX + w_arg - 0x1f, rowY + 1, mFont.RIGHT);
                if (cur.buyCoin != -1)
                {
                    a.DrawImageSimple(Panel.imgXu, baseX + 0x13 + innerW, rowY + 0x13, 3);
                    mFont.tahoma_7b_yellow.drawString(a, Res.FormatLong(cur.buyCoin), rowX + w_arg - 0x29, rowY + 0xd, mFont.RIGHT);
                }
                else if (cur.buyGold != -1)
                {
                    a.DrawImageSimple(Panel.imgLuongKhoa, baseX + 0x13 + innerW, rowY + 0x11, 3);
                    mFont.tahoma_7b_red.drawString(a, Res.FormatLong(cur.buyGold), rowX + w_arg - 0x29, rowY + 0xb, mFont.RIGHT);
                }
            }
            else if (t == 2)
            {
                mFont.tahoma_7b_blue.drawString(a, mResources.daban, rowX + w_arg - 0x1f, rowY + 1, mFont.RIGHT);
                if (cur.buyCoin != -1)
                {
                    a.DrawImageSimple(Panel.imgXu, baseX + 0x13 + innerW, rowY + 0x11, 3);
                    mFont.tahoma_7b_yellow.drawString(a, Res.FormatLong(cur.buyCoin), rowX + w_arg - 0x29, rowY + 0xb, mFont.RIGHT);
                }
                else if (cur.buyGold != -1)
                {
                    a.DrawImageSimple(Panel.imgLuongKhoa, baseX + 0x13 + innerW, rowY + 0x11, 3);
                    mFont.tahoma_7b_red.drawString(a, Res.FormatLong(cur.buyGold), rowX + w_arg - 0x29, rowY + 0xb, mFont.RIGHT);
                }
            }
        }
    }
    paintScrollArrows(a);
    }
    catch (Exception)
    {
    }
}

// RVA: 0x24C5B0 Offset: 0x24B1B0 VA: 0x1024C5B0
public void paintPetSkill() {
    switch (selected)
    {
        case 0:
            SoundMn.GetInstance().panelClick();
            break;
        case 1:
            SoundMn.GetInstance().pauseAirShip();
            break;
        case 2:
            SoundMn.GetInstance().soundToolOption();
            break;
        case 3:
            if (!Main.isPC)
            {
                SoundMn.GetInstance().openDialog();
                break;
            }
            goto case 4;
        case 4:
            if (!Main.isPC)
            {
                goto case 5;
            }
            GameCanvas.ShowConfirm(mResources.changeSizeScreen, new Command(mResources.YES, this, 170391, null), new Command(mResources.NO, this, 4005, null));
            break;
        case 5:
            SoundMn.GetInstance().analogToolOption();
            break;
    }
}

// RVA: 0x24A190 Offset: 0x248D90 VA: 0x1024A190
public void AddChatLine(sbyte a, string b, short c) {
    ChatVip triple = new ChatVip();
    triple.duration = a;
    triple.id = c;
    Command cmd1 = new Command(mResources.YES, this, 3003, triple);
    Command cmd2 = new Command(mResources.NO, this, 4005, null);
    GameCanvas.ShowConfirm(b, cmd1, cmd2);
}

// RVA: 0x24B270 Offset: 0x249E70 VA: 0x1024B270
public void paintClans(mGraphics a) {
    GameScr canvas = GameScr.getNpcTask();
    canvas.paint_ios_bg(a);
    paintMapInfo(a);
    if (GameCanvas.gameTick % 4 == 0)
    {
        a.DrawImageSimple(ItemMap.imageFlare, xS, yS + 0xf, mGraphics.BOTTOM | mGraphics.HCENTER);
    }
    if (typeCombine == 0)
    {
        for (int i = 0; i < intArray_mhh.Length; i++)
        {
            SmallImage.PaintPart(a, iconID1, xS, yS, 0, mGraphics.HCENTER | mGraphics.VCENTER);
            if (isPaintCombine)
            {
                SmallImage.PaintPart(a, iconID2, intArray_mhi[i], intArray_mhj[i], 0, mGraphics.HCENTER | mGraphics.VCENTER);
            }
        }
    }
    else if (typeCombine == 1)
    {
        if (!isPaintCombine)
        {
            SmallImage.PaintPart(a, iconID3, xS, yS, 0, mGraphics.HCENTER | mGraphics.VCENTER);
        }
        else
        {
            int i = 0;
            while (i < intArray_mhh.Length)
            {
                SmallImage.PaintPart(a, iconID1, intArray_mhi[0], intArray_mhj[0], 0, mGraphics.VCENTER | mGraphics.HCENTER);
                SmallImage.PaintPart(a, iconID2, intArray_mhi[1], intArray_mhj[1], 0, mGraphics.VCENTER | mGraphics.HCENTER);
                i++;
            }
        }
    }
    else if (typeCombine == 2)
    {
        if (isPaintCombine)
        {
            for (int i = 0; i < intArray_mhh.Length; i++)
            {
                SmallImage.PaintPart(a, iconID1, intArray_mhi[i], intArray_mhj[i], 0, mGraphics.HCENTER | mGraphics.VCENTER);
            }
        }
        else
        {
            SmallImage.PaintPart(a, iconID3, xS, yS, 0, mGraphics.HCENTER | mGraphics.VCENTER);
        }
    }
    else if (typeCombine == 3)
    {
        short part = isPaintCombine ? iconID1 : iconID3;
        SmallImage.PaintPart(a, part, xS, yS, 0, mGraphics.HCENTER | mGraphics.VCENTER);
    }
    else if (typeCombine == 4)
    {
        if (isPaintCombine)
        {
            for (int i = 0; i < shortArray_mhw.Length; i++)
            {
                SmallImage.PaintPart(a, shortArray_mhw[i], intArray_mhi[i], intArray_mhj[i], 0, mGraphics.HCENTER | mGraphics.VCENTER);
            }
        }
        else if (iconID3 != -1)
        {
            SmallImage.PaintPart(a, iconID3, xS, yS, 0, mGraphics.HCENTER | mGraphics.VCENTER);
        }
    }
}

// RVA: 0x24C120 Offset: 0x24AD20 VA: 0x1024C120
public void initOptionPanel() {
    SoundMn num1s;
    string[] num1a;
    int num1i;
    int[] num1b;
  type = 0x13;
  SetIndex(0);
  num1s = SoundMn.GetInstance();
  num1s.getStrOption();
  num1a = Panel.stringArray_lzj;
  currentListLength = num1a.Length;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  num1i = currentListLength * ITEM_HEIGHT - hScroll;
  cmyLim = num1i;
  if (num1i < 0) {
    cmyLim = 0;
  }
  num1b = intArray_lxg;
  num1i = num1b[currentTabIndex];
  cmtoY = num1i;
  cmy = num1i;
  if (num1i < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  cmtoX = 0;
  cmx = 0;
  return;
}


// RVA: 0x220E70 Offset: 0x21FA70 VA: 0x10220E70 Slot: 27
public virtual void updateKeyBoxBag(bool a) {
    Char num1c;
    Item[] num1a;
    Char num2c;
    int num2i;
    int[] num1b;
    int num3;
  num1c = Char.GetChar();
  num1a = num1c.arrItemBody;
  num2c = Char.GetChar();
  num2i = num1a.Length + num2c.arrItemBag.Length;
  num1b = intArray_lxg;
  num3 = num2i * 0x18 - hScroll;
  currentListLength = num2i;
  ITEM_HEIGHT = 0x18;
  cmyLim = num3;
  num2i = num1b[currentTabIndex];
  cmtoY = num2i;
  cmy = num2i;
  if (num3 < 0) {
    cmyLim = 0;
  }
  if (num2i < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = 0;
    cmy = 0;
  }
  if (a != false) {
    selected = -(GameCanvas.isTouch != false ? 1 : 0);
  }
  return;
}


// RVA: 0x21FF90 Offset: 0x21EB90 VA: 0x1021FF90 Slot: 28
public virtual void paintCombine(mGraphics a) {
    a.SetGray(0xff0000);
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    Char mainChar = Char.GetMainChar();
    Item[] boxItems = mainChar.arrItemBody;
    Skill[] skills = Char.GetMainChar().arrPetSkill;
    int i = 0;
    while (true)
    {
        if (boxItems.Length + skills.Length <= i)
        {
            paintScrollArrows(a);
            return;
        }
        int rowY = ITEM_HEIGHT * i + yScroll;
        if (rowY - cmy > hScroll + yScroll || yScroll - ITEM_HEIGHT > rowY - cmy)
        {
            i = i + 1;
            continue;
        }
        Item item = null;
        if (i < boxItems.Length)
        {
            item = boxItems[i];
        }
        int color1;
        if (i == selected)
        {
            color1 = 0xf9ff4a;
        }
        else
        {
            color1 = 0xe7dfd2;
            if (boxItems.Length <= i)
            {
                color1 = 0xefece7;
            }
        }
        a.SetGray(color1);
        a.FillRect(xScroll + 0x24, rowY, wScroll - 0x24, ITEM_HEIGHT - 1);
        int color2;
        if (i == selected)
        {
            color2 = 0x919600;
        }
        else
        {
            color2 = 0x987b55;
            if (boxItems.Length <= i)
            {
                color2 = 0xb49f84;
            }
        }
        a.SetGray(color2);
        if (item != null)
        {
            for (int j = 0; j < item.itemOption.Length; j++)
            {
                if (item.itemOption[j].optionTemplate.id == 0x48 && item.itemOption[j].param > 0)
                {
                    sbyte dir = ComputeDirection(item.itemOption[j].param);
                    if (ComputeOffset((int)dir) != -1)
                    {
                        a.SetGray(ComputeOffset((int)dir));
                    }
                }
            }
        }
        a.FillRect(xScroll, rowY, 0x22, ITEM_HEIGHT - 1);
        if (item == null)
        {
            if (boxItems.Length <= i)
            {
                Skill skill = skills[i - boxItems.Length];
                a.DrawImageCentered(GameScr.dl_huz, xScroll + 0x11, (ITEM_HEIGHT - 1) / 2 + rowY, 3);
                int partId;
                if (skill.template == null)
                {
                    mFont.tahoma_7_green2.drawString(a, skill.moreInfo, xScroll + 0x29, rowY + 5, 0);
                    partId = GameScr.efs[98].arrEfInfo[0].idImg;
                }
                else
                {
                    mFont.tahoma_7_blue.drawString(a, skill.template.name, xScroll + 0x29, rowY + 1, 0);
                    string lvlText = string.Concat(mResources.level, ": ", skill.point.ToString(), string.Empty);
                    mFont.tahoma_7_green2.drawString(a, lvlText, xScroll + 0x29, rowY + 0xb, 0);
                    partId = skill.template.iconId;
                }
                SmallImage.PaintPart(a, partId, xScroll + 0x11, (ITEM_HEIGHT - 1) / 2 + rowY, 0, 3);
            }
        }
        else
        {
            if (item.isSelect && ((Panel)GameCanvas.panel).type == 0xc)
            {
                int color3 = 0x5c482d;
                if (i == selected)
                {
                    color3 = 0x6b6f0b;
                }
                a.SetGray(color3);
                a.FillRect(xScroll, rowY, 0x22, ITEM_HEIGHT - 1);
            }
            string suffix = string.Empty;
            mFont font = mFont.tahoma_7_green2;
            if (item.itemOption != null)
            {
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    ItemOption opt = item.itemOption[j];
                    if (opt.optionTemplate.id == 0x48)
                    {
                        suffix = string.Concat(" [+", opt.param.ToString(), "]");
                    }
                    if (opt.optionTemplate.id == 0x29)
                    {
                        if (opt.param == 1)
                        {
                            font = CreateKrAt(0);
                        }
                        else if (opt.param == 2)
                        {
                            font = mFont.tahoma_7b_blue;
                        }
                        else if (opt.param == 3)
                        {
                            font = mFont.tahoma_7b_yellow;
                        }
                        else if (opt.param == 4)
                        {
                            font = mFont.tahoma_7b_red;
                        }
                    }
                }
            }
            string nameText = string.Concat(item.template.name, suffix);
            font.drawString(a, nameText, xScroll + 0x29, rowY + 1, 0);
            if (item.itemOption != null)
            {
                string desc = string.Empty;
                if (item.itemOption.Length != 0 && item.itemOption[0] != null && item.itemOption[0].optionTemplate.id != 0x66 && item.itemOption[0].optionTemplate.id != 0x6b)
                {
                    desc = string.Concat(desc, item.itemOption[0].getOptionString());
                }
                mFont descFont = mFont.tahoma_7_blue;
                if (item.compare < 0 && item.template.type != 5)
                {
                    descFont = mFont.tahoma_7_red;
                }
                string descText = desc;
                if (item.itemOption.Length > 1)
                {
                    for (int j = 1; j < 2; j++)
                    {
                        if (item.itemOption[j] != null && item.itemOption[j].optionTemplate.id != 0x66 && item.itemOption[j].optionTemplate.id != 0x6b)
                        {
                            descText = string.Concat(desc, ",", item.itemOption[j].getOptionString());
                            desc = descText;
                        }
                    }
                }
                descFont.drawString(a, descText, xScroll + 0x29, rowY + 0xb, mFont.LEFT);
            }
            SmallImage.PaintPart(a, item.template.iconID, xScroll + 0x11, (ITEM_HEIGHT - 1) / 2 + rowY, 0, 3);
            if (item.itemOption != null)
            {
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    DrawLayeredAlt(a, item.itemOption[j].optionTemplate.id, item.itemOption[j].param, xScroll, rowY, 0x22, ITEM_HEIGHT - 1);
                }
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    DrawLayered(a, item.itemOption[j].optionTemplate.id, item.itemOption[j].param, xScroll, rowY, 0x22, ITEM_HEIGHT - 1);
                }
            }
            if (item.quantity > 1)
            {
                string countText = string.Concat(string.Empty, item.quantity.ToString());
                int fontHeight = mFont.tahoma_7_yellow.GetFontHeight();
                mFont.tahoma_7_yellow.drawString(a, countText, xScroll + 0x22, (ITEM_HEIGHT - 1 - fontHeight) + rowY, 1);
            }
        }
        i = i + 1;
    }
}

// RVA: 0x24D170 Offset: 0x24BD70 VA: 0x1024D170
public void doFireMainMenu() {
    switch (selected)
    {
        case 0:
        {
            GameCanvas.CloseMenu();
            if (chatTField == null)
            {
                chatTField = new ChatTextField();
                chatTField.tfChat.y = GameCanvas.h - ChatTextField.Instance().tfChat.height - 0x23;
                chatTField.updateKey();
                chatTField.parentScreen = GameCanvas.panel;
            }
            chatTField.tfChat.SetText(string.Empty);
            chatTField.strChat = mResources.input_Inventory_Pass;
            chatTField.tfChat.hintText = mResources.input_Inventory_Pass;
            chatTField.to = string.Empty;
            chatTField.isShow = true;
            chatTField.tfChat.isFocused = true;
            chatTField.tfChat.isPassword = true;
            chatTField.tfChat.keyPressedAny(TField.TYPE_NUMERIC);
            if (Main.isPC)
            {
                return;
            }
            chatTField.startChat2(this, string.Empty);
            return;
        }
        case 1:
        {
            Service svc = Service.GetInstance();
            svc.addFriendById(0, -1);
            TopNotifyBanner.Start();
            return;
            break;
        }
        case 2:
        {
            Service svc = Service.GetInstance();
            svc.enemy(0, -1);
            TopNotifyBanner.Start();
            return;
            break;
        }
        case 3:
        {
            type = 8;
            SetIndex(0);
            ITEM_HEIGHT = 0x18;
            currentListLength = logChat.Size() + 1;
            cmyLim = ITEM_HEIGHT * currentListLength - hScroll;
            if (cmyLim < 0)
            {
                cmyLim = 0;
            }
            cmtoY = intArray_lxg[currentTabIndex];
            cmy = intArray_lxg[currentTabIndex];
            if (cmtoY < 0)
            {
                cmtoY = 0;
                cmy = 0;
            }
            if (cmyLim < cmy)
            {
                cmtoY = cmyLim;
                cmy = cmyLim;
            }
            cmtoX = 0;
            cmx = 0;
            selected = -(GameCanvas.isTouch ? 1 : 0);
            currentTabIndex = 0;
            if (chatTField != null)
            {
                return;
            }
            chatTField = new ChatTextField();
            chatTField.tfChat.y = GameCanvas.h - ChatTextField.Instance().tfChat.height - 0x23;
            chatTField.updateKey();
            chatTField.parentScreen = GameCanvas.panel;
            return;
            break;
        }
        case 4:
        {
            if (mResources.INDONESIA == 2)
            {
                string url = "http://dragonball.indonaga.com/coda/?username=";
                url = string.Concat(url, GameCanvas.loginScr.tfUser.text);
                doFireMapTrans();
                try
                {
                    ServerConfig.dd_hmr.SendPlatformRequest(url);
                }
                catch (Exception ex)
                {
                    ex.StackTrace.ToString();
                }
                return;
            }
            else
            {
                doFireMapTrans();
                Char ch = Char.GetChar();
                if (ch.taskMaint.id < 0xb)
                {
                    GameCanvas.ShowInfo(mResources.finishBomong);
                    return;
                }
                MoneyCharge.gI().UpdateAlt();
            }
            break;
        }
        case 5:
        {
            type = 0x16;
            SetIndex(0);
            currentListLength = Panel.stringArray_lzl.Length;
            ITEM_HEIGHT = 0x18;
            selected = -(GameCanvas.isTouch ? 1 : 0);
            cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
            if (cmyLim < 0)
            {
                cmyLim = 0;
            }
            cmtoY = intArray_lxg[currentTabIndex];
            cmy = intArray_lxg[currentTabIndex];
            if (cmtoY < 0)
            {
                cmtoY = 0;
                cmy = 0;
            }
            if (cmyLim < cmy)
            {
                cmtoY = cmyLim;
                cmy = cmyLim;
            }
            cmtoX = 0;
            cmx = 0;
            return;
            break;
        }
        default:
            return;
    }
}

// RVA: 0x227B30 Offset: 0x226730 VA: 0x10227B30 Slot: 29
public virtual void paintInventory(mGraphics a) {
    a.SetGray(0xff0000);
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    int size0 = vItemCombine.Size();
    if (size0 == 0)
    {
        if (stringArray_mes == null)
        {
            return;
        }
        uint uVar15 = 0;
        string[] arrMes = stringArray_mes;
        do
        {
            if (arrMes.Length <= (int)uVar15)
            {
                return;
            }
            mFont.tahoma_7b_dark.drawString(a, stringArray_mes[uVar15], wScroll / 2 + xScroll, yScroll + 5 + ((int)(uVar15 * 2) - stringArray_mes.Length) * 7 + hScroll / 2, 2);
            uVar15 = uVar15 + 1;
            arrMes = stringArray_mes;
        } while (true);
    }
    else
    {
        int local_8 = 0;
        while (true)
        {
            if (vItemCombine.Size() + 1 <= local_8)
            {
                paintScrollArrows(a);
                return;
            }
            int iVar3 = xScroll;
            int iVar8 = wScroll;
            int iVar9 = ITEM_HEIGHT;
            int iVar14 = iVar9 - 1;
            int iVar13 = ITEM_HEIGHT * local_8 + yScroll;
            int iVar12 = xScroll;
            int iVar4 = ITEM_HEIGHT * local_8 + yScroll;
            int iVar5 = ITEM_HEIGHT - 1;
            if (!(hScroll + yScroll < iVar13 - cmy || iVar13 - cmy < yScroll - ITEM_HEIGHT))
            {
                int size1 = vItemCombine.Size();
                if (local_8 == size1)
                {
                    if (1 <= vItemCombine.Size())
                    {
                        mFont headerFont;
                        bool useAlt = false;
                        if (!GameCanvas.isTouch)
                        {
                            if (local_8 == selected)
                            {
                                a.SetGray(0xf9ff4a);
                                a.FillRect(iVar12, iVar13, wScroll, iVar9 + 1);
                                useAlt = (local_8 == selected) && (keyTouchCombine == 1);
                            }
                        }
                        else
                        {
                            useAlt = (local_8 == selected) && (keyTouchCombine == 1);
                        }
                        int adjH = iVar14;
                        if (adjH < 0)
                        {
                            adjH = iVar9;
                        }
                        if (useAlt)
                        {
                            a.DrawImageCentered(GameScr.dl_hvm, wScroll / 2 + xScroll, (adjH >> 1) + iVar13 + 1, GraphicsAnchors.anchorCenter);
                            headerFont = mFont.tahoma_7b_green2;
                        }
                        else
                        {
                            a.DrawImageCentered(GameScr.dl_hvl, wScroll / 2 + xScroll, (adjH >> 1) + iVar13 + 1, GraphicsAnchors.anchorCenter);
                            headerFont = mFont.tahoma_7b_dark;
                        }
                        int adjH2 = iVar14;
                        if (adjH2 < 0)
                        {
                            adjH2 = iVar9;
                        }
                        headerFont.drawString(a, mResources.UPGRADE, wScroll / 2 + xScroll, (adjH2 >> 1) + iVar13 - 4, mFont.CENTER);
                    }
                }
                else
                {
                    int rowColor = 0xe7dfd2;
                    if (local_8 == selected)
                    {
                        rowColor = 0xf9ff4a;
                    }
                    a.SetGray(rowColor);
                    a.FillRect(iVar3 + 0x24, iVar13, iVar8 - 0x24, iVar14);
                    int barColor = 0x987b55;
                    if (local_8 == selected)
                    {
                        barColor = 0x919600;
                    }
                    a.SetGray(barColor);
                    Item item = (Item)vItemCombine.Get(local_8);
                    if (item == null)
                    {
                        a.FillRect(iVar12, iVar4, 0x22, iVar5);
                    }
                    else
                    {
                        uint scan = 0;
                        while (true)
                        {
                            if (item.itemOption.Length <= (int)scan)
                            {
                                break;
                            }
                            ItemOption optC = item.itemOption[scan];
                            if (optC.optionTemplate.id == 0x48 && 0 < item.itemOption[scan].param)
                            {
                                int optVal = item.itemOption[scan].param;
                                sbyte dir = ComputeDirection(optVal);
                                int off = ComputeOffset((int)dir);
                                if (off != -1)
                                {
                                    a.SetGray(ComputeOffset((int)dir));
                                }
                            }
                            scan = scan + 1;
                        }
                        a.FillRect(iVar12, iVar4, 0x22, iVar5);
                        string local_24 = string.Empty;
                        mFont curFont = mFont.tahoma_7_green2;
                        if (item.itemOption != null)
                        {
                            uint u2 = 0;
                            while (true)
                            {
                                if (item.itemOption.Length <= (int)u2)
                                {
                                    break;
                                }
                                ItemOption opt = item.itemOption[u2];
                                if (opt.optionTemplate.id == 0x48)
                                {
                                    string s1 = " [+";
                                    int val = item.itemOption[u2].param;
                                    local_24 = string.Concat(s1, val.ToString(), "]");
                                }
                                ItemOption opt2 = item.itemOption[u2];
                                if (opt2.optionTemplate.id == 0x29)
                                {
                                    if (item.itemOption[u2].param == 1)
                                    {
                                        curFont = CreateKrAt(0);
                                    }
                                    else if (item.itemOption[u2].param == 2)
                                    {
                                        curFont = mFont.tahoma_7b_blue;
                                    }
                                    else if (item.itemOption[u2].param == 3)
                                    {
                                        curFont = mFont.tahoma_7b_yellow;
                                    }
                                    else if (item.itemOption[u2].param == 4)
                                    {
                                        curFont = mFont.tahoma_7b_red;
                                    }
                                }
                                u2 = u2 + 1;
                            }
                        }
                        string title = string.Concat(item.template.name, local_24);
                        curFont.drawString(a, title, iVar3 + 0x29, iVar13 + 1, 0);
                        local_24 = string.Empty;
                        if (item.itemOption != null)
                        {
                            if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                            {
                                ItemOption first = item.itemOption[0];
                                if (first.optionTemplate.id != 0x66 && item.itemOption[0].optionTemplate.id != 0x6b)
                                {
                                    local_24 = string.Concat(local_24, first.getOptionString());
                                }
                            }
                            mFont secondFont = mFont.tahoma_7_blue;
                            if (item.compare < 0)
                            {
                                if (item.template.type != 5)
                                {
                                    secondFont = mFont.tahoma_7_red;
                                }
                            }
                            string secondText = local_24;
                            if (1 < item.itemOption.Length)
                            {
                                uint u3 = 1;
                                while (true)
                                {
                                    if (item.itemOption.Length <= (int)u3)
                                    {
                                        break;
                                    }
                                    if (item.itemOption[u3] != null)
                                    {
                                        ItemOption o3 = item.itemOption[u3];
                                        if (o3.optionTemplate.id != 0x66 && item.itemOption[u3].optionTemplate.id != 0x6b)
                                        {
                                            string sep = ",";
                                            string disp = item.itemOption[u3].getOptionString();
                                            secondText = string.Concat(local_24, sep, disp);
                                            local_24 = secondText;
                                        }
                                    }
                                    u3 = u3 + 1;
                                }
                            }
                            secondFont.drawString(a, secondText, iVar3 + 0x29, iVar13 + 0xb, mFont.LEFT);
                        }
                        short sVar1 = item.template.iconID;
                        SmallImage.PaintPart(a, (int)sVar1, iVar12 + 0x11, iVar5 / 2 + iVar4, 0, 3);
                        if (item.itemOption != null)
                        {
                            uint u4 = 0;
                            while (true)
                            {
                                if (item.itemOption.Length <= (int)u4)
                                {
                                    break;
                                }
                                ItemOption o4 = item.itemOption[u4];
                                DrawLayeredAlt(a, o4.optionTemplate.id, item.itemOption[u4].param, iVar12, iVar4, 0x22, iVar5);
                                u4 = u4 + 1;
                            }
                            uint u5 = 0;
                            while (true)
                            {
                                if (item.itemOption.Length <= (int)u5)
                                {
                                    break;
                                }
                                ItemOption o5 = item.itemOption[u5];
                                DrawLayered(a, o5.optionTemplate.id, item.itemOption[u5].param, iVar12, iVar4, 0x22, iVar5);
                                u5 = u5 + 1;
                            }
                        }
                        if (1 < item.quantity)
                        {
                            mFont badgeFont = mFont.tahoma_7_yellow;
                            string badgeText = string.Concat(string.Empty, item.quantity.ToString());
                            int fh = mFont.tahoma_7_yellow.GetFontHeight();
                            badgeFont.drawString(a, badgeText, iVar12 + 0x22, (iVar5 - fh) + iVar4, 1);
                        }
                    }
                }
            }
            local_8 = local_8 + 1;
        }
    }
}

// RVA: 0x2447A0 Offset: 0x2433A0 VA: 0x102447A0
public void doFireGameInfo() {
    if (selected < 0 || ll_miw == null || selected >= ll_miw.Size())
    {
        return;
    }
    infoSelect = selected;
    Command cmd = (Command)ll_miw.Get(selected);
    if (cmd == null)
    {
        return;
    }
    cmd.setType();
    if (cmd.caption != null && cmd.caption.Contains("[Status"))
    {
        chagenSlogan();
    }
}

// RVA: 0x220FB0 Offset: 0x21FBB0 VA: 0x10220FB0 Slot: 30
public virtual void paintBottomMoneyInfo(mGraphics a) {
    if (type == 13)
    {
        if (currentTabIndex == 2)
        {
            return;
        }
        if (Equals(GameCanvas.panel2))
        {
            return;
        }
    }
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    a.SetGray(0xb49f84);
    a.FillRect(X + 1, H - 15, W - 2, 14);
    a.SetGray(0x4d9983);
    a.FillRect(X + 1, H - 15, W - 2, 1);
    a.DrawImageSimple(imgXu, X + 11, H - 7, 3);
    a.DrawImageSimple(imgLuong, X + 75, H - 8, 3);
    mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(Char.GetChar().luongStr, string.Empty), X + 24, H - 13, mFont.LEFT, mFont.tahoma_7_grey);
    mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(Char.GetChar().luongKhoaStr, string.Empty), X + 85, H - 13, mFont.LEFT, mFont.tahoma_7_grey);
    a.DrawImageSimple(imgLuongKhoa, X + 130, H - 8, 3);
    mFont.tahoma_7_yellow.drawStringBorder(a, string.Concat(Char.GetChar().cName, string.Empty), X + 140, H - 13, mFont.LEFT, mFont.tahoma_7_grey);
}

// RVA: 0x23E0C0 Offset: 0x23CCC0 VA: 0x1023E0C0
public void paintClanInfo(mGraphics a) {
    if (currentTabIndex == stringArrayArray_lza.Length - 1 && GameCanvas.panel2 == null)
    {
        paintMyCharInfo(a);
        return;
    }
    if (selected < 0)
    {
        if (typeShop == 2)
        {
            mFont.tahoma_7_white.drawString(a, mResources.say_hello, X + 0x3c, 5, 0);
            mFont.tahoma_7_white.drawString(a, Panel.strWantToBuy, X + 0x3c, 0x11, 0);
            if (intArray_lzo != null && intArray_lzp != null && currentTabIndex >= 0 && currentTabIndex < intArray_lzo.Length && currentTabIndex < intArray_lzp.Length)
            {
                string[] arr = new string[5];
                arr[0] = mResources.page;
                arr[1] = " ";
                int num = intArray_lzp[currentTabIndex] + 1;
                arr[2] = num.ToString();
                arr[3] = "/";
                arr[4] = intArray_lzo[currentTabIndex].ToString();
                mFont.tahoma_7_white.drawString(a, string.Concat(arr), X + 0x3c, 0x1d, 0);
            }
            return;
        }
        else
        {
            mFont.tahoma_7_white.drawString(a, mResources.say_hello, X + 0x3c, 0xe, 0);
            mFont.tahoma_7_white.drawString(a, Panel.strWantToBuy, X + 0x3c, 0x1a, 0);
            return;
        }
    }
    else
    {
        if (currentTabIndex < 0)
        {
            return;
        }
        Char ch = Char.GetChar();
        if (ch == null || ch.arrItemShop == null || ch.arrItemShop.Length - 1 < currentTabIndex)
        {
            return;
        }
        if (selected < 0)
        {
            return;
        }
        Item[] shopTab = ch.arrItemShop[currentTabIndex];
        if (shopTab == null || shopTab.Length - 1 < selected)
        {
            return;
        }
        Item item = shopTab[selected];
        if (item == null || item.template == null)
        {
            return;
        }
        if (Equals(GameCanvas.panel) && currentTabIndex < 4 && typeShop == 2 && intArray_lzo != null && intArray_lzp != null && currentTabIndex < intArray_lzo.Length && currentTabIndex < intArray_lzp.Length)
        {
            string[] arr = new string[5];
            arr[0] = mResources.page;
            arr[1] = " ";
            int num = intArray_lzp[currentTabIndex] + 1;
            arr[2] = num.ToString();
            arr[3] = "/";
            arr[4] = intArray_lzo[currentTabIndex].ToString();
            mFont.tahoma_7b_white.drawString(a, string.Concat(arr), X + 0x37, 4, 0);
        }
        mFont.tahoma_7b_white.drawString(a, item.template.name, X + 0x37, 0x18, 0);
        string text = string.Concat(mResources.pow_request, " ", Res.formatNumber(item.template.strRequire));
        Char ch2 = Char.GetChar();
        mFont font = ch2.cPower < item.template.strRequire ? mFont.tahoma_7_yellow : mFont.tahoma_7_green;
        font.drawString(a, text, X + 0x37, 0x23, 0);
        return;
    }
}

// RVA: 0x2469C0 Offset: 0x2455C0 VA: 0x102469C0
public void showTradeQuantityInput() {
    TField num1t;
    ChatTextField num1c;
    int num2;
    ChatTextField num4;
    string var3s;
    ChatTextField var3c;
    ITextListener var3l;
  if (chatTField == null) {
    var3c = new ChatTextField();
    chatTField = var3c;
    num1t = chatTField.tfChat;
    num2 = GameCanvas.h;
    num4 = ChatTextField.Instance();
    num1t.y = (num2 - num4.tfChat.height) + -0x23;
    chatTField.updateKey();
    num1c = chatTField;
    var3l = GameCanvas.panel;
    num1c.parentScreen = var3l;
  }
  num1c = chatTField;
  var3s = mResources.input_quantity_to_trade;
  num1c.strChat = var3s;
  num1t = chatTField.tfChat;
  var3s = mResources.input_quantity;
  num1t.hintText = var3s;
  num1c = chatTField;
  var3s = string.Empty;
  num1c.to = var3s;
  chatTField.isShow = true;
  num1t = chatTField.tfChat;
  num1t.keyPressedAny(TField.TYPE_NUMERIC);
  if (Main.isPC == false) {
    chatTField.startChat2(this, string.Empty);
  }
  return;
}


// RVA: 0x228930 Offset: 0x227530 VA: 0x10228930 Slot: 31
public virtual void updateKeyCombine() {
  int num1 = vItemCombine.Size();
  ITEM_HEIGHT = 0x18;
  currentListLength = num1 + 1;
  num1 = (num1 + 1) * 0x18 - hScroll;
  cmyLim = num1;
  if (num1 < 0) {
    cmyLim = 9;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  return;
}

// RVA: 0x244D30 Offset: 0x243930 VA: 0x10244D30
public void doFireFusion() {
    Service num3s;
    Char num3c;
    string var1;
    string var2;
    Command var4;
    Command var5;
  if (selected != -1) {
    if (selected != 5) {
      num3s = Service.GetInstance();
      num3s.setPetStatus((sbyte)(selected));
      if (3 < selected) {
        return;
      }
      num3c = Char.GetMainChar();
      num3c.petStatus = (sbyte)(selected);
      return;
    }
    var1 = mResources.sure_fusion;
    var2 = mResources.YES;
    var4 = null; // ALLOC
    var4 = new Command(var2, 0xd8e1f);
    var2 = mResources.NO;
    var5 = null; // ALLOC
    var5 = new Command(var2, 0x7d1);
    GameCanvas.ShowConfirm(var1, var4, var5);
  }
  return;
}


// RVA: 0x243560 Offset: 0x242160 VA: 0x10243560
public void closePanel() {
    if (timeShow > 0)
    {
        isClose = false;
        return;
    }
    cp = null;
    if (type == 1 || TileMap.mapID == 0x2d)
    {
        Char ch0 = Char.GetChar();
        ch0.setAttack();
    }
    if (chatTField == null)
    {
        if (type == 0xd && !isAccept)
        {
            Service svc = Service.GetInstance();
            svc.giaodich(3, -1, -1, -1);
        }
    }
    else if (type == 0xd)
    {
        if (chatTField.isShow)
        {
            chatTField = null;
        }
        if (type == 0xd && !isAccept)
        {
            Service svc = Service.GetInstance();
            svc.giaodich(3, -1, -1, -1);
        }
    }
    if (type == 0xf)
    {
        Service svc2 = Service.GetInstance();
        svc2.requestSkill(-1);
    }
    SoundMn settings = SoundMn.GetInstance();
    settings.buttonClose();
    GameScr.isPaintReady = true;
    TileMap.lastPlanetId = -1;
    if (Panel.imgMap != null)
    {
        Image.Release(Panel.imgMap);
        Panel.imgMap = null;
    }
    TileMap.ensureLoaded();
    isClanOption = false;
    if (type == 4)
    {
        doRada();
        cmtoX = 0;
        cmx = 0;
    }
    else if (type == 0x18)
    {
        chagenSlogan();
    }
    else if (type == 0x17)
    {
        doRada();
    }
    else if (type == 3 || type == 0xe)
    {
        if (!isChangeZone)
        {
            doRada();
            cmtoX = 0;
            cmx = 0;
        }
        else
        {
            isClose = true;
        }
    }
    else if (type == 0x12 || type == 0x13 || type == 0x14 || type == 0x15)
    {
        doRada();
        cmtoX = 0;
        cmx = 0;
    }
    else if (type == 8 || type == 0xb || type == 0x10)
    {
        updateKeyPetSkill();
        cmtoX = 0;
        cmx = 0;
    }
    else
    {
        isClose = true;
    }
    Hint.update();
    GameCanvas.panel2 = null;
    GameCanvas.resetBg();
    GameCanvas.clearKeyPressed();
    GameCanvas.isFocusPanel2 = false;
    pointerDownFirstX = 0;
    pointerDownTime = 0;
    pointerIsDowning = false;
    Char ch = Char.GetChar();
    if (ch.cHP > 0)
    {
        Char ch2 = Char.GetChar();
        if (ch2.status != 0xe)
        {
            Char ch3 = Char.GetChar();
            if (ch3.status != 5)
            {
                return;
            }
        }
    }
    Char ch4 = Char.GetChar();
    if (!ch4.meDead)
    {
        return;
    }
    string[] arr = mResources.stringArray_ldc;
    Command cmd = new Command(arr[0], 0x2b1e, GameScr.getNpcTask());
    GameScr inst = GameScr.getNpcTask();
    inst.center = cmd;
    Char ch5 = Char.GetChar();
    ch5.cHP = 0;
}

// RVA: 0x22C920 Offset: 0x22B520 VA: 0x1022C920
public void updateKeyPlayerMenu() {
    MyVector num1v;
    int num1i;
    int[] num1a;
  ITEM_HEIGHT = 0x18;
  num1i = vPlayerMenu.Size();
  currentListLength = num1i;
  num1i = ITEM_HEIGHT * num1i - hScroll;
  cmyLim = num1i;
  if (num1i < 0) {
    cmyLim = 0;
  }
  num1a = intArray_lxg;
  if (currentTabIndex < num1a.Length) {
    num1i = num1a[currentTabIndex];
    cmtoY = num1i;
    cmy = num1i;
    if (num1i < 0) {
      cmtoY = 0;
      cmy = 0;
    }
    if (cmyLim < cmy) {
      cmtoY = cmyLim;
      cmy = cmyLim;
    }
    selected = -(GameCanvas.isTouch != false ? 1 : 0);
    return;
  }
}


// RVA: 0x242E90 Offset: 0x241A90 VA: 0x10242E90
public void drawWrappedText(mGraphics a, mFont b, string c, int d, int e, int f) {
  int indent = 0xa;
  if (GameCanvas.isTouch && GameCanvas.w >= 0x140) {
    indent = 0x14;
  }
  string[] lines = b.WrapText(c, inforW - indent);
  int i = 0;
  while (i < lines.Length) {
    if (i == 0) {
      b.DrawText(a, lines[i], d, e, f);
    }
    else if (i < indexRow + 0xf && indexRow - 0xf < i) {
      e = e + 0xc;
      b.DrawText(a, lines[i], d, e, f);
      yPaint = yPaint + 0xc;
      indexRowMax = indexRowMax + 1;
    }
    else {
      e = e + 0xc;
      yPaint = yPaint + 0xc;
      indexRowMax = indexRowMax + 1;
    }
    i++;
  }
}

// RVA: 0x23B720 Offset: 0x23A320 VA: 0x1023B720
public void paintArchivement(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    a.SetGray(0);
    if (currentListLength == 0)
    {
        mFont font = mFont.tahoma_7_green2;
        mFont hFont = mFont.tahoma_7;
        font.drawString(a, mResources.no_mission, wScroll / 2 + xScroll, (hScroll / 2 - hFont.GetFontHeight() / 2) + yScroll, 2);
        return;
    }
    Char ch = Char.GetChar();
    if (ch.arrArchive != null)
    {
        Char ch2 = Char.GetChar();
        if (ch2.arrArchive.Length == currentListLength)
        {
            uint i = 0;
            if (0 < currentListLength)
            {
                while (true)
                {
                    int x = xScroll;
                    int w_arg = wScroll;
                    int rowY = ITEM_HEIGHT * (int)i + yScroll;
                    Char ch3 = Char.GetChar();
                    Archivement rec = ch3.arrArchive[i];

                    int color = 0xe7dfd2;
                    if (i == (uint)selected && rec.isFinish == rec.isRecieve)
                    {
                        color = 0xf9ff4a;
                    }
                    a.SetGray(color);
                    a.FillRect(x, rowY, w_arg, ITEM_HEIGHT - 1);
                    if (rec != null)
                    {
                        if (!rec.isFinish)
                        {
                            mFont fontA = mFont.tahoma_7;
                            fontA.drawString(a, rec.info1, x + 5, rowY, 0);
                            mFont fontB = mFont.tahoma_7_green;
                            string text = rec.money.ToString() + " " + mResources.RUBY;
                            fontB.drawString(a, text, x + w_arg - 5, rowY, mFont.RIGHT);
                            mFont fontC = mFont.tahoma_7_red;
                            fontC.drawString(a, rec.info2, x + 5, rowY + 0xb, 0);
                        }
                        else if (!rec.isRecieve)
                        {
                            mFont fontA = mFont.tahoma_7;
                            fontA.drawString(a, rec.info1, x + 5, rowY, 0);
                            mFont fontB = mFont.tahoma_7_blue;
                            string text = mResources.reward_mission + rec.money.ToString() + " " + mResources.RUBY;
                            fontB.drawString(a, text, x + 5, rowY + 0xb, 0);
                            if (i == (uint)selected)
                            {
                                mFont fontC = mFont.tahoma_7b_green2;
                                fontC.drawString(a, mResources.receive_upper, x + w_arg - 0x14, rowY + 6, mFont.CENTER);
                                mFont fontD = mFont.tahoma_7b_dark;
                                fontD.drawString(a, mResources.receive_upper, x + w_arg - 0x14, rowY + 6, mFont.CENTER);
                            }
                            else
                            {
                                a.DrawImageCentered(GameScr.dl_hvn, x + w_arg - 0x14, (ITEM_HEIGHT - 1) / 2 + rowY, GraphicsAnchors.anchorCenter);
                                mFont fontD = mFont.tahoma_7b_dark;
                                fontD.drawString(a, mResources.receive_upper, x + w_arg - 0x14, rowY + 6, mFont.CENTER);
                            }
                        }
                        else
                        {
                            mFont fontC = mFont.tahoma_7_green;
                            fontC.drawString(a, rec.info1, x + 5, rowY, 0);
                            mFont fontC2 = mFont.tahoma_7_green;
                            fontC2.drawString(a, rec.info2, x + 5, rowY + 0xb, 0);
                        }
                    }
                    i = i + 1;
                    if (currentListLength <= (int)i)
                    {
                        break;
                    }
                }
            }
            paintScrollArrows(a);
        }
    }
    return;
}

// RVA: 0x2363E0 Offset: 0x234FE0 VA: 0x102363E0
public void paintPetInfo(mGraphics a) {
  a.setClip(xScroll, yScroll, wScroll, hScroll);
  a.Translate(0, -cmy);
  int i = 0;
  while (true) {
    if (stringArray_mgo.Length <= i) {
      paintScrollArrows(a);
      return;
    }
    int rowY = i * 0xf + yScroll;
    if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy) {
      mFont.tahoma_7b_dark.DrawText(a, stringArray_mgo[i], xScroll + 5, rowY + 6, mFont.LEFT);
    }
    i++;
  }
}

// RVA: 0x2385B0 Offset: 0x2371B0 VA: 0x102385B0
public void paintSpecialSkill(mGraphics a) {
    int local_8;
    int num2;
    int num3;
    int num5;
    int num6;
    mFont num9f;
    string[] num9a;
    short sh1;
    int var10;
    int var4;
    int var7;
  a.setClip(xScroll, yScroll, wScroll, hScroll);
  a.Translate(0, -cmy);
  a.SetGray(0);
  if (currentListLength != 0) {
    local_8 = (hScroll + cmy) / ITEM_HEIGHT + 1;
    if (local_8 < hScroll / ITEM_HEIGHT + 1) {
      local_8 = hScroll / ITEM_HEIGHT + 1;
    }
    if (currentListLength < local_8) {
      local_8 = currentListLength;
    }
    var4 = cmy / ITEM_HEIGHT;
    var10 = local_8 - 1;
    if ((int)var4 < local_8) {
      var10 = var4;
    }
    var4 = 0;
    if (-1 < (int)var10) {
      var4 = var10;
    }
    for (; (int)var4 < local_8; var4 = var4 + 1) {
      int num9 = xScroll;
      int num8 = wScroll;
      num2 = ITEM_HEIGHT;
      num5 = ITEM_HEIGHT * var4 + yScroll;
      num3 = xScroll;
      num6 = ITEM_HEIGHT * var4 + yScroll;
      int var7i = 0xe7dfd2;
      if (var4 == selected) {
        var7i = 0xf9ff4a;
      }
      a.SetGray(var7i);
      a.FillRect(num3 + 0x1a, num6, num8 + -0x1a, num2 + -1);
      a.DrawImageCentered(GameScr.dl_huz, num9, num5, 0);
      Char ch1 = Char.GetChar();
      short[] row1 = ch1.shortArrayArray_fmy[currentTabIndex];
      sh1 = row1[var4];
      var7 = GraphicsAnchors.anchorCenter;
      SmallImage.PaintPart(a, (int)sh1, num9 + 0xc, num5 + 0xc, 0, var7);
      num9f = mFont.tahoma_7_grey;
      Char ch2 = Char.GetChar();
      string[] row2 = ch2.stringArrayArray_fmx[currentTabIndex];
      num9a = num9f.WrapText(row2[var4], 0x8c);
      var10 = 0;
      for (; (int)var10 < num9a.Length; var10 = var10 + 1) {
        mFont mf = mFont.tahoma_7_grey;
        mf.drawString(a, num9a[var10], num3 + 0x1f, var10 * 0xb + num6 + 1, 0);
      }
    }
    paintScrollArrows(a);
  }
  return;
}


// RVA: 0x24BC10 Offset: 0x24A810 VA: 0x1024BC10
public void paintMapInfo(mGraphics a) {
    a.Translate(-GameScr.camX, -GameScr.camY);
    bool doShadow = false;
    if (typeCombine < 3)
    {
        int i = 0;
        bool completed = false;
        while (true)
        {
            MyVector vec = GameScr.ll_hqe;
            if (vec.Size() <= i)
            {
                completed = true;
                break;
            }
            MyVector vec2 = GameScr.ll_hqe;
            Npc npc = (Npc)vec2.Get(i);
            if (npc.template.npcTemplateId == idNPC)
            {
                npc.paint(a);
                if (npc.chatInfo != null)
                {
                    npc.chatInfo.Paint(a, npc.cx, (npc.cy - GameCanvas.transY) - npc.ch, npc.cDir);
                }
            }
            i = i + 1;
        }
        if (!completed)
        {
            return;
        }
        doShadow = true;
    }
    else
    {
        doShadow = true;
    }
    if (doShadow)
    {
        GameCanvas.PaintShadow(a);
        if (GameCanvas.gameTick % 4 == 0)
        {
            Image img = ItemMap.imageFlare;
            int anchor = mGraphics.BOTTOM | mGraphics.HCENTER;
            a.DrawImageSimple(img, xS - 5, yS + 0xf, anchor);
            a.DrawImageSimple(img, xS + 5, yS + 0xf, anchor);
            a.DrawImageSimple(img, xS, yS + 0xf, anchor);
        }
        int j = 0;
        while (true)
        {
            MyVector evec = Effect2.vEffect3;
            if (evec.Size() <= j)
            {
                return;
            }
            MyVector evec2 = Effect2.vEffect3;
            Effect2 eff = (Effect2)evec2.Get(j);
            eff.paint(a);
            j = j + 1;
        }
    }
}

// RVA: 0x2318F0 Offset: 0x2304F0 VA: 0x102318F0
public void ResetState() { moveCamera(); }

// RVA: 0x22C110 Offset: 0x22AD10 VA: 0x1022C110
public void SetIndex(int a) {
  typeShop = unchecked((int)0xffffffff);
  W = Panel.WIDTH_PANEL;
  H = GameCanvas.h;
  X = 0;
  Y = 0;
  ITEM_HEIGHT = 0x18;
  position = a;
  if (a == 0) {
    int w1 = W + -4;
    xScroll = 2;
    yScroll = 0x50;
    wScroll = w1;
    hScroll = H + -0x60;
    cmx = w1;
    cmtoX = 0;
  }
  else if (a == 1) {
    wScroll = W + -4;
    int w2 = GameCanvas.w - W;
    xScroll = w2 + 2;
    hScroll = H + -0x60;
    yScroll = 0x50;
    X = w2;
    cmx = -(GameCanvas.w + W);
    cmtoX = GameCanvas.w - W;
  }
  currentTabIndex = 0;
  TAB_W = W / 5 + -1;
  string[][][] arr3 = stringArrayArrayArray_lzw;
  stringArrayArray_lza = arr3[type];
  if (stringArrayArray_lza.Length < 5) {
    TAB_W = TAB_W + 5;
  }
  startTabPos = (wScroll / 2 - (stringArrayArray_lza.Length * TAB_W) / 2) + xScroll;
  intArray_mai = new int[stringArrayArray_lza.Length];
  intArray_lxg = new int[stringArrayArray_lza.Length];
  for (int i = 0; i < stringArrayArray_lza.Length; i++) {
    intArray_mai[i] = -(GameCanvas.isTouch ? 1 : 0);
  }
  if (intArray_lyz[type] != -1) {
    currentTabIndex = intArray_lyz[type];
  }
  if (currentTabIndex < 0) {
    currentTabIndex = 0;
  }
  if (stringArrayArray_lza.Length - 1 < currentTabIndex) {
    currentTabIndex = stringArrayArray_lza.Length - 1;
  }
  scroll = null;
}

// RVA: 0x24E240 Offset: 0x24CE40 VA: 0x1024E240
public static int ComputeOffset(int a) {
  switch (a) {
  case 1:
    return 0x2a8600;
  case 2:
    return 0x6c0099;
  case 3:
    return 0xbf4e02;
  case 4:
    return 0x135d9a;
  case 5:
    return 0xcaa200;
  case 6:
    return 0xb10000;
  default:
    return unchecked((int)0xffffffff);
  }
}

// RVA: 0x24E870 Offset: 0x24D470 VA: 0x1024E870
public void DrawLayered(mGraphics a, int b, int c, int d, int e, int f, int g) {
    if (b == 0x66)
    {
        if (ChatPopup.numSlot < c)
        {
            sbyte dir = Panel.ComputeDirection(c);
            Panel.DrawEffect(d, e, f, g, c - ChatPopup.numSlot, dir, a);
        }
    }
}

// RVA: 0x23EF40 Offset: 0x23DB40 VA: 0x1023EF40
public void paintPanelHeader(mGraphics a) {
    a.setClip(X + 1, Y, W - 2, yScroll - 2);
    a.SetGray(0x52aa9d);
    a.FillRect(X + 1, Y, W - 2, 0x32);
    a.SetGray(0x165b56);
    a.FillRect(X + 1, Y + 0x32, W - 2, 1);
    switch (type)
    {
    case 0:
        if (currentTabIndex == 0)
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
        }
        if (currentTabIndex == 1)
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintStatHeader(a);
        }
        if (currentTabIndex == 2)
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            addChatMessage(a);
        }
        if (currentTabIndex == 3)
        {
            if (stringArrayArray_lzf.Length == 5)
            {
                paintClanHeader(a);
            }
            else
            {
                Char ch = Char.GetChar();
                int power = ch.GetPower();
                SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
                setTypeGiaoDich(a);
            }
        }
        if (currentTabIndex != 4)
        {
            return;
        }
        goto case 0x13;
    case 0x13:
    case 0x14:
    case 0x16:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            setTypeGiaoDich(a);
            return;
        }
    case 1:
        if (currentTabIndex == stringArrayArray_lza.Length - 1 && GameCanvas.panel2 == null)
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
        }
        else
        {
            Char ch = Char.GetChar();
            if (ch.npcFocus == null)
            {
                paintClanInfo(a);
                return;
            }
            Char ch2 = Char.GetChar();
            int power = ch2.npcFocus.avatar;
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
        }
        paintClanInfo(a);
        return;
    case 2:
        if (currentTabIndex == 0)
        {
            SmallImage.PaintPart(a, 0x20e, X + 0x19, 0x32, 0, 0x21);
            paintChestInfo(a);
        }
        if (currentTabIndex != 1)
        {
            return;
        }
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintStatHeader(a);
            return;
        }
    case 3:
        SmallImage.PaintPart(a, 0x231, X + 0x19, 0x32, 0, 0x21);
        paintZoneInfo(a);
        return;
    case 4:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMapHeader(a);
            return;
        }
    default:
        return;
    case 7:
    case 0x11:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    case 8:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    case 9:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    case 10:
        if (charMenu != null)
        {
            int power = charMenu.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintCharInfo(a, charMenu);
            return;
        }
        return;
    case 0xb:
    case 0x10:
    case 0x17:
    case 0x18:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    case 0xc:
        if (currentTabIndex == 0)
        {
            int power = 0x582;
            int idx = 0;
            bool scanned = false;
            while (true)
            {
                MyVector vec = GameScr.ll_hqe;
                if (vec.Size() <= idx)
                {
                    scanned = true;
                    break;
                }
                MyVector vec2 = GameScr.ll_hqe;
                Npc npc = (Npc)vec2.Get(idx);
                if (npc.template.npcTemplateId == idNPC)
                {
                    power = npc.avatar;
                }
                idx = idx + 1;
            }
            if (scanned)
            {
                SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
                if (stringArray_meu != null)
                {
                    string[] lines = stringArray_meu;
                    uint li = 0;
                    while (true)
                    {
                        if (lines.Length <= (int)li)
                        {
                            break;
                        }
                        mFont font = mFont.tahoma_7_white;
                        lines = stringArray_meu;
                        int w5 = W - 0x32;
                        if (w5 < 0)
                        {
                            w5 = W - 0x31;
                        }
                        font.drawString(a, lines[li], X + 0x2d + (w5 >> 1), (int)li * 0xe + 5, mFont.CENTER);
                        lines = stringArray_meu;
                        li = li + 1;
                    }
                }
                return;
            }
            break;
        }
        if (currentTabIndex != 1)
        {
            return;
        }
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    case 0xd:
        if (currentTabIndex == 0 || currentTabIndex == 1)
        {
            if (Equals(GameCanvas.panel))
            {
                Char ch = Char.GetChar();
                int power = ch.GetPower();
                SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
                mFont font = mFont.tahoma_7_yellow;
                font.drawStringBorder(a, mResources.select_item, 0x3c, 4, mFont.LEFT, mFont.tahoma_7_grey);
                mFont.tahoma_7_yellow.drawStringBorder(a, mResources.lock_trade, 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
                mFont.tahoma_7_yellow.drawStringBorder(a, mResources.wait_opp_lock_trade, 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
                mFont.tahoma_7_yellow.drawStringBorder(a, mResources.press_done, 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
            }
            if (Equals(GameCanvas.panel2) && charMenu != null)
            {
                int power = charMenu.GetPower();
                SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
                paintCharInfo(a, charMenu);
            }
        }
        if (currentTabIndex != 2)
        {
            return;
        }
        if (charMenu != null)
        {
            int power = charMenu.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintCharInfo(a, charMenu);
            return;
        }
        return;
    case 0xe:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMapHeader(a);
            return;
        }
    case 0xf:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    case 0x12:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    case 0x15:
        if (currentTabIndex == 0)
        {
            Char ch = Char.GetMainChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMainCharHeader(a);
        }
        if (currentTabIndex == 1)
        {
            Char ch = Char.GetMainChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintCombineNPC(a);
        }
        if (currentTabIndex != 2)
        {
            return;
        }
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintStatHeader(a);
            return;
        }
    case 0x19:
        {
            Char ch = Char.GetChar();
            int power = ch.GetPower();
            SmallImage.PaintPart(a, power, X + 0x19, 0x32, 0, 0x21);
            paintMyCharInfo(a);
            return;
        }
    }
}

// RVA: 0x234A70 Offset: 0x233670 VA: 0x10234A70
public void paintItemBodyBagInfo(mGraphics a) {
    ChatPopup bg = cp;
    if (bg == null)
    {
        return;
    }
    if (bg.stringArray_fzi == null)
    {
        return;
    }
    bg.paint(a);
    int bx = bg.cx;
    int by = bg.cy + 0xb;
    int px = bx + 0xd;
    bool skipTables = false;
    if (type == 0xf)
    {
        px = bx + 0x12;
        by = bg.cy + 0x25;
    }
    else if (type == 0 && currentTabIndex == 3)
    {
        if (isSearchClan)
        {
            px = bx + 8;
        }
        else if (intArray_mcc != null || charInfo != null)
        {
            px = bg.cx + 0x15;
            by = bg.cy + 0x28;
        }
        else
        {
            skipTables = true;
        }
    }
    if (!skipTables)
    {
        if (intArray_mcc != null)
        {
            int[][][] table = Char.intArrayArrayArray_fqp;
            BodyPartSet part0 = GameScr.parts[intArray_mcc[0]];
            BodyPartSet part1 = GameScr.parts[intArray_mcc[1]];
            BodyPartSet part2 = GameScr.parts[intArray_mcc[2]];
            PartImage tile0 = part0.entries_mjb[table[0][0][0]];
            SmallImage.PaintPart(a, tile0.id, tile0.dx + table[0][0][1] + px, (tile0.dy - table[0][0][2]) + by, 0, 0);
            PartImage tile1 = part1.entries_mjb[table[0][1][0]];
            SmallImage.PaintPart(a, tile1.id, tile1.dx + table[0][1][1] + px, (tile1.dy - table[0][1][2]) + by, 0, 0);
            PartImage tile2 = part2.entries_mjb[table[0][2][0]];
            SmallImage.PaintPart(a, tile2.id, tile2.dx + table[0][2][1] + px, (tile2.dy - table[0][2][2]) + by, 0, 0);
        }
        else if (charInfo != null)
        {
            charInfo.paintBodyParts(a, px + 5, by + 0x19, 1, 0, true);
        }
        else if (idIcon != -1)
        {
            SmallImage.PaintPart(a, idIcon, bg.cx + 8, bg.cy + 2, 0, mGraphics.LEFT | mGraphics.TOP);
        }
    }
    else if (idIcon != -1)
    {
        SmallImage.PaintPart(a, idIcon, bg.cx + 8, bg.cy + 2, 0, mGraphics.LEFT | mGraphics.TOP);
    }
    if (currItem == null)
    {
        return;
    }
    ItemTemplate tpl = currItem.template;
    if (tpl.type == 5)
    {
        return;
    }
    int count = currItem.compare;
    mFont font;
    if (count < 1)
    {
        if (count > -1)
        {
            return;
        }
        if (currItem.compare == -1)
        {
            return;
        }
        a.DrawImageSimple(imgDown, px - 7, by + 0xd, 3);
        font = mFont.tahoma_7b_red;
    }
    else
    {
        a.DrawImageSimple(imgUp, px - 7, by + 0xd, 3);
        font = mFont.tahoma_7b_green;
    }
    int val = Res.tan(currItem.compare);
    string text = val.ToString() + string.Empty;
    font.drawString(a, text, px + 1, by + 8, mFont.LEFT);
}

// RVA: 0x24E160 Offset: 0x24CD60 VA: 0x1024E160
public static int ComputePosition(int a, int b, int c, int d, int e) {
    int num1;
  num1 = (a + b) % ((c + d) * 2);
  if (num1 < 0) {
    if (c > num1) {
      if ((num1 < c + d) || (d + c * 2 <= num1)) {
        return 0;
      }
      c = c - (num1 - d) % c;
      return c - e;
    }
    if (num1 < c + d) {
      return c - e;
    }
  }
  else {
    if (num1 < c) {
      return num1 % c;
    }
    LAB_1024e192:
    if (num1 < c + d) goto LAB_1024e1b0;
  }
  if ((num1 < c + d) || (d + c * 2 <= num1)) {
    return 0;
  }
  c = c - (num1 - d) % c;
    LAB_1024e1b0:
  return c - e;
}

// RVA: 0x233790 Offset: 0x232390 VA: 0x10233790
public void refreshClanInfo() {
    if (isSearchClan) {
        int n;
        if (clans == null) {
            n = 2;
        }
        else {
            n = clans.Length + 2;
        }
        currentListLength = n;
        clanInfo = mResources.clan_list;
    }
    else if (isViewMember) {
        clanReport = string.Empty;
        MyVector mv;
        if (member == null) {
            mv = myMember;
        }
        else {
            mv = member;
        }
        currentListLength = mv.Size() + 2;
        if (currClan == null && Char.GetChar().clan == null) {
            clanInfo = string.Concat(mResources.member, " ", Panel.numItem.ToString());
        }
        else {
            Clan cl;
            if (currClan == null) {
                cl = Char.GetChar().clan;
            }
            else {
                cl = currClan;
            }
            clanInfo = string.Concat(mResources.member, " ", cl.name);
        }
    }
    else if (isMessage) {
        currentListLength = ClanMessage.vMessage.Size() + 2;
        clanInfo = mResources.msg;
        clanReport = string.Empty;
    }
    Char chr = Char.GetChar();
    string[][] arr;
    if (chr.clan == null) {
        arr = new string[][] { mResources.stringArray_ljb, mResources.stringArray_lja };
    }
    else if (isViewMember) {
        Char chr2 = Char.GetChar();
        if (chr2.role > 0) {
            arr = new string[][] { mResources.stringArray_lbc, mResources.stringArray_liz };
        }
        else if (myMember.Size() <= 1) {
            arr = new string[][] { mResources.stringArray_lbc, mResources.stringArray_ljc, mResources.stringArray_ljd };
        }
        else {
            arr = new string[][] { mResources.stringArray_lbc, mResources.stringArray_liz, mResources.stringArray_ljc, mResources.stringArray_ljd };
        }
    }
    else if (myMember.Size() <= 1) {
        arr = new string[][] { mResources.stringArray_lix };
    }
    else {
        arr = new string[][] { mResources.stringArray_liy, mResources.stringArray_lje, mResources.stringArray_lix };
    }
    stringArrayArray_mee = arr;
    int lim = currentListLength * ITEM_HEIGHT - hScroll;
    cmyLim = lim;
    if (lim < 0) {
        cmyLim = 0;
    }
    int v = intArray_lxg[currentTabIndex];
    cmtoY = v;
    cmy = v;
    if (v < 0) {
        cmtoY = 0;
        cmy = 0;
    }
    if (cmyLim < cmy) {
        cmtoY = cmyLim;
        cmy = cmyLim;
    }
}

// RVA: 0x239780 Offset: 0x238380 VA: 0x10239780
public void paintTopInfo(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    a.SetGray(0);
    if (currentListLength != 0)
    {
        int i = 0;
        if (0 < currentListLength)
        {
            do
            {
                int rowY = ITEM_HEIGHT * i + yScroll;
                int color1 = 0xe7dfd2;
                if (i == selected)
                {
                    color1 = 0xf9ff4a;
                }
                a.SetGray(color1);
                a.FillRect(xScroll + 0x18, rowY, wScroll - 0x18, ITEM_HEIGHT - 1);
                int color2 = 0x987b55;
                if (i == selected)
                {
                    color2 = 0x919600;
                }
                a.SetGray(color2);
                a.FillRect(xScroll, rowY, 0x18, ITEM_HEIGHT - 1);
                ChatLine line = (ChatLine)vEnemy.Get(i);
                Char sender = line.sender;
                if (sender.indexSpareSs == -1)
                {
                    BodyPartSet part = GameScr.parts[sender.headPartId];
                    PartImage tile = part.entries_mjb[Char.intArrayArrayArray_fqp[0][0][0]];
                    SmallImage.PaintPart(a, tile.id, tile.dx + xScroll, rowY + 3 + tile.dy, 0, 0);
                }
                else
                {
                    SmallImage.PaintPart(a, sender.indexSpareSs, xScroll, rowY, 0, 0);
                }
                a.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
                mFont font;
                mFont font2;
                if (!line.isOnline)
                {
                    font = mFont.tahoma_7_grey;
                    font.drawString(a, sender.currStrLevel, xScroll + 0x1d, rowY, 0);
                    font2 = mFont.tahoma_7_grey;
                }
                else
                {
                    font = mFont.tahoma_7b_green;
                    font.drawString(a, sender.currStrLevel, xScroll + 0x1d, rowY, 0);
                    font2 = mFont.tahoma_7_blue;
                }
                font2.drawString(a, line.text, xScroll + 0x1d, rowY + 0xb, 0);
                i = i + 1;
            }
            while (i < currentListLength);
        }
        paintScrollArrows(a);
        return;
    }
    mFont font3 = mFont.tahoma_7_green2;
    mFont heightFont = mFont.tahoma_7;
    font3.drawString(a, mResources.no_enemy, wScroll / 2 + xScroll, (hScroll / 2 - heightFont.GetFontHeight() / 2) + yScroll, 2);
    return;
}

// RVA: 0x24A8E0 Offset: 0x2494E0 VA: 0x1024A8E0
public void updateCombineAnim() {
    countUpdate = countUpdate - 1;
    if (countUpdate < 0)
    {
        countUpdate = 0;
    }
    countR = countR - 1;
    if (countR < 0)
    {
        countR = 0;
    }
    if (countUpdate != 0)
    {
        return;
    }
    if (!isCompleteEffCombine)
    {
        if (time < 1)
        {
            if (GameCanvas.gameTick % 20 == 0)
            {
                isCompleteEffCombine = true;
            }
        }
        else if (combineSuccess != -1)
        {
            if (typeCombine == 3)
            {
                if (GameCanvas.gameTick % 10 == 0)
                {
                    Effect eff = new Effect(0x15, xS - 10, yS + 0x19, 4, 1, 1);
                    EffecMn.addEff(eff);
                    time = time - 1;
                }
            }
            else
            {
                if ((GameCanvas.gameTick & 1) == 0)
                {
                    if (!isSpeedCombine)
                    {
                        if (10 < speed)
                        {
                            speed = speed - 2;
                        }
                    }
                    else if (speed < 0x28)
                    {
                        speed = speed + 2;
                    }
                }
                if (countR == 0)
                {
                    if (!isSpeedCombine)
                    {
                        if (rS < 0x5a)
                        {
                            rS = rS + 5;
                        }
                        else if (GameCanvas.gameTick % 10 == 0)
                        {
                            isSpeedCombine = true;
                            countR = 10;
                        }
                    }
                    else if (rS < 1)
                    {
                        if (GameCanvas.gameTick % 10 == 0)
                        {
                            time = time - 1;
                            isSpeedCombine = false;
                            countR = 5;
                            countWait = 10;
                        }
                    }
                    else
                    {
                        rS = rS - 5;
                    }
                }
                angleS = angleO - speed;
                if (0x167 < angleS)
                {
                    angleS = angleS - 0x168;
                }
                if (angleS < 0)
                {
                    angleS = angleS + 0x168;
                }
                angleO = angleS;
                update();
            }
        }
        if (GameCanvas.gameTick % 0x14 != 0)
        {
            return;
        }
        if (typeCombine != 3)
        {
            EffectPanel.addServerEffect(0x84, xS, yS, 2);
        }
        EffectPanel.addServerEffect(0x72, xS, yS + 0x14, 2);
        return;
    }
    if (combineSuccess == 1)
    {
        if (countWait == 10)
        {
            Effect eff = new Effect(0x16, xS - 3, yS + 0x19, 4, 1, 1);
            EffecMn.addEff(eff);
        }
        countWait = countWait - 1;
        if (countWait < 0)
        {
            countWait = 0;
        }
        if (rS < 300)
        {
            rS = Res.tan(rS + 10);
            if (rS == 0x14)
            {
                ShowNotice(idNPC, mResources.combineFail);
            }
        }
        else if (GameCanvas.gameTick % 20 == 0)
        {
            if (Panel.WIDTH_PANEL * 2 < GameCanvas.w)
            {
                GameCanvas.panel2 = (Panel)(object)new MainGameScreen();
                Panel gs = (Panel)(object)GameCanvas.panel2;
                gs.stringArrayArrayArray_lzw[7] = new string[][] { new string[] { string.Empty } };
                gs.setTabChatManager();
                Panel gs2 = (Panel)(object)GameCanvas.panel2;
                gs2.show();
            }
            combineSuccess = -1;
            isDoneCombine = true;
            if (typeCombine == 4)
            {
                Panel cur = GameCanvas.panel;
                ((Panel)(object)cur).doFireMapTrans();
                update();
                return;
                return;
            }
        }
        update();
        return;
    }
    if (combineSuccess != 0)
    {
        return;
    }
    if (countWait == 10)
    {
        Effect eff;
        if (typeCombine == 2)
        {
            eff = new Effect(0x14, xS - 3, yS + 0xf, 4, 2, 1);
        }
        else
        {
            eff = new Effect(0x15, xS - 10, yS + 0x19, 4, 1, 1);
        }
        EffecMn.addEff(eff);
        ShowNotice(idNPC, mResources.combineSuccess);
        isPaintCombine = false;
    }
    if (isPaintCombine)
    {
        return;
    }
    countWait = countWait - 1;
    if (-0x33 < countWait)
    {
        return;
    }
    countWait = -50;
    if (typeCombine < 3)
    {
        if (Panel.WIDTH_PANEL * 2 < GameCanvas.w)
        {
            GameCanvas.panel2 = (Panel)(object)new MainGameScreen();
            Panel gs = (Panel)(object)GameCanvas.panel2;
            gs.stringArrayArrayArray_lzw[7] = new string[][] { new string[] { string.Empty } };
            gs.setTabChatManager();
            Panel gs2 = (Panel)(object)GameCanvas.panel2;
            gs2.show();
        }
    }
    combineSuccess = -1;
    isDoneCombine = true;
    if (typeCombine != 4)
    {
        return;
    }
    ((Panel)(object)GameCanvas.panel).doFireMapTrans();
    return;
}

// RVA: 0x238940 Offset: 0x237540 VA: 0x10238940
public Member GetCurrentMember() {
    if (selected > 1)
    {
        MyVector vec = member;
        if (vec == null)
        {
            vec = myMember;
            if (vec == null)
            {
                return null;
            }
        }
        if (selected <= vec.Size() + 1)
        {
            MyVector vec2 = member;
            if (vec2 == null)
            {
                vec2 = myMember;
            }
            if (vec2 == null)
            {
                return null;
            }
            Member m = (Member)vec2.Get(selected - 2);
            return m;
        }
    }
    return null;
}

// RVA: 0x22D260 Offset: 0x22BE60 VA: 0x1022D260
public void setTypeMessage() {
  type = 8;
  SetIndex(0);
  ITEM_HEIGHT = 0x18;
  int num1 = logChat.Size();
  currentListLength = num1 + 1;
  num1 = ITEM_HEIGHT * (num1 + 1) - hScroll;
  cmyLim = num1;
  if (num1 < 0) {
    cmyLim = 0;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  cmtoX = 0;
  cmx = 0;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  currentTabIndex = 0;
}

// RVA: 0x21EA50 Offset: 0x21D650 VA: 0x1021EA50 Slot: 32
public virtual void paintChatManager(ChatLine a) {
  string var1 = "|0|1|";
  var1 = string.Concat(var1, a.sender.currStrLevel);
  string var2 = "\n";
  var1 = string.Concat(var1, var2);
  string var3;
  if (a.isOnline == false) {
    var2 = "|3|1|";
    var3 = mResources.is_offline;
  }
  else {
    var2 = "|4|1|";
    var3 = mResources.is_online;
  }
  var1 = string.Concat(var1, var2, var3);
  var2 = "\n--";
  var1 = string.Concat(var1, var2);
  string[] num4 = new string[5];
  num4[0] = var1;
  var1 = "\n|5|";
  num4[1] = var1;
  var1 = mResources.power;
  num4[2] = var1;
  var1 = ": ";
  num4[3] = var1;
  var1 = a.text;
  num4[4] = var1;
  var1 = string.Concat(num4);
  ChatPopup popup = new ChatPopup();
  cp = popup;
  SetNamedEntity(cp, var1);
  Char sender = a.sender;
  charInfo = sender;
  currItem = null;
  return;
}

// RVA: 0x219550 Offset: 0x218150 VA: 0x10219550 Slot: 4
public void perform(int a, object b) {
    string uVar10 = null;
    Service svcA = null;
    sbyte sbA = 0;
    Service svcB = null;
    int eloVal = 0;
    Service svcC = null;
    int eluMode = 0;
    int eluIpi = 0;
    int eluU4 = 0;
    int eluI8 = 0;
    if (a == 9999)
    {
        if (b == null)
        {
            goto LAB_1021c305;
        }
        TopInfo rec = (TopInfo)b;
        Service svc = Service.GetInstance();
        if (svc != null)
        {
            svc.requestSkill(rec.pId);
            return;
        }
        goto LAB_1021c30f;
    }
    if (a == 0x29997)
    {
        StorageUtil.InitStorage();
        StorageUtil.SaveValue("levelScreenKN", (mGraphics.zoomLevel < 2) ? 0 : 1);
        if (ServerConfig.dd_hmr != null)
        {
            ServerConfig.dd_hmr.Exit();
            return;
        }
        goto LAB_1021c30f;
    }
    if (a == 0x1771)
    {
        if (b != null)
        {
            Item item = (Item)b;
            item.isSelect = false;
            Panel gs = GameCanvas.panel;
            if (gs != null && gs.vItemCombine != null)
            {
                gs.vItemCombine.addElement(item);
                goto LAB_10219807;
            }
        }
        goto LAB_1021c30f;
    }
    if (a == 6000)
    {
        Item item = (Item)b;
        int i = 0;
        while (true)
        {
            Panel gs = GameCanvas.panel;
            if (gs == null || gs.vItemCombine == null)
            {
                goto LAB_1021c30f;
            }
            if (gs.vItemCombine.Size() <= i)
            {
                if (b == null)
                {
                    goto LAB_1021c30f;
                }
                item.isSelect = true;
                Panel gs2 = GameCanvas.panel;
                if (gs2 == null || gs2.vItemCombine == null)
                {
                    goto LAB_1021c30f;
                }
                gs2.vItemCombine.Add(item);
                goto LAB_10219807;
            }
            Panel gs3 = GameCanvas.panel;
            if (gs3 == null || gs3.vItemCombine == null)
            {
                goto LAB_1021c30f;
            }
            object elemObj = gs3.vItemCombine.Get(i);
            if (elemObj == null)
            {
                goto LAB_1021c30f;
            }
            Item elem = (Item)elemObj;
            if (elem.template == null || b == null || item.template == null)
            {
                goto LAB_1021c30f;
            }
            if (elem.template.id == item.template.id)
            {
                break;
            }
            i = i + 1;
        }
        goto LAB_1021999f;
    }
    else
    {
        if (a != 7000)
        {
            if (a == 0x1b59)
            {
                if (b != null)
                {
                    Item item = (Item)b;
                    item.isSelect = false;
                    Panel gs = GameCanvas.panel;
                    if (gs != null && gs.vMyGD != null)
                    {
                        gs.vMyGD.addElement(item);
                        Panel gs2 = GameCanvas.panel;
                        if (gs2 != null)
                        {
                            if (gs2.currentTabIndex == 1)
                            {
                                Panel gs3 = GameCanvas.panel;
                                if (gs3 == null)
                                {
                                    goto LAB_1021c30f;
                                }
                                gs3.initGiaoDichList(true);
                            }
                            Service svc = Service.GetInstance();
                            if (svc != null)
                            {
                                svc.giaodich(4, -1, (sbyte)item.indexUI, -1);
                                return;
                            }
                        }
                    }
                }
                goto LAB_1021c30f;
            }
            if (a == 0x1b5a)
            {
                isAccept = true;
                GameCanvas.CloseMenu();
                Service svc = Service.GetInstance();
                if (svc != null)
                {
                    svc.giaodich(7, -1, -1, -1);
                    closePanel();
                    return;
                }
                goto LAB_1021c30f;
            }
            if (a == 0x1f43)
            {
                if (b != null)
                {
                    ChatLine chatLine = (ChatLine)b;
                    Service svc = Service.GetInstance();
                    if (chatLine.sender != null && svc != null)
                    {
                        svc.addFriendById(1, chatLine.sender.cID);
                        return;
                    }
                    goto LAB_1021c30f;
                }
            }
            else
            {
                if (a != 0x1f42)
                {
                    short sVar1 = 0;
                    ItemTemplate tmplS = null;
                    if (a == 0x1f44)
                    {
                        Service svc = Service.GetInstance();
                        if (svc != null && b != null)
                        {
                            if (b is int)
                            {
                                svc.gotoPlayer((int)b);
                                return;
                            }
                            goto LAB_1021c2f2;
                        }
                        goto LAB_1021c30f;
                    }
                    if (a == 0x1f41)
                    {
                        Res.outz("chat player");
                        ChatLine chatLine = (ChatLine)b;
                        if (chatTField == null)
                        {
                            chatTField = new ChatTextField();
                            TField tif = chatTField.tfChat;
                            ChatTextField inst = ChatTextField.Instance();
                            if (inst == null || inst.tfChat == null || tif == null)
                            {
                                goto LAB_1021c30f;
                            }
                            tif.y = GameCanvas.h - inst.tfChat.height - 0x23;
                            chatTField.updateKey();
                            chatTField.parentScreen = GameCanvas.panel;
                        }
                        chatTField.strChat = mResources.chat_player;
                        TField tif2 = chatTField.tfChat;
                        if (chatLine != null && chatLine.sender != null && tif2 != null)
                        {
                            tif2.hintText = string.Concat(mResources.chat_with, " ", chatLine.sender.currStrLevel);
                            chatTField.to = string.Empty;
                            chatTField.isShow = true;
                            tif2.isFocused = true;
                            tif2.keyPressedAny(TField.TYPE_ANY);
                            if (Main.isPC)
                            {
                                return;
                            }
                            chatTField.startChat2(this, string.Empty);
                            return;
                        }
                        goto LAB_1021c30f;
                    }
                    if (a == 1000)
                    {
                        Service svc = Service.GetInstance();
                        if (svc != null)
                        {
                            svc.SendTwoBytes(BOX_BAG, (sbyte)selected);
                            return;
                        }
                        goto LAB_1021c30f;
                    }
                    if (a == 0x3e9)
                    {
                        svcA = Service.GetInstance();
                        sbA = BAG_BOX;
                        goto LAB_1021a28c;
                    }
                    if (a == 0x3eb)
                    {
                        closePanel();
                        return;
                    }
                    if (a == 0x3ea)
                    {
                        Service svc = Service.GetInstance();
                        if (svc != null)
                        {
                            svc.SendTwoBytes(BODY_BOX, (sbyte)selected);
                            return;
                        }
                        goto LAB_1021c30f;
                    }
                    if (a == 0x7db)
                    {
                        Service svc = Service.GetInstance();
                        if (svc != null)
                        {
                            svc.useItem(1, 2, (sbyte)selected, -1);
                            return;
                        }
                        goto LAB_1021c30f;
                    }
                    if (a == 0x7da)
                    {
                        Service svc = Service.GetInstance();
                        if (svc == null)
                        {
                            goto LAB_1021c30f;
                        }
                        svc.useItem(0, 2, (sbyte)selected, -1);
                        if (b == null)
                        {
                            return;
                        }
                        Item item = (Item)b;
                        tmplS = item.template;
                        if (tmplS == null)
                        {
                            goto LAB_1021c30f;
                        }
                        sVar1 = tmplS.id;
                    }
                    else
                    {
                        if (a == 2000)
                        {
                            svcA = Service.GetInstance();
                            sbA = BAG_BODY;
                            goto LAB_1021a28c;
                        }
                        if (a != 0x7d1)
                        {
                            if (a == 0x7d2)
                            {
                                Service svc = Service.GetInstance();
                                if (svc != null)
                                {
                                    svc.SendTwoBytes(BODY_BAG, (sbyte)selected);
                                    return;
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0x7d3)
                            {
                                Char chr = Char.GetChar();
                                if (chr != null && chr.arrItemBody != null)
                                {
                                    if (selected < chr.arrItemBody.Length)
                                    {
                                        Service svc = Service.GetInstance();
                                        if (svc != null)
                                        {
                                            svc.useItem(1, 0, (sbyte)selected, -1);
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        Service svc = Service.GetInstance();
                                        Char chr2 = Char.GetChar();
                                        if (chr2 != null && chr2.arrItemBody != null && svc != null)
                                        {
                                            svc.useItem(1, 1, (sbyte)((sbyte)selected - (sbyte)chr2.arrItemBody.Length), -1);
                                            return;
                                        }
                                    }
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0x7d4)
                            {
                                GameCanvas.CloseMenu();
                                if (b != null)
                                {
                                    ChatVip triple = (ChatVip)b;
                                    Service svc = Service.GetInstance();
                                    if (svc != null)
                                    {
                                        svc.useItem((sbyte)((triple.duration == 0) ? 3 : 2), (sbyte)triple.vipType, (sbyte)triple.id, -1);
                                        return;
                                    }
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0x7d5)
                            {
                                svcA = Service.GetInstance();
                                sbA = BAG_PET;
                                goto LAB_1021a28c;
                            }
                            if (a == 0x7d6)
                            {
                                Service svc = Service.GetInstance();
                                if (svc != null)
                                {
                                    svc.SendTwoBytes(PET_BAG, (sbyte)selected);
                                    return;
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0x7531)
                            {
                                Res.outz("nhan do");
                                Service svc = Service.GetInstance();
                                if (svc != null)
                                {
                                    svc.buyItem(0, selected, 0);
                                    return;
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0x7532)
                            {
                                Res.outz("xoa do");
                                Service svc = Service.GetInstance();
                                if (svc != null)
                                {
                                    svc.buyItem(1, selected, 0);
                                    return;
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0x7533)
                            {
                                Res.outz("nhan tat");
                                Service svc = Service.GetInstance();
                                if (svc != null)
                                {
                                    svc.buyItem(2, selected, 0);
                                    return;
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 3000)
                            {
                                Res.outz("mua do");
                                if (b != null)
                                {
                                    Item item = (Item)b;
                                    Service svc = Service.GetInstance();
                                    if (item.template != null && svc != null)
                                    {
                                        svc.buyItem(0, item.template.id, 0);
                                        return;
                                    }
                                    goto LAB_1021c30f;
                                }
                                goto LAB_1021c305;
                            }
                            if (a == 0xbb9)
                            {
                                Item item = (Item)b;
                                if (GameCanvas.msgdlg != null)
                                {
                                    GameCanvas.msgdlg.UpdateDialog();
                                    Service svc = Service.GetInstance();
                                    if (b != null && item.template != null && svc != null)
                                    {
                                        svc.buyItem(1, item.template.id, 0);
                                        return;
                                    }
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0xbba)
                            {
                                GameCanvas.CloseMenu();
                                Char chr = Char.GetChar();
                                if (chr != null && chr.arrItemBody != null)
                                {
                                    if (selected < chr.arrItemBody.Length)
                                    {
                                        Service svc = Service.GetInstance();
                                        if (svc != null)
                                        {
                                            svc.SendShortData(0, 0, (short)(sbyte)selected);
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        Service svc = Service.GetInstance();
                                        Char chr2 = Char.GetChar();
                                        if (chr2 != null && chr2.arrItemBody != null && svc != null)
                                        {
                                            svc.SendShortData(0, 1, (short)(sbyte)((sbyte)selected - (sbyte)chr2.arrItemBody.Length));
                                            return;
                                        }
                                    }
                                }
                                goto LAB_1021c30f;
                            }
                            if (a == 0xbbb)
                            {
                                GameCanvas.CloseMenu();
                                if (b != null)
                                {
                                    ChatVip triple = (ChatVip)b;
                                    Service svc = Service.GetInstance();
                                    if (svc != null)
                                    {
                                        svc.SendShortData(1, (sbyte)triple.duration, (short)triple.id);
                                        return;
                                    }
                                    goto LAB_1021c30f;
                                }
                                goto LAB_1021c305;
                            }
                            if (a != 0xbbc)
                            {
                                if (a != 0xbbd)
                                {
                                    if (a == 4000)
                                    {
                                        if (b == null)
                                        {
                                            return;
                                        }
                                        Clan clan = (Clan)b;
                                        GameCanvas.CloseMenu();
                                        Service svc = Service.GetInstance();
                                        if (svc != null)
                                        {
                                            svc.clanMessage(2, null, clan.ID);
                                            return;
                                        }
                                        goto LAB_1021c30f;
                                    }
                                    if (a == 0xfa1)
                                    {
                                        if (b == null)
                                        {
                                            return;
                                        }
                                        Clan clan = (Clan)b;
                                        TopNotifyBanner.Start();
                                        clanReport = mResources.PLEASEWAIT;
                                        Service svc = Service.GetInstance();
                                        if (svc != null)
                                        {
                                            svc.checkMMove(clan.ID);
                                            return;
                                        }
                                        goto LAB_1021c30f;
                                    }
                                    if (a == 0xfa2)
                                    {
                                        if (chatTField != null)
                                        {
                                            chatTField.strChat = mResources.input_clan_name;
                                            TField tif = chatTField.tfChat;
                                            if (tif != null)
                                            {
                                                tif.hintText = mResources.clan_name;
                                                chatTField.to = string.Empty;
                                                chatTField.isShow = true;
                                                tif.isFocused = true;
                                                tif.keyPressedAny(TField.TYPE_ANY);
                                                if (Main.isPC)
                                                {
                                                    return;
                                                }
                                                chatTField.startChat2(this, string.Empty);
                                                return;
                                            }
                                        }
                                        goto LAB_1021c30f;
                                    }
                                    if (a == 0xfa3)
                                    {
                                        setTypeFlag();
                                        return;
                                    }
                                    if (a == 0xfa4)
                                    {
                                        GameCanvas.CloseMenu();
                                        Service svc = Service.GetInstance();
                                        if (svc != null && b != null)
                                        {
                                            if (b is int)
                                            {
                                                svc.clanMessage(2, null, (int)b);
                                                return;
                                            }
                                            goto LAB_1021c2f2;
                                        }
                                        goto LAB_1021c30f;
                                    }
                                    if (a == 0xfa5 || a == 0xfa7)
                                    {
                                        goto LAB_1021c2cd;
                                    }
                                    if (a == 0xfa6)
                                    {
                                        if (b != null)
                                        {
                                            ClanMessage infoLine = (ClanMessage)b;
                                            Service svc = Service.GetInstance();
                                            if (svc != null)
                                            {
                                                svc.finishUpdate(infoLine.id);
                                                return;
                                            }
                                            goto LAB_1021c30f;
                                        }
                                    }
                                    else
                                    {
                                        if (a == 0x1389)
                                        {
                                            if (b != null)
                                            {
                                                Member member_arg = (Member)b;
                                                Service svc = Service.GetInstance();
                                                if (svc != null)
                                                {
                                                    svc.clanMemberAction(member_arg.ID, 0);
                                                    return;
                                                }
                                                goto LAB_1021c30f;
                                            }
                                        }
                                        else if (a == 0x138a)
                                        {
                                            if (b != null)
                                            {
                                                Member member_arg = (Member)b;
                                                Service svc = Service.GetInstance();
                                                if (svc != null)
                                                {
                                                    svc.clanMemberAction(member_arg.ID, 1);
                                                    return;
                                                }
                                                goto LAB_1021c30f;
                                            }
                                        }
                                        else if (a == 0x138b)
                                        {
                                            if (b != null)
                                            {
                                                Member member_arg = (Member)b;
                                                Service svc = Service.GetInstance();
                                                if (svc != null)
                                                {
                                                    svc.clanMemberAction(member_arg.ID, 2);
                                                    return;
                                                }
                                                goto LAB_1021c30f;
                                            }
                                        }
                                        else
                                        {
                                            if (a != 0x138c)
                                            {
                                                if (a == 9000)
                                                {
                                                    svcB = Service.GetInstance();
                                                    if (svcB != null)
                                                    {
                                                        eloVal = 1;
                                                        goto LAB_1021b37f;
                                                    }
                                                    goto LAB_1021c30f;
                                                }
                                                if (a == 0x232e)
                                                {
                                                    svcB = Service.GetInstance();
                                                    if (svcB != null)
                                                    {
                                                        eloVal = 10;
                                                        goto LAB_1021b37f;
                                                    }
                                                    goto LAB_1021c30f;
                                                }
                                                if (a == 0x232f)
                                                {
                                                    svcB = Service.GetInstance();
                                                    if (svcB != null)
                                                    {
                                                        eloVal = 100;
                                                        goto LAB_1021b37f;
                                                    }
                                                    goto LAB_1021c30f;
                                                }
                                                if (a == 0x232a)
                                                {
                                                    if (b == null)
                                                    {
                                                        goto LAB_1021c30f;
                                                    }
                                                    Skill skill = (Skill)b;
                                                    if (skill.template == null)
                                                    {
                                                        goto LAB_1021c30f;
                                                    }
                                                    if (skill.template.isSkillSpec())
                                                    {
                                                        uVar10 = mResources.updSkill;
                                                        goto LAB_102199c1;
                                                    }
                                                    uVar10 = string.Concat(new string[] { mResources.can_buy_from_Uron1, skill.powRequire.ToString(), mResources.can_buy_from_Uron2, skill.moreInfo, mResources.can_buy_from_Uron3 });
                                                }
                                                else
                                                {
                                                    if (a == 0x232b)
                                                    {
                                                        if (GameCanvas.isTouch && !Main.isPC)
                                                        {
                                                            GameScr gc = GameScr.getNpcTask();
                                                            if (gc != null)
                                                            {
                                                                gc.showSkillSlotMenu(b as SkillTemplate);
                                                                return;
                                                            }
                                                            goto LAB_1021c30f;
                                                        }
                                                        GameScr gc2 = GameScr.getNpcTask();
                                                        if (gc2 != null)
                                                        {
                                                            if (b == null)
                                                            {
                                                                gc2.paint_xp_bar(null);
                                                                return;
                                                            }
                                                            gc2.paint_xp_bar((SkillTemplate)b);
                                                            return;
                                                        }
                                                        goto LAB_1021c30f;
                                                    }
                                                    if (a != 0x232c)
                                                    {
                                                        if (a == 10000)
                                                        {
                                                            if (b != null)
                                                            {
                                                                ChatLine chatLine = (ChatLine)b;
                                                                Service svc = Service.GetInstance();
                                                                if (chatLine.sender == null || svc == null)
                                                                {
                                                                    goto LAB_1021c30f;
                                                                }
                                                                svc.enemy(1, chatLine.sender.cID);
                                                                goto LAB_1021b7f8;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (a != 0x2711)
                                                            {
                                                                if (a == 0x271c)
                                                                {
                                                                    if (chatTField == null)
                                                                    {
                                                                        chatTField = new ChatTextField();
                                                                        TField tif = chatTField.tfChat;
                                                                        ChatTextField inst = ChatTextField.Instance();
                                                                        if (inst == null || inst.tfChat == null || tif == null)
                                                                        {
                                                                            goto LAB_1021c30f;
                                                                        }
                                                                        tif.y = GameCanvas.h - inst.tfChat.height - 0x23;
                                                                        chatTField.updateKey();
                                                                        chatTField.parentScreen = (GameCanvas.panel2 == null) ? GameCanvas.panel : GameCanvas.panel2;
                                                                    }
                                                                    TField tifC = chatTField.tfChat;
                                                                    tifC.keyPressedAny(TField.TYPE_NUMERIC);
                                                                    chatTField.tfChat.SetText(string.Empty);
                                                                    if (currItem == null)
                                                                    {
                                                                        goto LAB_1021c30f;
                                                                    }
                                                                    if (currItem.quantity == 1)
                                                                    {
                                                                        chatTField.strChat = mResources.kiguiXuchat;
                                                                        uVar10 = mResources.input_money;
                                                                    }
                                                                    else
                                                                    {
                                                                        chatTField.strChat = string.Concat(mResources.input_quantity, " ");
                                                                        uVar10 = mResources.input_quantity;
                                                                    }
                                                                    chatTField.tfChat.hintText = uVar10;
                                                                    chatTField.tfChat.maxLength = 10;
                                                                    goto MNY_TAIL;
                                                                }
                                                                else
                                                                {
                                                                    if (a != 0x271d)
                                                                    {
                                                                        if (a == 0x271e)
                                                                        {
                                                                            if (b != null)
                                                                            {
                                                                                Item item = (Item)b;
                                                                                svcC = Service.GetInstance();
                                                                                if (svcC != null)
                                                                                {
                                                                                    eluMode = 1;
                                                                                    eluIpi = item.itemId;
                                                                                    eluU4 = -1;
                                                                                    eluI8 = -1;
                                                                                    goto LAB_1021bef2;
                                                                                }
                                                                                goto LAB_1021c30f;
                                                                            }
                                                                        }
                                                                        else if (a == 0x271f)
                                                                        {
                                                                            if (b != null)
                                                                            {
                                                                                Item item = (Item)b;
                                                                                svcC = Service.GetInstance();
                                                                                if (svcC != null)
                                                                                {
                                                                                    eluMode = 2;
                                                                                    eluIpi = item.itemId;
                                                                                    eluU4 = -1;
                                                                                    eluI8 = -1;
                                                                                    goto LAB_1021bef2;
                                                                                }
                                                                                goto LAB_1021c30f;
                                                                            }
                                                                        }
                                                                        else if (a == 0x2720)
                                                                        {
                                                                            if (b != null)
                                                                            {
                                                                                Item item = (Item)b;
                                                                                svcC = Service.GetInstance();
                                                                                if (svcC != null)
                                                                                {
                                                                                    eluMode = 3;
                                                                                    eluIpi = item.itemId;
                                                                                    eluU4 = 0;
                                                                                    eluI8 = item.buyCoin;
                                                                                    goto LAB_1021bef2;
                                                                                }
                                                                                goto LAB_1021c30f;
                                                                            }
                                                                        }
                                                                        else if (a == 0x2721)
                                                                        {
                                                                            if (b != null)
                                                                            {
                                                                                Item item = (Item)b;
                                                                                svcC = Service.GetInstance();
                                                                                if (svcC != null)
                                                                                {
                                                                                    eluMode = 3;
                                                                                    eluIpi = item.itemId;
                                                                                    eluU4 = 1;
                                                                                    eluI8 = item.buyGold;
                                                                                    goto LAB_1021bef2;
                                                                                }
                                                                                goto LAB_1021c30f;
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            if (a != 0x2722)
                                                                            {
                                                                                if (a == 0x2723)
                                                                                {
                                                                                    Socks5Session s5 = Socks5Session.GetInstance();
                                                                                    if (s5 != null)
                                                                                    {
                                                                                        s5.Close();
                                                                                        StorageUtil.WriteText("acc", string.Empty);
                                                                                        StorageUtil.WriteText("pass", string.Empty);
                                                                                        LoginScr ls = GameCanvas.loginScr;
                                                                                        if (ls != null && ls.tfPass != null)
                                                                                        {
                                                                                            ls.tfPass.SetText(string.Empty);
                                                                                            LoginScr ls2 = GameCanvas.loginScr;
                                                                                            if (ls2 != null && ls2.tfUser != null)
                                                                                            {
                                                                                                ls2.tfUser.SetText(string.Empty);
                                                                                                LoginScr ls3 = GameCanvas.loginScr;
                                                                                                if (ls3 != null)
                                                                                                {
                                                                                                    ls3.isLogin2 = false;
                                                                                                    ServerListScreen sls = GameCanvas.serverScr;
                                                                                                    if (sls != null)
                                                                                                    {
                                                                                                        sls.UpdateAlt();
                                                                                                        GameCanvas.CloseMenu();
                                                                                                        closePanel();
                                                                                                        return;
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                    goto LAB_1021c30f;
                                                                                }
                                                                                if (a == 0x2724)
                                                                                {
                                                                                    goto LAB_1021c2cd;
                                                                                }
                                                                                if (a != 0x272e)
                                                                                {
                                                                                    if (a == 0x272f)
                                                                                    {
                                                                                        goto LAB_1021c2cd;
                                                                                    }
                                                                                    Service svcE = null;
                                                                                    Item curItem = null;
                                                                                    int eluD = 0;
                                                                                    int eluE = 0;
                                                                                    if (a == 11000)
                                                                                    {
                                                                                        svcE = Service.GetInstance();
                                                                                        curItem = currItem;
                                                                                        if (curItem == null || svcE == null)
                                                                                        {
                                                                                            goto LAB_1021c30f;
                                                                                        }
                                                                                        eluE = 1;
                                                                                        eluD = curItem.buyRuby;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (a != 0x2af9)
                                                                                        {
                                                                                            if (a != 0x2afa)
                                                                                            {
                                                                                                return;
                                                                                            }
                                                                                            if (chatTField != null)
                                                                                            {
                                                                                                chatTField.isShow = false;
                                                                                                goto LAB_1021c2cd;
                                                                                            }
                                                                                            goto LAB_1021c30f;
                                                                                        }
                                                                                        svcE = Service.GetInstance();
                                                                                        curItem = currItem;
                                                                                        if (curItem == null || svcE == null)
                                                                                        {
                                                                                            goto LAB_1021c30f;
                                                                                        }
                                                                                        eluE = curItem.quantilyToBuy;
                                                                                        eluD = curItem.buyRuby;
                                                                                    }
                                                                                    svcE.kigui(0, curItem.itemId, 1, eluD, eluE);
                                                                                    goto LAB_1021c2cd;
                                                                                }
                                                                                Service svc = Service.GetInstance();
                                                                                if (svc == null)
                                                                                {
                                                                                    goto LAB_1021c30f;
                                                                                }
                                                                                svc.sendFlag(1, (sbyte)selected);
                                                                                goto LAB_1021b7f8;
                                                                            }
                                                                            if (b != null)
                                                                            {
                                                                                Item item = (Item)b;
                                                                                svcC = Service.GetInstance();
                                                                                if (svcC != null)
                                                                                {
                                                                                    eluMode = 5;
                                                                                    eluIpi = item.itemId;
                                                                                    eluU4 = -1;
                                                                                    eluI8 = -1;
                                                                                    goto LAB_1021bef2;
                                                                                }
                                                                                goto LAB_1021c30f;
                                                                            }
                                                                        }
                                                                        LAB_1021bef2:
                                                                        svcC.kigui((sbyte)eluMode, eluIpi, (sbyte)eluU4, eluI8, -1);
                                                                        TopNotifyBanner.Start();
                                                                        return;
                                                                        goto LAB_1021c305;
                                                                    }
                                                                    if (chatTField == null)
                                                                    {
                                                                        chatTField = new ChatTextField();
                                                                        TField tif = chatTField.tfChat;
                                                                        ChatTextField inst = ChatTextField.Instance();
                                                                        if (inst == null || inst.tfChat == null || tif == null)
                                                                        {
                                                                            goto LAB_1021c30f;
                                                                        }
                                                                        tif.y = GameCanvas.h - inst.tfChat.height - 0x23;
                                                                        chatTField.updateKey();
                                                                        chatTField.parentScreen = (GameCanvas.panel2 == null) ? GameCanvas.panel : GameCanvas.panel2;
                                                                    }
                                                                    TField tifD = chatTField.tfChat;
                                                                    tifD.keyPressedAny(TField.TYPE_NUMERIC);
                                                                    chatTField.tfChat.SetText(string.Empty);
                                                                    if (currItem == null)
                                                                    {
                                                                        goto LAB_1021c30f;
                                                                    }
                                                                    if (currItem.quantity == 1)
                                                                    {
                                                                        chatTField.strChat = mResources.kiguiLuongchat;
                                                                        uVar10 = mResources.input_money;
                                                                    }
                                                                    else
                                                                    {
                                                                        chatTField.strChat = string.Concat(mResources.input_quantity, "  ");
                                                                        uVar10 = mResources.input_quantity;
                                                                    }
                                                                    chatTField.tfChat.hintText = uVar10;
                                                                }
                                                                MNY_TAIL:
                                                                chatTField.to = string.Empty;
                                                                chatTField.isShow = true;
                                                                TField tifE = chatTField.tfChat;
                                                                tifE.keyPressedAny(TField.TYPE_NUMERIC);
                                                                if (Main.isPC)
                                                                {
                                                                    return;
                                                                }
                                                                chatTField.startChat2(this, string.Empty);
                                                                return;
                                                            }
                                                            if (b != null)
                                                            {
                                                                ChatLine chatLine = (ChatLine)b;
                                                                Service svc = Service.GetInstance();
                                                                if (chatLine.sender != null && svc != null)
                                                                {
                                                                    svc.enemy(2, chatLine.sender.cID);
                                                                    TopNotifyBanner.Start();
                                                                    return;
                                                                }
                                                                goto LAB_1021c30f;
                                                            }
                                                        }
                                                        goto LAB_1021c305;
                                                    }
                                                    if (b == null)
                                                    {
                                                        goto LAB_1021c30f;
                                                    }
                                                    Skill skill = (Skill)b;
                                                    if (skill.template == null)
                                                    {
                                                        goto LAB_1021c30f;
                                                    }
                                                    if (skill.template.isSkillSpec())
                                                    {
                                                        uVar10 = mResources.learnSkill;
                                                        goto LAB_102199c1;
                                                    }
                                                    uVar10 = string.Concat(new string[] { mResources.can_buy_from_Uron1, skill.powRequire.ToString(), mResources.can_buy_from_Uron2, skill.moreInfo, mResources.can_buy_from_Uron3 });
                                                }
                                                goto LAB_102199c1;
                                                LAB_1021b37f:
                                                svcB.sendUpPotential(selected, eloVal);
                                                GameCanvas.CloseMenu();
                                                TopNotifyBanner.Start();
                                                return;
                                                LAB_1021b7f8:
                                                Panel gsB = GameCanvas.panel;
                                                if (gsB != null)
                                                {
                                                    gsB.doFireMapTrans();
                                                    return;
                                                }
                                                goto LAB_1021c30f;
                                            }
                                            if (b != null)
                                            {
                                                Member member_arg = (Member)b;
                                                Service svc = Service.GetInstance();
                                                if (svc != null)
                                                {
                                                    svc.clanMemberAction(member_arg.ID, -1);
                                                    return;
                                                }
                                                goto LAB_1021c30f;
                                            }
                                        }
                                    }
                                    goto LAB_1021c305;
                                    LAB_1021c2cd:
                                    GameCanvas.CloseMenu();
                                    return;
                                }
                            }
                            Res.outz("mua do");
                            if (b != null)
                            {
                                Item item = (Item)b;
                                Service svc = Service.GetInstance();
                                if (item.template != null && svc != null)
                                {
                                    svc.buyItem(3, item.template.id, 0);
                                    return;
                                }
                                goto LAB_1021c30f;
                            }
                            goto LAB_1021c305;
                        }
                        Res.outz("use item");
                        if (b != null && !(b is Item))
                        {
                            goto LAB_1021c2f2;
                        }
                        Item itemO = (Item)b;
                        Char chrO = Char.GetChar();
                        if (chrO == null || chrO.arrItemBody == null)
                        {
                            goto LAB_1021c30f;
                        }
                        Service svcO = null;
                        sbyte cVar9 = 0;
                        int local8 = 0;
                        if (selected < chrO.arrItemBody.Length)
                        {
                            svcO = Service.GetInstance();
                            if (svcO == null)
                            {
                                goto LAB_1021c30f;
                            }
                            cVar9 = (sbyte)selected;
                            local8 = 0;
                        }
                        else
                        {
                            svcO = Service.GetInstance();
                            Char chr2 = Char.GetChar();
                            if (chr2 == null || chr2.arrItemBody == null || svcO == null)
                            {
                                goto LAB_1021c30f;
                            }
                            cVar9 = (sbyte)((sbyte)selected - (sbyte)chr2.arrItemBody.Length);
                            local8 = 1;
                        }
                        svcO.useItem(0, (sbyte)local8, cVar9, -1);
                        if (itemO == null || itemO.template == null)
                        {
                            goto LAB_1021c30f;
                        }
                        tmplS = itemO.template;
                        sVar1 = tmplS.id;
                    }
                    if (sVar1 != 0xc1 && tmplS.id != 0xc2)
                    {
                        return;
                    }
                    Panel gsS = GameCanvas.panel;
                    if (gsS != null)
                    {
                        gsS.closePanel();
                        return;
                    }
                    goto LAB_1021c30f;
                }
                if (b != null)
                {
                    ChatLine chatLine = (ChatLine)b;
                    Service svc = Service.GetInstance();
                    if (chatLine.sender != null && svc != null)
                    {
                        svc.addFriendById(2, chatLine.sender.cID);
                        return;
                    }
                    goto LAB_1021c30f;
                }
            }
            goto LAB_1021c305;
            LAB_1021a28c:
            Char chrA = Char.GetChar();
            if (chrA != null && chrA.arrItemBody != null && svcA != null)
            {
                svcA.SendTwoBytes(sbA, (sbyte)((sbyte)selected - (sbyte)chrA.arrItemBody.Length));
                return;
            }
            goto LAB_1021c30f;
        }
        if (!isLock)
        {
            if (b == null || b is Item)
            {
                Item item = (Item)b;
                int i = 0;
                do
                {
                    Panel gs = GameCanvas.panel;
                    if (gs == null || gs.vMyGD == null)
                    {
                        goto LAB_1021c30f;
                    }
                    if (gs.vMyGD.Size() <= i)
                    {
                        if (b != null)
                        {
                            if (1 < item.quantity)
                            {
                                showTradeQuantityInput();
                                return;
                            }
                            item.isSelect = true;
                            Item newItem = new Item();
                            newItem.template = item.template;
                            newItem.itemOption = item.itemOption;
                            newItem.indexUI = item.indexUI;
                            Panel gs2 = GameCanvas.panel;
                            if (gs2 != null && gs2.vMyGD != null)
                            {
                                gs2.vMyGD.Add(newItem);
                                Service svc = Service.GetInstance();
                                if (svc != null)
                                {
                                    svc.giaodich(2, -1, (sbyte)newItem.indexUI, newItem.quantity);
                                    return;
                                }
                            }
                        }
                        goto LAB_1021c30f;
                    }
                    Panel gs3 = GameCanvas.panel;
                    if (gs3 == null || gs3.vMyGD == null)
                    {
                        goto LAB_1021c30f;
                    }
                    object elemObj = gs3.vMyGD.Get(i);
                    if (elemObj == null)
                    {
                        goto LAB_1021c30f;
                    }
                    Item elem = (Item)elemObj;
                    if (b == null)
                    {
                        goto LAB_1021c30f;
                    }
                    if (elem.indexUI == item.indexUI)
                    {
                        goto LAB_1021999f;
                    }
                    i = i + 1;
                }
                while (true);
            }
            goto LAB_1021c2f2;
        }
        uVar10 = mResources.unlock_item_to_trade;
    }
    LAB_102199c1:
    GameCanvas.ShowInfo(uVar10);
    return;
    LAB_1021c305:
    Service.GetInstance();
    goto LAB_1021c30f;
    LAB_1021c30f:
    LAB_1021c2f2:
    LAB_1021c2f9:
    return;
    LAB_1021999f:
    uVar10 = mResources.already_has_item;
    goto LAB_102199c1;
    LAB_10219807:
    Panel gs9 = GameCanvas.panel;
    if (gs9 != null)
    {
        if (gs9.currentTabIndex != 0)
        {
            return;
        }
        Panel gs10 = GameCanvas.panel;
        if (gs10 != null)
        {
            gs10.updateKeyCombine();
            return;
        }
    }
    goto LAB_1021c30f;
}

// RVA: 0x2361E0 Offset: 0x234DE0 VA: 0x102361E0
public void paintChatPlayer(mGraphics a) {
  a.setClip(xScroll, yScroll, wScroll, hScroll);
  a.Translate(0, -cmy);
  int i = 0;
  while (true) {
    if (stringArray_lzi.Length <= i) {
      paintScrollArrows(a);
      return;
    }
    int rowY = ITEM_HEIGHT * i + yScroll;
    if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy) {
      int color = 0xe7dfd2;
      if (i == selected) {
        color = 0xf9ff4a;
      }
      a.SetGray(color);
      a.FillRect(xScroll, rowY, wScroll - 1, ITEM_HEIGHT - 1);
      mFont.tahoma_7b_dark.DrawText(a, stringArray_lzi[i], wScroll / 2 + xScroll, rowY + 6, mFont.CENTER);
    }
    i++;
  }
}

// RVA: 0x24DAA0 Offset: 0x24C6A0 VA: 0x1024DAA0
public void updateKeyItemOptions() {
    ITEM_HEIGHT = 0x1a;
    Char ch = Char.GetChar();
    string[] arr = ch.stringArrayArray_fmx[currentTabIndex];
    currentListLength = arr.Length;
    cmyLim = ITEM_HEIGHT * currentListLength - hScroll;
    if (cmyLim < 0)
    {
        cmyLim = 0;
    }
    int v = intArray_lxg[currentTabIndex];
    cmtoY = v;
    cmy = v;
    if (v < 0)
    {
        cmtoY = 0;
        cmy = 0;
    }
    if (cmyLim < cmy)
    {
        cmtoY = cmyLim;
        cmy = cmyLim;
    }
    selected = GameCanvas.isTouch ? -1 : 0;
    return;
}

// RVA: 0x24A070 Offset: 0x248C70 VA: 0x1024A070
public void AddChatLineAlt(sbyte a, string b, sbyte c, sbyte d) {
    GameCanvas.CloseMenu();
    ChatVip obj = new ChatVip();
    obj.id = d;
    obj.duration = a;
    obj.vipType = c;
    Command cmd1 = new Command(mResources.YES, this, 0x7d4, obj);
    Command cmd2 = new Command(mResources.NO, this, 0xfa5, null);
    GameCanvas.ShowConfirm(b, cmd1, cmd2);
}

// RVA: 0x22FFC0 Offset: 0x22EBC0 VA: 0x1022FFC0
public void SetSkillPair(SkillTemplate a, Skill b, Skill c) {
    string[] arr = new string[5];
    arr[0] = "|0|";
    arr[1] = a.name;
    arr[2] = " (";
    arr[3] = a.type.ToString();
    arr[4] = ")";
    string text = string.Concat(arr);
    uint i = 0;
    while (true)
    {
        if (a.descriptions.Length <= (int)i)
        {
            text = text + "\n--";
            if (b == null)
            {
                text = string.Concat(text, "\n|2|", mResources.not_learn);
                string[] arr2 = new string[6];
                arr2[0] = text;
                arr2[1] = "\n|1|";
                arr2[2] = mResources.learn_require;
                arr2[3] = Res.formatNumber(c.powRequire);
                arr2[4] = " ";
                arr2[5] = mResources.potential;
                string text2 = string.Concat(arr2);
                string tail = Res.replace(a.damInfo, "#", c.damage.ToString() + string.Empty);
                text = string.Concat(text2, "\n|4|", tail);
                string[] arr3 = new string[5];
                arr3[0] = text;
                arr3[1] = "\n|4|";
                arr3[2] = mResources.KI_consume;
                arr3[3] = c.manaUse.ToString();
                if (a.manaUseType == 1)
                {
                    arr3[4] = "%";
                }
                else
                {
                    arr3[4] = string.Empty;
                }
                text = string.Concat(arr3);
                string[] arr4 = new string[6];
                arr4[0] = text;
                arr4[1] = "\n|4|";
                arr4[2] = mResources.cooldown;
                arr4[3] = ": ";
                arr4[4] = c.strTimeReplay();
                arr4[5] = "s";
                text = string.Concat(arr4);
            }
            else
            {
                string[] arr2 = new string[5];
                arr2[0] = text;
                arr2[1] = "\n|2|";
                arr2[2] = mResources.cap_do;
                arr2[3] = ": ";
                arr2[4] = b.point.ToString();
                string text2 = string.Concat(arr2);
                string tail = Res.replace(a.damInfo, "#", b.damage.ToString() + string.Empty);
                text = string.Concat(text2, "\n|5|", tail);
                string[] arr3 = new string[5];
                arr3[0] = text;
                arr3[1] = "\n|5|";
                arr3[2] = mResources.KI_consume;
                arr3[3] = b.manaUse.ToString();
                if (a.manaUseType == 1)
                {
                    arr3[4] = "%";
                }
                else
                {
                    arr3[4] = string.Empty;
                }
                text = string.Concat(arr3);
                string[] arr4 = new string[6];
                arr4[0] = text;
                arr4[1] = "\n|5|";
                arr4[2] = mResources.cooldown;
                arr4[3] = ": ";
                arr4[4] = b.strTimeReplay();
                arr4[5] = "s";
                text = string.Concat(arr4);
                text = text + "\n--";
                if (b.point == a.maxPoint)
                {
                    text = string.Concat(text, "\n|0|", mResources.max_level_reach);
                }
                else
                {
                    if (!b.template.isSkillSpec())
                    {
                        string[] arr5 = new string[6];
                        arr5[0] = text;
                        arr5[1] = "\n|1|";
                        arr5[2] = mResources.next_level_require;
                        arr5[3] = Res.formatNumber(c.powRequire);
                        arr5[4] = " ";
                        arr5[5] = mResources.potential;
                        text = string.Concat(arr5);
                    }
                    string tail2 = Res.replace(a.damInfo, "#", c.damage.ToString() + string.Empty);
                    text = string.Concat(text, "\n|4|", tail2);
                }
            }
            currItem = null;
            intArray_mcc = null;
            charInfo = null;
            cp = new ChatPopup();
            SetNamedEntity(cp, text);
            idIcon = 0;
            return;
        }
        text = string.Concat(text, "\n|4|", a.descriptions[i]);
        i = i + 1;
    }
}

// RVA: 0x24B960 Offset: 0x24A560 VA: 0x1024B960
public void update() {
  for (int i = 0; i < intArray_mhh.Length; i++) {
    if (angleS >= 0x168) {
      angleS = angleS - 0x168;
    }
    if (angleS < 0) {
      angleS = angleS + 0x168;
    }
    int n1 = Res.cos(angleS) * rS;
    int v = Res.tan(n1 / 0x400);
    intArray_mhh[i] = v;
    n1 = Res.random_Am_0(angleS) * rS;
    v = Res.tan(n1 / 0x400);
    intArray_mhg[i] = v;
    if (angleS < 0x5a) {
      intArray_mhi[i] = intArray_mhg[i] + xS;
      intArray_mhj[i] = yS - intArray_mhh[i];
    }
    else if (angleS < 0xb4) {
      intArray_mhi[i] = xS - intArray_mhg[i];
      intArray_mhj[i] = intArray_mhh[i] + yS;
    }
    else if (angleS < 0x10e) {
      intArray_mhi[i] = xS - intArray_mhg[i];
      intArray_mhj[i] = intArray_mhh[i] + yS;
    }
    else {
      intArray_mhi[i] = intArray_mhg[i] + xS;
      intArray_mhj[i] = intArray_mhh[i] + yS;
    }
    angleS = angleS - iAngleS;
  }
}

// RVA: 0x23D7D0 Offset: 0x23C3D0 VA: 0x1023D7D0
public void paintZoneInfo(mGraphics a) {
    mFont font = mFont.tahoma_7b_white;
    string text = mResources.zone + " " + TileMap.zoneID.ToString();
    font.drawStringBorder(a, text, 0x3c, 4, mFont.LEFT, mFont.tahoma_7b_dark);
    mFont font2 = mFont.tahoma_7_yellow;
    font2.drawStringBorder(a, TileMap.mapName, 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
    mFont font3 = mFont.tahoma_7b_white;
    string text2 = TileMap.zoneID.ToString() + string.Empty;
    font3.drawString(a, text2, 0x19, 0x1b, mFont.CENTER);
    return;
}

// RVA: 0x2342C0 Offset: 0x232EC0 VA: 0x102342C0
public void doSpeacialSkill() {
  ITEM_HEIGHT = 0x18;
  int total = logChat.Size() + 1;
  currentListLength = total;
  cmyLim = ITEM_HEIGHT * total - hScroll;
  if (cmyLim < 0)
  {
    cmyLim = 0;
  }
  int[] tab = intArray_lxg;
  int v = tab[currentTabIndex];
  cmtoY = v;
  cmy = v;
  if (v < 0)
  {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmy > cmyLim)
  {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  cmtoX = 0;
  cmx = 0;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
}

// RVA: 0x246750 Offset: 0x245350 VA: 0x10246750
public void showTradeMoneyInput() {
    TField num1t;
    ChatTextField num1c;
    int num2;
    ChatTextField num4;
    string var3s;
    ChatTextField var3c;
    ITextListener var3l;
  if (chatTField == null) {
    var3c = new ChatTextField();
    chatTField = var3c;
    num1t = chatTField.tfChat;
    num2 = GameCanvas.h;
    num4 = ChatTextField.Instance();
    num1t.y = (num2 - num4.tfChat.height) + -0x23;
    chatTField.updateKey();
    num1c = chatTField;
    var3l = GameCanvas.panel;
    num1c.parentScreen = var3l;
  }
  num1c = chatTField;
  var3s = mResources.input_money_to_trade;
  num1c.strChat = var3s;
  num1t = chatTField.tfChat;
  var3s = mResources.input_money;
  num1t.hintText = var3s;
  num1c = chatTField;
  var3s = string.Empty;
  num1c.to = var3s;
  chatTField.isShow = true;
  num1t = chatTField.tfChat;
  num1t.keyPressedAny(TField.TYPE_NUMERIC);
  num1t = chatTField.tfChat;
  num1t.maxLength = 10;
  if (Main.isPC == false) {
    chatTField.startChat2(this, string.Empty);
  }
  return;
}


// RVA: 0x24C000 Offset: 0x24AC00 VA: 0x1024C000
public void ShowNotice(int a, string b) {
    if (typeCombine > 2)
    {
        return;
    }
    int i = 0;
    while (true)
    {
        MyVector vec = GameScr.ll_hqe;
        if (vec.Size() <= i)
        {
            return;
        }
        MyVector vec2 = GameScr.ll_hqe;
        Npc npc = (Npc)vec2.Get(i);
        if (npc.template.npcTemplateId == a)
        {
            npc.SetChatInfo(b);
        }
        i = i + 1;
    }
}

// RVA: 0x245D60 Offset: 0x244960 VA: 0x10245D60
public void doFireAuto() {
    if (selected < 0)
    {
        return;
    }
    Char ch = Char.GetChar();
    if (ch == null || ch.arrArchive == null || selected >= ch.arrArchive.Length)
    {
        return;
    }
    Archivement rec = ch.arrArchive[selected];
    if (rec == null || !rec.isFinish)
    {
        return;
    }
    if (!rec.isRecieve)
    {
        if (GameCanvas.isTouch && GameCanvas.px <= wScroll + xScroll - 0x28)
        {
            return;
        }
        Service svc = Service.GetInstance();
        svc.getGem(selected);
    }
    return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void fireAutoHook() { }

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void firePetHook() { }

// RVA: 0x22D100 Offset: 0x22BD00 VA: 0x1022D100
public void doFirePetMain() {
    int num1 = vFriend.Size();
    currentListLength = num1;
    int num2 = ITEM_HEIGHT * num1 - hScroll;
    cmyLim = num2;
    if (num2 < 0) {
      cmyLim = 0;
    }
    int[] num2Arr = intArray_lxg;
    num2 = num2Arr[currentTabIndex];
    cmtoY = num2;
    cmy = num2;
    if (num2 < 0) {
      cmtoY = 0;
      cmy = 0;
    }
    if (cmyLim < cmy) {
      cmtoY = cmyLim;
      cmy = cmyLim;
    }
    if (num1 + -1 < selected) {
      selected = num1 + -1;
    }
    cmtoX = 0;
    cmx = 0;
}

// RVA: 0x246460 Offset: 0x245060 VA: 0x10246460
public void doFirePetStatus() {
    ChatTextField box = chatTField;
    box.strChat = mResources.chat_clan;
    TField input = box.tfChat;
    input.hintText = mResources.CHAT;
    box.to = string.Empty;
    box.isShow = true;
    input.isFocused = true;
    input.keyPressedAny(TField.TYPE_ANY);
    if (!Main.isPC)
    {
        box.startChat2(this, string.Empty);
    }
    return;
}

// RVA: 0x245D30 Offset: 0x244930 VA: 0x10245D30
public void doFireTop() {
    if (selected != -1)
    {
        isSelectPlayerMenu = true;
        closePanel();
        return;
    }
}

// RVA: 0x24E4B0 Offset: 0x24D0B0 VA: 0x1024E4B0
public void DrawLayeredAlt(mGraphics a, int b, int c, int d, int e, int f, int g) {
    if (b == 0x22)
    {
        if (imgo_0 == null)
        {
            imgo_0 = mSystem.loadImage("/mainImage/o_0.png");
        }
        else
        {
            a.DrawImage(imgo_0, d, (e - imgo_0.getWidth()) + g);
        }
        if (imgo_1 == null)
        {
            imgo_1 = mSystem.loadImage("/mainImage/o_1.png");
            return;
        }
        a.DrawImage(imgo_1, d, (e - imgo_1.getWidth()) + g);
        return;
    }
    if (b == 0x23)
    {
        if (imgo_0 == null)
        {
            imgo_0 = mSystem.loadImage("/mainImage/o_0.png");
        }
        else
        {
            a.DrawImage(imgo_0, d, (e - imgo_0.getWidth()) + g);
        }
        if (imgo_2 == null)
        {
            imgo_2 = mSystem.loadImage("/mainImage/o_2.png");
            return;
        }
        a.DrawImage(imgo_2, d, (e - imgo_2.getWidth()) + g);
        return;
    }
    if (b != 0x24)
    {
        return;
    }
    if (imgo_0 == null)
    {
        imgo_0 = mSystem.loadImage("/mainImage/o_0.png");
    }
    else
    {
        a.DrawImage(imgo_0, d, (e - imgo_0.getWidth()) + g);
    }
    if (imgo_3 == null)
    {
        imgo_3 = mSystem.loadImage("/mainImage/o_3.png");
        return;
    }
    a.DrawImage(imgo_3, d, (e - imgo_3.getWidth()) + g);
}

// RVA: 0x2430B0 Offset: 0x241CB0 VA: 0x102430B0
public void doFireMapTrans() {
    if (timeShow > 0)
    {
        isClose = false;
        return;
    }
    cp = null;
    if (type == 1 || TileMap.mapID == 0x2d)
    {
        Char ch0 = Char.GetChar();
        ch0.setAttack();
    }
    if (chatTField == null)
    {
    }
    else if (type == 0xd)
    {
        if (chatTField.isShow)
        {
            chatTField = null;
        }
    }
    if (type == 0xd && !isAccept)
    {
        Service svc = Service.GetInstance();
        svc.giaodich(3, -1, -1, -1);
    }
    Res.outz("HIDE PANELLLLLLLLLLLLLLLLLLLLLL");
    SoundMn settings = SoundMn.GetInstance();
    settings.buttonClose();
    GameScr.isPaintReady = true;
    TileMap.lastPlanetId = -1;
    Image.Release(Panel.imgMap);
    Panel.imgMap = null;
    TileMap.ensureLoaded();
    isClanOption = false;
    isClose = true;
    doFireTool();
    Hint.update();
    GameCanvas.panel2 = null;
    GameCanvas.resetBg();
    GameCanvas.clearKeyPressed();
    pointerDownFirstX = 0;
    pointerDownTime = 0;
    pointerIsDowning = false;
    isShow = false;
    Char ch = Char.GetChar();
    if (ch.cHP > 0)
    {
        Char ch2 = Char.GetChar();
        if (ch2.status != 0xe)
        {
            Char ch3 = Char.GetChar();
            if (ch3.status != 5)
            {
                return;
            }
        }
    }
    Char ch4 = Char.GetChar();
    if (!ch4.meDead)
    {
        return;
    }
    string[] arr = mResources.stringArray_ldc;
    Command cmd = new Command(arr[0], 0x2b1e, GameScr.getNpcTask());
    GameScr inst = GameScr.getNpcTask();
    inst.center = cmd;
    Char ch5 = Char.GetChar();
    ch5.cHP = 0;
}

// RVA: 0x22CBD0 Offset: 0x22B7D0 VA: 0x1022CBD0
public void openPlayerMenu(Char a) {
    MyVector num1v;
    int num1i;
    int[] num1a;
  type = 10;
  SetIndex(0);
  ITEM_HEIGHT = 0x18;
  num1i = vPlayerMenu.Size();
  currentListLength = num1i;
  num1i = ITEM_HEIGHT * num1i - hScroll;
  cmyLim = num1i;
  if (num1i < 0) {
    cmyLim = 0;
  }
  num1a = intArray_lxg;
  num1i = num1a[currentTabIndex];
  cmtoY = num1i;
  cmy = num1i;
  if (num1i < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  charMenu = a;
  return;
}


// RVA: 0x24E2A0 Offset: 0x24CEA0 VA: 0x1024E2A0
public static sbyte ComputeDirection(int a) {
  if (a < 0) {
    switchD_1024e2b6_caseD_0:
    return 0;
  }
  switch (a) {
  case 0:
  case 1:
  case 2:
  case 3:
  case 4:
  case 5:
  case 6:
  case 7:
  case 8:
    return 0;
  case 9:
    return 4;
  case 10:
    return 1;
  case 0xb:
    return 5;
  case 0xc:
    return 3;
  case 0xd:
    return 2;
  default:
    return 6;
  }
}

// RVA: 0x22C530 Offset: 0x22B130 VA: 0x1022C530
public void doFireGiaoDich() {
    GameScr inst = GameScr.getNpcTask();
    if (!inst.isAdvancedMap() && Panel.isPaintMap)
    {
        if (Hint.isOnTask(2, 0))
        {
            Hint.isViewMap = true;
            InfoMe mgr = GameScr.ds_hvx;
            mgr.HandleSystemMessage(mResources.go_to_quest, 0);
        }
        if (Hint.isOnTask(3, 0))
        {
            Hint.isViewPotential = true;
        }
        type = 4;
        stringArrayArray_lza = stringArrayArrayArray_lzw[4];
        int count = stringArrayArray_lza.Length;
        cmtoX = 0;
        cmx = 0;
        startTabPos = (wScroll / 2 - (count * TAB_W) / 2) + xScroll;
        setTypeMapTrans();
        return;
        return;
    }
    return;
}

// RVA: 0x232B10 Offset: 0x231710 VA: 0x10232B10
public void doFireCombine() {
    try
    {
    if (type != 0)
    {
        return;
    }
    if (currentTabIndex != 3)
    {
        return;
    }
    if (stringArrayArray_lzf.Length != 5)
    {
        return;
    }
    if (selected == -1)
    {
        return;
    }
    int x = 0;
    if (selected == 0)
    {
        x = (xScroll + wScroll / 2) - (stringArrayArray_mee.Length * TAB_W) / 2;
        cSelected = (GameCanvas.px - x) / TAB_W;
    }
    else
    {
        currMess = GetCurrentBm();
        if (currMess != null && currMess.stringArray_gdt != null)
        {
            x = xScroll - 2 + wScroll + currMess.stringArray_gdt.Length * -0x28;
            cSelected = (GameCanvas.px - x) / 0x28;
        }
    }
    if (GameCanvas.px < x)
    {
        cSelected = -1;
    }
    }
    catch (Exception ex)
    {
        Res.Log("Throw err " + ex.StackTrace);
    }
}

// RVA: 0x244890 Offset: 0x243490 VA: 0x10244890
public void doFirePlayerMenu() {
    if (currentTabIndex == 0)
    {
        if (selected >= 0)
        {
            Char mc = Char.GetMainChar();
            if (mc != null && mc.arrItemBody != null && mc.arrItemBody.Length - 1 >= selected)
            {
                MyVector vec = new MyVector(string.Empty);
                currItem = mc.arrItemBody[selected];
                if (currItem == null)
                {
                    cp = null;
                }
                else
                {
                    Command cmd = new Command(mResources.MOVEOUT, this, 0x7d6, currItem);
                    vec.Add(cmd);
                    if (Equals(GameCanvas.panel) && currItem.itemOption != null)
                    {
                        Command cmd2 = new Command("Fake\nChỉ Số", ((AutoItemModule)(object)AutoItemModule.instance), 0xd, currItem);
                        vec.Add(cmd2);
                    }
                    Menu menu = GameCanvas.menu;
                    menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
                    SetCurrentItem(currItem);
                }
            }
        }
    }
    if (currentTabIndex == 1)
    {
        if (selected != -1)
        {
            if (selected == 5)
            {
                GameCanvas.ShowConfirm(mResources.sure_fusion, new Command(mResources.YES, 0xd8e1f), new Command(mResources.NO, 0x7d1));
            }
            else
            {
                Service svc = Service.GetInstance();
                svc.setPetStatus((sbyte)selected);
                if (selected < 4)
                {
                    Char mc = Char.GetMainChar();
                    mc.petStatus = (sbyte)selected;
                }
            }
        }
    }
    if (currentTabIndex == 2)
    {
        panelActionHook();
    }
}

// RVA: 0x2292B0 Offset: 0x227EB0 VA: 0x102292B0 Slot: 33
public virtual void paintZoneList(mGraphics a) {
    a.SetGray(0xff0000);
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    int[] arrHtf = GameScr.getNpcTask().intArray_htf;
    int[] arrHtg = GameScr.getNpcTask().intArray_htg;
    uint u = 0;
    while (true)
    {
        if (arrHtg.Length <= (int)u)
        {
            paintScrollArrows(a);
            return;
        }
        int rowY = ITEM_HEIGHT * (int)u + yScroll;
        if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy)
        {
            int color = 0xe7dfd2;
            if (u == (uint)selected)
            {
                color = 0xf9ff4a;
            }
            a.SetGray(color);
            a.FillRect(xScroll + 0x24, rowY, wScroll - 0x24, ITEM_HEIGHT - 1);
            int idx = arrHtg[u];
            a.SetGray(intArray_mer[idx]);
            a.FillRect(xScroll, rowY, 0x22, ITEM_HEIGHT - 1);
            if (arrHtf[u] != -1)
            {
                if (arrHtg[u] == 1)
                {
                    mFont.tahoma_7_grey.drawString(a, arrHtf[u].ToString() + string.Empty, xScroll + 0x11, rowY + 6, mFont.CENTER);
                }
                else
                {
                    mFont.tahoma_7_yellow.drawString(a, arrHtf[u].ToString() + string.Empty, xScroll + 0x11, rowY + 6, mFont.CENTER);
                }
                string text2 = string.Concat(GameScr.getNpcTask().intArray_hth[u].ToString(), "/", GameScr.getNpcTask().intArray_hti[u].ToString());
                mFont.tahoma_7_green2.drawString(a, text2, xScroll + 0x29, rowY + 6, 0);
            }
            if (GameScr.getNpcTask().stringArray_htl[u] != null)
            {
                string text3 = string.Concat(GameScr.getNpcTask().stringArray_htl[u], "(Top ", GameScr.getNpcTask().intArray_htj[u].ToString(), ")");
                mFont.tahoma_7_grey.drawString(a, text3, xScroll + wScroll - 2, rowY + 1, mFont.RIGHT);
                string htmVal = GameScr.getNpcTask().stringArray_htm[u];
                string text4 = string.Concat(htmVal, "(Top ", GameScr.getNpcTask().intArray_htk[u].ToString(), ")");
                mFont.tahoma_7_grey.drawString(a, text4, xScroll + wScroll - 2, rowY + 0xb, mFont.RIGHT);
            }
        }
        u = u + 1;
    }
}

// RVA: 0x23D970 Offset: 0x23C570 VA: 0x1023D970
public int CountItem(Item a) {
    if (a == null)
    {
        return -1;
    }
    if (!a.isTypeBody())
    {
        return 0;
    }
    if (a.itemOption == null)
    {
        return -1;
    }
    ItemOption opt = a.itemOption[0];
    if (opt.optionTemplate.id == 0x16)
    {
        GameScr inst = GameScr.getNpcTask();
        opt.optionTemplate = inst.iOptionTemplates[6];
        opt.param = opt.param * 1000;
    }
    if (opt.optionTemplate.id == 0x17)
    {
        GameScr inst = GameScr.getNpcTask();
        opt.optionTemplate = inst.iOptionTemplates[7];
        opt.param = opt.param * 1000;
    }
    uint i = 0;
    do
    {
        Char ch = Char.GetChar();
        if (ch.arrItemBody.Length <= (int)i)
        {
            isUp = true;
            return opt.param;
        }
        Char ch2 = Char.GetChar();
        Item itemI = ch2.arrItemBody[i];
        if (opt.optionTemplate.id == 0x16)
        {
            GameScr inst = GameScr.getNpcTask();
            opt.optionTemplate = inst.iOptionTemplates[6];
            opt.param = opt.param * 1000;
        }
        if (opt.optionTemplate.id == 0x17)
        {
            GameScr inst = GameScr.getNpcTask();
            opt.optionTemplate = inst.iOptionTemplates[7];
            opt.param = opt.param * 1000;
        }
        if (itemI != null && itemI.itemOption != null)
        {
            if (itemI.template.type == a.template.type)
            {
                ItemOption optI = itemI.itemOption[0];
                int diff = opt.param - optI.param;
                isUp = diff > -1;
                return diff;
            }
        }
        i = i + 1;
    }
    while (true);
    return -1;
}

// RVA: 0x24E1D0 Offset: 0x24CDD0 VA: 0x1024E1D0
public static int ComputePositionAlt(int a, int b, int c, int d, int e) {
    int num1;
  num1 = (a + b) % ((c + d) * 2);
  if (num1 < 0) {
    if (num1 < c) goto LAB_1024e210;
  }
  else if (num1 < c) {
    return 0;
  }
  if (num1 < c + d) {
    return num1 % c;
  }
    LAB_1024e210:
  if ((num1 < c + d) || (d + c * 2 <= num1)) {
    d = d - (num1 + c * -2) % d;
  }
  return d - e;
}

// RVA: 0x236570 Offset: 0x235170 VA: 0x10236570
public void paintGameInfo(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    MyVector vec = ll_miw;
    int i = 0;
    while (true)
    {
        if (vec.Size() <= i)
        {
            paintScrollArrows(a);
            return;
        }
        Command cmd = (Command)ll_miw.Get(i);
        int rowY = ITEM_HEIGHT * i + yScroll;
        if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy)
        {
            int color = 0xe7dfd2;
            if (i == selected)
            {
                color = 0xf9ff4a;
            }
            a.SetGray(color);
            a.FillRect(xScroll, rowY, wScroll - 1, ITEM_HEIGHT - 1);
            string text = cmd.caption;
            text = text.Replace("\n", " ");
            mFont font;
            string drawText;
            int drawX;
            int anchor;
            if (!text.Contains("[Status"))
            {
                font = mFont.tahoma_7b_dark;
                anchor = mFont.CENTER;
                drawX = wScroll / 2 + xScroll;
                drawText = text;
            }
            else
            {
                string[] parts = text.Split('[');
                font = mFont.tahoma_7b_dark;
                string head = parts[0].Trim();
                font.drawString(a, head, xScroll + 5, rowY + 6, mFont.LEFT);
                font = mFont.tahoma_7b_dark;
                drawText = "[" + parts[1].Trim();
                anchor = mFont.RIGHT;
                drawX = xScroll + wScroll - 5;
            }
            font.drawString(a, drawText, drawX, rowY + 6, anchor);
        }
        i = i + 1;
        vec = ll_miw;
    }
}

// RVA: 0x235FD0 Offset: 0x234BD0 VA: 0x10235FD0
public void paintScrollArrows(mGraphics a) {
    int clipH = a.getClipY();
    int transX = a.GetTranslateX();
    a.Translate(-clipH, -transX);
    if (cmy < 0x19 || currentListLength < 1)
    {
        if (Equals(GameCanvas.panel) && typeShop == 2)
        {
            int[] arr = intArray_lzo;
            if (arr != null && currentTabIndex >= 0 && currentTabIndex < arr.Length && arr[currentTabIndex] > 1)
            {
                a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 1, xScroll + wScroll - 0xc, yScroll + 3, 0);
            }
        }
    }
    else
    {
        a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 1, xScroll + wScroll - 0xc, yScroll + 3, 0);
    }
    if (cmyLim <= cmy || currentListLength < 1)
    {
        if (!Equals(GameCanvas.panel))
        {
            return;
        }
        if (typeShop != 2)
        {
            return;
        }
        int[] arr = intArray_lzo;
        if (arr == null || currentTabIndex < 0 || currentTabIndex >= arr.Length || arr[currentTabIndex] < 2)
        {
            return;
        }
    }
    a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, xScroll + wScroll - 0xc, yScroll + hScroll - 8, 0);
}

// RVA: 0x234220 Offset: 0x232E20 VA: 0x10234220
public void doFireShop() {
    int num1 = logChat.Size();
    currentListLength = num1 + 1;
    num1 = ITEM_HEIGHT * (num1 + 1) - hScroll;
    cmyLim = num1;
    if (num1 < 0) {
      cmyLim = 0;
    }
    int[] num1Arr = intArray_lxg;
    num1 = num1Arr[currentTabIndex];
    cmtoY = num1;
    cmy = num1;
    if (num1 < 0) {
      cmtoY = 0;
      cmy = 0;
    }
    if (cmyLim < cmy) {
      cmtoY = cmyLim;
      cmy = cmyLim;
    }
    cmtoX = 0;
    cmx = 0;
}

// RVA: 0x230BC0 Offset: 0x22F7C0 VA: 0x10230BC0
public void updateChatSoftKeys() {
    if (chatTField == null)
    {
        return;
    }
    if (!chatTField.isShow)
    {
        return;
    }
    if (chatTField.left != null)
    {
        bool[] keys = GameCanvas.boolArray_hfq;
        if (!keys[12] && !mScreen.ContainsButton(chatTField.left))
        {
        }
        else if (chatTField.left != null)
        {
            chatTField.left.setType();
        }
    }
    if (chatTField.right != null)
    {
        bool[] keys = GameCanvas.boolArray_hfq;
        if (!keys[13] && !mScreen.ContainsButton(chatTField.right))
        {
        }
        else if (chatTField.right != null)
        {
            chatTField.right.setType();
        }
    }
    if (chatTField.center != null)
    {
        bool[] keys = GameCanvas.boolArray_hfq;
        uint idx = 5;
        if (Main.isPC)
        {
            idx = 0x19;
        }
        if (!keys[idx] && !mScreen.ContainsButton(chatTField.center))
        {
        }
        else if (chatTField.center != null)
        {
            chatTField.center.setType();
        }
    }
    if (chatTField.isShow && GameCanvas.keyAsciiPress != 0)
    {
        chatTField.SetTab(GameCanvas.keyAsciiPress);
        GameCanvas.keyAsciiPress = 0;
    }
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
}

// RVA: 0x223B40 Offset: 0x222740 VA: 0x10223B40 Slot: 34
public virtual void doFirePotential() {
    if (selected < 0)
    {
        return;
    }
    Char ch = Char.GetChar();
    if (ch.status == 0xE)
    {
        GameCanvas.ShowInfo(mResources.can_not_do_when_die);
        return;
    }
    if (selected >= 6)
    {
        if (ch.nClass == null || ch.nClass.skillTemplates == null || selected - 6 >= ch.nClass.skillTemplates.Length)
        {
            return;
        }
        SkillTemplate template = ch.nClass.skillTemplates[selected - 6];
        if (template == null || template.skills == null || template.skills.Length == 0)
        {
            return;
        }
        Skill skill = ch.GetSkillByTemplate(template);
        MyVector vec = new MyVector(string.Empty);
        Skill userSkill = null;
        if (skill == null)
        {
            userSkill = template.skills[0];
            vec.Add(new Command(mResources.learn, this, 0x232C, (object)userSkill));
        }
        else if (skill.point >= template.maxPoint || skill.point < 0 || skill.point >= template.skills.Length)
        {
            vec.Add(new Command(mResources.make_shortcut, this, 0x232B, (object)skill.template));
            vec.Add(new Command(mResources.CLOSE, 2));
        }
        else
        {
            userSkill = template.skills[skill.point];
            vec.Add(new Command(mResources.UPGRADE, this, 0x232A, (object)userSkill));
            vec.Add(new Command(mResources.make_shortcut, this, 0x232B, (object)skill.template));
        }
        GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
        SetSkillPair(template, skill, userSkill);
        return;
    }
    string infoText = null;
    string[] confirmParts = null;
    string confirmPart4 = null;
    long gold = Char.GetChar().expPercent;
    int statA = Char.GetChar().statPoint2;
    int statB = Char.GetChar().statPoint3;
    int statC = Char.GetChar().statPoint1;
    int statD = Char.GetChar().statPoint4;
    Char.GetChar();
    if (selected == 0)
    {
        if (gold < (long)(Char.GetChar().statPoint2 + 1000))
        {
            GameCanvas.startOKDlg(string.Concat(mResources.not_enough_potential_point1, Char.GetChar().expPercent.ToString(), mResources.not_enough_potential_point2, (Char.GetChar().statPoint2 + 1000).ToString()), false);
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
                GameCanvas.ShowConfirm(string.Concat(parts), new Command(mResources.increase_upper, this, 9000, null), new Command(mResources.CANCEL, this, 0xFA7, null));
                return;
            }
        }
        MyVector vec = null;
        string lastCap = null;
        int lastId = 0;
        int tA = (statA + 1090) * 20 / 2;
        int tB = 0;
        if (gold < (long)tA)
        {
            goto LAB_102246a0;
        }
        tB = (statA + 1990) * 200 / 2;
        if ((long)tB <= gold)
        {
            goto LAB_102246a0;
        }
        vec = new MyVector(string.Empty);
        vec.Add(new Command(string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().hpFrom1000TiemNang.ToString(), mResources.HP, "\n-", Res.FormatLong((long)(statA + 1000)) }), this, 9000, null));
        lastCap = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().hpFrom1000TiemNang * 10).ToString(), mResources.HP, "\n-", Res.FormatLong((long)tA) });
        lastId = 0x232E;
        goto MergeCmd0;
    LAB_102246a0:
        tB = (statA + 1990) * 200 / 2;
        if (gold < (long)tB)
        {
            goto LAB_1022451b;
        }
        vec = new MyVector(string.Empty);
        vec.Add(new Command(string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().hpFrom1000TiemNang.ToString(), mResources.HP, "\n-", Res.FormatLong((long)(statA + 1000)) }), this, 9000, null));
        vec.Add(new Command(string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().hpFrom1000TiemNang * 10).ToString(), mResources.HP, "\n-", Res.FormatLong((long)tA) }), this, 0x232E, null));
        lastCap = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().hpFrom1000TiemNang * 100).ToString(), mResources.HP, "\n-", Res.FormatLong((long)tB) });
        lastId = 0x232F;
    MergeCmd0:
        vec.Add(new Command(lastCap, this, lastId, null));
        GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
        addSkillDetail2(selected);
    }
    LAB_1022451b:
    if (selected == 1)
    {
        if (Char.GetChar().expPercent < (long)(Char.GetChar().statPoint3 + 1000))
        {
            infoText = string.Concat(mResources.not_enough_potential_point1, Char.GetChar().expPercent.ToString(), mResources.not_enough_potential_point2, (Char.GetChar().statPoint3 + 1000).ToString());
            goto LAB_10226545;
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
                confirmParts = parts;
                confirmPart4 = mResources.for_KI;
                goto LAB_10225f40;
            }
        }
        MyVector vec = null;
        string lastCap = null;
        int lastId = 0;
        int tA = (statB + 1090) * 20 / 2;
        int tB = 0;
        if (gold < (long)tA)
        {
            goto LAB_10224fe2;
        }
        tB = (statB + 1990) * 200 / 2;
        if ((long)tB <= gold)
        {
            goto LAB_10224fe2;
        }
        vec = new MyVector(string.Empty);
        vec.Add(new Command(string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().mpFrom1000TiemNang.ToString(), mResources.KI, "\n-", Res.FormatLong((long)(statA + 1000)) }), this, 9000, null));
        lastCap = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().mpFrom1000TiemNang * 10).ToString(), mResources.KI, "\n-", Res.FormatLong((long)tA) });
        lastId = 0x232E;
        goto MergeCmd1;
    LAB_10224fe2:
        tB = (statB + 1990) * 200 / 2;
        if (gold < (long)tB)
        {
            goto LAB_10224e13;
        }
        vec = new MyVector(string.Empty);
        vec.Add(new Command(string.Concat(new string[6] { mResources.increase_upper, "\n", Char.GetChar().mpFrom1000TiemNang.ToString(), mResources.KI, "\n-", Res.FormatLong((long)(statB + 1000)) }), this, 9000, null));
        vec.Add(new Command(string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().mpFrom1000TiemNang * 10).ToString(), mResources.KI, "\n-", Res.FormatLong((long)tA) }), this, 0x232E, null));
        lastCap = string.Concat(new string[6] { mResources.increase_upper, "\n", (Char.GetChar().mpFrom1000TiemNang * 100).ToString(), mResources.KI, "\n-", Res.FormatLong((long)tB) });
        lastId = 0x232F;
    MergeCmd1:
        vec.Add(new Command(lastCap, this, lastId, null));
        GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
        addSkillDetail2(selected);
    }
    LAB_10224e13:
    if (selected == 2)
    {
        if (Char.GetChar().expPercent < (long)(Char.GetChar().statPoint1 * Char.GetChar().expForOneAdd))
        {
            infoText = string.Concat(mResources.not_enough_potential_point1, Char.GetChar().expPercent.ToString(), mResources.not_enough_potential_point2, (statC * 100).ToString());
            goto LAB_10226545;
        }
        if ((long)statC < gold)
        {
            if (gold < (long)((statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd))
            {
                string[] parts = new string[5];
                parts[0] = mResources.use_potential_point_for1;
                parts[1] = (statC * 100).ToString();
                parts[2] = mResources.use_potential_point_for2;
                parts[3] = Char.GetChar().damFrom1000TiemNang.ToString();
                confirmParts = parts;
                confirmPart4 = mResources.for_hit_point;
                goto LAB_10225f40;
            }
        }
        if ((long)((statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd) <= gold)
        {
            if (gold < (long)((statC * 200 + 9900) / 2 * (int)Char.GetChar().expForOneAdd))
            {
                MyVector vec = new MyVector(string.Empty);
                vec.Add(new Command(string.Concat(new string[7] { mResources.increase_upper, "\n", Char.GetChar().damFrom1000TiemNang.ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)(statC * 100)) }), this, 9000, null));
                vec.Add(new Command(string.Concat(new string[7] { mResources.increase_upper, "\n", (Char.GetChar().damFrom1000TiemNang * 10).ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)((statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd)) }), this, 0x232E, null));
                GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                addSkillDetail2(selected);
            }
        }
        if ((long)((statC * 200 + 9900) / 2 * (int)Char.GetChar().expForOneAdd) <= gold)
        {
            MyVector vec = new MyVector(string.Empty);
            vec.Add(new Command(string.Concat(new string[7] { mResources.increase_upper, "\n", Char.GetChar().damFrom1000TiemNang.ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)(statC * 100)) }), this, 9000, null));
            vec.Add(new Command(string.Concat(new string[7] { mResources.increase_upper, "\n", (Char.GetChar().damFrom1000TiemNang * 10).ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)((statC * 20 + 90) / 2 * (int)Char.GetChar().expForOneAdd)) }), this, 0x232E, null));
            vec.Add(new Command(string.Concat(new string[7] { mResources.increase_upper, "\n", (Char.GetChar().damFrom1000TiemNang * 100).ToString(), "\n", mResources.hit_point, "\n-", Res.FormatLong((long)((statC * 200 + 9900) / 2 * (int)Char.GetChar().expForOneAdd)) }), this, 0x232F, null));
            GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addSkillDetail2(selected);
        }
    }
    if (selected == 3)
    {
        if (Char.GetChar().expPercent < (long)((Char.GetChar().statPoint4 + 50) * 1000))
        {
            infoText = string.Concat(mResources.not_enough_potential_point1, NinjaUtil.getDate2(Char.GetChar().expPercent), mResources.not_enough_potential_point2, NinjaUtil.getDate2((long)((Char.GetChar().statPoint4 + 50) * 1000)));
            goto LAB_10226545;
        }
        mResources.use_potential_point_for1 = mResources.increase_upper;
        long priceA = (long)(statD * 2 + 10) / 2 * 100000;
        long priceB = (long)((statD * 2 + 19) * 10) / 2 * 100000;
        long priceC = (long)((statD * 2 + 109) * 100) / 2 * 100000;
        MyVector vec = new MyVector(string.Empty);
        vec.Add(new Command(string.Concat(new string[5] { mResources.use_potential_point_for1, "\n1 ", mResources.armor, "\n", Res.FormatLong(priceA) }), this, 9000, null));
        vec.Add(new Command(string.Concat(new string[5] { mResources.use_potential_point_for1, "\n10 ", mResources.armor, "\n", Res.FormatLong(priceB) }), this, 0x232E, null));
        vec.Add(new Command(string.Concat(new string[5] { mResources.use_potential_point_for1, "\n100 ", mResources.armor, "\n", Res.FormatLong(priceC) }), this, 0x232F, null));
        GameCanvas.menu.startAt(vec, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
        addSkillDetail2(selected);
        return;
    }
    else if (selected == 4)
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
            goto LAB_10226545;
        }
        string[] parts = new string[5];
        parts[0] = mResources.use_potential_point_for1;
        parts[1] = Res.formatNumber(price);
        parts[2] = mResources.use_potential_point_for2;
        parts[3] = Char.GetChar().criticalFrom1000Tiemnang.ToString();
        confirmParts = parts;
        confirmPart4 = mResources.for_crit;
        goto LAB_10225f40;
    }
    else
    {
        if (selected != 5)
        {
            return;
        }
        Service.GetInstance().openInfoAction(0);
        return;
    }
    return;
    LAB_10226545:
    GameCanvas.ShowInfo(infoText);
    return;
    LAB_10225f40:
    confirmParts[4] = confirmPart4;
    GameCanvas.ShowConfirm(string.Concat(confirmParts), new Command(mResources.increase_upper, this, 9000, null), new Command(mResources.CANCEL, this, 0xFA7, null));
    return;
}

// RVA: 0x22E210 Offset: 0x22CE10 VA: 0x1022E210
public void doRada() {
    type = 0;
    SetIndex(0);
    if (currentTabIndex == 1)
    {
        updateKeyBoxBag(true);
    }
    if (currentTabIndex == 2)
    {
        keyGiaodich();
    }
    if (currentTabIndex == 3)
    {
        if (stringArrayArray_lzf.Length == 4)
        {
            setTabTool();
        }
        else
        {
            doFireLogMessage();
        }
    }
    if (currentTabIndex == 4)
    {
        setTabTool();
    }
}

// RVA: 0x242FF0 Offset: 0x241BF0 VA: 0x10242FF0
public void doFireTool() {
    MyVector vec = vItemCombine;
    int i = 0;
    while (true)
    {
        int size = vec.Size();
        vec = vItemCombine;
        if (size <= i)
        {
            break;
        }
        Item item = (Item)vec.Get(i);
        item.isSelect = false;
        i = i + 1;
        vec = vItemCombine;
    }
    vec.removeAllElements();
}

// RVA: 0x2383D0 Offset: 0x236FD0 VA: 0x102383D0
public void paintMapTransList(mGraphics a) {
    a.SetGray(0xff0000);
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(0, -cmy);
    uint i = 0;
    string[] arr1 = stringArray_lzg;
    while (true)
    {
        if (arr1.Length <= (int)i)
        {
            paintScrollArrows(a);
            return;
        }
        int rowY = ITEM_HEIGHT * (int)i + yScroll;
        if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy)
        {
            int color = 0xe7dfd2;
            if (i == (uint)selected)
            {
                color = 0xf9ff4a;
            }
            a.SetGray(color);
            a.FillRect(xScroll, rowY, wScroll, ITEM_HEIGHT - 1);
            string[] arrA = stringArray_lzg;
            mFont font1 = mFont.tahoma_7b_blue;
            font1.drawString(a, arrA[i], 5, rowY + 1, 0);
            string[] arrB = stringArray_lzh;
            mFont font2 = mFont.tahoma_7_grey;
            font2.drawString(a, arrB[i], 5, rowY + 0xb, 0);
        }
        i = i + 1;
        arr1 = stringArray_lzg;
    }
}

// RVA: 0x244EA0 Offset: 0x243AA0 VA: 0x10244EA0
public void setTypeGameSubInfo() {
    if (selected < 0)
    {
        return;
    }
    if (!isThachDau)
    {
        if (vTop == null || selected >= vTop.Size())
        {
            return;
        }
        TopInfo elem = (TopInfo)vTop.Get(selected);
        if (elem == null)
        {
            addClanDetail(null);
            return;
        }
        MyVector vec = new MyVector(string.Empty);
        string[] names = mResources.stringArray_lcr;
        string title = names[0];
        Command cmd1 = new Command(title, this, 9999, elem);
        vec.Add(cmd1);
        object boxed = elem.pId;
        Command cmd2 = new Command(mResources.den, this, 0x1f44, boxed);
        vec.Add(cmd2);
        Menu menu = GameCanvas.menu;
        menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
        addClanDetail(elem);
        return;
    }
    Service svc = Service.GetInstance();
    svc.requestTop(topName, (sbyte)selected);
    return;
}

// RVA: 0x22DC00 Offset: 0x22C800 VA: 0x1022DC00
public void setTypeGameInfo() {
  type = 0x16;
  SetIndex(0);
  string[] strings = Panel.stringArray_lzl;
  currentListLength = strings.Length;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  int num1 = currentListLength * ITEM_HEIGHT - hScroll;
  cmyLim = num1;
  if (num1 < 0) {
    cmyLim = 0;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  cmtoX = 0;
  cmx = 0;
  return;
}

// RVA: 0x232DA0 Offset: 0x2319A0 VA: 0x10232DA0
public void scrollByMouseWheel(int a) {
  if (a == 0 || cmyLim <= 0) {
    return;
  }
  if (GameCanvas.pxMouse >= X && GameCanvas.pxMouse <= X + W
      && GameCanvas.pyMouse >= Y && GameCanvas.pyMouse <= Y + H) {
    int nextY = cmtoY - a * 36;
    if (nextY < 0) {
      nextY = 0;
    }
    if (nextY > cmyLim) {
      nextY = cmyLim;
    }
    cmtoY = nextY;
    indexMouse = nextY / 12;
  }
  return;
}

// RVA: 0x24A2B0 Offset: 0x248EB0 VA: 0x1024A2B0
public void startCombineEffect(int a) {
    typeCombine = a;
    rS = 0x5a;
    if (a == 0)
    {
        int i = 0;
        iDotS = 5;
        angleO = 0x5a;
        angleS = 0x5a;
        time = 2;
        while (true)
        {
            if (vItemCombine.Size() <= i)
            {
                break;
            }
            Item item = (Item)vItemCombine.Get(i);
            if (item != null)
            {
                ItemTemplate tpl = item.template;
                if (tpl.type == 0x0e)
                {
                    iconID2 = tpl.iconID;
                }
                else
                {
                    iconID1 = tpl.iconID;
                }
            }
            i = i + 1;
        }
    }
    else if (a == 1)
    {
        int i = 0;
        iDotS = 2;
        angleO = 0;
        angleS = 0;
        time = 1;
        while (true)
        {
            if (vItemCombine.Size() <= i)
            {
                break;
            }
            Item item = (Item)vItemCombine.Get(i);
            if (item != null)
            {
                ItemTemplate tpl = item.template;
                if (i == 0)
                {
                    iconID1 = tpl.iconID;
                }
                else
                {
                    iconID2 = tpl.iconID;
                }
            }
            i = i + 1;
        }
    }
    else if (a == 2)
    {
        int i = 0;
        iDotS = 7;
        angleO = 0x19;
        angleS = 0x19;
        time = 1;
        while (true)
        {
            if (vItemCombine.Size() <= i)
            {
                break;
            }
            Item item = (Item)vItemCombine.Get(i);
            if (item != null)
            {
                ItemTemplate tpl = item.template;
                iconID1 = tpl.iconID;
            }
            i = i + 1;
        }
    }
    else if (a == 3)
    {
        xS = GameCanvas.hw;
        yS = GameCanvas.hh;
        int i = 0;
        iDotS = 1;
        angleO = 1;
        angleS = 1;
        time = 4;
        while (true)
        {
            if (vItemCombine.Size() <= i)
            {
                break;
            }
            Item item = (Item)vItemCombine.Get(i);
            if (item != null)
            {
                ItemTemplate tpl = item.template;
                iconID1 = tpl.iconID;
            }
            i = i + 1;
        }
    }
    else if (a == 4)
    {
        iDotS = vItemCombine.Size();
        shortArray_mhw = new short[iDotS];
        angleO = 0x19;
        angleS = 0x19;
        time = 1;
        uint i = 0;
        while (true)
        {
            if (vItemCombine.Size() <= (int)i)
            {
                break;
            }
            Item item = (Item)vItemCombine.Get((int)i);
            if (item != null)
            {
                shortArray_mhw[i] = item.template.iconID;
            }
            i = i + 1;
        }
    }
    speed = 1;
    isSpeedCombine = true;
    isCompleteEffCombine = false;
    isDoneCombine = false;
    iAngleS = 0x168 / iDotS;
    intArray_mhg = new int[iDotS];
    intArray_mhh = new int[iDotS];
    intArray_mhi = new int[iDotS];
    intArray_mhj = new int[iDotS];
    update();
    isPaintCombine = true;
    countUpdate = 10;
    countR = 0x1e;
    countWait = 10;
    ShowNotice(idNPC, mResources.combineSpell);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 35
public virtual void doFirePet() {
  return;
}

// RVA: 0x246D90 Offset: 0x245990 VA: 0x10246D90
public void searchClan() {
    if (tabIcon == null)
    {
        tabIcon = new TabClanIcon();
    }
    TabClanIcon panel = tabIcon;
    panel.text = chatTField.tfChat.text;
    panel.SetVisible(false);
    chatTField.isShow = false;
}

// RVA: 0x246130 Offset: 0x244D30 VA: 0x10246130
public void chatClan() {
    ChatTextField box = chatTField;
    box.strChat = mResources.input_clan_name;
    TField input = box.tfChat;
    input.hintText = mResources.clan_name;
    box.to = string.Empty;
    box.isShow = true;
    input.isFocused = true;
    input.keyPressedAny(TField.TYPE_ANY);
    if (!Main.isPC)
    {
        box.startChat2(this, string.Empty);
    }
    return;
}

// RVA: 0x22B970 Offset: 0x22A570 VA: 0x1022B970
public int GetIntValueAlt() {
    uint i = 0;
    while (true)
    {
        int[] sub = Panel.intArrayArray_mat[TileMap.planetID];
        if (sub.Length <= (int)i)
        {
            return -1;
        }
        int key = TileMap.mapID;
        int[] sub2 = Panel.intArrayArray_mat[TileMap.planetID];
        if (key == sub2[i])
        {
            break;
        }
        i = i + 1;
    }
    int[] result = Panel.intArrayArray_mau[TileMap.planetID];
    return result[i];
}

// RVA: 0x23E8E0 Offset: 0x23D4E0 VA: 0x1023E8E0
public void paintChestInfo(mGraphics a) {
    string[] arrStr = new string[7];
    arrStr[0] = mResources.used;
    arrStr[1] = ": ";
    arrStr[2] = hasUse.ToString();
    arrStr[3] = "/";
    Char ch = Char.GetChar();
    arrStr[4] = ch.arrItemBox.Length.ToString();
    arrStr[5] = " ";
    arrStr[6] = mResources.place;
    string text = string.Concat(arrStr);
    mFont font = mFont.tahoma_7b_white;
    font.drawString(a, mResources.chest, 0x3c, 4, 0);
    font = mFont.tahoma_7_yellow;
    font.drawString(a, text, 0x3c, 0x10, 0);
}

// RVA: 0x21F2A0 Offset: 0x21DEA0 VA: 0x1021F2A0 Slot: 36
public virtual void paintMainCharHeader(mGraphics a) {
    mFont font = mFont.tahoma_7_yellow;
    string text = mResources.power + ": " + NinjaUtil.getDate2(Char.GetMainChar().cPower);
    font.drawStringBorder(a, text, X + 0x3c, 4, mFont.LEFT, mFont.tahoma_7_grey);
    if (Char.GetMainChar().cPower > 0) {
        mFont font2 = mFont.tahoma_7_yellow;
        string text2;
        if (!Char.GetMainChar().me) {
            text2 = Char.GetMainChar().strInfo;
        }
        else {
            text2 = Char.GetMainChar().GetLevelText();
        }
        font2.drawStringBorder(a, text2, X + 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
    }
    if (Char.GetMainChar().attackPower > 0) {
        mFont font3 = mFont.tahoma_7_yellow;
        string text3 = mResources.hit_point + " :" + Char.GetMainChar().attackPower.ToString();
        font3.drawStringBorder(a, text3, X + 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
    }
    if (Char.GetMainChar().cMaxStamina > 0) {
        mFont font4 = mFont.tahoma_7_yellow;
        font4.drawStringBorder(a, mResources.vitality, X + 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
        a.DrawImageSimple(GameScr.dl_hwf, X + 100, 0x29, 0);
        int cur = Char.GetMainChar().skillStateTimer;
        Image img = GameScr.dl_hwc;
        int w_arg = mGraphics.getImageWidth(img);
        a.setClip(100, X + 0x29, (w_arg * cur) / Char.GetMainChar().cMaxStamina, 0x14);
        a.DrawImageSimple(img, X + 100, 0x29, 0);
    }
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
}


// RVA: 0x24C3C0 Offset: 0x24AFC0 VA: 0x1024C3C0
public void paintOptionList(mGraphics a) {
  a.setClip(xScroll, yScroll, wScroll, hScroll);
  a.Translate(0, -cmy);
  int i = 0;
  while (true) {
    if (stringArray_lzj.Length <= i) {
      paintScrollArrows(a);
      return;
    }
    int rowY = ITEM_HEIGHT * i + yScroll;
    if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy) {
      int color = 0xe7dfd2;
      if (i == selected) {
        color = 0xf9ff4a;
      }
      a.SetGray(color);
      a.FillRect(xScroll, rowY, wScroll - 1, ITEM_HEIGHT - 1);
      mFont.tahoma_7b_dark.DrawText(a, stringArray_lzj[i], xScroll + 0x19, rowY + 6, mFont.LEFT);
    }
    i++;
  }
}

// RVA: 0x232EB0 Offset: 0x231AB0 VA: 0x10232EB0
public void updateKeyTabs() {
    if ((scroll != null && scroll.pointerIsDowning) || pointerIsDowning)
    {
        return;
    }
    uint origLyx = (uint)currentTabIndex;
    bool[] keys = GameCanvas.boolArray_hfq;
    uint k1 = 6;
    if (Main.isPC)
    {
        k1 = 0x18;
    }
    if (keys[k1])
    {
        currentTabIndex = currentTabIndex + 1;
        if (stringArrayArray_lza.Length <= currentTabIndex)
        {
            if (GameCanvas.panel2 == null)
            {
                currentTabIndex = 0;
            }
            else
            {
                currentTabIndex = stringArrayArray_lza.Length - 1;
                GameCanvas.isFocusPanel2 = true;
            }
        }
        selected = intArray_mai[currentTabIndex];
        intArray_lyz[type] = currentTabIndex;
    }
    bool[] keys2 = GameCanvas.boolArray_hfq;
    uint k2 = 4;
    if (Main.isPC)
    {
        k2 = 0x17;
    }
    if (keys2[k2])
    {
        currentTabIndex = currentTabIndex - 1;
        if (currentTabIndex < 0)
        {
            currentTabIndex = stringArrayArray_lza.Length - 1;
        }
        if (GameCanvas.isFocusPanel2)
        {
            GameCanvas.isFocusPanel2 = false;
        }
        selected = intArray_mai[currentTabIndex];
        intArray_lyz[type] = currentTabIndex;
    }
    keyTouchTab = -1;
    bool dispatched = false;
    int i = 0;
    while (i < stringArrayArray_lza.Length)
    {
        bool hit = GameCanvas.isPointerHoldIn(TAB_W * i + startTabPos, 0x34, TAB_W - 1, 0x19);
        if (hit)
        {
            keyTouchTab = i;
            if (GameCanvas.isPointerClick)
            {
                currentTabIndex = i;
                intArray_lyz[type] = i;
                GameCanvas.isPointerClick = false;
                if ((uint)currentTabIndex < (uint)intArray_mai.Length)
                {
                    selected = intArray_mai[currentTabIndex];
                    if (origLyx == (uint)currentTabIndex)
                    {
                        if (cmRun == 0)
                        {
                            cmtoY = 0;
                            selected = GameCanvas.isTouch ? -1 : 0;
                        }
                    }
                    else
                    {
                        dispatched = true;
                    }
                    break;
                }
                return;
            }
        }
        i = i + 1;
    }
    if (!dispatched && origLyx == (uint)currentTabIndex)
    {
        return;
    }
    SoundMn settings = SoundMn.GetInstance();
    settings.stopMove();
    if (type < 0xd)
    {
        switch (type)
        {
        case 0:
            if (currentTabIndex == 0)
            {
                cmyQuest = 0;
            }
            if (currentTabIndex == 1)
            {
                updateKeyBoxBag(true);
            }
            if (currentTabIndex == 2)
            {
                keyGiaodich();
            }
            if (currentTabIndex == 3)
            {
                if (stringArrayArray_lzf.Length < 5)
                {
                    setTabTool();
                }
                else
                {
                    doFireLogMessage();
                }
            }
            if (currentTabIndex == 4)
            {
                setTabTool();
            }
            break;
        case 1:
            chatTFUpdateKey();
            break;
        case 2:
            if (currentTabIndex == 0)
            {
                updateKeySkill();
            }
            if (currentTabIndex == 1)
            {
                updateKeyBoxBag(true);
            }
            break;
        case 3:
            setTabPlayerMenu();
            break;
        default:
            if (type == 0xc)
            {
                if (currentTabIndex == 0)
                {
                    updateKeyCombine();
                }
                if (currentTabIndex == 1)
                {
                    updateKeyBoxBag(true);
                }
            }
            break;
        }
    }
    else if (type == 0xd)
    {
        if (currentTabIndex == 0)
        {
            if (Equals(GameCanvas.panel))
            {
                updateKeyBoxBag(true);
            }
            else if (Equals(GameCanvas.panel2))
            {
                initGiaoDichList(false);
            }
        }
        if (currentTabIndex == 1)
        {
            initGiaoDichList(true);
        }
        if (currentTabIndex == 2)
        {
            initGiaoDichList(false);
        }
    }
    else if (type == 0x15)
    {
        if (currentTabIndex == 0)
        {
            getCurrClanOtion();
        }
        if (currentTabIndex == 1)
        {
            doFireEnemy();
        }
        if (currentTabIndex == 2)
        {
            updateKeyBoxBag(true);
        }
    }
    else if (type == 0x19)
    {
        updateKeyItemOptions();
    }
    selected = intArray_mai[currentTabIndex];
    return;
}

// RVA: 0x24DBE0 Offset: 0x24C7E0 VA: 0x1024DBE0
public void confirmBuyRuby(int a) {
    Item item = currItem;
    if (item == null)
    {
        chatTField.isShow = false;
        return;
    }
    int val;
    try
    {
        val = int.Parse(chatTField.tfChat.text);
    }
    catch (Exception)
    {
        GameCanvas.ShowInfo(mResources.input_money_wrong);
        chatTField.isShow = false;
        return;
    }
    item.buyRuby = val;
    Command cmd1 = new Command(mResources.YES, this, ((a != 0) ? 1 : 0) + 11000, null);
    Command cmd2 = new Command(mResources.NO, this, 0x2afa, null);
    GameCanvas.ShowConfirm(mResources.notiRuby, cmd1, cmd2);
    return;
}

// RVA: 0x24DA60 Offset: 0x24C660 VA: 0x1024DA60
public void putMoney() {
  type = 0x19;
  SetIndex(0);
  updateKeyItemOptions();
  currentTabIndex = 0;
  return;
}

// RVA: 0x247AD0 Offset: 0x2466D0 VA: 0x10247AD0
public void putQuantily() {
    if (selected == 0)
    {
        isViewChatServer = !isViewChatServer;
        StorageUtil.SaveValue("viewchat", isViewChatServer ? 1 : 0);
        if (GameCanvas.isTouch)
        {
            selected = -1;
        }
    }
    else if (selected > 0)
    {
        if (logChat == null || selected - 1 >= logChat.Size())
        {
            return;
        }
        currInfoItem = selected - 1;
        ChatLine line = (ChatLine)logChat.Get(currInfoItem);
        if (line == null || line.sender == null)
        {
            return;
        }
        MyVector vec = new MyVector();
        Command cmd1 = new Command(mResources.CHAT, this, 0x1f41, line);
        vec.Add(cmd1);
        Command cmd2 = new Command(mResources.make_friend, this, 0x1f43, line);
        vec.Add(cmd2);
        Command cmd3 = new Command("Thêm Vào\nDanh Sách\nKhống Chế", AutoCombatModule.instance, 0xd, line);
        vec.Add(cmd3);
        object boxed = line.sender.cID;
        Command cmd4 = new Command(mResources.den, this, 0x1f44, boxed);
        vec.Add(cmd4);
        Menu menu = GameCanvas.menu;
        menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
        addClanMemberDetail(line);
        return;
    }
}

// RVA: 0x245FC0 Offset: 0x244BC0 VA: 0x10245FC0
public void chagenSlogan() {
    ll_miw = ((AutoController)(object)AutoController.instance).BuildAutoMenu();
    currentListLength = ll_miw.Size();
    ITEM_HEIGHT = 0x18;
    selected = GameCanvas.isTouch ? -1 : 0;
    cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
    if (cmyLim < 0)
    {
        cmyLim = 0;
    }
    if (cmy < 0)
    {
        cmtoY = 0;
        cmy = 0;
    }
    if (cmyLim < cmy)
    {
        cmtoY = cmyLim;
        cmy = cmyLim;
    }
    type = 0x17;
    SetIndex(0);
    return;
}

// RVA: 0x247FB0 Offset: 0x246BB0 VA: 0x10247FB0
public void doFireClan() {
    try
    {
    intArray_mcc = null;
    charInfo = null;
    TileMap.ensureLoaded();
    mSystem.println("cSelect= " + cSelected);
    if (selected < 0)
    {
        cSelected = -1;
        return;
    }
    Char ch = Char.GetChar();
    if (ch == null)
    {
        return;
    }
    if (ch.clan == null)
    {
        if (selected == 0)
        {
            if (cSelected == 0)
            {
                MyVector vec = new MyVector();
                Command cmd1 = new Command("Tìm Theo Tên", this, 0xfa2, currClan);
                vec.Add(cmd1);
                Command cmd2 = new Command("Tìm Theo ClanID", this, 0xfa3, currClan);
                vec.Add(cmd2);
                Menu menu = GameCanvas.menu;
                if (menu != null)
                {
                    menu.OpenMenu(vec, 3);
                    goto TAIL;
                }
                return;
            }
            if (cSelected == 1)
            {
                TopNotifyBanner.Start();
                if (chatTField == null)
                {
                    return;
                }
                chatTField.strChat = mResources.input_clan_name_to_create;
                if (chatTField.tfChat == null)
                {
                    return;
                }
                chatTField.tfChat.hintText = mResources.input_clan_name;
                if (chatTField == null)
                {
                    return;
                }
                chatTField.to = string.Empty;
                if (chatTField == null)
                {
                    return;
                }
                chatTField.isShow = true;
                TField tf = chatTField.tfChat;
                if (tf == null)
                {
                    return;
                }
                tf.keyPressedAny(TField.TYPE_ANY);
                if (!Main.isPC)
                {
                    if (chatTField == null)
                    {
                        return;
                    }
                    chatTField.startChat2(this, string.Empty);
                }
                Service svc = Service.GetInstance();
                if (svc != null)
                {
                    svc.clanAction(1, -1, null);
                    goto TAIL;
                }
                return;
            }
            return;
        }
        if (selected != 1)
        {
            if (!isSearchClan)
            {
                if (isViewMember)
                {
                    currMem = GetCurrentMember();
                    if (currMem != null)
                    {
                        MyVector vec = new MyVector();
                        Command cmd = new Command(mResources.CLOSE, this, 8000, currClan);
                        vec.Add(cmd);
                        Menu menu = GameCanvas.menu;
                        if (menu != null)
                        {
                            menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
                            addMessageDetail(currMem);
                            goto TAIL;
                        }
                        return;
                    }
                    return;
                }
                goto TAIL;
            }
            currClan = GetCurrentClan();
            if (currClan == null)
            {
                goto TAIL;
            }
            MyVector vec2 = new MyVector();
            Command cc1 = new Command(mResources.request_join_clan, this, 4000, currClan);
            vec2.Add(cc1);
            Command cc2 = new Command(mResources.view_clan_member, this, 0xfa1, currClan);
            vec2.Add(cc2);
            Menu menu2 = GameCanvas.menu;
            if (menu2 == null)
            {
                return;
            }
            menu2.startAt(vec2, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
            HandleClan(GetCurrentClan());
            goto TAIL;
        }
        if (!isSearchClan)
        {
            if (isViewMember)
            {
                if (currClan == null)
                {
                    string text = mResources.do_u_want_join_clan + Panel.numItem.ToString();
                    Command cmd1 = new Command(mResources.YES, this, 0xfa4, (object)Panel.numItem);
                    Command cmd2 = new Command(mResources.NO, this, 0xfa5, currClan);
                    GameCanvas.ShowConfirm(text, cmd1, cmd2);
                }
                else
                {
                    string text = mResources.do_u_want_join_clan + currClan.name;
                    Command cmd1 = new Command(mResources.YES, this, 4000, currClan);
                    Command cmd2 = new Command(mResources.NO, this, 0xfa5, currClan);
                    GameCanvas.ShowConfirm(text, cmd1, cmd2);
                }
            }
            goto TAIL;
        }
        goto TAIL;
    }
    if (selected == 0)
    {
        if (!isMessage)
        {
            if (!isViewMember)
            {
                goto TAIL;
            }
            if (cSelected == 0)
            {
                isSearchClan = false;
                isMessage = true;
                isViewMember = false;
                if (ClanMessage.vMessage == null)
                {
                    return;
                }
                currentListLength = ClanMessage.vMessage.Size() + 2;
                refreshClanInfo();
            }
            if (cSelected == 1)
            {
                if (myMember == null)
                {
                    return;
                }
                if (myMember.Size() < 2)
                {
                    setTabBox();
                }
                else
                {
                    Service svc = Service.GetInstance();
                    if (svc == null)
                    {
                        return;
                    }
                    svc.sendCheckMap();
                }
            }
            if (cSelected == 2)
            {
                if (myMember == null)
                {
                    return;
                }
                if (myMember.Size() < 2)
                {
                    Service svc = Service.GetInstance();
                    if (svc == null)
                    {
                        return;
                    }
                    svc.clanAction(3, -1, null);
                }
                else
                {
                    setTabBox();
                }
            }
            if (cSelected == 3)
            {
                Service svc = Service.GetInstance();
                if (svc == null)
                {
                    return;
                }
                svc.clanAction(3, -1, null);
            }
            goto TAIL;
        }
        if (cSelected == 0)
        {
            if (myMember == null)
            {
                return;
            }
            if (myMember.Size() < 2)
            {
                member = null;
                isSearchClan = false;
                isMessage = false;
                isViewMember = true;
                if (myMember == null)
                {
                    return;
                }
                currentListLength = myMember.Size() + 2;
                refreshClanInfo();
            }
            else
            {
                if (chatTField == null)
                {
                    return;
                }
                chatTField.strChat = mResources.chat_clan;
                if (chatTField.tfChat == null)
                {
                    return;
                }
                chatTField.tfChat.hintText = mResources.CHAT;
                if (chatTField == null)
                {
                    return;
                }
                chatTField.to = string.Empty;
                if (chatTField == null)
                {
                    return;
                }
                chatTField.isShow = true;
                TField tf = chatTField.tfChat;
                if (tf == null)
                {
                    return;
                }
                tf.isFocused = true;
                tf.keyPressedAny(TField.TYPE_ANY);
                if (!Main.isPC)
                {
                    if (chatTField == null)
                    {
                        return;
                    }
                    chatTField.startChat2(this, string.Empty);
                }
            }
        }
        if (cSelected == 1)
        {
            Service svc = Service.GetInstance();
            if (svc == null)
            {
                return;
            }
            svc.clanMessage(1, null, -1);
        }
        if (cSelected == 2)
        {
            member = null;
            isSearchClan = false;
            isMessage = false;
            isViewMember = true;
            if (myMember == null)
            {
                return;
            }
            currentListLength = myMember.Size() + 2;
            refreshClanInfo();
            updateKeyAuto();
        }
        goto TAIL;
    }
    if (selected == 1)
    {
        if (!isSearchClan)
        {
            goto TAIL;
        }
        Service svc = Service.GetInstance();
        if (svc != null)
        {
            svc.getImgByName(string.Empty);
            goto TAIL;
        }
        return;
    }
    if (isSearchClan)
    {
        currClan = GetCurrentClan();
        if (currClan == null)
        {
            goto TAIL;
        }
        MyVector vec = new MyVector();
        Command cmd = new Command(mResources.view_clan_member, this, 0xfa1, currClan);
        vec.Add(cmd);
        Menu menu = GameCanvas.menu;
        if (menu == null)
        {
            return;
        }
        menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
        HandleClan(GetCurrentClan());
        goto TAIL;
    }
    if (!isViewMember)
    {
        if (isMessage)
        {
            currMess = GetCurrentBm();
            if (currMess != null)
            {
                if (currMess.type == 0)
                {
                    MyVector vec = new MyVector();
                    Command cmd1 = new Command(mResources.CLOSE, this, 8000, currMess);
                    vec.Add(cmd1);
                    Command cmd2 = new Command(mResources.den, this, 0x1f44, (object)currMess.playerId);
                    vec.Add(cmd2);
                    Menu menu = GameCanvas.menu;
                    if (menu != null)
                    {
                        menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
                        SetCurrentBm(currMess);
                        goto TAIL;
                    }
                    return;
                }
                if (currMess.type == 1)
                {
                    int v = currMess.playerId;
                    Char ch2 = Char.GetChar();
                    if (ch2 == null)
                    {
                        return;
                    }
                    if (v != ch2.cID && cSelected != -1)
                    {
                        Service svc = Service.GetInstance();
                        if (currMess == null || svc == null)
                        {
                            return;
                        }
                        svc.finishUpdate(currMess.id);
                    }
                }
                else if (currMess.type == 2 && currMess.stringArray_gdt != null)
                {
                    if (cSelected == 0)
                    {
                        Service svc = Service.GetInstance();
                        if (currMess == null || svc == null)
                        {
                            return;
                        }
                        svc.replyToMessage(currMess.id, 1);
                    }
                    else if (cSelected == 1)
                    {
                        Service svc = Service.GetInstance();
                        if (currMess == null || svc == null)
                        {
                            return;
                        }
                        svc.replyToMessage(currMess.id, 0);
                    }
                }
            }
        }
        goto TAIL;
    }
    currMem = GetCurrentMember();
    if (currMem == null)
    {
        goto TAIL;
    }
    MyVector vec3 = new MyVector();
    if (member == null)
    {
        if (myMember != null)
        {
            Char ch1 = Char.GetChar();
            if (ch1 == null)
            {
                return;
            }
            if (currMem == null)
            {
                return;
            }
            if (ch1.cID == currMem.ID)
            {
                vec3.Add(new Command(mResources.CLOSE, this, 8000, currMem));
            }
            else
            {
                Char ch2 = Char.GetChar();
                if (ch2 == null)
                {
                    return;
                }
                if (ch2.role == 2)
                {
                    vec3.Add(new Command(mResources.CLOSE, this, 8000, currMem));
                }
            }
            Char ch3 = Char.GetChar();
            if (ch3 == null)
            {
                return;
            }
            if (ch3.role < 2)
            {
                Char ch4 = Char.GetChar();
                if (ch4 == null)
                {
                    return;
                }
                if (currMem == null)
                {
                    return;
                }
                if (ch4.cID != currMem.ID)
                {
                    if (currMem.role == 0 || currMem.role == 1)
                    {
                        vec3.Add(new Command(mResources.CLOSE, this, 8000, currMem));
                    }
                    if (currMem.role == 2)
                    {
                        vec3.Add(new Command(mResources.create_clan_co_leader, this, 0x138a, currMem));
                    }
                    Char ch5 = Char.GetChar();
                    if (ch5 == null)
                    {
                        return;
                    }
                    if (ch5.role == 0)
                    {
                        vec3.Add(new Command(mResources.create_clan_leader, this, 0x1389, currMem));
                        if (currMem.role == 1)
                        {
                            vec3.Add(new Command(mResources.disable_clan_mastership, this, 0x138b, currMem));
                        }
                    }
                    vec3.Add(new Command(mResources.create_clan_co_leader, this, 0x138a, currMem));
                }
            }
            Char ch6 = Char.GetChar();
            if (ch6 == null)
            {
                return;
            }
            if (currMem == null)
            {
                return;
            }
            if (ch6.role < currMem.role)
            {
                vec3.Add(new Command(mResources.kick_clan_mem, this, 0x138c, currMem));
            }
            vec3.Add(new Command(mResources.den, this, 0x1f44, (object)currMem.ID));
        }
    }
    else
    {
        vec3.Add(new Command(mResources.CLOSE, this, 8000, null));
    }
    Menu menu3 = GameCanvas.menu;
    if (menu3 != null)
    {
        menu3.startAt(vec3, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
        addMessageDetail(currMem);
        goto TAIL;
    }
    return;
    TAIL:
    if (GameCanvas.isTouch)
    {
        cSelected = -1;
        selected = -1;
    }
    }
    catch (Exception)
    {
        throw;
    }
}

// RVA: 0x220CA0 Offset: 0x21F8A0 VA: 0x10220CA0 Slot: 37
public virtual void addFriend(mGraphics a) {
  a.setClip(xScroll, yScroll, wScroll, hScroll);
  a.Translate(0, -cmy);
  int i = 0;
  while (true) {
    if (stringArray_mem.Length <= i) {
      paintScrollArrows(a);
      return;
    }
    int rowY = ITEM_HEIGHT * i + yScroll;
    if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy) {
      int color = 0xe7dfd2;
      if (i == selected) {
        color = 0xf9ff4a;
      }
      a.SetGray(color);
      a.FillRect(xScroll, rowY, wScroll - 1, ITEM_HEIGHT - 1);
      mFont.tahoma_7b_dark.DrawText(a, stringArray_mem[i], wScroll / 2 + xScroll, rowY + 6, mFont.CENTER);
    }
    i++;
  }
}

// RVA: 0x233570 Offset: 0x232170 VA: 0x10233570
public void doFireEnemy() {
    int[] lxg;
    int sel;
  currentListLength = stringArray_mem.Length;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
  if (cmyLim < 0) {
    cmyLim = 0;
  }
  lxg = intArray_lxg;
  sel = lxg[currentTabIndex];
  cmtoY = sel;
  cmy = sel;
  if (sel < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
}

// RVA: 0x218390 Offset: 0x216F90 VA: 0x10218390
public Panel() {
    vItemCombine = new MyVector();
    left = new Command(mResources.SELECT, 0);
    mainTabPos = 4;
    shopTabPos = 0x32;
    boxTabPos = 0x32;
    stringArrayArrayArray_lzw = new string[27][][];
    stringArrayArrayArray_lzw[2] = stringArrayArray_lzq;
    stringArrayArrayArray_lzw[3] = stringArrayArray_lzs;
    stringArrayArrayArray_lzw[4] = stringArrayArray_lzt;
    stringArrayArrayArray_lzw[7] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[8] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[9] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[10] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[11] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[12] = stringArrayArray_lzr;
    stringArrayArrayArray_lzw[13] = stringArrayArray_lzu;
    stringArrayArrayArray_lzw[14] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[15] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[16] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[17] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[18] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[19] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[20] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[21] = stringArrayArray_lzv;
    stringArrayArrayArray_lzw[22] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[23] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[24] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[25] = new string[][] { new string[] { string.Empty } };
    stringArrayArrayArray_lzw[26] = new string[][] { new string[] { string.Empty } };
    logChat = new MyVector();
    vPlayerMenu = new MyVector();
    vFriend = new MyVector();
    vMyGD = new MyVector();
    vFriendGD = new MyVector();
    vTop = new MyVector();
    vEnemy = new MyVector();
    vFlag = new MyVector();
    vPlayerMenu_id = new MyVector();
    channelsByName = new Dictionary<string, ChatChannelEntry>();
    typeShop = -1;
    intArray_mdq = new int[3];
    keyTouchLock = -1;
    keyToundGD = -1;
    keyTouchCombine = -1;
    keyTouchMapButton = -1;
    indexMouse = -1;
    keyTouchTab = -1;
    stringArrayArray_mee = new string[][] { mResources.stringArray_ljb, mResources.stringArray_lja };
    clanInfo = string.Empty;
    clanReport = string.Empty;
    stringArray_mem = new string[] { mResources.follow, mResources.defend, mResources.attack, mResources.gohome, mResources.fusion, mResources.fusionForever };
    intArray_mer = new int[] { 0xAA00, 0xE0F812, 0xD80000 };
    popupW = 0x8c;
    popupH = 0xa0;
    indexSize = 0x1c;
    indexRow = -1;
    columns = 6;
    combineSuccess = -1;
    isCompleteEffCombine = true;
    isDoneCombine = true;
    pX = GameCanvas.pxLast + cmxMap;
    pY = GameCanvas.pyLast + cmyMap;
    intArray_lyz = new int[stringArrayArrayArray_lzw.Length];
    for (int i = 0; i < intArray_lyz.Length; i++)
    {
        intArray_lyz[i] = -1;
    }
    cmdClose = new Command(string.Empty, this, 0x3eb, null);
    cmdClose.img = GameCanvas.LoadImage("/mainImage/myTexture2dbtX.png");
    cmdClose.cmdClosePanel = true;
    currItem = null;
}

// RVA: 0x22CB20 Offset: 0x22B720 VA: 0x1022CB20
public void doFireFriend() {
    int count;
    int[] lxg;
    int sel;
  count = vFlag.Size();
  currentListLength = count;
  cmyLim = ITEM_HEIGHT * count - hScroll;
  if (cmyLim < 0) {
    cmyLim = 0;
  }
  lxg = intArray_lxg;
  sel = lxg[currentTabIndex];
  cmtoY = sel;
  cmy = sel;
  if (sel < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  if (count - 1 < selected) {
    selected = count - 1;
  }
  cmtoX = 0;
  cmx = 0;
}

// RVA: 0x24E940 Offset: 0x24D540 VA: 0x1024E940
public static mFont CreateKr(int a, int b) {
  if (b != 0) {
    switch (a) {
    default:
      return mFont.tahoma_7b_white;
    case 1:
      break;
    case 3:
      return mFont.tahoma_7b_yellowSmall2;
    case 4:
      return mFont.tahoma_7b_blue;
    case 5:
      return mFont.tahoma_7b_yellow;
    case 6:
      return mFont.tahoma_7b_red;
    case 7:
      return mFont.tahoma_7b_dark;
    }
    return mFont.tahoma_7b_green;
  }
  switch (a) {
  default:
    return mFont.bigNumber_While;
  case 1:
    break;
  case 3:
    return mFont.bigNumber_orange;
  case 4:
    return mFont.bigNumber_blue;
  case 5:
    return mFont.bigNumber_yellow;
  case 6:
    return mFont.bigNumber_red;
  }
  return mFont.bigNumber_green;
}

// RVA: 0x22DD20 Offset: 0x22C920 VA: 0x1022DD20
public void doFireChangeFlag() {
    string[] arr;
    int[] lxg;
    int sel;
  arr = Panel.stringArray_lzl;
  currentListLength = arr.Length;
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
  if (cmyLim < 0) {
    cmyLim = 0;
  }
  lxg = intArray_lxg;
  sel = lxg[currentTabIndex];
  cmtoY = sel;
  cmy = sel;
  if (sel < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
}

// RVA: 0x233EF0 Offset: 0x232AF0 VA: 0x10233EF0
public void doFireLogMessage() {
  GameScr.hasNewNotice = false;
  ITEM_HEIGHT = 0x18;
  if (intArray_mai != null) {
    int[] num2Arr = intArray_mai;
    if (num2Arr[3] == 0) {
      num2Arr[3] = unchecked((int)0xffffffff);
    }
  }
  currentListLength = 2;
  Char ch = Char.GetChar();
  Clan clan = ch.clan;
  isMessage = clan != null;
  isViewMember = false;
  isSearchClan = clan == null;
  Char ch2 = Char.GetChar();
  if (ch2.clan != null) {
    currentListLength = ClanMessage.vMessage.Size() + 2;
  }
  refreshClanInfo();
  cSelected = unchecked((int)0xffffffff);
  if (chatTField == null) {
    ChatTextField var3 = new ChatTextField();
    chatTField = var3;
    TField tf = chatTField.tfChat;
    int h = GameCanvas.h;
    ChatTextField inst = ChatTextField.Instance();
    tf.y = (h - inst.tfChat.height) + -0x23;
    chatTField.updateKey();
    chatTField.parentScreen = GameCanvas.panel;
  }
  Char ch3 = Char.GetChar();
  if (ch3.clan == null) {
    clanReport = mResources.findingClan;
    Service svc = Service.GetInstance();
    svc.getImgByName(string.Empty);
  }
  int[] arr = intArray_mai;
  selected = arr[currentTabIndex];
  if (GameCanvas.isTouch != false) {
    selected = unchecked((int)0xffffffff);
  }
  return;
}

// RVA: 0x22CCE0 Offset: 0x22B8E0 VA: 0x1022CCE0
public void doFireClanOption() {
    int count;
    int[] lxg;
    int sel;
  type = 0xb;
  SetIndex(0);
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  count = vFriend.Size();
  currentListLength = count;
  cmyLim = ITEM_HEIGHT * count - hScroll;
  if (cmyLim < 0) {
    cmyLim = 0;
  }
  lxg = intArray_lxg;
  sel = lxg[currentTabIndex];
  cmtoY = sel;
  cmy = sel;
  if (sel < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  if (count - 1 < selected) {
    selected = count - 1;
  }
  cmtoX = 0;
  cmx = 0;
}

// RVA: 0x244620 Offset: 0x243220 VA: 0x10244620
public void showFakeStatMenu() {
    if (selected < -1)
    {
        return;
    }
    MyVector vec = new MyVector(string.Empty);
    object boxed = selected;
    Command cmd = new Command("Fake Chỉ Số", ((SkinModModule)(object)SkinModModule.instance), 7, boxed);
    vec.Add(cmd);
    Menu menu = GameCanvas.menu;
    menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
    return;
}

// RVA: 0x24E310 Offset: 0x24CF10 VA: 0x1024E310
public static mFont CreateKrAt(int a) {
    switch (a)
    {
    case 0:
        return mFont.tahoma_7b_dark;
    case 1:
        return mFont.tahoma_7b_green;
    case 2:
        return mFont.tahoma_7b_blue;
    case 3:
        return mFont.tahoma_7_red;
    case 4:
        return mFont.tahoma_7_green;
    case 5:
        return mFont.tahoma_7_blue;
    case 7:
        return mFont.tahoma_7b_red;
    case 8:
        return mFont.tahoma_7b_yellow;
    }
    return mFont.tahoma_7;
}

// RVA: 0x23DC90 Offset: 0x23C890 VA: 0x1023DC90
public void paintMapHeader(mGraphics a) {
    string[] num1;
    mFont num5f;
    int num5i;
    string var2;
    string var4;
    int var3;
  num5f = mFont.tahoma_7b_white;
  num1 = mResources.stringArray_lcq;
  uint planetIdx = (uint)TileMap.planetID;
  if (num1.Length <= planetIdx) {
    LAB_1023e0ae:
    ;
  }
  num5f.drawString(a, num1[(int)planetIdx], 0x3c, 4, mFont.LEFT);
  var2 = string.Empty;
  if (0x86 < TileMap.mapID) {
    if (TileMap.mapID < 0x8b) {
      var2 = " ";
      var4 = mResources.tang;
      var3 = TileMap.zoneID;
      var2 = string.Concat(var2, var4, var3.ToString());
    }
  }
  num5f = mFont.tahoma_7_yellow;
  var2 = string.Concat(TileMap.mapName, var2);
  num5f.drawString(a, var2, 0x3c, 0x10, mFont.LEFT);
  num5f = mFont.tahoma_7b_white;
  var2 = mResources.quest_place;
  var4 = ": ";
  var2 = string.Concat(var2, var4);
  num5f.drawString(a, var2, 0x3c, 0x1b, mFont.LEFT);
  num5i = GameScr.CountEntities();
  if (-1 < num5i) {
    num5i = GameScr.CountEntities();
    num1 = TileMap.stringArray_nqx;
    if (num5i <= num1.Length + -1) {
      num5f = mFont.tahoma_7_yellow;
      num1 = TileMap.stringArray_nqx;
      int cntIdx = GameScr.CountEntities();
      num5f.drawString(a, num1[cntIdx], 0x3c, 0x26, mFont.LEFT);
      return;
    }
  }
  num5f = mFont.tahoma_7_yellow;
  num5f.drawString(a, mResources.random, 0x3c, 0x26, mFont.LEFT);
  return;
}


// RVA: 0x234A60 Offset: 0x233660 VA: 0x10234A60
public void resetQuestScroll() {
  cmyQuest = 0;
  return;
}

// RVA: 0x24CF70 Offset: 0x24BB70 VA: 0x1024CF70
public void addLogMessage(mGraphics a) {
  a.setClip(xScroll, yScroll, wScroll, hScroll);
  a.Translate(0, -cmy);
  int i = 0;
  while (true) {
    if (stringArray_lzk.Length <= i) {
      paintScrollArrows(a);
      return;
    }
    int rowY = ITEM_HEIGHT * i + yScroll;
    if (rowY - cmy <= hScroll + yScroll && yScroll - ITEM_HEIGHT <= rowY - cmy) {
      int color = 0xe7dfd2;
      if (i == selected) {
        color = 0xf9ff4a;
      }
      a.SetGray(color);
      a.FillRect(xScroll, rowY, wScroll - 1, ITEM_HEIGHT - 1);
      mFont.tahoma_7b_dark.DrawText(a, stringArray_lzk[i], wScroll / 2 + xScroll, rowY + 6, mFont.CENTER);
    }
    i++;
  }
}

// RVA: 0x2323A0 Offset: 0x230FA0 VA: 0x102323A0
public void doFireClanIcon() {
  bool[] keys = GameCanvas.boolArray_hfs;
  uint idx1 = 2;
  if (Main.isPC) {
    idx1 = 0x15;
  }
  if (keys[idx1]) {
    cmyQuest = cmyQuest - 5;
  }
  bool[] keys2 = GameCanvas.boolArray_hfs;
  uint idx2 = 8;
  if (Main.isPC) {
    idx2 = 0x16;
  }
  if (keys2[idx2]) {
    cmyQuest = cmyQuest + 5;
  }
  if (cmyQuest < 0) {
    cmyQuest = 0;
  }
  int maxScroll = (indexRowMax + 5) * 0xc - hScroll;
  int clamped = 0;
  if (-1 < maxScroll) {
    clamped = maxScroll;
  }
  if (clamped < cmyQuest) {
    cmyQuest = clamped;
  }
  if (scroll != null) {
    if (!GameCanvas.isTouch) {
      scroll.cmy = cmyQuest;
    }
    scroll.GetRange();
  }
  int x = wScroll / 2 + xScroll - 0x23;
  int t = 0xf;
  if (300 < GameCanvas.h) {
    t = 0x14;
  }
  int y = yScroll - 0xf + (hScroll - t);
  int px = GameCanvas.px;
  int py = GameCanvas.py;
  keyTouchMapButton = -1;
  if (Panel.isPaintMap) {
    GameScr inst = GameScr.getNpcTask();
    if (!inst.isMapDocNhan() && x <= px && px <= x + 0x46 && y <= py && py <= y + 0x1e && (scroll == null || !scroll.pointerIsDowning)) {
      keyTouchMapButton = 1;
      if (GameCanvas.isPointerClick) {
        SoundMn settings = SoundMn.GetInstance();
        settings.AuraToolOption2();
        waitToPerform = 2;
        GameCanvas.resetBg();
      }
    }
  }
}

// RVA: 0x230EB0 Offset: 0x22FAB0 VA: 0x10230EB0
public void updatePanelKeys() {
    if (((AutoController)(object)AutoController.instance).autoUpgradeRunning)
    {
        if (GameCanvas.keyAsciiPress == 0x62)
        {
            ((AutoController)(object)AutoController.instance).autoUpgradeRunning = false;
            InfoMe cm = GameScr.ds_hvx;
            cm.HandleSystemMessage("Đã Dừng Auto!", 0);
        }
    }
    if (chatTField != null && chatTField.isShow)
    {
        return;
    }
    Panel gse = GameCanvas.panel;
    if (!((Panel)(object)gse).isDoneCombine)
    {
        return;
    }
    if (TopNotifyBanner.visible)
    {
        return;
    }
    if (tabIcon != null && tabIcon.isShow)
    {
        tabIcon.updateKey();
        return;
    }
    if (isClose)
    {
        return;
    }
    if (!isShow)
    {
        return;
    }
    if (cmdClose.isPointerPressInside())
    {
        cmdClose.setType();
        return;
    }
    if (GameCanvas.keyAsciiPress == 0x77)
    {
        GameCanvas.keyAsciiPress = 0;
        ((AutoController)(object)AutoController.instance).CaptureScreenshot();
    }
    if (PanelBagLayout.TryHandleToolbarClick(this)) return;
    if (type == 0 && currentTabIndex == 1)
    {
        if (Equals(GameCanvas.panel))
        {
            if (GameCanvas.isPointer(X - 0x12 + W, Y + 0x24, 0xf, 0xf))
            {
                if (GameCanvas.isPointerDown)
                {
                    if (GameCanvas.isPointerClick)
                    {
                        GameCanvas.resetBg();
                        MainGameScreen.showInfoPanel = !MainGameScreen.showInfoPanel;
                        StorageUtil.SaveValue("show_info_panel", MainGameScreen.showInfoPanel ? 1 : 0);
                        return;
                    }
                }
            }
        }
    }
    bool[] keys = GameCanvas.boolArray_hfq;
    if (keys[13])
    {
        if (type != 4)
        {
            closePanel();
            return;
        }
        doRada();
        cmtoX = 0;
        cmx = 0;
    }
    bool[] keys2 = GameCanvas.boolArray_hfq;
    bool fireCmd = false;
    if (!keys2[12])
    {
        bool[] keys3 = GameCanvas.boolArray_hfq;
        uint kidx = 5;
        if (Main.isPC)
        {
            kidx = 0x19;
        }
        if (keys3[kidx])
        {
            fireCmd = true;
        }
    }
    else
    {
        fireCmd = true;
    }
    if (fireCmd)
    {
        if (left.idAction < 1)
        {
            waitToPerform = 2;
        }
        else
        {
            perform(left.idAction, left.p);
        }
    }
    if (Equals(GameCanvas.panel))
    {
        if (GameCanvas.panel2 == null)
        {
            if (GameCanvas.isPointerClick)
            {
                if (!GameCanvas.isPointerHoldIn(X, Y, W, H) && !pointerIsDowning)
                {
                    closePanel();
                    return;
                }
            }
        }
    }
    if (!isClanOption)
    {
        updateKeyTabs();
    }
    switch (type)
    {
        case 0:
            if (currentTabIndex == 0)
            {
                doFireClanIcon();
                GameCanvas.clearKeyPressed();
                return;
            }
            if (currentTabIndex == 1)
            {
                panelUpdateHook();
            }
            if (currentTabIndex == 2)
            {
                moveCamera();
            }
            if (currentTabIndex == 3)
            {
                if (stringArrayArray_lzf.Length == 4)
                {
                    setTypeHook();
                }
                else
                {
                    moveCamera();
                    updateKeyInTabBar();
                }
            }
            if (currentTabIndex == 4)
            {
                setTypeHook();
            }
            break;
        case 1:
        case 0x11:
        case 0x19:
            if (((currentTabIndex < stringArrayArray_lza.Length - (GameCanvas.panel2 == null ? 1 : 0)) && type != 0x11) || typeShop != 0)
            {
                moveCamera();
            }
            else
            {
                panelUpdateHook();
            }
            break;
        case 2:
        case 7:
            panelUpdateHook();
            break;
        case 3:
        case 8:
        case 9:
        case 10:
        case 0xb:
        case 0xe:
        case 0xf:
        case 0x10:
        case 0x12:
        case 0x17:
        case 0x18:
            moveCamera();
            break;
        case 4:
            updateKeyMap();
            GameCanvas.clearKeyPressed();
            return;
        case 0xc:
            bool press25 = false;
            if (currentTabIndex == 0)
            {
                moveCamera();
                keyTouchCombine = -1;
                if (selected == vItemCombine.Size())
                {
                    if (GameCanvas.isPointerDown)
                    {
                        GameCanvas.isPointerDown = false;
                        keyTouchCombine = 1;
                    }
                }
            }
            press25 = currentTabIndex == 1;
            if (press25)
            {
                moveCamera();
            }
            break;
        case 0xd:
            if (currentTabIndex == 0)
            {
                if (Equals(GameCanvas.panel))
                {
                    panelUpdateHook();
                }
                if (Equals(GameCanvas.panel2))
                {
                    moveCamera();
                }
            }
            if (currentTabIndex != 1)
            {
                if (currentTabIndex == 2)
                {
                    moveCamera();
                }
            }
            else
            {
                moveCamera();
            }
            break;
        case 0x13:
        case 0x14:
            setTypeHook();
            break;
        case 0x15:
            if (currentTabIndex == 0)
            {
                moveCamera();
            }
            if (currentTabIndex == 1)
            {
                moveCamera();
            }
            if (currentTabIndex == 2)
            {
                moveCamera();
            }
            break;
    }
    GameCanvas.updateBG();
    uint i = 0;
    while (true)
    {
        bool[] karr = GameCanvas.boolArray_hfq;
        if (karr.Length <= (int)i)
        {
            return;
        }
        bool[] karr2 = GameCanvas.boolArray_hfq;
        karr2[i] = false;
        i = i + 1;
    }
}

// RVA: 0x22BB00 Offset: 0x22A700 VA: 0x1022BB00
public int GetScrollValue() {
    uint j = 0;
    while (true)
    {
        int[] row = Panel.intArrayArray_mat[TileMap.planetID];
        if (row.Length <= (int)j)
        {
            return -1;
        }
        int target = TileMap.mapID;
        int[] row2 = Panel.intArrayArray_mat[TileMap.planetID];
        if (target == row2[j])
        {
            break;
        }
        j = j + 1;
    }
    int[] row3 = Panel.intArrayArray_mav[TileMap.planetID];
    return row3[j];
}

// RVA: 0x243B00 Offset: 0x242700 VA: 0x10243B00
public void updateCombineEff() {
    if (chatTField != null && chatTField.isShow)
    {
        chatTField.initChatTextField();
        return;
    }
    if (isKiguiXu)
    {
        delayKigui = delayKigui + 1;
        if (delayKigui != 10)
        {
            return;
        }
        delayKigui = 0;
        isKiguiXu = false;
        chatTField.tfChat.SetText(string.Empty);
        chatTField.strChat = mResources.kiguiXuchat + " ";
        chatTField.tfChat.hintText = mResources.input_money;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        TField tf = chatTField.tfChat;
        tf.keyPressedAny(TField.TYPE_NUMERIC);
        chatTField.tfChat.maxLength = 10;
        if (Main.isPC)
        {
            return;
        }
        chatTField.startChat2(this, string.Empty);
        return;
    }
    if (isKiguiLuong)
    {
        delayKigui = delayKigui + 1;
        if (delayKigui != 10)
        {
            return;
        }
        delayKigui = 0;
        isKiguiLuong = false;
        chatTField.tfChat.SetText(string.Empty);
        chatTField.strChat = mResources.kiguiLuongchat + "  ";
        chatTField.tfChat.hintText = mResources.input_money;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        TField tf = chatTField.tfChat;
        tf.keyPressedAny(TField.TYPE_NUMERIC);
        chatTField.tfChat.maxLength = 10;
        if (Main.isPC)
        {
            return;
        }
        chatTField.startChat2(this, string.Empty);
        return;
    }
    if (scroll != null)
    {
        scroll.Update();
    }
    if (tabIcon != null && tabIcon.isShow)
    {
        tabIcon.update();
        return;
    }
    updateKeyClanIcon();
    if (waitToPerform >= 1)
    {
        waitToPerform = waitToPerform - 1;
        if (waitToPerform == 0)
        {
            intArray_mai[currentTabIndex] = selected;
            switch (type)
            {
                case 0:
                    updateKeyClansOption();
                    break;
                case 1:
                case 0x11:
                    doFirePet();
                    break;
                case 2:
                    openItemContextMenu();
                    break;
                case 3:
                    setTypeSpeacialSkill();
                    break;
                case 4:
                    if (Panel.imgMap != null)
                    {
                        Image.Release(Panel.imgMap);
                        Panel.imgMap = null;
                    }
                    TileMap.lastPlanetId = -1;
                    TileMap.ensureLoaded();
                    SmallImage.loadBigRMS();
                    doRada();
                    cmtoX = 0;
                    cmx = 0;
                    break;
                case 7:
                    if (object.Equals(this, GameCanvas.panel2))
                    {
                        Panel gs = GameCanvas.panel;
                        if (((Panel)(object)gs).type == 2)
                        {
                            openItemContextMenu();
                            return;
                        }
                    }
                    panelActionHook();
                    break;
                case 8:
                    putQuantily();
                    break;
                case 9:
                    if (selected > -1)
                    {
                        Char ch = Char.GetChar();
                        if (ch != null && ch.arrArchive != null && selected < ch.arrArchive.Length)
                        {
                            Archivement rec = ch.arrArchive[selected];
                            if (rec != null && rec.isFinish && !rec.isRecieve)
                            {
                                bool send = true;
                                if (GameCanvas.isTouch)
                                {
                                    if (GameCanvas.px <= wScroll + xScroll - 0x28)
                                    {
                                        send = false;
                                    }
                                }
                                if (send)
                                {
                                    Service svc = Service.GetInstance();
                                    svc.getGem(selected);
                                }
                            }
                        }
                    }
                    break;
                case 10:
                    if (selected != -1)
                    {
                        isSelectPlayerMenu = true;
                        closePanel();
                    }
                    break;
                case 0xb:
                    updateKeyQuest();
                    break;
                case 0xc:
                    setTabClans();
                    break;
                case 0xd:
                    updateKeyTool();
                    break;
                case 0xe:
                    doFireAccount();
                    break;
                case 0xf:
                    setTypeGameSubInfo();
                    break;
                case 0x10:
                    setTabPetInventory();
                    break;
                case 0x12:
                    showInfoItemMenu();
                    break;
                case 0x13:
                    paintPetSkill();
                    break;
                case 0x14:
                    doFireMainMenu();
                    break;
                case 0x15:
                    doFirePlayerMenu();
                    break;
                case 0x17:
                    if (selected >= 0 && ll_miw != null && selected < ll_miw.Size())
                    {
                        infoSelect = selected;
                        Command cmd = (Command)ll_miw.Get(selected);
                        if (cmd != null)
                        {
                            cmd.setType();
                            string caption = cmd.caption;
                            if (caption != null && caption.Contains("[Status"))
                            {
                                chagenSlogan();
                            }
                        }
                    }
                    break;
                case 0x19:
                    if (selected > -2)
                    {
                        MyVector vec = new MyVector(string.Empty);
                        Command cmd = new Command("Fake Chỉ Số", ((SkinModModule)(object)SkinModModule.instance), 7, (object)selected);
                        vec.Add(cmd);
                        Menu menu = GameCanvas.menu;
                        menu.startAt(vec, X, ((selected + 1) * ITEM_HEIGHT - cmy) + yScroll);
                    }
                    break;
            }
        }
    }
    int i = 0;
    while (true)
    {
        MyVector ivec = ClanMessage.vMessage;
        if (ivec.Size() <= i)
        {
            updateCombineAnim();
            return;
        }
        MyVector ivec2 = ClanMessage.vMessage;
        ClanMessage line = (ClanMessage)ivec2.Get(i);
        line.Update();
        i = i + 1;
    }
}

// RVA: 0x23D190 Offset: 0x23BD90 VA: 0x1023D190
public void paintCombineEff(mGraphics a) {
    mFont font = mFont.tahoma_7_yellow;
    font.drawStringBorder(a, mResources.select_item, 0x3c, 4, mFont.LEFT, mFont.tahoma_7_grey);
    mFont font2 = mFont.tahoma_7_yellow;
    font2.drawStringBorder(a, mResources.lock_trade, 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7_grey);
    mFont font3 = mFont.tahoma_7_yellow;
    font3.drawStringBorder(a, mResources.wait_opp_lock_trade, 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
    mFont font4 = mFont.tahoma_7_yellow;
    font4.drawStringBorder(a, mResources.press_done, 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
    return;
}

// RVA: 0x21EEA0 Offset: 0x21DAA0 VA: 0x1021EEA0 Slot: 38
public virtual void paintCombineNPC(mGraphics a) {
    mFont font = mFont.tahoma_7b_white;
    Char mc = Char.GetMainChar();
    string hpText = "HP: " + mc.cHP.ToString() + "/" + Char.GetMainChar().cMaxHP.ToString();
    font.drawStringBorder(a, hpText, X + 0x3c, 4, mFont.LEFT, mFont.tahoma_7b_dark);
    mFont font2 = mFont.tahoma_7b_white;
    Char mc2 = Char.GetMainChar();
    string mpText = "MP: " + mc2.cMP.ToString() + "/" + Char.GetMainChar().cMaxMP.ToString();
    font2.drawStringBorder(a, mpText, X + 0x3c, 0x10, mFont.LEFT, mFont.tahoma_7b_dark);
    mFont font3 = mFont.tahoma_7_yellow;
    string[] parts = new string[7];
    parts[0] = mResources.critical;
    parts[1] = ": ";
    Char mc3 = Char.GetMainChar();
    parts[2] = mc3.critRate.ToString();
    parts[3] = ", ";
    parts[4] = mResources.armor;
    parts[5] = ": ";
    Char mc4 = Char.GetMainChar();
    parts[6] = mc4.armor.ToString();
    string text = string.Concat(parts);
    font3.drawStringBorder(a, text, X + 0x3c, 0x1b, mFont.LEFT, mFont.tahoma_7_grey);
    mFont font4 = mFont.tahoma_7_yellow;
    string prefix = mResources.status;
    string[] arr = stringArray_mem;
    Char mc5 = Char.GetMainChar();
    string text2 = prefix + ": " + arr[mc5.petStatus];
    font4.drawStringBorder(a, text2, X + 0x3c, 0x26, mFont.LEFT, mFont.tahoma_7_grey);
    return;
}

// RVA: 0x22CE00 Offset: 0x22BA00 VA: 0x1022CE00
public void setTypeOption() {
  type = 0x10;
  SetIndex(0);
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  int num1 = vEnemy.Size();
  currentListLength = num1;
  int num2 = ITEM_HEIGHT * num1 - hScroll;
  cmyLim = num2;
  if (num2 < 0) {
    cmyLim = 0;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  if (num1 + -1 < selected) {
    selected = num1 + -1;
  }
  cmtoX = 0;
  cmx = 0;
  return;
}

// RVA: 0x2400E0 Offset: 0x23ECE0 VA: 0x102400E0
public void paintOption(mGraphics a) {
  if (stringArray_meu == null) {
    return;
  }
  for (int i = 0; i < stringArray_meu.Length; i++) {
    mFont.tahoma_7_white.DrawText(a, stringArray_meu[i], X + 0x2d + (W - 0x32) / 2, i * 0xe + 5, mFont.CENTER);
  }
}

// RVA: 0x22C8B0 Offset: 0x22B4B0 VA: 0x1022C8B0
public void prependChatLine(ChatLine a) {
    logChat.setElementAt(a, 0);
    if (logChat.Size() > 100) {
        logChat.RemoveAt(logChat.Size() - 1);
    }
}


// RVA: 0x245ED0 Offset: 0x244AD0 VA: 0x10245ED0
public void doFireOption() {
    closePanel();
    MyVector list = RadarScr.list;
    if (list == null || list.Size() == 0)
    {
        Service svc = Service.GetInstance();
        svc.requestItemPlayer(0, -1);
    }
    RadarScr radar = RadarScr.GetInstance();
    radar.UpdateAlt();
}

// RVA: 0x22CA00 Offset: 0x22B600 VA: 0x1022CA00
public void setTypeAccount() {
  type = 0x12;
  SetIndex(0);
  ITEM_HEIGHT = 0x18;
  selected = -(GameCanvas.isTouch != false ? 1 : 0);
  int num1 = vFlag.Size();
  currentListLength = num1;
  int num2 = ITEM_HEIGHT * num1 - hScroll;
  cmyLim = num2;
  if (num2 < 0) {
    cmyLim = 0;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  if (num1 + -1 < selected) {
    selected = num1 + -1;
  }
  cmtoX = 0;
  cmx = 0;
  return;
}

// RVA: 0x2318F0 Offset: 0x2304F0 VA: 0x102318F0
public void resetCamera() { moveCamera(); }

// RVA: 0x2401C0 Offset: 0x23EDC0 VA: 0x102401C0
public void paintWorldMap(mGraphics a) {
    a.setClip(xScroll, yScroll, wScroll, hScroll);
    a.Translate(-cmxMap, -cmyMap);
    a.DrawImageSimple(Panel.imgMap, xScroll, yScroll, 0);
    Char ch = Char.GetChar();
    uint fst = (uint)ch.headPartId;
    BodyPartSet pair = GameScr.parts[fst];
    PartImage[] entries = pair.entries_mjb;
    int[][][] t3 = Char.intArrayArrayArray_fqp;
    int[][] t2 = t3[0];
    int[] t1 = t2[0];
    PartImage tile = entries[t1[0]];
    short sid = tile.id;
    SmallImage.PaintPart(a, sid, xMap, yMap + 5, 0, 3);
    int anchor = mFont.CENTER;
    if (xMap < 0x29)
    {
        anchor = mFont.LEFT;
    }
    if (0xdb < xMap)
    {
        anchor = mFont.RIGHT;
    }
    mFont font = mFont.tahoma_7b_yellow;
    font.drawStringBorder(a, TileMap.mapName, xMap, yMap - 0xc, anchor, mFont.tahoma_7_red);
    int selIdx = -1;
    int cnt = GameScr.CountEntities();
    if (cnt != -1)
    {
        uint j = 0;
        while (true)
        {
            int[] mrow = Panel.intArrayArray_mat[TileMap.planetID];
            if (mrow.Length <= (int)j)
            {
                break;
            }
            int[] mrow2 = Panel.intArrayArray_mat[TileMap.planetID];
            int elem = mrow2[j];
            int c2 = GameScr.CountEntities();
            selIdx = (int)j;
            if (elem == c2)
            {
                break;
            }
            selIdx = 4;
            j = j + 1;
        }
        if (GameCanvas.gameTick % 4 > 0)
        {
            Image img = ItemMap.imageFlare;
            int[] rowA = Panel.intArrayArray_mau[TileMap.planetID];
            int[] vrowB = Panel.intArrayArray_mav[TileMap.planetID];
            a.DrawImageSimple(img, xScroll + rowA[selIdx], vrowB[selIdx] + yScroll, 3);
        }
    }
    if (!GameCanvas.isTouch)
    {
        a.DrawImageSimple(Panel.imgBantay, xMove, yMove, GraphicsAnchors.anchorTopRight);
        bool drewText = false;
        string hitText = null;
        int hitX = 0;
        int hitY = 0;
        int hitAnchor = 0;
        uint j2 = 0;
        bool exhausted1 = false;
        while (true)
        {
            int[] rowA = Panel.intArrayArray_mau[TileMap.planetID];
            if (rowA.Length <= (int)j2)
            {
                exhausted1 = true;
                break;
            }
            int[] rowA2 = Panel.intArrayArray_mau[TileMap.planetID];
            int x = rowA2[j2] + xScroll;
            int[] vrowB2 = Panel.intArrayArray_mav[TileMap.planetID];
            int y = vrowB2[j2] + yScroll;
            if (Res.RangesOverlap(x - 0xf, y - 0xf, 0x1e, 0x1e, xMove, yMove))
            {
                hitX = x;
                hitY = y;
                break;
            }
            j2 = j2 + 1;
        }
        if (!exhausted1)
        {
            int anchor2 = mFont.CENTER;
            if (hitX < 0x15)
            {
                anchor2 = mFont.LEFT;
            }
            else if (0xdb < hitX)
            {
                anchor2 = mFont.RIGHT;
            }
            string[] texts = TileMap.stringArray_nqx;
            int[] mrow = Panel.intArrayArray_mat[TileMap.planetID];
            hitText = texts[mrow[j2]];
            hitAnchor = anchor2;
            drewText = true;
        }
        else if (!trans)
        {
            uint j3 = 0;
            bool exhausted2 = false;
            while (true)
            {
                int[] rowA = Panel.intArrayArray_mau[TileMap.planetID];
                if (rowA.Length <= (int)j3)
                {
                    exhausted2 = true;
                    break;
                }
                int[] rowA2 = Panel.intArrayArray_mau[TileMap.planetID];
                int x = rowA2[j3] + xScroll;
                int[] vrowB2 = Panel.intArrayArray_mav[TileMap.planetID];
                int y = vrowB2[j3] + yScroll;
                if (Res.RangesOverlap(x - 0xf, y - 0xf, 0x1e, 0x1e, pX, pY))
                {
                    hitX = x;
                    hitY = y;
                    j2 = j3;
                    break;
                }
                j3 = j3 + 1;
            }
            if (!exhausted2)
            {
                int anchor2 = mFont.CENTER;
                if (hitX < 0x1f)
                {
                    anchor2 = mFont.LEFT;
                }
                else if (0xdb < hitX)
                {
                    anchor2 = mFont.RIGHT;
                }
                a.DrawImageSimple(Panel.imgBantay, hitX, hitY, GraphicsAnchors.anchorTopRight);
                string[] texts = TileMap.stringArray_nqx;
                int[] mrow = Panel.intArrayArray_mat[TileMap.planetID];
                hitText = texts[mrow[j2]];
                hitAnchor = anchor2;
                drewText = true;
            }
        }
        if (drewText)
        {
            mFont font2 = mFont.tahoma_7b_yellow;
            font2.drawStringBorder(a, hitText, hitX, hitY - 0xc, hitAnchor, mFont.tahoma_7_red);
        }
    }
    int clipH = a.getClipY();
    int transX = a.GetTranslateX();
    a.Translate(-clipH, -transX);
    if (selIdx == -1)
    {
        return;
    }
    int[][] mau = Panel.intArrayArray_mau;
    int[] row = mau[TileMap.planetID];
    if (row[selIdx] + xScroll < cmxMap)
    {
        a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 5, xScroll + 5, hScroll / 2 + yScroll - 4, 0);
    }
    int[][] mau2 = Panel.intArrayArray_mau;
    int[] row2 = mau2[TileMap.planetID];
    if (wScroll + cmxMap < row2[selIdx] + xScroll)
    {
        a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 6, wScroll - 5 + xScroll, hScroll / 2 + yScroll - 4, GraphicsAnchors.anchorTopRight);
    }
    int[][] mav = Panel.intArrayArray_mav;
    int[] rowB = mav[TileMap.planetID];
    if (rowB[selIdx] < cmyMap)
    {
        a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 1, wScroll / 2 + xScroll, yScroll + 5, GraphicsAnchors.anchorTopCenter);
    }
    int[][] mav2 = Panel.intArrayArray_mav;
    int[] rowB2 = mav2[TileMap.planetID];
    if (rowB2[selIdx] <= hScroll + cmyMap)
    {
        return;
    }
    a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, wScroll / 2 + xScroll, yScroll - 5 + hScroll, GraphicsAnchors.anchorBottomCenter);
    return;
}

// RVA: 0x24DBC0 Offset: 0x24C7C0 VA: 0x1024DBC0
public bool IsBusy() {
  return type == 1;
}

// RVA: 0x2451C0 Offset: 0x243DC0 VA: 0x102451C0 Slot: 39
public virtual void doFireAccount() {
    if (selected != -1)
    {
        isChangeZone = true;
        GameCanvas.panel.closePanel();
    }
}

// RVA: 0x22D050 Offset: 0x22BC50 VA: 0x1022D050
public void updateKeyOption() {
    int num1;
    int num2; int[] intArr;
  num1 = vTop.Size();
  currentListLength = num1;
  num2 = ITEM_HEIGHT * num1 - hScroll;
  cmyLim = num2;
  if (num2 < 0) {
    cmyLim = 0;
  }
  intArr = intArray_lxg;
  if (currentTabIndex < intArr.Length) {
    num2 = intArr[currentTabIndex];
    cmtoY = num2;
    cmy = num2;
    if (num2 < 0) {
      cmtoY = 0;
      cmy = 0;
    }
    if (cmyLim < cmy) {
      cmtoY = cmyLim;
      cmy = cmyLim;
    }
    if (num1 + -1 < selected) {
      selected = num1 + -1;
    }
    cmtoX = 0;
    cmx = 0;
    return;
  }
}

// RVA: 0x229FC0 Offset: 0x228BC0 VA: 0x10229FC0 Slot: 40
public virtual void setTypeSpeacialSkill() {
    if (selected != -1)
    {
        isChangeZone = true;
        ((Panel)(object)GameCanvas.panel).closePanel();
        return;
    }
}

// RVA: 0x21DAF0 Offset: 0x21C6F0 VA: 0x1021DAF0 Slot: 41
public virtual void HandleClan(Clan a) {
    try
    {
    string var1;
    string var3;
    string[] lines;
    int var4;
    mFont num2f;
  var1 = "|0|";
    var1 = string.Concat(var1, a.name);
    num2f = mFont.tahoma_7_green;
      lines = num2f.WrapText(a.slogan, wScroll + -0x3c);
      var4 = 0;
        for (; (int)var4 < lines.Length; var4 = var4 + 1) {
          var3 = "\n|2|";
          if (lines.Length <= var4) {
          }
          var1 = string.Concat(var1, var3, lines[var4]);
        }
        var3 = "\n--";
        var1 = string.Concat(var1, var3);
        var1 = string.Concat(var1, "\n|7|", mResources.clan_leader, ": ", a.text_gcv);
        var1 = string.Concat(var1, "\n|1|", mResources.power_point, ": ", a.powerPoint);
        var1 = string.Concat(var1, "\n|4|", mResources.member, ": ", a.currMember.ToString(), "/", a.maxMember.ToString());
        var1 = string.Concat(var1, "\n|4|", mResources.level, ": ", a.level.ToString());
        var1 = string.Concat(var1, "\n|4|", mResources.clan_birthday, ": ", NinjaUtil.getDate(a.date));
        cp = new ChatPopup();
        SetNamedEntity(cp, var1);
        int imgId = a.imgID;
        ItemImageTemplate tpl = ItemImageTemplate.GetById((short)imgId);
        idIcon = tpl.shortArray_gda[0];
        currItem = null;
        return;
    }
    catch (Exception ex)
    {
        mSystem.println("Throw  exception " + ex.StackTrace);
    }
}


// RVA: 0x21ED10 Offset: 0x21D910 VA: 0x1021ED10 Slot: 42
public virtual void addClanMemberDetail(ChatLine a) {
  string s = string.Concat("|0|1|", a.sender.currStrLevel);
  s = string.Concat(s, "\n");
  s = string.Concat(s, "\n--");
  string[] parts = Res.SplitString(a.text, "|", 0);
  s = string.Concat(s, "\n|5|", parts[2]);
  ChatPopup popup = new ChatPopup();
  cp = popup;
  SetNamedEntity(cp, s);
  charInfo = a.sender;
  currItem = null;
}

// RVA: 0x22D1B0 Offset: 0x22BDB0 VA: 0x1022D1B0
public void setTabSpeacialSkill() {
  int num1 = vEnemy.Size();
  currentListLength = num1;
  int num2 = ITEM_HEIGHT * num1 - hScroll;
  cmyLim = num2;
  if (num2 < 0) {
    cmyLim = 0;
  }
  int[] arr = intArray_lxg;
  int elem = arr[currentTabIndex];
  cmtoY = elem;
  cmy = elem;
  if (elem < 0) {
    cmtoY = 0;
    cmy = 0;
  }
  if (cmyLim < cmy) {
    cmtoY = cmyLim;
    cmy = cmyLim;
  }
  if (num1 + -1 < selected) {
    selected = num1 + -1;
  }
  cmtoX = 0;
  cmx = 0;
  return;
}

// RVA: 0x23D2E0 Offset: 0x23BEE0 VA: 0x1023D2E0
public void paintMyCharInfo(mGraphics a) {
  Char var1;
  var1 = Char.GetChar();
  paintCharInfo(a, var1);
  return;
}

// RVA: 0x22BED0 Offset: 0x22AAD0 VA: 0x1022BED0
public int GetMaxScroll() {
    Char ch = Char.GetChar();
    if (ch == null || ch.taskMaint == null || Panel.intArrayArray_mat == null || Panel.intArrayArray_mav == null || GameScr.intArray_htx == null)
    {
        return -1;
    }
    if (TileMap.planetID < 0 || TileMap.planetID >= Panel.intArrayArray_mat.Length || TileMap.planetID >= Panel.intArrayArray_mav.Length)
    {
        return -1;
    }
    if (ch.taskMaint.type < 0 || ch.taskMaint.type >= GameScr.intArray_htx.Length)
    {
        return -1;
    }
    int[] sub = Panel.intArrayArray_mat[TileMap.planetID];
    int[] result = Panel.intArrayArray_mav[TileMap.planetID];
    if (sub == null || result == null)
    {
        return -1;
    }
    int val = GameScr.intArray_htx[ch.taskMaint.type];
    uint i = 0;
    while (true)
    {
        if (sub.Length <= (int)i)
        {
            return -1;
        }
        if (val == sub[i])
        {
            break;
        }
        i = i + 1;
    }
    return (int)i < result.Length ? result[i] : -1;
}
}


