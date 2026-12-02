// DailyQuestInfo — MOD X - H TEAM (ModX_Game).
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;


public class DailyQuestInfo
{
// Fields
public string questText; // 0x8
public int mobTemplateId; // 0xC
public int curCount; // 0x10
public int needCount; // 0x14
public int questType; // 0x18
public bool isDone; // 0x1C
public int mapId; // 0x20
public int zoneId; // 0x24
public int difficulty; // 0x28
public static int[] staticSteps; // 0x0

// Methods

// RVA: 0x3E6F20 Offset: 0x3E5B20 VA: 0x103E6F20
public DailyQuestInfo(string a) {
    mobTemplateId = -1;
    questType = -1;
    mapId = -1;
    zoneId = -1;
    difficulty = -1;
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    string s = a.Replace("\u0008", "\n").Replace(".", "");
    System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(s, "Nhiệm vụ cấp độ\\s+(.+?):");
    if (match.Success)
    {
        string grp = match.Groups[1].ToString().Trim();
        if (grp.IndexOf("dễ", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            difficulty = 0;
        }
        else
        {
            difficulty = grp.IndexOf("siêu khó", StringComparison.OrdinalIgnoreCase) >= 0 ? 2 : 1;
        }
    }
    match = System.Text.RegularExpressions.Regex.Match(s, "([\\d,]+)\\s*/\\s*([\\d,]+)");
    int parsedCur = 0;
    int parsedNeed = 0;
    if (match.Success)
    {
        int.TryParse(match.Groups[1].ToString().Replace(".", "").Replace(",", ""), out parsedCur);
        int.TryParse(match.Groups[2].ToString().Replace(".", "").Replace(",", ""), out parsedNeed);
    }
    curCount = parsedCur;
    needCount = parsedNeed;
    if (needCount > 0 && curCount >= needCount)
    {
        isDone = true;
    }
    match = System.Text.RegularExpressions.Regex.Match(s, "Nhiệm vụ cấp độ\\s+.+?:\\s*(.+)");
    if (match.Success)
    {
        questText = match.Groups[1].ToString().Trim();
        bool keep = false;
        if (!questText.Contains("Ăn trộm"))
        {
            if (!questText.Contains("Hạ"))
            {
                if (!questText.Contains("Nhặt"))
                {
                    if (questText.Contains("Đánh bại"))
                    {
                        questType = 3;
                    }
                }
                else
                {
                    questType = 2;
                }
                keep = true;
            }
            else
            {
                questType = 1;
                System.Text.RegularExpressions.Match match3 = System.Text.RegularExpressions.Regex.Match(s, "Hạ\\s+[\\d,]+\\s+(.+)");
                if (match3.Success && Mob.arrMobTemplate != null)
                {
                    string nm = match3.Groups[1].ToString().Trim();
                    for (int i = 0; i < Mob.arrMobTemplate.Length; i++)
                    {
                        MobTemplate mt = Mob.arrMobTemplate[i];
                        if (mt != null && mt.name != null &&
                            (string.Equals(mt.name, nm, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(mt.name.Replace(".", ""), nm, StringComparison.OrdinalIgnoreCase)))
                        {
                            mobTemplateId = mt.mobTemplateId;
                            break;
                        }
                    }
                    if (mobTemplateId != -1)
                    {
                        keep = true;
                    }
                }
            }
        }
        if (!keep && !isDone)
        {
            questType = -1;
        }
    }
    match = System.Text.RegularExpressions.Regex.Match(s, "Địa điểm\\s*:?\\s*(.+)");
    if (match.Success && TileMap.stringArray_nqx != null)
    {
        string loc = match.Groups[1].ToString().Trim();
        for (int i = 0; i < TileMap.stringArray_nqx.Length; i++)
        {
            string mapName = TileMap.stringArray_nqx[i];
            if (mapName != null &&
                (string.Equals(loc, mapName, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(loc, mapName.Replace(".", ""), StringComparison.OrdinalIgnoreCase)))
            {
                mapId = i;
                break;
            }
        }
    }
    if (isDone)
    {
        if (questType == -1)
        {
            questType = 0;
        }
        return;
    }
    if (questType == 1)
    {
        if (mapId == -1)
        {
            questType = -1;
        }
        else if (System.Array.IndexOf(staticSteps, mapId) != -1)
        {
            Char me = Char.GetChar();
            if (me != null && me.taskMaint != null && me.taskMaint.id < 0x19)
            {
                questType = -1;
            }
        }
    }
    AutoDailyTaskModule mgr = (AutoDailyTaskModule)(object)AutoDailyTaskModule.instance;
    if (mgr == null || mgr.optionFlags == null || mgr.optionFlags.Length < 3)
    {
        return;
    }
    if (difficulty != mgr.currentMapId)
    {
        questType = -1;
        return;
    }
    if (questType == 1)
    {
        if (mgr.optionFlags[0] == null || !mgr.optionFlags[0].value)
        {
            questType = -1;
            return;
        }
    }
    if (questType == 2)
    {
        if (mgr.optionFlags[1] == null || !mgr.optionFlags[1].value)
        {
            questType = -1;
            return;
        }
    }
    if (questType != 3)
    {
        return;
    }
    if (mgr.optionFlags[2] != null && mgr.optionFlags[2].value)
    {
        return;
    }
    questType = -1;
}

// RVA: 0x3E6EB0 Offset: 0x3E5AB0 VA: 0x103E6EB0
static DailyQuestInfo() {
    staticSteps = new int[] { 102, 92, 93, 94, 96, 97, 98, 99, 100, 103 };
}
}


