// Item — MOD X - H TEAM (ModX_Game).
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


public class Item
{
// Fields
public const int OPT_STAR = 34;
public const int OPT_MOON = 35;
public const int OPT_SUN = 36;
public const int OPT_COLORNAME = 41;
public const int OPT_LVITEM = 72;
public const int OPT_STARSLOT = 102;
public const int OPT_MAXSTARSLOT = 107;
public const int TYPE_BODY_MIN = 0;
public const int TYPE_BODY_MAX = 6;
public const int TYPE_AO = 0;
public const int TYPE_QUAN = 1;
public const int TYPE_GANGTAY = 2;
public const int TYPE_GIAY = 3;
public const int TYPE_RADA = 4;
public const int TYPE_HAIR = 5;
public const int TYPE_DAUTHAN = 6;
public const int TYPE_NGOCRONG = 12;
public const int TYPE_SACH = 7;
public const int TYPE_NHIEMVU = 8;
public const int TYPE_GOLD = 9;
public const int TYPE_DIAMOND = 10;
public const int TYPE_BALO = 11;
public const int TYPE_MOUNT = 23;
public const int TYPE_MOUNT_VIP = 24;
public const int TYPE_DIAMOND_LOCK = 34;
public const int TYPE_TRAINSUIT = 32;
public const int TYPE_HAT = 35;
public const sbyte UI_WEAPON = 2;
public const sbyte UI_BAG = 3;
public const sbyte UI_BOX = 4;
public const sbyte UI_BODY = 5;
public const sbyte UI_STACK = 6;
public const sbyte UI_STACK_LOCK = 7;
public const sbyte UI_GROCERY = 8;
public const sbyte UI_GROCERY_LOCK = 9;
public const sbyte UI_UPGRADE = 10;
public const sbyte UI_UPPEARL = 11;
public const sbyte UI_UPPEARL_LOCK = 12;
public const sbyte UI_SPLIT = 13;
public const sbyte UI_STORE = 14;
public const sbyte UI_BOOK = 15;
public const sbyte UI_LIEN = 16;
public const sbyte UI_NHAN = 17;
public const sbyte UI_NGOCBOI = 18;
public const sbyte UI_PHU = 19;
public const sbyte UI_NONNAM = 20;
public const sbyte UI_NONNU = 21;
public const sbyte UI_AONAM = 22;
public const sbyte UI_AONU = 23;
public const sbyte UI_GANGTAYNAM = 24;
public const sbyte UI_GANGTAYNU = 25;
public const sbyte UI_QUANNAM = 26;
public const sbyte UI_QUANNU = 27;
public const sbyte UI_GIAYNAM = 28;
public const sbyte UI_GIAYNU = 29;
public const sbyte UI_TRADE = 30;
public const sbyte UI_UPGRADE_GOLD = 31;
public const sbyte UI_FASHION = 32;
public const sbyte UI_CONVERT = 33;
public ItemOption[] itemOption; // 0x8
public ItemTemplate template; // 0xC
public MyVector list_iph; // 0x10
public int itemId; // 0x14
public int playerId; // 0x18
public bool isSelect; // 0x1C
public int indexUI; // 0x20
public int quantity; // 0x24
public int quantilyToBuy; // 0x28
public long powerRequire; // 0x30
public bool isLock; // 0x38
public int sys; // 0x3C
public int upgrade; // 0x40
public int buyCoin; // 0x44
public int buyCoinLock; // 0x48
public int buyGold; // 0x4C
public int buyGoldLock; // 0x50
public int saleCoinLock; // 0x54
public int buySpec; // 0x58
public int buyRuby; // 0x5C
public short iconSpec; // 0x60
public sbyte buyType; // 0x62
public int typeUI; // 0x64
public bool isExpires; // 0x68
public bool isBuySpec; // 0x69
public EffectCharPaint eff; // 0x6C
public int indexEff; // 0x70
public Image img; // 0x74
public string info; // 0x78
public string content; // 0x7C
public string reason; // 0x80
public int compare; // 0x84
public sbyte isMe; // 0x88
public bool newItem; // 0x89
public int headTemp; // 0x8C
public int bodyTemp; // 0x90
public int legTemp; // 0x94
public int bagTemp; // 0x98
public int wpTemp; // 0x9C
public string nameNguoiKyGui; // 0xA0
private int[] intArray_iqt; // 0xA4
private int[][] intGrid_iqu; // 0xA8
private int[] intArray_iqv; // 0xAC
public int maxStarSlot; // 0xB0
public string optionDesc; // 0xB4
public string cachedUpgradeString; // 0xB8

// Methods

// RVA: 0x3CA1A0 Offset: 0x3C8DA0 VA: 0x103CA1A0
public void getCompare() {
    // IL2CPP (VA 0x103CA1A0, batch 11 F13): binary THROWS NRE when GameCanvas.panel is null
    // (test eax,eax; jz 0x103CA1FF -> call 0x100BDBD0); src's `if (num1 != null)` guard was invented.
    Panel panel = GameCanvas.panel;
    compare = panel.CountItem(this);
}

// RVA: 0x3CA210 Offset: 0x3C8E10 VA: 0x103CA210
public bool isHaveOption(int a) {
    if (itemOption == null)
    {
        return false;
    }
    for (int i = 0; i < itemOption.Length; i++)
    {
        if (itemOption[i] != null && itemOption[i].optionTemplate != null && itemOption[i].optionTemplate.id == a)
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x3CA270 Offset: 0x3C8E70 VA: 0x103CA270
public Item clone() {
    Item item = new Item();
    item.template = template;
    if (list_iph != null)
    {
        item.list_iph = new MyVector();
        for (int i = 0; i < list_iph.Size(); i++)
        {
            ItemOption opt = new ItemOption();
            opt.optionTemplate = ((ItemOption)list_iph.Get(i)).optionTemplate;
            opt.param = ((ItemOption)list_iph.Get(i)).param;
            item.list_iph.Add(opt);
        }
    }
    item.itemId = itemId;
    item.playerId = playerId;
    item.indexUI = indexUI;
    item.quantity = quantity;
    item.isLock = isLock;
    item.sys = sys;
    item.upgrade = upgrade;
    item.buyCoin = buyCoin;
    item.buyCoinLock = buyCoinLock;
    item.buyGold = buyGold;
    item.buyGoldLock = buyGoldLock;
    item.saleCoinLock = saleCoinLock;
    item.typeUI = typeUI;
    item.isExpires = isExpires;
    return item;
}

// RVA: 0x3CA4C0 Offset: 0x3C90C0 VA: 0x103CA4C0
public bool isTypeBody() {
    if (template == null) {
        return false;
    }
    if (template.type >= 0 && template.type < 6) {
        return true;
    }
    if (template.type == 32 || template.type == 35 || template.type == 11) {
        return true;
    }
    return template.type == 23;
}

// RVA: 0x3CA500 Offset: 0x3C9100 VA: 0x103CA500
public void SetInfo(int a, int b, int c, int d) {
  headTemp = a;
  bodyTemp = b;
  legTemp = c;
  bagTemp = d;
  return;
}

// RVA: 0x3CA530 Offset: 0x3C9130 VA: 0x103CA530
public void BuildOptionDesc() {
    maxStarSlot = 0;
    optionDesc = string.Empty;
    if (itemOption == null)
    {
        return;
    }
    Dictionary<int, int> dict = new Dictionary<int, int>();
    for (int i = 0; i < itemOption.Length; i++)
    {
        if (itemOption[i] == null || itemOption[i].optionTemplate == null) continue;
        int id = itemOption[i].optionTemplate.id;
        if (id == 0x32 || id == 0x4d || id == 0x67 || id == 0x50 || id == 0x51 || id == 0x65 || id == 100 || id == 99 || id == 0x62 || id == 0x61 || id == 0x60 || id == 0x5f || id == 0x5e || id == 0x6c)
        {
            if (!dict.ContainsKey(id))
            {
                dict.Add(id, itemOption[i].param);
            }
            else
            {
                dict[id] = dict[id] + itemOption[i].param;
            }
        }
        else if (id == 0x6b)
        {
            maxStarSlot = itemOption[i].param;
        }
    }
    List<string> list = new List<string>();
    for (int i = 0; i < dict.Count; i++)
    {
        int key = System.Linq.Enumerable.ElementAt(dict, i).Key;
        int value = System.Linq.Enumerable.ElementAt(dict, i).Value;
        switch (key)
        {
            case 0x32:
                list.Add(value.ToString() + "% AD");
                break;
            case 0x4d:
                list.Add(value.ToString() + "% HP");
                break;
            case 0x67:
                list.Add(value.ToString() + "% KI");
                break;
            case 0x50:
                list.Add(value.ToString() + "% HP/30s");
                break;
            case 0x51:
                list.Add(value.ToString() + "% KI/30s");
                break;
            case 0x65:
                list.Add(value.ToString() + "% EXP");
                break;
            case 100:
                list.Add(value.ToString() + "% COIN");
                break;
            case 99:
                list.Add(value.ToString() + "% BAD");
                break;
            case 0x62:
                list.Add(value.ToString() + "% BAF");
                break;
            case 0x61:
                list.Add(value.ToString() + "% SB");
                break;
            case 0x60:
                list.Add(value.ToString() + "% MS");
                break;
            case 0x5f:
                list.Add(value.ToString() + "% BS");
                break;
            case 0x5e:
                list.Add(value.ToString() + "% AR");
                break;
            case 0x6c:
                list.Add(value.ToString() + "% DODGE");
                break;
        }
    }
    if (list.Count > 0)
    {
        optionDesc = string.Join(", ", list);
    }
}

// RVA: 0x3CAD70 Offset: 0x3C9970 VA: 0x103CAD70
public int CountOptions() {
  if (maxStarSlot == -1) {
    BuildOptionDesc();
  }
  return maxStarSlot;
}

// RVA: 0x3CADA0 Offset: 0x3C99A0 VA: 0x103CADA0
public string getLockstring() {
  if (maxStarSlot == -1) {
    BuildOptionDesc();
  }
  return optionDesc;
}

// RVA: 0x3CADD0 Offset: 0x3C99D0 VA: 0x103CADD0
public string getUpgradestring() {
    if (string.IsNullOrEmpty(cachedUpgradeString))
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(template != null ? template.id.ToString() : "0");
        sb.Append("-");
        sb.Append(quantity);
        if (itemOption != null)
        {
            for (int i = 0; i < itemOption.Length; i++)
            {
                if (itemOption[i] == null || itemOption[i].optionTemplate == null) continue;
                sb.Append("-");
                sb.Append(itemOption[i].optionTemplate.id);
                sb.Append("-");
                sb.Append(itemOption[i].param);
            }
        }
        cachedUpgradeString = sb.ToString();
    }
    return cachedUpgradeString;
}

// RVA: 0x3CAF90 Offset: 0x3C9B90 VA: 0x103CAF90
public string GetFullName() {
    StringBuilder sb = new StringBuilder();
    sb.Append(template != null ? template.id.ToString() : "0");
    sb.Append("-");
    sb.Append(quantity);
    if (itemOption != null)
    {
        for (int i = 0; i < itemOption.Length; i++)
        {
            if (itemOption[i] == null || itemOption[i].optionTemplate == null) continue;
            if (itemOption[i].optionTemplate.id != 0x6b)
            {
                sb.Append("-");
                sb.Append(itemOption[i].optionTemplate.id);
                sb.Append("-");
                sb.Append(itemOption[i].param);
            }
        }
    }
    return sb.ToString();
}

// RVA: 0x3CB130 Offset: 0x3C9D30 VA: 0x103CB130
public string GetInfoLine() {
    List<string> list = new List<string>();
    if (itemOption != null)
    {
        for (int i = 0; i < itemOption.Length; i++)
        {
            if (itemOption[i] == null || itemOption[i].optionTemplate == null) continue;
            list.Add(itemOption[i].optionTemplate.id.ToString() + "-" + itemOption[i].param.ToString());
        }
    }
    return string.Join(",", list);
}

// RVA: 0x3CB280 Offset: 0x3C9E80 VA: 0x103CB280
public void ParseFromString(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    string[] parts = a.Split(',', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 0)
    {
        GameScr gs = GameScr.getNpcTask();
        ItemOptionTemplate[] templates = gs != null ? gs.iOptionTemplates : null;
        List<ItemOption> valid = new List<ItemOption>(parts.Length);
        for (int i = 0; i < parts.Length; i++)
        {
            string[] kv = parts[i].Split("-", StringSplitOptions.None);
            int key;
            int val;
            if (kv.Length < 2 || !int.TryParse(kv[0], out key) || !int.TryParse(kv[1], out val))
            {
                continue;
            }
            if (key == 0x16)
            {
                val *= 1000;
                key = 6;
            }
            else if (key == 0x17)
            {
                val *= 1000;
                key = 7;
            }
            if (templates == null || key < 0 || key >= templates.Length)
            {
                continue;
            }
            ItemOption opt = new ItemOption();
            opt.param = val;
            opt.optionTemplate = templates[key];
            valid.Add(opt);
        }
        itemOption = valid.ToArray();
        maxStarSlot = unchecked((int)0xffffffff);
        optionDesc = string.Empty;
        cachedUpgradeString = string.Empty;
    }
}

// RVA: 0x3CB520 Offset: 0x3CA120 VA: 0x103CB520
public void Reset() {
    string var1;
  maxStarSlot = unchecked((int)0xffffffff);
  var1 = string.Empty;
  optionDesc = (string)(var1);
  var1 = string.Empty;
  cachedUpgradeString = (string)(var1);
  return;
}

// RVA: 0x3CB590 Offset: 0x3CA190 VA: 0x103CB590
public bool isTypeUIMe() {
    if (itemOption != null)
    {
        for (int i = 0; i < itemOption.Length; i++)
        {
            if (itemOption[i] != null && itemOption[i].optionTemplate != null && itemOption[i].optionTemplate.id == 0x21)
            {
                return true;
            }
        }
    }
    return false;
}

// RVA: 0x3CB5E0 Offset: 0x3CA1E0 VA: 0x103CB5E0
public int getUpMax() {
    if (itemOption != null)
    {
        for (int i = 0; i < itemOption.Length; i++)
        {
            if (itemOption[i] != null && itemOption[i].optionTemplate != null && itemOption[i].optionTemplate.id == 0x5d)
            {
                return itemOption[i].param;
            }
        }
    }
    return -1;
}

// RVA: 0x3CB640 Offset: 0x3CA240 VA: 0x103CB640
public int GetPowerRequire() {
    if (itemOption != null)
    {
        for (int i = 0; i < itemOption.Length; i++)
        {
            if (itemOption[i] != null && itemOption[i].optionTemplate != null && itemOption[i].optionTemplate.id == 0x6b)
            {
                return itemOption[i].param;
            }
        }
    }
    return 0;
}

// RVA: 0x3C9EE0 Offset: 0x3C8AE0 VA: 0x103C9EE0
public Item() {
    iconSpec = -1;
    buyType = -1;
    reason = string.Empty;
    headTemp = -1;
    bodyTemp = -1;
    legTemp = -1;
    bagTemp = -1;
    wpTemp = -1;
    nameNguoiKyGui = string.Empty;
    intArray_iqt = new int[] { 0, 0, 0, 0, 600841, 600841, 667658, 667658, 3346944, 3346688, 4199680, 5052928, 3276851, 3932211, 4587571, 5046280, 6684682, 3359744 };
    intGrid_iqu = new int[][]
    {
        new int[] { 18687, 16869, 15052, 13235, 11161, 9344 },
        new int[] { 45824, 39168, 32768, 26112, 19712, 13056 },
        new int[] { 16744192, 15037184, 13395456, 11753728, 10046464, 8404992 },
        new int[] { 13500671, 12058853, 10682572, 9371827, 7995545, 6684800 },
        new int[] { 16711705, 15007767, 13369364, 11730962, 10027023, 8388621 }
    };
    intArray_iqv = new int[] { 2, 1, 1, 1, 1, 1 };
    maxStarSlot = -1;
}
}


