// GameCanvas — MOD X - H TEAM (ModX_Game).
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


public class GameScr : mScreen, ITextListener // TypeDefIndex
{
// Fields
public static bool hideBattleBar = false; // 0x0
public static MyVector entities = new MyVector(string.Empty); // 0x4
public static bool dataUnloaded = false; // 0x8
public static GameScr instance; // 0xC
public static int screenWidth; // 0x10
public static int screenHeight; // 0x14
public static int halfScreenWidth; // 0x18
public static int viewTileCols; // 0x1C
public static int viewTileRows; // 0x20
public static int heightThreeQuarters; // 0x24
public static int widthThird; // 0x28
public static int heightThird; // 0x2C
public static int heightTwoThirds; // 0x30
public static int heightMinusMargin; // 0x34
public static int halfScreenHeight; // 0x38
public static int chatRowHeight; // 0x3C
public static int chatTopPad; // 0x40
public static int widthThreeQuarters; // 0x44
public static int widthSixth; // 0x48
public static int heightSixth; // 0x4C
public static int camX; // 0x50
public static int camY; // 0x54
public static int camXFrac; // 0x58
public static int camYFrac; // 0x5C
public static int camXSpeed; // 0x60
public static int camYSpeed; // 0x64
public static int camDestX; // 0x68
public static int camDestY; // 0x6C
public static int camMaxX; // 0x70
public static int camMaxY; // 0x74
public static int camTileX; // 0x78
public static int camTileY; // 0x7C
public static int camTileEndX; // 0x80
public static int camTileEndY; // 0x84
public Command bq_hpb; // 0x18
public Command bq_hph; // 0x1C
public static int staticUnusedInt; // 0x88
public static int potionCount; // 0x8C
public static SkillPaint[] sks; // 0x90
public static FrameData[] arrs; // 0x94
public static TileSetData[] darts; // 0x98
public static BodyPartSet[] parts; // 0x9C
public static EffectCharPaint[] efs; // 0xA0
public static MyVector ll_hpv = new MyVector(); // 0xA4
public static MyVector ll_hpw = new MyVector(); // 0xA8
public static MyVector ll_hpx = new MyVector(); // 0xAC
public static MyVector ll_hpy = new MyVector(); // 0xB0
public static MyVector ll_hpz = new MyVector(); // 0xB4
public static MyVector ll_hqa = new MyVector(); // 0xB8
public static MyVector ll_hqb = new MyVector(); // 0xBC
public static MyVector ll_hqc = new MyVector(); // 0xC0
public static MyVector ll_hqd = new MyVector(); // 0xC4
public static MyVector ll_hqe = new MyVector(); // 0xC8
public static MyVector ll_hqf = new MyVector(); // 0xCC
public static NClass[] nClasss; // 0xD0
public static Dictionary<int, SkillTemplate> templateById = new Dictionary<int, SkillTemplate>(); // 0xD4
public static int listPageSize = 28; // 0xD8
public static int dialogOffset = 0; // 0xDC
public static int itemInfoZoneId = 0; // 0xE0
public static int chatVipIndex = -1; // 0xE4
public static int chatScrollIndex; // 0xE8
public static int activePartId = 0; // 0xEC
public ItemOptionTemplate[] iOptionTemplates; // 0x20
public SkillOptionTemplate[] sOptionTemplates; // 0x24
public static Scroll mo_hqr = new Scroll(); // 0xF0
public static Scroll mo_hqs = new Scroll(); // 0xF4
public static MyVector ll_hqt = new MyVector(); // 0xF8
public static bool reservedFlagA = false; // 0xFC
public static bool reservedFlagB = true; // 0xFD
public static string titleInputText = string.Empty; // 0x100
public static int altUpdateState; // 0x104
public static bool chatVipEnabled = false; // 0x108
public static bool featureFlag02 = false; // 0x109
public static bool featureFlag03 = false; // 0x10A
public static bool featureFlag04 = false; // 0x10B
public static bool featureFlag05 = false; // 0x10C
public static bool featureFlag06 = false; // 0x10D
public static bool featureFlag07 = false; // 0x10E
public static bool showSkillShortcuts = false; // 0x10F
public static bool featureFlag09 = false; // 0x110
public static bool featureFlag10 = false; // 0x111
public static bool featureFlag11 = false; // 0x112
public static bool featureFlag12 = false; // 0x113
public static bool featureFlag13 = false; // 0x114
public static bool featureFlag14 = false; // 0x115
public static bool featureFlag15 = false; // 0x116
public static bool featureFlag16 = false; // 0x117
public static bool featureFlag17 = false; // 0x118
public static bool featureFlag18 = false; // 0x119
public static bool featureFlag19 = false; // 0x11A
public static bool featureFlag20 = false; // 0x11B
public static bool featureFlag21 = false; // 0x11C
public static bool featureFlag22 = false; // 0x11D
public static bool featureFlag23 = false; // 0x11E
public static bool featureFlag24 = false; // 0x11F
public static bool featureFlag25 = false; // 0x120
public static bool featureFlag26 = false; // 0x121
public static bool featureFlag27 = false; // 0x122
public static bool featureFlag28 = false; // 0x123
public static bool featureFlag29 = false; // 0x124
public static bool featureFlag30 = false; // 0x125
public static bool featureFlag31 = false; // 0x126
public static bool featureFlag32 = false; // 0x127
public static bool featureFlag33 = false; // 0x128
public static bool featureFlag34 = false; // 0x129
public static bool featureFlag35 = false; // 0x12A
public static bool featureFlag36 = false; // 0x12B
public static bool featureFlag37 = false; // 0x12C
public static bool featureFlag38 = false; // 0x12D
public static bool featureFlag39 = false; // 0x12E
public static bool autoCrackBallOn = false; // 0x12F
public static bool featureFlag41 = false; // 0x130
public static bool featureFlag42 = false; // 0x131
public static Char mainChar; // 0x134
public static long[] longArray_hss; // 0x138
public int npcTalkCooldown; // 0x28
public int baseTick; // 0x2C
public int[] intArray_htf; // 0x30
public int[] intArray_htg; // 0x34
public int[] intArray_hth; // 0x38
public int[] intArray_hti; // 0x3C
public int[] intArray_htj; // 0x40
public int[] intArray_htk; // 0x44
public string[] stringArray_htl; // 0x48
public string[] stringArray_htm; // 0x4C
public int clickStateA; // 0x50
public int clickStateB; // 0x54
public int selectedItemId; // 0x58
public int backupItemId; // 0x5C
public int backupZoneId; // 0x60
public bool clickBlocked; // 0x64
public static int[] intArray_htw; // 0x13C
public static int[] intArray_htx; // 0x140
public static Image dl_hty; // 0x144
public static Image dl_htz; // 0x148
public static Image dl_hua; // 0x14C
public static Image dl_hub; // 0x150
public static Image dl_huc; // 0x154
public static Image dl_hud; // 0x158
public static Image dl_huf; // 0x15C
public MyVector ll_hug; // 0x68
public static sbyte vcData; // 0x160
public static sbyte vcMap; // 0x161
public static sbyte vcSkill; // 0x162
public static sbyte vcItem; // 0x163
public static sbyte vsData; // 0x164
public static sbyte vsMap; // 0x165
public static sbyte vsSkill; // 0x166
public static sbyte vsItem; // 0x167
public static Image dl_hur; // 0x168
public static Image dl_hus; // 0x16C
public static Image dl_hut; // 0x170
public static Image dl_huu; // 0x174
public static Image dl_huv; // 0x178
public static Image dl_huw; // 0x17C
public static Image dl_hux; // 0x180
public static Image dl_huz; // 0x184
public static Image dl_hva; // 0x188
public static Image dl_hvd; // 0x18C
public static Image dl_hve; // 0x190
public static Image dl_hvf; // 0x194
public static Image dl_hvg; // 0x198
public static Image dl_hvl; // 0x19C
public static Image dl_hvm; // 0x1A0
public static Image dl_hvn; // 0x1A4
public static Image dl_hvo; // 0x1A8
public static Image dl_hvp; // 0x1AC
public static Image dl_hvq; // 0x1B0
public string textsTitle; // 0x6C
public string tradeName; // 0x70
public int tradeUnusedA; // 0x74
public int tradeUnusedB; // 0x78
public static sbyte vcTask = 0; // 0x1B4
public static sbyte typeViewInfo = 0; // 0x1B5
public static InfoMe ds_hvx = new InfoMe(); // 0x1B8
public static InfoMe ds_hvy = new InfoMe(); // 0x1BC
public static Image dl_hvz; // 0x1C0
public static Image dl_hwa; // 0x1C4
public static Image dl_hwb; // 0x1C8
public static Image dl_hwc; // 0x1CC
public static Image dl_hwd; // 0x1D0
public static Image dl_hwe; // 0x1D4
public static Image dl_hwf; // 0x1D8
public static Image dl_hwg; // 0x1DC
public static Image dl_hwh; // 0x1E0
public static Image dl_hwi; // 0x1E4
public Mob ku_hwj; // 0x7C
public MagicTree kn_hwk; // 0x80
public static int frameCounter; // 0x1E8
public static GamePad de_hwn = new GamePad(); // 0x1EC
public static Image dl_hwo; // 0x1F0
public static Image dl_hwp; // 0x1F4
public static int platformType = 0; // 0x1F8
public static Image dl_hwr = mSystem.loadImage("/mainImage/i_pve_bar_0.png"); // 0x1FC
public static Image dl_hws = mSystem.loadImage("/mainImage/i_pve_bar_1.png"); // 0x200
public static bool smallPadLayout; // 0x204
public Command bq_hwu; // 0x84
public Command bq_hwv; // 0x88
public Command bq_hww; // 0x8C
public Command bq_hwx; // 0x90
public static Command[] cmdTestLogin = null; // 0x208
public static Skill[] keySkill = new Skill[10]; // 0x20C
public static Skill[] onScreenSkill = new Skill[10]; // 0x210
public Command cmdMenu; // 0x94
public static int firstY; // 0x214
public static int wSkill; // 0x218
public static long deltaTime; // 0x220
public bool skillTouchLatch; // 0x98
public bool isDragging; // 0x99
public int lastPointerX; // 0x9C
public int lastPointerY; // 0xA0
public int dragStartX; // 0xA4
public int dragStartY; // 0xA8
public int dragTickCount; // 0xAC
public bool popupWasPainted; // 0xB0
public long lastClickTime; // 0xB8
public bool hasPendingClick; // 0xC0
public bool targetGroundFound; // 0xC1
public bool clickFocusSet; // 0xC2
public int clickWorldX; // 0xC4
public int clickWorldY; // 0xC8
public int pointerCamX; // 0xCC
public int pointerCamY; // 0xD0
public int moveDestY; // 0xD4
public int moveTolerance; // 0xD8
public static bool hasNewNotice; // 0x228
public long lastFireKeyTime; // 0xE0
public long lastPetReviveTime; // 0xE8
public int autoFireState; // 0xF0
public int fireRefreshTick; // 0xF4
public string tradeItemName; // 0xF8
public bool fireCycleActive; // 0xFC
public bool fireRefreshPending; // 0xFD
public static Image dl_hyj; // 0x22C
public bool fireEffectActive; // 0xFE
public bool fireEffectAlt; // 0xFF
public bool chargeBallActive; // 0x100
public int chargePower; // 0x104
public int chargeTargetX; // 0x108
public int chargeTargetY; // 0x10C
public int chargeSpeed; // 0x110
public bool fireEventActive; // 0x114
public bool fireMapActive; // 0x115
public int effectTintColor; // 0x118
public int fireMapId; // 0x11C
public int fireZoneId; // 0x120
public int lastItemId; // 0x124
public static int fireUpdateTick = 0; // 0x230
public static bool focusAttackActive; // 0x234
public static bool autoCombatOn; // 0x235
public static bool mapEventActive; // 0x236
public int selectedSkillSlot; // 0x128
public Skill Skill_hze; // 0x12C
public bool justUsedSkill; // 0x130
public string strTam; // 0x134
public bool flareIconVisible; // 0x138
public int flareTimer; // 0x13C
public int focusedSkillSlot; // 0x140
public static long lastTick; // 0x238
public static long currTick; // 0x240
public static long lastXS; // 0x248
public static long currXS; // 0x250
public static int spinFrameTick; // 0x258
public int altCycleTick; // 0x144
public static int taskEventStage; // 0x25C
public static Image dl_hzv; // 0x260
public static Image dl_hzw; // 0x264
public int[] intArray_hzx; // 0x148
public static Image dl_hzy; // 0x268
public string strCapcha; // 0x14C
public static int charCellSize; // 0x26C
public static bool isPaintReady = true; // 0x270
public static int shakeTicks; // 0x274
public static int[] intArray_iad = new int[] { 1, -1, 1, -1 }; // 0x278
public static int[] intArray_iae = new int[] { 1, -1, -1, 1 }; // 0x27C
public int targetCooldown; // 0x150
public static Image dl_iag; // 0x280
public static int padBaseY; // 0x284
public static int menuBtnX; // 0x288
public static int menuBtnY; // 0x28C
public int fireX; // 0x154
public int fireY; // 0x158
public static int padBtnRightX; // 0x290
public static int padBtnRightY; // 0x294
public static int skillBtnX; // 0x298
public static int skillBtnY; // 0x29C
public static int padBtnMidX; // 0x2A0
public static int padBtnMidY; // 0x2A4
public static int[] intArray_iaw; // 0x2A8
public static int[] intArray_iax; // 0x2AC
public static int skillBarX; // 0x2B0
public static int skillVisibleCount; // 0x2B4
public static int skillBarY; // 0x2B8
public static int skillIconStep; // 0x2BC
public long displayMp; // 0x160
public long mpAnimTick; // 0x168
public bool mpAnimActive; // 0x170
public long displayHp; // 0x178
public long hpAnimTick; // 0x180
public bool hpAnimActive; // 0x188
public long vsLastTick; // 0x190
public long vsSecondTick; // 0x198
public int vsCountdown; // 0x1A0
public int[] intArray_ibl; // 0x1A4
public static string[] stringArray_ibm; // 0x2C0
public static int[] intArray_ibn; // 0x2C4
public static int[] intArray_ibo; // 0x2C8
public static int[] intArray_ibp; // 0x2CC
public static int[] intArray_ibq; // 0x2D0
public static int[] intArray_ibr; // 0x2D4
public static int[] intArray_ibs; // 0x2D8
public static int[] intArray_ibt; // 0x2DC
public static int[] intArray_ibu; // 0x2E0
public static int[] intArray_ibv; // 0x2E4
public static int[] intArray_ibw; // 0x2E8
public static int[] intArray_ibx; // 0x2EC
public static int[] intArray_iby; // 0x2F0
public static int[] intArray_ibz; // 0x2F4
public static Image[] imgSplash; // 0x2F8
public static int layoutOriginX; // 0x2FC
public static int chatViewHeight; // 0x300
public static int screenWidthCopy; // 0x304
public static int avatarSize; // 0x308
public static int hpBarHeight; // 0x30C
public static int mountBarWidth; // 0x310
public static int mpBarWidth; // 0x314
public static int barRightX; // 0x318
public static int layoutOriginY; // 0x31C
public static long hpBarW; // 0x320
public int hudWidth; // 0x1A8
public static int dialogY; // 0x328
public static int dialogX; // 0x32C
public string keyInput; // 0x1AC
public string alertURL; // 0x1B0
public static int dialogWidth = 140; // 0x330
public static int dialogHeight = 160; // 0x334
public static int partCamX; // 0x338
public static int partCamDestX; // 0x33C
public static int partCamFrac; // 0x340
public static int partCamSpeed; // 0x344
public static int partCamMaxX; // 0x348
public static int partCamY = 6; // 0x34C
public static int partCamMaxY = 0; // 0x350
public Command bq_ief; // 0x1B4
public static bool stateFlagA = false; // 0x354
public static bool stateFlagB = false; // 0x355
public static int stateValueA = 0; // 0x358
public static int stateValueB = 1; // 0x35C
public static int stateValueC = 2; // 0x360
public static int stateValueD = 3; // 0x364
public int popupShowTime; // 0x1B8
public int popupFadeTime; // 0x1BC
public PopUpYesNo mh_ies; // 0x1C0
public static MyVector ll_iet = new MyVector(); // 0x368
public bool urgentAnnouncement; // 0x1C4
public int[] intArray_iew; // 0x1C8
public int[] intArray_iex; // 0x1CC
public int[] intArray_iey; // 0x1D0
public int[] intArray_iez; // 0x1D4
public int[] intArray_ifa; // 0x1D8
public int spinDigitIndex; // 0x1DC
public string fnick; // 0x1E0
public int spinTimeLeft; // 0x1E4
public int announcementX; // 0x1E8
public int announcementWidth; // 0x1EC
public bool announcementActive; // 0x1F0
public sbyte percentMabu; // 0x1F1
public bool eventIntroActive; // 0x1F2
public int eventIntroTick; // 0x1F4
public static sbyte typeActive; // 0x36C
public static sbyte mabuPercent; // 0x36D
public string strFinish; // 0x1F8
public string[] stringArray_ifo; // 0x1FC
public static Image dl_ifp; // 0x370
public static InfoPhuBan dt_ifq; // 0x374
public static SpritePart da_ifr; // 0x378
public static SpritePart da_ifs; // 0x37C
public static Image dl_ift; // 0x380
public static Image dl_ifu; // 0x384
public static Image dl_ifv; // 0x388
public static int ctScoreB = 50; // 0x38C
public static int ctScoreA = 50; // 0x390
public static long nCT_timeBallte; // 0x398
public static string nCT_team; // 0x3A0
public static int ctMaxScore = 100; // 0x3A4
public static bool ctBarActive; // 0x3A8
public static sbyte isNewMember; // 0x3A9
public static bool rankTableAlt; // 0x3AA
public static int rankTableX; // 0x3AC
public static int rankTableY; // 0x3B0
public static int rankTableWidth; // 0x3B4
public static int rankTableHeight; // 0x3B8
public static MyVector ll_igk = new MyVector(); // 0x3BC
public static int rankRowCount = 1; // 0x3C0
public static int waitCountA; // 0x3C4
public static int waitCountB; // 0x3C8
public static Image dl_igo; // 0x3CC
public static Image dl_igp; // 0x3D0
public static Image dl_igq; // 0x3D4
public static Image dl_igr; // 0x3D8
public static Image dl_igs; // 0x3DC
public static Image dl_igt; // 0x3E0
public static Image dl_igu; // 0x3E4
public static Image dl_igv; // 0x3E8
public static Image dl_igw; // 0x3EC
public static Image dl_igx; // 0x3F0
public static Image dl_igy; // 0x3F4
public static long hpBarWidthNew = 78; // 0x3F8
public static int mpBarWidthNew = 71; // 0x400
public static Image dl_ihb; // 0x404
public static Image dl_ihc; // 0x408
public static Image dl_ihd; // 0x40C
public static Image dl_ihe; // 0x410
public static Image dl_ihf; // 0x414
public static Image dl_ihg; // 0x418

// Methods

// RVA: 0x3A6BE0 Offset: 0x3A57E0 VA: 0x103A6BE0
public void showSkillSlotMenu(SkillTemplate a) {
    Char c = Char.GetChar();
    Skill skill = c.GetSkillByTemplate(a);
    MyVector vec = new MyVector();
    int i = 0;
    do
    {
        object[] arr = new object[2];
        arr[0] = skill;
        arr[1] = i.ToString() + string.Empty;
        int next = i + 1;
        string caption = mResources.into_place + next.ToString();
        Command cmd = new Command(caption, 0x2b70, arr);
        if (onScreenSkill[i] != null)
        {
            cmd.isDisplay = true;
        }
        vec.Add(cmd);
        i++;
    }
    while ((int)i < 10);
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x3A65A0 Offset: 0x3A51A0 VA: 0x103A65A0
public bool isMapDocNhan() {
    if (TileMap.mapID > 0x34)
    {
        return TileMap.mapID < 0x3f;
    }
    return false;
}

// RVA: 0x3B0FE0 Offset: 0x3AFBE0 VA: 0x103B0FE0
public void handlePointerSelect() {
    int x = GameCanvas.px + pointerCamX;
    int y = GameCanvas.py + pointerCamY;
    _ = Char.GetChar().cy;
    if (clickBlocked)
    {
        return;
    }
    IEntity ent = getEntityAtPoint(x, y);
    if (ent == null)
    {
        if (hitTestPopup(x, y))
        {
            return;
        }
        if (checkClipTopChatPopUp(x, y))
        {
            return;
        }
        if (Main.isPC)
        {
            return;
        }
        handleClickMove(x, y, 7);
        return;
    }
    if (ent is Mob)
    {
        if (!isMobAttackable((Mob)ent))
        {
            handleClickMove(x, y, 4);
            return;
        }
    }
    if (isFocusSeparated(ent))
    {
        return;
    }
        
    if (!ent.Equals(Char.GetChar().npcFocus) && ku_hwj != null)
    {
        return;
    }
        
    if (Char.GetChar().IsFocus())
    {
            
        if (Char.GetChar().charFocus != null)
        {
                
            if (!ent.Equals(Char.GetChar().charFocus))
            {
                    
                if (!ent.Equals(Char.GetChar().charFocus.mobMe))
                {
                    if (ent is Char)
                    {
                        if (((Char)ent).cTypePk != 5 && !((Char)ent).IsFocus())
                        {
                            handleClickMove(x, y, 5);
                            return;
                        }
                    }
                }
            }
        }
    }
    if (TileMap.mapID == 0x33)
    {
            
        if (ent.Equals(Char.GetChar().npcFocus))
        {
            handleClickMove(x, y, 6);
            return;
        }
    }
    SetFocus(ent);
    return;
}

// RVA: 0x3A6660 Offset: 0x3A5260 VA: 0x103A6660
public static void resetAllvector() {
    AutoController.instance.ClearAllData();
    ll_hpz.removeAllElements();
    ll_hqa.removeAllElements();
    Effect2.vEffect2.removeAllElements();
    Effect2.vAnimateEffect.removeAllElements();
    Effect2.vEffect2Outside.removeAllElements();
    Effect2.vEffectFeet.removeAllElements();
    Effect2.vEffect3.removeAllElements();
    ll_hqb.removeAllElements();
    ll_hqd.removeAllElements();
    ll_hqe.removeAllElements();
    Char.GetChar().currentMovePoint.removeAllElements();
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void initCanvasHook() { }

// RVA: 0x3C17C0 Offset: 0x3C03C0 VA: 0x103C17C0
public static sbyte GetServerType() {
    if (Char.GetChar() == null || Char.GetChar().taskMaint == null)
    {
        return -1;
    }
    int idx = Char.GetChar().taskMaint.type;
    if (intArray_htw == null || idx < 0 || intArray_htw.Length - 1 < idx)
    {
        return 0;
    }
    return (sbyte)intArray_htw[idx];
}


// RVA: 0x3BF240 Offset: 0x3BDE40 VA: 0x103BF240
public static void UpdateTop() {
    for (int u = 0; u <= 1; u++)
    {
        if (intArray_ibx[u] != -1)
        {
            intArray_ibx[u] = intArray_ibx[u] + 1;
            intArray_ibv[u] = intArray_ibv[u] + intArray_ibz[u] * 4;
            intArray_ibw[u] = intArray_ibw[u] - 1;
            if (intArray_ibx[u] < 6)
            {
                intArray_iby[u] = (intArray_ibx[u] >> 1) % 3;
            }
            else
            {
                intArray_ibx[u] = -1;
            }
        }
    }
}

// RVA: 0x3B5660 Offset: 0x3B4260 VA: 0x103B5660
public void loadSkillShortcut() {
    if (isUiBusy())
    {
        return;
    }
    mScreen.keyTouch = -1;
    if (GameCanvas.isTouchControl)
    {
        if (GameCanvas.isPointer(0, 0, 0x3c, 0x32))
        {
            bool tapAvatar = Main.isPC
                ? (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                : (GameCanvas.isPointerClick && Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 14 && Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 14);
            if (tapAvatar)
            {
                AutoController.instance.OpenMenu();
                Char.GetChar().eProtect = null;
                GameCanvas.resetBg();
                flareIconVisible = true;
                flareTimer = 5;
                return;
            }
        }
        if (Main.isPC)
        {
            updateTouchButtons();
        }
        if (!TileMap.isInAirMap())
        {
            if (GameCanvas.isPointer(menuBtnX, menuBtnY, 0x16, 0x16))
            {
                mScreen.keyTouch = 0xf;
                GameCanvas.isPointerJustDown = false;
                skillTouchLatch = false;
                bool tapChat = Main.isPC
                    ? (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                    : (GameCanvas.isPointerClick && Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 14 && Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 14);
                if (tapChat)
                {
                    SoundMn.GetInstance().AuraToolOption2();
                    Char.GetChar().eProtect = null;
                    GameCanvas.resetBg();
                    ChatTextField.Instance().startChat(this, string.Empty);
                    return;
                }
            }
        }
        if (Char.GetChar().cmdMenu != null)
        {
            int cx = Char.GetChar().cmdMenu.x;
            int cy = Char.GetChar().cmdMenu.y;
            if (GameCanvas.isPointer(cx - 0x11, cy - 0x11, 0x22, 0x22))
            {
                mScreen.keyTouch = 0x14;
                GameCanvas.isPointerJustDown = false;
                skillTouchLatch = false;
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                {
                    GameCanvas.resetBg();
                    Char.GetChar().cmdMenu.setType();
                    return;
                }
            }
        }
        updateSS();
        int ssize = platformType == 0 ? 0x28 : 0x22;
        if (GameCanvas.isPointer(skillBtnX, skillBtnY + 10, ssize, ssize))
        {
            if (Char.GetChar().status != 0xe && ku_hwj == null)
            {
                mScreen.keyTouch = 10;
                GameCanvas.isPointerJustDown = false;
                skillTouchLatch = false;
                if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                {
                    GameCanvas.boolArray_hfq[10] = true;
                    GameCanvas.isPointerClick = false;
                    GameCanvas.isPointerJustDown = false;
                    GameCanvas.isPointerDown = false;
                }
            }
        }
    }
    if (ku_hwj == null)
    {
        if (showSkillShortcuts)
        {
            if (isCharging())
            {
                return;
            }
            int y = 0;
            for (int i = 0; i < AutoController.instance.jlItems.Count; i++)
            {
                Char chr = AutoController.instance.jlItems[i].character;
                if (chr.mobHold != null)
                {
                    if (GameCanvas.isPointer(AutoController.instance.overlayX, y + AutoController.instance.overlayY, 0x5a, 10))
                    {
                        GameCanvas.isPointerJustDown = false;
                        skillTouchLatch = false;
                        if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                        {
                            if (Char.GetChar().charFocus == null)
                            {
                                AutoController.instance.UntrackChar(chr);
                            }
                            else if (Char.GetChar().charFocus.currStrLevel == chr.currStrLevel)
                            {
                                AutoController.instance.TrackChar(chr);
                            }
                            else
                            {
                                AutoController.instance.UntrackChar(chr);
                            }
                            Char.GetChar().eProtect = null;
                            GameCanvas.resetBg();
                            return;
                        }
                    }
                    if (chr.mobHold.cID != Char.GetChar().cID)
                    {
                        if (GameCanvas.isPointer(AutoController.instance.overlayX + 0x5a, y + AutoController.instance.overlayY, 0x5a, 10))
                        {
                            GameCanvas.isPointerJustDown = false;
                            skillTouchLatch = false;
                            if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
                            {
                                if (Char.GetChar().charFocus != null && Char.GetChar().charFocus.currStrLevel == chr.mobHold.currStrLevel)
                                {
                                    AutoController.instance.TrackChar(chr.mobHold);
                                }
                                else
                                {
                                    AutoController.instance.UntrackChar(chr.mobHold);
                                }
                                Char.GetChar().eProtect = null;
                                GameCanvas.resetBg();
                                return;
                            }
                        }
                    }
                }
                y += 10;
            }
            focusedSkillSlot = -1;
            int a0 = intArray_iaw[0];
            int b0 = intArray_iax[0];
            bool hit = GameCanvas.isPointer(skillBarX + 0xc + (a0 - wSkill / 2), (b0 - wSkill / 2) + 0xc, keySkill.Length * wSkill, wSkill);
            if (!hit)
            {
                if (GameCanvas.isTouchControl)
                {
                    goto tail;
                }
                hit = GameCanvas.isPointer(skillBarX + 0xc + (a0 - wSkill / 2), (b0 - wSkill / 2) + 0xc, wSkill, keySkill.Length * wSkill);
                if (!hit)
                {
                    goto tail;
                }
            }
            GameCanvas.isPointerJustDown = false;
            skillTouchLatch = false;
            int gm3c = GameCanvas.pxLast;
            int idx = (((wSkill / 2 - a0) - skillBarX) + gm3c - 0xc) / wSkill;
            focusedSkillSlot = idx;
            if (GameCanvas.isPointerDown && GameCanvas.isPointerClick)
            {
                GameCanvas.isPointerClick = false;
                GameCanvas.isPointerJustDown = false;
                GameCanvas.isPointerDown = false;
                selectedSkillSlot = idx;
                if (itemInfoZoneId < 0)
                {
                    itemInfoZoneId = 0;
                }
                if (keySkill.Length - 1 < selectedSkillSlot)
                {
                    selectedSkillSlot = keySkill.Length - 1;
                }
                Skill s = keySkill[selectedSkillSlot];
                if (s != null)
                {
                    UseSkill(s, true);
                }
            }
        }
    }
    else
    {
        readSkill();
    }
    tail:
    if (!GameCanvas.isPointerClick)
    {
        return;
    }
    bool[] keys = GameCanvas.boolArray_hfs;
    if (!keys[1])
    {
        int i1 = 2;
        if (Main.isPC)
        {
            i1 = 0x15;
        }
        if (keys[i1])
        {
            GameCanvas.isPointerClick = false;
        }
        else if (keys[3])
        {
            GameCanvas.isPointerClick = false;
        }
        else
        {
            int i2 = 4;
            if (Main.isPC)
            {
                i2 = 0x17;
            }
            if (keys[i2])
            {
                GameCanvas.isPointerClick = false;
            }
            else
            {
                int i3 = 6;
                if (Main.isPC)
                {
                    i3 = 0x18;
                }
                if (keys[i3])
                {
                    GameCanvas.isPointerClick = false;
                }
            }
        }
    }
    else
    {
        GameCanvas.isPointerClick = false;
    }
    if (keys.Length > 1)
    {
        keys[1] = false;
        int j1 = 2;
        if (Main.isPC)
        {
            j1 = 0x15;
        }
        if (j1 < keys.Length)
        {
            keys[j1] = false;
            if (keys.Length > 3)
            {
                keys[3] = false;
                int j2 = 4;
                if (Main.isPC)
                {
                    j2 = 0x17;
                }
                if (j2 < keys.Length)
                {
                    keys[j2] = false;
                    int j3 = 6;
                    if (Main.isPC)
                    {
                        j3 = 0x18;
                    }
                    if (j3 < keys.Length)
                    {
                        keys[j3] = false;
                    }
                }
            }
        }
    }
}

// RVA: 0x3AABD0 Offset: 0x3A97D0 VA: 0x103AABD0
public void loadDefaultonScreenSkill() {
    LoadFx();
    Res.InitTables();
    hudWidth = 0x54;
    hpBarW = 0x42;
    mpBarWidth = 0x3b;
    avatarSize = 0x34;
    hpBarHeight = 10;
    mountBarWidth = 0x3d;
    barRightX = screenWidth - 0x3d;
}

// RVA: 0x3B9AF0 Offset: 0x3B86F0 VA: 0x103B9AF0
public void paintHpMpBarLeft(mGraphics a, bool b, Char c) {
    if (c == null)
    {
        return;
    }
    int local10;
    int local14;
    int local8;
    if (c.cID == Char.GetChar().cID)
    {
        local10 = c.cMaxMP > 0 ? (int)((mpBarWidth * displayMp) / c.cMaxMP) : 0;
        local14 = c.cMaxMP > 0 ? (int)((mpBarWidth * c.cMP) / c.cMaxMP) : 0;
        local8 = c.cMaxHP > 0 ? (int)((hpBarW * displayHp) / c.cMaxHP) : 0;
    }
    else
    {
        local10 = (mpBarWidth * c.hpBarBase) / 100;
        local14 = (mpBarWidth * c.hpBarBase) / 100;
        local8 = c.cMaxHP > 0 ? (int)((hpBarW * c.displayHp) / c.cMaxHP) : 0;
    }
    int val4 = c.cMaxHP > 0 ? (int)((hpBarW * c.cHP) / c.cMaxHP) : 0;
    if (Char.GetChar().mountRemainTick > 0)
    {
        short s1 = Char.GetChar().mountPartId;
        short s2 = Char.GetChar().mountPartFrame;
        a.DrawImageCentered(dl_hwa, 0x3a, 0x1d, 0);
        if (s2 > 0)
        {
            a.setClip(0x53, 0x1f, (s1 * mountBarWidth) / s2, 10);
        }
        a.DrawImageSimple(dl_hwd, 0x53, 0x1f, 0);
        a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        string[] arr = new string[5];
        arr[0] = Char.GetChar().strMount;
        arr[1] = ":";
        arr[2] = Char.GetChar().mountPartId.ToString();
        arr[3] = "/";
        arr[4] = Char.GetChar().mountPartFrame.ToString();
        string text = string.Concat(arr);
        mFont.tahoma_7_white.drawString(a, text, 0x73, 0x1d, 2);
    }
    if (c.cID != Char.GetChar().cID)
    {
        int w = mGraphics.getImageWidth(dl_hvz);
        a.setClip(w - 0x5f, 0, 0x5f, 100);
    }
    a.DrawImageCentered(dl_hvz, 0, 0, 0);
    int x1 = b ? 0x53 : ((int)hpBarW - local8) + 0x53;
    a.setClip(x1, 5, local8, 10);
    a.DrawImageSimple(dl_hwe, 0x53, 5, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    int x2 = b ? 0x53 : ((int)hpBarW - val4) + 0x53;
    a.setClip(x2, 5, val4, 10);
    a.DrawImageSimple(dl_hwb, 0x53, 5, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    int x3 = b ? 0x53 : (mpBarWidth - local10) + 0x53;
    a.setClip(x3, 0x14, local10, 6);
    a.DrawImageSimple(dl_hwf, 0x53, 0x14, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    int x4;
    if (!b)
    {
        x4 = (mpBarWidth - local14) + 0x53;
    }
    else
    {
        x4 = 0x53;
        local14 = local10;
    }
    a.setClip(x4, 0x14, local14, 6);
    a.DrawImageSimple(dl_hwc, 0x53, 0x14, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    if (Char.GetChar().cMP == 0)
    {
        if (5 < GameCanvas.gameTick % 10)
        {
            a.setClip(0x53, 0x14, 2, 6);
            a.DrawImageSimple(dl_hwf, 0x53, 0x14, 0);
            a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        }
    }
    bool krDyn = mFont.kr_kpe != null && mFont.kr_kpe.myFont != null && mFont.kr_kpe.myFont.dynamic;
    switch (mGraphics.zoomLevel)
    {
    case 1:
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFFFF><size=7>" + NinjaUtil.getDate2(c.cHP) + "</size></color>") : ("<color=#FFFFFF>" + NinjaUtil.getDate2(c.cHP) + "</color>"), 0x73, 6, 2);
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFF00><size=5>" + NinjaUtil.getDate2(c.cMP) + "</size></color>") : ("<color=#FFFF00>" + NinjaUtil.getDate2(c.cMP) + "</color>"), 0x73, 0x12, 2);
        break;
    case 2:
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFFFF><size=14>" + NinjaUtil.getDate2(c.cHP) + "</size></color>") : ("<color=#FFFFFF>" + NinjaUtil.getDate2(c.cHP) + "</color>"), 0x73, 5, 2);
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFF00><size=10>" + NinjaUtil.getDate2(c.cMP) + "</size></color>") : ("<color=#FFFF00>" + NinjaUtil.getDate2(c.cMP) + "</color>"), 0x73, 0x12, 2);
        break;
    case 3:
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFFFF><size=21>" + NinjaUtil.getDate2(c.cHP) + "</size></color>") : ("<color=#FFFFFF>" + NinjaUtil.getDate2(c.cHP) + "</color>"), 0x73, 4, 2);
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFF00><size=15>" + NinjaUtil.getDate2(c.cMP) + "</size></color>") : ("<color=#FFFF00>" + NinjaUtil.getDate2(c.cMP) + "</color>"), 0x73, 0x11, 2);
        break;
    case 4:
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFFFF><size=28>" + NinjaUtil.getDate2(c.cHP) + "</size></color>") : ("<color=#FFFFFF>" + NinjaUtil.getDate2(c.cHP) + "</color>"), 0x73, 5, 2);
        mFont.kr_kpe.drawString(a, krDyn ? ("<color=#FFFF00><size=20>" + NinjaUtil.getDate2(c.cMP) + "</size></color>") : ("<color=#FFFF00>" + NinjaUtil.getDate2(c.cMP) + "</color>"), 0x73, 0x11, 2);
        break;
    }
}

// RVA: 0x3C5560 Offset: 0x3C4160 VA: 0x103C5560
public void setFinishText(string a) {
    mFont num1;
    string[] var2;
  strFinish = a;
  num1 = mFont.tahoma_7;
  var2 = num1.WrapText(strFinish, 500);
  stringArray_ifo = var2;
  return;
}

// RVA: 0x3BD3C0 Offset: 0x3BBFC0 VA: 0x103BD3C0
public bool isBagFull() {
    if (TileMap.isVoDaiMap())
    {
        if (Char.GetChar().cTypePk != 0)
        {
            return true;
        }
        if (TileMap.mapID == 0x82)
        {
            if (GetMainChar() != null)
            {
                return GetFocusChar() != null;
            }
        }
    }
    return false;
}

// RVA: 0x3AF250 Offset: 0x3ADE50 VA: 0x103AF250
public bool canUseSelectedSkill() {
    if (Char.GetChar().myskill != null
        && ((Char.GetChar().myskill.template.manaUseType != 1 && Char.GetChar().cMP < Char.GetChar().myskill.manaUse)
            || (Char.GetChar().myskill.template.manaUseType == 1 && Char.GetChar().cMP < Char.GetChar().cMaxMP * Char.GetChar().myskill.manaUse / 100)))
    {
        ds_hvx.HandleSystemMessage(mResources.NOT_ENOUGH_MP, 0);
        autoFireState = 0;
        return false;
    }
    if (Char.GetChar().myskill == null || (Char.GetChar().myskill.template.maxPoint > 0 && Char.GetChar().myskill.point == 0))
    {
        GameCanvas.ShowInfo(mResources.SKILL_FAIL);
        return false;
    }
    return true;
}

// RVA: 0x3A62B0 Offset: 0x3A4EB0 VA: 0x103A62B0
public static void paintTiledBar(Image a, Image b, Image c, float d, float e, int f, float g, mGraphics h) {
    int clipX = camX;
    int clipY = camY;
    int clipW = screenWidth;
    int clipH = screenHeight;
    h.setClip((int)d, (int)e, (int)g, 0xd);
    int n = f / 0xf - 2;
    if (0 < n)
    {
        int i = 0;
        do
        {
            h.DrawImageScaled(b, (float)((i + 1) * 0xf) + d, e, 0);
            i++;
        }
        while (i < n);
    }
    h.DrawImageScaled(a, d, e, 0);
    h.DrawImageScaled(b, ((float)f + d) - 30f, e, 0);
    h.DrawImageScaled(c, ((float)f + d) - 15f, e, 0);
    h.setClip(clipX, clipY, clipW, clipH);
}

// RVA: 0x3BF740 Offset: 0x3BE340 VA: 0x103BF740
public void readPart() {
    if (activePartId != -1)
    {
        if (partCamDestX != partCamX)
        {
            partCamSpeed = (partCamDestX - partCamX) * 4;
            partCamFrac = partCamSpeed + partCamFrac;
            partCamX = (partCamFrac >> 4) + partCamX;
            partCamFrac = partCamFrac & 0xf;
        }
        if (Res.tan(partCamDestX - partCamX) < 0xf)
        {
            if (partCamX < 0)
            {
                partCamDestX = 0;
            }
        }
        if (Res.tan(partCamDestX - partCamX) < 0xf)
        {
            if (partCamMaxX < partCamX)
            {
                partCamDestX = partCamMaxX;
            }
        }
    }
}

// RVA: 0x3B8870 Offset: 0x3B7470 VA: 0x103B8870
public static Mob GetEntity(sbyte a) {
    return (Mob)ll_hqd.Get((int)a);
}

// RVA: 0x3A8590 Offset: 0x3A7190 VA: 0x103A8590
public void readDart() {
    DataInputStream reader = null;
    try {
    reader = new DataInputStream(StorageUtil.ReadSBytes("NR_dart"));
    short count = reader.ReadShort();
    darts = new TileSetData[count];
    for (int i = 0; i < count; i++)
    {
        darts[i] = new TileSetData();
        darts[i].imageId = reader.ReadShort();
        darts[i].frameCount = reader.ReadShort();
        darts[i].speed = reader.ReadShort() << 8;
        darts[i].sparkPercent = reader.ReadShort();
        short n1 = reader.ReadShort();
        darts[i].shortArray_guc = new short[n1];
        for (int j = 0; j < n1; j++)
        {
            darts[i].shortArray_guc[j] = reader.ReadShort();
        }
        short n2 = reader.ReadShort();
        darts[i].shortArray_gud = new short[n2];
        for (int j = 0; j < n2; j++)
        {
            darts[i].shortArray_gud[j] = reader.ReadShort();
        }
        short n3 = reader.ReadShort();
        darts[i].shortArray_gue = new short[n3];
        for (int j = 0; j < n3; j++)
        {
            darts[i].shortArray_gue[j] = reader.ReadShort();
        }
        short n4 = reader.ReadShort();
        darts[i].shortArray_guf = new short[n4];
        for (int j = 0; j < n4; j++)
        {
            darts[i].shortArray_guf[j] = reader.ReadShort();
        }
        short n5 = reader.ReadShort();
        darts[i].shortArrayArray_gua = new short[n5][];
        for (int j = 0; j < n5; j++)
        {
            short m = reader.ReadShort();
            darts[i].shortArrayArray_gua[j] = new short[m];
            for (int k = 0; k < m; k++)
            {
                darts[i].shortArrayArray_gua[j][k] = reader.ReadShort();
            }
        }
        short n6 = reader.ReadShort();
        darts[i].shortArrayArray_gub = new short[n6][];
        for (int j = 0; j < n6; j++)
        {
            short m = reader.ReadShort();
            darts[i].shortArrayArray_gub[j] = new short[m];
            for (int k = 0; k < m; k++)
            {
                darts[i].shortArrayArray_gub[j][k] = reader.ReadShort();
            }
        }
    }
    } catch (Exception ex) {
        mSystem.println("Loi ham ReadDart: " + ex.ToString());
    } finally {
        if (reader != null) { try { reader.close(); } catch (Exception ex) { mSystem.println("Loi ham reaaDart: " + ex.ToString()); } }
    }
}

// RVA: 0x3BBF80 Offset: 0x3BAB80 VA: 0x103BBF80
public Char GetMainChar() {
    for (int i = 0; i < ll_hpz.Size(); i++)
    {
        Char c = (Char)ll_hpz.Get(i);
        if (c.cTypePk != 0)
        {
            return c;
        }
    }
    return null;
}

// RVA: 0x3B4E10 Offset: 0x3B3A10 VA: 0x103B4E10
public void readSkill() {
    if (isUiBusy())
    {
        return;
    }
    uint idx = 0;
    while (true)
    {
        if (strTam.Length <= (int)idx)
        {
            return;
        }
        intArray_hzx[idx] = -1;
        if (GameCanvas.isTouchControl)
        {
            int local8 = GameCanvas.w;
            local8 = (local8 - charCellSize * strTam.Length) / 2;
            if (charCellSize > 0 && GameCanvas.isPointer(local8, GameCanvas.h - 0x28, charCellSize * strTam.Length, charCellSize))
            {
                uint col = (uint)((GameCanvas.px - local8) / charCellSize);
                if (idx == col)
                {
                    intArray_hzx[idx] = 1;
                }
                if (GameCanvas.isPointerDown)
                {
                    if (GameCanvas.isPointerClick && idx == col)
                    {
                        char[] chars = strCapcha.ToCharArray();
                        MyVector vec = new MyVector();
                        for (int j = 0; j < chars.Length; j++)
                        {
                            vec.Add(chars[j].ToString() + string.Empty);
                        }
                        vec.RemoveAt(0);
                        char ch = strTam[(int)idx];
                        vec.setElementAt(ch.ToString() + string.Empty, vec.Size());
                        strCapcha = string.Empty;
                        for (int j = 0; j < vec.Size(); j++)
                        {
                            strCapcha = strCapcha + ((string)vec.Get(j)).ToUpper();
                        }
                        Service.GetInstance().sendCaptchaChar(strTam[(int)idx]);
                    }
                }
            }
        }
        idx++;
    }
}

// RVA: 0x3A06C0 Offset: 0x39F2C0 VA: 0x103A06C0 Slot: 7
public override void keyPress(int a) {
    int uStack0000000c;
  uStack0000000c = 0;
  return;
}

// Round-22 frame-stall heartbeat remainder (LOGGING ONLY, no behaviour change):
// unLoad silent-catch counter (_r22hbCatchCount). The Update heartbeat
// (_r22hbUpdCount, _r22hbUpdLastMs, _r22hbLastBlock, _r22hbBlock) was
// recovery-added, not IL2CPP, and was removed in round 45 (R44-MOV-003).
// _r22hbUnloadCount/_r22hbUnloadLastMs are retained unused (out of scope, r44).
// R29 drift probe (DIAGNOSTIC ONLY, remove after the +26 trigger is pinned — r29-drift-probe.md §1).
// Per-tick GetChar() status trace for the spawn -> first-paint window. Log-only, no behaviour change.

// RVA: 0x3A06D0 Offset: 0x39F2D0 VA: 0x103A06D0 Slot: 4
public override void Update() {
    if (Char.GetChar().isPaintNewSkill)
    {
        return;
    }
    if (TopNotifyBanner.active)
    {
        return;
    }
    if (GameCanvas.isTouch)
    {
        if (!ChatTextField.Instance().isShow)
        {
            if (!GameCanvas.menu.showMenu)
            {
                loadSkillShortcut();
                AutoController.instance.RefreshAllEntries();
            }
        }
    }
    checkAuto();
    GameCanvas.SetTitle("F2", 0);
    uint local10 = 0x19;
    if (ChatPopup.currChatPopup == null)
    {
        if (ChatTextField.Instance().isShow)
        {
            if (ChatTextField.Instance().left != null)
            {
                if (GameCanvas.boolArray_hfq[12] || mScreen.ContainsButton(ChatTextField.Instance().left))
                {
                    ChatTextField.Instance().left.setType();
                }
            }
            if (ChatTextField.Instance().right != null)
            {
                if (GameCanvas.boolArray_hfq[13] || mScreen.ContainsButton(ChatTextField.Instance().right))
                {
                    ChatTextField.Instance().right.setType();
                }
            }
            if (ChatTextField.Instance().center != null)
            {
                uint idx = Main.isPC ? local10 : 5u;
                if (GameCanvas.boolArray_hfq[idx] || mScreen.ContainsButton(ChatTextField.Instance().center))
                {
                    ChatTextField.Instance().center.setType();
                }
            }
        }
        else
        {
            if (GameCanvas.boolArray_hfq[12] || mScreen.ContainsButton(GameCanvas.currentScreen.left))
            {
                if (left != null)
                {
                    GameCanvas.isPointerClick = false;
                    GameCanvas.isPointerDown = false;
                    GameCanvas.boolArray_hfq[12] = false;
                    mScreen.keyTouch = -1;
                    left.setType();
                }
            }
            if (GameCanvas.boolArray_hfq[13] || mScreen.ContainsButton(GameCanvas.currentScreen.right))
            {
                if (right != null)
                {
                    GameCanvas.isPointerClick = false;
                    GameCanvas.isPointerDown = false;
                    GameCanvas.boolArray_hfq[13] = false;
                    mScreen.keyTouch = -1;
                    right.setType();
                }
            }
            uint idx = Main.isPC ? local10 : 5u;
            if (GameCanvas.boolArray_hfq[idx] || mScreen.ContainsButton(GameCanvas.currentScreen.center))
            {
                if (center != null)
                {
                    GameCanvas.isPointerClick = false;
                    GameCanvas.boolArray_hfq[idx] = false;
                    mScreen.keyTouch = -1;
                    center.setType();
                }
            }
        }
    }
    else
    {
        Command qcmd = ChatPopup.currChatPopup.cmdNextLine;
        uint idx = Main.isPC ? local10 : 5u;
        if (GameCanvas.boolArray_hfq[idx] || mScreen.ContainsButton(qcmd))
        {
            if (qcmd != null)
            {
                GameCanvas.isPointerClick = false;
                GameCanvas.boolArray_hfq[idx] = false;
                mScreen.keyTouch = -1;
                qcmd.setType();
            }
        }
    }
    GameCanvas.SetTitle("F6", 0);
    clearChatVip();
    GameCanvas.SetTitle("F7", 0);
    if (Char.GetChar().eProtect != null)
    {
        bool anyKey = false;
        for (int i = 0; i < GameCanvas.boolArray_hfq.Length; i++)
        {
            if (GameCanvas.boolArray_hfq[i])
            {
                anyKey = true;
                break;
            }
        }
        if (anyKey)
        {
            Char.GetChar().eProtect = null;
        }
    }
    GameCanvas.SetTitle("F8", 0);
    if (ChatTextField.Instance().isShow)
    {
        if (GameCanvas.keyAsciiPress != 0)
        {
            ChatTextField.Instance().SetTab(GameCanvas.keyAsciiPress);
            GameCanvas.keyAsciiPress = 0;
            return;
        }
    }
    if (clickBlocked)
    {
        GameCanvas.updateBG();
        GameCanvas.clearKeyPressed();
        return;
    }
    if (GameCanvas.menu.showMenu || isMainFeaturesOn())
    {
        return;
    }
    if (Char.isLockKey)
    {
        return;
    }
    if (GameCanvas.boolArray_hfq[10])
    {
        GameCanvas.boolArray_hfq[10] = false;
        loadInforBar();
        GameCanvas.clearKeyPressed();
    }
    if (GameCanvas.boolArray_hfq[11] && ku_hwj == null)
    {
        if (mh_ies == null)
        {
            if (ds_hvy != null && ds_hvy.info != null && ds_hvy.info.info != null)
            {
                if (ds_hvy.info.info.sender != null)
                {
                    GameCanvas.panel.setTypeMessage();
                    GameCanvas.panel.show();
                }
            }
        }
        else if (mh_ies.cmdYes != null)
        {
            mh_ies.cmdYes.setType();
        }
        GameCanvas.boolArray_hfq[11] = false;
        GameCanvas.clearKeyPressed();
    }
    if (GameCanvas.keyAsciiPress != 0)
    {
        if (GameCanvas.keyAsciiPress == 0x20)
        {
            loadInforBar();
            GameCanvas.keyAsciiPress = 0;
            GameCanvas.clearKeyPressed();
        }
    }
    if (GameCanvas.keyAsciiPress != 0 && ku_hwj == null)
    {
        if (GameCanvas.keyAsciiPress == 0x79)
        {
            if (mh_ies == null)
            {
                if (ds_hvy != null && ds_hvy.info != null && ds_hvy.info.info != null)
                {
                    if (ds_hvy.info.info.sender != null)
                    {
                        GameCanvas.panel.setTypeMessage();
                        GameCanvas.panel.show();
                        GameCanvas.keyAsciiPress = 0;
                        GameCanvas.clearKeyPressed();
                    }
                }
            }
            else if (mh_ies.cmdYes != null)
            {
                mh_ies.cmdYes.setType();
                GameCanvas.keyAsciiPress = 0;
                GameCanvas.clearKeyPressed();
            }
        }
    }
    if (GameCanvas.boolArray_hfq[10] && ku_hwj == null)
    {
        GameCanvas.boolArray_hfq[10] = false;
        ds_hvy.showDelay = 10;
        GameCanvas.clearKeyPressed();
    }
    setCharJumpAtt();
    if (!Char.GetChar().skillStateY)
    {
        checkClick();
    }
    if (Char.GetChar().cmdMenu != null)
    {
        if (Char.GetChar().cmdMenu.isPointerPressInside())
        {
            Char.GetChar().cmdMenu.setType();
        }
    }
    if (Char.GetChar().skillPaintRandomPaint != null)
    {
        return;
    }
    if (GameCanvas.keyAsciiPress != 0)
    {
        if (ku_hwj == null)
        {
            int sel = -1;
            for (int k = 1; k <= 9; k++)
            {
                if (GameCanvas.boolArray_hfq[k])
                {
                    sel = k - 1;
                    break;
                }
            }
            if (sel >= 0)
            {
                if (keySkill[sel] != null)
                {
                    UseSkill(keySkill[sel], true);
                }
            }
            else if (GameCanvas.boolArray_hfq[0])
            {
                if (keySkill[9] != null)
                {
                    UseSkill(keySkill[9], true);
                }
            }
            else if (GameCanvas.keyAsciiPress == 0x72)
            {
                ChatTextField.Instance().startChat(this, string.Empty);
            }
            else
            {
                AutoController.instance.HandleMenuCommand(GameCanvas.keyAsciiPress);
            }
        }
        else if (strCapcha != null)
        {
            char[] chars = strCapcha.ToCharArray();
            MyVector vec = new MyVector();
            for (int j = 0; j < chars.Length; j++)
            {
                vec.Add(chars[j].ToString() + string.Empty);
            }
            vec.RemoveAt(0);
            string ks = ((char)GameCanvas.keyAsciiPress).ToString() + string.Empty;
            string ins;
            if (ks == string.Empty || ks == "\n")
            {
                ins = "-";
            }
            else
            {
                ins = ks;
            }
            vec.setElementAt(ins, vec.Size());
            strCapcha = string.Empty;
            for (int j = 0; j < vec.Size(); j++)
            {
                strCapcha = strCapcha + ((string)vec.Get(j)).ToUpper();
            }
            Service.GetInstance().sendCaptchaChar((char)GameCanvas.keyAsciiPress);
        }
        GameCanvas.keyAsciiPress = 0;
    }    if (Char.GetChar().status == 1)
    {
        GameCanvas.SetTitle("F10", 0);
        if (!justUsedSkill)
        {
            int idxA = Main.isPC ? 0x19 : 5;
            if (!GameCanvas.boolArray_hfq[idxA])
            {
                int idx2 = Main.isPC ? 0x15 : 2;
                if (!GameCanvas.boolArray_hfs[idx2])
                {
                    if (!GameCanvas.boolArray_hfs[1] || ku_hwj != null)
                    {
                        int idx3 = Main.isPC ? 0x19 : 5;
                        if (!GameCanvas.boolArray_hfs[idx3] || ku_hwj != null)
                        {
                            int idx4 = Main.isPC ? 0x17 : 4;
                            if (!GameCanvas.boolArray_hfs[idx4])
                            {
                                int idx5 = Main.isPC ? 0x18 : 6;
                                if (!GameCanvas.boolArray_hfs[idx5])
                                {
                                    goto endMove;
                                }
                                focusAttackActive = false;
                                Char.GetChar().isAttack = false;
                                if (Char.GetChar().cDir == -1)
                                {
                                    Char.GetChar().cDir = 1;
                                }
                                else if (!Char.GetChar().isActionLocked)
                                {
                                    if (Char.GetChar().cx != Char.GetChar().anchorX)
                                    {
                                        Service.GetInstance().petInfo();
                                    }
                                    Char.GetChar().status = 2;
                                    Char.GetChar().velX = Char.GetChar().baseSpeed;
                                }
                            }
                            else
                            {
                                focusAttackActive = false;
                                Char.GetChar().isAttack = false;
                                if (Char.GetChar().cDir == 1)
                                {
                                    Char.GetChar().cDir = -1;
                                }
                                else if (!Char.GetChar().isActionLocked)
                                {
                                    if (Char.GetChar().cx != Char.GetChar().anchorX)
                                    {
                                        Service.GetInstance().petInfo();
                                    }
                                    Char.GetChar().status = 2;
                                    Char.GetChar().velX = -Char.GetChar().baseSpeed;
                                }
                            }
                            Char.GetChar().holder = false;
                        }
                        else if (!Main.isPC)
                        {
                            Char.GetChar().cDir = 1;
                            if (!Char.GetChar().isActionLocked)
                            {
                                moveCharByTouch(4);
                            }
                        }
                    }
                    else if (!Main.isPC)
                    {
                        Char.GetChar().cDir = -1;
                        if (!Char.GetChar().isActionLocked)
                        {
                            moveCharByTouch(-4);
                        }
                    }
                }
                else if (!Char.GetChar().isActionLocked)
                {
                    moveCharByTouch(0);
                }
            }
            else
            {
                GameCanvas.boolArray_hfq[idxA] = false;
                updateFireButton(false, false);
            }
        }
        goto endMove;
    }
    if (Char.GetChar().status == 2)
    {
        GameCanvas.SetTitle("F11", 0);
        int idxA = Main.isPC ? 0x19 : 5;
        if (GameCanvas.boolArray_hfq[idxA])
        {
            GameCanvas.boolArray_hfq[idxA] = false;
            updateFireButton(false, true);
            goto endMove;
        }
        int idx2 = Main.isPC ? 0x15 : 2;
        if (!GameCanvas.boolArray_hfs[idx2])
        {
            if (GameCanvas.boolArray_hfs[1] && ku_hwj == null)
            {
                if (!Main.isPC)
                {
                    goto endMove;
                }
                if (Char.GetChar().cx != Char.GetChar().anchorX || Char.GetChar().cy != Char.GetChar().anchorY)
                {
                    Service.GetInstance().petInfo();
                }
                Char.GetChar().cDir = -1;
                Char.GetChar().velY = -10;
                Char.GetChar().velX = -4;
                goto state2Tail;
            }
            if (!GameCanvas.boolArray_hfs[3] || ku_hwj != null)
            {
                int idx4 = Main.isPC ? 0x17 : 4;
                if (!GameCanvas.boolArray_hfs[idx4])
                {
                    int idx5 = Main.isPC ? 0x18 : 6;
                    if (GameCanvas.boolArray_hfs[idx5])
                    {
                        focusAttackActive = false;
                        if (Char.GetChar().cDir == -1)
                        {
                            Char.GetChar().cDir = 1;
                        }
                        else
                        {
                            Char.GetChar().velX = Char.GetChar().superEffTick + Char.GetChar().baseSpeed;
                        }
                    }
                }
                else
                {
                    focusAttackActive = false;
                    if (Char.GetChar().cDir == 1)
                    {
                        Char.GetChar().cDir = -1;
                    }
                    else
                    {
                        Char.GetChar().velX = Char.GetChar().superEffTick - Char.GetChar().baseSpeed;
                    }
                }
            }
            else if (!Main.isPC)
            {
                if (Char.GetChar().cx != Char.GetChar().anchorX || Char.GetChar().cy != Char.GetChar().anchorY)
                {
                    Service.GetInstance().petInfo();
                }
                Char.GetChar().cDir = 1;
                Char.GetChar().velY = -10;
                Char.GetChar().velX = 4;
                goto state2Tail;
            }
        }
        else
        {
            if (Char.GetChar().cx != Char.GetChar().anchorX || Char.GetChar().cy != Char.GetChar().anchorY)
            {
                Service.GetInstance().petInfo();
            }
            Char.GetChar().velY = -10;
            goto state2Tail;
        }
        goto endMove;
    state2Tail:
        Char.GetChar().status = 3;
        Char.GetChar().moveStep = 0;
    }    else if (Char.GetChar().status != 3)
    {
        if (Char.GetChar().status == 4)
        {
            GameCanvas.SetTitle("F13", 0);
            int idxA = Main.isPC ? 0x19 : 5;
            if (GameCanvas.boolArray_hfq[idxA])
            {
                GameCanvas.boolArray_hfq[idxA] = false;
                updateFireButton(false, true);
            }
            int idx2 = Main.isPC ? 0x15 : 2;
            if (GameCanvas.boolArray_hfs[idx2])
            {
                if (Char.GetChar().cMP > 0)
                {
                    if (Char.GetChar().canFly)
                    {
                        focusAttackActive = false;
                        bool flushB = true;
                        if (Char.GetChar().cx == Char.GetChar().anchorX && Char.GetChar().cy == Char.GetChar().anchorY)
                        {
                            flushB = false;
                        }
                        else if (Res.tan(Char.GetChar().cx - Char.GetChar().anchorX) < 0x61 && Res.tan(Char.GetChar().cy - Char.GetChar().anchorY) < 0x19)
                        {
                            flushB = false;
                        }
                        if (flushB)
                        {
                            Service.GetInstance().petInfo();
                        }
                        Char.GetChar().velY = -10;
                        Char.GetChar().status = 3;
                        Char.GetChar().moveStep = 0;
                    }
                }
            }
            int idx4 = Main.isPC ? 0x17 : 4;
            if (!GameCanvas.boolArray_hfs[idx4])
            {
                int idx5 = Main.isPC ? 0x18 : 6;
                if (GameCanvas.boolArray_hfs[idx5])
                {
                    focusAttackActive = false;
                    if (Char.GetChar().cDir == -1)
                    {
                        Char.GetChar().cDir = 1;
                    }
                    else
                    {
                        Char.GetChar().moveStep = Char.GetChar().moveStep + 1;
                        Char.GetChar().velX = Char.GetChar().baseSpeed;
                        if (Char.GetChar().moveStep > 5)
                        {
                            if (Char.GetChar().velY > 6)
                            {
                                Char.GetChar().status = 10;
                                Char.GetChar().moveStep = 0;
                                Char.GetChar().velY = 0;
                            }
                        }
                    }
                }
            }
            else
            {
                focusAttackActive = false;
                if (Char.GetChar().cDir == 1)
                {
                    Char.GetChar().cDir = -1;
                }
                else
                {
                    Char.GetChar().moveStep = Char.GetChar().moveStep + 1;
                    Char.GetChar().velX = -Char.GetChar().baseSpeed;
                    if (Char.GetChar().moveStep > 5)
                    {
                        if (Char.GetChar().velY > 6)
                        {
                            Char.GetChar().status = 10;
                            Char.GetChar().moveStep = 0;
                            Char.GetChar().velY = 0;
                        }
                    }
                }
            }
        }
        if (Char.GetChar().status == 10)
        {
            GameCanvas.SetTitle("F14", 0);
            int idxA = Main.isPC ? 0x19 : 5;
            if (GameCanvas.boolArray_hfq[idxA])
            {
                GameCanvas.boolArray_hfq[idxA] = false;
                updateFireButton(false, true);
            }
            if (Char.GetChar().canFly)
            {
                if (Char.GetChar().cMP > 0)
                {
                    int idx2 = Main.isPC ? 0x15 : 2;
                    if (GameCanvas.boolArray_hfs[idx2])
                    {
                        focusAttackActive = false;
                        bool flushB = true;
                        if (Char.GetChar().cx == Char.GetChar().anchorX && Char.GetChar().cy == Char.GetChar().anchorY)
                        {
                            flushB = false;
                        }
                        else if (Res.tan(Char.GetChar().cx - Char.GetChar().anchorX) < 0x61 && Res.tan(Char.GetChar().cy - Char.GetChar().anchorY) < 0x19)
                        {
                            flushB = false;
                        }
                        if (flushB)
                        {
                            Service.GetInstance().petInfo();
                        }
                        Char.GetChar().velY = -10;
                        Char.GetChar().status = 3;
                        Char.GetChar().moveStep = 0;
                    }
                    int idx4 = Main.isPC ? 0x17 : 4;
                    if (!GameCanvas.boolArray_hfs[idx4])
                    {
                        int idx5 = Main.isPC ? 0x18 : 6;
                        if (GameCanvas.boolArray_hfs[idx5])
                        {
                            focusAttackActive = false;
                            if (Char.GetChar().cDir == -1)
                            {
                                Char.GetChar().cDir = 1;
                            }
                            else
                            {
                                Char.GetChar().velX = Char.GetChar().baseSpeed + 1;
                            }
                        }
                    }
                    else
                    {
                        focusAttackActive = false;
                        if (Char.GetChar().cDir == 1)
                        {
                            Char.GetChar().cDir = -1;
                        }
                        else
                        {
                            Char.GetChar().velX = ~Char.GetChar().baseSpeed;
                        }
                    }
                }
            }
        }
        else if (Char.GetChar().status == 7)
        {
            GameCanvas.SetTitle("F15", 0);
            int idxA = Main.isPC ? 0x19 : 5;
            if (GameCanvas.boolArray_hfq[idxA])
            {
                GameCanvas.boolArray_hfq[idxA] = false;
            }
            int idx4 = Main.isPC ? 0x17 : 4;
            if (GameCanvas.boolArray_hfs[idx4])
            {
                focusAttackActive = false;
                if (Char.GetChar().cDir != 1)
                {
                    Char.GetChar().velX = 2 - Char.GetChar().baseSpeed;
                }
                else
                {
                    Char.GetChar().cDir = -1;
                }
                goto endMove;
            }
            int idx5 = Main.isPC ? 0x18 : 6;
            if (GameCanvas.boolArray_hfs[idx5])
            {
                focusAttackActive = false;
                if (Char.GetChar().cDir == -1)
                {
                    Char.GetChar().cDir = 1;
                }
                else
                {
                    Char.GetChar().velX = Char.GetChar().baseSpeed - 2;
                }
            }
        }
        goto endMove;
    }
    else
    {
        focusAttackActive = false;
        GameCanvas.SetTitle("F12", 0);
        int idxA = Main.isPC ? 0x19 : 5;
        if (GameCanvas.boolArray_hfq[idxA])
        {
            GameCanvas.boolArray_hfq[idxA] = false;
            updateFireButton(false, true);
        }
        int idx4 = Main.isPC ? 0x17 : 4;
        bool bodyA = false;
        bool bodyB = false;
        if (GameCanvas.boolArray_hfs[idx4])
        {
            bodyA = true;
        }
        else if (GameCanvas.boolArray_hfs[1] && ku_hwj == null)
        {
            bodyA = true;
        }
        else if (GameCanvas.boolArray_hfs[Main.isPC ? 0x18 : 6])
        {
            bodyB = true;
        }
        else if (GameCanvas.boolArray_hfs[3] && ku_hwj == null)
        {
            bodyB = true;
        }
        if (bodyA)
        {
            if (Char.GetChar().cDir == 1)
            {
                Char.GetChar().cDir = -1;
            }
            else
            {
                Char.GetChar().velX = -Char.GetChar().baseSpeed;
            }
        }
        else if (bodyB)
        {
            if (Char.GetChar().cDir == -1)
            {
                Char.GetChar().cDir = 1;
            }
            else
            {
                Char.GetChar().velX = Char.GetChar().baseSpeed;
            }
        }
        int idx2 = Main.isPC ? 0x15 : 2;
        if (!GameCanvas.boolArray_hfs[idx2])
        {
            if (!GameCanvas.boolArray_hfs[1])
            {
                if (!GameCanvas.boolArray_hfs[3])
                {
                    goto endMove;
                }
            }
            if (ku_hwj != null)
            {
                goto endMove;
            }
        }
        if (Char.GetChar().canFly)
        {
            if (Char.GetChar().cMP > 0)
            {
                if (Char.GetChar().moveStep < 8)
                {
                    if (Char.GetChar().velY > -4)
                    {
                        Char.GetChar().moveStep = Char.GetChar().moveStep + 1;
                        Char.GetChar().velY = -7;
                    }
                }
            }
        }
    }
    endMove:
    GameCanvas.SetTitle("F17", 0);
    uint idxF = Main.isPC ? 0x16u : 8u;
    if (GameCanvas.boolArray_hfq[idxF])
    {
        if (GameCanvas.keyAsciiPress != 0x38)
        {
            GameCanvas.boolArray_hfq[idxF] = false;
            Char.GetChar().actionDelay = 0;
        }
    }
    if (GameCanvas.boolArray_hfq[10])
    {
        GameCanvas.boolArray_hfq[10] = false;
        loadInforBar();
    }
    GameCanvas.SetTitle("F20", 0);
    GameCanvas.clearKeyPressed();
    GameCanvas.SetTitle("F23", 0);
    justUsedSkill = false;
}

// RVA: 0x3B0330 Offset: 0x3AEF30 VA: 0x103B0330
public void checkClick() {
    if (!isCharging())
    {
        if (mh_ies != null && mh_ies.cmdYes != null && mh_ies.cmdYes.isPointerPressInside())
        {
            mh_ies.cmdYes.setType();
            return;
        }
        if (ku_hwj != null)
        {
            if (GameCanvas.isPointer((GameCanvas.w + charCellSize * -5) / 2, GameCanvas.h - 0x28, charCellSize * 5, charCellSize))
            {
                return;
            }
        }
        long now = mSystem.CurrentTimeMillis();
        if (lastClickTime != 0)
        {
            if (now - lastClickTime > 300)
            {
                lastClickTime = 0;
                GameCanvas.isPointerJustDown = false;
                if (!popupWasPainted)
                {
                    int x = GameCanvas.px + pointerCamX;
                    int y = GameCanvas.py + pointerCamY;
                    if (!clickBlocked && !hitTestPopup(x, y) && !checkClipTopChatPopUp(x, y))
                    {
                        handleClickMove(x, y, 0);
                    }
                    GameCanvas.isPointerClick = false;
                }
            }
        }
        if (GameCanvas.isPointerClick)
        {
            popupWasPainted = isPaintPopup();
            if (now - lastClickTime < 300)
            {
                lastClickTime = 0;
                handlePointerSelect();
            }
            else
            {
                lastClickTime = now;
                pointerCamX = camX;
                pointerCamY = camY;
            }
            GameCanvas.isPointerClick = false;
        }
    }
}

// RVA: 0x3B5290 Offset: 0x3B3E90 VA: 0x103B5290
public bool checkSingleClickEarly() {
    int num1;
    bool ch2;
  if (ku_hwj != null) {
    num1 = GameCanvas.w;
    ch2 = GameCanvas.isPointer((num1 + GameScr.charCellSize * -5) / 2, GameCanvas.h + -0x28, GameScr.charCellSize * 5, GameScr.charCellSize);
    return ch2;
  }
  return false;
}

// RVA: 0x3B2E90 Offset: 0x3B1A90 VA: 0x103B2E90
public void startFireMapEvent(bool a) {
    int var1;
    Effect var3;
  fireEventActive = 1 != 0;
  fireRefreshPending = 1 != 0;
  fireMapActive = a;
  if (a == false) {
    return;
  }
  Char ch1 = Char.GetChar();
  var1 = ch1.cx;
  Char ch2 = Char.GetChar();
  int cy2 = ch2.cy;
  var3 = null; // ALLOC
  var3 = new Effect(0x14, var1, cy2 + -0x4d, 2, 8, 1);
  EffecMn.addEff(var3);
  return;
}

// RVA: 0x3A7260 Offset: 0x3A5E60 VA: 0x103A7260
public void checkDoubleClick() {
    sbyte[] num1 = new sbyte[GameScr.keySkill.Length];
    for (int i = 0; i < GameScr.keySkill.Length; i++)
    {
        num1[i] = GameScr.keySkill[i] == null ? (sbyte)-1 : GameScr.keySkill[i].template.type;
    }
    Service.GetInstance().processServerData(num1);
}

// RVA: 0x3C49A0 Offset: 0x3C35A0 VA: 0x103C49A0
public void doDoubleClickToObj(mGraphics a) {
    if (platformType == 0)
    {
        return;
    }
    if (Char.GetChar().status == 0xe)
    {
        return;
    }
    Image img;
    if (mScreen.keyTouch == 5 || mScreen.keyMouse == 5)
    {
        img = dl_hvg;
    }
    else
    {
        img = dl_hvf;
    }
    int x = padBtnRightX;
    int y = padBtnRightY;
    a.DrawImageCentered(img, x + 0x14, y + 0x14, mGraphics.VCENTER | mGraphics.HCENTER);
    de_hwn.Paint(a);
    Image img2;
    if (mScreen.keyTouch == 0xd)
    {
        img2 = dl_hux;
    }
    else
    {
        img2 = dl_huw;
    }
    int x2 = padBtnMidX;
    int y2 = padBtnMidY;
    a.DrawImageCentered(img2, x2 + 0x14, y2 + 0x14, mGraphics.VCENTER | mGraphics.HCENTER);
    if (Main.isPC || GlassUiTheme.ShowMobileHotkeys)
    {
        foreach (AutoToggleButton btn in AutoController.instance.autoButtons)
        {
            btn.Draw(a);
        }
    }
}

// RVA: 0x3C4D90 Offset: 0x3C3990 VA: 0x103C4D90
public void startSpinWheel(string a, string b) {
    try {
    int len = a.Length;
    intArray_iew = new int[len];
    intArray_iex = new int[len];
    intArray_iey = new int[len];
    intArray_iez = new int[len];
    intArray_ifa = new int[len];
    for (int i = 0; i < len; i++)
    {
        intArray_iew[i] = short.Parse(a[i].ToString());
        intArray_iex[i] = Res.random_Am(0, 0xb);
        intArray_iey[i] = 1;
        intArray_ifa[i] = 0;
    }
    } catch (Exception) {
    }
    fnick = b;
    spinTimeLeft = 100;
    spinDigitIndex = 0;
    currXS = mSystem.CurrentTimeMillis();
    lastXS = currXS;
}

// RVA: 0x3B17A0 Offset: 0x3B03A0 VA: 0x103B17A0
public bool checkClipTopChatPopUp(int a, int b) {
    if (Equals(ds_hvy))
    {
        if (getNpcTask().mh_ies != null)
        {
            return false;
        }
    }
    if (ds_hvy.info.info == null)
    {
        return false;
    }
    if (ds_hvy.info.info.sender == null)
    {
        return false;
    }
    int x0 = ds_hvy.info.X - 0x28 + Res.tan(ds_hvy.bubbleX);
    int y0 = ds_hvy.info.Y + Res.tan(ds_hvy.bubbleY);
    int px = a - camX;
    int py = b - camY;
    if (px < x0 || x0 + 200 < px || py < y0 || ds_hvy.info.H + y0 < py)
    {
        return false;
    }
    ds_hvy.showDelay = 10;
    return true;
}

// RVA: 0x3B2310 Offset: 0x3B0F10 VA: 0x103B2310
public void checkAuto() {
    long now = mSystem.CurrentTimeMillis();
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x15 : 2] || GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4] || GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6] || GameCanvas.boolArray_hfq[1] || GameCanvas.boolArray_hfq[3])
    {
        autoFireState = 0;
        focusAttackActive = false;
    }
    int idxFire = Main.isPC ? 0x19 : 5;
    if (GameCanvas.boolArray_hfq[idxFire] && !isAnyFeatureOn())
    {
        if (autoFireState == 0)
        {
            if (now - lastFireKeyTime < 800 && isPaintUI())
            {
                bool toC4 = false;
                if (Char.GetChar().mobFocus == null)
                {
                    if (Char.GetChar().charFocus != null && Char.GetChar().EqualsChar(Char.GetChar().charFocus))
                    {
                        toC4 = true;
                    }
                }
                else
                {
                    toC4 = true;
                }
                if (toC4)
                {
                    Res.Log("toi day");
                    autoFireState = 10;
                    GameCanvas.boolArray_hfq[idxFire] = false;
                }
            }
        }
        else
        {
            autoFireState = 0;
            GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6] = false;
            GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4] = false;
        }
        lastFireKeyTime = now;
    }
    if (GameCanvas.gameTick % 5 == 0 && autoFireState >= 1)
    {
        if (Char.GetChar().eProtect == null)
        {
            bool skip = false;
            if (Char.GetChar().myskill != null)
            {
                if (Char.GetChar().myskill.template.isBuffToPlayer())
                {
                    return;
                }
                if (Char.GetChar().myskill.paintCanNotUseSkill)
                {
                    return;
                }
            }
            if (Char.GetChar().mobFocus == null || Char.GetChar().mobFocus.status == 1 || Char.GetChar().mobFocus.status == 0 || Char.GetChar().charFocus != null)
            {
                if (Char.GetChar().charFocus == null)
                {
                    skip = true;
                }
                else if (!Char.GetChar().EqualsChar(Char.GetChar().charFocus))
                {
                    skip = true;
                }
            }
            if (!skip)
            {
                if (Char.GetChar().myskill.paintCanNotUseSkill)
                {
                    return;
                }
                updateFireButton(false, true);
            }
        }
    }
    if (autoFireState > 1)
    {
        autoFireState = autoFireState - 1;
    }
}

// RVA: 0x3C7980 Offset: 0x3C6580 VA: 0x103C7980
public void paintRankTable(mGraphics a, int b, int c) {
    int h;
    if (GameScr.rankTableAlt == false) {
        int width = mFont.tahoma_7.GetTextWidth("#01 nnnnnnnnnnnn");
        int x0 = GameCanvas.w - width - 20;
        for (int i = 0; i < GameScr.rankRowCount; i++) {
            mFont font = mFont.tahoma_7_white;
            if (i == 0) {
                font = mFont.tahoma_7_red;
            } else if (i == 1) {
                font = mFont.tahoma_7_yellow;
            } else if (i == 2) {
                font = mFont.tahoma_7_blue;
            }
            if (i == GameScr.rankRowCount - 1) {
                font = mFont.tahoma_7_green;
            }
            string rowStr = (string)GameScr.ll_igk.Get(i);
            string[] parts = Res.SplitString(rowStr, "|", 0);
            int[] cols = new int[2];
            cols[1] = 18;
            for (int j = 0; j < 2; j++) {
                int y = mFont.tahoma_7.GetFontHeight() * i + c;
                font.drawStringBorder(a, parts[j], x0 + cols[j], y, 0, mFont.tahoma_7);
            }
        }
        GameCanvas.PaintShadow(a);
        GameScr.rankTableX = x0;
        GameScr.rankTableY = c;
        GameScr.rankTableWidth = width + 10;
        h = mFont.tahoma_7b_dark.GetFontHeight();
    } else {
        int[] cols = new int[4] { 0, 18, 80, 101 };
        int width = mFont.tahoma_7.GetTextWidth("#01 namec1000000 0001   00000");
        int x0 = GameCanvas.w - width - 20;
        for (int i = 0; i < GameScr.rankRowCount; i++) {
            string rowStr = (string)GameScr.ll_igk.Get(i);
            string[] parts = Res.SplitString(rowStr, "|", 0);
            mFont font = mFont.tahoma_7_white;
            if (i == 0) {
                font = mFont.tahoma_7_red;
            } else if (i == 1) {
                font = mFont.tahoma_7_yellow;
            } else if (i == 2) {
                font = mFont.tahoma_7_blue;
            }
            if (i == GameScr.rankRowCount - 1) {
                font = mFont.tahoma_7_green;
            }
            int y = mFont.tahoma_7_white.GetFontHeight() * i + c;
            for (int j = 0; j < cols.Length; j++) {
                font.drawStringBorder(a, parts[j], x0 + cols[j], y, 0, mFont.tahoma_7);
            }
        }
        GameScr.rankTableX = x0;
        GameScr.rankTableY = c;
        GameScr.rankTableWidth = width + 10;
        h = mFont.tahoma_7b_dark.GetFontHeight();
    }
    GameScr.rankTableHeight = h * 6;
    GameCanvas.PaintShadow(a);
}

// RVA: 0x3B3F20 Offset: 0x3B2B20 VA: 0x103B3F20
public void doUseHP() {
    if (Char.GetChar().itemFocus == null)
    {
        return;
    }
    if (Char.GetChar().cx < Char.GetChar().itemFocus.x)
    {
        Char.GetChar().cDir = 1;
    }
    else
    {
        Char.GetChar().cDir = -1;
    }
    int dx = Res.tan(Char.GetChar().cx - Char.GetChar().itemFocus.x);
    int dy = Res.tan(Char.GetChar().cy - Char.GetChar().itemFocus.y);
    if (dx < 0x29 && dy < 0x28)
    {
        GameCanvas.updateBG();
        GameCanvas.clearKeyPressed();
        if (Char.GetChar().itemFocus.template.id == 0x2a1)
        {
            showPickupItemDialog();
            return;
        }
        Service.GetInstance().openMenu(Char.GetChar().itemFocus.itemMapID);
        return;
    }
    Char.GetChar().eProtect = new MovePoint(Char.GetChar().itemFocus.x, Char.GetChar().itemFocus.y);
    Char.GetChar().endMovePointCommand = new Command(null, null, 0x1f42, null);
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
}

// RVA: 0x3A6520 Offset: 0x3A5120 VA: 0x103A6520
public void hideRongThanEff() {
  if (CreateCharScr.isCreateChar != false) {
    CreateCharScr.isCreateChar = 0 != 0;
    right = null;
    return;
  }
  return;
}

// RVA: 0x3C6C20 Offset: 0x3C5820 VA: 0x103C6C20
public static bool isSmallScreen() {
    return GameCanvas.w < 0x141;
}

// RVA: 0x3B4A40 Offset: 0x3B3640 VA: 0x103B4A40
public void SetSkill(Skill a) {
    Char num2;
  if (TileMap.mapID == 0x70 || TileMap.mapID == 0x71) {
    num2 = Char.GetChar();
    if (num2 == null) return;
    if (num2.cTypePk == '\0') {
      return;
    }
  }
  if (!canUseSelectedSkill()) {
    return;
  }
  selectedSkillSlot = unchecked((int)0xffffffff);
  if (a == null) {
    return;
  }
  Service svc = Service.GetInstance();
  svc.activeAccProtect((int)a.template.type);
  Char c = Char.GetChar();
  c.myskill = a;
  Char c2 = Char.GetChar();
  c2.updateChargeSkill();
  Char c3 = Char.GetChar();
  c3.gameScrFlag = true;
  autoFireState = 0;
  return;
}

// RVA: 0x3C6AC0 Offset: 0x3C56C0 VA: 0x103C6AC0
public static void SpawnEffect(int a, int b, int c, int d, int e, int f, int g, short h, SpriteEffect[] i, float j) {
    Effect_End num1;
  num1 = null; // ALLOC
  num1 = new Effect_End(a, b, c, d, e, f, (short)(g), (short)(h), i);
  num1.scale = j;
  GameScr.AddEffect(num1);
  return;
}

// RVA: 0x3B42F0 Offset: 0x3B2EF0 VA: 0x103B42F0
public bool isCharging() {
    if (!Char.GetChar().skillStateY && !Char.GetChar().isPunchKick && !Char.GetChar().skillStateZ && !Char.GetChar().isWaitMonkey)
    {
        return chargeBallActive;
    }
    return true;
}

// RVA: 0x3B86E0 Offset: 0x3B72E0 VA: 0x103B86E0
public static void removeCharWithEffect(int a) {
    int i = 0;
    while (true)
    {
        if (ll_hpz.Size() <= i)
        {
            AutoController.instance.RemoveById(a);
            return;
        }
        Char chr = (Char)ll_hpz.Get(i);
        if (chr != null && chr.cID == a)
        {
            if (!chr.isInvisiblez)
            {
                ServerEffect.addServerEffect(0x3c, chr.cx, chr.cy, 1);
            }
            ll_hpz.addElement(chr);
            i = i - 1;
        }
        i = i + 1;
    }
}

// RVA: 0x3B0B40 Offset: 0x3AF740 VA: 0x103B0B40
public bool isPointInRect(int a, int b, int c, int d, int e, int f) {
    return c <= a && a <= e + c && d <= b && b <= f + d;
}

// RVA: 0x3B4870 Offset: 0x3B3470 VA: 0x103B4870
public void doUseSkill(Skill a, bool b) {
    bool ch1;
    Char num2c;
    Service num2s;
  if (TileMap.mapID == 0x70 || TileMap.mapID == 0x71) {
    num2c = Char.GetChar();
    if (num2c == null) return;
    if (num2c.cTypePk == '\0') {
      return;
    }
  }
  num2c = Char.GetChar();
  if (num2c == null) return;
  ch1 = num2c.isAttacPlayerStatus();
  if (ch1 != false) {
    GameCanvas.debug("HERE", 0);
    SetSkill(a);
    return;
  }
  selectedSkillSlot = unchecked((int)0xffffffff);
  if (a == null) {
    return;
  }
  num2s = Service.GetInstance();
  num2s.activeAccProtect((int)a.template.type);
  num2c = Char.GetChar();
  num2c.myskill = a;
  updateFireButton(b, 1 != 0);
  return;
}




// RVA: 0x39C3E0 Offset: 0x39AFE0 VA: 0x1039C3E0 Slot: 5
public override void Paint(mGraphics a) {
    frameCounter = 0;
    if (!isPaintReady)
    {
        return;
    }
    GameCanvas.SetTitle("PA1", 1);
    if (fireCycleActive || (fireRefreshPending && ChatPopup.currChatPopup == null))
    {
        fireRefreshTick = fireRefreshTick + 1;
        bool runReset = fireRefreshTick < 0x1e ? GameCanvas.gameTick % 4 == 0 : fireRefreshTick >= 0x33 || GameCanvas.gameTick % 3 == 0;
        if (runReset)
        {
            if (fireRefreshPending)
            {
                fireRefreshPending = false;
                fireRefreshTick = 0;
                if (!fireEventActive)
                {
                    fireEffectActive = false;
                    EffecMn.RemoveEffect(0x11);
                    if (fireEffectAlt)
                    {
                        fireEffectAlt = false;
                        EffecMn.RemoveEffect(0x19);
                    }
                }
                else
                {
                    startFireEffect(fireX, fireY);
                }
            }
            preparePaintClip(a);
        }
    }
    GameCanvas.SetTitle("PA2", 1);
    GameCanvas.PaintMenu(a);
    if (fireEffectActive || urgentAnnouncement)
    {
        if (TileMap.bgID != 3)
        {
            if (!GameCanvas.lowGraphic)
            {
                a.DrawImagePart(dl_hyj, 0, 0, GameCanvas.w, GameCanvas.h);
            }
        }
    }
    GameCanvas.SetTitle("PA3", 1);
    if (shakeTicks < 1 || intArray_iad == null || intArray_iad.Length == 0 || intArray_iae == null || intArray_iae.Length == 0)
    {
        a.Translate(-GameScr.camX, -GameScr.camY);
    }
    else
    {
        a.Translate(intArray_iad[shakeTicks % intArray_iad.Length] - GameScr.camX, intArray_iae[shakeTicks % intArray_iae.Length] - GameScr.camY);
        shakeTicks = shakeTicks - 1;
    }
    if (chargeBallActive)
    {
        a.Translate(GameCanvas.gameTick % 3 == 0 ? 3 : -3, 0);
    }
    BackgroudEffect.PaintWater(a);
    EffecMn.paintLayer3(a);
    TileMap.PaintBackground(a);
    TileMap.Paint(a);
    for (int i = 0; i < ll_hpz.Size(); i++)
    {
        Char chr = (Char)ll_hpz.Get(i);
        if (chr != null && chr.hideShadow)
        {
            if (TileMap.mapID == 0x80)
            {
                chr.PaintAt(a, chr.cx, chr.cy, 0);
            }
        }
    }
    if (Char.GetChar().hideShadow)
    {
        if (TileMap.mapID == 0x80)
        {
            Char.GetChar().PaintAt(a, Char.GetChar().cx, Char.GetChar().cy, 0);
        }
    }
    paintBgItems(a, 2);
    if (Char.GetChar().cmdMenu != null)
    {
        if (GameCanvas.isTouch)
        {
            Image img = mScreen.keyTouch == 0x14 ? dl_hut : dl_huu;
            a.DrawImageCentered(img, Char.GetChar().cmdMenu.x + GameScr.camX, GameScr.camY + Char.GetChar().cmdMenu.y, mGraphics.VCENTER | mGraphics.HCENTER);
        }
    }
    GameCanvas.SetTitle("PA4", 1);
    GameCanvas.SetTitle("PA5", 1);
    BackgroudEffect.PaintBackground(a);
    EffectManager.lowEffects.Paint(a);
    for (int i = 0; i < Effect2.vEffectFeet.Size(); i++)
    {
        Effect2 ef = (Effect2)Effect2.vEffectFeet.Get(i);
        if (ef != null) ef.paint(a);
    }
    for (int i = 0; i < ll_hqe.Size(); i++)
    {
        Npc npc = (Npc)ll_hqe.Get(i);
        if (npc != null && npc.cHP > 0)
        {
            npc.paintReturnMarker(a);
        }
    }
    for (int i = 0; i < ll_hqe.Size(); i++)
    {
        Npc npc = (Npc)ll_hqe.Get(i);
        if (npc != null) npc.paint(a);
    }
    a.Translate(0, GameCanvas.transY);
    GameCanvas.SetTitle("PA7", 1);
    GameCanvas.SetTitle("PA8", 1);
    for (int i = 0; i < ll_hpz.Size(); i++)
    {
        Char chr;
        try
        {
            chr = (Char)ll_hpz.Get(i);
        }
        catch (Exception ex)
        {
            mSystem.println("Loi ham paint char gamesc: " + ex);
            continue;
        }
        if (chr == null)
        {
            continue;
        }
        if (GameCanvas.panel.isShow)
        {
            if (GameCanvas.panel.IsBusy())
            {
                continue;
            }
        }
        if (!chr.isShadown)
        {
            continue;
        }
        chr.paintReturnMarker(a);
    }
    Char.GetChar().paintReturnMarker(a);
    EffecMn.paintLayer4(a);
    for (int i = 0; i < ll_hqd.Size(); i++)
    {
        Mob mob = (Mob)ll_hqd.Get(i);
        if (mob != null) mob.Paint(a);
    }
    for (int i = 0; i < ll_hpz.Size(); i++)
    {
        Char chr;
        try
        {
            chr = (Char)ll_hpz.Get(i);
        }
        catch (Exception)
        {
            continue;
        }
        if (chr == null)
        {
            continue;
        }
        if (GameCanvas.panel.isShow)
        {
            if (GameCanvas.panel.IsBusy())
            {
                continue;
            }
        }
        chr.paint(a);
    }
    Char.GetChar().paint(a);
    if (Char.GetChar().skillPaintRandomPaint != null && Char.GetChar().getSkillPaintFrames() != null && Char.GetChar().skillPaintIndex < Char.GetChar().getSkillPaintFrames().Length)
    {
        Char.GetChar().paintSkillPaint(a);
        Char.GetChar().paintMountFront(a);
    }
    for (int i = 0; i < ll_hpz.Size(); i++)
    {
        Char chr;
        try
        {
            chr = (Char)ll_hpz.Get(i);
        }
        catch (Exception ex)
        {
            mSystem.println("Loi ham paint char gamescr: " + ex);
            continue;
        }
        if (chr == null)
        {
            continue;
        }
        if (GameCanvas.panel.isShow)
        {
            if (GameCanvas.panel.IsBusy())
            {
                continue;
            }
        }
        if (chr.skillPaintRandomPaint == null)
        {
            continue;
        }
        if (chr.getSkillPaintFrames() == null)
        {
            continue;
        }
        if (chr.skillPaintIndex >= chr.getSkillPaintFrames().Length)
        {
            continue;
        }
        chr.paintSkillPaint(a);
        chr.paintMountFront(a);
    }
    for (int i = 0; i < ll_hqa.Size(); i++)
    {
        ItemMap im = (ItemMap)ll_hqa.Get(i);
        if (im != null) im.paintAuraItemEff(a);
    }
    a.Translate(0, -GameCanvas.transY);
    GameCanvas.SetTitle("PA9", 1);
    paintSplashImages(a);
    GameCanvas.SetTitle("PA10", 1);
    GameCanvas.SetTitle("PA11", 1);
    GameCanvas.SetTitle("PA13", 1);
    paintEffects(a);
    paintBgItems(a, 3);
    for (int i = 0; i < ll_hqe.Size(); i++)
    {
        Npc npc = (Npc)ll_hqe.Get(i);
        if (npc != null) npc.PaintExtra(a);
    }
    EffecMn.paintLayer2(a);
    for (int i = 0; i < ll_hqe.Size(); i++)
    {
        Npc npc = (Npc)ll_hqe.Get(i);
        if (npc != null && npc.chatInfo != null)
        {
            npc.chatInfo.Paint(a, npc.cx, npc.cy - GameCanvas.transY - npc.ch, npc.cDir);
        }
    }
    for (int i = 0; i < ll_hpz.Size(); i++)
    {
        Char chr;
        try
        {
            chr = (Char)ll_hpz.Get(i);
        }
        catch (Exception)
        {
            continue;
        }
        if (chr == null || chr.chatInfo == null)
        {
            continue;
        }
        chr.chatInfo.Paint(a, chr.cx, chr.cy - chr.ch, chr.cDir);
    }
    if (Char.GetChar().chatInfo != null)
    {
        Char.GetChar().chatInfo.Paint(a, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch, Char.GetChar().cDir);
    }
    EffectManager.mid_2Effects.Paint(a);
    EffectManager.midEffects.Paint(a);
    BackgroudEffect.PaintStars(a);
    for (int i = 0; i < TileMap.ll_nqw.Size(); i++)
    {
        BgItem img = (BgItem)TileMap.ll_nqw.Get(i);
        if (img != null && img.idImage != -1 && img.layer > 3)
        {
            img.paint(a);
        }
    }
    PopUp.addPopUp(a);
    if (TileMap.mapID == 0x78)
    {
        if (percentMabu != 'd')
        {
            int num = percentMabu * mGraphics.getImageWidth(dl_hwe) / 100;
            a.DrawImageSimple(dl_hwe, TileMap.mapPixelWidth / 2 - mGraphics.getImageWidth(dl_hwe) / 2, 0xdc, 0);
            a.setClip(TileMap.mapPixelWidth / 2 - mGraphics.getImageWidth(dl_hwe) / 2, 0xdc, num, 10);
            a.DrawImageSimple(dl_hwb, TileMap.mapPixelWidth / 2 - mGraphics.getImageWidth(dl_hwe) / 2, 0xdc, 0);
            a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        }
        if (eventIntroActive)
        {
            eventIntroTick = eventIntroTick + 1;
            if (GameCanvas.gameTick % 3 == 0)
            {
                int rx = Res.random_Am(TileMap.mapPixelWidth / 2 - 0x32, TileMap.mapPixelWidth / 2 + 0x32);
                EffecMn.addEff(new Effect(0x13, rx, 0x154, 2, 1, -1));
            }
            if (GameCanvas.gameTick % 0xf == 0)
            {
                int rx = Res.random_Am(TileMap.mapPixelWidth / 2 - 5, TileMap.mapPixelWidth / 2 + 5);
                int ry = Res.random_Am(300, 0x140);
                EffecMn.addEff(new Effect(0x12, rx, ry, 2, 1, -1));
            }
            if (eventIntroTick == 100)
            {
                if (!chargeBallActive)
                {
                    SoundMn.GetInstance().radarClick();
                    chargeBallActive = true;
                    chargePower = 0;
                    chargeSpeed = 0;
                    chargeTargetX = TileMap.mapPixelWidth / 2 - GameScr.camX;
                    chargeTargetY = 300 - GameScr.camY;
                }
            }
            if (eventIntroTick == 0x6e)
            {
                eventIntroTick = 0;
                eventIntroActive = false;
            }
        }
    }
    BackgroudEffect.paintFog(a);
    bool anyLayer = true;
    for (int i = 0; i < BackgroudEffect.vBgEffect.Size(); i++)
    {
        BackgroudEffect layer = (BackgroudEffect)BackgroudEffect.vBgEffect.Get(i);
        if (layer != null && layer.typeEff == 0)
        {
            anyLayer = false;
        }
    }
    bool showClouds = mGraphics.zoomLevel > 1 && anyLayer;
    if (showClouds && !fireEffectActive)
    {
        int count = TileMap.mapPixelWidth / (mGraphics.getImageWidth(TileMap.image_nry) + 0x32);
        if (count < 1)
        {
            count = 1;
        }
        if (TileMap.tileSetId != 0x1c)
        {
            for (int i = 0; i < count; i++)
            {
                int x = (mGraphics.getImageWidth(TileMap.image_nry) + 0x32) * i + 100 - GameScr.camX / 2;
                if (GameScr.camX <= mGraphics.getImageWidth(TileMap.image_nry) + x)
                {
                    if (x <= GameCanvas.w + GameScr.camX)
                    {
                        int imgH = mGraphics.GetImageHeight(TileMap.image_nry);
                        if (GameScr.camY <= imgH - 0x14)
                        {
                            if (GameCanvas.h + GameScr.camY > -0x15)
                            {
                                a.DrawImageSimple(TileMap.image_nry, (mGraphics.getImageWidth(TileMap.image_nry) + 0x32) * i + 100 - GameScr.camX / 2, -0x14, 0);
                            }
                        }
                    }
                }
            }
        }
    }
    mSystem.paintBigNumbersAlt(a);
    GameCanvas.SetTitle("PA14", 1);
    GameCanvas.SetTitle("PA15", 1);
    GameCanvas.SetTitle("PA16", 1);
    openUIZone(a);
    GameCanvas.SetTitle("PA17", 1);
    if (!hideBattleBar && taskEventStage == 1 && !GameCanvas.panel.isShow)
    {
        paintTopHud(a);
    }
    a.Translate(-a.getClipY(), -a.GetTranslateX());
    a.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
    if (!hideBattleBar)
    {
        AutoController.instance.DrawHud(a);
        GameCanvas.SetTitle("PA21", 1);
        GameCanvas.SetTitle("PA18", 1);
        a.Translate(-a.getClipY(), -a.GetTranslateX());
        if (TileMap.mapID == 0x80 || TileMap.mapID == 0x7f)
        {
            if (typeActive != 0)
            {
                a.SetGray(0);
                a.FillRect(3, 0x58, 0x36, 8);
                a.SetGray(0xff0000);
                a.setClip(5, 0x5a, typeActive, 4);
                a.FillRect(5, 0x5a, 0x32, 4);
                a.setClip(0, 0, 3000, 3000);
                mFont.tahoma_7b_white.drawStringBorder(a, "Mabu", 0x1e, 0x62, 2, mFont.tahoma_7b_dark);
            }
        }
        if (!AutoFusionModule.instance.flagFusionByHp.value)
        {
            if (Char.GetChar().isBigForm)
            {
                Char.GetChar().dirTick = Char.GetChar().dirTick + 1;
                if (GameCanvas.gameTick % 3 == 0)
                {
                    a.SetGray(0xffffff);
                    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                }
                if (Char.GetChar().dirTick > 99)
                {
                    Char.GetChar().updateCharDeadFly();
                }
            }
            for (int i = 0; i < ll_hpz.Size(); i++)
            {
                Char chr;
                try
                {
                    chr = (Char)ll_hpz.Get(i);
                }
                catch (Exception)
                {
                    continue;
                }
                if (chr == null || !chr.isBigForm)
                {
                    continue;
                }
                if (!Char.IsMainChar(chr))
                {
                    continue;
                }
                chr.dirTick = chr.dirTick + 1;
                if (GameCanvas.gameTick % 3 == 0)
                {
                    a.SetGray(0xffffff);
                    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                }
                if (chr.dirTick >= 100)
                {
                    chr.updateCharDeadFly();
                }
            }
        }
        GameCanvas.SetTitle("PA19", 1);
        GameCanvas.SetTitle("PA20", 1);
        a.Translate(-a.getClipY(), -a.GetTranslateX());
        a.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
        paintSkillBar(a);
        GameCanvas.SetTitle("PA22", 1);
        a.Translate(-a.getClipY(), -a.GetTranslateX());
        a.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
        if (GameCanvas.isTouch && GameCanvas.isTouchControl)
        {
            paintEffect(a);
        }
        a.Translate(-a.getClipY(), -a.GetTranslateX());
        a.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
        paintScrollingAnnouncement(a);
        if (!GameCanvas.panel.isShow)
        {
            if (GameCanvas.currentDialog == null)
            {
                if (ChatPopup.currChatPopup == null && ChatPopup.serverChatPopUp == null)
                {
                    if (GameCanvas.currentScreen.Equals(GameScr.instance))
                    {
                        base.Paint(a);
                        if (mScreen.keyMouse == 1 && cmdMenu != null)
                        {
                            a.DrawImageSimple(ItemMap.imageFlare, cmdMenu.x + 7, cmdMenu.y + 0xf, 3);
                        }
                    }
                }
            }
        }
        a.Translate(-a.getClipY(), -a.GetTranslateX());
        a.setClip(0, -200, GameCanvas.w, GameCanvas.h + 200);
        int yOff;
        if (Char.vItemTime.Size() == 0)
        {
            yOff = 0;
        }
        else
        {
            yOff = entities.Size() * 0xc;
        }
        if (Char.GetChar().clan != null)
        {
            int cols = (GameCanvas.h - 0xa0) / 0xc;
            int rowA = 0;
            int rowB = 0;
            for (int i = 0; i < ll_hpz.Size(); i++)
            {
                Char chr = (Char)ll_hpz.Get(i);
                if (chr != null && chr.clanId != -1)
                {
                    if (chr.clanId == Char.GetChar().clan.ID)
                    {
                        if (chr.IsDead() && Char.GetChar().cx > chr.cx)
                        {
                            int budget = cols;
                            if (Char.vItemTime.Size() != 0)
                            {
                                budget = cols - entities.Size();
                            }
                            if (budget >= rowA)
                            {
                                mFont.tahoma_7_green.drawStringBorder(a, chr.currStrLevel, 0x14, yOff + rowA * 0xc + 0x58, mFont.LEFT, mFont.tahoma_7_grey);
                                chr.paintHpBar(a, 10, rowA * 0xc + 0x5f + yOff);
                                rowA = rowA + 1;
                            }
                        }
                        else if (chr.IsDead() && Char.GetChar().cx < chr.cx)
                        {
                            if (rowB <= cols)
                            {
                                mFont.tahoma_7_green.drawStringBorder(a, chr.currStrLevel, GameCanvas.w - 0x19, yOff + (rowB * 3 + 0x16) * 4, mFont.RIGHT, mFont.tahoma_7_grey);
                                chr.paintHpBar(a, GameCanvas.w - 0xf, rowB * 0xc + 0x5f + yOff);
                                rowB = rowB + 1;
                            }
                        }
                    }
                }
            }
        }
    }
    ChatTextField.Instance().Paint(a);
    if (hasNewNotice && cmdMenu != null)
    {
        if (!GameCanvas.panel.isShow)
        {
            if (GameCanvas.gameTick % 4 == 0)
            {
                a.DrawImageSimple(ItemMap.imageFlare, cmdMenu.x + 0xf, cmdMenu.y + 0x1e, mGraphics.HCENTER | mGraphics.BOTTOM);
            }
        }
    }
    if (chargeBallActive)
    {
        chargeSpeed = chargeSpeed + 5;
        if (chargePower > -1)
        {
            chargePower = chargePower + chargeSpeed;
        }
        Res.Log("x power= " + chargeTargetX.ToString());
        if (chargePower < 0)
        {
            chargePower = chargePower - 1;
            if (chargePower == -0x14)
            {
                chargeBallActive = false;
                chargePower = 0;
                chargeSpeed = 0;
            }
        }
        else
        {
            if (chargePower >= chargeTargetX && chargePower >= TileMap.mapPixelWidth)
            {
                chargePower = -1;
            }
            else if (0 < chargePower)
            {
                a.SetGray(0xffffff);
                if (!GameCanvas.lowGraphic)
                {
                    a.DrawThickLine(0, 0, GameCanvas.w, GameCanvas.h, 0, 0);
                }
                else
                {
                    a.FillRect(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }
            else
            {
                chargePower = -1;
            }
        }
    }
    if (cmdMenu != null)
    {
        if (mGraphics.zoomLevel == 1)
        {
            for (int i = 0; i < Char.vItemTime.Size(); i++)
            {
                ItemTime buff = (ItemTime)Char.vItemTime.Get(i);
                if (buff != null) buff.paint(a, cmdMenu.x + i * 0x18 + 0x20, 0x37);
            }
            for (int i = 0; i < entities.Size(); i++)
            {
                ItemTime buff = (ItemTime)entities.Get(i);
                int y = Char.vItemTime.Size() != 0 ? 100 : 0x2d;
                if (buff != null) buff.paintText(a, cmdMenu.x + 0x14, y + i * 10);
            }
        }
        else
        {
            for (int i = 0; i < Char.vItemTime.Size(); i++)
            {
                ItemTime buff = (ItemTime)Char.vItemTime.Get(i);
                if (buff != null) buff.paint(a, (ItemTime.staticInt_ith + 2) * i + cmdMenu.x + 0x14, 0x2b);
            }
            for (int i = 0; i < entities.Size(); i++)
            {
                ItemTime buff = (ItemTime)entities.Get(i);
                int y = Char.vItemTime.Size() != 0 ? 0x41 : 0x2d;
                if (buff != null) buff.paintText(a, cmdMenu.x + 0x14, y + i * 10);
            }
        }
    }
    paintSpinWheel(a);
    if (mResources.INDONESIA == 1)
    {
        mFont.tahoma_7b_white.drawStringBorder(a, NinjaUtil.getMoneys(mSystem.CurrentTimeMillis() - deltaTime), 10, GameCanvas.h - 0x41, 0, mFont.tahoma_7b_dark);
    }
    if (!string.IsNullOrEmpty(strFinish) && stringArray_ifo != null)
    {
        for (int i = 0; i < stringArray_ifo.Length; i++)
        {
            mFont.tahoma_7b_white.drawStringBorder(a, stringArray_ifo[i], 5, i * 0x12 + 0x55, 0, mFont.tahoma_7b_dark);
        }
    }
    int w2 = GameCanvas.hw;
    if (200 < w2)
    {
        w2 = 200;
    }
    paintBattleTeamBars(a, GameCanvas.w / 2, 0, w2);
    if (EffectManager.hiEffects != null)
    {
        EffectManager.hiEffects.Paint(a);
        if (mSystem.CurrentTimeMillis() < nCT_timeBallte)
        {
            if (TileMap.mapID == 0xaa)
            {
                if (ctBarActive)
                {
                    if (0 < ctMaxScore / 2)
                    {
                        try
                        {
                            paint_CT(a, GameCanvas.w / 2, 0, w2);
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
            }
        }
    }
        if (TileMap.mapID == 0xac)
        {
            string text = string.Concat(new string[5] { mResources.WAIT, "  ", waitCountA.ToString(), "/", waitCountB.ToString() });
            mFont.tahoma_7b_dark.drawString(a, string.Concat(new string[5] { mResources.WAIT, "  ", waitCountA.ToString(), "/", waitCountB.ToString() }), GameCanvas.w - 10, 0x28, 1);
        }
}

// RVA: 0x3B43E0 Offset: 0x3B2FE0 VA: 0x103B43E0
public void UseSkill(Skill a, bool b) {
    bool ch1;
  Char c1 = Char.GetChar();
  if (c1.autoRunning != false) {
    return;
  }
  if (isCharging()) {
    return;
  }
  Char c2 = Char.GetChar();
  if (c2 == null || (c2.taskMaint != null && c2.taskMaint.id < 2)) {
    return;
  }
  Char c3 = Char.GetChar();
  c3.myskill = a;
  if ((Skill_hze == a) || (Skill_hze == null)) {
    Char c4 = Char.GetChar();
    ch1 = c4.checkHaveMount();
    if (ch1 == false) {
      Char c5 = Char.GetChar();
      ch1 = c5.isAttacPlayerStatus();
      if (ch1 != false) {
        mSystem.println("use skill not focus");
        SetSkill(a);
        Skill_hze = a;
        return;
      }
      selectedSkillSlot = unchecked((int)0xffffffff);
      if (a == null || a.template == null) {
        return;
      }
      mSystem.println("only select skill");
      if (Skill_hze != a) {
        Service svc1 = Service.GetInstance();
        svc1.activeAccProtect((int)a.template.type);
      }
      Char c6 = Char.GetChar();
      if (c6.charFocus == null) {
        Char c7 = Char.GetChar();
        ch1 = c7.CanUseSkill();
        if (ch1 != false) {
          return;
        }
      }
      Char c8 = Char.GetChar();
      ch1 = c8.IsNpc();
      if (ch1 != false) {
        updateFireButton(b, 1 != 0);
        justUsedSkill = 1 != 0;
      }
      Skill_hze = a;
      return;
    }
    if (a != null && a.template != null) {
      mSystem.println(">>>use skill spec: " + a.template.type.ToString());
      Char.GetChar().SetState((short)a.template.type);
    }
  }
  else {
    if (a != null && a.template != null) {
      Service svc2 = Service.GetInstance();
      svc2.activeAccProtect((int)a.template.type);
    }
  }
  Skill_hze = a;
  selectedSkillSlot = unchecked((int)0xffffffff);
  GameScr gs1 = GameScr.getNpcTask();
  gs1.autoFireState = 0;
  return;
    LAB_103b485b:
    ;
}


// RVA: 0x3A6610 Offset: 0x3A5210 VA: 0x103A6610
public bool isAdvancedMap() {
    return 0x3e < TileMap.mapID;
}

// RVA: 0x3BF680 Offset: 0x3BE280 VA: 0x103BF680
public void sortSkill() {
    hudWidth = 0x54;
    hpBarW = 0x42;
    mpBarWidth = 0x3b;
    avatarSize = 0x34;
    hpBarHeight = 10;
    mountBarWidth = 0x3d;
    barRightX = screenWidth - 0x3d;
}

// RVA: 0x3A7B40 Offset: 0x3A6740 VA: 0x103A7B40
public void updateKeyTouchCapcha() {
    DataInputStream reader = null;
    try {
    reader = new DataInputStream(StorageUtil.ReadSBytes("NR_effect"));
    short count = reader.ReadShort();
    efs = new EffectCharPaint[count];
    for (int i = 0; i < count; i++)
    {
        efs[i] = new EffectCharPaint();
        efs[i].idEf = reader.ReadShort();
        efs[i].arrEfInfo = new EffectInfoPaint[reader.ReadSByte()];
        for (int j = 0; j < efs[i].arrEfInfo.Length; j++)
        {
            efs[i].arrEfInfo[j] = new EffectInfoPaint();
            efs[i].arrEfInfo[j].idImg = reader.ReadShort();
            efs[i].arrEfInfo[j].dx = reader.ReadSByte();
            efs[i].arrEfInfo[j].dy = reader.ReadSByte();
            if (i == 0x82 || i == 0x83)
            {
                efs[i].arrEfInfo[j].dy = efs[i].arrEfInfo[j].dy - 0xf;
            }
        }
    }
    } catch (Exception ex) {
    } finally {
        // Binary finally-helper 0x103992C0: reader.close(); its own
        // try/catch logs "Loi ham Eff: " + ex on Close failure.
        if (reader != null) { try { reader.close(); } catch (Exception ex) { mSystem.println("Loi ham Eff: " + ex.ToString()); } }
    }
}

// RVA: 0x3BF100 Offset: 0x3BDD00 VA: 0x103BF100
public static bool addSplashImage(int a, int b, int c) {
    uint idx = (uint)(intArray_ibx[0] != -1 ? 1 : 0);
    if (intArray_ibx[idx] != -1)
    {
        return false;
    }
    intArray_ibx[idx] = 0;
    intArray_ibz[idx] = c;
    intArray_ibv[idx] = a;
    intArray_ibw[idx] = b;
    return true;
}

// RVA: 0x3B93A0 Offset: 0x3B7FA0 VA: 0x103B93A0
public static void preparePaintClip(mGraphics a) {
    int num1;
    int num2;
  num1 = a.getClipY();
  num2 = a.GetTranslateX();
  a.Translate(-num1, -num2);
  a.setClip(0, unchecked((int)unchecked((int)0xffffff38)), GameCanvas.w, GameCanvas.h + 200);
  return;
}

// RVA: 0x3A73D0 Offset: 0x3A5FD0 VA: 0x103A73D0
public bool checkClickToCapcha() {
    for (int i = Char.GetChar().arrItemBag.Length - 1; i >= 0; i--)
    {
        if (Char.GetChar().arrItemBag[i] == null)
        {
            return false;
        }
    }
    return true;
}

// RVA: 0x3C2AF0 Offset: 0x3C16F0 VA: 0x103C2AF0
public void actionPerform(int a, object b) {
    Res.Log("PERFORM WITH ID = " + a.ToString());
    switch (a)
    {
        case 11000:
            GameCanvas.panel.doRada();
            GameCanvas.panel.show();
            return;
            break;
        case 0x2af9:
            Char.GetChar().removeBlindEff();
            return;
            break;
        case 0x2afa:
            GameCanvas.panel.closePanel();
            return;
            break;
        case 0x2b1e:
            openModMenu();
            return;
        case 0x2b31:
            Effect2.vEffect2Outside.removeAllElements();
            Effect2.vEffect2.removeAllElements();
            Npc npc = (Npc)b;
            if (npc.idItem == 0)
            {
                Service svc = Service.GetInstance();
                svc.confirmMenu((short)npc.template.npcTemplateId, (sbyte)GameCanvas.menu.menuSelectedItem);
                return;
            }
            else
            {
                if (GameCanvas.menu.menuSelectedItem != 0)
                {
                    return;
                }
                Service svc = Service.GetInstance();
                svc.openMenu(npc.idItem);
                return;
            }
            break;
        case 0x2b33:
            doUseSkill(onScreenSkill[selectedSkillSlot], false);
            center = null;
            return;
            break;
        case 2000:
            mh_ies = null;
            GameCanvas.CloseMenu();
            if (b == null)
            {
                Service svc = Service.GetInstance();
                svc.requestCharInfo(1, 3, -1);
                return;
            }
            else
            {
                Char chr = (Char)b;
                Service svc = Service.GetInstance();
                svc.requestCharInfo(1, 3, chr.cID);
                Service svc2 = Service.GetInstance();
                svc2.petInfo();
                return;
            }
            break;
        case 1:
        case 0x7d1:
        case 0x2ee1:
            GameCanvas.CloseMenu();
            return;
        case 0x7d2:
        case 0x7d8:
        case 0x2ee5:
            return;
        case 0x7d3:
            GameCanvas.CloseMenu();
            TopNotifyBanner.Start();
            {
                Service svc = Service.GetInstance();
                svc.requestCharInfo(0, 3, Char.GetChar().charFocus.cID);
                return;
            }
            break;
        case 0x7d4:
            GameCanvas.CloseMenu();
            {
                Service svc = Service.GetInstance();
                svc.requestCharInfo(0, 4, Char.GetChar().charFocus.cID);
                return;
            }
            break;
        case 0x7d5:
            GameCanvas.CloseMenu();
            mh_ies = null;
            if (b == null)
            {
                Service svc = Service.GetInstance();
                svc.requestCharInfo(1, 4, -1);
                return;
            }
            else
            {
                Char chr = (Char)b;
                Service svc = Service.GetInstance();
                svc.requestCharInfo(1, 4, chr.cID);
                return;
            }
            break;
        case 0x7d6:
            GameCanvas.CloseMenu();
            {
                Service svc = Service.GetInstance();
                svc.requestCharInfo(2, 4, Char.GetChar().charFocus.cID);
                return;
            }
            break;
        case 0x7d7:
            GameCanvas.CloseMenu();
            ServerConfig.dd_hmr.Exit();
            return;
            break;
        case 0x7d9:
            mh_ies = null;
            return;
        case 0x1f42:
            updateFireButton(false, true);
            GameCanvas.updateBG();
            GameCanvas.clearKeyPressed();
            return;
        case 0x2b3b:
            if (TileMap.zoneID == GameScr.itemInfoZoneId)
            {
                ds_hvx.HandleSystemMessage(mResources.ZONE_HERE, 0);
                return;
            }
            else
            {
                Service svc = Service.GetInstance();
                svc.requestItemInfo(GameScr.itemInfoZoneId, selectedItemId);
                TopNotifyBanner.Start();
                return;
            }
            break;
        case 0x2b67:
            {
                Char chr = Char.GetChar();
                if (chr.charFocus == null)
                {
                    return;
                }
                TopNotifyBanner.Start();
                if (GameCanvas.panel.vPlayerMenu.Size() < 1)
                {
                    Char chr2 = Char.GetChar();
                    if (chr2 == null)
                    {
                        break;
                    }
                    paintArrowPointToNPC(chr2.charFocus);
                }
                GameCanvas.panel.openPlayerMenu(Char.GetChar().charFocus);
                GameCanvas.panel.show();
                Service svc = Service.GetInstance();
                svc.addPartyCancel(Char.GetChar().charFocus.cID);
                Service svc2 = Service.GetInstance();
                svc2.sendThachDau(Char.GetChar().charFocus.cID);
                return;
            }
            break;
        case 0x2b68:
            if (b != null)
            {
                Char chr = (Char)b;
                Service svc = Service.GetInstance();
                svc.addFriendById(1, chr.cID);
                return;
            }
            break;
        case 0x2b69:
            if (b == null)
            {
                return;
            }
            {
                Char chr = (Char)b;
                Service svc = Service.GetInstance();
                svc.giaodich(0, chr.cID, -1, -1);
                return;
            }
            break;
        case 0x2b6a:
            mh_ies = null;
            GameCanvas.CloseMenu();
            if (b == null)
            {
                return;
            }
            {
                Char chr = (Char)b;
                Service svc = Service.GetInstance();
                svc.giaodich(1, chr.cID, -1, -1);
                return;
            }
            break;
        case 0x2b6b:
            {
                Char chr = Char.GetChar();
                if (chr.charFocus == null)
                {
                    return;
                }
                TopNotifyBanner.Start();
                Service svc = Service.GetInstance();
                svc.sendPlayerAction(Char.GetChar().charFocus.cID, (short)Char.GetChar().charFocus.focusEditValue);
                return;
            }
            break;
        case 0x2b70:
            {
            object[] arr = (object[])b;
            if (arr.Length != 0)
            {
                Skill skill = (Skill)arr[0];
                if (arr.Length > 1)
                {
                    int idx = int.Parse((string)arr[1], System.Globalization.NumberStyles.None);
                    for (int k = 0; k < onScreenSkill.Length; k++)
                    {
                        if (onScreenSkill[k] == skill)
                        {
                            onScreenSkill[k] = null;
                        }
                    }
                    if (idx < onScreenSkill.Length)
                    {
                        onScreenSkill[idx] = skill;
                        sbyte[] types = new sbyte[onScreenSkill.Length];
                        for (int k = 0; k < onScreenSkill.Length; k++)
                        {
                            types[k] = onScreenSkill[k] == null ? (sbyte)-1 : onScreenSkill[k].template.type;
                        }
                        Service svc = Service.GetInstance();
                        svc.processServerData(types);
                        return;
                    }
                }
            }
            }
            break;
        case 0x2b71:
            if (b != null)
            {
                object[] arr = (object[])b;
                if (arr.Length != 0)
                {
                    Skill skill = (Skill)arr[0];
                    if (arr.Length > 1)
                    {
                        int idx = int.Parse((string)arr[1], System.Globalization.NumberStyles.None);
                        for (int k = 0; k < keySkill.Length; k++)
                        {
                            if (keySkill[k] == skill)
                            {
                                keySkill[k] = null;
                            }
                        }
                        if (idx < keySkill.Length)
                        {
                            keySkill[idx] = skill;
                            sbyte[] types = new sbyte[keySkill.Length];
                            for (int k = 0; k < keySkill.Length; k++)
                            {
                                types[k] = keySkill[k] == null ? (sbyte)-1 : keySkill[k].template.type;
                            }
                            Service svc = Service.GetInstance();
                            svc.processServerData(types);
                            return;
                        }
                    }
                }
            }
            break;
        case 12000:
            {
                Service svc = Service.GetInstance();
                svc.clanAction(1, -1, null);
                return;
            }
            break;
        case 0x2ee2:
            GameCanvas.CloseMenu();
            {
            ClanObject pair = (ClanObject)b;
            Service svc = Service.GetInstance();
            svc.clanInviteAction(1, -1, pair.clanID, pair.code);
            mh_ies = null;
            return;
            }
            break;
        case 0x2ee3:
            {
                ClanObject pair = (ClanObject)b;
                GameCanvas.CloseMenu();
                Service svc = Service.GetInstance();
                svc.clanInviteAction(2, -1, pair.clanID, pair.code);
                mh_ies = null;
                return;
            }
            break;
        case 0x2ee4:
            {
                Skill skill = (Skill)b;
                doUseSkill(skill, true);
                mSystem.println(Char.GetChar());
                return;
            }
            break;
        case 0x2ee6:
            ServerConfig.dd_hmr.Exit();
            return;
            break;
        case 0x1adb1:
            GameCanvas.panel.doRada();
            GameCanvas.panel.show();
            return;
            break;
        case 2:
        case 0x1adb4:
            GameCanvas.menu.showMenu = false;
            return;
        case 0x1af2e:
            {
                Service svc = Service.GetInstance();
                svc.getQuayso();
                return;
            }
            break;
        case 0x1af2f:
            {
                Service svc = Service.GetInstance();
                svc.leaveClan();
                return;
            }
            break;
        case 0x1af37:
            {
                Service svc = Service.GetInstance();
                svc.clanInviteAction(0, Char.GetChar().charFocus.cID, -1, -1);
                return;
            }
            break;
        case 0xd8e1f:
            {
                Service svc = Service.GetInstance();
                svc.setPetStatus(5);
                GameCanvas.CloseMenu();
                return;
            }
            break;
    }
}

// RVA: 0x3B3C10 Offset: 0x3B2810 VA: 0x103B3C10
public void showPickupItemDialog() {
    int[][] grid = ds_hvx.intGrid_ikg;
    int[] row = grid[Char.GetChar().planet];
    Npc npc = new Npc(5, 0, -100, 100, 5, row[2]);
    string title = mResources.nhatvatpham;
    string[] strArr = new string[2];
    strArr[0] = mResources.YES;
    strArr[1] = mResources.NO;
    npc.idItem = 0x2a1;
    GameScr.getNpcTask();
    AutoMapEngine.instance.labels = strArr;
    MyVector vec = new MyVector();
    for (int i = 0; i < strArr.Length; i++)
    {
        vec.Add(new Command(strArr[i], 0x2b31, npc));
    }
    GameCanvas.menu.RefreshMenu(vec, 2);
    ChatPopup.Create(title, 100000, npc, 0x16bc);
}

// RVA: 0x3BC180 Offset: 0x3BAD80 VA: 0x103BC180
public void paintTopHud(mGraphics a) {
    preparePaintClip(a);
    bool skipElse = false;
    if (TileMap.mapID == 0x82)
    {
        if (GetMainChar() != null && GetFocusChar() != null)
        {
            skipElse = true;
            a.Translate(GameCanvas.w / 2 - 0x3e, 0);
            paintHpMpBarLeft(a, true, GetMainChar());
            a.Translate(0x41 - GameCanvas.w / 2, 0);
            paintHpMpBarRight(a, GetFocusChar());
            GetMainChar().PaintAt(a, 0x89, 0x19, 0);
            GetFocusChar().PaintAt(a, GameCanvas.w - 0x89, 0x19, 2);
        }
    }
    if (!skipElse)
    {
        bool gotoTail = false;
        if (isBagFull())
        {
            if (Char.GetChar().charFocus != null)
            {
                a.Translate(GameCanvas.w / 2 - 0x3e, 0);
                paintHpMpBarLeft(a, true, Char.GetChar().charFocus);
                a.Translate(0x41 - GameCanvas.w / 2, 0);
                paintHpMpBarRight(a, Char.GetChar());
                Char.GetChar().PaintAt(a, 0x89, 0x19, 0);
                Char.GetChar().charFocus.PaintAt(a, GameCanvas.w - 0x89, 0x19, 2);
                gotoTail = true;
            }
        }
        if (!gotoTail)
        {
            bool gotoMid = false;
            if (isTrainingBattle())
            {
                if (GameCanvas.w <= 0x140)
                {
                    paintHPBar_NEW(a, 1, 1, Char.GetChar());
                    gotoMid = true;
                }
            }
            if (!gotoMid)
            {
                if (ZoneInfoModule.instance.boolSettings[10].value)
                {
                    paintHpMpBarNew(a, true, Char.GetChar());
                }
                else
                {
                    paintHpMpBarLeft(a, true, Char.GetChar());
                    if (Char.GetChar().getOfflineWaypoint() == null)
                    {
                        if (Char.GetChar().getEnterWaypoint() != null)
                        {
                            string clanText = "<color=#002c2a>" + mResources.enter + "</color>";
                            mFont.tahoma_7_green2.drawString(a, clanText, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 8, mFont.CENTER);
                        }
                        else if (Char.GetChar().mobFocus == null)
                        {
                            if (Char.GetChar().npcFocus == null)
                            {
                                string text2;
                                if (Char.GetChar().charFocus == null)
                                {
                                    if (Char.GetChar().itemFocus == null)
                                    {
                                        string text = "<color=#002c2a>" + Char.GetChar().currStrLevel + "</color>";
                                        mFont.tahoma_7b_green2.drawString(a, text, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 9, mFont.CENTER);
                                        text2 = "<color=#002c2a>" + NinjaUtil.getDate2(Char.GetChar().cPower) + "</color>";
                                    }
                                    else
                                    {
                                        string text = "<color=#002c2a>" + Char.GetChar().itemFocus.template.name + "</color>";
                                        mFont.tahoma_7b_green2.drawString(a, text, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 9, mFont.CENTER);
                                        text2 = "<color=#002c2a>" + Char.GetChar().itemFocus.itemMapID.ToString() + "</color>";
                                    }
                                }
                                else
                                {
                                    string text = "<color=#002c2a>" + Char.GetChar().charFocus.currStrLevel + "</color>";
                                    mFont.tahoma_7b_green2.drawString(a, text, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 9, mFont.CENTER);
                                    text2 = "<color=#002c2a>" + NinjaUtil.getDate2(Char.GetChar().charFocus.cHP) + "</color>";
                                }
                                mFont.tahoma_7b_green2.drawString(a, text2, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 0x16, mFont.CENTER);
                            }
                            else
                            {
                                string[] arr = new string[5];
                                arr[0] = "<color=#002c2a>";
                                arr[1] = Char.GetChar().npcFocus.template.name;
                                arr[2] = " [";
                                arr[3] = Char.GetChar().npcFocus.template.npcTemplateId.ToString();
                                arr[4] = "]</color>";
                                string text = string.Concat(arr);
                                mFont.tahoma_7b_green2.drawString(a, text, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 9, mFont.CENTER);
                                if (Char.GetChar().npcFocus.template.npcTemplateId == 4)
                                {
                                    string[] arr2 = new string[5];
                                    arr2[0] = "<color=#002c2a>";
                                    arr2[1] = getNpcTask().kn_hwk.currPeas.ToString();
                                    arr2[2] = "/";
                                    arr2[3] = getNpcTask().kn_hwk.maxPeas.ToString();
                                    arr2[4] = "</color>";
                                    string text2 = string.Concat(arr2);
                                    mFont.tahoma_7b_green2.drawString(a, text2, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 0x16, mFont.CENTER);
                                }
                            }
                        }
                        else
                        {
                            if (Char.GetChar().mobFocus.GetSkill() != null)
                            {
                                string[] arr = new string[5];
                                arr[0] = "<color=#002c2a>";
                                arr[1] = Char.GetChar().mobFocus.GetSkill().name;
                                arr[2] = " [";
                                arr[3] = Char.GetChar().mobFocus.mobId.ToString();
                                arr[4] = "]</color>";
                                string text = string.Concat(arr);
                                mFont.tahoma_7b_green2.drawString(a, text, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 9, mFont.CENTER);
                            }
                            if (Char.GetChar().mobFocus.templateId != 0)
                            {
                                string text = "<color=#002c2a>" + NinjaUtil.getDate2(Char.GetChar().mobFocus.mp) + "</color>";
                                mFont.tahoma_7b_green2.drawString(a, text, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 0x16, mFont.CENTER);
                            }
                        }
                    }
                    else
                    {
                        string clanText = "<color=#002c2a>" + mResources.enter + "</color>";
                        mFont.tahoma_7_green2.drawString(a, clanText, hudWidth / 2, mGraphics.addYWhenOpenKeyBoard + 8, mFont.CENTER);
                    }
                }
            }
        }
    }
    int clipH = a.getClipY();
    int tx = a.GetTranslateX();
    a.Translate(-clipH, -tx);
    if (isBagFull() && 0 < vsCountdown)
    {
        long now = mSystem.CurrentTimeMillis();
        vsLastTick = now;
        if (now - vsSecondTick > 999)
        {
            vsSecondTick = mSystem.CurrentTimeMillis();
            vsCountdown = vsCountdown - 1;
        }
        string text = vsCountdown.ToString() + string.Empty;
        mFont.tahoma_7b_white.drawStringBorder(a, text, GameCanvas.w / 2, 0xd, 2, mFont.tahoma_7b_dark);
    }
    if (flareIconVisible)
    {
        a.DrawImageSimple(ItemMap.imageFlare, 0x28, 0x23, mGraphics.BOTTOM | mGraphics.HCENTER);
        flareTimer = flareTimer - 1;
        if (flareTimer < 0)
        {
            flareTimer = 0;
            flareIconVisible = false;
        }
    }
}

// RVA: 0x3BE630 Offset: 0x3BD230 VA: 0x103BE630
public static void addFlyText(string a, int b, int c, int d, int e, int f) {
    if (Main.isResBase)
    {
        switch (f)
        {
            case 100:
            case 0x66:
            case 0x69:
                f = mFont.RED;
                break;
            case 0x65:
            case 0x68:
                f = mFont.YELLOW;
                break;
            case 0x67:
                f = mFont.MP;
                break;
            case 0x6a:
                f = mFont.GREEN;
                break;
            case 0x6b:
                f = mFont.MISS;
                break;
        }
    }
    int slot = 0;
    while (intArray_ibs[slot] != -1)
    {
        slot = slot + 1;
        if (4 < slot)
        {
            return;
        }
    }
    intArray_ibt[slot] = f;
    stringArray_ibm[slot] = a;
    intArray_ibn[slot] = b;
    intArray_ibo[slot] = c;
    intArray_ibq[slot] = d;
    intArray_ibr[slot] = e < 0 ? -5 : 5;
    intArray_ibs[slot] = 0;
    intArray_ibu[slot] = 0;
    intArray_ibp[slot] = 0xc;
    for (int j = 0; j < 5; j++)
    {
        if (intArray_ibs[j] != -1 && slot != j)
        {
            if (intArray_ibr[slot] < 0)
            {
                if (Res.tan(intArray_ibn[slot] - intArray_ibn[j]) < 0x19)
                {
                    if (intArray_ibp[slot] == intArray_ibp[j])
                    {
                        intArray_ibp[slot] = intArray_ibp[slot] + 0xc;
                    }
                }
            }
        }
    }
}

// RVA: 0x3B6C00 Offset: 0x3B5800 VA: 0x103B6C00
public void checkMouseChat() {
    if (spinTimeLeft == 0)
    {
        return;
    }
    currXS = mSystem.CurrentTimeMillis();
    if (currXS - lastXS > 1000)
    {
        lastXS = mSystem.CurrentTimeMillis();
        spinFrameTick = spinFrameTick + 1;
    }
    if (spinFrameTick < 0x15)
    {
        if (intArray_iew.Length - 1 < spinDigitIndex)
        {
            spinTimeLeft = spinTimeLeft - 1;
            if (spinTimeLeft == 0)
            {
                strFinish = string.Empty;
                ds_hvx.HandleSystemMessage(fnick, 0);
            }
            return;
        }
        if (spinDigitIndex < intArray_iex.Length)
        {
            if (intArray_iey[spinDigitIndex] == 0xf)
            {
                if (intArray_iex[spinDigitIndex] == intArray_iew[spinDigitIndex] - 1)
                {
                    intArray_ifa[spinDigitIndex] = 10;
                }
                if (intArray_iex[spinDigitIndex] == intArray_iew[spinDigitIndex])
                {
                    intArray_iey[spinDigitIndex] = -1;
                    spinDigitIndex = spinDigitIndex + 1;
                }
            }
            else
            {
                if (GameCanvas.gameTick % 5 == 0)
                {
                    intArray_iey[spinDigitIndex] = intArray_iey[spinDigitIndex] + 1;
                }
            }
        }
        for (int j = 0; j < intArray_iew.Length; j++)
        {
            if (intArray_iey[j] != -1)
            {
                intArray_iez[j] = intArray_iez[j] + 1;
                if (intArray_ifa[j] + intArray_iey[j] < intArray_iez[j])
                {
                    intArray_iez[j] = 0;
                    intArray_iex[j] = intArray_iex[j] + 1;
                    if (9 < intArray_iex[j])
                    {
                        intArray_iex[j] = 0;
                    }
                }
            }
        }
    }
    else
    {
        int j = 0;
        while (true)
        {
            if (intArray_iew.Length <= j)
            {
                spinTimeLeft = spinTimeLeft - 1;
                if (spinTimeLeft != 0)
                {
                    return;
                }
                strFinish = string.Empty;
                ds_hvx.HandleSystemMessage(fnick, 0);
                spinFrameTick = 0;
                return;
            }
            intArray_iex[j] = intArray_iew[j];
            j = j + 1;
        }
    }
}

// RVA: 0x3C5680 Offset: 0x3C4280 VA: 0x103C5680
public void paintBattleTeamBars(mGraphics a, int b, int c, int d) {
    if (dt_ifq != null && !hideBattleBar && taskEventStage == 1 && !GameCanvas.panel.isShow && isTrainingBattle())
    {
        if (d < da_ifs.frameWidth + da_ifr.frameWidth * 4)
        {
            d = da_ifs.frameWidth + da_ifr.frameWidth * 4;
        }
        if (GameCanvas.w - d / 2 < b)
        {
            b = GameCanvas.w - d / 2;
        }
        if (b < d / 2 + 10 + mGraphics.getImageWidth(dl_ifv))
        {
            b = d / 2 + 10 + mGraphics.getImageWidth(dl_ifv);
        }
        int barH = da_ifr.frameHeight;
        int baseY = mGraphics.GetImageHeight(dl_ifu) / 2 + barH + c + 2;
        int segFull = da_ifs.frameWidth;
        int half = d / 2 - segFull / 2;
        int left_arg = b - d / 2;
        int right_arg = segFull / 2 + b;
        int rem = half - da_ifr.frameWidth;
        int seg = da_ifr.frameWidth;
        if (seg <= 0)
        {
            return;
        }
        int count = rem / seg;
        if (rem % seg > 0)
        {
            count++;
        }
        for (int i = 0; i < count; i++)
        {
            int off1 = i < count - 1 ? seg * i + seg : rem;
            da_ifr.Paint(1, off1 + left_arg, c + 3, 0, 0, a);
            int off2 = i < count - 1 ? seg * i : rem - seg;
            da_ifr.Paint(1, off2 + right_arg, c + 3, 0, 0, a);
        }
        da_ifr.Paint(0, left_arg, c + 3, 2, 0, a);
        da_ifr.Paint(0, rem + right_arg, c + 3, 0, 0, a);
        if (0 < dt_ifq.pointTeam1 && dt_ifq.maxPoint > 0)
        {
            int hpVal = dt_ifq.color_1;
            int fill = dt_ifq.pointTeam1 * half / dt_ifq.maxPoint;
            int f0 = fill < 0 ? 0 : fill;
            int fw = f0 <= half ? f0 : half;
            a.setClip(left_arg - fw + half, c + 3, fw, barH);
            for (int i = 0; i < count; i++)
            {
                int off = i < count - 1 ? seg * i + seg : rem;
                da_ifr.Paint(hpVal == 4 ? 5 : 3, off + left_arg, c + 3, 0, 0, a);
            }
            da_ifr.Paint(hpVal == 4 ? 4 : 2, left_arg, c + 3, 2, 0, a);
            GameCanvas.PaintShadow(a);
        }
        if (0 < dt_ifq.pointTeam2 && dt_ifq.maxPoint > 0)
        {
            int mpVal = dt_ifq.color_2;
            int fill = dt_ifq.pointTeam2 * half / dt_ifq.maxPoint;
            int f0 = fill < 0 ? 0 : fill;
            int fw = f0 <= half ? f0 : half;
            a.setClip(right_arg, c + 3, fw, barH);
            for (int i = 0; i < count; i++)
            {
                int off = i < count - 1 ? seg * i : rem - seg;
                da_ifr.Paint(mpVal == 4 ? 5 : 3, off + right_arg, c + 3, 0, 0, a);
            }
            da_ifr.Paint(mpVal == 4 ? 4 : 2, rem + right_arg, c + 3, 0, 0, a);
            GameCanvas.PaintShadow(a);
        }
        da_ifs.Paint(0, b - segFull / 2, c, 0, 0, a);
        string money = mSystem.getTimeCountDown(dt_ifq.timeStart, dt_ifq.timeSecond, true, false);
        int fh = mFont.tahoma_7b_green2.GetFontHeight();
        mFont.tahoma_7b_yellow.drawString(a, money, b + 1, da_ifs.frameHeight / 2 - fh / 2 + c, 2);
        mFont fontA = Panel.CreateKr(dt_ifq.color_1, 1);
        fontA.drawString(a, dt_ifq.nameTeam1, b - 5, baseY + 5, 1);
        mFont fontB = Panel.CreateKr(dt_ifq.color_2, 1);
        fontB.drawString(a, dt_ifq.nameTeam2, b + 5, baseY + 5, 0);
        if (dt_ifq.type_PB != 0)
        {
            int y2 = barH / 2 + c - 2;
            string s1 = string.Empty + dt_ifq.pointTeam1.ToString();
            mFont.bigNumber_While.drawString(a, s1, half / 2 + left_arg, y2, 2);
            string s2 = string.Empty + dt_ifq.pointTeam2.ToString();
            mFont.bigNumber_While.drawString(a, s2, half / 2 + right_arg, y2, 2);
        }
        a.DrawImageSimple(dl_ift, b, da_ifs.frameHeight + c + 2, 3);
        if (dt_ifq.type_PB != 0)
        {
            return;
        }
        SpawnEffectEx(a, dt_ifq.maxLife, dt_ifq.color_1, dt_ifq.lifeTeam1, b - 0xd, dt_ifq.color_2, dt_ifq.lifeTeam2, b + 0xd, baseY);
        return;
    }
}

// RVA: 0x3C01F0 Offset: 0x3BEDF0 VA: 0x103C01F0
public bool isAnyFeatureOn() {
    return featureFlag07 || featureFlag10 || featureFlag11 || featureFlag26 || featureFlag12 || featureFlag13 || featureFlag14 || featureFlag15 || featureFlag16 || featureFlag17 || featureFlag18 || featureFlag19 || featureFlag20 || featureFlag21 || featureFlag22 || featureFlag23 || featureFlag24 || featureFlag25 || featureFlag27 || featureFlag28 || featureFlag29 || featureFlag30 || featureFlag31 || featureFlag32 || featureFlag36 || featureFlag34 || featureFlag35 || featureFlag38 || chatVipEnabled || featureFlag39 || featureFlag03 || featureFlag41 || featureFlag04 || featureFlag02 || featureFlag05 || featureFlag06 || featureFlag37 || autoCrackBallOn;
}

// RVA: 0x3C0790 Offset: 0x3BF390 VA: 0x103C0790
public bool isUiBusy() {
  if (GameCanvas.isTouchControl == false) {
    mScreen cs = GameCanvas.currentScreen;
    GameScr task = GameScr.getNpcTask();
    if (cs == task) {
      return true;
    }
  }
  if (GameCanvas.isTouch != false) {
    ChatTextField tf = ChatTextField.Instance();
    if (tf != null && (tf.isShow == false) && (TopNotifyBanner.visible == false)) {
      if (GameCanvas.currentDialog == null) {
        if (ChatPopup.currChatPopup == null) {
          Menu mn = GameCanvas.menu;
          if (mn != null && mn.showMenu == false) {
            Panel pn = GameCanvas.panel;
            if (pn != null && (pn.isShow == false) && !isAnyFeatureOn()) {
              return false;
            }
          }
        }
      }
    }
  }
  return true;
}


// RVA: 0x3A9190 Offset: 0x3A7D90 VA: 0x103A9190
public void LoadSkillFx() {
    DataInputStream reader = null;
    try {
    reader = new DataInputStream(StorageUtil.ReadSBytes("NR_skill"));
    short count = reader.ReadShort();
    if (SkillRegistry.skillList != null)
    {
        sks = new SkillPaint[SkillRegistry.skillList.Size()];
        for (int i = 0; i < count; i++)
        {
            short id = reader.ReadShort();
            short idx = id == 0x457 ? (short)(count - 1) : id;
            sks[idx] = new SkillPaint();
            sks[idx].id = idx;
            sks[idx].effectHappenOnMob = reader.ReadShort();
            if (sks[idx].effectHappenOnMob < 1)
            {
                sks[idx].effectHappenOnMob = 0x50;
            }
            sks[idx].numEff = reader.ReadSByte();
            sbyte n1 = reader.ReadSByte();
            sks[idx].skillStand = new SkillInfoPaint[n1];
            for (int j = 0; j < sks[idx].skillStand.Length; j++)
            {
                sks[idx].skillStand[j] = new SkillInfoPaint();
                sks[idx].skillStand[j].status = reader.ReadSByte();
                sks[idx].skillStand[j].effS0Id = reader.ReadShort();
                sks[idx].skillStand[j].e0dx = reader.ReadShort();
                sks[idx].skillStand[j].e0dy = reader.ReadShort();
                sks[idx].skillStand[j].effS1Id = reader.ReadShort();
                sks[idx].skillStand[j].e1dx = reader.ReadShort();
                sks[idx].skillStand[j].e1dy = reader.ReadShort();
                sks[idx].skillStand[j].effS2Id = reader.ReadShort();
                sks[idx].skillStand[j].e2dx = reader.ReadShort();
                sks[idx].skillStand[j].e2dy = reader.ReadShort();
                sks[idx].skillStand[j].arrowId = reader.ReadShort();
                sks[idx].skillStand[j].adx = reader.ReadShort();
                sks[idx].skillStand[j].ady = reader.ReadShort();
            }
            sbyte n2 = reader.ReadSByte();
            sks[idx].skillfly = new SkillInfoPaint[n2];
            for (int j = 0; j < sks[idx].skillfly.Length; j++)
            {
                sks[idx].skillfly[j] = new SkillInfoPaint();
                sks[idx].skillfly[j].status = reader.ReadSByte();
                sks[idx].skillfly[j].effS0Id = reader.ReadShort();
                sks[idx].skillfly[j].e0dx = reader.ReadShort();
                sks[idx].skillfly[j].e0dy = reader.ReadShort();
                sks[idx].skillfly[j].effS1Id = reader.ReadShort();
                sks[idx].skillfly[j].e1dx = reader.ReadShort();
                sks[idx].skillfly[j].e1dy = reader.ReadShort();
                sks[idx].skillfly[j].effS2Id = reader.ReadShort();
                sks[idx].skillfly[j].e2dx = reader.ReadShort();
                sks[idx].skillfly[j].e2dy = reader.ReadShort();
                sks[idx].skillfly[j].arrowId = reader.ReadShort();
                sks[idx].skillfly[j].adx = reader.ReadShort();
                sks[idx].skillfly[j].ady = reader.ReadShort();
            }
        }
    }
    } catch (Exception ex) {
        mSystem.println("Loi ham readSkill: " + ex.ToString());
    } finally {
        // Binary finally-helper 0x10399060: reader.close() with its own
        // try/catch (close failures swallowed).
        if (reader != null) { try { reader.close(); } catch (Exception ex) { mSystem.println("Loi ham readskill: " + ex.ToString()); } }
    }
}

// RVA: 0x3AFC30 Offset: 0x3AE830 VA: 0x103AFC30
public void setCharJumpAtt() {
    if (platformType == 1)
    {
        return;
    }
    if (de_hwn.IsHeld())
    {
        return;
    }
    Char.GetChar().cmtoChar = true;
    if (smallPadLayout)
    {
        return;
    }
    if (GameCanvas.isPointerJustDown)
    {
        GameCanvas.isPointerJustDown = false;
        skillTouchLatch = true;
        dragTickCount = 0;
        dragStartX = GameCanvas.px;
        lastPointerX = GameCanvas.px;
        dragStartY = GameCanvas.py;
        lastPointerY = GameCanvas.py;
    }
    if (!skillTouchLatch)
    {
        return;
    }
    int dx = GameCanvas.px - lastPointerX;
    int dy = GameCanvas.py - lastPointerY;
    if (!isDragging)
    {
        if (Res.tan(GameCanvas.px - dragStartX) >= 0x10 || Res.tan(GameCanvas.py - dragStartY) >= 0x10)
        {
            isDragging = true;
        }
    }
    lastPointerX = GameCanvas.px;
    dragTickCount = dragTickCount + 1;
    lastPointerY = GameCanvas.py;
    if (isDragging)
    {
        Char.GetChar().cmtoChar = false;
        camX = camX - dx;
        camY = camY - dy;
        if (camX < 0x18)
        {
            int t = (0x18 - camX) / 3;
            if (t != 0)
            {
                camX = (camX - dx / t) + dx;
            }
        }
        if (camX < 0x18)
        {
            camX = 0x18;
        }
        if (camMaxX < camX)
        {
            int t = (camX - camMaxX) / 3;
            if (t != 0)
            {
                camX = (camX - dx / t) + dx;
            }
        }
        if (camMaxX < camX)
        {
            camX = camMaxX;
        }
        if (camY < 0)
        {
            int t = camY / -3;
            if (t != 0)
            {
                camY = (camY - dy / t) + dy;
            }
        }
        if (camY < 0)
        {
            camY = 0;
        }
        if (camMaxY < camY)
        {
            camY = camMaxY;
        }
        camDestX = camX;
        camDestY = camY;
    }
    if (skillTouchLatch)
    {
        if (GameCanvas.isPointerClick)
        {
            skillTouchLatch = false;
            isDragging = false;
            if (Res.tan(GameCanvas.px - dragStartX) < 0x10 && Res.tan(GameCanvas.py - dragStartY) < 0x10)
            {
                return;
            }
            GameCanvas.isPointerClick = false;
        }
    }
}

// RVA: 0x3B7400 Offset: 0x3B6000 VA: 0x103B7400
public void paintBgItems(mGraphics a, int b) {
    for (int i = 0; i < TileMap.ll_nqw.Size(); i++)
    {
        BgItem img = (BgItem)TileMap.ll_nqw.Get(i);
        if (img.idImage != -1 && img.layer == b)
        {
            img.paint(a);
        }
    }
}

// RVA: 0x3C2600 Offset: 0x3C1200 VA: 0x103C2600
public void showCharRequestDialog(int a, int b, string c, sbyte d) {
    Char chr = GetCharById(a);
    if (chr != null)
    {
        int id;
        if (d == 3)
        {
            id = 2000;
        }
        else if (d == 4)
        {
            id = 0x7d5;
        }
        else
        {
            return;
        }
        Command cmd1 = new Command(mResources.OK, id, chr);
        Command cmd2 = new Command(mResources.CLOSE, 0x7d9, chr);
        ShowDialog(c, cmd1, cmd2);
    }
}

// RVA: 0x3B8A20 Offset: 0x3B7620 VA: 0x103B8A20
public static Npc GetSmallFont() {
    for (int i = 0; ; i++)
    {
        if (ll_hqe.Size() <= i)
        {
            return null;
        }
        Npc npc = (Npc)ll_hqe.Get(i);
        if (npc.template.npcTemplateId == GetServerType())
        {
            return npc;
        }
    }
}

// RVA: 0x3C1900 Offset: 0x3C0500 VA: 0x103C1900
public void updateOpen() {
    GameCanvas.panel.doRada();
    GameCanvas.panel.show();
}

// RVA: 0x3A75C0 Offset: 0x3A61C0 VA: 0x103A75C0
public void initCreateCommand() {
    DataInputStream reader = null;
    try {
    reader = new DataInputStream(StorageUtil.ReadSBytes("NR_part"));
    short count = reader.ReadShort();
    parts = new BodyPartSet[count];
    for (int i = 0; i < count; i++)
    {
        sbyte b = reader.ReadSByte();
        parts[i] = new BodyPartSet(b, i);
        for (int j = 0; j < parts[i].entries_mjb.Length; j++)
        {
            parts[i].entries_mjb[j] = new PartImage();
            parts[i].entries_mjb[j].id = reader.ReadShort();
            parts[i].entries_mjb[j].dx = reader.ReadSByte();
            parts[i].entries_mjb[j].dy = reader.ReadSByte();
        }
    }
    } catch (Exception ex) {
        UnityEngine.Debug.Log("LOI TAI readPart " + ex);
    } finally {
        // Binary finally-helper 0x10399520: reader.close() with its own
        // try/catch logging "LOI TAI readPart 2" + ex.StackTrace on Close failure.
        if (reader != null) { try { reader.close(); } catch (Exception ex) { mSystem.println("LOI TAI readPart 2" + ex.StackTrace); } }
    }
}

// RVA: 0x3C50B0 Offset: 0x3C3CB0 VA: 0x103C50B0
public void showScrollingAnnouncement(string a) {
    if (!announcementActive)
    {
        announcementWidth = mFont.tahoma_7b_yellowSmall.GetTextWidth(a);
        announcementX = GameCanvas.w;
        announcementActive = true;
    }
    if (a.StartsWith("!"))
    {
        a = a.Substring(1, a.Length);
        urgentAnnouncement = true;
    }
    BossNotificationModule.instance.SearchBoss(a);
    ll_iet.Add(a);
    return;
}

// RVA: 0x3C6A10 Offset: 0x3C5610 VA: 0x103C6A10
public static void SpawnEffectOn(int a, int b, int c, Char d, SpriteEffect e, int f, short g, short h, float i) {
    Char var1;
    Effect_End var2;
  var1 = d.isInEnterOfflinePoint();
  var2 = null; // ALLOC
  var2 = new Effect_End(a, b, c, var1, e, f, (short)(g), (short)(h), i);
  GameScr.AddEffect(var2);
  return;
}

// RVA: 0x3A8180 Offset: 0x3A6D80 VA: 0x103A8180
public void checkCharFocus() {
    DataInputStream reader = null;
    try {
    reader = new DataInputStream(StorageUtil.ReadSBytes("NR_arrow"));
    short count = reader.ReadShort();
    arrs = new FrameData[count];
    for (int i = 0; i < count; i++)
    {
        arrs[i] = new FrameData();
        arrs[i].arrowId = reader.ReadShort();
        arrs[i].frameTable[0] = reader.ReadShort();
        arrs[i].frameTable[1] = reader.ReadShort();
        arrs[i].frameTable[2] = reader.ReadShort();
    }
    } catch (Exception) {
    } finally {
        // Binary finally-helper 0x103993F0: reader.close() with its own
        // try/catch (close failures logged as "Loi ham readArrow: " + ex).
        if (reader != null) { try { reader.close(); } catch (Exception ex) { mSystem.println("Loi ham readArrow: " + ex.ToString()); } }
    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void loadDataHook(sbyte[] a) { }

// RVA: 0x3A70F0 Offset: 0x3A5CF0 VA: 0x103A70F0
public void updateXoSo() {
    sbyte[] arr = new sbyte[onScreenSkill.Length];
    for (int i = 0; i < onScreenSkill.Length; i++)
    {
        arr[i] = onScreenSkill[i] == null ? (sbyte)-1 : onScreenSkill[i].template.type;
    }
    Service.GetInstance().processServerData(arr);
}

// RVA: 0x3B7140 Offset: 0x3B5D40 VA: 0x103B7140
public void paintEffects(mGraphics a) {
    for (int i = 0; i < Effect2.vEffect2.Size(); i++)
    {
        Effect2 e = (Effect2)Effect2.vEffect2.Get(i);
        if (e != null && !(e is ChatPopup))
        {
            e.paint(a);
        }
    }
    if (!GameCanvas.lowGraphic)
    {
        for (int i = 0; i < Effect2.vAnimateEffect.Size(); i++)
        {
            Effect2 e = (Effect2)Effect2.vAnimateEffect.Get(i);
            e.paint(a);
        }
    }
    for (int i = 0; i < Effect2.vEffect2Outside.Size(); i++)
    {
        Effect2 e = (Effect2)Effect2.vEffect2Outside.Get(i);
        e.paint(a);
    }
}

// RVA: 0x3C5600 Offset: 0x3C4200 VA: 0x103C5600
public static bool isTrainingBattle() {
    if (TileMap.isTrainingMap())
    {
        return dt_ifq.type_PB == 0;
    }
    return false;
}

// RVA: 0x39AB20 Offset: 0x399720 VA: 0x1039AB20 Slot: 9
public override void unLoad() {
    
    AutoController.instance.Update();
    if (GameCanvas.boolArray_hfq[16])
    {
        GameCanvas.boolArray_hfq[16] = false;
        Char.GetChar().removeBlindEff();
    }
    if (GameCanvas.boolArray_hfq[13])
    {
        if (!GameCanvas.panel.isShow)
        {
            GameCanvas.boolArray_hfq[13] = false;
            Char.GetChar().removeBlindEff();
        }
    }
    if (GameCanvas.boolArray_hfq[17])
    {
        GameCanvas.boolArray_hfq[17] = false;
        Char.GetChar().removeEffect();
        if (Char.GetChar().itemFocus != null)
        {
            doUseHP();
        }
    }
    if (GameCanvas.gameTick % 100 == 0)
    {
        if (TileMap.mapID == 0x89)
        {
            shakeTicks = 0x1e;
        }
    }
    checkMouseChat();
    TileMap.ensureLoaded();
    try {
    if (LoginScr.isContinueToLogin)
    {
        LoginScr.isContinueToLogin = false;
    }
    if (altUpdateState == 1)
    {
        lastTick = mSystem.CurrentTimeMillis();
    }
    if (altUpdateState == 100)
    {
        altUpdateState = 0;
        currTick = mSystem.CurrentTimeMillis();
        Service.GetInstance().clanMember((int)(currTick - lastTick) / 1000);
    }
    GameCanvas.SetTitle("E1", 0);
    LoadPart();
    GameCanvas.SetTitle("E2", 0);
    ChatTextField.Instance().initChatTextField();
    GameCanvas.SetTitle("E3", 0);
    for (int i = 0; i < ll_hpz.Size(); i++)
    {
        ((Char)ll_hpz.Get(i)).searchItem();
    }
    Char.GetChar().searchItem();
    if (mh_ies != null)
    {
        mh_ies.update();
    }
    EffecMn.bio();
    GameCanvas.SetTitle("E5x", 0);
    for (int i = 0; i < ll_hqd.Size(); i++)
    {
        ((Mob)ll_hqd.Get(i)).UpdateMovement();
    }
    GameCanvas.SetTitle("E6", 0);
    for (int i = 0; i < ll_hqe.Size(); i++)
    {
        ((Npc)ll_hqe.Get(i)).searchItem();
    }
    layoutSkillBar();
    GameCanvas.SetTitle("E7", 0);
    GameCanvas.instance.updateDust();
    GameCanvas.SetTitle("E8", 0);
    updateFlyTexts();
    PopUp.ClearAll();
    UpdateTop();
    readPart();
    TileMap.ensureLoaded(); // stands for the MOD's empty-stub call at 0x1039B597 (no behavioural effect)
    GameCanvas.SetTitle("E9", 0);
    if (0 < targetCooldown)
    {
        targetCooldown = targetCooldown - 1;
    }
    if (hasPendingClick)
    {
        hasPendingClick = false;
        IEntity ent = getEntityAtPoint(clickWorldX, clickWorldY);
        if (ent == null)
        {
            ServerEffect.addServerEffect(0x86, clickWorldX, GameCanvas.transY / 2 + clickWorldY, 3);
        }
        else if (ent.Equals(Char.GetChar().npcFocus))
        {
            if (TileMap.mapID == 0x33)
            {
                ServerEffect.addServerEffect(0x86, clickWorldX, GameCanvas.transY / 2 + clickWorldY, 3);
            }
        }
    }
    GameCanvas.SetTitle("E10", 0);
    for (int i = 0; i < ll_hqa.Size(); i++)
    {
        ((ItemMap)ll_hqa.Get(i)).update();
    }
    GameCanvas.SetTitle("E11", 0);
    GameCanvas.SetTitle("E13", 0);
    for (int i = Effect2.vRemoveEffect2.Size() - 1; i >= 0; i--)
    {
        object obj = Effect2.vRemoveEffect2.Get(i);
        Effect2.vEffect2.addElement(obj);
        Effect2.vRemoveEffect2.RemoveAt(i);
    }
    for (int i = 0; i < Effect2.vEffect2.Size(); i++)
    {
        ((Effect2)Effect2.vEffect2.Get(i)).update();
    }
    for (int i = 0; i < Effect2.vEffect2Outside.Size(); i++)
    {
        ((Effect2)Effect2.vEffect2Outside.Get(i)).update();
    }
    for (int i = 0; i < Effect2.vAnimateEffect.Size(); i++)
    {
        ((Effect2)Effect2.vAnimateEffect.Get(i)).update();
    }
    for (int i = 0; i < Effect2.vEffectFeet.Size(); i++)
    {
        ((Effect2)Effect2.vEffectFeet.Get(i)).update();
    }
    for (int i = 0; i < Effect2.vEffect3.Size(); i++)
    {
        ((Effect2)Effect2.vEffect3.Get(i)).update();
    }
    BackgroudEffect.UpdateEffects();
    ds_hvx.moveCamera();
    ds_hvy.moveCamera();
    GameCanvas.SetTitle("E15", 0);
    altCycleTick = altCycleTick + 1;
    if (3 < altCycleTick)
    {
        altCycleTick = 0;
    }
    if (!hpAnimActive)
    {
        if (Char.GetChar().cHP < displayHp)
        {
            long step = (displayHp - Char.GetChar().cHP) / 2;
            if (step < 1)
            {
                step = 1;
            }
            displayHp = displayHp - step;
        }
        else
        {
            displayHp = Char.GetChar().cHP;
        }
    }
    else
    {
        hpAnimTick = hpAnimTick + 1;
        if (hpAnimTick == 0x14)
        {
            hpAnimTick = 0;
            hpAnimActive = false;
        }
    }
    if (!mpAnimActive)
    {
        if (Char.GetChar().cMP < displayMp)
        {
            long step = (displayMp - Char.GetChar().cMP) / 2;
            if (step < 1)
            {
                step = 1;
            }
            displayMp = displayMp - step;
        }
        else
        {
            displayMp = Char.GetChar().cMP;
        }
    }
    else
    {
        mpAnimTick = mpAnimTick + 1;
        if (mpAnimTick == 0x14)
        {
            mpAnimTick = 0;
            mpAnimActive = false;
        }
    }
    if (0 < npcTalkCooldown)
    {
        npcTalkCooldown = npcTalkCooldown - 1;
    }
    if (fireMapActive)
    {
        while (GameScr.camY > fireY - 100)
        {
            GameScr.camY = GameScr.camY - 1;
        }
    }
    for (int i = 0; i < Char.vItemTime.Size(); i++)
    {
        ((ItemTime)Char.vItemTime.Get(i)).update();
    }
    for (int i = 0; i < entities.Size(); i++)
    {
        ((ItemTime)entities.Get(i)).update();
    }
    if (announcementActive)
    {
        announcementX = announcementX - 2;
        if (announcementX < -announcementWidth)
        {
            announcementX = GameCanvas.w;
            ll_iet.RemoveAt(0);
            if (ll_iet.Size() == 0)
            {
                urgentAnnouncement = false;
                announcementActive = false;
            }
            else
            {
                announcementWidth = mFont.tahoma_7b_white.GetTextWidth((string)ll_iet.Get(0));
            }
        }
    }
    EffectManager.remove();
    } catch (Exception ex) {
        EffectManager.remove();
    }
}

// RVA: 0x399FD0 Offset: 0x398BD0 VA: 0x10399FD0
public GameScr() {
    baseTick = 6;
    selectedItemId = -1;
    backupItemId = -1;
    backupZoneId = -1;
    textsTitle = string.Empty;
    tradeName = string.Empty;
    tradeItemName = string.Empty;
    lastItemId = -1;
    selectedSkillSlot = -1;
    focusedSkillSlot = -1;
    int[] num1arr = new int[2];
    num1arr[0] = -1;
    num1arr[1] = -1;
    intArray_ibl = num1arr;
    popupShowTime = 0x1e;
    popupFadeTime = 5;
    strFinish = string.Empty;
    if (GameCanvas.w == 0x80 || GameCanvas.h < 0xd1) {
        GameScr.listPageSize = 0x14;
    }
    bq_hpb = new Command(string.Empty, 0x2b0d);
    cmdMenu = new Command("menu", 11000);
    bq_hph = new Command(string.Empty, 0x2af9);
    cmdMenu.img = GameScr.dl_huv;
    cmdMenu.w = mGraphics.getImageWidth(cmdMenu.img) + 0x14;
    cmdMenu.isPlaySoundButton = false;
    bq_hph.img = GameScr.dl_huw;
    if (GameCanvas.isTouch == false) {
        cmdMenu.x = 0;
        cmdMenu.y = GameScr.screenHeight + -0x1e;
        bq_hph.x = GameScr.screenWidth + -0x20;
        bq_hph.y = GameScr.screenHeight + -0x20;
    } else {
        cmdMenu.x = 0;
        cmdMenu.y = 0x32;
        bq_hph = null;
    }
    right = bq_hph;
    GameScr.taskEventStage = 1;
    if (GameCanvas.isTouch != false) {
        GameScr.showSkillShortcuts = true;
    }
    bq_hwu = new Command("Đổi cờ", GameCanvas.instance, 0x186a1, null);
    bq_hwv = new Command("Logout", GameCanvas.instance, 0x186a2, null);
    bq_hww = new Command("chat world", GameCanvas.instance, 0x186a3, null);
    bq_hwx = new Command("InfoLog", GameCanvas.instance, 0x186a4, null);
    bq_hwu.performAction();
    bq_hwv.performAction();
    bq_hww.performAction();
    bq_hwx.performAction();
    bq_hww.x = GameCanvas.w - bq_hww.w;
    bq_hwx.x = GameCanvas.w - bq_hwx.w;
    bq_hwv.x = GameCanvas.w - bq_hwv.w;
    bq_hwu.x = GameCanvas.w - bq_hwu.w;
    bq_hww.y = mFont.tahoma_7_white.GetFontHeight() + bq_hww.h;
    bq_hwx.y = mFont.tahoma_7_white.GetFontHeight() + bq_hww.h * 2;
    bq_hwv.y = mFont.tahoma_7_white.GetFontHeight() + bq_hww.h * 3;
    bq_hwu.y = mFont.tahoma_7_white.GetFontHeight() + bq_hww.h * 4;
}

// RVA: 0x3BEDF0 Offset: 0x3BD9F0 VA: 0x103BEDF0
public static void LoadFx() {
    if (imgSplash == null)
    {
        imgSplash = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            imgSplash[i] = GameCanvas.LoadImage("/e/sp" + i.ToString() + ".png");
        }
    }
    intArray_ibv = new int[2];
    intArray_ibw = new int[2];
    intArray_ibx = new int[2];
    intArray_iby = new int[2];
    intArray_ibz = new int[2];
    intArray_ibx[1] = -1;
    intArray_ibx[0] = -1;
}

// RVA: 0x3B9440 Offset: 0x3B8040 VA: 0x103B9440
public void paintEffect(mGraphics a) {
    if (isUiBusy())
    {
        return;
    }
    preparePaintClip(a);
    if (TileMap.isInAirMap())
    {
        return;
    }
    if (isBagFull())
    {
        return;
    }
    Image img;
    if (mScreen.keyTouch != 0xf && mScreen.keyMouse != 0xf)
    {
        img = Main.isPC ? dl_hwo : dl_hut;
    }
    else
    {
        img = Main.isPC ? dl_hwp : dl_huu;
    }
    a.DrawImageCentered(img, menuBtnX + 0xb, mGraphics.addYWhenOpenKeyBoard + menuBtnY + 0xb, mGraphics.VCENTER | mGraphics.HCENTER);
}

// RVA: 0x3AC300 Offset: 0x3AAF00 VA: 0x103AC300
public static void LoadPart() {
    if (hideBattleBar)
    {
        return;
    }
    if (!(camX == camDestX && camY == camDestY))
    {
        camXSpeed = (camDestX - camX) * 4;
        camYSpeed = (camDestY - camY) * 4;
        camXFrac = camXSpeed + camXFrac;
        camX = (camXFrac >> 4) + camX;
        camXFrac = camXFrac & 0xf;
        camYFrac = camYSpeed + camYFrac;
        camY = (camYFrac >> 4) + camY;
        camYFrac = camYFrac & 0xf;
        if (camX < 0x18)
        {
            camX = 0x18;
        }
        if (camMaxX < camX)
        {
            camX = camMaxX;
        }
        if (camY < 0)
        {
            camY = 0;
        }
        if (camMaxY < camY)
        {
            camY = camMaxY;
        }
    }
    if (TileMap.size <= 0)
    {
        return;
    }
    camTileX = camX / TileMap.size - 1;
    if (camTileX < 0)
    {
        camTileX = 0;
    }
    camTileY = camY / TileMap.size;
    camTileEndX = camTileX + viewTileCols;
    camTileEndY = camTileY + viewTileRows;
    if (camTileY < 0)
    {
        camTileY = 0;
    }
    if (TileMap.mapTileHeight - 1 < camTileEndY)
    {
        camTileEndY = TileMap.mapTileHeight - 1;
    }
    TileMap.scanTileX1 = (Char.GetChar().cx + screenWidth * -2) / TileMap.size;
    if (TileMap.scanTileX1 < 0)
    {
        TileMap.scanTileX1 = 0;
    }
    TileMap.scanTileX2 = TileMap.scanTileWidth + TileMap.scanTileX1;
    if (TileMap.mapTileWidth < TileMap.scanTileX2)
    {
        TileMap.scanTileX2 = TileMap.mapTileWidth;
        TileMap.scanTileX1 = TileMap.scanTileX2 - TileMap.scanTileWidth;
    }
    TileMap.scanTileY1 = (Char.GetChar().cy + screenHeight * -2) / TileMap.size;
    if (TileMap.scanTileY1 < 0)
    {
        TileMap.scanTileY1 = 0;
    }
    TileMap.scanTileY2 = TileMap.scanTileHeight + TileMap.scanTileY1;
    if (TileMap.mapTileHeight < TileMap.scanTileY2)
    {
        TileMap.scanTileY2 = TileMap.mapTileHeight;
        TileMap.scanTileY1 = TileMap.scanTileY2 - TileMap.scanTileHeight;
    }
    mo_hqs.Update();
    mo_hqr.Update();
}

// RVA: 0x3AF090 Offset: 0x3ADC90 VA: 0x103AF090
public bool isMobAttackable(Mob a) {
    if (a == null || a.mp < 0 || a.status == 0 || a.status == 1)
    {
        return false;
    }
    if (Char.GetChar().cTypePk == 5)
    {
        return true;
    }
    if (Char.GetChar().IsFocus() && !a.isMobMe)
    {
        return false;
    }
    if (Char.GetChar().mobMe != null)
    {
        if (a.Equals(Char.GetChar().mobMe))
        {
            return false;
        }
    }
    Char target = GetCharById(a.mobId);
    if (target != null && target.cTypePk != 5)
    {
        if (!Char.GetChar().EqualsChar(target))
        {
            return false;
        }
    }
    return true;
}

// RVA: 0x3AF860 Offset: 0x3AE460 VA: 0x103AF860
public void updateClickToArrow() {
    GameCanvas.menu.showMenu = false;
    ChatTextField.Instance().update();
    GameDialog.instance.Method_Close();
    ChatTextField.Instance().center = null;
    clickBlocked = false;
    clickStateA = 0;
    activePartId = 0;
    itemInfoZoneId = 0;
    selectedItemId = -1;
    chatVipIndex = -1;
    chatScrollIndex = 0;
    dialogOffset = 0;
    clickStateB = 0;
    clickStateA = 0;
    if (Char.GetChar().cHP <= 0 || Char.GetChar().status == 0xe || Char.GetChar().status == 5)
    {
        if (Char.GetChar().meDead)
        {
            bq_ief = new Command(mResources.stringArray_ldc[0], 0x2b1e);
            center = bq_ief;
            Char.GetChar().cHP = 0;
        }
        showSkillShortcuts = false;
    }
    else
    {
        showSkillShortcuts = true;
    }
    mo_hqs.updatecm();
}

// RVA: 0x3B7F00 Offset: 0x3B6B00 VA: 0x103B7F00
public void processPendingClick() {
    if (0 < targetCooldown)
    {
        targetCooldown = targetCooldown - 1;
    }
    if (!hasPendingClick)
    {
        return;
    }
    hasPendingClick = false;
    IEntity e = getEntityAtPoint(clickWorldX, clickWorldY);
    if (e != null)
    {
        if (!e.Equals(Char.GetChar().npcFocus))
        {
            return;
        }
        if (TileMap.mapID != 0x33)
        {
            return;
        }
    }
    ServerEffect.addServerEffect(0x86, clickWorldX, GameCanvas.transY / 2 + clickWorldY, 3);
}

// RVA: 0x3AAAB0 Offset: 0x3A96B0 VA: 0x103AAAB0
public static GameScr getNpcTask() {
    if (instance == null)
    {
        instance = new GameScr();
    }
    return instance;
}

// RVA: 0x3ACAE0 Offset: 0x3AB6E0 VA: 0x103ACAE0
public void paintArrowPointToNPC(Char a) {
    autoFireState = 0;
    GameCanvas.updateBG();
    if (Char.GetChar().charFocus.cID < 0)
    {
        return;
    }
    if (Char.GetChar().cID < 0)
    {
        return;
    }
    MyVector vec = GameCanvas.panel.vPlayerMenu;
    if (0 < vec.Size())
    {
        return;
    }
    if (Char.GetChar().taskMaint != null && 1 < Char.GetChar().taskMaint.id)
    {
        vec.Add(new Command(mResources.make_friend, 0x2b68, Char.GetChar().charFocus));
        vec.Add(new Command(mResources.trade, 0x2b69, Char.GetChar().charFocus));
    }
    if (Char.GetChar().clan != null && Char.GetChar().role < 2)
    {
        if (Char.GetChar().charFocus.clanId == -1)
        {
            vec.Add(new Command(mResources.stringArray_lcr[4], 0x1af37));
        }
    }
    if (Char.GetChar().charFocus.status == 0xe || Char.GetChar().charFocus.status == 5)
    {
    }
    else
    {
        if (Char.GetChar().taskMaint != null && 0xd < Char.GetChar().taskMaint.id)
        {
            vec.Add(new Command(mResources.stringArray_lcr[0], 0x7d3));
        }
    }
    if (Char.GetChar().clan != null && Char.GetChar().clan.ID == Char.GetChar().charFocus.clanId)
    {
        if (Char.GetChar().charFocus.status != 0xe)
        {
            if (Char.GetChar().taskMaint != null && 0xd < Char.GetChar().taskMaint.id)
            {
                vec.Add(new Command(mResources.stringArray_lcr[1], 0x7d4));
            }
        }
    }
    for (int i = 0; i < Char.GetChar().nClass.skillTemplates.Length; i++)
    {
        SkillTemplate template = Char.GetChar().nClass.skillTemplates[i];
        Skill skill = Char.GetChar().GetSkillByTemplate(template);
        if (skill != null && template.isAttackSkill() && 0 < skill.point)
        {
            vec.Add(new Command(template.name, 0x2ee4, skill));
        }
    }
}

// RVA: 0x3B2F80 Offset: 0x3B1B80 VA: 0x103B2F80
public void getInjure() {
  fireEventActive = 0 != 0;
  fireMapActive = 0 != 0;
  fireRefreshPending = 1 != 0;
  return;
}

// RVA: 0x39A8C0 Offset: 0x3994C0 VA: 0x1039A8C0 Slot: 8
public override void UpdateAlt() {
    ServerListScreen.isWait = false;
    if (BackgroudEffect.IsActive())
    {
        SoundMn.GetInstance().playRainSound();
    }
    LoginScr.isContinueToLogin = false;
    Char.isLoadingMap = false;
    if (!hideBattleBar)
    {
        Service.GetInstance().sendCheckController();
    }
    if (TileMap.isSpawnMap())
    {
        if (CreateCharScr.isCreateChar)
        {
            CreateCharScr.isCreateChar = false;
            right = null;
        }
    }
    ds_hvx.updateEnabled = true;
    ds_hvy.updateEnabled = true;
    updateClickToArrow();
    dataUnloaded = true;
    hideBattleBar = false;
    base.UpdateAlt();
    return;
}

// RVA: 0x3C2580 Offset: 0x3C1180 VA: 0x103C2580
public void ShowDialog(string a, Command b, Command c) {
    mh_ies = new PopUpYesNo();
    mh_ies.setPopUp(a, b, c);
}

// RVA: 0x3C53C0 Offset: 0x3C3FC0 VA: 0x103C53C0
public void updateScrollingAnnouncement() {
    if (!announcementActive)
    {
        return;
    }
    announcementX = announcementX - 2;
    if (-announcementWidth <= announcementX)
    {
        return;
    }
    announcementX = GameCanvas.w;
    ll_iet.RemoveAt(0);
    if (ll_iet.Size() == 0)
    {
        urgentAnnouncement = false;
        announcementActive = false;
        return;
    }
    string s = (string)ll_iet.Get(0);
    announcementWidth = mFont.tahoma_7b_white.GetTextWidth(s);
}

// RVA: 0x3A4F70 Offset: 0x3A3B70 VA: 0x103A4F70
public static void LoadImages() {
    da_ifr = new SpritePart(mSystem.loadImage("/mainImage/i_pve_bar_0.png"), 6, 0xf);
    da_ifs = new SpritePart(mSystem.loadImage("/mainImage/i_pve_bar_1.png"), 0x26, 0x15);
    dl_ift = mSystem.loadImage("/mainImage/i_vs.png");
    dl_ifu = mSystem.loadImage("/mainImage/i_charlife.png");
    dl_ifp = mSystem.loadImage("/mainImage/i_hp.png");
    dl_ifv = mSystem.loadImage("/mainImage/i_khung.png");
    dl_hvl = GameCanvas.LoadImage("/mainImage/myTexture2dbtnl.png");
    dl_hvm = GameCanvas.LoadImage("/mainImage/myTexture2dbtnlf.png");
    dl_hvn = GameCanvas.LoadImage("/mainImage/myTexture2dbtnl2.png");
    dl_hvo = GameCanvas.LoadImage("/mainImage/myTexture2dbtnlf2.png");
    dl_hvz = GameCanvas.LoadImage("/mainImage/myTexture2dpanel.png");
    dl_hwa = GameCanvas.LoadImage("/mainImage/panel2.png");
    dl_hwb = GameCanvas.LoadImage("/mainImage/myTexture2dHP.png");
    dl_hwd = GameCanvas.LoadImage("/mainImage/SP.png");
    dl_hwe = GameCanvas.LoadImage("/mainImage/myTexture2dhpLost.png");
    dl_hwf = GameCanvas.LoadImage("/mainImage/myTexture2dmpLost.png");
    dl_hwc = GameCanvas.LoadImage("/mainImage/myTexture2dMP.png");
    dl_huz = GameCanvas.LoadImage("/mainImage/myTexture2dskill.png");
    dl_hva = GameCanvas.LoadImage("/mainImage/myTexture2dskill2.png");
    dl_huv = GameCanvas.LoadImage("/mainImage/myTexture2dmenu.png");
    dl_huw = GameCanvas.LoadImage("/mainImage/myTexture2dfocus.png");
    dl_hwg = GameCanvas.LoadImageRes("/mainImage/tm-do.png");
    dl_hwh = GameCanvas.LoadImageRes("/mainImage/tm-vang.png");
    dl_hwi = GameCanvas.LoadImageRes("/mainImage/tm-xam.png");
    dl_hwo = GameCanvas.LoadImage("/pc/chat.png");
    dl_hwp = GameCanvas.LoadImage("/pc/chat2.png");
    dl_igo = GameCanvas.LoadImageRes("/ui_mod/imgBar.png");
    dl_igp = GameCanvas.LoadImageRes("/ui_mod/imgBarHp.png");
    dl_igq = GameCanvas.LoadImageRes("/ui_mod/imgBarMp.png");
    dl_igr = GameCanvas.LoadImageRes("/ui_mod/imgBarHpLost.png");
    dl_igs = GameCanvas.LoadImageRes("/ui_mod/imgBarMpLost.png");
    dl_igt = GameCanvas.LoadImageRes("/ui_mod/imgBarTD.png");
    dl_igu = GameCanvas.LoadImageRes("/ui_mod/imgBarNM.png");
    dl_igv = GameCanvas.LoadImageRes("/ui_mod/imgBarXD.png");
    dl_igw = GameCanvas.LoadImageRes("/ui_mod/imgBarTarget.png");
    dl_igx = GameCanvas.LoadImageRes("/ui_mod/imgBarHpTarget.png");
    dl_igy = GameCanvas.LoadImageRes("/ui_mod/imgBarHpTargetLost.png");
    dl_ihb = GameCanvas.LoadImageRes("/ui_mod/imgBarTDMini.png");
    dl_ihc = GameCanvas.LoadImageRes("/ui_mod/imgBarNMMini.png");
    dl_ihd = GameCanvas.LoadImageRes("/ui_mod/imgBarXDMini.png");
    dl_ihe = GameCanvas.LoadImageRes("/ui_mod/imgBarMobMini.png");
    dl_ihf = GameCanvas.LoadImageRes("/ui_mod/imgBarBossMini.png");
    dl_ihg = GameCanvas.LoadImageRes("/ui_mod/imgBarNPCMini.png");
    if (GameCanvas.isTouch)
    {
        dl_hur = GameCanvas.LoadImage("/mainImage/myTexture2darrow.png");
        dl_hus = GameCanvas.LoadImage("/mainImage/myTexture2darrow2.png");
        dl_hut = GameCanvas.LoadImage("/mainImage/myTexture2dchat.png");
        dl_huu = GameCanvas.LoadImage("/mainImage/myTexture2dchat2.png");
        dl_hux = GameCanvas.LoadImage("/mainImage/myTexture2dfocus2.png");
        dl_hvp = GameCanvas.LoadImage("/mainImage/myTexture2danalog1.png");
        dl_hvq = GameCanvas.LoadImage("/mainImage/myTexture2danalog2.png");
        dl_hvd = GameCanvas.LoadImage("/mainImage/myTexture2dPea2.png");
        dl_hve = GameCanvas.LoadImage("/mainImage/myTexture2dPea3.png");
        dl_hvf = GameCanvas.LoadImage("/mainImage/myTexture2dfirebtn0.png");
        dl_hvg = GameCanvas.LoadImage("/mainImage/myTexture2dfirebtn1.png");
    }
    intArray_ibn = new int[5];
    intArray_ibo = new int[5];
    intArray_ibq = new int[5];
    intArray_ibr = new int[5];
    intArray_ibs = new int[5];
    stringArray_ibm = new string[5];
    intArray_ibp = new int[5];
    intArray_ibu = new int[5];
    intArray_ibt = new int[8];
    for (int i = 0; i < 5; i++)
    {
        intArray_ibs[i] = -1;
    }
    sbyte[] dataVer = StorageUtil.ReadSBytes("NRdataVersion");
    sbyte[] mapVer = StorageUtil.ReadSBytes("NRmapVersion");
    sbyte[] skillVer = StorageUtil.ReadSBytes("NRskillVersion");
    sbyte[] itemVer = StorageUtil.ReadSBytes("NRitemVersion");
    if (dataVer != null)
    {
        vcData = dataVer[0];
    }
    if (mapVer != null)
    {
        vcMap = mapVer[0];
    }
    if (skillVer != null)
    {
        vcSkill = skillVer[0];
    }
    if (itemVer != null)
    {
        vcItem = itemVer[0];
    }
    dl_hzv = GameCanvas.LoadImage("/mainImage/myTexture2dnut.png");
    dl_hzw = GameCanvas.LoadImage("/mainImage/myTexture2dnutF.png");
    MobCapcha.init();
    platformType = Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer ? 1 : 0;
    de_hwn = new GamePad();
    dl_iag = GameCanvas.LoadImage("/mainImage/myTexture2darrow3.png");
    dl_hyj = GameCanvas.LoadImage("/bg/trans.png");
    dl_hty = GameCanvas.LoadImage("/mainImage/myTexture2dstat.png");
    dl_htz = GameCanvas.LoadImage("/mainImage/myTexture2dlineColor20.png");
    dl_hua = GameCanvas.LoadImage("/mainImage/myTexture2dlineColor21.png");
    dl_hub = GameCanvas.LoadImage("/mainImage/myTexture2dlineColor22.png");
    dl_huc = GameCanvas.LoadImage("/mainImage/myTexture2dlineColor00.png");
    dl_hud = GameCanvas.LoadImage("/mainImage/myTexture2dlineColor01.png");
    dl_huf = GameCanvas.LoadImage("/mainImage/myTexture2dlineColor02.png");
    AutoToggleButton.LoadImages();
}

// RVA: 0x3B2B70 Offset: 0x3B1770 VA: 0x103B2B70
public void loadInforBar() {
    if (Char.GetChar().autoBlockFlagB == false) {
        if (Char.GetChar().hasStatusEff1 == false) {
            if (Char.GetChar().holdEffID < 1) {
                long now = mSystem.CurrentTimeMillis();
                long elapsed = now - lastPetReviveTime;
                if (9999 < elapsed) {
                    Char ch = Char.GetChar();
                    if (ch != null) {
                        if (ch.IsPet() == false) {
                            if (ds_hvx != null) {
                                ds_hvx.HandleSystemMessage(mResources.HP_EMPTY, 0);
                                return;
                            }
                        } else {
                            ServerEffect.SpawnOnEntityAlt(0xb, Char.GetChar(), 5);
                            ServerEffect.SpawnOnEntityAlt(0x68, Char.GetChar(), 4);
                            lastPetReviveTime = now;
                            SoundMn inst = SoundMn.GetInstance();
                            if (inst != null) {
                                inst.taitao();
                                return;
                            }
                        }
                    }
                    return;
                }
            }
        }
    }
    return;
}

// RVA: 0x3B3050 Offset: 0x3B1C50 VA: 0x103B3050
public void startFireEffect(int a, int b) {
    mSystem.println("VE RONG THAN O VI TRI x= " + a + " y=" + b);
    fireEffectActive = true;
    int[] arr = GameCanvas.intArray_hjt;
    int val = arr[arr.Length - 1];
    effectTintColor = mGraphics.blendColor(0.4f, 0, val);
    Effect eff = new Effect((fireEffectAlt ? 8 : 0) + 0x11, a, b - 0x4d, 2, -1, 1);
    EffecMn.addEff(eff);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void loadDataHookAlt(sbyte[] a) { }

// RVA: 0x399670 Offset: 0x398270 VA: 0x10399670
static GameScr() { }

// RVA: 0x3B7C00 Offset: 0x3B6800 VA: 0x103B7C00
public void SetTarget(IEntity a, bool b) {
    if (a != null && targetCooldown < 1) {
        targetCooldown = 10;
        int gx = a.getX();
        int dist = Res.tan(Char.GetChar().cx - gx);
        int tier;
        if (dist < 0x51) {
            tier = 1;
        } else if (dist < 0xc9) {
            tier = 2;
        } else {
            tier = (400 < dist ? 1 : 0) + 3;
        }
        if (b == false) {
            if (a.Equals(Char.GetChar().mobFocus)) {
                ServerEffect.addServerEffect(0x87, a.getX(), a.GetY(), tier);
                return;
            }
            if (a.Equals(Char.GetChar().charFocus)) {
                if (Char.GetChar().EqualsChar(Char.GetChar().charFocus)) {
                    ServerEffect.addServerEffect(0x87, a.getX(), a.GetY(), tier);
                    return;
                }
            }
            if (a.Equals(Char.GetChar().npcFocus) == false) {
                if (a.Equals(Char.GetChar().itemFocus) == false) {
                    if (a.Equals(Char.GetChar().charFocus) == false) {
                        return;
                    }
                }
            }
        }
        ServerEffect.addServerEffect(0x88, a.getX(), a.GetY(), tier);
    }
    return;
}

// RVA: 0x3C44C0 Offset: 0x3C30C0 VA: 0x103C44C0
public void updateSS() {
    if (platformType == 0) {
        return;
    }
    Char ch = Char.GetChar();
    if (ch.status == 0xe) {
        return;
    }
    if (GameCanvas.isPointer(padBtnRightX, padBtnRightY, 0x28, 0x28)) {
        mScreen.keyTouch = 5;
        if (GameCanvas.isPointerClick) {
            bool[] arr = GameCanvas.boolArray_hfq;
            uint idx = 5;
            if (Main.isPC) {
                idx = 0x19;
            }
            arr[idx] = true;
            GameCanvas.isPointerClick = false;
            GameCanvas.isPointerJustDown = false;
            GameCanvas.isPointerDown = false;
        }
    }
    GamePad inp = de_hwn;
    if (inp.isGamePad == false && (Main.isPC || GlassUiTheme.ShowMobileHotkeys)) {
        foreach (AutoToggleButton btn in AutoController.instance.autoButtons) {
            btn.OnPress();
        }
    }
    GamePad inp2 = de_hwn;
    inp2.resetHold();
    if (GameCanvas.isPointer(padBtnMidX, padBtnMidY, 0x22, 0x22) == false) {
        return;
    }
    mScreen.keyTouch = 0xd;
    GameCanvas.isPointerJustDown = false;
    skillTouchLatch = false;
    if (GameCanvas.isPointerDown == false) {
        return;
    }
    if (GameCanvas.isPointerClick == false) {
        return;
    }
    Char.GetChar().removeBlindEff();
    GameCanvas.isPointerClick = false;
    GameCanvas.isPointerJustDown = false;
    GameCanvas.isPointerDown = false;
    return;
}

// RVA: 0x3B8140 Offset: 0x3B6D40 VA: 0x103B8140
public static Char GetCharById(int a) {
    int i = 0;
    while (true) {
        if (ll_hpz.Size() <= i) {
            return null;
        }
        Char ch = (Char)ll_hpz.Get(i);
        if (ch != null && ch.cID == a) {
            return ch;
        }
        i = i + 1;
    }
}

// RVA: 0x3BBF10 Offset: 0x3BAB10 VA: 0x103BBF10
public void resetVsTimer() {
    long var1;
  var1 = mSystem.CurrentTimeMillis();
  vsSecondTick = var1;
  vsLastTick = var1;
  vsCountdown = 0xb4;
  return;
}

// RVA: 0x3B0B70 Offset: 0x3AF770 VA: 0x103B0B70
public bool isPaintPopup() {
    int x = GameCanvas.px + camX;
    int y = camY + GameCanvas.py;
    Char ch = Char.GetChar();
    if (ch != null) {
        Char.GetChar().stopMoving();
        IEntity ent = getEntityAtPoint(x, y);
        if (ent == null) {
            return false;
        }
        if (Char.GetChar().IsFocus()) {
            if (Char.GetChar().charFocus != null) {
                bool eq1 = ent.Equals(Char.GetChar().charFocus);
                if (eq1 == false) {
                    bool eq2 = ent.Equals(Char.GetChar().charFocus.mobMe);
                    if (eq2 == false) {
                        Char chr = ent as Char;
                        if (chr != null) {
                            if (chr.cTypePk != 5 && chr.IsFocus() == false) {
                                handleClickMove(x, y, 2);
                                return false;
                            }
                        }
                    }
                }
            }
        }
        Char ch2 = Char.GetChar();
        if (ch2 != null) {
            if (ch2.mobFocus == ent) {
                SetFocus(ent);
                return true;
            }
            Char ch3 = Char.GetChar();
            if (ch3 != null) {
                if ((object)ch3.itemFocus == (object)ent) {
                    SetFocus(ent);
                    return true;
                }
                if (TileMap.mapID == 0x33) {
                    if (ent.Equals(Char.GetChar().npcFocus)) {
                        handleClickMove(x, y, 3);
                        return false;
                    }
                }
                Char ch4 = Char.GetChar();
                if (ch4 != null) {
                    if (ch4.skillPaintRandomPaint != null) {
                        return false;
                    }
                    Char ch5 = Char.GetChar();
                    if (ch5 != null) {
                        if (ch5.dart != null) {
                            return false;
                        }
                        Char ch6 = Char.GetChar();
                        if (ch6 != null) {
                            if (ch6.skillPaint != null) {
                                return false;
                            }
                            Char ch7 = Char.GetChar();
                            if (ch7 != null) {
                                if (ch7.getSkillPaintFrames() != null) {
                                    return false;
                                }
                                Char ch8 = Char.GetChar();
                                if (ch8 != null) {
                                    ch8.setFocusTarget(ent);
                                    ent.Update();
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    return false;
}

// RVA: 0x3AD2B0 Offset: 0x3ABEB0 VA: 0x103AD2B0
public bool tryAttackFocus() {
    if (isFocusSeparated(Char.GetChar().charFocus)) {
        return false;
    }
    if (isFocusSeparated(Char.GetChar().mobFocus)) {
        return false;
    }
    if (isFocusSeparated(Char.GetChar().npcFocus)) {
        return false;
    }
    if (ChatTextField.Instance().isShow) {
        return false;
    }
    if (TopNotifyBanner.active) {
        return false;
    }
    if (Char.GetChar().showFeetIcon) {
        return false;
    }
    if (Char.isLockKey) {
        return false;
    }
    if (Char.GetChar().myskill != null) {
        if (Char.GetChar().myskill.template.type == 6) {
            if (Char.GetChar().itemFocus != null) {
                return false;
            }
        }
    }
    if (Char.GetChar().myskill != null) {
        if (Char.GetChar().myskill.template.skillKind == 2) {
            if (Char.GetChar().npcFocus == null) {
                if (Char.GetChar().myskill.template.type != 6) {
                    if (canUseSelectedSkill()) {
                        return true;
                    }
                    return false;
                }
            }
        }
    }
    if (Char.GetChar().skillPaintRandomPaint != null) {
        return false;
    }
    if (Char.GetChar().mobFocus == null) {
        if (Char.GetChar().npcFocus == null) {
            if (Char.GetChar().charFocus == null) {
                if (Char.GetChar().itemFocus == null) {
                    return false;
                }
            }
        }
    }
    if (Char.GetChar().mobFocus == null) {
        if (Char.GetChar().npcFocus == null) {
            if (Char.GetChar().charFocus == null) {
                if (Char.GetChar().itemFocus == null) {
                    return true;
                }
                doUseHP();
                return false;
            }
            if (ku_hwj != null) {
                return false;
            }
            if (Char.GetChar().cx < Char.GetChar().charFocus.cx) {
                Char.GetChar().cDir = 1;
            } else {
                Char.GetChar().cDir = -1;
            }
            int dx = Res.tan(Char.GetChar().cx - Char.GetChar().charFocus.cx);
            int dy = Res.tan(Char.GetChar().cy - Char.GetChar().charFocus.cy);
            if (Char.GetChar().EqualsChar(Char.GetChar().charFocus) == false) {
                if (Char.GetChar().CanUseSkill() == false) {
                    if (dx < 0x3c && dy < 0x28) {
                        paintArrowPointToNPC(Char.GetChar().charFocus);
                        if (GameCanvas.isTouch) {
                            return false;
                        }
                        if (Char.GetChar().charFocus.cID < 0) {
                            return false;
                        }
                        if (TileMap.mapID == 0x33) {
                            return false;
                        }
                        if (TileMap.mapID == 0x34) {
                            return false;
                        }
                        if (mh_ies != null) {
                            return false;
                        }
                        GameCanvas.panel.openPlayerMenu(Char.GetChar().charFocus);
                        Service.GetInstance().addPartyCancel(Char.GetChar().charFocus.cID);
                        Service.GetInstance().sendThachDau(Char.GetChar().charFocus.cID);
                        return false;
                    }
                    int r = Res.r.nextInt(0x14);
                    int off = 0x14;
                    if (Char.GetChar().cx <= Char.GetChar().charFocus.cx) {
                        r = -r;
                        off = -0x14;
                    }
                    Char.GetChar().eProtect = new MovePoint(Char.GetChar().charFocus.cx + off + r, Char.GetChar().charFocus.cy);
                    Char.GetChar().endMovePointCommand = new Command(null, null, 0x1f42, null);
                    GameCanvas.updateBG();
                    GameCanvas.clearKeyPressed();
                    return false;
                }
            }
            if (Char.GetChar().myskill == null) {
                return false;
            }
            if (canUseSelectedSkill() == false) {
                return false;
            }
            if (Char.GetChar().cx < Char.GetChar().charFocus.cx) {
                Char.GetChar().cDir = 1;
            } else {
                Char.GetChar().cDir = -1;
            }
            Char.GetChar().velX = 0;
            if (dx <= Char.GetChar().myskill.dx) {
                if (dy <= Char.GetChar().myskill.dy) {
                    return true;
                }
            }
            int off2 = Char.GetChar().myskill.dx - 0x14;
            if (Char.GetChar().cx <= Char.GetChar().charFocus.cx) {
                off2 = -off2;
            }
            int sel = 0;
            if (Char.GetChar().myskill.dx < dx) {
                sel = off2;
            }
            Char.GetChar().eProtect = new MovePoint(Char.GetChar().charFocus.cx + sel, Char.GetChar().charFocus.cy);
            Char.GetChar().endMovePointCommand = new Command(null, null, 0x1f42, null);
            GameCanvas.updateBG();
            GameCanvas.clearKeyPressed();
            return false;
        }
        if (Char.GetChar().npcFocus.isHide) {
            return false;
        }
        if (Char.GetChar().cx < Char.GetChar().npcFocus.cx) {
            Char.GetChar().cDir = 1;
        } else {
            Char.GetChar().cDir = -1;
        }
        if (Char.GetChar().cx < Char.GetChar().npcFocus.cx) {
            Char.GetChar().npcFocus.cDir = -1;
        } else {
            Char.GetChar().npcFocus.cDir = 1;
        }
        int ndx = Res.tan(Char.GetChar().cx - Char.GetChar().npcFocus.cx);
        int ndy = Res.tan(Char.GetChar().cy - Char.GetChar().npcFocus.cy);
        if (0x28 < ndy) {
            Char.GetChar().cy = Char.GetChar().npcFocus.cy - 0x28;
        }
        if (ndx < 0x3c) {
            GameCanvas.updateBG();
            GameCanvas.clearKeyPressed();
            if (npcTalkCooldown != 0) {
                return false;
            }
            if (Char.GetChar().npcFocus.template == null) {
                return false;
            }
            if (Char.GetChar().taskMaint != null) {
                if (Char.GetChar().taskMaint.id == 0) {
                    if (Char.GetChar().taskMaint.type < 4) {
                        if (Char.GetChar().npcFocus.template.npcTemplateId == 4) {
                            return false;
                        }
                    }
                    if (Char.GetChar().taskMaint.type < 3) {
                        if (Char.GetChar().npcFocus.template.npcTemplateId == 3) {
                            return false;
                        }
                    }
                }
            }
            npcTalkCooldown = 0x32;
            TopNotifyBanner.Start();
            Service.GetInstance().petInfo();
            Service.GetInstance().requestMapSelect(Char.GetChar().npcFocus.template.npcTemplateId);
            return false;
        }
        int nr = Res.r.nextInt(0x14);
        int noff = 0x14;
        if (Char.GetChar().cx <= Char.GetChar().npcFocus.cx) {
            nr = -nr;
            noff = -0x14;
        }
        Char.GetChar().eProtect = new MovePoint(Char.GetChar().npcFocus.cx + noff + nr, Char.GetChar().cy);
        Char.GetChar().endMovePointCommand = new Command(null, null, 0x1f42, null);
        GameCanvas.updateBG();
        GameCanvas.clearKeyPressed();
        return false;
    }
    if (Char.GetChar().mobFocus.IsBoss()) {
        if (Char.GetChar().mobFocus.status == 4) {
            Char.GetChar().mobFocus = null;
            Char.GetChar().eProtect = null;
        }
    }
    focusAttackActive = true;
    if (isMobAttackable(Char.GetChar().mobFocus) == false) {
        GameCanvas.debug("can not attack", 0);
        return false;
    }
    if (ku_hwj != null) {
        return false;
    }
    if (Char.GetChar().myskill == null) {
        return false;
    }
    if (Char.GetChar().isAttacPlayerStatus()) {
        return false;
    }
    int range = Res.tan(Char.GetChar().cx - camX);
    int dist = -1;
    if (Char.GetChar().charFocus != null) {
        dist = mGraphics.zoomLevel * Res.tan(Char.GetChar().cx - Char.GetChar().charFocus.cx);
    } else if (Char.GetChar().mobFocus != null) {
        dist = mGraphics.zoomLevel * Res.tan(Char.GetChar().cx - Char.GetChar().mobFocus.x);
    }
    bool goUse = false;
    if (Char.GetChar().mobFocus.status == 1 || Char.GetChar().mobFocus.status == 0) {
        goUse = true;
    } else if (Char.GetChar().myskill.template.skillKind == 4 || dist == -1 || mGraphics.zoomLevel * range < dist) {
        goUse = true;
    }
    if (goUse) {
        if (Char.GetChar().myskill.template.skillKind == 4) {
            if (Char.GetChar().mobFocus.x < Char.GetChar().cx) {
                Char.GetChar().cDir = -1;
            } else {
                Char.GetChar().cDir = 1;
            }
            UseSkill(Char.GetChar().myskill, true);
        }
    }
    if (canUseSelectedSkill() == false) {
        return false;
    }
    if (Char.GetChar().cx < Char.GetChar().mobFocus.x) {
        Char.GetChar().cDir = 1;
    } else {
        Char.GetChar().cDir = -1;
    }
    int mdx = Res.tan(Char.GetChar().cx - Char.GetChar().mobFocus.x);
    int mdy = Res.tan(Char.GetChar().cy - Char.GetChar().mobFocus.y);
    Char.GetChar().velX = 0;
    if (mdx <= Char.GetChar().myskill.dx) {
        if (mdy <= Char.GetChar().myskill.dy) {
            GameCanvas.updateBG();
            GameCanvas.clearKeyPressed();
            return true;
        }
    }
    bool special = Char.GetChar().mobFocus is BigBoss || Char.GetChar().mobFocus is BachTuoc;
    int margin = 0x14;
    if (special) {
        margin = 0x32;
    }
    int moff = Char.GetChar().myskill.dx - margin;
    if (Char.GetChar().cx <= Char.GetChar().mobFocus.x) {
        moff = -moff;
    }
    int msel = 0;
    if (Char.GetChar().myskill.dx < mdx) {
        msel = moff;
    }
    Char.GetChar().eProtect = new MovePoint(Char.GetChar().mobFocus.x + msel, Char.GetChar().mobFocus.y);
    Char.GetChar().endMovePointCommand = new Command(null, null, 0x1f42, null);
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
    return false;
}

public void onKSkill(sbyte[] a) { }
public void onOSkill(sbyte[] a) { }

// RVA: 0x3A6860 Offset: 0x3A5460 VA: 0x103A6860
public void GetCurrentSkill(sbyte[] a) {
    mSystem.println("GET CURRENTSKILL!");
    if (a == null || a.Length == 0) {
        if (Char.GetChar().vSkillFight.Size() > 0) {
            Char ch = Char.GetChar();
            Skill first = (Skill)Char.GetChar().vSkillFight.Get(0);
            ch.myskill = first;
        }
    } else {
        int i = 0;
        Skill found = null;
        while (true) {
            if (Char.GetChar().vSkillFight.Size() <= i) {
                found = null;
                break;
            }
            Skill sk = (Skill)Char.GetChar().vSkillFight.Get(i);
            if (sk != null && sk.template != null && sk.template.type == a[0]) {
                found = sk;
                break;
            }
            i = i + 1;
        }
        if (found != null) {
            Char.GetChar().myskill = found;
        }
    }
    Char chT = Char.GetChar();
    if (chT.myskill == null) {
        return;
    }
    Service svc = Service.GetInstance();
    Char ch2 = Char.GetChar();
    SkillTemplate tpl = ch2.myskill.template;
    svc.activeAccProtect(tpl.type);
    Char ch3 = Char.GetChar();
    _ = ch3.myskill.template;
}

// RVA: 0x3AF5C0 Offset: 0x3AE1C0 VA: 0x103AF5C0
public bool isPaintUI() {
    if (Char.GetChar().myskill != null) {
        if (Char.GetChar().myskill.template.manaUseType != 1) {
            if (Char.GetChar().cMP < Char.GetChar().myskill.manaUse) {
                return false;
            }
        }
        if (Char.GetChar().myskill.template.manaUseType == 1) {
            long need = Char.GetChar().cMaxMP * Char.GetChar().myskill.manaUse / 100;
            if (Char.GetChar().cMP < need) {
                return false;
            }
        }
    }
    if (Char.GetChar() != null) {
        if (Char.GetChar().myskill == null || Char.GetChar().myskill.template == null) {
            return false;
        }
        if (0 < Char.GetChar().myskill.template.maxPoint) {
            if (Char.GetChar().myskill.point == 0) {
                return false;
            }
        }
        return true;
    }
    return false;
}

// RVA: 0x3A7480 Offset: 0x3A6080 VA: 0x103A7480
public void ShowList(string[] a, Npc b) {
    AutoMapEngine.instance.labels = a;
    MyVector vec = new MyVector();
    for (int i = 0; i < a.Length; i++) {
        Command cmd = new Command(a[i], 0x2b31, b);
        vec.Add(cmd);
    }
    Menu menu = GameCanvas.menu;
    menu.RefreshMenu(vec, 2);
    return;
}

// RVA: 0x3B1A00 Offset: 0x3B0600 VA: 0x103B1A00
public bool hitTestPopup(int a, int b) {
    int i = 0;
    while (true) {
        if (PopUp.vPopups.Size() <= i) {
            return false;
        }
        PopUp box = (PopUp)PopUp.vPopups.Get(i);
        if (box == null) {
            i = i + 1;
            continue;
        }
        int y = box.cy;
        if (box.cx <= a && a <= box.cw + box.cx && y <= b && b <= box.ch + y) {
            if (y < 0x19) {
                if (TileMap.isNoPkMap()) {
                    if (Char.GetChar().cTypePk != 0) {
                        return false;
                    }
                }
            }
            if (box.isPaint) {
                box.timeDelay = 10;
                return true;
            }
        }
        i = i + 1;
    }
}

// RVA: 0x3C23B0 Offset: 0x3C0FB0 VA: 0x103C23B0
public void openModMenu() {
    MyVector num3;
    string var2;
    Command var4;
  Char c1 = Char.GetChar();
  c1.lastActionMillis = 0;
  Char.flag = 0 != 0;
  num3 = null; // ALLOC
  num3 = new MyVector();
  string[] num1a = mResources.stringArray_ldc;
  var2 = num1a[1];
  var4 = null; // ALLOC
  var4 = new Command(var2, 0x1af2d);
  num3.Add(var4);
  num1a = mResources.stringArray_ldc;
  if (num1a.Length < 3) {
    LAB_103c2576:
    ;
  }
  var2 = num1a[2];
  var4 = null; // ALLOC
  var4 = new Command(var2, 0x1af2e);
  num3.Add(var4);
  num1a = mResources.stringArray_ldc;
  var2 = num1a[3];
  var4 = null; // ALLOC
  var4 = new Command(var2, 0x1af2f);
  num3.Add(var4);
  Menu mn = GameCanvas.menu;
  mn.OpenMenu(num3, 3);
  return;
}


// RVA: 0x3B7A40 Offset: 0x3B6640 VA: 0x103B7A40
public void paintSpinWheel(mGraphics a) {
  int[] nums;
  mFont font;
  string var2;
  string var3;
  string var4;
  int var5;
  if (spinTimeLeft == 0) {
    return;
  }
  var5 = 0;
  var4 = string.Empty;
  nums = intArray_iew;
  if (nums == null || intArray_iex == null) {
    return;
  }
  do {
    if (nums.Length <= (int)var5) {
      PopUp.paintPopUp(a, 0x14, 0x2d, 0x5f, 0x23, 0xffffff, 0 != 0);
      font = mFont.tahoma_7b_dark;
      font.drawString(a, mResources.kquaVongQuay, 0x44, 0x32, 2);
      font = mFont.tahoma_7b_dark;
      var4 = string.Concat(var4, string.Empty);
      font.drawString(a, var4, 0x44, 0x41, 2);
      return;
    }
    nums = intArray_iex;
    if (nums.Length <= var5) {
      return;
    }
    var2 = nums[var5].ToString();
    var3 = " ";
    var4 = string.Concat(var4, var2, var3);
    var5 = var5 + 1;
    nums = intArray_iew;
  } while( true );
}


// RVA: 0x3B5360 Offset: 0x3B3F60 VA: 0x103B5360
public void updateTouchButtons() {
    if (GameCanvas.isMouseFocus(menuBtnX, menuBtnY, 0x16, 0x16)) {
        if (TileMap.isInAirMap() == false) {
            mScreen.keyMouse = 0xf;
        }
        return;
    }
    if (GameCanvas.isMouseFocus(skillBtnX, skillBtnY, 0x28, 0x28)) {
        if (Char.GetChar().status != 0xe) {
            mScreen.keyMouse = 10;
            return;
        }
        return;
    }
    if (GameCanvas.isMouseFocus(padBtnRightX, padBtnRightY, 0x28, 0x28)) {
        if (Char.GetChar().status != 0xe) {
            mScreen.keyMouse = 5;
            return;
        }
        return;
    }
    if (cmdMenu != null) {
        if (GameCanvas.isMouseFocus(cmdMenu.x, cmdMenu.y, cmdMenu.w / 2, cmdMenu.h)) {
            mScreen.keyMouse = 1;
            return;
        }
    }
    mScreen.keyMouse = -1;
    return;
}

// RVA: 0x3B3210 Offset: 0x3B1E10 VA: 0x103B3210
public void stopFireEffect() {
    fireEffectActive = false;
    EffecMn.RemoveEffect(0x11);
    if (fireEffectAlt)
    {
        fireEffectAlt = false;
        EffecMn.RemoveEffect(0x19);
    }
}

// RVA: 0x3C16B0 Offset: 0x3C02B0 VA: 0x103C16B0
public static void loadImg() {
  TileMap.Init();
  return;
}

// RVA: 0x3C29F0 Offset: 0x3C15F0 VA: 0x103C29F0
public int IndexOf(sbyte a) {
    int i = 0;
    while (true) {
        if (ll_hqf.Size() <= i) {
            return -1;
        }
        PKFlag elem = (PKFlag)ll_hqf.Get(i);
        if (elem != null) {
            if (elem.cflag == a) {
                return elem.IDimageFlag;
            }
        }
        i = i + 1;
    }
}

// RVA: 0x3C42D0 Offset: 0x3C2ED0 VA: 0x103C42D0
public static void UpdateMap() {
  if (GameScr.platformType == 0) {
    return;
  }
  GameScr.padBtnRightX = GameCanvas.w + -0x2d;
  GameScr.padBtnMidX = GameScr.padBtnRightX;
  GamePad pad = GameScr.de_hwn;
  if (pad.isLargeGamePad || pad.isMediumGamePad) {
    GameScr.skillBarX = pad.yZone + 0x14;
    GameScr.wSkill = 0x1e;
    GameScr.skillBtnX = GameScr.padBtnRightX + -0x2d;
  }
  GameScr.padBtnMidX = GameCanvas.w + -0x29;
  GameScr.padBtnRightY = GameCanvas.h + -0x2d;
  GameScr.padBtnMidY = GameScr.padBtnRightY + -0x2d;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void onByteMessage(sbyte a) {
  return;
}

// RVA: 0x3B8040 Offset: 0x3B6C40 VA: 0x103B8040
public static Npc GetFont(short a) {
    int i = 0;
    while (true) {
        if (ll_hqe.Size() <= i) {
            return null;
        }
        Npc npc = (Npc)ll_hqe.Get(i);
        if (npc.template.npcTemplateId == (int)a) {
            return npc;
        }
        i = i + 1;
    }
}

// RVA: 0x3B06C0 Offset: 0x3AF2C0 VA: 0x103B06C0
public IEntity getEntityAtPoint(int a, int b) {
    MyVector[] vecs = new MyVector[4];
    vecs[0] = ll_hqd;
    vecs[1] = ll_hqe;
    vecs[2] = ll_hqa;
    vecs[3] = ll_hpz;
    IEntity best = null;
    int bestDist = 0;
    for (int u = 0; u < vecs.Length; u++) {
        int j = 0;
        while (true) {
            if (vecs[u].Size() <= j) {
                break;
            }
            IEntity ent = (IEntity)vecs[u].Get(j);
            if (ent.IsAlive() == false) {
                if (TargetSelector.instance.IsEntityTargetable(ent)) {
                    bool skip = false;
                    Mob mob = ent as Mob;
                    if (mob != null) {
                        if (mob.isMobMe) {
                            if (ent.Equals(Char.GetChar().mobMe)) {
                                skip = true;
                            }
                        }
                    }
                    if (skip == false) {
                        int x = ent.getX();
                        int y = ent.GetY();
                        int h = ent.GetH();
                        int w = ent.GetW();
                        if (isPointInRect(a, b, (x - h / 2) - 0x1e, (y - w) - 0x1e, h + 0x3c, w + 0x3c)) {
                            if (best == null) {
                                int dx = Res.tan(a - x);
                                int dy = Res.tan(b - y);
                                bestDist = dy + dx;
                                best = ent;
                                if (u == 1) {
                                    return ent;
                                }
                            } else {
                                int dx = Res.tan(a - x);
                                int dy = Res.tan(b - y);
                                if (dy + dx < bestDist) {
                                    bestDist = dy + dx;
                                    best = ent;
                                }
                            }
                        }
                    }
                }
            }
            j = j + 1;
        }
    }
    return best;
}

// RVA: 0x3BB4A0 Offset: 0x3BA0A0 VA: 0x103BB4A0
public void paintFocusInfo(mGraphics a, IEntity b, int c, int d) {
    a.DrawImageCentered(dl_igw, c, d, 0);
    if (b == null) {
        return;
    }
    Npc npc = b as Npc;
    if (npc != null) {
        mFont font = mFont.tahoma_7_red;
        string text = string.Concat(npc.template.name, " (", npc.template.npcTemplateId.ToString(), ")");
        font.drawStringBorder(a, text, c + 0x1c, d - 2, 0, mFont.tahoma_7_grey);
        a.DrawImageSimple(dl_ihg, c + 2, d + 3, 0);
        a.DrawImageSimple(dl_igx, c + 0x19, d + 0xd, 0);
        return;
    }
    string money;
    Char chr = b as Char;
    if (chr != null) {
        mFont font = mFont.tahoma_7_red;
        string text = string.Concat(chr.currStrLevel, " (", chr.cID.ToString(), ")");
        
        font.drawStringBorder(a, text, c + 0x1c, d - 2, 0, mFont.tahoma_7_grey);
        if (chr.hasRedName == false) {
            if (chr.planet == 0) {
                a.DrawImageSimple(dl_ihb, c + 2, d + 3, 0);
            } else if (chr.planet == 1) {
                a.DrawImageSimple(dl_ihc, c + 2, d + 3, 0);
            } else if (chr.planet == 2) {
                a.DrawImageSimple(dl_ihd, c + 2, d + 3, 0);
            }
        } else {
            a.DrawImageSimple(dl_ihf, c + 2, d + 3, 0);
        }
        int bar = chr.cMaxHP > 0 ? (int)(chr.cHP * 0x44 / chr.cMaxHP) : 0;
        if (0 < bar) {
            a.DrawImageClipFlipped(dl_igx, 0, 0, bar, 8, 0, c + 0x19, d + 0xd, mGraphics.TOP | mGraphics.LEFT);
        }
        money = string.Concat(NinjaUtil.getDate2(chr.cHP), "/", NinjaUtil.getDate2(chr.cMaxHP));
        
        if (0xc < money.Length) {
            money = string.Concat(NinjaUtil.getDate2(chr.cHP), "/", NinjaUtil.FormatMoney(chr.cMaxHP));
        }
    } else {
        Mob mob = b as Mob;
        if (mob == null) {
            return;
        }
        mFont font = mFont.tahoma_7_red;
        string[] parts_arg = new string[6];
        parts_arg[0] = mob.GetSkill().name;
        parts_arg[1] = " (";
        parts_arg[2] = mob.GetSkill().mobTemplateId.ToString();
        parts_arg[3] = " - ";
        parts_arg[4] = mob.mobId.ToString();
        parts_arg[5] = ")";
        string text = string.Concat(parts_arg);
        
        font.drawStringBorder(a, text, c + 0x1c, d - 2, 0, mFont.tahoma_7_grey);
        a.DrawImageSimple(dl_ihe, c + 2, d + 3, 0);
        int bar = mob.hpInjure > 0 ? (int)(mob.mp * 0x44 / mob.hpInjure) : 0;
        if (0 < bar) {
            a.DrawImageClipFlipped(dl_igx, 0, 0, bar, 8, 0, c + 0x19, d + 0xd, mGraphics.TOP | mGraphics.LEFT);
        }
        money = string.Concat(NinjaUtil.getDate2(mob.mp), "/", NinjaUtil.getDate2(mob.hpInjure));
        
        if (0xc < money.Length) {
            money = string.Concat(NinjaUtil.getDate2(mob.mp), "/", NinjaUtil.FormatMoney(mob.hpInjure));
        }
    }
    mFont font2 = null;
    switch (mGraphics.zoomLevel) {
    case 1:
    case 2:
    case 3:
    case 4:
        font2 = mFont.tahoma_7_yellow;
        break;
    default:
        return;
    }
    font2.drawString(a, money, c + 0x1c, d + 0xb, 0);
    return;
}

// RVA: 0x3B4BB0 Offset: 0x3B37B0 VA: 0x103B4BB0
public void refreshTeam() {
    int i = 0;
    while (true) {
        if (Char.GetChar().vSkillFight.Size() - 1 <= i) {
            return;
        }
        Skill cur = (Skill)Char.GetChar().vSkillFight.Get(i);
        int j = i;
        while (true) {
            j = j + 1;
            if (Char.GetChar().vSkillFight.Size() <= j) {
                break;
            }
            Skill other = (Skill)Char.GetChar().vSkillFight.Get(j);
            if (other.template.type < cur.template.type) {
                Char.GetChar().vSkillFight.insertElementAt(other, i);
                Char.GetChar().vSkillFight.insertElementAt(cur, j);
                cur = other;
            }
        }
        i = i + 1;
    }
}

// RVA: 0x3A4C60 Offset: 0x3A3860 VA: 0x103A4C60 Slot: 10
public void onChatFromMe(string a, string b) {
    if (AutoController.instance.LoadAutoItemList(a)) {
        ChatTextField box = ChatTextField.Instance();
        if (box != null) {
            box.isShow = false;
        }
        return;
    }
    GameCanvas.debug("CHAT", 0);
    if (autoCrackBallOn == false || GameCanvas.isTouch) {
        ChatTextField.Instance().isShow = false;
    }
    if (b.Equals(mResources.chat_player)) {
        int cid = ds_hvy.charId;
        if (cid == Char.GetChar().cID) {
            return;
        }
        Service.GetInstance().chatToPlayer(a, ds_hvy.charId);
        return;
    } else {
        if (a.Equals(string.Empty) == false) {
            Service.GetInstance().chatPublic(a);
        }
        return;
    }
}

// RVA: 0x3B8240 Offset: 0x3B6E40 VA: 0x103B8240
public static void UpdateChar(Char a) {
    if (AutoRecallSettings.instance.kb_jhj.value) {
        return;
    }
    int i = 0;
    while (true) {
        if (ll_hpz.Size() <= i) {
            break;
        }
        Char item = (Char)ll_hpz.Get(i);
        if (item.cID == a.cID) {
            ll_hpz.addElement(item);
            i = i - 1;
        }
        i = i + 1;
    }
    if (string.IsNullOrEmpty(a.currStrLevel)) {
        a.isAutoTarget = true;
    }
    string tn = a.currStrLevel;
    if (tn.StartsWith("$")) {
        a.currStrLevel = a.currStrLevel.Substring(1);
        a.nameFlagDollar = true;
    } else if (a.currStrLevel.StartsWith("#")) {
        a.currStrLevel = a.currStrLevel.Substring(1);
        a.nameFlagHash = true;
    } else {
        string tn3 = a.currStrLevel;
        if (0 < tn3.Length) {
            if (tn3 != "Trọng tài") {
                string first = a.currStrLevel.Substring(0, 1);
                char pc = char.Parse(first);
                if (char.IsUpper(pc)) {
                    a.hasRedName = true;
                }
            }
        }
    }
    ll_hpz.Add(a);
    AutoController.instance.UpdateTrackedChar(a);
    Char ch = Char.GetChar();
    if (ch.flagDefaultRx == false) {
        return;
    }
    Char ch2 = Char.GetChar();
    if (ch2.cID != Math.Abs(a.cID)) {
        return;
    }
    if (a.nameFlagDollar == false && a.nameFlagHash == false) {
        return;
    }
    Char ch3 = Char.GetChar();
    ch3.vMovePoints = a;
    return;
}

// RVA: 0x3B3920 Offset: 0x3B2520 VA: 0x103B3920
public void onCancelChat() {
    Char cA = Char.GetChar();
    Char cB = Char.GetChar();
    cB.velY = 0;
    cA.velX = 0;
    if (Char.GetChar().isAttacPlayerStatus()) {
        if (Char.GetChar().IsNpc()) {
            if (canUseSelectedSkill()) {
                Char.GetChar().updateChargeSkill();
            }
            return;
        }
    }
    Char recv = Char.GetChar();
    if (recv.isPunchKickSkill()) {
        if (Char.GetChar().IsNpc()) {
            if (canUseSelectedSkill() == false) {
                Char chx = Char.GetChar();
                chx.resetPartTemp();
                return;
            } else {
                Char chx = Char.GetChar();
                chx.show();
                return;
            }
        }
    }
    Char holder = Char.GetChar();
    if (holder == null || holder.myskill == null || sks == null || (uint)holder.myskill.skillId >= (uint)sks.Length) {
        return;
    }
    SkillPaint tbl = sks[(uint)holder.myskill.skillId];
    Char c1 = Char.GetChar();
    int fx = c1.cx;
    Char c2 = Char.GetChar();
    int fy = c2.cy;
    bool ev = TileMap.hasTileFlag(fx, fy, 2);
    Char.GetChar().SetAutoSkill(tbl, ev ? 0 : 1);
    return;
}

// RVA: 0x3B8B30 Offset: 0x3B7730 VA: 0x103B8B30
public void openUIZone(mGraphics a) {
    try {
    if (ChatPopup.currChatPopup == null) {
        int serverType = GetServerType();
        if (serverType != -1) {
            Npc best = null;
            int i = 0;
            while (true) {
                if (ll_hqe.Size() <= i) {
                    break;
                }
                Npc npc = (Npc)ll_hqe.Get(i);
                if (npc.template.npcTemplateId == serverType) {
                    if (best != null) {
                        int candDist = Res.tan(npc.cx - Char.GetChar().cx);
                        int bestDist = Res.tan(best.cx - Char.GetChar().cx);
                        if (bestDist <= candDist) {
                            i = i + 1;
                            continue;
                        }
                    }
                    best = npc;
                }
                i = i + 1;
            }
            if (best == null) {
                return;
            }
            if (best.status == 0xf) {
                return;
            }
            int npcX = best.cx;
            if (camY < npcX && npcX < screenWidth + camY) {
                int npcY = best.cy;
                if (camXFrac < npcY && npcY < screenHeight + camXFrac) {
                    return;
                }
            }
            if (GameCanvas.gameTick % 10 < 5) {
                return;
            }
            int dx = best.cx - Char.GetChar().cx;
            int dy = best.cy - Char.GetChar().cy;
            int px = 0;
            int py = 0;
            int flip = 0;
            if (dx < 1 || dy < 0) {
                if (dx < 0) {
                    if (dy < 0) {
                        flip = 0;
                        if (dx < 1 && dy < 0) {
                            int edx = Res.tan(dx);
                            int edy = Res.tan(dy);
                            if (edy <= edx) {
                                px = 10;
                                py = screenHeight / 2 + 0x1e;
                                if (GameCanvas.isTouch) {
                                    py = screenHeight / 2 + 10;
                                }
                                flip = 3;
                            } else {
                                py = 10;
                                flip = 6;
                                px = screenWidth / 2;
                            }
                        }
                    } else {
                        int edx = Res.tan(dx);
                        int edy = Res.tan(dy);
                        if (edx < edy) {
                            flip = 5;
                            px = screenWidth / 2;
                            py = screenHeight - 10;
                            preparePaintClip(a);
                            a.DrawImageClipFlipped(dl_iag, 0, 0, 0xd, 0x10, flip, px, py, GraphicsAnchors.anchorCenter);
                            return;
                        }
                        px = 10;
                        py = screenHeight / 2 + 0x1e;
                        if (GameCanvas.isTouch) {
                            py = screenHeight / 2 + 10;
                        }
                        flip = 3;
                    }
                } else {
                    if (dy < 0) {
                        int edx = Res.tan(dx);
                        int edy = Res.tan(dy);
                        if (edx < edy) {
                            py = 10;
                            flip = 6;
                            px = screenWidth / 2;
                        } else {
                            px = screenWidth - 10;
                            py = screenHeight / 2 + 0x1e;
                            if (GameCanvas.isTouch) {
                                py = screenHeight / 2 + 10;
                            }
                            flip = 0;
                        }
                    }
                    if (dx < 1 && dy < 0) {
                        int edx = Res.tan(dx);
                        int edy = Res.tan(dy);
                        if (edy <= edx) {
                            px = 10;
                            py = screenHeight / 2 + 0x1e;
                            if (GameCanvas.isTouch) {
                                py = screenHeight / 2 + 10;
                            }
                            flip = 3;
                        } else {
                            py = 10;
                            flip = 6;
                            px = screenWidth / 2;
                        }
                    }
                }
            } else {
                int edx = Res.tan(dx);
                int edy = Res.tan(dy);
                if (edx < edy) {
                    flip = 5;
                    px = screenWidth / 2;
                    py = screenHeight - 10;
                } else {
                    px = screenWidth - 10;
                    py = screenHeight / 2 + 0x1e;
                    if (GameCanvas.isTouch) {
                        py = screenHeight / 2 + 10;
                    }
                    flip = 0;
                }
            }
            preparePaintClip(a);
            a.DrawImageClipFlipped(dl_iag, 0, 0, 0xd, 0x10, flip, px, py, GraphicsAnchors.anchorCenter);
            return;
        }
    }
    return;
    } catch (Exception ex) {
        GameCanvas.debug("Loi ham arrow to npc: " + ex.ToString(), 0);
    }
}

// RVA: 0x3B9690 Offset: 0x3B8290 VA: 0x103B9690
public void paintHpMpBarRight(mGraphics a, Char b) {
    if (b == null) {
        return;
    }
    int bar3 = b.cMaxHP > 0 ? (int)(hpBarW * b.cHP / b.cMaxHP) : 0;
    int bar4 = b.cMaxMP > 0 ? (int)(mpBarWidth * b.cMP / b.cMaxMP) : 0;
    int bar5 = b.cMaxHP > 0 ? (int)(hpBarW * displayHp / b.cMaxHP) : 0;
    int bar6 = b.cMaxMP > 0 ? (int)(mpBarWidth * displayMp / b.cMaxMP) : 0;
    int w2 = GameCanvas.w;
    int iw = mGraphics.getImageWidth(dl_hvz);
    a.setClip((w2 / 2 - iw) + 0x3a, 0, 0x5f, 100);
    int iw2 = mGraphics.getImageWidth(dl_hvz);
    int ih2 = mGraphics.GetImageHeight(dl_hvz);
    a.DrawImageClipAlt(dl_hvz, 0, 0, iw2, ih2, 2, w2 / 2 + 0x3c, 0, mGraphics.TOP | mGraphics.RIGHT);
    a.setClip((w2 / 2 - bar5) - 0x17, 5, bar5, 10);
    a.DrawImageSimple(dl_hwe, w2 / 2 - 0x17, 5, mGraphics.TOP | mGraphics.RIGHT);
    a.setClip(0, 0, w2, GameCanvas.h);
    a.setClip((w2 / 2 - bar3) - 0x17, 5, bar3, 10);
    a.DrawImageSimple(dl_hwb, w2 / 2 - 0x17, 5, mGraphics.TOP | mGraphics.RIGHT);
    a.setClip(0, 0, w2, GameCanvas.h);
    a.setClip(((w2 / 2 - mpBarWidth) + (int)hpBarW) - bar6 - 0x17, 0x14, bar6, 6);
    a.DrawImageSimple(dl_hwf, w2 / 2 - 0x17, 0x14, mGraphics.TOP | mGraphics.RIGHT);
    a.setClip(0, 0, w2, GameCanvas.h);
    a.setClip(((w2 / 2 - mpBarWidth) + (int)hpBarW) - bar4 - 0x17, 0x14, bar4, 6);
    a.DrawImageSimple(dl_hwc, w2 / 2 - 0x17, 0x14, mGraphics.TOP | mGraphics.RIGHT);
    a.setClip(0, 0, w2, GameCanvas.h);
    return;
}

// RVA: 0x3B2FA0 Offset: 0x3B1BA0 VA: 0x103B2FA0
public void showViewInfo() {
    int[] num1;
    int var2;
    int var3;
  fireEffectActive = 1 != 0;
  num1 = GameCanvas.intArray_hjt;
  var2 = num1.Length - 1;
  if (var2 < num1.Length) {
    var3 = num1[var2];
    var3 = mGraphics.blendColor(0.4f, 0, var3);
    effectTintColor = var3;
    return;
  }
}

// RVA: 0x3B7120 Offset: 0x3B5D20 VA: 0x103B7120
public bool isFireMapActive() {
  return fireMapActive != false;
}

// RVA: 0x3C2730 Offset: 0x3C1330 VA: 0x103C2730
public void giaodich(int a) {
    Char ch = GetCharById(a);
    if (ch != null) {
        string label = ch.currStrLevel + mResources.want_to_trade;
        Command cmd1 = new Command(mResources.YES, 0x2b6a, ch);
        Command cmd2 = new Command(mResources.NO, 0x7d9, ch);
        ShowDialog(label, cmd1, cmd2);
    }
}

// RVA: 0x3AC9E0 Offset: 0x3AB5E0 VA: 0x103AC9E0
public void showClanInviteDialog(string a, int b, int c) {
    ClanObject pair = new ClanObject();
    pair.code = c;
    pair.clanID = b;
    Command cmd1 = new Command(mResources.YES, 0x2ee2, pair);
    Command cmd2 = new Command(mResources.NO, 0x2ee3, pair);
    ShowDialog(a, cmd1, cmd2);
}

// RVA: 0x3B1700 Offset: 0x3B0300 VA: 0x103B1700
public void updateGamePad() {
    bool ch1;
    int num2;
    int num3;
  num3 = GameCanvas.px + pointerCamX;
  num2 = GameCanvas.py + pointerCamY;
  if (clickBlocked == false) {
    ch1 = hitTestPopup(num3, num2);
    if (ch1 == false) {
      ch1 = checkClipTopChatPopUp(num3, num2);
      if (ch1 == false) {
        handleClickMove(num3, num2, 0);
      }
    }
  }
  return;
}

// RVA: 0x3B1B90 Offset: 0x3B0790 VA: 0x103B1B90
public void handleClickMove(int a, int b, int c) {
    if (de_hwn.IsPressed()) {
        return;
    }
    if (GameCanvas.isPointerMove) {
        return;
    }
    Char.GetChar().stopMoving();
    bool toRect = false;
    if (a < TileMap.mapPixelWidth) {
        if (TileMap.mapPixelWidth - 0x20 < a) {
            toRect = true;
        }
    }
    if (toRect) {
        Char chr = Char.GetChar();
        MovePoint rect = new MovePoint(TileMap.mapPixelWidth, b);
        if (chr != null) {
            chr.eProtect = rect;
        }
        return;
    }
    if (0x1f < a || a < 1) {
        if (a < TileMap.mapPixelWidth) {
            if (TileMap.mapPixelWidth - 0x30 < a) {
                Char chr = Char.GetChar();
                MovePoint rect = new MovePoint(TileMap.mapPixelWidth, b);
                if (chr != null) {
                    chr.eProtect = rect;
                }
                return;
            }
        }
        if (0x2f < a || a < 1) {
            clickWorldX = a;
            clickWorldY = b;
            targetGroundFound = false;
            Char.GetChar().actionDelay = 0;
            int loop2Limit;
            int loop1Limit;
            if (Char.GetChar().canFly == false) {
                loop2Limit = 0x410;
                loop1Limit = 0x424;
            } else {
                if (Char.GetChar().cMP <= 0) {
                    loop2Limit = 0x410;
                    loop1Limit = 0x424;
                } else {
                    loop2Limit = 0x28;
                    loop1Limit = 0x3c;
                }
            }
            if (Char.GetChar() != null) {
                if (Char.GetChar().cy < clickWorldY) {
                    if (Res.tan(clickWorldX - Char.GetChar().cx) < 0xc) {
                        return;
                    }
                }
                int off = 0;
                do {
                    if (TileMap.mapPixelHeight - 0x18 <= clickWorldY + off) {
                        break;
                    }
                    if (TileMap.hasTileFlag(clickWorldX, clickWorldY + off, 2)) {
                        clickWorldY = TileMap.snapYToTile(clickWorldY + off);
                        targetGroundFound = true;
                        break;
                    }
                    off = off + 0x18;
                } while (off < loop1Limit);
                int off2 = 0;
                do {
                    if (TileMap.hasTileFlag(clickWorldX, clickWorldY - off2, 2)) {
                        clickWorldY = TileMap.snapYToTile(clickWorldY - off2);
                        targetGroundFound = true;
                        break;
                    }
                    off2 = off2 + 0x18;
                } while (off2 < loop2Limit);
                hasPendingClick = true;
                clickFocusSet = false;
                int nb;
                if (targetGroundFound == false) {
                    nb = 0x1e;
                } else if (clickWorldY <= b) {
                    nb = clickWorldY;
                } else {
                    nb = b;
                }
                moveDestY = nb;
                if (Char.GetChar() != null) {
                    Char.GetChar().actionDelay = 0;
                    if (targetGroundFound == false) {
                        if (clickWorldY < Char.GetChar().cy - 0x32) {
                            Char.GetChar().actionDelay = 0x14;
                        }
                    }
                }
                moveTolerance = 0x1e;
                autoFireState = 0;
                if (Char.GetChar() != null) {
                    if (Char.GetChar().holder) {
                        Char.GetChar().setDefaultBody();
                    }
                    MovePoint rect2 = new MovePoint(clickWorldX, clickWorldY);
                    if (Char.GetChar() != null) {
                        Char.GetChar().eProtect = rect2;
                        Char cA = Char.GetChar();
                        Char cB = Char.GetChar();
                        if (cB != null) {
                            int fx = cB.cx;
                            Char cC = Char.GetChar();
                            if (cC != null && cC.eProtect != null) {
                                int rx = cC.eProtect.xEnd;
                                if (cA != null) {
                                    cA.cDir = (fx == rx || fx - rx < 0) ? 1 : -1;
                                    if (Char.GetChar() != null) {
                                        Char.GetChar().endMovePointCommand = null;
                                        focusAttackActive = false;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        } else {
            goto LEFT;
        }
        return;
    }
LEFT:
    MovePoint rectF = new MovePoint(0, b);
    Char.GetChar().eProtect = rectF;
    return;
}

// RVA: 0x3BD490 Offset: 0x3BC090 VA: 0x103BD490
public void paintSkillBar(mGraphics a) {
    if (ku_hwj != null) {
        paintChatVip(a);
        return;
    }
    if (GameCanvas.currentDialog != null) {
        return;
    }
    if (ChatPopup.currChatPopup != null) {
        return;
    }
    if (GameCanvas.menu.showMenu) {
        return;
    }
    if (isAnyFeatureOn()) {
        return;
    }
    if (GameCanvas.panel.isShow) {
        return;
    }
    if (Char.GetChar() == null || (Char.GetChar().taskMaint != null && Char.GetChar().taskMaint.id == 0)) {
        return;
    }
    if (ChatTextField.Instance().isShow) {
        return;
    }
    if (GameCanvas.currentScreen == MoneyCharge.instance) {
        return;
    }
    long elapsed = mSystem.CurrentTimeMillis() - lastPetReviveTime;
    int prog = 0;
    if (elapsed < 10000) {
        prog = (int)(elapsed * 0x14 / 10000);
    }
    if (GameCanvas.isTouch == false) {
        Image img;
        if (mScreen.keyTouch == 10) {
            img = dl_hva;
        } else {
            img = dl_huz;
        }
        a.DrawImageCentered(img, skillBtnX + skillBarX - 1, skillBtnY - 1, 0);
        SmallImage.PaintPart(a, 0x21e, skillBtnX + 3 + skillBarX, skillBtnY + 3, 0, 0);
        string text = string.Empty + potionCount.ToString();
        mFont.number_gray.drawString(a, text, skillBtnX + skillBarX + 0x16, skillBtnY + 0xf, 1);
        if (elapsed <= 9999) {
            a.SetGray(0x298861);
            int bar = (int)(elapsed * 0x14 / 10000);
            a.FillRect(skillBtnX + skillBarX + 3, skillBtnY + 3 + bar, 0x14, 0x14 - bar);
        }
    } else {
        if (Char.GetChar().status != 0xe) {
            if (de_hwn.isSmallGamePad == false) {
                a.SetGray(0x939090);
                a.FillRect(skillBtnX + 10, skillBtnY + 0xe, 0x14, 0x12);
                a.SetGray(0xffffff);
                int y2 = skillBtnY;
                int h;
                if (prog == 0) {
                    y2 = y2 + 10;
                    h = 0x12;
                } else {
                    y2 = (y2 - prog) + 0x1e;
                    h = prog;
                }
                a.FillRect(skillBtnX + 10, y2 + 4, 0x14, h);
                Image img2;
                if (mScreen.keyTouch == 10) {
                    img2 = dl_hve;
                } else {
                    img2 = dl_hvd;
                }
                a.DrawImageCentered(img2, skillBtnX + 0x14, skillBtnY + 0x18, mGraphics.VCENTER | mGraphics.HCENTER);
                string text = string.Empty + potionCount.ToString();
                mFont.tahoma_7_red.drawString(a, text, skillBtnX + 0x14, skillBtnY + 0x13, 2);
            } else if (platformType == 1) {
                Image img;
                if (mScreen.keyTouch == 10) {
                    img = dl_hva;
                } else {
                    img = dl_huz;
                }
                a.DrawImageCentered(img, skillBtnX + skillBarX - 1, skillBtnY + 9, 0);
                SmallImage.PaintPart(a, 0x21e, skillBtnX + 3 + skillBarX, skillBtnY + 0xd, 0, 0);
                string text = string.Empty + potionCount.ToString();
                mFont.number_gray.drawString(a, text, skillBtnX + skillBarX + 0x16, skillBtnY + 0x17, 1);
                if (elapsed <= 9999) {
                    a.SetGray(0x298861);
                    int bar = (int)(elapsed * 0x14 / 10000);
                    a.FillRect(skillBtnX + skillBarX + 3, skillBtnY + 0xd + bar, 0x14, 0x14 - bar);
                }
            } else {
                a.SetGray(0x939090);
                a.FillRect(skillBtnX + 9, skillBtnY + 0x14, 0x16, 0x14);
                a.SetGray(0xffffff);
                int y2 = skillBtnY;
                int h;
                if (prog == 0) {
                    y2 = y2 + 10;
                    h = 0x14;
                } else {
                    y2 = (y2 - prog) + 0x1e;
                    h = prog;
                }
                a.FillRect(skillBtnX + 9, y2 + 10, 0x16, h);
                Image img2;
                if (mScreen.keyTouch == 10) {
                    img2 = dl_hve;
                } else {
                    img2 = dl_hvd;
                }
                a.DrawImageCentered(img2, skillBtnX, skillBtnY + 10, 0);
                string text = string.Empty + potionCount.ToString();
                mFont.tahoma_7_red.drawString(a, text, skillBtnX + 0x14, skillBtnY + 0x19, 2);
            }
        }
    }
    if (showSkillShortcuts == false) {
        doDoubleClickToObj(a);
        return;
    }
    Skill[] arr = keySkill;
    int u = 0;
    while (true) {
        if (skillVisibleCount <= u) {
            doDoubleClickToObj(a);
            return;
        }
        Skill sk = arr[u];
        if (sk != Char.GetChar().myskill) {
            a.DrawImageCentered(dl_huz, skillBarX + intArray_iaw[u] - 1, intArray_iax[u] - 1, 0);
        }
        if (sk != null) {
            if (sk == Char.GetChar().myskill) {
                a.DrawImageCentered(dl_hva, skillBarX + intArray_iaw[u] - 1, intArray_iax[u] - 1, 0);
                if (GameCanvas.isTouch) {
                    if (Main.isPC == false) {
                        float scale = GraphicsSettingsModule.instance.GetValue();
                        a.DrawImageClipScaledAlt(Mob.imgHP, 0, 0xc, 9, 6, 0, intArray_iaw[u] + skillBarX + 7, intArray_iax[u] - 7, 0, scale);
                    }
                }
            }
            sk.paint(skillBarX + intArray_iaw[u] + 11, intArray_iax[u] + 11, a);
            bool drawMarker = false;
            if (u == selectedSkillSlot && isExtraFeaturesOn() == false) {
                if (GameCanvas.gameTick % 10 < 6) {
                    if (u == focusedSkillSlot) {
                        drawMarker = true;
                    }
                } else {
                    drawMarker = true;
                }
            } else {
                if (u == focusedSkillSlot) {
                    drawMarker = true;
                }
            }
            if (drawMarker) {
                a.DrawImageCentered(ItemMap.imageFlare, skillBarX + intArray_iaw[u] + 0xd, intArray_iax[u] + 0xe, 3);
            }
            if (sk.template.icon_ner.value) {
                a.SetColor(new Color(0f, 0f, 0f, 1f));
                a.DrawLine(skillBarX + intArray_iaw[u] + 2, intArray_iax[u] + 2, 0x12, 0x12);
                a.DrawLine(skillBarX + 3 + intArray_iaw[u], intArray_iax[u] + 3, 0x10, 0x10);
            }
        }
        u = u + 1;
    }
}

// RVA: 0x3C5230 Offset: 0x3C3E30 VA: 0x103C5230
public void paintScrollingAnnouncement(mGraphics a) {
    MyVector num1 = GameScr.ll_iet;
    int count = num1.Size();
  if (count == 0) {
    return;
  }
  a.setClip(0, GameCanvas.h + -9, GameCanvas.w, 0xf);
  a.FillRectBordered(0, GameCanvas.h + -9, GameCanvas.w, 0xf, 0, 0x5a);
  string piVar3 = (string)GameScr.ll_iet.Get(0);
  mFont.tahoma_7_yellow.drawStringBorder(a, piVar3, announcementX, GameCanvas.h + -0xb, 0, mFont.tahoma_7_grey);
  return;
}

// RVA: 0x3C65E0 Offset: 0x3C51E0 VA: 0x103C65E0
public static void paintHPBar_NEW(mGraphics a, int b, int c, Char d) {
    if (d == null) {
        return;
    }
    a.DrawImageSimple(dl_ifv, b, c, 0);
    int pix = dl_ifp.getHeight();
    int h2 = dl_ifp.getWidth() / 2;
    int fill1 = d.cMaxHP > 0 ? (int)(d.cHP * pix / d.cMaxHP) : 0;
    if (fill1 < 1) {
        fill1 = 1;
    } else if (pix < fill1) {
        fill1 = pix;
    }
    a.DrawImageClipFlipped(dl_ifp, 0, h2, fill1, h2, 0, b + 3, c + 0x13, 0);
    int fill2 = d.cMaxMP > 0 ? (int)(d.cMP * pix / d.cMaxMP) : 0;
    if (fill2 < 1) {
        pix = 1;
    } else if (fill2 <= pix) {
        pix = fill2;
    }
    a.DrawImageClipFlipped(dl_ifp, 0, 0, pix, h2, 0, b + 3, c + 0x19, 0);
    int nameX = b + 1 + dl_ifv.getHeight() / 2;
    mFont font = mFont.tahoma_7_green2;
    font.drawString(a, d.currStrLevel, nameX, c + 4, 2);
    if (d.mobFocus == null) {
        if (d.npcFocus == null) {
            if (d.charFocus != null) {
                font.drawString(a, d.charFocus.currStrLevel, nameX, c + 0x20, 2);
            }
            return;
        }
        NpcTemplate dd = d.npcFocus.template;
        font.drawString(a, dd.name, nameX, c + 0x20, 2);
        return;
    } else {
        if (d.mobFocus.GetSkill() == null) return;
        MobTemplate sk = d.mobFocus.GetSkill();
        font.drawString(a, sk.name, nameX, c + 0x20, 2);
        return;
    }
}

// RVA: 0x3C6C70 Offset: 0x3C5870 VA: 0x103C6C70
public void paint_CT(mGraphics a, int b, int c, int d) {
    if (GameCanvas.w - 0x55 < b) {
        b = GameCanvas.w - 0x55;
    }
    if (b < mGraphics.getImageWidth(dl_ifv) + 0x5f) {
        b = mGraphics.getImageWidth(dl_ifv) + 0x5f;
    }
    mGraphics.GetImageHeight(dl_ifu);
    int w2 = da_ifs.frameWidth;
    int left_arg = b - 0x52;
    int w1 = da_ifr.frameWidth;
    if (w1 <= 0) {
        return;
    }
    int right_arg = w2 / 2 + b;
    int inner = (-w1 - w2 / 2) + 0x55;
    int segs = inner / w1 + 1;
    if (inner % w1 < 1) {
        segs = inner / w1;
    }
    for (int k = 0; k < segs; k++) {
        int x1;
        if (k < segs - 1) {
            x1 = w1 * k + w1;
            a.DrawImageClipMirror(dl_hwr, 0, 0xf, mGraphics.getImageWidth(dl_hwr), 0xf, 2, x1 + left_arg, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
        } else {
            x1 = inner;
            a.DrawImageClipMirror(dl_hwr, 0, 0xf, mGraphics.getImageWidth(dl_hwr), 0xf, 2, x1 + left_arg, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
        }
        int x2;
        if (k < segs - 1) {
            x2 = w1 * k;
            a.DrawImageClipMirror(dl_hwr, 0, 0xf, mGraphics.getImageWidth(dl_hwr), 0xf, 2, x2 + right_arg, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
        } else {
            x2 = inner - w1;
            a.DrawImageClipMirror(dl_hwr, 0, 0xf, mGraphics.getImageWidth(dl_hwr), 0xf, 2, x2 + right_arg, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
        }
    }
    da_ifr.Paint(0, left_arg, c + 3, 2, 0, a);
    da_ifr.Paint(0, right_arg + inner, c + 3, 0, 0, a);
    int pct = ((ctScoreA * 100) / (ctMaxScore / 2)) * 0x42 / 100;
    if (0 < pct) {
        if (pct < 6) {
            pct = 6;
        }
        a.setClip(left_arg, c + 3, pct, 0xf);
    }
    if (0 < ctScoreA) {
        for (int k = 0; k < 0xb; k++) {
            int sx;
            int xx;
            if (k == 0) {
                sx = 0x3c;
                xx = left_arg;
                a.DrawImageClipMirror(dl_hwr, 0, sx, mGraphics.getImageWidth(dl_hwr), 0xf, 2, xx, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
            } else {
                sx = 0x4b;
                xx = left_arg + k * 6;
                a.DrawImageClipMirror(dl_hwr, 0, sx, mGraphics.getImageWidth(dl_hwr), 0xf, 2, xx, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
            }
        }
    }
    GameCanvas.PaintShadow(a);
    int pct2 = ((ctScoreB * 100) / (ctMaxScore / 2)) * 0x42 / 100;
    if (0 < pct2) {
        if (pct2 < 6) {
            pct2 = 6;
        }
        a.setClip((right_arg - pct2) + 0x42, c + 3, pct2, 0xf);
    }
    if (0 < ctScoreB) {
        for (int k = 0; k < 0xb; k++) {
            int sx;
            int off;
            if (k == 0) {
                sx = 0x1e;
                off = inner;
                a.DrawImageClipMirror(dl_hwr, 0, sx, mGraphics.getImageWidth(dl_hwr), 0xf, 0, right_arg + off, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
            } else {
                sx = 0x2d;
                off = inner + k * -6;
                a.DrawImageClipMirror(dl_hwr, 0, sx, mGraphics.getImageWidth(dl_hwr), 0xf, 0, right_arg + off, c + 3, mGraphics.TOP | mGraphics.LEFT, true);
            }
        }
    }
    GameCanvas.PaintShadow(a);
    da_ifs.Paint(0, (b - w2 / 2) + 1, c, 0, 0, a);
    string timeStr = NinjaUtil.FormatInt((int)((nCT_timeBallte - mSystem.CurrentTimeMillis()) / 1000)) + string.Empty;
    mFont fontS = mFont.tahoma_7b_yellow;
    fontS.drawString(a, timeStr, b + 1, c + 5, 2);
    mFont fontT = mFont.tahoma_7_grey;
    string tang = "Tầng " + isNewMember.ToString();
    fontT.drawString(a, tang, b, da_ifr.frameHeight + c, mFont.CENTER);
    mFont fontN = mFont.tahoma_7b_red;
    string sZ = ctScoreA.ToString() + string.Empty;
    int tw = fontN.GetTextWidth(sZ);
    mFont fontN2 = mFont.tahoma_7b_blue;
    string sZ2 = ctScoreA.ToString() + string.Empty;
    fontN2.drawString(a, sZ2, (b - w2 / 2) - tw, da_ifr.frameHeight + c + 3, 0);
    int yS = da_ifs.frameHeight;
    SmallImage.PaintPart(a, 0x915, ((b - w2 / 2) - tw) - 0xf, yS + c + 3, 2, mGraphics.TOP | mGraphics.LEFT);
    mFont fontY = mFont.tahoma_7b_red;
    string sY = ctScoreB.ToString() + string.Empty;
    int tw2 = fontY.GetTextWidth(sY);
    mFont fontY2 = mFont.tahoma_7b_red;
    string sY2 = ctScoreB.ToString() + string.Empty;
    fontY2.drawString(a, sY2, w2 / 2 + b, da_ifr.frameHeight + c + 3, 0);
    SmallImage.PaintPart(a, 0x913, w2 / 2 + tw2 + b + 3, da_ifs.frameHeight + c + 3, 0, mGraphics.TOP | mGraphics.LEFT);
    int gw = GameCanvas.w;
    mFont fontW = mFont.tahoma_7b_dark;
    string s01 = "#01 AAAAAAAAAA";
    int tw3 = fontW.GetTextWidth(s01);
    paintRankTable(a, gw - tw3, 0x28);
    GameCanvas.PaintShadow(a);
    return;
}

// RVA: 0x3BA7E0 Offset: 0x3B93E0 VA: 0x103BA7E0
public void paintHpMpBarNew(mGraphics a, bool b, Char c) {
    if (c == null) {
        return;
    }
    int bar4;
    int bar3;
    int bar2;
    if (c.cID == Char.GetChar().cID) {
        bar4 = c.cMaxMP > 0 ? (int)((long)mpBarWidthNew * displayMp / c.cMaxMP) : 0;
        bar3 = c.cMaxMP > 0 ? (int)((long)mpBarWidthNew * c.cMP / c.cMaxMP) : 0;
        bar2 = c.cMaxHP > 0 ? (int)(hpBarWidthNew * displayHp / c.cMaxHP) : 0;
    } else {
        bar3 = (mpBarWidthNew * c.hpBarBase) / 100;
        bar2 = c.cMaxHP > 0 ? (int)(hpBarWidthNew * c.displayHp / c.cMaxHP) : 0;
        bar4 = (mpBarWidthNew * c.hpBarBase) / 100;
    }
    int bar1 = c.cMaxHP > 0 ? (int)(hpBarWidthNew * c.cHP / c.cMaxHP) : 0;
    if (0 < Char.GetChar().mountRemainTick) {
        short s1 = Char.GetChar().mountPartId;
        int w310 = mountBarWidth;
        short s2 = Char.GetChar().mountPartFrame;
        a.DrawImageCentered(dl_igo, 0x3a, 0x1d, 0);
        if (s2 > 0) {
            a.setClip(0x53, 0x1f, (s1 * w310) / s2, 10);
        }
        a.DrawImageSimple(dl_hwd, 0x53, 0x1f, 0);
        a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        mFont font = mFont.tahoma_7_white;
        string[] parts_arg = new string[5];
        parts_arg[0] = Char.GetChar().strMount;
        parts_arg[1] = ":";
        parts_arg[2] = Char.GetChar().mountPartId.ToString();
        parts_arg[3] = "/";
        parts_arg[4] = Char.GetChar().mountPartFrame.ToString();
        string text = string.Concat(parts_arg);
        font.drawString(a, text, 0x73, 0x1d, 2);
    }
    if (c.cID != Char.GetChar().cID) {
        int w = mGraphics.getImageWidth(dl_igo);
        a.setClip(w - 0x5f, 0, 0x5f, 100);
    }
    a.DrawImageCentered(dl_igo, 0, 0, 0);
    if (c.planet == 0) {
        a.DrawImageSimple(dl_igt, 3, 4, 0);
    } else if (c.planet == 1) {
        a.DrawImageSimple(dl_igu, 3, 4, 0);
    } else if (c.planet == 2) {
        a.DrawImageSimple(dl_igv, 3, 4, 0);
    }
    int clipX1 = b ? 0x2b : ((int)hpBarWidthNew - bar2) + 0x2b;
    a.setClip(clipX1, 3, bar2, 0xc);
    a.DrawImageSimple(dl_igr, 0x2b, 3, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    int clipX2 = b ? 0x2b : ((int)hpBarWidthNew - bar1) + 0x2b;
    a.setClip(clipX2, 3, bar1, 0xc);
    a.DrawImageSimple(dl_igp, 0x2b, 3, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    int clipX3 = b ? 0x2b : (mpBarWidthNew - bar4) + 0x2b;
    a.setClip(clipX3, 0x12, bar4, 8);
    a.DrawImageSimple(dl_igs, 0x2b, 0x12, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    int clipX4;
    if (b) {
        clipX4 = 0x2b;
        bar3 = bar4;
    } else {
        clipX4 = (mpBarWidthNew - bar3) + 0x2b;
    }
    a.setClip(clipX4, 0x12, bar3, 8);
    a.DrawImageSimple(dl_igq, 0x2b, 0x12, 0);
    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    if (Char.GetChar().cMP == 0) {
        if (5 < GameCanvas.gameTick % 10) {
            a.setClip(0x2b, 0x12, 2, 8);
            a.DrawImageSimple(dl_igs, 0x2b, 0x12, 0);
            a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        }
    }
    switch (mGraphics.zoomLevel) {
    case 1:
    case 4:
        mFont.tahoma_7_yellow.drawString(a, NinjaUtil.getDate2(c.cHP), 0x32, 3, 0);
        mFont.tahoma_7_yellow.drawString(a, NinjaUtil.getDate2(c.cMP), 0x32, 0x10, 0);
        break;
    case 2:
        mFont.tahoma_7_yellow.drawString(a, NinjaUtil.getDate2(c.cHP), 0x32, 3, 0);
        mFont.tahoma_7_yellow.drawString(a, NinjaUtil.getDate2(c.cMP), 0x32, 0x11, 0);
        break;
    case 3:
        mFont.tahoma_7_yellow.drawString(a, NinjaUtil.getDate2(c.cHP), 0x32, 3, 0);
        mFont.tahoma_7_yellow.drawString(a, NinjaUtil.getDate2(c.cMP), 0x32, 0x11, 0);
        break;
    }
    Char mc = Char.GetChar();
    if (mc.npcFocus == null) {
        return;
    }
    Npc npc = Char.GetChar().npcFocus;
    int gw = GameCanvas.w;
    int pw = dl_igw.getHeight();
    paintFocusInfo(a, npc, gw / 2 - pw / 2, 0x3e);
    return;
}

// RVA: 0x3BF950 Offset: 0x3BE550 VA: 0x103BF950
public void clearChatVip() {
    if (chatVipEnabled == false) {
        return;
    }
    if (GameCanvas.currentDialog != null) {
        return;
    }
    bool changed = false;
    if (GameCanvas.boolArray_hfq[SequenceConstants.id8]) {
        chatVipIndex = chatVipIndex + 1;
        if (ll_hug.Size() <= chatVipIndex) {
            chatVipIndex = 0;
        }
        changed = true;
    } else if (GameCanvas.boolArray_hfq[SequenceConstants.id2]) {
        chatVipIndex = chatVipIndex - 1;
        if (chatVipIndex < 0) {
            chatVipIndex = ll_hug.Size() - 1;
        }
        changed = true;
    }
    if (changed) {
        mo_hqs.moveTo(chatVipIndex * mo_hqs.ITEM_SIZE);
        GameCanvas.updateBG();
        GameCanvas.clearKeyPressed();
    }
    if (GameCanvas.isTouch) {
        ScrollResult range = mo_hqs.GetRange();
        if (range.isDowning || range.isFinish) {
            chatVipIndex = range.selected;
        } else {
            if (changed == false) {
                return;
            }
        }
    } else {
        if (changed == false) {
            return;
        }
    }
    if (chatVipIndex < 0) {
        return;
    }
    if (ll_hug.Size() <= chatVipIndex) {
        return;
    }
    string sel = (string)ll_hug.Get(chatVipIndex);
    alertURL = null;
    keyInput = null;
    center = null;
    ChatTextField cb = ChatTextField.Instance();
    cb.center = null;
    int i1 = sel.IndexOf("http://");
    if (i1 < 0) {
        int i2 = sel.IndexOf("@");
        if (i2 < 0) {
            return;
        }
        string sub = sel.Substring(2);
        string trimmed = sub.Trim();
        int i5 = trimmed.IndexOf("@");
        string part = trimmed.Substring(i5);
        int i9 = part.IndexOf(" ");
        if (i9 < 1) {
            i9 = part.Length;
        }
        alertURL = trimmed.Substring(i5 + 1, i9 + i5);
        {
        if (alertURL.Equals(string.Empty)) {
            alertURL = null;
            center = null;
            return;
        }
        Char ch = Char.GetChar();
        if (alertURL.Equals(ch.currStrLevel)) {
            alertURL = null;
            center = null;
            return;
        }
        Command cmd = new Command(mResources.SELECT, 0x2ee9, alertURL);
        center = cmd;
        if (GameCanvas.isTouch) {
            return;
        }
        ChatTextField cb2 = ChatTextField.Instance();
        Command cmd2 = new Command(mResources.SELECT, null, 0x2ee9, alertURL);
        cb2.center = cmd2;
        return;
        }
    } else {
        mSystem.println("currentLine: " + sel);
        keyInput = sel.Substring(i1);
        Command cmd = new Command(mResources.open_link, 12000);
        center = cmd;
        if (GameCanvas.isTouch) {
            return;
        }
        ChatTextField cb2 = ChatTextField.Instance();
        Command cmd2 = new Command(mResources.open_link, null, 12000, null);
        cb2.center = cmd2;
        return;
    }
}

// RVA: 0x3B75D0 Offset: 0x3B61D0 VA: 0x103B75D0
public void paintChatVip(mGraphics a) {
    Char ch = Char.GetChar();
    int cx = ch.cx;
    Char ch2 = Char.GetChar();
    MobCapcha.paint(a, cx, ch2.cy);
    int clipH = a.getClipY();
    int transX = a.GetTranslateX();
    a.Translate(-clipH, -transX);
    Menu menu = GameCanvas.menu;
    if (menu.showMenu == false) {
        if (GameCanvas.panel.isShow == false) {
            if (ChatPopup.currChatPopup == null) {
                if (GameCanvas.isTouch) {
                    uint i = 0;
                    string text = strTam;
                    while (true) {
                        if (text.Length <= (int)i) {
                            return;
                        }
                        int count = strTam.Length;
                        int x = (GameCanvas.w - charCellSize * count) / 2 + charCellSize * (int)i + charCellSize / 2;
                        int[] arr = intArray_hzx;
                        mFont font;
                        if (arr[i] == -1) {
                            a.DrawImageCentered(dl_hzv, x, GameCanvas.h - 0x19, 3);
                            font = mFont.tahoma_7b_dark;
                            char c = strTam[(int)i];
                            string s = c.ToString() + string.Empty;
                            font.drawString(a, s, x, GameCanvas.h - 0x1e, 2);
                        } else {
                            a.DrawImageCentered(dl_hzw, x, GameCanvas.h - 0x19, 3);
                            font = mFont.tahoma_7b_green2;
                            char c = strTam[(int)i];
                            string s = c.ToString() + string.Empty;
                            font.drawString(a, s, x, GameCanvas.h - 0x1e, 2);
                        }
                        i = i + 1;
                        text = strTam;
                    }
                }
            }
        }
    }
    return;
}

// RVA: 0x3C1980 Offset: 0x3C0580 VA: 0x103C1980
public void HandleMessage(Message a) {
    try {
    try {
    TopNotifyBanner.Stop();
    bool flag = false;
    if (TileMap.mapID >= 0x55) {
        flag = TileMap.mapID < 0x5c;
    }
    if (a != null && a.dis != null) {
        int count = a.dis.ReadByteAlt();
        intArray_htf = new int[count];
        intArray_htg = new int[intArray_htf.Length];
        intArray_hth = new int[intArray_htf.Length];
        intArray_hti = new int[intArray_htf.Length];
        intArray_htj = new int[intArray_htf.Length];
        stringArray_htl = new string[intArray_htf.Length];
        intArray_htk = new int[intArray_htf.Length];
        stringArray_htm = new string[intArray_htf.Length];
        uint u = 0;
        while (intArray_htf != null) {
            if (intArray_htf.Length <= (int)u) {
                if (AutoSkhModule.instance != null && AutoSkhModule.instance.isActive) {
                    AutoSkhModule.instance.OnZoneListReceived();
                }
                Char ch = Char.GetChar();
                if (ch == null) break;
                if (ch.mobFocus != null) {
                    if (Char.GetChar().mobFocus.status != 0) {
                        if (Char.GetChar().mobFocus.status != 1) {
                            return;
                        }
                    }
                }
                if (AutoTrainModule.instance != null) {
                    if (AutoTrainModule.instance.zoneChangeRequested == false) {
                        return;
                    }
                    if (AutoTrainModule.instance.boolSetting_juh != null) {
                        if (AutoTrainModule.instance.boolSetting_juh.value == false) {
                            return;
                        }
                        if (isCharging()) {
                            return;
                        }
                        if (AutoTrainModule.instance != null) {
                            AutoTrainModule.instance.zoneChangeRequested = false;
                            if (intArray_htf == null || intArray_hth == null) {
                                return;
                            }
                            System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();
                            uint u2 = 0;
                            while (true) {
                                if (intArray_htf.Length <= (int)u2 || intArray_hth.Length <= (int)u2) {
                                    if (list.Count == 0) {
                                        Service.GetInstance().requestItemInfo(-1, -1);
                                        return;
                                    }
                                    Service svc2 = Service.GetInstance();
                                    if (Res.r != null && Res.r.r != null) {
                                        int idx = Res.r.r.Next(list.Count);
                                        int val = list[idx];
                                        if (svc2 != null) {
                                            svc2.requestItemInfo(val, -1);
                                            return;
                                        }
                                    }
                                    return;
                                }
                                if (intArray_hth[u2] == 0) {
                                    list.Add(intArray_htf[u2]);
                                }
                                u2 = u2 + 1;
                            }
                        }
                    }
                }
                break;
            }
            intArray_htf[u] = a.dis.ReadByteAlt();
            intArray_htg[u] = a.dis.ReadByteAlt();
            intArray_hth[u] = a.dis.ReadByteAlt();
            intArray_hti[u] = a.dis.ReadByteAlt();
            byte flagByte = a.dis.ReadByteAlt();
            if (flagByte == 1) {
                stringArray_htl[u] = a.dis.ReadStringAlt();
                intArray_htj[u] = a.dis.ReadInt();
                stringArray_htm[u] = a.dis.ReadStringAlt();
                intArray_htk[u] = a.dis.ReadInt();
            }
            if (intArray_htf[u] != -1) {
                if (flag) {
                    intArray_hti[u] = 0x23;
                }
                if (GameCanvas.panel.isShow) {
                    if (GameCanvas.panel.type == 3) {
                        bool match = true;
                        if (MainGameScreen.activeZoneIndex != intArray_htf[u]) {
                            if (MainGameScreen.targetZoneIndex != intArray_htf[u]) {
                                match = false;
                            }
                        }
                        if (match) {
                            if (intArray_hth[u] < intArray_hti[u]) {
                                Service.GetInstance().requestItemInfo(intArray_htf[u], -1);
                            }
                        }
                    }
                }
            }
            u = u + 1;
        }
    }
    } catch (Exception ex) {
        mSystem.println("Loi ham OPEN UIZONE " + ex.ToString());
    }
    } finally {
        if (MainGameScreen.autoChangeMapPending) {
            MainGameScreen.activeZoneIndex = -1;
            MainGameScreen.targetZoneIndex = -1;
            GameCanvas.panel.updateKeyClans();
            GameCanvas.panel.show();
        }
    }
}

// RVA: 0x3A6260 Offset: 0x3A4E60 VA: 0x103A6260
public void updateChatVip() {
  initCreateCommand();
  SmallImage.initInstance();
  return;
}

// RVA: 0x3C2840 Offset: 0x3C1440 VA: 0x103C2840
public void SetPet(Char a, sbyte b) {
    if (ll_hqf.Size() != 0) {
        int i = 0;
        while (true) {
            if (ll_hqf.Size() <= i) {
                Service.GetInstance().sendFlag(2, b);
                return;
            }
            PKFlag elem = (PKFlag)ll_hqf.Get(i);
            if (elem != null) {
                if (elem.cflag == b) {
                    if (elem.IDimageFlag == -1) {
                        Service.GetInstance().sendFlag(2, b);
                        return;
                    }
                    if (a != null) {
                        a.flagImgId = elem.IDimageFlag;
                    }
                    return;
                }
            }
            i = i + 1;
        }
    }
    Service.GetInstance().sendFlag(2, b);
    return;
}

// RVA: 0x3B1540 Offset: 0x3B0140 VA: 0x103B1540
public void SetFocus(IEntity a) {
    Char ch = Char.GetChar();
    bool eq = a.Equals(ch.npcFocus);
    if ((eq == false && ku_hwj != null) || isFocusSeparated(a)) {
        return;
    }
    SetTarget(a, false);
    Char.GetChar().stopMoving();
    Char ch3 = Char.GetChar();
    ch3.eProtect = null;
    Char ch4 = Char.GetChar();
    Char ch5 = Char.GetChar();
    ch5.velY = 0;
    ch4.velX = 0;
    a.Update();
    autoFireState = 10;
    updateFireButton(false, true);
    clickWorldX = a.getX();
    clickWorldY = a.GetY();
    hasPendingClick = true;
    targetGroundFound = false;
    clickFocusSet = true;
    moveTolerance = 0x14;
    moveDestY = 0x1e;
    return;
}

// RVA: 0x3B6AB0 Offset: 0x3B56B0 VA: 0x103B6AB0
public void moveCharByTouch(int a) {
    bool flush;
    if (Char.GetChar().cx == Char.GetChar().anchorX) {
        flush = Char.GetChar().cy != Char.GetChar().anchorY;
    } else {
        flush = true;
    }
    if (flush) {
        Service.GetInstance().petInfo();
    }
    Char.GetChar().velY = -10;
    Char.GetChar().velX = a;
    Char.GetChar().status = 3;
    Char.GetChar().moveStep = 0;
    return;
}

// RVA: 0x27CA90 Offset: 0x27B690 VA: 0x1027CA90
public bool isScreenActive() {
  return true;
}

// RVA: 0x3B8920 Offset: 0x3B7520 VA: 0x103B8920
public static Mob GetEntityById(int a) {
    int i = 0;
    while (true) {
        if (ll_hqd.Size() <= i) {
            return null;
        }
        Mob mob = (Mob)ll_hqd.Get(i);
        if (mob != null && mob.mobId == a) {
            return mob;
        }
        i = i + 1;
    }
}

// RVA: 0x3AA550 Offset: 0x3A9150 VA: 0x103AA550
public void CheckDataVersion() {
    try {
    Res.outz(string.Concat("<readOk><vsData<", GameScr.vsData.ToString(), "==", GameScr.vcData.ToString()));
    Res.outz(string.Concat("<readOk><vsMap<", GameScr.vsMap.ToString(), "==", GameScr.vcMap.ToString()));
    Res.outz(string.Concat("<readOk><vsSkill<", GameScr.vsSkill.ToString(), "==", GameScr.vcSkill.ToString()));
    Res.outz(string.Concat("<readOk><vsItem<", GameScr.vsItem.ToString(), "==", GameScr.vcItem.ToString()));
    if (GameScr.vsData == GameScr.vcData) {
      if (GameScr.vsMap == GameScr.vcMap) {
        if (GameScr.vsSkill == GameScr.vcSkill) {
          if (GameScr.vsItem == GameScr.vcItem) {
            Res.outz(string.Concat(new string[] { GameScr.vsData.ToString(), ",", GameScr.vsMap.ToString(), ",", GameScr.vsSkill.ToString(), ",", GameScr.vsItem.ToString() }));
            GameScr.getNpcTask().readDart();
            GameScr.getNpcTask().updateKeyTouchCapcha();
            GameScr.getNpcTask().checkCharFocus();
            GameScr.getNpcTask().LoadSkillFx();
            Service.GetInstance().finishLoadMap();
            return;
          }
        }
      }
    }
    return;
    } catch (Exception ex) {
        Res.outz("Loi ham readOk: " + ex.ToString());
    }
}

// RVA: 0x3C6990 Offset: 0x3C5590 VA: 0x103C6990
public static void SpawnEffectFull(int a, int b, int c, int d, int e, int f, int g, short h, SpriteEffect[] i) {
    Effect_End var1;
  var1 = null; // ALLOC
  var1 = new Effect_End(a, b, c, d, e, f, (short)(g), (short)(h), i);
  GameScr.AddEffect(var1);
  return;
}

// RVA: 0x3C1160 Offset: 0x3BFD60 VA: 0x103C1160
public static void layoutCenteredDialog(int a, int b) {
    if (GameCanvas.w == 0x80 || GameCanvas.h <= 0xd0) {
        a = 0x7e;
        b = 0xa0;
    }
    dialogOffset = 0;
    dialogWidth = a;
    dialogHeight = b;
    dialogX = halfScreenWidth - a / 2;
    dialogY = halfScreenHeight - b / 2;
    if (GameCanvas.isTouch) {
        if (featureFlag39 == false && featureFlag03 == false && featureFlag41 == false && featureFlag37 == false && featureFlag04 == false && featureFlag05 == false && featureFlag06 == false && featureFlag02 == false && autoCrackBallOn == false) {
            if (GameCanvas.h < 0xf1) {
                dialogY = dialogY - 10;
            }
            if (GameCanvas.isTouch) {
                if (GameCanvas.isTouchControlSmallScreen == false) {
                    GameScr cs = GameCanvas.currentScreen as GameScr;
                    if (cs != null) {
                        dialogWidth = 0x136;
                        dialogX = screenWidth / 2 - dialogWidth / 2;
                        if (featureFlag10) {
                            if (0 < activePartId) {
                                dialogWidth = a;
                                dialogX = halfScreenWidth - a / 2;
                            }
                        }
                    }
                }
            }
        }
    }
    if (dialogY < -10) {
        dialogY = -10;
    }
    if (0xd0 < GameCanvas.h) {
        if (dialogY < 0) {
            dialogY = 0;
        }
    }
    if (GameCanvas.h == 0xd0) {
        if (dialogY < 10) {
            dialogY = 10;
        }
    }
    return;
}

// RVA: 0x3AAB70 Offset: 0x3A9770 VA: 0x103AAB70
public static void checkRemoveImage() {
  GameScr.instance = null;
  return;
}

// RVA: 0x3A6E70 Offset: 0x3A5A70 VA: 0x103A6E70
public void paint_xp_bar(SkillTemplate a) {
    mSystem.println("DO SET KEY SKILL");
    Char ch = Char.GetChar();
    Skill skill = ch.GetSkillByTemplate(a);
    string[] labels = mResources.stringArray_lcw;
    MyVector vec = new MyVector();
    int i = 0;
    do {
        object[] pair = new object[2];
        pair[0] = skill;
        pair[1] = i.ToString() + string.Empty;
        Command cmd = new Command(labels[i], 0x2b71, pair);
        vec.Add(cmd);
        i = i + 1;
    } while ((int)i < 10);
    Menu menu = GameCanvas.menu;
    menu.OpenMenu(vec, 0);
    return;
}

// RVA: 0x3BF3F0 Offset: 0x3BDFF0 VA: 0x103BF3F0
public static void paintSplashImages(mGraphics a) {
    uint u = 0;
    do {
        if (intArray_ibx[u] != -1) {
            if (intArray_ibz[u] == 1) {
                Image img = imgSplash[intArray_iby[u]];
                a.DrawImageSimple(img, intArray_ibv[u], intArray_ibw[u], 3);
            } else {
                Image img = imgSplash[intArray_iby[u]];
                int w = mGraphics.getImageWidth(img);
                int h = mGraphics.GetImageHeight(img);
                a.DrawImageClipFlipped(img, 0, 0, w, h, 2, intArray_ibv[u], intArray_ibw[u], 3);
            }
        }
        u = u + 1;
    } while ((int)u <= 1);
    return;
}

// RVA: 0x3A4EE0 Offset: 0x3A3AE0 VA: 0x103A4EE0 Slot: 11
public void stopAutoCrackBall() {
    ChatTextField num1;
  if (GameScr.autoCrackBallOn != false) {
    GameScr.autoCrackBallOn = 0 != 0;
    num1 = ChatTextField.Instance();
    num1.center = null;
  }
  return;
}

// RVA: 0x3B13D0 Offset: 0x3AFFD0 VA: 0x103B13D0
public bool isFocusSeparated(IEntity a) {
    if (a == null) {
        return false;
    }
    int y = a.GetY();
    Char ch = Char.GetChar();
    int cy = ch.cy;
    if (cy <= y) {
        return false;
    }
    Char chL = null;
    do {
        if (cy <= y) {
            return false;
        }
        cy = cy - 5;
        chL = Char.GetChar();
    } while (TileMap.hasTileFlag(chL.cx, cy, 0x2000) == false);
    autoFireState = 0;
    Char.GetChar().stopMoving();
    Char ch3 = Char.GetChar();
    ch3.eProtect = null;
    return true;
}

// RVA: 0x3C16F0 Offset: 0x3C02F0 VA: 0x103C16F0
public static int CountEntities() {
    Char ch = Char.GetChar();
    if (ch != null) {
        if (ch.taskMaint == null) {
            return -1;
        }
        int[] arr = intArray_htx;
        Char ch2 = Char.GetChar();
        if (ch2 != null && ch2.taskMaint != null && arr != null) {
            uint idx = (uint)ch2.taskMaint.type;
            if (idx < (uint)arr.Length) {
                return arr[idx];
            }
            return -1;
        }
    }
    return -1;
}

// RVA: 0x3C6B60 Offset: 0x3C5760 VA: 0x103C6B60
public static void AddEffect(Effect_End a) {
  if (a == null) {
    return;
  }
  if (a.effId == 0) {
    EffectManager.Add(a);
    return;
  }
  if (a.effId != 1) {
    if (a.effId != 2) {
      EffectManager.RemoveTop(a);
      return;
    }
    EffectManager.addMidEffects(a);
    return;
  }
  EffectManager.addHiEffect(a);
  return;
}

// RVA: 0x3B7510 Offset: 0x3B6110 VA: 0x103B7510
public void paint_ios_bg(mGraphics a) {
    Image var1;
  if (GameCanvas.lowGraphic == false) {
    var1 = GameScr.dl_hyj;
    if (a == null || var1 == null) {
      return;
    }
    a.DrawImagePart(var1, 0, 0, GameCanvas.w, GameCanvas.h);
  }
  return;
}

// RVA: 0x3C0D30 Offset: 0x3BF930 VA: 0x103C0D30
public bool isMainFeaturesOn() {
    return featureFlag07 || featureFlag10 || featureFlag11 || featureFlag12 || featureFlag13 || featureFlag14 || featureFlag15 || featureFlag16 || featureFlag17 || featureFlag18 || featureFlag19 || featureFlag20 || featureFlag21 || featureFlag22 || featureFlag23 || featureFlag24 || featureFlag25 || featureFlag26 || featureFlag27 || featureFlag28 || featureFlag29 || featureFlag30 || featureFlag31 || featureFlag32 || featureFlag34 || featureFlag35 || featureFlag36 || featureFlag38;
}

// RVA: 0x3C63D0 Offset: 0x3C4FD0 VA: 0x103C63D0
public static void SpawnEffectEx(mGraphics a, int b, int c, int d, int e, int f, int g, int h, int i) {
    if (dl_ifu != null) {
        int h2 = mGraphics.GetImageHeight(dl_ifu) / 2;
        if (0 < b) {
            int idx = 0;
            do {
                int w = mGraphics.getImageWidth(dl_ifu);
                int yOff = 0;
                if (idx < d) {
                    yOff = h2;
                }
                a.DrawImageClipFlipped(dl_ifu, 0, yOff, w, h2, 0, e - (h2 + 1) * idx, i, mGraphics.HCENTER | mGraphics.VCENTER);
                idx = idx + 1;
            } while (idx < b);
            idx = 0;
            do {
                int w = mGraphics.getImageWidth(dl_ifu);
                int yOff = 0;
                if (idx < g) {
                    yOff = h2;
                }
                a.DrawImageClipFlipped(dl_ifu, 0, yOff, w, h2, 0, (h2 + 1) * idx + h, i, mGraphics.HCENTER | mGraphics.VCENTER);
                idx = idx + 1;
            } while (idx < b);
        }
    }
}

// RVA: 0x3ABBF0 Offset: 0x3AA7F0 VA: 0x103ABBF0
public static void layoutSkillBar() {
    
    intArray_iaw = new int[keySkill.Length];
    intArray_iax = new int[keySkill.Length];
    bool filled = false;
    if (GameCanvas.isTouchControlSmallScreen) {
        if (smallPadLayout) {
            uint u = 0;
            skillBarX = 0x17;
            skillBarY = 0x34;
            skillIconStep = 5;
            while (true) {
                if (intArray_iaw.Length <= (int)u) {
                    filled = true;
                    break;
                }
                intArray_iaw[u] = (skillIconStep + 0x19) * (int)u;
                intArray_iax[u] = skillBarY;
                u = u + 1;
            }
            if (filled == false) {
                return;
            }
            skillBtnX = (skillIconStep + 0x19) * keySkill.Length;
            skillBtnY = skillBarY;
        }
    }
    if (filled == false) {
        wSkill = 0x1a;
        if (GameCanvas.w < 0x141) {
            skillBarY = (screenHeight - wSkill) - 6;
            skillBarX = (halfScreenWidth - (wSkill * keySkill.Length)) / 2 - 0x19;
        } else {
            wSkill = 0x1e;
            skillBarX = 10;
            skillBarY = (GameCanvas.h - wSkill) + 7;
        }
        uint u2 = 0;
        while (true) {
            if (intArray_iaw.Length <= (int)u2) {
                break;
            }
            intArray_iaw[u2] = wSkill * (int)u2;
            intArray_iax[u2] = skillBarY;
            u2 = u2 + 1;
        }
        skillBtnX = wSkill * keySkill.Length;
        skillBtnY = skillBarY;
    }
    if (GameCanvas.isTouch) {
        skillBarX = 0xc;
        skillBarY = GameCanvas.h - 0x20;
        if (de_hwn.isSmallGamePad && platformType == 1) {
            skillBtnX = wSkill * keySkill.Length;
            skillBtnY = padBtnRightY + 0x19;
        } else {
            skillBtnX = GameCanvas.w - 0x2d;
            skillBtnY = GameCanvas.h - 0x2d;
        }
        UpdateMap();
        uint u3 = 0;
        while (true) {
            if (intArray_iaw.Length <= (int)u3) {
                break;
            }
            intArray_iaw[u3] = wSkill * (int)u3;
            intArray_iax[u3] = skillBarY;
            u3 = u3 + 1;
        }
    }
    uint count = (uint)keySkill.Length;
    uint last = count;
    uint r = count;
    while (true) {
        r = r - 1;
        if ((int)r <= 4) {
            break;
        }
        if (keySkill[r] != null) {
            break;
        }
        last = last - 1;
    }
    skillVisibleCount = (int)last;
    if (platformType == 1) {
        skillBarX = halfScreenWidth - (skillVisibleCount * wSkill) / 2;
    }
    AutoController.instance.PeekFirstEntry();
    return;
}

// RVA: 0x3B32A0 Offset: 0x3B1EA0 VA: 0x103B32A0
public void updateFireButton(bool a, bool b) {
    fireUpdateTick = fireUpdateTick + 1;
    Waypoint h1 = Char.GetChar().getOfflineWaypoint();
    Waypoint h2 = Char.GetChar().getEnterWaypoint();
    if (b == false) {
        if (h1 != null) {
            if (Char.GetChar().mobFocus == null) {
                PopUp box1 = h1.popup;
                if (box1 != null && box1.command != null) {
                    box1.command.setType();
                }
                return;
            }
            if (Char.GetChar().mobFocus != null && Char.GetChar().mobFocus.templateId == 0) {
                PopUp box1 = h1.popup;
                if (box1 != null && box1.command != null) {
                    box1.command.setType();
                }
                return;
            }
        }
        if (h2 != null) {
            if (Char.GetChar().mobFocus == null) {
                PopUp box2 = h2.popup;
                if (box2 != null && box2.command != null) {
                    box2.command.setType();
                }
                return;
            }
            if (Char.GetChar().mobFocus != null && Char.GetChar().mobFocus.templateId == 0) {
                PopUp box2 = h2.popup;
                if (box2 != null && box2.command != null) {
                    box2.command.setType();
                }
                return;
            }
        }
    }
    if (TileMap.mapID == 0x33) {
        if (Char.GetChar().npcFocus != null) {
            return;
        }
    }
    if (Char.GetChar().status == 0xe) {
        return;
    }
    Char chA = Char.GetChar();
    Char chB = Char.GetChar();
    chB.velY = 0;
    chA.velX = 0;
    bool toTail = false;
    if (Char.GetChar().isAttacPlayerStatus()) {
        if (Char.GetChar().IsNpc()) {
            if (canUseSelectedSkill()) {
                Char.GetChar().gameScrFlag = a;
                Char.GetChar().updateChargeSkill();
            }
            toTail = true;
        }
    }
    if (toTail == false) {
        if (tryAttackFocus()) {
            bool npcDone = false;
            if (Char.GetChar().isPunchKickSkill()) {
                if (Char.GetChar().IsNpc()) {
                    if (canUseSelectedSkill() == false) {
                        Char.GetChar().resetPartTemp();
                    } else {
                        Char.GetChar().gameScrFlag = a;
                        Char.GetChar().show();
                    }
                    npcDone = true;
                }
            }
            if (npcDone == false) {
                bool ev = TileMap.hasTileFlag(Char.GetChar().cx, Char.GetChar().cy, 2);
                Char.GetChar().SetAutoSkill(sks[(uint)Char.GetChar().myskill.skillId], ev ? 0 : 1);
                if (ev) {
                    Char.GetChar().actionDelay = 0x14;
                }
                Char.GetChar().gameScrFlag = a;
            }
        }
    }
    if (Char.GetChar().CanUseSkill() == false) {
        return;
    }
    autoFireState = 0;
    return;
}

// RVA: 0x3AACF0 Offset: 0x3A98F0 VA: 0x103AACF0
public static void initScreenLayout(bool a, int b, int c) {
    screenWidth = GameCanvas.w;
    chatTopPad = 0x27;
    screenHeight = GameCanvas.h;
    screenWidthCopy = screenWidth;
    layoutOriginX = 0;
    chatViewHeight = (GameCanvas.h - DrawUtil.bottomMargin) - chatTopPad;
    layoutOriginY = 0;
    chatRowHeight = GameCanvas.h / 6;
    if (chatRowHeight < 0x30) {
        chatRowHeight = 0x30;
    }
    halfScreenWidth = screenWidth >> 1;
    halfScreenHeight = screenHeight >> 1;
    widthThird = screenWidth / 3;
    heightThird = screenHeight / 3;
    heightMinusMargin = screenHeight - 0x78;
    heightTwoThirds = (screenHeight * 2) / 3;
    widthThreeQuarters = (screenWidth * 3) / 4;
    heightThreeQuarters = (screenHeight * 3) / 4;
    widthSixth = screenWidth / 6;
    heightSixth = screenHeight / 6;
    if (TileMap.size <= 0) {
        return;
    }
    viewTileCols = screenWidth / TileMap.size + 2;
    viewTileRows = screenHeight / TileMap.size + 2;
    if (screenWidth != (screenWidth / 0x18) * 0x18) {
        viewTileCols = viewTileCols + 1;
    }
    camMaxX = (TileMap.mapTileWidth - 1) * (int)TileMap.size - screenWidth;
    camMaxY = TileMap.size * (TileMap.mapTileHeight - 1) - screenHeight;
    if (b == -1 && c == -1) {
        int v = (Char.GetChar().cDir * widthSixth - halfScreenWidth) + Char.GetChar().cx;
        camDestX = v;
        camX = v;
        int w = Char.GetChar().cy - heightTwoThirds;
        camDestY = w;
        camY = w;
    } else {
        int v = (Char.GetChar().cDir * widthSixth - heightMinusMargin) + b;
        camDestX = v;
        camX = v;
        int w = c - heightTwoThirds;
        camDestY = w;
        camY = w;
    }
    firstY = camY;
    if (camX < 0x18) {
        camDestX = 0x18;
        camX = 0x18;
    }
    if (camMaxX < camX) {
        camDestX = camMaxX;
        camX = camMaxX;
    }
    if (camY < 0) {
        camDestY = 0;
        camY = 0;
    }
    if (camMaxY < camY) {
        camDestY = camMaxY;
        camY = camMaxY;
    }
    if (TileMap.size <= 0)
    {
        return;
    }
    camTileX = camX / TileMap.size - 1;
    if (camTileX < 0) {
        camTileX = 0;
    }
    camTileY = camY / TileMap.size;
    camTileEndX = camTileX + viewTileCols;
    camTileEndY = camTileY + viewTileRows;
    if (camTileY < 0) {
        camTileY = 0;
    }
    if (TileMap.mapTileHeight - 1 < camTileEndY) {
        camTileEndY = TileMap.mapTileHeight - 1;
    }
    TileMap.scanTileWidth = (camTileEndX - camTileX) * 4;
    if (TileMap.mapTileWidth < TileMap.scanTileWidth) {
        TileMap.scanTileWidth = TileMap.mapTileWidth;
    }
    TileMap.scanTileHeight = (camTileEndY - camTileY) * 4;
    if (TileMap.mapTileHeight < TileMap.scanTileHeight) {
        TileMap.scanTileHeight = TileMap.mapTileHeight;
    }
    Char ch = Char.GetChar();
    TileMap.scanTileX1 = (ch.cx - screenWidth * 2) / TileMap.size;
    if (TileMap.scanTileX1 < 0) {
        TileMap.scanTileX1 = 0;
    }
    TileMap.scanTileX2 = TileMap.scanTileWidth + TileMap.scanTileX1;
    if (TileMap.mapTileWidth < TileMap.scanTileX2) {
        TileMap.scanTileX2 = TileMap.mapTileWidth;
    }
    Char ch2 = Char.GetChar();
    TileMap.scanTileY1 = (ch2.cy - screenHeight * 2) / TileMap.size;
    if (TileMap.scanTileY1 < 0) {
        TileMap.scanTileY1 = 0;
    }
    TileMap.scanTileY2 = TileMap.scanTileHeight + TileMap.scanTileY1;
    if (TileMap.mapTileHeight < TileMap.scanTileY2) {
        TileMap.scanTileY2 = TileMap.mapTileHeight;
    }
    ChatTextField cb = ChatTextField.Instance();
    cb.parentScreen = instance;
    ChatTextField cb2 = ChatTextField.Instance();
    TField oh = cb2.tfChat;
    ChatTextField cb3 = ChatTextField.Instance();
    oh.y = (GameCanvas.h - oh.height) - 0x23;
    ChatTextField cb4 = ChatTextField.Instance();
    cb4.updateKey();
    if (GameCanvas.isTouch) {
        padBaseY = screenHeight - 0x58;
        menuBtnX = screenWidth - 0x1c;
        menuBtnY = 0x18;
        if (GameCanvas.w < 0xf1) {
            menuBtnX = screenWidth - 0x17;
        }
        padBtnRightX = screenWidth - 0x37;
        padBtnRightY = padBaseY + 0x23;
        padBtnMidX = screenWidth - 0x25;
        padBtnMidY = padBaseY - 1;
        if (0x1c1 < GameCanvas.w) {
            padBtnMidY = padBtnMidY - 0xc;
            skillBtnY = skillBtnY - 7;
            padBtnRightX = padBtnRightX - 10;
            padBtnRightY = padBtnRightY - 5;
            padBtnMidX = padBtnMidX - 10;
        }
    }
    layoutSkillBar();
    int vv = 0x1e;
    if (200 < GameCanvas.w) {
        vv = 0x28;
    }
    charCellSize = vv;
    Panel gs = GameCanvas.panel;
    int stored = StorageUtil.ReadInt("viewchat");
    gs.isViewChatServer = stored != 0;
    return;
}

// RVA: 0x3BC070 Offset: 0x3BAC70 VA: 0x103BC070
public Char GetFocusChar() {
    int i = 0;
    while (true) {
        if (ll_hpz.Size() <= i) {
            return null;
        }
        Char ch = (Char)ll_hpz.Get(i);
        if (ch != null && ch.cTypePk != 0) {
            Char main = GetMainChar();
            if (ch != main) {
                return ch;
            }
        }
        i = i + 1;
    }
}

// RVA: 0x3BEAE0 Offset: 0x3BD6E0 VA: 0x103BEAE0
public static void updateFlyTexts() {
    if (intArray_ibs == null || intArray_ibp == null || intArray_ibu == null || intArray_ibq == null || intArray_ibr == null) {
        return;
    }
    uint u = 0;
    do {
        if (intArray_ibs[u] != -1) {
            if (intArray_ibp[u] < intArray_ibs[u]) {
                intArray_ibu[u] = intArray_ibu[u] + 1;
                if (intArray_ibu[u] == 0x19) {
                    intArray_ibu[u] = 0;
                    intArray_ibs[u] = -1;
                    intArray_ibp[u] = 0;
                    intArray_ibq[u] = 0;
                    if (intArray_ibn != null) intArray_ibn[u] = 0;
                }
            } else {
                intArray_ibs[u] = Res.tan(intArray_ibr[u]) + intArray_ibs[u];
                if (intArray_ibn != null) {
                    intArray_ibn[u] = intArray_ibn[u] + intArray_ibq[u];
                }
                if (intArray_ibo != null) {
                    intArray_ibo[u] = intArray_ibo[u] + intArray_ibr[u];
                }
            }
        }
        u = u + 1;
    } while ((int)u <= 4);
    return;
}

// RVA: 0x3B2DC0 Offset: 0x3B19C0 VA: 0x103B2DC0
public void startChargeBall(int a, int b) {
    SoundMn num1;
  if (chargeBallActive == false) {
    num1 = SoundMn.GetInstance();
    if (num1 != null) {
      num1.radarClick();
    }
    chargeBallActive = 1 != 0;
    chargePower = 0;
    chargeSpeed = 0;
    chargeTargetX = a - GameScr.camX;
    chargeTargetY = b - GameScr.camY;
  }
  return;
}

// RVA: 0x3C0950 Offset: 0x3BF550 VA: 0x103C0950
public bool isExtraFeaturesOn() {
    return featureFlag11 || featureFlag12 || featureFlag13 || featureFlag14 || featureFlag15 || featureFlag16 || featureFlag17 || featureFlag18 || featureFlag19 || featureFlag20 || featureFlag21 || featureFlag22 || featureFlag23 || featureFlag24 || featureFlag25 || featureFlag26 || featureFlag27 || featureFlag28 || featureFlag29 || featureFlag30 || featureFlag31 || featureFlag32 || featureFlag34 || featureFlag35 || featureFlag36 || featureFlag38;
}
}


