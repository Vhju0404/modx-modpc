// HkCommandClosure — MOD X - H TEAM (ModX_Game).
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


[CompilerGenerated]
public sealed class HkCommandClosure
{
// Fields
public AutoController owner; // 0x8
public string commandText; // 0xC
public GameSocketClient eu_jkd; // 0x10
public Action callback; // 0x14

// Methods

// RVA: 0x1A1B60 Offset: 0x1A0760 VA: 0x101A1B60
internal void InvokeCommand1() {
    if (owner == null || !owner.IsAutoActive())
    {
        Char me = Char.GetChar();
        Service svc = Service.GetInstance();
        if (me != null && svc != null && me.cFlag != 0)
        {
            svc.sendFlag(1, 0);
        }
    }
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public HkCommandClosure() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x19E820 Offset: 0x19D420 VA: 0x1019E820
internal void InvokeCommand5() {
    if (string.IsNullOrEmpty(commandText) || owner == null)
    {
        return;
    }
    try {
    Item tailItem = null;
    uint tailIdx = 0u;
    if (commandText.StartsWith("skh_cfg "))
    {
        string b64 = commandText.Substring(8).Trim();
        AutoSkhModule.instance.ApplyProfile(AutoSkhProfile.FromBase64Wire(b64));
        return;
    }
    if (commandText.Equals("skh_start"))
    {
        AutoSkhModule.instance.Start(null);
        return;
    }
    if (commandText.Equals("skh_stop"))
    {
        AutoSkhModule.instance.Stop(true);
        return;
    }
    if (commandText.StartsWith("proxy_set "))
    {
        string rawProxy = commandText.Substring(10).Trim();
        string msg;
        if (ProxyTunnelHelper.ApplyLiveProxy(owner, rawProxy, out msg))
        {
            if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            try { Socks5Session.closeSession(); } catch { }
            try { Session_ME2.GetInstance().close(); } catch { }
        }
        else if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage(msg, 0);
        }
        return;
    }
    if (commandText.Equals("proxy_rotate"))
    {
        if (owner.jw_joj != null && owner.jw_joj.isValid)
        {
            ProxyInfo next;
            if (ProxyTunnelHelper.TryRotateStickyProxy(owner.jw_joj, out next))
            {
                string msg;
                ProxyTunnelHelper.ApplyLiveProxy(owner, ProxyTunnelHelper.BuildCanonical(next), out msg);
                if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã xoay session IP mới, đang kết nối lại...", 0);
            }
            else
            {
                ProxyTunnelHelper.TriggerExitIpProbe(owner.jw_joj, true);
                if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đang kết nối lại Proxy để làm mới IP...", 0);
            }
            try { Socks5Session.closeSession(); } catch { }
            try { Session_ME2.GetInstance().close(); } catch { }
        }
        return;
    }
    if (commandText.StartsWith("azone"))
    {
        ZoneChangeClosure closure = new ZoneChangeClosure();
        closure.targetMapId = TileMap.mapID;
        closure.targetZoneId = int.Parse(commandText.Substring(5));
        DelayTimerManager.instance.ScheduleTimer(AutoController.timerZoneChange, 100f, new Action(closure.Invoke));
        return;
        goto LAB_101a1b51;
    }
    if (commandText.StartsWith("swzone"))
    {
        AutoChangeZoneClosure closure = new AutoChangeZoneClosure();
        closure.mapId = TileMap.mapID;
        System.Collections.Generic.List<int> zoneList = new System.Collections.Generic.List<int>();
        string[] parts = commandText.Split(' ');
        if (parts.Length < 3)
        {
            goto LAB_101a1b4c;
        }
        string[] toks = parts[2].Split(',');
        int ti = 0;
        while (ti < toks.Length)
        {
            string tok = toks[ti];
            if (!tok.Contains("-"))
            {
                zoneList.Add(int.Parse(tok));
                ti = ti + 1;
            }
            else
            {
                string[] bounds = tok.Split("-", System.StringSplitOptions.None);
                if (bounds.Length == 0)
                {
                    goto LAB_101a1b4c;
                }
                int lo = int.Parse(bounds[0]);
                if (bounds.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int hi = int.Parse(bounds[1]);
                for (int cur = lo; cur <= hi; cur = cur + 1)
                {
                    zoneList.Add(cur);
                }
                ti = ti + 1;
            }
        }
        if (zoneList.Count < 1)
        {
            return;
        }
        if (parts.Length > 1)
        {
            int.Parse(parts[1]);
            System.Collections.Generic.List<int> exclList = new System.Collections.Generic.List<int>();
            if (parts.Length > 3)
            {
                string[] etoks = parts[3].Split(',');
                int ei = 0;
                while (ei < etoks.Length)
                {
                    exclList.Add(int.Parse(etoks[ei]));
                    ei = ei + 1;
                }
                if (eu_jkd == null)
                {
                    return;
                }
                int k = exclList.IndexOf(eu_jkd.sessionId);
                if (k == -1)
                {
                    return;
                }
                int m = 0;
                if (k < zoneList.Count)
                {
                    m = k;
                }
                closure.zoneId = zoneList[m];
                DelayTimerManager.instance.ScheduleTimer(AutoController.timerZoneChange, 100f, new Action(closure.Invoke));
                return;
                goto LAB_101a1b51;
            }
        }
        goto LAB_101a1b4c;
        goto LAB_101a1b51;
    }
    if (commandText.StartsWith("nzone"))
    {
        NextZoneClosure closure = new NextZoneClosure();
        closure.mapId = TileMap.mapID;
        System.Collections.Generic.List<int> zoneList = new System.Collections.Generic.List<int>();
        string[] parts = commandText.Split(' ');
        if (parts.Length < 3)
        {
            goto LAB_101a1b4c;
        }
        string[] toks = parts[2].Split(',');
        int ti = 0;
        while (ti < toks.Length)
        {
            string tok = toks[ti];
            if (!tok.Contains("-"))
            {
                zoneList.Add(int.Parse(tok));
                ti = ti + 1;
            }
            else
            {
                string[] bounds = tok.Split("-", System.StringSplitOptions.None);
                if (bounds.Length == 0)
                {
                    goto LAB_101a1b4c;
                }
                int lo = int.Parse(bounds[0]);
                if (bounds.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int hi = int.Parse(bounds[1]);
                for (int cur = lo; cur <= hi; cur = cur + 1)
                {
                    zoneList.Add(cur);
                }
                ti = ti + 1;
            }
        }
        if (zoneList.Count < 1)
        {
            return;
        }
        if (parts.Length > 1)
        {
            int step = int.Parse(parts[1]);
            if (step <= 0 || eu_jkd == null)
            {
                return;
            }
            System.Collections.Generic.List<int> exclList = new System.Collections.Generic.List<int>();
            if (parts.Length > 3)
            {
                string[] etoks = parts[3].Split(',');
                int ei = 0;
                while (ei < etoks.Length)
                {
                    exclList.Add(int.Parse(etoks[ei]));
                    ei = ei + 1;
                }
                int pos = exclList.IndexOf(eu_jkd.sessionId);
                if (pos == -1)
                {
                    return;
                }
                System.Collections.Generic.List<int> resultList = new System.Collections.Generic.List<int>();
                int p = pos;
                while (p < zoneList.Count)
                {
                    resultList.Add(zoneList[p]);
                    p = p + step;
                }
                if (resultList.Count == 0)
                {
                    return;
                }
                int p2 = resultList.IndexOf(TileMap.zoneID);
                int nxt = 0;
                if (p2 + 1 < resultList.Count)
                {
                    nxt = p2 + 1;
                }
                closure.nextZoneId = resultList[nxt];
                DelayTimerManager.instance.ScheduleTimer(AutoController.timerZoneChange, 100f, new Action(closure.Invoke));
                return;
            }
        }
        goto LAB_101a1b4c;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("szone"))
    {
        DelayTimerManager.instance.RemoveTimer(AutoController.timerZoneChange);
        return;
        goto LAB_101a1b51;
    }
    if (commandText.StartsWith("cznb "))
    {
        string[] parts = commandText.Split(' ');
        if (parts.Length < 2)
        {
            goto LAB_101a1b4c;
        }
        int v = int.Parse(parts[1]);
        Skill skill = AutoCombatModule.instance.GetSkillByIndex(0xe);
        if (skill == null)
        {
            return;
        }
        Char ch = Char.GetChar();
        if (ch.myskill != skill)
        {
            Service svc = Service.GetInstance();
            svc.activeAccProtect(0xe);
            ch = Char.GetChar();
            ch.myskill = skill;
        }
        Service svc2 = Service.GetInstance();
        svc2.requestItemInfo(v, -1);
        Service svc3 = Service.GetInstance();
        svc3.sendAction(7);
        return;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("fb"))
    {
        owner.HandleMenuCommand(0x73);
        return;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("tb"))
    {
        owner.HandleMenuCommand(0x76);
        return;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("macglt"))
    {
        Char ch = Char.GetChar();
        if (ch.arrItemBody.Length > 6)
        {
            if (ch.arrItemBody[6] != null)
            {
                return;
            }
            uint idx = 0u;
            do
            {
                ch = Char.GetChar();
                if (ch.arrItemBag.Length <= (int)idx)
                {
                    return;
                }
                ch = Char.GetChar();
                if (ch.arrItemBag.Length <= idx)
                {
                    break;
                }
                Item it = ch.arrItemBag[idx];
                if (it != null)
                {
                    if (it.template.type == 0x20)
                    {
                        tailIdx = idx;
                        goto LAB_101a1009;
                    }
                }
                idx = idx + 1u;
            } while (true);
        }
        goto LAB_101a1b4c;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("thaoglt"))
    {
        Char ch = Char.GetChar();
        if (ch.arrItemBody.Length < 7)
        {
            goto LAB_101a1b4c;
        }
        if (ch.arrItemBody[6] == null)
        {
            return;
        }
        Service svc = Service.GetInstance();
        svc.SendTwoBytes(5, 6);
        return;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("item_food"))
    {
        uint idx = 0u;
        do
        {
            Char ch = Char.GetChar();
            if (ch == null || ch.arrItemBag == null || ch.arrItemBag.Length <= (int)idx)
            {
                return;
            }
            Item it = ch.arrItemBag[idx];
            if (it != null && it.template != null)
            {
                ItemTemplate tpl = it.template;
                if (tpl.type == 0x1d)
                {
                    string desc = tpl.description;
                    if (desc != null && desc.Contains("Thu thập đủ 99 đến gặp Bill tại hành tinh Kaio"))
                    {
                        tailItem = it;
                        goto LAB_101a0e82;
                    }
                }
            }
            idx = idx + 1u;
        } while (true);
    }
    if (commandText.Equals("item_cold"))
    {
        uint idx = 0u;
        do
        {
            Char ch = Char.GetChar();
            if (ch.arrItemBag.Length <= (int)idx)
            {
                return;
            }
            ch = Char.GetChar();
            if (ch.arrItemBag.Length <= idx)
            {
                goto LAB_101a1b4c;
            }
            Item it = ch.arrItemBag[idx];
            if (it != null)
            {
                if (it.template.type == 5)
                {
                    if (owner.IsAutoUsableItem(it))
                    {
                        tailItem = it;
                        goto LAB_101a0cc4;
                    }
                }
            }
            idx = idx + 1u;
        } while (true);
    }
    if (commandText.Equals("item_normal"))
    {
            if (owner.targetName != "")
            {
                uint idx = 0u;
            do
            {
                Char ch = Char.GetChar();
                Item[] bag = ch.arrItemBag;
                if (bag.Length <= (int)idx)
                {
                    return;
                }
                ch = Char.GetChar();
                bag = ch.arrItemBag;
                if (bag.Length <= idx)
                {
                    goto LAB_101a1b4c;
                }
                Item it = bag[idx];
                if (it != null)
                {
                    ItemTemplate tpl = it.template;
                    if (tpl.type == 5)
                    {
                        string nm = it.getUpgradestring();
                        if (nm.Equals(owner.targetName))
                        {
                            tailItem = it;
                            goto LAB_101a0b9c;
                        }
                    }
                }
                idx = idx + 1u;
        } while (true);
        goto LAB_101a1b51;
        }
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Chưa lưu đồ cũ bằng item_cold!", 0);
        return;
    }
    if (commandText.Equals("tdchar"))
    {
        AutoMoveSettings.instance.kb_jgy.value = true;
        return;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("chongmkn"))
    {
        AutoMoveSettings inst = AutoMoveSettings.instance;
        if (inst.toggles.Length < 4)
        {
            goto LAB_101a1b4c;
        }
        inst.toggles[3].value = true;
        AutoMoveSettings.instance.perform(4, null);
        return;
        goto LAB_101a1b51;
    }
    if (commandText.Equals("schongmkn"))
    {
        AutoMoveSettings inst = AutoMoveSettings.instance;
        if (inst.toggles.Length < 4)
        {
            goto LAB_101a1b4c;
        }
        inst.toggles[3].value = false;
        AutoMoveSettings.instance.perform(4, null);
        return;
        goto LAB_101a1b51;
    }
    if (commandText.StartsWith("item "))
    {
        string[] parts = commandText.Split(' ');
        if (parts.Length < 2)
        {
            goto LAB_101a1b4c;
        }
        int v = int.Parse(parts[1]);
        owner.ActOnTarget(v);
        return;
        goto LAB_101a1b51;
    }
    if (!commandText.Equals("unfusion"))
    {
        if (!commandText.Equals("fusion"))
        {
            if (commandText.StartsWith("npc "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int npcId = int.Parse(parts[1]);
                Char ch = Char.GetChar();
                Npc npc = GameScr.GetFont((short)npcId);
                ch.npcFocus = npc;
                ch = Char.GetChar();
                if (ch.npcFocus == null)
                {
                    return;
                }
                AutoController own = owner;
                Char ch2 = Char.GetChar();
                int x = ch2.npcFocus.cx;
                Char ch3 = Char.GetChar();
                own.ResetMovement(x, ch3.npcFocus.cy - 3);
                Service svc = Service.GetInstance();
                svc.requestMapSelect(npcId);
                return;
                goto LAB_101a1b51;
            }
            if (commandText.StartsWith("get "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 3)
                {
                    goto LAB_101a1b4c;
                }
                int wantId = int.Parse(parts[2]);
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int getType = int.Parse(parts[1]);
                Char ch = Char.GetChar();
                Item[] vec = ch.arrItemBag;
                if (getType == 0)
                {
                    ch = Char.GetChar();
                    vec = ch.arrItemBox;
                }
                else if (getType == 2)
                {
                    getType = Panel.BAG_BODY;
                }
                else if (getType == 3)
                {
                    ch = Char.GetChar();
                    vec = ch.arrItemBody;
                    getType = Panel.BODY_BAG;
                }
                uint idx = 0u;
                do
                {
                    if (vec.Length <= (int)idx)
                    {
                        return;
                    }
                    if (vec.Length <= idx)
                    {
                        goto LAB_101a1b4c;
                    }
                    Item it = vec[idx];
                    if (it != null)
                    {
                        ItemTemplate tpl = it.template;
                        if (tpl.id == wantId)
                        {
                            Service svc = Service.GetInstance();
                            svc.SendTwoBytes((sbyte)getType, (sbyte)idx);
                            return;
                            break;
                        }
                    }
                    idx = idx + 1u;
                } while (true);
                goto LAB_101a1b51;
            }
            if (commandText.StartsWith("tcp://"))
            {
                string s2 = commandText.Replace("//", "");
                string[] parts = s2.Split(':');
                int port;
                if (parts.Length != 3 || string.IsNullOrEmpty(parts[1].Trim()) || parts[1].IndexOf('/') >= 0
                    || !int.TryParse(parts[2], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out port)
                    || port < 1 || port > 65535)
                {
                    goto LAB_101a1b4c;
                }
                GameSocketClient client = GameSocketClient.instanceAlt;
                if (client != null) client.WaitLoop();
                InfoMe mgr = GameScr.ds_hvx;
                if (mgr != null) mgr.HandleSystemMessage(string.Concat("Đang kết nối đến ", parts[1], " port ", parts[2]), 0);
                if (client != null) client.DispatchMessage(parts[1], port);
                return;
            }
            if (commandText.Equals("autoxhp"))
            {
                AutoRecallSettings.instance.kb_jhd.value = true;
                return;
            }
            else if (commandText.Equals("sautoxhp"))
            {
                AutoRecallSettings.instance.kb_jhd.value = false;
                return;
            }
            else if (commandText.Equals("anhat"))
            {
                ServerScr.instance.vecServer.value = true;
                return;
            }
            else if (commandText.Equals("snhat"))
            {
                ServerScr.instance.vecServer.value = false;
                return;
            }
            else if (commandText.Equals("stopxhp"))
            {
                if (owner.coroutine_joy == null)
                {
                    return;
                }
                Main.main.StopCoroutine(owner.coroutine_joy);
                owner.coroutine_joy = null;
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.Equals("xhpgohome"))
            {
                if (owner.coroutine_joy != null)
                {
                    return;
                }
                System.Collections.IEnumerator routine = owner.RunBoolWaitLoop(true);
                owner.coroutine_joy = Main.main.StartCoroutine(routine);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.Equals("xhpdrop"))
            {
                if (owner.coroutine_joy != null)
                {
                    return;
                }
                System.Collections.IEnumerator routine = owner.RunBoolWaitLoop(false);
                owner.coroutine_joy = Main.main.StartCoroutine(routine);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.Equals("vnnrd"))
            {
                if (owner.coroutine_joz != null)
                {
                    return;
                }
                System.Collections.IEnumerator routine = owner.RunStatusLoop();
                owner.coroutine_joz = Main.main.StartCoroutine(routine);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.Equals("stopflag"))
            {
                if (DelayTimerManager.instance.HasTimer(AutoController.timerAutoUseItem))
                {
                    DelayTimerManager.instance.RemoveTimer(AutoController.timerAutoUseItem);
                }
                else
                {
                    Action cb = callback ?? (callback = new Action(InvokeCommand1));
                    DelayTimerManager.instance.ScheduleTimer(AutoController.timerAutoUseItem, 1000f, cb);
                }
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage(string.Concat("Tự Tắt Cờ\n", DelayTimerManager.instance.HasTimer(AutoController.timerAutoUseItem) ? "[Status: ON]" : "[Status: OFF]"), 0);
                }
                return;
            }
            else if (commandText.StartsWith("gtnrd "))
            {
                string[] parts = commandText.Split(" ", System.StringSplitOptions.None);
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int gtA = int.Parse(parts[1]);
                if (parts.Length < 3)
                {
                    goto LAB_101a1b4c;
                }
                int gtB = int.Parse(parts[2]);
                if (parts.Length < 4)
                {
                    goto LAB_101a1b4c;
                }
                bool flag = parts[3] == "1";
                if (owner.coroutine_jpc != null)
                {
                    return;
                }
                string[][] grid = owner.stringGrid_jqf;
                int rowIdx = mResources.INDONESIA;
                if (grid == null || rowIdx < 0 || rowIdx >= grid.Length || grid[rowIdx] == null)
                {
                    return;
                }
                string[] row = grid[rowIdx];
                if (gtA < 1 || gtA > row.Length)
                {
                    return;
                }
                string target = row[gtA - 1];
                uint n = 0u;
                while (true)
                {
                    string[] names = TileMap.stringArray_nqx;
                    if (names.Length <= (int)n)
                    {
                        return;
                    }
                    names = TileMap.stringArray_nqx;
                    if (names[n] == target)
                    {
                        break;
                    }
                    n = n + 1u;
                }
                System.Collections.IEnumerator routine = owner.RunTargetLoop((int)n, gtB, gtA, flag);
                owner.coroutine_jpc = Main.main.StartCoroutine(routine);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.Equals("showbag"))
            {
                GameCanvas.panel.intArray_lyz[0] = 1;
                Panel scr = GameCanvas.panel;
                scr.doRada();
                Panel scr2 = GameCanvas.panel;
                scr2.show();
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.Equals("showskill"))
            {
                GameCanvas.panel.intArray_lyz[0] = 2;
                Panel scr = GameCanvas.panel;
                scr.doRada();
                Panel scr2 = GameCanvas.panel;
                scr2.show();
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("sasid"))
            {
                Skill skill = AutoCombatModule.instance.GetSkillByIndex(int.Parse(commandText.Substring(5)));
                if (skill == null)
                {
                    return;
                }
                skill.template.icon_ner.value = false;
                AutoCombatModule.instance.perform(2, null);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("asid"))
            {
                Skill skill = AutoCombatModule.instance.GetSkillByIndex(int.Parse(commandText.Substring(4)));
                if (skill == null)
                {
                    return;
                }
                skill.template.icon_ner.value = true;
                AutoCombatModule.instance.perform(2, null);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("sid"))
            {
                Skill skill = AutoCombatModule.instance.GetSkillByIndex(int.Parse(commandText.Substring(3)));
                if (skill == null)
                {
                    return;
                }
                Char ch = Char.GetChar();
                if (ch.myskill == skill)
                {
                    return;
                }
                GameScr gc = GameScr.getNpcTask();
                gc.UseSkill(skill, false);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("six"))
            {
                int skIdx = int.Parse(commandText.Substring(3));
                if (GameScr.keySkill == null || skIdx < 0 || skIdx >= GameScr.keySkill.Length)
                {
                    return;
                }
                Skill skill = GameScr.keySkill[skIdx];
                if (skill == null)
                {
                    return;
                }
                Char ch = Char.GetChar();
                if (ch == null || ch.myskill == skill)
                {
                    return;
                }
                GameScr gc = GameScr.getNpcTask();
                if (gc != null)
                {
                    gc.UseSkill(skill, false);
                }
                return;
            }
            else if (commandText.StartsWith("chat:"))
            {
                string sub = commandText.Substring(5);
                if (owner.LoadAutoItemList(sub))
                {
                    return;
                }
                Service svc = Service.GetInstance();
                if (svc != null) svc.chatPublic(sub);
                return;
            }
            else if (commandText.StartsWith("gomap "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int v = int.Parse(parts[1]);
                AutoMapEngine.instance.goToMap(v);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("key "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2 || string.IsNullOrEmpty(parts[1]))
                {
                    goto LAB_101a1b4c;
                }
                string low = parts[1].ToLower();
                char c = low[0];
                owner.HandleMenuCommand(c);
                return;
            }
            else if (commandText.StartsWith("uphp "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int v = int.Parse(parts[1]);
                AutoStatUpSettings inst = AutoStatUpSettings.instance;
                inst.AddAllocation(0, v);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("upmp "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int v = int.Parse(parts[1]);
                AutoStatUpSettings inst = AutoStatUpSettings.instance;
                inst.AddAllocation(1, v);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("upsd "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int v = int.Parse(parts[1]);
                AutoStatUpSettings inst = AutoStatUpSettings.instance;
                inst.AddAllocation(2, v);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("upar "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int v = int.Parse(parts[1]);
                AutoStatUpSettings inst = AutoStatUpSettings.instance;
                inst.AddAllocation(3, v);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("upcr "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int v = int.Parse(parts[1]);
                AutoStatUpSettings inst = AutoStatUpSettings.instance;
                inst.AddAllocation(4, v);
                return;
                goto LAB_101a1b51;
            }
            else if (commandText.StartsWith("menu "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int v = int.Parse(parts[1]);
                Menu menu = GameCanvas.menu;
                if (menu == null || menu.menuItems == null || v < 0 || v >= menu.menuItems.Size())
                {
                    return;
                }
                object obj = menu.menuItems.Get(v);
                Command cmd = (Command)obj;
                owner.RunCommandWithArg(cmd, v);
                return;
            }
            else if (commandText.StartsWith("buy "))
            {
                string[] parts = commandText.Split(' ');
                if (parts.Length < 3)
                {
                    goto LAB_101a1b4c;
                }
                int wantId = int.Parse(parts[1]);
                uint oi = 0u;
                while (true)
                {
                    Char ch = Char.GetChar();
                    if (ch == null || ch.arrItemShop == null || ch.arrItemShop.Length <= (int)oi)
                    {
                        return;
                    }
                    Item[] row = ch.arrItemShop[oi];
                    if (row != null)
                    {
                        uint ii = 0u;
                        while ((int)ii < row.Length)
                        {
                            Item it = row[ii];
                            if (it != null && it.template != null)
                            {
                                if (it.template.id == wantId)
                                {
                                    AutoItemModule aim = AutoItemModule.instance;
                                    int cnt = int.Parse(parts[2]);
                                    aim.StartUseItem(it, cnt);
                                    return;
                                }
                            }
                            ii = ii + 1u;
                        }
                    }
                    oi = oi + 1u;
                }
            }
            else if (commandText.StartsWith("mgh "))
            {
                string[] parts = commandText.Split(' ');
                if (owner.coroutine_jpd != null)
                {
                    return;
                }
                if (parts.Length < 2)
                {
                    goto LAB_101a1b4c;
                }
                int a = int.Parse(parts[1]);
                if (parts.Length < 3)
                {
                    goto LAB_101a1b4c;
                }
                int b = int.Parse(parts[2]);
                if (parts.Length < 4)
                {
                    goto LAB_101a1b4c;
                }
                int c = int.Parse(parts[3]);
                System.Collections.IEnumerator routine = owner.RunPositionLoop(a, b, c);
                owner.coroutine_jpd = Main.main.StartCoroutine(routine);
                return;
                goto LAB_101a1b51;
            }
            else
            {
                AutoController.SendCmdErr(eu_jkd, commandText, "Lenh khong ho tro");
                return;
            }
        }
        Char chF = Char.GetChar();
        if (chF.isMoving)
        {
            return;
        }
    }
    else
    {
        Char chU = Char.GetChar();
        if (!chU.isMoving)
        {
            return;
        }
    }
    AutoFusionModule.instance.DoFusion();
    return;
    goto LAB_101a1b51;
    LAB_101a1009:
    Service svcT1 = Service.GetInstance();
    svcT1.SendTwoBytes(4, (sbyte)tailIdx);
    return;
    goto LAB_101a1b51;
    LAB_101a0e82:
    Service svcT2 = Service.GetInstance();
    svcT2.useItem(0, 1, (sbyte)tailItem.indexUI, -1);
    return;
    goto LAB_101a1b51;
    LAB_101a0cc4:
    Char chT3 = Char.GetChar();
    if (chT3.arrItemBody.Length < 6)
    {
        goto LAB_101a1b4c;
    }
    if (chT3.arrItemBody[5] != null)
    {
        AutoController ownT3 = owner;
        chT3 = Char.GetChar();
        if (chT3.arrItemBody.Length < 6)
        {
            goto LAB_101a1b4c;
        }
        ownT3.targetName = chT3.arrItemBody[5].getUpgradestring();
    }
    Service svcT3 = Service.GetInstance();
    svcT3.SendTwoBytes(4, (sbyte)tailItem.indexUI);
    return;
    goto LAB_101a1b51;
    LAB_101a0b9c:
    Service svcT4 = Service.GetInstance();
    svcT4.SendTwoBytes(4, (sbyte)tailItem.indexUI);
    owner.targetName = "";
    return;
    goto LAB_101a1b51;
    LAB_101a1b4c:
    AutoController.SendCmdErr(eu_jkd, commandText, "Sai cu phap hoac thieu tham so");
    return;
    LAB_101a1b51:
    return;
    } catch (Exception ex) {
        AutoController.SendCmdErr(eu_jkd, commandText, ex.Message);
        return;
    }
}
}


