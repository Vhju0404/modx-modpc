// HkActionCache — MOD X - H TEAM (ModX_Game).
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


[CompilerGenerated]
[Serializable]
public sealed class HkActionCache
{
// Fields
public static readonly HkActionCache instance = new HkActionCache(); // 0x0
public static Action action92_0; // 0x4
public static Action action131_0; // 0x8
public static Predicate<Item> itemPredicate167_0; // 0xC

// Methods

// RVA: 0x19E1B0 Offset: 0x19CDB0 VA: 0x1019E1B0
static HkActionCache() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public HkActionCache() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x19E270 Offset: 0x19CE70 VA: 0x1019E270
internal void Invoke() {
    Char c = Char.GetChar();
    if (c.meDead)
    {
        int luong = Char.GetChar().luong;
        Char c2 = Char.GetChar();
        if (c2.luongKhoa + luong > 0)
        {
            Service.GetInstance().leaveClan();
            Char.GetChar().meDead = false;
            Char.GetChar().status = 1;
            Char.GetChar().updateSkillFall();
        }
    }
    return;
}

// RVA: 0x19E390 Offset: 0x19CF90 VA: 0x1019E390
internal void InvokeSecond() {
    try
    {
        int i = 0;
        while (true)
        {
            if (i < 1000)
            {
                Service service = (Service)(object)Service.GetInstance();
                service.requestModTemplate(i);
                Thread.Sleep(100);
                i = i + 1;
            }
            else
            {
                Thread.Sleep(1000);
                CrossProcessFileIo.WriteTextAtomic("Data\\clan_image.json", ItemImageTemplate.ToJson());
                return;
            }
        }
    }
    catch
    {
    }
}

// RVA: 0x19E4E0 Offset: 0x19D0E0 VA: 0x1019E4E0
internal bool MatchItem(Item a) {
    long need = AutoController.longArray_jqo[a.GetPowerRequire()];
    Char c = Char.GetChar();
    return c.xu < need;
}
}


