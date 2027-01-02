// TrainAntiKsHelper — MOD X - H TEAM (ModX_Game).
// Bộ tối ưu chống bị KS & bám quái sống chuẩn Up Vàng v2.6.4 / NRB v1.0.8:
// - Nhận diện đối thủ thật trong khu (bỏ chính mình, đệ của mình, Boss, mini-pet, Ăn trộm).
// - Pha 2 hạ clusterWeight (20 khi có đối thủ/Up Chay · 60 khi có quái sát <=220px · 140 khi solo xa).
// - Căn đứng thẳng tâm quái khi có đối thủ để ra đòn ăn ngay không mất nhịp.
// - Theo dõi gói cmd=54 của đối thủ để kích hoạt KS Vàng (né quái < 70% HP đã bị đối thủ cấu dở).
using System;
using System.Collections.Generic;
using UnityEngine;

public static class TrainAntiKsHelper
{
    public const int CloseAliveDistPx = 220;
    public const long ClusterWeightRivalOrChay = 20L;
    public const long ClusterWeightSoloClose = 60L;
    public const long ClusterWeightSoloFar = 140L;
    public const long RivalAttackWindowMs = 8000L;
    public const int KsGoldMinHpPct = 70;
    public const string PrefKsGoldKey = "modx_ks_gold_skip_v1";

    private static long s_rivalAttackUntilMs;
    private static int s_rivalMapId = -1;
    private static int s_rivalZoneId = -1;
    private static bool s_ksPrefLoaded;

    public static void ResetForMapChange(int mapId, int zoneId)
    {
        s_rivalMapId = mapId;
        s_rivalZoneId = zoneId;
        s_rivalAttackUntilMs = 0L;
    }

    public static void ResetForTest()
    {
        s_rivalMapId = -1;
        s_rivalZoneId = -1;
        s_rivalAttackUntilMs = 0L;
    }

    public static void SyncKsGoldFromPref(BoolHolder holder)
    {
        if (s_ksPrefLoaded || holder == null) return;
        s_ksPrefLoaded = true;
        try
        {
            holder.value = PlayerPrefs.GetInt(PrefKsGoldKey, 0) != 0;
        }
        catch (Exception)
        {
        }
    }

    public static void SaveKsGoldPref(bool enabled)
    {
        try
        {
            PlayerPrefs.SetInt(PrefKsGoldKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }
        catch (Exception)
        {
        }
    }

    /// <summary>Hàm thuần phân loại 1 đối tượng trong khu có phải đối thủ KS thật hay không.</summary>
    public static bool IsRivalUnitFields(
        int chId,
        int myCharId,
        bool hasRedName,
        bool isMiniPet,
        bool isAutoTarget,
        bool isPet,
        string chName)
    {
        if (chId == myCharId || (myCharId > 0 && chId == -myCharId)) return false;
        if (hasRedName || isMiniPet || isAutoTarget) return false;
        if (!string.IsNullOrEmpty(chName))
        {
            if (chName.IndexOf("Ăn trộm", StringComparison.OrdinalIgnoreCase) >= 0
                || chName.IndexOf("An trom", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }
        }
        return chId > 0 || isPet;
    }

    public static bool IsRivalChar(Char ch, Char me)
    {
        if (ch == null || me == null) return false;
        return IsRivalUnitFields(
            ch.cID,
            me.cID,
            ch.hasRedName,
            ch.nameFlagHash,
            ch.isAutoTarget,
            ch.nameFlagDollar,
            ch.currStrLevel);
    }

    public static bool HasOtherRivalInZone(Char me)
    {
        if (me == null || GameScr.ll_hpz == null) return false;
        int n = GameScr.ll_hpz.Size();
        for (int i = 0; i < n; i++)
        {
            Char ch = GameScr.ll_hpz.Get(i) as Char;
            if (IsRivalChar(ch, me)) return true;
        }
        return false;
    }

    public static void NoteRivalAttack(Char attacker)
    {
        Char me = Char.GetChar();
        if (!IsRivalChar(attacker, me)) return;
        s_rivalMapId = TileMap.mapID;
        s_rivalZoneId = TileMap.zoneID;
        s_rivalAttackUntilMs = mSystem.CurrentTimeMillis() + RivalAttackWindowMs;
    }

    public static bool IsRivalActivelyAttacking(Char me, long nowMs)
    {
        if (s_rivalMapId != TileMap.mapID || s_rivalZoneId != TileMap.zoneID) return false;
        if (nowMs > s_rivalAttackUntilMs) return false;
        return HasOtherRivalInZone(me);
    }

    /// <summary>Trọng số gom cụm Pha 2 khớp 1-1 Up SM Pro v2.6.4 / Auto Farm NRB v1.0.8.</summary>
    public static long ComputePhase2ClusterWeight(bool tdltBlink, bool hasRival, bool hasCloseAlive)
    {
        if (!tdltBlink || hasRival) return ClusterWeightRivalOrChay;
        if (hasCloseAlive) return ClusterWeightSoloClose;
        return ClusterWeightSoloFar;
    }

    /// <summary>Khi có đối thủ trong khu -> nhảy thẳng tâm quái mục tiêu thay vì căn trung bình cụm.</summary>
    public static bool ShouldUseClusterCenter(bool resync, bool hasRival)
    {
        return !resync && !hasRival;
    }

    public static long GetMobMaxHp(Mob m)
    {
        if (m == null) return 0L;
        if (m.hpInjure > 0L) return m.hpInjure;
        return m.dame > 0L ? m.dame : m.mp;
    }

    public static long MobHpPermille(long hp, long maxHp)
    {
        if (hp <= 0L) return 0L;
        if (maxHp <= 0L) return 1000L;
        long p = (hp * 1000L) / maxHp;
        if (p < 0L) return 0L;
        if (p > 1000L) return 1000L;
        return p;
    }

    public static bool IsAboveKsThreshold(long hp, long maxHp, int minPct)
    {
        if (minPct <= 0) return true;
        if (hp <= 0L) return false;
        if (maxHp <= 0L) return true;
        return (hp * 100L) >= (maxHp * (long)minPct);
    }

    /// <summary>Chọn quái tối ưu cho chế độ KS Vàng: ưu tiên quái >= 70% HP (đầy máu nhất & gần nhất), fallback con thấp máu gần nhất.</summary>
    public static Mob PickKsGoldMob(Char me, List<Mob> pool, int rx, int ry, int minPct)
    {
        if (me == null || pool == null || pool.Count == 0) return null;
        Mob bestIn = null;
        long bestInScore = long.MinValue;
        Mob bestAny = null;
        long bestAnyScore = long.MinValue;

        for (int i = 0; i < pool.Count; i++)
        {
            Mob m = pool[i];
            long maxHp = GetMobMaxHp(m);
            if (!IsAboveKsThreshold(m.mp, maxHp, minPct)) continue;
            int mx, my;
            TrainFarmOptimizer.GetMobAnchor(m, out mx, out my);
            long dist = Math.Abs(me.cx - mx) + Math.Abs(me.cy - my);
            long score = MobHpPermille(m.mp, maxHp) * 100000L - dist;
            int effRy = TrainFarmOptimizer.GetEffectiveVerticalRange(ry, TrainFarmOptimizer.IsFlyingMob(m));
            if (Math.Abs(me.cx - mx) <= rx && Math.Abs(me.cy - my) <= effRy)
            {
                if (score > bestInScore)
                {
                    bestInScore = score;
                    bestIn = m;
                }
            }
            if (score > bestAnyScore)
            {
                bestAnyScore = score;
                bestAny = m;
            }
        }
        if (bestIn != null) return bestIn;
        if (bestAny != null) return bestAny;

        // Cả khu đều dưới ngưỡng HP -> fallback đánh con ít máu gần nhất để không đứng nhìn
        Mob lowest = null;
        long lowHp = long.MaxValue;
        long lowDist = long.MaxValue;
        for (int i = 0; i < pool.Count; i++)
        {
            Mob m = pool[i];
            int mx, my;
            TrainFarmOptimizer.GetMobAnchor(m, out mx, out my);
            long dist = Math.Abs(me.cx - mx) + Math.Abs(me.cy - my);
            if (m.mp < lowHp || (m.mp == lowHp && dist < lowDist))
            {
                lowHp = m.mp;
                lowDist = dist;
                lowest = m;
            }
        }
        return lowest;
    }
}
