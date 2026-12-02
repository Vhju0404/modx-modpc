// TrainStatsItem — MOD X - H TEAM (ModX_Game).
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


public class TrainStatsItem : UIWidget // TypeDefIndex
{
// Methods

// RVA: 0x1C1AA0 Offset: 0x1C06A0 VA: 0x101C1AA0
public TrainStatsItem() {
  ;
  height = 0x50;
  return;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 7
public override void OnAction() { }

// RVA: 0x1C1AC0 Offset: 0x1C06C0 VA: 0x101C1AC0 Slot: 8
public override void Draw(mGraphics a) {
    AutoTrainModule module = (AutoTrainModule)(object)AutoTrainModule.instance;
    if (module.trainStartTime == 0)
    {
        mFont.tahoma_7b_dark.drawString(a, "Bạn cần phải bật AutoTrain để bắt đầu ghi log", x + 7, y + 3, 0);
        return;
    }
    long elapsed = TimeUtils.GetCurrentTimeMillis() - module.trainStartTime;
    mFont.tahoma_7b_dark.drawString(a, string.Concat("Thời gian up: ", TimeUtils.FormatDurationCompact(elapsed)), x + 7, y + 3, 0);
    Char ch = Char.GetChar();
    long gold = ch.xu - module.startGold;
    mFont.tahoma_7b_dark.drawString(a, string.Concat("Vàng đã up được: ", NinjaUtil.getDate2(gold)), x + 7, y + 0xf, 0);
    string avgText;
    if (elapsed < 1000)
    {
        avgText = "Trung bình: 0 v/h";
    }
    else
    {
        avgText = string.Concat("Trung bình: ", (gold / (elapsed / 1000) * 3600).ToString("N0"), " v/h");
    }
    mFont.tahoma_7b_dark.drawString(a, avgText, x + 7, y + 0x1b, 0);
    mFont.tahoma_7b_red.drawString(a, "Để up max speed + cụt tay", x + 7, y + 0x27, 0);
    mFont.tahoma_7b_red.drawString(a, "==> Hãy nâng cấp lên bản Auto Up Vàng", x + 7, y + 0x33, 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


