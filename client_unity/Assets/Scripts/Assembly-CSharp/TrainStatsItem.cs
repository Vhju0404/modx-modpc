// TrainStatsItem — MOD X - H TEAM (ModX_Game).
// Hiển thị đầy đủ thông số Log Up Vàng & Up SKH (vàng/h, thỏi vàng, SM/h, TNSM, tỉ lệ vàng rơi, May Mắn, đồ nhặt).
using System;

public class TrainStatsItem : UIWidget
{
    private static long s_trackedStartMs;
    private static long s_startPower;
    private static long s_startPotential;
    private static int s_startGoldBars;

    public TrainStatsItem()
    {
        height = 128;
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

    public override void Draw(mGraphics a)
    {
        AutoTrainModule module = (AutoTrainModule)(object)AutoTrainModule.instance;
        Char ch = Char.GetChar();
        if (module == null || ch == null || module.trainStartTime == 0)
        {
            mFont.tahoma_7b_dark.drawString(a, "Bật AutoTrain (Tàn Sát) để bắt đầu đo thống kê Up Vàng / SM.", x + 7, y + 4, 0);
            return;
        }
        if (s_trackedStartMs != module.trainStartTime)
        {
            s_trackedStartMs = module.trainStartTime;
            s_startPower = ch.cPower;
            s_startPotential = ch.expPercent;
            s_startGoldBars = CountBagItem(ch, AutoSkhLootFilter.ItemGoldBar);
        }
        long elapsed = TimeUtils.GetCurrentTimeMillis() - module.trainStartTime;
        if (elapsed < 0) elapsed = 0;
        int curBars = CountBagItem(ch, AutoSkhLootFilter.ItemGoldBar);
        int gainedBars = curBars - s_startGoldBars;
        long rawGold = ch.xu - module.startGold;
        long effGold = rawGold + (gainedBars > 0 ? (long)gainedBars * 500000000L : 0L);
        long gainedPower = ch.cPower > s_startPower ? ch.cPower - s_startPower : 0L;
        long gainedPot = ch.expPercent > s_startPotential ? ch.expPercent - s_startPotential : 0L;
        long goldPerHour = elapsed >= 1000L ? (long)(effGold * 3600000.0 / (double)elapsed) : 0L;
        long powerPerHour = elapsed >= 1000L ? (long)(gainedPower * 3600000.0 / (double)elapsed) : 0L;

        int picked = 0;
        if (ServerScr.instance != null && ServerScr.instance.entries != null)
        {
            for (int i = 0; i < ServerScr.instance.entries.Count; i++)
            {
                if (ServerScr.instance.entries[i].timeMillis >= module.trainStartTime) picked++;
            }
        }
        int skhInBag;
        int starInBag;
        CountBagSkhAndStar(ch, out skhInBag, out starInBag);
        int luckPct = AutoSkhLootFilter.ComputeLuckPercent(ch);

        int dy = y + 3;
        const int step = 12;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Thời gian up: ", TimeUtils.FormatDurationCompact(elapsed)), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Vàng hiện có: ", NinjaUtil.getDate2(ch.xu), " (", curBars.ToString(), " thỏi)"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Vàng đã up: +", NinjaUtil.getDate2(effGold), "  |  TB: ", NinjaUtil.getDate2(goldPerHour), " v/h"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("SM đã up: +", NinjaUtil.getDate2(gainedPower), "  |  TB: ", NinjaUtil.getDate2(powerPerHour), " sm/h"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("TN đã up: +", NinjaUtil.getDate2(gainedPot), "  |  TNSM: ", ch.tnsmValue.ToString(), "%"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Vàng rơi: ", ch.goldDropRate.ToString(), "%  |  May mắn: ", luckPct.ToString(), "%"), x + 7, dy, 0);
        dy += step;
        mFont.tahoma_7b_dark.drawString(a, string.Concat("Đã nhặt: ", picked.ToString(), " lượt  |  Túi: ", skhInBag.ToString(), " SKH · ", starInBag.ToString(), " Sao"), x + 7, dy, 0);
        dy += step;
        string mapInfo = string.Concat("Vị trí: ", AutoController.SafeMapName(TileMap.mapID), " [M", TileMap.mapID.ToString(), " K", TileMap.zoneID.ToString(), "]");
        mFont.tahoma_7b_dark.drawString(a, mapInfo, x + 7, dy, 0);
    }
}
