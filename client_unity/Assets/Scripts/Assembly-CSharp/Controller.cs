// MessageHandler — MOD X - H TEAM (ModX_Game).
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


public class Controller : IMessageListener // TypeDefIndex
{
// Fields
protected static Controller me2; // 0x0
public Message messWait; // 0x8
public long lastWaitCheckTime; // 0x10
public int waitRetryCount; // 0x18
public static bool isLoadingData = false; // 0x4
public static bool isConnectOK; // 0x5
public static bool isConnectionFail; // 0x6
public static bool isDisconnected; // 0x7
public static bool isMain; // 0x8
public static bool isStopReadMessage = false; // 0x9
public static MyHashTable lg_gqz = new MyHashTable(); // 0xC
public long nextLoginCheckTime; // 0x20
public static bool isGet_CLIENT_INFO = false; // 0x10

// Methods

// RVA: 0x350F50 Offset: 0x34FB50 VA: 0x10350F50 Slot: 5
public void SetOnline(bool a) {
  Controller.isMain = a;
  if (a)
  {
      if (AutoMapEngine.instance != null)
      {
          AutoMapEngine.instance.SetMapLoading(false);
      }
      Char.isLoadingMap = false;
      messWait = null;
  }
  mSystem.onConnectionFail();
  return;
}

// RVA: 0x350E30 Offset: 0x34FA30 VA: 0x10350E30
public static Controller gI() {
    if (Controller.me2 == null)
    {
        Controller.me2 = new Controller();
    }
    return Controller.me2;
}

// RVA: 0x358B90 Offset: 0x357790 VA: 0x10358B90
public void onMessage(Message a) {
    try
    {
        try
        {
            sbyte val = (sbyte)a.dis.ReadByteAlt();
            Res.outz("---messageNotLogin : " + val);
            if (val != 2)
            {
                return;
            }
            string str = a.dis.ReadStringAlt();
            mSystem.println(">>Get CLIENT_INFO");
            ServerListScreen.linkDefault = str;
            TileMap.ensureLoaded();
            ServerListScreen.SetStatusText(ServerListScreen.linkDefault);
            try
            {
                sbyte b2 = (sbyte)a.dis.ReadByteAlt();
                Panel.CanNapTien = b2 == 1;
            }
            catch (Exception)
            {
            }
            Controller.isStopReadMessage = true;
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e, null);
        }
    }
    finally
    {
        if (a != null)
        {
            a.cleanup();
        }
    }
}

// RVA: 0x3515B0 Offset: 0x3501B0 VA: 0x103515B0
private void createSkill(myReader a) {
    GameScr.vcSkill = (sbyte)a.ReadByteAlt();
    GameScr canvas = GameScr.getNpcTask();
    sbyte cnt1 = (sbyte)a.ReadByteAlt();
    canvas.sOptionTemplates = new SkillOptionTemplate[cnt1];
    for (int i = 0; i < GameScr.getNpcTask().sOptionTemplates.Length; i++)
    {
        GameScr.getNpcTask().sOptionTemplates[i] = new SkillOptionTemplate();
        GameScr.getNpcTask().sOptionTemplates[i].id = i;
        GameScr.getNpcTask().sOptionTemplates[i].name = a.ReadStringAlt();
    }
    GameScr.templateById.Clear();
    sbyte cnt2 = (sbyte)a.ReadByteAlt();
    GameScr.nClasss = new NClass[cnt2];
    for (int j = 0; j < GameScr.nClasss.Length; j++)
    {
        NClass rec = new NClass();
        GameScr.nClasss[j] = rec;
        rec.classId = j;
        rec.name = a.ReadStringAlt();
        sbyte cnt3 = (sbyte)a.ReadByteAlt();
        rec.skillTemplates = new SkillTemplate[cnt3];
        for (int k = 0; k < rec.skillTemplates.Length; k++)
        {
            SkillTemplate st = new SkillTemplate();
            rec.skillTemplates[k] = st;
            st.type = (sbyte)a.ReadByteAlt();
            st.name = a.ReadStringAlt();
            st.maxPoint = (int)(sbyte)a.ReadByteAlt();
            st.manaUseType = (int)(sbyte)a.ReadByteAlt();
            st.skillKind = (int)(sbyte)a.ReadByteAlt();
            st.iconId = (int)a.ReadShort();
            st.damInfo = a.ReadStringAlt();
            int w = 0x82;
            if (GameCanvas.w == 0x80)
            {
                w = 100;
            }
            else if (GameCanvas.h < 0xd1)
            {
                w = 100;
            }
            st.descriptions = mFont.tahoma_7_green2.WrapText(a.ReadStringAlt(), w);
            sbyte cnt4 = (sbyte)a.ReadByteAlt();
            st.skills = new Skill[cnt4];
            for (int m = 0; m < st.skills.Length; m++)
            {
                Skill sk = new Skill();
                st.skills[m] = sk;
                sk.skillId = a.ReadShort();
                sk.template = st;
                sk.point = (int)(sbyte)a.ReadByteAlt();
                sk.powRequire = a.ReadLong();
                sk.manaUse = (int)a.ReadShort();
                sk.coolDown = a.ReadInt();
                sk.dx = (int)a.ReadShort();
                sk.dy = (int)a.ReadShort();
                sk.maxFight = (int)(sbyte)a.ReadByteAlt();
                sk.damage = a.ReadShort();
                sk.price = a.ReadShort();
                sk.moreInfo = a.ReadStringAlt();
                SkillRegistry.AddSkill(sk);
            }
            if (GameScr.templateById.ContainsKey((int)st.type) == false)
            {
                GameScr.templateById.Add((int)st.type, st);
            }
        }
    }
}


// RVA: 0x27DFC0 Offset: 0x27CBC0 VA: 0x1027DFC0 Slot: 4
public void createMap(Message a) {
    try {
    GameCanvas.debug("SA1", 2);
    if (a.command != -74)
    {
        mSystem.println("=========> [READ] cmd= " + a.command);
    }
    Controller2.HandleConsignment(a);
    switch (a.command)
    {
        case -112:
        {
            sbyte b = a.dis.ReadByte();
            if (b == 0)
            {
                Mob mob = GameScr.GetEntity(a.dis.ReadByte());
                if (mob != null)
                {
                    mob.UpdateAlt();
                }
            }
            if (b == 1)
            {
                Mob mob2 = GameScr.GetEntity(a.dis.ReadByte());
                short dirVal = a.dis.ReadShort();
                if (mob2 != null)
                {
                    mob2.SetDirection(dirVal);
                }
            }
            break;
        }
        case -107:
        {
            sbyte b = a.dis.ReadByte();
            if (b == 0)
            {
                Char.GetChar().flagDefaultRx = false;
                PetPowerRateTracker.Reset();
            }
            if (b == 1)
            {
                Char.GetChar().flagDefaultRx = true;
            }
            if (b == 2)
            {
                TopNotifyBanner.Stop();
                Char mainChar = Char.GetMainChar();
                mainChar.headPartId = a.dis.ReadShort();
                mainChar.checkPerformEndMovePointAction();
                int count = a.dis.ReadByte() & 0xff;
                mSystem.println("num body = " + count);
                mainChar.arrItemBody = new Item[count];
                for (int i = 0; i < count; i++)
                {
                    short templateId = a.dis.ReadShort();
                    if (templateId == -1)
                    {
                        continue;
                    }
                    mainChar.arrItemBody[i] = new Item();
                    Char.GetMainChar().arrItemBody[i].template = ItemTemplateRegistry.GetTemplate(templateId);
                    int templateKind = (sbyte)Char.GetMainChar().arrItemBody[i].template.type;
                    Char.GetMainChar().arrItemBody[i].quantity = a.dis.ReadInt();
                    mSystem.println("3");
                    Char.GetMainChar().arrItemBody[i].info = a.dis.ReadString();
                    Char.GetMainChar().arrItemBody[i].content = a.dis.ReadString();
                    Char.GetMainChar().arrItemBody[i].indexUI = i;
                    int optionCount = a.dis.ReadByte() & 0xff;
                    mSystem.println("option size= " + optionCount);
                    if (optionCount != 0)
                    {
                        Char.GetMainChar().arrItemBody[i].itemOption = new ItemOption[optionCount];
                        for (int j = 0; j < Char.GetMainChar().arrItemBody[i].itemOption.Length; j++)
                        {
                            ItemOption opt = ParseResult(a);
                            if (opt != null)
                            {
                                Char.GetMainChar().arrItemBody[i].itemOption[j] = opt;
                            }
                        }
                    }
                    if (templateKind != 0)
                    {
                        if (templateKind == 1)
                        {
                            Char.GetMainChar().bodyPartId = Char.GetMainChar().arrItemBody[i].template.part;
                        }
                    }
                    else
                    {
                        Char.GetMainChar().legPartId = Char.GetMainChar().arrItemBody[i].template.part;
                    }
                }
                Char mc = Char.GetMainChar();
                mc.cHP = a.dis.ReadLong();
                mc.cMaxHP = a.dis.ReadLong();
                mc.cMP = a.dis.ReadLong();
                mc.cMaxMP = a.dis.ReadLong();
                mc.attackPower = a.dis.ReadLong();
                mc.currStrLevel = a.dis.ReadString();
                mc.strInfo = a.dis.ReadString();
                mc.cPower = a.dis.ReadLong();
                PetPowerRateTracker.RecordSample(Char.GetChar() != null ? Char.GetChar().cID : 0, mc.cPower, TimeUtils.GetCurrentTimeMillis());
                mc.expPercent = a.dis.ReadLong();
                mc.petStatus = a.dis.ReadByte();
                mc.skillStateTimer = a.dis.ReadShort();
                mc.cMaxStamina = a.dis.ReadShort();
                mc.critRate = (sbyte)a.dis.ReadByte();
                mc.armor = a.dis.ReadLong();
                int skillCount = (sbyte)a.dis.ReadByte();
                mc.arrPetSkill = new Skill[skillCount];
                mSystem.println("SKILLENT = " + Char.GetMainChar().arrPetSkill?.ToString());
                for (int i = 0; i < mc.arrPetSkill.Length; i++)
                {
                    short skillId = a.dis.ReadShort();
                    if (skillId == -1)
                    {
                        mc.arrPetSkill[i] = new Skill();
                        Char.GetMainChar().arrPetSkill[i].template = null;
                        Char.GetMainChar().arrPetSkill[i].moreInfo = a.dis.ReadString();
                    }
                    else
                    {
                        mc.arrPetSkill[i] = SkillRegistry.GetSkill(skillId);
                    }
                }
                sbyte v1 = a.dis.ReadByte();
                Char.GetMainChar().damageReduceRate = v1;
                Char.GetMainChar().critDameRate = a.dis.ReadShort();
                if (MainGameScreen.petStatusRefreshPending)
                {
                    if (GameCanvas.w > Panel.WIDTH_PANEL * 2)
                    {
                        Panel newScreen = (Panel)(object)new MainGameScreen();
                        GameCanvas.panel2 = newScreen;
                        string[][] arr = new string[1][];
                        arr[0] = new string[1];
                        arr[0][0] = string.Empty;
                        newScreen.stringArrayArrayArray_lzw[7] = arr;
                        newScreen.setTabChatManager();
                        newScreen.show();
                    }
                    else
                    {
                        GameCanvas.panel.stringArrayArrayArray_lzw[21] = mResources.stringArrayArray_lcu;
                    }
                    GameCanvas.panel.init();
                    GameCanvas.panel.show();
                }
                Char.GetMainChar().checkDelayFallIfTooHigh();
            }
            break;
        }
        case -99:
        {
            TopNotifyBanner.Stop();
            sbyte b = a.dis.ReadByte();
            if (b == 0)
            {
                GameCanvas.panel.vEnemy.removeAllElements();
                int count = a.dis.ReadByte() & 0xff;
                for (int i = 0; i < count; i++)
                {
                    Char chr = new Char();
                    chr.cID = a.dis.ReadInt();
                    chr.headPartId = a.dis.ReadShort();
                    chr.indexSpareSs = a.dis.ReadShort();
                    chr.legPartId = a.dis.ReadShort();
                    chr.bodyPartId = a.dis.ReadShort();
                    chr.modPartId = a.dis.ReadShort();
                    chr.currStrLevel = a.dis.ReadString();
                    string str = a.dis.ReadString();
                    bool flag = a.dis.ReadBool();
                    ChatLine line = new ChatLine(str);
                    line.sender = chr;
                    line.isOnline = flag;
                    mSystem.println("isonline = " + flag);
                    GameCanvas.panel.vEnemy.Add(line);
                }
                GameCanvas.panel.setTypeOption();
                GameCanvas.panel.show();
            }
            break;
        }
        case -98:
        {
            sbyte b = a.dis.ReadByte();
            GameCanvas.menu.showMenu = false;
            if (b == 0)
            {
                string str = a.dis.ReadString();
                Command cmd1 = new Command(mResources.YES, GameCanvas.instance, 888397, a.dis.ReadString());
                Command cmd2 = new Command(mResources.NO, GameCanvas.instance, 888396, null);
                GameCanvas.ShowConfirm(str, cmd1, cmd2);
            }
            break;
        }
        case -97:
        {
            Char.GetChar().activePoint = a.dis.ReadInt();
            break;
        }
        case -96:
        {
            sbyte first = a.dis.ReadByte();
            GameCanvas.panel.vTop.removeAllElements();
            string title = a.dis.ReadString();
            sbyte count = a.dis.ReadByte();
            for (int i = 0; i < count; i++)
            {
                int v1 = a.dis.ReadInt();
                int v2 = a.dis.ReadInt();
                short v3 = a.dis.ReadShort();
                short v4 = a.dis.ReadShort();
                short v5 = a.dis.ReadShort();
                short v6 = a.dis.ReadShort();
                string s1 = a.dis.ReadString();
                string s2 = a.dis.ReadString();
                TopInfo rec = new TopInfo();
                rec.rank = v1;
                rec.headID = v3;
                rec.headICON = v4;
                rec.body = v5;
                rec.leg = v6;
                rec.name = s1;
                rec.info = s2;
                rec.info2 = a.dis.ReadString();
                rec.pId = v2;
                GameCanvas.panel.vTop.Add(rec);
            }
            GameCanvas.panel.topName = title;
            GameCanvas.panel.SetType(first);
            GameCanvas.panel.show();
            break;
        }
        case -95:
        {
                sbyte kind = a.dis.ReadByte();
                if (kind == 0)
                {
                    int id = a.dis.ReadInt();
                    short sh = a.dis.ReadShort();
                    long val = a.dis.ReadLong();
                    SoundMn.GetInstance().radarItem();
                    Mob mob;
                    if (id == Char.GetChar().cID)
                    {
                        Mob nm = new Mob(id, false, false, false, false, false, sh, 1, val, 0, val, (short)(((Char.GetChar().cDir == 1) ? 40 : -40) + (Char.GetChar().cx & 0xffff)), (short)Char.GetChar().cy, 4, 0);
                        Char.GetChar().mobMe = nm;
                        Char.GetChar().mobMe.isMobMe = true;
                        Char.GetChar().setBossRespawnTimer(Char.GetChar().mobMe);
                        Effect eff = new Effect(18, Char.GetChar().mobMe.x, Char.GetChar().mobMe.y, 2, 10, -1);
                        EffecMn.addEff(eff);
                        Char.GetChar().tMobMeBorn = 30;
                        GameScr.ll_hqd.Add(Char.GetChar().mobMe);
                    }
                    else
                    {
                        Char other = GameScr.GetCharById(id);
                        if (other == null)
                        {
                            Mob existing = GameScr.GetEntityById(id);
                            if (existing != null)
                            {
                                goto L_102804CE;
                            }
                            mob = new Mob(id, false, false, false, false, false, sh, 1, val, 0, val, -100, -100, 4, 0);
                            mob.isMobMe = true;
                            GameScr.ll_hqd.Add(mob);
                            goto L_102804CE;
                        }
                        else
                        {
                            short px = (short)other.cx;
                            int py = other.cy;
                            mob = new Mob(id, false, false, false, false, false, sh, 1, val, 0, val, px, (short)py, 4, 0);
                            mob.isMobMe = true;
                            other.mobMe = mob;
                            other.setBossRespawnTimer(mob);
                            GameScr.ll_hqd.Add(mob);
                        }
                    }
                }
            L_102804CE:
                if (kind == 1)
                {
                    int id = a.dis.ReadInt();
                    sbyte sub = a.dis.ReadByte();
                    mSystem.println("mod attack id= " + id);
                    Char target = null;
                    if (id == Char.GetChar().cID)
                    {
                        Mob m = GameScr.GetEntityById(sub);
                        if (m == null)
                        {
                            goto L_1028063B;
                        }
                        target = Char.GetChar();
                        goto L_102805FC;
                    }
                    else
                    {
                        Char other = GameScr.GetCharById(id);
                        if (other != null)
                        {
                            Mob m2 = GameScr.GetEntityById(sub);
                            if (m2 != null)
                            {
                                target = other;
                                goto L_102805FC;
                            }
                        }
                        goto L_1028063B;
                    }
                L_102805FC:
                    target.mobMe.paintShadow(GameScr.GetEntityById(sub));
                }
            L_1028063B:
                if (kind == 2)
                {
                    a.flag = true;
                    int id1 = a.dis.ReadInt();
                    int id2 = a.dis.ReadInt();
                    long hp = a.dis.ReadLong();
                    long mp = a.dis.ReadLong();
                    if (id1 == Char.GetChar().cID)
                    {
                        mSystem.println("mob dame= " + hp);
                        Char target = GameScr.GetCharById(id2);
                        if (target != null)
                        {
                            target.lastMpDamage = mp;
                            target.ApplyDamage(hp, 0, false, true);
                            if (Char.GetChar().mobMe.isBusyAttackSomeOne == false)
                            {
                                Char.GetChar().mobMe.dameMp = hp;
                                Char.GetChar().mobMe.SetTarget(target);
                            }
                        }
                    }
                    else
                    {
                        Mob m = GameScr.GetEntityById(id1);
                        if (m != null)
                        {
                            a.flag = true;
                            Char target2 = null;
                            if (id2 == Char.GetChar().cID)
                            {
                                Char.GetChar().lastMpDamage = mp;
                                Char.GetChar().ApplyDamage(hp, 0, false, true);
                                if (m.isBusyAttackSomeOne == false)
                                {
                                    m.dameMp = hp;
                                    target2 = Char.GetChar();
                                    goto L_10280B6F;
                                }
                            }
                            else
                            {
                                target2 = GameScr.GetCharById(id2);
                                if (target2 != null)
                                {
                                    target2.lastMpDamage = mp;
                                    target2.ApplyDamage(hp, 0, false, true);
                                    if (m.isBusyAttackSomeOne == false)
                                    {
                                        m.dameMp = hp;
                                        goto L_10280B6F;
                                    }
                                }
                            }
                            goto L_10280B87;
                        L_10280B6F:
                            m.SetTarget(target2);
                        }
                    }
                }
            L_10280B87:
                if (kind == 3)
                {
                    int id1 = a.dis.ReadInt();
                    int id2 = a.dis.ReadInt();
                    long v1 = a.dis.ReadLong();
                    long v2 = a.dis.ReadLong();
                    Char chr = id1 == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(id1);
                    if (chr != null)
                    {
                        Mob m = GameScr.GetEntityById(id2);
                        if (chr.mobMe != null)
                        {
                            chr.mobMe.paintShadow(m);
                        }
                        if (m != null)
                        {
                            m.mp = v1;
                            m.setInjure();
                            GameCanvas.debug("SA83v2", 2);
                            if ((int)v2 == 0 && (int)((ulong)v2 >> 32) == 0)
                            {
                                m.x = m.xFirst;
                                m.y = m.yFirst;
                                GameScr.addFlyText(mResources.miss, m.x, m.y - m.h, 0, -2, mFont.MISS);
                            }
                            else
                            {
                                string s = "-" + NinjaUtil.getDate2(v2);
                                GameScr.addFlyText(s, m.x, m.y - m.h, 0, -2, 100);
                            }
                        }
                    }
                }
                if (kind == 5)
                {
                    int id1 = a.dis.ReadInt();
                    sbyte sub = a.dis.ReadByte();
                    int id2 = a.dis.ReadInt();
                    long v1 = a.dis.ReadLong();
                    long v2 = a.dis.ReadLong();
                    Char chr = id1 == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(id1);
                    if (chr == null)
                    {
                        return;
                    }
                    if (chr != null)
                    {
                        if (GameScr.sks != null && sub >= 0 && sub < GameScr.sks.Length)
                        {
                            chr.SetAutoSkill(GameScr.sks[sub], (TileMap.getTileTypeAtPixel(chr.cx, chr.cy) & 2) == 0 ? 1 : 0);
                        }
                        Mob m = GameScr.GetEntityById(id2);
                        if (m != null)
                        {
                            chr.cDir = m.x < chr.cx ? -1 : 1;
                            chr.mobFocus = m;
                            m.mp = v2;
                            m.setInjure();
                            if (v1 == 0)
                            {
                                m.x = m.xFirst;
                                m.y = m.yFirst;
                                GameScr.addFlyText(mResources.miss, m.x, m.y - m.h, 0, -2, mFont.MISS);
                            }
                            else
                            {
                                string s = "-" + NinjaUtil.getDate2(v1);
                                GameScr.addFlyText(s, m.x, m.y - m.h, 0, -2, 100);
                            }
                        }
                    }
                }
                if (kind == 6)
                {
                    int id = a.dis.ReadInt();
                    if (id == Char.GetChar().cID)
                    {
                        if (Char.GetChar().mobMe != null)
                        {
                            Char.GetChar().mobMe.Respawn();
                        }
                        Char.GetChar().bossTimerEnd = 0;
                    }
                    else
                    {
                        Char other = GameScr.GetCharById(id);
                        if (other != null)
                        {
                            Mob at = other.mobMe;
                            if (at != null)
                            {
                                at.Respawn();
                            }
                            other.bossTimerEnd = 0;
                        }
                    }
                }
                if (kind == 7)
                {
                    int id = a.dis.ReadInt();
                    if (id == Char.GetChar().cID)
                    {
                        Char.GetChar().mobMe = null;
                        Char.GetChar().bossTimerEnd = 0;
                        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
                        {
                            Mob m = (Mob)GameScr.ll_hqd.Get(i);
                            if (m.mobId == id)
                            {
                                GameScr.ll_hqd.RemoveAt(i);
                            }
                        }
                    }
                    else
                    {
                        Char other = GameScr.GetCharById(id);
                        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
                        {
                            Mob m = (Mob)GameScr.ll_hqd.Get(i);
                            if (m.mobId == id)
                            {
                                GameScr.ll_hqd.RemoveAt(i);
                            }
                        }
                        if (other != null)
                        {
                            other.mobMe = null;
                            other.bossTimerEnd = 0;
                        }
                    }
                }
                break;
        }
        case -94:
        {
            while (0 < a.dis.readInt())
            {
                short skillType = a.dis.ReadShort();
                int newCooldown = a.dis.ReadInt();
                for (int i = 0; i < Char.GetChar().vSkill.Size(); i++)
                {
                    Skill sk = (Skill)Char.GetChar().vSkill.Get(i);
                    if (sk != null && sk.skillId == skillType)
                    {
                        if (newCooldown < sk.GetCooldownDuration())
                        {
                            long now = mSystem.CurrentTimeMillis();
                            sk.lastTimeUseThisSkill = now - (sk.GetCooldownDuration() - newCooldown);
                            mSystem.println("1 chieu id= " + sk.template.type + " cooldown= " + newCooldown + "curr cool down= " + sk.coolDown);
                        }
                    }
                }
            }
            break;
        }
        case -93:
        {
            short len = a.dis.ReadShort();
            BgItem.sbyteArray_fcv = new sbyte[len];
            for (int i = 0; i < len; i++)
            {
                BgItem.sbyteArray_fcv[i] = a.dis.ReadByte();
            }
            break;
        }
        case -92:
        {
            sbyte b = a.dis.ReadByte();
            Main.typeClient = b;
            string resVersion = "ResVersion";
            if (StorageUtil.ReadText(resVersion) == null)
            {
                StorageUtil.InitStorage();
            }
            StorageUtil.SaveValue("clienttype", Main.typeClient);
            StorageUtil.SaveValue("lastZoomlevel", mGraphics.zoomLevel);
            if (StorageUtil.ReadText(resVersion) == null)
            {
                GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
            }
            break;
        }
        case -91:
        {
            sbyte count = a.dis.ReadByte();
            if (count < 0)
            {
                break;
            }
            GameCanvas.panel.stringArray_lzg = new string[count];
            GameCanvas.panel.stringArray_lzh = new string[count];
            for (int i = 0; i < count; i++)
            {
                GameCanvas.panel.stringArray_lzg[i] = a.dis.ReadString();
                GameCanvas.panel.stringArray_lzh[i] = a.dis.ReadString();
            }
            if (AutoMapEngine.instance != null)
            {
                AutoMapEngine.instance.SetTexts(GameCanvas.panel.stringArray_lzg);
                AutoMapEngine.instance.captions = GameCanvas.panel.stringArray_lzg;
            }
            if (AutoController.instance != null)
            {
                AutoController.instance.stringArray_jqm = GameCanvas.panel.stringArray_lzg;
            }
            GameCanvas.panel.initTabClans();
            GameCanvas.panel.show();
            break;
        }
        case -90:
        {
            sbyte state = a.dis.ReadByte();
            int id = a.dis.ReadInt();
            mSystem.println("===> UPDATE_BODY:    type = " + state);
            Char chr = id == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(id);
            if (state != -1)
            {
                short v1 = a.dis.ReadShort();
                short v2 = a.dis.ReadShort();
                short v3 = a.dis.ReadShort();
                sbyte nb = a.dis.ReadByte();
                if (chr == null)
                {
                    goto L_10282338;
                }
                int oldState = (sbyte)chr.isMonkey;
                if (chr.cID == id)
                {
                    chr.hideEyePaint = true;
                    chr.isMonkey = nb;
                    if (chr.isMonkey != 0)
                    {
                        chr.isWaitMonkey = false;
                        chr.isActionLocked = false;
                    }
                }
                else
                {
                    chr.hideEyePaint = true;
                    chr.isMonkey = nb;
                }
                if (v1 != -1)
                {
                    chr.headPartId = v1;
                }
                if (v2 != -1)
                {
                    chr.legPartId = v2;
                }
                if (v3 != -1)
                {
                    chr.bodyPartId = v3;
                }
                if (chr.isMonkey == 1)
                {
                    if (oldState == 0)
                    {
                        long now = TimeUtils.GetCurrentTimeMillis();
                        int dur = chr.headPartId == 192 ? 60 : chr.headPartId == 195 ? 70 : chr.headPartId == 196 ? 80 : chr.headPartId == 197 ? 100 : chr.headPartId == 199 ? 90 : chr.headPartId == 200 ? 110 : 120;
                        int baseDur = chr.optFlag0 == false ? 1000 : 5000;
                        chr.skillCooldownEnd2 = now + baseDur + dur;
                    }
                }
                else
                {
                    chr.skillCooldownEnd2 = 0;
                }
            }
            if (state == -1)
            {
                if (chr != null)
                {
                    chr.hideEyePaint = false;
                    chr.isMonkey = 0;
                    chr.skillCooldownEnd2 = 0;
                    goto L_10282338;
                }
            }
            else
            {
                goto L_10282338;
            }
        L_10282338:
            if (chr != null)
            {
                for (int i = 0; i < 54; i++)
                {
                    chr.refreshFrameEffect(0, i + 201);
                }
                if (200 < chr.modPartId && chr.modPartId < 255)
                {
                    Effect eff = new Effect(chr.modPartId, chr, 2, -1, 10, 1);
                    eff.typeEff = 5;
                    chr.AddEffect(eff);
                    break;
                }
            }
            break;
        }
        case -88:
        {
            GameCanvas.CloseMenu();
            GameCanvas.serverScr.UpdateAlt();
            break;
        }
        case -87:
        {
            mSystem.println("GET UPDATE_DATA " + a.dis.readInt() + " bytes");
            a.dis.mark(500000);
            LoadResources(a.dis, true);
            a.dis.close();
            sbyte[] buf = new sbyte[a.dis.readInt()];
            a.dis.ReadBytesInto(ref buf);
            sbyte[] ver = new sbyte[1];
            ver[0] = GameScr.vcData;
            StorageUtil.WriteSBytes("NRdataVersion", ver);
            LoginScr.isUpdateData = false;
            GameScr.getNpcTask().CheckDataVersion();
            break;
        }
        case -86:
        {
                sbyte kind = a.dis.ReadByte();
                mSystem.println("server gui ve giao dich action = " + kind);
                if (kind == 0)
                {
                    GameScr.getNpcTask().giaodich(a.dis.ReadInt());
                }
                if (kind == 1)
                {
                    Char chr = GameScr.GetCharById(a.dis.ReadInt());
                    if (chr == null) return;
                    GameCanvas.panel.setTypePlayerMenu(chr);
                    GameCanvas.panel.show();
                    Service.GetInstance().addPartyCancel(chr.cID);
                }
                if (kind == 2)
                {
                    sbyte itemId = a.dis.ReadByte();
                    int i = 0;
                    Item item = null;
                    while (true)
                    {
                        MyVector vec = GameCanvas.panel.vMyGD;
                        if (vec.Size() <= i)
                        {
                            goto L_102828C3;
                        }
                        item = (Item)vec.Get(i);
                        if (item.indexUI == itemId)
                        {
                            break;
                        }
                        i = i + 1;
                    }
                    GameCanvas.panel.vMyGD.addElement(item);
                }
            L_102828C3:
                if (kind == 6)
                {
                    GameCanvas.panel.isFriendLock = true;
                    if (GameCanvas.panel2 != null)
                    {
                        GameCanvas.panel2.isFriendLock = true;
                    }
                    GameCanvas.panel.vFriendGD.removeAllElements();
                    if (GameCanvas.panel2 != null)
                    {
                        GameCanvas.panel2.vFriendGD.removeAllElements();
                    }
                    int v = a.dis.ReadInt();
                    sbyte count = a.dis.ReadByte();
                    for (int i = 0; i < count; i++)
                    {
                        Item item = new Item();
                        item.template = ItemTemplateRegistry.GetTemplate(a.dis.ReadShort());
                        item.quantity = a.dis.ReadInt();
                        byte optCount = (byte)a.dis.ReadByte();
                        if (optCount != 0)
                        {
                            item.itemOption = new ItemOption[optCount];
                            for (int j = 0; j < item.itemOption.Length; j++)
                            {
                                ItemOption opt = ParseResult(a);
                                if (opt != null)
                                {
                                    item.itemOption[j] = opt;
                                    item.compare = GameCanvas.panel.CountItem(item);
                                }
                            }
                        }
                        Panel target = GameCanvas.panel2 == null ? GameCanvas.panel : GameCanvas.panel2;
                        target.vFriendGD.Add(item);
                    }
                    if (GameCanvas.panel2 == null)
                    {
                        GameCanvas.panel.friendMoneyGD = v;
                        if (GameCanvas.panel.currentTabIndex == 2)
                        {
                            GameCanvas.panel.initGiaoDichList(false);
                        }
                    }
                    else
                    {
                        GameCanvas.panel2.initGiaoDichList(false);
                        GameCanvas.panel2.friendMoneyGD = v;
                    }
                }
                if (kind == 7)
                {
                    TopNotifyBanner.Stop();
                    if (GameCanvas.panel.isShow)
                    {
                        GameCanvas.panel.closePanel();
                    }
                }
                break;
        }
        case -85:
        {
            mSystem.println("CAP CHAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
            sbyte kind = a.dis.ReadByte();
            if (kind == 0)
            {
                ushort len = a.dis.readUnsignedShort();
                mSystem.println("lent =" + len);
                sbyte[] buf = new sbyte[len];
                a.dis.CopyBytes(ref buf, 0, len);
                Image str = Image.FromSBytes(buf, 0, len);
                GameScr.dl_hzy = str;
                AutoCaptchaModule.instance.LoadSettings(buf);
                GameScr.getNpcTask().strCapcha = "-----";
                GameScr.getNpcTask().strTam = a.dis.ReadString();
                GameScr.getNpcTask().intArray_hzx = new int[GameScr.getNpcTask().strTam.Length];
                GameScr.getNpcTask().ku_hwj = new Mob();
                GameScr.getNpcTask().right = null;
            }
            if (kind == 1)
            {
                MobCapcha.isAttack = true;
            }
            if (kind == 2)
            {
                MobCapcha.explode = true;
                GameScr.getNpcTask().right = GameScr.getNpcTask().bq_hph;
            }
            break;
        }
        case -84:
        {
            sbyte id = a.dis.ReadByte();
            Mob mob = null;
            try
            {
                object obj = GameScr.ll_hqd.Get(id);
                mob = (Mob)obj;
            }
            catch (Exception)
            {
            }
            if (mob != null)
            {
                mob.dame = a.dis.ReadLong();
            }
            break;
        }
        case -83:
        {
            sbyte kind = a.dis.ReadByte();
            if (kind == 0)
            {
                short v1 = a.dis.ReadShort();
                short v2 = a.dis.ReadShort();
                int v3 = a.dis.ReadByte() & 0xff;
                int id = a.dis.ReadInt();
                a.dis.ReadString();
                short v4 = a.dis.ReadShort();
                short v5 = a.dis.ReadShort();
                sbyte flag = a.dis.ReadByte();
                GameScr.getNpcTask().fireEffectAlt = flag == 1;
                GameScr.getNpcTask().fireX = v4;
                GameScr.getNpcTask().fireY = v5;
                mSystem.println("xR= " + v4 + " yR= " + v5 + " +++++++++++++++++++++++++++++++++++++++");
                if (Char.GetChar().cID == id)
                {
                    GameCanvas.panel.doFireMapTrans();
                    GameScr.getNpcTask().startFireMapEvent(true);
                    goto L_1028367D;
                }
                else
                {
                    if (TileMap.mapID == v1 && TileMap.zoneID == v3)
                    {
                        GameScr.getNpcTask().startFireMapEvent(false);
                        goto L_1028367D;
                    }
                    if (1 < mGraphics.zoomLevel)
                    {
                        GameScr.getNpcTask().showViewInfo();
                        goto L_1028367D;
                    }
                }
            L_1028367D:
                GameScr.getNpcTask().fireMapId = v1;
                GameScr.getNpcTask().lastItemId = v2;
                GameScr.getNpcTask().fireZoneId = v3;
            }
            if (kind == 1)
            {
                mSystem.println("map RID = " + GameScr.getNpcTask().fireMapId + " zone RID= " + GameScr.getNpcTask().fireZoneId);
                mSystem.println("map ID = " + TileMap.mapID + " zone ID= " + TileMap.zoneID);
                if (GameScr.getNpcTask().fireMapId == TileMap.mapID && GameScr.getNpcTask().fireZoneId == TileMap.zoneID)
                {
                    GameScr.getNpcTask().getInjure();
                    break;
                }
                GameScr.getNpcTask().fireEffectActive = false;
                if (GameScr.getNpcTask().fireEffectAlt)
                {
                    GameScr.getNpcTask().fireEffectAlt = false;
                }
            }
            break;
        }
        case -82:
        {
            sbyte count = a.dis.ReadByte();
            TileMap.intCube_nrx = new int[count][][];
            TileMap.intMatrix_nrw = new int[count][];
            for (int i = 0; i < count; i++)
            {
                sbyte len = a.dis.ReadByte();
                TileMap.intMatrix_nrw[i] = new int[len];
                TileMap.intCube_nrx[i] = new int[len][];
                for (int j = 0; j < len; j++)
                {
                    TileMap.intMatrix_nrw[i][j] = a.dis.ReadInt();
                    sbyte len2 = a.dis.ReadByte();
                    TileMap.intCube_nrx[i][j] = new int[len2];
                    for (int k = 0; k < len2; k++)
                    {
                        TileMap.intCube_nrx[i][j][k] = (sbyte)a.dis.ReadByte();
                    }
                }
            }
            break;
        }
        case -81:
        {
            sbyte kind = a.dis.ReadByte();
            if (kind == 0)
            {
                string s1 = a.dis.ReadString();
                string s2 = a.dis.ReadString();
                GameCanvas.panel.setTabMessage();
                GameCanvas.panel.stringArray_mes = mFont.tahoma_7_green2.WrapText(s1, Panel.WIDTH_PANEL);
                GameCanvas.panel.stringArray_meu = mFont.tahoma_7_green2.WrapText(s2, Panel.WIDTH_PANEL);
                GameCanvas.panel.serverMessage = s2;
                GameCanvas.panel.show();
            }
            if (kind == 1)
            {
                GameCanvas.panel.vItemCombine.removeAllElements();
                sbyte count = a.dis.ReadByte();
                for (int i = 0; i < count; i++)
                {
                    sbyte id = a.dis.ReadByte();
                    for (int j = 0; j < Char.GetChar().arrItemBag.Length; j++)
                    {
                        Item item = Char.GetChar().arrItemBag[j];
                        if (item != null && item.indexUI == id)
                        {
                            item.isSelect = true;
                            GameCanvas.panel.vItemCombine.Add(item);
                        }
                    }
                }
                if (GameCanvas.panel.isShow)
                {
                    GameCanvas.panel.updateKeyCombine();
                }
            }
            if (kind == 2)
            {
                GameCanvas.panel.combineSuccess = 0;
                GameCanvas.panel.startCombineEffect(0);
            }
            if (kind == 3)
            {
                GameCanvas.panel.combineSuccess = 1;
                GameCanvas.panel.startCombineEffect(0);
            }
            if (kind == 4)
            {
                short v = a.dis.ReadShort();
                GameCanvas.panel.iconID3 = v;
                GameCanvas.panel.combineSuccess = 0;
                GameCanvas.panel.startCombineEffect(1);
            }
            if (kind == 5)
            {
                short v = a.dis.ReadShort();
                GameCanvas.panel.iconID3 = v;
                GameCanvas.panel.combineSuccess = 0;
                GameCanvas.panel.startCombineEffect(2);
            }
            if (kind == 6)
            {
                short v1 = a.dis.ReadShort();
                short v2 = a.dis.ReadShort();
                GameCanvas.panel.combineSuccess = 0;
                GameCanvas.panel.startCombineEffect(3);
                GameCanvas.panel.iconID1 = v1;
                GameCanvas.panel.iconID3 = v2;
            }
            if (kind == 7)
            {
                short v = a.dis.ReadShort();
                GameCanvas.panel.iconID3 = v;
                GameCanvas.panel.combineSuccess = 0;
                GameCanvas.panel.startCombineEffect(4);
            }
            if (kind == 8)
            {
                GameCanvas.panel.iconID3 = -1;
                GameCanvas.panel.combineSuccess = 1;
                GameCanvas.panel.startCombineEffect(4);
            }
            short mapId = 0;
            short x = 0;
            short y = 0;
            try
            {
                mapId = a.dis.ReadShort();
                x = a.dis.ReadShort();
                y = a.dis.ReadShort();
                GameCanvas.panel.xS = x - GameScr.camX;
                GameCanvas.panel.yS = y - GameScr.camY;
            }
            catch (Exception)
            {
            }
            for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
            {
                Npc npc = (Npc)GameScr.ll_hqe.Get(i);
                if (npc.template != null && npc.template.npcTemplateId == mapId)
                {
                    GameCanvas.panel.xS = npc.cx - GameScr.camX;
                    GameCanvas.panel.yS = npc.cy - GameScr.camY;
                    GameCanvas.panel.idNPC = mapId;
                    break;
                }
            }
            break;
        }
        case -80:
        {
                sbyte kind = a.dis.ReadByte();
                TopNotifyBanner.Stop();
                if (kind == 0)
                {
                    GameCanvas.panel.vFriend.removeAllElements();
                    int count = a.dis.ReadByte() & 0xff;
                    for (int i = 0; i < count; i++)
                    {
                        Char chr = new Char();
                        chr.cID = a.dis.ReadInt();
                        chr.headPartId = a.dis.ReadShort();
                        chr.indexSpareSs = a.dis.ReadShort();
                        chr.legPartId = a.dis.ReadShort();
                        chr.bodyPartId = a.dis.ReadShort();
                        chr.modPartId = a.dis.ReadShort();
                        chr.currStrLevel = a.dis.ReadString();
                        bool flag = a.dis.ReadBool();
                        string str = string.Concat(mResources.power, ": ", a.dis.ReadString());
                        ChatLine line = new ChatLine(str);
                        line.sender = chr;
                        line.isOnline = flag;
                        GameCanvas.panel.vFriend.Add(line);
                    }
                    GameCanvas.panel.doFireClanOption();
                    GameCanvas.panel.show();
                }
                if (kind == 3)
                {
                    MyVector vec = GameCanvas.panel.vFriend;
                    int id = a.dis.ReadInt();
                    mSystem.println("online offline id=" + id);
                    for (int i = 0; i < vec.Size(); i++)
                    {
                        ChatLine line = (ChatLine)vec.Get(i);
                        if (line.sender != null && line.sender.cID == id)
                        {
                            mSystem.println("online= " + line.isOnline);
                            line.isOnline = a.dis.ReadBool();
                            break;
                        }
                    }
                    goto L_10284BDB;
                }
                if (kind == 2)
                {
                    MyVector vec = GameCanvas.panel.vFriend;
                    int id = a.dis.ReadInt();
                    for (int i = 0; i < vec.Size(); i++)
                    {
                        ChatLine line = (ChatLine)vec.Get(i);
                        if (line.sender != null && line.sender.cID == id)
                        {
                            vec.addElement(line);
                            break;
                        }
                    }
                    if (!GameCanvas.panel.isShow)
                    {
                        break;
                    }
                    GameCanvas.panel.doFirePetMain();
                    break;
                }
            L_10284BDB:
                break;
        }
        case -79:
        {
            TopNotifyBanner.Stop();
            int id = a.dis.ReadInt();
            Char chr = GameCanvas.panel.charMenu;
            if (chr == null || Char.GetChar().cID == id)
            {
                return;
            }
            chr.cPower = a.dis.ReadLong();
            chr.strInfo = a.dis.ReadString();
            break;
        }
        case -77:
        {
            short len = a.dis.ReadShort();
            SmallImage.sbyteArray_nfg = new sbyte[len];
            SmallImage.maxSmall = len;
            SmallImage.imgNew = new Small[len];
            for (int i = 0; i < len; i++)
            {
                SmallImage.sbyteArray_nfg[i] = a.dis.ReadByte();
            }
            break;
        }
        case -76:
        {
            sbyte kind = a.dis.ReadByte();
            if (kind == 0)
            {
                sbyte count = a.dis.ReadByte();
                if (count >= 1)
                {
                    Char.GetChar().arrArchive = new Archivement[count];
                    for (int i = 0; i < count; i++)
                    {
                        Char.GetChar().arrArchive[i] = new Archivement();
                        Char.GetChar().arrArchive[i].info1 = string.Concat((i + 1).ToString(), ". ", a.dis.ReadString());
                        Char.GetChar().arrArchive[i].info2 = a.dis.ReadString();
                        Char.GetChar().arrArchive[i].money = a.dis.ReadShort();
                        Char.GetChar().arrArchive[i].isFinish = a.dis.ReadBool();
                        Char.GetChar().arrArchive[i].isRecieve = a.dis.ReadBool();
                    }
                }
                GameCanvas.panel.setTabSkill();
                GameCanvas.panel.show();
            }
            else if (kind == 1)
            {
                sbyte idx = a.dis.ReadByte();
                if (Char.GetChar().arrArchive[idx] != null)
                {
                    Char.GetChar().arrArchive[idx].isRecieve = true;
                }
            }
            break;
        }
        case -74:
        {
            if (ServerListScreen.stopDownload)
            {
                return;
            }
            if (!GameCanvas.isHDVersion())
            {
                Service.GetInstance().requestResource(3, null);
                SmallImage.loadBigRMS();
                SplashScr.imgLogo = null;
                string user = StorageUtil.ReadText("acc");
                if (user == null)
                {
                    string alt = string.Concat("userAo", ServerListScreen.ipSelect.ToString());
                    user = StorageUtil.ReadText(alt);
                }
                if (user != null)
                {
                    LoginScr.isContinueToLogin = true;
                }
                LoginScr login = new LoginScr();
                GameCanvas.loginScr = login;
                login.UpdateAlt();
                return;
            }
            Res.Log("1>>GET_IMAGE_SOURCE = " + a.dis.readInt());
            sbyte kind = a.dis.ReadByte();
            mSystem.println("2>GET_IMAGE_SOURCE = " + kind);
            if (kind == 0)
            {
                int expected = a.dis.ReadInt();
                mSystem.println("3>GET_IMAGE_SOURCE serverVersion = " + expected);
                if (!AutoSettingsPersistHelper.HasDownloadedResVersion(expected, mGraphics.zoomLevel))
                {
                    GameCanvas.serverScr.switchToMe2();
                }
                else
                {
                    SmallImage.loadBigRMS();
                    SplashScr.imgLogo = null;
                    ServerListScreen.loadScreen = true;
                    mSystem.println(">>>vo ne: " + GameCanvas.currentScreen?.ToString());
                    if (GameCanvas.currentScreen == GameCanvas.loginScr)
                    {
                        if (GameCanvas.loginScr == null)
                        {
                            GameCanvas.loginScr = new LoginScr();
                        }
                        GameCanvas.loginScr.actRegisterLeft();
                    }
                    else
                    {
                        if (GameCanvas.serverScr == null)
                        {
                            GameCanvas.serverScr = new ServerListScreen();
                        }
                        GameCanvas.serverScr.UpdateAlt();
                    }
                }
            }
            if (kind == 1)
            {
                ServerListScreen.strWait = mResources.downloading_data;
                ServerListScreen.nBig = a.dis.ReadShort();
                Service.GetInstance().requestResource(2, null);
            }
            if (kind == 2)
            {
                try
                {
                Controller.isLoadingData = true;
                GameCanvas.CloseMenu();
                ServerListScreen.demPercent = ServerListScreen.demPercent + 1;
                ServerListScreen.percent = (ServerListScreen.demPercent * 100) / ServerListScreen.nBig;
                string path = a.dis.ReadStringAlt();
                mSystem.println(">>>vo serverPath: " + path);
                string[] lines = Res.SplitString(path, "/", 0);
                string text = string.Concat("x", mGraphics.zoomLevel.ToString(), lines[lines.Length - 1]);
                int len = a.dis.ReadInt();
                sbyte[] buf = new sbyte[len];
                a.dis.CopyBytes(ref buf, 0, len);
                StorageUtil.WriteSBytes(text, buf);
                }
                catch (Exception)
                {
                    // Original (IL2CPP SEH, ber handler 0x10285DCF): show the
                    // restart-game error, then continue to the kind3 test —
                    // a bad kind2 payload must not abort the -74 handler.
                    GameCanvas.startOK(mResources.pls_restart_game_error, 0x22b5, null);
                }
            }
            if (kind == 3)
            {
                Controller.isLoadingData = false;
                int lastVer = a.dis.ReadInt();
                mSystem.println(">>>GET_IMAGE_SOURCE: lastVersion>> " + lastVer);
                AutoSettingsPersistHelper.RecordDownloadedResVersion(lastVer, mGraphics.zoomLevel);
                Service.GetInstance().requestResource(3, null);
                GameCanvas.CloseMenu();
                SplashScr.imgLogo = null;
                SmallImage.loadBigRMS();
                ServerListScreen.bigOk = true;
                ServerListScreen.loadScreen = true;
                GameScr.getNpcTask().loadDefaultonScreenSkill();
                GameScr.dataUnloaded = false;
                Service.GetInstance().requestUpdateData();
                // Round-13 debug (logging only): the -74 chain completed
                // (kind 3: ResVersion saved, resources requested, update
                // data requested) — the point after which the login may
                // auto-send via actRegisterLeft (kind 0) or the user
                // clicks "Choi TK".
                // NOTE (round 14): this log sits BEFORE the conditional
                // UpdateAlt() below — UpdateAlt() threw on Evans's PC
                // (silently swallowed by createMap's outer catch) and
                // the old placement after it never fired.
                if (GameCanvas.currentScreen != GameCanvas.loginScr)
                {
                    GameCanvas.serverScr.UpdateAlt();
                }
            }
            break;
        }
        case -70:
        {
            mSystem.println("BIG MESSAGE .......................................");
            GameCanvas.CloseMenu();
            short v = a.dis.ReadShort();
            string text = a.dis.ReadString();
            Npc npc = new Npc(-1, 0, 0, 0, 0, 0);
            npc.avatar = v;
            if (ChatPopup.serverChatPopUp == null)
            {
                break;
            }
            sbyte kind = a.dis.ReadByte();
            if (kind == 0)
            {
                Command cmd = new Command(mResources.CLOSE, ChatPopup.serverChatPopUp, 1001, null);
                ChatPopup.serverChatPopUp.cmdMsg1 = cmd;
                cmd.x = GameCanvas.w / 2 - 35;
                cmd.y = GameCanvas.h - 35;
            }
            if (kind == 1)
            {
                string s1 = a.dis.ReadString();
                string s2 = a.dis.ReadString();
                Command cmd = new Command(s2, ChatPopup.serverChatPopUp, 1000, s1);
                ChatPopup.serverChatPopUp.cmdMsg1 = cmd;
                cmd.x = GameCanvas.w / 2 - 75;
                cmd.y = GameCanvas.h - 35;
                Command cmd2 = new Command(mResources.CLOSE, ChatPopup.serverChatPopUp, 1001, null);
                ChatPopup.serverChatPopUp.cmdMsg2 = cmd2;
                cmd2.x = GameCanvas.w / 2 + 11;
                cmd2.y = GameCanvas.h - 35;
            }
            break;
        }
        case -69:
        {
            Char.GetChar().cMaxStamina = a.dis.ReadShort();
            break;
        }
        case -68:
        {
            Char.GetChar().skillStateTimer = a.dis.ReadShort();
            break;
        }
        case -67:
        {
            int idx = (int)a.@params[0];
            sbyte[] data = (sbyte[])a.@params[1];
            Small sm = SmallImage.imgNew[idx];
            Image img = DecodeImage(data);
            sm.img = img;
            break;
        }
        case -66:
        {
            try
            {
                short id = (short)a.@params[0];
                sbyte[] data = (sbyte[])a.@params[1];
                sbyte flag = (sbyte)a.@params[2];
                SpriteData tpl = Effect.GetTemplate(id);
                if (flag == 0)
                {
                    tpl.LoadData(data);
                }
                else
                {
                    tpl.Load(data, flag);
                }
                sbyte[] arr = (sbyte[])a.@params[3];
                Image newImg = Image.FromSBytes(arr, 0, arr.Length);
                if (tpl.image != null && tpl.image != newImg)
                {
                    Image.Release(tpl.image);
                }
                tpl.image = newImg;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.Log(ex);
                break;
            }
            break;
        }
        case -65:
        {
                TopNotifyBanner.Stop();
                int id = a.dis.ReadInt();
                sbyte kind = a.dis.ReadByte();
                if (kind != 0)
                {
                    Char self = Char.GetChar();
                    if (id == self.cID)
                    {
                        GameScr.getNpcTask().center = null;
                        if (kind == 1 || kind == 3)
                        {
                            Char.ischangingMap = true;
                        }
                        if (kind == 2)
                        {
                            self.update();
                        }
                    }
                    else
                    {
                        Char other = GameScr.GetCharById(id);
                        if (other != null)
                        {
                            int v;
                            if (kind == 1)
                            {
                                v = other.planet;
                                goto L_1028683E;
                            }
                            else if (kind == 3)
                            {
                                v = 3;
                                goto L_1028683E;
                            }
                            if (kind == 2)
                            {
                                goto L_10286903;
                            }
                            goto L_1028676E_END;
                        L_1028683E:
                            if (2 < v)
                            {
                                GameScr.shakeTicks = 10;
                            }
                            GameScr.removeCharWithEffect(id);
                            if (kind == 2)
                            {
                                goto L_10286903;
                            }
                        }
                    }
                }
                goto L_1028676E_END;
            L_10286903:
                Char.GetChar().update();
            L_1028676E_END:
                break;
        }
        case -64:
        {
            int id = a.dis.ReadInt();
            short v = a.dis.ReadShort();
            Char chr;
            if (id == Char.GetChar().cID)
            {
                chr = Char.GetChar();
            }
            else
            {
                chr = GameScr.GetCharById(id);
            }
            if (chr == null)
            {
                return;
            }
            bool canTrade = chr.isUseSkillSpec();
            chr.modPartId = v;
            for (int i = 0; i < 54; i++)
            {
                chr.refreshFrameEffect(0, i + 201);
            }
            if (200 < chr.modPartId && chr.modPartId < 255)
            {
                Effect eff = new Effect(chr.modPartId, chr, 2, -1, 10, 1);
                eff.typeEff = 5;
                chr.AddEffect(eff);
            }
            mSystem.println("cmd:-64 UPDATE BAG PLAER = " + chr.currStrLevel + id + " BAG ID= " + v);
            bool canTrade2 = chr.isUseSkillSpec();
            if (canTrade2 && canTrade == false)
            {
                chr.buffEndTime = TimeUtils.GetCurrentTimeMillis() + 300000;
            }
            break;
        }
        case -63:
        {
            mSystem.println("GET BAG");
            int id = a.dis.ReadShort();
            sbyte count = a.dis.ReadByte();
            ItemImageTemplate tpl = new ItemImageTemplate();
            tpl.id = id;
            if (count > 0)
            {
                tpl.shortArray_gda = new short[count];
                for (int i = 0; i < count; i++)
                {
                    tpl.shortArray_gda[i] = a.dis.ReadShort();
                    mSystem.println("ID=  " + id + " frame= " + tpl.shortArray_gda[i]);
                }
                ItemImageTemplate.lg_gde.Put(id.ToString() + string.Empty, tpl);
            }
            break;
        }
        case -62:
        {
            sbyte id = a.dis.ReadByte();
            sbyte count = a.dis.ReadByte();
            if (count > 0)
            {
                ItemImageTemplate tpl = ItemImageTemplate.GetById(id);
                if (tpl != null)
                {
                    tpl.shortArray_gda = new short[count];
                    for (int i = 0; i < count; i++)
                    {
                        tpl.shortArray_gda[i] = a.dis.ReadShort();
                    }
                }
            }
            break;
        }
        case -61:
        {
            int id = a.dis.ReadInt();
            if (id == Char.GetChar().cID)
            {
                if (Char.GetChar().clan != null)
                {
                    Char.GetChar().clan.ID = a.dis.ReadInt();
                }
            }
            else
            {
                Char chr = GameScr.GetCharById(id);
                if (chr != null)
                {
                    chr.clanId = a.dis.ReadInt();
                    if (chr.clanId == -2)
                    {
                        chr.isCopy = true;
                    }
                }
            }
            break;
        }
        case -60:
        {
            GameCanvas.debug("SA7666", 2);
            int id = a.dis.ReadInt();
            int lastId = -1;
            if (id == Char.GetChar().cID)
            {
                a.dis.ReadByte();
                a.dis.ReadByte();
                lastId = a.dis.ReadInt();
            }
            else
            {
                if (AutoController.instance.throttleUpdates)
                {
                    bool throttleActive = false;
                    if (nextLoginCheckTime != 0)
                    {
                        if (mSystem.CurrentTimeMillis() <= nextLoginCheckTime)
                        {
                            throttleActive = true;
                        }
                    }
                    if (throttleActive == false)
                    {
                        nextLoginCheckTime = mSystem.CurrentTimeMillis() + 300000;
                        if (LoginCheckClosure.Action___9__26_0 == null)
                        {
                            LoginCheckClosure.Action___9__26_0 = new Action(LoginCheckClosure.br_c___9.InvokeAction);
                        }
                        TimeUtils.RunActionDelayed(LoginCheckClosure.Action___9__26_0);
                    }
                }
                Char chr = GameScr.GetCharById(id);
                if (chr == null)
                {
                    return;
                }
                if (chr.eProtect != null)
                {
                    chr.setPaintPos(chr.cx, chr.cy, 10);
                    chr.cx = chr.eProtect.xEnd;
                    chr.cy = chr.eProtect.yEnd;
                }
                sbyte b = a.dis.ReadByte();
                bool flag = (TileMap.getTileTypeAtPixel(chr.cx, chr.cy) & 2) != 0;
                chr.SetAutoSkill(GameScr.sks[b], flag ? 0 : 1);
                sbyte count = a.dis.ReadByte();
                Char[] arr = new Char[count];
                int i = 0;
                while (i < arr.Length)
                {
                    int entryId = a.dis.ReadInt();
                    lastId = entryId;
                    Char entry;
                    if (entryId == Char.GetChar().cID)
                    {
                        entry = Char.GetChar();
                    }
                    else
                    {
                        entry = GameScr.GetCharById(entryId);
                    }
                    AutoPetModule.instance.CheckPetState(chr, entry);
                    arr[i] = entry;
                    if (i == 0)
                    {
                        if (entry.cx < chr.cx)
                        {
                            chr.cDir = -1;
                        }
                        else
                        {
                            chr.cDir = 1;
                        }
                    }
                    i = i + 1;
                }
                if (0 < i)
                {
                    chr.attChars = new Char[i];
                    for (int j = 0; j < chr.attChars.Length; j++)
                    {
                        chr.attChars[j] = arr[j];
                    }
                    chr.mobFocus = null;
                    chr.charFocus = chr.attChars[0];
                }
            }
            try
            {
            sbyte readContinue = a.dis.ReadByte();
            mSystem.println("isRead continue = " + readContinue);
            if (readContinue != 1)
            {
                break;
            }
            sbyte typeSkill = a.dis.ReadByte();
            mSystem.println("type skill = " + typeSkill);
            if (lastId == Char.GetChar().cID)
            {
                Char chr2 = Char.GetChar();
                long dmg = a.dis.ReadLong();
                mSystem.println("dame hit = " + dmg);
                bool isDie = a.dis.ReadBool();
                chr2.escapeOnHit = isDie;
                if (isDie)
                {
                    Char.isLockKey = true;
                }
                mSystem.println("isDie=" + chr2.escapeOnHit + "---------------------------------------");
                bool v = a.dis.ReadBool();
                chr2.isCritDame = v;
                chr2.isDameDisplayed = false;
                chr2.lastDamage = dmg;
                if (typeSkill != 0)
                {
                    break;
                }
                a.flag = true;
                chr2.ApplyDamage(dmg, 0, false, v);
                break;
            }
            Char chr3 = GameScr.GetCharById(lastId);
            if (chr3 != null)
            {
                long dmg = a.dis.ReadLong();
                mSystem.println("dame hit= " + dmg);
                bool isDie = a.dis.ReadBool();
                chr3.escapeOnHit = isDie;
                mSystem.println("isDie=" + chr3.escapeOnHit + "---------------------------------------");
                bool v = a.dis.ReadBool();
                chr3.isCritDame = v;
                chr3.isDameDisplayed = false;
                chr3.lastDamage = dmg;
                if (typeSkill != 0)
                {
                    break;
                }
                a.flag = true;
                chr3.ApplyDamage(dmg, 0, false, v);
                break;
            }
            return;
            }
            catch (Exception)
            {
            }
            break;
        }
        case -59:
        {
            sbyte b = a.dis.ReadByte();
            GameScr.getNpcTask().showCharRequestDialog(a.dis.ReadInt(), a.dis.ReadInt(), a.dis.ReadString(), b);
            break;
        }
        case -57:
        {
            GameScr.getNpcTask().showClanInviteDialog(a.dis.ReadString(), a.dis.ReadInt(), a.dis.ReadInt());
            break;
        }
        case -53:
        {
                TopNotifyBanner.Stop();
                int clanId = a.dis.ReadInt();
                mSystem.println("clanId= " + clanId);
                if (clanId == -1)
                {
                    Char.GetChar().clan = null;
                    if (ClanMessage.vMessage != null)
                    {
                        ClanMessage.vMessage.removeAllElements();
                        if (GameCanvas.panel.member != null)
                        {
                            GameCanvas.panel.member.removeAllElements();
                        }
                        if (GameCanvas.panel.myMember != null)
                        {
                            GameCanvas.panel.myMember.removeAllElements();
                        }
                        if (GameCanvas.currentScreen == GameScr.getNpcTask())
                        {
                            GameCanvas.panel.doFireLogMessage();
                        }
                        return;
                    }
                }
                else
                {
                    GameCanvas.panel.tabIcon = null;
                    if (Char.GetChar().clan == null)
                    {
                        Char.GetChar().clan = new Clan();
                    }
                    Char.GetChar().clan.ID = clanId;
                    Char.GetChar().clan.name = a.dis.ReadString();
                    Char.GetChar().clan.slogan = a.dis.ReadString();
                    Char.GetChar().clan.imgID = a.dis.ReadShort();
                    Char.GetChar().clan.powerPoint = a.dis.ReadString();
                    Char.GetChar().clan.text_gcv = a.dis.ReadString();
                    Char.GetChar().clan.currMember = a.dis.ReadByte() & 0xff;
                    Char.GetChar().clan.maxMember = a.dis.ReadByte() & 0xff;
                    Char.GetChar().role = a.dis.ReadByte();
                    Char.GetChar().clan.clanPoint = a.dis.ReadInt();
                    Char.GetChar().clan.level = a.dis.ReadByte();
                    GameCanvas.panel.myMember = new MyVector();
                    for (int i = 0; i < Char.GetChar().clan.currMember; i++)
                    {
                        Member member = new Member();
                        member.ID = a.dis.ReadInt();
                        member.head = a.dis.ReadShort();
                        member.headICON = a.dis.ReadShort();
                        member.leg = a.dis.ReadShort();
                        member.body = a.dis.ReadShort();
                        member.name = a.dis.ReadString();
                        member.role = a.dis.ReadByte();
                        member.powerPoint = a.dis.ReadString();
                        member.donate = a.dis.ReadInt();
                        member.receive_donate = a.dis.ReadInt();
                        member.clanPoint = a.dis.ReadInt();
                        member.curClanPoint = a.dis.ReadInt();
                        member.joinTime = NinjaUtil.getDate(a.dis.ReadInt());
                        GameCanvas.panel.myMember.Add(member);
                    }
                    sbyte subCount = a.dis.ReadByte();
                    for (int j = 0; j < (subCount & 0xff); j++)
                    {
                        readPhuBan_CHIENTRUONGNAMEK(a, -1);
                    }
                    if (GameCanvas.panel.isSearchClan == false && GameCanvas.panel.isViewMember == false && GameCanvas.panel.isMessage == false)
                    {
                        goto L_102885bc;
                    }
                    GameCanvas.panel.doFireLogMessage();
                }
            L_102885bc:
                mSystem.println("=>>>>>>>>>>>>>>>>>>>>>> -537 MY CLAN INFO");
                break;
        }
        case -52:
        {
            sbyte action = a.dis.ReadByte();
            if (action == 0)
            {
                Member member = new Member();
                member.ID = a.dis.ReadInt();
                member.head = a.dis.ReadShort();
                member.headICON = a.dis.ReadShort();
                member.leg = a.dis.ReadShort();
                member.body = a.dis.ReadShort();
                member.name = a.dis.ReadString();
                member.role = a.dis.ReadByte();
                member.powerPoint = a.dis.ReadString();
                member.donate = a.dis.ReadInt();
                member.receive_donate = a.dis.ReadInt();
                member.clanPoint = a.dis.ReadInt();
                member.joinTime = NinjaUtil.getDate(a.dis.ReadInt());
                if (GameCanvas.panel.myMember == null)
                {
                    GameCanvas.panel.myMember = new MyVector();
                }
                GameCanvas.panel.myMember.Add(member);
                GameCanvas.panel.refreshClanInfo();
            }
            if (action == 1)
            {
                MyVector list = GameCanvas.panel.myMember;
                sbyte idx = a.dis.ReadByte();
                list.RemoveAt(idx);
                GameCanvas.panel.currentListLength = GameCanvas.panel.currentListLength - 1;
                GameCanvas.panel.refreshClanInfo();
            }
            if (action != 2)
            {
                goto L_10288fb9;
            }
            Member newMember = new Member();
            newMember.ID = a.dis.ReadInt();
            newMember.head = a.dis.ReadShort();
            newMember.headICON = a.dis.ReadShort();
            newMember.leg = a.dis.ReadShort();
            newMember.body = a.dis.ReadShort();
            newMember.name = a.dis.ReadString();
            newMember.role = a.dis.ReadByte();
            newMember.powerPoint = a.dis.ReadString();
            newMember.donate = a.dis.ReadInt();
            newMember.receive_donate = a.dis.ReadInt();
            newMember.clanPoint = a.dis.ReadInt();
            newMember.joinTime = NinjaUtil.getDate(a.dis.ReadInt());
            for (int i = 0; i < GameCanvas.panel.myMember.Size(); i++)
            {
                Member entry = (Member)GameCanvas.panel.myMember.Get(i);
                if (entry.ID == newMember.ID)
                {
                    if (Char.GetChar().cID == newMember.ID)
                    {
                        Char.GetChar().role = newMember.role;
                    }
                    GameCanvas.panel.myMember.addElement(entry);
                    GameCanvas.panel.myMember.setElementAt(newMember, i);
                    return;
                }
            }
            L_10288fb9:
                mSystem.println("=>>>>>>>>>>>>>>>>>>>>>> -52  MY CLAN UPDSTE");
            break;
        }
        case -51:
        {
            TopNotifyBanner.Stop();
            readPhuBan_CHIENTRUONGNAMEK(a, 0);
            if (GameCanvas.panel.isMessage)
            {
                if (GameCanvas.panel.type == 5)
                {
                    GameCanvas.panel.refreshClanInfo();
                }
            }
            break;
        }
        case -50:
        {
            TopNotifyBanner.Stop();
            GameCanvas.panel.member = new MyVector();
            sbyte count = a.dis.ReadByte();
            for (int i = 0; i < count; i++)
            {
                Member member = new Member();
                member.ID = a.dis.ReadInt();
                member.head = a.dis.ReadShort();
                member.headICON = a.dis.ReadShort();
                member.leg = a.dis.ReadShort();
                member.body = a.dis.ReadShort();
                member.name = a.dis.ReadString();
                member.role = a.dis.ReadByte();
                member.powerPoint = a.dis.ReadString();
                member.donate = a.dis.ReadInt();
                member.receive_donate = a.dis.ReadInt();
                member.clanPoint = a.dis.ReadInt();
                member.joinTime = NinjaUtil.getDate(a.dis.ReadInt());
                GameCanvas.panel.member.Add(member);
            }
            GameCanvas.panel.isViewMember = true;
            GameCanvas.panel.isSearchClan = false;
            GameCanvas.panel.isMessage = false;
            if (GameCanvas.panel.member != null)
            {
                GameCanvas.panel.currentListLength = GameCanvas.panel.member.Size() + 2;
                GameCanvas.panel.refreshClanInfo();
            }
            break;
        }
        case -47:
        {
            TopNotifyBanner.Stop();
            sbyte count = a.dis.ReadByte();
            mSystem.println("clan = " + count);
            if (count != 0)
            {
                GameCanvas.panel.clans = new Clan[count];
                mSystem.println("clan search lent= " + GameCanvas.panel.clans.Length);
                for (int i = 0; i < GameCanvas.panel.clans.Length; i++)
                {
                    GameCanvas.panel.clans[i] = new Clan();
                    Clan clan = GameCanvas.panel.clans[i];
                    clan.ID = a.dis.ReadInt();
                    clan.name = a.dis.ReadString();
                    clan.slogan = a.dis.ReadString();
                    clan.imgID = a.dis.ReadShort();
                    clan.powerPoint = a.dis.ReadString();
                    clan.text_gcv = a.dis.ReadString();
                    clan.currMember = a.dis.ReadByte() & 0xff;
                    clan.maxMember = a.dis.ReadByte() & 0xff;
                    clan.date = a.dis.ReadInt();
                }
            }
            else
            {
                GameCanvas.panel.clanReport = mResources.cannot_find_clan;
                GameCanvas.panel.clans = null;
            }
            GameCanvas.panel.isSearchClan = true;
            GameCanvas.panel.isViewMember = false;
            GameCanvas.panel.isMessage = false;
            break;
        }
        case -46:
        {
            TopNotifyBanner.Stop();
            sbyte kind = a.dis.ReadByte();
            if (kind == 1 || kind == 3)
            {
                GameCanvas.CloseMenu();
                ItemImageTemplate.ll_gdd.removeAllElements();
                short count = a.dis.ReadShort();
                for (int i = 0; i < count; i++)
                {
                    ItemImageTemplate tpl = new ItemImageTemplate();
                    tpl.id = a.dis.ReadShort();
                    tpl.text_gcz = a.dis.ReadString();
                    tpl.priceXu = a.dis.ReadInt();
                    tpl.priceLuong = a.dis.ReadInt();
                    if (ItemImageTemplate.Exists(tpl.id) == false)
                    {
                        ItemImageTemplate.Add(tpl);
                    }
                    else
                    {
                        ItemImageTemplate existing = ItemImageTemplate.GetById((short)tpl.id);
                        existing.text_gcz = tpl.text_gcz;
                        ItemImageTemplate.GetById((short)tpl.id).priceXu = tpl.priceXu;
                        ItemImageTemplate.GetById((short)tpl.id).priceLuong = tpl.priceLuong;
                    }
                }
                if (Char.GetChar().clan != null)
                {
                    GameCanvas.panel.searchClan();
                }
            }
            if (kind == 4)
            {
                Char.GetChar().clan.imgID = a.dis.ReadShort();
                Char.GetChar().clan.slogan = a.dis.ReadString();
            }
            break;
        }
        case -45:
        {
                sbyte skillType = a.dis.ReadByte();
                int playerId = a.dis.ReadInt();
                short skillId = a.dis.ReadShort();
                mSystem.println(">.SKILL_NOT_FOCUS      skillNotFocusID: " + skillId + " skill type= " + skillType + "   player use= " + playerId);
                if (skillType == 20)
                {
                    sbyte b1 = a.dis.ReadByte();
                    sbyte b2 = a.dis.ReadByte();
                    short sh1 = a.dis.ReadShort();
                    bool flag = a.dis.ReadByte() != 0;
                    sbyte b3 = a.dis.ReadByte();
                    sbyte b4 = -1;
                    try
                    {
                        b4 = a.dis.ReadByte();
                    }
                    catch (Exception)
                    {
                    }
                    Char chr;
                    mSystem.println(">.SKILL_NOT_FOCUS  skill typeFrame= " + b1);
                    if (playerId == Char.GetChar().cID)
                    {
                        chr = Char.GetChar();
                    }
                    else
                    {
                        chr = GameScr.GetCharById(playerId);
                    }
                    if (chr != null)
                    {
                        chr.SetSkillState(skillId, flag, b1, b3, b2, sh1, b4);
                        if (Char.GetChar().cID != playerId && AutoPetModule.instance != null)
                        {
                            AutoPetModule.instance.CheckPetState(chr, Char.GetChar());
                        }
                    }
                }
                if (skillType == 21)
                {
                    SpriteEffect sprite = new SpriteEffect();
                    sprite.x = a.dis.ReadShort();
                    sprite.y = a.dis.ReadShort();
                    short v20 = a.dis.ReadShort();
                    short v30 = a.dis.ReadShort();
                    sbyte flagByte = 0;
                    sbyte count = 0;
                    SpriteEffect[] effects = null;
                    sbyte lastByte = -1;
                    Char chr;
                    if (playerId == Char.GetChar().cID)
                    {
                        chr = Char.GetChar();
                    }
                    else
                    {
                        chr = GameScr.GetCharById(playerId);
                    }
                    try
                    {
                        flagByte = a.dis.ReadByte();
                        count = a.dis.ReadByte();
                        if (0 < count)
                        {
                            effects = new SpriteEffect[count];
                            for (int i = 0; i < effects.Length; i++)
                            {
                                effects[i] = new SpriteEffect();
                                effects[i].targetType = a.dis.ReadByte();
                                if (effects[i].targetType == 0)
                                {
                                    effects[i].targetId = (sbyte)a.dis.ReadByte();
                                }
                                else
                                {
                                    effects[i].targetId = a.dis.ReadInt();
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                    try
                    {
                        lastByte = a.dis.ReadByte();
                    }
                    catch (Exception)
                    {
                    }
                    if (chr != null)
                    {
                        chr.SetSkillStruct(1, skillId, sprite, v20, v30, flagByte, effects, lastByte);
                        mSystem.println(">.SKILL_NOT_FOCUS  skill targetDame= " + sprite.x + ":" + sprite.y + "    c:" + chr.cx + ":" + chr.cy + "   cdir:" + chr.cDir);
                    }
                }
                if (skillType == 0)
                {
                    Char chr = null;
                    mSystem.println("id use= " + playerId);
                    if (playerId == Char.GetChar().cID)
                    {
                        chr = Char.GetChar();
                        mSystem.println("LOAD LAST SKILL");
                    }
                    else
                    {
                        chr = GameScr.GetCharById(playerId);
                        if (chr != null)
                        {
                            if ((TileMap.getTileTypeAtPixel(chr.cx, chr.cy) & 2) == 0)
                            {
                                chr.SetAutoSkill(GameScr.sks[skillId], 1);
                                chr.actionDelay = 20;
                            }
                            else
                            {
                                chr.SetAutoSkill(GameScr.sks[skillId], 0);
                            }
                        }
                    }
                    sbyte npcCount = a.dis.ReadByte();
                    mSystem.println("npc size= " + npcCount);
                    for (int i = 0; i < npcCount; i++)
                    {
                        sbyte idx = a.dis.ReadByte();
                        sbyte val = a.dis.ReadByte();
                        mSystem.println("index= " + idx);
                        if ((ushort)(skillId - 42) < 7)
                        {
                            Mob mob = (Mob)GameScr.ll_hqd.Get(idx);
                            mob.isFreez = true;
                            mob.seconds = val;
                            long now = mSystem.CurrentTimeMillis();
                            mob.cur = now;
                            mob.last = now;
                        }
                    }
                    sbyte charCount = a.dis.ReadByte();
                    for (int i = 0; i < charCount; i++)
                    {
                        int pid = a.dis.ReadInt();
                        sbyte pval = a.dis.ReadByte();
                        mSystem.println("player ID= " + pid + " my ID= " + Char.GetChar().cID);
                        if ((ushort)(skillId - 42) < 7)
                        {
                            if (pid == Char.GetChar().cID)
                            {
                                if (Char.GetChar().skillStateY == false && Char.GetChar().skillStateZ == false)
                                {
                                    GameScr.getNpcTask().fireCycleActive = true;
                                    Char.GetChar().isVisible = true;
                                    Char.GetChar().rideBlockCount = pval;
                                    long now = mSystem.CurrentTimeMillis();
                                    Char.GetChar().lastSeenMillis = now;
                                    Char.GetChar().lastTickTime = now;
                                    Char.GetChar().isActionLocked = true;
                                }
                                AutoPetModule.instance.CheckPetState(chr, Char.GetChar());
                            }
                            else
                            {
                                Char other = GameScr.GetCharById(pid);
                                if (other != null)
                                {
                                    if (other.skillStateY == false && other.skillStateZ == false)
                                    {
                                        other.isVisible = true;
                                        other.pkFlagWindow = pval;
                                        other.rideBlockCount = pval;
                                        long now = mSystem.CurrentTimeMillis();
                                        other.lastSeenMillis = now;
                                        other.lastTickTime = now;
                                    }
                                    else
                                    {
                                        AutoPetModule.instance.CheckPetState(chr, other);
                                    }
                                }
                            }
                        }
                    }
                }
                if (skillType == 1)
                {
                    if (playerId != Char.GetChar().cID)
                    {
                        Char chr = GameScr.GetCharById(playerId);
                        if (chr != null)
                        {
                            chr.isResetMove = true;
                        }
                    }
                }
                if (skillType == 3)
                {
                    if (playerId == Char.GetChar().cID)
                    {
                        Char.GetChar().isResetMove = false;
                    }
                    else
                    {
                        Char chr = GameScr.GetCharById(playerId);
                        if (chr != null)
                        {
                            chr.isResetMove = false;
                        }
                    }
                }
                if (skillType == 4)
                {
                    if (playerId == Char.GetChar().cID)
                    {
                        Char.GetChar().pkFlagWindow = a.dis.ReadShort() - 1000;
                        Char.GetChar().pkStartTime = mSystem.CurrentTimeMillis();
                        mSystem.println("second= " + Char.GetChar().pkFlagWindow + " last= " + Char.GetChar().pkStartTime);
                    }
                    else
                    {
                        Char chr = GameScr.GetCharById(playerId);
                        if (chr != null)
                        {
                            int state = chr.planet;
                            if (state == 0)
                            {
                                if (TileMap.mapID != 170)
                                {
                                    chr.startFlagTimer(false);
                                }
                                else
                                {
                                    if ((ushort)(skillId - 77) < 7)
                                    {
                                        chr.startFlagTimer(true);
                                    }
                                    if ((ushort)(skillId - 70) < 7)
                                    {
                                        chr.startFlagTimer(false);
                                    }
                                }
                            }
                            else if (state == 1)
                            {
                                if (TileMap.mapID == 170)
                                {
                                    bool v = (ushort)(skillId - 70) > 6 || (ushort)(skillId - 77) < 7;
                                    chr.startFlagTimer(v);
                                }
                                else
                                {
                                    chr.startFlagTimer(true);
                                }
                            }
                            else
                            {
                                if (TileMap.mapID == 170)
                                {
                                    bool v = (ushort)(skillId - 70) > 6 || (ushort)(skillId - 77) < 7;
                                    chr.startFlagTimer(v);
                                }
                            }
                            chr.skillTemplateId = skillId;
                            if ((ushort)(skillId - 70) < 7)
                            {
                                chr.isPunchKick = true;
                            }
                            chr.pkFlagWindow = a.dis.ReadShort();
                            chr.pkStartTime = mSystem.CurrentTimeMillis();
                        }
                    }
                }
                if (skillType == 5)
                {
                    Char chr;
                    if (playerId == Char.GetChar().cID)
                    {
                        chr = Char.GetChar();
                    }
                    else
                    {
                        chr = GameScr.GetCharById(playerId);
                        if (chr == null)
                        {
                            goto L_1028b5b0;
                        }
                    }
                    chr.resetPartTemp();
                }
            L_1028b5b0:
                if (skillType == 6)
                {
                    if (playerId == Char.GetChar().cID)
                    {
                        Char main = Char.GetChar();
                        main.SetAutoSkill2(GameScr.sks[skillId], 0);
                    }
                    else
                    {
                        Char chr = GameScr.GetCharById(playerId);
                        if (chr != null)
                        {
                            chr.SetAutoSkill2(GameScr.sks[skillId], 0);
                            SoundMn.GetInstance().charFall();
                        }
                    }
                }
                if (skillType == 7)
                {
                    if (playerId == Char.GetChar().cID)
                    {
                        Char.GetChar().pkFlagWindow = a.dis.ReadShort();
                        mSystem.println("second = " + Char.GetChar().pkFlagWindow);
                        Char.GetChar().pkStartTime = mSystem.CurrentTimeMillis();
                    }
                    else
                    {
                        Char chr = GameScr.GetCharById(playerId);
                        if (chr == null)
                        {
                            int pid = playerId;
                            short sh = a.dis.ReadShort();
                            AutoController.instance.RegisterBombEntry(new BombingCharEntry(pid, sh));
                        }
                        else
                        {
                            AutoCombatModule.instance.SetTimestamp(chr.cMaxHP);
                            chr.startFlagTimer(true);
                            chr.pkFlagWindow = a.dis.ReadShort();
                            chr.pkStartTime = mSystem.CurrentTimeMillis();
                            AutoController.instance.RegisterBombEntry(new BombingCharEntry(chr, chr.pkFlagWindow));
                            SoundMn.GetInstance().charFall();
                            AutoPetModule.instance.CheckPetState(chr, Char.GetChar());
                        }
                    }
                }
                if (skillType == 8)
                {
                    if (playerId != Char.GetChar().cID)
                    {
                        Char chr = GameScr.GetCharById(playerId);
                        if (chr != null)
                        {
                            chr.SetAutoSkill2(GameScr.sks[skillId], 0);
                        }
                    }
                }
                break;
        }
        case -44:
        {
            bool flag = Panel.WIDTH_PANEL * 2 < GameCanvas.w;
            sbyte kind = a.dis.ReadByte();
            int numGroups = a.dis.ReadByte() & 0xff;
            Char.GetChar().arrItemShop = new Item[numGroups][];
            GameCanvas.panel.stringArrayArray_lzn = new string[(flag ? 0 : 1) + numGroups][];
            for (int gi = 0; gi < GameCanvas.panel.stringArrayArray_lzn.Length; gi++)
            {
                GameCanvas.panel.stringArrayArray_lzn[gi] = new string[2];
            }
            if (kind == 2)
            {
                GameCanvas.panel.intArray_lzo = new int[numGroups];
                GameCanvas.panel.intArray_lzp = new int[numGroups];
            }
            if (flag == false)
            {
                GameCanvas.panel.stringArrayArray_lzn[numGroups] = mResources.stringArray_lgm;
            }
            for (int g = 0; g < numGroups; g++)
            {
                string str = a.dis.ReadString();
                string[] parts = Res.SplitString(str, "\n", 0);
                if (kind == 2)
                {
                    GameCanvas.panel.intArray_lzo[g] = a.dis.ReadByte() & 0xff;
                }
                if (parts.Length == 2)
                {
                    GameCanvas.panel.stringArrayArray_lzn[g] = parts;
                }
                if (parts.Length == 1)
                {
                    GameCanvas.panel.stringArrayArray_lzn[g][0] = parts[0];
                    GameCanvas.panel.stringArrayArray_lzn[g][1] = string.Empty;
                }
                int itemCount = a.dis.ReadByte() & 0xff;
                Char.GetChar().arrItemShop[g] = new Item[itemCount];
                Panel.strWantToBuy = mResources.say_wat_do_u_want_to_buy;
                if (kind == 1)
                {
                    Panel.strWantToBuy = mResources.say_wat_do_u_want_to_buy2;
                }
                for (int j = 0; j < itemCount; j++)
                {
                    short tplId = a.dis.ReadShort();
                    if (tplId == -1)
                    {
                        continue;
                    }
                    Char.GetChar().arrItemShop[g][j] = new Item();
                    Char.GetChar().arrItemShop[g][j].template = ItemTemplateRegistry.GetTemplate(tplId);
                    if (kind == 8)
                    {
                        Char.GetChar().arrItemShop[g][j].buyCoin = a.dis.ReadInt();
                        Char.GetChar().arrItemShop[g][j].buyGold = a.dis.ReadInt();
                        Char.GetChar().arrItemShop[g][j].quantity = a.dis.ReadInt();
                    }
                    else if (kind == 4)
                    {
                        Char.GetChar().arrItemShop[g][j].reason = a.dis.ReadString();
                    }
                    else if (kind == 0)
                    {
                        Char.GetChar().arrItemShop[g][j].buyCoin = a.dis.ReadInt();
                        Char.GetChar().arrItemShop[g][j].buyGold = a.dis.ReadInt();
                    }
                    else if (kind == 1)
                    {
                        Char.GetChar().arrItemShop[g][j].powerRequire = a.dis.ReadLong();
                    }
                    else if (kind == 2)
                    {
                        Char.GetChar().arrItemShop[g][j].itemId = a.dis.ReadShort();
                        Char.GetChar().arrItemShop[g][j].buyCoin = a.dis.ReadInt();
                        Char.GetChar().arrItemShop[g][j].buyGold = a.dis.ReadInt();
                        Char.GetChar().arrItemShop[g][j].buyType = a.dis.ReadByte();
                        Char.GetChar().arrItemShop[g][j].quantity = a.dis.ReadInt();
                        Char.GetChar().arrItemShop[g][j].isMe = a.dis.ReadByte();
                    }
                    else if (kind == 3)
                    {
                        Char.GetChar().arrItemShop[g][j].isBuySpec = true;
                        Char.GetChar().arrItemShop[g][j].iconSpec = a.dis.ReadShort();
                        Char.GetChar().arrItemShop[g][j].buySpec = a.dis.ReadInt();
                    }
                    byte optCount = (byte)a.dis.ReadByte();
                    if (optCount != 0)
                    {
                        Char.GetChar().arrItemShop[g][j].itemOption = new ItemOption[optCount];
                        for (int k = 0; k < Char.GetChar().arrItemShop[g][j].itemOption.Length; k++)
                        {
                            ItemOption opt = ParseResult(a);
                            if (opt != null)
                            {
                                Char.GetChar().arrItemShop[g][j].itemOption[k] = opt;
                                Char.GetChar().arrItemShop[g][j].compare = GameCanvas.panel.CountItem(Char.GetChar().arrItemShop[g][j]);
                            }
                        }
                    }
                    sbyte bv = a.dis.ReadByte();
                    Char.GetChar().arrItemShop[g][j].newItem = bv != 0;
                    sbyte bv2 = a.dis.ReadByte();
                    if (bv2 == 1)
                    {
                        short s1 = a.dis.ReadShort();
                        short s2 = a.dis.ReadShort();
                        short s3 = a.dis.ReadShort();
                        short s4 = a.dis.ReadShort();
                        Char.GetChar().arrItemShop[g][j].SetInfo(s1, s2, s3, s4);
                    }
                    if (kind == 2 && ServerConfig.dataVersion >= 237)
                    {
                        Char.GetChar().arrItemShop[g][j].nameNguoiKyGui = a.dis.ReadString();
                    }
                }
            }
            if (flag)
            {
                Panel screen = (Panel)(object)new MainGameScreen();
                if (kind == 2)
                {
                    GameCanvas.panel2 = screen;
                    GameCanvas.panel2.setTypeKiGuiOnly();
                    GameCanvas.panel2.show();
                }
                else
                {
                    GameCanvas.panel2 = screen;
                    GameCanvas.panel2.stringArrayArrayArray_lzw[7] = new string[][] { new string[] { string.Empty } };
                    GameCanvas.panel2.setTabChatManager();
                    GameCanvas.panel2.show();
                }
            }
            if (GameCanvas.panel != null && GameCanvas.panel.stringArrayArrayArray_lzw != null)
            {
                GameCanvas.panel.stringArrayArrayArray_lzw[1] = GameCanvas.panel.stringArrayArray_lzn;
                if (kind == 2)
                {
                    string[][] src = GameCanvas.panel.stringArrayArrayArray_lzw[1];
                    string[][] copy;
                    if (flag == false)
                    {
                        copy = new string[5][];
                        for (int t = 0; t < 5; t++)
                        {
                            copy[t] = src[t];
                        }
                    }
                    else
                    {
                        copy = new string[4][];
                        for (int t = 0; t < 4; t++)
                        {
                            copy[t] = src[t];
                        }
                    }
                    GameCanvas.panel.stringArrayArrayArray_lzw[1] = copy;
                }
                GameCanvas.panel.updateScroolMouse(kind);
                GameCanvas.panel.show();
                AutoTrainShopHelper.OnShopOpened();
                break;
            }
            break;
        }
        case -43:
        {
            sbyte b1 = a.dis.ReadByte();
            sbyte b2 = a.dis.ReadByte();
            sbyte b3 = a.dis.ReadByte();
            string str = a.dis.ReadString();
            if (ServerScr.instance != null && ServerScr.instance.TryHandleDropConfirm(b1, str, b2, b3)) break;
            GameCanvas.panel.AddChatLineAlt(b1, str, b2, b3);
            break;
        }
        case -42:
        {
            a.flag = true;
            Char.GetChar().statPoint2 = a.readInt3Byte();
            Char.GetChar().statPoint3 = a.readInt3Byte();
            Char.GetChar().statPoint1 = a.dis.ReadInt();
            Char.GetChar().cMaxHP = a.dis.ReadLong();
            Char.GetChar().cMaxMP = a.dis.ReadLong();
            Char.GetChar().cHP = a.dis.ReadLong();
            Char.GetChar().cMP = a.dis.ReadLong();
            Char.GetChar().baseSpeed = a.dis.ReadByte();
            Char.GetChar().hpFrom1000TiemNang = a.dis.ReadByte();
            Char.GetChar().mpFrom1000TiemNang = a.dis.ReadByte();
            Char.GetChar().damFrom1000TiemNang = a.dis.ReadByte();
            Char.GetChar().attackPower = a.dis.ReadLong();
            Char.GetChar().armor = a.dis.ReadLong();
            Char.GetChar().critRate = a.dis.ReadByte();
            Char.GetChar().expPercent = a.dis.ReadLong();
            Char.GetChar().expForOneAdd = a.dis.ReadShort();
            Char.GetChar().statPoint4 = a.dis.ReadInt();
            Char.GetChar().statPoint5 = a.dis.ReadByte();
            Char.GetChar().damageReduceRate = a.dis.ReadByte();
            Char.GetChar().critDameRate = a.dis.ReadShort();
            TopNotifyBanner.Stop();
            break;
        }
        case -41:
        {
            sbyte count = a.dis.ReadByte();
            Char.GetChar().chatLines = new string[count];
            for (int i = 0; i < count; i++)
            {
                Char.GetChar().chatLines[i] = a.dis.ReadString();
            }
            mSystem.println("---   xong  level caption cmd : " + a.command);
            break;
        }
        case -37:
        {
            sbyte action = a.dis.ReadByte();
            mSystem.println("cAction= " + action);
            if (action == 0)
            {
                    Char.GetChar().headPartId = a.dis.ReadShort();
                Char.GetChar().checkPerformEndMovePointAction();
                int count = a.dis.ReadByte() & 0xff;
                mSystem.println("num body = " + count);
                Char.GetChar().arrItemBody = new Item[count];
                for (int i = 0; i < count; i++)
                {
                    short tplId = a.dis.ReadShort();
                    if (tplId == -1)
                    {
                        continue;
                    }
                    Char.GetChar().arrItemBody[i] = new Item();
                    Char.GetChar().arrItemBody[i].template = ItemTemplateRegistry.GetTemplate((short)(tplId & 0xffff));
                    int tplType = Char.GetChar().arrItemBody[i].template.type;
                    Char.GetChar().arrItemBody[i].quantity = a.dis.ReadInt();
                    Char.GetChar().arrItemBody[i].info = a.dis.ReadString();
                    Char.GetChar().arrItemBody[i].content = a.dis.ReadString();
                    Char.GetChar().arrItemBody[i].indexUI = i;
                    byte optCount = (byte)a.dis.ReadByte();
                    if (optCount != 0)
                    {
                        Char.GetChar().arrItemBody[i].itemOption = new ItemOption[optCount];
                        for (int k = 0; k < Char.GetChar().arrItemBody[i].itemOption.Length; k++)
                        {
                            ItemOption opt = ParseResult(a);
                            if (opt != null)
                            {
                                Char.GetChar().arrItemBody[i].itemOption[k] = opt;
                            }
                        }
                    }
                    if (tplType != 0)
                    {
                        if (tplType == 1)
                        {
                            Char.GetChar().bodyPartId = Char.GetChar().arrItemBody[i].template.part;
                        }
                    }
                    else
                    {
                        Char.GetChar().legPartId = Char.GetChar().arrItemBody[i].template.part;
                    }
                }
                Char.GetChar().checkDelayFallIfTooHigh();
            }
            break;
        }
        case -36:
        {
            sbyte action = a.dis.ReadByte();
            mSystem.println("cAction= " + action);
            if (action == 0)
            {
                int count = a.dis.ReadByte() & 0xff;
                Char.GetChar().arrItemBag = new Item[count];
                GameScr.potionCount = 0;
                mSystem.println("numC=" + count);
                for (int i = 0; i < count; i++)
                {
                    short tplId = a.dis.ReadShort();
                    if (tplId == -1)
                    {
                        continue;
                    }
                    Char.GetChar().arrItemBag[i] = new Item();
                    Char.GetChar().arrItemBag[i].template = ItemTemplateRegistry.GetTemplate((short)(tplId & 0xffff));
                    Char.GetChar().arrItemBag[i].quantity = a.dis.ReadInt();
                    Char.GetChar().arrItemBag[i].info = a.dis.ReadString();
                    Char.GetChar().arrItemBag[i].content = a.dis.ReadString();
                    Char.GetChar().arrItemBag[i].indexUI = i;
                    byte optCount = (byte)a.dis.ReadByte();
                    if (optCount != 0)
                    {
                        Char.GetChar().arrItemBag[i].itemOption = new ItemOption[optCount];
                        for (int k = 0; k < Char.GetChar().arrItemBag[i].itemOption.Length; k++)
                        {
                            ItemOption opt = ParseResult(a);
                            if (opt != null)
                            {
                                Char.GetChar().arrItemBag[i].itemOption[k] = opt;
                            }
                        }
                        Char.GetChar().arrItemBag[i].compare = GameCanvas.panel.CountItem(Char.GetChar().arrItemBag[i]);
                    }
                    if (Char.GetChar().arrItemBag[i].template != null)
                    {
                    }
                    if (Char.GetChar().arrItemBag[i].template.type == 6)
                    {
                        GameScr.potionCount = GameScr.potionCount + Char.GetChar().arrItemBag[i].quantity;
                    }
                }
            }
            if (action == 2)
            {
                sbyte idx = a.dis.ReadByte();
                int newVal = a.dis.ReadInt();
                Item[] bag = Char.GetChar().arrItemBag;
                if (bag != null && idx >= 0 && idx < bag.Length && bag[idx] != null)
                {
                    int oldVal = bag[idx].quantity;
                    bag[idx].quantity = newVal;
                    bag[idx].Reset();
                    if (bag[idx].quantity < oldVal)
                    {
                        if (bag[idx].template != null && bag[idx].template.type == 6)
                        {
                            GameScr.potionCount = GameScr.potionCount + (bag[idx].quantity - oldVal);
                        }
                    }
                    if (bag[idx].quantity == 0)
                    {
                        bag[idx] = null;
                    }
                }
            }
            break;
        }
        case -35:
        {
            sbyte action = a.dis.ReadByte();
            mSystem.println("cAction= " + action);
            if (action == 0)
            {
                int count = a.dis.ReadByte() & 0xff;
                Char.GetChar().arrItemBox = new Item[count];
                GameCanvas.panel.hasUse = 0;
                for (int i = 0; i < count; i++)
                {
                    short tplId = a.dis.ReadShort();
                    if (tplId == -1)
                    {
                        continue;
                    }
                    Char.GetChar().arrItemBox[i] = new Item();
                    Char.GetChar().arrItemBox[i].template = ItemTemplateRegistry.GetTemplate((short)(tplId & 0xffff));
                    Char.GetChar().arrItemBox[i].quantity = a.dis.ReadInt();
                    Char.GetChar().arrItemBox[i].info = a.dis.ReadString();
                    Char.GetChar().arrItemBox[i].content = a.dis.ReadString();
                    Char.GetChar().arrItemBox[i].indexUI = i;
                    byte optCount = (byte)a.dis.ReadByte();
                    if (optCount != 0)
                    {
                        Char.GetChar().arrItemBox[i].itemOption = new ItemOption[optCount];
                        for (int k = 0; k < Char.GetChar().arrItemBox[i].itemOption.Length; k++)
                        {
                            ItemOption opt = ParseResult(a);
                            if (opt != null)
                            {
                                Char.GetChar().arrItemBox[i].itemOption[k] = opt;
                            }
                        }
                    }
                    GameCanvas.panel.hasUse++;
                }
            }
            if (action == 1)
            {
                sbyte bv = 0;
                try
                {
                    bv = a.dis.ReadByte();
                }
                catch (Exception)
                {
                }
                GameCanvas.panel.setTabPetStatus();
                GameCanvas.panel.isBoxClan = bv == 1;
                GameCanvas.panel.show();
            }
            if (action == 2)
            {
                sbyte idx = a.dis.ReadByte();
                int newVal = a.dis.ReadInt();
                Item[] box = Char.GetChar().arrItemBox;
                if (box != null && idx >= 0 && idx < box.Length && box[idx] != null)
                {
                    box[idx].quantity = newVal;
                    box[idx].Reset();
                    if (box[idx].quantity == 0)
                    {
                        box[idx] = null;
                    }
                }
            }
            break;
        }
        case -34:
        {
            sbyte act = a.dis.ReadByte();
            mSystem.println("act= " + act);
            if (act == 0)
            {
                MagicTree ent = GameScr.getNpcTask().kn_hwk;
                if (ent != null)
                {
                    mSystem.println("toi duoc day");
                    ent.id = a.dis.ReadShort();
                    ent.displayName = Res.changeString(a.dis.ReadString());
                    ent.x = a.dis.ReadShort();
                    ent.y = a.dis.ReadShort();
                    ent.level = a.dis.ReadByte();
                    ent.currPeas = a.dis.ReadShort();
                    ent.maxPeas = a.dis.ReadShort();
                    mSystem.println("curr Peas= " + ent.currPeas);
                    ent.strInfo = a.dis.ReadString();
                    int v = a.dis.ReadInt();
                    ent.seconds = v;
                    ent.timeToRecieve = v;
                    sbyte cnt = a.dis.ReadByte();
                    ent.peaOffsetsX = new int[cnt];
                    ent.peaOffsetsY = new int[cnt];
                    for (int j = 0; j < cnt; j++)
                    {
                        ent.peaOffsetsX[j] = a.dis.ReadByte();
                        ent.peaOffsetsY[j] = a.dis.ReadByte();
                    }
                    ent.isUpdate = a.dis.ReadBool();
                    long now = mSystem.CurrentTimeMillis();
                    ent.cur = now;
                    ent.last = now;
                    GameScr.getNpcTask().kn_hwk.isUpdateTree = true;
                }
            }
            if (act == 1)
            {
                MyVector vec = new MyVector();
                try
                {
                    while (a.dis.readInt() >= 1)
                    {
                        vec.Add(new Command(a.dis.ReadString(), GameCanvas.instance, 888392, (object)null));
                    }
                }
                catch (Exception ex)
                {
                    mSystem.println("Loi MAGIC_TREE " + ex);
                }
                GameCanvas.menu.OpenMenu(vec, 3);
            }
            if (act == 2)
            {
                MagicTree ent2 = GameScr.getNpcTask().kn_hwk;
                ent2.remainPeas = a.dis.ReadShort();
                ent2.seconds = a.dis.ReadInt();
                long now2 = mSystem.CurrentTimeMillis();
                ent2.cur = now2;
                ent2.last = now2;
                ent2.isUpdateTree = true;
                ent2.isPeasEffect = true;
            }
            break;
        }
        case -32:
        {
            short id = a.dis.ReadShort();
            int len = a.dis.ReadInt();
            sbyte[] buf = null;
            Image img = null;
            string bgKey = string.Concat(string.Empty, id.ToString());
            try
            {
                buf = new sbyte[len];
                for (int i = 0; i < len; i++)
                {
                    buf[i] = a.dis.ReadByte();
                }
                img = Image.FromSBytes(buf, 0, len);
                Image oldBg = BgItem.imgNew.get(bgKey) as Image;
                if (oldBg != null && oldBg != img)
                {
                    string k1 = bgKey + "blend1";
                    string k3 = bgKey + "blend3";
                    if (object.ReferenceEquals(BgItem.imgNew.get(k1), oldBg))
                    {
                        BgItem.imgNew.remove(k1);
                    }
                    if (object.ReferenceEquals(BgItem.imgNew.get(k3), oldBg))
                    {
                        BgItem.imgNew.remove(k3);
                    }
                    Image.Release(oldBg);
                }
                BgItem.imgNew.Put(bgKey, img);
            }
            catch (Exception)
            {
                buf = null;
                // MOD calls Image.createRGBImage here (VA 0x103CDEC0); in src that method is named FromPixels.
                Image placeholder = Image.FromPixels(new int[1], 1, 1, true);
                Image oldBg = BgItem.imgNew.get(bgKey) as Image;
                if (oldBg != null && oldBg != placeholder)
                {
                    string k1 = bgKey + "blend1";
                    string k3 = bgKey + "blend3";
                    bool sharedBlend = object.ReferenceEquals(BgItem.imgNew.get(k1), oldBg) || object.ReferenceEquals(BgItem.imgNew.get(k3), oldBg);
                    if (!sharedBlend)
                    {
                        Image.Release(oldBg);
                    }
                }
                BgItem.imgNew.Put(bgKey, placeholder);
            }
            if (buf != null)
            {
                StorageUtil.WriteSBytes(mGraphics.zoomLevel.ToString() + "bgItem" + id.ToString(), buf);
                BgItemMn.SetBlendLayer(id, img);
            }
            break;
        }
        case -31:
        {
            TileMap.ll_nqv.removeAllElements();
            short count = a.dis.ReadShort();
            mSystem.println("[ITEM_BACKGROUND] nItem= " + count);
            for (int i = 0; i < count; i++)
            {
                BgItem img = new BgItem();
                img.id = i;
                img.idImage = a.dis.ReadShort();
                img.layer = a.dis.ReadByte();
                img.dx = a.dis.ReadShort();
                img.dy = a.dis.ReadShort();
                sbyte cnt = a.dis.ReadByte();
                img.intArray_fcl = new int[cnt];
                img.intArray_fcm = new int[cnt];
                for (int j = 0; j < cnt; j++)
                {
                    img.intArray_fcl[j] = a.dis.ReadByte();
                    img.intArray_fcm[j] = a.dis.ReadByte();
                }
                TileMap.ll_nqv.Add(img);
            }
            break;
        }
        case -30:
        {
            HandleLoadSkill(a);
            break;
        }
        case -29:
        {
            onMessage(a);
            break;
        }
        case -28:
        {
            HandleUpdateMap(a);
            break;
        }
        case -26:
        {
            ServerListScreen.testConnect = 2;
            GameCanvas.debug("SA2", 2);
            string msg = a.dis.ReadString();
            MaintenanceGuard.OnServerNotice(msg);
            AutoItemUseIterator.OnServerInfo(msg);
            AutoSkhModule.instance.OnServerInfo(msg);
            AutoTrainShopHelper.Shared.OnServerInfo(msg);
            GameCanvas.ShowInfo(msg);
            TopNotifyBanner.Stop();
            LoginScr.isContinueToLogin = false;
            Char.isLoadingMap = false;
            if (AutoMapEngine.instance != null) AutoMapEngine.instance.SetMapLoading(false);
            if (GameCanvas.currentScreen == (object)GameCanvas.loginScr && GameCanvas.serverScr != null)
            {
                ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
            }
            if (msg != null && msg.Contains("Vui lòng chờ một lát nữa") && AutoController.instance != null)
            {
                if (((AutoController)(object)AutoController.instance).autoLoginActive)
                {
                    if (string.IsNullOrEmpty(Char.GetChar().currStrLevel))
                    {
                        ((AutoController)(object)AutoController.instance).autoLoginActive = false;
                    }
                }
            }
            break;
        }
        case -25:
        case 94:
        {
            GameCanvas.debug("SA3", 2);
            string sysText = a.dis.ReadString();
            MaintenanceGuard.OnServerNotice(sysText);
            AutoItemUseIterator.OnServerInfo(sysText);
            AutoSkhModule.instance.OnServerInfo(sysText);
            AutoTrainShopHelper.Shared.OnServerInfo(sysText);
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage(sysText, 0);
            }
            break;
        }
        case -24:
        {
            UnityEngine.Debug.Log("***************MAP_INFO**************");
            AutoMapEngine ame = (AutoMapEngine)(object)AutoMapEngine.instance;
            if (ame != null) ame.SetMapLoading(true);
            Char.isLoadingMap = true;
            GameScr.getNpcTask().kn_hwk = null;
            GameCanvas.isLoading = true;
            GameScr.resetAllvector();
            GameCanvas.CloseMenu();
            TileMap.ll_nqu.removeAllElements();
            PopUp.vPopups.removeAllElements();
            TileMap.mapID = a.dis.ReadByte() & 0xff;
            TileMap.planetID = a.dis.ReadByte();
            TileMap.tileSetId = a.dis.ReadByte();
            TileMap.bgID = a.dis.ReadByte();
            GameScr.ctBarActive = TileMap.mapID != 170;
            TileMap.typeMap = a.dis.ReadByte();
            TileMap.mapName = a.dis.ReadString();
            TileMap.zoneID = a.dis.ReadByte();
            try
            {
                TileMap.loadMapFromResource(TileMap.mapID);
            }
            catch (Exception)
            {
                Service.GetInstance().getArchivemnt(TileMap.mapID);
                waitRetryCount = 0;
                lastWaitCheckTime = TimeUtils.GetCurrentTimeMillis();
                messWait = a;
                break;
            }
            loadInfoMap(a);
            try
            {
                TileMap.isMapDouble = a.dis.ReadByte() != 0;
            }
            catch (Exception)
            {
            }
            GameScr.camX = GameScr.camDestX;
            GameScr.camY = GameScr.camDestY;
            GameCanvas.isRequestMapID = 2;
            GameCanvas.waitingTimeChangeMap = mSystem.CurrentTimeMillis() + 1000;
            break;
        }
        case -22:
        {
            GameCanvas.debug("SA65", 2);
            Char.isLockKey = true;
            Char.ischangingMap = true;
            GameScr.getNpcTask().tradeUnusedB = 0;
            GameScr.getNpcTask().tradeUnusedA = 0;
            Char.GetChar().mobFocus = null;
            Char.GetChar().npcFocus = null;
            Char.GetChar().charFocus = null;
            Char.GetChar().itemFocus = null;
            Char.GetChar().focus.removeAllElements();
            Char.GetChar().markCharId1 = -9999;
            Char.GetChar().markCharId2 = -9999;
            GameScr.getNpcTask().updateClickToArrow();
            GameScr.getNpcTask().center = null;
            break;
        }
        case -21:
        {
            GameCanvas.debug("SA60", 2);
            short id = a.dis.ReadShort();
            ItemMap found = null;
            int foundIdx = -1;
            for (int i = 0; i < GameScr.ll_hqa.Size(); i++)
            {
                ItemMap item = (ItemMap)GameScr.ll_hqa.Get(i);
                if (item.itemMapID == id)
                {
                    found = item;
                    foundIdx = i;
                    break;
                }
            }
            if (found != null)
            {
                GameScr.ll_hqa.RemoveAt(foundIdx);
                if (Char.GetChar().itemFocus != null && Char.GetChar().itemFocus.Equals(found))
                {
                    Char.GetChar().itemFocus = null;
                }
            }
            break;
        }
        case -20:
        {
            GameCanvas.debug("SA61", 2);
            Char.GetChar().itemFocus = null;
            short id = a.dis.ReadShort();
            ItemMap item = null;
            for (int i = 0; i < GameScr.ll_hqa.Size(); i++)
            {
                ItemMap cand = (ItemMap)GameScr.ll_hqa.Get(i);
                if (cand.itemMapID == id)
                {
                    item = cand;
                    break;
                }
            }
            if (item != null)
            {
                item.setPoint(Char.GetChar().cx, Char.GetChar().cy - 10);
                if (((ServerScr)(object)ServerScr.instance).IsItemAllowed(item.template.id) && IsConnected())
                {
                    if (AutoRecallSettings.instance.kb_jhd.value)
                    {
                        ((AutoController)(object)AutoController.instance).HandleMenuCommand(104);
                    }
                }
                string text = a.dis.ReadString();
                int itemType = item.template != null ? item.template.type : -1;
                int amount = TrainSessionTracker.ReadPickupAmount(a.dis, itemType);
                if (!text.Equals(string.Empty))
                {
                    if (text.Length != 1)
                    {
                        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(text, 0);
                    }
                    else
                    {
                        mSystem.println("strInf.Length =1:  " + text);
                    }
                }
                else if (item.template != null && item.template.type == 9)
                {
                    string prefix = amount < 0 ? string.Empty : "+";
                    text = prefix + NinjaUtil.getDate2(amount);
                    GameScr.addFlyText(text, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch, 0, -2, 104);
                }
                else if (item.template != null && item.template.type == 10)
                {
                    string prefix = amount < 0 ? string.Empty : "+";
                    text = prefix + NinjaUtil.getDate2(amount);
                    GameScr.addFlyText(text, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch, 0, -2, 106);
                }
                else if (item.template != null && item.template.type == 34)
                {
                    string prefix = amount < 0 ? string.Empty : "+";
                    text = prefix + NinjaUtil.getDate2(amount);
                    GameScr.addFlyText(text, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch, 0, -2, 105);
                }
                else if (item.template != null)
                {
                    string suffix = amount < 1 ? string.Empty : amount.ToString() + " ";
                    if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(mResources.you_receive + " " + suffix + item.template.name, 0);
                }
                SoundMn.GetInstance().backToRegister();
                if (amount > 0)
                {
                    if (Char.GetChar().petFollow != null && Char.GetChar().petFollow.imageId == 4683)
                    {
                        ServerEffect.addServerEffect(55, Char.GetChar().petFollow.x, Char.GetChar().petFollow.y, 1);
                        ServerEffect.addServerEffect(55, Char.GetChar().cx, Char.GetChar().cy, 1);
                    }
                }
                if (item.template != null)
                {
                    int loggedAmt = amount < 1 ? 1 : amount;
                    TrainSessionTracker.Shared.OnPickup(item.template.id, item.template.type, loggedAmt);
                    if (ServerScr.instance != null) ((ServerScr)(object)ServerScr.instance).addPickupEntry(item.template.id, loggedAmt);
                }
            }
            break;
        }
        case -19:
        {
            GameCanvas.debug("SA62", 2);
            short id = a.dis.ReadShort();
            int charId = a.dis.ReadInt();
            GameScr.GetCharById(charId);
            ItemMap found = null;
            for (int i = 0; i < GameScr.ll_hqa.Size(); i++)
            {
                ItemMap item = (ItemMap)GameScr.ll_hqa.Get(i);
                if (item.itemMapID == id)
                {
                    found = item;
                    break;
                }
            }
            if (found != null)
            {
                GameScr.ll_hqa.addElement(found);
                Char chr = Char.GetChar();
                if (chr.itemFocus != null && chr.itemFocus.Equals(found))
                {
                    chr.itemFocus = null;
                }
            }
            break;
        }
        case -18:
        {
            GameCanvas.debug("SA63", 2);
            sbyte b = a.dis.ReadByte();
            short s1 = a.dis.ReadShort();
            short s2 = a.dis.ReadShort();
            short s3 = a.dis.ReadShort();
            Item[] bag = Char.GetChar().arrItemBag;
            if (bag == null || b < 0 || b >= bag.Length || bag[b] == null || bag[b].template == null)
            {
                break;
            }
            Item bagItem = bag[b];
            ItemMap item = new ItemMap(s1, bagItem.template.id, Char.GetChar().cx, Char.GetChar().cy, s2, s3);
            if (item.template != null && CheckServer(item.template.id))
            {
                GameScr.ll_hqa.Add(item);
            }
            bag[b] = null;
            break;
        }
        case -14:
        {
            int dropperId = a.dis.ReadInt();
            Char chr = GameScr.GetCharById(dropperId);
            if (chr == null)
            {
                return;
            }
            short s1 = a.dis.ReadShort();
            short s2 = a.dis.ReadShort();
            short s3 = a.dis.ReadShort();
            short s4 = a.dis.ReadShort();
            ItemMap item = new ItemMap(s1, s2, chr.cx, chr.cy, s3, s4);
            item.playerId = dropperId;
            if (CheckServer(item.template.id))
            {
                GameScr.ll_hqa.Add(item);
            }
            break;
        }
        case -4:
        {
            GameCanvas.debug("SA76", 2);
            Char target = GameScr.GetCharById(a.dis.ReadInt());
            if (target == null)
            {
                return;
            }
            GameCanvas.debug("SA76v1", 2);
            bool inRange = (TileMap.getTileTypeAtPixel(target.cx, target.cy) & 2) != 0;
            sbyte sidx = a.dis.ReadByte();
            GameCanvas.debug("SA76v2", 2);
            if (GameScr.sks != null && sidx >= 0 && sidx < GameScr.sks.Length)
            {
                target.SetAutoSkill(GameScr.sks[sidx], inRange ? 0 : 1);
            }
            sbyte cnt = a.dis.ReadByte();
            if (cnt < 0) cnt = 0;
            target.attMobs = new Mob[cnt];
            try
            {
                for (int i = 0; i < cnt; i++)
                {
                    Mob mob = (Mob)GameScr.ll_hqd.Get(a.dis.ReadByte());
                    target.attMobs[i] = mob;
                    if (i == 0 && mob != null)
                    {
                        target.cDir = mob.x < target.cx ? -1 : 1;
                    }
                }
            }
            catch (Exception)
            {
            }
            GameCanvas.debug("SA76v3", 2);
            target.charFocus = null;
            target.mobFocus = cnt > 0 ? target.attMobs[0] : null;
            Char[] tmpChars = new Char[10];
            int j = 0;
            try
            {
                while (j < tmpChars.Length)
                {
                    int cid = a.dis.ReadInt();
                    Char c2 = cid == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(cid);
                    tmpChars[j] = c2;
                    if (j == 0 && c2 != null)
                    {
                        target.cDir = c2.cx < target.cx ? -1 : 1;
                    }
                    j++;
                }
            }
            catch (Exception ex)
            {
                mSystem.println("Loi PLAYER_ATTACK_N_P " + ex);
            }
            GameCanvas.debug("SA76v4", 2);
            if (j >= 1)
            {
                target.attChars = new Char[j];
                for (int k = 0; k < j; k++)
                {
                    target.attChars[k] = tmpChars[k];
                }
            GameCanvas.debug("SA76v5", 2);
                target.charFocus = target.attChars[0];
                target.mobFocus = null;
            }
            break;
        }
        case 0:
        {
            readGetImgByName(a);
            break;
        }
        case 1:
        {
            bool flag = a.dis.ReadBool();
            mSystem.println("isRes= " + flag);
            if (!flag)
            {
                GameCanvas.ShowInfo(a.dis.ReadString());
            }
            else
            {
                GameCanvas.loginScr.isLogin2 = false;
                StorageUtil.WriteText("userAo" + ServerListScreen.ipSelect.ToString(), string.Empty);
                GameCanvas.CloseMenu();
                GameCanvas.loginScr.actRegisterLeft();
            }
            break;
        }
        case 2:
        {
            Char.isLoadingMap = false;
            LoginScr.isLoggingIn = false;
            if (!GameScr.dataUnloaded)
            {
                GameScr.getNpcTask().updateChatVip();
            }
            GameCanvas.CloseMenu();
            CreateCharScr.isCreateChar = true;
            CreateCharScr.Instance().UpdateAlt();
            break;
        }
        case 6:
        {
            GameCanvas.debug("SA70", 2);
            TrainSessionTracker.ApplyGoldSync(Char.GetChar(), a.dis.ReadLong());
            Char.GetChar().luong = a.dis.ReadInt();
            Char.GetChar().luongKhoa = a.dis.ReadInt();
            Char.GetChar().luongStr = Res.formatNumber(Char.GetChar().xu);
            Char.GetChar().luongKhoaStr = mSystem.numberTostring(Char.GetChar().luong);
            Char.GetChar().cName = mSystem.numberTostring(Char.GetChar().luongKhoa);
            GameCanvas.CloseMenu();
            UnityEngine.Debug.Log("case 6");
            break;
        }
        case 7:
        {
            sbyte b = a.dis.ReadByte();
            short sh = a.dis.ReadShort();
            string str = a.dis.ReadString();
            if (AutoTrainShopHelper.Shared.TryHandleSaleConfirm(b, sh, str)) break;
            ((Panel)(object)GameCanvas.panel).AddChatLine(b, str, sh);
            break;
        }
        case 11:
        {
            GameCanvas.debug("SA9", 2);
            short id = a.dis.ReadShort();
            sbyte kind = a.dis.ReadByte();
            if (Mob.arrMobTemplate == null || id < 0 || id >= Mob.arrMobTemplate.Length || Mob.arrMobTemplate[id] == null || Mob.arrMobTemplate[id].data == null)
            {
                break;
            }
            if (kind == 0)
            {
                Mob.arrMobTemplate[id].data.LoadData(NinjaUtil.SerializeMessage(a));
            }
            else
            {
                Mob.arrMobTemplate[id].data.Load(NinjaUtil.SerializeMessage(a), kind);
            }
            for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
            {
                Mob mob = (Mob)GameScr.ll_hqd.Get(i);
                if (mob != null && mob.templateId == id)
                {
                    mob.w = Mob.arrMobTemplate[id].data.width;
                    mob.h = Mob.arrMobTemplate[id].data.height;
                }
            }
            sbyte[] bytes = NinjaUtil.SerializeMessage(a);
            Image img = Image.FromSBytes(bytes, 0, bytes.Length);
            Mob.arrMobTemplate[id].data.image = img;
            sbyte v = a.dis.ReadByte();
            Mob.arrMobTemplate[id].data.typeId = v;
            if (v == 1 || v == 2)
            {
                HandleSub(a, id);
            }
            break;
        }
        case 12:
        {
            read_cmdExtraBig(a);
            break;
        }
        case 20:
        {
            HandleChar(a);
            break;
        }
        case 24:
        {
            phuban_Info(a);
            break;
        }
        case 27:
        {
            MyVector vec = new MyVector();
            a.dis.ReadString();
            sbyte count = a.dis.ReadByte();
            for (int i = 0; i < count; i++)
            {
                string caption = a.dis.ReadString();
                short val = a.dis.ReadShort();
                vec.Add(new Command(caption, GameCanvas.instance, 88819, (object)val));
            }
            GameCanvas.menu.startWithoutCloseButton(vec, 3);
            break;
        }
        case 29:
        {
            GameCanvas.debug("SA58", 2);
            GameScr.getNpcTask().HandleMessage(a);
            break;
        }
        case 32:
        {
            if (((AutoController)(object)AutoController.instance).coroutine_jpa == null)
            {
                GameCanvas.debug("SA68", 2);
                short id = a.dis.ReadShort();
                Npc found = null;
                for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
                {
                    Npc npc = (Npc)GameScr.ll_hqe.Get(i);
                    if (npc.template.npcTemplateId == id && npc.Equals(Char.GetChar().npcFocus))
                    {
                        found = npc;
                        break;
                    }
                }
                if (found != null)
                {
                    string text = a.dis.ReadString();
                    sbyte cnt = a.dis.ReadByte();
                    string[] arr = new string[cnt];
                    for (int i = 0; i < cnt; i++)
                    {
                        arr[i] = a.dis.ReadString();
                    }
                    GameScr.getNpcTask().ShowList(arr, found);
                    ChatPopup.CreateSimple(text, 100000, found);
                    return;
                }
                Npc newNpc = new Npc(id, 0, -100, 100, id, GameScr.ds_hvx.intGrid_ikg[Char.GetChar().planet][2]);
                mSystem.println(Char.GetChar().npcFocus == null ? "null" : "!null");
                string text2 = a.dis.ReadString();
                sbyte cnt2 = a.dis.ReadByte();
                string[] arr2 = new string[cnt2];
                for (int i = 0; i < cnt2; i++)
                {
                    arr2[i] = a.dis.ReadString();
                }
                try
                {
                    newNpc.avatar = a.dis.ReadShort();
                }
                catch (Exception)
                {
                }
                mSystem.println(Char.GetChar().npcFocus == null ? "null" : "!null");
                GameScr.getNpcTask().ShowList(arr2, newNpc);
                ChatPopup.CreateSimple(text2, 100000, newNpc);
            }
            break;
        }
        case 33:
        {
            GameCanvas.debug("SA51", 2);
            TopNotifyBanner.Stop();
            GameCanvas.updateBG();
            GameCanvas.clearKeyPressed();
            MyVector vec = new MyVector();
            try
            {
                while (true)
                {
                    string caption = a.dis.ReadString();
                    vec.Add(new Command(caption, GameCanvas.instance, 88822, (object)null));
                }
            }
            catch (Exception ex)
            {
                mSystem.println("Loi OPEN_UI_MENU " + ex);
            }
            if (Char.GetChar().npcFocus == null)
            {
                return;
            }
            for (int i = 0; i < Char.GetChar().npcFocus.template.lines_lvq.Length; i++)
            {
                string[] array = Char.GetChar().npcFocus.template.lines_lvq[i];
                vec.Add(new Command(array[0], GameCanvas.instance, 88820, array));
            }
            GameCanvas.menu.RefreshMenu(vec, 3);
            break;
        }
        case 38:
        {
            GameCanvas.debug("SA67", 2);
            TopNotifyBanner.Stop();
            int id = a.dis.ReadShort();
            mSystem.println("OPEN_UI_SAY ID= " + id);
            string text = Res.changeString(a.dis.ReadString());
            bool done = false;
            for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
            {
                Npc npc = (Npc)GameScr.ll_hqe.Get(i);
                mSystem.println("npc id= " + npc.template.npcTemplateId);
                if (npc.template.npcTemplateId == id)
                {
                    ChatPopup.addBigMessage(text, 100000, npc);
                    done = true;
                    break;
                }
            }
            if (!done)
            {
                Npc npc = new Npc(id, 0, 0, 0, id, GameScr.ds_hvx.intGrid_ikg[Char.GetChar().planet][2]);
                if (npc.template.npcTemplateId == 5)
                {
                    npc.cID = 5;
                }
                try
                {
                    npc.avatar = a.dis.ReadShort();
                }
                catch (Exception)
                {
                }
                ChatPopup.addBigMessage(text, 100000, npc);
            }
            break;
        }
        case 39:
        {
            GameCanvas.debug("SA49", 2);
            GameScr.getNpcTask().clickStateB = 2;
            if (GameScr.getNpcTask().clickStateA > 1)
            {
                if (GameScr.getNpcTask().clickStateB > 1)
                {
                    TopNotifyBanner.Start();
                }
            }
            break;
        }
        case 40:
        {
            GameCanvas.debug("SA52", 2);
            GameCanvas.taskTick = 150;
            short v1 = a.dis.ReadShort();
            sbyte v2 = a.dis.ReadByte();
            string s1 = Res.changeString(a.dis.ReadString());
            string s2 = Res.changeString(a.dis.ReadString());
            sbyte cnt = a.dis.ReadByte();
            string[] arrA = new string[cnt];
            string[] arrB = new string[cnt];
            GameScr.intArray_htw = new int[cnt];
            GameScr.intArray_htx = new int[cnt];
            short[] arrS = new short[cnt];
            for (int i = 0; i < cnt; i++)
            {
                string item = Res.changeString(a.dis.ReadString());
                GameScr.intArray_htw[i] = a.dis.ReadByte();
                GameScr.intArray_htx[i] = a.dis.ReadShort();
                string item2 = Res.changeString(a.dis.ReadString());
                arrS[i] = -1;
                arrA[i] = item;
                if (!item2.Equals(string.Empty))
                {
                    arrB[i] = item2;
                }
            }
            // Round 19 (Scope B): restored from the originals — clean Mono
            // Controller::messageNotMap IL_75e0-7685 (.try/catch Exception around
            // the extra + counts reads) and IL2CPP binary try state 0x21 at
            // 0x1029402d, filter 0x10294177-0x1029419a, handler 0x102941b0-0x1029422b
            // falling through to the taskMaint assignment at 0x1029422e.
            // The original initialises extra to -1 before the try (binary
            // 0x10293e99: mov [ebp-0xe8], -1; clean IL_751e) and swallows a
            // short/missing tail, assigning taskMaint with the defaults.
            // src-2022 had no try here: a tail overrun propagated to createMap's
            // catch and taskMaint was never assigned (F-A2's trigger).
            short extra = -1;
            try
            {
                extra = a.dis.ReadShort();
                mSystem.println(" TASK_GET count:" + extra);
                for (int i = 0; i < cnt; i++)
                {
                    arrS[i] = a.dis.ReadShort();
                    mSystem.println(i + " i TASK_GET   counts[i]:" + arrS[i]);
                }
            }
            catch (Exception e)
            {
                mSystem.println("Loi TASK_GET " + e);
            }
            Char.GetChar().taskMaint = new InfoTemplate(v1, v2, s1, s2, arrA, arrS, extra, arrB);
            if (Char.GetChar().npcFocus != null)
            {
                Npc.InitStatics();
            }
            Char.taskAction(true);
            break;
        }
        case 41:
        {
            GameCanvas.debug("SA53", 2);
            GameCanvas.taskTick = 100;
            mSystem.println("TASK NEXT");
            Char.GetChar().taskMaint.type++;
            Char.GetChar().taskMaint.iconId = 0;
            Npc.InitStatics();
            Char.taskAction(true);
            break;
        }
        case 43:
        {
            GameCanvas.taskTick = 50;
            GameCanvas.debug("SA55", 2);
            Char.GetChar().taskMaint.iconId = a.dis.ReadShort();
            if (Char.GetChar().npcFocus != null)
            {
                Npc.InitStatics();
            }
            try
            {
                Char.GetChar().handTargetX = a.dis.ReadShort();
                Char.GetChar().handTargetY = a.dis.ReadShort();
            }
            catch (Exception)
            {
                break;
            }
            break;
        }
        case 46:
        {
            GameCanvas.debug("SA5", 2);
            mSystem.println("Controler RESET_POINT  " + Char.ischangingMap);
            Char.isLockKey = false;
            Char.GetChar().moveToReturnPoint(a.dis.ReadShort(), a.dis.ReadShort());
            break;
        }
        case 47:
        {
            GameCanvas.debug("SA4", 2);
            GameScr.getNpcTask().updateClickToArrow();
            break;
        }
        case 50:
        {
            sbyte count = a.dis.ReadByte();
            Panel.vGameInfo.removeAllElements();
            for (int i = 0; i < count; i++)
            {
                GameInfo info = new GameInfo();
                info.id = a.dis.ReadShort();
                info.main = a.dis.ReadString();
                info.content = a.dis.ReadString();
                Panel.vGameInfo.Add(info);
                info.hasRead = StorageUtil.ReadInt(info.id.ToString()) != -1;
            }
            break;
        }
        case 54:
        {
            Char chr = GameScr.GetCharById(a.dis.ReadInt());
            if (chr == null)
            {
                return;
            }
            TrainAntiKsHelper.NoteRivalAttack(chr);
            bool inRange = (TileMap.getTileTypeAtPixel(chr.cx, chr.cy) & 2) != 0;
            sbyte sidx = a.dis.ReadByte();
            chr.SetAutoSkill(GameScr.sks[sidx], inRange ? 0 : 1);
            Mob[] tmp = new Mob[10];
            int i = 0;
            while (i < tmp.Length)
            {
                Mob mob = (Mob)GameScr.ll_hqd.Get(a.dis.ReadByte());
                tmp[i] = mob;
                if (i == 0)
                {
                    chr.cDir = chr.cx <= mob.x ? 1 : -1;
                }
                i++;
            }
            if (i >= 1)
            {
                chr.attMobs = new Mob[i];
                for (int k = 0; k < i; k++)
                {
                    chr.attMobs[k] = tmp[k];
                }
                chr.charFocus = null;
                chr.mobFocus = chr.attMobs[0];
            }
            break;
        }
        case 56:
        {
            GameCanvas.debug("SXX6", 2);
            int id = a.dis.ReadInt();
            Char target;
            if (id == Char.GetChar().cID)
            {
                target = Char.GetChar();
                a.flag = true;
                target.cHP = a.dis.ReadLong();
                long dmg = a.dis.ReadLong();
                mSystem.println("dame hit = " + dmg);
                if (dmg != 0)
                {
                    target.updateCharAutoJump();
                }
                bool flag = false;
                try
                {
                    flag = a.dis.ReadBool();
                    sbyte eff = a.dis.ReadByte();
                    if (eff != -1)
                    {
                        mSystem.println("hit eff= " + eff);
                        EffecMn.addEff(new Effect(eff, target.cx, target.cy, 3, 1, -1));
                    }
                }
                catch (Exception)
                {
                }
                if (Char.GetChar().cTypePk != 4)
                {
                    if (dmg == 0)
                    {
                        GameScr.addFlyText(mResources.miss, target.cx, target.cy - target.ch, 0, -3, mFont.MISS_ME);
                    }
                    else
                    {
                        int kind = flag ? 101 : 100;
                        GameScr.addFlyText("-" + NinjaUtil.getDate2(dmg), target.cx, target.cy - target.ch, 0, -3, kind);
                    }
                }
            }
            else
            {
                target = GameScr.GetCharById(id);
                if (target == null)
                {
                    return;
                }
                target.cHP = a.dis.ReadLong();
                long dmg = a.dis.ReadLong();
                if (dmg != 0)
                {
                    target.updateCharAutoJump();
                }
                bool flag = false;
                try
                {
                    flag = a.dis.ReadBool();
                    sbyte eff = a.dis.ReadByte();
                    if (eff != -1)
                    {
                        mSystem.println("hit eff= " + eff);
                        EffecMn.addEff(new Effect(eff, target.cx, target.cy, 3, 1, -1));
                    }
                }
                catch (Exception)
                {
                }
                if (target.cTypePk != 4)
                {
                    if (dmg == 0)
                    {
                        GameScr.addFlyText(mResources.miss, target.cx, target.cy - target.ch, 0, -3, mFont.MISS);
                    }
                    else
                    {
                        int kind = flag ? 101 : 100;
                        GameScr.addFlyText("-" + NinjaUtil.getDate2(dmg), target.cx, target.cy - target.ch, 0, -3, kind);
                    }
                }
            }
            break;
        }
        case 57:
        {
            GameCanvas.debug("SZ6", 2);
            MyVector vec = new MyVector();
            string caption = a.dis.ReadString();
            vec.Add(new Command(caption, GameCanvas.instance, 88817, (object)null));
            GameCanvas.menu.RefreshMenu(vec, 3);
            break;
        }
        case 58:
        {
            GameCanvas.debug("SZ7", 2);
            int id = a.dis.ReadInt();
            Char chr = id == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(id);
            short s1 = a.dis.ReadShort();
            short s2 = a.dis.ReadShort();
            if (chr != null)
            {
                chr.shortArray_fnv = new short[3];
                chr.shortArray_fnv[0] = 0;
                chr.shortArray_fnv[1] = s1;
                chr.shortArray_fnv[2] = s2;
            }
            try
            {
                int id2 = a.dis.ReadInt();
                Char chr2 = id2 == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(id2);
                if (chr2 != null)
                {
                    chr2.cx = s1;
                    chr2.cy = s2;
                }
            }
            catch (Exception ex)
            {
                mSystem.println("Loi MOVE_FAST " + ex);
            }
            break;
        }
        case 62:
        {
            GameCanvas.debug("SZ3", 2);
            Char target = null;
            try
            {
                target = GameScr.GetCharById(a.dis.ReadInt());
            }
            catch (Exception ex)
            {
                mSystem.println("Loi CLEAR_CUU_SAT " + ex);
            }
            if (target != null)
            {
                target.markCharId2 = Char.GetChar().cID;
                Char.GetChar().npcFocus = null;
                Char.GetChar().mobFocus = null;
                Char.GetChar().itemFocus = null;
                Char.GetChar().charFocus = target;
                Char.isManualFocus = true;
                if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(target.currStrLevel + mResources.CUU_SAT, 0);
            }
            break;
        }
        case 63:
        {
            GameCanvas.debug("SZ4", 2);
            Char.GetChar().markCharId2 = a.dis.ReadInt();
            Char.GetChar().npcFocus = null;
            Char.GetChar().mobFocus = null;
            Char.GetChar().itemFocus = null;
            Char.GetChar().charFocus = GameScr.GetCharById(Char.GetChar().markCharId2);
            Char.isManualFocus = true;
            break;
        }
        case 64:
        {
            GameCanvas.debug("SZ5", 2);
            Char target = Char.GetChar();
            try
            {
                target = GameScr.GetCharById(a.dis.ReadInt());
            }
            catch (Exception)
            {
            }
            if (target != null)
            {
                target.markCharId2 = -9999;
            }
            break;
        }
        case 65:
        {
            sbyte type = a.dis.readSByte();
            string str = a.dis.ReadString();
            short val = a.dis.ReadShort();
            if (!ItemTime.IsBuffActive(type))
            {
                ItemTime buff = new ItemTime();
                buff.initTimeText(type, str, val);
                GameScr.entities.Add(buff);
            }
            else if (val == 0)
            {
                GameScr.entities.addElement(ItemTime.FindBuff(type));
            }
            else
            {
                ItemTime exist = ItemTime.FindBuff(type);
                if (exist != null) exist.initTimeText(type, str, val);
            }
            break;
        }
        case 66:
        {
            useSkill(a);
            break;
        }
        case 68:
        {
            mSystem.println("ADD ITEM TO MAP --------------------------------------");
            GameCanvas.debug("SA6333", 2);
            short s1 = a.dis.ReadShort();
            short s2 = a.dis.ReadShort();
            short s3 = a.dis.ReadShort();
            short s4 = a.dis.ReadShort();
            int iv = a.dis.ReadInt();
            short extra = 0;
            if (iv == -2)
            {
                extra = a.dis.ReadShort();
            }
            ItemMap item = new ItemMap(iv, s1, s2, s3, s4, extra);
            if (CheckServer(item.template.id))
            {
                for (int i = 0; i < GameScr.ll_hqa.Size(); i++)
                {
                    ItemMap cand = (ItemMap)GameScr.ll_hqa.Get(i);
                    if (cand.itemMapID == item.itemMapID)
                    {
                        GameScr.ll_hqa.RemoveAt(i);
                        break;
                    }
                }
                GameScr.ll_hqa.Add(item);
            }
            break;
        }
        case 69:
        {
            SoundMn.IsDelAcc = a.dis.ReadByte() != 0;
            break;
        }
        case 81:
        {
            GameCanvas.debug("SXX4", 2);
            sbyte b = a.dis.ReadByte();
            object obj = GameScr.ll_hqd.Get(b);
            bool v = a.dis.ReadBool();
            Mob mob = (Mob)obj;
            mob.isDisable = v;
            break;
        }
        case 82:
        {
            GameCanvas.debug("SXX5", 2);
            sbyte b = a.dis.ReadByte();
            object obj = GameScr.ll_hqd.Get(b);
            bool v = a.dis.ReadBool();
            Mob mob = (Mob)obj;
            mob.isDontMove = v;
            break;
        }
        case 83:
        {
            GameCanvas.debug("SXX8", 2);
            int id = a.dis.ReadInt();
            Char target = id == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(id);
            if (target == null)
            {
                return;
            }
            Mob mob = (Mob)GameScr.ll_hqd.Get(a.dis.ReadByte());
            if (target.mobMe != null)
            {
                target.mobMe.paintShadow(mob);
            }
            break;
        }
        case 84:
        {
            int id = a.dis.ReadInt();
            Char target = id == Char.GetChar().cID ? Char.GetChar() : GameScr.GetCharById(id);
            a.flag = true;
            if (target != null)
            {
                target.monkeyEndTime = TimeUtils.GetCurrentTimeMillis() + 3100;
                target.cHP = target.cMaxHP;
                target.cMP = target.cMaxMP;
                target.cx = a.dis.ReadShort();
                target.cy = a.dis.ReadShort();
                target.updateSkillFall();
            }
            break;
        }
        case 85:
        {
            GameCanvas.debug("SXX5", 2);
            sbyte b = a.dis.ReadByte();
            object obj = GameScr.ll_hqd.Get(b);
            bool v = a.dis.ReadBool();
            Mob mob = (Mob)obj;
            mob.isFire = v;
            break;
        }
        case 86:
        {
            GameCanvas.debug("SXX5", 2);
            Mob mob = (Mob)GameScr.ll_hqd.Get(a.dis.ReadByte());
            bool v = a.dis.ReadBool();
            mob.isIce = v;
            if (!v)
            {
                ServerEffect.addServerEffect(77, mob.x, mob.y - 9, 1);
            }
            break;
        }
        case 87:
        {
            GameCanvas.debug("SXX5", 2);
            sbyte b = a.dis.ReadByte();
            object obj = GameScr.ll_hqd.Get(b);
            bool v = a.dis.ReadBool();
            Mob mob = (Mob)obj;
            mob.isWind = v;
            break;
        }
        case 88:
        {
            string str = a.dis.ReadString();
            short val = a.dis.ReadShort();
            Command cmd = new Command(mResources.ACCEPT, GameCanvas.instance, 88818, (object)val);
            GameCanvas.inputDlg.show(str, cmd, TField.TYPE_ANY);
            break;
        }
        case 90:
        {
            GameCanvas.debug("SA577", 2);
            messageNotMap(a);
            break;
        }
        case 92:
        {
            if (GameCanvas.currentScreen == (object)GameScr.instance)
            {
                GameCanvas.CloseMenu();
            }
            string name = a.dis.ReadString();
            string text = Res.changeString(a.dis.ReadString());
            Char nc = null;
            sbyte flagByte = 0;
            if (!name.Equals(string.Empty))
            {
                nc = new Char();
                nc.cID = a.dis.ReadInt();
                nc.headPartId = a.dis.ReadShort();
                nc.indexSpareSs = a.dis.ReadShort();
                nc.legPartId = a.dis.ReadShort();
                nc.modPartId = a.dis.ReadShort();
                nc.bodyPartId = a.dis.ReadShort();
                flagByte = a.dis.ReadByte();
                nc.currStrLevel = name;
            }
            string msg = text;
            TopNotifyBanner.Stop();
            if (!name.Equals(string.Empty))
            {
                GameScr.ds_hvy.addInfoWithChar(msg, nc, flagByte == 0);
                Panel gs = (Panel)(object)GameCanvas.panel;
                if (gs.isShow)
                {
                    if (gs.type == 8)
                    {
                        gs.doFireShop();
                    }
                }
            }
            else
            {
                AutoItemUseIterator.OnServerInfo(msg); AutoSkhModule.instance.OnServerInfo(msg); AutoTrainShopHelper.Shared.OnServerInfo(msg); AutoPickupHelper.Shared.OnServerInfo(msg); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            }
            break;
        }
        default:
        {
            if (a.command < -112 || a.command > 94) goto L_10296DF4;
            break;
        }
    }
    CHAIN_HEAD:
        // VA 0x1027E763. Head ladder of the second-stage chain (binary-verified).
        if (a.command <= 19) goto L_10298131;
        if (a.command <= 45) goto L_10297D36;
        if (a.command == 66)
        {
            mSystem.println("ME DIE XP DOWN NOT IMPLEMENT YET!!!!!!!!!!!!!!!!!!!!!!!!!!");
            goto L_102980D1;
        }
        goto L_10297450;
    L_10296DF4:
        // Main-switch out-of-range block. Reached with a.command in %cl.
        if (a.command != 112) goto CHAIN_HEAD;
        sbyte vSpecType = (sbyte)a.dis.ReadByte();
        mSystem.println("spec type= " + vSpecType.ToString());
        if (vSpecType == 0) goto L_102973C4;
        if (vSpecType != 1) goto CHAIN_HEAD;
        sbyte vCount = (sbyte)a.dis.ReadByte();
        Char.GetChar().stringArrayArray_fmx = new string[vCount][];
        Char.GetChar().shortArrayArray_fmy = new short[vCount][];
        GameCanvas.panel.stringArrayArray_mhx = new string[vCount][];
        for (int vI_112 = 0; vI_112 < vCount; vI_112++)
        {
            GameCanvas.panel.stringArrayArray_mhx[vI_112] = new string[2];
            string vStr = a.dis.ReadString();
            string[] vParts = Res.SplitString(vStr, "\n", 0);
            if (vParts.Length == 2)
            {
                GameCanvas.panel.stringArrayArray_mhx[vI_112] = vParts;
            }
            if (vParts.Length == 1)
            {
                GameCanvas.panel.stringArrayArray_mhx[vI_112][0] = vParts[0];
                GameCanvas.panel.stringArrayArray_mhx[vI_112][1] = string.Empty;
            }
            sbyte vSubCount = (sbyte)a.dis.ReadByte();
            Char.GetChar().stringArrayArray_fmx[vI_112] = new string[vSubCount];
            Char.GetChar().shortArrayArray_fmy[vI_112] = new short[vSubCount];
            for (int vJ = 0; vJ < vSubCount; vJ++)
            {
                Char.GetChar().shortArrayArray_fmy[vI_112][vJ] = a.dis.ReadShort();
                Char.GetChar().stringArrayArray_fmx[vI_112][vJ] = a.dis.ReadString();
            }
        }
        goto L_10297323;
    L_10297323:
        // Tail of command 112, specType == 1 branch (after the fill loop).
        if (GameCanvas.panel.stringArrayArrayArray_lzw != null)
        {
            GameCanvas.panel.stringArrayArrayArray_lzw[25] = GameCanvas.panel.stringArrayArray_mhx;
            GameCanvas.panel.putMoney();
            GameCanvas.panel.show();
        }
        goto CHAIN_HEAD;
    L_102973C4:
        // Command 112, specType == 0 branch.
        Panel.spearcialImage = a.dis.ReadShort();
        Panel.specialInfo = a.dis.ReadString();
        if (Char.GetChar() != null) Char.GetChar().checkDelayFallIfTooHigh();
        goto CHAIN_HEAD;
    L_10297450:
        Mob vMob_74 = null;
        // Else-region ladder: commands > 45, != 66.
        if (a.command == 74)
        {
            GameCanvas.debug("SA85", 2);
            // SEH try body: the cast result is kept in %esi for L_102975B8.
            // SEH catch (filter at 0x1029751A, handler body at 0x10297553) only does:
            //   OMIT print: String.Concat("Loi tai NPC CHANGE ", a.command.ToString())
            // and then also falls into L_102975B8.
            try
            {
                vMob_74 = (Mob)GameScr.ll_hqd.Get((byte)a.dis.ReadByte());
            }
            catch (Exception ex)
            {
                mSystem.println("Loi tai NPC CHANGE " + a.command);
            }
            goto L_102975B8;
        }
        if (a.command == 95) goto L_10297ADF;
        if (a.command == 96) goto L_10297929;
        if (a.command == 97) goto L_10297800;
        goto L_102980D1;
    L_102975B8:
        // Continuation of command 74; vMob_74 is the Mob cast in L_10297450 (%esi).
        if (vMob_74 != null && vMob_74.status != 0)
        {
            vMob_74.status = 0;
            ServerEffect.addServerEffect(60, vMob_74.x, vMob_74.y, 1);
            if (!IsConnected())
            {
                short vX = (short)a.dis.ReadShort();
                short vY = (short)a.dis.ReadShort();
                short vS1_74 = a.dis.ReadShort();
                short vS2_74 = a.dis.ReadShort();
                ItemMap vItem = new ItemMap(vX, vY, vMob_74.x, vMob_74.y, vS1_74, vS2_74);
                GameScr.ll_hqa.Add(vItem);
                if (MathUtils.abs(vItem.y - Char.GetChar().cy) < 24)
                {
                    if (MathUtils.abs(vItem.x - Char.GetChar().cx) < 24)
                    {
                        Char.GetChar().charFocus = null;
                    }
                }
            }
        }
        goto L_102980D1;
    L_10297800:
        TaskOrder vRec_97;
        // Command 97 ('a') block; entry code at 0x10297821 (ladder chunk starts 0x10297800).
        sbyte vKey_97 = (sbyte)a.dis.ReadByte();
        int vIdx_97 = 0;
        while (true)
        {
            if (vIdx_97 >= Char.GetChar().taskOrders.Size()) goto L_102980D1;
            vRec_97 = (TaskOrder)Char.GetChar().taskOrders.Get(vIdx_97);
            if (vRec_97.taskId == vKey_97) break;
            vIdx_97 = vIdx_97 + 1;
        }
        vRec_97.count = a.dis.ReadShort();
        goto L_102980D1;
    L_10297929:
        // Command 96 ('`') block.
        GameCanvas.debug("SA77a", 22);
        sbyte vB1 = (sbyte)a.dis.ReadByte();
        short vS1_96 = a.dis.ReadShort();
        short vS2_96 = a.dis.ReadShort();
        string vStr1 = a.dis.ReadString();
        string vStr2 = a.dis.ReadString();
        sbyte vB2_96 = (sbyte)a.dis.ReadByte();
        sbyte vB3_96 = (sbyte)a.dis.ReadByte();
        TaskOrder vRec_96 = new TaskOrder(vB1, vS1_96, vS2_96, vStr1, vStr2, vB2_96, vB3_96);
        Char.GetChar().taskOrders.Add(vRec_96);
        goto L_102980D1;
    L_10297ADF:
        // Command 95 ('_') block.
        GameCanvas.debug("SA77", 22);
        int vAmt_95 = a.dis.ReadInt();
        Char.GetChar().xu = Char.GetChar().xu + vAmt_95;
        TrainSessionTracker.Shared.OnGoldDelta(vAmt_95);
        Char.GetChar().luongStr = Res.formatNumber(Char.GetChar().xu);
        string vText_95 = string.Concat(vAmt_95 < 1 ? string.Empty : "+", NinjaUtil.getDate2(vAmt_95));
        GameScr.addFlyText(vText_95, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch - 10, 0, -2, mFont.YELLOW);
        UnityEngine.Debug.Log("case 95");
        goto L_102980D1;
    L_10297D36:
        Mob vMob_45 = null;
        // Region for commands 20..45; only 44 and 45 have bodies, the rest exit.
        if (a.command == 44)
        {
            GameCanvas.debug("SA91", 2);
            int vId_44 = a.dis.ReadInt();
            string vName = a.dis.ReadString();
            mSystem.println("user id= " + vId_44.ToString() + " text= " + vName);
            Char vChar_44;
            if (Char.GetChar().cID == vId_44)
            {
                vChar_44 = Char.GetChar();
            }
            else
            {
                vChar_44 = GameScr.GetCharById(vId_44);
            }
            if (vChar_44 == null) return;
            vChar_44.SetChatInfo(vName);
            goto L_102980D1;
        }
        if (a.command == 45)
        {
            GameCanvas.debug("SA84", 2);
            // The cast result is kept in %esi for L_10298019.
            try
            {
                vMob_45 = (Mob)GameScr.ll_hqd.Get((byte)a.dis.ReadByte());
            }
            catch (Exception ex)
            {
                mSystem.println("Loi tai NPC_MISS  " + ex);
            }
            goto L_10298019;
        }
        goto L_102980D1;
    L_10298019:
        // Continuation of command 45; vMob_45 is the Mob cast in L_10297D36 (%esi).
        if (vMob_45 != null)
        {
            vMob_45.mp = a.dis.ReadLong();
            vMob_45.setInjure();
            GameScr.addFlyText(mResources.miss, vMob_45.x, vMob_45.y - vMob_45.h, 0, -2, mFont.MISS);
        }
        goto L_102980D1;
    L_10298131:
        // Sub-switch #3 entry. Special 0xB7 check first (signed: command <= -73).
        if (a.command <= -73) goto L_1029B34F;
        switch (a.command)
        {
            case -17: goto L_10298150;
            case -16: goto L_102984DB;
            case -15: goto L_102980D1;
            case -14: goto L_102980D1;
            case -13: goto L_102986A1;
            case -12: goto L_1029888F;
            case -11: goto L_10298EF0;
            case -10: goto L_1029923D;
            case -9: goto L_102995F3;
            case -8: goto L_10299B16;
            case -7: goto L_10299C26;
            case -6: goto L_10299ED7;
            case -5: goto L_10299F61;
            case -4: goto L_102980D1;
            case -3: goto L_1029A98A;
            case -2: goto L_1029AD9F;
            case -1: goto L_1029AF2A;
            default: goto L_1029B11A;
        }
    L_10298150:
        // Sub-switch #3 case -17.
        GameCanvas.debug("SA88", 2);
        Char.GetChar().lastActionMillis = TimeUtils.GetCurrentTimeMillis();
        Char.GetChar().meDead = true;
        Char.GetChar().cPk = (sbyte)a.dis.ReadByte();
        short vS1_17 = a.dis.ReadShort();
        short vS2_17 = a.dis.ReadShort();
        Char.GetChar().resetFormAndReturn(vS1_17, vS2_17);
        try
        {
            Char.GetChar().cPower = a.dis.ReadLong();
            Char.GetChar().applyCharLevelPercent();
        }
        catch (Exception ex)
        {
            mSystem.println("Loi tai ME_DIE " + a.command);
        }
        Char.GetChar().countKill = 0;
        if (AutoController.instance != null && AutoController.instance.autoRevive)
        {
            if (Char.GetChar().luong + Char.GetChar().luongKhoa >= 1)
            {
                Service.GetInstance().leaveClan();
                Char.GetChar().meDead = false;
                Char.GetChar().status = 1;
                Char.GetChar().updateSkillFall();
            }
        }
        goto L_102980D1;
    L_102984DB:
        // Sub-switch #3 case -16.
        GameCanvas.debug("SA90", 2);
        if (Char.GetChar().dieReturnX != 0 || Char.GetChar().dieReturnY != 0)
        {
            Char.GetChar().cx = Char.GetChar().dieReturnX;
            Char.GetChar().cy = Char.GetChar().dieReturnY;
            Char.GetChar().dieReturnY = 0;
            Char.GetChar().dieReturnX = 0;
        }
        Char.GetChar().updateSkillFall();
        Char.GetChar().isActionLocked = false;
        Char.GetChar().meDead = false;
        goto L_102980D1;
    L_102986A1:
        // Sub-switch #3 case -13.
        GameCanvas.debug("SA82", 2);
        sbyte vIdx_13 = (sbyte)a.dis.ReadByte();
        if (GameScr.ll_hqd.Size() - 1 < (vIdx_13 & 0xff))
        {
            return;
        }
        Mob vMob_13 = (Mob)GameScr.ll_hqd.Get(vIdx_13 & 0xff);
        vMob_13.sys = (sbyte)a.dis.ReadByte();
        sbyte vB_13 = (sbyte)a.dis.ReadByte();
        vMob_13.levelBoss = vB_13;
        if (vB_13 != 0)
        {
            vMob_13.typeSuperEff = Res.random_Am(0, 3);
        }
        vMob_13.x = vMob_13.xFirst;
        vMob_13.y = vMob_13.yFirst;
        vMob_13.status = 5;
        vMob_13.injureThenDie = false;
        vMob_13.mp = a.dis.ReadLong();
        vMob_13.hpInjure = vMob_13.mp;
        vMob_13.setInjure();
        TrainFarmOptimizer.OnMobRespawned(vMob_13.mobId);
        ServerEffect.addServerEffect(60, vMob_13.x, vMob_13.y, 1);
        goto L_102980D1;
    L_1029888F:
        // Sub-switch #3 case -12.
        mSystem.println("SERVER SEND MOB DIE");
        GameCanvas.debug("SA85", 2);
        Mob vMob_12 = null;
        try
        {
            vMob_12 = (Mob)GameScr.ll_hqd.Get((byte)a.dis.ReadByte());
        }
        catch (Exception ex)
        {
            mSystem.println("LOi tai NPC_DIE cmd " + a.command);
        }
        if (vMob_12 == null || vMob_12.status == 0) goto L_102980D1;
        vMob_12.Respawn();
        try
        {
            long vLong_12 = a.dis.ReadLong();
            bool vBool_12 = a.dis.ReadBool();
            TrainSessionTracker.Shared.OnMobDie(vMob_12.mobId, vLong_12, TimeUtils.GetCurrentTimeMillis());
            string vText_12 = string.Concat("-", NinjaUtil.getDate2(vLong_12));
            GameScr.addFlyText(vText_12, vMob_12.x, vMob_12.y - vMob_12.h, 0, -2, vBool_12 ? 101 : 100);
            if (!IsConnected())
            {
                sbyte vCnt = (sbyte)a.dis.ReadByte();
                for (int vI_12 = 0; vI_12 < vCnt; vI_12++)
                {
                    short vA = a.dis.ReadShort();
                    short vB_12 = a.dis.ReadShort();
                    short vC = a.dis.ReadShort();
                    short vD = a.dis.ReadShort();
                    ItemMap vItem = new ItemMap(vA, vB_12, vMob_12.x, vMob_12.y, vC, vD);
                    vItem.playerId = a.dis.ReadInt();
                    mSystem.println("playerid= " + vItem.playerId.ToString() + " my id= " + Char.GetChar().cID.ToString());
                    GameScr.ll_hqa.Add(vItem);
                    if (MathUtils.abs(vItem.y - Char.GetChar().cy) < 24)
                    {
                        if (MathUtils.abs(vItem.x - Char.GetChar().cx) < 24)
                        {
                            Char.GetChar().charFocus = null;
                        }
                    }
                }
            }
            goto L_102980D1;
        }
        catch (Exception)
        {
        }
    L_10298EF0:
        // Sub-switch #3 case -11.
        GameCanvas.debug("SA86", 2);
        Mob vMob_11 = null;
        try
        {
            vMob_11 = (Mob)GameScr.ll_hqd.Get((byte)a.dis.ReadByte());
        }
        catch (Exception ex)
        {
            mSystem.println("Loi tai NPC_ATTACK_ME " + a.command + " err= " + ex.StackTrace);
        }
        if (vMob_11 == null) goto L_102980D1;
        Char.GetChar().escapeOnHit = false;
        Char.isLockKey = false;
        long vLong1_11 = a.dis.ReadLong();
        long vLong2_11 = 0;
        try
        {
            vLong2_11 = a.dis.ReadLong();
        }
        catch (Exception)
        {
            vLong2_11 = 0;
        }
        a.flag = true;
        Char.GetChar().ApplyDamage(vLong1_11, vLong2_11, false, true);
        if (!vMob_11.isBusyAttackSomeOne)
        {
            vMob_11.dameMp = vLong1_11;
            vMob_11.mpDame = vLong2_11;
            vMob_11.SetTarget(Char.GetChar());
        }
        goto L_102980D1;
    L_1029923D:
        // Sub-switch #3 case -10.
        GameCanvas.debug("SA87", 2);
        Mob vMob_10 = null;
        try
        {
            vMob_10 = (Mob)GameScr.ll_hqd.Get((byte)a.dis.ReadByte());
        }
        catch (Exception)
        {
        }
        GameCanvas.debug("SA87x1", 2);
        if (vMob_10 == null) goto L_102980D1;
        GameCanvas.debug("SA87x2", 2);
        Char vChar_10 = GameScr.GetCharById(a.dis.ReadInt());
        if (vChar_10 == null)
        {
            return;
        }
        GameCanvas.debug("SA87x3", 2);
        long vLong1_10 = a.dis.ReadLong();
        vMob_10.dameMp = vChar_10.cHP - vLong1_10;
        vChar_10.lastMpDamage = vLong1_10;
        GameCanvas.debug("SA87x4", 2);
        try
        {
            long vLong2_10 = a.dis.ReadLong();
            vChar_10.cMP = vLong2_10;
        }
        catch (Exception)
        {
        }
        GameCanvas.debug("SA87x5", 2);
        a.flag = true;
        vChar_10.ApplyDamage(vMob_10.dameMp, 0, false, true);
        if (!vMob_10.isBusyAttackSomeOne)
        {
            vMob_10.SetTarget(vChar_10);
        }
        GameCanvas.debug("SA87x6", 2);
        goto L_102980D1;
    L_102995F3:
        // Sub-switch #3 case -9.
        GameCanvas.debug("SA83", 2);
        Mob vMob_9 = null;
        try
        {
            vMob_9 = (Mob)GameScr.ll_hqd.Get((byte)a.dis.ReadByte());
        }
        catch (Exception)
        {
        }
        GameCanvas.debug("SA83v1", 2);
        if (vMob_9 == null)
        {
            GameCanvas.debug("SA83v3", 2);
            goto L_102980D1;
        }
        // (The null path above, and the vLong_9 < 2 path below, pass through native chunk
        //  0x102999C5, which does GameCanvas.debug("SA83v3", 2) via the shared block 0x10299E54,
        //  before the exit to L_102980D1 / SA92. Restored on both paths above/below.)
        vMob_9.mp = a.dis.ReadLong();
        vMob_9.setInjure();
        long vLong_9 = a.dis.ReadLong();
        if (vLong_9 == 1)
        {
            return;
        }
        TrainSessionTracker.Shared.OnMobHit(vMob_9.mobId, vMob_9.mp, vLong_9, TimeUtils.GetCurrentTimeMillis());
        if (vLong_9 > 1)
        {
            vMob_9.stopMoving();
        }
        bool vBool_9 = false;
        try
        {
            vBool_9 = a.dis.ReadBool();
        }
        catch (Exception)
        {
        }
        sbyte vB_9 = (sbyte)a.dis.ReadByte();
        if (vB_9 != -1)
        {
            Effect vEff = new Effect(vB_9, vMob_9.x, vMob_9.y, 3, 1, -1);
            EffecMn.addEff(vEff);
        }
        GameCanvas.debug("SA83v2", 2);
        string vText_9;
        int vColor;
        if (!vBool_9)
        {
            if (vLong_9 == 0)
            {
                vMob_9.x = vMob_9.xFirst;
                vMob_9.y = vMob_9.yFirst;
                vText_9 = mResources.miss;
                vColor = mFont.MISS;
            }
            else
            {
                if (vLong_9 < 2)
                {
                    GameCanvas.debug("SA83v3", 2);
                    goto L_102980D1;
                }
                vText_9 = string.Concat("-", NinjaUtil.getDate2(vLong_9));
                vColor = 100;
            }
        }
        else
        {
            vText_9 = string.Concat("-", NinjaUtil.getDate2(vLong_9));
            vColor = 101;
        }
        GameScr.addFlyText(vText_9, vMob_9.x, vMob_9.y - vMob_9.h, 0, -2, vColor);
        goto L_102980D1;
    L_10299B16:
        // Sub-switch #3 case -8.
        GameCanvas.debug("SA89", 2);
        Char vChar_8 = GameScr.GetCharById(a.dis.ReadInt());
        if (vChar_8 == null)
        {
            return;
        }
        vChar_8.cPk = (sbyte)a.dis.ReadByte();
        short vS1_8 = a.dis.ReadShort();
        short vS2_8 = a.dis.ReadShort();
        vChar_8.startDie(vS1_8, vS2_8);
        goto L_102980D1;
    L_10299C26:
        // Sub-switch #3 case -7.
        GameCanvas.debug("SA80", 2);
        int vId_7 = a.dis.ReadInt();
        for (int vI_7 = 0; ; vI_7++)
        {
            if (vI_7 >= GameScr.ll_hpz.Size()) goto L_102980D1;
            Char vChar_7 = null;
            try
            {
                vChar_7 = (Char)GameScr.ll_hpz.Get(vI_7);
            }
            catch (Exception)
            {
            }
            if (vChar_7 != null && vChar_7.cID == vId_7)
            {
                GameCanvas.debug("SA8x2y" + vI_7.ToString(), 2);
                short vS1_7 = a.dis.ReadShort();
                short vS2_7 = a.dis.ReadShort();
                vChar_7.moveTo(vS1_7, vS2_7, 0);
                vChar_7.chatShowMillis = mSystem.CurrentTimeMillis();
                GameCanvas.debug("SA80x3", 2);
                goto L_102980D1;
            }
        }
    L_10299ED7:
        // Sub-switch #3 case -6.
        GameCanvas.debug("SA81", 2);
        GameScr.removeCharWithEffect(a.dis.ReadInt());
        goto L_102980D1;
    L_10299F61:
        // Sub-switch #3 case -5. Contains sub-switch #4 at 0x1029A3D3 (inside the sbyte_fvy == 1 branch).
        GameCanvas.debug("SA79", 2);
        int vId1 = a.dis.ReadInt();
        int vId2 = a.dis.ReadInt();
        Char vChar_5;
        if (vId2 == -100)
        {
            vChar_5 = new Mabu();
            vChar_5.cID = vId1;
            vChar_5.clanId = -100;
        }
        else
        {
            vChar_5 = new Char();
            vChar_5.cID = vId1;
            vChar_5.clanId = vId2;
        }
        if (vChar_5.clanId == -2)
        {
            vChar_5.isCopy = true;
        }
        if (!readCharInfo(vChar_5, a)) goto L_1029A58D;
        sbyte vB_5 = (sbyte)a.dis.ReadByte();
        if (vChar_5.cy < 11 && vB_5 != 0)
        {
            if (vB_5 != 2)
            {
                long vTime = TimeUtils.GetCurrentTimeMillis();
                vChar_5.monkeyEndTime = vTime + 3100;
                int vY = vChar_5.cy;
                int vX = vChar_5.cx;
                for (int vK = 0; vK < 100; vK++)
                {
                    vY = vY + 12;
                    if (TileMap.hasTileFlag(vX, vY, 2))
                    {
                        if (vY % 24 != 0)
                        {
                            vY = (vY / 24) * 24;
                        }
                        break;
                    }
                }
                vChar_5.cy = vY - 30;
                vChar_5.status = 4;
                goto L_1029A19D;
            }
        }
        else
        {
            goto L_1029A19D;
        }
    L_1029A19D:
        if (vB_5 == 2)
        {
            vChar_5.checkHideCharName();
        }
    L_1029A1AC:
        Mob vMob_5;
        int vI_5 = 0;
        while (true)
        {
            if (vI_5 >= GameScr.ll_hqd.Size()) goto L_1029A33A;
            vMob_5 = (Mob)GameScr.ll_hqd.Get(vI_5);
            if (vMob_5 != null && vMob_5.isMobMe && vMob_5.mobId == vChar_5.cID) break;
            vI_5 = vI_5 + 1;
        }
        mSystem.println("co 1 con quai");
        vChar_5.mobMe = vMob_5;
        vChar_5.setBossRespawnTimer(vMob_5);
        vMob_5.x = vChar_5.cx;
        vMob_5.y = vChar_5.cy - 40;
    L_1029A33A:
        GameScr.UpdateChar(vChar_5);
        vChar_5.isMonkey = (sbyte)a.dis.ReadByte();
        if (vChar_5.isMonkey == 1)
        {
            long vNow = TimeUtils.GetCurrentTimeMillis();
            int vDur = vChar_5.optFlag0 ? 1000 : 5000;
            int vPercent;
            switch (vChar_5.headPartId)
            {
                case 192: vPercent = 60; break;
                case 195: vPercent = 70; break;
                case 196: vPercent = 80; break;
                case 197: vPercent = 100; break;
                case 199: vPercent = 90; break;
                case 200: vPercent = 110; break;
                default: vPercent = 120; break;
            }
            vChar_5.skillCooldownEnd2 = vNow + vPercent * vDur;
        }
        else
        {
            vChar_5.skillCooldownEnd2 = 0;
        }
        short vShort = a.dis.ReadShort();
        mSystem.println("mount id= " + vShort.ToString() + "+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
        if (vShort == -1)
        {
            vChar_5.canJumpNow = false;
        }
        else
        {
            vChar_5.canJumpNow = true;
            if (vShort < 352)
            {
                if (vShort - 346 < 3)
                {
                    vChar_5.isVipMount = false;
                }
                else if (vShort - 349 <= 2)
                {
                    vChar_5.isVipMount = true;
                }
                else
                {
                    goto L_1029A551;
                }
            }
            else if (vShort == 396)
            {
                vChar_5.hasEventMount = true;
            }
            else if (vShort == 532)
            {
                vChar_5.paintAsMob = true;
            }
            else
            {
                goto L_1029A551;
            }
        }
        goto L_1029A58D;
    L_1029A551:
        if (Char.ID_NEW_MOUNT <= vShort)
        {
            vChar_5.auraEffId = vShort;
        }
    L_1029A58D:
        sbyte vB2_5 = (sbyte)a.dis.ReadByte();
        mSystem.println("addplayer:   " + vB2_5.ToString());
        vChar_5.cFlag = vB2_5;
        sbyte vB3_5 = (sbyte)a.dis.ReadByte();
        vChar_5.isMoving = vB3_5 == 1;
        Char.GetChar().xuInBox = Char.GetChar().xuInBox + 1;
        if (Char.GetChar().xuInBox % 300 == 0)
        {
            if (GameCanvas.LoadImage("/e/sp") == null)
            {
                string vOld = Char.GetChar().currStrLevel;
                Char.ResetAll();
                Char.GetChar().currStrLevel = vOld;
            }
        }
        try
        {
            if (a.dis.readInt() > 0)
            {
                vChar_5.setItemEffId = a.dis.ReadShort();
                vChar_5.hatBehindId = a.dis.readSByte();
                vChar_5.ngangEffId = a.dis.ReadShort();
            }
            if (vChar_5.modPartId < 201 || vChar_5.modPartId > 254)
            {
                for (int vK = 0; vK < 54; vK++)
                {
                    vChar_5.refreshFrameEffect(0, vK + 201);
                }
            }
            else
            {
                Effect vEff = new Effect(vChar_5.modPartId, vChar_5, 2, -1, 10, 1);
                vEff.typeEff = 5;
                vChar_5.AddEffect(vEff);
            }
        }
        catch (Exception ex)
        {
            mSystem.println("cmd: -5 err: " + ex.StackTrace);
        }
        GameScr.getNpcTask().SetPet(vChar_5, vChar_5.cFlag);
        goto L_102980D1;
    L_1029A98A:
        // Sub-switch #3 case -3.
        GameCanvas.debug("SA78", 2);
        sbyte vType = (sbyte)a.dis.ReadByte();
        int vAmt_3 = a.dis.ReadInt();
        if (vType == 0)
        {
            Char.GetChar().cPower = Char.GetChar().cPower + vAmt_3;
        }
        if (vType == 1)
        {
            Char.GetChar().expPercent = Char.GetChar().expPercent + vAmt_3;
        }
        if (vType == 2)
        {
            Char.GetChar().cPower = Char.GetChar().cPower + vAmt_3;
            Char.GetChar().expPercent = Char.GetChar().expPercent + vAmt_3;
        }
        TrainSessionTracker.Shared.OnPowerPotentialDelta(vType, vAmt_3);
        Char.GetChar().applyCharLevelPercent();
        if (Char.GetChar().cTypePk == 3) goto L_102980D1;
        string vText_3 = string.Concat(vAmt_3 < 1 ? string.Empty : "+", NinjaUtil.getDate2(vAmt_3));
        GameScr.addFlyText(vText_3, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch, 0, -4, mFont.GREEN);
        if (vAmt_3 > 0 && Char.GetChar().petFollow != null && Char.GetChar().petFollow.imageId == 5002)
        {
            ServerEffect.addServerEffect(55, Char.GetChar().petFollow.x, Char.GetChar().petFollow.y, 1);
            ServerEffect.addServerEffect(55, Char.GetChar().cx, Char.GetChar().cy, 1);
        }
        goto L_102980D1;
    L_1029AD9F:
        // Sub-switch #3 case -2.
        GameCanvas.debug("SA77", 22);
        int vAmt_2 = a.dis.ReadInt();
        Char.GetChar().yen = Char.GetChar().yen + vAmt_2;
        string vText_2 = string.Concat(vAmt_2 < 1 ? string.Empty : "+", NinjaUtil.getDate2(vAmt_2));
        GameScr.addFlyText(vText_2, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch - 10, 0, -2, mFont.YELLOW);
        goto L_102980D1;
    L_1029AF2A:
        // Sub-switch #3 case -1.
        GameCanvas.debug("SA77", 222);
        int vAmt_1 = a.dis.ReadInt();
        Char.GetChar().xu = Char.GetChar().xu + vAmt_1;
        Char.GetChar().luongStr = Res.formatNumber(Char.GetChar().xu);
        Char.GetChar().yen = Char.GetChar().yen - vAmt_1;
        string vText_1 = string.Concat("+", NinjaUtil.getDate2(vAmt_1));
        GameScr.addFlyText(vText_1, Char.GetChar().cx, Char.GetChar().cy - Char.GetChar().ch - 10, 0, -2, mFont.YELLOW);
        goto L_102980D1;
    L_1029B11A:
        // Sub-switch #3 out-of-range target: commands -72..-18 and 0..19 (except the -73 check in L_10298131).
        if (a.command == 18)
        {
            sbyte vCnt = (sbyte)a.dis.ReadByte();
            for (int vI_18 = 0; vI_18 < vCnt; vI_18++)
            {
                int vId_18 = a.dis.ReadInt();
                short vS1_18 = a.dis.ReadShort();
                short vS2_18 = a.dis.ReadShort();
                long vLong_18 = a.dis.ReadLong();
                Char vChar_18 = GameScr.GetCharById(vId_18);
                if (vChar_18 != null)
                {
                    vChar_18.cx = vS1_18;
                    vChar_18.cy = vS2_18;
                    vChar_18.cExp = vLong_18;
                    vChar_18.cHP = vLong_18;
                    vChar_18.chatShowMillis = mSystem.CurrentTimeMillis();
                }
            }
            a.flag = true;
            goto L_102980D1;
        }
        if (a.command == 19)
        {
            Char.GetChar().countKill = a.dis.readUnsignedShort();
            Char.GetChar().countKillMax = a.dis.readUnsignedShort();
            goto L_102980D1;
        }
        goto L_102980D1;
    L_1029B34F:
        Mob vMob_75 = null;
        Npc vNpc_73;
        // Target of the L_10298131 0xB7 check: commands <= -73.
        if (a.command == -75)
        {
            // The cast result is kept in %esi for L_1029B41F.
            try
            {
                vMob_75 = (Mob)GameScr.ll_hqd.Get((byte)a.dis.ReadByte());
            }
            catch (Exception)
            {
            }
            goto L_1029B41F;
        }
        if (a.command == -73)
        {
            sbyte vKey_73 = (sbyte)a.dis.ReadByte();
            int vI_73 = 0;
            while (true)
            {
                if (vI_73 >= GameScr.ll_hqe.Size()) goto L_102980D1;
                vNpc_73 = (Npc)GameScr.ll_hqe.Get(vI_73);
                if (vNpc_73.template.npcTemplateId == vKey_73) break;
                vI_73 = vI_73 + 1;
            }
            goto L_1029B558;
        }
        goto L_102980D1;
    L_1029B41F:
        // Continuation of command -75; vMob_75 is the Mob cast in L_1029B34F (%esi).
        if (vMob_75 != null)
        {
            sbyte vB_75 = (sbyte)a.dis.ReadByte();
            vMob_75.levelBoss = vB_75;
            if (vB_75 > 0) goto L_1029B46A;
        }
        goto L_102980D1;
    L_1029B46A:
        // SEH-split continuation of L_1029B41F (vB_75 > 0 arm).
        vMob_75.typeSuperEff = Res.random_Am(0, 3);
        goto L_102980D1;
    L_1029B558:
        // SEH-split continuation of the command -73 arm of L_1029B34F; vNpc_73 is the matched Npc (%edi).
        vNpc_73.isHide = (sbyte)a.dis.ReadByte() == 0;
        goto L_102980D1;
    } catch (Exception e) {
        if (a != null && a.command == -24)
        {
            if (AutoMapEngine.instance != null) AutoMapEngine.instance.SetMapLoading(false);
            Char.isLoadingMap = false;
            GameCanvas.isLoading = false;
        }
        UnityEngine.Debug.LogException(e);
    } finally {
        if (a != null) {
            a.cleanup();
        }
    }
    L_102980D1:
        // Shared sub-switch default / chain exit block.
        GameCanvas.debug("SA92", 2);
    if (a != null && a.flag && AutoController.instance != null)
    {
        AutoController.instance.InitSubModules();
    }
}

// RVA: 0x3539B0 Offset: 0x3525B0 VA: 0x103539B0
public void loadCurrMap(sbyte a) {
    GameScr.getNpcTask().autoFireState = 0;
    GameScr.mapEventActive = false;
    CreateCharScr.instance = null;
    if (MainGameScreen.closePanelOnMapLoad)
    {
        MainGameScreen.closePanelOnMapLoad = false;
        Panel gs = (Panel)(object)GameCanvas.panel;
        gs.isShow = false;
    }
    SoundMn.GetInstance().HatToolOption();
    if (GameScr.dataUnloaded == false)
    {
        if (CreateCharScr.isCreateChar == false)
        {
            GameScr.getNpcTask().updateChatVip();
        }
    }
    int bx;
    int by;
    if (a == 1)
    {
        bx = Char.GetChar().cx;
        by = 0;
    }
    else if (a == 0)
    {
        bx = -1;
        by = -1;
    }
    else
    {
        bx = -1;
        by = 0;
    }
    GameScr.initScreenLayout(false, bx, by);
    TileMap.refreshTileSet();
    TileMap.loadMap(TileMap.tileSetId);
    Char.GetChar().velX = 0;
    Char.GetChar().status = 4;
    Char.GetChar().eProtect = null;
    Char.GetChar().mobFocus = null;
    Char.GetChar().charFocus = null;
    Char.GetChar().npcFocus = null;
    Char.GetChar().itemFocus = null;
    Char.GetChar().skillPaintRandomPaint = null;
    Char.GetChar().hideShadow = false;
    Char.GetChar().imgHPtem = null;
    GameCanvas.resetBg();
    GameScr.getNpcTask().loadDefaultonScreenSkill();
    GameCanvas.LoadBg(TileMap.bgID);
    Char.isLockKey = false;
    int i = 0;
    bool found = false;
    while (i < Char.GetChar().vEff.Size())
    {
        TimedEffectTemplate tpl = (TimedEffectTemplate)Char.GetChar().vEff.Get(i);
        if (tpl.cq_gxp.value == 10)
        {
            found = true;
            break;
        }
        i = i + 1;
    }
    if (found)
    {
        Char.isLockKey = true;
    }
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
    GameScr.getNpcTask().displayHp = Char.GetChar().cHP;
    GameScr.getNpcTask().displayMp = Char.GetChar().cMP;
    Char.ischangingMap = false;
    GameScr.getNpcTask().UpdateAlt();
    if (TileMap.mapPixelHeight + -100 <= Char.GetChar().cy)
    {
        Char.GetChar().markerBlocked = true;
        Char chr2 = Char.GetChar();
        chr2.cx = Res.tan(Res.random_Am(0, 0x50)) + chr2.cx;
        Service svc = (Service)(object)Service.GetInstance();
        svc.petInfo();
    }
    if (Char.GetChar().cy < 0xb)
    {
        if (a != 0)
        {
            if (a == 2)
            {
                Char.GetChar().checkHideCharName();
            }
            else
            {
                int yy = Char.GetChar().cy;
                int xx = Char.GetChar().cx;
                int tries = 0;
                do
                {
                    yy = yy + 0xc;
                    if (TileMap.hasTileFlag(xx, yy, 2))
                    {
                        if (yy != (yy / 0x18) * 0x18)
                        {
                            yy = (yy / 0x18) * 0x18;
                        }
                        break;
                    }
                    tries = tries + 1;
                }
                while (tries < 100);
                Char.GetChar().cy = yy + -0x1e;
                Char.GetChar().status = 4;
                Service svc2 = (Service)(object)Service.GetInstance();
                svc2.petInfo();
            }
        }
    }
    else if (a == 2)
    {
        Char.GetChar().checkHideCharName();
    }
    if (GameScr.getNpcTask().fireEffectActive)
    {
        if (TileMap.mapID == GameScr.getNpcTask().fireMapId)
        {
            if (TileMap.zoneID == GameScr.getNpcTask().fireZoneId)
            {
                GameScr.getNpcTask().startFireEffect(GameScr.getNpcTask().fireX, GameScr.getNpcTask().fireY);
            }
        }
        if (1 < mGraphics.zoomLevel)
        {
            GameScr.getNpcTask().showViewInfo();
        }
    }
    TopNotifyBanner.Stop();
    GameCanvas.CloseMenu();
    TopNotifyBanner.Show(TileMap.mapName, mResources.zone + " " + TileMap.zoneID.ToString(), 0x3c);
    GameCanvas.isLoading = false;
    Hint.clickNpc();
    Hint.update();
    GameCanvas.isRequestMapID = 2;
    GameCanvas.waitingTimeChangeMap = mSystem.CurrentTimeMillis() + 1000;
}

// RVA: 0x350FD0 Offset: 0x34FBD0 VA: 0x10350FD0 Slot: 6
public void SetLoggedIn(bool a) {
  Controller.isMain = a;
  if (a)
  {
      if (AutoMapEngine.instance != null)
      {
          AutoMapEngine.instance.SetMapLoading(false);
      }
      Char.isLoadingMap = false;
      messWait = null;
  }
  mSystem.endKey();
  return;
}

// RVA: 0x3569F0 Offset: 0x3555F0 VA: 0x103569F0
public void keyValueAction(string a, string b) {
    if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
    {
        return;
    }
    try
    {
    if (a.Equals("eff"))
    {
        if (Panel.graphics < 1)
        {
            string[] parts = Res.SplitString(b, ".", 0);
            if (parts == null || parts.Length < 4)
            {
                return;
            }
            int p0 = int.Parse(parts[0]);
            int p1 = int.Parse(parts[1]);
            int p2 = int.Parse(parts[2]);
            int p3 = int.Parse(parts[3]);
            int p4;
            int p5;
            if (parts.Length < 6)
            {
                p4 = -1;
                p5 = 1;
            }
            else
            {
                p4 = int.Parse(parts[4]);
                p5 = int.Parse(parts[5]);
            }
            Effect eff = new Effect(p0, p2, p3, p1, p4, p5);
            if (7 <= parts.Length)
            {
                eff.typeEff = int.Parse(parts[6]);
                if (9 <= parts.Length)
                {
                    eff.indexFrom = int.Parse(parts[7]);
                    eff.indexTo = int.Parse(parts[8]);
                }
            }
            EffecMn.addEff(eff);
            return;
        }
    }
    else if (a.Equals("beff"))
    {
        if (Panel.graphics < 2)
        {
            int weatherVal;
            if (int.TryParse(b, out weatherVal))
            {
                BackgroudEffect.SetWeather(weatherVal);
            }
        }
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x350DA0 Offset: 0x34F9A0 VA: 0x10350DA0
static Controller() { }

// RVA: 0x35FE60 Offset: 0x35EA60 VA: 0x1035FE60
private void HandleSub(Message a, int b) {
    try
    {
    sbyte count = (sbyte)a.dis.ReadByteAlt();
    int[][] arr = new int[count][];
    for (int u = 0; u < count; u++)
    {
        sbyte len = (sbyte)a.dis.ReadByteAlt();
        arr[u] = new int[len];
        for (int v = 0; v < len; v++)
        {
            arr[u][v] = a.dis.ReadByteAlt();
        }
    }
    Controller.lg_gqz.Put(b.ToString() + string.Empty, arr);
    }
    catch (Exception) { }
}

// RVA: 0x3568F0 Offset: 0x3554F0 VA: 0x103568F0
public bool IsConnected() {
    return TileMap.mapID >= 0x55 && TileMap.mapID < 0x5c;
}

// RVA: 0x351040 Offset: 0x34FC40 VA: 0x10351040
public void messageNotMap(Message a) {
    try
    {
    byte idx = a.dis.ReadByteAlt();
    if (GameScr.mainChar == null || GameScr.mainChar.arrItemBody == null || idx >= GameScr.mainChar.arrItemBody.Length)
    {
        return;
    }
    Item item = GameScr.mainChar.arrItemBody[idx];
    if (item == null)
    {
        return;
    }
    int val = a.dis.ReadInt();
    item.saleCoinLock = val;
    item.sys = (sbyte)a.dis.ReadByteAlt();
    item.list_iph = new MyVector();
    try
    {
    while (true)
    {
        ItemOption opt;
        do
        {
            opt = ParseResult(a);
        }
        while (opt == null);
        item.list_iph.Add(opt);
    }
    }
    catch (Exception e)
    {
        Res.err(string.Concat("Loi tairequestItemPlayer 1", e.ToString()));
    }
    }
    catch (Exception e)
    {
        UnityEngine.Debug.LogException(e, null);
    }
}

// RVA: 0x356960 Offset: 0x355560 VA: 0x10356960
public bool CheckServer(int a) {
  if (0x54 < TileMap.mapID) {
    if (((TileMap.mapID < 0x5c) && ((a < 0x156 || (0x159 < a)))) && ((a < 0x174 || (0x17a < a)))) {
      return false;
    }
  }
  return true;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public Controller() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x35F2B0 Offset: 0x35DEB0 VA: 0x1035F2B0
private void loadItemNew(myReader a, sbyte b, bool c) {
    try
    {
    a.mark(1000000);
    GameScr.vcItem = (sbyte)a.ReadByteAlt();
    sbyte kind = (sbyte)a.ReadByteAlt();
    Res.outz(string.Concat(new string[] { GameScr.vcItem.ToString(), ":<<GameScr.vcItem >>>>>>loadItemNew: ", kind.ToString(), "  isSave:", c.ToString() }));
    if (kind == 0)
    {
        GameScr canvas = GameScr.getNpcTask();
        short count = a.ReadShort();
        canvas.iOptionTemplates = new ItemOptionTemplate[count];
        int i = 0;
        while (i < GameScr.getNpcTask().iOptionTemplates.Length)
        {
            GameScr.getNpcTask().iOptionTemplates[i] = new ItemOptionTemplate();
            GameScr.getNpcTask().iOptionTemplates[i].id = i;
            GameScr.getNpcTask().iOptionTemplates[i].name = a.ReadStringAlt();
            GameScr.getNpcTask().iOptionTemplates[i].type = (int)(sbyte)a.ReadByteAlt();
            i = i + 1;
        }
        try
        {
        short count2 = a.ReadShort();
        int j = 0;
        while (j < count2)
        {
            short idx = a.ReadShort();
            GameScr.getNpcTask().iOptionTemplates[idx].color = (int)a.ReadByteAlt();
            j = j + 1;
        }
        }
        catch (Exception)
        {
        }
        if (c)
        {
            a.close();
            sbyte[] buf = new sbyte[a.readInt()];
            a.ReadBytesInto(ref buf);
            StorageUtil.WriteSBytes("NRitem0", buf);
        }
        return;
    }
    else if (kind == 1)
    {
        ItemTemplateRegistry.templates.clear();
        short cnt = a.ReadShort();
        for (int i = 0; i < cnt; i++)
        {
            sbyte b1 = (sbyte)a.ReadByteAlt();
            sbyte b2 = (sbyte)a.ReadByteAlt();
            string s1 = a.ReadStringAlt();
            string s2 = a.ReadStringAlt();
            sbyte b3 = (sbyte)a.ReadByteAlt();
            int i1 = a.ReadInt();
            short sh1 = a.ReadShort();
            short sh2 = a.ReadShort();
            bool bl = a.readBool();
            ItemTemplate tpl = new ItemTemplate((short)i, b1, b2, s1, s2, b3, i1, sh1, sh2, bl);
            ItemTemplateRegistry.RegisterTemplate(tpl);
        }
        if (c)
        {
            a.close();
            sbyte[] buf = new sbyte[a.readInt()];
            a.ReadBytesInto(ref buf);
            StorageUtil.WriteSBytes("NRitem1", buf);
            sbyte[] ver = new sbyte[1];
            ver[0] = GameScr.vcItem;
            StorageUtil.WriteSBytes("NRitemVersion", ver);
        }
        LoginScr.isUpdateItem = false;
        GameScr.getNpcTask().CheckDataVersion();
        return;
    }
    else if (kind == 2)
    {
        return;
    }
    else if (kind == 100)
    {
        Char.intArrayArray_fxj = ReadMatrix(a);
        if (c == false)
        {
            return;
        }
        a.close();
        sbyte[] buf = new sbyte[a.readInt()];
        a.ReadBytesInto(ref buf);
        StorageUtil.WriteSBytes("NRitem100", buf);
        return;
    }
    else if (kind == 101)
    {
        try
        {
            short cnt = a.ReadShort();
            Char.shortArray_fyc = new short[cnt];
            for (int i = 0; i < cnt; i++)
            {
                Char.shortArray_fyc[i] = a.ReadShort();
            }
            if (c == false)
            {
                return;
            }
            a.close();
            sbyte[] buf = new sbyte[a.readInt()];
            a.ReadBytesInto(ref buf);
            StorageUtil.WriteSBytes("NRitem101", buf);
            return;
        }
        catch (Exception)
        {
            Char.shortArray_fyc = new short[0];
            return;
        }
    }
    }
    catch (Exception) { }
}

// RVA: 0x361410 Offset: 0x360010 VA: 0x10361410
public void HandleSkills(Message a) {
    try
    {
    short id = 0;
    sbyte kind = 0;
    try
    {
    if (a != null && a.dis != null)
    {
        id = a.dis.ReadShort();
        kind = a.dis.readSByte();
        if (kind == 0)
        {
            short val = a.dis.ReadShort();
            for (int i = 0; i < Char.GetChar().vSkill.Size(); i++)
            {
                Skill sk = (Skill)Char.GetChar().vSkill.Get(i);
                if (sk.skillId == id)
                {
                    sk.curExp = val;
                    return;
                }
            }
            return;
        }
        else if (kind == 1)
        {
            sbyte lv = (sbyte)a.dis.ReadByteAlt();
            Skill found = null;
            for (int i = 0; i < Char.GetChar().vSkill.Size(); i++)
            {
                Skill sk = (Skill)Char.GetChar().vSkill.Get(i);
                if (sk.skillId == id)
                {
                    found = sk;
                    break;
                }
            }
            if (found == null)
            {
                return;
            }
            for (int frame = 0; frame <= 0x13; frame++)
            {
                string[] parts = new string[6];
                parts[0] = "Skills_";
                parts[1] = found.template.type.ToString();
                parts[2] = "_";
                parts[3] = lv.ToString();
                parts[4] = "_";
                parts[5] = frame.ToString();
                string key = string.Concat(parts);
                ImgByName.getImagePath(key, ImgByName.hashImagePath);
            }
            return;
        }
    }
    }
    catch (Exception)
    {
    }
    if (kind == -1)
        {
            Skill ns = SkillRegistry.GetSkill(id);
            for (int i = 0; i < Char.GetChar().vSkill.Size(); i++)
            {
                Skill sk = (Skill)Char.GetChar().vSkill.Get(i);
                if (sk.template.type == ns.template.type)
                {
                    Char.GetChar().vSkill.insertElementAt(ns, i);
                    break;
                }
            }
            for (int j = 0; j < Char.GetChar().vSkillFight.Size(); j++)
            {
                Skill sk = (Skill)Char.GetChar().vSkillFight.Get(j);
                if (sk.template.type == ns.template.type)
                {
                    Char.GetChar().vSkillFight.insertElementAt(ns, j);
                    break;
                }
            }
            for (int k = 0; k < GameScr.onScreenSkill.Length; k++)
            {
                Skill elem = GameScr.onScreenSkill[k];
                if (elem != null && elem.template.type == ns.template.type)
                {
                    GameScr.onScreenSkill[k] = ns;
                    break;
                }
            }
            for (int k = 0; k < GameScr.keySkill.Length; k++)
            {
                Skill elem = GameScr.keySkill[k];
                if (elem != null && elem.template.type == ns.template.type)
                {
                    GameScr.keySkill[k] = ns;
                    break;
                }
            }
            Skill cur = Char.GetChar().myskill;
            if (cur != null && cur.template != null && ns != null && ns.template != null && cur.template.type == ns.template.type)
            {
                Char.GetChar().myskill = ns;
            }
            if (ns != null && ns.template != null && GameScr.ds_hvx != null)
            {
                string msg = mResources.hasJustUpgrade1 + ns.template.name + mResources.hasJustUpgrade2 + ns.point.ToString();
                GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            }
            return;
        }
    }
    catch (Exception e)
    {
        UnityEngine.Debug.LogException(e, null);
    }
}

// RVA: 0x35E4E0 Offset: 0x35D0E0 VA: 0x1035E4E0
private void messageSubCommand(Skill a) {
    if (Char.GetChar().myskill == null)
    {
        Char.GetChar().myskill = a;
    }
    else if (a.template.Equals(Char.GetChar().myskill.template))
    {
        Char.GetChar().myskill = a;
    }
    Char.GetChar().vSkill.Add(a);
    SkillTemplate tpl = a.template;
    if (((tpl.skillKind != 1 && tpl.skillKind != 4) && (tpl.skillKind != 2 && tpl.skillKind != 3)) || (tpl.maxPoint != 0 && (tpl.maxPoint < 1 || a.point < 1)))
    {
        return;
    }
    sbyte c = tpl.type;
    if ((int)c == Char.GetChar().skillTemplateId)
    {
        Service svc = (Service)(object)Service.GetInstance();
        svc.activeAccProtect(Char.GetChar().skillTemplateId);
    }
    Char.GetChar().vSkillFight.Add(a);
    return;
}

// RVA: 0x360080 Offset: 0x35EC80 VA: 0x10360080
private int[][] ReadMatrix(myReader a) {
    try
    {
    int[][] def = new int[1][];
    def[0] = new int[2];
    def[0][0] = 0x21e;
    def[0][1] = 0x21f;
    short count = a.ReadShort();
    int[][] result = new int[count][];
    int i = 0;
    while (true)
    {
        if (result.Length <= i)
        {
            return result;
        }
        sbyte len = (sbyte)a.ReadByteAlt();
        result[i] = new int[len];
        for (int v = 0; v < (int)len; v++)
        {
            result[i][v] = a.ReadShort();
        }
        i = i + 1;
    }
    }
    catch (Exception) { return null; }
}

// RVA: 0x35F030 Offset: 0x35DC30 VA: 0x1035F030
private void useSkill(Message a) {
    try
    {
    object[] arr = a.@params;
    string key = (string)arr[0];
    sbyte kind = (sbyte)arr[1];
    Image img = DecodeImage((sbyte[])arr[2]);
    ImgByName.SetImage(key, img, kind);
    }
    catch (Exception) { }
}

// RVA: 0x360280 Offset: 0x35EE80 VA: 0x10360280
public void HandleChar(Message a) {
    try
    {
    if (a.dis.ReadByteAlt() == 0)
    {
        HandleSub2(a, 0);
    }
    }
    catch (Exception) { }
}

// RVA: 0x360340 Offset: 0x35EF40 VA: 0x10360340
private void HandleSub2(Message a, int b) {
    try
    {
        sbyte kind = (sbyte)a.dis.ReadByteAlt();
        if (kind == 0)
        {
            short s1 = a.dis.ReadShort();
            string str1 = a.dis.ReadStringAlt();
            string str2 = a.dis.ReadStringAlt();
            int i1 = a.dis.ReadInt();
            short s2 = a.dis.ReadShort();
            sbyte bb = (sbyte)a.dis.ReadByteAlt();
            InfoPhuBan info = new InfoPhuBan(b, s1, str1, str2, i1, s2);
            GameScr.dt_ifq = info;
            info.maxLife = (int)bb;
            info.updateLife(b, 0, 0);
            return;
        }
        else if (kind == 1)
        {
            int x = a.dis.ReadInt();
            int y = a.dis.ReadInt();
            if (GameScr.dt_ifq == null)
            {
                return;
            }
            GameScr.dt_ifq.updatePoint(b, x, y);
            return;
        }
        else if (kind == 2)
        {
            sbyte v = (sbyte)a.dis.ReadByteAlt();
            int mode;
            if (v == 1)
            {
                mode = 1;
            }
            else if (v == 2)
            {
                mode = 2;
            }
            else
            {
                mode = 0;
            }
            GameScr.dt_ifq = null;
            GameScr.SpawnEffectFull(mode, -1, 0, GameCanvas.hw, GameCanvas.hh, 0, 0, -1, null);
            return;
        }
        else if (kind == 5)
        {
            short s = a.dis.ReadShort();
            if (GameScr.dt_ifq == null)
            {
                return;
            }
            GameScr.dt_ifq.SetCoord(b, s);
            return;
        }
        else if (kind == 4)
        {
            sbyte b1 = (sbyte)a.dis.ReadByteAlt();
            sbyte b2 = (sbyte)a.dis.ReadByteAlt();
            if (GameScr.dt_ifq != null)
            {
                GameScr.dt_ifq.updateLife(b, (int)b1, (int)b2);
            }
            return;
        }
    }
    catch (Exception) { }
}

// RVA: 0x356CD0 Offset: 0x3558D0 VA: 0x10356CD0
public void HandleUpdateMap(Message a) {
    GameCanvas.debug("SA6", 2);
    try
    {
    sbyte kind = (sbyte)a.dis.ReadByteAlt();
    Res.outz("---messageNotMap : " + kind);
    switch (kind)
    {
        case 4:
        {
            GameCanvas.debug("SA8", 2);
            GameCanvas.loginScr.doViewFAQ();
            GameScr.focusAttackActive = false;
            GameScr.autoCombatOn = false;
            LoginScr.isUpdateAll = true;
            LoginScr.isUpdateData = true;
            LoginScr.isUpdateMap = true;
            LoginScr.isUpdateSkill = true;
            LoginScr.isUpdateItem = true;
            GameScr.vsData = (sbyte)a.dis.ReadByteAlt();
            GameScr.vsMap = (sbyte)a.dis.ReadByteAlt();
            GameScr.vsSkill = (sbyte)a.dis.ReadByteAlt();
            GameScr.vsItem = (sbyte)a.dis.ReadByteAlt();
            a.dis.ReadByteAlt();
            if (GameCanvas.loginScr.isLogin2 == false)
            {
                StorageUtil.WriteText("userAo" + ServerListScreen.ipSelect.ToString(), string.Empty);
            }
            else
            {
                StorageUtil.WriteText("acc", string.Empty);
                StorageUtil.WriteText("pass", string.Empty);
            }
            // Round 17: per-branch try/catch restored to the IL2CPP original
            // (HandleUpdateMap 0x10356CD0; clean Mono Controller::messageNotMap):
            // a failed local-RMS load marks only its own vc* = -1 and re-requests
            // that pack, instead of aborting the whole -28 handler.
            if (GameScr.vsData == GameScr.vcData)
            {
                try { LoginScr.isUpdateData = false; }
                catch (Exception) { GameScr.vcData = -1; Service.GetInstance().requestUpdateData(); }
            }
            else
            {
                GameScr.dataUnloaded = false;
                Service.GetInstance().requestUpdateData();
            }
            if (GameScr.vsMap == GameScr.vcMap)
            {
                try
                {
                    if (GameScr.dataUnloaded == false)
                    {
                        DataInputStream pr = new DataInputStream(StorageUtil.ReadSBytes("NRmap"));
                        read_cmdExtra(pr.r);
                    }
                    LoginScr.isUpdateMap = false;
                }
                catch (Exception) { GameScr.vcMap = -1; Service.GetInstance().test2(); }
            }
            else
            {
                GameScr.dataUnloaded = false;
                Service.GetInstance().test2();
            }
            if (GameScr.vsSkill == GameScr.vcSkill)
            {
                try
                {
                    if (GameScr.dataUnloaded == false)
                    {
                        DataInputStream pr = new DataInputStream(StorageUtil.ReadSBytes("NRskill"));
                        createSkill(pr.r);
                    }
                    LoginScr.isUpdateSkill = false;
                }
                catch (Exception) { GameScr.vcSkill = -1; Service.GetInstance().requestSkillUpdate(); }
            }
            else
            {
                GameScr.dataUnloaded = false;
                Service.GetInstance().requestSkillUpdate();
            }
            if (GameScr.vsItem == GameScr.vcItem)
            {
                try
                {
                    DataInputStream pr1 = new DataInputStream(StorageUtil.ReadSBytes("NRitem0"));
                    loadItemNew(pr1.r, 0, false);
                    DataInputStream pr2 = new DataInputStream(StorageUtil.ReadSBytes("NRitem1"));
                    loadItemNew(pr2.r, 1, false);
                    DataInputStream pr3 = new DataInputStream(StorageUtil.ReadSBytes("NRitem100"));
                    loadItemNew(pr3.r, 100, false);
                    LoginScr.isUpdateItem = false;
                }
                catch (Exception) { GameScr.vcItem = -1; Service.GetInstance().setClientType2(); }
                // Round 17: NRitem101 load restored (clean Mono
                // Controller::messageNotMap IL_0454-0475; binary try state 11
                // at 0x103577FD) — empty catch, exactly like the original.
                try
                {
                    DataInputStream pr4 = new DataInputStream(StorageUtil.ReadSBytes("NRitem101"));
                    loadItemNew(pr4.r, 101, false);
                }
                catch (Exception) { }
            }
            else
            {
                GameScr.dataUnloaded = false;
                Service.GetInstance().setClientType2();
            }
            // Round 17: common tail restored (binary 0x1035791A/0x10357945;
            // clean Mono IL_047f-04a4): the vsItem-match path no longer returns
            // early — every case-4 run ends here, then the longs are read.
            if (GameScr.dataUnloaded == false)
            {
                GameScr.getNpcTask().CheckDataVersion();
            }
            else
            {
                Service.GetInstance().finishLoadMap();
            }
            sbyte cnt = (sbyte)a.dis.ReadByteAlt();
            Res.outz("CAPTION LENT= " + cnt);
            GameScr.longArray_hss = new long[cnt];
            for (int i = 0; i < GameScr.longArray_hss.Length; i++)
            {
                GameScr.longArray_hss[i] = a.dis.ReadLong();
            }
            break;
        }
        case 6:
        {
            a.dis.mark(500000);
            read_cmdExtra(a.dis);
            a.dis.close();
            sbyte[] buf = new sbyte[a.dis.readInt()];
            Res.outz("GET UPDATE_MAP " + buf.Length + " bytes");
            a.dis.ReadBytesInto(ref buf);
            StorageUtil.WriteSBytes("NRmap", buf);
            sbyte[] ver = new sbyte[1];
            ver[0] = GameScr.vcMap;
            StorageUtil.WriteSBytes("NRmapVersion", ver);
            LoginScr.isUpdateMap = false;
            GameScr.getNpcTask().CheckDataVersion();
            return;
        }
        case 7:
        {
            a.dis.mark(500000);
            createSkill(a.dis);
            a.dis.close();
            sbyte[] buf = new sbyte[a.dis.readInt()];
            Res.outz("GET UPDATE_SKILL " + buf.Length + " bytes");
            a.dis.ReadBytesInto(ref buf);
            StorageUtil.WriteSBytes("NRskill", buf);
            sbyte[] ver = new sbyte[1];
            ver[0] = GameScr.vcSkill;
            StorageUtil.WriteSBytes("NRskillVersion", ver);
            LoginScr.isUpdateSkill = false;
            GameScr.getNpcTask().CheckDataVersion();
            return;
        }
        case 8:
        {
            Res.outz("GET UPDATE_ITEM " + a.dis.readInt() + " bytes");
            createItemNew(a.dis);
            break;
        }
        case 9:
        {
            GameCanvas.debug("SA11", 2);
            break;
        }
        case 10:
        {
            try
            {
                Char.isLoadingMap = true;
                UnityEngine.Debug.Log("REQUEST MAP TEMPLATE");
                GameCanvas.isLoading = true;
                TileMap.intArray_npl = null;
                TileMap.intArray_npm = null;
                mSystem.gcc();
                GameCanvas.debug("SA99", 2);
                TileMap.mapTileWidth = (int)(sbyte)a.dis.ReadByteAlt();
                TileMap.mapTileHeight = (int)(sbyte)a.dis.ReadByteAlt();
                    TileMap.intArray_npl = new int[TileMap.mapTileHeight * TileMap.mapTileWidth];
                    Res.err("   M apsize= " + TileMap.mapTileWidth * TileMap.mapTileHeight);
                    for (int i = 0; i < TileMap.intArray_npl.Length; i++)
                    {
                        sbyte bv = (sbyte)a.dis.ReadByteAlt();
                        TileMap.intArray_npl[i] = bv & 0xff;
                    }
                TileMap.intArray_npm = new int[TileMap.intArray_npl.Length];
                TileMap.saveMapToCache();
                if (messWait != null)
                {
                    loadInfoMap(messWait);
                    try
                    {
                        TileMap.isMapDouble = (sbyte)messWait.dis.ReadByteAlt() != 0;
                    }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.Log(" 1 LOI TAI CASE REQUEST_MAPTEMPLATE " + e.ToString());
                    }
                }
                else
                {
                    GameCanvas.isLoading = false;
                    Char.isLoadingMap = false;
                    if (AutoMapEngine.instance != null) AutoMapEngine.instance.SetMapLoading(false);
                }
            }
            catch (Exception e)
            {
                GameCanvas.isLoading = false;
                Char.isLoadingMap = false;
                if (AutoMapEngine.instance != null) AutoMapEngine.instance.SetMapLoading(false);
                UnityEngine.Debug.Log("2 LOI TAI CASE REQUEST_MAPTEMPLATE " + e.ToString());
            }
            if (a != null) a.cleanup();
            if (messWait != null) messWait.cleanup();
            messWait = null;
            a = null;
            GameScr.getNpcTask().UpdateAlt();
            return;
        }
        case 16:
        {
            MoneyCharge inst = MoneyCharge.gI();
            inst.UpdateAlt();
            return;
        }
        case 17:
        {
            GameCanvas.debug("SYB123", 2);
            Char chr = Char.GetChar();
            chr.setDefaultPart();
            return;
        }
        case 18:
        {
            GameCanvas.isLoading = false;
            GameCanvas.CloseMenu();
            int val = a.dis.ReadInt();
            Command cmd = new Command();
            cmd.isPlaySoundButton = true;
            cmd.w = mScreen.cmdW;
            cmd.h = mScreen.cmdH;
            cmd.caption2 = string.Empty;
            cmd.caption = mResources.OK;
            cmd.actionListener = GameCanvas.instance;
            cmd.idAction = 0x15afd;
            cmd.p = (object)val;
            cmd.OnRelease();
            GameCanvas.inputDlg.show(mResources.changeNameChar, cmd, TField.TYPE_ANY);
            break;
        }
        case 20:
        {
            Char chr = Char.GetChar();
            chr.cPk = (sbyte)a.dis.ReadByteAlt();
            string msg = mResources.PK_NOW + " " + Char.GetChar().cPk.ToString();
            if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            break;
        }
        default:
        {
            if (kind == 35)
            {
                GameCanvas.CloseMenu();
                GameScr.getNpcTask().updateClickToArrow();
                string msg = a.dis.ReadStringAlt();
                AutoItemUseIterator.OnServerInfo(msg); AutoSkhModule.instance.OnServerInfo(msg); AutoTrainShopHelper.Shared.OnServerInfo(msg); AutoPickupHelper.Shared.OnServerInfo(msg); if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            }
            else if (kind == 36)
            {
                GameScr.typeViewInfo = (sbyte)a.dis.ReadByteAlt();
                Res.outz("load Me Active: " + GameScr.typeViewInfo);
                return;
            }
            break;
        }
    }
    }
    catch (Exception e)
    {
        UnityEngine.Debug.LogException(e);
    }
    finally
    {
        if (a != null)
        {
            a.cleanup();
        }
    }
}

// RVA: 0x353020 Offset: 0x351C20 VA: 0x10353020
private void LoadResources(myReader a, bool b) {
    sbyte var1;
    string var2;
    sbyte[] var3;
  var1 = (sbyte)a.ReadByteAlt();
  GameScr.vcData = var1;
  if (b != false) {
    var2 = "NR_dart";
    var3 = NinjaUtil.SerializeReader(a);
    StorageUtil.WriteSBytes(var2, var3);
    var2 = "NR_arrow";
    var3 = NinjaUtil.SerializeReader(a);
    StorageUtil.WriteSBytes(var2, var3);
    var2 = "NR_effect";
    var3 = NinjaUtil.SerializeReader(a);
    StorageUtil.WriteSBytes(var2, var3);
    var2 = "NR_image";
    var3 = NinjaUtil.SerializeReader(a);
    StorageUtil.WriteSBytes(var2, var3);
    var2 = "NR_part";
    var3 = NinjaUtil.SerializeReader(a);
    StorageUtil.WriteSBytes(var2, var3);
    var2 = "NR_skill";
    var3 = NinjaUtil.SerializeReader(a);
    StorageUtil.WriteSBytes(var2, var3);
    var2 = "NRdata";
    StorageUtil.SaveText(var2);
  }
  return;
}

// RVA: 0x361F80 Offset: 0x360B80 VA: 0x10361F80
public void ReadExtraLink(sbyte a, Message b) {
    if (a != 0x7f)
    {
        return;
    }
    GameCanvas.CloseMenu();
    try
    {
    string str = b.dis.ReadStringAlt();
    ServerListScreen.linkDefault = str;
    TileMap.ensureLoaded();
    ServerListScreen.SetStatusText(ServerListScreen.linkDefault);
    mSystem.println(">>>>read.isEXTRA_LINK " + str);
    sbyte cnt = (sbyte)b.dis.ReadByteAlt();
    if (0 < cnt)
    {
        ServerListScreen.sbyteArray_mxa = new sbyte[cnt];
        ServerListScreen.listChar = new Char[cnt];
        for (int i = 0; i < cnt; i++)
        {
            sbyte v = (sbyte)b.dis.ReadByteAlt();
            ServerListScreen.sbyteArray_mxa[i] = v;
            string svName = (ServerListScreen.serverNames_mwp != null && i < ServerListScreen.serverNames_mwp.Length) ? ServerListScreen.serverNames_mwp[i] : i.ToString();
            mSystem.println(svName + ">>>>read.isEXTRA_LINK  typeClass: " + ServerListScreen.sbyteArray_mxa[i].ToString());
            if (v >= 0)
            {
                ServerListScreen.isHaveChar = true;
                Char nc = new Char();
                ServerListScreen.listChar[i] = nc;
                nc.planet = (int)v;
                nc.headPartId = (int)b.dis.ReadShort();
                nc.legPartId = (int)b.dis.ReadShort();
                nc.bodyPartId = (int)b.dis.ReadShort();
                nc.modPartId = (int)b.dis.ReadShort();
                nc.currStrLevel = b.dis.ReadStringAlt();
            }
        }
    }
    }
    catch (Exception)
    {
    }
    try
    {
    Controller.isGet_CLIENT_INFO = true;
    ServerListScreen.createDeleteRMS();
    ServerListScreen.isWait = false;
    Char.isLoadingMap = false;
    LoginScr.isContinueToLogin = false;
    ServerListScreen.waitToLogin = false;
    bool flagAcc = false;
    bool flagUser = false;
    try
    {
        flagAcc = !string.IsNullOrEmpty(StorageUtil.ReadText("acc"));
        flagUser = !string.IsNullOrEmpty(StorageUtil.ReadText("userAo" + ServerListScreen.ipSelect.ToString()));
    }
    catch (Exception)
    {
    }
    if (!ServerListScreen.isHaveChar && !flagAcc && !flagUser)
    {
        GameCanvas.serverScr.Login_New();
        return;
    }
    int sv = StorageUtil.ReadInt(ServerListScreen.RMS_svselect);
    if (sv == -1)
    {
        GameCanvas.serverScr.UpdateAlt();
        return;
    }
    ServerListScreen.SetConnected(StorageUtil.ReadInt(ServerListScreen.RMS_svselect), false);
    if (ServerListScreen.listChar == null || ServerListScreen.ipSelect < 0 || ServerListScreen.ipSelect >= ServerListScreen.listChar.Length || ServerListScreen.listChar[ServerListScreen.ipSelect] == null)
    {
        GameCanvas.serverScr.Login_New();
        return;
    }
    GameCanvas._SelectCharScr.SetFocusEntity(ServerListScreen.listChar[ServerListScreen.ipSelect]);
    }
    catch (Exception)
    {
        mSystem.println(">>>>read.isEXTRA_LINK  errr:");
        GameCanvas.serverScr.UpdateAlt();
    }
}

// RVA: 0x35E750 Offset: 0x35D350 VA: 0x1035E750
public bool readCharInfo(Char a, Message b) {
    try
    {
    b.flag = true;
    sbyte v1 = (sbyte)b.dis.ReadByteAlt();
    a.level = (int)v1;
    a.isInvisiblez = b.dis.readBool();
    a.cTypePk = (sbyte)b.dis.ReadByteAlt();
    mSystem.println("ADD TYPE PK= " + a.cTypePk.ToString() + " to player " + a.cID.ToString() + " @@ " + a.currStrLevel);
    sbyte idx = (sbyte)b.dis.ReadByteAlt();
    if (GameScr.nClasss != null && idx >= 0 && idx < GameScr.nClasss.Length)
    {
        a.nClass = GameScr.nClasss[idx];
    }
    a.planet = (int)(sbyte)b.dis.ReadByteAlt();
    a.headPartId = (int)b.dis.ReadShort();
    a.currStrLevel = b.dis.ReadStringAlt();
    long lg = b.dis.ReadLong();
    a.cHP = lg;
    a.displayHp = lg;
    if (lg == 0)
    {
        a.status = 0xe;
    }
    long lg2 = b.dis.ReadLong();
    a.cMaxHP = lg2;
    if (TileMap.mapPixelHeight + -100 <= a.cy)
    {
        a.markerBlocked = true;
    }
    a.legPartId = (int)b.dis.ReadShort();
    a.bodyPartId = (int)b.dis.ReadShort();
    bool ct1 = a.isUseSkillSpec();
    a.modPartId = (int)b.dis.ReadShort();
    bool ct2 = a.isUseSkillSpec();
    if (ct2 && ct1 == false)
    {
        a.buffEndTime = TimeUtils.GetCurrentTimeMillis() + 300000;
    }
    mSystem.println(" body= " + a.legPartId.ToString() + " leg= " + a.bodyPartId.ToString() + " bag=" + a.modPartId.ToString() + "BAG ==" + a.modPartId.ToString() + "*********************************");
    a.isShadown = true;
    b.dis.ReadByteAlt();
    if (a.performTimer == -1)
    {
        a.updateCharStand();
    }
    if (a.legPartId == -1)
    {
        a.updateSkillPaint();
    }
    if (a.bodyPartId == -1)
    {
        a.setMountIsStart();
    }
    a.cx = (int)b.dis.ReadShort();
    short yv = b.dis.ReadShort();
    a.cy = (int)yv;
    a.returnX = a.cx;
    a.returnY = (int)yv;
    a.hpRegen = (int)b.dis.ReadShort();
    a.mpRegen = (int)b.dis.ReadShort();
    sbyte cnt = (sbyte)b.dis.ReadByteAlt();
    int i = 0;
    while (true)
    {
        if (cnt <= i)
        {
            return true;
        }
        sbyte t = (sbyte)b.dis.ReadByteAlt();
        int i1 = b.dis.ReadInt();
        int i2 = b.dis.ReadInt();
        short shv = b.dis.ReadShort();
        TimedEffectTemplate tpl = new TimedEffectTemplate((short)t, i1, i2, shv);
        a.vEff.Add(tpl);
        if (tpl.cq_gxp.value == 12 || tpl.cq_gxp.value == 11)
        {
            a.isInvisiblez = true;
        }
        i = i + 1;
    }
    }
    catch (Exception e)
    {
        UnityEngine.Debug.LogException(e, null);
        return false;
    }
}

// RVA: 0x350EE0 Offset: 0x34FAE0 VA: 0x10350EE0 Slot: 7
public void SetActive(bool a) {
  Controller.isMain = a;
  mSystem.onDisconnected();
  return;
}

// RVA: 0x353170 Offset: 0x351D70 VA: 0x10353170
private Image DecodeImage(sbyte[] a) {
    try
    {
    return Image.FromSBytes(a, 0, a.Length);
    }
    catch (Exception) { return null; }
}

// RVA: 0x3512F0 Offset: 0x34FEF0 VA: 0x103512F0
private void readGetImgByName(Message a) {
    sbyte count = (sbyte)a.dis.ReadByteAlt();
    Res.outz(string.Concat("[LEN] sl nguoi choi ", count.ToString()));
    ChooseCharScr.playerData = new PlayerData[count];
    int i = 0;
    if (0 < count)
    {
        do
        {
            int id = a.dis.ReadInt();
            string name = a.dis.ReadStringAlt();
            short s1 = a.dis.ReadShort();
            short s2 = a.dis.ReadShort();
            short s3 = a.dis.ReadShort();
            long l = a.dis.ReadLong();
            ChooseCharScr.playerData[i] = new PlayerData(id, name, s1, s2, s3, l);
            i = i + 1;
        }
        while (i < count);
    }
    GameCanvas.chooseCharScr.UpdateAlt();
    GameCanvas.chooseCharScr.BuildCommands((byte)count);
}

// RVA: 0x35F210 Offset: 0x35DE10 VA: 0x1035F210
private void createItemNew(myReader a) {
    int local_10;
    int local_8;
    int puStack_c;
    try
    {
        loadItemNew(a, (sbyte)(unchecked((int)unchecked((int)0xffffffff))), 1 != 0);
    }
    catch (Exception) { }
    return;
}

// RVA: 0x360810 Offset: 0x35F410 VA: 0x10360810
public void phuban_Info(Message a) {
    try
    {
    sbyte kind = (sbyte)a.dis.ReadByteAlt();
    if (kind == 0)
    {
        short v = a.dis.ReadShort();
        Char.GetChar().ngangEffId = v;
        SoundMn.GetInstance().getStrOption();
        return;
    }
    if (kind == 2)
    {
        int id = a.dis.ReadInt();
        sbyte b1 = (sbyte)a.dis.ReadByteAlt();
        short sh = a.dis.ReadShort();
        string val = sh.ToString() + "," + b1.ToString();
        string key2 = "banner_" + sh.ToString();
        ImgByName.getImagePath(key2, ImgByName.hashImagePath);
        GameCanvas.danhHieu.Put(id.ToString() + string.Empty, val);
        return;
    }
    if (kind == 3)
    {
        short v = a.dis.ReadShort();
        SmallImage.createImage((int)v);
        BackgroudEffect.circleImageId = v;
        return;
    }
    if (kind == 4)
    {
        string s = a.dis.ReadStringAlt();
        GameCanvas.messageServer.Add(s);
        return;
    }
    if (kind != 5)
    {
        ReadExtraLink(kind, a);
        return;
    }
    Res.outz("------------------|ChienTruong|Log: ");
    string ctLog = "\n|ChienTruong|Log: ";
    sbyte sub = (sbyte)a.dis.ReadByteAlt();
    if (sub == 0)
    {
        GameScr.nCT_team = a.dis.ReadStringAlt();
        sbyte n = (sbyte)a.dis.ReadByteAlt();
        GameScr.ctScoreB = (int)n;
        GameScr.ctScoreA = (int)n;
        GameScr.ctMaxScore = GameScr.ctScoreA * 2;
        GameScr.ctBarActive = false;
        string s = ctLog + "\tsub    0|  nCT_team= " + GameScr.nCT_team + "|nCT_TeamA =" + GameScr.ctScoreA.ToString() + "  isPaint_CT=false \n";
        mSystem.println(s + "END LOG CT.");
    }
    else if (sub == 1)
    {
        int secs = a.dis.ReadInt();
        sbyte fl = (sbyte)a.dis.ReadByteAlt();
        GameScr.isNewMember = fl;
        GameScr.nCT_timeBallte = mSystem.CurrentTimeMillis() + secs * 1000;
        GameScr.ctBarActive = true;
        string s = ctLog + "\tsub    1 floor= " + fl.ToString() + "|timeBallte= " + secs.ToString() + "isPaint_CT=true \n";
        mSystem.println(s + "END LOG CT.");
    }
    else if (sub == 2)
    {
        GameScr.ctScoreA = (int)(sbyte)a.dis.ReadByteAlt();
        GameScr.ctScoreB = (int)(sbyte)a.dis.ReadByteAlt();
        GameScr.ll_igk.removeAllElements();
        sbyte cnt = (sbyte)a.dis.ReadByteAlt();
        for (int i = 0; i < cnt; i++)
        {
            string line = string.Empty;
            sbyte e1 = (sbyte)a.dis.ReadByteAlt();
            line = line + e1.ToString() + "|";
            line = line + a.dis.ReadStringAlt() + "|";
            short shv = a.dis.ReadShort();
            line = line + shv.ToString() + "|";
            int iv = a.dis.ReadInt();
            line = line + iv.ToString();
            GameScr.ll_igk.Add(line);
        }
        string s = ctLog + "\tsub   2|  A= " + GameScr.ctScoreA.ToString() + "|B =" + GameScr.ctScoreB.ToString() + "  isPaint_CT=true \n";
        mSystem.println(s + "END LOG CT.");
    }
    else if (sub == 3)
    {
        Service svc = (Service)(object)Service.GetInstance();
        svc.sendHatOption(5, 3);
        GameScr.isNewMember = 0;
        GameScr.nCT_timeBallte = 0;
        GameScr.ctBarActive = false;
        string s = ctLog + "\tsub    3|  isPaint_CT=false \n";
        mSystem.println(s + "END LOG CT.");
    }
    else if (sub == 4)
    {
        GameScr.waitCountA = (int)(sbyte)a.dis.ReadByteAlt();
        GameScr.waitCountB = (int)(sbyte)a.dis.ReadByteAlt();
        mSystem.println(ctLog + "END LOG CT.");
    }
    else
    {
        mSystem.println(ctLog + "END LOG CT.");
    }
    }
    catch (Exception e)
    {
        UnityEngine.Debug.LogException(e, null);
    }
}

// RVA: 0x362A80 Offset: 0x361680 VA: 0x10362A80
public ItemOption ParseResult(Message a) {
    try
    {
        short id = a.dis.ReadShort();
        int val = a.dis.ReadInt();
        if (id != -1)
        {
            return new ItemOption(id, val);
        }
        return null;
    }
    catch (Exception)
    {
        Res.Log(">>>>read.ItemOption  errr:");
        return null;
    }
}

// RVA: 0x354560 Offset: 0x353160 VA: 0x10354560
public void loadInfoMap(Message a) {
    // Round 19 (L2): 'item' is used by the post-try tail below, so its declaration
    // must precede the try (C# block scoping: a local declared inside a try is not
    // visible after the catch). In the original the try is an IL-level construct and
    // locals are method-scoped, so the declaration sits above the try there too.
    ItemMap item = null;
    try
    {
    if (AutoRecallSettings.instance != null) AutoRecallSettings.instance.recallPending = true;
    AutoMapEngine ame = (AutoMapEngine)(object)AutoMapEngine.instance;
    if (ame != null)
    {
        ame.lastMapLoadTime = mSystem.CurrentTimeMillis();
        ame.SetMapLoading(true);
    }
    if (AutoTrainModule.instance != null)
    {
        ((AutoTrainModule)(object)AutoTrainModule.instance).targetsByZone.Clear();
    }
    short v1 = a.dis.ReadShort();
    Char.GetChar().syncVal1 = (int)v1;
    Char.GetChar().anchorX = (int)v1;
    Char.GetChar().cx = (int)v1;
    short v2 = a.dis.ReadShort();
    Char.GetChar().syncVal2 = (int)v2;
    Char.GetChar().anchorY = (int)v2;
    Char.GetChar().cy = (int)v2;
    Char.GetChar().returnX = Char.GetChar().cx;
    Char.GetChar().returnY = Char.GetChar().cy;
    if (Char.GetChar().cx < 0 || 100 < Char.GetChar().cx)
    {
        if (TileMap.mapTileWidth + -100 <= Char.GetChar().cx && Char.GetChar().cx <= TileMap.mapTileWidth)
        {
            Char.GetChar().cDir = -1;
        }
    }
    else
    {
        Char.GetChar().cDir = 1;
    }
    sbyte cnt1 = (sbyte)a.dis.ReadByteAlt();
    if (GameScr.ds_hvx != null && GameScr.ds_hvx.infoDone == false)
    {
        GameScr.ds_hvx.bubbleX = Char.GetChar().cx - GameScr.camX;
        GameScr.ds_hvx.bubbleY = Char.GetChar().cy - GameScr.camY;
    }
    for (int i = 0; i < cnt1; i++)
    {
        short s1 = a.dis.ReadShort();
        short s2 = a.dis.ReadShort();
        short s3 = a.dis.ReadShort();
        short s4 = a.dis.ReadShort();
        bool b1 = a.dis.readBool();
        bool b2 = a.dis.readBool();
        string str = a.dis.ReadStringAlt();
        new Waypoint(s1, s2, s3, s4, b1, b2, str);
    }
    sbyte cnt2 = (sbyte)a.dis.ReadByteAlt();
    Mob.newMob.removeAllElements();
    for (sbyte idx = 0; idx < cnt2; idx++)
    {
        bool mb1 = a.dis.readBool();
        bool mb2 = a.dis.readBool();
        bool mb3 = a.dis.readBool();
        bool mb4 = a.dis.readBool();
        bool mb5 = a.dis.readBool();
        short msh = a.dis.ReadShort();
        sbyte mbt = (sbyte)a.dis.ReadByteAlt();
        long ml1 = a.dis.ReadLong();
        sbyte mbb = (sbyte)a.dis.ReadByteAlt();
        long ml2 = a.dis.ReadLong();
        short msh2 = a.dis.ReadShort();
        short msh3 = a.dis.ReadShort();
        sbyte mn1 = (sbyte)a.dis.ReadByteAlt();
        sbyte mn2 = (sbyte)a.dis.ReadByteAlt();
        Mob mob = new Mob((int)idx, mb1, mb2, mb3, mb4, mb5, (int)msh, (int)mbt, ml1, mbb, ml2, msh2, msh3, mn1, mn2);
        mob.xSd = mob.x;
        mob.ySd = mob.y;
        mob.isBoss = a.dis.readBool();
        if (AutoRecallSettings.instance == null || AutoRecallSettings.instance.kb_jhj == null || AutoRecallSettings.instance.kb_jhj.value == false)
        {
            MobTemplate tpl = (Mob.arrMobTemplate != null && mob.templateId >= 0 && mob.templateId < Mob.arrMobTemplate.Length) ? Mob.arrMobTemplate[mob.templateId] : null;
            if (tpl != null && tpl.element != 0)
            {
                if (idx % 3 == 0)
                {
                    mob.dir = -1;
                }
                else
                {
                    mob.dir = 1;
                }
                mob.x = mob.x + (10 - idx % 0x14);
            }
            mob.isMobMe = false;
            BigBoss npcEnt = null;
            BigBoss2 charEnt = null;
            BachTuoc mobEnt = null;
            if (mob.templateId == 0x46)
            {
                npcEnt = new BigBoss((int)idx, (short)mob.x, (short)mob.y, 0x46, mob.mp, mob.hpInjure, mob.sys);
            }
            if (mob.templateId == 0x47)
            {
                charEnt = new BigBoss2((int)idx, (short)mob.x, (short)mob.y, 0x47, mob.mp, mob.hpInjure, mob.sys);
            }
            if (mob.templateId == 0x48)
            {
                mobEnt = new BachTuoc((int)idx, (short)mob.x, (short)mob.y, 0x48, mob.mp, mob.hpInjure, 3);
            }
            object entObj;
            if (mob.isBoss)
            {
                entObj = new NewBoss((int)idx, (short)mob.x, (short)mob.y, mob.templateId, mob.mp, mob.hpInjure, mob.sys);
            }
            else if (npcEnt != null)
            {
                entObj = npcEnt;
            }
            else if (charEnt != null)
            {
                entObj = charEnt;
            }
            else if (mobEnt != null)
            {
                entObj = mobEnt;
            }
            else
            {
                entObj = mob;
            }
            GameScr.ll_hqd.Add(entObj);
        }
    }
    if (Char.GetChar().mobMe != null)
    {
        Mob found = GameScr.GetEntityById(Char.GetChar().mobMe.mobId);
        if (found == null)
        {
            Char.GetChar().mobMe.getData();
            Char.GetChar().mobMe.x = Char.GetChar().cx;
            Char.GetChar().mobMe.y = Char.GetChar().cy + -0x28;
            GameScr.ll_hqd.Add(Char.GetChar().mobMe);
        }
    }
    a.dis.ReadByteAlt();
    sbyte cnt3 = (sbyte)a.dis.ReadByteAlt();
    for (int i = 0; i < cnt3; i++)
    {
        sbyte nid = (sbyte)a.dis.ReadByteAlt();
        short nsh1 = a.dis.ReadShort();
        short nsh2 = a.dis.ReadShort();
        sbyte ntype = (sbyte)a.dis.ReadByteAlt();
        short nsh3 = a.dis.ReadShort();
        if (ntype == 6)
        {
            continue;
        }
        bool low = false;
        var curTask = Char.GetChar().taskMaint;
        if (curTask != null)
        {
            if (curTask.id < 7)
            {
                low = true;
            }
            else if (curTask.id == 7 && curTask.type < 2)
            {
                low = true;
            }
            if (low && (ntype == 7 || ntype == 8 || ntype == 9))
            {
                continue;
            }
            if (curTask.id < 6 && ntype == 0x10)
            {
                continue;
            }
        }
        if (ntype == 4)
        {
            MagicTree ce = new MagicTree(i, (int)nid, (int)nsh1, (int)nsh2, 4, (int)nsh3);
            GameScr.getNpcTask().kn_hwk = ce;
            Service svc = (Service)(object)Service.GetInstance();
            svc.updateCaption(2);
            GameScr.ll_hqe.Add(GameScr.getNpcTask().kn_hwk);
            continue;
        }
        Npc npc = new Npc(i, (int)nid, (int)nsh1, (int)nsh2 + 3, (int)ntype, (int)nsh3);
        GameScr.ll_hqe.Add(npc);
    }
    sbyte cnt4 = (sbyte)a.dis.ReadByteAlt();
    for (int i = 0; i < cnt4; i++)
    {
        short ish1 = a.dis.ReadShort();
        short ish2 = a.dis.ReadShort();
        short ish3 = a.dis.ReadShort();
        short ish4 = a.dis.ReadShort();
        int iv = a.dis.ReadInt();
        short extra = 0;
        if (iv == -2)
        {
            extra = a.dis.ReadShort();
        }
        ItemMap cur = new ItemMap(iv, ish1, ish2, (int)ish3, (int)ish4, extra);
        bool dup = false;
        for (int k = 0; k < GameScr.ll_hqa.Size(); k++)
        {
            ItemMap ex = (ItemMap)GameScr.ll_hqa.Get(k);
            if (ex.itemMapID == cur.itemMapID)
            {
                dup = true;
                break;
            }
        }
        if (dup == false)
        {
            if (cur.template != null && CheckServer((int)cur.template.id))
            {
                GameScr.ll_hqa.Add(cur);
                if (ServerScr.instance != null && ((ServerScr)(object)ServerScr.instance).IsItemAllowed((int)cur.template.id))
                {
                    item = cur;
                }
            }
        }
    }
    TileMap.ll_nqw.removeAllElements();
    BgItem.vKeysNew.removeAllElements();
    BackgroudEffect.isFog = false;
    BackgroudEffect.effectTimer = 0;
    EffecMn.vEff.removeAllElements();
    BackgroudEffect.vBgEffect.removeAllElements();
    bool process;
    if (mGraphics.zoomLevel < 2)
    {
        process = false;
    }
    else if (GameCanvas.lowGraphic && TileMap.isVoDaiMap() == false && TileMap.mapID != 0x2d && TileMap.mapID != 0x2e && TileMap.mapID != 0x2f && TileMap.mapID != 0x30 && TileMap.mapID != 0x78 && TileMap.mapID != 0x80 && TileMap.mapID != 0xaa && TileMap.mapID != 0x31)
    {
        process = false;
    }
    else
    {
        process = true;
    }
    if (process == false)
    {
        short dcnt = a.dis.ReadShort();
        for (int i = 0; i < dcnt; i++)
        {
            a.dis.ReadShort();
            a.dis.ReadShort();
            a.dis.ReadShort();
        }
        short dcnt2 = a.dis.ReadShort();
        for (int i = 0; i < dcnt2; i++)
        {
            a.dis.ReadStringAlt();
            a.dis.ReadStringAlt();
        }
    }
    else
    {
        short bcnt = a.dis.ReadShort();
        for (int u = 0; u < bcnt; u++)
        {
            short bid = a.dis.ReadShort();
            short bx = a.dis.ReadShort();
            short by = a.dis.ReadShort();
            if (TileMap.getBIById((int)bid) != null)
            {
                BgItem eff = TileMap.getBIById((int)bid);
                BgItem bg = new BgItem();
                bg.id = (int)bid;
                bg.idImage = eff.idImage;
                bg.dx = eff.dx;
                bg.dy = eff.dy;
                bg.x = (int)TileMap.size * (int)bx;
                bg.y = (int)TileMap.size * (int)by;
                bg.layer = eff.layer;
                if (TileMap.isExistMoreOne((int)bid))
                {
                    bg.trans = (u & 1) * 2;
                    if (TileMap.mapID == 0x2d)
                    {
                        bg.trans = 0;
                    }
                }
                string key = bg.idImage.ToString();
                if (BgItem.imgNew.ContainsKey(key) == false)
                {
                    string path = mGraphics.zoomLevel.ToString() + "bgItem" + bg.idImage.ToString();
                    sbyte[] bytes = StorageUtil.ReadSBytes(path);
                    Image img = null;
                    bool ok = false;
                    if (bytes != null)
                    {
                        bool bad = false;
                        if (BgItem.sbyteArray_fcv != null && bg.idImage >= 0 && bg.idImage < BgItem.sbyteArray_fcv.Length)
                        {
                            if (bytes.Length % 0x7f != (int)BgItem.sbyteArray_fcv[bg.idImage])
                            {
                                bad = true;
                            }
                        }
                        if (bad == false)
                        {
                            img = Image.FromSBytes(bytes, 0, bytes.Length);
                            if (img != null)
                            {
                                ok = true;
                            }
                        }
                    }
                    if (ok == false)
                    {
                        img = Image.FromPixels(new int[1], 1, 1, true);
                        Service svc = (Service)(object)Service.GetInstance();
                        svc.requestImageById(bg.idImage);
                    }
                    BgItem.imgNew.Put(key, img);
                    BgItem.vKeysLast.Add(key);
                }
                if (BgItem.Exists(key) == false)
                {
                    BgItem.vKeysNew.Add(key);
                }
                bg.Load();
                TileMap.ll_nqw.Add(bg);
            }
        }
        for (int i = 0; i < BgItem.vKeysLast.Size(); i++)
        {
            string key = (string)BgItem.vKeysLast.Get(i);
            if (BgItem.Exists(key) == false)
            {
                Image.Release(BgItem.imgNew.get(key) as Image);
                BgItem.imgNew.remove(key);
                string k1 = key + "blend" + 1;
                if (BgItem.imgNew.ContainsKey(k1))
                {
                    Image.Release(BgItem.imgNew.get(k1) as Image);
                    BgItem.imgNew.remove(k1);
                }
                string k3 = key + "blend" + 3;
                if (BgItem.imgNew.ContainsKey(k3))
                {
                    Image.Release(BgItem.imgNew.get(k3) as Image);
                    BgItem.imgNew.remove(k3);
                }
                BgItem.vKeysLast.RemoveAt(i);
                i = i - 1;
            }
        }
        short ecnt = a.dis.ReadShort();
        for (int i = 0; i < ecnt; i++)
        {
            string es1 = a.dis.ReadStringAlt();
            string es2 = a.dis.ReadStringAlt();
            keyValueAction(es1, es2);
        }
    }
        TileMap.bgType = (int)(sbyte)a.dis.ReadByteAlt();
        loadCurrMap((sbyte)a.dis.ReadByteAlt());
    }
    catch (Exception e)
    {
        UnityEngine.Debug.Log(e);
        GameCanvas.instance.doResetToLoginScr(GameCanvas.serverScr);
        ServerListScreen.waitToLogin = true;
        GameCanvas.CloseMenu();
    }
    GameCanvas.isLoading = false;
    if (AutoMapEngine.instance != null) AutoMapEngine.instance.SetMapLoading(false);
    if (AutoController.instance != null)
    {
        AutoController.instance.capsuleBusy = false;
        AutoController.instance.RebuildEntries();
    }
    if (TileMap.mapID == Char.GetChar().planet + 21 && (AutoController.instance == null || !AutoController.instance.stunTargetsActive) && (AutoDailyTaskModule.instance == null || AutoDailyTaskModule.instance.flagEnabled == null || AutoDailyTaskModule.instance.flagEnabled.value == false || AutoDailyTaskModule.instance.currentQuest == null || AutoDailyTaskModule.instance.currentQuest.questType != 3))
    {
        Service.GetInstance().openMenu(-1);
    }
    if (item != null && ServerScr.instance != null)
    {
        ServerScr.instance.processPickupItem(item);
    }
    return;
}

// RVA: 0x358F20 Offset: 0x357B20 VA: 0x10358F20
public void HandleLoadSkill(Message a) {
    try
    {
        try
        {
            sbyte kind = (sbyte)a.dis.ReadByteAlt();
            GameCanvas.debug("SA12", 2);
            Res.outz("---messageSubCommand : " + a.command);
            switch (kind)
            {
                case 0:
                {
                    GameCanvas.debug("SA21", 2);
                    RadarScr.list = new MyVector();
                    GameScr.ll_hpz.removeAllElements();
                    ((AutoController)(object)AutoController.instance).ClearAllData();
                    GameScr.ll_hqa.removeAllElements();
                    GameScr.ll_iet.removeAllElements();
                    Char.vItemTime.removeAllElements();
                    GameScr.loadImg();
                    GameScr.mainChar = Char.GetChar();
                    Char chr = Char.GetChar();
                    chr.cID = a.dis.ReadInt();
                    chr.taskProgress = (int)(sbyte)a.dis.ReadByteAlt();
                    chr.planet = (int)(sbyte)a.dis.ReadByteAlt();
                    chr.headPartId = (int)a.dis.ReadShort();
                    chr.currStrLevel = a.dis.ReadStringAlt();
                    chr.cPk = (sbyte)a.dis.ReadByteAlt();
                    chr.cTypePk = (sbyte)a.dis.ReadByteAlt();
                    chr.cPower = a.dis.ReadLong();
                    chr.applyCharLevelPercent();
                    chr.hpRegen = (int)a.dis.ReadShort();
                    chr.mpRegen = (int)a.dis.ReadShort();
                    sbyte slot = (sbyte)a.dis.ReadByteAlt();
                    chr.nClass = GameScr.nClasss[slot];
                    chr.vSkill.removeAllElements();
                    chr.vSkillFight.removeAllElements();
                    GameScr.getNpcTask().displayHp = chr.cHP;
                    GameScr.getNpcTask().displayMp = chr.cMP;
                    sbyte scnt = (sbyte)a.dis.ReadByteAlt();
                    try
                    {
                    for (int s = 0; s < scnt; s++)
                    {
                        short sid = a.dis.ReadShort();
                        messageSubCommand(SkillRegistry.GetSkill(sid));
                    }
                    }
                    catch (Exception) { }
                    try
                    {
                    GameScr.getNpcTask().refreshTeam();
                    GameScr.getNpcTask().initCanvasHook();
                    chr.xu = a.dis.ReadLong();
                    chr.luongKhoa = a.dis.ReadInt();
                    chr.luong = a.dis.ReadInt();
                    chr.luongStr = Res.formatNumber(chr.xu);
                    chr.luongKhoaStr = mSystem.numberTostring((long)chr.luong);
                    chr.cName = mSystem.numberTostring((long)chr.luongKhoa);
                    sbyte icnt = (sbyte)a.dis.ReadByteAlt();
                    Char.GetChar().arrItemBody = new Item[icnt];
                        Char.GetChar().checkPerformEndMovePointAction();
                        for (int i = 0; i < Char.GetChar().arrItemBody.Length; i++)
                        {
                            short tid = a.dis.ReadShort();
                            if (tid != -1)
                            {
                                ItemTemplate tpl = ItemTemplateRegistry.GetTemplate(tid);
                                sbyte cat = tpl.type;
                                Char.GetChar().arrItemBody[i] = new Item();
                                Char.GetChar().arrItemBody[i].template = tpl;
                                Char.GetChar().arrItemBody[i].quantity = a.dis.ReadInt();
                                Char.GetChar().arrItemBody[i].info = a.dis.ReadStringAlt();
                                Char.GetChar().arrItemBody[i].content = a.dis.ReadStringAlt();
                                Char.GetChar().arrItemBody[i].indexUI = i;
                                sbyte ocnt = (sbyte)a.dis.ReadByteAlt();
                                if (ocnt != 0)
                                {
                                    Char.GetChar().arrItemBody[i].itemOption = new ItemOption[ocnt];
                                    int j = 0;
                                    while (j < Char.GetChar().arrItemBody[i].itemOption.Length)
                                    {
                                        ItemOption opt = ParseResult(a);
                                        if (opt != null)
                                        {
                                            Char.GetChar().arrItemBody[i].itemOption[j] = opt;
                                        }
                                        j = j + 1;
                                    }
                                }
                                if (cat == 0)
                                {
                                    Char.GetChar().legPartId = (int)Char.GetChar().arrItemBody[i].template.part;
                                    Res.outz("toi day =======================================" + Char.GetChar().legPartId);
                                }
                                else if (cat == 1)
                                {
                                    Char.GetChar().bodyPartId = (int)Char.GetChar().arrItemBody[i].template.part;
                                    Res.outz("toi day =======================================" + Char.GetChar().bodyPartId);
                                }
                            }
                        }
                    Char.GetChar().checkDelayFallIfTooHigh();
                    sbyte bagCnt = (sbyte)a.dis.ReadByteAlt();
                    Char.GetChar().arrItemBag = new Item[bagCnt];
                    GameScr.potionCount = 0;
                    for (int i = 0; i < Char.GetChar().arrItemBag.Length; i++)
                    {
                        short tid = a.dis.ReadShort();
                        if (tid != -1)
                        {
                            ItemTemplate tpl = ItemTemplateRegistry.GetTemplate(tid);
                            Char.GetChar().arrItemBag[i] = new Item();
                            Char.GetChar().arrItemBag[i].template = tpl;
                            Char.GetChar().arrItemBag[i].quantity = a.dis.ReadInt();
                            Char.GetChar().arrItemBag[i].info = a.dis.ReadStringAlt();
                            Char.GetChar().arrItemBag[i].content = a.dis.ReadStringAlt();
                            Char.GetChar().arrItemBag[i].indexUI = i;
                            sbyte ocnt = (sbyte)a.dis.ReadByteAlt();
                            if (ocnt != 0)
                            {
                                Char.GetChar().arrItemBag[i].itemOption = new ItemOption[ocnt];
                                int j = 0;
                                while (j < Char.GetChar().arrItemBag[i].itemOption.Length)
                                {
                                    ItemOption opt = ParseResult(a);
                                    if (opt != null)
                                    {
                                        Char.GetChar().arrItemBag[i].itemOption[j] = opt;
                                        Char.GetChar().arrItemBag[i].getCompare();
                                    }
                                    j = j + 1;
                                }
                            }
                            if (Char.GetChar().arrItemBag[i].template.type == 6)
                            {
                                GameScr.potionCount = GameScr.potionCount + Char.GetChar().arrItemBag[i].quantity;
                            }
                        }
                    }
                    sbyte boxCnt = (sbyte)a.dis.ReadByteAlt();
                    Char.GetChar().arrItemBox = new Item[boxCnt];
                    GameCanvas.panel.hasUse = 0;
                    for (int i = 0; i < Char.GetChar().arrItemBox.Length; i++)
                    {
                        short tid = a.dis.ReadShort();
                        if (tid != -1)
                        {
                            ItemTemplate tpl = ItemTemplateRegistry.GetTemplate(tid);
                            Char.GetChar().arrItemBox[i] = new Item();
                            Char.GetChar().arrItemBox[i].template = tpl;
                            Char.GetChar().arrItemBox[i].quantity = a.dis.ReadInt();
                            Char.GetChar().arrItemBox[i].info = a.dis.ReadStringAlt();
                            Char.GetChar().arrItemBox[i].content = a.dis.ReadStringAlt();
                            Char.GetChar().arrItemBox[i].indexUI = i;
                            sbyte ocnt = (sbyte)a.dis.ReadByteAlt();
                            if (ocnt != 0)
                            {
                                Char.GetChar().arrItemBox[i].itemOption = new ItemOption[ocnt];
                                int j = 0;
                                while (j < Char.GetChar().arrItemBox[i].itemOption.Length)
                                {
                                    ItemOption opt = ParseResult(a);
                                    if (opt != null)
                                    {
                                        Char.GetChar().arrItemBox[i].itemOption[j] = opt;
                                        Char.GetChar().arrItemBox[i].getCompare();
                                    }
                                    j = j + 1;
                                }
                            }
                            GameCanvas.panel.hasUse++;
                        }
                    }
                    chr.status = 4;
                    GameScr.reservedFlagB = StorageUtil.ReadInt(string.Concat(chr.currStrLevel, "vci")) >= 1;
                    // Dense region 0x1035AC7B-0x1035B0F0 (decoded 2026-11-08, Rizin): consumes 4N+9 bytes.
                    short numHead = a.dis.ReadShort();
                    Char.shortArray_fol = new short[numHead];
                    Char.shortArray_fom = new short[numHead];
                    for (int i = 0; i < numHead; i++)
                    {
                        Char.shortArray_fol[i] = a.dis.ReadShort();
                        Char.shortArray_fom[i] = a.dis.ReadShort();
                    }
                    for (int j = 0; j < GameScr.ds_hvx.intGrid_ikg.Length; j++)
                    {
                        GameScr.ds_hvx.intGrid_ikg[j] = new int[3];
                    }
                    GameScr.ds_hvx.intGrid_ikg[Char.GetChar().planet][0] = a.dis.ReadShort();
                    GameScr.ds_hvx.intGrid_ikg[Char.GetChar().planet][1] = a.dis.ReadShort();
                    GameScr.ds_hvx.intGrid_ikg[Char.GetChar().planet][2] = a.dis.ReadShort();
                    Char.GetChar().isMoving = a.dis.ReadByte() == 1;
                    Res.outz(string.Concat("NHAP THE= ", Char.GetChar().isMoving.ToString()));
                    GameScr.deltaTime = mSystem.CurrentTimeMillis() - (long)a.dis.ReadInt() * 1000;
                    GameScr.mabuPercent = a.dis.ReadByte();
                    Service.GetInstance().clanImage((sbyte)Char.GetChar().planet);
                    Char.GetChar().setItemEffId = a.dis.ReadShort();
                    Char.GetChar().hatBehindId = a.dis.readSByte();
                    Char.GetChar().ngangEffId = a.dis.ReadShort();
                    }
                    catch (Exception) { }
                    AutoController.instance.LoadGreetingConfig();
                    return;
                }
                case 1:
                {
                    GameCanvas.debug("SA13", 2);
                    sbyte slot = (sbyte)a.dis.ReadByteAlt();
                    if (GameScr.nClasss != null && slot >= 0 && slot < GameScr.nClasss.Length)
                    {
                        Char.GetChar().nClass = GameScr.nClasss[slot];
                    }
                    Char.GetChar().expPercent = a.dis.ReadLong();
                    Char.GetChar().vSkill.removeAllElements();
                    Char.GetChar().vSkillFight.removeAllElements();
                    Char.GetChar().myskill = null;
                    break;
                }
                case 2:
                {
                    GameCanvas.debug("SA14", 2);
                    a.flag = true;
                    Char chr = Char.GetChar();
                    if (chr.status != 0xe && chr.status != 5)
                    {
                        chr.cHP = chr.cMaxHP;
                        chr.cMP = chr.cMaxMP;
                    }
                    NotifyHandlers.notifyHookA(" ME_LOAD_SKILL");
                    chr.vSkill.removeAllElements();
                    chr.vSkillFight.removeAllElements();
                    sbyte scnt = (sbyte)a.dis.ReadByteAlt();
                    for (int s = 0; s < scnt; s++)
                    {
                        short sid = a.dis.ReadShort();
                        messageSubCommand(SkillRegistry.GetSkill(sid));
                    }
                    GameScr.getNpcTask().refreshTeam();
                    if (GameScr.featureFlag10)
                    {
                        GameScr.chatVipIndex = -1;
                        GameScr.getNpcTask().center = null;
                        GameScr.getNpcTask().left = null;
                    }
                    break;
                }
                case 3:
                case 16:
                case 17:
                case 18:
                case 20:
                case 22:
                case 24:
                case 25:
                case 26:
                case 27:
                case 28:
                case 29:
                case 30:
                case 31:
                case 32:
                case 33:
                case 34:
                    break;
                case 4:
                {
                    GameCanvas.debug("SA23", 2);
                    a.flag = true;
                    TrainSessionTracker.ApplyGoldSync(Char.GetChar(), a.dis.ReadLong());
                    Char.GetChar().luong = a.dis.ReadInt();
                    Char.GetChar().cHP = a.dis.ReadLong();
                    Char.GetChar().cMP = a.dis.ReadLong();
                    Char.GetChar().luongKhoa = a.dis.ReadInt();
                    Char.GetChar().luongStr = Res.FormatLong(Char.GetChar().xu);
                    Char.GetChar().luongKhoaStr = mSystem.numberTostring((long)Char.GetChar().luong);
                    Char.GetChar().cName = mSystem.numberTostring((long)Char.GetChar().luongKhoa);
                    break;
                }
                case 5:
                {
                    GameCanvas.debug("SA24", 2);
                    a.flag = true;
                    long oldVal = Char.GetChar().cHP;
                    Char.GetChar().cHP = a.dis.ReadLong();
                    if ((ulong)oldVal < (ulong)Char.GetChar().cHP)
                    {
                        if (Char.GetChar().cTypePk != 4)
                        {
                            string msg = "+" + NinjaUtil.getDate2(Char.GetChar().cHP - oldVal) + " " + mResources.HP;
                            GameScr.addFlyText(msg, Char.GetChar().cx, (Char.GetChar().cy - Char.GetChar().ch) + -0x14, 0, -1, mFont.HP);
                            SoundMn.GetInstance().stopFly();
                            if (Char.GetChar().petFollow != null)
                            {
                                if (Char.GetChar().petFollow.imageId == 0x138b)
                                {
                                    int dx = 10;
                                    if (Char.GetChar().petFollow.dir != 1)
                                    {
                                        dx = -10;
                                    }
                                    MonsterDart.addMonsterDart(Char.GetChar().petFollow.x + dx, Char.GetChar().petFollow.y + 10, true, -1L, -1L, Char.GetChar(), 0x1d);
                                }
                            }
                        }
                    }
                    else if ((ulong)Char.GetChar().cHP < (ulong)oldVal)
                    {
                        string msg = "-" + NinjaUtil.getDate2(oldVal - Char.GetChar().cHP) + " " + mResources.HP;
                        GameScr.addFlyText(msg, Char.GetChar().cx, (Char.GetChar().cy - Char.GetChar().ch) + -0x14, 0, -1, mFont.HP);
                    }
                    GameScr.getNpcTask().displayHp = Char.GetChar().cHP;
                    break;
                }
                case 6:
                {
                    GameCanvas.debug("SA25", 2);
                    if (Char.GetChar().status != 0xe && Char.GetChar().status != 5)
                    {
                        a.flag = true;
                        long oldVal = Char.GetChar().cMP;
                        Char.GetChar().cMP = a.dis.ReadLong();
                        if ((ulong)oldVal < (ulong)Char.GetChar().cMP)
                        {
                            string msg = "+" + NinjaUtil.getDate2(Char.GetChar().cMP - oldVal) + " " + mResources.KI;
                            GameScr.addFlyText(msg, Char.GetChar().cx, (Char.GetChar().cy - Char.GetChar().ch) + -0x17, 0, -2, mFont.MP);
                            SoundMn.GetInstance().stopFly();
                            if (Char.GetChar().petFollow != null && Char.GetChar().petFollow.imageId == 0x1389)
                            {
                                int dx = 10;
                                if (Char.GetChar().petFollow.dir != 1)
                                {
                                    dx = -10;
                                }
                                MonsterDart.addMonsterDart(Char.GetChar().petFollow.x + dx, Char.GetChar().petFollow.y + 10, true, -1L, -1L, Char.GetChar(), 0x1d);
                            }
                        }
                        if ((ulong)Char.GetChar().cMP < (ulong)oldVal)
                        {
                            string msg = "-" + NinjaUtil.getDate2(oldVal - Char.GetChar().cMP) + " " + mResources.KI;
                            GameScr.addFlyText(msg, Char.GetChar().cx, (Char.GetChar().cy - Char.GetChar().ch) + -0x17, 0, -2, mFont.MP);
                        }
                        Res.outz("curr MP= " + Char.GetChar().cMP);
                        GameScr.getNpcTask().displayMp = Char.GetChar().cMP;
                    }
                    break;
                }
                case 7:
                {
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        int v = a.dis.ReadInt();
                        c.clanId = v;
                        if (v == -2)
                        {
                            c.isCopy = true;
                        }
                        readCharInfo(c, a);
                        try
                        {
                            c.setItemEffId = (int)a.dis.ReadShort();
                            c.hatBehindId = (int)a.dis.readSByte();
                            c.ngangEffId = a.dis.ReadShort();
                            if (c.modPartId < 0xc9)
                            {
                                c.refreshFrameEffect(0, 0xc9);
                            }
                            else
                            {
                                Effect eff = new Effect(c.modPartId, c, 2, -1, 10, 1);
                                eff.typeEff = 5;
                                c.AddEffect(eff);
                            }
                        }
                        catch (Exception) { }
                    }
                    break;
                }
                case 8:
                {
                    GameCanvas.debug("SA26", 2);
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        c.baseSpeed = (int)(sbyte)a.dis.ReadByteAlt();
                    }
                    break;
                }
                case 9:
                {
                    GameCanvas.debug("SA27", 2);
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        a.flag = true;
                        c.cHP = a.dis.ReadLong();
                        c.cMaxHP = a.dis.ReadLong();
                    }
                    break;
                }
                case 10:
                {
                    GameCanvas.debug("SA28", 2);
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        a.flag = true;
                        c.cHP = a.dis.ReadLong();
                        c.cMaxHP = a.dis.ReadLong();
                        c.hpRegen = (int)a.dis.ReadShort();
                        c.mpRegen = (int)a.dis.ReadShort();
                        short v = a.dis.ReadShort();
                        c.performTimer = (int)v;
                        if (v == -1)
                        {
                            c.updateCharStand();
                        }
                    }
                    break;
                }
                case 11:
                {
                    GameCanvas.debug("SA29", 2);
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        a.flag = true;
                        c.cHP = a.dis.ReadLong();
                        c.cMaxHP = a.dis.ReadLong();
                        c.hpRegen = (int)a.dis.ReadShort();
                        c.mpRegen = (int)a.dis.ReadShort();
                        short v = a.dis.ReadShort();
                        c.legPartId = (int)v;
                        if (v == -1)
                        {
                            c.updateSkillPaint();
                        }
                    }
                    break;
                }
                case 12:
                {
                    GameCanvas.debug("SA30", 2);
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        a.flag = true;
                        c.cHP = a.dis.ReadLong();
                        c.cMaxHP = a.dis.ReadLong();
                        c.hpRegen = (int)a.dis.ReadShort();
                        c.mpRegen = (int)a.dis.ReadShort();
                        short v = a.dis.ReadShort();
                        c.bodyPartId = (int)v;
                        if (v == -1)
                        {
                            c.setMountIsStart();
                        }
                    }
                    break;
                }
                case 13:
                {
                    GameCanvas.debug("SA31", 2);
                    int id = a.dis.ReadInt();
                    Char c;
                    if (id == Char.GetChar().cID)
                    {
                        c = Char.GetChar();
                    }
                    else
                    {
                        c = GameScr.GetCharById(id);
                    }
                    if (c != null)
                    {
                        a.flag = true;
                        c.cHP = a.dis.ReadLong();
                        c.cMaxHP = a.dis.ReadLong();
                        c.hpRegen = (int)a.dis.ReadShort();
                        c.mpRegen = (int)a.dis.ReadShort();
                    }
                    break;
                }
                case 14:
                {
                    GameCanvas.debug("SA32", 2);
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        a.flag = true;
                        c.cHP = a.dis.ReadLong();
                        sbyte b = (sbyte)a.dis.ReadByteAlt();
                        Res.outz("player load hp type= " + b);
                        if (b == 1)
                        {
                            ServerEffect.SpawnOnEntityAlt(0xb, c, 5);
                            ServerEffect.SpawnOnEntityAlt(0x68, c, 4);
                        }
                        if (b == 2)
                        {
                            c.updateCharAutoJump();
                        }
                        try
                        {
                            c.cMaxHP = a.dis.ReadLong();
                        }
                        catch (Exception)
                        {
                        }
                    }
                    break;
                }
                case 15:
                {
                    GameCanvas.debug("SA33", 2);
                    int id = a.dis.ReadInt();
                    Char c = GameScr.GetCharById(id);
                    if (c != null)
                    {
                        a.flag = true;
                        c.cHP = a.dis.ReadLong();
                        c.cMaxHP = a.dis.ReadLong();
                        c.cx = (int)a.dis.ReadShort();
                        c.cy = (int)a.dis.ReadShort();
                        c.status = 1;
                        c.destY = 3;
                        c.monkeyEndTime = TimeUtils.GetCurrentTimeMillis() + 5000;
                        ServerEffect.SpawnOnEntityAlt(0x6d, c, 2);
                    }
                    break;
                }
                case 19:
                {
                    GameCanvas.debug("SA17", 2);
                    Char.GetChar().setAutoJump();
                    break;
                }
                case 21:
                {
                    GameCanvas.debug("SA19", 2);
                    int v = a.dis.ReadInt();
                    Char.GetChar().xuInBox -= v;
                    Char.GetChar().xu += (long)v;
                    Char.GetChar().luongStr = mSystem.numberTostring(Char.GetChar().xu);
                    break;
                }
                case 23:
                {
                    short sid = a.dis.ReadShort();
                    Skill sk = SkillRegistry.GetSkill(sid);
                    if (sk != null)
                    {
                        messageSubCommand(sk);
                        if (sid != 0 && sid != 0xe && sid != 0x1c && sk.template != null && GameScr.ds_hvx != null)
                        {
                            GameScr.ds_hvx.HandleSystemMessage(mResources.LEARN_SKILL + " " + sk.template.name, 0);
                        }
                    }
                    break;
                }
                case 35:
                {
                    GameCanvas.debug("SY3", 2);
                    int id = a.dis.ReadInt();
                    Res.outz("CID = " + id);
                    if (TileMap.mapID == 0x82)
                    {
                        GameScr.getNpcTask().resetVsTimer();
                    }
                    Char chr = Char.GetChar();
                    if (id == chr.cID)
                    {
                        chr.cTypePk = (sbyte)a.dis.ReadByteAlt();
                        Res.outz("type pk= " + chr.cTypePk);
                        if (GameScr.getNpcTask().isBagFull())
                        {
                            if (chr.cTypePk != 0)
                            {
                                GameScr.getNpcTask().resetVsTimer();
                            }
                        }
                        chr.npcFocus = null;
                        if (!GameScr.getNpcTask().isMobAttackable(chr.mobFocus))
                        {
                            chr.mobFocus = null;
                        }
                        chr.itemFocus = null;
                    }
                    else
                    {
                        Char c = GameScr.GetCharById(id);
                        if (c != null)
                        {
                            c.cTypePk = (sbyte)a.dis.ReadByteAlt();
                            Res.outz("type pk= " + c.cTypePk);
                            if (c.IsFocus())
                            {
                                Char.GetChar().charFocus = c;
                            }
                        }
                    }
                    for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
                    {
                        Char e = GameScr.GetCharById(i);
                        if (e != null && e.cTypePk != 0 && e.cTypePk == Char.GetChar().cTypePk)
                        {
                            Char chr2 = Char.GetChar();
                            if (!chr2.mobFocus.isMobMe)
                            {
                                chr2.mobFocus = null;
                            }
                            chr2.npcFocus = null;
                            chr2.itemFocus = null;
                            break;
                        }
                    }
                    Res.outz("update type pk= ");
                    break;
                }
                default:
                {
                    if (kind == 61)
                    {
                        string s = a.dis.ReadStringAlt();
                        int len = a.dis.ReadInt();
                        sbyte[] data = new sbyte[len];
                        a.dis.ReadBytes(ref data);
                        if (data.Length == 0)
                        {
                            data = null;
                        }
                        if (string.Equals(s, "KSkill"))
                        {
                            GameScr.getNpcTask().onKSkill(data);
                        }
                        else if (string.Equals(s, "OSkill"))
                        {
                            GameScr.getNpcTask().onOSkill(data);
                        }
                        else if (string.Equals(s, "CSkill"))
                        {
                            GameScr.getNpcTask().GetCurrentSkill(data);
                        }
                    }
                    else if (kind == 62)
                    {
                        Res.outz("ME UPDATE SKILL");
                        HandleSkills(a);
                    }
                    else if (kind == 63)
                    {
                        sbyte cnt = (sbyte)a.dis.ReadByteAlt();
                        if (cnt > 0)
                        {
                            Panel gs = (Panel)(object)GameCanvas.panel;
                            gs.vPlayerMenu_id.removeAllElements();
                            TopNotifyBanner.Start();
                            MyVector cmds = gs.vPlayerMenu;
                            for (int i = 0; i < cnt; i++)
                            {
                                string s1 = a.dis.ReadStringAlt();
                                string s2 = a.dis.ReadStringAlt();
                                short val = a.dis.ReadShort();
                                gs.vPlayerMenu_id.Add(val.ToString());
                                Char.GetChar().charFocus.focusEditValue = (int)val;
                                Command cmd = new Command();
                                cmd.isPlaySoundButton = true;
                                cmd.w = mScreen.cmdW;
                                cmd.h = mScreen.cmdH;
                                cmd.caption2 = string.Empty;
                                cmd.caption = s1;
                                cmd.idAction = 0x2b6b;
                                cmd.p = Char.GetChar().charFocus;
                                cmd.OnRelease();
                                cmd.caption2 = s2;
                                cmds.Add(cmd);
                            }
                            TopNotifyBanner.Stop();
                            gs.updateKeyPlayerMenu();
                        }
                    }
                    break;
                }
            }
        }
        catch (Exception e) { UnityEngine.Debug.LogException(e); }
    }
    finally
    {
        if (a != null)
        {
            a.cleanup();
        }
    }
}

// RVA: 0x353220 Offset: 0x351E20 VA: 0x10353220
public void readPhuBan_CHIENTRUONGNAMEK(Message a, int b) {
    try
    {
    ClanMessage info = new ClanMessage();
    sbyte kind = (sbyte)a.dis.ReadByteAlt();
    info.type = (int)kind;
    info.id = a.dis.ReadInt();
    info.playerId = a.dis.ReadInt();
    info.playerName = a.dis.ReadStringAlt();
    info.role = (sbyte)a.dis.ReadByteAlt();
    int raw = a.dis.ReadInt();
    bool flag = false;
    info.time = raw + 1000000000;
    GameScr.hasNewNotice = false;
    if (kind == 0)
    {
        string str = a.dis.ReadStringAlt();
        GameScr.hasNewNotice = true;
        int w = mFont.tahoma_7.GetTextWidth(str);
        if (Panel.WIDTH_PANEL + -0x3c < w)
        {
            info.stringArray_gdn = mFont.tahoma_7.WrapText(str, Panel.WIDTH_PANEL + -10);
        }
        else
        {
            info.stringArray_gdn = new string[1];
            info.stringArray_gdn[0] = str;
        }
        info.color = (sbyte)a.dis.ReadByteAlt();
    }
    else if (kind == 1)
    {
        info.recieve = (sbyte)a.dis.ReadByteAlt();
        info.maxCap = (sbyte)a.dis.ReadByteAlt();
        sbyte bv = (sbyte)a.dis.ReadByteAlt();
        flag = bv == 1;
        if (flag)
        {
            GameScr.hasNewNotice = true;
        }
        Char chr = Char.GetChar();
        if (info.playerId != chr.cID)
        {
            if (info.recieve < info.maxCap)
            {
                info.stringArray_gdt = new string[1];
                info.stringArray_gdt[0] = mResources.donate;
            }
            else
            {
                info.stringArray_gdt = null;
            }
        }
        Panel scr = (Panel)(object)GameCanvas.panel;
        if (scr.cp != null)
        {
            scr.updateReceiveInfo(info.recieve, info.maxCap);
        }
    }
    else if (kind == 2)
    {
        Char chr = Char.GetChar();
        if (chr.role == 0)
        {
            GameScr.hasNewNotice = true;
            info.stringArray_gdt = new string[2];
            info.stringArray_gdt[0] = mResources.CANCEL;
            info.stringArray_gdt[1] = mResources.receive;
        }
    }
    bool clear;
    if ((object)GameCanvas.currentScreen == (object)GameScr.instance)
    {
        Char chr = Char.GetChar();
        if (info.playerId == chr.cID)
        {
            clear = true;
        }
        else
        {
            Panel scr = (Panel)(object)GameCanvas.panel;
            clear = (scr.isShow != false) && (scr.type == 0) && (scr.currentTabIndex == 3);
        }
    }
    else
    {
        clear = true;
    }
    if (clear)
    {
        GameScr.hasNewNotice = false;
    }
    ClanMessage.Create(info, b, flag);
    }
    catch (Exception e)
    {
        UnityEngine.Debug.LogException(e, null);
    }
}

// RVA: 0x3527E0 Offset: 0x3513E0 VA: 0x103527E0
private void read_cmdExtra(myReader a) {
    GameScr.vcMap = (sbyte)a.ReadByteAlt();
    short count = a.ReadShort();
    TileMap.stringArray_nqx = new string[count];
    int i = 0;
    while (i < TileMap.stringArray_nqx.Length)
    {
        TileMap.stringArray_nqx[i] = a.ReadStringAlt();
        i = i + 1;
    }
    sbyte count2 = (sbyte)a.ReadByteAlt();
    Npc.arrNpcTemplate = new NpcTemplate[count2];
    sbyte d = 0;
    while (d < Npc.arrNpcTemplate.Length)
    {
        NpcTemplate data = new NpcTemplate();
        Npc.arrNpcTemplate[d] = data;
        data.npcTemplateId = (int)d;
        data.name = a.ReadStringAlt();
        data.headId = (int)a.ReadShort();
        data.bodyId = (int)a.ReadShort();
        data.legId = (int)a.ReadShort();
        sbyte rows = (sbyte)a.ReadByteAlt();
        data.lines_lvq = new string[rows][];
        int j = 0;
        while (j < data.lines_lvq.Length)
        {
            sbyte cols = (sbyte)a.ReadByteAlt();
            string[] line = new string[cols];
            data.lines_lvq[j] = line;
            int k = 0;
            while (k < line.Length)
            {
                line[k] = a.ReadStringAlt();
                k = k + 1;
            }
            j = j + 1;
        }
        d = (sbyte)(d + 1);
    }
    short count3 = a.ReadShort();
    Mob.arrMobTemplate = new MobTemplate[count3];
    int m = 0;
    while (m < Mob.arrMobTemplate.Length)
    {
        MobTemplate info = new MobTemplate();
        Mob.arrMobTemplate[m] = info;
        info.mobTemplateId = m;
        info.element = (sbyte)a.ReadByteAlt();
        info.name = a.ReadStringAlt();
        info.hp = a.ReadLong();
        info.rangeMove = (sbyte)a.ReadByteAlt();
        info.speed = (sbyte)a.ReadByteAlt();
        info.dartType = (sbyte)a.ReadByteAlt();
        m = m + 1;
    }
}

// RVA: 0x362BF0 Offset: 0x3617F0 VA: 0x10362BF0
public void read_cmdExtraBig(Message a) {
    try
    {
        if (a.dis.ReadByteAlt() == 0)
        {
            loadItemNew(a.dis, 1, true);
        }
    }
    catch (Exception) { }
}
}


