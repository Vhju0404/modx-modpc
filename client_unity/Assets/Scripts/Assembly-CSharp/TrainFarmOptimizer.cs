// TrainFarmOptimizer — MOD X - H TEAM (ModX_Game).
// Tối ưu farm quái & combat chuẩn Up Vàng (clean-room): chọn cụm 2 pha + ưu tiên dứt điểm 1HP/mất máu,
// đánh lan đa mục tiêu (cmd 54 maxFight), căn đứng tâm cụm + chống đấm gió quái bay + HitWatchdog chống kẹt.
using System;
using System.Collections.Generic;

public static class TrainFarmOptimizer
{
    private const int FlyBesidePx = 20;
    private const int FlyVerticalRange = 20;
    private const long HoverKeepMs = 2500L;
    private const int HoverKeepPx = 4;
    private const long BlacklistDurationMs = 3500L;
    private const long HitCheckWindowMs = 420L;
    private const int MaxConsecutiveMisses = 3;

    private static readonly Dictionary<int, long> s_mobBlacklist = new Dictionary<int, long>(16);
    private static int s_lastMapId = -1;
    private static int s_lastZoneId = -1;
    private static int s_lastAttackMobId = -1;
    private static long s_lastAttackHp = -1;
    private static long s_lastAttackTimeMs;
    private static int s_sameMobMissCount;
    private static int s_zeroHitMobStreak;
    private static long s_nonTdltBackoffUntilMs;

    private static int s_hoverLastX;
    private static int s_hoverLastY;
    private static long s_hoverSinceMs;
    private static int s_hoverDir = HoverKeepPx;
    private static long s_lastFastMoveMs;
    private const long FastMoveGateMs = 60L;
    public const long NonTdltMoveGateMs = 160L;
    public const int NonTdltMaxHopPx = 96;
    public const long NonTdltSkillSwitchSettleMs = 120L;
    public const long NonTdltMoveSettleMs = 45L;
    public const long NonTdltSameSkillGapMs = 220L;
    private const int NonTdltZeroHitBreakerThreshold = 3;
    private const long NonTdltZeroHitBackoffMs = 1500L;

    public static bool ShouldAllowAoEAppend(bool autoCombatOn, int maxFight)
    {
        return autoCombatOn && maxFight > 1;
    }

    public static bool ShouldUseFastPosition(bool autoCombatOn, bool teleportToMobDuringAuto)
    {
        return autoCombatOn && teleportToMobDuringAuto;
    }

    public static long ComputeMinAttackGapMs(bool autoCombatOn, bool willSwitchSkill, long dynamicFloorMs)
    {
        if (autoCombatOn) return 90L;
        if (willSwitchSkill) return Math.Max(TrainSessionTracker.InitialServerFloorMs, dynamicFloorMs);
        return NonTdltSameSkillGapMs;
    }

    public static bool IsNonTdltBackingOff(long nowMs)
    {
        return s_nonTdltBackoffUntilMs > 0L && nowMs < s_nonTdltBackoffUntilMs;
    }

    public static bool IsSelectedAttackSkill(Skill sk)
    {
        return sk != null && sk.template != null && sk.template.icon_nes != null
            && sk.template.icon_nes.value && IsAttackSkillForAuto(sk);
    }

    public static void ResetZeroHitBreakerForTest()
    {
        s_mobBlacklist.Clear();
        s_lastAttackMobId = -1;
        s_lastAttackHp = -1;
        s_lastAttackTimeMs = 0L;
        s_sameMobMissCount = 0;
        s_zeroHitMobStreak = 0;
        s_nonTdltBackoffUntilMs = 0L;
    }

    private static void SyncMapContext()
    {
        if (TileMap.mapID != s_lastMapId || TileMap.zoneID != s_lastZoneId)
        {
            s_lastMapId = TileMap.mapID;
            s_lastZoneId = TileMap.zoneID;
            s_mobBlacklist.Clear();
            s_lastAttackMobId = -1;
            s_lastAttackHp = -1;
            s_sameMobMissCount = 0;
            s_zeroHitMobStreak = 0;
            s_nonTdltBackoffUntilMs = 0L;
            s_hoverSinceMs = 0;
            s_lastFastMoveMs = 0;
            TrainAntiKsHelper.ResetForMapChange(TileMap.mapID, TileMap.zoneID);
            TrainSessionTracker.Shared.OnMapOrZoneChanged();
        }
    }

    public static bool IsFlyingMob(Mob m)
    {
        if (m == null || Mob.arrMobTemplate == null) return false;
        if (m.templateId < 0 || m.templateId >= Mob.arrMobTemplate.Length) return false;
        MobTemplate tpl = Mob.arrMobTemplate[m.templateId];
        return tpl != null && (tpl.element == Mob.TYPE_BAY || tpl.element == Mob.TYPE_BAY_DAU);
    }

    public static void GetMobAnchor(Mob m, out int ax, out int ay)
    {
        ax = m.xFirst > 0 ? m.xFirst : m.x;
        ay = m.yFirst > 0 ? m.yFirst : m.y;
    }

    public static void GetEffectiveSkillRange(Skill sk, out int rx, out int ry)
    {
        if (sk == null)
        {
            rx = 48;
            ry = 48;
            return;
        }
        int baseRx = sk.dx > 0 ? Math.Max(44, Math.Min(280, sk.dx - 8)) : 48;
        int baseRy = sk.dy > 0 ? Math.Max(44, Math.Min(160, sk.dy - 6)) : 48;
        if (sk.template != null && (sk.template.type == 0 || sk.template.type == 2 || sk.template.type == 4))
        {
            baseRx = Math.Min(baseRx, 54);
            baseRy = Math.Min(baseRy, 54);
        }
        rx = baseRx;
        ry = baseRy;
    }

    public static int GetEffectiveVerticalRange(int baseRy, bool isFly)
    {
        return isFly ? Math.Min(baseRy, FlyVerticalRange) : baseRy;
    }

    public static void OnMobRespawned(int mobId)
    {
        if (s_mobBlacklist.Remove(mobId))
        {
            if (s_lastAttackMobId == mobId)
            {
                s_sameMobMissCount = 0;
            }
        }
    }

    public static bool IsBlacklisted(int mobId, long nowMs)
    {
        long exp;
        if (!s_mobBlacklist.TryGetValue(mobId, out exp)) return false;
        if (exp <= nowMs)
        {
            s_mobBlacklist.Remove(mobId);
            return false;
        }
        return true;
    }

    public static bool NeedsResync(Mob m)
    {
        return m != null && s_lastAttackMobId == m.mobId && s_sameMobMissCount >= 1;
    }

    public static bool OnAttackMob(Mob m, long nowMs)
    {
        SyncMapContext();
        if (m == null) return false;
        if (!GameScr.autoCombatOn && IsNonTdltBackingOff(nowMs)) return false;
        if (s_lastAttackMobId == m.mobId && s_lastAttackTimeMs > 0 && nowMs - s_lastAttackTimeMs >= HitCheckWindowMs)
        {
            if (m.mp >= s_lastAttackHp && m.mp > 0 && !m.isDie && m.status != 0 && m.status != 1)
            {
                s_sameMobMissCount++;
                if (s_sameMobMissCount >= MaxConsecutiveMisses)
                {
                    s_mobBlacklist[m.mobId] = nowMs + BlacklistDurationMs;
                    s_sameMobMissCount = 0;
                    s_lastAttackMobId = -1;
                    s_lastAttackHp = -1;
                    if (!GameScr.autoCombatOn)
                    {
                        s_zeroHitMobStreak++;
                        if (s_zeroHitMobStreak >= NonTdltZeroHitBreakerThreshold)
                        {
                            s_nonTdltBackoffUntilMs = nowMs + NonTdltZeroHitBackoffMs;
                            s_zeroHitMobStreak = 0;
                        }
                    }
                    Char me = Char.GetChar();
                    if (me != null && me.mobFocus == m) me.mobFocus = null;
                    return false;
                }
            }
            else
            {
                s_sameMobMissCount = 0;
                s_zeroHitMobStreak = 0;
            }
        }
        else if (s_lastAttackMobId != m.mobId)
        {
            s_sameMobMissCount = 0;
            if (s_lastAttackMobId >= 0) s_zeroHitMobStreak = 0;
        }
        s_lastAttackMobId = m.mobId;
        s_lastAttackHp = m.mp;
        s_lastAttackTimeMs = nowMs;
        return true;
    }

    public static bool IsMobAliveValid(AutoTrainModule train, Mob m)
    {
        if (m == null || m.isMobMe || m.isDie || m.mp <= 0 || m.status == 0 || m.status == 1) return false;
        if (train == null) return true;
        if (!GameScr.autoCombatOn && train.skipSuperMob != null && train.skipSuperMob.value && m.isBigBoss()) return false;
        return train.CanTrainOnMap(m);
    }

    private static int CountNeighbors(Mob center, List<Mob> pool, int rx, int ry)
    {
        int cx, cy;
        GetMobAnchor(center, out cx, out cy);
        int count = 0;
        for (int i = 0; i < pool.Count; i++)
        {
            int ox, oy;
            GetMobAnchor(pool[i], out ox, out oy);
            if (Math.Abs(ox - cx) <= rx && Math.Abs(oy - cy) <= ry) count++;
        }
        return count;
    }

    private static long ComputeHpBonus(Mob m, bool inRange)
    {
        if (m.mp <= 1) return inRange ? 2000L : 1200L;
        long maxHp = TrainAntiKsHelper.GetMobMaxHp(m);
        if (maxHp > 0 && m.mp < maxHp) return inRange ? 600L : 350L;
        return 0L;
    }

    public static Mob SelectBestMob(AutoTrainModule train, Char me)
    {
        SyncMapContext();
        if (me == null || GameScr.ll_hqd == null || GameScr.ll_hqd.Size() == 0) return null;

        long now = mSystem.CurrentTimeMillis();
        List<Mob> allValid = new List<Mob>(16);
        List<Mob> nonBlacklisted = new List<Mob>(16);
        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
        {
            Mob m = (Mob)GameScr.ll_hqd.Get(i);
            if (!IsMobAliveValid(train, m)) continue;
            allValid.Add(m);
            if (!IsBlacklisted(m.mobId, now)) nonBlacklisted.Add(m);
        }
        List<Mob> pool = nonBlacklisted.Count > 0 ? nonBlacklisted : allValid;
        if (pool.Count == 0) return null;

        int rx, ry;
        GetEffectiveSkillRange(me.myskill, out rx, out ry);
        bool tdltBlink = GameScr.autoCombatOn && train != null && train.teleportToMobDuringAuto != null && train.teleportToMobDuringAuto.value;
        if (train != null && train.ksGoldSkipDamaged != null) TrainAntiKsHelper.SyncKsGoldFromPref(train.ksGoldSkipDamaged);
        bool ksGoldOn = train != null && train.ksGoldSkipDamaged != null && train.ksGoldSkipDamaged.value;
        if (ksGoldOn && TrainAntiKsHelper.IsRivalActivelyAttacking(me, now))
        {
            Mob ksMob = TrainAntiKsHelper.PickKsGoldMob(me, pool, rx, ry, TrainAntiKsHelper.KsGoldMinHpPct);
            if (ksMob != null) return ksMob;
        }

        // Pha 1: Ưu tiên quái ĐANG TRONG TẦM (0 bước di chuyển, ăn cụm + dứt điểm 1HP/mất máu)
        Mob bestInRange = null;
        long bestInScore = long.MinValue;
        for (int i = 0; i < pool.Count; i++)
        {
            Mob m = pool[i];
            int mx, my;
            GetMobAnchor(m, out mx, out my);
            int effRy = GetEffectiveVerticalRange(ry, IsFlyingMob(m));
            if (Math.Abs(me.cx - mx) > rx || Math.Abs(me.cy - my) > effRy) continue;
            int cluster = CountNeighbors(m, pool, rx, ry);
            long dist = Math.Abs(me.cx - mx) + Math.Abs(me.cy - my);
            long score = (long)cluster * 500L + ComputeHpBonus(m, true) - dist;
            if (score > bestInScore)
            {
                bestInScore = score;
                bestInRange = m;
            }
        }
        if (bestInRange != null) return bestInRange;

        // Pha 2: Hết quái trong tầm -> ăn thẳng quái sống gần nhất chống KS (chuẩn Up SM Pro v2.6.4)
        bool hasRival = TrainAntiKsHelper.HasOtherRivalInZone(me);
        bool hasCloseAlive = false;
        for (int i = 0; i < pool.Count; i++)
        {
            int mx, my;
            GetMobAnchor(pool[i], out mx, out my);
            if (Math.Abs(me.cx - mx) + Math.Abs(me.cy - my) <= TrainAntiKsHelper.CloseAliveDistPx)
            {
                hasCloseAlive = true;
                break;
            }
        }
        Mob best = null;
        long bestScore = long.MinValue;
        long clusterWeight = TrainAntiKsHelper.ComputePhase2ClusterWeight(tdltBlink, hasRival, hasCloseAlive);
        for (int i = 0; i < pool.Count; i++)
        {
            Mob m = pool[i];
            int mx, my;
            GetMobAnchor(m, out mx, out my);
            long dist = Math.Abs(me.cx - mx) + Math.Abs(me.cy - my);
            int cluster = CountNeighbors(m, pool, rx, ry);
            long score = (long)cluster * clusterWeight + ComputeHpBonus(m, false) - dist;
            if (score > bestScore)
            {
                bestScore = score;
                best = m;
            }
        }
        return best;
    }

    public static long GetTrueSkillCooldownMs(Skill sk)
    {
        if (sk == null) return 0L;
        return sk.coolDown > 0 ? (long)sk.coolDown : sk.GetCooldownDuration();
    }

    public static bool IsSkillReadyForAuto(Skill sk, long nowMs)
    {
        if (sk == null || sk.template == null) return false;
        long cd = TrainSessionTracker.Shared.ComputeAdaptiveCooldown(sk.template.type, GetTrueSkillCooldownMs(sk));
        return (nowMs - sk.lastTimeUseThisSkill) >= cd;
    }

    public static bool IsAttackSkillForAuto(Skill sk)
    {
        if (sk == null || sk.template == null) return false;
        SkillTemplate tmpl = sk.template;
        if (tmpl.isBuffToPlayer() || tmpl.skillKind == 3 || tmpl.skillKind == 4) return false;
        sbyte t = tmpl.type;
        return t != 6 && t != 7 && t != 8 && t != 10 && t != 11
            && t != 12 && t != 13 && t != 14 && t != 19 && t != 21;
    }

    private static int GetLearnedSkillCount(Char me)
    {
        if (me != null && me.vSkill != null && me.vSkill.Size() > 0) return me.vSkill.Size();
        return GameScr.keySkill != null ? GameScr.keySkill.Length : 0;
    }

    private static Skill GetLearnedSkillAt(Char me, int index)
    {
        if (me != null && me.vSkill != null && me.vSkill.Size() > 0) return me.vSkill.Get(index) as Skill;
        return GameScr.keySkill != null && index >= 0 && index < GameScr.keySkill.Length ? GameScr.keySkill[index] : null;
    }

    public static Skill PickBestReadyAttackSkill(Char me, Mob target, long nowMs, out bool hasAnySelectedAttackSkill)
    {
        hasAnySelectedAttackSkill = false;
        int total = GetLearnedSkillCount(me);
        if (me == null || total == 0) return null;

        Skill best = null;
        int bestScore = int.MinValue;
        Skill readyPunch = null;
        for (int i = 0; i < total; i++)
        {
            Skill sk = GetLearnedSkillAt(me, i);
            if (sk == null || sk.template == null || sk.template.icon_nes == null || !sk.template.icon_nes.value) continue;
            if (!IsAttackSkillForAuto(sk)) continue;
            hasAnySelectedAttackSkill = true;
            if (!IsSkillReadyForAuto(sk, nowMs)) continue;
            if (me.cMP < sk.GetRemainCooldown()) continue;
            sbyte t = sk.template.type;
            if (t == 9 && me.cMaxHP > 0 && me.cHP * 100 <= me.cMaxHP * 35) continue;

            if ((t == 0 || t == 2 || t == 4) && readyPunch == null) readyPunch = sk;
            int score = Math.Max(1, sk.maxFight) * 100 - sk.coolDown / 50;
            if (t == 0 || t == 2 || t == 4 || t == 17) score += 60;
            if (best == null || score > bestScore)
            {
                bestScore = score;
                best = sk;
            }
        }

        if (readyPunch != null && best != null && best != readyPunch && target != null && target.mp > 0 && me.attackPower > 0)
        {
            long finishThresh = Math.Max(1L, (me.attackPower * 55L) / 100L);
            if ((target.mp <= 1 || target.mp <= finishThresh) && (GameScr.autoCombatOn || IsWithinAttackRange(me, target, readyPunch)))
            {
                return readyPunch;
            }
        }
        return best;
    }

    public static Skill PickBestTrainSkill(Char me)
    {
        int total = GetLearnedSkillCount(me);
        if (me == null || total == 0) return null;
        long nowMs = TimeUtils.GetCurrentTimeMillis();
        Skill best = null;
        int bestScore = int.MinValue;
        for (int i = 0; i < total; i++)
        {
            Skill sk = GetLearnedSkillAt(me, i);
            if (sk == null || sk.template == null || sk.template.icon_nes == null) continue;
            if (!sk.template.icon_nes.value) continue;
            if (!IsSkillReadyForAuto(sk, nowMs)) continue;
            if (me.cMP < sk.GetRemainCooldown()) continue;
            sbyte t = sk.template.type;
            if (t == 9 && me.cMaxHP > 0 && me.cHP * 100 <= me.cMaxHP * 35) continue;
            if (t == 0x13 && me.protectEff) continue;
            if (t == 0x0D && me.isMonkey > 0) continue;
            if (t == 0x0C && me.bossTimerEnd > 0) continue;
            if (t == 8 && me.cMaxHP > 0 && me.cMaxMP > 0
                && me.cHP * 100 >= me.cMaxHP * 70
                && me.cMP * 100 >= me.cMaxMP * 50) continue;
            if (t == 6 && me.cMaxHP > 0 && me.cHP * 100 >= me.cMaxHP * 75) continue;

            int score = Math.Max(1, sk.maxFight) * 100 - sk.coolDown / 50;
            if (sk.template.skillKind == 4) score += 250;
            if (t == 0 || t == 2 || t == 4 || t == 17) score += 60;
            if (sk.template.isBuffToPlayer()) score += 400;
            if (best == null || score > bestScore)
            {
                bestScore = score;
                best = sk;
            }
        }
        return best;
    }

    public static int FindFloorY(int x, int startY)
    {
        int maxH = TileMap.mapPixelHeight > 48 ? TileMap.mapPixelHeight - 24 : 960;
        int y = Math.Max(24, startY);
        int limit = Math.Min(maxH, y + 480);
        while (y <= limit)
        {
            if (TileMap.hasTileFlag(x, y, 2))
            {
                return (y / 24) * 24;
            }
            y += 24;
        }
        return startY;
    }

    public static void ComputeStandPosition(AutoTrainModule train, Char me, Mob target, out int standX, out int standY)
    {
        int ax, ay;
        GetMobAnchor(target, out ax, out ay);
        bool isFly = IsFlyingMob(target);
        bool resync = NeedsResync(target);
        int tx = (resync && target.x > 0) ? target.x : ax;
        int ty = (resync && target.y > 0) ? target.y : ay;
        int maxW = TileMap.mapPixelWidth > 48 ? TileMap.mapPixelWidth - 24 : 2000;

        if (isFly)
        {
            if (resync)
            {
                int side = me.cx > tx ? -1 : 1;
                int cand = tx + side * FlyBesidePx;
                if (cand < 24 || cand > maxW) cand = tx - side * FlyBesidePx;
                standX = Math.Max(24, Math.Min(maxW, cand));
            }
            else
            {
                standX = Math.Max(24, Math.Min(maxW, tx));
            }
            standY = Math.Max(24, ty);
            return;
        }

        int rx, ry;
        GetEffectiveSkillRange(me.myskill, out rx, out ry);
        int safeRange = Math.Max(16, rx - 8);
        int span = Math.Max(80, Math.Min(280, safeRange * 2));
        long sumX = tx;
        int cnt = 1;
        bool hasRival = TrainAntiKsHelper.HasOtherRivalInZone(me);
        if (TrainAntiKsHelper.ShouldUseClusterCenter(resync, hasRival) && GameScr.ll_hqd != null)
        {
            for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
            {
                Mob other = (Mob)GameScr.ll_hqd.Get(i);
                if (other == null || other.mobId == target.mobId || !IsMobAliveValid(train, other)) continue;
                int ox, oy;
                GetMobAnchor(other, out ox, out oy);
                if (Math.Abs(ox - tx) <= span && Math.Abs(oy - ty) <= 72)
                {
                    sumX += ox;
                    cnt++;
                }
            }
        }
        int center = (int)(sumX / cnt);
        int diff = center - tx;
        if (Math.Abs(diff) > safeRange) center = tx + (diff > 0 ? safeRange : -safeRange);
        standX = Math.Max(24, Math.Min(maxW, center));
        int floorY = FindFloorY(standX, ty);
        standY = (floorY > 0 && Math.Abs(floorY - ty) <= 48) ? floorY : ty;
    }

    public static void StepAirHoverKeep(Char me)
    {
        if (me == null || me.meDead) return;
        int floorY = FindFloorY(me.cx, me.cy);
        bool airborne = !TileMap.hasTileFlag(me.cx, me.cy, 2) && me.cy < floorY - 12;
        long now = mSystem.CurrentTimeMillis();
        if (!airborne || me.cx != s_hoverLastX || me.cy != s_hoverLastY || s_hoverSinceMs <= 0)
        {
            s_hoverLastX = me.cx;
            s_hoverLastY = me.cy;
            s_hoverSinceMs = airborne ? now : 0;
            return;
        }
        if (now - s_hoverSinceMs < HoverKeepMs) return;
        int maxW = TileMap.mapPixelWidth > 48 ? TileMap.mapPixelWidth - 24 : 2000;
        int nx = Math.Max(24, Math.Min(maxW, me.cx + s_hoverDir));
        if (nx == me.cx) nx = Math.Max(24, Math.Min(maxW, me.cx - s_hoverDir));
        s_hoverDir = -s_hoverDir;
        me.cDir = nx >= me.cx ? 1 : -1;
        me.cx = nx;
        s_hoverLastX = nx;
        s_hoverLastY = me.cy;
        s_hoverSinceMs = now;
        Service.GetInstance().petInfo();
    }

    public static void StepBoundedToward(Char me, int dstX, int dstY, int maxHop, bool isFly)
    {
        if (me == null) return;
        int dx = dstX - me.cx;
        int dy = dstY - me.cy;
        int dist = Math.Abs(dx) + Math.Abs(dy);
        int nx = dstX;
        int ny = dstY;
        if (dist > maxHop && maxHop > 0)
        {
            float ratio = (float)maxHop / (float)dist;
            nx = me.cx + (int)(dx * ratio);
            ny = me.cy + (int)(dy * ratio);
        }
        int maxW = TileMap.mapPixelWidth > 48 ? TileMap.mapPixelWidth - 24 : 2000;
        int maxH = TileMap.mapPixelHeight > 48 ? TileMap.mapPixelHeight - 24 : 960;
        nx = Math.Max(24, Math.Min(maxW, nx));
        ny = Math.Max(24, Math.Min(maxH, ny));
        if (!isFly)
        {
            int fy = FindFloorY(nx, ny);
            if (fy > 0 && Math.Abs(fy - ny) <= 48) ny = fy;
        }
        me.cDir = nx >= me.cx ? 1 : -1;
        me.isSetPos = false;
        me.eProtect = null;
        if (me.currentMovePoint != null) me.currentMovePoint.removeAllElements();
        me.cx = nx;
        me.cy = ny;
        Service.GetInstance().petInfo();
    }

    public static bool IsWithinAttackRange(Char me, Mob target, Skill sk)
    {
        if (me == null || target == null) return false;
        int rx, ry;
        GetEffectiveSkillRange(sk, out rx, out ry);
        int effRy = GetEffectiveVerticalRange(ry, IsFlyingMob(target));
        int ax, ay;
        GetMobAnchor(target, out ax, out ay);
        return (Math.Abs(me.cx - ax) <= rx && Math.Abs(me.cy - ay) <= effRy)
            || (Math.Abs(me.cx - target.x) <= rx && Math.Abs(me.cy - target.y) <= effRy);
    }

    public static Mob SelectNextRespawningMob(AutoTrainModule train)
    {
        Char me = Char.GetChar();
        if (me == null || GameScr.ll_hqd == null || GameScr.ll_hqd.Size() == 0) return null;
        Mob earliestDead = null;
        long bestDeathMs = long.MaxValue;
        int bestDeadDist = int.MaxValue;
        Mob fallbackDead = null;
        int fallbackDist = int.MaxValue;

        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
        {
            Mob m = (Mob)GameScr.ll_hqd.Get(i);
            if (m == null || m.isMobMe) continue;
            if (!m.isDie && m.mp > 0 && m.status != 0 && m.status != 1) continue;
            if (train != null)
            {
                if (!GameScr.autoCombatOn && train.skipSuperMob != null && train.skipSuperMob.value && m.isBigBoss()) continue;
                if (!train.CanTrainOnMap(m)) continue;
            }
            int ax, ay;
            GetMobAnchor(m, out ax, out ay);
            int dist = Math.Abs(me.cx - ax) + Math.Abs(me.cy - ay);
            if (m.maxMp > 0)
            {
                if (m.maxMp < bestDeathMs || (m.maxMp == bestDeathMs && dist < bestDeadDist))
                {
                    bestDeathMs = m.maxMp;
                    bestDeadDist = dist;
                    earliestDead = m;
                }
            }
            else if (dist < fallbackDist)
            {
                fallbackDist = dist;
                fallbackDead = m;
            }
        }
        return earliestDead != null ? earliestDead : fallbackDead;
    }

    public static bool ShouldBlockFastPosition(AutoTrainModule train)
    {
        if (train == null) return true;
        if (train.itemFilter != null && train.itemFilter.sellingInProgress) return true;
        if (train.progressTracker != null && train.progressTracker.isReady) return true;
        if (train.conditionChecker != null && train.conditionChecker.alwaysPass) return true;
        if (AutoMapEngine.instance != null && (AutoMapEngine.instance.IsMapLoadingSafe() || AutoMapEngine.instance.targetMapId != -1 || AutoMapEngine.instance.isMoving || AutoMapEngine.instance.runningCoroutine != null)) return true;
        if (TileMap.mapID == 0xB5 && train.amuletBuyInterval > 0 && !ItemTime.HasBuff(0x3BFF)) return true;
        if (train.gobackState != null && train.gobackState.kb_jsq != null && train.gobackState.kb_jsq.value)
        {
            if (train.gobackState.CanGoBack()) return true;
            bool stayPrivate = train.usePrivateTicket != null && train.usePrivateTicket.value && AutoTrainModule.IsInPrivateTicketMap();
            bool stayCold = train.useColdItem != null && train.useColdItem.value && (TileMap.ll_nqu == null || TileMap.ll_nqu.Size() <= 0)
                && (TileMap.mapID == 0x9B || TileMap.mapID == 0xA5 || TileMap.mapID == 0xA6);
            if (!stayPrivate && !stayCold && train.gobackState.savedMapId >= 0 && TileMap.mapID != train.gobackState.savedMapId) return true;
            if (train.gobackState.kb_jsz != null && train.gobackState.kb_jsz.value && train.gobackState.savedX != -1 && train.gobackState.savedY != -1) return true;
        }
        return false;
    }

    private static void FastStepToStand(AutoTrainModule train, Char me, int standX, int standY, bool directTeleport, long nowMs)
    {
        if (train == null || me == null) return;
        train.MarkFastMoved(nowMs);
        int dist = Math.Abs(standX - me.cx) + Math.Abs(standY - me.cy);
        if (directTeleport || dist <= 112)
        {
            train.SetRange(standX, standY);
            return;
        }
        StepBoundedToward(me, standX, standY, 108, false);
    }

    public static void TryFastPositionForTrain(AutoTrainModule train, Char me, Mob aliveTarget, Skill refSkill, long nowMs)
    {
        if (train == null || me == null || me.meDead || me.isActionLocked || me.isResetMove || me.skillStateY) return;
        if (me.hasStatusEff1 || me.hasStatusEff2 || me.holdEffID != 0 || TileMap.mapID == me.planet + 0x15) return;
        bool tdltTele = train.teleportToMobDuringAuto != null && train.teleportToMobDuringAuto.value;
        if (!ShouldUseFastPosition(GameScr.autoCombatOn, tdltTele)) return;
        if (ShouldBlockFastPosition(train)) return;

        if (aliveTarget != null)
        {
            me.cDir = me.cx < aliveTarget.x ? 1 : -1;
            if (!NeedsResync(aliveTarget) && IsWithinAttackRange(me, aliveTarget, refSkill))
            {
                StepAirHoverKeep(me);
                return;
            }
            if ((nowMs - s_lastFastMoveMs) < FastMoveGateMs) return;
            int standX, standY;
            ComputeStandPosition(train, me, aliveTarget, out standX, out standY);
            s_lastFastMoveMs = nowMs;
            FastStepToStand(train, me, standX, standY, IsFlyingMob(aliveTarget) || GameScr.autoCombatOn || NeedsResync(aliveTarget), nowMs);
            return;
        }

        // Map vừa sạch quái -> chủ động nhảy trước (Pre-Position) đón sẵn tại (xFirst, yFirst) con chết sớm nhất sắp hồi sinh!
        Mob nextSpawn = SelectNextRespawningMob(train);
        if (nextSpawn == null)
        {
            StepAirHoverKeep(me);
            return;
        }
        int sx, sy;
        GetMobAnchor(nextSpawn, out sx, out sy);
        int maxW = TileMap.mapPixelWidth > 48 ? TileMap.mapPixelWidth - 24 : 2000;
        sx = Math.Max(24, Math.Min(maxW, sx));
        bool fly = IsFlyingMob(nextSpawn);
        if (!fly)
        {
            int fy = FindFloorY(sx, sy);
            if (fy > 0 && Math.Abs(fy - sy) <= 48) sy = fy;
        }
        if (Math.Abs(me.cx - sx) <= 18 && Math.Abs(me.cy - sy) <= 18)
        {
            StepAirHoverKeep(me);
            return;
        }
        if ((nowMs - s_lastFastMoveMs) < FastMoveGateMs) return;
        s_lastFastMoveMs = nowMs;
        FastStepToStand(train, me, sx, sy, fly || GameScr.autoCombatOn, nowMs);
    }

    public static void AppendAoEMobs(myWriter writer, Char me, Mob primary)
    {
        if (writer == null || me == null || primary == null || primary.isMobMe) return;
        Skill cur = me.myskill;
        int maxFight = (cur != null && cur.maxFight > 1) ? Math.Min(cur.maxFight, 8) : 1;
        // Luật 17: Không bật TĐLT chỉ gửi đúng 1 mục tiêu trong cmd 54 (khớp Char.cs:8855), chặn triệt để kick "Lỗi đa mục tiêu".
        if (!ShouldAllowAoEAppend(GameScr.autoCombatOn, maxFight) || GameScr.ll_hqd == null) return;

        int rx, ry;
        GetEffectiveSkillRange(cur, out rx, out ry);
        AutoTrainModule train = AutoTrainModule.instance;
        bool trainOn = train != null && train.boolSetting_juf != null && train.boolSetting_juf.value;
        bool tdltWide = GameScr.autoCombatOn && (!trainOn || train.teleportToMobDuringAuto == null || !train.teleportToMobDuringAuto.value);

        int added = 1;
        for (int i = 0; i < GameScr.ll_hqd.Size() && added < maxFight; i++)
        {
            Mob m = (Mob)GameScr.ll_hqd.Get(i);
            if (m == null || m.mobId == primary.mobId || m.isMobMe || m.isDie || m.mp <= 0 || m.status == 0 || m.status == 1) continue;
            if (trainOn && !IsMobAliveValid(train, m)) continue;
            if (!tdltWide)
            {
                int mx, my;
                GetMobAnchor(m, out mx, out my);
                if (Math.Abs(mx - me.cx) > rx || Math.Abs(my - me.cy) > ry) continue;
            }
            writer.WriteByteValue(m.mobId);
            TrainSessionTracker.Shared.AddAttackMobTarget(m.mobId, TimeUtils.GetCurrentTimeMillis());
            added++;
        }
    }
}
