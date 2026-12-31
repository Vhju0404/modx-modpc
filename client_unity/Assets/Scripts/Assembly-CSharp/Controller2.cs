// StaticMessageHandlers — MOD X - H TEAM (ModX_Game).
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


public class Controller2
{
// Methods

// RVA: 0x3695B0 Offset: 0x3681B0 VA: 0x103695B0
private static void HandleSub(Message a, int b) {
    try
    {
    myReader reader = a.dis;
    sbyte templateId = (sbyte)reader.ReadByteAlt();
    NewBoss mob = Mob.GetTemplate(templateId);
    if (mob != null)
    {
        if (b == 10)
        {
            short sv1 = reader.ReadShort();
            short sv2 = reader.ReadShort();
            mob.move(sv1, sv2);
            return;
        }
        if ((uint)(b - 0xb) < 10u)
        {
            sbyte count = (sbyte)reader.ReadByteAlt();
            Char[] chars = new Char[count];
            long[] dmgs = new long[count];
            for (int i = 0; i < count; i++)
            {
                int cid = reader.ReadInt();
                Char self = Char.GetChar();
                Char target;
                if (cid == self.cID)
                {
                    target = Char.GetChar();
                }
                else
                {
                    target = GameScr.GetCharById(cid);
                }
                chars[i] = target;
                long dmg = reader.ReadLong();
                dmgs[i] = dmg;
                if (chars[i] != null)
                {
                    chars[i].ApplyDamage(dmgs[i], 0L, false, false);
                }
            }
            sbyte last = (sbyte)reader.ReadByteAlt();
            a.flag = true;
            mob.SetTargets(chars, dmgs, (sbyte)(b - 10), last);
        }
        if (b == 0x15)
        {
            mob.xTo = (int)reader.ReadShort();
            mob.yTo = (int)reader.ReadShort();
            mob.updateInjure();
            return;
        }
        if (b == 0x17)
        {
            mob.setFly();
            return;
        }
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x362CC0 Offset: 0x3618C0 VA: 0x10362CC0
public static void HandleConsignment(Message a) {
    try
    {
    myReader reader = a.dis;
    sbyte cmd = a.command;
    switch (cmd)
    {
        case 0x30:
        {
            sbyte b = (sbyte)reader.ReadByteAlt();
            ServerListScreen.SetConnected((int)b, false);
            if (GameCanvas.instance != null)
            {
                GameCanvas.instance.doResetToLoginScr((ServerListScreen)(object)GameCanvas.serverScr);
                Socks5Session session = (Socks5Session)(object)Socks5Session.GetInstance();
                if (session != null)
                {
                    session.Close();
                    GameCanvas.CloseMenu();
                    ServerListScreen.waitToLogin = true;
                }
            }
            return;
        }
        case 0x31:
        case 0x32:
        {
            return;
        }
        case 0x33:
        {
            int id = reader.ReadInt();
            Char ch = GameScr.GetCharById(id);
            Mabu mabu = ch as Mabu;
            sbyte b1 = (sbyte)reader.ReadByteAlt();
            uint ms1 = (uint)(reader.ReadShort() & 0xffff);
            uint ms2 = (uint)(reader.ReadShort() & 0xffff);
            sbyte count = (sbyte)reader.ReadByteAlt();
            Char[] chars = new Char[count];
            long[] dmgs = new long[count];
            for (int i = 0; i < count; i++)
            {
                int cid = reader.ReadInt();
                Res.outz("char ID=" + cid);
                Char self = Char.GetChar();
                Char target;
                if (cid == self.cID)
                {
                    target = Char.GetChar();
                }
                else
                {
                    target = GameScr.GetCharById(cid);
                }
                chars[i] = target;
                dmgs[i] = reader.ReadLong();
            }
            if (mabu != null)
            {
                mabu.InitFromData(b1, (short)ms1, (short)ms2, chars, dmgs);
            }
            return;
        }
        case 0x34:
        {
            sbyte sub = (sbyte)reader.ReadByteAlt();
            if (sub == 1)
            {
                int id = reader.ReadInt();
                Char self = Char.GetChar();
                
                Char target;
                if (id == self.cID)
                {
                    Char.GetChar().hideShadow = true;
                    Char.GetChar().cx = (int)reader.ReadShort();
                    Char.GetChar().cy = (int)reader.ReadShort();
                }
                else
                {
                    target = GameScr.GetCharById(id);
                    if (target != null)
                    {
                        target.hideShadow = true;
                        target.cx = (int)reader.ReadShort();
                        target.cy = (int)reader.ReadShort();
                    }
                }
                sub = 1;
            }
            if (sub == 0)
            {
                int id = reader.ReadInt();
                Char self = Char.GetChar();
                
                Char target;
                if (id == self.cID)
                {
                    target = Char.GetChar();
                    
                    target.hideShadow = false;
                }
                else
                {
                    target = GameScr.GetCharById(id);
                    if (target != null)
                    {
                        target.hideShadow = false;
                    }
                }
                sub = 0;
            }
            if (sub == 2)
            {
                int id1 = reader.ReadInt();
                int hp = reader.ReadInt();
                Mabu mabu = GameScr.GetCharById(id1) as Mabu;
                if (mabu != null)
                {
                    mabu.eat(hp);
                }
                return;
            }
            if (sub != 3)
            {
                return;
            }
            GameScr.typeActive = (sbyte)reader.ReadByteAlt();
            return;
        }
        case 0x5d:
        {
            string str = reader.ReadStringAlt();
            str = Res.changeString(str);
            GameScr canvas = GameScr.getNpcTask();
            if (canvas != null)
            {
                canvas.showScrollingAnnouncement(str);
            }
            return;
        }
        case 0x71:
        {
            int b1 = 0;
            int b2 = 0;
            int s1 = 0;
            int s2 = 0;
            int s3 = 0;
            int s4 = -1;
            try
            {
                b1 = (sbyte)reader.ReadByteAlt();
                b2 = (sbyte)reader.ReadByteAlt();
                s1 = reader.ReadShort();
                s2 = (ushort)reader.ReadShort();
                s3 = (ushort)reader.ReadShort();
                s4 = (ushort)reader.ReadShort();
            }
            catch (System.Exception)
            {
            }
            Effect eff = new Effect(s1, (short)s2, (short)s3, b2, b1, (short)s4);
            EffecMn.addEff(eff);
            return;
        }
        case 0x72:
        {
            try
            {
                reader.ReadStringAlt();
                mSystem.curINAPP = (sbyte)reader.ReadByteAlt();
                mSystem.maxINAPP = (sbyte)reader.ReadByteAlt();
            }
            catch (Exception)
            {
                return;
            }
            return;
        }
        case 0x79:
        {
            mSystem.publicID = reader.ReadStringAlt();
            mSystem.strAdmob = reader.ReadStringAlt();
            Res.outz("SHOW AD public ID= " + mSystem.publicID);
            mSystem.createAdmob();
            return;
        }
        case 0x7a:
        {
            LoginScr.timeLogin = reader.ReadShort();
            Res.outz("second login = " + LoginScr.timeLogin);
            long now = mSystem.CurrentTimeMillis();
            LoginScr.lastTimeLogin = now;
            LoginScr.currTimeLogin = now;
            GameCanvas.CloseMenu();
            return;
        }
        case 0x7b:
        {
            Res.outz("SET POSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSss");
            int id = reader.ReadInt();
            uint px = (uint)(reader.ReadShort() & 0xffff);
            uint py = (uint)(reader.ReadShort() & 0xffff);
            sbyte flag = (sbyte)reader.ReadByteAlt();
            Char self = Char.GetChar();
            
            Char target;
            if (id == self.cID)
            {
                target = Char.GetChar();
            }
            else
            {
                target = GameScr.GetCharById(id);
            }
            if (target == null)
            {
                return;
            }
            int effId = 0x3c;
            if (flag != 0)
            {
                effId = 0xad;
            }
            ServerEffect.SpawnOnEntityAlt(effId, target, 1);
            target.setPos((short)px, (short)py, flag);
            return;
        }
        case 0x7c:
        {
            short npcId = reader.ReadShort();
            string text = reader.ReadStringAlt();
            Res.outz("noi chuyen = " + text + "npc ID= " + npcId);
            Npc npc = GameScr.GetFont(npcId);
            if (npc == null)
            {
                return;
            }
            npc.SetChatInfo(text);
            return;
        }
        case 0x7d:
        {
            sbyte dir = (sbyte)reader.ReadByteAlt();
            int id = reader.ReadInt();
            Char self = Char.GetChar();
            
            Char target;
            if (id == self.cID)
            {
                target = Char.GetChar();
                target.SetDir(dir);
                return;
            }
            target = GameScr.GetCharById(id);
            if (target == null)
            {
                return;
            }
            target.SetDir(dir);
            return;
        }
        case 0x7f:
        {
            readLuckyRound(a);
            return;
        }
        case 100:
        {
            sbyte kind = (sbyte)reader.ReadByteAlt();
            sbyte idx = (sbyte)reader.ReadByteAlt();
            Item item = null;
            if (kind == 0)
            {
                Item[] body = Char.GetChar().arrItemBody;
                if (body != null && idx >= 0 && idx < body.Length)
                {
                    item = body[(int)idx];
                }
            }
            else if (kind == 1)
            {
                Item[] bag = Char.GetChar().arrItemBag;
                if (bag != null && idx >= 0 && idx < bag.Length)
                {
                    item = bag[(int)idx];
                }
            }
            short tid = reader.ReadShort();
            if (tid == -1)
            {
                return;
            }
            ItemTemplate tpl = ItemTemplateRegistry.GetTemplate(tid);
            if (item != null)
            {
                item.template = tpl;
                item.quantity = reader.ReadInt();
                item.info = reader.ReadStringAlt();
                item.content = reader.ReadStringAlt();
                sbyte optCount = (sbyte)reader.ReadByteAlt();
                bool doReset = false;
                if (optCount <= 0)
                {
                    doReset = true;
                }
                else
                {
                    item.itemOption = new ItemOption[optCount];
                    int j = 0;
                    while (item != null && item.itemOption != null)
                    {
                        if (item.itemOption.Length <= j)
                        {
                            doReset = true;
                            break;
                        }
                        Controller mh = (Controller)(object)Controller.gI();
                        if (mh == null)
                        {
                            break;
                        }
                        ItemOption opt = mh.ParseResult(a);
                        if (opt != null)
                        {
                            if (item.itemOption == null)
                            {
                                break;
                            }
                            item.itemOption[j] = opt;
                        }
                        j = j + 1;
                    }
                }
                if (doReset)
                {
                    item.Reset();
                    if (kind != 0)
                    {
                        return;
                    }
                    Char self = Char.GetChar();
                    if (self != null)
                    {
                        self.checkDelayFallIfTooHigh();
                        return;
                    }
                }
            }
            return;
        }
        case 102:
        {
            sbyte sub = (sbyte)reader.ReadByteAlt();
            sbyte subCopy = sub;
            if (sub == 0 || sub == 1 || sub == 2 || sub == 6)
            {
                BachTuoc mob = Mob.CreateTemplateB();
                if (mob == null)
                {
                    return;
                }
                if (sub == 6)
                {
                    mob.yFirst = -1000;
                    mob.xFirst = -1000;
                    mob.targetY = -1000;
                    mob.targetX = -1000;
                    mob.y = -1000;
                    mob.x = -1000;
                    return;
                }
                sbyte count = (sbyte)reader.ReadByteAlt();
                Char[] chars = new Char[count];
                long[] dmgs = new long[count];
                for (int i = 0; i < count; i++)
                {
                    int cid = reader.ReadInt();
                    Char self = Char.GetChar();
                    Char target;
                    if (cid == self.cID)
                    {
                        target = Char.GetChar();
                    }
                    else
                    {
                        target = GameScr.GetCharById(cid);
                    }
                    chars[i] = target;
                    dmgs[i] = reader.ReadLong();
                    if (chars[i] != null)
                    {
                        chars[i].ApplyDamage(dmgs[i], 0L, false, false);
                    }
                }
                a.flag = true;
                mob.SetTargets(chars, dmgs, sub);
            }
            sub = subCopy;
            if (sub == 3 || sub == 4 || sub == 5 || sub == 7)
            {
                BigBoss2 factory = Mob.GetMobFactory();
                if (factory == null)
                {
                    return;
                }
                if (sub != 7)
                {
                    if (sub == 3 || sub == 4)
                    {
                        sbyte count = (sbyte)reader.ReadByteAlt();
                        Char[] chars = new Char[count];
                        long[] dmgs = new long[count];
                        for (int i = 0; i < count; i++)
                        {
                            int cid = reader.ReadInt();
                            Char self = Char.GetChar();
                            Char target;
                            if (cid == self.cID)
                            {
                                target = Char.GetChar();
                            }
                            else
                            {
                                target = GameScr.GetCharById(cid);
                            }
                            chars[i] = target;
                            dmgs[i] = reader.ReadLong();
                            if (chars[i] != null)
                            {
                                chars[i].ApplyDamage(dmgs[i], 0L, false, false);
                            }
                        }
                        a.flag = true;
                        factory.SetTargets(chars, dmgs, sub);
                    }
                    if (sub == 5)
                    {
                        short v = reader.ReadShort();
                        factory.SetType(v);
                    }
                    return;
                }
                factory.yFirst = -1000;
                factory.xFirst = -1000;
                factory.targetY = -1000;
                factory.targetX = -1000;
                factory.y = -1000;
                factory.x = -1000;
                return;
            }
            if ((byte)(sub - 10) <= 0x13)
            {
                HandleSub(a, (int)sub);
                return;
            }
            return;
        }
        case 101:
        {
            Res.outz("big boss--------------------------------------------------");
            BigBoss mob = Mob.CreateTemplateA();
            if (mob == null)
            {
                return;
            }
            sbyte sub = (sbyte)reader.ReadByteAlt();
            if (sub == 0 || sub == 1 || sub == 2 || sub == 4)
            {
                sbyte count = (sbyte)reader.ReadByteAlt();
                Res.outz("CHUONG nChar= " + count);
                Char[] chars = new Char[count];
                long[] dmgs = new long[count];
                for (int i = 0; i < count; i++)
                {
                    int cid = reader.ReadInt();
                    Res.outz("char ID=" + cid);
                    Char self = Char.GetChar();
                    Char target;
                    if (cid == self.cID)
                    {
                        target = Char.GetChar();
                    }
                    else
                    {
                        target = GameScr.GetCharById(cid);
                    }
                    chars[i] = target;
                    dmgs[i] = reader.ReadLong();
                    if (chars[i] != null)
                    {
                        chars[i].ApplyDamage(dmgs[i], 0L, false, false);
                    }
                }
                a.flag = true;
                mob.SetTargets(chars, dmgs, sub);
            }
            else if (sub == 3)
            {
                short sv1 = reader.ReadShort();
                mob.xFirst = (int)sv1;
                mob.homeX = (int)sv1;
                short sv2 = reader.ReadShort();
                mob.yFirst = (int)sv2;
                mob.homeY = (int)sv2;
                mob.UpdateAi();
            }
            if (sub == 5)
            {
                mob.altForm = true;
                mob.status = 2;
                return;
            }
            if (sub == 6)
            {
                mob.getDataB2();
                mob.x = (int)reader.ReadShort();
                mob.y = (int)reader.ReadShort();
                return;
            }
            if (sub == 7)
            {
                mob.SetTargets(null, null, 7);
            }
            if (sub != 8)
            {
                if (sub != 9)
                {
                    return;
                }
                mob.yFirst = -1000;
                mob.xFirst = -1000;
                mob.homeY = -1000;
                mob.homeX = -1000;
                mob.y = -1000;
                mob.x = -1000;
                return;
            }
            short s8a = reader.ReadShort();
            mob.xFirst = (int)s8a;
            mob.homeX = (int)s8a;
            short s8b = reader.ReadShort();
            mob.yFirst = (int)s8b;
            mob.homeY = (int)s8b;
            mob.status = 2;
            return;
        }
        case -128:
        {
            readInfoRada(a);
            return;
        }
        case -127:
        {
            readInfoEffChar(a);
            return;
        }
        case -126:
        {
            sbyte type = (sbyte)reader.ReadByteAlt();
            Res.outz("type quay= " + type);
            if (type == 1)
            {
                reader.ReadByteAlt();
                string s1 = reader.ReadStringAlt();
                string s2 = reader.ReadStringAlt();
                GameScr canvas = GameScr.getNpcTask();
                if (canvas != null)
                {
                    canvas.startSpinWheel(s1, s2);
                }
            }
            if (type != 0)
            {
                return;
            }
            GameScr canvas2 = GameScr.getNpcTask();
            if (canvas2 != null)
            {
                canvas2.setFinishText(reader.ReadStringAlt());
                return;
            }
            return;
        }
        case -125:
        {
            ChatTextField chatBox = ChatTextField.Instance();
            if (chatBox != null)
            {
                chatBox.isShow = false;
                if (chatBox.tfChat != null) chatBox.tfChat.setFocus(false);
                if (GameCanvas.currentDialog == GameCanvas.msgdlg)
                {
                    GameCanvas.CloseMenu();
                }
                AutoItemUseIterator.StopActive(null);
                string title = reader.ReadStringAlt();
                sbyte count = (sbyte)reader.ReadByteAlt();
                if (GameDialog.instance != null)
                {
                    GameDialog.instance.ShowMessage((int)count, title);
                    for (int i = 0; i < (int)count; i++)
                    {
                        TField field = GameDialog.instance.buttons[i];
                        field.hintText = reader.ReadStringAlt();
                        sbyte mode = (sbyte)reader.ReadByteAlt();
                        if (mode == 0)
                        {
                            field.keyPressedAny(TField.TYPE_NUMERIC);
                        }
                        else if (mode == 1)
                        {
                            field.keyPressedAny(TField.TYPE_ANY);
                        }
                        else if (mode == 2)
                        {
                            field.keyPressedAny(TField.TYPE_PASSWORD);
                        }
                    }
                    if (AutoSkhShopManager.TryAutoSubmitClientInput((int)count))
                    {
                        return;
                    }
                    if (GameDialog.instance != null)
                    {
                        GameDialog.instance.show();
                        return;
                    }
                }
            }
            return;
        }
        case -123:
        {
            int id = reader.ReadInt();
            Char ch = GameScr.GetCharById(id);
            if (ch == null)
            {
                return;
            }
            Char ch2 = GameScr.GetCharById(id);
            sbyte b = (sbyte)reader.ReadByteAlt();
            if (ch2 != null)
            {
                ch2.hpBarBase = (int)b;
                return;
            }
            return;
        }
        case -122:
        {
            short sid = reader.ReadShort();
            Npc npc = GameScr.GetFont(sid);
            sbyte count = (sbyte)reader.ReadByteAlt();
            int[] arr = new int[(int)count];
            if (npc != null)
            {
                npc.intArray_lvg = arr;
                Res.outz("N DUA HAU= " + count);
                for (int i = 0; i < (int)count; i++)
                {
                    arr[i] = (int)reader.ReadShort();
                }
                sbyte b = (sbyte)reader.ReadByteAlt();
                int v = reader.ReadInt();
                if (npc != null)
                {
                    npc.setStatus(b, v);
                    return;
                }
            }
            return;
        }
        case -121:
        {
            Service.logMap = mSystem.CurrentTimeMillis() - Service.curCheckMap;
            Service svc = (Service)(object)Service.GetInstance();
            if (svc != null)
            {
                svc.replyCheckMap();
                return;
            }
            return;
        }
        case -120:
        {
            Service.logController = mSystem.CurrentTimeMillis() - Service.curCheckController;
            Service svc = (Service)(object)Service.GetInstance();
            if (svc != null)
            {
                svc.CloseSession();
                return;
            }
            return;
        }
        case -119:
        {
            Char self = Char.GetChar();
            int v = reader.ReadInt();
            if (self != null)
            {
                self.rank = v;
                return;
            }
            return;
        }
        case -117:
        {
            GameScr.getNpcTask().eventIntroTick = 0;
            GameScr.getNpcTask().percentMabu = (sbyte)reader.ReadByteAlt();
            if (GameScr.getNpcTask().percentMabu == 'd')
            {
                GameScr.getNpcTask().eventIntroActive = true;
            }
            if (GameScr.getNpcTask().percentMabu != 'e')
            {
                return;
            }
            Npc.mabuEff = true;
            return;
        }
        case -116:
        {
            sbyte b = (sbyte)reader.ReadByteAlt();
            GameScr.autoCombatOn = b == 1;
            return;
        }
        case -115:
        {
            Char self = Char.GetChar();
            string str = reader.ReadStringAlt();
            short s1 = reader.ReadShort();
            short s2 = reader.ReadShort();
            short s3 = reader.ReadShort();
            if (self != null)
            {
                self.setMountInfo(str, s1, s2, s3);
                return;
            }
            return;
        }
        case -113:
        {
            sbyte[] arr = new sbyte[10];
            for (int i = 0; i < 10; i++)
            {
                arr[i] = (sbyte)reader.ReadByteAlt();
                Res.outz("vlue i= " + arr[i]);
            }
            GameScr.getNpcTask().loadDataHook(arr);
            GameScr.getNpcTask().loadDataHook(arr);
            GameScr.getNpcTask().GetCurrentSkill(arr);
            return;
        }
        case -124:
        {
            sbyte effType = (sbyte)reader.ReadByteAlt();
            sbyte sub = (sbyte)reader.ReadByteAlt();
            if (sub != 0)
            {
                if (sub != 1)
                {
                    return;
                }
                int val = reader.ReadByteAlt() & 0xff;
                sbyte entId = (sbyte)reader.ReadByteAlt();
                Res.outz("modbHoldID= " + entId + " skillID= " + val + "eff ID= " + effType);
                if (val == 0x20)
                {
                    if (effType == 1)
                    {
                        int id = reader.ReadInt();
                        Char self = Char.GetChar();
                        if (self == null)
                        {
                            return;
                        }
                        bool skip = false;
                        Char owner = null;
                        if (id == self.cID)
                        {
                            Mob ent = GameScr.GetEntity(entId);
                            if (ent == null)
                            {
                                return;
                            }
                            ent.holdEffID = (int)val;
                            owner = Char.GetChar();
                        }
                        else
                        {
                            Char byId = GameScr.GetCharById(id);
                            if (byId == null)
                            {
                                skip = true;
                            }
                            else
                            {
                                Mob ent = GameScr.GetEntity(entId);
                                if (ent == null)
                                {
                                    return;
                                }
                                ent.holdEffID = (int)val;
                                owner = GameScr.GetCharById(id);
                            }
                        }
                        if (!skip)
                        {
                            Mob ent2 = GameScr.GetEntity(entId);
                            if (owner == null)
                            {
                                return;
                            }
                            owner.holdMob(ent2);
                        }
                    }
                    else
                    {
                        Mob ent = GameScr.GetEntity(entId);
                        if (ent == null)
                        {
                            return;
                        }
                        ent.removeBlindEff();
                    }
                }
                if (val == 0x28)
                {
                    if (effType == 1)
                    {
                        Mob ent = GameScr.GetEntity(entId);
                        if (ent == null)
                        {
                            return;
                        }
                        ent.blindEff = true;
                    }
                    else
                    {
                        Mob ent = GameScr.GetEntity(entId);
                        if (ent == null)
                        {
                            return;
                        }
                        ent.updateSuperEff();
                    }
                }
                if (val != 0x29)
                {
                    return;
                }
                if (effType == 1)
                {
                    Mob ent = GameScr.GetEntity(entId);
                    if (ent != null)
                    {
                        ent.sleepEff = true;
                        return;
                    }
                }
                else
                {
                    Mob ent = GameScr.GetEntity(entId);
                    if (ent != null)
                    {
                        ent.UpdateState();
                        return;
                    }
                }
                return;
            }
            if (effType == 2)
            {
                int id = reader.ReadInt();
                Char self = Char.GetChar();
                if (self == null)
                {
                    return;
                }
                Char target = null;
                bool resolved = false;
                if (id == self.cID)
                {
                    target = Char.GetChar();
                    if (target == null)
                    {
                        return;
                    }
                    resolved = true;
                }
                else
                {
                    target = GameScr.GetCharById(id);
                    if (target != null)
                    {
                        resolved = true;
                    }
                }
                if (resolved)
                {
                    target.doInjure();
                }
            }
            sbyte act = (sbyte)reader.ReadByteAlt();
            int targetId = reader.ReadInt();
            if (act == 0x20)
            {
                if (effType == 1)
                {
                    int id2 = reader.ReadInt();
                    Char self = Char.GetChar();
                    if (self == null)
                    {
                        return;
                    }
                    if (targetId == self.cID)
                    {
                        Char.GetChar().holdEffID = 0x20;
                        Char other = GameScr.GetCharById(id2);
                        if (other != null)
                        {
                            other.holdChar(Char.GetChar());
                        }
                    }
                    else
                    {
                        Char t1 = GameScr.GetCharById(targetId);
                        if (t1 != null)
                        {
                            t1.holdEffID = 0x20;
                            Char self2 = Char.GetChar();
                            if (self2 == null)
                            {
                                return;
                            }
                            Char other;
                            if (id2 == self2.cID)
                            {
                                other = Char.GetChar();
                                if (other == null)
                                {
                                    return;
                                }
                            }
                            else
                            {
                                other = GameScr.GetCharById(id2);
                            }
                            if (other != null)
                            {
                                other.holdChar(t1);
                            }
                        }
                    }
                }
                else
                {
                Char self = Char.GetChar();
                if (self == null)
                {
                    return;
                }
                if (targetId == self.cID)
                {
                    Char t = Char.GetChar();
                    if (t == null)
                    {
                        return;
                    }
                    t.setDefaultBody();
                }
                else
                {
                    Char t = GameScr.GetCharById(targetId);
                    if (t != null)
                    {
                        t.setDefaultBody();
                    }
                }
                }
            }
            if (act == 0x21)
            {
                if (effType == 1)
                {
                    Char self = Char.GetChar();
                    if (self == null)
                    {
                        return;
                    }
                    if (targetId == self.cID)
                    {
                        Char.GetChar().protectEff = true;
                        Char t = Char.GetChar();
                        t.injureTime = Char.GetChar().GetTime();
                    }
                    else
                    {
                        Char t = GameScr.GetCharById(targetId);
                        if (t != null)
                        {
                            t.protectEff = true;
                            t.injureTime = TimeUtils.GetCurrentTimeMillis() + 45000;
                        }
                    }
                }
                else
                {
                Char self = Char.GetChar();
                if (self == null)
                {
                    return;
                }
                if (targetId == self.cID)
                {
                    Char t = Char.GetChar();
                    if (t == null)
                    {
                        return;
                    }
                    t.soundUpdate();
                }
                else
                {
                    Char t = GameScr.GetCharById(targetId);
                    if (t != null)
                    {
                        t.soundUpdate();
                    }
                }
                }
            }
            if (act == 0x27)
            {
                if (effType == 1)
                {
                    Char self = Char.GetChar();
                    if (self == null)
                    {
                        return;
                    }
                    if (targetId == self.cID)
                    {
                        Char.GetChar().needShadowUpdate = true;
                        Char t = Char.GetChar();
                        t.skillCooldownEnd1 = TimeUtils.GetCurrentTimeMillis() + 30000;
                    }
                    else
                    {
                        Char t = GameScr.GetCharById(targetId);
                        if (t != null)
                        {
                            t.needShadowUpdate = true;
                            t.skillCooldownEnd1 = TimeUtils.GetCurrentTimeMillis() + 30000;
                        }
                    }
                }
                else
                {
                Char self = Char.GetChar();
                if (self == null)
                {
                    return;
                }
                if (targetId == self.cID)
                {
                    Char t = Char.GetChar();
                    if (t == null)
                    {
                        return;
                    }
                    t.updateShadown();
                }
                else
                {
                    Char t = GameScr.GetCharById(targetId);
                    if (t != null)
                    {
                        t.updateShadown();
                    }
                }
                }
            }
            if (act == 0x28)
            {
                if (effType == 1)
                {
                    Char self = Char.GetChar();
                    if (self == null)
                    {
                        return;
                    }
                    if (targetId == self.cID)
                    {
                        Char t = Char.GetChar();
                        if (t == null)
                        {
                            return;
                        }
                        t.hasStatusEff1 = true;
                    }
                    else
                    {
                        Char t = GameScr.GetCharById(targetId);
                        if (t != null)
                        {
                            t.hasStatusEff1 = true;
                            t.statusEffectEnd1 = TimeUtils.GetCurrentTimeMillis() + 4000;
                        }
                    }
                }
                else
                {
                Char self = Char.GetChar();
                if (self == null)
                {
                    return;
                }
                if (targetId == self.cID)
                {
                    Char t = Char.GetChar();
                    if (t == null)
                    {
                        return;
                    }
                    t.updateEffect();
                }
                else
                {
                    Char t = GameScr.GetCharById(targetId);
                    if (t != null)
                    {
                        t.updateEffect();
                    }
                }
                }
            }
            if (act == 0x29)
            {
                if (effType == 1)
                {
                    Char self = Char.GetChar();
                    if (self != null)
                    {
                        if (targetId == self.cID)
                        {
                            Char t = Char.GetChar();
                            if (t != null)
                            {
                                t.hasStatusEff2 = true;
                                if (AutoPetModule.instance != null)
                                {
                                    AutoPetModule.instance.CheckPetState(null, Char.GetChar());
                                    return;
                                }
                            }
                        }
                        else
                        {
                            Char t = GameScr.GetCharById(targetId);
                            if (t == null)
                            {
                                return;
                            }
                            Char t2 = GameScr.GetCharById(targetId);
                            if (t2 == null)
                            {
                                return;
                            }
                            t2.hasStatusEff2 = true;
                            t2.statusEffectEnd2 = TimeUtils.GetCurrentTimeMillis() + 11000;
                            if (AutoPetModule.instance != null)
                            {
                                AutoPetModule.instance.CheckPetState(null, t2);
                                return;
                            }
                        }
                    }
                }
                else
                {
                    Char self = Char.GetChar();
                    if (self != null)
                    {
                        Char t;
                        if (targetId == self.cID)
                        {
                            t = Char.GetChar();
                            if (t == null)
                            {
                                return;
                            }
                        }
                        else
                        {
                            t = GameScr.GetCharById(targetId);
                            if (t == null)
                            {
                                return;
                            }
                        }
                        t.saveLoadPreviousSkill();
                        return;
                    }
                }
            }
            if (act == 0x2A)
            {
                if (effType == 1)
                {
                    Char self = Char.GetChar();
                    if (self == null) { return; }
                    if (targetId == self.cID)
                    {
                        Char t = Char.GetChar();
                        if (t == null) { return; }
                        t.autoBlockFlagB = true;
                    }
                    else
                    {
                        Char t = GameScr.GetCharById(targetId);
                        if (t != null)
                        {
                            t.lastHitTime = TimeUtils.GetCurrentTimeMillis() + 5000;
                        }
                    }
                }
                else
                {
                    Char self = Char.GetChar();
                    if (self == null) { return; }
                    if (targetId == self.cID)
                    {
                        Char t = Char.GetChar();
                        if (t == null) { return; }
                        t.autoBlockFlagB = false;
                    }
                    else
                    {
                        Char t = GameScr.GetCharById(targetId);
                        if (t != null)
                        {
                            t.lastHitTime = 0;
                        }
                    }
                }
            }
            return;
        }
        case -111:
        {
            int count = reader.ReadShort() & 0xffff;
            MyVector vec = new MyVector();
            ImageSource.vSource = vec;
            for (int i = 0; i < count; i++)
            {
                string str = reader.ReadStringAlt();
                sbyte b = (sbyte)reader.ReadByteAlt();
                vec.Add(new ImageSource(str, b));
            }
            ImageSource.checkRMS();
            ImageSource.saveRMS();
            return;
        }
        case -110:
        {
            sbyte sub = (sbyte)reader.ReadByteAlt();
            if (sub == 1)
            {
                int id = reader.ReadInt();
                string key = string.Concat(string.Empty, id.ToString());
                sbyte[] data = StorageUtil.ReadSBytes(key);
                Service svc = (Service)(object)Service.GetInstance();
                if (data == null)
                {
                    svc.onServerData(1, -1, null);
                    return;
                }
                else
                {
                    svc.onServerData(1, id, data);
                    return;
                }
            }
            if (sub == 0)
            {
                int id = reader.ReadInt();
                int len = (int)reader.ReadShort();
                if (len < 0)
                {
                    return;
                }
                sbyte[] buf = new sbyte[len];
                reader.CopyBytes(ref buf, 0, len);
                StorageUtil.WriteSBytes(string.Concat(string.Empty, id.ToString()), buf);
                return;
            }
            return;
        }
        case -106:
        {
            short buffId = reader.ReadShort();
            short dur = reader.ReadShort();
            int durInt = (int)dur;
            if (buffId == 0xec5)
            {
                Char.GetChar().skillCooldownEnd1 = (long)durInt * 1000 + TimeUtils.GetCurrentTimeMillis();
            }
            else if (buffId == 0xec8)
            {
                Char.GetChar().injureTime = (long)durInt * 1000 + TimeUtils.GetCurrentTimeMillis();
            }
            ItemTime buff = ItemTime.getMessageById((int)buffId);
            if (buff != null)
            {
                buff.initTime(durInt);
                return;
            }
            Char.vItemTime.Add(new ItemTime(buffId, durInt));
            return;
        }
        case -105:
        {
            TransportScr.GetInstance().time = 0;
            TransportScr.GetInstance().maxTime = reader.ReadShort();
            long now = mSystem.CurrentTimeMillis();
            TransportScr.GetInstance().last = now;
            TransportScr.GetInstance().curr = now;
            TransportScr.GetInstance().type = (sbyte)reader.ReadByteAlt();
            TransportScr.GetInstance().UpdateAlt();
            return;
        }
        case -103:
        {
            sbyte sub = (sbyte)reader.ReadByteAlt();
            if (sub != 0)
            {
                if (sub == 1)
                {
                    int id = reader.ReadInt();
                    sbyte flag = (sbyte)reader.ReadByteAlt();
                    Res.outz("---------------actionFlag1:  " + id + " : " + flag);
                    Char selfIn = Char.GetChar();
                    if (selfIn != null)
                    {
                        if (id == selfIn.cID)
                        {
                            Char target = Char.GetChar();
                            if (target != null)
                            {
                                target.cFlag = flag;
                                GameScr canvas = GameScr.getNpcTask();
                                if (canvas != null)
                                {
                                    canvas.SetPet(Char.GetChar(), flag);
                                    return;
                                }
                            }
                        }
                        else
                        {
                            Char target = GameScr.GetCharById(id);
                            if (target == null)
                            {
                                return;
                            }
                            target.cFlag = flag;
                            GameScr canvas = GameScr.getNpcTask();
                            if (canvas != null)
                            {
                                canvas.SetPet(target, flag);
                                return;
                            }
                        }
                    }
                    return;
                }
                if (sub != 2)
                {
                    return;
                }
                sbyte key = (sbyte)reader.ReadByteAlt();
                short val = reader.ReadShort();
                PKFlag entry = new PKFlag();
                entry.cflag = key;
                entry.IDimageFlag = (int)val;
                GameScr.ll_hqf.Add(entry);
                for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
                {
                    Char ch = (Char)GameScr.ll_hpz.Get(i);
                    if (ch != null && ch.cFlag == key)
                    {
                        ch.flagImgId = (int)val;
                    }
                }
                Char self = Char.GetChar();
                if (self != null)
                {
                    if (self.cFlag != key)
                    {
                        return;
                    }
                    Char.GetChar().flagImgId = (int)val;
                }
                return;
            }
            Panel screen = (Panel)(object)GameCanvas.panel;
            screen.vFlag.removeAllElements();
            sbyte count = (sbyte)reader.ReadByteAlt();
            for (int i = 0; i < (int)count; i++)
            {
                Item item = new Item();
                short tid = reader.ReadShort();
                if (tid != -1)
                {
                    item.template = ItemTemplateRegistry.GetTemplate(tid);
                    sbyte optCount = (sbyte)reader.ReadByteAlt();
                    if (optCount != -1)
                    {
                        item.itemOption = new ItemOption[optCount];
                        for (int j = 0; j < item.itemOption.Length; j++)
                        {
                            ItemOption opt = ((Controller)(object)Controller.gI()).ParseResult(a);
                            if (opt != null)
                            {
                                item.itemOption[j] = opt;
                            }
                        }
                    }
                }
                screen.vFlag.Add(item);
            }
            screen.setTypeAccount();
            GameCanvas.panel.show();
            return;
        }
        case -102:
        {
            sbyte sub = (sbyte)reader.ReadByteAlt();
            if (sub == 0)
            {
                return;
            }
            if (sub != 1)
            {
                return;
            }
            GuestAccountHelper.HandleRelogin102();
            return;
        }
        case -101:
        {
            if (GameCanvas.loginScr != null)
            {
                GameCanvas.loginScr.isLogin2 = true;
            }
            GameCanvas.ensureProxyConnected();
            string str = reader.ReadStringAlt();
            StorageUtil.WriteText(string.Concat("userAo", ServerListScreen.ipSelect.ToString()), str);
            Service svc = (Service)(object)Service.GetInstance();
            svc.setClientType();
            Service svc2 = (Service)(object)Service.GetInstance();
            svc2.SendAccountData(str, string.Empty, ServerConfig.text_hmo, 1);
            return;
        }
        case -100:
        {
            TopNotifyBanner.Stop();
            bool wide = Panel.WIDTH_PANEL * 2 < GameCanvas.w;
            sbyte page = (sbyte)reader.ReadByteAlt();
            Panel screen = (Panel)(object)GameCanvas.panel;
            if (page < 0 || screen == null || screen.intArray_lzo == null || page >= screen.intArray_lzo.Length || Char.GetChar().arrItemShop == null || page >= Char.GetChar().arrItemShop.Length)
            {
                return;
            }
            Res.outz("t Indxe= " + page);
            screen.intArray_lzo[(int)page] = (int)reader.ReadByteAlt();
            Res.outz("max page= " + screen.intArray_lzo[(int)page] + " curr page= " + page);
            if (screen.intArray_lzp != null && page < screen.intArray_lzp.Length)
            {
                screen.intArray_lzp[(int)page] = (int)reader.ReadByteAlt();
            }
            else
            {
                reader.ReadByteAlt();
            }
            int count = reader.ReadByteAlt() & 0xff;
            Char.GetChar().arrItemShop[(int)page] = new Item[count];
            for (int i = 0; i < count; i++)
            {
                short tid = reader.ReadShort();
                Res.outz("template id= " + tid);
                if (tid != -1)
                {
                    Item item = new Item();
                    Char.GetChar().arrItemShop[(int)page][i] = item;
                    Char.GetChar().arrItemShop[(int)page][i].template = ItemTemplateRegistry.GetTemplate(tid);
                    Char.GetChar().arrItemShop[(int)page][i].itemId = (int)reader.ReadShort();
                    Char.GetChar().arrItemShop[(int)page][i].buyCoin = reader.ReadInt();
                    Char.GetChar().arrItemShop[(int)page][i].buyGold = reader.ReadInt();
                    Char.GetChar().arrItemShop[(int)page][i].buyType = (sbyte)reader.ReadByteAlt();
                    Char.GetChar().arrItemShop[(int)page][i].quantity = reader.ReadInt();
                    Char.GetChar().arrItemShop[(int)page][i].isMe = (sbyte)reader.ReadByteAlt();
                    Panel.strWantToBuy = mResources.say_wat_do_u_want_to_buy;
                    sbyte optCount = (sbyte)reader.ReadByteAlt();
                    if (optCount >= 0)
                    {
                        Char.GetChar().arrItemShop[(int)page][i].itemOption = new ItemOption[optCount];
                        int j = 0;
                        while (true)
                        {
                            Item cur = Char.GetChar().arrItemShop[(int)page][i];
                            if (cur.itemOption.Length <= j)
                            {
                                break;
                            }
                            ItemOption opt = ((Controller)(object)Controller.gI()).ParseResult(a);
                            if (opt != null)
                            {
                                Char.GetChar().arrItemShop[(int)page][i].itemOption[j] = opt;
                            }
                            Item cur2 = Char.GetChar().arrItemShop[(int)page][i];
                            cur2.compare = screen.CountItem(Char.GetChar().arrItemShop[(int)page][i]);
                            j = j + 1;
                        }
                    }
                    sbyte extra = (sbyte)reader.ReadByteAlt();
                    if (extra == 1)
                    {
                        short sv1 = reader.ReadShort();
                        short sv2 = reader.ReadShort();
                        short sv3 = reader.ReadShort();
                        short sv4 = reader.ReadShort();
                        Char.GetChar().arrItemShop[(int)page][i].SetInfo((int)(uint)sv1, (int)(uint)sv2, (int)sv3, (int)sv4);
                    }
                    if (0xec < ServerConfig.dataVersion)
                    {
                        Char.GetChar().arrItemShop[(int)page][i].nameNguoiKyGui = reader.ReadStringAlt();
                        Res.err("nguoi ki gui  " + Char.GetChar().arrItemShop[(int)page][i].nameNguoiKyGui);
                    }
                }
            }
            if (wide && GameCanvas.panel2 != null)
            {
                Panel scr2 = (Panel)(object)GameCanvas.panel2;
                scr2.updateKey();
            }
            screen.chatTFUpdateKey();
            screen.cmtoY = 0;
            screen.cmy = 0;
            return;
        }
        case -89:
        {
            sbyte b = (sbyte)reader.ReadByteAlt();
            GameCanvas.open3Hour = b == 1;
            return;
        }
        case 0x1f:
        {
            int id = reader.ReadInt();
            sbyte sub = (sbyte)reader.ReadByteAlt();
            if (sub == 1)
            {
                int s1 = (ushort)reader.ReadShort();
                int[] arr = null;
                int s2 = 0;
                int s3 = 0;
                sbyte b3 = -1;
                try
                {
                    b3 = (sbyte)reader.ReadByteAlt();
                    if (1 <= b3)
                    {
                        sbyte n = (sbyte)reader.ReadByteAlt();
                        arr = new int[(int)n];
                        for (int i = 0; i < (int)n; i++)
                        {
                            arr[i] = (int)(sbyte)reader.ReadByteAlt();
                        }
                        s2 = (ushort)reader.ReadShort();
                        s3 = (ushort)reader.ReadShort();
                    }
                }
                catch (System.Exception)
                {
                }
                Char target1F;
                if (id == Char.GetChar().cID)
                {
                    target1F = Char.GetChar();
                    target1F.petFollow = new FollowSprite();
                    Char.GetChar().petFollow.imageId = (short)s1;
                    if (1 <= b3)
                    {
                        Char.GetChar().petFollow.initAnimation((int)b3, arr, (short)s2, (short)s3);
                    }
                }
                else
                {
                    target1F = GameScr.GetCharById(id);
                    if (target1F != null)
                    {
                        target1F.petFollow = new FollowSprite();
                        target1F.petFollow.imageId = (short)s1;
                        if (1 <= b3)
                        {
                            target1F.petFollow.initAnimation((int)b3, arr, (short)s2, (short)s3);
                        }
                    }
                }
                return;
            }
            Char self = Char.GetChar();
            Char target;
            if (id == self.cID)
            {
                target = Char.GetChar();
                if (target.petFollow != null)
                {
                    target.petFollow.spawnEffect();
                }
                Char.GetChar().petFollow = null;
                return;
            }
            target = GameScr.GetCharById(id);
            if (target != null)
            {
                if (target.petFollow != null)
                {
                    target.petFollow.spawnEffect();
                }
                target.petFollow = null;
            }
            return;
        }
        case 0x2a:
        {
            GameCanvas.CloseMenu();
            LoginScr.isContinueToLogin = false;
            Char.isLoadingMap = false;
            if (AutoMapEngine.instance != null) AutoMapEngine.instance.SetMapLoading(false);
            sbyte b = (sbyte)reader.ReadByteAlt();
            if (GameCanvas.registerScr == null)
            {
                GameCanvas.registerScr = new RegisterScreen(b);
            }
            GameCanvas.registerScr.doChangeTip();
            return;
        }
        default:
        {
            return;
        }
    }
    }
    catch (Exception ex)
    {
        Res.outz("=====> Controller2 " + ex.StackTrace);
    }
}

// RVA: 0x3688C0 Offset: 0x3674C0 VA: 0x103688C0
private static void readLuckyRound(Message a) {
    try
    {
    myReader reader = a.dis;
    sbyte type = (sbyte)reader.ReadByteAlt();
    if (type == 0)
    {
        RadarScr.GetInstance();
        MyVector list = new MyVector(string.Empty);
        short count = reader.ReadShort();
        int countA = 0;
        for (int i = 0; i < count; i++)
        {
            Info_RadaScr card = new Info_RadaScr();
            short s1 = reader.ReadShort();
            short s2 = reader.ReadShort();
            byte b1 = reader.ReadByteAlt();
            byte b2 = reader.ReadByteAlt();
            byte b3 = reader.ReadByteAlt();
            uint unk = 0xffffffff;
            Char charObj = null;
            sbyte branch = (sbyte)reader.ReadByteAlt();
            if (branch == 0)
            {
                unk = (uint)(reader.ReadShort() & 0xffff);
            }
            else
            {
                short c1 = reader.ReadShort();
                short c2 = reader.ReadShort();
                short c3 = reader.ReadShort();
                short c4 = reader.ReadShort();
                charObj = Info_RadaScr.CreateChar((int)c1, (int)c2, (int)c3, (int)c4);
            }
            string str1 = reader.ReadStringAlt();
            string str2 = reader.ReadStringAlt();
            sbyte typeA = (sbyte)reader.ReadByteAlt();
            byte typeB = reader.ReadByteAlt();
            sbyte optCount = (sbyte)reader.ReadByteAlt();
            ItemOption[] options = null;
            if (optCount != 0)
            {
                options = new ItemOption[optCount];
                for (int j = 0; j < options.Length; j++)
                {
                    ItemOption opt = ((Controller)(object)Controller.gI()).ParseResult(a);
                    byte lvl = reader.ReadByteAlt();
                    if (opt != null)
                    {
                        options[j] = opt;
                        options[j].activeCard = (sbyte)lvl;
                    }
                }
            }
            card.SetInfo((int)s1, i + 1, (int)s2, (sbyte)b1, branch, (short)unk, str1, str2, charObj, options);
            card.SetTypeA(typeA);
            card.SetTypeB((sbyte)typeB);
            card.SetTypePair((sbyte)b2, (sbyte)b3);
            list.Add(card);
            if (0 < typeA)
            {
                countA = countA + 1;
            }
        }
        RadarScr.GetInstance().SetRadarScr(list, countA, (int)count);
        RadarScr.GetInstance().UpdateAlt();
        return;
    }
    if (type == 1)
    {
        short id = reader.ReadShort();
        byte val = reader.ReadByteAlt();
        Info_RadaScr card = Info_RadaScr.GetInfo(RadarScr.list, (int)id);
        if (card != null)
        {
            Info_RadaScr.GetInfo(RadarScr.list, (int)id).SetTypeB((sbyte)val);
        }
        RadarScr.Refresh();
        return;
    }
    if (type == 2)
    {
        short id = reader.ReadShort();
        byte val = reader.ReadByteAlt();
        if (RadarScr.list == null)
        {
            return;
        }
        int countA = 0;
        for (int i = 0; i < RadarScr.list.Size(); i++)
        {
            Info_RadaScr card = (Info_RadaScr)RadarScr.list.Get(i);
            if (card != null)
            {
                if (card.id == (int)id)
                {
                    card.SetTypeA((sbyte)val);
                }
                if (0 < card.level)
                {
                    countA = countA + 1;
                }
            }
        }
        RadarScr.SetMode(countA, RadarScr.list.Size());
        Info_RadaScr card2 = Info_RadaScr.GetInfo(RadarScr.listUse, (int)id);
        if (card2 == null)
        {
            return;
        }
        Info_RadaScr.GetInfo(RadarScr.listUse, (int)id).SetTypeA((sbyte)val);
        return;
    }
    if (type == 3)
    {
        short id = reader.ReadShort();
        byte v1 = reader.ReadByteAlt();
        byte v2 = reader.ReadByteAlt();
        Info_RadaScr card = Info_RadaScr.GetInfo(RadarScr.list, (int)id);
        if (card != null)
        {
            Info_RadaScr.GetInfo(RadarScr.list, (int)id).SetTypePair((sbyte)v1, (sbyte)v2);
        }
        Info_RadaScr card2 = Info_RadaScr.GetInfo(RadarScr.listUse, (int)id);
        if (card2 == null)
        {
            return;
        }
        Info_RadaScr.GetInfo(RadarScr.listUse, (int)id).SetTypePair((sbyte)v1, (sbyte)v2);
        return;
    }
    if (type != 4)
    {
        return;
    }
    int cid = reader.ReadInt();
    short cv = reader.ReadShort();
    Char self = Char.GetChar();
    if (self != null)
    {
        Char target;
        if (cid == self.cID)
        {
            target = Char.GetChar();
        }
        else
        {
            target = GameScr.GetCharById(cid);
        }
        if (target != null)
        {
            target.setItemEffId = (int)cv;
            byte bv = reader.ReadByteAlt();
            target.hatBehindId = (int)(sbyte)bv;
        }
        return;
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x369320 Offset: 0x367F20 VA: 0x10369320
private static void readInfoRada(Message a) {
    try
    {
    myReader reader = a.dis;
    sbyte type = (sbyte)reader.ReadByteAlt();
    int id = reader.ReadInt();
    Char self = Char.GetChar();
    if (self != null)
    {
        Char target;
        if (id == self.cID)
        {
            target = Char.GetChar();
        }
        else
        {
            target = GameScr.GetCharById(id);
        }
        if (type != 0)
        {
            if (type == 1)
            {
                short val = reader.ReadShort();
                if (target == null)
                {
                    return;
                }
                target.refreshFrameEffect(0, (int)val);
                return;
            }
            if (type != 2)
            {
                return;
            }
            if (target == null)
            {
                return;
            }
            target.refreshFrameEffect(-1, 0);
            return;
        }
        short es1 = reader.ReadShort();
        sbyte eb1 = (sbyte)reader.ReadByteAlt();
        sbyte eb2 = (sbyte)reader.ReadByteAlt();
        short es2 = reader.ReadShort();
        byte eb3 = reader.ReadByteAlt();
        if (target == null)
        {
            return;
        }
        Effect eff = new Effect((int)es1, target, (int)eb1, (int)eb2, (int)es2, (sbyte)eb3);
        target.AddEffect(eff);
    }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x368660 Offset: 0x367260 VA: 0x10368660
private static void readInfoEffChar(Message a) {
    try
    {
    myReader reader = a.dis;
    sbyte type = (sbyte)reader.ReadByteAlt();
    if (type == 0)
    {
        sbyte count = (sbyte)reader.ReadByteAlt();
        short[] arr = new short[count];
        for (int i = 0; i < count; i++)
        {
            arr[i] = reader.ReadShort();
        }
        byte bv = reader.ReadByteAlt();
        int iv = reader.ReadInt();
        short sv = reader.ReadShort();
        CrackBallScr.Instance().SetPrizes(arr, bv, iv, sv);
        return;
    }
    if (type != 1)
    {
        return;
    }
    sbyte count2 = (sbyte)reader.ReadByteAlt();
    short[] arr2 = new short[count2];
    for (int i = 0; i < count2; i++)
    {
        arr2[i] = reader.ReadShort();
    }
    CrackBallScr.Instance().SetRewards(arr2);
    }
    catch (Exception)
    {
    }
}
}


