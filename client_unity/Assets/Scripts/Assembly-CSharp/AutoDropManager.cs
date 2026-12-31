// AutoDropManager — MOD X - H TEAM (ModX_Game).
// Máy trạng thái vứt đồ 2 bước chuẩn TeaMobi v250 (cmd = -43: useItem(1) -> confirm type 2/3 ngầm),
// tách riêng nhịp giãn giữa 2 món vứt thích nghi & nhịp xác nhận bước 1->2, né xung đột ăn đậu/dùng item,
// chống kẹt slot theo vòng tròn và bảo vệ tuyệt đối chống lệch ô khi túi đổi.
using System;
using System.Collections.Generic;

public sealed class AutoDropManager
{
    public const long ExternalUseCooldownMs = 1200L;
    public const long ExternalConfirmShiftMs = 950L;
    public const long AskTimeoutMs = 3000L;
    public const long ResultTimeoutMs = 3000L;
    public const long ConfirmMatchWindowMs = 4500L;
    public const long SlowMatchWindowMs = 4500L;
    public const long SlowBackoffMs = 2600L;
    public const long StepDownQuietMs = 20000L;
    public const int CleanDropsToStepDown = 4;

    private static readonly long[] DropGapStepsMs = new long[] { 1800L, 2600L, 3800L, 5200L };
    private static readonly long[] HoldStepsMs = new long[] { 420L, 1100L, 2200L };

    public static readonly AutoDropManager Shared = new AutoDropManager();

    private const int StateIdle = 0;
    private const int StateAwaitAsk = 1;
    private const int StateHoldingConfirm = 2;
    private const int StateAwaitResult = 3;

    private int state;
    private int pendingSlot = -1;
    private sbyte pendingIndexUI = -1;
    private int pendingTplId = -1;
    private int pendingQty = -1;
    private int pendingTotalQty = -1;
    private string pendingBagKey = string.Empty;
    private sbyte pendingConfirmType = 2;
    private sbyte pendingWhere = 1;
    private long pendingSentMs;
    private long pendingConfirmAtMs;
    private long lastPacketSentMs;
    private long nextDropAllowedMs;
    private long lastSlowMs;
    private int gapStep;
    private int holdStep;
    private int cleanDropStreak;
    private int scanCursor = -1;

    public int CurrentState { get { return state; } }
    public int CurrentGapStep { get { return gapStep; } }
    public int CurrentHoldStep { get { return holdStep; } }
    public long CurrentDropGapMs { get { return DropGapStepsMs[gapStep < DropGapStepsMs.Length ? gapStep : (DropGapStepsMs.Length - 1)]; } }

    public void Reset()
    {
        state = StateIdle;
        pendingSlot = -1;
        pendingIndexUI = -1;
        pendingTplId = -1;
        pendingQty = -1;
        pendingTotalQty = -1;
        pendingBagKey = string.Empty;
        pendingConfirmType = 2;
        pendingWhere = 1;
        pendingSentMs = 0L;
        pendingConfirmAtMs = 0L;
    }

    public void ResetAllForTest()
    {
        Reset();
        lastPacketSentMs = 0L;
        nextDropAllowedMs = 0L;
        lastSlowMs = 0L;
        gapStep = 0;
        holdStep = 0;
        cleanDropStreak = 0;
        scanCursor = -1;
    }

    public void NotifyExternalUseItem(long nowMs)
    {
        if (nowMs <= 0L) return;
        long allowAt = nowMs + ExternalUseCooldownMs;
        if (allowAt > nextDropAllowedMs) nextDropAllowedMs = allowAt;
        if (state == StateHoldingConfirm)
        {
            long confirmAt = nowMs + ExternalConfirmShiftMs;
            if (confirmAt > pendingConfirmAtMs) pendingConfirmAtMs = confirmAt;
        }
    }

    private static int CountTemplateQty(Item[] bag, int tplId)
    {
        if (bag == null || tplId < 0) return 0;
        int total = 0;
        for (int i = 0; i < bag.Length; i++)
        {
            Item it = bag[i];
            if (it != null && it.template != null && it.template.id == tplId)
            {
                total += it.quantity > 0 ? it.quantity : 1;
            }
        }
        return total;
    }

    private static Item FindPendingItem(Item[] bag, int slot, sbyte indexUI, out int foundIdx)
    {
        foundIdx = -1;
        if (bag == null) return null;
        if (slot >= 0 && slot < bag.Length)
        {
            Item direct = bag[slot];
            if (direct != null && (direct.indexUI < 0 || direct.indexUI == indexUI))
            {
                foundIdx = slot;
                return direct;
            }
        }
        for (int i = 0; i < bag.Length; i++)
        {
            Item it = bag[i];
            if (it != null && it.indexUI == indexUI)
            {
                foundIdx = i;
                return it;
            }
        }
        return null;
    }

    private bool IsPendingCompleted(Item[] bag)
    {
        if (bag == null || pendingSlot < 0 || pendingSlot >= bag.Length) return true;
        Item cur = bag[pendingSlot];
        if (cur == null || cur.template == null || cur.template.id != pendingTplId) return true;
        int curQty = cur.quantity > 0 ? cur.quantity : 1;
        if (curQty < pendingQty) return true;
        if (CountTemplateQty(bag, pendingTplId) < pendingTotalQty) return true;
        if (!string.IsNullOrEmpty(pendingBagKey) && AutoSkhLootFilter.BagKey(cur, pendingSlot) != pendingBagKey) return true;
        return false;
    }

    private void CompletePending(long nowMs, bool succeeded, AutoSkhLootFilter filter)
    {
        string doneKey = pendingBagKey;
        Reset();
        if (succeeded)
        {
            if (filter != null && !string.IsNullOrEmpty(doneKey)) filter.ClearDropTimeout(doneKey);
            cleanDropStreak++;
            if (cleanDropStreak >= CleanDropsToStepDown && (lastSlowMs <= 0L || (nowMs - lastSlowMs) >= StepDownQuietMs))
            {
                cleanDropStreak = 0;
                if (holdStep > 0) holdStep--;
                else if (gapStep > 0) gapStep--;
            }
            long nextAt = nowMs + CurrentDropGapMs;
            if (nextAt > nextDropAllowedMs) nextDropAllowedMs = nextAt;
        }
    }

    public void Tick(
        Item[] bag,
        Dictionary<int, int> idCounts,
        AutoSkhLootFilter filter,
        long nowMs,
        Action<sbyte, sbyte, sbyte> sendUseItem)
    {
        if (bag == null || bag.Length == 0 || idCounts == null || idCounts.Count < 1 || sendUseItem == null)
        {
            Reset();
            return;
        }
        if (filter != null) filter.Prune(bag, nowMs);

        if (state == StateHoldingConfirm)
        {
            if (IsPendingCompleted(bag))
            {
                CompletePending(nowMs, true, filter);
                return;
            }
            if (nowMs < pendingConfirmAtMs) return;

            int foundIdx;
            Item cur = FindPendingItem(bag, pendingSlot, pendingIndexUI, out foundIdx);
            int minStars;
            if (cur == null || cur.template == null || cur.template.id != pendingTplId
                || !idCounts.TryGetValue(pendingTplId, out minStars)
                || !AutoSkhLootFilter.CanSafeDropByRule(cur, minStars))
            {
                Reset();
                return;
            }
            pendingSlot = foundIdx;
            pendingQty = cur.quantity > 0 ? cur.quantity : 1;
            pendingTotalQty = CountTemplateQty(bag, pendingTplId);
            pendingBagKey = AutoSkhLootFilter.BagKey(cur, foundIdx);
            sbyte confirmType = pendingConfirmType;
            sbyte where = pendingWhere;
            sbyte idx = pendingIndexUI;
            state = StateAwaitResult;
            pendingSentMs = nowMs;
            lastPacketSentMs = nowMs;
            if (filter != null) filter.SetLastDropCandidate(cur, foundIdx, nowMs);
            sendUseItem(confirmType, where, idx);
            return;
        }

        if (state == StateAwaitAsk || state == StateAwaitResult)
        {
            if (IsPendingCompleted(bag))
            {
                CompletePending(nowMs, true, filter);
                return;
            }
            long timeoutMs = state == StateAwaitAsk ? AskTimeoutMs : ResultTimeoutMs;
            if ((nowMs - pendingSentMs) < timeoutMs) return;

            if (filter != null && pendingSlot >= 0 && pendingSlot < bag.Length && bag[pendingSlot] != null)
            {
                filter.RecordDropTimeout(bag[pendingSlot], pendingSlot, nowMs);
            }
            cleanDropStreak = 0;
            scanCursor = pendingSlot;
            Reset();
            long retryAt = nowMs + 600L;
            if (retryAt > nextDropAllowedMs) nextDropAllowedMs = retryAt;
            return;
        }

        if (nowMs < nextDropAllowedMs) return;

        int len = bag.Length;
        int start = (scanCursor >= 0 && scanCursor < len) ? ((scanCursor - 1 + len) % len) : (len - 1);
        for (int step = 0; step < len; step++)
        {
            int i = (start - step + len) % len;
            Item item = bag[i];
            int minStars;
            if (item == null || item.template == null || !idCounts.TryGetValue(item.template.id, out minStars)) continue;
            if (!AutoSkhLootFilter.CanSafeDropByRule(item, minStars)) continue;
            if (filter != null && filter.IsDropBlacklisted(item, i, nowMs)) continue;

            sbyte slotUi = (sbyte)(item.indexUI >= 0 ? item.indexUI : i);
            pendingSlot = i;
            pendingIndexUI = slotUi;
            pendingTplId = item.template.id;
            pendingQty = item.quantity > 0 ? item.quantity : 1;
            pendingTotalQty = CountTemplateQty(bag, pendingTplId);
            pendingBagKey = AutoSkhLootFilter.BagKey(item, i);
            pendingConfirmType = 2;
            pendingWhere = 1;
            pendingSentMs = nowMs;
            lastPacketSentMs = nowMs;
            scanCursor = i;
            state = StateAwaitAsk;
            if (filter != null) filter.SetLastDropCandidate(item, i, nowMs);
            sendUseItem(1, 1, slotUi);
            return;
        }
    }

    public bool TryHandleDropConfirm(
        sbyte itemAction,
        string info,
        sbyte where,
        sbyte index,
        bool enabled,
        Item[] bag,
        Dictionary<int, int> idCounts,
        long nowMs)
    {
        if (!enabled || state != StateAwaitAsk || where != 1 || (itemAction != 0 && itemAction != 1)) return false;
        if (index != pendingIndexUI || (nowMs - pendingSentMs) > ConfirmMatchWindowMs) return false;
        if (bag == null || idCounts == null) return false;

        int foundIdx;
        Item cur = FindPendingItem(bag, pendingSlot, index, out foundIdx);
        int minStars;
        if (cur == null || cur.template == null || cur.template.id != pendingTplId
            || !idCounts.TryGetValue(pendingTplId, out minStars)
            || !AutoSkhLootFilter.CanSafeDropByRule(cur, minStars))
        {
            Reset();
            return false;
        }

        pendingSlot = foundIdx;
        pendingWhere = where;
        pendingConfirmType = (sbyte)(itemAction == 0 ? 3 : 2);
        long holdMs = HoldStepsMs[holdStep < HoldStepsMs.Length ? holdStep : (HoldStepsMs.Length - 1)];
        pendingConfirmAtMs = nowMs + holdMs;
        state = StateHoldingConfirm;
        return true;
    }

    public void OnServerInfo(string text, long nowMs, AutoSkhLootFilter filter)
    {
        if (string.IsNullOrEmpty(text)) return;
        string low = text.ToLowerInvariant();
        if (low.Contains("không thể bỏ") || low.Contains("khong the bo")
            || low.Contains("không thể vứt") || low.Contains("khong the vut"))
        {
            if (state != StateIdle)
            {
                if (filter != null) filter.MarkLastDropRejected(nowMs);
                scanCursor = pendingSlot;
                Reset();
                long nextAt = nowMs + 600L;
                if (nextAt > nextDropAllowedMs) nextDropAllowedMs = nextAt;
            }
            return;
        }

        bool isSlow = low.Contains("từ từ") || low.Contains("tu tu")
            || low.Contains("quá nhanh") || low.Contains("qua nhanh");
        if (isSlow && lastPacketSentMs > 0L && (nowMs - lastPacketSentMs) <= SlowMatchWindowMs)
        {
            lastSlowMs = nowMs;
            cleanDropStreak = 0;
            if (state == StateAwaitResult && holdStep + 1 < HoldStepsMs.Length)
            {
                holdStep++;
            }
            if (gapStep + 1 < DropGapStepsMs.Length)
            {
                gapStep++;
            }
            if (pendingSlot >= 0)
            {
                // Giữ lại chính ô vừa bị server báo "Từ từ" để lần sau vứt lại nó ngay sau backoff
                scanCursor = pendingSlot + 1;
            }
            Reset();
            long backoffAt = nowMs + SlowBackoffMs;
            if (backoffAt > nextDropAllowedMs) nextDropAllowedMs = backoffAt;
        }
    }
}
