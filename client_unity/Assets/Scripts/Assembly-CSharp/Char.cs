// Char — MOD X - H TEAM (ModX_Game).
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


public class Char : IEntity // TypeDefIndex
{
// Fields
public bool hasRedName; // 0x8
public bool optFlag0; // 0x9
public bool optFlag1; // 0xA
public bool optFlag6; // 0xB
public bool optFlag14; // 0xC
public long bossTimerEnd; // 0x10
public long injureTime; // 0x18
public long skillCooldownEnd1; // 0x20
public long statusEffectEnd1; // 0x28
public long statusEffectEnd2; // 0x30
public long lastHitTime; // 0x38
public long jumpStartTime; // 0x40
public long skillCooldownEnd2; // 0x48
public long monkeyEndTime; // 0x50
public long buffEndTime; // 0x58
public long holdStartTime; // 0x60
public long lastActionMillis; // 0x68
public int optVal3; // 0x70
public int optVal11; // 0x74
public int optVal4; // 0x78
public int optVal5; // 0x7C
public int optVal2; // 0x80
public int goldDropRate; // 0x84
public int tnsmValue; // 0x88
public int optVal9; // 0x8C
public int optVal10; // 0x90
public int optVal12; // 0x94
public int optVal13; // 0x98
public string xuStr; // 0x9C
public string luongStr; // 0xA0
public string luongKhoaStr; // 0xA4
public string cName; // 0xA8
public long chatShowMillis; // 0xB0
public bool bonusBool01; // 0xB8
public bool hideEyePaint; // 0xB9
public int paintPosX; // 0xBC
public int paintPosY; // 0xC0
public int paintPosTimer; // 0xC4
public bool isMoving; // 0xC8
public FollowSprite petFollow; // 0xCC
public int rank; // 0xD0
public const sbyte A_STAND = 1;
public const sbyte A_RUN = 2;
public const sbyte A_JUMP = 3;
public const sbyte A_FALL = 4;
public const sbyte A_DEADFLY = 5;
public const sbyte A_NOTHING = 6;
public const sbyte A_ATTK = 7;
public const sbyte A_INJURE = 8;
public const sbyte A_AUTOJUMP = 9;
public const sbyte A_FLY = 10;
public const sbyte SKILL_STAND = 12;
public const sbyte SKILL_FALL = 13;
public const sbyte A_DEAD = 14;
public const sbyte A_HIDE = 15;
public const sbyte A_RESETPOINT = 16;
public static ChatPopup chatPopup; // 0x0
public long cPower; // 0xD8
public Info chatInfo; // 0xE0
public sbyte petStatus; // 0xE4
public int cx; // 0xE8
public int cy; // 0xEC
public int velX; // 0xF0
public int velY; // 0xF4
public int moveStep; // 0xF8
public int destX; // 0xFC
public int destY; // 0x100
public int status; // 0x104
public int cDir; // 0x108
public int cID; // 0x10C
public int planet; // 0x110
public int taskProgress; // 0x114
public int focusEditValue; // 0x118
public int superEffTick; // 0x11C
public int baseSpeed; // 0x120
public int critRate; // 0x124
public int critDameRate; // 0x128
public int level; // 0x12C
public int bonusStat16; // 0x130
public int bonusStat17; // 0x134
public int savedY; // 0x138
public int bonusStat18; // 0x13C
public int hpRegen; // 0x140
public int mpRegen; // 0x144
public int bonusStat19; // 0x148
public int bonusStat20; // 0x14C
public long cMP; // 0x150
public long cHP; // 0x158
public long lastMpDamage; // 0x160
public long cExp; // 0x168
public long cMaxHP; // 0x170
public long cMaxMP; // 0x178
public long attackPower; // 0x180
public long armor; // 0x188
public long damageReduceRate; // 0x190
public long bonusLongStat; // 0x198
public long expPercent; // 0x1A0
public long activePoint; // 0x1A8
public long lastDamage; // 0x1B0
public long dameMark; // 0x1B8
public bool isDameDisplayed; // 0x1C0
public bool isCritDame; // 0x1C1
public bool escapeOnHit; // 0x1C2
public int bonusStat01; // 0x1C4
public int bonusStat02; // 0x1C8
public int bonusStat03; // 0x1CC
public int bonusStat04; // 0x1D0
public int bonusStat05; // 0x1D4
public int bonusStat06; // 0x1D8
public int bonusStat07; // 0x1DC
public int bonusStat08; // 0x1E0
public int bonusStat09; // 0x1E4
public int bonusStat10; // 0x1E8
public int bonusStat11; // 0x1EC
public int bonusStat12; // 0x1F0
public int bonusStat13; // 0x1F4
public int bonusStat14; // 0x1F8
public int bonusStat15; // 0x1FC
public short[] shortArray_flc; // 0x200
public string currStrLevel; // 0x204
public int clanId; // 0x208
public sbyte ctypeClan; // 0x20C
public Clan clan; // 0x210
public sbyte role; // 0x214
public int cw; // 0x218
public int ch; // 0x21C
public int chw; // 0x220
public int chh; // 0x224
public Command cmdMenu; // 0x228
public bool canFly; // 0x22C
public bool cmtoChar; // 0x22D
public bool me; // 0x22E
public bool cFinishedAttack; // 0x22F
public bool cchistlast; // 0x230
public bool isAttack; // 0x231
public bool isAttFly; // 0x232
public int cwpt; // 0x234
public int cwplv; // 0x238
public int cf; // 0x23C
public int tick; // 0x240
public static bool fallAttack; // 0x4
public bool isJump; // 0x244
public bool autoFall; // 0x245
public bool attack; // 0x246
public long xu; // 0x248
public int xuInBox; // 0x250
public int yen; // 0x254
public int gold_lock; // 0x258
public int luong; // 0x25C
public int luongKhoa; // 0x260
public NClass nClass; // 0x264
public Command endMovePointCommand; // 0x268
public MyVector vSkill; // 0x26C
public MyVector vSkillFight; // 0x270
public MyVector vEff; // 0x274
public Skill myskill; // 0x278
public InfoTemplate taskMaint; // 0x27C
public bool paintName; // 0x280
public Archivement[] arrArchive; // 0x284
public Item[] arrItemBag; // 0x288
public Item[] arrItemBox; // 0x28C
public Item[] arrItemBody; // 0x290
public Skill[] arrPetSkill; // 0x294
public Item[][] arrItemShop; // 0x298
public string[][] stringArrayArray_fmx; // 0x29C
public short[][] shortArrayArray_fmy; // 0x2A0
public short bonusShort01; // 0x2A4
public short bonusShort02; // 0x2A6
public short bonusShort03; // 0x2A8
public short bonusShort04; // 0x2AA
public short bonusShort05; // 0x2AC
public short bonusShort06; // 0x2AE
public sbyte cPk; // 0x2B0
public sbyte cTypePk; // 0x2B1
public short cReactDame; // 0x2B2
public short sysUp; // 0x2B4
public short sysDown; // 0x2B6
public int avatar; // 0x2B8
public int skillTemplateId; // 0x2BC
public Mob mobFocus; // 0x2C0
public Mob mobMe; // 0x2C4
public int tMobMeBorn; // 0x2C8
public Npc npcFocus; // 0x2CC
public Char charFocus; // 0x2D0
public ItemMap itemFocus; // 0x2D4
public MyVector focus; // 0x2D8
public Mob[] attMobs; // 0x2DC
public Char[] attChars; // 0x2E0
public short[] shortArray_fnv; // 0x2E4
public int markCharId1; // 0x2E8
public int markCharId2; // 0x2EC
public sbyte resultTest; // 0x2F0
public int countKill; // 0x2F4
public int countKillMax; // 0x2F8
public bool isInvisiblez; // 0x2FC
public bool isShadown; // 0x2FD
public const sbyte PK_NORMAL = 0;
public const sbyte PK_PHE = 1;
public const sbyte PK_BANG = 2;
public const sbyte PK_THIDAU = 3;
public const sbyte PK_LUYENTAP = 4;
public const sbyte PK_TUDO = 5;
public MyVector taskOrders; // 0x300
public int skillStateTimer; // 0x304
public static short[] shortArray_fol; // 0x8
public static short[] shortArray_fom; // 0xC
public int bonusStat21; // 0x308
public string[] chatLines; // 0x30C
public string strInfo; // 0x310
public static Image eyeTraiDat = GameCanvas.LoadImage("/mainImage/myTexture2dmat-trai-dat.png"); // 0x10
public static Image eyeNamek = GameCanvas.LoadImage("/mainImage/myTexture2dmat-namek.png"); // 0x14
public bool isVisible; // 0x314
public bool isResetMove; // 0x315
public int pkFlagWindow; // 0x318
public int rideBlockCount; // 0x31C
public long pkStartTime; // 0x320
public long pkCheckTime; // 0x328
public long autoSkillTime; // 0x330
public long lastTickTime; // 0x338
public long lastSeenMillis; // 0x340
public bool markerBlocked; // 0x348
public static MyVector vItemTime = new MyVector(); // 0x18
public static int ID_NEW_MOUNT; // 0x1C
public int auraEffId; // 0x34C
public bool canJumpNow; // 0x350
public bool isVipMount; // 0x351
public bool hasEventMount; // 0x352
public bool paintAsMob; // 0x353
public static Image imgMount_TD; // 0x20
public static Image imgMount_NM; // 0x24
public static Image imgMount_NM_1; // 0x28
public static Image imgMount_XD; // 0x2C
public static Image imgMount_TD_VIP; // 0x30
public static Image imgMount_NM_VIP; // 0x34
public static Image imgMount_NM_1_VIP; // 0x38
public static Image imgMount_XD_VIP; // 0x3C
public static Image imgEventMount; // 0x40
public static Image imgEventMountWing; // 0x44
public sbyte[] sbyteArray_fpu; // 0x354
public int mountFrameIdx; // 0x358
public int mountFrameTick; // 0x35C
public int mountFrontType; // 0x360
public int mountBackType; // 0x364
public int mountCharId; // 0x368
public int mountPaintX; // 0x36C
public int mountPaintBaseY; // 0x370
public int mountPaintOffX; // 0x374
public int mountPaintOffY; // 0x378
public int mountLandX; // 0x37C
public int mountLandDist; // 0x380
public int mountPaintStep; // 0x384
public bool mountPaintTrans; // 0x388
public bool mountPaintOn; // 0x389
public bool mountLanded; // 0x38A
public sbyte cFlag; // 0x38B
public int flagImgId; // 0x38C
public short handTargetX; // 0x390
public short handTargetY; // 0x392
public short bonusShort07; // 0x394
public static int[][][] intArrayArrayArray_fqp; // 0x48
public static int[] intArray_fqq; // 0x4C
public static int[] intArray_fqr; // 0x50
private static Char myChar; // 0x54
private static Char myPet; // 0x58
public Char vMovePoints; // 0x398
public static int[] intArray_fqv; // 0x5C
public static int[][] intArrayArray_fqw; // 0x60
public int jumpOffsetY; // 0x39C
private int anchorSpare; // 0x3A0
public int anchorX; // 0x3A4
public int anchorY; // 0x3A8
public int flagDefaultRb; // 0x3AC
public int syncVal1; // 0x3B0
public int syncVal2; // 0x3B4
public int countDefaultRe; // 0x3B8
public MyVector currentMovePoint; // 0x3BC
public static string[][] stringArrayArray_frg; // 0x64
public static int[][] intArrayArray_frh; // 0x68
public static bool flag; // 0x6C
public static bool ischangingMap; // 0x6D
public static bool isLockKey; // 0x6E
public static bool isLoadingMap; // 0x6F
public bool isActionLocked; // 0x3C0
public bool showFeetIcon; // 0x3C1
public string strMount; // 0x3C4
public short mountPartId; // 0x3C8
public short mountPartFrame; // 0x3CA
public short mountRemainTick; // 0x3CC
public long mountSyncTime; // 0x3D0
public long mountSetTime; // 0x3D8
public const int C_NAMEC_1 = 2;
public const int C_TRAIDAT_0 = 1;
public const int ZERO = 0;
public bool flagDefaultRx; // 0x3E0
public MovePoint eProtect; // 0x3E4
public int increaseCap; // 0x3E8
public int actionDelay; // 0x3EC
private bool chatResetFlag; // 0x3F0
public int bonusStat22; // 0x3F4
private Effect eDanhHieu; // 0x3F8
private Effect eff; // 0x3FC
private int autoJumpTick; // 0x400
public bool autoJumpReady; // 0x404
public bool chatSideFlip; // 0x405
public bool canPaintName; // 0x406
private int bonusStat23; // 0x408
private bool bobDirFlag; // 0x40C
public int bobTick; // 0x410
public int bobOffsetY; // 0x414
public int updateTick; // 0x418
private int eyeFrameIndex; // 0x41C
private int eyeFrame; // 0x420
public int[] intArray_fsq; // 0x424
private string strEffAura; // 0x428
public int indexSpareSs; // 0x42C
public int headPartId; // 0x430
public int bodyPartId; // 0x434
public int legPartId; // 0x438
public int modPartId; // 0x43C
public int performTimer; // 0x440
public int taskEffFrame; // 0x444
public int eff0Frame; // 0x448
public EffectCharPaint effTask; // 0x44C
public EffectCharPaint eff0; // 0x450
public int skillPaintIndex; // 0x454
public int skillEffFrame1; // 0x458
public int skillEffFrame2; // 0x45C
public int skillEffFrame3; // 0x460
public int skillEffDx0; // 0x464
public int skillEffDx1; // 0x468
public int skillEffDx2; // 0x46C
public int skillEffDy0; // 0x470
public int skillEffDy1; // 0x474
public int skillEffDy2; // 0x478
public EffectCharPaint eff1; // 0x47C
public EffectCharPaint eff2; // 0x480
public EffectCharPaint arr; // 0x484
public Arrow dart; // 0x488
public PlayerDart skillPaint; // 0x48C
public bool autoRunning; // 0x490
public SkillPaint skillPaintRandomPaint; // 0x494
public SkillPaint imgHPtem; // 0x498
public EffectPaint[] effPaints; // 0x49C
public int sType; // 0x4A0
public sbyte isInjure; // 0x4A4
public bool isPunchKick; // 0x4A5
public bool skillStateY; // 0x4A6
public bool skillStateZ; // 0x4A7
private bool tileFlag; // 0x4A8
public int pkCounter; // 0x4AC
private int pkCounter2; // 0x4B0
private bool headUpdated; // 0x4B4
public bool hideShadow; // 0x4B5
private long hatPaintEndTime; // 0x4B8
private int blueImgFrame; // 0x4C0
private bool hatPhase1; // 0x4C4
private bool hatPhase2; // 0x4C5
public int hatOffX; // 0x4C8
public int hatOffY; // 0x4CC
private int hatRangeA; // 0x4D0
private int hatRangeB; // 0x4D4
private Image ph; // 0x4D8
public bool nameFlagDollar; // 0x4DC
public bool nameFlagHash; // 0x4DD
public bool isAutoTarget; // 0x4DE
private int bonusStat24; // 0x4E0
private int mainImgFrame; // 0x4E4
public int returnX; // 0x4E8
public int returnY; // 0x4EC
private bool bonusBool02; // 0x4F0
private int partFrameTick; // 0x4F4
private BodyPartSet pl; // 0x4F8
private BodyPartSet pb; // 0x4FC
private BodyPartSet charHold; // 0x500
public int headPaintY; // 0x504
private int prevStatus; // 0x508
private int focusDelay; // 0x50C
public static bool isManualFocus; // 0x70
public Char mobHold; // 0x510
public Mob lastNormalSkill; // 0x514
private int bonusStat25; // 0x518
public short dieReturnX; // 0x51C
public short dieReturnY; // 0x51E
public bool bonusBool03; // 0x520
public Skill vEffChar; // 0x524
public bool gameScrFlag; // 0x528
public int statPoint1; // 0x52C
public int statPoint2; // 0x530
public int statPoint3; // 0x534
public int statPoint4; // 0x538
public int statPoint5; // 0x53C
public sbyte hpFrom1000TiemNang; // 0x540
public sbyte mpFrom1000TiemNang; // 0x541
public sbyte damFrom1000TiemNang; // 0x542
public sbyte defFrom1000TiemNang; // 0x543
public sbyte criticalFrom1000Tiemnang; // 0x544
public short cMaxStamina; // 0x546
public short expForOneAdd; // 0x548
public sbyte isMonkey; // 0x54A
public bool isCopy; // 0x54B
public bool isWaitMonkey; // 0x54C
private bool isFeetEff; // 0x54D
public bool meDead; // 0x54E
public int holdEffID; // 0x550
public bool holder; // 0x554
public bool protectEff; // 0x555
public bool danhHieuEff; // 0x556
public bool isSetPos; // 0x557
private int tpos; // 0x558
private short xPos; // 0x55C
private short yPos; // 0x55E
private sbyte typePos; // 0x560
private bool bonusBool04; // 0x561
public bool isBigForm; // 0x562
public int dirTick; // 0x564
public bool needShadowUpdate; // 0x568
public bool hasStatusEff1; // 0x569
public bool autoBlockFlagA; // 0x56A
public bool hasStatusEff2; // 0x56B
public bool autoBlockFlagB; // 0x56C
public int hpBarBase; // 0x570
public long displayHp; // 0x578
public int savedHeadPartId; // 0x580
public int savedLegPartId; // 0x584
public int savedBodyPartId; // 0x588
public int savedModPartId; // 0x58C
public int savedPartIdSpare; // 0x590
public MyVector fraEff; // 0x594
public static SpritePart fraRedEye; // 0x74
private int redEyeFrameIdx; // 0x598
private bool bonusBool05; // 0x59C
private long boxSortNextTime; // 0x5A0
private int[] intArray_fxg; // 0x5A8
private int[] intArray_fxh; // 0x5AC
private int[] intArray_fxi; // 0x5B0
public static int[][] intArrayArray_fxj; // 0x78
private int animPhaseTick; // 0x5B4
private string strEff_Set_Item; // 0x5B8
public int setItemEffId; // 0x5BC
public static bool isPaintAura; // 0x7C
public static bool isPaintAura2; // 0x7D
private SpritePart fraEffSub; // 0x5C0
private SpritePart fraHat_behind; // 0x5C4
private string strHat_behind; // 0x5C8
public int hatBehindId; // 0x5CC
private SpritePart fraHat_font; // 0x5D0
private SpritePart fraHat_behind_2; // 0x5D4
private SpritePart fraHat_font_2; // 0x5D8
private SpritePart targetDame; // 0x5DC
private string strHat_font; // 0x5E0
private string strNgang; // 0x5E4
private string text_fxz; // 0x5E8
public short ngangEffId; // 0x5EC
public static int[][] intArrayArray_fyb; // 0x80
public static short[] shortArray_fyc; // 0x84
public const byte TYPE_SKILL_KAMEX10 = 1;
public const byte TYPE_SKILL_FINAL = 2;
public const byte TYPE_SKILL_MAFUBA = 3;
public const byte TYPE_SKILL_GENKI = 4;
public bool isPaintNewSkill; // 0x5EE
private bool isFly; // 0x5EF
private long timeReset_newSkill; // 0x5F0
private sbyte typeFrame; // 0x5F8
private short skillStructType; // 0x5FA
private byte[] byteArray_fym; // 0x5FC
private byte[] byteArray_fyn; // 0x600
private byte[] byteArray_fyo; // 0x604
private int runFrameIdx; // 0x608
private int skillStructMode; // 0x60C
private short skillStructParam; // 0x610
private sbyte typePaint; // 0x612
private sbyte typeItem; // 0x613
private SpriteEffect fraDanhHieu; // 0x614
private long runEndTime; // 0x618
public bool useAltPaintPos; // 0x620
private short searchTick; // 0x622
public int altPaintX; // 0x624
public int altPaintY; // 0x628
public int bonusStat26; // 0x62C
private SpritePart mainImg; // 0x630
private ImageCacheEntry ko_fzc; // 0x634
public long bonusLong01; // 0x638
public string text_fze; // 0x640

// Methods

// RVA: 0x14E940 Offset: 0x14D540 VA: 0x1014E940
public Char() {
    cx = 0x18;
    cy = 0x18;
    status = 5;
    cDir = 1;
    baseSpeed = 4;
    shortArray_flc = new short[4];
    currStrLevel = string.Empty;
    cw = 0x16;
    ch = 0x20;
    chw = 0xB;
    chh = 0x10;
    canFly = true;
    attack = true;
    vSkill = new MyVector();
    vSkillFight = new MyVector();
    vEff = new MyVector();
    paintName = true;
    focus = new MyVector();
    markCharId1 = -9999;
    markCharId2 = -9999;
    isShadown = true;
    taskOrders = new MyVector();
    sbyteArray_fpu = new sbyte[] { 0, 0, 1, 1, 2, 2, 1, 1 };
    anchorSpare = -1;
    flagDefaultRb = 1;
    countDefaultRe = 5;
    currentMovePoint = new MyVector();
    flagDefaultRx = true;
    intArray_fsq = new int[] { 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 2, 2, 2 };
    strEffAura = "mount_";
    indexSpareSs = -1;
    // R52-MOV-CTORINIT: restore the two -1 inits the original Char::.ctor has
    // (native VA 0x1014E940: mov [ebx+0x444],-1 @0x1014ec49;
    //  mov [ebx+0x448],-1 @0x1014ec53). The decompiler dropped both; the head
    // leaves the fields at the C# default 0 (live taskFr=0 vs -1 in the original).
    // Behaviourally dead (every consumer also requires the matching non-null eff
    // ref), but byte-exact against the binary.
    taskEffFrame = -1;
    eff0Frame = -1;
    hatOffX = 0x18;
    hatOffY = 0x18;
    hatRangeA = 100;
    hatRangeB = 100;
    headPaintY = 0x20;
    defFrom1000TiemNang = 1;
    criticalFrom1000Tiemnang = 1;
    danhHieuEff = true;
    hpBarBase = 100;
    savedHeadPartId = -1;
    savedLegPartId = -1;
    savedBodyPartId = -1;
    savedModPartId = -1;
    savedPartIdSpare = -1;
    fraEff = new MyVector("vEff");
    intArray_fxg = new int[] { -1, -1, -1, -1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, -1, -1, -1, -1 };
    intArray_fxh = new int[] { -1, -1, -1, -1, 0, 0, 1, 1, 1, 0, 0, 1, 1, 1, 0, 0, 1, 1, 1, -1, -1, -1, -1 };
    intArray_fxi = new int[] { -1, -1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1, 0, 0, -1, -1 };
    strEff_Set_Item = "aura_";
    setItemEffId = -1;
    strHat_behind = "set_eff_";
    hatBehindId = -1;
    strHat_font = "hat_sau_";
    strNgang = "hat_truoc_";
    text_fxz = "ngang_";
    ngangEffId = -1;
    status = 6;
}

// RVA: 0x1557E0 Offset: 0x1543E0 VA: 0x101557E0
public void applyCharLevelPercent() {
    try
    {
    long[] arr_arg = GameScr.longArray_hss;
    long key = cPower;
    int idx = arr_arg.Length;
    long diff = 0;
    long denom = 1;
    while (true)
    {
        idx = idx - 1;
        if (idx < 0)
        {
            idx = 0;
            diff = 0;
            break;
        }
        if (!(key < arr_arg[idx]))
        {
            diff = key - arr_arg[idx];
            if (idx == arr_arg.Length - 1)
            {
                denom = 1;
            }
            else
            {
                denom = arr_arg[idx + 1] - arr_arg[idx];
            }
            break;
        }
    }
    level = idx;
    bonusLongStat = denom != 0 ? diff * 10000 / denom : 0;
    }
    catch (Exception ex)
    {
        mSystem.println("Loi char level percent: " + ex);
    }
}

// RVA: 0x151B50 Offset: 0x150750 VA: 0x10151B50
public void PaintBody(mGraphics a) {
    if (hatBehindId != -1)
    {
        if (fraEffSub != null)
        {
            int flag_arg = 2;
            int iVar9 = GameCanvas.gameTick;
            iVar9 = iVar9 + ((iVar9 >> 0x1F) & 3);
            if (cDir == 1)
            {
                flag_arg = 0;
            }
            if (fraEffSub.frameCount > 0)
            {
                fraEffSub.Paint((int)(((long)iVar9 >> 2) % fraEffSub.frameCount), cx, cy + 3, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a);
            }
            return;
        }
        fraEffSub = mSystem.getFraImage(string.Concat(strHat_behind, hatBehindId.ToString(), "_0"));
    }
}

// RVA: 0x1563A0 Offset: 0x154FA0 VA: 0x101563A0
public string GetLevelText() {
    string[] arr_arg = new string[6];
    arr_arg[0] = chatLines[level];
    arr_arg[1] = "+";
    long local_c = bonusLongStat / 100;
    arr_arg[2] = local_c.ToString();
    arr_arg[3] = ".";
    long rem = bonusLongStat - (bonusLongStat / 100) * 100;
    arr_arg[4] = rem.ToString();
    arr_arg[5] = "%";
    string result = string.Concat(arr_arg);
    if (0x17 < result.Length)
    {
        if (-1 < result.IndexOf("cấp "))
        {
            result = NinjaUtil.ConcatText(result, "cấp ", "c");
        }
    }
    return result;
}

// RVA: 0x1566C0 Offset: 0x1552C0 VA: 0x101566C0
public int getAvatar(int a) {
    uint uVar3 = 0;
    while (true)
    {
        if (Char.shortArray_fol.Length <= (int)uVar3)
        {
            return -1;
        }
        if (a == Char.shortArray_fol[uVar3])
        {
            break;
        }
        uVar3 = uVar3 + 1;
    }
    return Char.shortArray_fom[uVar3];
}

// RVA: 0x150800 Offset: 0x14F400 VA: 0x10150800
public void bagSort() {
  savedHeadPartId = headPartId;
  savedLegPartId = legPartId;
  savedBodyPartId = bodyPartId;
  savedModPartId = modPartId;
  return;
}

// RVA: 0x150E60 Offset: 0x14FA60 VA: 0x10150E60
public void boxSort() {
    if (headPartId == 0x3A6)
    {
        long now = GameCanvas.timeNow;
        if ((now - boxSortNextTime) > 0)
        {
            int iVar4 = redEyeFrameIdx + 1;
            redEyeFrameIdx = iVar4;
            if (intArray_fxi.Length + -1 < iVar4)
            {
                redEyeFrameIdx = 0;
                boxSortNextTime = now + (long)Res.random_Am(2000, 0xDAC);
                intArray_fxi = intArray_fxh;
                int iVar5 = Res.atan(2);
                if (iVar5 == 0)
                {
                    intArray_fxi = intArray_fxg;
                    return;
                }
            }
        }
        else
        {
            redEyeFrameIdx = 0;
        }
    }
}

// RVA: 0x16B9E0 Offset: 0x16A5E0 VA: 0x1016B9E0
public void PaintAt(mGraphics a, int b, int c, int d) {
    BodyPartSet rec = GameScr.parts[headPartId];
    PartImage[] entries = rec.entries_mjb;
    int idx = Char.intArrayArrayArray_fqp[0][0][0];
    PartImage elem = entries[idx];
    short sVar7 = elem.id;
    int iVar3 = Char.intArrayArrayArray_fqp[0][0][1];
    PartImage elem2 = entries[Char.intArrayArrayArray_fqp[0][0][0]];
    sbyte cVar1 = elem2.dx;
    SmallImage.PaintPart(a, sVar7, b - 3 + cVar1 + iVar3, c + 3, d, mGraphics.BOTTOM | mGraphics.LEFT);
}

// RVA: 0x154390 Offset: 0x152F90 VA: 0x10154390
public Char isInEnterOfflinePoint() {
    Char c = new Char();
    c.cID = cID;
    c.cx = cx;
    c.cy = cy;
    c.cDir = cDir;
    if (arrItemBody == null)
    {
        return c;
    }
    c.arrItemBody = new Item[arrItemBody.Length];
    for (int i = 0; i < arrItemBody.Length; i++)
    {
        if (arrItemBody[i] != null)
        {
            c.arrItemBody[i] = arrItemBody[i].clone();
        }
    }
    return c;
}

// RVA: 0x162D10 Offset: 0x161910 VA: 0x10162D10
public void PaintShadow(mGraphics a) {
    if (mountPaintX <= GameScr.camX)
    {
        return;
    }
    if (GameCanvas.w + GameScr.camX <= mountPaintX)
    {
        return;
    }
    if (3 < ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).selectedPart)
    {
        return;
    }
    float brightness = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetBrightness();
    if (0.0f < brightness)
    {
        paintMountBackScaled(a, brightness);
        return;
    }
    if (!me)
    {
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            int local = auraEffId - Char.ID_NEW_MOUNT;
            SpritePart anim = mSystem.getFraImage(string.Concat(strEffAura, local.ToString(), "_0"));
            if (anim == null)
            {
                return;
            }
            anim.Paint((mountFrameTick / 2) % anim.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a);
            return;
        }
        if (paintAsMob)
        {
            return;
        }
    }
    else
    {
        if (!mountLanded && !mountPaintTrans && !mountPaintOn)
        {
            return;
        }
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            int local = auraEffId - Char.ID_NEW_MOUNT;
            SpritePart anim = mSystem.getFraImage(string.Concat(strEffAura, local.ToString(), "_0"));
            if (anim == null)
            {
                return;
            }
            anim.Paint((mountFrameTick / 2) % anim.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a);
            return;
        }
        if (paintAsMob)
        {
            return;
        }
    }
    if (hasEventMount)
    {
        a.DrawImageClipFlipped(Char.imgEventMountWing, 0, sbyteArray_fpu[mountFrameIdx] * 0x3C, 0x3C, 0x3C, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
        return;
    }
    if (!me && !mountPaintOn)
    {
        return;
    }
    Image img;
    if (me)
    {
        if (mountBackType == 2)
        {
            if (isVipMount)
            {
                a.DrawImageClipFlipped(Char.imgMount_XD_VIP, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
                return;
            }
            img = Char.imgMount_XD;
        }
        else if (mountBackType == 1)
        {
            if (isVipMount)
            {
                a.DrawImageClipFlipped(Char.imgMount_NM_VIP, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
                return;
            }
            a.DrawImageClipFlipped(Char.imgMount_NM, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
            return;
        }
        else
        {
            return;
        }
    }
    else
    {
        if (mountBackType == 2)
        {
            img = isVipMount ? Char.imgMount_XD_VIP : Char.imgMount_XD;
        }
        else if (mountBackType == 1)
        {
            img = isVipMount ? Char.imgMount_NM_VIP : Char.imgMount_NM;
        }
        else
        {
            return;
        }
    }
    a.DrawImageClipFlipped(img, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
}

// RVA: 0x157860 Offset: 0x156460 VA: 0x10157860
public bool isInWaypoint() {
    if (skillPaintRandomPaint != null)
    {
        int v = skillPaintRandomPaint.id;
        if (((-1 < v && (uint)v < 7) || (0xD < v && (uint)v < 0x15) || (0x1B < v && (uint)v < 0x23) || (0x3E < v && (uint)v < 0x46)))
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x1656A0 Offset: 0x1642A0 VA: 0x101656A0
public bool isPunchKickSkill() {
    if (isPunchKick || myskill == null)
    {
        return false;
    }
    SkillTemplate t = myskill.template;
    if (t.type == 10)
    {
        return true;
    }
    t = myskill.template;
    return t.type == 11;
}

// RVA: 0x1502E0 Offset: 0x14EEE0 VA: 0x101502E0
public void soundUpdate() {
  protectEff = 0 != 0;
  eDanhHieu = null;
  injureTime = 0;
  return;
}

// RVA: 0x166210 Offset: 0x164E10 VA: 0x10166210
public void updateChargeSkill() {
    GameScr npcTask = GameScr.getNpcTask();
    npcTask.autoFireState = 0;
    Char mainChar = Char.GetChar();
    SkillPaint[] sks = GameScr.sks;
    Char mainChar2 = Char.GetChar();
    uint skillIdx = (uint)mainChar2.myskill.skillId;
    SkillPaint sk = sks[skillIdx];
    Char c1 = Char.GetChar();
    int cx = c1.cx;
    Char c2 = Char.GetChar();
    int cy = c2.cy;
    int flag = TileMap.hasTileFlag(cx, cy, 2) ? 1 : 0;
    mainChar.SetAutoSkill(sk, flag ^ 1);
    return;
}

// RVA: 0x15ED90 Offset: 0x15D990 VA: 0x1015ED90
public void moveToReturnPoint(int a, int b) {
    TopNotifyBanner.Stop();
    eProtect = null;
    if (cy != b)
    {
        if (AutoMoveSettings.instance.kb_jgy.value)
        {
            moveTo(a, b, 0);
            return;
        }
        status = 0x10;
        destX = a;
        destY = b;
        moveStep = 0;
        Char gc = Char.GetChar();
        gc.anchorX = a;
        gc = Char.GetChar();
        gc.anchorY = b;
        return;
    }
    cx = a;
    Char.ischangingMap = false;
    Char.isLockKey = false;
}

// RVA: 0x15F7D0 Offset: 0x15E3D0 VA: 0x1015F7D0
public void update() {
    int num2;
    int var1;
    Effect var3;
  var1 = cx;
  num2 = cy;
  canPaintName = 1 != 0;
  var3 = null; // ALLOC
  var3 = new Effect(0x6b, var1, num2 + 0x19, 3, 0xf, 1);
  EffecMn.addEff(var3);
  return;
}

// RVA: 0x16B090 Offset: 0x169C90 VA: 0x1016B090
private void paintBodyMain(mGraphics a) {
    try
    {
    if (useAltPaintPos)
    {
        if (!AutoRecallSettings.instance.kb_jho.value || !me)
        {
            paintBodyParts(a, altPaintX, altPaintY, cDir, cf, false);
            return;
        }
    }
    if (!isInvisiblez)
    {
        paintBodyParts(a, cx, bobOffsetY + cy, cDir, cf, true);
    }
    else if (me)
    {
        if (GameCanvas.gameTick % 0x32 != 0x30 && GameCanvas.gameTick % 0x32 != 0x5A)
        {
            SmallImage.PaintPart(a, 0x4AB, cx, cy - 0x12, 0, mGraphics.VCENTER | mGraphics.HCENTER);
        }
        else
        {
            SmallImage.PaintPart(a, 0x4AC, cx, cy - 0x12, 0, mGraphics.VCENTER | mGraphics.HCENTER);
        }
    }
    if (showFeetIcon)
    {
        SmallImage.PaintPart(a, 0x122, cx, cy, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
    }
    }
    catch (Exception)
    {
        mSystem.println("Loi paint char without skill: " + this);
    }
}

// RVA: 0x1565F0 Offset: 0x1551F0 VA: 0x101565F0
public int GetPower() {
    int iVar1 = headPartId;
    uint uVar4 = 0;
    while (true)
    {
        if (Char.shortArray_fol.Length <= (int)uVar4)
        {
            return -1;
        }
        if (iVar1 == Char.shortArray_fol[uVar4])
        {
            break;
        }
        uVar4 = uVar4 + 1;
    }
    return Char.shortArray_fom[uVar4];
}

// RVA: 0x150320 Offset: 0x14EF20 VA: 0x10150320
public void updateEffect() {
  hasStatusEff1 = 0 != 0;
  statusEffectEnd1 = 0;
  return;
}

// RVA: 0x156830 Offset: 0x155430 VA: 0x10156830
public void SetChatInfo(string a) {
    string uVar2 = "Sao sư phụ không đánh đi?";
    if (a.Contains(uVar2) && (nameFlagDollar || nameFlagHash))
    {
        ((AutoCombatModule)(object)AutoCombatModule.instance).stunListDirty = true;
    }
    if (!me)
    {
        if (((ZoneInfoModule)(object)ZoneInfoModule.instance).IsTrackedBoss(this))
        {
            return;
        }
    }
    if (chatInfo == null)
    {
        chatInfo = new Info();
    }
    chatInfo.addInfo(a, 0, null, false);
}

// RVA: 0x14F8F0 Offset: 0x14E4F0 VA: 0x1014F8F0
public void setFocusTarget(object a) {
    if (a != null)
    {
        if (a is Mob)
        {
            mobFocus = (Mob)a;
            updateResetPoint();
            charFocus = null;
            itemFocus = null;
        }
        else if (a is Npc)
        {
            Char.GetChar().mobFocus = null;
            Char.GetChar().updateResetPoint();
            Char.GetChar().npcFocus = (Npc)a;
            Char.GetChar().charFocus = null;
            Char.GetChar().itemFocus = null;
        }
        else if (a is Char)
        {
            Char.GetChar().mobFocus = null;
            Char.GetChar().updateResetPoint();
            Char.GetChar().charFocus = (Char)a;
        }
        else if (a is ItemMap)
        {
            Char.GetChar().mobFocus = null;
            Char.GetChar().updateResetPoint();
            Char.GetChar().charFocus = null;
            Char.GetChar().itemFocus = (ItemMap)a;
        }
    }
    Char.isManualFocus = true;
}

// RVA: 0x16A9F0 Offset: 0x1695F0 VA: 0x1016A9F0
public void paintReturnMarker(mGraphics a) {
    if (hideShadow)
    {
        return;
    }
    if (headPartId == 0x179)
    {
        return;
    }
    if (bodyPartId == 0x1D7)
    {
        return;
    }
    if (markerBlocked)
    {
        return;
    }
    if (((ZoneInfoModule)(object)ZoneInfoModule.instance).IsTrackedBoss(this))
    {
        return;
    }
    int tile = TileMap.size;
    bool inner = false;
    if (TileMap.mapID < 0x72)
    {
        inner = true;
    }
    else if (0x78 < TileMap.mapID)
    {
        inner = true;
    }
    if (inner && tile > 0 && TileMap.mapID != 0x7F && TileMap.mapID != 0x80)
    {
        bool cVar3 = TileMap.hasTileFlag(tile / 2 + returnX, returnY + 1, 4);
        if (!cVar3)
        {
            int clipX;
            int clipY;
            int clipW;
            bool doClip = true;
            int r = TileMap.getTileType((returnX - tile / 2) / tile, (returnY + 1) / tile);
            if (r == 0)
            {
                clipW = 100;
                clipY = returnY - 0x1E;
                clipY = clipY - clipY % tile;
                clipX = returnX - returnX % tile;
            }
            else
            {
                int r2 = TileMap.getTileType((tile / 2 + returnX) / tile, (returnY + 1) / tile);
                clipW = tile;
                if (r2 == 0)
                {
                    clipY = returnY - 0x1E;
                    clipY = clipY - clipY % tile;
                    clipX = returnX - returnX % tile;
                }
                else
                {
                    bool c2 = TileMap.hasTileFlag(returnX - tile / 2, returnY + 1, 8);
                    if (c2)
                    {
                        clipY = returnY - 0x1E;
                        clipY = clipY - clipY % tile;
                        clipX = (returnX / 0x18) * tile;
                    }
                    else
                    {
                        doClip = false;
                        clipX = 0;
                        clipY = 0;
                    }
                }
            }
            if (doClip)
            {
                a.setClip(clipX, clipY, clipW, 100);
            }
        }
    }
    a.DrawImageSimple(TileMap.image_nqz, returnX, returnY, 3);
    a.setClip(GameScr.camX, GameScr.camY - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
}

// RVA: 0x1634B0 Offset: 0x1620B0 VA: 0x101634B0
public void paintMountBackScaled(mGraphics a, float b) {
    if (mountPaintX <= GameScr.camX)
    {
        return;
    }
    if (GameCanvas.w + GameScr.camX <= mountPaintX)
    {
        return;
    }
    if (3 < ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).selectedPart)
    {
        return;
    }
    if (!me)
    {
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            int local = auraEffId - Char.ID_NEW_MOUNT;
            SpritePart anim = mSystem.getFraImage(string.Concat(strEffAura, local.ToString(), "_0"));
            if (anim == null)
            {
                return;
            }
            anim.PaintTransformed((mountFrameTick / 2) % anim.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a, b);
            return;
        }
        if (paintAsMob)
        {
            return;
        }
        if (hasEventMount)
        {
            a.DrawImageClipScaled(Char.imgEventMountWing, 0, sbyteArray_fpu[mountFrameIdx] * 0x3C, 0x3C, 0x3C, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            return;
        }
        if (!mountPaintOn)
        {
            return;
        }
        if (mountBackType == 2)
        {
            if (isVipMount)
            {
                a.DrawImageClipScaled(Char.imgMount_XD_VIP, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
            else
            {
                a.DrawImageClipScaled(Char.imgMount_XD, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
        }
        else if (mountBackType == 1)
        {
            if (isVipMount)
            {
                a.DrawImageClipScaled(Char.imgMount_NM_VIP, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
            else
            {
                a.DrawImageClipScaled(Char.imgMount_NM, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
        }
        else
        {
            return;
        }    }
    else
    {
        if (!mountLanded && !mountPaintTrans && !mountPaintOn)
        {
            return;
        }
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            int local = auraEffId - Char.ID_NEW_MOUNT;
            SpritePart anim = mSystem.getFraImage(string.Concat(strEffAura, local.ToString(), "_0"));
            if (anim == null)
            {
                return;
            }
            anim.PaintTransformed((mountFrameTick / 2) % anim.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a, b);
            return;
        }
        if (paintAsMob)
        {
            return;
        }
        if (hasEventMount)
        {
            a.DrawImageClipScaled(Char.imgEventMountWing, 0, sbyteArray_fpu[mountFrameIdx] * 0x3C, 0x3C, 0x3C, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            return;
        }
        if (mountBackType == 2)
        {
            if (isVipMount)
            {
                a.DrawImageClipScaled(Char.imgMount_XD_VIP, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
            else
            {
                a.DrawImageClipScaled(Char.imgMount_XD, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
        }
        else if (mountBackType == 1)
        {
            if (isVipMount)
            {
                a.DrawImageClipScaled(Char.imgMount_NM_VIP, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
            else
            {
                a.DrawImageClipScaled(Char.imgMount_NM, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            }
        }
        else
        {
            return;
        }    }
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 8
public virtual void Update() { }

// RVA: 0x16AFC0 Offset: 0x169BC0 VA: 0x1016AFC0
public int findGroundY(int a) {
    bool ch2;
    int num3;
    int num4;
    int var1;
  var1 = cy;
  ch2 = TileMap.hasTileFlag(a, var1, 2);
  num3 = cy;
  if (ch2 == false) {
    num4 = 0;
    do {
      if (0x1d < num4) {
        return num3;
      }
      num4 = num4 + 1;
      num3 = num3 + 0x18;
      ch2 = TileMap.hasTileFlag(a, num3, 2);
    } while (ch2 == false);
    if (num3 != (num3 / 0x18) * 0x18) {
      num3 = (num3 / 0x18) * 0x18;
    }
  }
  return num3;
}

// RVA: 0x162540 Offset: 0x161140 VA: 0x10162540
public void setupMountPaint(int a, int b, int c) {
    int num1;
  mountCharId = a;
  mountFrontType = b;
  mountBackType = c;
  mountPaintStep = 0x1e;
  if (b < 0) {
    mountFrontType = 0;
    num1 = GameScr.camX;
    num1 = GameCanvas.w + num1 + 0x32;
    mountPaintOffX = unchecked((int)0xffffffed);
  }
  else {
    if (b != 1) goto LAB_10162637;
    mountFrontType = 2;
    num1 = GameScr.camX + -100;
    mountPaintOffX = unchecked((int)0xffffffdf);
  }
  mountPaintX = num1;
    LAB_10162637:
  mountPaintOffY = unchecked((int)0xffffffef);
  mountPaintBaseY = cy;
  mountFrameIdx = 0;
  mountFrameTick = 0;
  mountPaintOn = 0 != 0;
  return;
}

// RVA: 0x172740 Offset: 0x171340 VA: 0x10172740
public void clearFocus(int a) {
    switch (a)
    {
        case 0:
            updateResetPoint();
            break;
        case 1:
            mobFocus = null;
            break;
        case 2:
            mobFocus = null;
            updateResetPoint();
            itemFocus = null;
            return;
        case 3:
            mobFocus = null;
            updateResetPoint();
            charFocus = null;
            return;
        default:
            return;
    }
    charFocus = null;
    itemFocus = null;
}

// RVA: 0x1654C0 Offset: 0x1640C0 VA: 0x101654C0
public void checkPerformEndMovePointAction() {
  if (planet == 0) {
    performTimer = 0;
  }
  else {
    if (planet == 1) {
      legPartId = 0x3b;
      goto LAB_101654e3;
    }
    if (planet != 2) goto LAB_101654e3;
  }
  legPartId = 0x39;
    LAB_101654e3:
  if (planet != 0) {
    if (planet == 1) {
      bodyPartId = 0x3c;
      return;
    }
    if (planet != 2) {
      return;
    }
  }
  bodyPartId = 0x3a;
  return;
}

// RVA: 0x15F860 Offset: 0x15E460 VA: 0x1015F860
public void checkHideCharName() {
    int var1 = cx;
    int num2 = cy;
    canPaintName = false;
    Effect var3 = new Effect(0x6b, var1, num2 + 0x19, 3, 10, 1);
    EffecMn.addEff(var3);
  return;
}

// RVA: 0x15FDC0 Offset: 0x15E9C0 VA: 0x1015FDC0
public void updateMobMe() {
    if (isCopy)
    {
        return;
    }
    if (isBigForm)
    {
        return;
    }
    if (isSetPos)
    {
        return;
    }
    if (nameFlagDollar)
    {
        return;
    }
    if (nameFlagHash)
    {
        return;
    }
    if (isMonkey == 1)
    {
        return;
    }
    if (3 < ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).selectedPart)
    {
        return;
    }
    if (!me)
    {
        if (-1 < setItemEffId)
        {
            return;
        }
    }
    else if (!Char.isPaintAura2 && (uint)setItemEffId < 0x80000000)
    {
        return;
    }
    updateTick = updateTick + 1;
    if (0xD < level)
    {
        return;
    }
    if (level >= 9 && !GameCanvas.lowGraphic && (updateTick == 0x28 || updateTick == 0x32))
    {
        GameCanvas.Instance().startDust(-1, cx + 8, cy);
        GameCanvas.Instance().startDust(1, cx - 8, cy);
        spawnFootEffect(1);
    }
    int iVar2 = updateTick;
    bool bVar4 = iVar2 == 0x32;
    if (bVar4 || iVar2 < 0x32)
    {
        return;
    }
    if (level < 9)
    {
        return;
    }
    if (planet == 0)
    {
        if ((uint)level < 0xD)
        {
            int iVar1 = GameCanvas.gameTick;
            if (iVar1 == (iVar1 / 0x19) * 0x19)
            {
                float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
                ServerEffect.SpawnAttached(level + 0xA3, this, 1, hue);
            }
        }
        else
        {
            int hgi = GameCanvas.gameTick;
            if (hgi == (hgi / 0x19) * 0x19)
            {
                float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
                ServerEffect.SpawnAttached(0x72, this, 1, hue);
            }
            if (GameCanvas.gameTick % 4 == 0)
            {
                float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
                ServerEffect.SpawnAttached(0x84, this, 1, hue);
            }
        }
    }
    if (planet == 1)
    {
        if (GameCanvas.gameTick % 4 == 0)
        {
            float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
            ServerEffect.SpawnAttached(0x84, this, 1, hue);
        }
        if (0xC < level)
        {
            if (GameCanvas.gameTick % 7 == 0)
            {
                float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
                ServerEffect.SpawnAttached(0x83, this, 1, hue);
            }
        }
    }
    if (planet == 2)
    {
        if (GameCanvas.gameTick % 7 == 0)
        {
            float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
            ServerEffect.SpawnAttached(0x83, this, 1, hue);
        }
        if (0xC < level)
        {
            int hgi = GameCanvas.gameTick;
            if (hgi == (hgi / 0x19) * 0x19)
            {
                float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
                ServerEffect.SpawnAttached(0x72, this, 1, hue);
                return;
            }
        }
    }
}

// RVA: 0x166C60 Offset: 0x165860 VA: 0x10166C60
public SkillInfoPaint[] getSkillPaintFrames() {
    if (skillPaintRandomPaint != null && imgHPtem != null)
    {
        if (sType != 0)
        {
            return imgHPtem.skillfly;
        }
        return imgHPtem.skillStand;
    }
    return null;
}

// RVA: 0x169950 Offset: 0x168550 VA: 0x10169950
private void paintEffectsRotated(mGraphics a, float b) {
    if (effPaints != null)
    {
        uint uVar9 = 0;
        while ((int)effPaints.Length > (int)uVar9)
        {
            EffectPaint part = effPaints[uVar9];
            if (part != null)
            {
                int state;
                int px;
                int py;
                if (part.eMob == null)
                {
                    if (part.eChar != null)
                    {
                        state = part.getImgId();
                        px = part.eChar.cx;
                        py = part.eChar.cy;
                        SmallImage.PaintPartRotated(a, state, px, py, 0, mGraphics.BOTTOM | mGraphics.HCENTER, b);
                    }
                }
                else
                {
                    py = part.eMob.y;
                    if (part.eMob is BigBoss)
                    {
                        py = part.eMob.y - 0x3C;
                    }
                    if (part.eMob is BachTuoc)
                    {
                        py = part.eMob.y - 0x32;
                    }
                    if (part.eMob is BigBoss2)
                    {
                        py = part.eMob.y - 0x28;
                    }
                    state = part.getImgId();
                    px = part.eMob.x;
                    SmallImage.PaintPartRotated(a, state, px, py, 0, mGraphics.BOTTOM | mGraphics.HCENTER, b);
                }
            }
            uVar9 = uVar9 + 1;
        }
    }
    if (-1 < taskEffFrame && effTask != null)
    {
        EffectInfoPaint fp = effTask.arrEfInfo[taskEffFrame];
        SmallImage.PaintPartRotated(a, fp.idImg, cx + fp.dx, cy + fp.dy, 0, mGraphics.VCENTER | mGraphics.HCENTER, b);
    }
    if (eff0Frame < 0 || eff0 == null)
    {
        return;
    }
    EffectInfoPaint fp2 = eff0.arrEfInfo[eff0Frame];
    SmallImage.PaintPartRotated(a, fp2.idImg, cx + fp2.dx, cy + fp2.dy, 0, mGraphics.VCENTER | mGraphics.HCENTER, b);
    return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void updateSkillHook() { }

// RVA: 0x165560 Offset: 0x164160 VA: 0x10165560
public void updateSkillPaint() {
  if (planet != 0) {
    if (planet == 1) {
      legPartId = 0x3b;
      return;
    }
    if (planet != 2) {
      return;
    }
  }
  legPartId = 0x39;
  return;
}

// RVA: 0x169F20 Offset: 0x168B20 VA: 0x10169F20
public void paintHpBar(mGraphics a, int b, int c) {
    int iVar1 = cMaxHP > 0 ? (int)(cHP * 100 / cMaxHP) : 0;
    int iVar2 = iVar1 / 10 + -1;
    iVar1 = 0;
    if (-1 < iVar2)
    {
        iVar1 = iVar2;
    }
    if (9 < iVar1)
    {
        iVar1 = 9;
    }
    a.DrawImageClipFlipped(Mob.imgHP, 0, (9 - iVar1) * 6, 9, 6, 0, b, c, 3);
}

// RVA: 0x1686F0 Offset: 0x1672F0 VA: 0x101686F0
private void paintFrameEffects(mGraphics a) {
    int iVar3 = 0;
    while (true)
    {
        if (fraEff.Size() <= iVar3)
        {
            return;
        }
        Effect eff_arg = (Effect)fraEff.Get(iVar3);
        if (eff_arg != null && 200 < eff_arg.effId)
        {
            eff_arg.Paint(a);
        }
        iVar3 = iVar3 + 1;
    }
}

// RVA: 0x16B450 Offset: 0x16A050 VA: 0x1016B450
public void paintCharFrame(mGraphics a, short[] b, int c, int d, int e, bool f) {
    int state = status;
    int iVar8 = 8;
    int iVar6 = 0x11;
    if (state != 6)
    {
        iVar8 = 0;
        iVar6 = 0;
    }
    if (state == 1)
    {
        iVar8 = 8;
        if (moveStep % 0xF < 5)
        {
            iVar6 = 0x11;
        }
        else
        {
            iVar6 = 0x12;
        }
    }
    else if (state == 2)
    {
        iVar8 = 7;
        if (cf < 4)
        {
            iVar6 = 0x11;
        }
        else
        {
            iVar6 = 0x12;
        }
    }
    else
    {
        if (state == 3 || state == 9)
        {
            iVar8 = 5;
            iVar6 = 0x14;
        }
        if (state == 4)
        {
            iVar8 = 5;
            if (cf == 8)
            {
                iVar6 = 0x10;
            }
            else
            {
                iVar6 = 0x14;
            }
        }
        else if (state == 10)
        {
            if (cf == 8)
            {
                iVar8 = 0;
                iVar6 = 0x17;
            }
            else
            {
                iVar8 = 5;
                iVar6 = 0x16;
            }
        }
    }
    if (0 < isInjure)
    {
        iVar8 = 5;
        iVar6 = 0x12;
    }
    if (skillPaintRandomPaint != null && imgHPtem != null)
    {
        if ((sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly) != null
            && skillPaintIndex < (sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly).Length)
        {
            iVar8 = -1;
            iVar6 = 0x11;
        }
    }
    int cnt = partFrameTick + 1;
    partFrameTick = cnt;
    if (10000 < cnt)
    {
        partFrameTick = 0;
    }
    int biased = partFrameTick + ((partFrameTick >> 0x1F) & 3);
    sbyte frame = (sbyte)(((long)biased >> 2) % b.Length);
    if (!f)
    {
        if (b.Length == 2)
        {
            frame = 1;
        }
        else if (b.Length == 3)
        {
            if (b[1] < 0)
            {
                frame = 1;
            }
            else if (5 < GameCanvas.gameTick % 10)
            {
                frame = 1;
            }
            else
            {
                frame = 2;
            }
        }
    }
    else if (1 < b.Length && (frame == 0 || frame == 1) && status != 1 && status != 6)
    {
        partFrameTick = 0;
        frame = (5 < GameCanvas.gameTick % 10) ? (sbyte)1 : (sbyte)0;
    }
    float scale = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetScale();
    short sVar1 = b[frame];
    int flip;
    if (e == 1)
    {
        iVar8 = -iVar8;
        flip = 0;
    }
    else
    {
        flip = 2;
    }
    if (scale == 0f)
    {
        SmallImage.PaintPart(a, (int)sVar1, c + iVar8, d - iVar6, flip, GraphicsAnchors.anchorCenter);
        return;
    }
    SmallImage.PaintPartRotated(a, (int)sVar1, c + iVar8, d - iVar6, flip, GraphicsAnchors.anchorCenter, scale);
}

// RVA: 0x1667D0 Offset: 0x1653D0 VA: 0x101667D0
public void SetAutoSkill2(SkillPaint a, int b) {
    skillPaintRandomPaint = a;
    Res.outz("set auto skill " + (a == null ? "null" : "ko null"));
    // Evidence: the binary builds "set auto skill " + (a == null ? "null" : "ko null")
    // via String.Concat and passes it to TileMap.ensureLoaded() (VA 0x1014FDD0), whose body
    // is a bare `ret` — the whole debug print is dead. Dropped.
    int id = a.id; // throws NullReferenceException if a == null (binary NRE stub 0x10166c53)
    if (id >= 0 && id <= 6) {
        int num = Res.random_Am(0, id + 4) - 1;
        if (num < 0) num = 0;
        if (num > 6) num = 6;
        SkillPaint[] sks = GameScr.sks; // NRE if null (binary reads [GameScr statics+0x5c]+0x90)
        a = sks[num]; // IndexOutOfRangeException if num >= sks.Length (binary IOR stub 0x10166c58)
    } else if (id >= 14 && id <= 20) {
        int num = Res.random_Am(0, id - 10) - 1;
        if (num < 0) num = 0;
        if (num > 6) num = 6;
        SkillPaint[] sks = GameScr.sks;
        a = sks[num + 14];
    } else if (id >= 28 && id <= 34) {
        int num;
        int @base;
        if (isMonkey == 1) {
            // Binary: random_Am(0, 4) is called (RNG advances) but the result is discarded;
            // offset is forced 0, base is 105, so the selected skill is always sks[105].
            int r = Res.random_Am(0, 4) - 1;
            if (r < 0) r = 0;
            if (r > 6) r = 6;
            num = 0;
            @base = 0x69; // 105
        } else {
            num = Res.random_Am(0, (id - 28) + 4) - 1;
            if (num < 0) num = 0;
            if (num > 6) num = 6;
            @base = 28;
        }
        SkillPaint[] sks = GameScr.sks;
        a = sks[@base + num];
    } else if (id >= 63 && id <= 69) {
        int num = Res.random_Am(0, id - 0x3b) - 1; // id-59
        if (num < 0) num = 0;
        if (num > 6) num = 6;
        SkillPaint[] sks = GameScr.sks;
        a = sks[num + 63];
    } else if (id >= 107 && id <= 109) {
        int num = Res.random_Am(0, id - 0x67) - 1; // id-103
        if (num < 0) num = 0;
        if (num > 6) num = 6;
        SkillPaint[] sks = GameScr.sks;
        a = sks[num + 107];
    }
    // Tail (binary VA 0x101669c0) — runs on EVERY non-throwing path, including the
    // no-match fallthrough (a unchanged). The method's single `ret` is at 0x10166a9b.
    imgHPtem = a;
    sType = b;
    skillPaintIndex = 0;
    skillEffFrame1 = 0;
    skillEffFrame2 = 0;
    skillEffFrame3 = 0;
    skillEffDx0 = 0;
    skillEffDx1 = 0;
    skillEffDx2 = 0;
    skillEffDy0 = 0;
    skillEffDy1 = 0;
    skillEffDy2 = 0;
    eff1 = null;
    eff2 = null;
    arr = null;
    velY = 0;
}
// RVA: 0x1507E0 Offset: 0x14F3E0 VA: 0x101507E0
public void saveLoadPreviousSkill() {
  hasStatusEff2 = 0 != 0;
  statusEffectEnd2 = 0;
  return;
}

// RVA: 0x14FE20 Offset: 0x14EA20 VA: 0x1014FE20
public void spawnFootEffect(int a) {
    if (GameCanvas.lowGraphic)
    {
        return;
    }
    int iVar4;
    int iVar3;
    int uVar6;
    if (a == 1)
    {
        if (level < 9)
        {
            return;
        }
        iVar4 = cx;
        iVar3 = cy;
        uVar6 = 0x13;
        iVar3 = iVar3 + 0x14;
    }
    else if (a == 2)
    {
        if (me && isMonkey == 1)
        {
            return;
        }
        if (!isMoving)
        {
            return;
        }
        int iVar1 = GameCanvas.gameTick;
        if (iVar1 != (iVar1 / 5) * 5)
        {
            return;
        }
        iVar4 = cx;
        iVar3 = cy + 0x23;
        uVar6 = 0x16;
        float hue2 = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
        Effect eff2_arg = new Effect(uVar6, iVar4 - 5, iVar3, 2, 1, -1, hue2);
        EffecMn.addEff(eff2_arg);
        return;
    }
    else if (a == 3)
    {
        if (level < 9)
        {
            return;
        }
        if (5 < returnY - cy)
        {
            return;
        }
        iVar4 = cx;
        iVar3 = returnY;
        uVar6 = 0x13;
        iVar3 = iVar3 + 0x14;
    }
    else
    {
        return;
    }
    float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
    Effect eff_arg = new Effect(uVar6, iVar4 - 5, iVar3, 2, 1, -1, hue);
    EffecMn.addEff(eff_arg);
}

// RVA: 0x172830 Offset: 0x171430 VA: 0x10172830
public static bool IsMainChar(Char a) {
    int iVar2 = GameScr.camX;
    if (a.status != 0xF && a.isInvisiblez == false && iVar2 <= a.cx)
    {
        int uVar1 = GameCanvas.w + iVar2;
        if (a.cx <= uVar1)
        {
            uVar1 = GameScr.camY + 10;
            if (uVar1 <= a.cy)
            {
                iVar2 = GameScr.camY + GameScr.screenHeight;
                return a.cy <= iVar2;
            }
        }
    }
    return false;
}

// RVA: 0x1503F0 Offset: 0x14EFF0 VA: 0x101503F0
public void setPos(short a, short b, sbyte c) {
    Panel num1;
  xPos = a;
  yPos = b;
  isSetPos = 1 != 0;
  typePos = c;
  tpos = 0;
  if (me != false) {
    if (GameCanvas.panel != null) {
      num1 = GameCanvas.panel;
      num1.closePanel();
    }
    if (GameCanvas.panel2 != null) {
      num1 = GameCanvas.panel2;
      num1.closePanel();
    }
  }
  return;
}

// RVA: 0x154680 Offset: 0x153280 VA: 0x10154680
private string text_fzeSource;
public string GetIdText() {
    if (!string.IsNullOrEmpty(text_fze) && string.Equals(text_fzeSource, currStrLevel, StringComparison.Ordinal))
    {
        return text_fze;
    }
    if (string.IsNullOrEmpty(currStrLevel))
    {
        text_fze = string.Empty;
        text_fzeSource = currStrLevel;
        return string.Empty;
    }
    string uVar1 = currStrLevel;
    string iVar5 = currStrLevel;
    if (!uVar1.Contains("["))
    {
        text_fze = iVar5;
        text_fzeSource = currStrLevel;
        return iVar5;
    }
    string[] parts = iVar5.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
    string last = parts.Length > 0 ? parts[parts.Length - 1] : iVar5;
    text_fze = last;
    text_fzeSource = currStrLevel;
    return last;
}

// RVA: 0x150510 Offset: 0x14F110 VA: 0x10150510
public void updateCharDeadFly() {
  isBigForm = 0 != 0;
  Char.isLockKey = 0 != 0;
  dirTick = 0;
  return;
}

// RVA: 0x152D00 Offset: 0x151900 VA: 0x10152D00
public void PaintEffect(mGraphics a, int b, int c, float d) {
    try
    {
    if (ngangEffId == -1)
    {
        return;
    }
    SpritePart anim;
    if (!HasEffect(b))
    {
        if (fraHat_behind_2 == null)
        {
            fraHat_behind_2 = mSystem.getFraImage(string.Concat(strNgang, ngangEffId.ToString()));
            return;
        }
        anim = fraHat_behind_2;
    }
    else
    {
        if (targetDame == null)
        {
            targetDame = mSystem.getFraImage(string.Concat(strNgang, text_fxz, ngangEffId.ToString()));
            return;
        }
        anim = targetDame;
    }
    if (anim == null || anim.frameCount <= 0)
    {
        return;
    }
    int iVar10 = GameCanvas.gameTick;
    iVar10 = iVar10 + ((iVar10 >> 0x1F) & 3);
    int frame = (int)(((long)iVar10 >> 2) % anim.frameCount);
    int[] elem = Char.intArrayArray_fyb[b];
    int dirSign = (cDir == 1) ? 1 : -1;
    int x = cx + elem[0] * dirSign;
    int y = Char.intArrayArray_fyb[b][1] + c;
    anim.PaintTransformed(frame, x, y, (cDir != 1) ? 2 : 0, mGraphics.BOTTOM | mGraphics.HCENTER, a, d);
    }
    catch (Exception)
    {
    }
}

// RVA: 0x172930 Offset: 0x171530 VA: 0x10172930
public void holdChar(Char a) {
    cDir = (cx < a.cx) ? 1 : -1;
    mobHold = a;
    holder = true;
    holdStartTime = TimeUtils.GetCurrentTimeMillis();
    updateCharJump();
    AutoPetModule.instance.CheckPetState(this, a);
}

// RVA: 0x173770 Offset: 0x172370 VA: 0x10173770
public void updateResetPoint() {
    Menu num1;
  if ((me != false) && (npcFocus != null)) {
    num1 = GameCanvas.menu;
    if (num1 != null && num1.showMenu == false) {
      Char.chatPopup = null;
    }
    npcFocus = null;
  }
  return;
}

// RVA: 0x1512C0 Offset: 0x14FEC0 VA: 0x101512C0
private int resolvePartId(int a) {
    uint uVar4 = 0;
    while (true)
    {
        if (Char.intArrayArray_fxj.Length <= (int)uVar4)
        {
            return a;
        }
        int[] elem = Char.intArrayArray_fxj[uVar4];
        if (elem[0] == a)
        {
            break;
        }
        uVar4 = uVar4 + 1;
    }
    int[] arr_arg = Char.intArrayArray_fxj[uVar4];
    int iVar3 = animPhaseTick + ((animPhaseTick >> 0x1F) & 3);
    uint idx = (uint)(((long)iVar3 >> 2) % arr_arg.Length);
    return arr_arg[idx];
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void updateFallHook() { }

// RVA: 0x14EE60 Offset: 0x14DA60 VA: 0x1014EE60
public void updateSkillFall() {
    cHP = cMaxHP;
    cMP = cMaxMP;
    status = 1;
    destY = 0;
    destX = 0;
    moveStep = 0;
    ServerEffect.SpawnOnEntityAlt(0x6D, this, 2);
    GameScr.getNpcTask().center = null;
    GameScr.showSkillShortcuts = true;
    if (me)
    {
        Char.isLockKey = false;
        isActionLocked = false;
    }
}

// RVA: 0x1557B0 Offset: 0x1543B0 VA: 0x101557B0 Slot: 7
public int GetW() {
  return 0x20;
}

// RVA: 0x162670 Offset: 0x161270 VA: 0x10162670
public void updateSkillStand() {
    int iVar3 = mountFrameIdx + 1;
    mountFrameIdx = iVar3;
    if (sbyteArray_fpu.Length + -1 < iVar3)
    {
        mountFrameIdx = 0;
    }
    iVar3 = mountFrameTick + 1;
    mountFrameTick = iVar3;
    if (1000 < iVar3)
    {
        mountFrameTick = 0;
    }
    if (mountPaintTrans && !mountPaintOn)
    {
        mountPaintBaseY = cy;
        if (mountFrontType == 0)
        {
            if (mountPaintStep <= mountPaintX - cx)
            {
                mountPaintX = mountPaintX - mountPaintStep;
                return;
            }
        }
        else
        {
            if (mountFrontType != 2)
            {
                return;
            }
            if (mountPaintStep <= cx - mountPaintX)
            {
                mountPaintX = mountPaintX + mountPaintStep;
                return;
            }
        }
        mountPaintX = cx;
        mountPaintOn = true;
        mountLanded = false;
        return;
    }
    if (!mountPaintOn)
    {
        if (!mountLanded)
        {
            mountPaintX = GameScr.camX - 100;
            mountPaintBaseY = GameScr.camY - 100;
            return;
        }
        if (mountFrontType == 0)
        {
            if (GameScr.camX - 100 < mountPaintX)
            {
                mountPaintX = mountPaintX + -0x14;
                return;
            }
        }
        else
        {
            if (mountFrontType != 2)
            {
                return;
            }
            if (mountPaintX < GameCanvas.w + GameScr.camX + 0x32)
            {
                mountPaintX = mountPaintX + 0x14;
                return;
            }
        }
        mountPaintTrans = false;
        mountPaintOn = false;
        mountLanded = false;
        return;
    }
    if ((status == 0xE || returnY - cy < 0x18) && returnY - cy < 0x18 && !mountLanded)
    {
        mountPaintTrans = false;
        mountPaintOn = false;
        mountLanded = true;
        mountLandDist = 0;
    }
    cf = (4 < moveStep % 0xF) ? 1 : 0;
    mountFrontType = cDir;
    updateMobMe();
    if (mountFrontType < 0)
    {
        mountFrontType = 0;
        mountPaintOffX = -19;
    }
    else if (mountFrontType == 1)
    {
        mountFrontType = 2;
        mountPaintOffX = -31;
        if (hasEventMount)
        {
            mountPaintOffX = -38;
        }
    }
    int uVar2 = -17;
    if (skillPaintRandomPaint != null && imgHPtem != null)
    {
        SkillInfoPaint[] arr_arg = (sType == 0) ? imgHPtem.skillStand : imgHPtem.skillfly;
        if (arr_arg != null)
        {
            uVar2 = -15;
        }
    }
    mountPaintOffY = uVar2;
    mountPaintBaseY = cy;
    mountPaintX = cx;
}

// RVA: 0x173D30 Offset: 0x172930 VA: 0x10173D30
public void updateCharAutoJump() {
    GameScr num1;
  num1 = GameScr.getNpcTask();
  num1.hpAnimActive = 1 != 0;
  num1 = GameScr.getNpcTask();
  num1.hpAnimTick = 0;
  num1 = GameScr.getNpcTask();
  num1.mpAnimActive = 1 != 0;
  num1 = GameScr.getNpcTask();
  num1.mpAnimTick = 0;
  isInjure = 6;
  ServerEffect.SpawnOnEntityAlt(8, this, 1);
  autoJumpReady = 1 != 0;
  autoJumpTick = 0;
  return;
}


// RVA: 0x167820 Offset: 0x166420 VA: 0x10167820 Slot: 10
public virtual void paint(mGraphics a) {
    if (canPaintName)
    {
        return;
    }
    if (((ZoneInfoModule)(object)ZoneInfoModule.instance).IsTrackedBoss(this))
    {
        return;
    }
    if (useAltPaintPos)
    {
        if (!AutoRecallSettings.instance.kb_jho.value || !me)
        {
            paintBodyMain(a);
            return;
        }
    }
    if (hideShadow)
    {
        if (!cmtoChar)
        {
            return;
        }
        GameScr.camDestX = cx - GameScr.halfScreenWidth;
        GameScr.camDestY = cy - GameScr.heightTwoThirds;
        if (GameCanvas.isTouchControl)
        {
            return;
        }
        GameScr.camDestX = GameScr.widthSixth * cDir + GameScr.camDestX;
        return;
    }
    if (!isSelectingSkillUseAlone())
    {
        return;
    }
    if (!me && GameScr.stateFlagA)
    {
        return;
    }
    if (petFollow != null)
    {
        petFollow.paint(a);
    }
    PaintShadow(a);
    if (TileMap.isNoPkMap())
    {
        if (TileMap.mapPixelHeight - 0x30 <= cy)
        {
            return;
        }
    }
    if (holder)
    {
        if ((GameCanvas.gameTick & 1) == 0)
        {
            a.SetGray(0xF6F900);
            if (mobHold != null)
            {
                a.FillRectClipped(cx, cy - ch / 2, mobHold.cx, mobHold.cy - mobHold.ch / 2);
            }
            if (lastNormalSkill != null)
            {
                a.FillRectClipped(cx, cy - ch / 2, lastNormalSkill.x, lastNormalSkill.y - lastNormalSkill.h / 2);
            }
        }
    }
    if (((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).selectedPart < 4)
    {
        setHoldChar(a);
        PaintMount(a);
        int idx = 0;
        while (idx < fraEff.Size())
        {
            Effect eff_arg = (Effect)fraEff.Get(idx);
            if (eff_arg.layer == 0 && (eff_arg.isStand != 0 || status == 1 || status == 6))
            {
                eff_arg.Paint(a);
            }
            idx = idx + 1;
        }
        if (hatBehindId != -1)
        {
            if (fraEffSub == null)
            {
                fraEffSub = mSystem.getFraImage(string.Concat(strHat_behind, hatBehindId.ToString(), "_0"));
            }
            else if (fraEffSub.frameCount > 0)
            {
                int iVar10 = GameCanvas.gameTick;
                iVar10 = iVar10 + ((iVar10 >> 0x1F) & 3);
                int frame = (int)(((long)iVar10 >> 2) % fraEffSub.frameCount);
                int flag_arg = (cDir == 1) ? 0 : 2;
                fraEffSub.Paint(frame, cx, cy + 3, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a);
            }
        }
        int idx2 = 0;
        while (idx2 < fraEff.Size())
        {
            Effect eff_arg = (Effect)fraEff.Get(idx2);
            if (200 < eff_arg.effId)
            {
                eff_arg.Paint(a);
            }
            idx2 = idx2 + 1;
        }
    }
    if (0 < paintPosTimer)
    {
        int zcArg;
        bool doZc = true;
        if ((GameCanvas.gameTick & 1) == 0)
        {
            zcArg = 0x19;
        }
        else if (paintPosTimer < 6)
        {
            doZc = false;
            zcArg = 0;
        }
        else
        {
            zcArg = 7;
        }
        if (doZc)
        {
            paintBodyParts(a, paintPosX, paintPosY, cDir, zcArg, true);
        }
    }
    if (!isSelectingSkillUseAlone() && skillPaintRandomPaint != null && (skillPaintRandomPaint.id < 0x46 || 0x4C < (uint)skillPaintRandomPaint.id) && (skillPaintRandomPaint.id < 0x4D || 0x53 < (uint)skillPaintRandomPaint.id))
    {
        skillPaintIndex = ((sType == 0) ? imgHPtem.skillStand : imgHPtem.skillfly).Length;
        skillPaintRandomPaint = null;
        effPaints = null;
        effTask = null;
        eff0 = null;
        taskEffFrame = -1;
        eff0Frame = -1;
        return;
    }
    if (status == 0xF)
    {
        return;
    }
    if (shortArray_fnv != null)
    {
        if (0 < shortArray_fnv[0])
        {
            return;
        }
    }
    paintNameAboveHead(a);
    if (skillPaintRandomPaint == null || imgHPtem == null)
    {
        paintBodyMain(a);
    }
    else
    {
        if ((sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly) == null
            || (sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly).Length <= skillPaintIndex)
        {
            paintBodyMain(a);
        }
    }
    if (dart != null)
    {
        dart.Paint(a);
    }
    if (skillPaint != null)
    {
        skillPaint.Paint(a);
    }
    paintEffects(a);
    if (3 < ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).selectedPart)
    {
        return;
    }
    paintMountFront(a);
    if (hatBehindId != -1)
    {
        if (fraHat_behind == null)
        {
            fraHat_behind = mSystem.getFraImage(string.Concat(strHat_behind, hatBehindId.ToString(), "_1"));
        }
        else if (fraHat_behind.frameCount > 0)
        {
            int iVar10 = GameCanvas.gameTick;
            iVar10 = iVar10 + ((iVar10 >> 0x1F) & 3);
            int frame = (int)(((long)iVar10 >> 2) % fraHat_behind.frameCount);
            int flag_arg = (cDir == 1) ? 0 : 2;
            fraHat_behind.Paint(frame, cx, cy + 8, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a);
        }
    }
    paintMount1(a);
    PaintHat(a);
    int idx3 = 0;
    while (idx3 < fraEff.Size())
    {
        Effect eff_arg = (Effect)fraEff.Get(idx3);
        if (eff_arg.layer == 1 && (eff_arg.isStand != 0 || status == 1 || status == 6))
        {
            eff_arg.Paint(a);
        }
        idx3 = idx3 + 1;
    }
    paintHandPointer(a);
    return;
}

// RVA: 0x160AC0 Offset: 0x15F6C0 VA: 0x10160AC0
public static int abs(int a) {
  if (a < 1) {
    a = -a;
  }
  return a;
}

// RVA: 0x1645A0 Offset: 0x1631A0 VA: 0x101645A0
public void paintMountFrontScaled(mGraphics a, float b) {
    if (mountPaintX <= GameScr.camX)
    {
        return;
    }
    if (GameCanvas.w + GameScr.camX <= mountPaintX)
    {
        return;
    }
    if (!me)
    {
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            int local = auraEffId - Char.ID_NEW_MOUNT;
            SpritePart anim = mSystem.getFraImage(string.Concat(strEffAura, local.ToString(), "_1"));
            if (anim == null)
            {
                return;
            }
            anim.PaintTransformed((mountFrameTick / 2) % anim.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a, b);
            return;
        }
        if (paintAsMob)
        {
            updateEyeFrame(intArray_fsq);
        }
        else if (hasEventMount)
        {
            a.DrawImageClipScaled(Char.imgEventMount, 0, sbyteArray_fpu[mountFrameIdx] * 0x3C, 0x3C, 0x3C, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
        }
        if (!paintAsMob && !mountPaintOn)
        {
            return;
        }
    }
    else
    {
        if (!mountLanded && !mountPaintTrans && !mountPaintOn)
        {
            return;
        }
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            int local = auraEffId - Char.ID_NEW_MOUNT;
            SpritePart anim = mSystem.getFraImage(string.Concat(strEffAura, local.ToString(), "_1"));
            if (anim == null)
            {
                return;
            }
            anim.PaintTransformed((mountFrameTick / 2) % anim.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a, b);
            return;
        }
        if (paintAsMob)
        {
            updateEyeFrame(intArray_fsq);
        }
        else if (hasEventMount)
        {
            a.DrawImageClipScaled(Char.imgEventMount, 0, sbyteArray_fpu[mountFrameIdx] * 0x3C, 0x3C, 0x3C, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
            return;
        }
    }
    if (paintAsMob)
    {
        if (Mob.arrMobTemplate == null || Mob.arrMobTemplate.Length <= 50)
        {
            return;
        }
        MobTemplate entry = Mob.arrMobTemplate[50];
        if (entry == null || entry.data == null)
        {
            updateEye();
            return;
        }
        int local_8;
        int uVar6;
        if (cDir == 1)
        {
            local_8 = -8;
            uVar6 = 0;
        }
        else
        {
            local_8 = 8;
            uVar6 = 1;
        }
        entry.data.PaintScaled(a, eyeFrame, local_8 + mountPaintX, mountPaintBaseY + 0x23, uVar6, 0, b);
        return;
    }
    Image img;
    if (mountBackType == 0)
    {
        img = isVipMount ? Char.imgMount_TD_VIP : Char.imgMount_TD;
    }
    else if (mountBackType == 1)
    {
        img = isVipMount ? Char.imgMount_NM_1_VIP : Char.imgMount_NM_1;
    }
    else
    {
        return;
    }
    a.DrawImageClipScaled(img, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0, b);
}

// RVA: 0x150050 Offset: 0x14EC50 VA: 0x10150050
private void paintHeadFlag(mGraphics a) {
    int local_8;
    int num1;
    int num2;
    int num5;
    int num7;
    int var3;
    int var4;
    uint var6;
  if (cFlag != '\0') {
    if (cDir == 1) {
      if (cFlag != -1) {
        num1 = cy;
        num2 = ch;
        var3 = flagImgId;
        num5 = cx;
        if (GameCanvas.gameTick % 0x14 < 0xb) {
          num7 = 0;
        }
        else {
          var6 = (uint)(GameCanvas.gameTick & unchecked((int)0x80000003));
          if ((int)var6 < 0) {
            var6 = (uint)((var6 - 1 | unchecked((int)0xfffffffc)) + 1);
          }
          num7 = (int)var6 / 2;
        }
        SmallImage.PaintPart(a, var3, num5 + -10, (num1 - num2) + -0x1e + num7, 2, 0);
      }
    }
    else if (cFlag != -1) {
      num1 = cy;
      num2 = ch;
      var3 = flagImgId;
      var4 = cx;
      if (GameCanvas.gameTick % 0x14 < 0xb) {
        local_8 = 0;
      }
      else {
        var6 = (uint)(GameCanvas.gameTick & unchecked((int)0x80000003));
        if ((int)var6 < 0) {
          var6 = (uint)((var6 - 1 | unchecked((int)0xfffffffc)) + 1);
        }
        local_8 = (int)var6 / 2;
      }
      SmallImage.PaintPart(a, var3, var4, local_8 + -0x1e + (num1 - num2), 0, 0);
      return;
    }
  }
  return;
}

// RVA: 0x156A60 Offset: 0x155660 VA: 0x10156A60
public static Char GetMainChar() {
    Char num1;
    Char var2;
  if (Char.myPet == null) {
    var2 = null; // ALLOC
    var2 = new Char();
    Char.myPet = var2;
    num1 = Char.myPet;
    num1.me = 0 != 0;
  }
  return Char.myPet;
}

// RVA: 0x151CF0 Offset: 0x1508F0 VA: 0x10151CF0
public void PaintAura(mGraphics a) {
    if (hatBehindId != -1)
    {
        if (fraHat_behind != null)
        {
            int flag_arg = 2;
            int iVar9 = GameCanvas.gameTick;
            iVar9 = iVar9 + ((iVar9 >> 0x1F) & 3);
            if (cDir == 1)
            {
                flag_arg = 0;
            }
            if (fraHat_behind.frameCount > 0)
            {
                fraHat_behind.Paint((int)(((long)iVar9 >> 2) % fraHat_behind.frameCount), cx, cy + 8, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a);
            }
            return;
        }
        fraHat_behind = mSystem.getFraImage(string.Concat(strHat_behind, hatBehindId.ToString(), "_1"));
    }
}

// RVA: 0x172910 Offset: 0x171510 VA: 0x10172910
public bool IsFocus() {
  if (cTypePk == '\x04') {
    return true;
  }
  return cTypePk == '\x03';
}

// RVA: 0x173E10 Offset: 0x172A10 VA: 0x10173E10
public void resetFormAndReturn(short a, short b) {
    isMonkey = 0;
    skillCooldownEnd2 = 0;
    isWaitMonkey = false;
    if (me)
    {
        isActionLocked = true;
        int iVar3 = 0;
        while (GameScr.ll_hpz.Size() > iVar3)
        {
            Char elem = (Char)GameScr.ll_hpz.Get(iVar3);
            elem.markCharId2 = -9999;
            iVar3 = iVar3 + 1;
        }
        if (GameCanvas.panel != null)
        {
            if (((Panel)(object)GameCanvas.panel).cp != null)
            {
                ((Panel)(object)GameCanvas.panel).cp = null;
            }
        }
        if (GameCanvas.panel2 != null)
        {
            if (((Panel)(object)GameCanvas.panel2).cp != null)
            {
                ((Panel)(object)GameCanvas.panel2).cp = null;
            }
        }
    }
    destX = a;
    status = 5;
    destY = b;
    moveStep = 0;
    cHP = 0;
    markCharId1 = -9999;
    markCharId2 = -9999;
    if (me && myskill != null)
    {
        SkillTemplate t = myskill.template;
        if (t.type != 0xE)
        {
            skillStateY = false;
            skillStateZ = false;
            isPunchKick = false;
            autoRunning = false;
        }
    }
    cTypePk = 0;
}

// RVA: 0x170B60 Offset: 0x16F760 VA: 0x10170B60
public void paintSkillPaintRotated(mGraphics a, float b) {
    updateTick = 0;
    SkillInfoPaint[] arr_arg = null;
    if (skillPaintRandomPaint != null && imgHPtem != null)
    {
        if (sType != 0)
        {
            arr_arg = imgHPtem.skillfly;
        }
        else
        {
            arr_arg = imgHPtem.skillStand;
        }
    }
    SkillInfoPaint elem = arr_arg[skillPaintIndex];
    cf = elem.status;
    paintBodyMain(a);
    if (cDir == 1)
    {
        if (eff1 != null)
        {
            if (skillEffDx0 == 0)
            {
                skillEffDx0 = elem.e0dx;
            }
            if (skillEffDy0 == 0)
            {
                skillEffDy0 = elem.e0dy;
            }
            EffectInfoPaint part = eff1.arrEfInfo[skillEffFrame1];
            SmallImage.PaintPartRotated(a, part.idImg, skillEffDx0 + part.dx + cx, part.dy + skillEffDy0 + cy, 0, mGraphics.VCENTER | mGraphics.HCENTER, b);
            skillEffFrame1 = skillEffFrame1 + 1;
            if (eff1.arrEfInfo.Length <= skillEffFrame1)
            {
                eff1 = null;
                skillEffDy0 = 0;
                skillEffDx0 = 0;
                skillEffFrame1 = 0;
            }
        }
        if (eff2 != null)
        {
            if (skillEffDx1 == 0)
            {
                skillEffDx1 = elem.e1dx;
            }
            if (skillEffDy1 == 0)
            {
                skillEffDy1 = elem.e1dy;
            }
            EffectInfoPaint part = eff2.arrEfInfo[skillEffFrame2];
            SmallImage.PaintPartRotated(a, part.idImg, skillEffDx1 + part.dx + cx, part.dy + skillEffDy1 + cy, 0, mGraphics.VCENTER | mGraphics.HCENTER, b);
            skillEffFrame2 = skillEffFrame2 + 1;
            if (eff2.arrEfInfo.Length <= skillEffFrame2)
            {
                eff2 = null;
                skillEffDy1 = 0;
                skillEffDx1 = 0;
                skillEffFrame2 = 0;
            }
        }
        if (arr != null)
        {
            if (skillEffDx2 == 0)
            {
                skillEffDx2 = elem.e2dx;
            }
            if (skillEffDy2 == 0)
            {
                skillEffDy2 = elem.e2dy;
            }
            EffectInfoPaint part = arr.arrEfInfo[skillEffFrame3];
            SmallImage.PaintPartRotated(a, part.idImg, skillEffDx2 + part.dx + cx, part.dy + skillEffDy2 + cy, 0, mGraphics.VCENTER | mGraphics.HCENTER, b);
            skillEffFrame3 = skillEffFrame3 + 1;
            if (arr.arrEfInfo.Length <= skillEffFrame3)
            {
                arr = null;
                skillEffFrame3 = 0;
                skillEffDx2 = 0;
                skillEffDy2 = 0;
            }
        }
    }
    else
    {
        if (eff1 != null)
        {
            if (skillEffDx0 == 0)
            {
                skillEffDx0 = elem.e0dx;
            }
            if (skillEffDy0 == 0)
            {
                skillEffDy0 = elem.e0dy;
            }
            EffectInfoPaint part = eff1.arrEfInfo[skillEffFrame1];
            SmallImage.PaintPartRotated(a, part.idImg, (cx - part.dx) - skillEffDx0, part.dy + skillEffDy0 + cy, 2, mGraphics.VCENTER | mGraphics.HCENTER, b);
            skillEffFrame1 = skillEffFrame1 + 1;
            if (eff1.arrEfInfo.Length <= skillEffFrame1)
            {
                eff1 = null;
                skillEffFrame1 = 0;
                skillEffDx0 = 0;
                skillEffDy0 = 0;
            }
        }
        if (eff2 != null)
        {
            if (skillEffDx1 == 0)
            {
                skillEffDx1 = elem.e1dx;
            }
            if (skillEffDy1 == 0)
            {
                skillEffDy1 = elem.e1dy;
            }
            EffectInfoPaint part = eff2.arrEfInfo[skillEffFrame2];
            SmallImage.PaintPartRotated(a, part.idImg, (cx - part.dx) - skillEffDx1, part.dy + skillEffDy1 + cy, 2, mGraphics.VCENTER | mGraphics.HCENTER, b);
            skillEffFrame2 = skillEffFrame2 + 1;
            if (eff2.arrEfInfo.Length <= skillEffFrame2)
            {
                eff2 = null;
                skillEffFrame2 = 0;
                skillEffDx1 = 0;
                skillEffDy1 = 0;
            }
        }
        if (arr != null)
        {
            if (skillEffDx2 == 0)
            {
                skillEffDx2 = elem.e2dx;
            }
            if (skillEffDy2 == 0)
            {
                skillEffDy2 = elem.e2dy;
            }
            EffectInfoPaint part = arr.arrEfInfo[skillEffFrame3];
            SmallImage.PaintPartRotated(a, part.idImg, (cx - part.dx) - skillEffDx2, part.dy + skillEffDy2 + cy, 2, mGraphics.VCENTER | mGraphics.HCENTER, b);
            skillEffFrame3 = skillEffFrame3 + 1;
            if (arr.arrEfInfo.Length <= skillEffFrame3)
            {
                arr = null;
                skillEffFrame3 = 0;
                skillEffDx2 = 0;
                skillEffDy2 = 0;
            }
        }
    }
    skillPaintIndex = skillPaintIndex + 1;
    return;
}

// RVA: 0x1557A0 Offset: 0x1543A0 VA: 0x101557A0 Slot: 5
public int GetY() {
  return cy;
}

// RVA: 0x156790 Offset: 0x155390 VA: 0x10156790
public void setMountInfo(string a, short b, short c, short d) {
    long var1;
  mountPartId = b;
  strMount = a;
  mountPartFrame = c;
  mountRemainTick = d;
  var1 = mSystem.CurrentTimeMillis();
  mountSetTime = var1;
  mountSyncTime = var1;
  return;
}

// RVA: 0x160AE0 Offset: 0x15F6E0 VA: 0x10160AE0
public void hide() {
    searchFocus();
    updateTick = 0;
    isVisible = false;
    if (isResetMove)
    {
        isResetMove = false;
        SoundMn.GetInstance().soundOptionHook();
        ((Service)(object)Service.GetInstance()).sendAction(3);
    }
    spawnFootEffect(3);
    int iVar4 = velX + cx;
    cy = cy + velY;
    cx = iVar4;
    if (cy < 0)
    {
        cy = 0;
        velY = -1;
    }
    int iVar5 = velY + 1;
    velY = iVar5;
    if (0 < iVar5)
    {
        velY = 0;
    }
    if (!me && eProtect != null)
    {
        int d = eProtect.xEnd - iVar4;
        bool done = false;
        if (d < 1)
        {
            if (d < 0)
            {
                if (velX < d)
                {
                    velX = d;
                }
                if (velX < 1)
                {
                    done = true;
                }
            }
        }
        else
        {
            if (d < velX)
            {
                velX = d;
            }
            if (-1 < velX)
            {
                done = true;
            }
        }
        if (!done)
        {
            velX = d;
        }
    }
    int iVar2 = chw;
    if (cDir == 1)
    {
        uint uVar6 = (uint)TileMap.getTileTypeAtPixel(iVar2 + iVar4, cy - 1);
        if ((uVar6 & 4) != 0)
        {
            int ev = TileMap.snapXToTile(chw + cx);
            if (cx <= ev + 0xC)
            {
                int ev2 = TileMap.snapXToTile(chw + cx);
                cx = ev2 - chw;
                velX = 0;
            }
        }
    }
    else
    {
        uint uVar6 = (uint)TileMap.getTileTypeAtPixel(iVar4 - iVar2, cy - 1);
        if ((uVar6 & 8) != 0)
        {
            int ev = TileMap.snapXToTile(cx - chw);
            if (ev + 0xC <= cx)
            {
                int ev2 = TileMap.snapXToTile((cx - chw) + 0x18);
                cx = chw + ev2;
                velX = 0;
            }
        }
    }
    if (velY == 0)
    {
        if (!isAttFly && !me)
        {
            liveFromDead();
        }
        else
        {
            setDefaultWeapon();
        }
    }
    if (me)
    {
        if (!Char.ischangingMap)
        {
            bool skip = false;
            if (((AutoMapEngine)(object)AutoMapEngine.instance).canChangeMap())
            {
                skip = true;
            }
            else if (!isInWaypointZone())
            {
                skip = true;
            }
            if (!skip)
            {
                ((Service)(object)Service.GetInstance()).petInfo();
                if (!TileMap.isSpawnMap())
                {
                    ((Service)(object)Service.GetInstance()).getMapOffline();
                }
                else
                {
                    Char.ischangingMap = true;
                    ((Service)(object)Service.GetInstance()).androidPack();
                }
                Char.isLockKey = true;
                Char.ischangingMap = true;
                GameCanvas.updateBG();
                GameCanvas.clearKeyPressed();
                TopNotifyBanner.Start();
                return;
            }
        }
    }
    if (status != 0x10)
    {
        int j = ch;
        bool cVar3 = TileMap.hasTileFlag(cx, (cy - j) + 0x18, 0x2000);
        if (cVar3 || cy < 0)
        {
            status = 4;
            moveStep = 0;
            destX = 0;
            velY = 1;
            actionDelay = 0;
            if (cy < 0)
            {
                cy = 0;
            }
            cy = TileMap.snapYToTile(cy + 0x19);
            GameCanvas.updateBG();
        }
    }
    if (destY < 0)
    {
        destY = destY + 1;
    }
    cf = 7;
    if (!me && eProtect != null && cy < eProtect.yEnd)
    {
        liveFromDead();
    }
}

// RVA: 0x1509D0 Offset: 0x14F5D0 VA: 0x101509D0
public void AddEffect(Effect a) {
    int iVar1 = a.effId;
    for (int iVar4 = 0; iVar4 < fraEff.Size(); iVar4++)
    {
        Effect eff_arg = (Effect)fraEff.Get(iVar4);
        if (eff_arg.effId == iVar1)
        {
            fraEff.addElement(eff_arg);
            break;
        }
    }
    fraEff.Add(a);
}

// RVA: 0x16FFE0 Offset: 0x16EBE0 VA: 0x1016FFE0
public void paintSkillPaint(mGraphics a) {
    float ch_arg = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetChannel(GetPoint());
    if (ch_arg != 0f)
    {
        paintSkillPaintRotated(a, ch_arg);
        return;
    }
    updateTick = 0;
    SkillInfoPaint[] arr_arg = null;
    if (skillPaintRandomPaint != null && imgHPtem != null)
    {
        arr_arg = (sType == 0) ? imgHPtem.skillStand : imgHPtem.skillfly;
    }
    SkillInfoPaint elem = arr_arg[skillPaintIndex];
    cf = elem.status;
    paintBodyMain(a);
    if (cDir == 1)
    {
        if (eff1 != null)
        {
            if (skillEffDx0 == 0)
            {
                skillEffDx0 = elem.e0dx;
            }
            if (skillEffDy0 == 0)
            {
                skillEffDy0 = elem.e0dy;
            }
            EffectInfoPaint part = eff1.arrEfInfo[skillEffFrame1];
            SmallImage.PaintPart(a, part.idImg, skillEffDx0 + part.dx + cx, part.dy + skillEffDy0 + cy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            skillEffFrame1 = skillEffFrame1 + 1;
            if (eff1.arrEfInfo.Length <= skillEffFrame1)
            {
                eff1 = null;
                skillEffDy0 = 0;
                skillEffDx0 = 0;
                skillEffFrame1 = 0;
            }
        }
        if (eff2 != null)
        {
            if (skillEffDx1 == 0)
            {
                skillEffDx1 = elem.e1dx;
            }
            if (skillEffDy1 == 0)
            {
                skillEffDy1 = elem.e1dy;
            }
            EffectInfoPaint part = eff2.arrEfInfo[skillEffFrame2];
            SmallImage.PaintPart(a, part.idImg, skillEffDx1 + part.dx + cx, part.dy + skillEffDy1 + cy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            skillEffFrame2 = skillEffFrame2 + 1;
            if (eff2.arrEfInfo.Length <= skillEffFrame2)
            {
                eff2 = null;
                skillEffDy1 = 0;
                skillEffDx1 = 0;
                skillEffFrame2 = 0;
            }
        }
        if (arr != null)
        {
            if (skillEffDx2 == 0)
            {
                skillEffDx2 = elem.e2dx;
            }
            if (skillEffDy2 == 0)
            {
                skillEffDy2 = elem.e2dy;
            }
            EffectInfoPaint part = arr.arrEfInfo[skillEffFrame3];
            SmallImage.PaintPart(a, part.idImg, skillEffDx2 + part.dx + cx, part.dy + skillEffDy2 + cy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            skillEffFrame3 = skillEffFrame3 + 1;
            if (arr.arrEfInfo.Length <= skillEffFrame3)
            {
                arr = null;
                skillEffFrame3 = 0;
                skillEffDx2 = 0;
                skillEffDy2 = 0;
            }
        }
    }
    else
    {
        if (eff1 != null)
        {
            if (skillEffDx0 == 0)
            {
                skillEffDx0 = elem.e0dx;
            }
            if (skillEffDy0 == 0)
            {
                skillEffDy0 = elem.e0dy;
            }
            EffectInfoPaint part = eff1.arrEfInfo[skillEffFrame1];
            SmallImage.PaintPart(a, part.idImg, (cx - part.dx) - skillEffDx0, part.dy + skillEffDy0 + cy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
            skillEffFrame1 = skillEffFrame1 + 1;
            if (eff1.arrEfInfo.Length <= skillEffFrame1)
            {
                eff1 = null;
                skillEffFrame1 = 0;
                skillEffDx0 = 0;
                skillEffDy0 = 0;
            }
        }
        if (eff2 != null)
        {
            if (skillEffDx1 == 0)
            {
                skillEffDx1 = elem.e1dx;
            }
            if (skillEffDy1 == 0)
            {
                skillEffDy1 = elem.e1dy;
            }
            EffectInfoPaint part = eff2.arrEfInfo[skillEffFrame2];
            SmallImage.PaintPart(a, part.idImg, (cx - part.dx) - skillEffDx1, part.dy + skillEffDy1 + cy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
            skillEffFrame2 = skillEffFrame2 + 1;
            if (eff2.arrEfInfo.Length <= skillEffFrame2)
            {
                eff2 = null;
                skillEffFrame2 = 0;
                skillEffDx1 = 0;
                skillEffDy1 = 0;
            }
        }
        if (arr != null)
        {
            if (skillEffDx2 == 0)
            {
                skillEffDx2 = elem.e2dx;
            }
            if (skillEffDy2 == 0)
            {
                skillEffDy2 = elem.e2dy;
            }
            EffectInfoPaint part = arr.arrEfInfo[skillEffFrame3];
            SmallImage.PaintPart(a, part.idImg, (cx - part.dx) - skillEffDx2, part.dy + skillEffDy2 + cy, 2, mGraphics.VCENTER | mGraphics.HCENTER);
            skillEffFrame3 = skillEffFrame3 + 1;
            if (arr.arrEfInfo.Length <= skillEffFrame3)
            {
                arr = null;
                skillEffFrame3 = 0;
                skillEffDx2 = 0;
                skillEffDy2 = 0;
            }
        }
    }
    skillPaintIndex = skillPaintIndex + 1;
    return;
}

// RVA: 0x166350 Offset: 0x164F50 VA: 0x10166350
public void show() {
    if (me && isVisible)
    {
        GameScr.getNpcTask().autoFireState = 0;
        return;
    }
    long now = mSystem.CurrentTimeMillis();
    if (me)
    {
        long lVar5 = myskill.GetCooldownDuration();
        if (now - myskill.lastTimeUseThisSkill < lVar5)
        {
            myskill.paintCanNotUseSkill = true;
            return;
        }
    }
    if (myskill.template.type == 10)
    {
        startFlagTimer(false);
    }
    if (myskill.template.type == 11)
    {
        startFlagTimer(true);
    }
}

// RVA: 0x156B90 Offset: 0x155790 VA: 0x10156B90
public void setAutoJump() {
    try
    {
    MyVector vec = new MyVector();
    uint uVar9 = 0;
    while ((int)arrItemBox.Length > (int)uVar9)
    {
        Item item = arrItemBox[uVar9];
        if (item != null)
        {
            if (item.template.isUpToUp && !item.isExpires)
            {
                vec.Add(item);
            }
        }
        uVar9 = uVar9 + 1;
    }
    int j = 0;
    while (vec.Size() > j)
    {
        Item cur = (Item)vec.Get(j);
        if (cur != null)
        {
            int k = j + 1;
            while (vec.Size() > k)
            {
                Item other = (Item)vec.Get(k);
                if (other != null)
                {
                    if (object.ReferenceEquals(cur.template, other.template) && cur.isLock == other.isLock)
                    {
                        cur.quantity = cur.quantity + other.quantity;
                        arrItemBox[other.indexUI] = null;
                        vec.insertElementAt(null, k);
                    }
                }
                k = k + 1;
            }
        }
        j = j + 1;
    }
    uVar9 = 0;
    while ((int)arrItemBox.Length > (int)uVar9)
    {
        if (arrItemBox[uVar9] != null)
        {
            for (uint uVar10 = 0; (int)uVar10 <= (int)uVar9; uVar10 = uVar10 + 1)
            {
                if (arrItemBox[uVar10] == null)
                {
                    Item mv = arrItemBox[uVar9];
                    arrItemBox[uVar10] = mv;
                    mv.indexUI = (int)uVar10;
                    arrItemBox[uVar9] = null;
                    break;
                }
            }
        }
        uVar9 = uVar9 + 1;
    }
    }
    catch (Exception)
    {
        mSystem.println("Char.boxSort()");
    }
}

// RVA: 0x1516C0 Offset: 0x1502C0 VA: 0x101516C0
public void PaintHat(mGraphics a) {
    if (me && !Char.isPaintAura)
    {
        return;
    }
    if (setItemEffId < 0)
    {
        return;
    }
    if (status != 1 && status != 6)
    {
        hatPhase1 = true;
        hatPhase2 = true;
        hatPaintEndTime = mSystem.CurrentTimeMillis() + 0x5DC;
        return;
    }
    if (((Panel)(object)GameCanvas.panel).isShow)
    {
        return;
    }
    if (GameCanvas.lowGraphic)
    {
        return;
    }
    bool bVar4 = false;
    if (mSystem.CurrentTimeMillis() - hatPaintEndTime > -1000 && hatPhase1)
    {
        bVar4 = true;
        hatPhase1 = false;
    }
    bool doBlock = false;
    if (mSystem.CurrentTimeMillis() - hatPaintEndTime >= -499 && hatPhase2)
    {
        hatPhase2 = false;
        doBlock = true;
    }
    else if (bVar4)
    {
        doBlock = true;
    }
    if (doBlock)
    {
        GameCanvas.Instance().startDust(-1, cx + 8, cy);
        GameCanvas.Instance().startDust(1, cx - 8, cy);
        spawnFootEffect(1);
    }
    if (mSystem.CurrentTimeMillis() > hatPaintEndTime)
    {
        SpritePart anim = mSystem.getFraImage(string.Concat(strEff_Set_Item, setItemEffId.ToString(), "_1"));
        if (anim != null && anim.frameCount > 0)
        {
            float alpha = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetAlpha();
            int iVar9 = GameCanvas.gameTick;
            iVar9 = iVar9 + ((iVar9 >> 0x1F) & 3);
            int frame = (int)(((long)iVar9 >> 2) % anim.frameCount);
            int flag_arg = (cDir == 1) ? 0 : 2;
            if (alpha == 0.0f)
            {
                anim.Paint(frame, cx, cy + 2, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a);
                return;
            }
            anim.PaintTransformed(frame, cx, cy + 2, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a, alpha);
        }
    }
}

// RVA: 0x165540 Offset: 0x164140 VA: 0x10165540
public void updateCharStand() {
  if (planet == 0) {
    performTimer = 0;
  }
  return;
}

// RVA: 0x160450 Offset: 0x15F050 VA: 0x10160450
public void updateSuperEff() {
    if (GameScr.camX <= cx && cx <= GameCanvas.w + GameScr.camX)
    {
        if (isMonkey == 0)
        {
            SoundMn.GetInstance().playMoveSound(getPaintScale());
        }
        else
        {
            SoundMn.GetInstance().playKiSound(getPaintScale());
        }
    }
    updateTick = 0;
    isVisible = false;
    if (isResetMove)
    {
        isResetMove = false;
        SoundMn.GetInstance().soundOptionHook();
        ((Service)(object)Service.GetInstance()).sendAction(3);
    }
    int local_c = 0;
    if (!me && eProtect != null)
    {
        int d = cx - eProtect.xEnd;
        local_c = eProtect.xEnd - cx;
        if (0 < d)
        {
            local_c = d;
        }
    }
    moveStep = moveStep + 1;
    if (9 < moveStep)
    {
        moveStep = 0;
        superEffTick = 0;
    }
    cf = (moveStep >> 1) + 2;
    uint uVar8 = (uint)TileMap.getTileTypeAtPixel(cx, cy - 1);
    int step = velX;
    if ((uVar8 & 0x40) != 0)
    {
        step = step >> 1;
    }
    cx = step + cx;
    if (cDir == 1)
    {
        bool cVar5 = TileMap.hasTileFlag(chw + cx, cy - chh, 4);
        if (cVar5)
        {
            if (!me)
            {
                liveFromDead();
            }
            else
            {
                velX = 0;
                cx = TileMap.snapXToTile(chw + cx) - chw;
            }
        }
    }
    else
    {
        bool cVar5 = TileMap.hasTileFlag((cx - chw) + -1, cy - chh, 8);
        if (cVar5)
        {
            if (!me)
            {
                liveFromDead();
            }
            else
            {
                velX = 0;
                int ev = TileMap.snapXToTile((cx - chw) + -1);
                cx = TileMap.size + chw + ev;
            }
        }
    }
    if (me)
    {
        int v = velX;
        if (v < 1)
        {
            if (v < 0)
            {
                velX = velX + 1;
            }
            else
            {
                if (cx != anchorX)
                {
                    ((Service)(object)Service.GetInstance()).petInfo();
                }
                status = 1;
                superEffTick = 0;
            }
        }
        else
        {
            velX = v - 1;
        }
    }
    uint uVar8b = (uint)TileMap.getTileTypeAtPixel(cx, cy);
    if ((uVar8b & 2) == 0)
    {
        if (!me)
        {
            status = 6;
            destY = 0;
            velX = 0;
            velY = 0;
            moveStep = 0;
        }
        else
        {
            if (cx != anchorX || cy != anchorY)
            {
                ((Service)(object)Service.GetInstance()).petInfo();
            }
            cf = 7;
            status = 4;
            actionDelay = 0;
            velX = cDir * 3;
        }
        destX = 0;
    }
    if (!me && eProtect != null)
    {
        int d = cx - eProtect.xEnd;
        int ad = eProtect.xEnd - cx;
        if (0 < d)
        {
            ad = d;
        }
        if (local_c < ad)
        {
            liveFromDead();
        }
    }
    GameCanvas.instance.startDust(cDir, cx + cDir * -8, cy);
    spawnFootEffect(2);
    return;
}

// RVA: 0x1531D0 Offset: 0x151DD0 VA: 0x101531D0
public bool HasEffect(int a) {
  if (((((a != 2) && (a != 3)) && (a != 4)) && ((((a != 5 && (a != 6)) && ((a != 9 && ((a != 10 && (a != 0xd)))))) && (a != 0xe)))) && ((((a != 0xf && (a != 0x10)) && (a != 0x1a)) && ((a != 0x1b && (a != 0x1c)))))) {
    return a == 0x1d;
  }
  return true;
}

// RVA: 0x1513C0 Offset: 0x14FFC0 VA: 0x101513C0
public void PaintMount(mGraphics a) {
    if (me && !Char.isPaintAura)
    {
        return;
    }
    if (-1 < setItemEffId && (status == 1 || status == 6))
    {
        if (!((Panel)(object)GameCanvas.panel).isShow)
        {
            if (mSystem.CurrentTimeMillis() > hatPaintEndTime)
            {
                SpritePart anim = mSystem.getFraImage(string.Concat(strEff_Set_Item, setItemEffId.ToString(), "_0"));
                if (anim != null && anim.frameCount > 0)
                {
                    float alpha = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetAlpha();
                    int iVar9 = GameCanvas.gameTick;
                    iVar9 = iVar9 + ((iVar9 >> 0x1F) & 3);
                    int frame = (int)(((long)iVar9 >> 2) % anim.frameCount);
                    int flag_arg = (cDir != 1) ? 2 : 0;
                    if (alpha == 0.0f)
                    {
                        anim.Paint(frame, cx, cy, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a);
                        return;
                    }
                    anim.PaintTransformed(frame, cx, cy, flag_arg, mGraphics.BOTTOM | mGraphics.HCENTER, a, alpha);
                }
            }
        }
    }
}

// RVA: 0x154080 Offset: 0x152C80 VA: 0x10154080
public void updateCharRun() {
    if (skillStructMode == 0)
    {
        if (isFly && runFrameIdx < 0x14)
        {
            cy = cy + -3;
            velY = -3;
        }
        byte[] arr_arg = byteArray_fym;
        if (arr_arg.Length == 1)
        {
            cf = arr_arg[0];
            runFrameIdx = runFrameIdx + 1;
            return;
        }
        if (arr_arg.Length + -1 < runFrameIdx)
        {
            cf = arr_arg[arr_arg.Length - 1];
            runFrameIdx = runFrameIdx + 1;
            return;
        }
        cf = arr_arg[runFrameIdx];
        runFrameIdx = runFrameIdx + 1;
        return;
    }
    if (skillStructMode == 1)
    {
        byte[] arr_arg = byteArray_fyn;
        int uVar7 = runFrameIdx % arr_arg.Length;
        cf = arr_arg[uVar7];
        if (mSystem.CurrentTimeMillis() > runEndTime)
        {
            SetSkillStruct(2, 0, null, 0, 0, 0, null, 0);
        }
        int iVar8 = runFrameIdx;
        if (iVar8 == (iVar8 / 5) * 5)
        {
            GameScr.shakeTicks = 5;
        }
        if (typeFrame == 1 && runFrameIdx < 10)
        {
            bool cVar6 = TileMap.hasTileFlag(cx - (chw + 1) * cDir, cy, (cDir == 1) ? 8 : 4);
            if (!cVar6)
            {
                cx = cx - cDir;
                runFrameIdx = runFrameIdx + 1;
                return;
            }
        }
        runFrameIdx = runFrameIdx + 1;
        return;
    }
    if (skillStructMode != 2)
    {
        runFrameIdx = runFrameIdx + 1;
        return;
    }
    byte[] arr2 = byteArray_fyo;
    byte bVar5;
    if (arr2.Length == 1)
    {
        bVar5 = arr2[0];
    }
    else if (arr2.Length + -1 < runFrameIdx)
    {
        bVar5 = arr2[arr2.Length - 1];
    }
    else
    {
        bVar5 = arr2[runFrameIdx];
    }
    cf = bVar5;
    if (isFly)
    {
        velY = 0;
        velX = 0;
        status = 4;
    }
    isPaintNewSkill = false;
    runFrameIdx = runFrameIdx + 1;
}

// RVA: 0x153D00 Offset: 0x152900 VA: 0x10153D00
public void SetSkillStruct(int a, short b, SpriteEffect c, short d, short e, sbyte f, SpriteEffect[] g, sbyte h) {
    skillStructMode = a;
    skillStructType = b;
    runFrameIdx = 0;
    fraDanhHieu = c;
    typePaint = f;
    skillStructParam = e;
    runEndTime = mSystem.CurrentTimeMillis() + (int)d;
    typeItem = h;
    if (skillStructMode == 1)
    {
        if (skillStructType == 0x18)
        {
            float ch_arg = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetChannel(b);
            GameScr.SpawnEffectOn(0x12, 1, f, this, null, 3, d, 0, ch_arg);
            SpriteEffect uVar1 = fraDanhHieu;
            ch_arg = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetChannel(b);
            GameScr.SpawnEffectOn(0x18, 0, f, this, uVar1, 1, d, e, ch_arg);
        }
        if (skillStructType == 0x19)
        {
            float ch_arg = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetChannel(b);
            GameScr.SpawnEffectOn(0x13, 0, f, this, null, 3, d, 0, ch_arg);
            SpriteEffect uVar1 = fraDanhHieu;
            ch_arg = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetChannel(b);
            GameScr.SpawnEffectOn(0x19, 0, f, this, uVar1, 1, d, e, ch_arg);
        }
        if (skillStructType == 0x1A)
        {
            float ch_arg = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetChannel(b);
            GameScr.SpawnEffectOn(0x14, 0, f, this, null, 3, d, 0, ch_arg);
            {
            int uVar1 = c.x;
            int uVar2 = c.y;
            ch_arg = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetChannel(b);
            GameScr.SpawnEffect(0x1A, h, f, uVar1, uVar2, 1, 0, d, g, ch_arg);
            return;
            }
        }
    }
}

// RVA: 0x14B040 Offset: 0x149C40 VA: 0x1014B040
static Char() {
    ID_NEW_MOUNT = 30000;
    imgMount_TD = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi10.png");
    imgMount_NM = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi20.png");
    imgMount_NM_1 = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi21.png");
    imgMount_XD = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi30.png");
    imgMount_TD_VIP = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi11.png");
    imgMount_NM_VIP = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi22.png");
    imgMount_NM_1_VIP = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi23.png");
    imgMount_XD_VIP = GameCanvas.LoadImage("/mainImage/myTexture2dthucuoi31.png");
    imgEventMount = GameCanvas.LoadImage("/mainImage/myTexture2drong.png");
    imgEventMountWing = GameCanvas.LoadImage("/mainImage/myTexture2dcanhrong.png");
    intArrayArrayArray_fqp = new int[][][] {
        new int[][] { new int[] { 0, -13, 34 }, new int[] { 1, -8, 10 }, new int[] { 1, -9, 16 }, new int[] { 1, -9, 45 } },
        new int[][] { new int[] { 0, -13, 35 }, new int[] { 1, -8, 10 }, new int[] { 1, -9, 17 }, new int[] { 1, -9, 46 } },
        new int[][] { new int[] { 1, -10, 33 }, new int[] { 2, -10, 11 }, new int[] { 2, -8, 16 }, new int[] { 1, -12, 49 } },
        new int[][] { new int[] { 1, -10, 32 }, new int[] { 3, -12, 10 }, new int[] { 3, -11, 15 }, new int[] { 1, -13, 47 } },
        new int[][] { new int[] { 1, -10, 34 }, new int[] { 4, -8, 11 }, new int[] { 4, -7, 17 }, new int[] { 1, -12, 47 } },
        new int[][] { new int[] { 1, -10, 34 }, new int[] { 5, -12, 11 }, new int[] { 5, -9, 17 }, new int[] { 1, -13, 49 } },
        new int[][] { new int[] { 1, -10, 33 }, new int[] { 6, -10, 10 }, new int[] { 6, -8, 16 }, new int[] { 1, -12, 47 } },
        new int[][] { new int[] { 0, -9, 36 }, new int[] { 7, -5, 17 }, new int[] { 7, -11, 25 }, new int[] { 1, -8, 49 } },
        new int[][] { new int[] { 0, -7, 35 }, new int[] { 0, -18, 22 }, new int[] { 7, -10, 25 }, new int[] { 1, -7, 48 } },
        new int[][] { new int[] { 1, -11, 35 }, new int[] { 10, -3, 25 }, new int[] { 12, -10, 26 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -11, 37 }, new int[] { 11, -3, 25 }, new int[] { 12, -11, 27 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -14, 34 }, new int[] { 12, -8, 21 }, new int[] { 9, -7, 31 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -12, 35 }, new int[] { 8, -5, 14 }, new int[] { 8, -15, 29 }, new int[] { 1, -9, 49 } },
        new int[][] { new int[] { 1, -9, 34 }, new int[] { 9, -12, 9 }, new int[] { 10, -7, 19 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -13, 34 }, new int[] { 9, -12, 9 }, new int[] { 11, -10, 19 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -8, 32 }, new int[] { 9, -12, 9 }, new int[] { 2, -6, 15 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -8, 32 }, new int[] { 9, -12, 9 }, new int[] { 13, -12, 16 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -10, 31 }, new int[] { 9, -12, 9 }, new int[] { 7, -13, 20 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -11, 32 }, new int[] { 9, -12, 9 }, new int[] { 8, -15, 26 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -9, 33 }, new int[] { 9, -12, 9 }, new int[] { 14, -8, 18 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -11, 33 }, new int[] { 9, -12, 9 }, new int[] { 15, -6, 19 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -16, 31 }, new int[] { 9, -12, 9 }, new int[] { 9, -8, 28 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -14, 34 }, new int[] { 1, -8, 10 }, new int[] { 8, -16, 28 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -8, 36 }, new int[] { 7, -5, 17 }, new int[] { 0, -5, 25 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -9, 31 }, new int[] { 9, -12, 9 }, new int[] { 0, -6, 20 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 2, -9, 36 }, new int[] { 13, -5, 17 }, new int[] { 16, -11, 25 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -9, 34 }, new int[] { 8, -5, 13 }, new int[] { 10, -7, 19 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -13, 34 }, new int[] { 8, -5, 13 }, new int[] { 11, -10, 19 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -8, 32 }, new int[] { 8, -5, 13 }, new int[] { 2, -6, 15 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 1, -8, 32 }, new int[] { 8, -5, 13 }, new int[] { 13, -12, 16 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -9, 33 }, new int[] { 8, -5, 13 }, new int[] { 14, -8, 18 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -11, 33 }, new int[] { 8, -5, 13 }, new int[] { 15, -6, 19 }, new int[] { 0, 0, 0 } },
        new int[][] { new int[] { 0, -16, 32 }, new int[] { 8, -5, 13 }, new int[] { 9, -8, 29 }, new int[] { 0, 0, 0 } }
    };
    intArray_fqq = new int[] { -2, -6, 22, 21, 19, 22, 10, -2, -2, 5, 19 };
    intArray_fqr = new int[] { 9, 22, 25, 17, 26, 37, 36, 49, 50, 52, 36 };
    stringArrayArray_frg = new string[][] { new string[] { "1", "1", "chiêu 1", "0" }, new string[] { "2", "2", "chiêu 2", "5" } };
    intArrayArray_frh = new int[][] {
        new int[] { 1, 0, 1, 1000, 40, 1, 0, 20, 0, 0, 0, 0 },
        new int[] { 2, 1, 10, 1000, 100, 1, 0, 40, 0, 0, 0, 0 },
        new int[] { 2, 2, 11, 800, 100, 1, 0, 45, 0, 0, 0, 0 },
        new int[] { 2, 3, 12, 600, 100, 1, 0, 50, 0, 0, 0, 0 },
        new int[] { 2, 4, 13, 500, 100, 1, 0, 55, 0, 0, 0, 0 },
        new int[] { 3, 1, 14, 500, 100, 1, 0, 60, 0, 0, 0, 0 },
        new int[] { 3, 2, 14, 500, 100, 1, 0, 60, 0, 0, 0, 0 },
        new int[] { 3, 3, 14, 500, 100, 1, 0, 60, 0, 0, 0, 0 },
        new int[] { 3, 4, 14, 500, 100, 1, 0, 60, 0, 0, 0, 0 },
        new int[] { 3, 5, 14, 500, 100, 1, 0, 60, 0, 0, 0, 0 }
    };
    isManualFocus = false;
    intArrayArray_fxj = new int[][] {
        new int[] { 542, 543 }
    };
    isPaintAura = true;
    isPaintAura2 = true;
    intArrayArray_fyb = new int[][] {
        new int[] { 5, -7 },
        new int[] { 5, -7 },
        new int[] { 5, -8 },
        new int[] { 5, -7 },
        new int[] { 5, -6 },
        new int[] { 5, -8 },
        new int[] { 5, -7 },
        new int[] { 9, 0 },
        new int[] { 11, 1 },
        new int[] { 4, 0 },
        new int[] { 4, -1 },
        new int[] { 4, 8 },
        new int[] { 6, 5 },
        new int[] { 6, -6 },
        new int[] { 2, -5 },
        new int[] { 7, -8 },
        new int[] { 7, -6 },
        new int[] { 8, 0 },
        new int[] { 7, 5 },
        new int[] { 9, -7 },
        new int[] { 7, -3 },
        new int[] { 2, 8 },
        new int[] { 4, 5 },
        new int[] { 10, -5 },
        new int[] { 9, -5 },
        new int[] { 9, -5 },
        new int[] { 6, -6 },
        new int[] { 2, -5 },
        new int[] { 7, -8 },
        new int[] { 7, -6 },
        new int[] { 9, -7 },
        new int[] { 7, -3 }
    };
    shortArray_fyc = new short[0];
}

// RVA: 0x150D80 Offset: 0x14F980 VA: 0x10150D80
public void stop() {
    for (int iVar3 = 0; iVar3 < fraEff.Size(); iVar3++)
    {
        Effect eff_arg = (Effect)fraEff.Get(iVar3);
        eff_arg.getFrameKhangia();
    }
}

// RVA: 0x154870 Offset: 0x153470 VA: 0x10154870
public void updateCharJump() {
    try
    {
    if (me)
    {
        Skill s = GetSkill(0x17);
        long t = TimeUtils.GetCurrentTimeMillis();
        if (s == null)
        {
            t = t + 35000;
        }
        else
        {
            t = (long)s.point * 5000 + t;
        }
        jumpStartTime = t;
    }
    }
    catch
    {
        jumpStartTime = TimeUtils.GetCurrentTimeMillis() + 35000;
    }
}

// RVA: 0x154970 Offset: 0x153570 VA: 0x10154970
public long GetTime() {
    try
    {
    Skill s = GetSkill(0x13);
    if (s != null)
    {
        long lVar1 = TimeUtils.GetCurrentTimeMillis();
        return (long)s.point * 5000 + lVar1 + 10000;
    }
    return 15000;
    }
    catch
    {
        return 15000;
    }
}

// RVA: 0x163C40 Offset: 0x162840 VA: 0x10163C40
public void paintMountFront(mGraphics a) {
    if (mountPaintX <= GameScr.camX)
    {
        return;
    }
    if (GameCanvas.w + GameScr.camX <= mountPaintX)
    {
        return;
    }
    float b = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetBrightness();
    if (0.0f < b)
    {
        paintMountFrontScaled(a, b);
        return;
    }
    if (!me)
    {
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            SpritePart sp = mSystem.getFraImage(strEffAura + (auraEffId - Char.ID_NEW_MOUNT).ToString() + "_1");
            if (sp == null)
            {
                return;
            }
            sp.Paint((mountFrameTick / 2) % sp.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a);
            return;
        }
        if (paintAsMob)
        {
            updateEyeFrame(intArray_fsq);
        }
        else if (hasEventMount)
        {
            a.DrawImageClipFlipped(Char.imgEventMount, 0, sbyteArray_fpu[mountFrameIdx] * 0x3C, 0x3C, 0x3C, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
        }
        if (!paintAsMob && !mountPaintOn)
        {
            return;
        }
    }
    else
    {
        if (!mountLanded && !mountPaintTrans && !mountPaintOn)
        {
            return;
        }
        if (Char.ID_NEW_MOUNT <= auraEffId)
        {
            SpritePart sp = mSystem.getFraImage(strEffAura + (auraEffId - Char.ID_NEW_MOUNT).ToString() + "_1");
            if (sp == null)
            {
                return;
            }
            sp.Paint((mountFrameTick / 2) % sp.frameCount, mountPaintX, bobOffsetY + mountPaintBaseY, mountFrontType, 3, a);
            return;
        }
        if (paintAsMob)
        {
            updateEyeFrame(intArray_fsq);
        }
        else if (hasEventMount)
        {
            a.DrawImageClipFlipped(Char.imgEventMount, 0, sbyteArray_fpu[mountFrameIdx] * 0x3C, 0x3C, 0x3C, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
            return;
        }
    }
    if (paintAsMob)
    {
        if (Mob.arrMobTemplate == null || Mob.arrMobTemplate.Length <= 50 || Mob.arrMobTemplate[50] == null || Mob.arrMobTemplate[50].data == null)
        {
            updateEye();
            return;
        }
        int xOff;
        int dir;
        if (cDir == 1)
        {
            xOff = -8;
            dir = 0;
        }
        else
        {
            xOff = 8;
            dir = 1;
        }
        Mob.arrMobTemplate[50].data.Paint(a, eyeFrame, xOff + mountPaintX, mountPaintBaseY + 35, dir, 0);
        return;
    }
    Image img;
    if (mountBackType == 0)
    {
        if (!isVipMount)
        {
            img = Char.imgMount_TD;
        }
        else
        {
            img = Char.imgMount_TD_VIP;
        }
    }
    else
    {
        if (mountBackType != 1)
        {
            return;
        }
        if (!isVipMount)
        {
            img = Char.imgMount_NM_1;
        }
        else
        {
            img = Char.imgMount_NM_1_VIP;
        }
    }
    a.DrawImageClipFlipped(img, 0, sbyteArray_fpu[mountFrameIdx] * 0x28, 0x32, 0x28, mountFrontType, mountPaintOffX + mountPaintX, bobOffsetY + mountPaintOffY + mountPaintBaseY, 0);
    return;
}

// RVA: 0x167620 Offset: 0x166220 VA: 0x10167620
public bool IsDead() {
    int iVar1 = cx;
    if (GameScr.camX <= iVar1)
    {
        iVar1 = cx;
        int uVar2 = GameScr.camX + GameScr.screenWidth;
        if (iVar1 <= uVar2)
        {
            return false;
        }
    }
    return true;
}

// RVA: 0x165660 Offset: 0x164260 VA: 0x10165660
public bool CanUseSkill() {
    if (myskill == null)
    {
        return false;
    }
    return myskill.template.isAttackSkill();
}

// RVA: 0x150FC0 Offset: 0x14FBC0 VA: 0x10150FC0
private void paintRedEye(mGraphics a, int b, int c, int d, int e) {
  if ((headPartId == 0x3a6) && ((status == 1 || (status == 6)))) {
    if (Char.fraRedEye != null) {
      SpritePart eye = Char.fraRedEye;
      if (eye.image != null) {
        int[] frames = intArray_fxi;
        if (frames[redEyeFrameIdx] == -1) {
          return;
        }
        int xOff = -8;
        if (d != 2) {
          xOff = 8;
        }
        eye.Paint(frames[redEyeFrameIdx], b + xOff, c + 0xf, d, e, a);
        return;
        return;
      }
    }
    string path = "/redeye.png";
    Image img = mSystem.loadImage(path);
    SpritePart part = new SpritePart(img, 14, 10);
    Char.fraRedEye = part;
  }
  return;
}

// RVA: 0x150570 Offset: 0x14F170 VA: 0x10150570
public void SetDir(sbyte a) {
    dirTick = 0;
    bool cVar1 = AutoFusionModule.instance.flagFusionByHp.value;
    sbyte cVar3 = a;
    if (cVar3 == 4 || cVar3 == 5)
    {
        if (me)
        {
            ((Service)(object)Service.GetInstance()).sendFusion(cVar3);
        }
        if (!cVar1)
        {
            Effect eff_arg = new Effect(0x22, cx, cy + 0xC, 2, 1, -1);
            EffecMn.addEff(eff_arg);
        }
    }
    if (cVar3 == 6 && !cVar1)
    {
        Effect eff_arg = new Effect(0x26, cx, cy + 0xC, 2, 1, -1);
        EffecMn.addEff(eff_arg);
    }
    if (me)
    {
        ((Panel)(object)GameCanvas.panel).doFireMapTrans();
        Char.isLockKey = true;
    }
    if (!cVar1)
    {
        isBigForm = true;
        isMoving = cVar3 != 1;
        return;
    }
    isBigForm = false;
    Char.isLockKey = false;
    dirTick = 0;
    isMoving = cVar3 != 1;
}

// RVA: 0x16ADD0 Offset: 0x1699D0 VA: 0x1016ADD0
public void setCharFallFromJump() {
    bool num3;
    int num4;
    int var1;
    int var2;
  num4 = 0;
  var1 = cx;
  returnX = var1;
  var2 = cy;
  num3 = TileMap.hasTileFlag(var1, var2, 2);
  returnY = cy;
  if ((num3 ? 1 : 0) == '\0') {
    do {
      if (0x1d < num4) {
        return;
      }
      num4 = num4 + 1;
      var1 = returnX;
      returnY = returnY + 0x18;
      num3 = TileMap.hasTileFlag(var1, returnY, 2);
    } while ((num3 ? 1 : 0) == '\0');
    if (returnY % 0x18 != 0) {
      returnY = (returnY / 0x18) * 0x18;
    }
  }
  return;
}

// RVA: 0x15DC90 Offset: 0x15C890 VA: 0x1015DC90
private void updateMount() {
    if (status == 0xe)
    {
        return;
    }
    if (status == 5)
    {
        return;
    }
    int stateVal = 6;
    if (skillPaintRandomPaint == null)
    {
        return;
    }
    if (charFocus == null || !EqualsChar(charFocus))
    {
        if (mobFocus != null && mobFocus.status == 0)
        {
            goto ResetBlock;
        }
    }
    else
    {
        if (charFocus.status != 0xe)
        {
            if (mobFocus != null && mobFocus.status == 0)
            {
                goto ResetBlock;
            }
        }
        else
        {
            goto ResetBlock;
        }
    }
    goto AfterReset;
    ResetBlock:
    if (!me)
    {
        int newState = 6;
        if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) != 0)
        {
            newState = 1;
        }
        status = newState;
        destY = 0;
    }
    skillPaintIndex = 0;
    skillPaintRandomPaint = null;
    imgHPtem = null;
    arr = null;
    eff2 = null;
    eff1 = null;
    skillEffFrame3 = 0;
    skillEffFrame2 = 0;
    skillEffFrame1 = 0;
    mobFocus = null;
    charFocus = null;
    effPaints = null;
    eProtect = null;
    dart = null;
    if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) == 0)
    {
        actionDelay = 5;
    }
    AfterReset:
    if (skillPaintRandomPaint == null)
    {
        return;
    }
    if (dart == null && imgHPtem != null)
    {
        if ((sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly) != null)
        {
            if ((sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly).Length <= skillPaintIndex)
            {
                if (!me)
                {
                    if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) != 0)
                    {
                        stateVal = 1;
                    }
                    status = stateVal;
                    destY = 0;
                }
                skillPaintIndex = 0;
                mSystem.println("remove 2");
                skillPaintRandomPaint = null;
                imgHPtem = null;
                arr = null;
                eff2 = null;
                eff1 = null;
                skillEffFrame3 = 0;
                skillEffFrame2 = 0;
                skillEffFrame1 = 0;
                dart = null;
                if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) == 0)
                {
                    actionDelay = 5;
                }
            }
        }
    }
    if (skillPaintRandomPaint == null)
    {
        return;
    }
    if (imgHPtem == null)
    {
        return;
    }
    SkillInfoPaint[] arr_arg = (sType == 0) ? imgHPtem.skillStand : imgHPtem.skillfly;
    if (arr_arg == null)
    {
        return;
    }
    if (skillPaintIndex < 0)
    {
        return;
    }
    if (arr_arg.Length - 1 < skillPaintIndex)
    {
        return;
    }
    SkillInfoPaint elem = arr_arg[skillPaintIndex];
    if (elem == null)
    {
        return;
    }
    if (elem.effS0Id > 0 && GameScr.efs != null && elem.effS0Id <= GameScr.efs.Length)
    {
        eff1 = GameScr.efs[elem.effS0Id - 1];
        skillEffDy0 = 0;
        skillEffDx0 = 0;
        skillEffFrame1 = 0;
    }
    elem = arr_arg[skillPaintIndex];
    if (elem != null && elem.effS1Id > 0 && GameScr.efs != null && elem.effS1Id <= GameScr.efs.Length)
    {
        eff2 = GameScr.efs[elem.effS1Id - 1];
        skillEffDy1 = 0;
        skillEffDx1 = 0;
        skillEffFrame2 = 0;
    }
    elem = arr_arg[skillPaintIndex];
    if (elem != null && elem.effS2Id > 0 && GameScr.efs != null && elem.effS2Id <= GameScr.efs.Length)
    {
        arr = GameScr.efs[elem.effS2Id - 1];
        skillEffDy2 = 0;
        skillEffDx2 = 0;
        skillEffFrame3 = 0;
    }
    SkillInfoPaint elem30 = arr_arg[skillPaintIndex];
    if (elem30 != null && -1 < skillPaintIndex && skillPaintIndex <= arr_arg.Length - 1 && elem30.arrowId != 0)
    {
        int statVal = elem30.arrowId;
        if (statVal > 0 && statVal < 100 && GameScr.arrs != null && statVal <= GameScr.arrs.Length)
        {
            mSystem.println("g");
            dart = new Arrow(this, GameScr.arrs[statVal - 1]);
            dart.life = 10;
            dart.ax = elem30.adx + cx;
            dart.ay = elem30.ady + cy;
        }
        else if (statVal >= 100)
        {
            object focusObj = (mobFocus != null) ? mobFocus : charFocus;
            if (focusObj == null)
            {
                if (skillStateY || isPunchKick)
                {
                    skillStateY = false;
                    skillStateZ = false;
                    isPunchKick = false;
                    autoRunning = false;
                    if (me && status != 0xe && status != 5)
                    {
                        isActionLocked = false;
                    }
                }
            }
            else
            {
                IEntity focus = focusObj as IEntity;
                int dxAbs = Res.tan(focus.getX() - cx);
                int dyAbs = Res.tan(focus.GetY() - cy);
                int yOff;
                if (dyAbs * 4 < dxAbs)
                {
                    yOff = 0;
                }
                else
                {
                    yOff = 3;
                    if (focus.GetY() < cy)
                    {
                        yOff = -3;
                    }
                    if (focus is BigBoss)
                    {
                        if (((BigBoss)focus).altForm)
                        {
                            yOff = -0x14;
                        }
                    }
                }
                skillPaint = new PlayerDart(this, statVal - 100, imgHPtem, (elem30.adx - 10) * cDir + cx, cy + elem30.ady + yOff);
                if (myskill != null)
                {
                    if (myskill.template.type == 1)
                    {
                        SoundMn.GetInstance().taitaoPause();
                    }
                    else if (myskill.template.type == 3)
                    {
                        SoundMn.GetInstance().openMenu();
                    }
                    else if (myskill.template.type == 5)
                    {
                        SoundMn.GetInstance().resumeAirShip();
                    }
                    else if (myskill.template.type == 0xb)
                    {
                        SoundMn.GetInstance().AuraToolOption();
                    }
                }
            }
        }
    }
    if (mobFocus == null)
    {
        if (!me)
        {
            if (charFocus != null)
            {
                goto TailLast;
            }
            goto Facing;
        }
        if (charFocus != null)
        {
            Char tgt = charFocus;
            if (Char.GetChar().myskill == null)
            {
                goto SkillCheck;
            }
            if (Char.GetChar().myskill.template.skillKind == 2)
            {
                goto SkillCheck;
            }
            if (Char.GetChar().myskill.template.skillKind == 4 && tgt.status != 0xe && tgt.status != 5)
            {
                goto SkillCheck;
            }
            if (tgt.cTypePk == 3)
            {
                Char mcA = Char.GetChar();
                if (mcA.cTypePk == 3)
                {
                    goto Ebc4;
                }
            }
        E8f9:
            Char mcB = Char.GetChar();
            if (mcB.cTypePk != 5 && tgt.cTypePk != 5)
            {
                Char mcC = Char.GetChar();
                if (mcC.cTypePk != 1 || tgt.cTypePk != 1)
                {
                    Char mcD = Char.GetChar();
                    if (mcD.cTypePk != 4 || tgt.cTypePk != 4)
                    {
                        if (-1 < Char.GetChar().markCharId1)
                        {
                            if (Char.GetChar().markCharId1 == tgt.cID)
                            {
                                goto Ebc4;
                            }
                        }
                        if (-1 < Char.GetChar().markCharId2)
                        {
                            if (Char.GetChar().markCharId2 == tgt.cID && !isLang())
                            {
                                goto Ebc4;
                            }
                        }
                        if (-1 < tgt.markCharId2)
                        {
                            int tgtFnx = tgt.markCharId2;
                            if (tgtFnx == Char.GetChar().cID && !isLang())
                            {
                                goto Ebc4;
                            }
                        }
                        Char mcJ = Char.GetChar();
                        if (mcJ.cFlag != 8 || tgt.cFlag == 0)
                        {
                            Char mcK = Char.GetChar();
                            if (mcK.cFlag == 0 || tgt.cFlag != 8)
                            {
                                Char mcL = Char.GetChar();
                                if (mcL.cFlag != tgt.cFlag)
                                {
                                    if (Char.GetChar().cFlag != 0 && tgt.cFlag != 0)
                                    {
                                        goto Ebc4;
                                    }
                                }
                                goto SkillCheck;
                            }
                        }
                    }
                }
            }
        Ebc4:
            if (tgt.status == 0xe || tgt.status == 5)
            {
                goto SkillCheck;
            }
            goto AfterChain;
        SkillCheck:
            if (!CanUseSkill())
            {
                goto AfterTail;
            }
        AfterChain:
            if (dart == null && skillPaint == null)
            {
                goto TailLast;
            }
        }
        goto AfterTail;
    }
    TailLast:
    if (skillPaintIndex == arr_arg.Length - 1)
    {
        updateFHead();
    }
    AfterTail:
    if (me)
    {
        return;
    }
    Facing:
    if (mobFocus == null && charFocus == null) return;
    IEntity focus2 = (mobFocus != null) ? mobFocus : charFocus;
    cDir = (cx < focus2.getX()) ? 1 : -1;
}

// RVA: 0x14FDE0 Offset: 0x14E9E0 VA: 0x1014FDE0
public bool IsNpc() {
  if (mobFocus != null) {
    return true;
  }
  if (charFocus == null) {
    return false;
  }
  return EqualsChar(charFocus);
}

// RVA: 0x150AD0 Offset: 0x14F6D0 VA: 0x10150AD0
public void refreshFrameEffect(int a, int b) {
    if (a == -1)
    {
        fraEff.removeAllElements();
        return;
    }
    int iVar3 = 0;
    while (fraEff != null)
    {
        if (fraEff.Size() <= iVar3)
        {
            return;
        }
        Effect eff_arg = (Effect)fraEff.Get(iVar3);
        if (eff_arg.effId == b)
        {
            fraEff.addElement(eff_arg);
            return;
        }
        iVar3 = iVar3 + 1;
    }
}

// RVA: 0x168B20 Offset: 0x167720 VA: 0x10168B20
private void paintMount1(mGraphics a) {
    if (!Char.isPaintAura2)
    {
        return;
    }
    if (status != 1 && status != 6)
    {
        hatPhase1 = true;
        hatPhase2 = true;
        hatPaintEndTime = mSystem.CurrentTimeMillis() + 0x5DC;
        return;
    }
    if (mSystem.CurrentTimeMillis() <= hatPaintEndTime)
    {
        return;
    }
    if (!isCopy)
    {
        if (0xD < level && !GameCanvas.lowGraphic)
        {
            bool bVar4 = false;
            if (mSystem.CurrentTimeMillis() - hatPaintEndTime > -1000 && hatPhase1)
            {
                bVar4 = true;
                hatPhase1 = false;
            }
            bool doBlock = false;
            if (mSystem.CurrentTimeMillis() - hatPaintEndTime >= -499 && hatPhase2)
            {
                hatPhase2 = false;
                doBlock = true;
            }
            else if (bVar4)
            {
                doBlock = true;
            }
            if (doBlock)
            {
                GameCanvas.Instance().startDust(-1, cx + 8, cy);
                GameCanvas.Instance().startDust(1, cx - 8, cy);
                spawnFootEffect(1);
            }
        }
        if (level == 0xE)
        {
            if ((GameCanvas.gameTick & 1) == 0)
            {
                blueImgFrame = blueImgFrame + 1;
            }
            if (6 < blueImgFrame)
            {
                blueImgFrame = 0;
            }
            float hue = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
            Image img = GameCanvas.imgBlue[blueImgFrame];
            if (hue <= 1.0f)
            {
                a.DrawImageSimple(img, cx, cy + 9, mGraphics.BOTTOM | mGraphics.HCENTER);
                return;
            }
            a.DrawImageAlpha(img, cx, cy + 9, mGraphics.BOTTOM | mGraphics.HCENTER, hue);
            return;
        }
        if (level != 0xF)
        {
            if (level < 0x10)
            {
                return;
            }
            if (0x15 < (uint)level)
            {
                return;
            }
            Small elem = SmallImage.imgNew[0x1DAF];
            if (elem == null)
            {
                SmallImage.createImage(0x1DAF);
                return;
            }
            Image img = elem.img;
            int iVar2 = GameCanvas.gameTick;
            int frame = ((iVar2 + ((iVar2 >> 0x1F) & 3)) >> 2) % 4;
            int w = mGraphics.getImageWidth(img);
            int hSrcY = mGraphics.GetImageHeight(img);
            int srcY = ((hSrcY + ((hSrcY >> 0x1F) & 3)) >> 2) * frame;
            int hH = mGraphics.GetImageHeight(img);
            int hgt = (hH + ((hH >> 0x1F) & 3)) >> 2;
            a.DrawImageClipFlipped(img, 0, srcY, w, hgt, 0, cx, cy + 2, mGraphics.BOTTOM | mGraphics.HCENTER);
            return;
        }
        if ((GameCanvas.gameTick & 1) == 0)
        {
            blueImgFrame = blueImgFrame + 1;
        }
        if (6 < blueImgFrame)
        {
            blueImgFrame = 0;
        }
        float hue2 = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
        Image img2 = GameCanvas.imgViolet[blueImgFrame];
        if (hue2 <= 1.0f)
        {
            a.DrawImageSimple(img2, cx, cy + 9, mGraphics.BOTTOM | mGraphics.HCENTER);
            return;
        }
        a.DrawImageAlpha(img2, cx, cy + 9, mGraphics.BOTTOM | mGraphics.HCENTER, hue2);
        return;
    }
    if ((GameCanvas.gameTick & 1) == 0)
    {
        blueImgFrame = blueImgFrame + 1;
    }
    if (6 < blueImgFrame)
    {
        blueImgFrame = 0;
    }
    float hue3 = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetHue();
    Image img3 = GameCanvas.imgViolet[blueImgFrame];
    if (hue3 <= 1.0f)
    {
        a.DrawImageSimple(img3, cx, cy + 9, mGraphics.BOTTOM | mGraphics.HCENTER);
        return;
    }
    a.DrawImageAlpha(img3, cx, cy + 9, mGraphics.BOTTOM | mGraphics.HCENTER, hue3);
    return;
}

// RVA: 0x1655A0 Offset: 0x1641A0 VA: 0x101655A0
public void setMountIsStart() {
  if (planet != 0) {
    if (planet == 1) {
      bodyPartId = 0x3c;
      return;
    }
    if (planet != 2) {
      return;
    }
  }
  bodyPartId = 0x3a;
  return;
}

// RVA: 0x14EF80 Offset: 0x14DB80 VA: 0x1014EF80
public void setMountIsEnd() {
    if (meDead)
    {
        if (((AutoController)(object)AutoController.instance).autoRevive && (0 < luongKhoa + luong))
        {
            cHP = cMaxHP;
            cMP = cMaxMP;
        }
    }
    ((Service)(object)Service.GetInstance()).leaveClan();
    meDead = false;
    status = 1;
    destY = 0;
    destX = 0;
    moveStep = 0;
    GameScr.getNpcTask().center = null;
    GameScr.showSkillShortcuts = true;
    if (me)
    {
        Char.isLockKey = false;
        isActionLocked = false;
    }
}

// RVA: 0x150E40 Offset: 0x14FA40 VA: 0x10150E40
public int GetGold() {
  return luongKhoa + luong;
}

// RVA: 0x165620 Offset: 0x164220 VA: 0x10165620
public bool checkHaveMount() {
    if (myskill == null)
    {
        return false;
    }
    return myskill.template.isSkillSpec();
}

// RVA: 0x155AD0 Offset: 0x1546D0 VA: 0x10155AD0
public int GetHp() {
    if (myskill == null)
    {
        return 0;
    }
    return myskill.dx;
}

// RVA: 0x154A40 Offset: 0x153640 VA: 0x10154A40
public void checkDelayFallIfTooHigh() {
    try {
    int[] acc = new int[15];
    uint uVar13 = 0;
    string xuStrTmp = null;
    while (true)
    {
        if ((int)arrItemBody.Length <= (int)uVar13)
        {
            optFlag0 = 4 < acc[0];
            optFlag1 = 4 < acc[1];
            optFlag14 = 4 < acc[14];
            optVal2 = acc[2];
            optVal3 = acc[3];
            optVal4 = acc[4];
            optVal5 = acc[5];
            optFlag6 = 0 < acc[6];
            optVal9 = acc[9];
            optVal10 = acc[10];
            optVal11 = acc[11];
            optVal12 = acc[12];
            optVal13 = acc[13];
            try {
            if (object.ReferenceEquals(this, Char.GetChar()))
            {
                int spGold;
                int spTnsm;
                TrainSessionTracker.ParseSpecialInfoBonuses(Panel.specialInfo, out spGold, out spTnsm);
                acc[7] += spGold;
                acc[8] += spTnsm;
            }
            if (optFlag14)
            {
                string txt = GameScr.getNpcTask().iOptionTemplates[234].name;
                MatchCollection matches = Regex.Matches(txt, "\\+(\\d+)%");
                if (1 < matches.Count) acc[7] += int.Parse(matches[1].Groups[1].ToString());
            }
            } catch { }
            goldDropRate = acc[7];
            tnsmValue = acc[8];
            xuStr = xuStrTmp;
            return;
        }
        Item item = arrItemBody[uVar13];
        if (item != null && item.itemOption != null)
        {
            ItemOption[] opts = item.itemOption;
            string local_1c = string.Empty;
            for (uint uVar6 = 0; (int)uVar6 < opts.Length; uVar6 = uVar6 + 1)
            {
                ItemOption opt = opts[uVar6];
                int id = opt.optionTemplate.id;
                if (id == 0x89)
                {
                    acc[0] = acc[0] + 1;
                }
                else if (id == 0x8B)
                {
                    acc[1] = acc[1] + 1;
                }
                else if (id == 0xE9)
                {
                    acc[14] = acc[14] + 1;
                }
                else if (id == 10)
                {
                    acc[2] = acc[2] + opt.param;
                }
                else if (id == 0x5F)
                {
                    acc[3] = acc[3] + opt.param;
                }
                else if (id == 0x60)
                {
                    acc[4] = acc[4] + opt.param;
                }
                else if (id == 0x61)
                {
                    acc[5] = acc[5] + opt.param;
                }
                else if (id == 0x6A)
                {
                    acc[6] = acc[6] + opt.param;
                }
                else if (id == 100)
                {
                    acc[7] = acc[7] + opt.param;
                }
                else if (id == 0x9B)
                {
                    acc[7] = acc[7] + opt.param;
                    acc[8] = acc[8] + opt.param;
                }
                else if (id == 0x53)
                {
                    acc[8] = acc[8] + (opt.param > 0 ? opt.param : 20);
                }
                else if (id == 0x65 || id == 0x58)
                {
                    acc[8] = acc[8] + opt.param;
                }
                else if (id == 0xA0)
                {
                    acc[9] = acc[9] + opt.param;
                }
                else if (id == 0x13)
                {
                    acc[10] = acc[10] + opt.param;
                }
                else if (id == 0x68)
                {
                    acc[11] = acc[11] + opt.param;
                }
                else if (id == 0xCC)
                {
                    acc[12] = acc[12] + opt.param;
                }
                else if (id == 0x6C)
                {
                    acc[13] = acc[13] + opt.param;
                }
                if ((int)uVar13 < 5)
                {
                    string onm = opt.optionTemplate.name;
                    if (onm.StartsWith("Set "))
                    {
                        local_1c = onm;
                    }
                }
            }
            if ((int)uVar13 < 5 && !string.IsNullOrEmpty(local_1c))
            {
                ItemOption found = null;
                uint uVar6 = (uint)item.itemOption.Length;
                while (true)
                {
                    uVar6 = uVar6 - 1;
                    if ((int)uVar6 < 0)
                    {
                        break;
                    }
                    ItemOption o2 = item.itemOption[uVar6];
                    if (o2.optionTemplate.name.StartsWith("$") && o2.param == 1)
                    {
                        found = o2;
                        break;
                    }
                }
                if (found != null)
                {
                    string str = found.optionTemplate.name.Substring(1);
                    str = str.Replace(")", "");
                    str = str.Replace("(", "");
                    str = str.Trim();
                    xuStrTmp = string.Concat(local_1c, ": ", str);
                }
            }
        }
        uVar13 = uVar13 + 1;
    }
    } catch { }
}

// RVA: 0x1545F0 Offset: 0x1531F0 VA: 0x101545F0
public string GetPlanetText() {
    if (planet == 0) { return "TĐ"; }
    if (planet == 1) { return "NM"; }
    return "XD";
}

// RVA: 0x150910 Offset: 0x14F510 VA: 0x10150910
public Effect GetEffect(int a) {
    for (int iVar3 = 0; iVar3 < fraEff.Size(); iVar3++)
    {
        Effect eff_arg = (Effect)fraEff.Get(iVar3);
        if (eff_arg.effId == a)
        {
            return eff_arg;
        }
    }
    return null;
}

// RVA: 0x14F750 Offset: 0x14E350 VA: 0x1014F750
public void setDefaultPart() {
  Char.GetChar().taskMaint = null;
  if (Char.GetChar().arrItemBag != null) {
    for (int i = 0; i < Char.GetChar().arrItemBag.Length; i++) {
      if (Char.GetChar().arrItemBag[i] != null && Char.GetChar().arrItemBag[i].template != null && Char.GetChar().arrItemBag[i].template.type == 8) {
        Char.GetChar().arrItemBag[i] = null;
      }
    }
  }
  Npc.InitStatics();
}

// RVA: 0x152830 Offset: 0x151430 VA: 0x10152830
public void PaintPart2(mGraphics a, int b, int c) {
    try
    {
    if (ngangEffId == -1)
    {
        return;
    }
    SpritePart anim;
    if (!HasEffect(b))
    {
        if (fraHat_behind_2 == null)
        {
            fraHat_behind_2 = mSystem.getFraImage(string.Concat(strNgang, ngangEffId.ToString()));
            return;
        }
        anim = fraHat_behind_2;
    }
    else
    {
        if (targetDame == null)
        {
            targetDame = mSystem.getFraImage(string.Concat(strNgang, text_fxz, ngangEffId.ToString()));
            return;
        }
        anim = targetDame;
    }
    if (anim == null || anim.frameCount <= 0)
    {
        return;
    }
    int iVar10 = GameCanvas.gameTick;
    iVar10 = iVar10 + ((iVar10 >> 0x1F) & 3);
    int frame = (int)(((long)iVar10 >> 2) % anim.frameCount);
    int[] elem = Char.intArrayArray_fyb[b];
    int dirSign = (cDir == 1) ? 1 : -1;
    int x = cx + elem[0] * dirSign;
    int y = Char.intArrayArray_fyb[b][1] + c;
    anim.Paint(frame, x, y, (cDir != 1) ? 2 : 0, mGraphics.BOTTOM | mGraphics.HCENTER, a);
    }
    catch (Exception)
    {
    }
}

// RVA: 0x1610C0 Offset: 0x15FCC0 VA: 0x101610C0
public void setDefaultWeapon() {
    int uVar1 = cy;
    savedY = cy;
    moveStep = 0;
    destX = 0;
    status = 10;
    velX = cDir << 2;
    velY = 0;
    int iVar2 = TileMap.snapYToTile(uVar1);
    cy = iVar2 + 0xC;
    if (!me || (cx == anchorX && iVar2 + 0xC == anchorY))
    {
        return;
    }
    int dx = Res.tan(Char.GetChar().cx - Char.GetChar().anchorX);
    if (dx < 0x61)
    {
        int dy = Res.tan(Char.GetChar().cy - Char.GetChar().anchorY);
        if (dy < 0x19)
        {
            return;
        }
    }
    ((Service)(object)Service.GetInstance()).petInfo();
}

// RVA: 0x150250 Offset: 0x14EE50 VA: 0x10150250
public void setDefaultBody() {
  mobHold = null;
  if (holder == false) {
    holdEffID = 0;
    lastNormalSkill = null;
    return;
  }
  holder = 0 != 0;
  lastNormalSkill = null;
  jumpStartTime = 0;
  return;
}

// RVA: 0x168440 Offset: 0x167040 VA: 0x10168440
private void paintHandPointer(mGraphics a) {
    if (!isPaintNewSkill && handTargetX != 0 && handTargetY != 0 && status != 0xE)
    {
        int x = cx - 0x1E;
        int y = cy - 0xF;
        int flip = 0;
        if (Res.tan(cy - handTargetY) < 0x97)
        {
            if (handTargetX < cx) flip = 2;
            else x = cx + 0x1E;
        }
        else
        {
            y = cy;
            x = cx;
            if (handTargetY < y)
            {
                flip = 7;
                y -= 0x4B;
            }
            else
            {
                flip = 5;
                y += 0x2D;
            }
        }
        if (GameCanvas.gameTick % 10 > 4)
        {
            if (Res.tan(cx - handTargetX) > 100)
            {
                a.DrawImageClipFlipped(GameScr.dl_iag, 0, 0, 0xD, 0x10, flip, x, y, mGraphics.zoomLevel);
                return;
            }
            if (Res.tan(cx - handTargetX) < 0x32)
            {
                a.DrawImageSimple(Panel.imgBantay, handTargetX - 0x1E, handTargetY - 0x37, 0);
            }
        }
    }
}

// RVA: 0x1676B0 Offset: 0x1662B0 VA: 0x101676B0
public bool isSelectingSkillUseAlone() {
    if (GameScr.camY <= cy && cy <= GameScr.screenHeight + 0x1E + GameScr.camY)
    {
        if (GameScr.camX <= cx && cx <= GameScr.camX + GameScr.screenWidth)
        {
            if (!isSetPos && !isBigForm) return true;
        }
    }
    return false;
}

// RVA: 0x16B870 Offset: 0x16A470 VA: 0x1016B870
public void paintPartTile(mGraphics a, int b, int c, int d) {
    PartImage tile = GameScr.parts[headPartId].entries_mjb[intArrayArrayArray_fqp[0][0][0]];
    SmallImage.PaintPart(a, tile.id, b, c, d != 0 ? 2 : 0, mGraphics.VCENTER | mGraphics.RIGHT);
}

// RVA: 0x155660 Offset: 0x154260 VA: 0x10155660
public bool isUseSkillSpec() {
  if (modPartId == 0x1e) {
    return true;
  }
  return modPartId == 0x1f;
}

// RVA: 0x171BF0 Offset: 0x1707F0 VA: 0x10171BF0
public void useSkillNotFocus() {
    if (GetChar().skillPaintRandomPaint != null)
    {
        focusDelay = 200;
        return;
    }
    if (GetChar().dart != null)
    {
        focusDelay = 200;
        return;
    }
    if (GetChar().skillPaint != null)
    {
        focusDelay = 200;
        return;
    }
    if (focusDelay > 0)
    {
        focusDelay--;
        return;
    }
    if (isManualFocus && charFocus != null && (charFocus.status == 0xF || charFocus.isInvisiblez))
    {
        charFocus = null;
    }
    if ((GameCanvas.gameTick & 1) == 0)
    {
        return;
    }
    if (charFocus != null)
    {
        if (Char.GetChar().myskill != null)
        {
            if (Char.GetChar().myskill.template.skillKind != 2)
            {
                bool pass = false;
                if (Char.GetChar().myskill.template.skillKind != 4 || charFocus.status == 0xE || charFocus.status == 5)
                {
                    if (charFocus.cTypePk == 3 && Char.GetChar().cTypePk == 3)
                    {
                        pass = false;
                    }
                    else if (Char.GetChar().cTypePk == 5 || charFocus.cTypePk == 5)
                    {
                        pass = false;
                    }
                    else if (Char.GetChar().cTypePk == 1 && charFocus.cTypePk == 1)
                    {
                        pass = false;
                    }
                    else if (Char.GetChar().cTypePk == 4 && charFocus.cTypePk == 4)
                    {
                        pass = false;
                    }
                    else if (Char.GetChar().markCharId1 > -1 && Char.GetChar().markCharId1 == charFocus.cID)
                    {
                        pass = false;
                    }
                    else if (Char.GetChar().markCharId2 > -1 && Char.GetChar().markCharId2 == charFocus.cID && !isLang())
                    {
                        pass = false;
                    }
                    else if (charFocus.markCharId2 > -1 && charFocus.markCharId2 == Char.GetChar().cID && !isLang())
                    {
                        pass = false;
                    }
                    else if ((Char.GetChar().cFlag != 8 || charFocus.cFlag == 0) && (Char.GetChar().cFlag == 0 || charFocus.cFlag != 8))
                    {
                        if (Char.GetChar().cFlag != charFocus.cFlag && Char.GetChar().cFlag != 0 && charFocus.cFlag != 0)
                        {
                            pass = false;
                        }
                        else
                        {
                            pass = true;
                        }
                    }
                }
                if (!pass && charFocus.status != 0xE && charFocus.status != 5)
                {
                    return;
                }
            }
        }
    }
    int[] arr_arg = new int[] { -1, -1, -1, -1 };
    int x0 = GameScr.camX - 10;
    int x1 = GameCanvas.w + GameScr.camX + 10;
    int y0 = GameScr.camY;
    int y9 = GameScr.camY + 10 + (GameCanvas.h - GameScr.chatTopPad);
    if (isManualFocus)
    {
        if (mobFocus != null && mobFocus.status != 1 && mobFocus.status != 0 && x0 <= mobFocus.x && mobFocus.x <= x1 && y0 <= mobFocus.y && mobFocus.y <= y9)
        {
            return;
        }
        if (npcFocus != null && x0 <= npcFocus.cx && npcFocus.cx <= x1 && y0 <= npcFocus.cy && npcFocus.cy <= y9)
        {
            return;
        }
        if (charFocus != null && x0 <= charFocus.cx && charFocus.cx <= x1 && y0 <= charFocus.cy && charFocus.cy <= y9)
        {
            return;
        }
        if (itemFocus != null && x0 <= itemFocus.x && itemFocus.x <= x1 && y0 <= itemFocus.y && itemFocus.y <= y9)
        {
            return;
        }
        isManualFocus = false;
    }
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    if (npcFocus != null)
    {
        if (npcFocus.template.npcTemplateId == 6)
        {
            _ = Char.GetChar().cy;
            _ = Char.GetChar().cy;
            _ = Char.GetChar().cy;
            _ = Char.GetChar().cy;
        }
    }
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    _ = Char.GetChar().cy;
    int myY = Char.GetChar().cy;
    Skill skvSkill = Char.GetChar().myskill;
    int skv = skvSkill == null ? 0 : skvSkill.dy;
    if (Char.GetChar().cy + 0x1E < myY + 0x14 + skv)
    {
        _ = Char.GetChar().cy;
    }
    int best = -1;
    for (int i = 0; i < arr_arg.Length; i++)
    {
        if (arr_arg[i] == -1) continue;
        if (best == -1 || arr_arg[i] < arr_arg[best]) best = i;
    }
    switch (best)
    {
        case 0:
            updateResetPoint();
            charFocus = null;
            itemFocus = null;
            break;
        case 1:
            mobFocus = null;
            charFocus = null;
            itemFocus = null;
            break;
        case 2:
            mobFocus = null;
            updateResetPoint();
            itemFocus = null;
            break;
        case 3:
            mobFocus = null;
            updateResetPoint();
            charFocus = null;
            break;
    }
    if (me && (cTypePk == 4 || cTypePk == 3))
    {
        if (mobFocus != null && !mobFocus.isMobMe) mobFocus = null;
        npcFocus = null;
        itemFocus = null;
        return;
    }
}

// RVA: 0x155AF0 Offset: 0x1546F0 VA: 0x10155AF0
public int GetMp() {
    if (myskill == null) return 0;
    return myskill.dy;
}

// RVA: 0x15EEF0 Offset: 0x15DAF0 VA: 0x1015EEF0
private void updateResetMove() {
    int num1;
    int num2;
  isVisible = 0 != 0;
  if (isResetMove != false) {
    isResetMove = 0 != 0;
    SoundMn.GetInstance().soundOptionHook();
    Service svc = Service.GetInstance();
    svc.sendAction((sbyte)(3));
  }
  num1 = destX - cx;
  num2 = moveStep + 1;
  moveStep = num2;
  num1 = ((int)((num1 >> 0x1f & 3U) + num1) >> 2) + cx;
  cx = num1;
  if (num2 < 8) {
    cy = cy + -10 + num2;
  }
  else {
    num2 = destY - cy;
    cy = cy + ((int)(num2 + (num2 >> 0x1f & 3U)) >> 2);
  }
  num2 = destX;
  num1 = Char.abs(num2 - num1);
  if (num1 < 4) {
    num1 = destY;
    num2 = cy;
    num1 = Char.abs(num1 - num2);
    if (num1 < 10) {
      cx = destX;
      cy = destY;
      status = 0xe;
      if (me != false) {
        GameScr npcTask = GameScr.getNpcTask();
        if (npcTask != null) {
          npcTask.updateClickToArrow();
          Service svc2 = Service.GetInstance();
          if (svc2 != null) {
            svc2.petInfo();
            goto LAB_1015f0bc;
          }
        }
    LAB_1015f0cb:
    ;
      }
    }
  }
    LAB_1015f0bc:
  cf = 0x17;
  return;
}

// RVA: 0x1578B0 Offset: 0x1564B0 VA: 0x101578B0
public void sendUseChargeSkill() {
    if (me && status == 10 && cf == 8 && updateTick > 0x14)
    {
        if (GameCanvas.gameTick % 0x14 == 0)
        {
            SoundMn.GetInstance().panelOpen();
        }
    }
    if (skillPaintRandomPaint != null && imgHPtem != null)
    {
        if ((sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly) == null
            || (sType == 0 ? imgHPtem.skillStand : imgHPtem.skillfly).Length <= skillPaintIndex) return;
        int neb = skillPaintRandomPaint.id;
        if ((neb < 0 || neb > 6) && (neb < 0xE || neb > 0x14) && (neb < 0x1C || neb > 0x22))
        {
            if (neb < 0x3F) return;
            if (neb > 0x45) return;
        }
        if (!me)
        {
            if (cx < GameScr.camX) return;
            if (GameCanvas.w + GameScr.camX < cx) return;
        }
        if (GameCanvas.gameTick % 5 != 0) return;
        float scale = me ? 0.1f : 0.05f;
        if (cf == 9 || cf == 10 || cf == 0xB)
        {
            SoundMn inst = SoundMn.GetInstance();
            inst.playHitSound(true, scale);
            return;
        }
        else
        {
            SoundMn inst = SoundMn.GetInstance();
            inst.playHitSound(false, scale);
            return;
        }
    }
}


// RVA: 0x16BBB0 Offset: 0x16A7B0 VA: 0x1016BBB0
public void paintBodyParts(mGraphics a, int b, int c, int d, int e, bool f) {
    GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
    if (settings.selectedPart > 3)
    {
        pl = GameScr.parts[headPartId];
        if (isMonkey == 1 || isBigForm) ch = 0x3C;
        else ch = pl.entries_mjb[Char.intArrayArrayArray_fqp[0][0][0]].dy + 10 + Char.intArrayArrayArray_fqp[0][0][2];
        if (e < Char.intArrayArrayArray_fqp.Length)
        {
            PartImage tileB = pl.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            int adj = tileB.dy;
            if (Res.tan(adj) >= 0x16) adj = adj < 0 ? adj + 5 : adj - 5;
            headPaintY = adj + (c - Char.intArrayArrayArray_fqp[e][0][2]);
        }
        if (settings.selectedPart != 4) return;
        int pw = 0x16;
        int ph_arg = 0x20;
        if (!nameFlagDollar && !nameFlagHash)
        {
            if (string.IsNullOrEmpty(currStrLevel))
            {
                pw = 0x10;
                ph_arg = 0x16;
            }
        }
        else
        {
            pw = 0x14;
            ph_arg = 0x1C;
        }
        if (isMonkey > 0)
        {
            pw += 4;
            ph_arg += 4;
        }
        a.SetColor(new Color(0f, 0f, 0f, 1f));
        a.FillRect(b - pw / 2, c - ph_arg, pw, ph_arg);
        Color inner = new Color(1f, 1f, 1f, 1f);
        bool useGray = false;
        if (!me)
        {
            inner = new Color(1f, 0f, 0f, 1f);
            if (!hasRedName)
            {
                if (string.IsNullOrEmpty(currStrLevel)) useGray = true;
                else
                {
                    inner = new Color(0f, 0f, 1f, 1f);
                    if (planet != 0)
                    {
                        inner = new Color(0f, 1f, 0f, 1f);
                        if (planet != 1) inner = new Color(1f, 0.9215686f, 0.015686275f, 1f);
                    }
                }
            }
        }
        if (useGray) a.SetGray(0x33ffff);
        else a.SetColor(inner);
        a.FillRect(b - (pw - 2) / 2, c - (ph_arg - 1), pw - 2, ph_arg - 2);
        return;
    }
    if (GameScr.parts == null || headPartId < 0 || headPartId >= GameScr.parts.Length || bodyPartId < 0 || bodyPartId >= GameScr.parts.Length || legPartId < 0 || legPartId >= GameScr.parts.Length)
    {
        return;
    }
    pl = GameScr.parts[headPartId];
    pb = GameScr.parts[bodyPartId];
    charHold = GameScr.parts[legPartId];
    if (pl == null || pb == null || charHold == null)
    {
        return;
    }
    if (modPartId > -1 && status != 0xE)
    {
        if (!ItemImageTemplate.lg_gde.ContainsKey(modPartId.ToString() + string.Empty))
        {
            ItemImageTemplate.lg_gde.Put(modPartId.ToString() + string.Empty, new ItemImageTemplate());
            ((Service)(object)Service.GetInstance()).requestModTemplate(modPartId);
        }
        else
        {
            ItemImageTemplate tpl = (ItemImageTemplate)ItemImageTemplate.lg_gde.get(modPartId.ToString() + string.Empty);
            if (f && tpl.shortArray_gda != null) paintCharFrame(a, tpl.shortArray_gda, b, c, d, true);
        }
    }
    int flip = 2;
    int trans = 0x18;
    int cdef = GraphicsAnchors.anchorTopRight;
    int dir = -1;
    if (d == 1)
    {
        flip = 0;
        trans = 0;
        cdef = 0;
        dir = 1;
    }
    if (status == 0xE)
    {
        if (((GameCanvas.gameTick % 4) + 4) % 4 > 0) a.DrawImageSimple(ItemMap.imageFlare, b, (c - ch) - 0xB, mGraphics.HCENTER | mGraphics.VCENTER);
        int extra = 0;
        if (headPartId == 0x59 || headPartId == 0x1C9 || headPartId == 0x1CC || headPartId == 0x1CD || headPartId == 0x1CE || headPartId == 0x1CF || headPartId == 0x1D0 || headPartId == 0x1D1 || headPartId == 0x1D2) extra = 0xF;
        if (headPartId == 0x50B) extra = 0x17;
        float red = settings.GetRed();
        float blue = settings.GetBlue();
        PartImage tileZ = charHold.entries_mjb[Char.intArrayArrayArray_fqp[e][2][0]];
        if (red == 0f && blue == 0f)
        {
            SmallImage.PaintPart(a, 0x342, b, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + extra + c - 2, flip, GraphicsAnchors.anchorTopCenter);
            SmallImage.PaintPart(a, 0x4F, b, (c - ch) - 8, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
            PartImage tile0 = pl.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            SmallImage.PaintPart(a, tile0.id, (tile0.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tile0.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans);
            PaintPart(a, e, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c);
            BodyPartSet pair0 = HasState(headPartId) ? GameScr.parts[resolvePartId(headPartId)] : pl;
            PartImage tileS = pair0.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            SmallImage.PaintPart(a, tileS.id, (tileS.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tileS.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans);
            PaintPart2(a, e, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c);
            paintRedEye(a, (tile0.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tile0.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans);
        }
        else
        {
            SmallImage.PaintPartRotated(a, 0x342, b, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + extra + c - 2, flip, GraphicsAnchors.anchorTopCenter, blue);
            SmallImage.PaintPart(a, 0x4F, b, (c - ch) - 8, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
            PartImage tile0 = pl.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            SmallImage.PaintPartRotated(a, tile0.id, (tile0.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tile0.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans, red);
            PaintEffect2(a, e, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c, blue);
            BodyPartSet pair0 = HasState(headPartId) ? GameScr.parts[resolvePartId(headPartId)] : pl;
            PartImage tileS = pair0.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            SmallImage.PaintPartRotated(a, tileS.id, (tileS.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tileS.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans, red);
            PaintEffect(a, e, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c, blue);
            paintRedEye(a, (tile0.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tile0.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans);
        }
    }
    else
    {
        float red = settings.GetRed();
        float green = settings.GetGreen();
        float blue = settings.GetBlue();
        PartImage tileZ = charHold.entries_mjb[Char.intArrayArrayArray_fqp[e][2][0]];
        if (red == 0f && green == 0f && blue == 0f)
        {
            PaintPart(a, e, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c);
            try
            {
            BodyPartSet pair0 = HasState(headPartId) ? GameScr.parts[resolvePartId(headPartId)] : pl;
            PartImage tileS = pair0.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            SmallImage.PaintPart(a, tileS.id, (tileS.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tileS.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans);
            PartImage tile1 = pb.entries_mjb[Char.intArrayArrayArray_fqp[e][1][0]];
            SmallImage.PaintPart(a, tile1.id, (tile1.dx + Char.intArrayArrayArray_fqp[e][1][1]) * dir + b, (tile1.dy - Char.intArrayArrayArray_fqp[e][1][2]) + c, flip, trans);
            PartImage tile2 = charHold.entries_mjb[Char.intArrayArrayArray_fqp[e][2][0]];
            SmallImage.PaintPart(a, tile2.id, (tile2.dx + Char.intArrayArrayArray_fqp[e][2][1]) * dir + b, (tile2.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c, flip, trans);
            PartImage tile0 = pl.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            paintRedEye(a, (tile0.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tile0.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(">>>>>>err: " + ex);
            }
        }
        else
        {
            PaintEffect2(a, e, (tileZ.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c, blue);
            try
            {
            BodyPartSet pair0 = HasState(headPartId) ? GameScr.parts[resolvePartId(headPartId)] : pl;
            PartImage tileS = pair0.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            SmallImage.PaintPartRotated(a, tileS.id, (tileS.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tileS.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans, red);
            PartImage tile1 = pb.entries_mjb[Char.intArrayArrayArray_fqp[e][1][0]];
            SmallImage.PaintPartRotated(a, tile1.id, (tile1.dx + Char.intArrayArrayArray_fqp[e][1][1]) * dir + b, (tile1.dy - Char.intArrayArrayArray_fqp[e][1][2]) + c, flip, trans, green);
            PartImage tile2 = charHold.entries_mjb[Char.intArrayArrayArray_fqp[e][2][0]];
            SmallImage.PaintPartRotated(a, tile2.id, (tile2.dx + Char.intArrayArrayArray_fqp[e][2][1]) * dir + b, (tile2.dy - Char.intArrayArrayArray_fqp[e][2][2]) + c, flip, trans, blue);
            PartImage tile0 = pl.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
            paintRedEye(a, (tile0.dx + Char.intArrayArrayArray_fqp[e][0][1]) * dir + b, (tile0.dy - Char.intArrayArrayArray_fqp[e][0][2]) + c, flip, trans);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(">>>>>>err: " + ex);
            }
        }
    }
    if (isMonkey == 1 || isBigForm) ch = 0x3C;
    else ch = pl.entries_mjb[Char.intArrayArrayArray_fqp[0][0][0]].dy + 10 + Char.intArrayArrayArray_fqp[0][0][2];
    if (e < Char.intArrayArrayArray_fqp.Length)
    {
        PartImage tileT = pl.entries_mjb[Char.intArrayArrayArray_fqp[e][0][0]];
        int adj = tileT.dy;
        if (Res.tan(adj) >= 0x16) adj = adj < 0 ? adj + 5 : adj - 5;
        if (Char.intArrayArrayArray_fqp[e][0].Length > 2)
        {
            headPaintY = (adj - Char.intArrayArrayArray_fqp[e][0][2]) + c;
            if (status == 1 && cID > 0 && !hideEyePaint)
            {
                bool bv = false;
                if (!isPunchKick && myskill != null) bv = myskill.template.type == 10 || myskill.template.type == 11;
                if (!bv && !isWaitMonkey && skillPaintRandomPaint == null && e != 0x17 && modPartId < 0)
                {
                    int t = GameCanvas.gameTick + cID;
                    if (t % 0x1E == 0 || isVisible)
                    {
                        a.DrawImageSimple(planet == 1 ? Char.eyeNamek : Char.eyeTraiDat, b + dir * -2, ((c - 0x20) - e) + (planet == 1 ? 10 : 0xB), cdef);
                    }
                }
            }
        }
    }
    if (eDanhHieu != null) eDanhHieu.Paint(a);
    if (eff != null) eff.Paint(a);
    paintHeadFlag(a);
}

// RVA: 0x153230 Offset: 0x151E30 VA: 0x10153230
public void SetState(short a) {
    uint x = 0xFFFFFFFF;
    uint y = 0xFFFFFFFF;
    if (mobFocus != null)
    {
        x = (uint)(ushort)mobFocus.x;
        y = (uint)(ushort)mobFocus.y;
    }
    if (charFocus != null && !charFocus.nameFlagDollar && !charFocus.nameFlagHash)
    {
        x = (uint)(ushort)charFocus.cx;
        y = (uint)(ushort)charFocus.cy;
    }
    ((Service)(object)Service.GetInstance()).sendMove((sbyte)a, (sbyte)cDir, (short)x, (short)y);
}

// RVA: 0x165170 Offset: 0x163D70 VA: 0x10165170
public bool CanJump() {
    bool result = false;
    int v = -1;
    SkinModModule skin = (SkinModModule)(object)SkinModModule.instance;
    if (skin.boolSetting_jsl.value)
    {
        if (skin.getMountSkinId() != -1)
        {
            v = ID_NEW_MOUNT + skin.getMountSkinId();
            goto Shared;
        }
    }
    
    for (int i = 0; i < arrItemBody.Length; i++)
    {
        Item it = arrItemBody[i];
        if (it != null && (it.template.type == 0x18 || it.template.type == 0x17))
        {
            if (it.template.part < 0) v = it.template.id;
            else v = it.template.part + ID_NEW_MOUNT;
            goto Shared;
        }
    }
    isVipMount = false;
    hasEventMount = false;
    paintAsMob = false;
    auraEffId = -1;
    if (ID_NEW_MOUNT <= v) auraEffId = v;
    return result;
    Shared:
    isVipMount = false;
    hasEventMount = false;
    paintAsMob = false;
    auraEffId = -1;
    if (v - 0x15D >= 0 && v - 0x15D < 3)
    {
        isVipMount = true;
        return true;
    }
    result = true;
    if (v == 0x18C)
    {
        hasEventMount = true;
        return true;
    }
    if (v == 0x214)
    {
        paintAsMob = true;
        return true;
    }
    if (ID_NEW_MOUNT <= v) auraEffId = v;
    return result;
}

// RVA: 0x161B50 Offset: 0x160750 VA: 0x10161B50
public void stopUseChargeSkill() {
    int mult = (isMonkey == 1 && !me) ? 2 : 1;
    searchFocus();
    if (status != 0x10)
    {
        if (TileMap.hasTileFlag(cx, cy - ch + 0x18, 0x2000) || cy < 0)
        {
            if (cy - ch < 0) cy = ch;
            cf = 7;
            status = 4;
            velX = 0;
            destX = 0;
            eProtect = null;
            return;
        }
    }
    int y0 = cy;
    bool found = false;
    if (Char.shortArray_fyc.Length != 0)
    {
        for (int i = 0; i < Char.shortArray_fyc.Length; i++)
        {
            if (Char.shortArray_fyc[i] == headPartId)
            {
                found = true;
                break;
            }
        }
    }
    if (found)
    {
        if (GameCanvas.gameTick % 3 == 0) moveStep++;
        if (moveStep > 4) moveStep = 0;
        cf = moveStep + 2;
    }
    else
    {
        moveStep++;
        if (moveStep > 8)
        {
            moveStep = 0;
            if (!me)
            {
                velY = 0;
                velX = 0;
            }
            superEffTick = 0;
        }
        cf = 8;
        if (Res.tan(velX) < 5 && me)
        {
            if (eProtect == null)
            {
                if (velY < 0) velY = 0;
                if (velY >= 0x11) velY = 0x10;
                cf = 7;
            }
            else
            {
                int dx = Res.tan(cx - eProtect.xEnd);
                int dy = Res.tan(cy - eProtect.yEnd);
                if (dx <= dy * 10 && (dx <= dy || dx < 0x31 || dy < 0x21)) cf = 7;
                else cf = 8;
            }
        }
        if (!me)
        {
            if (Res.tan(velX) < 2) velX = cDir * 2 * mult;
            if (velY != 0) cf = 7;
            if (Res.tan(velX) < 3)
            {
                destX++;
                if (destX > 0x20)
                {
                    status = 4;
                    velX = 0;
                    velY = 0;
                }
            }
        }
    }
    if (cDir == 1)
    {
        if (TileMap.hasTileFlag(chw + cx, cy - 1, 4))
        {
            velX = 0;
            cx = TileMap.snapXToTile(chw + cx) - chw;
            if (velY == 0) eProtect = null;
        }
    }
    else
    {
        if (TileMap.hasTileFlag((cx - chw) - 1, cy - 1, 8))
        {
            velX = 0;
            cx = (int)TileMap.size + chw + TileMap.snapXToTile((cx - chw) - 1);
            if (velY == 0) eProtect = null;
        }
    }
    cx += velX * mult;
    cy += velY * mult;
    if (!mountPaintOn && y0 == cy)
    {
        updateTick++;
        bobTick++;
        bobOffsetY += (bobDirFlag ? 0 : 1) * 2 - 1;
        if (bobTick == 10)
        {
            bobTick = 0;
            bobDirFlag = !bobDirFlag;
        }
        if (updateTick > 0x14)
        {
            actionDelay = 10;
            if (GameCanvas.gameTick % 3 == 0)
            {
                int off = cDir == 1 ? -0x11 : 0x1B;
                int unk = cDir == 1 ? 0 : 2;
                ServerEffect.SpawnRow(0x6F, cx + off, bobOffsetY + cy + 0xD, 1, unk);
            }
        }
    }
    if (!me) return;
    if (velX < 1)
    {
        if (velX < 0) velX++;
        else if (velY == 0)
        {
            status = 4;
            int off2 = 0;
            do
            {
                if ((TileMap.getTileTypeAtPixel(cx, cy + off2) & 2) != 0) break;
                if ((int)TileMap.size * TileMap.mapTileHeight - 0x18 < cy + off2) break;
                off2 += 0x18;
            } while (off2 < 0x96);
            actionDelay = 0x28;
            ((Service)(object)Service.GetInstance()).petInfo();
        }
    }
    else velX--;
    bool grounded = (TileMap.getTileTypeAtPixel(cx, cy + 0x14) & 2) != 0;
    if (!grounded) grounded = (TileMap.getTileTypeAtPixel(cx, cy + 0x28) & 2) != 0;
    if (grounded)
    {
        if (velY == 0) actionDelay = 0;
        savedY = 0;
        velY = 0;
        velX = 0;
        destX = 0;
        moveStep = 0;
        status = 4;
        spawnFootEffect(3);
    }
    if (Res.tan(cx - anchorX) < 0x61 && Res.tan(cy - anchorY) < 0x19) return;
    ((Service)(object)Service.GetInstance()).petInfo();
    return;
}

// RVA: 0x150880 Offset: 0x14F480 VA: 0x10150880
public void setAttack() {
  if (savedHeadPartId != -1) {
    headPartId = savedHeadPartId;
    savedHeadPartId = unchecked((int)0xffffffff);
  }
  if (savedLegPartId != -1) {
    legPartId = savedLegPartId;
    savedLegPartId = unchecked((int)0xffffffff);
  }
  if (savedBodyPartId != -1) {
    bodyPartId = savedBodyPartId;
    savedBodyPartId = unchecked((int)0xffffffff);
  }
  if (savedModPartId != -1) {
    modPartId = savedModPartId;
    savedModPartId = unchecked((int)0xffffffff);
  }
  return;
}

// RVA: 0x165130 Offset: 0x163D30 VA: 0x10165130
public void checkMountLanding() {
  if ((returnY - cy < 0x18) && (mountLanded == false)) {
    mountPaintTrans = 0 != 0;
    mountLanded = 1 != 0;
    mountLandDist = 0;
  }
  return;
}

// RVA: 0x16AEE0 Offset: 0x169AE0 VA: 0x1016AEE0
public int getClassColor() {
    bool ch3;
    int num4;
    int num5;
    int var1;
    int var2;
  var1 = cx;
  var2 = cy;
  ch3 = TileMap.hasTileFlag(var1, var2, 2);
  num4 = cy;
  if (ch3 == false) {
    num5 = 0;
    do {
      if (0x1d < num5) {
        return num4;
      }
      num5 = num5 + 1;
      var1 = cx;
      num4 = num4 + 0x18;
      ch3 = TileMap.hasTileFlag(var1, num4, 2);
    } while (ch3 == false);
    if (num4 != (num4 / 0x18) * 0x18) {
      num4 = (num4 / 0x18) * 0x18;
    }
  }
  return num4;
}

// RVA: 0x150500 Offset: 0x14F100 VA: 0x10150500
public void updateShadown() {
  needShadowUpdate = 0 != 0;
  return;
}


// RVA: 0x157BB0 Offset: 0x1567B0 VA: 0x10157BB0 Slot: 11
public virtual void searchItem() {
    if (useAltPaintPos)
    {
        if (!AutoRecallSettings.instance.kb_jho.value || !me)
        {
            cf = 0x17;
            searchTick++;
            if (searchTick < 0x97) return;
            useAltPaintPos = false;
            return;
        }
    }
    searchTick = 0;
    if (canPaintName) return;
    if (hideShadow) return;
    if (((ZoneInfoModule)(object)ZoneInfoModule.instance).IsTrackedBoss(this)) return;
    if (petFollow != null)
    {
        if (GameCanvas.gameTick % 3 == 0)
        {
            if (GetChar().cDir == 1) petFollow.targetX = cx - 0x14;
            if (GetChar().cDir == -1) petFollow.targetX = cx + 0x14;
            petFollow.targetY = cy - 0x28;
            petFollow.dir = cx < petFollow.x ? -1 : 1;
            if (petFollow.targetX < 100) petFollow.targetX = 100;
            if (TileMap.mapPixelWidth - 100 < petFollow.targetX) petFollow.targetX = TileMap.mapPixelWidth - 100;
        }
        petFollow.update();
    }
    if (!me && cHP <= 0 && clanId != -100 && status != 0xE && status != 5)
        resetFormAndReturn((short)cx, (short)cy);
    if (!autoJumpReady)
    {
        if (cHP < displayHp)
        {
            long half = (displayHp - cHP) >> 1;
            if (half < 1) half = 1;
            displayHp -= half;
        }
        else displayHp = cHP;
    }
    else
    {
        autoJumpTick++;
        if (autoJumpTick == 0x14)
        {
            autoJumpTick = 0;
            autoJumpReady = false;
        }
    }
    if (mountRemainTick != 0)
    {
        long now1 = mSystem.CurrentTimeMillis();
        mountSetTime = now1;
        if (now1 - mountSyncTime > 999)
        {
            mountSyncTime = mSystem.CurrentTimeMillis();
            mountRemainTick--;
        }
    }
    if (isPaintNewSkill)
    {
        if (GameCanvas.timeNow > timeReset_newSkill || status == 0xE || status == 5)
        {
            timeReset_newSkill = 0;
            isPaintNewSkill = false;
        }
        updateCharRun();
        if (isShadown)
        {
            setCharFallFromJump();
            return;
        }
        return;
    }
    if (!me && GameScr.stateFlagA) return;
    GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
    if (hasStatusEff2 && GameCanvas.gameTick % 10 == 0)
        EffecMn.addEff(new Effect(0x29, cx, cy, 3, 1, 1));
    if (needShadowUpdate)
    {
        needShadowUpdate = false;
        EffecMn.addEff(new Effect(0x27, cx, cy, 3, 3, 1));
    }
    if (hasStatusEff1 && GameCanvas.gameTick % 5 == 0)
        ServerEffect.SpawnOnEntityAlt(0x71, this, 1);
    if (protectEff)
    {
        int ey = headPaintY + 0x49;
        if (GameCanvas.gameTick % 5 == 0)
            eDanhHieu = new Effect(0x21, cx, ey, 3, 3, 1, settings.GetChannel(0x13));
        if (eDanhHieu != null)
        {
            eDanhHieu.getFrameKhangia();
            eDanhHieu.x = cx;
            eDanhHieu.y = ey;
        }
    }
    if (danhHieuEff)
    {
        if (eff == null)
        {
            object fontVal = GameCanvas.danhHieu.get(cID + string.Empty);
            if (fontVal is string)
            {
                string[] parts = Res.SplitString(((string)fontVal).Trim(), ",", 0);
                if (parts.Length >= 2)
                {
                    short p0 = short.Parse(parts[0]);
                    short p1 = short.Parse(parts[1]);
                    float ch_arg = p0 == 0x1F5 ? settings.GetChannel(9) : settings.GetSaturation();
                    eff = new Effect(p0, cx, headPaintY + 0x49, 1, -1, -1, ch_arg);
                    eff.timeExist = mSystem.CurrentTimeMillis() + p1 * 1000;
                }
            }
        }
        if (eff != null)
        {
            eff.getFrameKhangia();
            eff.x = cx;
            eff.y = headPaintY - 5;
            if (eff.timeExist <= mSystem.CurrentTimeMillis())
            {
                eff = null;
                GameCanvas.danhHieu.remove(cID + string.Empty);
            }
        }
    }
    if (charFocus != null && charFocus.cy < 0) charFocus = null;
    if (isBigForm) dirTick++;
    if (isMoving && settings.selectedPart < 4 && GameCanvas.gameTick % 0x19 == 0)
        ServerEffect.SpawnOnEntityAlt(0x72, this, 1);
    if (isSetPos)
    {
        tpos++;
        if (tpos != 1) return;
        tpos = 0;
        isSetPos = false;
        cx = xPos;
        cy = yPos;
        destY = 0;
        destX = 0;
        moveStep = 0;
        uint effId;
        if (typePos == 1)
        {
            if (me)
            {
                anchorX = cx;
                anchorY = cy;
            }
            eProtect = null;
            autoBlockFlagA = false;
            effId = 0xAD;
        }
        else effId = 0x3C;
        ServerEffect.addServerEffect((int)effId, cx, cy, 1);
        status = (TileMap.getTileTypeAtPixel(cx, cy) & 2) == 0 ? 4 : 1;
        return;
    }
    sendUseChargeSkill();
    if (autoBlockFlagB) return;
    if (isVisible)
    {
        if (GameCanvas.gameTick % 5 == 0)
            ServerEffect.addServerEffect(0x71, cx, cy, 1);
        cf = 0x17;
        long now2 = mSystem.CurrentTimeMillis();
        if (now2 - lastTickTime > 999)
        {
            rideBlockCount--;
            lastTickTime = now2;
            if (rideBlockCount < 0)
            {
                isVisible = false;
                pkFlagWindow = 0;
                if (me)
                {
                    GetChar().isActionLocked = false;
                    GameScr.getNpcTask().fireRefreshTick = 0;
                    GameScr.getNpcTask().fireCycleActive = false;
                }
            }
        }
        if (TileMap.size <= 0 || TileMap.getTileType(cx / TileMap.size, cy / TileMap.size) != 0) return;
        updateTick++;
        bobTick++;
        bobOffsetY += bobDirFlag ? -1 : 1;
        if (bobTick != 10) return;
        bobTick = 0;
        bobDirFlag = !bobDirFlag;
        return;
    }
    if (isWaitMonkey)
    {
        isActionLocked = true;
        cf = 0x11;
        if (GameCanvas.gameTick % 5 == 0)
        {
            ServerEffect.SpawnAtScaled(0x9A, cx, cy - 10, 2, settings.GetChannel(0xD));
            ServerEffect.SpawnAtScaled(1, cx, cy + 10, 1, settings.GetChannel(0xD));
        }
        pkCounter2++;
        if (pkCounter2 != 500) return;
        isWaitMonkey = false;
        isActionLocked = false;
        return;
    }
    if (!skillStateZ)
    {
        if (skillStateY)
        {
            updateCharInBridge();
            updateMount();
            shortArray_fnv = null;
            eProtect = null;
            pkCounter++;
            if (TileMap.hasTileFlag(cx, cy - ch, 0x2000))
            {
                skillStateY = false;
                isPunchKick = false;
                autoRunning = false;
                if (!me) return;
                if (status == 0xE || status == 5) return;
                isActionLocked = false;
                return;
            }
            if (pkCounter == 0x14) pkStartTime = mSystem.CurrentTimeMillis();
            if (pkCounter <= 0x14)
            {
                if (status != 0xE) status = 3;
                velY = -3;
                cy -= 3;
                cf = 7;
                return;
            }
            pkCheckTime = mSystem.CurrentTimeMillis();
            long elapsed = pkCheckTime - pkStartTime;
            if (elapsed <= (long)pkFlagWindow && elapsed < 0xBB9 && pkCounter2 < 500)
            {
                cf = 0x20;
                if (planet == 0 && GameCanvas.gameTick % 3 == 0)
                    ServerEffect.SpawnAtScaled(0x99, cx, cy - ch, 2, settings.GetChannel(10));
                if (TileMap.mapID == 0xAA && (planet == 2 || planet == 1) && GameCanvas.gameTick % 3 == 0)
                    ServerEffect.SpawnAtScaled(0x99, cx, cy - ch, 2, settings.GetChannel(planet == 1 ? 0xB : 0xE));
                pkCounter2++;
                return;
            }
            mSystem.println("<*> 12 kết thúc skill  qua cau kinh khi \tFLY " + currStrLevel);
            skillStateY = false;
            if (me)
            {
                autoRunning = true;
                isPunchKick = true;
                short sidx = GetChar().myskill.skillId;
                if (sidx < GameScr.sks.Length)
                {
                    SetAutoSkill(GameScr.sks[sidx], TileMap.hasTileFlag(GetChar().cx, GetChar().cy, 2) ? 0 : 1);
                    return;
                }
            }
            else if (TileMap.mapID == 0xAA)
            {
                autoRunning = true;
                isPunchKick = true;
                SetAutoSkill(GameScr.sks[skillTemplateId], TileMap.hasTileFlag(cx, cy, 2) ? 0 : 1);
                return;
            }
        }
        if (me && GameCanvas.isTouch)
        {
            bool positioned = false;
            if (charFocus != null && charFocus.cID > -1 && charFocus.cx > 100 && charFocus.cx < TileMap.mapPixelWidth - 100 && getEnterWaypoint() == null && getOfflineWaypoint() == null && !IsFocus())
            {
                if (TileMap.mapID != 0x33 && TileMap.mapID != 0x34)
                {
                    Panel scr = (Panel)(object)GameCanvas.panel;
                    if (scr.vPlayerMenu.Size() > 0)
                    {
                        GameScr canvas = GameScr.getNpcTask();
                        if (canvas.mh_ies == null)
                        {
                            if (Res.tan(cx - charFocus.cx) < 0x3C && Res.tan(cy - charFocus.cy) < 0x28)
                            {
                                if (cmdMenu == null)
                                {
                                    cmdMenu = new Command(mResources.MENU, 0x2B67);
                                    cmdMenu.isPlaySoundButton = false;
                                }
                                cmdMenu.x = charFocus.cx - GameScr.camX;
                                cmdMenu.y = (charFocus.cy - GameScr.camY) - charFocus.ch - 0x1E;
                                positioned = true;
                            }
                        }
                    }
                }
            }
            if (!positioned)
            {
                cmdMenu = null;
            }
        }
        if (isShadown) setCharFallFromJump();
        if (chatInfo != null) chatInfo.update();
        if (paintPosTimer > 0) paintPosTimer--;
        if (resultTest > 0 && (GameCanvas.gameTick & 1) == 0)
        {
            resultTest--;
            if (resultTest == 0x1E || resultTest == 0x3C) resultTest = 0;
        }
        updateMount();
        if (mobMe != null)
        {
            bool atkGo = tMobMeBorn == 0;
            if (!atkGo)
            {
                tMobMeBorn--;
                atkGo = tMobMeBorn == 0;
            }
            if (atkGo)
            {
                mobMe.xFirst = (cDir == 1 ? -0x1E : 0x1E) + cx;
                mobMe.yFirst = cy - 0x3C;
                int dx = mobMe.xFirst - mobMe.x;
                mobMe.x += dx / 4;
                int dy = mobMe.yFirst - mobMe.y;
                mobMe.y += dy / 4;
                mobMe.dir = cDir;
            }
        }
        if (dart != null) dart.endMe();
        if (skillPaint != null) skillPaint.update();
        updateCharInBridge();
        if (holdEffID != 0)
        {
            if (GameCanvas.gameTick % 5 != 0) return;
            EffecMn.addEff(new Effect(0x20, cx, cy + 0x18, 3, 5, 1));
            return;
        }
        if (hasStatusEff1) return;
        if (hasStatusEff2) return;
        if (holder)
        {
            if (mobHold != null && (mobHold.status == 0xE || mobHold.status == 5)) setDefaultBody();
            if (lastNormalSkill != null && lastNormalSkill.status == 1) setDefaultBody();
            if (me && status == 2 && eProtect != null)
            {
                holder = false;
                mobHold = null;
                lastNormalSkill = null;
            }
            cf = TileMap.hasTileFlag(cx, cy, 2) ? 0x10 : 0x1F;
            return;
        }
        if (cHP > 0)
        {
            for (int i = 0; i < vEff.Size(); i++)
            {
                TimedEffectTemplate tpl = (TimedEffectTemplate)vEff.Get(i);
                sbyte ttype = tpl.cq_gxp.value;
                if (ttype == 0 || ttype == 0xC)
                {
                    if (GameCanvas.isEff1)
                    {
                        cHP += tpl.level;
                        cMP += tpl.level;
                    }
                }
                else if (ttype == 4 || ttype == 0x11)
                {
                    if (GameCanvas.isEff1) cHP += tpl.level;
                }
                else if (ttype == 0xD)
                {
                    if (GameCanvas.isEff1)
                    {
                        cHP -= cMaxHP * 3 / 100;
                        if (cHP < 1) cHP = 1;
                    }
                }
            }
            if (hpRegen > 0 && GameCanvas.isEff2) cHP += hpRegen;
            if (mpRegen > 0 && GameCanvas.isEff2) cMP += mpRegen;
            if (cMaxHP <= cHP) cHP = cMaxHP;
            if (cMaxMP <= cMP) cMP = cMaxMP;
        }
        if (cmtoChar)
        {
            GameScr.camDestX = cx - GameScr.halfScreenWidth;
            GameScr.camDestY = cy - GameScr.heightTwoThirds;
            if (!GameCanvas.isTouchControl) GameScr.camDestX += GameScr.widthSixth * cDir;
        }
        tick = (tick + 1) % 100;
        if (!me)
        {
            removeProtectEff();
            if (status == 1 || status == 6)
            {
                bool popped = false;
                if (eProtect != null)
                {
                    if (Res.tan(cx - eProtect.xEnd) < 0x11 && Res.tan(cy - eProtect.yEnd) < 0x19)
                    {
                        cx = eProtect.xEnd;
                        cy = eProtect.yEnd;
                        eProtect = null;
                        if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) == 0)
                        {
                            status = 4;
                            velY = 0;
                            moveStep = 0;
                            goto TakePoint;
                        }
                        else
                        {
                            status = 1;
                            destY = 0;
                            GameCanvas.Instance().startDust(-1, cx + 8, cy);
                            GameCanvas.Instance().startDust(1, cx - 8, cy);
                            goto TakePoint;
                        }
                    }
                    else
                    {
                        if ((prevStatus == 10 || cf == 8) && currentMovePoint.Size() > 0)
                            goto TakePoint;
                        if (eProtect != null && cy == eProtect.yEnd)
                        {
                            if (cx != eProtect.xEnd)
                            {
                                cx = (eProtect.xEnd + cx) / 2;
                                cf = GameCanvas.gameTick % 5 + 2;
                            }
                        }
                        else if (eProtect != null && cy < eProtect.yEnd)
                        {
                            cf = 0xC;
                            cx = (eProtect.xEnd + cx) / 2;
                            if (velY < 0) velY = 0;
                            cy += velY;
                            if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) != 0)
                            {
                                GameCanvas.Instance().startDust(-1, cx + 8, cy);
                                GameCanvas.Instance().startDust(1, cx - 8, cy);
                            }
                            velY++;
                            if (velY > 16)
                                cy = (eProtect.yEnd + cy) / 2;
                        }
                        else
                        {
                            cf = 7;
                            cx = (eProtect.xEnd + cx) / 2;
                            cy = (eProtect.yEnd + cy) / 2;
                        }
                        goto AfterTake;
                    }
                }
            TakePoint:
                if (currentMovePoint.Size() > 0)
                {
                    eProtect = (MovePoint)currentMovePoint.FirstElement();
                    currentMovePoint.RemoveAt(0);
                    popped = true;
                }
            AfterTake:
                if (eProtect != null && popped)
                {
                    if (eProtect.status == 2)
                    {
                        if ((TileMap.getTileTypeAtPixel(cx, cy + 0xC) & 2) == 0)
                        {
                            status = 10;
                            moveStep = 0;
                            destX = 0;
                            velX = (cx - eProtect.xEnd) / -10;
                            velY = (cy - eProtect.yEnd) / -10;
                            if (cx == eProtect.xEnd || cx - eProtect.xEnd < 0)
                            {
                                if (cx - eProtect.xEnd < 0) cDir = 1;
                            }
                            else cDir = -1;
                        }
                        else
                        {
                            status = 2;
                            if (cx == eProtect.xEnd || cx - eProtect.xEnd < 0)
                            {
                                if (cx - eProtect.xEnd < 0) cDir = 1;
                            }
                            else cDir = -1;
                            velX = baseSpeed * cDir;
                            velY = 0;
                        }
                    }
                    else if (eProtect.status == 3)
                    {
                        if ((TileMap.getTileTypeAtPixel(cx, cy + 0x17) & 2) == 0)
                        {
                            status = 10;
                            moveStep = 0;
                            destX = 0;
                            velX = (cx - eProtect.xEnd) / -10;
                            velY = (cy - eProtect.yEnd) / -10;
                            if (cx != eProtect.xEnd && cx - eProtect.xEnd > 0) cDir = -1;
                            else if (cx - eProtect.xEnd < 0) cDir = 1;
                        }
                        else
                        {
                            status = 3;
                            GameCanvas.Instance().startDust(-1, cx + 8, cy);
                            GameCanvas.Instance().startDust(1, cx - 8, cy);
                            if (cx != eProtect.xEnd && cx - eProtect.xEnd > 0) cDir = -1;
                            else if (cx - eProtect.xEnd < 0) cDir = 1;
                            int dist3 = Res.tan(cx - eProtect.xEnd);
                            velX = (dist3 / 10) * cDir;
                            velY = -10;
                        }
                    }
                    else if (eProtect.status == 4)
                    {
                        status = 4;
                        if (cx == eProtect.xEnd || cx - eProtect.xEnd < 0)
                        {
                            if (cx - eProtect.xEnd < 0) cDir = 1;
                        }
                        else cDir = -1;
                        int dist4 = Res.tan(cx - eProtect.xEnd);
                        velX = (dist4 / 9) * cDir;
                        velY = 0;
                    }
                    else
                    {
                        cx = eProtect.xEnd;
                        cy = eProtect.yEnd;
                        eProtect = null;
                    }
                }
            }
        }
        else
        {
            if (charFocus != null && !GameScr.ll_hpz.contains(charFocus)) charFocus = null;
            if (cx < 10)
            {
                velX = 0;
                cx = 10;
            }
            else if (cx > TileMap.mapPixelWidth - 10)
            {
                cx = TileMap.mapPixelWidth - 10;
                velX = 0;
            }
            if (!ischangingMap)
            {
                if (!((AutoMapEngine)(object)AutoMapEngine.instance).canChangeMap() && isInWaypointZone())
                {
                    Service svc = (Service)(object)Service.GetInstance();
                    svc.petInfo();
                    if (!TileMap.isSpawnMap())
                    {
                        Service svc2 = (Service)(object)Service.GetInstance();
                        svc2.getMapOffline();
                    }
                    else
                    {
                        Service svc3 = (Service)(object)Service.GetInstance();
                        svc3.androidPack();
                        ischangingMap = true;
                    }
                    isLockKey = true;
                    ischangingMap = true;
                    GameCanvas.updateBG();
                    GameCanvas.clearKeyPressed();
                    TopNotifyBanner.Start();
                    return;
                }
            }
        }
        if (status != 4)
        {
            if (Res.tan(cx - anchorX) + Res.tan(cy - anchorY) > 0x45 && (cy == anchorY || cy - anchorY < 0) && me)
                ((Service)(object)Service.GetInstance()).petInfo();
        }
        if (isActionLocked) eProtect = null;
        if (eProtect != null)
        {
            if (Res.tan(cx - eProtect.xEnd) < 0x11 && Res.tan(cy - eProtect.yEnd) < 0x11)
            {
                cx = (eProtect.xEnd + cx) / 2;
                cy = eProtect.yEnd;
                eProtect = null;
                GameScr.getNpcTask().hasPendingClick = false;
                clearTask();
                velY = 0;
                velX = 0;
                if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) == 0) setDefaultWeapon();
                else status = 1;
                ((Service)(object)Service.GetInstance()).petInfo();
            }
            else
            {
                cDir = cx < eProtect.xEnd ? 1 : -1;
                if (!TileMap.hasTileFlag(cx, cy, 2))
                {
                    if (eProtect.yEnd < cy + 10)
                    {
                        status = 10;
                        velY = -5;
                        if (Res.tan(cy - eProtect.yEnd) < 0xB) cy = eProtect.yEnd;
                        if (Res.tan(cy - eProtect.yEnd) < 0xB) velY = 0;
                        if (Res.tan(cx - eProtect.xEnd) < 0xB) velX = 0;
                        else velX = baseSpeed * cDir;
                    }
                    else if (!TileMap.hasTileFlag(cx, cy, 2))
                    {
                        if (status == 10 || status == 2) velY = 0;
                        status = 4;
                    }
                    else
                    {
                        eProtect = null;
                        GameScr.getNpcTask().hasPendingClick = false;
                        status = 1;
                        velY = 0;
                        velX = 0;
                        clearTask();
                    }
                }
                if (cy < eProtect.yEnd)
                {
                    if (cDir == 1)
                    {
                        if (TileMap.hasTileFlag(chw + cx, cy - chh, 4))
                        {
                            velY = 0;
                            velX = 0;
                            status = 4;
                            eProtect = null;
                            GameScr.getNpcTask().hasPendingClick = false;
                            clearTask();
                        }
                    }
                    else if (TileMap.hasTileFlag((cx - chw) - 1, cy - chh, 8))
                    {
                        velY = 0;
                        velX = 0;
                        status = 4;
                        eProtect = null;
                        GameScr.getNpcTask().hasPendingClick = false;
                        clearTask();
                    }
                }
                else if (eProtect != null)
                {
                    status = 2;
                    velX = baseSpeed * cDir;
                    velY = 0;
                    if (Res.tan(cx - eProtect.xEnd) < 0xB)
                    {
                        if (cy < eProtect.yEnd)
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                int xx = (cDir != 1 ? -chw : chw) + eProtect.xEnd;
                                if (TileMap.hasTileFlag(xx, chh * k + cy, 2))
                                {
                                    eProtect = null;
                                    GameScr.getNpcTask().hasPendingClick = false;
                                    status = 1;
                                    velY = 0;
                                    velX = 0;
                                    clearTask();
                                    break;
                                }
                            }
                            if (eProtect != null)
                            {
                                SoundMn.GetInstance().stopAll();
                                cx = eProtect.xEnd;
                                status = 10;
                                velY = -5;
                                velX = 0;
                                mSystem.println("Jum lun");
                            }
                        }
                        else
                        {
                            SoundMn.GetInstance().stopAll();
                            cx = eProtect.xEnd;
                            status = 10;
                            velY = -5;
                            velX = 0;
                        }
                    }
                    if (eProtect != null)
                    {
                        int wx = cDir == 1 ? chw + cx : (cx - chw) - 1;
                        int wflag = cDir == 1 ? 4 : 8;
                        if (TileMap.hasTileFlag(wx, cy - chh, wflag))
                        {
                            velX = baseSpeed * cDir;
                            status = 10;
                            velY = -5;
                        }
                    }
                }
            }
        }
        useSkillNotFocus();
        switch (status)
        {
            case 1:
                ShowChatInfo();
                break;
            case 2:
                updateSuperEff();
                break;
            case 3:
                hide();
                break;
            case 4:
                setPartOld();
                break;
            case 5:
                updateResetMove();
                break;
            case 6:
                if (isInjure < 1)
                {
                    cf = 0;
                }
                else if (prevStatus == 10)
                {
                    cx += velX;
                }
                else if (cf < 2)
                {
                    moveStep++;
                    cf = moveStep < 7 ? 1 : 0;
                    if (moveStep > 10) moveStep = 0;
                }
                if (cf != 7 && cf != 0xC)
                {
                    if ((TileMap.getTileTypeAtPixel(cx, cy + 1) & 2) == 0)
                    {
                        velX = 0;
                        velY = 0;
                        status = 4;
                        cf = 7;
                    }
                }
                if (!me)
                {
                    destY++;
                    if (destY > 10)
                    {
                        if ((TileMap.getTileTypeAtPixel(cx, cy + 1) & 2) == 0) cy += 5;
                        else cf = 0;
                    }
                    if (destY > 0x32)
                    {
                        destY = 0;
                        eProtect = null;
                    }
                }
                break;
            case 9:
                isVisible = false;
                if (isResetMove)
                {
                    isResetMove = false;
                    SoundMn.GetInstance().soundOptionHook();
                    ((Service)(object)Service.GetInstance()).sendAction(3);
                }
                cx += cDir * velX;
                cy += jumpOffsetY;
                jumpOffsetY++;
                cf = moveStep == 0 ? 7 : 0x17;
                if (jumpOffsetY == -3) cf = 8;
                else if (jumpOffsetY == -2) cf = 9;
                else if (jumpOffsetY == -1) cf = 10;
                else if (jumpOffsetY == 0) cf = 0xB;
                if (jumpOffsetY == 0)
                {
                    status = 6;
                    destY = 0;
                    if (currentMovePoint != null && currentMovePoint.Size() > 0)
                    {
                        MovePoint firstRect = (MovePoint)currentMovePoint.FirstElement();
                        if (firstRect != null) firstRect.status = 4;
                    }
                    isJump = true;
                    moveStep = 0;
                    velY = 1;
                }
                break;
            case 10:
                stopUseChargeSkill();
                break;
            case 0xC:
                removeSleepEff();
                break;
            case 0xE:
                moveStep++;
                if (moveStep > 0x1E) moveStep = 0;
                cf = moveStep % 0xF > 4 ? 1 : 0;
                break;
            case 0x10:
                TopNotifyBanner.Stop();
                GameCanvas.resetBg();
                eProtect = null;
                moveStep++;
                cx += (destX - cx) / 4;
                if (moveStep < 8) cy += -10 + moveStep;
                else cy += (destY - cy) / 4;
                if (Res.tan(destX - cx) < 4 && Res.tan(destY - cy) < 10)
                {
                    cx = destX;
                    cy = destY;
                    status = 1;
                    destY = 0;
                    ischangingMap = false;
                    ((Service)(object)Service.GetInstance()).petInfo();
                }
                cf = 0x17;
                break;
        }
        if (isInjure > 0)
        {
            cf = 0x17;
            isInjure--;
        }
        if (dieReturnX != 0 || dieReturnY != 0)
        {
            resetFormAndReturn(dieReturnX, dieReturnY);
            dieReturnX = 0;
            dieReturnY = 0;
        }
        if (shortArray_fnv != null)
        {
            if (shortArray_fnv[0] == 0)
            {
                shortArray_fnv[0]++;
                ServerEffect.SpawnOnEntityAlt(0x3C, this, 1);
            }
            else if (shortArray_fnv[0] < 10)
            {
                shortArray_fnv[0]++;
            }
            else
            {
                cx = shortArray_fnv[1];
                cy = shortArray_fnv[2];
                shortArray_fnv = null;
                ServerEffect.SpawnOnEntityAlt(0x3C, this, 1);
                if (me)
                {
                    if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) == 0)
                    {
                        status = 4;
                        GetChar().SetAutoSkill2(GameScr.sks[38], 1);
                    }
                    else
                    {
                        ((Service)(object)Service.GetInstance()).petInfo();
                        GetChar().SetAutoSkill2(GameScr.sks[38], 0);
                    }
                }
            }
        }
        if (status != 10) bobOffsetY = 0;
        if (isResetMove)
        {
            cf = 0x11;
            if (GameCanvas.gameTick % 4 == 0)
                ServerEffect.addServerEffect(1, cx, GameCanvas.transY + cy, 1);
            if (me)
            {
                long now4 = mSystem.CurrentTimeMillis();
                if (now4 - pkStartTime > 999)
                {
                    mSystem.println("%= " + myskill.damage);
                    pkStartTime = now4;
                    short pct = myskill.damage;
                    cHP += cMaxHP * pct / 100;
                    cMP += cMaxMP * pct / 100;
                    if (cHP <= cMaxHP)
                    {
                        string msg1 = "+" + NinjaUtil.getDate2(cMaxHP * pct / 100) + " " + mResources.HP;
                        GameScr.addFlyText(msg1, cx, cy - ch - 0x14, 0, -1, mFont.HP);
                    }
                    if (cMP <= cMaxMP)
                    {
                        string msg2 = "+" + NinjaUtil.getDate2(cMaxMP * pct / 100) + " " + mResources.KI;
                        GameScr.addFlyText(msg2, cx, cy - ch - 0x14, 0, -2, mFont.MP);
                    }
                    ((Service)(object)Service.GetInstance()).sendAction(2);
                }
                if (now4 - autoSkillTime > 15000)
                {
                    isResetMove = false;
                    SoundMn.GetInstance().soundOptionHook();
                    ((Service)(object)Service.GetInstance()).sendAction(3);
                }
            }
        }
        if (markerBlocked)
        {
            if (!me)
            {
                status = 3;
                velY = -8;
                if (cy <= TileMap.mapPixelHeight - 0xF0)
                {
                    markerBlocked = false;
                    velY = 0;
                    status = 1;
                }
            }
            else
            {
                isLockKey = true;
                status = 3;
                velY = -8;
                if (cy <= TileMap.mapPixelHeight - 0xF0)
                {
                    markerBlocked = false;
                    isLockKey = false;
                    status = 4;
                }
            }
        }
        updateSkillStand();
        if (fraEff != null)
        {
            for (int i2 = 0; i2 < fraEff.Size(); i2++)
            {
                Effect eff_arg = (Effect)fraEff.Get(i2);
                eff_arg.getFrameKhangia();
            }
        }
        if (headPartId == 0x3A6)
        {
            if (GameCanvas.timeNow > boxSortNextTime)
            {
                redEyeFrameIdx++;
                if (redEyeFrameIdx > intArray_fxi.Length - 1)
                {
                    redEyeFrameIdx = 0;
                    boxSortNextTime = GameCanvas.timeNow + Res.random_Am(2000, 0xDAC);
                    intArray_fxi = intArray_fxh;
                    if (Res.atan(2) == 0) intArray_fxi = intArray_fxg;
                }
            }
            else redEyeFrameIdx = 0;
        }
        if (HasState(headPartId))
        {
            animPhaseTick++;
            if (animPhaseTick < 0x2711) return;
        }
        animPhaseTick = 0;
        return;
    }
    else
    {
        pkCounter2++;
        bool onGround = TileMap.hasTileFlag(GetChar().cx, GetChar().cy, 2);
        updateCharInBridge();
        updateMount();
        shortArray_fnv = null;
        eProtect = null;
        cf = 0x11;
        if (!onGround && planet != 2) cf = 0xC;
        if (planet == 2)
        {
            if (TileMap.mapID == 0xAA)
            {
                if ((GameCanvas.gameTick & 1) == 0)
                {
                    if (cDir == 1)
                    {
                        ServerEffect.SpawnAtScaled(0x46, cx - 0x12, (cy - ch / 2) + 8, 1, settings.GetChannel(0xE));
                        ServerEffect.SpawnAtScaled(0x46, cx + 0x17, (cy - ch / 2) + 0xF, 1, settings.GetChannel(0xE));
                    }
                    else
                    {
                        ServerEffect.SpawnAtScaled(0x46, cx + 0x12, (cy - ch / 2) + 8, 1, settings.GetChannel(0xE));
                        ServerEffect.SpawnAtScaled(0x46, cx - 0x17, (cy - ch / 2) + 0xF, 1, settings.GetChannel(0xE));
                    }
                }
            }
            else
            {
                if (GameCanvas.gameTick % 3 == 0)
                    ServerEffect.SpawnAtScaled(0x9A, cx, (cy - ch / 2) + 10, 1, settings.GetChannel(0xE));
                if (GameCanvas.gameTick % 5 == 0)
                    ServerEffect.SpawnAtScaled(0x72, cx + Res.random_Am(-20, 20), cy + Res.random_Am(-20, 20), 1, settings.GetChannel(0xE));
            }
        }
        if (planet == 1 && (GameCanvas.gameTick & 1) == 0)
        {
            if (cDir == 1)
            {
                ServerEffect.SpawnAtScaled(0x46, cx - 0x12, (cy - ch / 2) + 8, 1, settings.GetChannel(0xB));
                ServerEffect.SpawnAtScaled(0x46, cx + 0x17, (cy - ch / 2) + 0xF, 1, settings.GetChannel(0xB));
            }
            else
            {
                ServerEffect.SpawnAtScaled(0x46, cx + 0x12, (cy - ch / 2) + 8, 1, settings.GetChannel(0xB));
                ServerEffect.SpawnAtScaled(0x46, cx - 0x17, (cy - ch / 2) + 0xF, 1, settings.GetChannel(0xB));
            }
        }
        if (planet == 0 && (GameCanvas.gameTick & 1) == 0)
        {
            if (cDir == 1)
            {
                ServerEffect.SpawnAtScaled(0x46, cx - 0x12, (cy - ch / 2) + 8, 1, settings.GetChannel(10));
                ServerEffect.SpawnAtScaled(0x46, cx + 0x17, (cy - ch / 2) + 0xF, 1, settings.GetChannel(10));
            }
            else
            {
                ServerEffect.SpawnAtScaled(0x46, cx + 0x12, (cy - ch / 2) + 8, 1, settings.GetChannel(10));
                ServerEffect.SpawnAtScaled(0x46, cx - 0x17, (cy - ch / 2) + 0xF, 1, settings.GetChannel(10));
            }
        }
        pkCheckTime = mSystem.CurrentTimeMillis();
        mSystem.println("  7.5 gong namekLazer " + currStrLevel + "_" + planet);
        long elapsed2 = pkCheckTime - pkStartTime;
        if (elapsed2 <= (long)pkFlagWindow && elapsed2 < 0xBB9 && pkCounter2 < 500) return;
        mSystem.println("<*> 8  namekLazer gong xong " + currStrLevel);
        isPunchKick = false;
        skillStateY = false;
        autoRunning = false;
        if (me && status != 0xE && status != 5) isActionLocked = false;
        skillStateZ = false;
        _ = myskill;
        
        if (!me)
        {
            if (planet == 2)
            {
                SetAutoSkill(GameScr.sks[skillTemplateId], onGround ? 0 : 1);
                mSystem.println("<*> 10 xay da xong 111   " + skillTemplateId);
            }
            if (planet == 1)
            {
                SetAutoSkill(GameScr.sks[skillTemplateId], onGround ? 0 : 1);
                mSystem.println("<*> 10 C_NAMEC xong 222   " + skillTemplateId);
            }
            if (planet == 0)
            {
                SetAutoSkill(GameScr.sks[skillTemplateId], onGround ? 0 : 1);
                mSystem.println("<*> 10  C_TRAIDAT xong 333   " + skillTemplateId);
            }
        }
        else
        {
            if (planet == 2)
            {
                mSystem.println("<*> 9 [me] xay da xong  " + GetChar().myskill.skillId);
                GetChar().SetAutoSkill2(GameScr.sks[GetChar().myskill.skillId], onGround ? 0 : 1);
            }
            if (planet == 1)
            {
                mSystem.println("<*> 9 [me] namec xong " + GetChar().myskill.skillId);
                autoRunning = true;
                GetChar().SetAutoSkill(GameScr.sks[GetChar().myskill.skillId], onGround ? 0 : 1);
            }
            if (planet == 0)
            {
                mSystem.println("<*> 9 [me] namec xong " + GetChar().myskill.skillId);
                GetChar().SetAutoSkill(GameScr.sks[GetChar().myskill.skillId], onGround ? 0 : 1);
            }
            if (GetChar().myskill.skillId > 0x4C && GetChar().myskill.skillId < 0x54)
                ((Service)(object)Service.GetInstance()).sendAction(4);
        }
        short sk = (GetChar() != null && GetChar().myskill != null) ? GetChar().myskill.skillId : (short)0;
        if (planet == 2 && status != 0xE && status != 5 && (sk < 0x4D || sk > 0x53))
            GameScr.getNpcTask().startChargeBall(cx, cy);
        mSystem.println("<*> 11 Hoàn thành skill not focus -  STAND");
        return;
    }
}

// RVA: 0x169FF0 Offset: 0x168BF0 VA: 0x10169FF0
private void paintNameAboveHead(mGraphics a) {
    int resolvedHead = resolvePartId(headPartId);
    if (GameScr.parts == null || resolvedHead < 0 || resolvedHead >= GameScr.parts.Length || GameScr.parts[resolvedHead] == null || cf < 0 || cf >= Char.intArrayArrayArray_fqp.Length)
    {
        return;
    }
    BodyPartSet pair = GameScr.parts[resolvedHead];
    int[][] rows = Char.intArrayArrayArray_fqp[cf];
    int[] row0 = rows[0];
    PartImage entry = pair.entries_mjb[row0[0]];
    int dy = row0[2] - entry.dy;
    int yOff = dy + 5;
    if (isInvisiblez && !me) return;
    if (!me)
    {
        if (TileMap.mapID == 0x71 && cy > 0x167) return;
        Char cache = Char.myChar;
        if (cache != null)
        {
            bool isLeader;
            if (cache.clan == null) isLeader = false;
            else isLeader = clanId == cache.clan.ID;
            bool isClass35 = cTypePk == 3 || cTypePk == 5;
            sbyte cls = cTypePk;
            if (currStrLevel != null)
            {
                if (currStrLevel.StartsWith("$"))
                {
                    currStrLevel = currStrLevel.Substring(1);
                    nameFlagDollar = true;
                }
                if (currStrLevel.StartsWith("#"))
                {
                    currStrLevel = currStrLevel.Substring(1);
                    nameFlagHash = true;
                }
                Char mc = GetChar();
                if (mc != null)
                {
                    if (mc.charFocus != null && mc.charFocus == Char.GetChar())
                    {
                        yOff = dy + 10;
                        paintHpBar(a, cx, cy - yOff + 3);
                        if (mainImg != null && mFont.tahoma_7 != null)
                        {
                            int fontH0 = mFont.tahoma_7.GetFontHeight();
                            if (GameCanvas.gameTick % 5 == 0) mainImgFrame++;
                            if (mainImg.frameCount <= mainImgFrame) mainImgFrame = 0;
                            mainImg.Paint(mainImgFrame, cx - mainImg.frameWidth / 2, cy - mainImg.frameHeight - fontH0 - yOff - 2, 0, mGraphics.TOP | mGraphics.LEFT, a);
                        }
                    }
                    mFont font = mFont.tahoma_7_white;
                    if (font != null)
                    {
                        int fh = font.GetFontHeight();
                        yOff += fh;
                        mFont chosen = mFont.tahoma_7b_white;
                        if (!nameFlagDollar && !nameFlagHash)
                        {
                            if (isClass35) chosen = mFont.tahoma_7b_red;
                            else if (cls == 4) chosen = mFont.tahoma_7b_yellow;
                            else if (isLeader) chosen = mFont.tahoma_7b_green;
                        }
                        else
                        {
                            chosen = mFont.tahoma_7b_blue;
                        }
                        if (TileMap.mapID == 0xAA)
                        {
                            if (flagImgId == 0x915) chosen = mFont.tahoma_7b_blue;
                            else if (flagImgId == 0x913) chosen = mFont.tahoma_7b_red;
                        }
                        if (cls == 4) isClass35 = true;
                        if (isClass35 || paintName)
                        {
                            if (!isLeader)
                            {
                                chosen.drawStringBorder(a, currStrLevel, cx, cy - yOff, mFont.CENTER, mFont.tahoma_7b_dark);
                                return;
                            }
                        }
                        else if (!isLeader)
                        {
                            return;
                        }
                        Char mc2 = GetChar();
                        if (mc2 != null)
                        {
                            if (mc2.charFocus != null && mc2.charFocus == Char.GetChar())
                            {
                                chosen.drawStringBorder(a, currStrLevel, cx, cy - yOff, mFont.CENTER, mFont.tahoma_7b_dark);
                                return;
                            }
                            if (charFocus != null) return;
                            chosen.drawStringBorder(a, currStrLevel, cx, cy - yOff + 3, mFont.CENTER, mFont.tahoma_7b_dark);
                            int tw = chosen.GetTextWidth(currStrLevel);
                            paintHpBar(a, cx - tw / 2 - 6, cy - yOff + 10);
                            return;
                        }
                    }
                }
            }
        }
    }
    if (mainImg == null) return;
    int fontH = mFont.tahoma_7.GetFontHeight();
    if (GameCanvas.gameTick % 5 == 0) mainImgFrame++;
    if (mainImg.frameCount <= mainImgFrame) mainImgFrame = 0;
    mainImg.Paint(mainImgFrame, cx - mainImg.frameWidth / 2, cy - mainImg.frameHeight - fontH - (dy + 10) - 2, 0, mGraphics.TOP | mGraphics.LEFT, a);
}

// RVA: 0x164ED0 Offset: 0x163AD0 VA: 0x10164ED0
public void searchFocus() {
    if (me)
    {
        canJumpNow = CanJump();
        if (TileMap.isVoDaiMap()) canJumpNow = false;
    }
    if (!canJumpNow) return;
    if (returnY - cy < 0x15) mountLandX = cx;
    if (mountLandDist < 100) mountLandDist = Res.tan(mountLandX - cx);
    if (mountLandDist < 0x46) return;
    if (returnY - cy < 0x1F) return;
    if (mountPaintTrans) return;
    if (mountLanded) return;
    int dir = cDir;
    mountCharId = cID;
    mountFrontType = dir;
    mountBackType = planet;
    mountPaintStep = 0x1E;
    if (dir < 0)
    {
        mountFrontType = 0;
        mountPaintOffX = -0x13;
        mountPaintX = GameCanvas.w + 0x32 + GameScr.camX;
    }
    else if (dir == 1)
    {
        mountFrontType = 2;
        mountPaintOffX = -0x21;
        mountPaintX = GameScr.camX - 100;
    }
    mountPaintOffY = -0x11;
    mountPaintBaseY = cy;
    mountFrameIdx = 0;
    mountFrameTick = 0;
    mountPaintOn = false;
    mountLanded = false;
    mountPaintTrans = true;
    return;
}

// RVA: 0x150840 Offset: 0x14F440 VA: 0x10150840
public void setPartIds(int a, int b, int c, int d) {
  if (a != -1) {
    headPartId = a;
  }
  if (b != -1) {
    legPartId = b;
  }
  if (c != -1) {
    bodyPartId = c;
  }
  if (d != -1) {
    modPartId = d;
  }
  return;
}

// RVA: 0x1532C0 Offset: 0x151EC0 VA: 0x101532C0
public void SetSkillState(short a, bool b, sbyte c, sbyte d, sbyte e, short f, sbyte g) {
    isPaintNewSkill = true;
    timeReset_newSkill = GameCanvas.timeNow + 10000;
    skillStructType = a;
    isFly = b;
    typeFrame = c;
    typeItem = g;
    typePaint = d;
    cDir = e;
    runFrameIdx = 0;
    skillStructMode = 0;
    if (me)
    {
        long now = mSystem.CurrentTimeMillis();
        myskill.lastTimeUseThisSkill = now;
        if (myskill.template.manaUseType == 2)
        {
            cMP = 1;
        }
        else
        {
            long sub = myskill.manaUse;
            if (myskill.template.manaUseType == 1)
            {
                sub = myskill.manaUse * cMaxMP / 100;
            }
            cMP -= sub;
        }
        skillStateTimer--;
        GameScr.getNpcTask().mpAnimActive = true;
        GameScr.getNpcTask().mpAnimTick = 0;
        if (cMP < 0) cMP = 0;
    }
    if (a == 0x18)
    {
        GameScr.SpawnEffectOn(0x12, 0, d, isInEnterOfflinePoint(), null, 3, f, 0, GraphicsSettingsModule.instance.GetChannel(0x18));
        GameScr.SpawnEffectOn(0x15, 0, d, isInEnterOfflinePoint(), null, 1, f, 0, GraphicsSettingsModule.instance.GetChannel(0x18));
    }
    else if (a == 0x19)
    {
        GameScr.SpawnEffectOn(0x13, 0, d, isInEnterOfflinePoint(), null, 3, f, 0, GraphicsSettingsModule.instance.GetChannel(0x19));
        GameScr.SpawnEffectOn(0x16, 0, d, isInEnterOfflinePoint(), null, 1, f, 0, GraphicsSettingsModule.instance.GetChannel(0x19));
    }
    else if (a == 0x1A)
    {
        GameScr.SpawnEffectOn(0x14, 0, d, isInEnterOfflinePoint(), null, 3, f, 0, GraphicsSettingsModule.instance.GetChannel(0x1A));
        GameScr.SpawnEffectOn(0x17, 0, d, isInEnterOfflinePoint(), null, 1, f, 0, GraphicsSettingsModule.instance.GetChannel(0x1A));
    }
    if (typeFrame == 1)
    {
        if (!isFly)
        {
            byteArray_fym = new byte[] { 20, 20, 20, 20, 20, 20, 19 };
            byteArray_fyn = new byte[] { 0x14 };
            byteArray_fyo = new byte[1];
        }
        else
        {
            byteArray_fym = new byte[] { 31, 31, 31, 31, 31, 31, 30 };
            byteArray_fyn = new byte[] { 0x1F };
            byteArray_fyo = new byte[] { 0xC };
        }
    }
    if (typeFrame == 2)
    {
        if (!isFly)
        {
            byteArray_fym = new byte[] { 0x14 };
            byteArray_fyn = new byte[] { 13, 13, 13, 14, 14, 14 };
            byteArray_fyo = new byte[1];
        }
        else
        {
            byteArray_fym = new byte[] { 0x1F };
            byteArray_fyn = new byte[] { 26, 26, 26, 27, 27, 27 };
            byteArray_fyo = new byte[] { 0xC };
        }
    }
    if (typeFrame == 4)
    {
        if (!isFly)
        {
            byteArray_fym = new byte[] { 17, 17, 17, 18, 18, 18 };
            byteArray_fyn = new byte[] { 0x12 };
            byteArray_fyo = new byte[1];
        }
        else
        {
            byteArray_fym = new byte[] { 7, 7, 7, 12, 12, 12, 12 };
            byteArray_fyn = new byte[] { 0xC };
            byteArray_fyo = new byte[] { 0xC };
        }
    }
    if (typeFrame == 3)
    {
        if (!isFly)
        {
            byteArray_fym = new byte[] { 24, 24, 24, 17, 17, 17, 18, 18, 18 };
            byteArray_fyn = new byte[] { 0x14 };
            byteArray_fyo = new byte[1];
        }
        else
        {
            byteArray_fym = new byte[] { 23, 23, 23, 7, 7, 7, 12, 12, 12, 12 };
            byteArray_fyn = new byte[] { 0x1F };
            byteArray_fyo = new byte[] { 0xC };
        }
    }
}

// RVA: 0x1655E0 Offset: 0x1641E0 VA: 0x101655E0
public bool isAttacPlayerStatus() {
    if (myskill == null) return false;
    return myskill.template.isBuffToPlayer();
}

// RVA: 0x1687B0 Offset: 0x1673B0 VA: 0x101687B0
private void setHoldChar(mGraphics a) {
    if (me && !Char.isPaintAura2) return;
    if (setItemEffId < 0 && (status == 1 || status == 6))
    {
        if (mSystem.CurrentTimeMillis() > hatPaintEndTime && !isCopy && level > 0xF)
        {
            int imgId = level < 0x13 ? 0x1DAE : 0x1DFC;
            if (level > 0x15) imgId = 0x1DFD;
            if (level > 0x18) imgId = 0x1DFE;
            Small small = SmallImage.imgNew[imgId];
            if (small == null)
            {
                SmallImage.createImage(imgId);
                return;
            }
            int frame = ((GameCanvas.gameTick % 4) + 4) % 4;
            int yOff = mGraphics.GetImageHeight(small.img) / 4 * frame;
            GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
            float hue = settings.GetHue();
            if (24f < hue)
            {
                a.DrawImageClipScaledAlt(small.img, 0, yOff, mGraphics.getImageWidth(small.img), mGraphics.GetImageHeight(small.img) / 4, 0, cx, cy + 2, mGraphics.BOTTOM | mGraphics.HCENTER, hue);
                return;
            }
            a.DrawImageClipFlipped(small.img, 0, yOff, mGraphics.getImageWidth(small.img), mGraphics.GetImageHeight(small.img) / 4, 0, cx, cy + 2, mGraphics.BOTTOM | mGraphics.HCENTER);
            return;
        }
    }
}

// RVA: 0x15F8F0 Offset: 0x15E4F0 VA: 0x1015F8F0
public void ShowChatInfo() {
    moveStep++;
    chatResetFlag = false;
    isAttack = false;
    isAttFly = false;
    velX = 0;
    velY = 0;
    if (moveStep > 0x1E) moveStep = 0;
    cf = moveStep % 0xF > 4 ? 1 : 0;
    if (!me)
    {
        destY++;
        if (destY > 0x32)
        {
            destY = 0;
            eProtect = null;
        }
    }
    updateMobMe();
    if (me && TileMap.mapID == 0x32)
    {
        if (GameScr.ll_hpz.Size() == 0) return;
        Char first = (Char)GameScr.ll_hpz.Get(0);
        if (!first.chatSideFlip)
        {
            if (first.status != 2) first.moveTo(cx - 0x2D, cy, 0);
            first.chatShowMillis = mSystem.CurrentTimeMillis();
            if (Res.tan((cx - first.cx) - 0x2D) < 0xB) first.chatSideFlip = true;
        }
        else
        {
            if (first.status != 2) first.moveTo(cx + 0x2D, cy, 0);
            first.chatShowMillis = mSystem.CurrentTimeMillis();
            if (Res.tan((cx - first.cx) + 0x2D) < 0xB) first.chatSideFlip = false;
        }
        if (GameCanvas.gameTick % 100 != 0) return;
        string s = "Cắc cùm cum";
        if (s.Contains("Sao sư phụ không đánh đi?") && (first.nameFlagDollar || first.nameFlagHash))
        {
            ((AutoCombatModule)(object)AutoCombatModule.instance).stunListDirty = true;
        }
        if (!first.me && ((ZoneInfoModule)(object)ZoneInfoModule.instance).IsTrackedBoss(first)) return;
        if (first.chatInfo == null) first.chatInfo = new Info();
        first.chatInfo.addInfo(s, 0, null, false);
        return;
    }
}

// RVA: 0x155680 Offset: 0x154280 VA: 0x10155680
public int GetPoint() {
    try
    {
    SkillTemplate tpl;
    if (!me)
    {
        Skill sk = SkillRegistry.GetSkill((short)skillTemplateId);
        if (sk == null) return -1;
        tpl = sk.template;
    }
    else
    {
        if (myskill == null) return -1;
        tpl = myskill.template;
    }
    return tpl.type;
    }
    catch
    {
        return -1;
    }
}

// RVA: 0x155B10 Offset: 0x154710 VA: 0x10155B10
public static void taskAction(bool a) {
    InfoTemplate rec = GetChar().taskMaint;
    if (rec.stringArray_nmt.Length - 1 < rec.type) rec.type = rec.stringArray_nmt.Length - 1;
    string s = rec.stringArray_nmt[rec.type];
    if (s != null && !s.Equals(string.Empty))
    {
        if (!s.StartsWith("#"))
        {
            if (a) GameScr.ds_hvx.HandleSystemMessage(s, 0);
        }
        else
        {
            string text = NinjaUtil.ConcatText(s, "#", string.Empty);
            Npc npc = new Npc(5, 0, -100, -100, 5, GameScr.ds_hvx.intGrid_ikg[GetChar().planet][2]);
            npc.cy = -100;
            npc.cx = -100;
            npc.avatar = GameScr.ds_hvx.intGrid_ikg[GetChar().planet][2];
            npc.cID = 5;
            if (GameCanvas.currentScreen == GameScr.instance) ChatPopup.addNextPopUpMultiLine(text, npc);
        }
    }
    GameScr.showSkillShortcuts = true;
    mSystem.println("TASKx " + rec.id);
    if (rec.id < 3) GetChar().canFly = false;
    else GetChar().canFly = true;
    GameScr.getNpcTask().left = null;
    if (rec.id == 0)
    {
        Hint.isViewMap = false;
        Hint.isViewPotential = false;
        GameScr.getNpcTask().right = null;
        GameScr.showSkillShortcuts = false;
        GameScr.getNpcTask().left = null;
        int idx = rec.type;
        if (idx < 4)
        {
            MagicTree.isPaint = false;
            GameScr.taskEventStage = -1;
            idx = rec.type;
        }
        if (idx == 4)
        {
            GameScr.taskEventStage = 1;
            MagicTree.isPaint = true;
        }
        if (idx > 4)
        {
            GameScr.getNpcTask().right = GameScr.getNpcTask().bq_hph;
        }
    }
    short sn = rec.id;
    if (sn == 1)
    {
        GameScr.showSkillShortcuts = true;
        sn = rec.id;
    }
    if (sn > 0)
    {
        GameScr.getNpcTask().right = GameScr.getNpcTask().bq_hph;
        GameScr.getNpcTask().left = GameScr.getNpcTask().cmdMenu;
    }
    Panel.isPaintMap = rec.id >= 0;
    string[][] langArr = rec.id < 0xC ? mResources.stringArrayArray_lcs : mResources.stringArrayArray_lct;
    Panel screen = (Panel)(object)GameCanvas.panel;
    screen.stringArrayArray_lzf = langArr;
    screen.stringArrayArrayArray_lzw[0] = screen.stringArrayArray_lzf;
    if (rec.id > 10)
    {
        StorageUtil.WriteText("fake", "aa");
    }
    return;
}

// RVA: 0x15DBB0 Offset: 0x15C7B0 VA: 0x1015DBB0
private void deFocusNPC() {
    if (tMobMeBorn != 0)
    {
        tMobMeBorn--;
        if (tMobMeBorn != 0) return;
    }
    int off = 0x1E;
    if (cDir == 1) off = -0x1E;
    mobMe.xFirst = off + cx;
    mobMe.yFirst = cy - 0x3C;
    int dx = mobMe.xFirst - mobMe.x;
    int dy = mobMe.yFirst - mobMe.y;
    mobMe.x += dx / 4;
    mobMe.y += dy / 4;
    mobMe.dir = cDir;
}

// RVA: 0x15D1C0 Offset: 0x15BDC0 VA: 0x1015D1C0
private void updateCharInBridge() {
    if (effPaints != null)
    {
        for (int i = 0; i < effPaints.Length; i++)
        {
            EffectPaint view = effPaints[i];
            if (view != null)
            {
                if (view.eMob == null)
                {
                    if (view.eChar != null && !view.isFly)
                    {
                        if (view.eChar.cID > -1) view.eChar.updateCharAutoJump();
                        GameScr.addSplashImage(view.eChar.cx, view.eChar.cy - (view.eChar.ch >> 1), cDir);
                        view.isFly = true;
                    }
                }
                else if (!view.isFly)
                {
                    Mob mob = view.eMob;
                    mob.stopMoving();
                    mob.imgHPtem = this;
                    if (me) mob.dame = GetChar().attackPower / 2 - (long)NinjaUtil.randomNumber(0xB) * GetChar().attackPower / 100;
                    int half = mob.h >> 1;
                    if (mob.IsBoss()) half = mob.y + 0x14;
                    GameScr.addSplashImage(mob.x, mob.y - half, cDir);
                    view.isFly = true;
                }
                view.index++;
                if (view.effCharPaint.arrEfInfo.Length <= view.index) effPaints[i] = null;
            }
        }
    }
    if (taskEffFrame > -1 && effTask != null)
    {
        if ((GameCanvas.gameTick & 1) == 0)
        {
            taskEffFrame++;
            if (effTask.arrEfInfo.Length <= taskEffFrame)
            {
                taskEffFrame = -1;
                effTask = null;
            }
        }
    }
    if (eff0Frame > -1 && eff0 != null)
    {
        if ((GameCanvas.gameTick & 1) == 0)
        {
            eff0Frame++;
            if (eff0.arrEfInfo.Length <= eff0Frame)
            {
                eff0Frame = -1;
                eff0 = null;
            }
        }
    }
}

// RVA: 0x150340 Offset: 0x14EF40 VA: 0x10150340
public void doInjure() {
    holdEffID = 0;
    holder = false;
    protectEff = false;
    eDanhHieu = null;
    mobHold = null;
    lastNormalSkill = null;
    hasStatusEff1 = false;
    hasStatusEff2 = false;
    statusEffectEnd2 = 0;
    injureTime = 0;
    statusEffectEnd1 = 0;
    lastHitTime = 0;
}

// RVA: 0x157620 Offset: 0x156220 VA: 0x10157620
public bool isInWaypointZone() {
    if (TileMap.isNoPkMap() && TileMap.mapPixelHeight - 0x30 <= cy) return true;
    MyVector vec = TileMap.ll_nqu;
    int count = vec.Size();
    if (count < 1) return false;
    for (int i = 0; i < count; i++)
    {
        Waypoint entry = (Waypoint)vec.Get(i);
        if (TileMap.mapID == 0x2F || TileMap.isNoPkMap())
        {
            
            if (cy <= entry.maxY + entry.minY && entry.minX < cx && cx < entry.maxX)
            {
                return !(TileMap.isNoPkMap() && cTypePk != 0);
            }
        }
        if (entry.minX <= cx && cx <= entry.maxX && entry.minY <= cy && cy <= entry.maxY && !entry.isEnter) return true;
    }
    return false;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void onInjureHook() { }

// RVA: 0x174110 Offset: 0x172D10 VA: 0x10174110
public void startDie(short a, short b) {
  dieReturnX = a;
  dieReturnY = b;
  return;
}

// RVA: 0x1664F0 Offset: 0x1650F0 VA: 0x101664F0
public void startFlagTimer(bool a) {
  if (autoRunning != false) {
    return;
  }
  if (me != false) {
    GameScr taskA = GameScr.getNpcTask();
    taskA.autoFireState = 0;
  }
  if (a == false) {
    if (skillStateY != false) {
      return;
    }
    if (me == false) {
      goto SharedTail;
    }
    GameScr taskB = GameScr.getNpcTask();
    taskB.autoFireState = 0;
    isActionLocked = 1 != 0;
    Service svcB = Service.GetInstance();
    svcB.sendAction((sbyte)(4));
  SharedTail:
    isPunchKick = 0 != 0;
    skillStateY = 1 != 0;
    pkCounter2 = 0;
    pkCounter = 0;
    pkFlagWindow = 50000;
    int var1 = cy;
    int var2 = cx;
    bool var3 = TileMap.hasTileFlag(var2, var1, 2);
    tileFlag = var3;
    return;
  }
  if (skillStateZ != false) {
    return;
  }
  pkCounter2 = 0;
  pkFlagWindow = 10000;
  pkCounter = 0;
  long var5 = mSystem.CurrentTimeMillis();
  pkStartTime = var5;
  if (me != false) {
    isActionLocked = 1 != 0;
    if (planet == 1) {
      Service svc2 = Service.GetInstance();
      svc2.sendAction((sbyte)(4));
    }
    if (TileMap.mapID == 0xaa && planet != 1) {
      Service svc3 = Service.GetInstance();
      svc3.sendAction((sbyte)(4));
    }
  }
  if (planet == 1) {
    SoundMn snd1 = SoundMn.GetInstance();
    if (snd1 != null) snd1.buttonClick();
  }
  if (TileMap.mapID == 0xaa && planet != 1) {
    SoundMn snd2 = SoundMn.GetInstance();
    if (snd2 != null) {
      snd2.buttonClick();
    }
  }
  skillStateZ = 1 != 0;
  return;
}


// RVA: 0x157060 Offset: 0x155C60 VA: 0x10157060
public Skill GetSkill(int a) {
    if (vSkill == null) return null;
    for (int i = 0; i < vSkill.Size(); i++)
    {
        Skill sk = (Skill)vSkill.Get(i);
        if (sk != null && sk.template != null && sk.template.type == a) return sk;
    }
    return null;
}

// RVA: 0x1511D0 Offset: 0x14FDD0 VA: 0x101511D0
public bool HasState(int a) {
    int i = 0;
    while (true)
    {
        if (intArrayArray_fxj.Length <= i) return false;
        if (intArrayArray_fxj[i][0] == a) return true;
        i++;
    }
}

// RVA: 0x1656F0 Offset: 0x1642F0 VA: 0x101656F0
public void SetAutoSkill(SkillPaint a, int b) {
    headUpdated = false;
    if (a == null || autoBlockFlagB) return;
    if (me)
    {
        if (myskill != null && myskill.template != null && myskill.template.type == 9)
        {
            if (cHP <= cMaxHP / 10) return;
        }
        if (mobFocus == null)
        {
            if (charFocus == null) resetPartTemp();
        }
        if (mobFocus != null && (mobFocus.status == 1 || mobFocus.status == 0)) resetPartTemp();
        if (charFocus != null && (charFocus.status == 0xE || charFocus.status == 5)) resetPartTemp();
        if (myskill.template.type == 0x17)
        {
            if (charFocus != null && charFocus.holdEffID != 0) return;
            if (mobFocus != null && mobFocus.holdEffID != 0) return;
            if (holdEffID != 0) return;
        }
        if (hasStatusEff2) return;
        if (hasStatusEff1) return;
    }
    mSystem.println("skill id= " + a.id);
    
    if (me && skillPaint != null) return;
    if (TileMap.isInAirMap()) return;
    long now = mSystem.CurrentTimeMillis();
    if (me)
    {
        if (CanUseSkill() && charFocus == null) return;
        if (now - myskill.lastTimeUseThisSkill < myskill.GetCooldownDuration())
        {
            myskill.paintCanNotUseSkill = true;
            return;
        }
        myskill.lastTimeUseThisSkill = now;
        cMP -= myskill.GetRemainCooldown();
        skillStateTimer--;
        GameScr.getNpcTask().mpAnimActive = true;
        GameScr.getNpcTask().mpAnimTick = 0;
        if (cMP < 0) cMP = 0;
        if (myskill.template.type == 0xA) ((Service)(object)Service.GetInstance()).sendAction(4);
        if (myskill.template.type == 0xB) ((Service)(object)Service.GetInstance()).sendAction(4);
        if (myskill.template.type == 7) SoundMn.GetInstance().hoisinh();
        if (myskill.template.type == 6)
        {
            ((Service)(object)Service.GetInstance()).sendAction(0);
            GameScr.getNpcTask().fireRefreshPending = true;
            SoundMn.GetInstance().rain();
        }
        if (myskill.template.type == 8)
        {
            if (!isResetMove)
            {
                ((Service)(object)Service.GetInstance()).sendAction(1);
                SoundMn.GetInstance().soundOptionHook();
                SoundMn.GetInstance().soundOptionHook();
                long now2 = mSystem.CurrentTimeMillis();
                pkCheckTime = now2;
                pkStartTime = now2;
                autoSkillTime = now2;
                isResetMove = true;
            }
            else
            {
                ((Service)(object)Service.GetInstance()).sendAction(3);
                isResetMove = false;
            }
        }
        if (myskill.template.type == 0xD)
        {
            if (isMonkey == 0)
            {
                if (autoRunning) return;
                SoundMn.GetInstance().charFall();
                ((Service)(object)Service.GetInstance()).sendAction(6);
                pkCounter2 = 0;
                isWaitMonkey = true;
                return;
            }
            else
            {
                GameScr.getNpcTask().autoFireState = 0;
                return;
            }
        }
        if (myskill.template.type == 0xE)
        {
            SoundMn.GetInstance().charFall();
            ((Service)(object)Service.GetInstance()).sendAction(7);
            startFlagTimer(true);
        }
        if (myskill.template.type == 0x15)
        {
            ((Service)(object)Service.GetInstance()).sendAction(10);
            return;
        }
        if (myskill.template.type == 0xC) ((Service)(object)Service.GetInstance()).sendAction(8);
        if (myskill.template.type == 0x13)
        {
            ((Service)(object)Service.GetInstance()).sendAction(9);
            return;
        }
    }
    if (isMonkey == 1 && a.id > 0x22 && a.id < 0x2A)
    {
        a = GameScr.sks[0x6A];
    }
    if (a.id > 0x7F && a.id < 0x87)
    {
        a = GameScr.sks[a.id - 0x41];
        if (charFocus != null)
        {
            cx = charFocus.cx;
            cy = charFocus.cy;
            eProtect = null;
        }
        if (mobFocus != null)
        {
            cx = mobFocus.x;
            cy = mobFocus.y;
            eProtect = null;
        }
        ServerEffect.addServerEffect(0x3C, cx, cy, 1);
        autoBlockFlagA = true;
    }
    if (a.id > 0x6A && a.id < 0x72)
    {
        SkillPaint[] chars2 = GameScr.sks;
        int skIdx = a.id - 0x2C;
        if (chars2 != null && skIdx >= 0 && skIdx < chars2.Length)
        {
            a = chars2[skIdx];
        }
        GraphicsSettingsModule settings2 = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
        if (settings2 != null)
        {
            float ch_arg = settings2.GetChannel(GetPoint());
            Effect eff_arg = new Effect(0x17, cx, ch / 2 + cy, 3, 2, 1, ch_arg);
            EffecMn.addEff(eff_arg);
        }
    }
    SetAutoSkill2(a, b);
}

// RVA: 0x156B30 Offset: 0x155730 VA: 0x10156B30
public static void ResetAll() {
  Char.myChar = null;
  return;
}

// RVA: 0x157160 Offset: 0x155D60 VA: 0x10157160
public Waypoint getOfflineWaypoint() {
    Char main = Char.myChar;
    if (main != null)
    {
        InfoTemplate rec = main.taskMaint;
        if (rec == null || rec.id != 0 || rec.type > 5)
        {
            MyVector vec = TileMap.ll_nqu;
            int count = vec.Size();
            for (int i = 0; i < count; i++)
            {
                Waypoint entry = (Waypoint)vec.Get(i);
                if (count <= PopUp.vPopups.Size())
                {
                    PopUp box = (PopUp)PopUp.vPopups.Get(i);
                    if (!box.isPaint) return null;
                }
                if (entry.minX <= cx && cx <= entry.maxX && entry.minY <= cy && cy <= entry.maxY && entry.isEnter && entry.isOffline)
                {
                    return entry;
                }
            }
        }
        return null;
    }
    return null;
}

// RVA: 0x1677D0 Offset: 0x1663D0 VA: 0x101677D0
public void setPaintPos(int a, int b, int c) {
  paintPosX = a;
  paintPosY = b;
  paintPosTimer = c;
  return;
}

// RVA: 0x155790 Offset: 0x154390 VA: 0x10155790 Slot: 4
public int getX() {
  return cx;
}

// RVA: 0x160A70 Offset: 0x15F670 VA: 0x10160A70
private void liveFromDead() {
  status = 6;
  destY = 0;
  velX = 0;
  velY = 0;
  destX = 0;
  moveStep = 0;
  return;
}

// RVA: 0x14F1B0 Offset: 0x14DDB0 VA: 0x1014F1B0
public bool isLang() {
    return TileMap.mapID == 1 || TileMap.mapID == 0x1B || TileMap.mapID == 0x48 || TileMap.mapID == 10 || TileMap.mapID == 0x11 || TileMap.mapID == 0x16 || TileMap.mapID == 0x20 || TileMap.mapID == 0x26 || TileMap.mapID == 0x2B || TileMap.mapID == 0x30;
}

// RVA: 0x15D760 Offset: 0x15C360 VA: 0x1015D760
private void clearTask() {
  if (endMovePointCommand != null) {
    Command var1 = endMovePointCommand;
    endMovePointCommand = null;
    var1.setType();
  }
  return;
}

// RVA: 0x167800 Offset: 0x166400 VA: 0x10167800
public void setHideShadow(bool a) {
  hideShadow = a;
  return;
}

// RVA: 0x162470 Offset: 0x161070 VA: 0x10162470
private bool hasShortValue(int a) {
    for (int i = 0; i < shortArray_fyc.Length; i++)
    {
        if (shortArray_fyc[i] == a) return true;
    }
    return false;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public void stopMoving() {
  return;
}

// RVA: 0x1557D0 Offset: 0x1543D0 VA: 0x101557D0 Slot: 9
public bool IsAlive() {
  return false;
}

// RVA: 0x14F320 Offset: 0x14DF20 VA: 0x1014F320
public bool EqualsChar(Char a) {
    if (a == null) return false;
    if (Char.GetChar().myskill == null) return false;
    if (Char.GetChar().myskill.template.skillKind == 2) return false;
    if (Char.GetChar().myskill.template.skillKind == 4 && a.status != 0xE && a.status != 5) return false;
    if (a.cTypePk == 3 && Char.GetChar().cTypePk == 3) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().cTypePk == 5 || a.cTypePk == 5) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().cTypePk == 1 && a.cTypePk == 1) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().cTypePk == 4 && a.cTypePk == 4) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().markCharId1 > -1 && Char.GetChar().markCharId1 == a.cID) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().markCharId2 > -1 && Char.GetChar().markCharId2 == a.cID && !isLang()) return a.status != 0xE && a.status != 5;
    if (a.markCharId2 > -1 && a.markCharId2 == Char.GetChar().cID && !isLang()) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().cFlag == 8 && a.cFlag != 0) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().cFlag != 0 && a.cFlag == 8) return a.status != 0xE && a.status != 5;
    if (Char.GetChar().cFlag == a.cFlag) return false;
    if (Char.GetChar().cFlag == 0) return false;
    if (a.cFlag == 0) return false;
    return a.status != 0xE && a.status != 5;
}

// RVA: 0x150BC0 Offset: 0x14F7C0 VA: 0x10150BC0
public void paintPKFlag(mGraphics a) {
    for (int i = 0; i < fraEff.Size(); i++)
    {
        Effect eff_arg = (Effect)fraEff.Get(i);
        if (eff_arg.layer == 0 && (eff_arg.isStand != 0 || status == 1 || status == 6))
        {
            eff_arg.Paint(a);
        }
    }
}

// RVA: 0x165400 Offset: 0x164000 VA: 0x10165400
private void removeHoleEff() {
    int num1;
    int num4;
    int var2;
    uint var3;
  num4 = 0;
  while (true) {
    num1 = cy;
    var2 = cx;
    var3 = (uint)TileMap.getTileTypeAtPixel(var2, num1 + num4);
    if ((var3 & 2) != 0) {
      return;
    }
    num1 = cy;
    if ((int)TileMap.size * TileMap.mapTileHeight + -0x18 < num1 + num4) break;
    num4 = num4 + 0x18;
    if (0x95 < num4) {
      actionDelay = 0x28;
      return;
    }
  }
  return;
}

// RVA: 0x15D7A0 Offset: 0x15C3A0 VA: 0x1015D7A0
private void removeProtectEff() {
    if (GameCanvas.gameTick % 0x14 != 0 || cID < GameCanvas.gameTick % 0x14) return;
    paintName = true;
    for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
    {
        try
        {
            Char c = (Char)GameScr.ll_hpz.Get(i);
            if (c == null || c == this) continue;
            if (c.cy != cy)
            {
                int diff = cy - c.cy;
                if (diff < 0x20 && diff > -1 && Res.tan(c.cx - cx) < 0x18) paintName = false;
            }
            else if (Res.tan(c.cx - cx) <= 0x22) paintName = false;
        }
        catch (Exception)
        {
        }
    }
    for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
    {
        try
        {
            Npc n = (Npc)GameScr.ll_hqe.Get(i);
            if (n != null && n.cy == cy && Res.tan(n.cx - cx) <= 0x17) paintName = false;
        }
        catch (Exception)
        {
        }
    }
}

// RVA: 0x1603A0 Offset: 0x15EFA0 VA: 0x101603A0
public float getPaintScale() {
    if (!me)
    {
        int dist = Res.tan(myChar.cx - cx);
        if (dist < 0 || dist > 0x32) return 0.05f;
    }
    return 0.1f;
}

// RVA: 0x154500 Offset: 0x153100 VA: 0x10154500
public bool FindCostume(int a) {
    if (arrItemBody != null)
    {
        for (int i = 0; i < arrItemBody.Length; i++)
        {
            if (arrItemBody[i] != null && arrItemBody[i].template != null && arrItemBody[i].template.id == a)
            {
                return true;
            }
        }
    }
    mSystem.println("tim kiem id cai trang " + a + " ko tim thay");
    return false;
}

// RVA: 0x156F60 Offset: 0x155B60 VA: 0x10156F60
public Skill GetSkillByTemplate(SkillTemplate a) {
    if (a == null || vSkill == null) return null;
    for (int i = 0; i < vSkill.Size(); i++)
    {
        Skill sk = (Skill)vSkill.Get(i);
        if (sk != null && sk.template != null && sk.template.type == a.type) return sk;
    }
    return null;
}

// RVA: 0x1729F0 Offset: 0x1715F0 VA: 0x101729F0
public void holdMob(Mob a) {
    cDir = cx < a.x ? 1 : -1;
    lastNormalSkill = a;
    holder = true;
    updateCharJump();
    return;
}

// RVA: 0x173840 Offset: 0x172440 VA: 0x10173840
public void ApplyDamage(long a, long b, bool c, bool d) {
    isDameDisplayed = d;
    isCritDame = c;
    mSystem.println("CHP= " + cHP + " dame -= " + a + " HP FULL= " + cMaxHP);
    cHP -= a;
    cMP -= b;
    GameScr.getNpcTask().hpAnimActive = true;
    GameScr.getNpcTask().hpAnimTick = 0;
    GameScr.getNpcTask().mpAnimActive = true;
    GameScr.getNpcTask().mpAnimTick = 0;
    if (cHP < 0) cHP = 0;
    if (cMP < 0) cMP = 0;
    if (d || (cTypePk != 4 && (dameMark != -100 || (int)(dameMark >> 32) != -1)))
    {
        string msg;
        int color;
        if (a <= 0)
        {
            msg = mResources.miss;
            color = me ? mFont.MISS_ME : mFont.MISS;
        }
        else
        {
            msg = "-" + NinjaUtil.getDate2(a);
            color = (c ? 1 : 0) + 100;
        }
        GameScr.addFlyText(msg, cx, cy - ch, 0, -2, color);
    }
    if (a > 0) isInjure = 6;
    ServerEffect.SpawnOnEntityAlt(0x50, this, 1);
    if (escapeOnHit && !me)
    {
        escapeOnHit = false;
        Char.isLockKey = false;
        resetFormAndReturn((short)returnX, (short)returnY);
    }
}

// RVA: 0x1557C0 Offset: 0x1543C0 VA: 0x101557C0 Slot: 6
public int GetH() {
  return 0x18;
}

// RVA: 0x172A50 Offset: 0x171650 VA: 0x10172A50
public void removeBlindEff() {
    int focusSize = focus.Size();
    mSystem.println("focus size= " + focusSize);
    bool hasSkill = Char.GetChar().skillPaintRandomPaint != null || Char.GetChar().dart != null || Char.GetChar().skillPaint != null || Char.GetChar().getSkillPaintFrames() != null;
    if (hasSkill && focus.Size() == 0) return;
    focus.removeAllElements();
    int minX = GameScr.camX + 10;
    int maxX = GameScr.camX + GameCanvas.w - 10;
    int minY = GameScr.camY + 10;
    int maxY = GameScr.camY + GameScr.screenHeight;
    int sel = 0;
    int i = 0;
    while (true)
    {
        if (i >= GameScr.ll_hpz.Size())
        {
            if (!me || (cTypePk != 4 && cTypePk != 3))
            {
                if (TargetSelector.instance.IsMonsterEnabled())
                {
                    i = 0;
                    goto PhaseB;
                }
                goto PhaseD;
            }
            mSystem.println("co the tan cong nguoi");
            if (TargetSelector.instance.IsNpcEnabled())
            {
                i = 0;
                goto PhaseNpc;
            }
            npcFocus = null;
            itemFocus = null;
            goto Final;
        }
        Char ent = (Char)GameScr.ll_hpz.Get(i);
        if (ent != null && ent.status != 0xF && !ent.isInvisiblez && minX <= ent.cx && ent.cx <= maxX && minY <= ent.cy && ent.cy <= maxY && ent.cID != -0x72)
        {
            bool check = TileMap.mapID != 0x81 || Char.GetChar().cy > 0x108;
            if (check && TargetSelector.instance.IsCharTargetable(ent))
            {
                focus.Add(ent);
                if (charFocus != null && ent == charFocus) sel = focus.Size();
            }
        }
        i++;
    }
    PhaseB:
    while (true)
    {
        if (i >= GameScr.ll_hqa.Size()) goto PhaseD;
        ItemMap im = (ItemMap)GameScr.ll_hqa.Get(i);
        if (im != null && minX <= im.x && im.x <= maxX && minY <= im.y && im.y <= maxY)
        {
            focus.Add(im);
            if (itemFocus != null && im == itemFocus) sel = focus.Size();
        }
        i++;
    }
    PhaseD:
    if (TargetSelector.instance.IsNpcEnabled())
    {
        i = 0;
        while (true)
        {
            if (i >= GameScr.ll_hqd.Size()) break;
            Mob mob = (Mob)GameScr.ll_hqd.Get(i);
            if (mob != null && mob.status != 1 && mob.status != 0 && minX <= mob.x && mob.x <= maxX && minY <= mob.y && mob.y <= maxY)
            {
                focus.Add(mob);
                if (mobFocus != null && mob == mobFocus) sel = focus.Size();
            }
            i++;
        }
    }
    if (TargetSelector.instance.HasAnySelection())
    {
        i = 0;
        while (true)
        {
            if (i >= GameScr.ll_hqe.Size()) goto Final;
            Npc npc = (Npc)GameScr.ll_hqe.Get(i);
            if (npc != null && npc.status != 0xF && minX <= npc.cx && npc.cx <= maxX && minY <= npc.cy && npc.cy <= maxY)
            {
                focus.Add(npc);
                if (npcFocus != null && npc == npcFocus) sel = focus.Size();
            }
            i++;
        }
    }
    goto Final;
    PhaseNpc:
    while (true)
    {
        if (i >= GameScr.ll_hqd.Size())
        {
            npcFocus = null;
            itemFocus = null;
            goto Final;
        }
        Mob mob2 = (Mob)GameScr.ll_hqd.Get(i);
        if (mob2 == null || !GameScr.getNpcTask().isMobAttackable(mob2))
        {
            mSystem.println("khong the tan cong quai");
            mobFocus = null;
            i++;
        }
        else
        {
            mSystem.println("co the tan ong quai");
            focus.Add(mob2);
            if (mobFocus != null) sel = focus.Size();
            i++;
        }
    }
    Final:
    if (focus.Size() < 1)
    {
        mobFocus = null;
        if (me && npcFocus != null)
        {
            if (!GameCanvas.menu.showMenu) Char.chatPopup = null;
            npcFocus = null;
        }
        charFocus = null;
        itemFocus = null;
        Char.isManualFocus = false;
        return;
    }
    int idx = 0;
    if (sel < focus.Size()) idx = sel;
    setFocusTarget(focus.Get(idx));
    return;
}

// RVA: 0x152360 Offset: 0x150F60 VA: 0x10152360
public void PaintEffect2(mGraphics a, int b, int c, float d) {
    try
    {
    if (ngangEffId == -1) return;
    if (!HasEffect(b))
    {
        if (fraHat_font == null)
        {
            fraHat_font = mSystem.getFraImage(strHat_font + ngangEffId.ToString());
            return;
        }
        int frameCount = fraHat_font.frameCount;
        if (frameCount <= 0) return;
        int frame = (GameCanvas.gameTick / 4) % frameCount;
        int dirSign = cDir == 1 ? 1 : -1;
        int px = cx + intArrayArray_fyb[b][0] * dirSign;
        int py = intArrayArray_fyb[b][1] + c;
        fraHat_font.PaintTransformed(frame, px, py, cDir != 1 ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM, a, d);
    }
    else
    {
        if (fraHat_font_2 == null)
        {
            fraHat_font_2 = mSystem.getFraImage(strHat_font + text_fxz + ngangEffId.ToString());
            return;
        }
        int frameCount = fraHat_font_2.frameCount;
        int frame = (GameCanvas.gameTick / 4) % frameCount;
        int dirSign = cDir == 1 ? 1 : -1;
        int px = cx + intArrayArray_fyb[b][0] * dirSign;
        int py = intArrayArray_fyb[b][1] + c;
        fraHat_font_2.PaintTransformed(frame, px, py, cDir != 1 ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM, a, d);
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x162CC0 Offset: 0x1618C0 VA: 0x10162CC0
public void updateEyeFrame(int[] a) {
    if (a == null || a.Length == 0) {
        return;
    }
    int num1;
  num1 = eyeFrameIndex + 1;
  eyeFrameIndex = num1;
  if (a.Length + -1 < num1) {
    eyeFrameIndex = 0;
  }
  eyeFrame = a[eyeFrameIndex];
}

// RVA: 0x169330 Offset: 0x167F30 VA: 0x10169330
private void paintEffects(mGraphics a) {
    GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
    float channel = settings.GetChannel(GetPoint());
    if (channel != 0f)
    {
        paintEffectsRotated(a, channel);
        return;
    }
    if (effPaints != null)
    {
        for (int i = 0; i < effPaints.Length; i++)
        {
            EffectPaint view = effPaints[i];
            if (view != null)
            {
                int anchor = mGraphics.HCENTER | mGraphics.BOTTOM;
                if (view.eMob == null)
                {
                    if (view.eChar == null) continue;
                    int imgC = view.getImgId();
                    Char ch_arg = view.eChar;
                    SmallImage.PaintPart(a, imgC, ch_arg.cx, ch_arg.cy, 0, anchor);
                }
                else
                {
                    Mob mob = view.eMob;
                    int py = mob.y;
                    if (mob is BigBoss) py = mob.y - 0x3C;
                    if (mob is BachTuoc) py = mob.y - 0x32;
                    if (mob is BigBoss2) py = mob.y - 0x28;
                    int imgE = view.getImgId();
                    SmallImage.PaintPart(a, imgE, mob.x, py, 0, anchor);
                }
            }
        }
    }
    if (taskEffFrame > -1 && effTask != null)
    {
        EffectInfoPaint part = effTask.arrEfInfo[taskEffFrame];
        SmallImage.PaintPart(a, part.idImg, cx + part.dx, cy + part.dy, 0, mGraphics.HCENTER | mGraphics.VCENTER);
    }
    if (eff0Frame < 0 || eff0 == null) return;
    EffectInfoPaint part2 = eff0.arrEfInfo[eff0Frame];
    SmallImage.PaintPart(a, part2.idImg, cx + part2.dx, cy + part2.dy, 0, mGraphics.HCENTER | mGraphics.VCENTER);
    return;
}

// RVA: 0x1555E0 Offset: 0x1541E0 VA: 0x101555E0
public bool CanRide() {
    long now = TimeUtils.GetCurrentTimeMillis();
    if ((!isVisible || rideBlockCount < 2) && (!hasStatusEff2 || statusEffectEnd2 - 1000 < now) && (!hasStatusEff1 || statusEffectEnd1 - 1000 < now))
    {
        return holdEffID != 0;
    }
    return true;
}

// RVA: 0x1716B0 Offset: 0x1702B0 VA: 0x101716B0
public void moveTo(int a, int b, int c) {
    if (AutoMoveSettings.instance.kb_jgy.value)
    {
        cx = a;
        cy = b;
        currentMovePoint.removeAllElements();
        status = 0;
        destY = 0;
        eProtect = null;
        return;
    }
    if (c != 1)
    {
        if (Res.tan(a - cx) < 0x65 && Res.tan(b - cy) < 0x12D)
        {
            int dx = a - cx;
            int dy = b - cy;
            int typeY;
            int typeX = dx > 0 ? 1 : dx >> 31;
            if (dx == 0 && dy == 0)
            {
                typeY = 1;
                destY = 0;
                typeX = 0;
            }
            else if (dy == 0) typeY = 2;
            else typeY = dy > 0 ? 4 : 3;
            MovePoint rect = new MovePoint(a, b, typeY, typeX);
            currentMovePoint.Add(rect);
            if (status != 6) prevStatus = status;
            status = 6;
            destY = 0;
            return;
        }
    }
    paintPosX = cx;
    paintPosY = cy;
    cx = a;
    cy = b;
    paintPosTimer = 10;
    currentMovePoint.removeAllElements();
    status = 6;
    destY = 0;
    eProtect = null;
    cf = 0x19;
    return;
}

// RVA: 0x171960 Offset: 0x170560 VA: 0x10171960
public void removeEffect() {
    int[] arr_arg = new int[] { -1, -1, -1, -1 };
    if (itemFocus != null) return;
    int i = 0;
    while (true)
    {
        MyVector vec = GameScr.ll_hqa;
        if (i >= vec.Size()) return;
        ItemMap im = (ItemMap)vec.Get(i);
        if (im == null) { i++; continue; }
        int dx = Res.tan(GetChar().cx - im.x);
        int dy = Res.tan(GetChar().cy - im.y);
        int m = dx > dy ? dx : dy;
        if (dx < 0x31 && dy < 0x31)
        {
            bool skip = itemFocus != null && arr_arg[3] <= m;
            if (!skip)
            {
                if (GameScr.getNpcTask().autoFireState != 0 && GameScr.getNpcTask().checkClickToCapcha() && (im.template == null || im.template.type != 9))
                {
                    skip = true;
                }
            }
            if (!skip && ServerScr.instance != null && ServerScr.instance.vecServer != null && ServerScr.instance.vecServer.value && ServerScr.instance.IsBlockOtherPlayers())
            {
                if (!AutoPickupHelper.IsOwnerAllowed(GetChar(), im, true))
                {
                    skip = true;
                }
            }
            if (!skip)
            {
                itemFocus = im;
                arr_arg[3] = m;
            }
        }
        i++;
    }
}

// RVA: 0x151280 Offset: 0x14FE80 VA: 0x10151280
private void removeHuytSao() {
    if (!HasState(headPartId))
    {
        animPhaseTick = 0;
        return;
    }
    animPhaseTick++;
    if (animPhaseTick > 10000) animPhaseTick = 0;
}

// RVA: 0x15F610 Offset: 0x15E210 VA: 0x1015F610
public void fusionComplete() {
    isVisible = false;
    if (isResetMove)
    {
        isResetMove = false;
        SoundMn.GetInstance().soundOptionHook();
        ((Service)(object)Service.GetInstance()).sendAction(3);
    }
    cx += cDir * velX;
    cy += jumpOffsetY;
    jumpOffsetY++;
    cf = moveStep == 0 ? 7 : 0x17;
    if (jumpOffsetY == -3) cf = 8;
    else if (jumpOffsetY == -2) cf = 9;
    else if (jumpOffsetY == -1) cf = 10;
    else if (jumpOffsetY == 0) cf = 0xB;
    if (jumpOffsetY == 0)
    {
        status = 6;
        destY = 0;
        if (currentMovePoint != null && currentMovePoint.Size() > 0)
        {
            MovePoint firstRect = (MovePoint)currentMovePoint.FirstElement();
            if (firstRect != null) firstRect.status = 4;
        }
        isJump = true;
        moveStep = 0;
        velY = 1;
    }
}

// RVA: 0x15F2A0 Offset: 0x15DEA0 VA: 0x1015F2A0
public void removeSleepEff() {
    moveStep++;
    updateTick = 0;
    int flags;
    if (cDir == 1) flags = TileMap.getTileTypeAtPixel(chw + cx, cy - chh) & 4;
    else flags = TileMap.getTileTypeAtPixel(cx - chw, cy - chh) & 8;
    if (flags != 0) velX = 0;
    if (ch < cy)
    {
        if (TileMap.hasTileFlag(cx, (cy - ch) + 0x18, 0x2000))
        {
            if (!TileMap.hasTileFlag(cx, cy, 2))
            {
                status = 4;
                moveStep = 0;
                destX = 0;
                velY = 1;
            }
            else
            {
                cy = TileMap.snapYToTile(cy);
            }
        }
    }
    int newX = velX + cx;
    cy += velY;
    cx = newX;
    if (cy < 0)
    {
        velY = 0;
        cy = 0;
    }
    if (velY == 0)
    {
        if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) == 0)
        {
            status = 4;
            destX = 0;
            moveStep = 0;
            velX = (baseSpeed >> 1) * cDir;
        }
    }
    else
    {
        if (velY < 0)
        {
            velY++;
            if (velY == 0) velY = 1;
        }
        else
        {
            if (velY < 0x14 && moveStep % 5 == 0) velY++;
            if (velY > 3) velY = 3;
            if ((TileMap.getTileTypeAtPixel(cx, cy + 3) & 2) != 0)
            {
                int floor = TileMap.snapXToTile(cy + 3);
                if (cy <= floor)
                {
                    velY = 0;
                    velX = 0;
                    cy = TileMap.snapXToTile(cy + 3);
                }
            }
        }
    }
    if (velX < 1)
    {
        if (velX < 0) velX++;
    }
    else velX--;
}

// RVA: 0x1547A0 Offset: 0x1533A0 VA: 0x101547A0
public void setBossRespawnTimer(Mob a) {
    int[] arr_arg = new int[] { 8, 11, 32, 25, 43, 49, 50 };
    int idx = System.Array.IndexOf(arr_arg, a.templateId);
    long now = TimeUtils.GetCurrentTimeMillis();
    if (idx != -1)
    {
        bossTimerEnd = (long)(idx + 1) * 10000 + now + 195000;
        return;
    }
    bossTimerEnd = now + 265000;
}

// RVA: 0x1573C0 Offset: 0x155FC0 VA: 0x101573C0
public Waypoint getEnterWaypoint() {
    Char main = Char.myChar;
    if (main != null)
    {
        InfoTemplate rec = main.taskMaint;
        if (rec == null || rec.id != 0 || rec.type > 5)
        {
            MyVector vec = TileMap.ll_nqu;
            int count = vec.Size();
            for (int i = 0; i < count; i++)
            {
                Waypoint entry = (Waypoint)vec.Get(i);
                if (count <= PopUp.vPopups.Size())
                {
                    PopUp box = (PopUp)PopUp.vPopups.Get(i);
                    if (!box.isPaint) return null;
                }
                if (entry.minX <= cx && cx <= entry.maxX && entry.minY <= cy && cy <= entry.maxY && entry.isEnter && !entry.isOffline)
                {
                    return entry;
                }
            }
        }
        return null;
    }
    return null;
}

// RVA: 0x156980 Offset: 0x155580 VA: 0x10156980
public static Char GetChar() {
    Char num1;
    Char var2;
  if (Char.myChar == null) {
    var2 = null; // ALLOC
    var2 = new Char();
    Char.myChar = var2;
    num1 = Char.myChar;
    if (num1 != null) {
      num1.me = 1 != 0;
      num1 = Char.myChar;
      if (num1 != null) {
        num1.cmtoChar = 1 != 0;
        goto LAB_10156a3c;
      }
    }
  }
    LAB_10156a3c:
  return Char.myChar;
}

// RVA: 0x161290 Offset: 0x15FE90 VA: 0x10161290
public void setPartOld() {
    if (holder) return;
    updateTick = 0;
    if (TileMap.mapPixelHeight <= cy + 4)
    {
        status = 1;
        if (me) SoundMn.GetInstance().CaseAnalog();
        destY = 0;
        velX = 0;
        velY = 0;
        return;
    }
    if (cy % 0x18 == 0)
    {
        if ((TileMap.getTileTypeAtPixel(cx, cy) & 2) != 0)
        {
            actionDelay = 0;
            if (me)
            {
                if ((cy != anchorY && cy - anchorY > -1 || cx != anchorX) || cy - anchorY < 0)
                {
                    ((Service)(object)Service.GetInstance()).petInfo();
                }
                destX = 0;
                moveStep = 0;
                status = 1;
                destY = 0;
                velX = 0;
                velY = 0;
                return;
            }
            liveFromDead();
            cf = 0;
            GameCanvas.Instance().startDust(-1, cx + 8, cy);
            GameCanvas.Instance().startDust(1, cx - 8, cy);
            spawnFootEffect(1);
        }
    }
    if (actionDelay > 0)
    {
        actionDelay--;
        if (actionDelay % 10 < 6)
        {
            cy--;
            return;
        }
        cy++;
        return;
    }
    cf = velY < -4 ? 7 : 0xC;
    cx += velX;
    if (!me && eProtect != null)
    {
        int dd = eProtect.xEnd - cx;
        bool clamped = false;
        if (dd < 1)
        {
            if (dd < 0)
            {
                if (velX < dd) velX = dd;
                if (velX < 1) clamped = true;
            }
        }
        else
        {
            if (dd < velX) velX = dd;
            if (velX > -1) clamped = true;
        }
        if (!clamped) velX = dd;
    }
    velY++;
    if (velY > 8) velY = 8;
    if (imgHPtem == null) cy += velY;
    if (cDir == 1)
    {
        if ((TileMap.getTileTypeAtPixel(chw + cx, cy - 1) & 4) != 0)
        {
            int ev = TileMap.snapXToTile(chw + cx);
            if (cx <= ev + 0xC)
            {
                cx = TileMap.snapXToTile(chw + cx) - chw;
                velX = 0;
            }
        }
    }
    else
    {
        if ((TileMap.getTileTypeAtPixel(cx - chw, cy - 1) & 8) != 0)
        {
            int ev = TileMap.snapXToTile(cx - chw);
            if (ev + 0xC <= cx)
            {
                cx = chw + TileMap.snapXToTile((cx - chw) + 0x18);
                velX = 0;
            }
        }
    }
    if (velY > 3)
    {
        if (savedY != 0)
        {
            int ev2 = TileMap.snapYToTile(cy + 3);
            if (ev2 < savedY) goto End;
        }
        if ((TileMap.getTileTypeAtPixel(cx, cy + 3) & 2) != 0)
        {
            if (!me)
            {
                liveFromDead();
                cy = TileMap.snapXToTile(cy + 3);
                cf = 0;
                GameCanvas.Instance().startDust(-1, cx + 8, cy);
                GameCanvas.Instance().startDust(1, cx - 8, cy);
                spawnFootEffect(1);
                eProtect = null;
                return;
            }
            else
            {
                savedY = 0;
                velY = 0;
                velX = 0;
                destX = 0;
                moveStep = 0;
                cy = TileMap.snapXToTile(cy + 3);
                status = 1;
                if (me) SoundMn.GetInstance().CaseAnalog();
                destY = 0;
                GameCanvas.Instance().startDust(-1, cx + 8, cy);
                GameCanvas.Instance().startDust(1, cx - 8, cy);
                spawnFootEffect(1);
                if ((cy == anchorY || cy - anchorY < 0) && cx == anchorX && cy - anchorY > -1) return;
                if (!me) return;
                ((Service)(object)Service.GetInstance()).petInfo();
                return;
            }
        }
    }
    End:
    cf = 0xC;
    if (!me)
    {
        if ((TileMap.getTileTypeAtPixel(cx, cy + 1) & 2) != 0) cf = 0;
        if (eProtect != null && eProtect.yEnd < cy)
        {
            liveFromDead();
            cy = TileMap.snapXToTile(cy + 3);
            eProtect = null;
            return;
        }
    }
}

// RVA: 0x14F100 Offset: 0x14DD00 VA: 0x1014F100
public bool IsPet() {
    if (arrItemBag != null)
    {
        for (int i = 0; i < arrItemBag.Length; i++)
        {
            if (arrItemBag[i] != null && arrItemBag[i].template != null && arrItemBag[i].template.type == 6)
            {
                ((Service)(object)Service.GetInstance()).useItem(0, 1, -1, arrItemBag[i].template.id);
                return true;
            }
        }
    }
    return false;
}

// RVA: 0x1664A0 Offset: 0x1650A0 VA: 0x101664A0
public void resetPartTemp() {
  skillStateY = 0 != 0;
  skillStateZ = 0 != 0;
  isPunchKick = 0 != 0;
  autoRunning = 0 != 0;
  if (((me != false) && (status != 0xe)) && (status != 5)) {
    isActionLocked = 0 != 0;
  }
  return;
}

// RVA: 0x15F0E0 Offset: 0x15DCE0 VA: 0x1015F0E0
private void updEffChar() {
    int num1;
    int num2;
  TopNotifyBanner.Stop();
  GameCanvas.resetBg();
  eProtect = null;
  num1 = destX - cx;
  num2 = moveStep + 1;
  moveStep = num2;
  num1 = ((int)((num1 >> 0x1f & 3U) + num1) >> 2) + cx;
  cx = num1;
  if (num2 < 8) {
    cy = cy + -10 + num2;
  }
  else {
    num2 = destY - cy;
    cy = cy + ((int)(num2 + (num2 >> 0x1f & 3U)) >> 2);
  }
  num2 = destX;
  num1 = Res.tan(num2 - num1);
  if (num1 < 4) {
    num1 = destY;
    num2 = cy;
    num1 = Res.tan(num1 - num2);
    if (num1 < 10) {
      cx = destX;
      cy = destY;
      status = 1;
      destY = 0;
      Char.ischangingMap = 0 != 0;
      Service svc = Service.GetInstance();
      if (svc != null) {
        svc.petInfo();
      }
    }
  }
  cf = 0x17;
  return;
}

// RVA: 0x1629F0 Offset: 0x1615F0 VA: 0x101629F0
public void updateEye() {
    if (Mob.arrMobTemplate == null || Mob.arrMobTemplate.Length <= 50 || Mob.arrMobTemplate[50] == null)
    {
        return;
    }
    if (Mob.arrMobTemplate[50].data == null)
    {
        Mob.arrMobTemplate[50].data = new SpriteData();
        string path = "/Mob/" + 50.ToString();
        DataInputStream reader = ResourceStreamFactory.openStream(path);
        if (reader == null)
        {
            ((Service)(object)Service.GetInstance()).clearAccProtect(0x32);
        }
        else
        {
            Mob.arrMobTemplate[50].data.LoadByName(path + "/data");
            Mob.arrMobTemplate[50].data.image = GameCanvas.LoadImage(path + "/img.png");
        }
        Mob.lastMob.Add(50.ToString() + string.Empty);
    }
}

// RVA: 0x151E90 Offset: 0x150A90 VA: 0x10151E90
public void PaintPart(mGraphics a, int b, int c) {
    try
    {
    if (ngangEffId == -1) return;
    if (!HasEffect(b))
    {
        if (fraHat_font == null)
        {
            fraHat_font = mSystem.getFraImage(strHat_font + ngangEffId.ToString());
            return;
        }
        int frameCount = fraHat_font.frameCount;
        if (frameCount <= 0) return;
        int frame = (GameCanvas.gameTick / 4) % frameCount;
        int dirSign = cDir == 1 ? 1 : -1;
        int px = cx + intArrayArray_fyb[b][0] * dirSign;
        int py = intArrayArray_fyb[b][1] + c;
        fraHat_font.Paint(frame, px, py, cDir != 1 ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM, a);
    }
    else
    {
        if (fraHat_font_2 == null)
        {
            fraHat_font_2 = mSystem.getFraImage(strHat_font + text_fxz + ngangEffId.ToString());
            return;
        }
        int frameCount = fraHat_font_2.frameCount;
        int frame = (GameCanvas.gameTick / 4) % frameCount;
        int dirSign = cDir == 1 ? 1 : -1;
        int px = cx + intArrayArray_fyb[b][0] * dirSign;
        int py = intArrayArray_fyb[b][1] + c;
        fraHat_font_2.Paint(frame, px, py, cDir != 1 ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM, a);
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x166CA0 Offset: 0x1658A0 VA: 0x10166CA0
public void updateFHead() {
    SkillPaint ctrl = imgHPtem;
    if (skillPaint != null) ctrl = skillPaint.skillPaint;
    if (ctrl == null) return;
    EffectCharPaint effMob = (GameScr.efs != null && ctrl.effectHappenOnMob > 0 && ctrl.effectHappenOnMob <= GameScr.efs.Length) ? GameScr.efs[ctrl.effectHappenOnMob - 1] : null;
    if (!me)
    {
        if (attMobs == null)
        {
            if (attChars == null) return;
            effPaints = new EffectPaint[attChars.Length];
            for (int i = 0; i < attChars.Length; i++)
            {
                EffectPaint view = new EffectPaint();
                effPaints[i] = view;
                view.effCharPaint = effMob;
                view.eChar = attChars[i];
            }
            attChars = null;
            return;
        }
        effPaints = new EffectPaint[attMobs.Length];
        for (int i = 0; i < attMobs.Length; i++)
        {
            EffectPaint view = new EffectPaint();
            effPaints[i] = view;
            view.effCharPaint = effMob;
            view.eMob = attMobs[i];
        }
        attMobs = null;
        return;
    }
    MyVector vecA = new MyVector();
    MyVector vecB = new MyVector();
    if (charFocus == null)
    {
        if (mobFocus != null) vecA.Add(mobFocus);
    }
    else vecB.Add(charFocus);
    effPaints = new EffectPaint[vecA.Size() + vecB.Size()];
    for (int i = 0; i < vecA.Size(); i++)
    {
        EffectPaint view = new EffectPaint();
        effPaints[i] = view;
        view.effCharPaint = effMob;
        bool skip = myskill != null && myskill.template != null && myskill.template.isBuffToPlayer();
        if (!skip) view.eMob = (Mob)vecA.Get(i);
    }
    for (int j = 0; j < vecB.Size(); j++)
    {
        effPaints[vecA.Size() + j] = new EffectPaint();
        effPaints[vecA.Size() + j].effCharPaint = effMob;
        effPaints[vecA.Size() + j].eChar = (Char)vecB.Get(j);
    }
    int kind = 0;
    if (mobFocus == null)
    {
        if (charFocus != null) kind = 2;
    }
    else kind = 1;
    if (vecA.Size() == 0 && vecB.Size() == 0)
    {
        skillStateY = false;
        skillStateZ = false;
        isPunchKick = false;
        autoRunning = false;
        if (status != 0xE && status != 5) isActionLocked = false;
    }
    if (myskill != null && myskill.template != null && myskill.template.isBuffToPlayer()) return;
    if (!headUpdated)
    {
        ((Service)(object)Service.GetInstance()).attackMobAndChar(vecA, vecB, kind);
        headUpdated = true;
        return;
    }
}

// RVA: 0x150CA0 Offset: 0x14F8A0 VA: 0x10150CA0
public void paintAuraBehind(mGraphics a) {
    for (int i = 0; i < fraEff.Size(); i++)
    {
        Effect eff_arg = (Effect)fraEff.Get(i);
        if (eff_arg.layer == 1 && (eff_arg.isStand != 0 || status == 1 || status == 6))
        {
            eff_arg.Paint(a);
        }
    }
}
}


