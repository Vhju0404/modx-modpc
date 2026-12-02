// BossNotificationModule — MOD X - H TEAM (ModX_Game).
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


public class BossNotificationModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static BossNotificationModule instance = new BossNotificationModule(); // 0x0
public static string moduleName = "auto_chat_vip"; // 0x4
public static Image upIcon = GameCanvas.LoadImage("/mainImage/myTexture2dup.png"); // 0x8
public List<BossSpawnEntry> items; // 0x8
private Dictionary<string, List<BossSpawnInfo>> bossByMap; // 0xC
public Dictionary<string, List<BossSpawnInfo>> bossHistory; // 0x10
public bool loaded; // 0x14

// Methods

// RVA: 0x3E18A0 Offset: 0x3E04A0 VA: 0x103E18A0
public void Init() {
    int num1;
  num1 = StorageUtil.ReadInt(BossNotificationModule.moduleName);
  loaded = num1 != 0;
  return;
}

// RVA: 0x3E1E50 Offset: 0x3E0A50 VA: 0x103E1E50
public void FetchNotifications(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    if (a.Contains("tiêu diệt"))
    {
        ParseKillFeed(a);
        return;
    }
    if (a.StartsWith("BOSS"))
    {
        ParseNotification(a);
    }
}

// RVA: 0x3E21A0 Offset: 0x3E0DA0 VA: 0x103E21A0
private void ParseKillFeed(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    string text = a.Replace(": Đã tiêu diệt được ", "|");
    text = text.Replace(" mọi người đều ngưỡng mộ.", "");
    string[] parts = text.Split('|');
    if (parts.Length < 2)
    {
        return;
    }
    string bossKey = parts[1].Trim();
    string killer = parts[0].Trim();
    if (bossKey.Length == 0)
    {
        return;
    }
    if (!bossByMap.ContainsKey(bossKey))
    {
        bossByMap.Add(bossKey, new List<BossSpawnInfo>());
    }
    List<BossSpawnInfo> list = bossByMap[bossKey];
    if (list.Count == 0)
    {
        BossSpawnInfo info = new BossSpawnInfo(bossKey, "", killer, null, DateTime.Now);
        list.Add(info);
        AddBossInfo(info);
        return;
    }
    list[0].Update(bossKey, killer);
}

// RVA: 0x3E25A0 Offset: 0x3E11A0 VA: 0x103E25A0
public void AddBossInfo(BossSpawnInfo a) {
    if (a == null)
    {
        return;
    }
    string zoneText = a.GetZoneText() ?? "";
    string name = zoneText.ToLower();
    string category = zoneText;
    if (name.StartsWith("super broly"))
    {
        category = "Super Broly";
    }
    else if (name.Contains("black goku"))
    {
        category = "Black Goku";
    }
    else if (name.Equals("pic") || name.Equals("poc") || name.Equals("king kong"))
    {
        category = "Pic - Poc - King Kong";
    }
    else if (name.Equals("android 13") || name.Equals("android 14") || name.Equals("android 15"))
    {
        category = "Android 13-14-15";
    }
    else if (name.Equals("dr.kôrê") || name.Equals("android 19"))
    {
        category = "Android 19-20";
    }
    else if (name.Equals("cooler") || name.Equals("cooler 2"))
    {
        category = "Cooler";
    }
    else if (name.Equals("fide đại ca 1") || name.Equals("fide đại ca 2") || name.Equals("fide đại ca 3"))
    {
        category = "Fide Đại Ca";
    }
    else if (name.Equals("siêu bọ hung") || name.Equals("xên hoàn thiện") || name.Equals("xên bọ hung") || name.StartsWith("xên con"))
    {
        category = "Xên Bọ Hung";
    }
    else if (name.Equals("bujin") || name.Equals("bido") || name.Equals("zangya") || name.Equals("kugo") || name.Equals("bojack") || name.Equals("siêu bojack"))
    {
        category = "Tiểu Đội Bojack";
    }
    else if (name.Equals("số 1") || name.Equals("số 2") || name.Equals("số 3") || name.Equals("số 4") || name.Contains("tiểu đội trưởng"))
    {
        category = "Tiểu Đội Sát Thủ";
    }
    if (!bossHistory.ContainsKey(category))
    {
        bossHistory.Add(category, new List<BossSpawnInfo>());
    }
    bossHistory[category].Add(a);
    if (DialogWindow.instance != null && DialogWindow.instance.isShown)
    {
        if (DialogWindow.instance.title != null && DialogWindow.instance.title.Equals(category))
        {
            SetBossList(category, System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderByDescending(bossHistory[category], info => info.timestamp)));
        }
    }
}

// RVA: 0x3E0E30 Offset: 0x3DFA30 VA: 0x103E0E30
public BossNotificationModule() {
    items = new List<BossSpawnEntry>();
    bossByMap = new Dictionary<string, List<BossSpawnInfo>>();
    bossHistory = new Dictionary<string, List<BossSpawnInfo>>();
}

// RVA: 0x3E1550 Offset: 0x3E0150 VA: 0x103E1550 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector vector = new MyVector();
    string text = "Thông Báo\nBoss\n";
    if (loaded == false)
    {
        text = text + "[Status: OFF]";
    }
    else
    {
        text = text + "[Status: ON]";
    }
    vector.Add(new Command(text, this, 1, null));
    vector.Add(new Command("Lịch Sử\nBoss\n(Xem Trên Web)", this, 5, null));
    if (bossHistory.Count < 1)
    {
        GameCanvas.menu.OpenMenu(vector, 0);
        return;
    }
    foreach (KeyValuePair<string, List<BossSpawnInfo>> pair in bossHistory)
    {
        vector.Add(new Command(pair.Key, this, 3, pair));
    }
    GameCanvas.menu.OpenMenu(vector, 0);
}

// RVA: 0x3E1BC0 Offset: 0x3E07C0 VA: 0x103E1BC0
public void SearchBoss(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    if (a.Contains("tiêu diệt"))
    {
        ParseKillFeed(a);
    }
    else if (a.StartsWith("BOSS"))
    {
        ParseNotification(a);
    }
    if (a.StartsWith("BOSS") && (a.Contains(" vừa xuất hiện tại ") || a.Contains(" appear at ")))
    {
        items.Add(new BossSpawnEntry(a));
        if (items.Count > 5)
        {
            items.RemoveAt(0);
        }
        int y = 0x20;
        for (int i = 0; i < items.Count; i++)
        {
            items[i].x = GameCanvas.w - 0xc;
            y = y + 10;
            items[i].y = y;
        }
    }
}

// RVA: 0x3E1F00 Offset: 0x3E0B00 VA: 0x103E1F00
private void ParseNotification(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return;
    }
    string text = a.Replace("BOSS ", "");
    text = text.Replace(" vừa xuất hiện tại ", "|");
    text = text.Replace(" appear at ", "|");
    string[] parts = text.Split('|');
    if (parts.Length < 2)
    {
        return;
    }
    BossSpawnInfo info = new BossSpawnInfo(parts[0].Trim(), parts[1].Trim(), "", DateTime.Now, null);
    string key = info.GetZoneText() ?? "";
    if (!bossByMap.ContainsKey(key))
    {
        bossByMap.Add(key, new List<BossSpawnInfo>());
    }
    bossByMap[key].Insert(0, info);
    AddBossInfo(info);
}

// RVA: 0x3E2EF0 Offset: 0x3E1AF0 VA: 0x103E2EF0
public void SetBossList(string a, List<BossSpawnInfo> b) {
    if (b == null || b.Count == 0)
    {
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage("Hiện Tại Chưa Có Thông Tin", 0);
        }
        return;
    }
    List<UIWidget> list = new List<UIWidget>();
    for (int i = 0; i < b.Count; i++)
    {
        if (b[i] != null)
        {
            list.Add(new BossRecordItem(b[i]));
        }
    }
    DialogWindow.instance.Show(a, 0xb4, 0xeb, list);
}

// RVA: 0x3E1A60 Offset: 0x3E0660 VA: 0x103E1A60
public void Refresh() {
    if (loaded && items != null)
    {
        if (!HasInfo())
        {
            for (int i = 0; i < items.Count; i++)
            {
                BossSpawnEntry entry = items[i];
                if (entry != null)
                {
                    entry.Update();
                }
            }
        }
    }
}

// RVA: 0x3E1DE0 Offset: 0x3E09E0 VA: 0x103E1DE0
public bool HasInfo() {
    if (TileMap.mapID < 0x55)
    {
        return false;
    }
    return TileMap.mapID < 0x5c;
}

// RVA: 0x3E1900 Offset: 0x3E0500 VA: 0x103E1900
public void Paint(mGraphics a) {
    if (loaded && items != null)
    {
        if (!HasInfo())
        {
            for (int i = 0; i < items.Count; i++)
            {
                BossSpawnEntry entry = items[i];
                if (entry != null)
                {
                    entry.Draw(a);
                }
            }
        }
    }
}

// RVA: 0x3E0F00 Offset: 0x3DFB00 VA: 0x103E0F00 Slot: 5
public void perform(int a, object b) {
    switch (a)
    {
    case 1:
        {
            loaded = !loaded;
            string text = "Thông Báo Boss\n";
            if (loaded == false)
            {
                text = text + "[Status: OFF]";
            }
            else
            {
                text = text + "[Status: ON]";
            }
            GameScr.ds_hvx.HandleSystemMessage(text, 0);
            StorageUtil.SaveValue(BossNotificationModule.moduleName, loaded ? 1 : 0);
            return;
        }
    case 2:
        {
            if (bossByMap.Count == 0)
            {
                GameScr.ds_hvx.HandleSystemMessage("Hiện Tại Chưa Có Thông Tin", 0);
                return;
            }
            MyVector vector = new MyVector();
            foreach (KeyValuePair<string, List<BossSpawnInfo>> pair in bossHistory)
            {
                vector.Add(new Command(pair.Key, this, 3, pair));
            }
            GameCanvas.menu.OpenMenu(vector, 0);
            return;
        }
    case 3:
        {
            if (!(b is KeyValuePair<string, List<BossSpawnInfo>>))
            {
                return;
            }
            KeyValuePair<string, List<BossSpawnInfo>> pair = (KeyValuePair<string, List<BossSpawnInfo>>)b;
            if (pair.Value == null)
            {
                return;
            }
            List<BossSpawnInfo> snapshot = new List<BossSpawnInfo>(pair.Value);
            SetBossList(pair.Key, System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderByDescending(snapshot, info => info != null ? info.timestamp : 0L)));
            return;
        }
    case 4:
        {
            if (DialogWindow.instance != null)
            {
                DialogWindow.instance.Close();
            }
            if (b is int && (int)b >= 0 && AutoMapEngine.instance != null)
            {
                ((AutoMapEngine)(object)AutoMapEngine.instance).goToMap((int)b);
            }
            break;
        }
    case 5:
        {
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage("MOD X - H TEAM", 0);
            }
            break;
        }
    }
}

// RVA: 0x3E0C90 Offset: 0x3DF890 VA: 0x103E0C90
static BossNotificationModule() { }
}


