// AutoController.SocketDispatch — MOD X - H TEAM (Assembly-CSharp).
using System;
using System.Collections;
using UnityEngine;

public partial class AutoController
{
    private int lastTelemetryMapId = -1;
    private int lastTelemetryZoneId = -1;
    private Coroutine coroutineSocketCmd;
    private Coroutine coroutineGuard;
    private Coroutine coroutineAkv;

    public bool IsMeetupActive() { return meetupActive; }

    internal static bool TryHandleSkhOrProxyCommand(AutoController ctrl, string commandText) {
        if (string.IsNullOrEmpty(commandText) || ctrl == null) return false;
        if (commandText.StartsWith("skh_cfg ")) {
            AutoSkhModule.instance.ApplyProfile(AutoSkhProfile.FromBase64Wire(commandText.Substring(8).Trim()));
            return true;
        }
        if (commandText.Equals("skh_start")) { AutoSkhModule.instance.Start(null); return true; }
        if (commandText.Equals("skh_stop")) { AutoSkhModule.instance.Stop(true); return true; }
        if (commandText.StartsWith("proxy_set ")) {
            string msg;
            if (ProxyTunnelHelper.ApplyLiveProxy(ctrl, commandText.Substring(10).Trim(), out msg)) {
                if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(msg, 0);
                try { Socks5Session.closeSession(); } catch { }
                try { Session_ME2.GetInstance().close(); } catch { }
            } else if (GameScr.ds_hvx != null) {
                GameScr.ds_hvx.HandleSystemMessage(msg, 0);
            }
            return true;
        }
        if (commandText.Equals("proxy_rotate")) {
            if (ctrl.jw_joj != null && ctrl.jw_joj.isValid) {
                ProxyInfo next;
                if (ProxyTunnelHelper.TryRotateStickyProxy(ctrl.jw_joj, out next)) {
                    string msg;
                    ProxyTunnelHelper.ApplyLiveProxy(ctrl, ProxyTunnelHelper.BuildCanonical(next), out msg);
                    if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã xoay session IP mới, đang kết nối lại...", 0);
                } else {
                    ProxyTunnelHelper.TriggerExitIpProbe(ctrl.jw_joj, true);
                    if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đang kết nối lại Proxy để làm mới IP...", 0);
                }
                try { Socks5Session.closeSession(); } catch { }
                try { Session_ME2.GetInstance().close(); } catch { }
            }
            return true;
        }
        return false;
    }

    public void CancelMeetupForPreemption() {
        meetupActive = false;
        meetupTargetQuery = "";
    }

    internal static void SendCmdErr(GameSocketClient client, string command, string reason) {
        if (client == null || !client.isSocketConnected) return;
        string safeCmd = (command ?? "").Replace("\r", "").Replace("\n", "").Replace("|", "/");
        if (safeCmd.Length > 64) safeCmd = safeCmd.Substring(0, 64);
        string safeReason = (reason ?? "Lenh khong hop le").Replace("\r", "").Replace("\n", "").Replace("|", "/");
        client.SendText("CMD_ERR|" + safeCmd + "|" + safeReason);
    }

    private void StopAllAutomation() {
        followActive = false;
        followTargetQuery = "";
        meetupActive = false;
        meetupTargetQuery = "";
        companionEnabled = false;
        autoRevive = false;
        autoLastHit = false;
        autoEnterNrd = false;
        nrdEnterPending = false;
        stunTargetsActive = false;
        autoUpgradeRunning = false;
        if (DelayTimerManager.instance != null) {
            DelayTimerManager.instance.RemoveTimer(timerAutoRevive);
            DelayTimerManager.instance.RemoveTimer(timerAutoLastHit);
            DelayTimerManager.instance.RemoveTimer(timerCompanion);
            DelayTimerManager.instance.RemoveTimer(timerAutoEnterNrd);
            DelayTimerManager.instance.RemoveTimer(timerStunTargets);
            DelayTimerManager.instance.RemoveTimer(timerAutoUseItem);
            DelayTimerManager.instance.RemoveTimer(timerScanBooks);
            DelayTimerManager.instance.RemoveTimer(timerZoneChange);
        }
        if (AutoMapEngine.instance != null) {
            AutoMapEngine.instance.Close();
            AutoMapEngine.instance.pathfindAllowed = false;
        }
        if (AutoBossModule.instance != null) {
            if (AutoBossModule.instance.isRunning) AutoBossModule.instance.perform(5, null);
            if (AutoBossModule.instance.flagAutoAttack != null && AutoBossModule.instance.flagAutoAttack.value) {
                AutoBossModule.instance.flagAutoAttack.value = false;
                AutoBossModule.instance.perform(2, null);
            }
            if (AutoBossModule.instance.flagOptimizeCoords != null && AutoBossModule.instance.flagOptimizeCoords.value) {
                AutoBossModule.instance.flagOptimizeCoords.value = false;
                AutoBossModule.instance.perform(9, null);
            }
        }
        if (AutoAttackCharModule.instance != null && AutoAttackCharModule.instance.flagEnabled != null && AutoAttackCharModule.instance.flagEnabled.value) {
            AutoAttackCharModule.instance.flagEnabled.value = false;
            AutoAttackCharModule.instance.perform(2, null);
        }
        if (AutoDailyTaskModule.instance != null && AutoDailyTaskModule.instance.flagEnabled != null && AutoDailyTaskModule.instance.flagEnabled.value) {
            AutoDailyTaskModule.instance.Done();
        }
        if (AutoCombatModule.instance != null) {
            if (AutoCombatModule.instance.boolSetting_jrf != null) AutoCombatModule.instance.boolSetting_jrf.value = false;
            if (AutoCombatModule.instance.flagAutoStun != null) AutoCombatModule.instance.flagAutoStun.value = false;
            if (AutoCombatModule.instance.flagAutoTrainSpecialSkill != null) AutoCombatModule.instance.flagAutoTrainSpecialSkill.value = false;
            if (AutoCombatModule.instance.flagAntiShockDamage != null) AutoCombatModule.instance.flagAntiShockDamage.value = false;
            if (AutoCombatModule.instance.boolSetting_jrg != null && AutoCombatModule.instance.boolSetting_jrg.value) {
                AutoCombatModule.instance.boolSetting_jrg.value = false;
                AutoCombatModule.instance.perform(3, null);
            }
            if (DelayTimerManager.instance != null) DelayTimerManager.instance.RemoveTimer(AutoCombatModule.charStateTimerKey);
            if (Main.main != null && AutoCombatModule.instance.coroutine_jrl != null) {
                Main.main.StopCoroutine(AutoCombatModule.instance.coroutine_jrl);
                AutoCombatModule.instance.coroutine_jrl = null;
            }
            AutoControlArbiter.SyncSpecialTrainEdge(false);
        }
        if (AutoSkhModule.instance != null && AutoSkhModule.instance.isActive) {
            AutoSkhModule.instance.Stop(false);
        }
        if (AutoTrainModule.instance != null && AutoTrainModule.instance.boolSetting_juf != null) {
            AutoTrainModule.instance.boolSetting_juf.value = false;
            if (AutoTrainModule.instance.gobackState != null && AutoTrainModule.instance.gobackState.kb_jsq != null) {
                AutoTrainModule.instance.gobackState.kb_jsq.value = false;
            }
            if (AutoTrainModule.instance.itemFilter != null && AutoTrainModule.instance.itemFilter.boolSetting_jtj != null) {
                AutoTrainModule.instance.itemFilter.boolSetting_jtj.value = false;
            }
            if (AutoTrainModule.instance.progressTracker != null && AutoTrainModule.instance.progressTracker.boolSetting_jtr != null) {
                AutoTrainModule.instance.progressTracker.boolSetting_jtr.value = false;
            }
            if (AutoTrainModule.instance.conditionChecker != null && AutoTrainModule.instance.conditionChecker.boolSetting_jty != null) {
                AutoTrainModule.instance.conditionChecker.boolSetting_jty.value = false;
            }
            AutoTrainShopHelper.Shared.Reset();
            AutoPickupHelper.Shared.Reset();
            AutoTrainModule.instance.perform(2, null);
        }
        if (AutoMoveSettings.instance != null && AutoMoveSettings.instance.toggles != null) {
            for (int i = 0; i < AutoMoveSettings.instance.toggles.Length; i++) {
                if (AutoMoveSettings.instance.toggles[i] != null) AutoMoveSettings.instance.toggles[i].value = false;
                AutoMoveSettings.instance.perform(i + 1, null);
            }
        }
        if (AutoRecallSettings.instance != null) {
            if (AutoRecallSettings.instance.autoReviveTiming != null) AutoRecallSettings.instance.autoReviveTiming.value = false;
            AutoRecallSettings.instance.perform(1, null);
            if (AutoRecallSettings.instance.autoWhistleEnabled != null) AutoRecallSettings.instance.autoWhistleEnabled.value = false;
            AutoRecallSettings.instance.perform(2, null);
            if (AutoRecallSettings.instance.kb_jhd != null) AutoRecallSettings.instance.kb_jhd.value = false;
            AutoRecallSettings.instance.recallPending = false;
        }
        if (ServerScr.instance != null && ServerScr.instance.vecServer != null) ServerScr.instance.vecServer.value = false;
        if (Main.main != null) {
            if (coroutine_jox != null) { Main.main.StopCoroutine(coroutine_jox); coroutine_jox = null; }
            if (AutoMapEngine.instance != null) AutoMapEngine.instance.isRecalling = false;
            if (coroutine_joy != null) { Main.main.StopCoroutine(coroutine_joy); coroutine_joy = null; }
            if (coroutine_joz != null) { Main.main.StopCoroutine(coroutine_joz); coroutine_joz = null; }
            if (coroutine_jpa != null) { Main.main.StopCoroutine(coroutine_jpa); coroutine_jpa = null; }
            if (coroutine_jpc != null) { Main.main.StopCoroutine(coroutine_jpc); coroutine_jpc = null; }
            if (coroutine_jpd != null) { Main.main.StopCoroutine(coroutine_jpd); coroutine_jpd = null; }
            if (coroutine_jpe != null) { Main.main.StopCoroutine(coroutine_jpe); coroutine_jpe = null; }
            if (coroutine_jpu != null) { Main.main.StopCoroutine(coroutine_jpu); coroutine_jpu = null; }
            if (coroutineSocketCmd != null) { Main.main.StopCoroutine(coroutineSocketCmd); coroutineSocketCmd = null; }
            if (coroutineGuard != null) { Main.main.StopCoroutine(coroutineGuard); coroutineGuard = null; }
        }
        StopAkvLoop(false);
        isCommandBusy = false;
        capsuleUsed = false;
        guardRunning = false;
        Service.blockCheckController = false;
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Đã dừng toàn bộ Auto!", 0);
    }

    private static string NormalizeSocketHost(string host) {
        if (string.IsNullOrEmpty(host)) return "";
        string h = host.Trim().ToLowerInvariant();
        if (h == "localhost" || h == "::1" || h == "[::1]" || h == "0.0.0.0") return "127.0.0.1";
        return h;
    }

    private static bool AreEquivalentEndpoints(GameSocketClient a, GameSocketClient b) {
        if (a == null || b == null) return false;
        return a.port == b.port && string.Equals(NormalizeSocketHost(a.host), NormalizeSocketHost(b.host), StringComparison.Ordinal);
    }

    private void TickSocketTelemetry() {
        bool localConn = GameSocketClient.instance != null && GameSocketClient.instance.isSocketConnected;
        bool altConn = GameSocketClient.instanceAlt != null && GameSocketClient.instanceAlt.isSocketConnected;
        if (!localConn && !altConn) return;
        Char me = Char.GetChar();
        if (me == null) return;
        if (TileMap.mapID != lastTelemetryMapId || TileMap.zoneID != lastTelemetryZoneId) {
            lastTelemetryMapId = TileMap.mapID;
            lastTelemetryZoneId = TileMap.zoneID;
            lastTelemetryMs = 0L;
        }
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - lastTelemetryMs < 1000L) return;
        lastTelemetryMs = now;
        bool sendAlt = altConn && (!localConn || !AreEquivalentEndpoints(GameSocketClient.instance, GameSocketClient.instanceAlt));
        string charName = SanitizeTelemetryField(me.GetIdText());
        string mapName = SanitizeTelemetryField(SafeMapName(TileMap.mapID));
        int fpsVal = Main.main != null ? Main.main.fps : 0;
        string exitIp = SanitizeTelemetryField(ProxyTunnelHelper.GetCurrentExitIp());
        string stateLine = string.Concat(new string[] {
            "STATE|", charName, "|", TileMap.mapID.ToString(), "|", mapName, "|",
            TileMap.zoneID.ToString(), "|", me.cHP.ToString(), "|", me.cMaxHP.ToString(), "|",
            me.cMP.ToString(), "|", me.cMaxMP.ToString(), "|", me.cPower.ToString(), "|",
            selectedServer.ToString(), "|", fpsVal.ToString(), "|", nrdId.ToString(), "|", exitIp
        });
        if (localConn) GameSocketClient.instance.SendText(stateLine);
        if (sendAlt) GameSocketClient.instanceAlt.SendText(stateLine);

        string bossName = null;
        if (GameScr.ll_hpz != null) {
            for (int i = 0; i < GameScr.ll_hpz.Size(); i++) {
                Char c = GameScr.ll_hpz.Get(i) as Char;
                if (c != null && c.hasRedName && !string.IsNullOrEmpty(c.currStrLevel)) { bossName = c.GetIdText(); break; }
            }
        }
        if (string.IsNullOrEmpty(bossName) && GameScr.ll_hqd != null) {
            for (int i = 0; i < GameScr.ll_hqd.Size(); i++) {
                Mob mob = GameScr.ll_hqd.Get(i) as Mob;
                if (mob != null && mob.status != 0 && mob.status != 1 && mob.mp > 0 && !mob.isMobMe &&
                    (mob is NewBoss || mob is BachTuoc || mob is BigBoss || mob is BigBoss2)) {
                    MobTemplate tpl = mob.GetSkill();
                    bossName = tpl != null && !string.IsNullOrEmpty(tpl.name) ? tpl.name : "Boss";
                    break;
                }
            }
        }
        if (!string.IsNullOrEmpty(bossName)) {
            string cleanBoss = SanitizeTelemetryField(bossName);
            string key = string.Concat(cleanBoss, "|", TileMap.mapID.ToString(), "|", TileMap.zoneID.ToString());
            if (key != lastBossReportKey || now - lastBossReportMs >= 15000L) {
                lastBossReportKey = key;
                lastBossReportMs = now;
                string bossLine = string.Concat(new string[] {
                    "BOSS_FOUND|", charName, "|", cleanBoss, "|",
                    TileMap.mapID.ToString(), "|", mapName, "|", TileMap.zoneID.ToString()
                });
                if (localConn) GameSocketClient.instance.SendText(bossLine);
                if (sendAlt) GameSocketClient.instanceAlt.SendText(bossLine);
            }
        }
    }

    public void StartSocketMove(int lockIndex) {
        if (isCommandBusy || Main.main == null) return;
        coroutineSocketCmd = Main.main.StartCoroutine(MoveCoroutine(lockIndex));
    }

    public void StartSocketWorker() {
        if (isCommandBusy || Main.main == null) return;
        coroutineSocketCmd = Main.main.StartCoroutine(WorkerCoroutine());
    }

    public void StartSocketPatrol() {
        if (capsuleUsed || Main.main == null) return;
        capsuleUsed = true;
        coroutineSocketCmd = Main.main.StartCoroutine(PatrolCoroutine());
    }

    public void StartSocketChase(int zoneId) {
        if (isCommandBusy || Main.main == null) return;
        coroutineSocketCmd = Main.main.StartCoroutine(ChaseCoroutine(zoneId));
    }

    public void StartSocketFollow(int charId) {
        if (isCommandBusy || Main.main == null) return;
        coroutineSocketCmd = Main.main.StartCoroutine(FollowCoroutine(charId));
    }

    public void StopAkvLoop(bool notify = false) {
        if (Main.main != null && coroutineAkv != null) {
            Main.main.StopCoroutine(coroutineAkv);
        }
        coroutineAkv = null;
        if (notify && GameScr.ds_hvx != null) {
            GameScr.ds_hvx.HandleSystemMessage("[Mod] Auto Akv: OFF", 0);
        }
    }

    public void StartAkvLoop() {
        if (Main.main == null) return;
        if (coroutineAkv != null) {
            StopAkvLoop(true);
            return;
        }
        coroutineAkv = Main.main.StartCoroutine(AkvAttackCoroutine());
        if (GameScr.ds_hvx != null) {
            GameScr.ds_hvx.HandleSystemMessage("[Mod] Auto Akv: ON", 0);
        }
    }

    private IEnumerator AkvAttackCoroutine() {
        try {
            while (Main.main != null && Socks5Session.GetInstance() != null && Socks5Session.GetInstance().IsConnected()) {
                Char me = Char.GetChar();
                Mob target = me != null ? me.mobFocus : null;
                if (me == null || me.cHP <= 0 || me.status == 14 || target == null || target.mp <= 0 || target.status == 0 || target.status == 1) {
                    yield return new WaitForSecondsRealtime(0.05f);
                } else {
                    Service svc = Service.GetInstance();
                    if (svc != null) svc.Method_Attack(target);
                    long skillCd = (me.myskill != null && me.myskill.template != null) ? Math.Min(me.myskill.GetCooldownDuration(), 1500L) : 1000L;
                    long minDelayMs = Math.Max(1000L, skillCd);
                    long delayMs = guardDelay > minDelayMs ? (long)guardDelay : minDelayMs;
                    yield return new WaitForSecondsRealtime(delayMs / 1000f);
                }
            }
        } finally {
            coroutineAkv = null;
        }
    }

    private void StartGuardCoroutine(IEnumerator routine) {
        if (Main.main == null || routine == null) return;
        if (coroutineGuard != null) { Main.main.StopCoroutine(coroutineGuard); coroutineGuard = null; }
        guardRunning = false;
        coroutineGuard = Main.main.StartCoroutine(routine);
    }

    public void StartTriggerBomb() {
        Char meBomb = Char.GetChar();
        if (meBomb == null || meBomb.planet != 2) return;
        HandleMenuCommand(0x73);
        StartGuardCoroutine(TriggerBombCoroutine());
    }

    public void StartUseSkillSlot(int slotIndex) {
        StartGuardCoroutine(UseSkillSlotCoroutine(slotIndex));
    }

    private static Item FindCapsuleItem(Char ch) {
        Item[] bag = ch != null ? ch.arrItemBag : null;
        if (bag == null) return null;
        for (int i = 0; i < bag.Length; i++) {
            Item item = bag[i];
            if (item != null && item.template != null && (item.template.id == 0xc2 || item.template.id == 0xc1)) return item;
        }
        return null;
    }

    private IEnumerator WorkerCoroutine() {
        isCommandBusy = true;
        try {
            if (AutoCombatModule.instance.GetSkillByIndex(14) != null) yield break;
            Char ch = Char.GetChar();
            Service svc = Service.GetInstance();
            if (ch == null || ch.arrItemBag == null || svc == null) yield break;
            if (ch.myskill != null && GameScr.getNpcTask() != null) GameScr.getNpcTask().UseSkill(null, false);
            if (GameCanvas.panel != null) GameCanvas.panel.stringArray_lzg = null;
            Item target = FindCapsuleItem(ch);
            if (target != null) svc.useItem(0, 1, (sbyte)(target.indexUI & 0xff), -1);
            int timeout = 1000;
            while (GameCanvas.panel != null && GameCanvas.panel.stringArray_lzg == null) {
                yield return new WaitForSecondsRealtime(0.01f);
                timeout--;
                if (timeout < 1) yield break;
            }
            Service.blockCheckController = true;
            checkReplied = true;
            svc.setLockInventory(0);
            int waited = 0;
            while (waited < 300 && checkReplied) { yield return new WaitForSecondsRealtime(0.01f); waited++; }
            yield return new WaitForSecondsRealtime(2f);
            HandleMenuCommand(0x73);
            if (AutoRecallSettings.instance.kb_jhm.value) ShowNoTargetMessage();
            yield return new WaitForSecondsRealtime(1.1f);
            svc.sendAction(7);
            for (int j = 300; j > 0; j--) { yield return new WaitForSecondsRealtime(0.01f); HandleMenuCommand(0x73); }
        } finally {
            isCommandBusy = false;
            Service.blockCheckController = false;
            Service svcEnd = Service.GetInstance();
            if (svcEnd != null) svcEnd.sendCheckController();
        }
    }

    private IEnumerator MoveCoroutine(int a) {
        isCommandBusy = true;
        try {
            if (GameCanvas.panel != null) GameCanvas.panel.stringArray_lzg = null;
            Service svc = Service.GetInstance();
            if (svc == null) yield break;
            int tries = 10;
            while (tries > 0 && GameCanvas.panel != null && GameCanvas.panel.stringArray_lzg == null) {
                tries--;
                Item item = FindCapsuleItem(Char.GetChar());
                if (item != null) svc.useItem(0, 1, (sbyte)item.indexUI, -1);
                yield return new WaitForSecondsRealtime(0.1f);
                for (int j = 0; j < 10; j++) {
                    if (GameCanvas.panel != null && GameCanvas.panel.stringArray_lzg != null) break;
                    yield return new WaitForSecondsRealtime(0.1f);
                }
            }
            checkReplied = true;
            svc.setLockInventory(a);
            int w = 0;
            while (w < 300 && checkReplied) { yield return new WaitForSecondsRealtime(0.01f); w++; }
            yield return new WaitForSecondsRealtime(2f);
            HandleMenuCommand(0x73);
            if (AutoRecallSettings.instance.kb_jhm.value) ShowNoTargetMessage();
            yield return new WaitForSecondsRealtime(1.1f);
            StartGuardCoroutine(TriggerBombCoroutine());
            for (int k = 300; k > 0; k--) { yield return new WaitForSecondsRealtime(0.01f); HandleMenuCommand(0x73); }
        } finally {
            isCommandBusy = false;
        }
    }

    private IEnumerator PatrolCoroutine() {
        capsuleUsed = true;
        try {
            Service svc = Service.GetInstance();
            if (svc == null) yield break;
            Item item = FindCapsuleItem(Char.GetChar());
            if (item != null) svc.useItem(0, 1, (sbyte)item.indexUI, -1);
            yield return new WaitForSecondsRealtime(0.5f);
            svc.setLockInventory(0);
            yield return new WaitForSecondsRealtime(1f);
        } finally {
            capsuleUsed = false;
        }
    }

    private IEnumerator ChaseCoroutine(int a) {
        isCommandBusy = true;
        try {
            Service svc = Service.GetInstance();
            if (svc == null) yield break;
            int start = TileMap.zoneID;
            svc.requestItemInfo(a, -1);
            yield return new WaitForSecondsRealtime(0.01f);
            int i = 1000;
            while (start == TileMap.zoneID) {
                yield return new WaitForSecondsRealtime(0.01f);
                i--;
                if (i < 1) yield break;
            }
            HandleMenuCommand(0x73);
            if (Main.main != null)
            {
                StartGuardCoroutine(TriggerBombCoroutine());
                if (coroutineGuard != null) yield return coroutineGuard;
            }
            for (int j = 300; j > 0; j--) { yield return new WaitForSecondsRealtime(0.01f); HandleMenuCommand(0x73); }
        } finally {
            isCommandBusy = false;
        }
    }

    private IEnumerator FollowCoroutine(int a) {
        isCommandBusy = true;
        try {
            Service svc = Service.GetInstance();
            if (svc == null) yield break;
            svc.gotoPlayer(a);
            yield return new WaitForSecondsRealtime(0.01f);
            int i = 1000;
            while (GameScr.GetCharById(a) == null) {
                yield return new WaitForSecondsRealtime(0.01f);
                i--;
                if (i < 1) yield break;
            }
            HandleMenuCommand(0x73);
            StartGuardCoroutine(TriggerBombCoroutine());
            for (int j = 300; j > 0; j--) { yield return new WaitForSecondsRealtime(0.01f); HandleMenuCommand(0x73); }
        } finally {
            isCommandBusy = false;
        }
    }

    private IEnumerator TriggerBombCoroutine() {
        guardRunning = true;
        try {
            if (guardDelay > 0) yield return new WaitForSecondsRealtime(guardDelay / 1000f);
            Char meGuard = Char.GetChar();
            if (meGuard == null || meGuard.planet != 2) yield break;
            if (AutoCombatModule.instance.boolSetting_jrp.value) {
                if (AutoCombatModule.instance.boolSetting_jro.value) {
                    Skill shield = AutoCombatModule.instance.GetSkillByIndex(0x13);
                    if (shield != null) {
                        if (meGuard.myskill != shield) { Service.GetInstance().activeAccProtect(0x13); meGuard.myskill = shield; }
                        Service.GetInstance().sendAction(9);
                    }
                }
                Skill bomb = AutoCombatModule.instance.GetSkillByIndex(0xe);
                if (bomb != null) {
                    if (meGuard.myskill != bomb) { Service.GetInstance().activeAccProtect(0xe); meGuard.myskill = bomb; }
                    if (AutoCombatModule.instance.boolSetting_jrr.value) Service.GetInstance().requestItemInfo(TileMap.zoneID, -1);
                    Service.GetInstance().sendAction(7);
                }
                yield break;
            }
            GameScr scrGuard = GameScr.getNpcTask();
            if (scrGuard == null) yield break;
            if (AutoCombatModule.instance.boolSetting_jro.value) {
                Skill shield = AutoCombatModule.instance.GetSkillByIndex(0x13);
                if (shield != null) {
                    if (meGuard.myskill != shield) { scrGuard.UseSkill(shield, true); yield return new WaitForSecondsRealtime(0.15f); }
                    scrGuard.UseSkill(shield, true);
                    yield return new WaitForSecondsRealtime(0.15f);
                }
            }
            Skill bombSkill = AutoCombatModule.instance.GetSkillByIndex(0xe);
            if (bombSkill == null && GameScr.keySkill != null && GameScr.keySkill.Length > 4) bombSkill = GameScr.keySkill[4];
            if (bombSkill == null) yield break;
            if (meGuard.myskill != bombSkill) { scrGuard.UseSkill(bombSkill, true); yield return new WaitForSecondsRealtime(0.15f); }
            scrGuard.UseSkill(bombSkill, true);
        } finally {
            guardRunning = false;
            coroutineGuard = null;
        }
    }

    private IEnumerator UseSkillSlotCoroutine(int slotIndex) {
        guardRunning = true;
        try {
            if (guardDelay > 0) yield return new WaitForSecondsRealtime(guardDelay / 1000f);
            Char meGuard = Char.GetChar();
            if (meGuard == null || GameScr.keySkill == null || slotIndex < 0 || slotIndex >= GameScr.keySkill.Length) yield break;
            GameScr scrGuard = GameScr.getNpcTask();
            Skill target = GameScr.keySkill[slotIndex];
            if (scrGuard == null || target == null) yield break;
            if (meGuard.myskill != target) { scrGuard.UseSkill(target, true); yield return new WaitForSecondsRealtime(0.15f); }
            scrGuard.UseSkill(target, true);
        } finally {
            guardRunning = false;
            coroutineGuard = null;
        }
    }
}
