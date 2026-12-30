// StatUpMathHelper — MOD X - H TEAM (ModX_Game).
// Pure 64-bit math, TeaMobi step selection {1, 10, 100}, safe unboxing, and backward-compatible codec for AutoStatUpSettings.
using System;
using System.Collections.Generic;

public static class StatUpMathHelper
{
    public const sbyte MAGIC_HEADER = 127;
    public const sbyte FORMAT_VERSION = 1;

    public static int CalcAvailableBatch(int statIndex, long expPercent, int currentStat, short expForOneAdd, long[] critPrices)
    {
        if (expPercent <= 0L || currentStat < 0)
        {
            return 0;
        }
        long s = (long)currentStat;
        switch (statIndex)
        {
            case 0: // HP (+20/point)
            case 1: // MP (+20/point)
            {
                long cost1 = s + 1000L;
                long cost10 = (s + 1090L) * 10L;
                long cost100 = (s + 1990L) * 100L;
                if (expPercent >= cost100) return 100;
                if (expPercent >= cost10) return 10;
                if (expPercent >= cost1) return 1;
                return 0;
            }
            case 2: // Sức Đánh (+1/point)
            {
                if (s <= 0L) return 0;
                long mult = expForOneAdd > 0 ? (long)expForOneAdd : 100L;
                long cost1 = s * mult;
                long cost10 = (2L * s + 9L) * 10L / 2L * mult;
                long cost100 = (2L * s + 99L) * 100L / 2L * mult;
                if (cost1 <= 0L) return 0;
                if (expPercent >= cost100) return 100;
                if (expPercent >= cost10) return 10;
                if (expPercent >= cost1) return 1;
                return 0;
            }
            case 3: // Giáp (+1/point)
            {
                long cost1 = (s + 5L) * 100000L;
                long cost10 = (2L * s + 19L) * 10L / 2L * 100000L;
                long cost100 = (2L * s + 109L) * 100L / 2L * 100000L;
                if (expPercent >= cost100) return 100;
                if (expPercent >= cost10) return 10;
                if (expPercent >= cost1) return 1;
                return 0;
            }
            case 4: // Chí Mạng (+1/point)
            {
                if (critPrices == null || critPrices.Length == 0) return 0;
                int idx = currentStat >= critPrices.Length ? critPrices.Length - 1 : currentStat;
                long cost1 = critPrices[idx];
                return cost1 > 0L && expPercent >= cost1 ? 1 : 0;
            }
            default:
                return 0;
        }
    }

    // TeaMobi NRO server chỉ chấp nhận num thuộc {1, 10, 100} (Chí Mạng chỉ {1}).
    public static int PickPotentialStep(int statIndex, int currentStat, int targetValue, int availableBatch)
    {
        if (availableBatch <= 0 || targetValue <= currentStat)
        {
            return 0;
        }
        int remainingPoints = (statIndex == 0 || statIndex == 1)
            ? (targetValue - currentStat) / 20
            : (targetValue - currentStat);
        if (remainingPoints <= 0)
        {
            return 0;
        }
        if (statIndex == 4)
        {
            return 1;
        }
        if (remainingPoints >= 100 && availableBatch >= 100)
        {
            return 100;
        }
        if (remainingPoints >= 10 && availableBatch >= 10)
        {
            return 10;
        }
        return 1;
    }

    public static bool TryExtractStatIndex(object payload, out int statIndex)
    {
        statIndex = -1;
        if (payload == null)
        {
            return false;
        }
        try
        {
            int idx = Convert.ToInt32(payload);
            if (idx < 0 || idx > 4)
            {
                return false;
            }
            statIndex = idx;
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static string GetStatDisplayName(int statIndex)
    {
        switch (statIndex)
        {
            case 0: return "HP Gốc";
            case 1: return "KI Gốc";
            case 2: return "Sức Đánh Gốc";
            case 3: return "Giáp Gốc";
            case 4: return "Chí Mạng";
            default: return "Chỉ Số";
        }
    }

    public static string GetPromptHint(int statIndex)
    {
        if (statIndex == 0 || statIndex == 1)
        {
            return "mức " + GetStatDisplayName(statIndex) + " (chia hết 20)";
        }
        return "mức " + GetStatDisplayName(statIndex);
    }

    public static bool ParseStatListEntries(string rawList, List<StatAllocationEntry> output)
    {
        output.Clear();
        if (string.IsNullOrWhiteSpace(rawList))
        {
            return true;
        }
        string[] parts = rawList.Split('-');
        for (int i = 0; i < parts.Length; i++)
        {
            string part = parts[i].Trim().ToLowerInvariant();
            if (part.Length == 0)
            {
                continue;
            }
            int type = -1;
            int suffixLen = 0;
            if (part.EndsWith("hp")) { type = 0; suffixLen = 2; }
            else if (part.EndsWith("mp") || part.EndsWith("ki")) { type = 1; suffixLen = 2; }
            else if (part.EndsWith("sd")) { type = 2; suffixLen = 2; }
            else if (part.EndsWith("def")) { type = 3; suffixLen = 3; }
            else if (part.EndsWith("ar")) { type = 3; suffixLen = 2; }
            else if (part.EndsWith("cm") || part.EndsWith("cr")) { type = 4; suffixLen = 2; }
            else if (part.EndsWith("crit")) { type = 4; suffixLen = 4; }
            else
            {
                output.Clear();
                return false;
            }
            int val;
            string numPart = part.Substring(0, part.Length - suffixLen).Trim();
            if (!int.TryParse(numPart, out val) || val < 0)
            {
                output.Clear();
                return false;
            }
            output.Add(new StatAllocationEntry(type, val));
        }
        return true;
    }

    public static sbyte[] SerializeSettings(bool enabled, List<StatAllocationEntry> allocations)
    {
        DataOutputStream writer = new DataOutputStream();
        writer.WriteSByte(MAGIC_HEADER);
        writer.WriteSByte(FORMAT_VERSION);
        writer.WriteBool(enabled);
        int count = allocations != null ? allocations.Count : 0;
        writer.WriteInt3(count);
        for (int i = 0; i < count; i++)
        {
            StatAllocationEntry entry = allocations[i];
            writer.WriteSByte((sbyte)entry.amount);
            writer.WriteInt3(entry.statType);
        }
        return writer.ToBytes();
    }

    public static bool DeserializeSettings(sbyte[] data, List<StatAllocationEntry> allocations, out bool hasEnabledFlag, out bool enabled)
    {
        hasEnabledFlag = false;
        enabled = false;
        if (data == null || data.Length == 0 || allocations == null)
        {
            return false;
        }
        try
        {
            allocations.Clear();
            DataInputStream reader = new DataInputStream(data);
            if (data.Length >= 7 && data[0] == MAGIC_HEADER)
            {
                reader.ReadSByte(); // magic
                sbyte ver = reader.ReadSByte();
                if (ver >= 1)
                {
                    enabled = reader.ReadBool();
                    hasEnabledFlag = true;
                    int count = reader.read();
                    if (count < 0 || count > 256)
                    {
                        return false;
                    }
                    for (int i = 0; i < count; i++)
                    {
                        if (reader.readInt() < 5) break;
                        sbyte typeCode = reader.ReadSByte();
                        int val = reader.read();
                        if (typeCode >= 0 && typeCode <= 4 && val >= 0)
                        {
                            allocations.Add(new StatAllocationEntry((int)typeCode, val));
                        }
                    }
                    return true;
                }
            }
            // Legacy format: repeated (sbyte statType, int32 targetValue)
            while (reader.readInt() >= 5)
            {
                sbyte typeCode = reader.ReadSByte();
                int value = reader.read();
                if (typeCode >= 0 && typeCode <= 4 && value >= 0)
                {
                    allocations.Add(new StatAllocationEntry((int)typeCode, value));
                }
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}
