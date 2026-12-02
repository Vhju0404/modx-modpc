// Mob — MOD X - H TEAM (ModX_Game).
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


public class Mob : IEntity // TypeDefIndex
{
// Fields
public const sbyte TYPE_DUNG = 0;
public const sbyte TYPE_DI = 1;
public const sbyte TYPE_NHAY = 2;
public const sbyte TYPE_LET = 3;
public const sbyte TYPE_BAY = 4;
public const sbyte TYPE_BAY_DAU = 5;
public static MobTemplate[] arrMobTemplate; // 0x0
public const sbyte MA_INHELL = 0;
public const sbyte MA_DEADFLY = 1;
public const sbyte MA_STANDWAIT = 2;
public const sbyte MA_ATTACK = 3;
public const sbyte MA_STANDFLY = 4;
public const sbyte MA_WALK = 5;
public const sbyte MA_FALL = 6;
public const sbyte MA_INJURE = 7;
public bool changBody; // 0x8
public short smallBody; // 0xA
public bool isHintFocus; // 0xC
public string flystring; // 0x10
public int flyx; // 0x14
public int flyy; // 0x18
public int flyIndex; // 0x1C
public bool isFreez; // 0x20
public int seconds; // 0x24
public long last; // 0x28
public long cur; // 0x30
public int holdEffID; // 0x38
public long mp; // 0x40
public long maxMp; // 0x48
public long hpInjure; // 0x50
public long dame; // 0x58
public int x; // 0x60
public int y; // 0x64
public int dir; // 0x68
public int dirV; // 0x6C
public int status; // 0x70
public int p1; // 0x74
public int p2; // 0x78
public int p3; // 0x7C
public int xFirst; // 0x80
public int yFirst; // 0x84
public int vy; // 0x88
public int exp; // 0x8C
public int w; // 0x90
public int h; // 0x94
public int charIndex; // 0x98
public int timeStatus; // 0x9C
public int mobId; // 0xA0
public bool isx; // 0xA4
public bool isy; // 0xA5
public bool isDisable; // 0xA6
public bool isDontMove; // 0xA7
public bool isFire; // 0xA8
public bool isIce; // 0xA9
public bool isWind; // 0xAA
public bool isDie; // 0xAB
public MyVector vMobMove; // 0xAC
public bool isGo; // 0xB0
public string mobName; // 0xB4
public int templateId; // 0xB8
public short pointx; // 0xBC
public short pointy; // 0xBE
public Char cFocus; // 0xC0
public long dameMp; // 0xC8
public long mpDame; // 0xD0
public int sys; // 0xD8
public sbyte levelBoss; // 0xDC
public sbyte level; // 0xDD
public bool isBoss; // 0xDE
public bool isMobMe; // 0xDF
public static MyVector lastMob; // 0x4
public static MyVector newMob; // 0x8
public bool isMafuba; // 0xE0
public int xMFB; // 0xE4
public int yMFB; // 0xE8
public int xSd; // 0xEC
public int ySd; // 0xF0
private bool isOutMap; // 0xF4
private int wCount; // 0xF8
public bool isShadown; // 0xFC
private int tick; // 0x100
private int frame; // 0x104
public static Image imgHP; // 0xC
private bool wy; // 0x108
private int wt; // 0x10C
private int fy; // 0x110
private int ty; // 0x114
public int typeSuperEff; // 0x118
public bool isBusyAttackSomeOne; // 0x11C
public int[] frameMove; // 0x120
public int[] frameDashFar; // 0x124
public int[] frameDashNear; // 0x128
public int[] frameStand; // 0x12C
public int[] frameStandAir; // 0x130
public int[] frameWalkAi; // 0x134
private int color; // 0x138
public int len; // 0x13C
public int w_hp_bar; // 0x140
public int per; // 0x144
public int per_tem; // 0x148
public byte h_hp_bar; // 0x14C
private int offset; // 0x150
public bool isHide; // 0x154
private sbyte[] data; // 0x158
public Char imgHPtem; // 0x15C
public bool injureThenDie; // 0x160
public Mob injureBy; // 0x164
public int forceWait; // 0x168
public bool blindEff; // 0x16C
public bool sleepEff; // 0x16D
private int[][] table; // 0x170
private bool isGetFr; // 0x174

// Methods

// RVA: 0x1FFE70 Offset: 0x1FEA70 VA: 0x101FFE70
public bool isBigBoss() {
  if (isBoss == false) {
    return '\0' < levelBoss;
  }
  return true;
}

// RVA: 0x1FE140 Offset: 0x1FCD40 VA: 0x101FE140
private bool CheckTarget() {
  if (((templateId < 0x3a) || (0x41 < templateId)) && (templateId != 0x43)) {
    return templateId == 0x44;
  }
  return true;
}

// RVA: 0x2003E0 Offset: 0x1FEFE0 VA: 0x102003E0
private bool UpdateAi() {
    if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length)
    {
        return false;
    }
    MobTemplate skill = Mob.arrMobTemplate[templateId];
    if (skill == null || skill.data == null)
    {
        return false;
    }
    return skill.data.typeId == 2;
}

// RVA: 0x1FCDB0 Offset: 0x1FB9B0 VA: 0x101FCDB0
public void getData() {
    // Binary VA 0x101FCDB0: null checks in the original THROW NullReferenceException
    // (native je -> call 0x100bdbd0 -> jmp 0x100ccb80 NRE raiser; the return block is 0x101fd1e2-0x101fd1e6, NOT 0x101fd1e7).
    // No null->return guard exists in the original.
    MobTemplate[] arr = Mob.arrMobTemplate;
    MobTemplate skill = arr[templateId]; // OOB -> IOR stub 0x101fd1f3, as C# indexing
    if (skill.data != null) {
        // Binary 0x101fce92/0x101fcecd: w = data.width (+0x24), h = data.height (+0x28).
        w = skill.data.width;
        h = skill.data.height;
        return;
    }
    skill.data = new SpriteData(); // binary 0x101fcf0c: newobj + store to [template+0x1c]
    string path = "/Mob/" + templateId.ToString();
    DataInputStream stream = ResourceStreamFactory.openStream(path); // VA 0x10210BB0
    if (stream == null) {
        Service svc = Service.GetInstance();
        svc.clearAccProtect(templateId); // VA 0x10270160: cmd 11 to the server
    } else {
        skill.data.LoadByName(path + "/data"); // VA 0x10375B20
        skill.data.image = GameCanvas.LoadImage(path + "/img.png"); // VA 0x103965A0 -> [data+0x08]
    }
    // LRU (binary 0x101fd0a8-0x101fd1ca): lastMob is Mob statics +0x04.
    if (Mob.lastMob.Size() > 0xf) {
        int oldId;
        if (int.TryParse((string)Mob.lastMob.Get(0), out oldId) && oldId >= 0 && oldId < Mob.arrMobTemplate.Length && Mob.arrMobTemplate[oldId] != null) {
            Mob.arrMobTemplate[oldId].data = null;
        }
        Mob.lastMob.RemoveAt(0);
    }
    Mob.lastMob.Add(templateId.ToString() + string.Empty);
}
// RVA: 0x1FD2F0 Offset: 0x1FBEF0 VA: 0x101FD2F0
public void checkData() {
    int count = 0;
    for (int i = 0; i < Mob.arrMobTemplate.Length; i++)
    {
        MobTemplate skill = Mob.arrMobTemplate[i];
        if (skill.data != null)
        {
            count++;
        }
    }
    if (count < 10)
    {
        return;
    }
    for (int i = 0; i < Mob.arrMobTemplate.Length; i++)
    {
        MobTemplate skill = Mob.arrMobTemplate[i];
        skill.data = null;
    }
}

// RVA: 0x1FFFD0 Offset: 0x1FEBD0 VA: 0x101FFFD0
public void paintShadow(Mob a) {
    injureBy = a;
    isBusyAttackSomeOne = true;
    cFocus = null;
    p1 = 0;
    p2 = 0;
    status = 3;
    tick = 0;
    dir = (x < a.x) ? 1 : -1;
    if (Res.tan(a.x - x) < w * 2)
    {
        if (Res.tan(a.y - y) < h * 2)
        {
            p3 = 0;
            int step = w;
            if (x < a.x)
            {
                step = -w;
            }
            x = step + a.x;
            return;
        }
    }
    p3 = 1;
}

// RVA: 0x1FFDC0 Offset: 0x1FE9C0 VA: 0x101FFDC0
public bool CanAttack() {
    if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length || Mob.arrMobTemplate[templateId] == null)
    {
        return false;
    }
    MobTemplate skill = Mob.arrMobTemplate[templateId];
    if (skill.data != null && status != 0)
    {
        return true;
    }
    return false;
}

// RVA: 0x1FE180 Offset: 0x1FCD80 VA: 0x101FE180
private bool CheckHp() {
  return templateId == 0x4c;
}

// RVA: 0x1FC040 Offset: 0x1FAC40 VA: 0x101FC040
public Mob(int a, bool b, bool c, bool d, bool e, bool f, int g, int h_arg, long i, sbyte j, long k, short l, short m, sbyte n, sbyte o) {
    dir = 1;
    dirV = 1;
    vMobMove = new MyVector();
    isShadown = true;
    isBusyAttackSomeOne = true;
    frameMove = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
    frameDashFar = new int[] { 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 2, 2, 2 };
    frameDashNear = new int[] { 1, 1, 2, 2, 3, 3, 2 };
    frameStand = new int[] { 4, 5, 6 };
    frameStandAir = new int[] { 7, 8, 9 };
    frameWalkAi = new int[1];
    color = 0x808080;
    len = 0x18;
    w_hp_bar = 0x18;
    per = 100;
    per_tem = 100;
    h_hp_bar = 4;
    data = new sbyte[] { -1, 1 };
    table = new int[][]
    {
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 }
    };
    isGetFr = true;
    isDisable = b;
    isDontMove = c;
    isFire = d;
    isIce = e;
    isWind = f;
    sys = h_arg;
    mobId = a;
    mp = i;
    level = j;
    x = l;
    pointx = l;
    xFirst = l;
    y = m;
    yFirst = m;
    templateId = g;
    pointy = m;
    status = n;
    if (g != 0x46)
    {
        int count = 0;
        for (int idx = 0; idx < arrMobTemplate.Length; idx++)
        {
            if (arrMobTemplate[idx].data != null) count++;
        }
        if (count >= 10)
        {
            for (int ci = 0; ci < arrMobTemplate.Length; ci++)
            {
                if (arrMobTemplate[ci].data != null) arrMobTemplate[ci].data = null;
            }
        }
        getData();
    }
    string key = g.ToString() + string.Empty;
    bool found = false;
    for (int si = 0; si < newMob.Size(); si++)
    {
        if (((string)newMob.Get(si)).Equals(key))
        {
            found = true;
            break;
        }
    }
    if (!found)
    {
        newMob.Add(g.ToString() + string.Empty);
    }
    hpInjure = k;
    levelBoss = o;
    int v = k > 0 ? (int)(mp * 100 / k) : 0;
    len = v * w_hp_bar / 100;
    per = v;
    if (v == 100 || v > 99) per_tem = v;
    xSd = l;
    offset = 0;
    isDie = false;
    ySd = m;
    if (templateId == 0x4C)
    {
        frameMove = new int[] { 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2 };
        frameDashFar = new int[] { 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2 };
        frameDashNear = new int[] { 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2 };
        frameStand = new int[] { 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5 };
        frameStandAir = new int[] { 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5 };
    }
    else if (templateId < 0x49)
    {
        bool special = (0x3A <= templateId && templateId <= 0x41) || templateId == 0x43 || templateId == 0x44;
        if (special)
        {
            frameMove = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
            frameDashFar = new int[] { 2, 2, 3, 3, 2, 2, 4, 4, 2, 2, 3, 3, 2, 2, 4, 4 };
            frameDashNear = new int[] { 2, 2, 3, 3, 2, 2, 4, 4 };
            frameStand = new int[] { 5, 6, 7, 8, 9, 10, 11, 12 };
            frameStandAir = new int[] { 5, 12, 13, 14 };
        }
        else
        {
            frameMove = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
            frameDashFar = new int[] { 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 2, 2, 2 };
            frameDashNear = new int[] { 1, 1, 2, 2, 3, 3, 2 };
            frameStand = new int[] { 4, 5, 6 };
            frameStandAir = new int[] { 7, 8, 9 };
        }
    }
    else
    {
        frameMove = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
        frameDashFar = new int[] { 1, 1, 1, 1, 2, 2, 2, 2, 1, 1, 1, 1, 3, 3, 3, 3 };
        frameDashNear = new int[] { 1, 1, 2, 2, 1, 1, 3, 3 };
        frameStand = new int[] { 4, 4, 4, 5, 5, 5, 6, 6, 6, 6, 6 };
        frameStandAir = new int[] { 7, 7, 7, 8, 8, 8, 9, 9, 9, 9, 9 };
    }
}

// RVA: 0x200130 Offset: 0x1FED30 VA: 0x10200130
public void updateSuperEff() {
  blindEff = 0 != 0;
  return;
}

// RVA: 0x1FE1A0 Offset: 0x1FCDA0 VA: 0x101FE1A0
private bool CheckMp() {
  if (0x48 < templateId) {
    return templateId != 0x4c;
  }
  return false;
}

// RVA: 0x1FE600 Offset: 0x1FD200 VA: 0x101FE600
private void UpdateMovementAlt() {
    if (frameMove.Length - 1 < tick)
    {
        tick = 0;
    }
    frame = frameMove[tick];
    tick++;
    int dkk = getHPColor();
    bool toState5 = false;
    if (dkk < 4)
    {
        p1++;
        int limit = mobId + (1 - mobId / 10) * 10;
        if (limit < p1)
        {
            toState5 = true;
            if (cFocus != null && Res.tan(cFocus.cx - x) < 0x51)
            {
                toState5 = false;
            }
            else if (injureBy != null && Res.tan(injureBy.x - x) < 0x51)
            {
                toState5 = false;
            }
        }
    }
    else if (dkk - 4 < 2)
    {
        p1++;
        if (mobId % 3 < p1)
        {
            toState5 = true;
            if (cFocus != null && Res.tan(cFocus.cx - x) < 0x51)
            {
                toState5 = false;
            }
            else if (injureBy != null && Res.tan(injureBy.x - x) < 0x51)
            {
                toState5 = false;
            }
        }
    }
    if (toState5)
    {
        status = 5;
    }
    bool faced = false;
    int faceX = 0;
    if (cFocus != null)
    {
        int div = p1 % 20 + 10;
        if (GameCanvas.gameTick % div == 0)
        {
            faceX = cFocus.cx;
            faced = true;
        }
    }
    if (!faced && injureBy != null)
    {
        int div = p1 % 20 + 10;
        if (GameCanvas.gameTick % div == 0)
        {
            faceX = injureBy.x;
            faced = true;
        }
    }
    if (faced)
    {
        dir = (x < faceX) ? 1 : -1;
    }
    if (0 < forceWait)
    {
        forceWait--;
        status = 2;
    }
}

// RVA: 0x1FFBB0 Offset: 0x1FE7B0 VA: 0x101FFBB0
public MobTemplate GetSkill() {
    if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length)
    {
        return null;
    }
    return Mob.arrMobTemplate[templateId];
}

// RVA: 0x1FDDC0 Offset: 0x1FC9C0 VA: 0x101FDDC0
public static BigBoss2 GetMobFactory() {
    for (int i = 0; ; i++)
    {
        if (GameScr.ll_hqd.Size() <= i)
        {
            return null;
        }
        object obj = GameScr.ll_hqd.Get(i);
        if (obj != null)
        {
            Mob mob = (Mob)obj;
            if (mob is BigBoss2)
            {
                return (BigBoss2)mob;
            }
        }
    }
}

// RVA: 0x176410 Offset: 0x175010 VA: 0x10176410 Slot: 10
public virtual void SetDirection(short a) {
  changBody = 1 != 0;
  smallBody = a;
  return;
}

// RVA: 0x1FFE90 Offset: 0x1FEA90 VA: 0x101FFE90
public void setInjure() {
    int pct = hpInjure > 0 ? (int)(mp * 100 / hpInjure) : 0;
    len = (pct * w_hp_bar) / 100;
    per = pct;
    offset = 0;
    if (99 < pct)
    {
        per_tem = pct;
    }
}

// RVA: 0x176DD0 Offset: 0x1759D0 VA: 0x10176DD0 Slot: 9
public bool IsAlive() {
  if (status == 0) {
    return true;
  }
  return status == 1;
}

// RVA: 0x1FD200 Offset: 0x1FBE00 VA: 0x101FD200
public static bool IsMobName(string a) {
    for (int i = 0; ; i++)
    {
        if (Mob.newMob.Size() <= i)
        {
            return false;
        }
        string s = (string)Mob.newMob.Get(i);
        if (s.Equals(a))
        {
            return true;
        }
    }
}

// RVA: 0x1FD6B0 Offset: 0x1FC2B0 VA: 0x101FD6B0
private void setAttack(mGraphics a) {
    int num5 = (int)TileMap.size;
    if (num5 <= 0) {
        return;
    }
    bool ch3 = TileMap.hasTileFlag(num5 / 2 + xSd, ySd + 1, 4);
    int num6 = num5;
    int clipX = xSd - xSd % num5;
    int clipY = (ySd - 0x1e) - (ySd - 0x1e) % num5;
    int clipW = num6;
    bool doClip = true;
    if (!ch3) {
        // Binary 0x101fd77f: t1 = getTileType((xSd - size/2)/size, (ySd+1)/size).
        int num4 = TileMap.getTileType((xSd - num5 / 2) / num5, (ySd + 1) / num5);
        if (num4 == 0) {
            // Binary 0x101fd862: width 100.
            clipW = 100;
        } else if (TileMap.getTileType((num5 / 2 + xSd) / num5, (ySd + 1) / num5) == 0) {
            // Binary 0x101fd7cd + 0x101fd7d7 (jz 0x101fd872): second tile type 0 -> width size.
        } else if (TileMap.hasTileFlag(xSd - num5 / 2, ySd + 1, 8)) {
            // Binary 0x101fd819 + 0x101fd829-0x101fd860: flag 8 set ->
            // setClip((xSd/24)*size, (ySd-30)-aligned, size, 100).
            clipX = xSd / 0x18 * num5;
        } else {
            // Binary 0x101fd823: flag 8 clear -> no setClip at all, straight to the tail.
            doClip = false;
        }
    }
    if (doClip) {
        a.setClip(clipX, clipY, clipW, 100);
    }
    a.DrawImageSimple(TileMap.image_nqz, xSd, ySd, 3);
    a.setClip(GameScr.camX, GameScr.camY - GameCanvas.transY, GameScr.screenWidth, GameScr.screenHeight + GameCanvas.transY * 2);
}
// RVA: 0x1FE010 Offset: 0x1FCC10 VA: 0x101FE010
public void SetTarget(Char a) {
    isBusyAttackSomeOne = true;
    injureBy = null;
    cFocus = a;
    p1 = 0;
    p2 = 0;
    status = 3;
    tick = 0;
    dir = (x < a.cx) ? 1 : -1;
    if (Res.tan(a.cx - x) < w * 2)
    {
        if (Res.tan(a.cy - y) < h * 2)
        {
            p3 = 0;
            return;
        }
    }
    p3 = 1;
}

// RVA: 0x200150 Offset: 0x1FED50 VA: 0x10200150
public void OnHit() {
    if (!isGetFr || !UpdateAi())
    {
        return;
    }
    if (Mob.arrMobTemplate[templateId].data == null)
    {
        return;
    }
    table = (int[][])Controller.lg_gqz.get(string.Concat(templateId.ToString(), string.Empty));
    if (table == null || table.Length < 6)
    {
        return;
    }
    if (table[0] != null && table[0].Length > 0) frameMove = table[0];
    if (table[1] != null && table[1].Length > 0) frameDashFar = table[1];
    if (table[2] != null && table[2].Length > 0) frameDashNear = table[2];
    if (table[3] != null && table[3].Length > 0) frameStand = table[3];
    if (table[4] != null && table[4].Length > 0) frameStandAir = table[4];
    if (table[5] != null && table[5].Length > 0) frameWalkAi = table[5];
    isGetFr = false;
}

// RVA: 0x1FD440 Offset: 0x1FC040 VA: 0x101FD440
public void SetPath(int[] a) {
    if (a.Length - 1 < tick)
    {
        tick = 0;
    }
    frame = a[tick];
    tick = tick + 1;
}

// RVA: 0x1FBC50 Offset: 0x1FA850 VA: 0x101FBC50
public Mob() {
    dir = 1;
    dirV = 1;
    vMobMove = new MyVector();
    isShadown = true;
    isBusyAttackSomeOne = true;
    frameMove = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
    frameDashFar = new int[] { 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 2, 2, 2 };
    frameDashNear = new int[] { 1, 1, 2, 2, 3, 3, 2 };
    frameStand = new int[] { 4, 5, 6 };
    frameStandAir = new int[] { 7, 8, 9 };
    frameWalkAi = new int[1];
    color = 0x808080;
    len = 0x18;
    w_hp_bar = 0x18;
    per = 100;
    per_tem = 100;
    h_hp_bar = 4;
    sbyte[] num2 = new sbyte[2];
    num2[0] = -1;
    num2[1] = 1;
    data = num2;
    table = new int[][]
    {
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 1, 1, 1, 1 }
    };
    isGetFr = true;
}

// RVA: 0x1FE8F0 Offset: 0x1FD4F0 VA: 0x101FE8F0
public void updateMobStandWait() {
    int[] path = (p3 != 0) ? frameStandAir : frameStand;
    if (tick < path.Length)
    {
        if (path.Length - 1 < tick)
        {
            tick = 0;
        }
        frame = path[tick];
        tick++;
        if (GameScr.camX <= x)
        {
            if (x <= GameCanvas.w + GameScr.camX && p3 == 0)
            {
                if ((GameCanvas.gameTick & 1) == 0)
                {
                    SoundMn.GetInstance().playHitSound(false, 0.05f);
                }
            }
        }
    }
    if (p1 == 0)
    {
        if (cFocus == null && injureBy == null)
        {
            status = 2;
            p1 = 0;
            p2 = 0;
            tick = 0;
            isBusyAttackSomeOne = false;
            return;
        }
        int targetX;
        int targetY;
        if (cFocus == null)
        {
            targetX = injureBy.x;
            targetY = injureBy.y;
        }
        else
        {
            targetX = cFocus.cx;
            targetY = cFocus.cy;
        }
        if (templateId < 0x49 || templateId == 0x4c)
        {
            if (Mob.arrMobTemplate[templateId].rangeMove + xFirst < x)
            {
                p1 = 1;
            }
            if (x < xFirst - Mob.arrMobTemplate[templateId].rangeMove)
            {
                p1 = 1;
            }
        }
        if (Mob.arrMobTemplate[templateId].element == 4 || Mob.arrMobTemplate[templateId].element == 5)
        {
            if (!isDontMove)
            {
                AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
                if (!train.boolSetting_juk.value)
                {
                    y = y + (targetY - y) / 0x14;
                }
            }
        }
        p2 = p2 + 1;
        if (path.Length - 1 < p2 || p1 == 1)
        {
            p1 = 1;
            if (p3 == 0)
            {
                if (cFocus == null)
                {
                    injureBy.stopMoving();
                }
            }
            else
            {
                Char effTarget;
                sbyte dartType;
                if (cFocus == null)
                {
                    effTarget = new Char();
                    effTarget.cx = injureBy.x;
                    effTarget.cy = injureBy.y;
                    effTarget.cID = -100;
                    dartType = GetSkill().dartType;
                }
                else
                {
                    effTarget = cFocus;
                    dartType = GetSkill().dartType;
                }
                MonsterDart.addMonsterDart(w * dir + x, y, isBoss || levelBoss > 0, dameMp, mpDame, effTarget, dartType);
            }
            isBusyAttackSomeOne = false;
        }
        dir = (x < targetX) ? 1 : -1;
    }
    else if (p1 == 1)
    {
        MobTemplate skill = Mob.arrMobTemplate[templateId];
        
        if (tick == path.Length)
        {
            status = 2;
            p1 = 0;
            p2 = 0;
            tick = 0;
        }
    }
    if (tick == 5 && cFocus != null)
    {
        Char me = Char.GetChar();
        if (cFocus.cID == me.cID)
        {
            if (templateId == 0x58 && p3 != 0)
            {
                GameScr.shakeTicks = 2;
            }
            if (templateId == 0x59)
            {
                GameScr.shakeTicks = 2;
            }
        }
    }
}

// RVA: 0x1FD980 Offset: 0x1FC580 VA: 0x101FD980
public void UpdateDirection() {
    bool flag2;
    uint var1;
  if (typeSuperEff == 0) {
    if (GameCanvas.gameTick % 0x19 == 0) {
      ServerEffect.SpawnOnEntity(0x72, this, 1);
    }
  }
  if (typeSuperEff == 1) {
    if (GameCanvas.gameTick % 4 == 0) {
      ServerEffect.SpawnOnEntity(0x84, this, 1);
    }
  }
  if (typeSuperEff == 2) {
    if (GameCanvas.gameTick % 7 == 0) {
      ServerEffect.SpawnOnEntity(0x83, this, 1);
    }
  }
  return;
}

// RVA: 0x1FE1C0 Offset: 0x1FCDC0 VA: 0x101FE1C0
private void updateMobWalk() {
    if (!isBusyAttackSomeOne)
    {
        if (GameCanvas.gameTick % 4 == 0)
        {
            int newVal;
            if (!UpdateAi())
            {
                if (templateId == 0x4c)
                {
                    newVal = frameStand[GameCanvas.gameTick % frameStand.Length];
                }
                else if (templateId < 0x49)
                {
                    if (!CheckTarget())
                    {
                        newVal = (frame == 10) ? 11 : 10;
                    }
                    else
                    {
                        newVal = 1;
                        if (frame == 1)
                        {
                            newVal = 0xf;
                        }
                    }
                }
                else
                {
                    newVal = (frame == 10) ? 11 : 10;
                }
            }
            else
            {
                newVal = frameWalkAi[GameCanvas.gameTick % frameWalkAi.Length];
            }
            frame = newVal;
        }
    }
    timeStatus = timeStatus - 1;
    if (timeStatus < 1 && (UpdateAi() || templateId == 0x4c || (0x48 < templateId && frame == 0xb) || (CheckTarget() && frame == 0xf) || (templateId < 0x3a && frame == 0xb)))
    {
        if ((imgHPtem == null || !injureThenDie) && mp != 0)
        {
            status = 5;
            if (imgHPtem != null)
            {
                dir = -imgHPtem.cDir;
                if (Res.tan(x - imgHPtem.cx) < 0x18)
                {
                    status = 2;
                }
            }
            timeStatus = 0;
            p3 = 0;
            p2 = 0;
            p1 = 0;
            imgHPtem = null;
            return;
        }
        else
        {
            status = 1;
            p3 = 0;
            p2 = (imgHPtem != null ? imgHPtem.cDir : -dir) * 2;
            p1 = -3;
            imgHPtem = null;
            return;
        }
    }
    if (getHPColor() == 0)
    {
        return;
    }
    if (imgHPtem == null)
    {
        return;
    }
    int step = imgHPtem.cDir;
    MobTemplate skill = Mob.arrMobTemplate[templateId];
    if (x <= xFirst - skill.rangeMove)
    {
        return;
    }
    MobTemplate skill2 = Mob.arrMobTemplate[templateId];
    if (skill2.rangeMove + xFirst <= x)
    {
        return;
    }
    x = x + step * 2;
}

// RVA: 0x176D40 Offset: 0x175940 VA: 0x10176D40 Slot: 4
public int getX() {
  return x;
}

// RVA: 0x1FDF00 Offset: 0x1FCB00 VA: 0x101FDF00
public static NewBoss GetTemplate(sbyte a) {
    Mob mob = (Mob)GameScr.ll_hqd.Get(a);
    if (mob != null)
    {
        if (mob is NewBoss)
        {
            return (NewBoss)mob;
        }
    }
    return null;
}

// RVA: 0x201FD0 Offset: 0x200BD0 VA: 0x10201FD0 Slot: 8
public virtual void Update() {
  if (status == 5) {
    status = 2;
    p3 = 0;
    p2 = 0;
    p1 = 0;
    forceWait = 0x32;
  }
  return;
}

// RVA: 0x1FFC10 Offset: 0x1FE810 VA: 0x101FFC10
public bool isPaint() {
    if (GameScr.camX <= x && x <= GameScr.camX + GameScr.screenWidth && GameScr.camY <= y && y <= GameScr.screenHeight + 0x1e + GameScr.camY)
    {
        if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length)
        {
            return false;
        }
        MobTemplate skill = Mob.arrMobTemplate[templateId];
        if (skill == null)
        {
            return false;
        }
        if (skill.data == null)
        {
            return false;
        }
        return skill.data.image != null && status != 0;
    }
    return false;
}

// RVA: 0x176430 Offset: 0x175030 VA: 0x10176430 Slot: 11
public virtual void UpdateAlt() {
  changBody = 0 != 0;
  return;
}

// RVA: 0x1FEFF0 Offset: 0x1FDBF0 VA: 0x101FEFF0
public void StopAttack() {
    int state = 0;
    try
    {
    if (injureThenDie)
    {
        status = 1;
        p2 = (imgHPtem != null ? imgHPtem.cDir : -dir) << 3;
        p1 = -5;
        p3 = 0;
    }
    state = 1;
    if (isIce)
    {
        return;
    }
    if (!isDontMove && !isWind)
    {
        AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
        if (!train.boolSetting_juk.value)
        {
            MobTemplate skill = Mob.arrMobTemplate[templateId];
            switch (skill.element)
            {
                case 0:
                    if (templateId != 0x4c)
                    {
                        frame = 0;
                        return;
                    }
                    frame = frameMove[GameCanvas.gameTick % frameMove.Length];
                    return;
                case 1:
                case 2:
                case 3:
                {
                    sbyte c = skill.speed;
                    if (skill.speed == 1)
                    {
                        if (GameCanvas.gameTick % 2 == 1)
                        {
                            return;
                        }
                    }
                    else if (skill.speed < 3)
                    {
                        if (GameCanvas.gameTick % 2 == 1)
                        {
                            c = (sbyte)(skill.speed - 1);
                        }
                    }
                    else
                    {
                        c = (sbyte)(skill.speed + mobId % 2);
                    }
                    x = c * dir + x;
                    if (Mob.arrMobTemplate[templateId].rangeMove + xFirst < x)
                    {
                        dir = -1;
                    }
                    else if (x < xFirst - Mob.arrMobTemplate[templateId].rangeMove)
                    {
                        dir = 1;
                    }
                    if (Char.abs(x - Char.GetChar().cx) < 0x28)
                    {
                        if (Char.abs(x - xFirst) < Mob.arrMobTemplate[templateId].rangeMove)
                        {
                            dir = (x <= Char.GetChar().cx) ? 1 : -1;
                            if (Char.abs(x - Char.GetChar().cx) < 0x14)
                            {
                                x = x + dir * -10;
                            }
                            status = 2;
                            forceWait = 0x14;
                        }
                    }
                    SetPath(w < 0x1f ? frameDashNear : frameDashFar);
                    return;
                }
                case 4:
                {
                    state = 4;
                    sbyte c = (sbyte)(mobId % 2 + skill.speed);
                    x = x + c * dir;
                    if (2 < GameCanvas.gameTick % 10)
                    {
                        y = y + c * dirV;
                    }
                    if (skill.rangeMove + xFirst < x)
                    {
                        dir = -1;
                        status = 2;
                        p1 = 0;
                        forceWait = GameCanvas.gameTick + (1 - GameCanvas.gameTick / 0x14) * 0x14;
                    }
                    else if (x < xFirst - skill.rangeMove)
                    {
                        dir = 1;
                        status = 2;
                        p1 = 0;
                        forceWait = GameCanvas.gameTick + (1 - GameCanvas.gameTick / 0x14) * 0x14;
                    }
                    if (yFirst + 0x18 < y)
                    {
                        dirV = -1;
                    }
                    else if (y < ((GameCanvas.gameTick / 10 - 2) * 10 - GameCanvas.gameTick) + yFirst)
                    {
                        dirV = 1;
                    }
                    return;
                }
                case 5:
                {
                    state = 5;
                    sbyte c = (sbyte)(mobId % 2 + skill.speed);
                    x = x + c * dir;
                    int frame_arg = GameCanvas.gameTick;
                    if (2 < frame_arg % 10)
                    {
                        int m = (mobId + frame_arg) % 2;
                        y = y + (sbyte)(m + c) * dirV;
                    }
                    if (skill.rangeMove + xFirst < x)
                    {
                        dir = -1;
                        status = 2;
                        p1 = 0;
                        forceWait = GameCanvas.gameTick + (1 - GameCanvas.gameTick / 0x14) * 0x14;
                    }
                    else if (x < xFirst - skill.rangeMove)
                    {
                        dir = 1;
                        status = 2;
                        p1 = 0;
                        forceWait = GameCanvas.gameTick + (1 - GameCanvas.gameTick / 0x14) * 0x14;
                    }
                    if (yFirst + 0x18 < y)
                    {
                        dirV = -1;
                    }
                    else if (y < ((GameCanvas.gameTick / 10 - 2) * 10 - GameCanvas.gameTick) + yFirst)
                    {
                        dirV = 1;
                    }
                    if (TileMap.hasTileFlag(x, y, 2))
                    {
                        if (5 < GameCanvas.gameTick % 10)
                        {
                            y = TileMap.snapYToTile(y);
                            status = 4;
                            p1 = 0;
                        }
                        dirV = -1;
                        return;
                    }
                    return;
                }
            }
            return;
        }
    }
    if (frameMove.Length - 1 < tick)
    {
        tick = 0;
    }
    frame = frameMove[tick];
    tick = tick + 1;
    }
    catch (Exception)
    {
        Res.Log("lineee: " + state);
    }
}

// RVA: 0x1FE550 Offset: 0x1FD150 VA: 0x101FE550
public int getHPColor() {
    AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
    if (train != null && train.boolSetting_juk != null && train.boolSetting_juk.value)
    {
        return 0;
    }
    if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length || Mob.arrMobTemplate[templateId] == null)
    {
        return 0;
    }
    return Mob.arrMobTemplate[templateId].element;
}

// RVA: 0x200140 Offset: 0x1FED40 VA: 0x10200140
public void UpdateState() {
  sleepEff = 0 != 0;
  return;
}

// RVA: 0x201FB0 Offset: 0x200BB0 VA: 0x10201FB0 Slot: 7
public int GetW() {
  return h;
}

// RVA: 0x1FFF10 Offset: 0x1FEB10 VA: 0x101FFF10
public void Respawn() {
    maxMp = TimeUtils.GetCurrentTimeMillis();
    injureThenDie = true;
    mp = 0;
    status = 1;
    Res.Log("MOB DIEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEe");
    p1 = -3;
    p2 = -dir;
    p3 = 0;
}

// RVA: 0x2004A0 Offset: 0x1FF0A0 VA: 0x102004A0 Slot: 12
public virtual void UpdateMovement() {
    if (isMafuba)
    {
        return;
    }
    OnHit();
    if (blindEff)
    {
        if (GameCanvas.gameTick % 5 == 0)
        {
            ServerEffect.addServerEffect(0x71, x, y, 1);
        }
    }
    if (sleepEff)
    {
        if (GameCanvas.gameTick % 10 == 0)
        {
            EffecMn.addEff(new Effect(0x29, x, y, 3, 1, 1));
        }
    }
    if (!GameCanvas.lowGraphic && status != 1 && status != 0)
    {
        if (!GameCanvas.lowGraphic)
        {
            if (GameCanvas.gameTick % (mobId * 2 + 0xf) == 0)
            {
                for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
                {
                    Char ch = (Char)GameScr.ll_hpz.Get(i);
                    if (ch != null && ch.skillStateY && ch.cf == 0x20)
                    {
                        Char eff = new Char();
                        eff.cx = ch.cx;
                        eff.cy = ch.cy - ch.ch;
                        if (ch.planet == 0)
                        {
                            MonsterDart.addMonsterDart(w * dir + x, y, isBigBoss(), -100L, -100L, eff, 0x19);
                        }
                    }
                }
                if (Char.GetChar() != null && Char.GetChar().skillStateY && Char.GetChar().cf == 0x20)
                {
                    Char eff2 = new Char();
                    eff2.cx = Char.GetChar().cx;
                    eff2.cy = Char.GetChar().cy - Char.GetChar().ch;
                    if (Char.GetChar().planet == 0)
                    {
                        MonsterDart.addMonsterDart(w * dir + x, y, isBoss || levelBoss > 0, -100L, -100L, eff2, 0x19);
                    }
                }
            }
        }
    }
    if (holdEffID != 0)
    {
        if (GameCanvas.gameTick % 5 == 0)
        {
            EffecMn.addEff(new Effect(holdEffID, x, y + 0x18, 3, 5, 1));
        }
    }
    if (isFreez)
    {
        if (GameCanvas.gameTick % 5 == 0)
        {
            ServerEffect.addServerEffect(0x71, x, y, 1);
        }
        long now = mSystem.CurrentTimeMillis();
        if (now - last >= 1000)
        {
            seconds = seconds - 1;
            last = now;
            if (seconds < 0)
            {
                isFreez = false;
                seconds = 0;
            }
        }
        int nv;
        if (!UpdateAi())
        {
            if (templateId == 0x4c)
            {
                nv = frameStand[GameCanvas.gameTick % frameStand.Length];
            }
            else if (templateId < 0x49 && CheckTarget())
            {
                nv = 1;
                if (GameCanvas.gameTick % 0x14 < 6)
                {
                    nv = 0xf;
                }
            }
            else
            {
                nv = (5 < GameCanvas.gameTick % 0x14) ? 11 : 10;
            }
        }
        else
        {
            nv = frameWalkAi[GameCanvas.gameTick % frameWalkAi.Length];
        }
        frame = nv;
    }
    if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length || Mob.arrMobTemplate[templateId] == null)
    {
        return;
    }
    if (Mob.arrMobTemplate[templateId].data == null)
    {
        return;
    }
    if (status == 0)
    {
        return;
    }
    if (isShadown)
    {
        removeHoldEff();
    }
    if (vMobMove == null)
    {
        if (Mob.arrMobTemplate[templateId].rangeMove != 0)
        {
            return;
        }
    }
    if (status != 3 && isBusyAttackSomeOne)
    {
        if (cFocus == null)
        {
            if (injureBy != null)
            {
                injureBy.stopMoving();
            }
        }
        else
        {
            cFocus.ApplyDamage(dameMp, mpDame, false, true);
        }
        isBusyAttackSomeOne = false;
    }
    if (levelBoss > 0)
    {
        if (typeSuperEff == 0)
        {
            if (GameCanvas.gameTick % 0x19 == 0)
            {
                ServerEffect.SpawnOnEntity(0x72, this, 1);
            }
        }
        if (typeSuperEff == 1)
        {
            if (GameCanvas.gameTick % 4 == 0)
            {
                ServerEffect.SpawnOnEntity(0x84, this, 1);
            }
        }
        if (typeSuperEff == 2)
        {
            if (GameCanvas.gameTick % 7 == 0)
            {
                ServerEffect.SpawnOnEntity(0x83, this, 1);
            }
        }
    }
    switch (status)
    {
        case 1:
        {
            y = y + p1;
            isWind = false;
            isDisable = false;
            isDontMove = false;
            isFire = false;
            isIce = false;
            if ((GameCanvas.gameTick & 1) == 0)
            {
                if (p2 < 2)
                {
                    if (p2 < -1)
                    {
                        p2 = p2 + 1;
                    }
                }
                else
                {
                    p2 = p2 - 1;
                }
            }
            x = x + p2;
            if (!UpdateAi())
            {
                if (templateId == 0x4c)
                {
                    frame = frameStand[GameCanvas.gameTick % frameStand.Length];
                }
                else if (!CheckMp() && CheckTarget())
                {
                    frame = 0xf;
                }
                else
                {
                    frame = 0xb;
                }
            }
            else
            {
                frame = frameWalkAi[GameCanvas.gameTick % frameWalkAi.Length];
            }
            if (isDie)
            {
                isDie = false;
                if (isMobMe)
                {
                    int i = 0;
                    while (GameScr.ll_hqd.Size() > i)
                    {
                        Mob elem = (Mob)GameScr.ll_hqd.Get(i);
                        if (elem != null && elem.mobId == mobId)
                        {
                            GameScr.ll_hqd.RemoveAt(i);
                        }
                        i = i + 1;
                    }
                }
                p1 = 0;
                p2 = 0;
                y = 0;
                x = 0;
                mp = GetSkill().hp;
                status = 0;
                timeStatus = 0;
                return;
            }
            int evi = TileMap.getTileTypeAtPixel(x, y);
            if ((evi & 2) == 0)
            {
                p1 = p1 + 1;
            }
            else
            {
                if (p1 < 5)
                {
                    p1 = -p1;
                }
                else
                {
                    p1 = -4;
                }
                if (p3 == 0)
                {
                    p3 = 0x10;
                }
            }
            if (0 < p3)
            {
                p3 = p3 - 1;
                if (p3 == 0)
                {
                    isDie = true;
                    return;
                }
            }
            break;
        }
        case 2:
        {
            if (holdEffID == 0 && !isFreez && !blindEff && !sleepEff)
            {
                timeStatus = 0;
                UpdateMovementAlt();
            }
            break;
        }
        case 3:
        {
            if (holdEffID == 0 && !blindEff && !sleepEff && !isFreez)
            {
                updateMobStandWait();
                return;
            }
            break;
        }
        case 4:
        {
            if (holdEffID == 0 && !blindEff && !sleepEff && !isFreez)
            {
                int nv2 = p1 + 1;
                timeStatus = 0;
                p1 = nv2;
                if (mobId + (8 - mobId / 5) * 5 < nv2)
                {
                    y = y - 2;
                    status = 5;
                    p1 = 0;
                    return;
                }
            }
            break;
        }
        case 5:
        {
            if (holdEffID == 0 && !blindEff && !sleepEff)
            {
                if (!isFreez)
                {
                    timeStatus = 0;
                    StopAttack();
                    return;
                }
                MobTemplate skill = Mob.arrMobTemplate[templateId];
                if (skill.element != 4)
                {
                    return;
                }
                AutoTrainModule train = (AutoTrainModule)(object)AutoTrainModule.instance;
                if (train.boolSetting_juk.value)
                {
                    return;
                }
                ty = ty + 1;
                wt = wt + 1;
                fy = fy + (wy ? -1 : 1);
                if (wt != 10)
                {
                    return;
                }
                wt = 0;
                wy = !wy;
                return;
            }
            break;
        }
        case 6:
        {
            int nv3 = p1 + 1;
            timeStatus = 0;
            p1 = nv3;
            y = y + nv3;
            if (yFirst <= y)
            {
                y = yFirst;
                p1 = 0;
                status = 5;
                return;
            }
            break;
        }
        case 7:
        {
            updateMobWalk();
            return;
        }
    }
}

// RVA: 0x201FA0 Offset: 0x200BA0 VA: 0x10201FA0 Slot: 5
public int GetY() {
  return y;
}

// RVA: 0x1FBB40 Offset: 0x1FA740 VA: 0x101FBB40
static Mob()
{
    lastMob = new MyVector();
    newMob = new MyVector();
    imgHP = GameCanvas.LoadImage("/mainImage/myTexture2dmobHP.png");
}

// RVA: 0x1FDAA0 Offset: 0x1FC6A0 VA: 0x101FDAA0
public void stopMoving() {
    if (mp > 0 && status != 3 && status != 7)
    {
        timeStatus = 4;
        status = 7;
        if (getHPColor() != 0)
        {
            if (Res.tan(x - xFirst) < 0x1e)
            {
                x = x + dir * -10;
            }
        }
    }
}

// RVA: 0x1FDC80 Offset: 0x1FC880 VA: 0x101FDC80
public static BachTuoc CreateTemplateB() {
    for (int i = 0; ; i++)
    {
        if (GameScr.ll_hqd.Size() <= i)
        {
            return null;
        }
        object obj = GameScr.ll_hqd.Get(i);
        if (obj != null)
        {
            Mob mob = (Mob)obj;
            if (mob is BachTuoc)
            {
                return (BachTuoc)mob;
            }
        }
    }
}

// RVA: 0x201440 Offset: 0x200040 VA: 0x10201440 Slot: 13
public virtual void Paint(mGraphics a) {
    if (isHide)
    {
        return;
    }
    if (isMafuba)
    {
        if (changBody)
        {
            SmallImage.PaintPart(a, smallBody, xMFB, yMFB, (dir != 1) ? 2 : 0, mGraphics.HCENTER | mGraphics.BOTTOM);
            return;
        }
        if (Mob.arrMobTemplate == null || templateId < 0 || templateId >= Mob.arrMobTemplate.Length || Mob.arrMobTemplate[templateId] == null || Mob.arrMobTemplate[templateId].data == null)
        {
            return;
        }
        GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
        if (isMobMe && settings != null)
        {
            float ch = settings.GetChannel(12);
            if (0.0f < ch)
            {
                Mob.arrMobTemplate[templateId].data.PaintScaled(a, frame, xMFB, yMFB, (dir != 1) ? 1 : 0, 2, ch);
                return;
            }
        }
        Mob.arrMobTemplate[templateId].data.Paint(a, frame, xMFB, yMFB, (dir != 1) ? 1 : 0, 2);
        return;
    }
    if (isShadown && status != 0)
    {
        setAttack(a);
    }
    if (!isPaint())
    {
        return;
    }
    if (status == 1 && 0 < p3)
    {
        if (GameCanvas.gameTick % 3 == 0)
        {
            return;
        }
    }
    a.Translate(0, GameCanvas.transY);
    if (!changBody)
    {
        GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
        if (settings.selectedPart == 4)
        {
            a.SetColor(new Color(0f, 0f, 0f, 1f));
            a.FillRect(x - w / 2, ((fy - TileMap.size / 2) - h) + y, w, h);
            if (!(this is BigBoss2) && !(this is BachTuoc) && !(this is BigBoss) && !(this is NewBoss))
            {
                a.SetArgbWithAlpha(settings.GetColorIndex(0xffcc66), 255f);
            }
            else
            {
                a.SetColor(new Color(1f, 0f, 0f, 1f));
            }
            a.FillRect(x - (w - 2) / 2, ((fy - TileMap.size / 2) - (h - 1)) + y, w - 2, h - 2);
        }
        else if (settings.selectedPart < 4)
        {
            bool painted = false;
            if (isMobMe)
            {
                float ch = settings.GetChannel(12);
                if (0.0f < ch)
                {
                    Mob.arrMobTemplate[templateId].data.PaintScaled(a, frame, x, y + fy, (dir != 1) ? 1 : 0, 2, ch);
                    painted = true;
                }
            }
            if (!painted)
            {
                Mob.arrMobTemplate[templateId].data.Paint(a, frame, x, fy + y, (dir != 1) ? 1 : 0, 2);
            }
        }
    }
    else
    {
        SmallImage.PaintPart(a, smallBody, x, fy + y - 9, (dir == 1) ? 0 : 2, mGraphics.HCENTER | mGraphics.BOTTOM);
    }
    a.Translate(0, -GameCanvas.transY);
    if (Char.GetChar().mobFocus != null && Char.GetChar().mobFocus.Equals(this) && status != 1 && mp > 0)
    {
            int w2 = (per * 0x1b) / 100;
            int w1 = w2;
            if (per <= per_tem)
            {
                int kv = offset;
                if (3 < GameCanvas.gameTick % 6)
                {
                    offset = kv + 1;
                }
                per_tem = per_tem - kv;
                w1 = (per_tem * 0x1b) / 100;
                if (per_tem < 1)
                {
                    per_tem = 0;
                }
                if (per_tem < per)
                {
                    per_tem = per;
                }
                if (2 < offset)
                {
                    offset = 3;
                }
            }
            a.DrawImageSimple(GameScr.dl_hwi, x - 0xd, (y - h) - 5, mGraphics.TOP | mGraphics.LEFT);
            a.DrawImageClipFlipped(GameScr.dl_hwh, 0, 0, w1, 3, 0, x - 0xd, (y - h) - 5, mGraphics.TOP | mGraphics.LEFT);
            a.DrawImageClipFlipped(GameScr.dl_hwg, 0, 0, w2, 3, 0, x - 0xd, (y - h) - 5, mGraphics.TOP | mGraphics.LEFT);
            return;
    }
}

// RVA: 0x1FCC90 Offset: 0x1FB890 VA: 0x101FCC90
public bool IsBoss() {
    return this is BigBoss2 || this is BachTuoc || this is BigBoss || this is NewBoss;
}

// RVA: 0x201FC0 Offset: 0x200BC0 VA: 0x10201FC0 Slot: 6
public int GetH() {
  return w;
}

// RVA: 0x1FD490 Offset: 0x1FC090 VA: 0x101FD490
private void removeHoldEff() {
    int num3;
    int num4;
    int num5;
    int var1;
    int var2;
    bool flag5;
  var1 = x;
  num4 = (int)TileMap.size;
  if (num4 <= 0) {
    return;
  }
  xSd = var1;
  wCount = 0;
  num5 = num4;
  if (0 < ySd) {
    var2 = ySd;
    flag5 = TileMap.hasTileFlag(var1, var2, 2);
    if (!flag5) {
      num5 = xSd;
      num3 = ySd;
      num5 = TileMap.getTileType(num5 / num4, num3 / num4);
      if (num5 == 0) {
        isOutMap = 1 != 0;
        num5 = 0;
      }
      else {
        num5 = ySd;
        num3 = xSd;
        num4 = TileMap.getTileType(num3 / num4, num5 / num4);
        num5 = 0;
        if (num4 != 0) {
          var1 = xSd;
          var2 = ySd;
          flag5 = TileMap.hasTileFlag(var1, var2, 2);
          if (!flag5) {
            xSd = x;
            num5 = y;
            ySd = num5;
            isOutMap = 0 != 0;
          }
        }
      }
      do {
        if (isOutMap == false) {
          return;
        }
        if (9 < wCount) {
          return;
        }
        wCount = wCount + 1;
        num5 = ySd + 0x18;
        var1 = xSd;
        ySd = num5;
        flag5 = TileMap.hasTileFlag(var1, num5, 2);
      } while (!flag5);
      if (ySd % 0x18 != 0) {
        ySd = (ySd / 0x18) * 0x18;
      }
    }
  }
  return;
}

// RVA: 0x1FDB40 Offset: 0x1FC740 VA: 0x101FDB40
public static BigBoss CreateTemplateA() {
    for (int i = 0; ; i++)
    {
        if (GameScr.ll_hqd.Size() <= i)
        {
            return null;
        }
        object obj = GameScr.ll_hqd.Get(i);
        if (obj != null)
        {
            Mob mob = (Mob)obj;
            if (mob is BigBoss)
            {
                return (BigBoss)mob;
            }
        }
    }
}

// RVA: 0x200110 Offset: 0x1FED10 VA: 0x10200110
public void removeBlindEff() {
  if (holdEffID != 0) {
    holdEffID = 0;
  }
  return;
}
}


