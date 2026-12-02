// Class68EntityCard — MOD X - H TEAM (ModX_Game).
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


public class Info_RadaScr
{
// Fields
public sbyte rank; // 0x8
public sbyte amount; // 0x9
public sbyte max_amount; // 0xA
public sbyte typeMonster; // 0xB
public int id; // 0xC
public int no; // 0x10
public int idIcon; // 0x14
public string name; // 0x18
public string info; // 0x1C
public sbyte level; // 0x20
public sbyte isUse; // 0x21
public Char charInfo; // 0x24
public Mob mobInfo; // 0x28
public ItemOption[] itemOption; // 0x2C
private int[] intArray_iml; // 0x30
private int count; // 0x34
private long timeRequest; // 0x38
public ChatPopup cp; // 0x40
public MyVector eff; // 0x44

// Methods

// RVA: 0x3D11F0 Offset: 0x3CFDF0 VA: 0x103D11F0
public void SetInfo(int a, int b, int c, sbyte d, sbyte e, short f, string g, string h, Char i, ItemOption[] j) {
    Mob var1;
  id = a;
  no = b;
  idIcon = c;
  rank = d;
  typeMonster = e;
  if (f != -1) {

    var1 = new Mob();
    mobInfo = var1;
    if (mobInfo == null) {
    }
    mobInfo.templateId = (int)f;
  }
  name = g;
  info = h;
  charInfo = i;
  itemOption = j;
  addItemDetail();
  return;
}

// RVA: 0x3D13A0 Offset: 0x3CFFA0 VA: 0x103D13A0
public static Info_RadaScr GetInfo(MyVector a, int b) {
    if (a != null)
    {
        int i = 0;
        while (true)
        {
            if (a.Size() <= i)
            {
                break;
            }
            Info_RadaScr card = (Info_RadaScr)a.Get(i);
            if (card != null)
            {
                if (card.id == b)
                {
                    return card;
                }
            }
            i = i + 1;
        }
    }
    return null;
}

// RVA: 0x3D1440 Offset: 0x3D0040 VA: 0x103D1440
public void paintInfo(mGraphics a, int b, int c) {
    count = count + 1;
    // IL2CPP (VA 0x103D1440, pass-2 re-sweep): the binary THROWS NRE on null
    // intArray_iml / mobInfo / arrMobTemplate / template element — native je ->
    // call 0x100BDBD0 at the entry Length access (0x103D1479) and at each of the
    // three arrMobTemplate[mobInfo.templateId] accesses (0x103D14FA/0x103D1502,
    // 0x103D153B/0x103D1545, 0x103D1608/0x103D160E). The decompiler's
    // silent-return null guards (if intArray_iml != null / mobInfo != null &&
    // arrMobTemplate != null / skill != null) are invented — removed. The three
    // accesses are kept as written (no skill local): the binary re-loads the
    // element for the null test, the data test and the Paint receiver. Only the
    // charInfo != null guard is real (native je ret at 0x103D149A).
    if (intArray_iml.Length - 1 < count)
    {
        count = 0;
    }
    if (typeMonster != 0)
    {
        if (charInfo != null)
        {
            charInfo.paintBodyParts(a, b, c, 1, intArray_iml[count], true);
        }
        return;
    }
    if (Mob.arrMobTemplate[mobInfo.templateId] == null)
    {
        return;
    }
    if (Mob.arrMobTemplate[mobInfo.templateId].data == null)
    {
        if (timeRequest >= GameCanvas.timeNow)
        {
            return;
        }
        timeRequest = GameCanvas.timeNow + 1500;
        mobInfo.getData();
        return;
    }
    Mob.arrMobTemplate[mobInfo.templateId].data.Paint(a, intArray_iml[count], b, c, 0, 0);
}

// RVA: 0x3D1E10 Offset: 0x3D0A10 VA: 0x103D1E10
public void PaintCard(mGraphics a, int b, int c) {
    if (amount == max_amount)
    {
        if (eff.Size() == 0)
        {
            int n = Res.random_Am(1, 5);
            int i = 0;
            if (0 < n)
            {
                do
                {
                    GridCell item = new GridCell();
                    item.x = Res.random_Am(5, 0x19);
                    item.y = Res.random_Am(5, 0x19);
                    int r = Res.random_Am(0, 8);
                    item.frameId = 0;
                    item.layer = -1;
                    item.tileId = r * i;
                    eff.Add(item);
                    i = i + 1;
                }
                while (i < n);
            }
        }
    }
    int idx = 0;
    MyVector vec = eff;
    // IL2CPP (VA 0x103D1E10, batch 11 F19): binary is `while (true)` — null eff throws NRE
    // (jz 0x103D20D5 -> call 0x100BDBD0); src's `while (vec != null)` exits silently on null eff.
    while (true)
    {
        if (vec.Size() <= idx)
        {
            return;
        }
        GridCell item = (GridCell)eff.Get(idx);
        if (item != null)
        {
            if (item.frameId < item.tileId)
            {
                item.frameId = item.frameId + 1;
            }
            if (item.tileId <= item.frameId)
            {
                int frame = (GameCanvas.gameTick / 3) % (RadarScr.fraEff.frameCount + 1);
                item.layer = frame;
                if (frame < RadarScr.fraEff.frameCount)
                {
                    RadarScr.fraEff.Paint(item.layer, item.x + b, item.y + c, 0, 3, a);
                }
                else
                {
                    eff.RemoveAt(idx);
                    idx = idx - 1;
                }
            }
        }
        idx = idx + 1;
        vec = eff;
    }
}

// RVA: 0x3D1670 Offset: 0x3D0270 VA: 0x103D1670
public void addItemDetail() {
    cp = new ChatPopup();
    string acc = string.Concat(string.Empty, "\n|6|", info);
    acc = string.Concat(acc, "\n--");
    if (itemOption != null)
    {
        int level_arg = 0;
        while (true)
        {
            int found = -1;
            for (int u = 0; u < itemOption.Length; u++)
            {
                string disp0 = itemOption[u].getOptionString();
                if (!disp0.Equals(string.Empty))
                {
                    if (level_arg == (int)itemOption[u].activeCard)
                    {
                        found = u;
                        break;
                    }
                }
            }
            if (found < 0)
            {
                break;
            }
            if (level_arg == 0)
            {
                acc = string.Concat(acc, "\n|6|2|--", mResources.unlock, "--");
            }
            else
            {
                acc = string.Concat(new string[] { acc, "\n|6|2|--", mResources.equip, " Lv.", level_arg.ToString(), "--" });
            }
            for (int u = 0; u < itemOption.Length; u++)
            {
                string disp = itemOption[u].getOptionString();
                if (!disp.Equals(string.Empty))
                {
                    if (level_arg == (int)itemOption[u].activeCard)
                    {
                        string prefix = "1";
                        if (level == 0)
                        {
                            prefix = "2";
                        }
                        else
                        {
                            ItemOption opt = itemOption[u];
                            if (opt.activeCard != 0 && (isUse == 0 || level < opt.activeCard))
                            {
                                prefix = "2";
                            }
                        }
                        acc = string.Concat(new string[] { acc, "\n|", prefix, "|1|", disp });
                    }
                }
            }
            level_arg = level_arg + 1;
        }
    }
    cp.sayWidth = RadarScr.wText;
    cp.cx = RadarScr.xText;
    cp.stringArray_fzi = mFont.tahoma_7.WrapText(acc, cp.sayWidth - 8);
    cp.delay = 10000000;
    cp.c = null;
    // IL2CPP (VA 0x103D1670, batch 11 F20): binary THROWS NRE when WrapText returns null
    // (jz 0x103D1BAC -> call 0x100BDBD0); src skipped the ch/cy/iconID/lim assignments.
    cp.ch = cp.stringArray_fzi.Length * 0xc;
    cp.cy = RadarScr.yText;
    cp.iconID = 10;
    int diff = cp.ch - RadarScr.hText;
    cp.lim = diff;
    if (diff < 0)
    {
        cp.lim = 0;
    }
    return;
}

// RVA: 0x3D12F0 Offset: 0x3CFEF0 VA: 0x103D12F0
public void SetTypeA(sbyte a) {
  level = a;
  addItemDetail();
  return;
}

// RVA: 0x3D1140 Offset: 0x3CFD40 VA: 0x103D1140
public Info_RadaScr() {
    int[] var1;
    MyVector var2;
  var1 = new int[10] { 0, 0, 0, 0, 0, 1, 1, 1, 1, 1 };
  intArray_iml = var1;
  var2 = new MyVector(string.Empty);
  eff = var2;
  return;
}

// RVA: 0x3D12D0 Offset: 0x3CFED0 VA: 0x103D12D0
public void SetTypePair(sbyte a, sbyte b) {
  amount = a;
  max_amount = b;
  return;
}

// RVA: 0x3D1BC0 Offset: 0x3D07C0 VA: 0x103D1BC0
public void popUpDetailInit(ChatPopup a, string b) {
    string[] var1;
  // IL2CPP (VA 0x103D1BC0, batch 11 F17): binary THROWS NRE on null a / null font /
  // null stringArray_fzi (all jz 0x103D1CD0 -> call 0x100BDBD0); src silently returned/skipped.
  a.sayWidth = RadarScr.wText;
  a.cx = RadarScr.xText;
  mFont font = mFont.tahoma_7;
  var1 = font.WrapText(b, a.sayWidth + -8);
  a.stringArray_fzi = var1;
  a.delay = 10000000;
  a.c = null;
  a.ch = a.stringArray_fzi.Length * 0xc;
  a.cy = RadarScr.yText;
  a.iconID = 10;
  int lim = a.ch - RadarScr.hText;
  a.lim = lim;
  if (lim < 0) {
    a.lim = 0;
  }
  return;
}

// RVA: 0x3D1310 Offset: 0x3CFF10 VA: 0x103D1310
public void SetTypeB(sbyte a) {
  isUse = a;
  addItemDetail();
  return;
}

// RVA: 0x3D1CE0 Offset: 0x3D08E0 VA: 0x103D1CE0
public void SetEff() {
    int num1;
    GridCell num2;
    int num4;
    int num5;
    int var3;
  if (amount == max_amount) {
    if (eff == null) {
    LAB_103d1e03:
    ;
    }
    num1 = eff.Size();
    if (num1 == 0) {
      num1 = Res.random_Am(1, 5);
      num5 = 0;
      if (0 < num1) {
        do {
          num2 = null; // ALLOC
          num2 = new GridCell();
          var3 = Res.random_Am(5, 0x19);
          // IL2CPP (VA 0x103D1CE0, batch 11 F18): two spurious `return;` in the loop body
          // (decompiler artifacts) deleted — binary sets x/y, tileId, frameId, layer and Adds.
          num2.x = var3;
          var3 = Res.random_Am(5, 0x19);
          num2.y = var3;
          num4 = Res.random_Am(0, 8);
          num2.frameId = 0;
          num2.layer = unchecked((int)0xffffffff);
          num2.tileId = num4 * num5;
          eff.Add(num2);
          num5 = num5 + 1;
        } while (num5 < num1);
      }
    }
  }
  return;
}

// RVA: 0x3D1330 Offset: 0x3CFF30 VA: 0x103D1330
public static Char CreateChar(int a, int b, int c, int d) {
    Char ch = new Char();
    ch.legPartId = b;
    ch.bodyPartId = c;
    ch.modPartId = d;
    ch.headPartId = a;
    return ch;
}
}


