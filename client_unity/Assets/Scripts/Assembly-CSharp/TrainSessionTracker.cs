// TrainSessionTracker — MOD X - H TEAM (ModX_Game).
// 1 Nguồn Sự Thật (SSOT) cho toàn bộ bộ đếm phiên Up Vàng / Up SM / Up SKH & CombatAnalytics:
// - SM/TN (cmd=-3), Vàng (cmd=6/95/-30.4), Nhặt đồ (cmd=-20): cộng dồn delta dương, bảo toàn khi tiêu TN/mua đồ.
// - Đòn đánh/phút, Quái hạ/phút, Tổng quái hạ, Tỷ lệ Trúng/Hụt: gắn trực tiếp gói đánh (cmd 54/-4/67)
//   đối chiếu phản hồi thật từ server (cmd=-9/-12/-3), chống trùng AoE & chống tính nhầm quái người lạ.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public sealed class TrainSessionTracker
{
    public const long HitConfirmWindowMs = 1100L;
    public const long ExpFallbackWindowMs = 900L;
    public const long KillAttributionWindowMs = 2500L;
    public const long KillDedupWindowMs = 500L;
    public const long InitialExtraMarginMs = 24L;
    public const long MinExtraMarginMs = 6L;
    public const long MaxExtraMarginMs = 260L;
    public const long InitialServerFloorMs = 415L;
    public const long HardMinAutoCdMs = 385L;
    public const long MaxServerFloorMs = 560L;
    public const long MultiSkillComboOverlapMs = 210L;
    public const long WallLockDurationMs = 60000L;
    private const int MaxPendingAttacks = 16;
    private const int MaxTrackedMobs = 64;

    public static readonly TrainSessionTracker Shared = new TrainSessionTracker();

    private struct CombatBucket
    {
        public long GainedPower;
        public long GainedPotential;
        public long GainedGold;
        public long PickedGold;
        public int PickedCount;
        public int AttacksSent;
        public int AttacksHit;
        public int AttacksMissed;
        public int MobsKilled;

        public void Clear()
        {
            GainedPower = 0L;
            GainedPotential = 0L;
            GainedGold = 0L;
            PickedGold = 0L;
            PickedCount = 0;
            AttacksSent = 0;
            AttacksHit = 0;
            AttacksMissed = 0;
            MobsKilled = 0;
        }
    }

    private struct PendingAttack
    {
        public bool Active;
        public long SentMs;
        public long BaseCdMs;
        public long EffCdMs;
        public bool UsedFloor;
        public bool CountedInTrain;
        public bool ResolvedHit;
        public int TargetCount;
        public int T0, T1, T2, T3, T4, T5, T6, T7;

        public void AddTarget(int mobId)
        {
            if (mobId < 0 || TargetCount >= 8) return;
            for (int i = 0; i < TargetCount; i++) if (GetTarget(i) == mobId) return;
            switch (TargetCount)
            {
                case 0: T0 = mobId; break;
                case 1: T1 = mobId; break;
                case 2: T2 = mobId; break;
                case 3: T3 = mobId; break;
                case 4: T4 = mobId; break;
                case 5: T5 = mobId; break;
                case 6: T6 = mobId; break;
                case 7: T7 = mobId; break;
            }
            TargetCount++;
        }

        private int GetTarget(int idx)
        {
            switch (idx)
            {
                case 0: return T0;
                case 1: return T1;
                case 2: return T2;
                case 3: return T3;
                case 4: return T4;
                case 5: return T5;
                case 6: return T6;
                case 7: return T7;
                default: return -1;
            }
        }

        public bool Contains(int mobId)
        {
            for (int i = 0; i < TargetCount; i++) if (GetTarget(i) == mobId) return true;
            return false;
        }
    }

    private bool inWorld;
    private int trackedCharId = -1;
    private long sessionStartMs;
    private bool trainActive;
    private long trainStartMs;
    private CombatBucket session;
    private CombatBucket train;

    private readonly PendingAttack[] pending = new PendingAttack[MaxPendingAttacks];
    private int pendingHead;
    private int pendingCount;
    private int lastPushedSlot = -1;

    private readonly Dictionary<int, long> mobAttackedAtMs = new Dictionary<int, long>();
    private readonly Dictionary<int, bool> mobAttackedInTrain = new Dictionary<int, bool>();
    private readonly Dictionary<int, long> mobLastKilledAtMs = new Dictionary<int, long>();

    private long extraMarginMs = InitialExtraMarginMs;
    private long dynamicFloorMs = InitialServerFloorMs;
    private long wallFloorMs;
    private long wallFloorUntilMs;
    private long wallMarginMs;
    private long wallMarginUntilMs;
    private long lastQueriedBaseCdMs;
    private long lastQueriedEffCdMs;
    private bool lastQueriedUsedFloor;
    private long lastDirectMobHitAckMs;
    private int aimdCleanStreak;
    private int aimdMissStreak;
    private int aimdBackoffEvents;
    private int aimdRecentMissMask;
    private int aimdRecentSamples;

    public long ExtraMarginMs { get { return extraMarginMs; } }
    public long DynamicFloorMs { get { return dynamicFloorMs; } }
    public long DisplayMarginMs
    {
        get
        {
            return (lastQueriedBaseCdMs > 0L && lastQueriedEffCdMs > lastQueriedBaseCdMs)
                ? (lastQueriedEffCdMs - lastQueriedBaseCdMs)
                : extraMarginMs;
        }
    }

    public bool InWorld { get { return inWorld; } }
    public bool TrainActive { get { return trainActive; } }
    public long SessionStartMs { get { return sessionStartMs; } }
    public long TrainStartMs { get { return trainStartMs; } }

    public long ActiveStartMs { get { return trainActive && trainStartMs > 0L ? trainStartMs : sessionStartMs; } }
    public long ActiveGainedPower { get { return trainActive ? train.GainedPower : session.GainedPower; } }
    public long ActiveGainedPotential { get { return trainActive ? train.GainedPotential : session.GainedPotential; } }
    public long ActiveGainedGold { get { return trainActive ? train.GainedGold : session.GainedGold; } }
    public long ActivePickedGold { get { return trainActive ? train.PickedGold : session.PickedGold; } }
    public int ActivePickedCount { get { return trainActive ? train.PickedCount : session.PickedCount; } }
    public int ActiveAttacksSent { get { return trainActive ? train.AttacksSent : session.AttacksSent; } }
    public int ActiveAttacksHit { get { return trainActive ? train.AttacksHit : session.AttacksHit; } }
    public int ActiveAttacksMissed { get { return trainActive ? train.AttacksMissed : session.AttacksMissed; } }
    public int ActiveMobsKilled { get { return trainActive ? train.MobsKilled : session.MobsKilled; } }

    private void ClearCombatTracking()
    {
        for (int i = 0; i < pending.Length; i++) pending[i] = default(PendingAttack);
        pendingHead = 0;
        pendingCount = 0;
        lastPushedSlot = -1;
        mobAttackedAtMs.Clear();
        mobAttackedInTrain.Clear();
        mobLastKilledAtMs.Clear();
    }

    public void ResetAllForTest()
    {
        inWorld = false;
        trackedCharId = -1;
        sessionStartMs = 0L;
        trainActive = false;
        trainStartMs = 0L;
        session.Clear();
        train.Clear();
        ClearCombatTracking();
        extraMarginMs = InitialExtraMarginMs;
        dynamicFloorMs = InitialServerFloorMs;
        wallFloorMs = 0L;
        wallFloorUntilMs = 0L;
        wallMarginMs = 0L;
        wallMarginUntilMs = 0L;
        lastQueriedBaseCdMs = 0L;
        lastQueriedEffCdMs = 0L;
        lastQueriedUsedFloor = false;
        lastDirectMobHitAckMs = 0L;
        aimdCleanStreak = 0;
        aimdMissStreak = 0;
        aimdBackoffEvents = 0;
        aimdRecentMissMask = 0;
        aimdRecentSamples = 0;
    }

    public long ComputeAdaptiveCooldown(int skillType, long baseCooldownMs)
    {
        long cd = baseCooldownMs > 0L ? baseCooldownMs : 0L;
        if (skillType == 0x14 || skillType == 0x16 || skillType == 7 || skillType == 0x12 || skillType == 0x17)
        {
            return cd + 500L;
        }
        long raw = cd + extraMarginMs;
        bool usedFloor = raw < dynamicFloorMs;
        long eff = usedFloor ? dynamicFloorMs : raw;
        if (eff < HardMinAutoCdMs)
        {
            eff = HardMinAutoCdMs;
            usedFloor = true;
        }
        lastQueriedBaseCdMs = cd;
        lastQueriedEffCdMs = eff;
        lastQueriedUsedFloor = usedFloor;
        return eff;
    }

    private void RecordAimdHit(PendingAttack shot, long nowMs)
    {
        aimdCleanStreak++;
        aimdMissStreak = 0;
        aimdRecentMissMask = (aimdRecentMissMask << 1) & 0x03FF;
        if (aimdRecentSamples < 10) aimdRecentSamples++;
        if (shot.UsedFloor)
        {
            long minFloor = (wallFloorMs > HardMinAutoCdMs && nowMs < wallFloorUntilMs) ? wallFloorMs : HardMinAutoCdMs;
            if (aimdCleanStreak >= 20 && dynamicFloorMs > minFloor)
            {
                aimdCleanStreak = 0;
                dynamicFloorMs -= 4L;
                if (dynamicFloorMs < minFloor) dynamicFloorMs = minFloor;
            }
            return;
        }
        long minMargin = (wallMarginMs > MinExtraMarginMs && nowMs < wallMarginUntilMs) ? wallMarginMs : MinExtraMarginMs;
        int needed = extraMarginMs > 44L ? 10 : (extraMarginMs <= 18L ? 16 : (aimdBackoffEvents == 0 ? 8 : (aimdBackoffEvents == 1 ? 12 : 16)));
        int step = extraMarginMs > 44L ? 4 : (extraMarginMs <= 18L ? 2 : (aimdBackoffEvents == 0 ? 4 : (aimdBackoffEvents == 1 ? 3 : 2)));
        if (aimdCleanStreak >= needed && extraMarginMs > minMargin)
        {
            aimdCleanStreak = 0;
            extraMarginMs -= step;
            if (extraMarginMs < minMargin) extraMarginMs = minMargin;
        }
    }

    private void RecordAimdMiss(PendingAttack shot, long nowMs)
    {
        aimdCleanStreak = 0;
        aimdMissStreak++;
        aimdRecentMissMask = ((aimdRecentMissMask << 1) | 1) & 0x03FF;
        if (aimdRecentSamples < 10) aimdRecentSamples++;
        int missesIn10 = 0;
        for (int b = 0; b < aimdRecentSamples; b++) if (((aimdRecentMissMask >> b) & 1) != 0) missesIn10++;
        if (aimdMissStreak >= 2 || (aimdRecentSamples >= 3 && missesIn10 >= 2))
        {
            if (aimdBackoffEvents < 3) aimdBackoffEvents++;
            aimdMissStreak = 0;
            if (shot.UsedFloor || (shot.EffCdMs > 0L && shot.EffCdMs <= dynamicFloorMs + 4L))
            {
                long rejFloor = shot.EffCdMs > 0L ? shot.EffCdMs : dynamicFloorMs;
                wallFloorMs = Math.Min(MaxServerFloorMs, rejFloor + 10L);
                wallFloorUntilMs = nowMs + WallLockDurationMs;
                long bumped = Math.Max(dynamicFloorMs + 10L, wallFloorMs);
                dynamicFloorMs = bumped > MaxServerFloorMs ? MaxServerFloorMs : bumped;
            }
            else
            {
                long rejMargin = (shot.BaseCdMs > 0L && shot.EffCdMs >= shot.BaseCdMs) ? (shot.EffCdMs - shot.BaseCdMs) : extraMarginMs;
                int step = extraMarginMs > 44L ? 6 : 10;
                wallMarginMs = Math.Min(MaxExtraMarginMs, rejMargin + 8L);
                wallMarginUntilMs = nowMs + WallLockDurationMs;
                long bumped = Math.Max(extraMarginMs + step, wallMarginMs);
                extraMarginMs = bumped > MaxExtraMarginMs ? MaxExtraMarginMs : bumped;
            }
        }
    }

    public void OnDisconnected()
    {
        inWorld = false;
        ClearCombatTracking();
    }

    public void OnMapOrZoneChanged()
    {
        ClearCombatTracking();
        aimdCleanStreak = 0;
        aimdMissStreak = 0;
        aimdRecentMissMask = 0;
        aimdRecentSamples = 0;
        aimdBackoffEvents = 0;
        if (extraMarginMs > 72L) extraMarginMs = 56L;
        if (dynamicFloorMs > 450L) dynamicFloorMs = 425L;
    }

    public void OnWorldEnter(int charId, long nowMs)
    {
        inWorld = true;
        ClearCombatTracking();
        if (charId != trackedCharId || sessionStartMs <= 0L)
        {
            trackedCharId = charId;
            sessionStartMs = nowMs;
            session.Clear();
            trainActive = false;
            trainStartMs = 0L;
            train.Clear();
        }
    }

    public void StartTrain(long nowMs)
    {
        if (trainActive && trainStartMs > 0L) return;
        trainActive = true;
        trainStartMs = nowMs > 0L ? nowMs : 1L;
        train.Clear();
        if (sessionStartMs <= 0L) sessionStartMs = trainStartMs;
    }

    public void StopTrain()
    {
        trainActive = false;
        trainStartMs = 0L;
    }

    private void MarkMobAttacked(int mobId, long nowMs)
    {
        if (mobId < 0) return;
        if (mobAttackedAtMs.Count >= MaxTrackedMobs && !mobAttackedAtMs.ContainsKey(mobId))
        {
            mobAttackedAtMs.Clear();
            mobAttackedInTrain.Clear();
        }
        mobAttackedAtMs[mobId] = nowMs;
        mobAttackedInTrain[mobId] = trainActive;
    }

    public void FlushExpiredAttacks(long nowMs)
    {
        while (pendingCount > 0)
        {
            PendingAttack p = pending[pendingHead];
            if (!p.Active)
            {
                pendingHead = (pendingHead + 1) % MaxPendingAttacks;
                pendingCount--;
                continue;
            }
            if (!p.ResolvedHit && (nowMs - p.SentMs) < HitConfirmWindowMs) break;
            if (!p.ResolvedHit)
            {
                session.AttacksMissed++;
                if (p.CountedInTrain && trainActive) train.AttacksMissed++;
                RecordAimdMiss(p, nowMs);
            }
            pending[pendingHead].Active = false;
            pendingHead = (pendingHead + 1) % MaxPendingAttacks;
            pendingCount--;
        }
    }

    public void BeginAttackMobBatch(int primaryMobId, long nowMs)
    {
        if (!inWorld || primaryMobId < 0) return;
        FlushExpiredAttacks(nowMs);
        if (pendingCount == MaxPendingAttacks)
        {
            if (pending[pendingHead].Active && !pending[pendingHead].ResolvedHit)
            {
                session.AttacksMissed++;
                if (pending[pendingHead].CountedInTrain && trainActive) train.AttacksMissed++;
                RecordAimdMiss(pending[pendingHead], nowMs);
            }
            pending[pendingHead].Active = false;
            pendingHead = (pendingHead + 1) % MaxPendingAttacks;
            pendingCount--;
        }
        int slot = (pendingHead + pendingCount) % MaxPendingAttacks;
        PendingAttack entry = default(PendingAttack);
        entry.Active = true;
        entry.SentMs = nowMs;
        entry.BaseCdMs = lastQueriedBaseCdMs;
        entry.EffCdMs = lastQueriedEffCdMs;
        entry.UsedFloor = lastQueriedUsedFloor;
        entry.CountedInTrain = trainActive;
        entry.AddTarget(primaryMobId);
        pending[slot] = entry;
        pendingCount++;
        lastPushedSlot = slot;
        session.AttacksSent++;
        if (trainActive) train.AttacksSent++;
        MarkMobAttacked(primaryMobId, nowMs);
    }

    public void AddAttackMobTarget(int extraMobId, long nowMs)
    {
        if (!inWorld || extraMobId < 0 || lastPushedSlot < 0 || pendingCount <= 0) return;
        if (!pending[lastPushedSlot].Active) return;
        pending[lastPushedSlot].AddTarget(extraMobId);
        MarkMobAttacked(extraMobId, nowMs);
    }

    public void OnAttackVectorSent(MyVector mobs, long nowMs)
    {
        if (!inWorld || mobs == null || mobs.Size() < 1) return;
        bool started = false;
        for (int i = 0; i < mobs.Size(); i++)
        {
            Mob m = mobs.Get(i) as Mob;
            if (m == null) continue;
            if (!started) { BeginAttackMobBatch(m.mobId, nowMs); started = true; }
            else { AddAttackMobTarget(m.mobId, nowMs); }
        }
    }

    private bool ResolvePendingHitForMob(int mobId, long nowMs, out long resolvedSentMs)
    {
        resolvedSentMs = -1L;
        int matchCount = 0;
        int m0 = -1, m1 = -1, m2 = -1, m3 = -1;
        for (int step = 0; step < pendingCount; step++)
        {
            int idx = (pendingHead + step) % MaxPendingAttacks;
            if (!pending[idx].Active || pending[idx].ResolvedHit) continue;
            if ((nowMs - pending[idx].SentMs) > HitConfirmWindowMs) continue;
            if (!pending[idx].Contains(mobId)) continue;
            switch (matchCount)
            {
                case 0: m0 = idx; break;
                case 1: m1 = idx; break;
                case 2: m2 = idx; break;
                default: m3 = idx; break;
            }
            matchCount++;
        }
        if (matchCount == 0) return false;

        int cap = matchCount > 4 ? 4 : matchCount;
        int bestPos = cap - 1;
        while (bestPos > 0)
        {
            int curIdx = bestPos == 3 ? m3 : (bestPos == 2 ? m2 : m1);
            int prevIdx = (bestPos - 1) == 2 ? m2 : ((bestPos - 1) == 1 ? m1 : m0);
            if ((pending[curIdx].SentMs - pending[prevIdx].SentMs) < MultiSkillComboOverlapMs) bestPos--;
            else break;
        }

        int bestIdx = bestPos == 3 ? m3 : (bestPos == 2 ? m2 : (bestPos == 1 ? m1 : m0));
        long bestSent = pending[bestIdx].SentMs;
        for (int p = 0; p < bestPos; p++)
        {
            int oldIdx = p == 2 ? m2 : (p == 1 ? m1 : m0);
            if ((bestSent - pending[oldIdx].SentMs) >= MultiSkillComboOverlapMs)
            {
                PendingAttack missed = pending[oldIdx];
                pending[oldIdx].Active = false;
                session.AttacksMissed++;
                if (missed.CountedInTrain && trainActive) train.AttacksMissed++;
                RecordAimdMiss(missed, nowMs);
            }
        }

        pending[bestIdx].ResolvedHit = true;
        session.AttacksHit++;
        if (pending[bestIdx].CountedInTrain && trainActive) train.AttacksHit++;
        RecordAimdHit(pending[bestIdx], nowMs);
        lastDirectMobHitAckMs = nowMs;
        resolvedSentMs = bestSent;
        return true;
    }

    private void TryAttributeMobKill(int mobId, long nowMs)
    {
        if (!inWorld || mobId < 0) return;
        long atkMs;
        if (!mobAttackedAtMs.TryGetValue(mobId, out atkMs) || (nowMs - atkMs) > KillAttributionWindowMs) return;
        long prevKillMs;
        if (mobLastKilledAtMs.TryGetValue(mobId, out prevKillMs) && (nowMs - prevKillMs) < KillDedupWindowMs) return;
        if (mobLastKilledAtMs.Count >= MaxTrackedMobs && !mobLastKilledAtMs.ContainsKey(mobId)) mobLastKilledAtMs.Clear();
        mobLastKilledAtMs[mobId] = nowMs;
        session.MobsKilled++;
        bool inTrain;
        if (trainActive && mobAttackedInTrain.TryGetValue(mobId, out inTrain) && inTrain) train.MobsKilled++;
    }

    public void OnMobHit(int mobId, long remainingHp, long dmg, long nowMs)
    {
        if (!inWorld || mobId < 0 || dmg <= 1L) return;
        FlushExpiredAttacks(nowMs);
        long resolvedSentMs;
        ResolvePendingHitForMob(mobId, nowMs, out resolvedSentMs);
        if (remainingHp <= 0L) TryAttributeMobKill(mobId, nowMs);
    }

    public void OnMobDie(int mobId, long dmg, long nowMs)
    {
        if (!inWorld || mobId < 0) return;
        FlushExpiredAttacks(nowMs);
        long resolvedSentMs;
        ResolvePendingHitForMob(mobId, nowMs, out resolvedSentMs);
        CancelCorpseOverkillShots(mobId, resolvedSentMs, nowMs);
        TryAttributeMobKill(mobId, nowMs);
    }

    private void CancelCorpseOverkillShots(int deadMobId, long killerSentMs, long nowMs)
    {
        if (killerSentMs <= 0L) return;
        for (int step = 0; step < pendingCount; step++)
        {
            int idx = (pendingHead + step) % MaxPendingAttacks;
            PendingAttack p = pending[idx];
            if (!p.Active || p.ResolvedHit) continue;
            if (p.SentMs <= killerSentMs || (p.SentMs - killerSentMs) >= MultiSkillComboOverlapMs) continue;
            if ((nowMs - p.SentMs) > 260L || p.TargetCount != 1 || !p.Contains(deadMobId)) continue;
            pending[idx].Active = false;
            if (session.AttacksSent > 0) session.AttacksSent--;
            if (p.CountedInTrain && trainActive && train.AttacksSent > 0) train.AttacksSent--;
        }
    }

    public void OnPowerPotentialDelta(sbyte vType, int delta)
    {
        OnPowerPotentialDelta(vType, delta, TimeUtils.GetCurrentTimeMillis());
    }

    public void OnPowerPotentialDelta(sbyte vType, int delta, long nowMs)
    {
        if (!inWorld || delta <= 0) return;
        if (vType == 0 || vType == 2)
        {
            session.GainedPower += delta;
            if (trainActive) train.GainedPower += delta;
        }
        if (vType == 1 || vType == 2)
        {
            session.GainedPotential += delta;
            if (trainActive) train.GainedPotential += delta;
        }
        FlushExpiredAttacks(nowMs);
        if ((nowMs - lastDirectMobHitAckMs) <= 120L) return;
        int unresolvedIdx = -1;
        int unresolvedCnt = 0;
        for (int step = 0; step < pendingCount; step++)
        {
            int idx = (pendingHead + step) % MaxPendingAttacks;
            if (!pending[idx].Active || pending[idx].ResolvedHit) continue;
            if ((nowMs - pending[idx].SentMs) > ExpFallbackWindowMs) continue;
            unresolvedIdx = idx;
            unresolvedCnt++;
        }
        if (unresolvedCnt == 1 && unresolvedIdx >= 0)
        {
            pending[unresolvedIdx].ResolvedHit = true;
            session.AttacksHit++;
            if (pending[unresolvedIdx].CountedInTrain && trainActive) train.AttacksHit++;
            RecordAimdHit(pending[unresolvedIdx], nowMs);
        }
    }

    public void OnGoldDelta(long delta)
    {
        if (!inWorld || delta <= 0L) return;
        session.GainedGold += delta;
        if (trainActive) train.GainedGold += delta;
    }

    public void OnGoldAbsoluteSync(long oldXu, long newXu)
    {
        if (!inWorld || newXu <= oldXu) return;
        long delta = newXu - oldXu;
        session.GainedGold += delta;
        if (trainActive) train.GainedGold += delta;
    }

    public static void ApplyGoldSync(Char ch, long newXu)
    {
        if (ch == null) return;
        long oldXu = ch.xu;
        ch.xu = newXu;
        Shared.OnGoldAbsoluteSync(oldXu, newXu);
    }

    public void OnPickup(int itemId, int itemType, int amount)
    {
        if (!inWorld) return;
        int qty = amount > 0 ? amount : 1;
        session.PickedCount++;
        if (trainActive) train.PickedCount++;
        if (itemType == 9)
        {
            session.PickedGold += qty;
            if (trainActive) train.PickedGold += qty;
        }
    }

    public static long ComputePerHour(long value, long elapsedMs)
    {
        if (value <= 0L || elapsedMs < 1000L) return 0L;
        double rate = ((double)value * 3600000.0) / (double)elapsedMs;
        if (double.IsNaN(rate) || double.IsInfinity(rate) || rate <= 0.0) return 0L;
        if (rate >= (double)long.MaxValue) return long.MaxValue;
        return (long)Math.Round(rate);
    }

    public static double ComputePerMinute(long value, long elapsedMs)
    {
        if (value <= 0L || elapsedMs < 1000L) return 0.0;
        double rate = ((double)value * 60000.0) / (double)elapsedMs;
        if (double.IsNaN(rate) || double.IsInfinity(rate) || rate <= 0.0) return 0.0;
        return Math.Round(rate, 1);
    }

    public static double ComputeHitPercent(int hits, int misses)
    {
        int total = hits + misses;
        if (total <= 0) return 0.0;
        return Math.Round(((double)hits * 100.0) / (double)total, 1);
    }

    public static int ReadPickupAmount(myReader dis, int itemType)
    {
        int amount = 0;
        if (dis == null) return 0;
        try
        {
            amount = dis.readUnsignedShort();
            if (itemType == 9 || itemType == 10 || itemType == 34)
            {
                int rem = dis.readInt();
                if (rem >= 4) amount = dis.ReadInt();
                else if (rem >= 2) amount = dis.readUnsignedShort();
            }
        }
        catch { }
        return amount;
    }

    public static void ParseSpecialInfoBonuses(string specialInfo, out int goldBonus, out int tnsmBonus)
    {
        goldBonus = 0;
        tnsmBonus = 0;
        if (string.IsNullOrEmpty(specialInfo)) return;
        string nm = specialInfo.ToLowerInvariant();
        if (nm.Contains("may mắn") || nm.Contains("may man")) return;
        try
        {
            Match m = Regex.Match(nm, @"\+(\d+)%");
            if (!m.Success) return;
            int val = int.Parse(m.Groups[1].Value);
            if (nm.Contains("vàng") || nm.Contains("vang") || nm.Contains("gold")) goldBonus = val;
            else if (nm.Contains("tiềm năng") || nm.Contains("tiem nang")
                || nm.Contains("power and pot") || nm.StartsWith("exp")
                || (nm.Contains("sức mạnh") && !nm.Contains("sức đánh") && !nm.Contains("yêu cầu"))) tnsmBonus = val;
        }
        catch { }
    }
}
