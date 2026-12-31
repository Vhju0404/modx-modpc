// TrainStatsItem — MOD X - H TEAM (ModX_Game).
// Hiển thị trọn bộ thông số Log Up Vàng & CombatAnalytics: vàng/SM/TN, đòn/phút, quái hạ/phút, tỷ lệ trúng/hụt, may mắn, đồ nhặt.
using System;

public class TrainStatsItem : UIWidget
{
    public TrainStatsItem()
    {
        height = 152;
    }

    public override void OnAction() { }

    public override void Update() { }

    private static int CountBagItem(Char ch, int templateId)
    {
        if (ch == null || ch.arrItemBag == null) return 0;
        int total = 0;
        for (int i = 0; i < ch.arrItemBag.Length; i++)
        {
            Item it = ch.arrItemBag[i];
            if (it != null && it.template != null && it.template.id == templateId)
            {
                total += it.quantity > 0 ? it.quantity : 1;
            }
        }
        return total;
    }

    private static void CountBagSkhAndStar(Char ch, out int skhCount, out int starCount)
    {
        skhCount = 0;
        starCount = 0;
        if (ch == null || ch.arrItemBag == null) return;
        for (int i = 0; i < ch.arrItemBag.Length; i++)
        {
            Item it = ch.arrItemBag[i];
            if (it == null || it.template == null || it.template.type < 0 || it.template.type > 4) continue;
            if (AutoSkhLootFilter.IsSkh(it)) skhCount++;
            else if (AutoSkhLootFilter.GetStars(it) >= 2) starCount++;
        }
    }

    private static string Fmt1(double v)
    {
        return v.ToString("0.0");
    }

    public override void Draw(mGraphics a)
    {
        Char ch = Char.GetChar();
        TrainSessionTracker tr = TrainSessionTracker.Shared;
        if (ch == null || tr.ActiveStartMs <= 0L)
        {
            mFont.tahoma_7b_dark.drawString(a, "Vào game hoặc bật AutoTrain để bắt đầu đo thống kê.", x + 7, y + 4, 0);
            return;
        }
        long nowMs = TimeUtils.GetCurrentTimeMillis();
        tr.FlushExpiredAttacks(nowMs);
        long elapsed = nowMs - tr.ActiveStartMs;
        if (elapsed < 0L) elapsed = 0L;
        int curBars = CountBagItem(ch, AutoSkhLootFilter.ItemGoldBar);
        long gainedGold = tr.ActiveGainedGold > 0L ? tr.ActiveGainedGold : tr.ActivePickedGold;
        long gainedPower = tr.ActiveGainedPower;
        long gainedPot = tr.ActiveGainedPotential;
        long goldPerHour = TrainSessionTracker.ComputePerHour(gainedGold, elapsed);
        long powerPerHour = TrainSessionTracker.ComputePerHour(gainedPower, elapsed);

        int hitsSent = tr.ActiveAttacksSent;
        int hitsLanded = tr.ActiveAttacksHit;
        int hitsMissed = tr.ActiveAttacksMissed;
        int mobsKilled = tr.ActiveMobsKilled;
        double hitsPerMin = TrainSessionTracker.ComputePerMinute(hitsSent, elapsed);
        double killsPerMin = TrainSessionTracker.ComputePerMinute(mobsKilled, elapsed);
        double hitPct = TrainSessionTracker.ComputeHitPercent(hitsLanded, hitsMissed);
        double missPct = (hitsLanded + hitsMissed) > 0 ? Math.Round(100.0 - hitPct, 1) : 0.0;

        int skhInBag;
        int starInBag;
        CountBagSkhAndStar(ch, out skhInBag, out starInBag);
        int luckPct = AutoSkhLootFilter.ComputeLuckPercent(ch);

        int dy = y + 3;
        const int step = 12;
        string modeTag = tr.TrainActive ? " (AutoTrain)" : " (Phiên game)";
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Thời gian up: ", TimeUtils.FormatDurationCompact(elapsed), modeTag), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Vàng hiện có: ", NinjaUtil.getDate2(ch.xu), " (", curBars.ToString(), " thỏi)"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Vàng đã up: +", NinjaUtil.getDate2(gainedGold), "  |  TB: ", NinjaUtil.getDate2(goldPerHour), " v/h"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("SM đã up: +", NinjaUtil.getDate2(gainedPower), "  |  TB: ", NinjaUtil.getDate2(powerPerHour), " sm/h"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("TN đã up: +", NinjaUtil.getDate2(gainedPot), "  |  TNSM: ", ch.tnsmValue.ToString(), "%"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Đòn đánh: ", NinjaUtil.getDate2(hitsSent), "  |  ", Fmt1(hitsPerMin), " đòn/phút"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Quái đã hạ: ", NinjaUtil.getDate2(mobsKilled), "  |  ", Fmt1(killsPerMin), " quái/phút"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Trúng: ", hitsLanded.ToString(), " (", Fmt1(hitPct), "%) | Hụt: ", hitsMissed.ToString(), " (", Fmt1(missPct), "%) | +", tr.DisplayMarginMs.ToString(), "ms"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Vàng rơi: ", ch.goldDropRate.ToString(), "%  |  May mắn: ", luckPct.ToString(), "%"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Nhặt: ", tr.ActivePickedCount.ToString(), " lượt (+", NinjaUtil.getDate2(tr.ActivePickedGold), "v) | ", skhInBag.ToString(), " SKH · ", starInBag.ToString(), " Sao"), x + 7, dy, 0);
        dy += step;
        string mapInfo = string.Concat("Vị trí: ", AutoController.SafeMapName(TileMap.mapID), " [M", TileMap.mapID.ToString(), " K", TileMap.zoneID.ToString(), "]");
        mFont.tahoma_7b_dark.drawString(a, mapInfo, x + 7, dy, 0);
    }
}
