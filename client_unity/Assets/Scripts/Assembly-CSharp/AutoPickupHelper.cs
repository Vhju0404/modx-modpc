// AutoPickupHelper — MOD X - H TEAM (ModX_Game).
// Bộ lọc nhặt đồ SSOT duy nhất cho Auto Nhặt: chặn tuyệt đối đồ người khác/đồ rơi công khai (-1/0/other)
// khi bật "Không Nhặt Đồ Của Người Khác", blacklist nhiều itemMapID khi server từ chối, chọn đồ gần nhất,
// đồng bộ input tự động và bước di chuyển an toàn khi không có TĐLT.
using System;
using System.Collections.Generic;

public sealed class AutoPickupHelper
{
    private const long ServerRejectSkipMs = 15000L;
    private const long RetryExhaustSkipMs = 8000L;
    private const int MaxSkipEntries = 64;
    private const int MaxSameItemRetries = 4;

    public static readonly AutoPickupHelper Shared = new AutoPickupHelper();

    private readonly Dictionary<int, long> skippedUntilMs = new Dictionary<int, long>();
    private int lastPickItemMapId = -1;
    private int sameItemPickCount;
    private long lastPickAttemptMs;

    public void Reset()
    {
        skippedUntilMs.Clear();
        lastPickItemMapId = -1;
        sameItemPickCount = 0;
        lastPickAttemptMs = 0L;
    }

    /// <summary>
    /// SSOT chủ sở hữu vật phẩm trên sàn:
    /// - blockOtherPlayers == false: cho phép nhặt tất cả (kể cả đồ người khác & đồ công khai -1).
    /// - blockOtherPlayers == true ("Không Nhặt Đồ Của Người Khác" đang BẬT):
    ///   CHỈ cho phép đúng đồ của bản thân (me.cID) hoặc đệ tử mình (-me.cID).
    ///   Chặn sạch đồ của người chơi khác (otherCharId), đồ rơi từ túi người khác (0/other) và đồ công khai (-1).
    /// </summary>
    public static bool IsOwnerAllowed(int myCharId, int itemPlayerId, bool blockOtherPlayers)
    {
        if (!blockOtherPlayers) return true;
        if (myCharId <= 0) return false;
        return itemPlayerId == myCharId || itemPlayerId == -myCharId;
    }

    public static bool IsOwnerAllowed(Char me, ItemMap item, bool blockOtherPlayers)
    {
        if (me == null || item == null) return false;
        return IsOwnerAllowed(me.cID, item.playerId, blockOtherPlayers);
    }

    public static bool MatchesIdFilters(HashSet<int> includeIds, HashSet<int> excludeIds, int templateId)
    {
        if (excludeIds != null && excludeIds.Contains(templateId)) return false;
        if (includeIds != null && includeIds.Count > 0 && !includeIds.Contains(templateId)) return false;
        return true;
    }

    public bool IsItemSkipped(int itemMapId, long nowMs)
    {
        long until;
        if (!skippedUntilMs.TryGetValue(itemMapId, out until)) return false;
        if (nowMs < until) return true;
        skippedUntilMs.Remove(itemMapId);
        return false;
    }

    public void SkipItem(int itemMapId, long nowMs, long durationMs)
    {
        if (itemMapId < 0) return;
        if (skippedUntilMs.Count >= MaxSkipEntries)
        {
            PruneExpired(nowMs);
            if (skippedUntilMs.Count >= MaxSkipEntries) skippedUntilMs.Clear();
        }
        skippedUntilMs[itemMapId] = nowMs + durationMs;
    }

    public void OnServerInfo(string msg)
    {
        if (string.IsNullOrEmpty(msg) || lastPickItemMapId < 0) return;
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - lastPickAttemptMs > 3000L) return;
        string folded = AutoSkhShopManager.Fold(msg);
        if (folded.Contains("khongthenhat") || folded.Contains("chuathenhat") || folded.Contains("cuanguoikhac"))
        {
            int badId = lastPickItemMapId;
            SkipItem(badId, now, ServerRejectSkipMs);
            lastPickItemMapId = -1;
            sameItemPickCount = 0;
            Char me = Char.GetChar();
            if (me != null && me.itemFocus != null && me.itemFocus.itemMapID == badId)
            {
                me.itemFocus = null;
            }
        }
    }

    public bool CanPickItem(ServerScr scr, Char me, ItemMap item, long nowMs)
    {
        if (scr == null || me == null || item == null || item.template == null) return false;
        if (GameScr.ll_hqa == null || !GameScr.ll_hqa.contains(item)) return false;
        if (IsItemSkipped(item.itemMapID, nowMs)) return false;
        if (!MatchesIdFilters(scr.includeIds, scr.excludeIds, item.template.id)) return false;
        return IsOwnerAllowed(me, item, scr.IsBlockOtherPlayers());
    }

    public static void SyncInputs(ServerScr scr)
    {
        if (scr == null) return;
        if (scr.list != null && !scr.list.isFocused)
        {
            TrySyncIntSet(scr.list.text, scr.includeIds);
        }
        if (scr.cmdChooseArea != null && !scr.cmdChooseArea.isFocused)
        {
            TrySyncIntSet(scr.cmdChooseArea.text, scr.excludeIds);
        }
        if (scr.oh_jja != null && !scr.oh_jja.isFocused)
        {
            try { scr.ParseItemList(scr.oh_jja.text); } catch { }
        }
    }

    public void SelectBestTarget(ServerScr scr, Char me, long nowMs)
    {
        if (scr == null || me == null || GameScr.ll_hqa == null) return;
        SyncInputs(scr);
        int limit = scr.cmdGlobal != null && scr.cmdGlobal.value ? int.MaxValue : 0x32;
        bool blockOthers = scr.IsBlockOtherPlayers();

        AutoDailyTaskModule daily = AutoDailyTaskModule.instance;
        bool protectDailyGold = daily != null && daily.flagEnabled != null && daily.flagEnabled.value
            && daily.currentQuest != null && daily.currentQuest.questType == 2 && !daily.currentQuest.isDone;

        if (me.itemFocus != null)
        {
            ItemMap target = me.itemFocus;
            bool stillPresent = GameScr.ll_hqa.contains(target);
            bool notSkipped = !IsItemSkipped(target.itemMapID, nowMs);
            if (protectDailyGold && stillPresent && notSkipped && target.template != null && target.template.type == 9
                && IsOwnerAllowed(me, target, blockOthers))
            {
                return;
            }
            bool validTarget = CanPickItem(scr, me, target, nowMs);
            if (!validTarget)
            {
                me.itemFocus = null;
            }
            else if (limit == int.MaxValue)
            {
                return;
            }
            else if (Math.Abs(me.cx - target.xEnd) <= limit && Math.Abs(me.cy - target.yEnd) <= limit)
            {
                return;
            }
            else
            {
                me.itemFocus = null;
            }
        }

        ItemMap best = null;
        int bestDist = int.MaxValue;
        int count = GameScr.ll_hqa.Size();
        for (int i = 0; i < count; i++)
        {
            ItemMap item = GameScr.ll_hqa.Get(i) as ItemMap;
            if (!CanPickItem(scr, me, item, nowMs)) continue;
            int dx = Math.Abs(me.cx - item.xEnd);
            int dy = Math.Abs(me.cy - item.yEnd);
            if (dx > limit || dy > limit) continue;
            int dist = dx + dy;
            if (dist < bestDist)
            {
                bestDist = dist;
                best = item;
            }
        }
        if (best != null) me.itemFocus = best;
    }

    public void ExecutePickup(ServerScr scr, Char me, long nowMs)
    {
        if (scr == null || me == null || me.meDead) return;
        ItemMap target = me.itemFocus;
        if (target == null) return;
        if (!CanPickItem(scr, me, target, nowMs))
        {
            me.itemFocus = null;
            lastPickItemMapId = -1;
            sameItemPickCount = 0;
            return;
        }
        if (Math.Abs(me.cx - target.xEnd) < 0x33 && Math.Abs(me.cy - target.yEnd) < 0x33)
        {
            if (nowMs - scr.lastOpenMenuTime < 0x227) return;
            scr.lastOpenMenuTime = nowMs;
            if (lastPickItemMapId == target.itemMapID)
            {
                sameItemPickCount++;
                if (sameItemPickCount > MaxSameItemRetries)
                {
                    SkipItem(target.itemMapID, nowMs, RetryExhaustSkipMs);
                    me.itemFocus = null;
                    lastPickItemMapId = -1;
                    sameItemPickCount = 0;
                    return;
                }
            }
            else
            {
                lastPickItemMapId = target.itemMapID;
                sameItemPickCount = 1;
            }
            lastPickAttemptMs = nowMs;
            Service.GetInstance().openMenu(target.itemMapID);
            return;
        }
        if (!me.isActionLocked)
        {
            if (!GameScr.autoCombatOn)
            {
                if (nowMs - scr.lastMoveTime >= TrainFarmOptimizer.NonTdltMoveGateMs)
                {
                    scr.lastMoveTime = nowMs;
                    TrainFarmOptimizer.StepBoundedToward(me, target.xEnd, target.yEnd, TrainFarmOptimizer.NonTdltMaxHopPx, false);
                }
            }
            else if (nowMs - scr.lastMoveTime > 100L)
            {
                scr.lastMoveTime = nowMs;
                scr.MoveDirectToPickup(target.xEnd, target.yEnd);
            }
        }
    }

    private void PruneExpired(long nowMs)
    {
        List<int> dead = null;
        foreach (KeyValuePair<int, long> kv in skippedUntilMs)
        {
            if (nowMs >= kv.Value)
            {
                if (dead == null) dead = new List<int>();
                dead.Add(kv.Key);
            }
        }
        if (dead != null)
        {
            for (int i = 0; i < dead.Count; i++) skippedUntilMs.Remove(dead[i]);
        }
    }

    private static void TrySyncIntSet(string raw, HashSet<int> dest)
    {
        if (dest == null) return;
        if (string.IsNullOrWhiteSpace(raw))
        {
            if (dest.Count > 0) dest.Clear();
            return;
        }
        HashSet<int> parsed = new HashSet<int>();
        string[] parts = raw.Split(',');
        for (int i = 0; i < parts.Length; i++)
        {
            string s = parts[i].Trim();
            if (s.Length == 0) continue;
            int id;
            if (!int.TryParse(s, out id) || id <= 0) return;
            parsed.Add(id);
        }
        dest.Clear();
        foreach (int id in parsed) dest.Add(id);
    }
}
