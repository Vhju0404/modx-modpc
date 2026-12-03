// AutoControlArbiter — MOD X - H TEAM (ModX_Game).
using System.Collections.Generic;

public static class AutoControlArbiter
{
    public enum ControlMode
    {
        None = 0,
        IdleMove = 1,
        Train = 2,
        Stun = 3,
        AttackChar = 4,
        Yardrat = 5,
        Boss = 6,
        Whis = 7,
        DailyTask = 8,
        SpecialTrain = 9,
        Meetup = 10,
        NrdRecall = 11
    }

    private static long lastMap81RequestMs;
    private static bool prevSpecialTrainActive;

    public static void SyncSpecialTrainEdge(bool active)
    {
        if (active && !prevSpecialTrainActive)
        {
            prevSpecialTrainActive = true;
            AcquireMode(ControlMode.SpecialTrain, true);
            return;
        }
        if (!active)
        {
            prevSpecialTrainActive = false;
        }
    }

    public static void AcquireMode(ControlMode mode, bool notify = true)
    {
        List<string> stopped = StopConflictingModes(mode);
        if (notify && stopped.Count > 0 && GameScr.ds_hvx != null)
        {
            string label = mode == ControlMode.Meetup ? "hội quân Boss" : mode.ToString();
            GameScr.ds_hvx.HandleSystemMessage("Đã dừng " + string.Join(", ", stopped) + " để " + label, 0);
        }
    }

    public static bool CanRun(ControlMode mode)
    {
        if (AutoMapEngine.instance != null && AutoMapEngine.instance.IsMapLoadingSafe())
        {
            return false;
        }
        bool nrdBusy = IsNrdRecallBusy();
        bool meetupBusy = AutoController.instance != null && AutoController.instance.IsMeetupActive();
        bool specialBusy = AutoCombatModule.instance != null && AutoCombatModule.instance.flagAutoTrainSpecialSkill != null && AutoCombatModule.instance.flagAutoTrainSpecialSkill.value;
        bool dailyBusy = AutoDailyTaskModule.instance != null && AutoDailyTaskModule.instance.flagEnabled != null && AutoDailyTaskModule.instance.flagEnabled.value;
        bool whisBusy = AutoBossModule.instance != null && AutoBossModule.instance.isRunning;
        bool bossOrPvpBusy = IsBossOrPvpBusy();

        if (mode == ControlMode.SpecialTrain)
        {
            SyncSpecialTrainEdge(specialBusy);
            return specialBusy && !nrdBusy && !meetupBusy;
        }
        if (mode == ControlMode.Meetup) return !nrdBusy;
        if (mode == ControlMode.NrdRecall) return true;
        if (nrdBusy || meetupBusy || specialBusy) return false;
        if (mode == ControlMode.DailyTask) return true;
        if (dailyBusy) return false;
        if (mode == ControlMode.Whis) return true;
        if (mode == ControlMode.Boss || mode == ControlMode.Yardrat || mode == ControlMode.AttackChar || mode == ControlMode.Stun) return true;
        if (mode == ControlMode.Train) return !whisBusy && !bossOrPvpBusy;
        if (mode == ControlMode.IdleMove)
        {
            if (AutoMapEngine.instance != null && AutoMapEngine.instance.targetMapId != -1) return false;
            bool trainBusy = AutoTrainModule.instance != null && ((AutoTrainModule.instance.boolSetting_juf != null && AutoTrainModule.instance.boolSetting_juf.value) || (AutoTrainModule.instance.gobackState != null && AutoTrainModule.instance.gobackState.kb_jsq != null && AutoTrainModule.instance.gobackState.kb_jsq.value));
            return !whisBusy && !bossOrPvpBusy && !trainBusy;
        }
        return true;
    }

    public static bool CanWriteFastCombatFlag(ControlMode mode)
    {
        if (mode == ControlMode.Train)
        {
            bool bossOn = AutoBossModule.instance != null && AutoBossModule.instance.flagAutoAttack != null && AutoBossModule.instance.flagAutoAttack.value;
            bool pvpOn = AutoAttackCharModule.instance != null && AutoAttackCharModule.instance.flagEnabled != null && AutoAttackCharModule.instance.flagEnabled.value;
            return !bossOn && !pvpOn && CanRun(ControlMode.Train);
        }
        return CanRun(mode);
    }

    public static bool CanGoToMap81()
    {
        if (!CanRun(ControlMode.SpecialTrain)) return false;
        if (AutoMapEngine.instance == null) return false;
        if (AutoMapEngine.instance.targetMapId == 0x81 && AutoMapEngine.instance.runningCoroutine != null) return false;
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - lastMap81RequestMs < 2000L) return false;
        lastMap81RequestMs = now;
        return true;
    }

    public static List<string> StopConflictingModes(ControlMode newMode)
    {
        List<string> stopped = new List<string>();
        if (newMode == ControlMode.None || newMode == ControlMode.IdleMove || newMode == ControlMode.Stun)
        {
            return stopped;
        }
        if (newMode != ControlMode.Train) StopTrain(stopped);
        if (newMode != ControlMode.DailyTask) StopDailyTask(stopped);
        if (newMode != ControlMode.Whis) StopWhis(stopped);
        if (newMode != ControlMode.Boss) StopBoss(stopped);
        if (newMode != ControlMode.Yardrat) StopYardrat(stopped);
        if (newMode != ControlMode.AttackChar) StopAttackChar(stopped);
        if (newMode != ControlMode.SpecialTrain) StopSpecialTrain(stopped);
        StopIdleMoves();
        if (newMode != ControlMode.Meetup && AutoController.instance != null)
        {
            AutoController.instance.CancelMeetupForPreemption();
        }
        return stopped;
    }

    private static bool IsNrdRecallBusy()
    {
        AutoRecallSettings recall = AutoRecallSettings.instance;
        bool whistleOn = recall != null && recall.autoWhistleEnabled != null && recall.autoWhistleEnabled.value;
        bool recallFlag = whistleOn && (recall.recallPending || (AutoController.instance != null && AutoController.instance.coroutine_jox != null));
        bool mapRecall = AutoMapEngine.instance != null && AutoMapEngine.instance.isRecalling;
        return recallFlag || mapRecall;
    }

    private static bool IsBossOrPvpBusy()
    {
        AutoBossModule boss = AutoBossModule.instance;
        bool bossBusy = boss != null && ((boss.flagAutoAttack != null && boss.flagAutoAttack.value) || (boss.flagOptimizeCoords != null && boss.flagOptimizeCoords.value));
        AutoAttackCharModule pvp = AutoAttackCharModule.instance;
        bool pvpBusy = pvp != null && pvp.flagEnabled != null && pvp.flagEnabled.value;
        return bossBusy || pvpBusy;
    }

    private static void StopTrain(List<string> stopped)
    {
        AutoTrainModule train = AutoTrainModule.instance;
        if (train == null) return;
        bool wasActive = (train.boolSetting_juf != null && train.boolSetting_juf.value) || (train.gobackState != null && train.gobackState.kb_jsq != null && train.gobackState.kb_jsq.value);
        if (!wasActive) return;
        if (train.boolSetting_juf != null) train.boolSetting_juf.value = false;
        if (train.gobackState != null && train.gobackState.kb_jsq != null) train.gobackState.kb_jsq.value = false;
        train.perform(2, null);
        stopped.Add("Auto Train");
    }

    private static void StopDailyTask(List<string> stopped)
    {
        AutoDailyTaskModule daily = AutoDailyTaskModule.instance;
        if (daily == null || daily.flagEnabled == null || !daily.flagEnabled.value) return;
        daily.Done();
        stopped.Add("Auto Nhiệm Vụ");
    }

    private static void StopWhis(List<string> stopped)
    {
        AutoBossModule boss = AutoBossModule.instance;
        if (boss == null || !boss.isRunning) return;
        boss.isRunning = false;
        if (DelayTimerManager.instance != null)
        {
            DelayTimerManager.instance.RemoveTimer(AutoBossModule.excludeListTimerKey);
        }
        stopped.Add("Auto Whis");
    }

    private static void StopBoss(List<string> stopped)
    {
        AutoBossModule boss = AutoBossModule.instance;
        if (boss == null || boss.flagAutoAttack == null || !boss.flagAutoAttack.value) return;
        boss.flagAutoAttack.value = false;
        boss.perform(2, null);
        stopped.Add("Auto Boss");
    }

    private static void StopYardrat(List<string> stopped)
    {
        AutoBossModule boss = AutoBossModule.instance;
        if (boss == null || boss.flagOptimizeCoords == null || !boss.flagOptimizeCoords.value) return;
        boss.flagOptimizeCoords.value = false;
        boss.perform(9, null);
        stopped.Add("Up Yardrat");
    }

    private static void StopAttackChar(List<string> stopped)
    {
        AutoAttackCharModule pvp = AutoAttackCharModule.instance;
        if (pvp == null || pvp.flagEnabled == null || !pvp.flagEnabled.value) return;
        pvp.flagEnabled.value = false;
        pvp.perform(2, null);
        stopped.Add("Tàn Sát Người");
    }

    private static void StopSpecialTrain(List<string> stopped)
    {
        AutoCombatModule combat = AutoCombatModule.instance;
        if (combat == null || combat.flagAutoTrainSpecialSkill == null || !combat.flagAutoTrainSpecialSkill.value) return;
        combat.flagAutoTrainSpecialSkill.value = false;
        prevSpecialTrainActive = false;
        stopped.Add("Up Skill Đặc Biệt");
    }

    private static void StopIdleMoves()
    {
        AutoMoveSettings move = AutoMoveSettings.instance;
        if (move == null || move.toggles == null) return;
        for (int i = 0; i < 3 && i < move.toggles.Length; i++)
        {
            if (move.toggles[i] != null && move.toggles[i].value)
            {
                move.toggles[i].value = false;
                move.perform(i + 1, null);
            }
        }
    }
}
