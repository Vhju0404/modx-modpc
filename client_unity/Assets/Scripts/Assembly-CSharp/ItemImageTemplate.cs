// ItemImageTemplate — MOD X - H TEAM (ModX_Game).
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


public class ItemImageTemplate
{
// Fields
public int id; // 0x8
public string text_gcz; // 0xC
public short[] shortArray_gda; // 0x10
public int priceXu; // 0x14
public int priceLuong; // 0x18
public static MyVector ll_gdd = new MyVector(); // 0x0
public static MyHashTable lg_gde = new MyHashTable(); // 0x4
public static List<ItemImageTemplate> allTemplates = new List<ItemImageTemplate>(); // 0x8

// Methods

// RVA: 0x34ECB0 Offset: 0x34D8B0 VA: 0x1034ECB0
static ItemImageTemplate() { }

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public ItemImageTemplate() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}

// RVA: 0x34EE20 Offset: 0x34DA20 VA: 0x1034EE20
public static ItemImageTemplate GetById(short a) {
    for (int i = 0; i < ItemImageTemplate.ll_gdd.Size(); i++)
    {
        ItemImageTemplate item = (ItemImageTemplate)ItemImageTemplate.ll_gdd.Get(i);
        if (item.id == a)
        {
            return item;
        }
    }
    return null;
}

// RVA: 0x34EF10 Offset: 0x34DB10 VA: 0x1034EF10
public static bool Exists(int a) {
    for (int i = 0; i < ItemImageTemplate.ll_gdd.Size(); i++)
    {
        ItemImageTemplate item = (ItemImageTemplate)ItemImageTemplate.ll_gdd.Get(i);
        if (item.id == a)
        {
            return true;
        }
    }
    return false;
}

// RVA: 0x34EDA0 Offset: 0x34D9A0 VA: 0x1034EDA0
public static void Add(ItemImageTemplate a) {
    // IL2CPP (VA 0x1034EDA0, batch 11 F16): binary THROWS on null a / null service / null ll_gdd
    // (all three checks jump to the shared throw block at 0x1034EE17); src's guards were invented.
    Service svc = Service.GetInstance();
    svc.requestItemImage((sbyte)(a.id));
    ItemImageTemplate.ll_gdd.Add(a);
}

// RVA: 0x34F000 Offset: 0x34DC00 VA: 0x1034F000
public static string ToJson() {
    StringBuilder sb = new StringBuilder();
    sb.Append('[');
    for (int i = 0; i < ItemImageTemplate.allTemplates.Count; i++)
    {
        ItemImageTemplate item = ItemImageTemplate.allTemplates[i];
        if (0 < i)
        {
            sb.Append(',');
        }
        sb.Append("{\"ID\":");
        sb.Append(item.id);
        sb.Append(",\"idImage\":[");
        if (item.shortArray_gda != null)
        {
            for (int j = 0; j < item.shortArray_gda.Length; j++)
            {
                if (0 < j)
                {
                    sb.Append(',');
                }
                sb.Append(item.shortArray_gda[j]);
            }
        }
        sb.Append("]}");
    }
    sb.Append(']');
    return sb.ToString();
}
}


