// PetPowerRateTracker — MOD X - H TEAM (ModX_Game).
using System;

public static class PetPowerRateTracker
{
    private const int MAX_SAMPLES = 128;
    private const long WINDOW_MS = 120000L;
    private const long SAMPLE_INTERVAL_MS = 1000L;
    private const long MIN_ELAPSED_MS = 1000L;
    private const double MS_PER_HOUR = 3600000.0;

    private struct Sample
    {
        public long TimeMs;
        public long Power;
    }

    private static readonly Sample[] samples = new Sample[MAX_SAMPLES];
    private static int head;
    private static int count;
    private static int trackedOwnerId;
    private static long lastPower;

    public static void Reset()
    {
        head = 0;
        count = 0;
        trackedOwnerId = 0;
        lastPower = 0L;
    }

    public static void RecordSample(int ownerCharId, long petPower, long nowMs)
    {
        if (petPower <= 0L || nowMs <= 0L)
        {
            return;
        }

        if (count > 0)
        {
            int tail = (head + count - 1) % MAX_SAMPLES;
            long newestTime = samples[tail].TimeMs;
            if (ownerCharId != trackedOwnerId || petPower < lastPower || nowMs < newestTime || nowMs - newestTime > WINDOW_MS)
            {
                Reset();
            }
        }

        trackedOwnerId = ownerCharId;
        lastPower = petPower;

        if (count == 0)
        {
            PushSample(nowMs, petPower);
            return;
        }

        int newestIdx = (head + count - 1) % MAX_SAMPLES;
        if (nowMs - samples[newestIdx].TimeMs >= SAMPLE_INTERVAL_MS)
        {
            PushSample(nowMs, petPower);
        }
        PruneExpired(nowMs);
    }

    public static long GetPowerPerHour(int ownerCharId, long currentPower, long nowMs)
    {
        if (currentPower <= 0L || nowMs <= 0L)
        {
            return 0L;
        }

        if (count == 0)
        {
            RecordSample(ownerCharId, currentPower, nowMs);
            return 0L;
        }

        int tail = (head + count - 1) % MAX_SAMPLES;
        long newestTime = samples[tail].TimeMs;
        if (ownerCharId != trackedOwnerId || currentPower < lastPower || nowMs < newestTime || nowMs - newestTime > WINDOW_MS)
        {
            Reset();
            RecordSample(ownerCharId, currentPower, nowMs);
            return 0L;
        }

        lastPower = currentPower;
        PruneExpired(nowMs);

        Sample oldest = samples[head];
        long elapsedMs = nowMs - oldest.TimeMs;
        long deltaPower = currentPower - oldest.Power;
        return ComputeRatePerHour(deltaPower, elapsedMs);
    }

    public static long ComputeRatePerHour(long deltaPower, long elapsedMs)
    {
        if (deltaPower <= 0L || elapsedMs < MIN_ELAPSED_MS)
        {
            return 0L;
        }
        double rate = ((double)deltaPower * MS_PER_HOUR) / (double)elapsedMs;
        if (double.IsNaN(rate) || double.IsInfinity(rate) || rate <= 0.0)
        {
            return 0L;
        }
        if (rate >= (double)long.MaxValue)
        {
            return long.MaxValue;
        }
        return (long)Math.Round(rate);
    }

    public static int DrawPetHud(mGraphics g, Char pet, int ownerCharId, int baseY)
    {
        if (g == null || pet == null)
        {
            return baseY + 80;
        }

        long nowMs = TimeUtils.GetCurrentTimeMillis();
        long smPerHour = GetPowerPerHour(ownerCharId, pet.cPower, nowMs);
        long tiemNang = pet.expPercent > 0L ? pet.expPercent : 0L;

        mFont font = mFont.tahoma_7_yellow;
        mFont border = mFont.tahoma_7_grey;
        int y = baseY + 10;

        font.drawStringBorder(g, "Đệ Tử:", 0x14, y, 0, border);
        y += 10;

        string smLine = string.Concat(new string[] {
            "Sức Mạnh: ", NinjaUtil.getDate2(pet.cPower),
            " (", NinjaUtil.getDate2(smPerHour), " sm/h)"
        });
        font.drawStringBorder(g, smLine, 0x1e, y, 0, border);
        y += 10;

        font.drawStringBorder(g, string.Concat("Tiềm Năng: ", NinjaUtil.getDate2(tiemNang)), 0x1e, y, 0, border);
        y += 10;

        font.drawStringBorder(g, string.Concat("Thể Lực: ", NinjaUtil.getDate2(pet.skillStateTimer), "/", NinjaUtil.getDate2(pet.cMaxStamina)), 0x1e, y, 0, border);
        y += 10;

        font.drawStringBorder(g, string.Concat("HP: ", NinjaUtil.getDate2(pet.cHP), "/", NinjaUtil.getDate2(pet.cMaxHP)), 0x1e, y, 0, border);
        y += 10;

        font.drawStringBorder(g, string.Concat("KI: ", NinjaUtil.getDate2(pet.cMP), "/", NinjaUtil.getDate2(pet.cMaxMP)), 0x1e, y, 0, border);
        y += 10;

        font.drawStringBorder(g, string.Concat("Sức Đánh: ", NinjaUtil.getDate2(pet.attackPower)), 0x1e, y, 0, border);
        y += 10;

        font.drawStringBorder(g, string.Concat("Giáp: ", NinjaUtil.getDate2(pet.armor)), 0x1e, y, 0, border);
        return y + 10;
    }

    private static void PushSample(long timeMs, long power)
    {
        if (count == MAX_SAMPLES)
        {
            head = (head + 1) % MAX_SAMPLES;
            count--;
        }
        int idx = (head + count) % MAX_SAMPLES;
        samples[idx].TimeMs = timeMs;
        samples[idx].Power = power;
        count++;
    }

    private static void PruneExpired(long nowMs)
    {
        while (count > 1 && nowMs - samples[head].TimeMs > WINDOW_MS)
        {
            head = (head + 1) % MAX_SAMPLES;
            count--;
        }
    }
}
