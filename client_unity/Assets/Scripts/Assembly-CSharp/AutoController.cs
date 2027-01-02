// AutoController — MOD X - H TEAM (Assembly-CSharp).
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;


public partial class AutoController : ICommandHandler, ITextListener // TypeDefIndex
{
// Fields
public static AutoController instance = new AutoController(); // 0x0
public static string timerAutoRevive; // 0x4
public static string timerAutoLastHit; // 0x8
public static string timerCompanion; // 0xC
public static string timerAutoEnterNrd; // 0x10
public static string timerReserved; // 0x14
public static string timerStunTargets; // 0x18
public static string timerAutoUseItem; // 0x1C
public static string timerScanBooks; // 0x20
public static string timerZoneChange; // 0x24
public static string version; // 0x28
public static string versionSuffix; // 0x2C
public static string footerText; // 0x30
public string toolName; // 0x8
public static string websiteUrl; // 0x34
public string deviceId; // 0xC
public bool isKeyVerified; // 0x10
public bool throttleUpdates; // 0x11
public string licenseKey; // 0x14
public int loginAttempts; // 0x18
public int nrdId; // 0x1C
public string lockFilePath; // 0x20
public string serverKey; // 0x24
public string username; // 0x28
public string password; // 0x2C
public ProxyInfo jw_joj; // 0x30
public string licenseName; // 0x34
public int selectedServer; // 0x38
public HashSet<int> allowedServerIds; // 0x3C
public ChatTextField bh_jon; // 0x40
public Dictionary<int, Char> charsById; // 0x44
public Dictionary<int, BombingCharEntry> bombEntriesById; // 0x48
public List<CharStatusPanel> jlItems; // 0x4C
public List<AutoToggleButton> autoButtons; // 0x50
public HashSet<string> stringSet_jos; // 0x54
public bool jlListEnabled; // 0x58
public int overlayX; // 0x5C
public int overlayY; // 0x60
public bool isPcPlatform; // 0x64
public Coroutine coroutine_jox; // 0x68
public Coroutine coroutine_joy; // 0x6C
public Coroutine coroutine_joz; // 0x70
public Coroutine coroutine_jpa; // 0x74
public Coroutine coroutine_jpb; // 0x78
public Coroutine coroutine_jpc; // 0x7C
public Coroutine coroutine_jpd; // 0x80
public Coroutine coroutine_jpe; // 0x84
public Thread workerThread; // 0x88
public bool autoRevive; // 0x8C
public Image dl_jph; // 0x90
public Image customLogoImage; // 0x94
public int guardDelay; // 0x98
public string targetName; // 0x9C
public int moveSpeed; // 0xA0
public bool guardRunning; // 0xA4
public bool isCommandBusy; // 0xA5
public bool capsuleBusy; // 0xA6
public bool capsuleUsed; // 0xA7
public bool checkReplied; // 0xA8
public bool autoLastHit; // 0xA9
public long hpLimit; // 0xB0
public Coroutine coroutine_jpu; // 0xB8
private bool companionEnabled; // 0xBC
private int lockedCharId; // 0xC0
private string[] lockCharInputPrompts; // 0xC4
private int nrdX; // 0xC8
private int nrdY; // 0xCC
private int nrdMapId; // 0xD0
public bool stunTargetsActive; // 0xD4
public HashSet<int> skippedMobTemplateIds; // 0xD8
private bool nrdEnterPending; // 0xDC
private bool autoEnterNrd; // 0xDD
public string[][] stringGrid_jqf; // 0xE0
public bool autoLoginActive; // 0xE4
public long accumulatedOnlineTime; // 0xE8
public long sessionStartTime; // 0xF0
public long expireTime; // 0xF8
public int connectFailCount; // 0x100
public bool isUsingProxy; // 0x104
public string[] stringArray_jqm; // 0x108
public bool autoUpgradeRunning; // 0x10C
public static long[] longArray_jqo; // 0x38
public static long[] longArray_jqp; // 0x3C
public HashSet<string> stringSet_jqq; // 0x110
public long lastUpgradeTime; // 0x118
private long lastTelemetryMs;
private string lastBossReportKey;
private long lastBossReportMs;
private bool followActive;
private string followTargetQuery;
private long lastFollowTickMs;
private bool meetupActive;
private int meetupMapId;
private int meetupZoneId;
private bool meetupFollowAfter;
private bool meetupFocusBoss;
private string meetupTargetQuery;
private long meetupDeadlineMs;
private long lastMeetupActionMs;

// Methods

// RVA: 0x194F60 Offset: 0x193B60 VA: 0x10194F60
public bool IsTargetValid(int a) {
    Char me = Char.GetChar();
    if (me == null || me.arrItemBag == null)
    {
        return false;
    }
    for (int i = 0; i < me.arrItemBag.Length; i++)
    {
        Item item = me.arrItemBag[i];
        if (item != null && item.template != null && item.template.id == a)
        {
            return true;
        }
    }
    return false;
}
// RVA: 0x199970 Offset: 0x198570 VA: 0x10199970
public string ConvertToHex(string a) {
    StringBuilder builder = new StringBuilder();
    byte[] bytes = Encoding.UTF8.GetBytes(a);
    for (int i = 0; i < bytes.Length; i++)
    {
        builder.Append(bytes[i].ToString("X2"));
    }
    return builder.ToString();
}

// RVA: 0x193B50 Offset: 0x192750 VA: 0x10193B50
public void TrackChar(Char a) {
    Char c;
    int var1;
    int var2;
  Char.GetChar().eProtect = null;
  Char.GetChar().currentMovePoint.removeAllElements();
  var1 = a.cx;
  var2 = a.cy;
  if (GameScr.autoCombatOn == false) {
    int num3 = a.findGroundY(var1);
    Char.GetChar().cx = var1;
    Char.GetChar().cy = num3;
    Service.GetInstance().petInfo();
    Char.GetChar().cx = var1;
    Char.GetChar().cy = num3 + 1;
    Service.GetInstance().petInfo();
    c = Char.GetChar();
  }
  else {
    c = Char.GetChar();
  }
  c.cx = var1;
  Char.GetChar().cy = var2;
  Service.GetInstance().petInfo();
  return;
}

// RVA: 0x195EE0 Offset: 0x194AE0 VA: 0x10195EE0
public bool LoadAutoItemList(string a) {
    if (string.IsNullOrEmpty(a))
    {
        return false;
    }
    if (a.Contains(" "))
    {
        return false;
    }
    if (a.StartsWith("autospl_"))
    {
        string[] parts = a.Split('_');
        int value1, value2;
        if (parts.Length != 3
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out value1)
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out value2))
        {
            return false;
        }
        if (stringSet_jqq.Count != 0)
        {
            autoUpgradeRunning = true;
            if (coroutine_jpe != null) return true;
            HkUpgradeItemCoroutine routine = new HkUpgradeItemCoroutine(0);
            routine.maxPowerRequire = value1;
            routine.owner = this;
            routine.menuIndex = value2;
            coroutine_jpe = Main.main.StartCoroutine(routine);
            return true;
        }
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage("Danh Sách Item Auto Trống!", 0);
        return true;
    }
    if (a.Equals("clanimage"))
    {
        Action action = HkActionCache.action131_0;
        if (action == null)
        {
            action = new Action(HkActionCache.instance.InvokeSecond);
            HkActionCache.action131_0 = action;
        }
        TimeUtils.RunActionDelayed(action);
        return true;
    }
    if (a.Equals("akv"))
    {
        StartAkvLoop();
        return true;
    }
    if (a.Equals("gb"))
    {
        AutoTrainModule.instance.gobackState.GoBack();
        AutoTrainModule.instance.gobackState.kb_jsq.value = true;
        AutoTrainModule.instance.perform(2, null);
        return true;
    }
    if (a.Equals("tgb"))
    {
        AutoTrainModule.instance.gobackState.GoBack();
        AutoTrainModule.instance.gobackState.kb_jsq.value = false;
        AutoTrainModule.instance.perform(2, null);
        return true;
    }
    if (a.Equals("tts"))
    {
        AutoTrainModule.instance.boolSetting_juf.value = false;
        AutoTrainModule.instance.perform(2, null);
        return true;
    }
    if (a.Equals("ts"))
    {
        AutoTrainModule.instance.boolSetting_juf.value = true;
        AutoTrainModule.instance.perform(2, null);
        return true;
    }
    if (a.Equals("tsa"))
    {
        try
        {
        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
        {
            Mob mob = (Mob)GameScr.ll_hqd.Get(i);
            MobTemplate skillInfo = mob.GetSkill();
            skillInfo.flag.value = true;
            Dictionary<int, BoolHolder> inner;
            if (!skillInfo.levelFlags.TryGetValue(TileMap.mapID, out inner))
            {
                inner = new Dictionary<int, BoolHolder>();
                skillInfo.levelFlags[TileMap.mapID] = inner;
            }
            BoolHolder holder;
            if (!inner.TryGetValue(mob.mobId, out holder))
            {
                holder = new BoolHolder(true);
                inner.Add(mob.mobId, holder);
            }
            else
            {
                holder.value = true;
            }
        }
        AutoTrainModule.instance.boolSetting_juf.value = true;
        AutoTrainModule.instance.perform(2, null);
        return true;
        }
        catch (Exception) { return false; }
    }
    if (a.StartsWith("tsi"))
    {
        try
        {
        int id = int.Parse(a.Substring(3));
        MobTemplate found = null;
        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
        {
            Mob mob = (Mob)GameScr.ll_hqd.Get(i);
            MobTemplate skillInfo = mob.GetSkill();
            if (skillInfo.mobTemplateId == id)
            {
                found = skillInfo;
                break;
            }
        }
        if (found == null)
        {
            GameScr.ds_hvx.HandleSystemMessage(string.Concat("Không tìm thấy quái có ID: ", id.ToString()), 0);
            return true;
        }
        if (!found.levelFlags.ContainsKey(TileMap.mapID))
        {
            found.levelFlags[TileMap.mapID] = new Dictionary<int, BoolHolder>();
        }
        for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
        {
            Mob mob = (Mob)GameScr.ll_hqd.Get(i);
            MobTemplate skillInfo = mob.GetSkill();
            if (skillInfo.mobTemplateId == id)
            {
                skillInfo.flag.value = true;
                Dictionary<int, BoolHolder> inner;
                if (!skillInfo.levelFlags.TryGetValue(TileMap.mapID, out inner))
                {
                    inner = new Dictionary<int, BoolHolder>();
                    skillInfo.levelFlags[TileMap.mapID] = inner;
                }
                BoolHolder holder;
                if (!inner.TryGetValue(mob.mobId, out holder))
                {
                    holder = new BoolHolder(true);
                    inner.Add(mob.mobId, holder);
                }
                else
                {
                    holder.value = true;
                }
            }
            else
            {
                skillInfo.flag.value = false;
            }
        }
        AutoTrainModule.instance.boolSetting_juf.value = true;
        AutoTrainModule.instance.perform(2, null);
        return true;
        }
        catch (Exception) { return false; }
    }
    if (a.StartsWith("gx"))
    {
        try
        {
            int deltaX = int.Parse(a.Substring(2));
            if (Char.GetChar() != null)
            {
                Char.GetChar().cx += deltaX;
                Service.GetInstance().petInfo();
            }
            return true;
        }
        catch (Exception) { return false; }
    }
    if (a.StartsWith("td_"))
    {
        try
        {
            Service.GetInstance().requestSkill(int.Parse(a.Substring(3)));
            return true;
        }
        catch (Exception) { return false; }
    }
    if (a.StartsWith("protect"))
    {
        Service.GetInstance().sendAction(9);
        return true;
    }
    if (a.StartsWith("fake"))
    {
        Char.GetChar().currStrLevel = a.Substring(4);
        return true;
    }
    string lower = a.ToLower();
    if (lower.Equals("sfn"))
    {
        Service.blockCheckController = !Service.blockCheckController;
        return true;
    }
    if (lower.Equals("pick"))
    {
        Service.GetInstance().openMenu(-1);
        return true;
    }
    if (lower.Equals("ak"))
    {
        AutoCombatModule.instance.boolSetting_jrf.OnChanged();
        GameScr.ds_hvx.HandleSystemMessage(string.Concat("Tự đánh\n", AutoCombatModule.instance.boolSetting_jrf.value ? "[Status: ON]" : "[Status: OFF]"), 0);
        return true;
    }
    if (lower.Equals("fn"))
    {
        Socks5Session sess = Socks5Session.GetInstance();
        if (sess != null) sess.SendMessageQueued(new Message((sbyte)-39));
        return true;
    }
    if (lower.StartsWith("nrd"))
    {
        string[] parts = lower.Substring(3).Split('_');
        int star, zone;
        if (parts.Length != 2
            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out star)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out zone))
        {
            return false;
        }
        nrdX = star;
        nrdY = zone;
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("NRD: ", nrdX.ToString(), "sk", nrdY.ToString()), 0);
        return true;
    }
    if (lower.StartsWith("dctt"))
    {
        long limit;
        if (!long.TryParse(lower.Substring(4), NumberStyles.None, CultureInfo.InvariantCulture, out limit) || limit <= 0L)
        {
            return false;
        }
        hpLimit = limit;
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("Giới hạn: ", NinjaUtil.getDate2(hpLimit), "HP"), 0);
        return true;
    }
    if (lower.StartsWith("k"))
    {
        int zone;
        if (!int.TryParse(lower.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out zone))
        {
            return false;
        }
        Service svc = Service.GetInstance();
        if (svc != null) svc.requestItemInfo(zone, -1);
        return true;
    }
    if (lower.StartsWith("gm"))
    {
        int mapId;
        if (!int.TryParse(lower.Substring(2), NumberStyles.None, CultureInfo.InvariantCulture, out mapId))
        {
            return false;
        }
        if (AutoMapEngine.instance != null) AutoMapEngine.instance.goToMap(mapId);
        return true;
    }
    if (lower.StartsWith("s"))
    {
        int spd;
        if (!int.TryParse(lower.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out spd))
        {
            return false;
        }
        moveSpeed = spd;
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("Tốc độ di chuyển: ", moveSpeed.ToString()), 0);
        return true;
    }
    if (lower.StartsWith("menu"))
    {
        sbyte idx;
        if (!sbyte.TryParse(lower.Substring(4), NumberStyles.None, CultureInfo.InvariantCulture, out idx))
        {
            return false;
        }
        Service svc = Service.GetInstance();
        if (svc != null) svc.confirmMenu(5, idx);
        return true;
    }
    if (lower.StartsWith("goto"))
    {
        string[] parts = lower.Split('_');
        int x, y;
        if (parts.Length != 3 || parts[0] != "goto"
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out x)
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out y))
        {
            return false;
        }
        Char me = Char.GetChar();
        if (me != null) { me.cx = x; me.cy = y; }
        Service svc = Service.GetInstance();
        if (svc != null) svc.petInfo();
        return true;
    }
    if (lower.StartsWith("gc"))
    {
        string[] parts = lower.Split('_');
        int x, y;
        if (parts.Length != 3 || parts[0] != "gc"
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out x)
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out y))
        {
            return false;
        }
        ConvertCoordinates(x, y);
        return true;
    }
    if (lower.StartsWith("gtm"))
    {
        string[] parts = lower.Split('_');
        int x, y;
        if (parts.Length != 3 || parts[0] != "gtm"
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out x)
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out y))
        {
            return false;
        }
        int computed = GetComputedValue(x);
        Char me = Char.GetChar();
        Service svc = Service.GetInstance();
        if (me != null && svc != null)
        {
            me.cx = x;
            me.cy = computed;
            svc.petInfo();
            me.cy = computed + 1;
            svc.petInfo();
            me.cy = y;
            svc.petInfo();
        }
        return true;
    }
    if (lower.StartsWith("cheatf"))
    {
        string num = lower.Substring(6).Replace(',', '.');
        float val;
        if (!float.TryParse(num, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out val)
            || val <= 0f || float.IsNaN(val) || float.IsInfinity(val))
        {
            return false;
        }
        Time.timeScale = val / 10f;
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("Cheat: ", Time.timeScale.ToString()), 0);
        return true;
    }
    if (lower.StartsWith("cheat"))
    {
        string num = lower.Substring(5).Replace(',', '.');
        float val;
        if (!float.TryParse(num, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out val)
            || val <= 0f || float.IsNaN(val) || float.IsInfinity(val))
        {
            return false;
        }
        Time.timeScale = val;
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("Cheat: ", Time.timeScale.ToString()), 0);
        return true;
    }
    if (lower.StartsWith("delay"))
    {
        int d;
        if (!int.TryParse(lower.Substring(5), NumberStyles.None, CultureInfo.InvariantCulture, out d))
        {
            return false;
        }
        guardDelay = d;
        return true;
    }
    if (lower.StartsWith("tcp://"))
    {
        string rest = lower.Substring(6);
        int colonIdx = rest.LastIndexOf(':');
        if (colonIdx <= 0 || colonIdx >= rest.Length - 1) return false;
        string host = rest.Substring(0, colonIdx);
        string portStr = rest.Substring(colonIdx + 1);
        int targetPort;
        if (string.IsNullOrEmpty(host) || host.Contains("/")
            || !int.TryParse(portStr, NumberStyles.None, CultureInfo.InvariantCulture, out targetPort)
            || targetPort < 1 || targetPort > 65535)
        {
            return false;
        }
        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(string.Concat("Đang kết nối đến ", host, " port ", portStr), 0);
        if (GameSocketClient.instanceAlt != null) GameSocketClient.instanceAlt.ReconnectTo(host, targetPort);
        return true;
    }
    return false;
}

// RVA: 0x18A7F0 Offset: 0x1893F0 VA: 0x1018A7F0
static AutoController() {
    timerAutoRevive = "auto-revival";
    timerAutoLastHit = "auto-last-hit";
    timerCompanion = "auto-focus";
    timerAutoEnterNrd = "auto-nrd";
    timerReserved = "auto-goto-nrd";
    timerStunTargets = "auto-gsm";
    timerAutoUseItem = "auto-flag";
    timerScanBooks = "auto-book";
    timerZoneChange = "auto-zone";
    version = "0.2.8";
    versionSuffix = "(MOD X v2.0.5)";
    footerText = "MOD X - H TEAM";
    websiteUrl = "";
    longArray_jqo = new long[] { 5000000L, 10000000L, 20000000L, 40000000L, 60000000L, 90000000L, 120000000L, 150000000L, 180000000L, 500000000L };
    longArray_jqp = new long[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 20L, 30L, 50L };
}

// RVA: 0x18FB50 Offset: 0x18E750 VA: 0x1018FB50
public void RefreshAllEntries() {
    if (jlListEnabled)
    {
        try
        {
            foreach (CharStatusPanel entry in jlItems)
            {
                entry.Update();
            }
        }
        catch { }
    }
    try
    {
        foreach (KeyValuePair<int, BombingCharEntry> pair in bombEntriesById)
        {
            pair.Value.Update();
        }
    }
    catch { }
    BossNotificationModule.instance.Refresh();
}

// RVA: 0x19B7D0 Offset: 0x19A3D0 VA: 0x1019B7D0
private Mob GetCurrentMap() {
    Mob result = null;
    int best = int.MaxValue;
    for (int i = 0; i < GameScr.ll_hqd.Size(); i++)
    {
        Mob mob = (Mob)GameScr.ll_hqd.Get(i);
        if (mob.status != 0 && mob.status != 1 && mob.mp > 0 && !mob.isMobMe && !skippedMobTemplateIds.Contains(mob.mobId))
        {
            int dist = Math.Abs(Char.GetChar().cx - mob.xFirst) + Math.Abs(Char.GetChar().cy - mob.yFirst);
            if (dist < best)
            {
                best = dist;
                result = mob;
            }
        }
    }
    return result;
}

// RVA: 0x1940B0 Offset: 0x192CB0 VA: 0x101940B0
public void Connect(ITextListener a, string b, string c, int d) {
    bh_jon.strChat = b;
    bh_jon.tfChat.hintText = c;
    bh_jon.tfChat.keyPressedAny(d);
    bh_jon.left.caption = mResources.OK;
    bh_jon.right.caption = mResources.CLOSE;
    bh_jon.object_gbg = null;
    bh_jon.startChat2(a, string.Empty);
}

// RVA: 0x18EE80 Offset: 0x18DA80 VA: 0x1018EE80
private void DrawDebuffStatus(mGraphics a, Mob b) {
    if (b == null)
    {
        return;
    }
    int y;
    BoolHolder[] settings = ZoneInfoModule.instance != null ? ZoneInfoModule.instance.boolSettings : null;
    bool useNewFocus = settings != null && settings.Length > 10 && settings[10] != null && settings[10].value;
    if (!useNewFocus)
    {
        MobTemplate tpl = b.GetSkill();
        if (tpl != null && tpl.name != null)
        {
            mFont.tahoma_7_red.drawStringBorder(a, tpl.name, GameCanvas.w / 2, 0x3e, 2, mFont.tahoma_7_grey);
        }
        mFont.tahoma_7_red.drawStringBorder(a, string.Concat(NinjaUtil.getDate2(b.mp), "/", NinjaUtil.getDate2(b.hpInjure)), GameCanvas.w / 2, 0x48, 2, mFont.tahoma_7_grey);
        y = 0x52;
    }
    else
    {
        if (GameScr.getNpcTask() != null && GameScr.dl_igw != null && Char.GetChar() != null)
        {
            GameScr.getNpcTask().paintFocusInfo(a, Char.GetChar().mobFocus, GameCanvas.w / 2 - GameScr.dl_igw.getHeight() / 2, 0x3e);
        }
        y = 0x55;
    }
    if (b.sleepEff)
    {
        mFont.tahoma_7_red.drawStringBorder(a, "Đang bị thôi miên", GameCanvas.w / 2, y, 2, mFont.tahoma_7_grey);
        y += 10;
    }
    if (b.blindEff)
    {
        mFont.tahoma_7_red.drawStringBorder(a, "Đang bị choáng", GameCanvas.w / 2, y, 2, mFont.tahoma_7_grey);
        y += 10;
    }
    if (b.isFreez)
    {
        mFont.tahoma_7_red.drawStringBorder(a, "Đang bị TDHS", GameCanvas.w / 2, y, 2, mFont.tahoma_7_grey);
        y += 10;
    }
    if (b.holdEffID != 0)
    {
        mFont.tahoma_7_red.drawStringBorder(a, "Đang bị trói", GameCanvas.w / 2, y, 2, mFont.tahoma_7_grey);
    }
}

// RVA: 0x19B110 Offset: 0x199D10 VA: 0x1019B110
public string BuildDisplayText(Waypoint a) {
    if (a == null || string.IsNullOrEmpty(a.name))
    {
        return "";
    }
    string text = a.name.Trim();
    string result = "";
    if (text.Contains(" "))
    {
        foreach (string part in text.Split(' '))
        {
            if (!string.IsNullOrEmpty(part))
            {
                result = string.Concat(result, part[0].ToString());
            }
        }
    }
    else
    {
        result = text;
        if (text.Length > 1)
        {
            result = text.Substring(0, 2);
        }
    }
    return result.ToUpper();
}

// RVA: 0x1945D0 Offset: 0x1931D0 VA: 0x101945D0
public IEnumerator RunBoolWaitLoop(bool a) {
    AutoControllerBoolWaitIterator iterator = new AutoControllerBoolWaitIterator(0);
    iterator.owner = this;
    iterator.flagParam = a;
    return iterator;
}

// RVA: 0x193A70 Offset: 0x192670 VA: 0x10193A70
public void UntrackChar(Char a) {
  Char.GetChar().mobFocus = null;
  Char.GetChar().npcFocus = null;
  Char.GetChar().itemFocus = null;
  Char.GetChar().charFocus = a;
  return;
}

// RVA: 0x19B4F0 Offset: 0x19A0F0 VA: 0x1019B4F0
public void ConfigureStunTargets(int a) {
    Char ch = Char.GetChar();
    if (ch.meDead)
    {
        Service.GetInstance().getQuayso();
        return;
    }
    if (GameScr.GetCharById(a) == null)
    {
        nrdMapId++;
        if (nrdMapId % 10 != 0)
        {
            return;
        }
        if (AutoMapEngine.instance != null && AutoMapEngine.instance.IsMapLoadingSafe())
        {
            return;
        }
        nrdMapId = 0;
        skippedMobTemplateIds.Clear();
        Service.GetInstance().gotoPlayer(a);
        return;
    }
    Skill skill = Char.GetChar().myskill;
    if (skill == null)
    {
        return;
    }
    if (skill.paintCanNotUseSkill)
    {
        return;
    }
    Char.GetChar().mobFocus = GetCurrentMap();
    if (Char.GetChar().mobFocus == null)
    {
        return;
    }
    skippedMobTemplateIds.Add(Char.GetChar().mobFocus.mobId);
    skill.lastTimeUseThisSkill = mSystem.CurrentTimeMillis();
    skill.paintCanNotUseSkill = true;
    AutoCombatModule.instance.SendSkillPacket(Char.GetChar().mobFocus);
}

public static string SafeMapName(int mapId) {
    string[] mapNames = TileMap.stringArray_nqx;
    if (mapNames != null && mapId >= 0 && mapId < mapNames.Length && mapNames[mapId] != null)
    {
        return mapNames[mapId];
    }
    return "Map " + mapId.ToString();
}

private static string SanitizeTelemetryField(string value) {
    if (string.IsNullOrEmpty(value))
    {
        return "";
    }
    return value.Replace("|", " ").Replace("\r", "").Replace("\n", "").Trim();
}

private Char FindCharByNameOrId(string query) {
    if (string.IsNullOrEmpty(query))
    {
        return null;
    }
    string trimmed = query.Trim();
    int parsedId;
    bool hasNumericId = int.TryParse(trimmed, out parsedId);
    if (hasNumericId)
    {
        Char byId = GameScr.GetCharById(parsedId);
        if (byId != null)
        {
            return byId;
        }
        Char tracked = GetCharById(parsedId);
        if (tracked != null)
        {
            return tracked;
        }
    }
    if (GameScr.ll_hpz != null)
    {
        for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
        {
            Char c = GameScr.ll_hpz.Get(i) as Char;
            if (c == null)
            {
                continue;
            }
            string idText = c.GetIdText();
            if ((!string.IsNullOrEmpty(idText) && string.Equals(idText, trimmed, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(c.currStrLevel) && string.Equals(c.currStrLevel, trimmed, StringComparison.OrdinalIgnoreCase)))
            {
                return c;
            }
        }
    }
    return null;
}

private void StartFollowTarget(string targetQuery) {
    string q = targetQuery != null ? targetQuery.Trim() : "";
    if (string.IsNullOrEmpty(q))
    {
        Char me = Char.GetChar();
        if (me != null && me.charFocus != null)
        {
            q = me.charFocus.cID.ToString();
        }
    }
    if (string.IsNullOrEmpty(q))
    {
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage("Chưa chọn mục tiêu để theo sau!", 0);
        }
        return;
    }
    followTargetQuery = q;
    followActive = true;
    lastFollowTickMs = 0;
    Char found = FindCharByNameOrId(q);
    if (found != null)
    {
        lockedCharId = found.cID;
        companionEnabled = true;
        ToggleCompanion();
        TrackChar(found);
    }
    if (GameScr.ds_hvx != null)
    {
        GameScr.ds_hvx.HandleSystemMessage("Đang theo sau: " + q, 0);
    }
}

private void StopFollowTarget() {
    followActive = false;
    followTargetQuery = "";
    if (companionEnabled)
    {
        companionEnabled = false;
        ToggleCompanion();
    }
    if (GameScr.ds_hvx != null)
    {
        GameScr.ds_hvx.HandleSystemMessage("Đã bỏ theo sau", 0);
    }
}

private void SendTradeInvite(string targetQuery) {
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    Char target = null;
    if (!string.IsNullOrEmpty(targetQuery))
    {
        target = FindCharByNameOrId(targetQuery);
    }
    if (target == null)
    {
        target = me.charFocus;
    }
    if (target == null)
    {
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage("Không tìm thấy mục tiêu để mời giao dịch!", 0);
        }
        return;
    }
    UntrackChar(target);
    Service.GetInstance().giaodich(0, target.cID, -1, -1);
    if (GameScr.ds_hvx != null)
    {
        GameScr.ds_hvx.HandleSystemMessage("Đã gửi lời mời giao dịch đến " + target.GetIdText(), 0);
    }
}

private void StartMeetup(int mapId, int zoneId, bool followAfter, bool focusBoss, string targetQuery) {
    meetupMapId = mapId;
    meetupZoneId = zoneId;
    meetupFollowAfter = followAfter;
    meetupFocusBoss = focusBoss;
    meetupTargetQuery = targetQuery != null ? targetQuery.Trim() : "";
    meetupDeadlineMs = TimeUtils.GetCurrentTimeMillis() + 45000L;
    lastMeetupActionMs = 0;
    meetupActive = true;
    AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.Meetup, focusBoss);
    if (TileMap.mapID != mapId && AutoMapEngine.instance != null)
    {
        AutoMapEngine.instance.goToMap(mapId);
        lastMeetupActionMs = TimeUtils.GetCurrentTimeMillis();
    }
}

private void TickMeetupAndFollow() {
    long now = TimeUtils.GetCurrentTimeMillis();
    if (meetupActive)
    {
        if (now > meetupDeadlineMs)
        {
            meetupActive = false;
        }
        else if (!AutoControlArbiter.CanRun(AutoControlArbiter.ControlMode.Meetup))
        {
        }
        else if (TileMap.mapID != meetupMapId)
        {
            if (AutoMapEngine.instance != null && !AutoMapEngine.instance.IsMapLoadingSafe() && now - lastMeetupActionMs >= 2000L)
            {
                AutoMapEngine.instance.goToMap(meetupMapId);
                lastMeetupActionMs = now;
            }
        }
        else if (meetupZoneId >= 0 && TileMap.zoneID != meetupZoneId)
        {
            if (now - lastMeetupActionMs >= 1000L)
            {
                Service.GetInstance().requestItemInfo(meetupZoneId, -1);
                lastMeetupActionMs = now;
            }
        }
        else
        {
            bool shouldFollow = meetupFollowAfter;
            bool shouldFocusBoss = meetupFocusBoss;
            string targetQuery = meetupTargetQuery;
            meetupActive = false;
            if (shouldFocusBoss)
            {
                HandleMenuCommand(0x73);
            }
            if (shouldFollow && !string.IsNullOrEmpty(targetQuery))
            {
                StartFollowTarget(targetQuery);
            }
            else if (!string.IsNullOrEmpty(targetQuery))
            {
                Char teammate = FindCharByNameOrId(targetQuery);
                if (teammate != null)
                {
                    TrackChar(teammate);
                }
            }
        }
    }

    if (followActive && !string.IsNullOrEmpty(followTargetQuery) && now - lastFollowTickMs >= 700L)
    {
        lastFollowTickMs = now;
        Char me = Char.GetChar();
        if (me == null || me.meDead)
        {
            return;
        }
        Char target = FindCharByNameOrId(followTargetQuery);
        if (target != null && target != me)
        {
            UntrackChar(target);
            if (Math.Abs(target.cx - me.cx) > 60 || Math.Abs(target.cy - me.cy) > 60)
            {
                TrackChar(target);
            }
        }
    }
}

// RVA: 0x195030 Offset: 0x193C30 VA: 0x10195030
public void HandleTestConnect(GameSocketClient a, string b) {
    if (string.IsNullOrEmpty(b))
    {
        return;
    }
    if (b.IndexOf('\n') >= 0)
    {
        string[] lines = b.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string trimmed = lines[i].Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                HandleTestConnect(a, trimmed);
            }
        }
        return;
    }
    b = b.Trim();
    if (b.Length == 0)
    {
        return;
    }
    HkCommandClosure closure = new HkCommandClosure();
    closure.owner = this;
    closure.commandText = b;
    closure.eu_jkd = a;
    try {
    if (b.Equals("Test Connect"))
    {
        return;
    }
    if (b.StartsWith("sessionID"))
    {
        string[] parts = b.Split(' ');
        int sid;
        if (parts.Length < 2 || !int.TryParse(parts[1], out sid))
        {
            SendCmdErr(a, b, "Sai cu phap sessionID");
            return;
        }
        if (closure.eu_jkd != null) closure.eu_jkd.sessionId = sid;
        return;
    }
    if (b.Equals("csgb"))
    {
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(delegate { StartSocketMove(0); });
        return;
    }
    if (b.Equals("csgbxhp"))
    {
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(new Action(StartSocketWorker));
        return;
    }
    if (b.StartsWith("csib "))
    {
        string[] parts = b.Split(' ');
        int val;
        if (parts.Length < 2 || !int.TryParse(parts[1], out val))
        {
            SendCmdErr(a, b, "Sai cu phap csib");
            return;
        }
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(delegate { StartSocketMove(val - 1); });
        return;
    }
    if (b.Equals("cs"))
    {
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(new Action(StartSocketPatrol));
        return;
    }
    if (b.Equals("bomb"))
    {
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(new Action(StartTriggerBomb));
        return;
    }
    if (b.StartsWith("czb "))
    {
        string[] parts = b.Split(' ');
        int val;
        if (parts.Length < 2 || !int.TryParse(parts[1], out val))
        {
            SendCmdErr(a, b, "Sai cu phap czb");
            return;
        }
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(delegate { StartSocketChase(val); });
        return;
    }
    if (b.StartsWith("tlb "))
    {
        string[] parts = b.Split(' ');
        int val;
        if (parts.Length < 2 || !int.TryParse(parts[1], out val))
        {
            SendCmdErr(a, b, "Sai cu phap tlb");
            return;
        }
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(delegate { StartSocketFollow(val); });
        return;
    }
    if (b.Equals("exit"))
    {
        GameSocketClient.instance.WaitLoop();
        GameSocketClient.instanceAlt.WaitLoop();
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            Application.Quit();
        });
        return;
    }
    if (b.Equals("disconnect"))
    {
        GameSocketClient.instance.WaitLoop();
        GameSocketClient.instanceAlt.WaitLoop();
        return;
    }
    if (b.Equals("stopall"))
    {
        MainThreadDispatcher.instance.Enqueue(new Action(StopAllAutomation));
        return;
    }
    if (b.Equals("tansat_on"))
    {
        if (MainThreadDispatcher.instance != null)
        {
            MainThreadDispatcher.instance.Enqueue(delegate
            {
                AutoTrainModule train = AutoTrainModule.instance;
                if (train == null || train.boolSetting_juf == null) return;
                AutoControlArbiter.AcquireMode(AutoControlArbiter.ControlMode.Train);
                bool wasOn = train.boolSetting_juf.value;
                bool hasTimer = DelayTimerManager.instance != null && DelayTimerManager.instance.HasTimer(AutoTrainModule.trainTimerKey);
                train.boolSetting_juf.value = true;
                if (!wasOn || !hasTimer) train.perform(2, null);
            });
        }
        return;
    }
    if (b.Equals("tansat_off"))
    {
        if (MainThreadDispatcher.instance != null)
        {
            MainThreadDispatcher.instance.Enqueue(delegate
            {
                AutoTrainModule train = AutoTrainModule.instance;
                if (train == null || train.boolSetting_juf == null) return;
                train.boolSetting_juf.value = false;
                train.perform(2, null);
            });
        }
        return;
    }
    if (b.Equals("unfollow"))
    {
        MainThreadDispatcher.instance.Enqueue(new Action(StopFollowTarget));
        return;
    }
    if (b.Equals("follow") || b.StartsWith("follow "))
    {
        string targetArg = b.Length > 7 ? b.Substring(7).Trim() : "";
        MainThreadDispatcher.instance.Enqueue(delegate { StartFollowTarget(targetArg); });
        return;
    }
    if (b.Equals("trade") || b.StartsWith("trade "))
    {
        string targetArg = b.Length > 6 ? b.Substring(6).Trim() : "";
        MainThreadDispatcher.instance.Enqueue(delegate { SendTradeInvite(targetArg); });
        return;
    }
    if (b.StartsWith("meetupboss "))
    {
        string[] parts = b.Split(new char[] { ' ' }, 4, StringSplitOptions.RemoveEmptyEntries);
        int mapId, zoneId;
        if (parts.Length < 3 || !int.TryParse(parts[1], out mapId) || !int.TryParse(parts[2], out zoneId))
        {
            SendCmdErr(a, b, "Sai cu phap meetupboss");
            return;
        }
        string finder = parts.Length >= 4 ? parts[3] : "";
        MainThreadDispatcher.instance.Enqueue(delegate { StartMeetup(mapId, zoneId, false, true, finder); });
        return;
    }
    if (b.StartsWith("meetupfollow "))
    {
        string[] parts = b.Split(new char[] { ' ' }, 4, StringSplitOptions.RemoveEmptyEntries);
        int mapId;
        if (parts.Length < 2 || !int.TryParse(parts[1], out mapId)) { SendCmdErr(a, b, "Sai cu phap meetupfollow"); return; }
        int zoneId = -1;
        string target = "";
        if (parts.Length == 3)
        {
            if (!int.TryParse(parts[2], out zoneId))
            {
                zoneId = -1;
                target = parts[2];
            }
        }
        else if (parts.Length >= 4)
        {
            int parsedZone;
            if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedZone)) { SendCmdErr(a, b, "Sai cu phap zone meetupfollow"); return; }
            zoneId = parsedZone;
            target = parts[3];
        }
        MainThreadDispatcher.instance.Enqueue(delegate { StartMeetup(mapId, zoneId, true, false, target); });
        return;
    }
    if (b.StartsWith("meetup "))
    {
        string[] parts = b.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int mapId;
        int zoneId = -1;
        if (parts.Length < 2 || !int.TryParse(parts[1], out mapId) || (parts.Length >= 3 && !int.TryParse(parts[2], out zoneId)))
        {
            SendCmdErr(a, b, "Sai cu phap meetup");
            return;
        }
        MainThreadDispatcher.instance.Enqueue(delegate { StartMeetup(mapId, zoneId, false, false, ""); });
        return;
    }
    if (b.StartsWith("setnrd:"))
    {
        string raw = b.Substring(7);
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            string[] entries = raw.Split(',');
            for (int i = 0; i < entries.Length; i++)
            {
                string[] pair = entries[i].Split('_');
                if (pair.Length >= 2 && pair[0] == nrdId.ToString())
                {
                    string[] values = pair[1].Replace("sk", "|").Split('|');
                    int nx, ny;
                    if (values.Length >= 2 && int.TryParse(values[0], out nx) && int.TryParse(values[1], out ny))
                    {
                        nrdX = nx;
                        nrdY = ny;
                    }
                    else
                    {
                        SendCmdErr(a, b, "Sai cu phap setnrd");
                    }
                    return;
                }
            }
        });
        return;
    }
    if (b.Equals("hs"))
    {
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            Char meHs = Char.GetChar();
            if (meHs == null || !meHs.meDead) return;
            Service.GetInstance().leaveClan();
        });
        return;
    }
    if (b.Equals("vn"))
    {
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            Char meVn = Char.GetChar();
            if (meVn == null || !meVn.meDead) return;
            Service.GetInstance().getQuayso();
        });
        return;
    }
    if (b.StartsWith("zone "))
    {
        string[] parts = b.Split(' ');
        int zoneId;
        if (parts.Length < 2 || !int.TryParse(parts[1], out zoneId))
        {
            SendCmdErr(a, b, "Sai cu phap zone");
            return;
        }
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            Service svc = Service.GetInstance();
            if (svc != null) svc.requestItemInfo(zoneId, -1);
        });
        return;
    }
    if (b.StartsWith("tele "))
    {
        string targetArg = b.Substring(5).Trim();
        if (string.IsNullOrEmpty(targetArg))
        {
            SendCmdErr(a, b, "Thieu muc tieu tele");
            return;
        }
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            int parsedId;
            if (int.TryParse(targetArg, out parsedId))
            {
                Service.GetInstance().gotoPlayer(parsedId);
                return;
            }
            Char found = FindCharByNameOrId(targetArg);
            if (found != null)
            {
                TrackChar(found);
                return;
            }
        });
        return;
    }
    if (b.StartsWith("skill "))
    {
        string[] parts = b.Split(' ');
        int slotIndex;
        if (parts.Length < 2 || !int.TryParse(parts[1], out slotIndex))
        {
            SendCmdErr(a, b, "Sai cu phap skill");
            return;
        }
        if (MainThreadDispatcher.instance != null) MainThreadDispatcher.instance.Enqueue(delegate { StartUseSkillSlot(slotIndex); });
        return;
    }
    if (b.StartsWith("flag "))
    {
        string[] parts = b.Split(' ');
        sbyte flagVal;
        if (parts.Length < 2 || !sbyte.TryParse(parts[1], out flagVal))
        {
            SendCmdErr(a, b, "Sai cu phap flag");
            return;
        }
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            Service svc = Service.GetInstance();
            if (svc != null) svc.sendFlag(1, flagVal);
        });
        return;
    }
    if (b.StartsWith("toado "))
    {
        string[] parts = b.Split(' ');
        int tx, ty;
        if (parts.Length < 3 || !int.TryParse(parts[1], out tx) || !int.TryParse(parts[2], out ty))
        {
            SendCmdErr(a, b, "Sai cu phap toado");
            return;
        }
        MainThreadDispatcher.instance.Enqueue(delegate
        {
            if (Char.GetChar() != null) ResetMovement(tx, ty);
        });
        return;
    }
    if (string.Equals(b, "captcha_reload", StringComparison.OrdinalIgnoreCase))
    {
        if (MainThreadDispatcher.instance != null)
        {
            MainThreadDispatcher.instance.Enqueue(delegate
            {
                if (AutoCaptchaModule.instance != null) AutoCaptchaModule.instance.ReloadFromDisk();
            });
        }
        return;
    }
    MainThreadDispatcher.instance.Enqueue(new Action(closure.InvokeCommand5));
    } catch (Exception ex) { SendCmdErr(a, b, ex.Message); }
}

// RVA: 0x194010 Offset: 0x192C10 VA: 0x10194010
public int GetComputedValue(int a) {
    bool ch1;
    int num2;
    int num3;
  num2 = 0x32;
  num3 = 0;
  do {
    if (0x1d < num3) {
      return num2;
    }
    num3 = num3 + 1;
    num2 = num2 + 0x18;
    ch1 = TileMap.hasTileFlag(a, num2, 2);
  } while (ch1 == false);
  if (num2 == (num2 / 0x18) * 0x18) {
    return num2;
  }
  return (num2 / 0x18) * 0x18;
}

// RVA: 0x194350 Offset: 0x192F50 VA: 0x10194350
public void hideChatDialog() {
    bh_jon.isShow = false;
    if (bh_jon.tfChat != null) bh_jon.tfChat.setFocus(false);
}

// RVA: 0x193490 Offset: 0x192090 VA: 0x10193490
public Char GetCharById(int a) {
  return charsById.GetValueOrDefault(a);
}

// RVA: 0x194640 Offset: 0x193240 VA: 0x10194640
public IEnumerator RunPeriodicLoop() {
    AutoControllerTimedWaitIterator iterator = new AutoControllerTimedWaitIterator(0);
    iterator.owner = this;
    return iterator;
}

// RVA: 0x194500 Offset: 0x193100 VA: 0x10194500
public IEnumerator RunFlagWaitLoop(bool a) {
    HkAutoRecallCoroutine iterator = new HkAutoRecallCoroutine(0);
    iterator.owner = this;
    iterator.setRecallingFlag = a;
    return iterator;
}

// RVA: 0x194570 Offset: 0x193170 VA: 0x10194570
public IEnumerator RunMainAutoLoop() {
    HkBlackDragonBallCoroutine iterator = new HkBlackDragonBallCoroutine(0);
    iterator.owner = this;
    return iterator;
}

// RVA: 0x18C2A0 Offset: 0x18AEA0 VA: 0x1018C2A0 Slot: 5
public void onChatFromMe(string a, string b) {
    if (bh_jon.tfChat.text != null && !bh_jon.tfChat.text.Equals(string.Empty))
    {
        if (!a.Equals(string.Empty))
        {
            if (!bh_jon.strChat.Equals(lockCharInputPrompts[0]))
            {
                return;
            }
            try
            {
                lockedCharId = int.Parse(bh_jon.tfChat.text);
                companionEnabled = true;
                GameScr.ds_hvx.HandleSystemMessage(string.Concat("Đã Khóa: ", lockedCharId.ToString()), 0);
                ToggleCompanion();
            }
            catch
            {
                GameScr.ds_hvx.HandleSystemMessage("ID Của Nhân Vật Không Hợp Lệ, Vui Lòng Nhập Lại!", 0);
                return;
            }
        }
    }
    bh_jon.isShow = false;
}

// RVA: 0x18B610 Offset: 0x18A210 VA: 0x1018B610 Slot: 4
public void perform(int a, object b) {
    ConfigureStunTargetsClosure closure = new ConfigureStunTargetsClosure();
    closure.owner = this;
    closure.object_jks = b;
    switch (a)
    {
        case 1:
            ((ModuleBase)b).UpdTouch_NewUI();
            return;
        case 2:
            if (coroutine_jpb == null)
            {
                coroutine_jpb = Main.main.StartCoroutine(RunGuardLoop());
            }
            else
            {
                Main.main.StopCoroutine(coroutine_jpb);
                coroutine_jpb = null;
            }
            GameScr.ds_hvx.HandleSystemMessage(string.Concat("Auto Login\n", coroutine_jpb != null ? "[Status: ON]" : "[Status: OFF]"), 0);
            return;
        case 3:
            if (coroutine_jpa == null)
            {
                HkItemCoroutine156 routine = new HkItemCoroutine156(0);
                routine.owner = this;
                coroutine_jpa = Main.main.StartCoroutine(routine);
            }
            else
            {
                Main.main.StopCoroutine(coroutine_jpa);
                coroutine_jpa = null;
            }
            GameScr.ds_hvx.HandleSystemMessage(string.Concat("Auto Sell Gold\n", coroutine_jpa != null ? "[Status: ON]" : "[Status: OFF]"), 0);
            return;
        case 4:
            ShowNpcInfoPopup(
                "Phím tắt: A Tự đánh · E Hồi sinh · N Tự nhặt\n" +
                "S Đổi mục tiêu · V Tới mục tiêu · M Đổi khu\n" +
                "J/K/L Chuyển map · X / Insert Menu Auto · W Chụp ảnh\n" +
                "Chat: k<khu>, gm<map>, s<tốc độ>, ts/tts, gb/tgb, ak");
            return;
        case 5:
            return;
        case 6:
            GameScr.ds_hvx.HandleSystemMessage("MOD X - H TEAM — Phiên bản mã nguồn mở", 0);
            return;
        case 7:
            GUIUtility.systemCopyBuffer = deviceId;
            return;
        case 8:
            stunTargetsActive = true;
            DelayTimerManager.instance.ScheduleTimer(timerStunTargets, 100f, new Action(closure.Invoke));
            return;
        case 9:
            if (!DelayTimerManager.instance.HasTimer(timerAutoUseItem))
            {
                ChangeFlagClosure sub = new ChangeFlagClosure();
                sub.innerClosure = closure;
                sub.flag = (int)b;
                DelayTimerManager.instance.ScheduleTimer(timerAutoUseItem, 1000f, new Action(sub.Invoke));
                return;
            }
            DelayTimerManager.instance.RemoveTimer(timerAutoUseItem);
            return;
        case 10:
            ShowNpcInfoPopup(string.Concat(new string[] { "|0|Phiên Bản: MOD X - H TEAM\n|0|Version: ", version, " ", versionSuffix, "\n|0|Open-Source Mono Edition" }));
            return;
        case 11:
            Effect2.vEffect2Outside.removeAllElements();
            Effect2.vEffect2.removeAllElements();
            string openTarget = b as string;
            if (!string.IsNullOrEmpty(openTarget) && (openTarget.StartsWith("http://") || openTarget.StartsWith("https://")))
            {
                Application.OpenURL(openTarget);
            }
            return;
        case 12:
            if (DelayTimerManager.instance.HasTimer(timerScanBooks))
            {
                DelayTimerManager.instance.RemoveTimer(timerScanBooks);
            }
            else
            {
                DelayTimerManager.instance.ScheduleTimer(timerScanBooks, 100f, new Action(closure.InvokeSecond));
            }
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage(string.Concat("Auto Đóng Sách Cũ\n", DelayTimerManager.instance.HasTimer(timerScanBooks) ? "[Status: ON]" : "[Status: OFF]"), 0);
            }
            return;
        case 13:
            Item addIt = b as Item;
            if (addIt != null)
            {
                stringSet_jqq.Add(addIt.GetFullName());
            }
            return;
        case 14:
            Item remIt = b as Item;
            if (remIt != null)
            {
                stringSet_jqq.Remove(remIt.GetFullName());
            }
            return;
        case 20:
            GlassUiTheme.CompactMenu = !GlassUiTheme.CompactMenu;
            if (GlassUiTheme.CompactMenu) GlassAutoMenu.instance.Open();
            return;
        case 21:
            PanelBagLayout.ToggleMode();
            return;
        default:
            return;
    }
}

// RVA: 0x194B10 Offset: 0x193710 VA: 0x10194B10
public void closeAllPopups() {
    TopNotifyBanner.Stop();
    Char.chatPopup = null;
    GameCanvas.panel.cp = null;
    if (GameCanvas.panel2 != null && GameCanvas.panel2.cp != null)
    {
        GameCanvas.panel2.cp = null;
    }
    GameCanvas.menu.showMenu = false;
}

// RVA: 0x194D30 Offset: 0x193930 VA: 0x10194D30
public int GetCharValue(int a) {
    Char me = Char.GetChar();
    if (me == null || me.arrItemBag == null)
    {
        return 0;
    }
    for (int i = 0; i < me.arrItemBag.Length; i++)
    {
        Item item = me.arrItemBag[i];
        if (item != null && item.template != null && item.template.id == a)
        {
            if (item.quantity > 1)
            {
                return item.quantity;
            }
            if (item.itemOption != null)
            {
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    ItemOption option = item.itemOption[j];
                    if (option == null || option.optionTemplate == null)
                    {
                        continue;
                    }
                    if (option.optionTemplate.id == 0x1f)
                    {
                        return option.param;
                    }
                    if (option.optionTemplate.id == 0xab)
                    {
                        return option.param * 1000;
                    }
                }
            }
            return item.quantity;
        }
    }
    return 0;
}

// RVA: 0x194CD0 Offset: 0x1938D0 VA: 0x10194CD0
public IEnumerator RunMonitorLoop() {
    HkItemCoroutine156 iterator = new HkItemCoroutine156(0);
    iterator.owner = this;
    return iterator;
}

// RVA: 0x18C550 Offset: 0x18B150 VA: 0x1018C550
public string ParseHexString(string a) {
    byte[] bytes = new byte[a.Length / 2];
    for (int i = 0; i < bytes.Length; i++)
    {
        bytes[i] = Convert.ToByte(a.Substring(i * 2, 2), 16);
    }
    return Encoding.UTF8.GetString(bytes);
}

// RVA: 0x199680 Offset: 0x198280 VA: 0x10199680
public IEnumerator RunRefreshLoop() {
    HkSkillCoroutine state = new HkSkillCoroutine(0);
    state.owner = this;
    return state;
}

public void ShowNpcInfoPopup(string text) {
    string clean = (text ?? string.Empty).Replace("|0|", string.Empty).Trim();
    if (string.IsNullOrEmpty(clean)) return;
    GameCanvas.startOK(clean, 0x22b2, null);
}

// RVA: 0x18D270 Offset: 0x18BE70 VA: 0x1018D270
public void DrawHud(mGraphics a) {
    int state = -1;
    int iVar10 = 0;
    int local_18 = 0;
    int local_24 = 0;
    int fpsY = 0;
    int subY = 0;
    int margin = 0;
    uint uVar1 = 0u;
    bool cVar3 = false;
    long remain = 0L;
    Image img = null;
    string text = null;
    string text2 = null;
    string text3 = null;
    string text4 = null;
    string text5 = null;
    string xy = null;
    mFont font = null;
    mFont fontB = null;
    Char ch = null;
    Char mainCh = null;
    BoolHolder holder = null;
    BoolHolder[] holders = null;
    GameSocketClient sock = null;
    string[] mapNames = null;
    DailyQuestInfo quest = null;
    CharStatusPanel panel = null;
    System.Collections.Generic.List<CharStatusPanel> panels = null;
    System.DateTime now = default(System.DateTime);
    state = -1;
    local_24 = 0;
    img = customLogoImage == null ? dl_jph : customLogoImage;
    if (img != null)
    {
        a.drawImageFog(img, GameCanvas.w / 2, 5, GraphicsAnchors.anchorTopCenter);
    }
    local_24 = PingMonitor.instance != null ? PingMonitor.instance.ping : 0;
    int fpsCur = Main.main != null ? Main.main.fps : 0;
    if (local_24 < 1)
    {
        font = mFont.tahoma_7_yellow;
        text = "<color=red>FPS: ";
        text = string.Concat(text, fpsCur.ToString(), "</color>");
        fpsY = GameCanvas.h;
    }
    else
    {
        font = mFont.tahoma_7_yellow;
        text = string.Concat(new string[] { "<color=red>FPS: ", fpsCur.ToString(), " - ", local_24.ToString(), " ms</color>" });
        fpsY = GameCanvas.h;
    }
    font.drawString(a, text, 2, fpsY - 10, 0);
    if (jlListEnabled)
    {
        try
        {
            cVar3 = IsAutoActive();
            margin = 0x2d;
            if (!cVar3 && BossNotificationModule.instance != null && BossNotificationModule.instance.loaded) margin = 0x5f;
            iVar10 = 0;
            while (true)
            {
                panels = jlItems;
                if (panels == null || panels.Count <= iVar10)
                {
                    break;
                }
                panel = panels[iVar10];
                if (panel != null)
                {
                    panel.statusCount = iVar10 + 1;
                    panel.y = (panel.height + 1) * iVar10 + margin;
                    panel.Draw(a);
                }
                iVar10 = iVar10 + 1;
            }
        }
        catch (Exception)
        {
        }
    }
    if (BossNotificationModule.instance != null)
    {
        BossNotificationModule.instance.Paint(a);
    }
    ch = Char.GetChar();
    if (ch != null && ch.mobFocus != null && ch.charFocus == null)
    {
        DrawDebuffStatus(a, ch.mobFocus);
    }
    iVar10 = 0x46;
    local_18 = 0x46;
    a.SetGray(0x165b56);
    a.FillRect(GameCanvas.w - 0x73, 0, 0x73, 0xd);
    a.SetGray(0x52aa9d);
    a.FillRect(GameCanvas.w - 0x72, 1, 0x71, 0xb);
    font = mFont.tahoma_7_yellow;
    text = SafeMapName(TileMap.mapID);
    text = string.Concat(new string[] { text, " (", TileMap.mapID.ToString(), " - ", TileMap.zoneID.ToString(), ")" });
    font.drawString(a, text, GameCanvas.w - 0x39, 1, 2);
    a.SetArgbWithAlpha(0x298861, 0.4f);
    a.FillRect(GameCanvas.w - 0x72, 0xd, 0x72, 10);
    fontB = mFont.tahoma_7_yellow;
    xy = "X-Y: ";
    ch = Char.GetChar();
    text = ch != null ? ch.cx.ToString() : "0";
    text2 = "-";
    text3 = ch != null ? ch.cy.ToString() : "0";
    text3 = string.Concat(xy, text, text2, text3);
    fontB.drawString(a, text3, GameCanvas.w - 0x39, 0xc, 2);
    holders = ZoneInfoModule.instance != null ? ZoneInfoModule.instance.boolSettings : null;
    if (holders != null && holders.Length > 9 && holders[9] != null && holders[9].value)
    {
        fontB = mFont.tahoma_7_white;
        text = "Time: ";
        now = System.DateTime.Now;
        text2 = "HH:mm:ss dd/MM/yyyy";
        text2 = now.ToString(text2);
        text = string.Concat(text, text2);
        iVar10 = 0x50;
        local_18 = 0x50;
        fontB.drawStringBorder(a, text, 0x14, 0x50, 0, mFont.tahoma_7_grey);
    }
    if (expireTime > 0)
    {
        remain = expireTime - TimeUtils.GetCurrentTimeMillis();
        if (remain < 0)
        {
            expireTime = 0;
        }
        else
        {
            fontB = mFont.tahoma_7_yellow;
            text = "Có thể nhặt NRD sau: ";
            text2 = TimeUtils.FormatDuration(remain);
            text = string.Concat(text, text2);
            iVar10 = iVar10 + 10;
            local_18 = iVar10;
            fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
        }
    }
    ch = Char.GetChar();
    cVar3 = ch != null && ch.isUseSkillSpec();
    if (cVar3)
    {
        font = mFont.tahoma_7_yellow;
        text = "Ôm NRD còn: ";
        remain = MathUtils.MaxLong(ch.buffEndTime - TimeUtils.GetCurrentTimeMillis(), 0);
        text2 = TimeUtils.FormatDurationFull(remain);
        text2 = string.Concat(text, text2);
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        font.drawStringBorder(a, text2, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    sock = GameSocketClient.instanceAlt;
    if (sock != null && sock.isSocketConnected)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Kết Nối Server: ";
        text2 = guardDelay.ToString();
        text3 = " ms";
        text = string.Concat(text, text2, text3);
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (GameSocketClient.instance != null && GameSocketClient.instance.isSocketConnected)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Kết Nối Local: ";
        text2 = guardDelay.ToString();
        text3 = " ms";
        text = string.Concat(text, text2, text3);
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (isUsingProxy)
    {
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        mFont.tahoma_7_yellow.drawStringBorder(a, ProxyTunnelHelper.GetHudLabel(this), 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (AutoMapEngine.instance != null && AutoMapEngine.instance.targetMapId >= 0)
    {
        font = mFont.tahoma_7_yellow;
        text = "Đang Di Chuyển Đến: ";
        text = string.Concat(text, SafeMapName(AutoMapEngine.instance.targetMapId));
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        font.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    holder = AutoCombatModule.instance.boolSetting_jrf;
    if (holder.value)
    {
        font = mFont.tahoma_7_yellow;
        text = "Tự Đánh: On";
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        font.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (autoRevive)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Auto Hồi Sinh: On";
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    holder = ServerScr.instance.vecServer;
    if (holder.value)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Auto Nhặt: On";
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (companionEnabled)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Khóa: ";
        text2 = lockedCharId.ToString();
        text = string.Concat(text, text2);
        iVar10 = iVar10 + 10;
        local_18 = iVar10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (autoEnterNrd || coroutine_jpc != null)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Auto NRD: ";
        text2 = nrdX.ToString();
        text3 = "sk";
        text4 = nrdY.ToString();
        text = string.Concat(text, text2, text3, text4);
        iVar10 = local_18 + 10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    holder = AutoRecallSettings.instance.kb_jhd;
    if (holder.value)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Tự Động X7 HP: On";
        iVar10 = iVar10 + 10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (coroutine_joy != null)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Đang Chờ X7 HP";
        iVar10 = iVar10 + 10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (coroutine_jox != null)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Đang Đi Hồi Chiêu";
        iVar10 = iVar10 + 10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    holder = AutoCombatModule.instance.flagAntiShockDamage;
    if (holder.value)
    {
        font = mFont.tahoma_7_yellow;
        text = "Anti Bom: ";
        text2 = NinjaUtil.getDate2(AutoCombatModule.instance.antiShockDamageThreshold.value);
        text3 = " HP";
        text2 = string.Concat(text, text2, text3);
        iVar10 = iVar10 + 10;
        font.drawStringBorder(a, text2, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (autoLastHit)
    {
        fontB = mFont.tahoma_7_yellow;
        text = "Dctt Kame Mục Tiêu Dưới: ";
        text2 = NinjaUtil.getDate2(hpLimit);
        text3 = " HP";
        text = string.Concat(text, text2, text3);
        iVar10 = iVar10 + 10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    holder = AutoMapEngine.instance.kb_jfa;
    if (holder.value)
    {
        font = mFont.tahoma_7_yellow;
        text = "Đã Khóa Đổi Map";
        iVar10 = iVar10 + 10;
        font.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    if (AutoSkhModule.instance.isActive)
    {
        fontB = mFont.tahoma_7_yellow;
        text = string.Concat("Auto SKH [", AutoSkhModule.instance.fsmState, "]: ", AutoSkhModule.instance.statusText);
        iVar10 = iVar10 + 10;
        fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    string maintHud = MaintenanceGuard.GetInWorldHudLine();
    if (!string.IsNullOrEmpty(maintHud))
    {
        iVar10 = iVar10 + 10;
        mFont.tahoma_7_yellow.drawStringBorder(a, maintHud, 0x14, iVar10, 0, mFont.tahoma_7_grey);
    }
    holder = AutoDailyTaskModule.instance.flagEnabled;
    if (holder.value)
    {
        quest = AutoDailyTaskModule.instance.currentQuest;
        if (quest != null)
        {
            fontB = mFont.tahoma_7_white;
            text = string.Concat(new string[] { "Task: ", quest.questText, " (", NinjaUtil.getDate2(quest.curCount), "/", NinjaUtil.getDate2(quest.needCount), ")" });
            iVar10 = iVar10 + 10;
            fontB.drawStringBorder(a, text, 0x14, iVar10, 0, mFont.tahoma_7_grey);
        }
    }
    holder = AutoPetModule.instance != null ? AutoPetModule.instance.flagShowPetInfo : null;
    mainCh = Char.GetMainChar();
    int debuffY = iVar10 + 80;
    if (holder != null && holder.value && mainCh != null)
    {
        int ownerId = Char.GetChar() != null ? Char.GetChar().cID : 0;
        debuffY = PetPowerRateTracker.DrawPetHud(a, mainCh, ownerId, iVar10);
    }
    DrawDebuffTimers(a, 0x14, debuffY);
    return;
}


// RVA: 0x193760 Offset: 0x192360 VA: 0x10193760
public void ClearAllData() {
    jlItems.Clear();
    charsById.Clear();
}

// RVA: 0x18A670 Offset: 0x189270 VA: 0x1018A670
public void Update() {
    Char me = Char.GetChar();
    if (me != null)
    {
        me.baseSpeed = moveSpeed;
    }
    AutoFusionModule.instance.OnUpdate();
    AutoBeanSettings.instance.Update();
    AutoCombatModule.instance.Update();
    ServerScr.instance.updateKey();
    AutoSkhModule.instance.Update();
    MaintenanceGuard.TickMainThread();
    SkinModModule.instance.Update();
    if (GameSocketClient.instance != null)
    {
        GameSocketClient.instance.TickAutoReconnect();
    }
    if (GameSocketClient.instanceAlt != null)
    {
        GameSocketClient.instanceAlt.TickAutoReconnect();
    }
    TickMeetupAndFollow();
    TickSocketTelemetry();
}

// RVA: 0x192B70 Offset: 0x191770 VA: 0x10192B70
public void OpenMenu() {
  if (GlassUiTheme.CompactMenu) { GlassAutoMenu.instance.Toggle(); return; }
  GameCanvas.menu.OpenMenu(BuildAutoMenu(), 0);
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public void stopAutoCrackBall() {
  return;
}

// RVA: 0x192BE0 Offset: 0x1917E0 VA: 0x10192BE0
public void LoadGreetingConfig() {
    sessionStartTime = TimeUtils.GetCurrentTimeMillis();
    AutoSettingsPersistHelper.SafeReload(() => { PetPowerRateTracker.Reset(); Char c = Char.GetChar(); TrainSessionTracker.Shared.OnWorldEnter(c != null ? c.cID : 0, sessionStartTime); });
    AutoSettingsPersistHelper.SafeReload(() => AutoMapEngine.instance.rebuildDynamicSteps());
    AutoSettingsPersistHelper.SafeReload(() => FpsSettingsModule.instance.ApplyFps());
    AutoSettingsPersistHelper.SafeReload(() => AutoFusionModule.instance.RefreshSettings());
    AutoSettingsPersistHelper.SafeReload(() => AutoBeanSettings.instance.loadSavedSettings());
    AutoSettingsPersistHelper.SafeReload(() => AutoChatModule.instance.SendPublicChat());
    AutoSettingsPersistHelper.SafeReload(() => AutoItemModule.instance.Reload());
    AutoSettingsPersistHelper.SafeReload(() => AutoStatUpSettings.instance.reloadSavedSettings());
    AutoSettingsPersistHelper.SafeReload(() => AutoCombatModule.instance.SaveStunLists());
    AutoSettingsPersistHelper.SafeReload(() => ServerScr.instance.sort());
    AutoSettingsPersistHelper.SafeReload(() => AutoPetModule.instance.ReloadSavedSettings());
    AutoSettingsPersistHelper.SafeReload(() => AutoTrainModule.instance.RefreshTrainState());
    AutoSettingsPersistHelper.SafeReload(() => AutoSettingsPersistHelper.LoadSelectedSkills(false));
    AutoSettingsPersistHelper.SafeReload(() => GraphicsSettingsModule.instance.ReloadAndApply());
    AutoSettingsPersistHelper.SafeReload(() => AutoCaptchaModule.instance.Init());
    AutoSettingsPersistHelper.SafeReload(() => ZoneInfoModule.instance.PersistSettings());
    AutoSettingsPersistHelper.SafeReload(() => AutoAttackCharModule.instance.Start());
    AutoSettingsPersistHelper.SafeReload(() => GameSocketClient.instance.Disconnect());
    AutoSettingsPersistHelper.SafeReload(() => GameSocketClient.instanceAlt.Disconnect());
    AutoSettingsPersistHelper.SafeReload(() => BossNotificationModule.instance.Init());
    AutoSettingsPersistHelper.SafeReload(() => SkinModModule.instance.PersistSettings());
    AutoSettingsPersistHelper.SafeReload(() => AutoCloseModule.instance.Refresh());
    AutoSettingsPersistHelper.SafeReload(() => AutoRecallSettings.instance.loadSavedSettings());
    PingMonitor.instance.ping = 0;
    DelayTimerManager.instance.ScheduleTimer(PingMonitor.pingTimerKey, 3000f, new Action(PingMonitor.instance.sendPing));
    DelayTimerManager.instance.StopAll();
    GameScr.getNpcTask().showScrollingAnnouncement(string.Concat("Chào ", licenseName, ", MOD X - H TEAM chúc bạn chơi game vui vẻ!!!"));
    if (!isPcPlatform)
    {
        return;
    }
    try
    {
        string blockedRaw = CrossProcessFileIo.ReadTextSafe("Data\\blocked_domains.ini");
        if (!string.IsNullOrEmpty(blockedRaw))
        {
            string[] parts = blockedRaw.Split('|');
            for (int i = 0; i < parts.Length; i++)
            {
                if (!string.IsNullOrEmpty(parts[i]))
                {
                    stringSet_jos.Add(parts[i]);
                }
            }
        }
    }
    catch (Exception)
    {
    }
}

// RVA: 0x1946A0 Offset: 0x1932A0 VA: 0x101946A0
public int getMapSymbol() {
    char c = (char)((TileMap.mapID != 0x5a ? 1 : 0) + '\"');
    if (TileMap.mapID == 0x59)
    {
        c = '!';
    }
    if (TileMap.mapID == 0x58)
    {
        c = ' ';
    }
    if (TileMap.mapID == 0x57)
    {
        c = '\x1f';
    }
    if (TileMap.mapID == 0x56)
    {
        c = '\x1e';
    }
    if (TileMap.mapID == 0x55)
    {
        c = '$';
    }
    return c;
}

// RVA: 0x18A520 Offset: 0x189120 VA: 0x1018A520
public void Sale(long quantity) {
    try
    {
        Message message = new Message((sbyte)-125);
        message.dos.WriteByteValue(1);
        message.dos.writeUTF(quantity.ToString());
        Socks5Session.GetInstance().SendMessageQueued(message);
    }
    catch (Exception)
    {
    }
}

// RVA: 0x199E00 Offset: 0x198A00 VA: 0x10199E00
public void CheckLoginThread() {
    // Open-source edition: local-only, no remote login check.
}

// RVA: 0x19B260 Offset: 0x199E60 VA: 0x1019B260
public void RegisterBombEntry(BombingCharEntry a) {
    try
    {
        bombEntriesById.Remove(a.charId);
        bombEntriesById.Add(a.charId, a);
    }
    catch (Exception)
    {
    }
}

// RVA: 0x194900 Offset: 0x193500 VA: 0x10194900
public void ClampStep(int a, int b) {
    TopNotifyBanner.Stop();
    if (GameCanvas.menu.menuItems != null)
    {
        GameCanvas.menu.menuSelectedItem = MathUtils.min(GameCanvas.menu.menuItems.Size(), b);
    }
    GameCanvas.panel.cp = null;
    Char.chatPopup = null;
    if (GameCanvas.panel2 != null && GameCanvas.panel2.cp != null)
    {
        GameCanvas.panel2.cp = null;
    }
    GameCanvas.menu.showMenu = false;
    Service.GetInstance().confirmMenu((short)a, (sbyte)b);
}

// RVA: 0x19B360 Offset: 0x199F60 VA: 0x1019B360
public void RefreshCharEntry(Char a) {
    try
    {
        if (!bombEntriesById.ContainsKey(a.cID))
        {
            return;
        }
        BombingCharEntry entry = bombEntriesById[a.cID];
        entry.targetChar = a;
        AutoPetModule.instance.CheckPetState(a, Char.GetChar());
    }
    catch (Exception)
    {
    }
}

// RVA: 0x194200 Offset: 0x192E00 VA: 0x10194200
public void ConnectWithData(ITextListener a, string b, string c, int d, object e) {
    bh_jon.strChat = b;
    bh_jon.tfChat.hintText = c;
    bh_jon.tfChat.keyPressedAny(d);
    bh_jon.left.caption = mResources.OK;
    bh_jon.right.caption = mResources.CLOSE;
    bh_jon.object_gbg = e;
    bh_jon.startChat2(a, string.Empty);
}

// RVA: 0x18FE60 Offset: 0x18EA60 VA: 0x1018FE60
public void HandleMenuCommand(int a) {
    Skill skill = null;
    InfoMe msgMgr = null;
    string msgText = null;
    string statusText = null;
    BoolHolder slotHolder = null;
    object slot4Recv = null;
    Item foundItem = null;
    int scanIdx = 0;
    Char scanChar = null;
    Mob scanMob = null;
    if (a < 0x30)
    {
        if (a == -0x19)
        {
            goto LAB_10191aeb;
        }
        switch (a)
        {
            case 0x27:
            {
                Char me27 = Char.GetChar();
                if (me27 == null)
                {
                    return;
                }
                skill = me27.myskill;
                if (skill == null)
                {
                    return;
                }
                goto PostSkillPanel;
            }
            case 0x2c:
            {
                
                skill = AutoCombatModule.instance.GetSkillByIndex(0x13);
                if (skill == null)
                {
                    return;
                }
                goto PostSkillPanel;
            }
            case 0x2d:
            {
                AutoItemModule itemModule2d = AutoItemModule.instance;
                if (itemModule2d != null)
                {
                    itemModule2d.UseItem(0);
                    return;
                }
                return;
            }
            case 0x2e:
            {
                slot4Recv = AutoTrainModule.instance;
                goto LAB_1019076a;
            }
            case 0x2f:
            {
                if (AutoMapEngine.instance != null)
                {
                    AutoMapEngine.instance.Close();
                    if (AutoBossModule.instance != null)
                    {
                        if (AutoBossModule.instance.isRunning)
                        {
                            AutoBossModule.instance.perform(5, null);
                        }
                        DelayTimerManager mgr2f = DelayTimerManager.instance;
                        if (mgr2f != null)
                        {
                            if (mgr2f.HasTimer(timerScanBooks))
                            {
                                DelayTimerManager mgr2fB = DelayTimerManager.instance;
                                
                                mgr2fB.RemoveTimer(timerScanBooks);
                            }
                            stunTargetsActive = false;
                            DelayTimerManager mgr2fC = DelayTimerManager.instance;
                            if (mgr2fC != null)
                            {
                                if (!mgr2fC.HasTimer(timerStunTargets))
                                {
                                    return;
                                }
                                DelayTimerManager mgr2fD = DelayTimerManager.instance;
                                if (mgr2fD != null)
                                {
                                    mgr2fD.RemoveTimer(timerStunTargets);
                                    return;
                                }
                            }
                        }
                    }
                }
                return;
            }
            default:
            {
                return;
            }
        }
    PostSkillPanel:
        if (skill != null && skill.template != null && skill.template.icon_ner != null)
        {
            skill.template.icon_ner.OnChanged();
            if (AutoCombatModule.instance != null)
            {
                AutoCombatModule.instance.perform(2, null);
                return;
            }
        }
        return;
    }
    if (a == 0x3b)
    {
        if (AutoRecallSettings.instance != null)
        {
            AutoRecallSettings.instance.UpdTouch_NewUI();
        }
        return;
    }
    if (a == 0x3d)
    {
        goto LAB_10191aeb;
    }
    switch (a)
    {
        case 0x61:
        {
            
            AutoCombatModule.instance.boolSetting_jrf.OnChanged();
            msgMgr = GameScr.ds_hvx;
            msgText = "Tự Đánh\n";
            slotHolder = AutoCombatModule.instance.boolSetting_jrf;
            goto LAB_10190086;
        }
        case 0x62:
        {
            if (!autoUpgradeRunning)
            {
                Service svc62 = Service.GetInstance();
                if (svc62 != null)
                {
                    svc62.addFriendById(0, -1);
                }
                return;
            }
            autoUpgradeRunning = false;
            msgMgr = GameScr.ds_hvx;
            msgText = "Đã Dừng Auto!";
            goto LAB_101900eb;
        }
        case 99:
        {
            Char me99 = Char.GetChar();
            if (me99 == null || me99.arrItemBag == null)
            {
                return;
            }
            Item[] bag99 = me99.arrItemBag;
            
            uint u99 = 0;
            while (true)
            {
                if (bag99.Length <= (int)u99)
                {
                    return;
                }
                
                Item item99 = bag99[u99];
                if (item99 != null && item99.template != null)
                {
                    
                    if (item99.template.id == 0xc1 || item99.template.id == 0xc2)
                    {
                        Service svc99 = Service.GetInstance();
                        
                        svc99.useItem(0, 1, (sbyte)item99.indexUI, -1);
                        return;
                    }
                }
                u99++;
            }
        }
        case 100:
        {
            Char me100 = Char.GetChar();
            if (me100 == null)
            {
                return;
            }
            Skill skill100 = me100.myskill;
            if (skill100 == null)
            {
                return;
            }
            if (skill100.template != null && skill100.template.icon_net != null)
            {
                skill100.template.icon_net.OnChanged();
                if (GameScr.ds_hvx != null)
                {
                    if (!skill100.template.icon_net.value)
                    {
                        GameScr.ds_hvx.HandleSystemMessage(string.Concat("Đã Bỏ Đóng Băng\n", skill100.template.name), 0);
                        return;
                    }
                    GameScr.ds_hvx.HandleSystemMessage(string.Concat("Đóng Băng\n", skill100.template.name), 0);
                }
            }
            return;
        }
        case 0x65:
        {
            bool was65 = autoRevive;
            autoRevive = !was65;
            if (!was65)
            {
                DelayTimerManager mgr65 = DelayTimerManager.instance;
                Action act65 = HkActionCache.action92_0;
                if (act65 == null)
                {
                    act65 = new Action(HkActionCache.instance.Invoke);
                    HkActionCache.action92_0 = act65;
                }
                
                mgr65.ScheduleTimer(timerAutoRevive, 100f, act65);
            }
            else
            {
                DelayTimerManager mgr65b = DelayTimerManager.instance;
                
                mgr65b.RemoveTimer(timerAutoRevive);
            }
            msgMgr = GameScr.ds_hvx;
            msgText = "Auto Hồi Sinh\n";
            if (!autoRevive)
            {
                goto LAB_101900c6;
            }
            statusText = "[Status: ON]";
            goto LAB_101900dc;
        }
        case 0x66:
        {
            if (AutoFusionModule.instance != null)
            {
                AutoFusionModule.instance.DoFusion();
            }
            return;
        }
        case 0x67:
        {
            if (IsAutoActive())
            {
                Service svc67 = Service.GetInstance();
                if (svc67 != null)
                {
                    svc67.requestItemInfo(TileMap.zoneID, -1);
                }
                return;
            }
            Char me67 = Char.GetChar();
            
            if (me67.charFocus == null)
            {
                msgMgr = GameScr.ds_hvx;
                msgText = "Bạn Chưa Chọn Mục Tiêu!";
            }
            else
            {
                Service svc67b = Service.GetInstance();
                Char me67b = Char.GetChar();
                
                svc67b.giaodich(0, me67b.charFocus.cID, -1, -1);
                msgMgr = GameScr.ds_hvx;
                msgText = "Đã Gửi Lời Mời Giao Dịch Đến ";
                Char me67c = Char.GetChar();
                
                msgText = string.Concat(msgText, me67c.charFocus.GetIdText());
            }
            goto LAB_101900eb;
        }
        case 0x68:
        {
            if (IsAutoActive())
            {
                if (coroutine_joy != null)
                {
                    return;
                }
                if (AutoRecallSettings.instance != null && AutoRecallSettings.instance.kb_jhn != null && Main.main != null)
                {
                    if (!AutoRecallSettings.instance.kb_jhn.value)
                    {
                        HkBlackDragonBallCoroutine routine68 = new HkBlackDragonBallCoroutine(0);
                        routine68.owner = this;
                        coroutine_joy = Main.main.StartCoroutine(routine68);
                        return;
                    }
                    else
                    {
                        AutoControllerTimedWaitIterator routine68b = new AutoControllerTimedWaitIterator(0);
                        routine68b.owner = this;
                        coroutine_joy = Main.main.StartCoroutine(routine68b);
                        return;
                    }
                }
                return;
            }
            
            slot4Recv = AutoMapEngine.instance != null ? AutoMapEngine.instance.kb_jfa : null;
            goto LAB_1019076a;
        }
        case 0x69:
        {
            bool was69 = companionEnabled;
            companionEnabled = !was69;
            if (!was69)
            {
                Char me69 = Char.GetChar();
                if (me69 == null)
                {
                    companionEnabled = false;
                    return;
                }
                if (me69.charFocus == null)
                {
                    string[] names69 = lockCharInputPrompts;
                    companionEnabled = false;
                    if (names69 != null && names69.Length > 0 && bh_jon != null)
                    {
                        string first69 = names69[0];
                        bh_jon.strChat = first69;
                        bh_jon.tfChat.hintText = first69;
                        bh_jon.tfChat.keyPressedAny(TField.TYPE_NUMERIC);
                        bh_jon.left.caption = mResources.OK;
                        bh_jon.right.caption = mResources.CLOSE;
                        bh_jon.object_gbg = null;
                        bh_jon.startChat2(this, string.Empty);
                        ToggleCompanion();
                    }
                    return;
                }
                Char me69b = Char.GetChar();
                
                lockedCharId = me69b.charFocus.cID;
                msgMgr = GameScr.ds_hvx;
                msgText = "Đã Khóa: ";
                Char me69c = Char.GetChar();
                
                msgText = string.Concat(msgText, me69c.charFocus.currStrLevel);
            }
            else
            {
                msgMgr = GameScr.ds_hvx;
                msgText = "Khóa Mục Tiêu\n[OFF]";
            }
            if (msgMgr != null)
            {
                msgMgr.HandleSystemMessage(msgText, 0);
                ToggleCompanion();
            }
            return;
        }
        case 0x6a:
        {
            if (AutoMapEngine.instance != null)
            {
                AutoMapEngine.instance.moveToMapEdge(0);
            }
            return;
        }
        case 0x6b:
        {
            if (AutoMapEngine.instance != null)
            {
                AutoMapEngine.instance.moveToMapEdge(2);
            }
            return;
        }
        case 0x6c:
        {
            if (AutoMapEngine.instance != null)
            {
                AutoMapEngine.instance.moveToMapEdge(1);
            }
            return;
        }
        case 0x6d:
        {
            MainGameScreen.autoChangeMapPending = true;
            Service svc6d = Service.GetInstance();
            if (svc6d != null)
            {
                svc6d.requestChangeMap();
            }
            return;
        }
        case 0x6e:
        {
            if (!IsAutoActive())
            {
                slot4Recv = ServerScr.instance;
                goto LAB_1019076a;
            }
            ServerScr pickup6e = ServerScr.instance;
            
            pickup6e.vecServer.OnChanged();
            msgMgr = GameScr.ds_hvx;
            msgText = "Auto Nhặt\n";
            slotHolder = pickup6e.vecServer;
            goto LAB_10190086;
        }
        case 0x6f:
        {
            if (TileMap.mapID == 5)
            {
                perform(3, null);
                return;
            }
            if (IsAutoActive())
            {
                
                slot4Recv = AutoCombatModule.instance.flagAntiShockDamage;
                goto LAB_1019076a;
            }
            if (coroutine_jpc != null)
            {
                if (Main.main != null)
                {
                    Main.main.StopCoroutine(coroutine_jpc);
                }
                coroutine_jpc = null;
                if (AutoMapEngine.instance != null)
                {
                    AutoMapEngine.instance.pathfindAllowed = false;
                }
                return;
            }
            if (nrdX != 0)
            {
                bool was6f = autoEnterNrd;
                nrdEnterPending = true;
                autoEnterNrd = !was6f;
                if (!was6f)
                {
                    DelayTimerManager mgr6f = DelayTimerManager.instance;
                    
                    mgr6f.ScheduleTimer(timerAutoEnterNrd, 100f, new Action(TickAutoEnterNrd));
                }
                else
                {
                    DelayTimerManager mgr6f2 = DelayTimerManager.instance;
                    
                    mgr6f2.RemoveTimer(timerAutoEnterNrd);
                }
                msgMgr = GameScr.ds_hvx;
                msgText = "Auto Vào NRD\n";
                if (!autoEnterNrd)
                {
                    goto LAB_10190efe;
                }
                goto LAB_10190ee0;
            }
            msgMgr = GameScr.ds_hvx;
            msgText = "Bạn Chưa Cài Map Ngọc Rồng Đen!";
            goto LAB_101900eb;
        }
        case 0x70:
        {
            
            if (GameSocketClient.instance == null || !GameSocketClient.instance.isSocketConnected)
            {
                GameSocketClient alt70 = GameSocketClient.instanceAlt;
                
                if (alt70 == null || !alt70.isSocketConnected)
                {
                    if (GameSocketClient.instance != null && !GameSocketClient.instance.isSocketConnected)
                    {
                        GameSocketClient.instance.OnDisconnected();
                    }
                    return;
                }
            }
            GameSocketClient alt70b = GameSocketClient.instanceAlt;
            if (alt70b != null)
            {
                alt70b.WaitLoop();
            }
            if (GameSocketClient.instance != null)
            {
                GameSocketClient.instance.WaitLoop();
            }
            msgMgr = GameScr.ds_hvx;
            msgText = "Đã Ngắt Kết Nối";
            goto LAB_101900eb;
        }
        case 0x73:
        {
            Char c73 = Char.GetChar();
            if (c73 == null)
            {
                return;
            }
            c73.mobFocus = null;
            c73.itemFocus = null;
            c73.npcFocus = null;
            if (!IsAutoActive())
            {
                scanIdx = 0;
                while (GameScr.ll_hpz != null)
                {
                    
                    if (GameScr.ll_hpz.Size() <= scanIdx)
                    {
                        scanIdx = 0;
                        goto LAB_101913f0;
                    }
                    
                    object elem73 = GameScr.ll_hpz.Get(scanIdx);
                    if (elem73 == null)
                    {
                        scanIdx++;
                        continue;
                    }
                    scanChar = (Char)elem73;
                    
                    if (!string.IsNullOrEmpty(scanChar.currStrLevel) && scanChar.hasRedName)
                    {
                        Char cur73 = Char.GetChar();
                        if (cur73 == null)
                        {
                            return;
                        }
                        if (cur73.charFocus == null)
                        {
                            goto LAB_101913aa;
                        }
                        if (cur73.charFocus.currStrLevel != scanChar.currStrLevel)
                        {
                            goto LAB_101913aa;
                        }
                    }
                    scanIdx++;
                }
                scanIdx = 0;
                goto LAB_101913f0;
            }
            scanIdx = 0;
            while (GameScr.ll_hpz != null)
            {
                
                if (GameScr.ll_hpz.Size() <= scanIdx)
                {
                    return;
                }
                
                object elem73t = GameScr.ll_hpz.Get(scanIdx);
                if (elem73t == null)
                {
                    scanIdx++;
                    continue;
                }
                Char trade73 = (Char)elem73t;
                if (trade73.isUseSkillSpec())
                {
                    Char me73t = Char.GetChar();
                    if (me73t != null)
                    {
                        me73t.charFocus = trade73;
                        return;
                    }
                    return;
                }
                scanIdx++;
            }
            return;
        }
        case 0x74:
        {
            Char me74 = Char.GetChar();
            if (me74 == null || me74.arrItemBag == null)
            {
                return;
            }
            Item[] bag74 = me74.arrItemBag;
            uint u74 = 0;
            while (true)
            {
                if (bag74.Length <= (int)u74)
                {
                    return;
                }
                Item item74 = bag74[u74];
                if (item74 != null && item74.template != null)
                {
                    if (item74.template.id == 0x209)
                    {
                        foundItem = item74;
                        goto LAB_10191749;
                    }
                }
                u74++;
            }
        }
        case 0x75:
        {
            if (coroutine_jox == null)
            {
                if (Main.main != null)
                {
                    HkAutoRecallCoroutine routine75 = new HkAutoRecallCoroutine(0);
                    routine75.owner = this;
                    routine75.setRecallingFlag = false;
                    coroutine_jox = Main.main.StartCoroutine(routine75);
                }
                return;
            }
            else
            {
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage("Đã Dừng Auto Hồi Chiêu", 0);
                }
                if (Main.main != null)
                {
                    Main.main.StopCoroutine(coroutine_jox);
                }
                coroutine_jox = null;
                if (AutoMapEngine.instance != null) AutoMapEngine.instance.isRecalling = false;
                return;
            }
        }
        case 0x76:
        {
            ShowNoTargetMessage();
            return;
        }
        case 0x77:
        {
            CaptureScreenshot();
            return;
        }
        case 0x78:
        {
            if (GlassUiTheme.CompactMenu) { GlassAutoMenu.instance.Toggle(); return; }
            Menu menu78 = GameCanvas.menu;
            MyVector vec78 = BuildAutoMenu();
            if (menu78 != null)
            {
                menu78.OpenMenu(vec78, 0);
            }
            return;
        }
        case 0x7a:
        {
            bool was7a = autoLastHit;
            autoLastHit = !was7a;
            if (!was7a)
            {
                DelayTimerManager mgr7a = DelayTimerManager.instance;
                
                mgr7a.ScheduleTimer(timerAutoLastHit, 100f, new Action(TickAutoLastHit));
            }
            else
            {
                DelayTimerManager mgr7a2 = DelayTimerManager.instance;
                
                mgr7a2.RemoveTimer(timerAutoLastHit);
                if (coroutine_jpu != null)
                {
                    
                    Main.main.StopCoroutine(coroutine_jpu);
                    coroutine_jpu = null;
                }
            }
            msgMgr = GameScr.ds_hvx;
            msgText = "Auto Last Hit\n";
            if (!autoLastHit)
            {
                goto LAB_10190efe;
            }
            goto LAB_10190ee0;
        }
        default:
        {
            return;
        }
    }
    LAB_10191aeb:
    AutoItemModule itemModuleTail = AutoItemModule.instance;
    if (itemModuleTail != null)
    {
        itemModuleTail.UseItem(1);
    }
    return;
    LAB_1019076a:
    if (slot4Recv == null)
    {
        return;
    }
    if (slot4Recv is BoolHolder)
    {
        ((BoolHolder)slot4Recv).OnChanged();
        return;
    }
    if (slot4Recv is AutoTrainModule)
    {
        ((AutoTrainModule)slot4Recv).UpdTouch_NewUI();
        return;
    }
    ((ServerScr)slot4Recv).UpdTouch_NewUI();
    return;
    LAB_10190086:
    
    if (!slotHolder.value)
    {
        goto LAB_101900c6;
    }
    statusText = "[Status: ON]";
    goto LAB_101900dc;
    LAB_101900c6:
    statusText = "[Status: OFF]";
    LAB_101900dc:
    msgText = string.Concat(msgText, statusText);
    goto LAB_101900eb;
    LAB_101900eb:
    if (msgMgr != null)
    {
        msgMgr.HandleSystemMessage(msgText, 0);
        return;
    }
    return;
    LAB_10190efe:
    statusText = "[Status: OFF]";
    msgText = string.Concat(msgText, statusText);
    if (msgMgr != null)
    {
        msgMgr.HandleSystemMessage(msgText, 0);
        return;
    }
    return;
    LAB_10190ee0:
    statusText = "[Status: ON]";
    msgText = string.Concat(msgText, statusText);
    if (msgMgr != null)
    {
        msgMgr.HandleSystemMessage(msgText, 0);
        return;
    }
    return;
    LAB_10191749:
    Service svcTail = Service.GetInstance();
    if (svcTail != null)
    {
        svcTail.useItem(0, 1, (sbyte)foundItem.indexUI, -1);
        return;
    }
    return;
    LAB_101913f0:
    if (GameScr.ll_hqd == null || GameScr.ll_hqd.Size() <= scanIdx)
    {
        return;
    }
    
    object elemTail = GameScr.ll_hqd.Get(scanIdx);
    if (elemTail == null)
    {
        scanIdx++;
        goto LAB_101913f0;
    }
    scanMob = (Mob)elemTail;
    if (scanMob.status != 0 && scanMob.status != 1 && scanMob.mp > 0 && !scanMob.isMobMe && (scanMob is NewBoss || scanMob is BachTuoc || scanMob is BigBoss || scanMob is BigBoss2))
    {
        goto LAB_10191510;
    }
    scanIdx++;
    goto LAB_101913f0;
    LAB_10191510:
    Char t510 = Char.GetChar();
    if (t510 != null)
    {
        t510.charFocus = null;
        t510.mobFocus = scanMob;
        return;
    }
    return;
    LAB_101913aa:
    Char t3aa = Char.GetChar();
    if (t3aa != null)
    {
        t3aa.charFocus = scanChar;
    }
    return;
}

// RVA: 0x19BB10 Offset: 0x19A710 VA: 0x1019BB10
public void ConvertCoordinates(int a, int b) {
    int bestDist = int.MaxValue;
    int bestX = a;
    int bestY = b;
    int dx = -200;
    int x = a - 200;
    while (true)
    {
        int candDist = bestDist;
        int candX = bestX;
        int candY = bestY;
        if (0x22 < x && x <= TileMap.mapPixelWidth - 0x23)
        {
            int yy = b - 0x3c;
            while (99 < yy)
            {
                if (!TileMap.hasTileFlag(x, yy - 1, 2))
                {
                    if (!TileMap.hasTileAtPixel(dx + a, yy - 1))
                    {
                        break;
                    }
                }
                yy = yy - 1;
            }
            int y2 = ComputeValueByPair(x, yy);
            bool accepted = false;
            if (!TileMap.hasTileFlag(x, y2 - 1, 2))
            {
                if ((TileMap.getTileTypeAtPixel(x + 0xb, y2 - 1) & 4) == 0)
                {
                    if ((TileMap.getTileTypeAtPixel(x - 0xb, y2 - 1) & 8) == 0)
                    {
                        candDist = (y2 - b) * (y2 - b) + dx * dx;
                        if (candDist <= bestDist)
                        {
                            candX = x;
                            candY = y2;
                            accepted = true;
                        }
                    }
                }
            }
            if (!accepted)
            {
                candDist = bestDist;
                candX = bestX;
                candY = bestY;
            }
        }
        bestX = candX;
        bestY = candY;
        bestDist = candDist;
        dx = dx + 1;
        x = x + 1;
        if (199 < dx)
        {
            ResetMovement(bestX, bestY);
            return;
        }
    }
}

// RVA: 0x193850 Offset: 0x192450 VA: 0x10193850
public void ResetMovement(int a, int b) {
    Service service;
  Char.GetChar().isSetPos = false;
  Char.GetChar().eProtect = null;
  Char.GetChar().currentMovePoint.removeAllElements();
  if (GameScr.autoCombatOn == false) {
    Char.GetChar().cx = a;
    Char.GetChar().cy = b;
    Service.GetInstance().petInfo();
    Char.GetChar().cx = a;
    Char.GetChar().cy = b + 1;
    Service.GetInstance().petInfo();
    Char.GetChar().cx = a;
    Char.GetChar().cy = b;
    service = Service.GetInstance();
  }
  else {
    Char.GetChar().cx = a;
    Char.GetChar().cy = b;
    service = Service.GetInstance();
  }
  service.petInfo();
  return;
}

// RVA: 0x1934D0 Offset: 0x1920D0 VA: 0x101934D0
public void UpdateTrackedChar(Char a) {
    ZoneInfoModule.instance.BuildZoneList();
    if (!string.IsNullOrEmpty(a.currStrLevel) && !a.nameFlagDollar && !a.nameFlagHash && a.currStrLevel != "Trọng tài")
    {
        try
        {
            charsById.Remove(a.cID);
            charsById.Add(a.cID, a);
        }
        catch (Exception)
        {
        }
        RefreshCharEntry(a);
    }
}

// RVA: 0x1947C0 Offset: 0x1933C0 VA: 0x101947C0
public void RunCommandWithArg(Command a, int b) {
  TopNotifyBanner.Stop();
  GameCanvas.menu.menuSelectedItem = b;
  GameCanvas.menu.showMenu = false;
  a.setType();
  return;
}

// RVA: 0x194E70 Offset: 0x193A70 VA: 0x10194E70
public void ActOnTarget(int a) {
    Char me = Char.GetChar();
    if (me == null || me.arrItemBag == null)
    {
        return;
    }
    Item[] bag = me.arrItemBag;
    int i = 0;
    while (i < bag.Length)
    {
        Item item = bag[i];
        if (item != null && item.template != null && item.template.id == a)
        {
            Service.GetInstance().useItem(0, 1, (sbyte)item.indexUI, -1);
            return;
        }
        i = i + 1;
    }
}

// RVA: 0x19B9C0 Offset: 0x19A5C0 VA: 0x1019B9C0
public IEnumerator RunTargetLoop(int a, int b, int c, bool d) {
    HkJoinCoroutine state = new HkJoinCoroutine(0);
    state.owner = this;
    state.targetMapId = a;
    state.targetZoneId = b;
    state.targetIndex = c;
    state.preserveEngineFlag = d;
    return state;
}

// RVA: 0x19BA40 Offset: 0x19A640 VA: 0x1019BA40
public IEnumerator RunStatusLoop() {
    HkGoHomeCoroutine state = new HkGoHomeCoroutine(0);
    state.owner = this;
    return state;
}

// RVA: 0x194C70 Offset: 0x193870 VA: 0x10194C70
public IEnumerator RunGuardLoop() {
    HkLoginCoroutine state = new HkLoginCoroutine(0);
    state.owner = this;
    return state;
}

// RVA: 0x19BAA0 Offset: 0x19A6A0 VA: 0x1019BAA0
public IEnumerator RunPositionLoop(int a, int b, int c) {
    HkRaiseLimitCoroutine state = new HkRaiseLimitCoroutine(0);
    state.owner = this;
    state.targetMapId = a;
    state.targetMenuIndex = b;
    state.currentLimit = c;
    return state;
}

// RVA: 0x1996E0 Offset: 0x1982E0 VA: 0x101996E0
public void ToggleCompanion() {
    if (!companionEnabled)
    {
        DelayTimerManager.instance.RemoveTimer(timerCompanion);
        return;
    }
    DelayTimerManager.instance.ScheduleTimer(timerCompanion, 100f, new Action(TickLockCharFocus));
}

// RVA: 0x199D70 Offset: 0x198970 VA: 0x10199D70
public void CheckKeyThread() {
    // Open-source edition: unlocked locally without license verification.
    isKeyVerified = true;
    throttleUpdates = false;
}

[CompilerGenerated]
// RVA: 0x19CB60 Offset: 0x19B760 VA: 0x1019CB60
private void TickLockCharFocus() {
    Char me = Char.GetChar();
    if (me == null || GameScr.ll_hpz == null)
    {
        return;
    }
    for (int i = 0; i < GameScr.ll_hpz.Size(); i++)
    {
        Char c = GameScr.ll_hpz.Get(i) as Char;
        if (c != null && !c.nameFlagHash && !c.nameFlagDollar && c.cID == lockedCharId)
        {
            me.mobFocus = null;
            me.npcFocus = null;
            me.itemFocus = null;
            me.charFocus = c;
            return;
        }
    }
}

// RVA: 0x194850 Offset: 0x193450 VA: 0x10194850
public void RunCommand(Command a) {
  TopNotifyBanner.Stop();
  Char.chatPopup = null;
  GameCanvas.menu.showMenu = false;
  a.setType();
  return;
}

// RVA: 0x193690 Offset: 0x192290 VA: 0x10193690
public void RemoveById(int a) {
    HkPredicateClosure139 closure = new HkPredicateClosure139();
    closure.charId = a;
    jlItems.RemoveAll(new Predicate<CharStatusPanel>(closure.Invoke));
    charsById.Remove(closure.charId);
}

// RVA: 0x18C630 Offset: 0x18B230 VA: 0x1018C630
public void LoadEncodedConfig() {
    MainGameScreen.InitStaticImages();
    AutoBackgroundModule.instance.StartDownload();
    try
    {
        string[] images;
        if (!Main.isResBase)
        {
            images = new string[] { EmbeddedPngImagesB.imageData1, EmbeddedPngImagesB.imageData2, EmbeddedPngImagesB.imageData3, EmbeddedPngImagesB.imageData4 };
        }
        else
        {
            images = new string[] { EmbeddedPngImagesA.imageData1, EmbeddedPngImagesA.imageData2, EmbeddedPngImagesA.imageData3, EmbeddedPngImagesA.imageData4 };
        }
        int zoomIdx = mGraphics.zoomLevel - 1;
        if (zoomIdx < 0) zoomIdx = 0;
        if (zoomIdx >= images.Length) zoomIdx = images.Length - 1;
        dl_jph = Image.FromBytes2(Convert.FromBase64String(images[zoomIdx]));
    }
    catch
    {
    }
    bh_jon = new ChatTextField();
    bh_jon.tfChat.y = GameCanvas.h - bh_jon.tfChat.height - 35;
    bh_jon.updateKey();
    isKeyVerified = true;
    throttleUpdates = false;
    if (!isPcPlatform)
    {
        MobileProxySettingsModule.instance.LoadSavedOnStartup();
    }
    // PC-only startup: ensure local Data directories exist, keep Data\version synced without quitting,
    // and optionally decode launcher CLI arguments (argv[10..12]). Works identically on standalone 0-arg launch.
    if (isPcPlatform)
    {
        try
        {
            Directory.CreateDirectory("Data\\Rms");
            Directory.CreateDirectory("Data\\Login");
            try
            {
                if (CrossProcessFileIo.ReadTextSafe("Data\\version") != version)
                {
                    CrossProcessFileIo.WriteTextAtomic("Data\\version", version);
                }
            }
            catch
            {
            }
            try
            {
                byte[] logoBytes = CrossProcessFileIo.ReadBytesSafe("Data\\LogoOption\\logo.png");
                if (logoBytes != null)
                {
                    customLogoImage = Image.FromBytes2(logoBytes);
                }
            }
            catch
            {
            }
            string[] args = Environment.GetCommandLineArgs();
            if (args.Length > 10 && args[10] != null)
            {
                string[] parts = ParseHexString(args[10].ToUpper()).Split('|');
                nrdId = int.Parse(parts[0]);
                username = parts[1];
                password = parts[2];
                selectedServer = int.Parse(parts[3]);
                try
                {
                    if (args.Length > 11 && args[11] != null)
                    {
                        string proxy = ParseHexString(args[11].ToUpper());
                        if (!string.IsNullOrEmpty(proxy) && proxy != "null")
                        {
                            jw_joj = new ProxyInfo(proxy);
                        }
                    }
                }
                catch
                {
                }
                try
                {
                    if (args.Length > 12 && args[12] != null)
                    {
                        string[] parts2 = ParseHexString(args[12].ToUpper()).Split('|');
                        licenseName = parts2[0];
                        if (parts2[1] == "-1")
                        {
                            for (int i = 0; i < 10; i++)
                            {
                                allowedServerIds.Add(i);
                            }
                        }
                        else
                        {
                            foreach (string s in parts2[1].Split('+'))
                            {
                                allowedServerIds.Add(int.Parse(s));
                            }
                        }
                        if (parts2.Length >= 4)
                        {
                            licenseKey = parts2[3];
                        }
                    }
                }
                catch
                {
                }
                lockFilePath = "Data\\Login\\" + GetServerKey();
                coroutine_jpb = Main.main.StartCoroutine(RunGuardLoop());
            }
            isKeyVerified = true;
            throttleUpdates = false;
        }
        catch (Exception)
        {
            isKeyVerified = true;
            throttleUpdates = false;
        }
    }
    if (allowedServerIds.Count == 0)
    {
        for (int i = 0; i < 10; i++)
        {
            allowedServerIds.Add(i);
        }
    }
}

// RVA: 0x18AAE0 Offset: 0x1896E0 VA: 0x1018AAE0
public AutoController() {
    toolName = "MODX_PC";
    licenseName = "MOD X";
    selectedServer = 5;
    allowedServerIds = new HashSet<int>();
    isKeyVerified = true;
    throttleUpdates = false;
    charsById = new Dictionary<int, Char>();
    bombEntriesById = new Dictionary<int, BombingCharEntry>();
    jlItems = new List<CharStatusPanel>();
    autoButtons = new List<AutoToggleButton>();
    stringSet_jos = new HashSet<string>();
    jlListEnabled = true;
    moveSpeed = 8;
    hpLimit = 5000000000L;
    lockCharInputPrompts = new string[] { "Nhập CharID Của Nhân Vật Cần Khóa", "charID" };
    skippedMobTemplateIds = new HashSet<int>();
    stringGrid_jqf = new string[][]
    {
        new string[] { "Hành tinh M-2", "Hành tinh Polaris", "Hành tinh Cretaceous", "Hành tinh Monmaasu", "Hành tinh Rudeeze", "Hành tinh Gelbo", "Hành tinh Tigere" },
        new string[] { "Planet M-2", "Planet Polaris", "Planet Cretaceous", "Planet Monmaasu", "Planet Rudeeze", "Planet Gelbo", "Planet Tigere" },
        new string[] { "Planet M-2", "Planet Polaris", "Planet Cretaceous", "Planet Monmaasu", "Planet Rudeeze", "Planet Gelbo", "Planet Tigere" }
    };
    stringSet_jqq = new HashSet<string>();
    isPcPlatform = Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer;
    if (!isPcPlatform)
    {
        selectedServer = 0;
        toolName = "MODX_IOS";
        if (Application.platform == RuntimePlatform.Android)
        {
            toolName = "MODX_APK";
        }
    }
    else
    {
        toolName = "MODX_PC";
    }
    autoButtons.Add(new AutoToggleButton(0x6a));
    autoButtons.Add(new AutoToggleButton(0x6b));
    autoButtons.Add(new AutoToggleButton(0x6c));
    autoButtons.Add(new AutoToggleButton(0x6d));
    autoButtons.Add(new AutoToggleButton(0x73));
    autoButtons.Add(new AutoToggleButton(0x76));
    autoButtons.Add(new AutoToggleButton(99));
    autoButtons.Add(new AutoToggleButton(0x61));
    autoButtons.Add(new AutoToggleButton(0x66));
    autoButtons.Add(new AutoToggleButton(0x65));
    autoButtons.Add(new AutoToggleButton(0x68));
    autoButtons.Add(new AutoToggleButton(0x67));
    autoButtons.Add(new AutoToggleButton(0x75));
    autoButtons.Add(new AutoToggleButton(0x6e));
    autoButtons.Add(new AutoToggleButton(0x69));
    autoButtons.Add(new AutoToggleButton(0x7a));
    autoButtons.Add(new AutoToggleButton(0x2d));
    autoButtons.Add(new AutoToggleButton(0x3d));
}

// RVA: 0x18A300 Offset: 0x188F00 VA: 0x1018A300
public void Close() {
    TrainSessionTracker.Shared.OnDisconnected();
    AutoDropManager.Shared.Reset();
    AutoTrainShopHelper.Shared.Reset();
    AutoPickupHelper.Shared.Reset();
    DelayTimerManager.instance.Method_Stop();
    AutoMapEngine.instance.Close();
    AutoItemModule.instance.Close();
    PingMonitor.instance.Close();
    Coroutine[] coroutines = AutoStatUpSettings.instance.coroutines;
    for (int i = 0; i < coroutines.Length; i++) {
        Coroutine coroutine = coroutines[i];
        if (coroutine != null) { Main.main.StopCoroutine(coroutine); }
    }
}

// RVA: 0x19BDA0 Offset: 0x19A9A0 VA: 0x1019BDA0
public void ScanBookItems() {
    Char me = Char.GetChar();
    if (me == null || me.arrItemBag == null)
    {
        DelayTimerManager.instance.StopTimer(timerScanBooks);
        return;
    }
    int[] counts = new int[2];
    Item[] bagItems = me.arrItemBag;
    for (int i = 0; i < bagItems.Length; i++)
    {
        Item item = bagItems[i];
        if (item != null && item.template != null)
        {
            if (item.template.id == 0x501)
            {
                counts[0] = counts[0] + item.quantity;
            }
            else if (item.template.id == 0x502)
            {
                counts[1] = counts[1] + item.quantity;
            }
        }
    }
    if (counts[1] != 0)
    {
        if (counts[0] < 9999)
        {
            Item[] bodyItems = me.arrItemBox;
            if (bodyItems != null)
            {
                for (int j = 0; j < bodyItems.Length; j++)
                {
                    Item bodyItem = bodyItems[j];
                    if (bodyItem != null && bodyItem.template != null)
                    {
                        if (bodyItem.template.id == 0x501)
                        {
                            if (counts[0] + bodyItem.quantity > 9998)
                            {
                                if (TileMap.mapID == me.planet + 0x15)
                                {
                                    for (int k = 0; k < bodyItems.Length; k++)
                                    {
                                        Item scanItem = bodyItems[k];
                                        if (scanItem != null && scanItem.template != null && scanItem.template.id == 0x501)
                                        {
                                            Service.GetInstance().SendTwoBytes(0, (sbyte)(k & 0xff));
                                            return;
                                        }
                                    }
                                    return;
                                }
                                AutoMapEngine.instance.goToMap(me.planet + 0x15);
                                return;
                            }
                            break;
                        }
                    }
                }
            }
        }
        else if (TileMap.mapID != 0x54)
        {
            AutoMapEngine.instance.goToMap(0x54);
            return;
        }
        else
        {
            Npc npc = GameScr.GetFont(0x15);
            if (npc != null)
            {
                if (GameCanvas.menu != null && GameCanvas.menu.showMenu)
                {
                    if (GameCanvas.menu.menuItems != null && GameCanvas.menu.menuItems.Size() != 0)
                    {
                        connectFailCount = 0;
                        for (int idx = 0; idx < GameCanvas.menu.menuItems.Size(); idx++)
                        {
                            Command cmd = GameCanvas.menu.menuItems.Get(idx) as Command;
                            if (cmd == null || string.IsNullOrEmpty(cmd.caption))
                            {
                                continue;
                            }
                            string lower = cmd.caption.ToLower();
                            if (((lower.Contains("sách") && lower.Contains("tuyệt kỹ")) || (lower.Contains("đóng thành") && lower.Contains("sách cũ"))) || lower.Contains("đồng ý"))
                            {
                                GameCanvas.menu.menuSelectedItem = idx;
                                TopNotifyBanner.Stop();
                                Char.chatPopup = null;
                                GameCanvas.menu.showMenu = false;
                                cmd.setType();
                                return;
                            }
                        }
                        GameCanvas.menu.menuItems.removeAllElements();
                        return;
                    }
                }
                connectFailCount = connectFailCount + 1;
                if (connectFailCount % 0xf != 0)
                {
                    return;
                }
                ResetMovement(npc.cx, npc.cy - 3);
                if (npc.template != null)
                {
                    Service.GetInstance().requestMapSelect(npc.template.npcTemplateId);
                }
                return;
            }
        }
    }
    DelayTimerManager.instance.StopTimer(timerScanBooks);
}

// RVA: 0x199A70 Offset: 0x198670 VA: 0x10199A70
public string EncryptText(string a, string b) {
    byte[] inputBytes = Encoding.UTF8.GetBytes(a);
    System.Security.Cryptography.TripleDESCryptoServiceProvider des = new System.Security.Cryptography.TripleDESCryptoServiceProvider();
    System.Security.Cryptography.MD5CryptoServiceProvider md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
    des.Key = md5.ComputeHash(Encoding.UTF8.GetBytes(b));
    des.Mode = System.Security.Cryptography.CipherMode.ECB;
    des.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
    System.Security.Cryptography.ICryptoTransform encryptor = des.CreateEncryptor();
    byte[] resultBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
    return Convert.ToBase64String(resultBytes, 0, resultBytes.Length);
}

// RVA: 0x18FA60 Offset: 0x18E660 VA: 0x1018FA60
public void InitSubModules() {
    AutoFusionModule.instance.OnUpdate();
    AutoBeanSettings.instance.onUpdate();
    AutoCoverModule.instance.StartCover();
    if (autoLastHit)
    {
        StartHoRoutine();
    }
}

// RVA: 0x1937E0 Offset: 0x1923E0 VA: 0x101937E0
public bool IsAutoActive() {
    return TileMap.mapID >= 0x55 && TileMap.mapID < 0x5c;
}

// RVA: 0x18D1E0 Offset: 0x18BDE0 VA: 0x1018D1E0
public string GetServerKey() {
    return username.Replace(".", "_") + "_sv" + selectedServer.ToString();
}

// RVA: 0x19BCE0 Offset: 0x19A8E0 VA: 0x1019BCE0
public int ComputeValueByPair(int a, int b) {
    if (!TileMap.hasTileFlag(a, b, 2))
    {
        int i = 0;
        while (true)
        {
            if (i > 0x1d)
            {
                return b;
            }
            i = i + 1;
            b = b + 0x18;
            if (TileMap.hasTileFlag(a, b, 2))
            {
                break;
            }
        }
        if (b != (b / 0x18) * 0x18)
        {
            b = (b / 0x18) * 0x18;
        }
    }
    return b;
}

// RVA: 0x18F3C0 Offset: 0x18DFC0 VA: 0x1018F3C0
private void DrawDebuffTimers(mGraphics a, int b, int c) {
    overlayX = b;
    overlayY = c;
    long now = TimeUtils.GetCurrentTimeMillis();
    int y = c;
    Char me = Char.GetChar();
    if (jlItems != null)
    {
        for (int i = 0; i < jlItems.Count; i++)
        {
            CharStatusPanel itemPanel = jlItems[i];
            if (itemPanel == null || itemPanel.character == null)
            {
                continue;
            }
            Char character = itemPanel.character;
            if (character.mobHold != null)
            {
                string text = "<color=red>(" + TimeUtils.FormatDurationFull(now - character.holdStartTime) + "s) </color>";
                text = text + "<color=yellow>" + character.currStrLevel + "</color>";
                if (me != null && character.mobHold.cID == me.cID)
                {
                    text = text + " <color=red>trói bạn</color>";
                }
                else
                {
                    text = text + " <color=red>trói</color>";
                    text = text + " <color=yellow>" + character.mobHold.currStrLevel + "</color>";
                }
                string cleaned = Regex.Replace(text, "<.*?>", "");
                mFont.tahoma_7_grey.drawString(a, cleaned, b, y + 1, 0);
                mFont.tahoma_7_yellow.drawString(a, text, b, y, 0);
                y = y + 10;
            }
        }
    }
    if (bombEntriesById == null || bombEntriesById.Count < 1)
    {
        return;
    }
    List<int> expiredKeys = new List<int>();
    long totalRemaining = 0;
    foreach (KeyValuePair<int, BombingCharEntry> pair in bombEntriesById)
    {
        BombingCharEntry entry = pair.Value;
        if (entry == null || entry.endTime <= now)
        {
            expiredKeys.Add(pair.Key);
        }
        else
        {
            entry.startTime = now;
            entry.y = y;
            entry.Draw(a);
            totalRemaining = totalRemaining + entry.GetRemainingSeconds();
            y = y + 10;
        }
    }
    if (AutoCombatModule.instance != null)
    {
        AutoCombatModule.instance.SetTimestamp(totalRemaining);
    }
    if (expiredKeys.Count > 0)
    {
        foreach (int key in expiredKeys)
        {
            bombEntriesById.Remove(key);
        }
    }
}

// RVA: 0x19A600 Offset: 0x199200 VA: 0x1019A600
public void RebuildEntries() {
    if (GameScr.platformType != 1)
    {
        return;
    }
    MyVector vec = TileMap.ll_nqu;
    if (vec == null)
    {
        return;
    }
    if (vec.Size() < 1)
    {
        foreach (AutoToggleButton button in autoButtons)
        {
            if (button.commandId == 0x6a)
            {
                button.label = "J";
            }
            else if (button.commandId == 0x6b)
            {
                button.label = "K";
            }
            else if (button.commandId == 0x6c)
            {
                button.label = "L";
            }
        }
        return;
    }
    string[] arr = new string[3];
    arr[0] = "";
    arr[1] = "";
    arr[2] = "";
    Waypoint best1 = null;
    for (int i = 0; i < vec.Size(); i++)
    {
        Waypoint el = (Waypoint)vec.Get(i);
        if (el.maxX < 100 && (best1 == null || best1.maxY < el.maxY))
        {
            best1 = el;
        }
    }
    if (best1 != null)
    {
        arr[0] = BuildDisplayText(best1);
    }
    Waypoint best2 = null;
    for (int j = 0; j < vec.Size(); j++)
    {
        Waypoint el = (Waypoint)vec.Get(j);
        if (TileMap.mapPixelWidth - 100 <= el.minX && (best2 == null || best2.maxY < el.maxY))
        {
            best2 = el;
        }
    }
    if (best2 != null)
    {
        arr[2] = BuildDisplayText(best2);
    }
    bool found = false;
    for (int k = 0; k < vec.Size(); k++)
    {
        Waypoint el = (Waypoint)vec.Get(k);
        if (el.minX < TileMap.mapPixelWidth - 100 && 100 < el.maxX)
        {
            arr[1] = BuildDisplayText(el);
            found = true;
            break;
        }
    }
    if (!found)
    {
        List<Waypoint> list = new List<Waypoint>();
        for (int m = 0; m < vec.Size(); m++)
        {
            Waypoint el = (Waypoint)vec.Get(m);
            if (TileMap.mapPixelWidth - 100 <= el.minX)
            {
                list.Add(el);
            }
        }
        if (list.Count < 2)
        {
            list.Clear();
            for (int n = 0; n < vec.Size(); n++)
            {
                Waypoint el = (Waypoint)vec.Get(n);
                if (el.maxX < 100)
                {
                    list.Add(el);
                }
            }
        }
        if (list.Count >= 2)
        {
            arr[1] = BuildDisplayText(list[list[0].maxY >= list[1].maxY ? 1 : 0]);
        }
    }
    foreach (AutoToggleButton button in autoButtons)
    {
        if (button.commandId == 0x6a)
        {
            button.label = string.IsNullOrEmpty(arr[0]) ? "J" : arr[0];
        }
        else if (button.commandId == 0x6b)
        {
            button.label = string.IsNullOrEmpty(arr[1]) ? "K" : arr[1];
        }
        else if (button.commandId == 0x6c)
        {
            button.label = string.IsNullOrEmpty(arr[2]) ? "L" : arr[2];
        }
    }
}

// RVA: 0x199800 Offset: 0x198400 VA: 0x10199800
public string DecryptText(string a, string b) {
    byte[] cipherBytes = Convert.FromBase64String(a);
    System.Security.Cryptography.TripleDESCryptoServiceProvider des = new System.Security.Cryptography.TripleDESCryptoServiceProvider();
    System.Security.Cryptography.MD5CryptoServiceProvider md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
    des.Key = md5.ComputeHash(Encoding.UTF8.GetBytes(b));
    des.Mode = System.Security.Cryptography.CipherMode.ECB;
    des.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
    System.Security.Cryptography.ICryptoTransform decryptor = des.CreateDecryptor();
    byte[] resultBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
    return Encoding.UTF8.GetString(resultBytes);
}

// RVA: 0x195E10 Offset: 0x194A10 VA: 0x10195E10
public bool IsAutoUsableItem(Item a) {
    if (a == null || a.template == null)
    {
        return false;
    }
    if (a.itemOption != null)
    {
        for (int i = 0; i < a.itemOption.Length; i++)
        {
            if (a.itemOption[i] != null && a.itemOption[i].optionTemplate != null && a.itemOption[i].optionTemplate.id == 0x6a)
            {
                return true;
            }
        }
    }
    ushort id = (ushort)a.template.id;
    if (id == 0x1c2 || id == 0x276 || id == 0x277 || id == 0x278 || id == 0x36e || id == 0x36f)
    {
        return true;
    }
    if ((short)id < 0x182)
    {
        return false;
    }
    return (short)id < 0x18b;
}

// RVA: 0x199470 Offset: 0x198070 VA: 0x10199470
private void StartHoRoutine() {
    Char me = Char.GetChar();
    if (me == null || me.planet != 0 || me.charFocus == null)
    {
        return;
    }
    if (!AutoCombatModule.instance.IsStunTarget(me.charFocus))
    {
        return;
    }
    Char target = me.charFocus;
    if (target == null || hpLimit < target.cHP || coroutine_jpu != null || Main.main == null)
    {
        return;
    }
    HkSkillCoroutine iterator = new HkSkillCoroutine(0);
    iterator.owner = this;
    coroutine_jpu = Main.main.StartCoroutine(iterator);
}

[CompilerGenerated]
// RVA: 0x19C680 Offset: 0x19B280 VA: 0x1019C680
private void TickAutoEnterNrd() {
    if (!autoEnterNrd)
    {
        return;
    }
    if (nrdEnterPending)
    {
        if (TileMap.mapID == 0x18 || TileMap.mapID == 0x19 || TileMap.mapID == 0x1a)
        {
            Service.GetInstance().requestMapSelect(0x1d);
            Service.GetInstance().confirmMenu(0x1d, 1);
            string[] arr = GameCanvas.panel != null ? GameCanvas.panel.stringArray_lzg : null;
            int langIdx = mResources.INDONESIA;
            if (arr != null && arr.Length > 6 && nrdX >= 1 && nrdX <= arr.Length &&
                stringGrid_jqf != null && langIdx >= 0 && langIdx < stringGrid_jqf.Length &&
                stringGrid_jqf[langIdx] != null && nrdX <= stringGrid_jqf[langIdx].Length)
            {
                string s1 = arr[nrdX - 1];
                string s2 = stringGrid_jqf[langIdx][nrdX - 1];
                if (s1 == s2)
                {
                    Service.GetInstance().setLockInventory(nrdX - 1);
                    nrdEnterPending = false;
                }
            }
        }
    }
    if (!IsAutoActive())
    {
        return;
    }
    AutoMapEngine engine = AutoMapEngine.instance;
    if (engine != null && engine.IsMapLoadingSafe())
    {
        return;
    }
    Service.GetInstance().requestItemInfo(nrdY, -1);
    nrdEnterPending = true;
    autoEnterNrd = false;
    DelayTimerManager.instance.StopTimer(timerAutoEnterNrd);
    return;
}

// RVA: 0x199E90 Offset: 0x198A90 VA: 0x10199E90
public void RegisterCommand(string a, ICommandHandler b, int c, object d) {
    ShowDialogClosure entry = new ShowDialogClosure();
    entry.dialogText = a;
    entry.screen = b;
    entry.dialogId = c;
    entry.object_jkq = d;
    MainThreadDispatcher.instance.Enqueue(new Action(entry.Invoke));
}

// RVA: 0x19C610 Offset: 0x19B210 VA: 0x1019C610
private IEnumerator RunRangeLoop(int a, int b) {
    HkUpgradeItemCoroutine iterator = new HkUpgradeItemCoroutine(0);
    iterator.owner = this;
    iterator.maxPowerRequire = a;
    iterator.menuIndex = b;
    return iterator;
}

// RVA: 0x199F90 Offset: 0x198B90 VA: 0x10199F90
public void PeekFirstEntry() {
    for (int i = 0; i < autoButtons.Count; i++)
    {
        AutoToggleButton entry = autoButtons[i];
        int code = entry.commandId;
        if (code == 0x2d)
        {
            entry.x = GameScr.skillBtnX - entry.width * 4 - 9;
            entry.y = GameCanvas.h - entry.height - 5;
        }
        else if (code == 0x3d)
        {
            entry.x = GameScr.skillBtnX + (entry.width + 2) * -3;
            entry.y = GameCanvas.h - entry.height - 5;
        }
        else
        {
            switch (code)
            {
                case 0x61:
                    entry.x = GameScr.padBtnRightX - entry.width + 5;
                    entry.y = GameScr.padBtnRightY - entry.height + 5;
                    break;
                case 99:
                    entry.x = GameCanvas.w - entry.width - 5;
                    entry.y = GameScr.padBtnMidY + entry.height * -2 - 3;
                    break;
                case 0x65:
                    entry.x = GameScr.padBtnRightX + entry.width / 2 + entry.width * -2 + 2;
                    entry.y = GameScr.padBtnRightY + entry.height * -3 + 1;
                    break;
                case 0x66:
                    entry.x = GameScr.padBtnRightX + entry.width * -2 + 2;
                    entry.y = GameScr.padBtnRightY + entry.height * -2 + 2;
                    break;
                case 0x67:
                    entry.x = GameScr.padBtnRightX + entry.width * -2 + 2;
                    entry.y = GameScr.padBtnRightY - entry.height + 5;
                    break;
                case 0x68:
                    entry.x = GameScr.padBtnRightX - entry.width + 5;
                    entry.y = GameScr.padBtnRightY + entry.height * -2 + 2;
                    break;
                case 0x6a:
                    entry.x = 0x14;
                    entry.y = GameScr.padBtnMidY - entry.height - 10;
                    break;
                case 0x6b:
                    entry.x = entry.width + 0x19;
                    entry.y = GameScr.padBtnMidY - entry.height - 10;
                    break;
                case 0x6c:
                    entry.x = entry.width * 2 + 0x1e;
                    entry.y = GameScr.padBtnMidY - entry.height - 10;
                    break;
                case 0x6d:
                    entry.x = GameCanvas.w - (entry.width * 2 + 8);
                    entry.y = GameScr.padBtnMidY + entry.height * -2 - 3;
                    break;
                case 0x6e:
                    entry.x = GameCanvas.w + entry.width * -3 - 8;
                    entry.y = GameScr.padBtnMidY - entry.height / 2 - entry.height;
                    break;
                case 0x70:
                    entry.x = GameScr.skillBtnX + entry.width * -2 - 3;
                    entry.y = GameCanvas.h - entry.height - 5;
                    break;
                case 0x73:
                    entry.x = GameCanvas.w - entry.width - 5;
                    entry.y = GameScr.padBtnMidY - entry.height;
                    break;
                case 0x75:
                    entry.x = GameScr.skillBtnX - entry.width;
                    entry.y = GameCanvas.h - entry.height - 5;
                    break;
                case 0x76:
                    entry.x = GameCanvas.w - (entry.width * 2 + 8);
                    entry.y = GameScr.padBtnMidY - entry.height;
                    break;
                default:
                    break;
            }
        }
    }
    int count = autoButtons.Count;
    int firstWidth = autoButtons[0].width;
    for (int idx = 7; idx < count; idx++)
    {
        autoButtons[idx].x = (autoButtons[idx].width + 5) * (idx - 7) + (GameCanvas.w - ((firstWidth + 5) * (count - 7) - 5)) / 2;
        autoButtons[idx].y = GameScr.skillBarY - autoButtons[idx].height - 5;
    }
    return;
}

// RVA: 0x191EF0 Offset: 0x190AF0 VA: 0x10191EF0
public MyVector BuildAutoMenu() {
    MyVector vec = new MyVector();
    bool active = IsAutoActive();
    if (active)
    {
        vec.Add(new Command("Ngọc Rồng\nSao Đen", this, 1, AutoRecallSettings.instance));
    }
    vec.Add(new Command("Auto Map", this, 1, AutoMapEngine.instance));
    vec.Add(new Command("Auto Skill", this, 1, AutoCombatModule.instance));
    vec.Add(new Command("Auto Train", this, 1, AutoTrainModule.instance));
    vec.Add(new Command("Auto Nhặt", this, 1, ServerScr.instance));
    vec.Add(new Command("Auto Item", this, 1, AutoItemModule.instance));
    vec.Add(new Command("Tàn Sát\nNgười", this, 1, AutoAttackCharModule.instance));
    vec.Add(new Command("Tự Đánh\nBoss", this, 1, AutoBossModule.instance));
    vec.Add(new Command("Thông Tin\nBoss", this, 1, BossNotificationModule.instance));
    if (!active)
    {
        vec.Add(new Command("Ngọc Rồng\nSao Đen", this, 1, AutoRecallSettings.instance));
    }
    vec.Add(new Command("Auto\nUp Đệ", this, 1, AutoPetModule.instance));
    vec.Add(new Command("Auto Chat", this, 1, AutoChatModule.instance));
    vec.Add(new Command("Auto\nHợp Thể", this, 1, AutoFusionModule.instance));
    vec.Add(new Command("Auto\nDi Chuyển", this, 1, AutoMoveSettings.instance));
    vec.Add(new Command("Auto Cộng\nChỉ Số", this, 1, AutoStatUpSettings.instance));
    vec.Add(new Command("Auto\nĐậu Thần", this, 1, AutoBeanSettings.instance));
    vec.Add(new Command(string.Concat("Auto Login\n", coroutine_jpb != null ? "[Status: ON]" : "[Status: OFF]"), this, 2, null));
    vec.Add(new Command("Tự Động\nTắt Game", this, 1, AutoCloseModule.instance));
    vec.Add(new Command("Auto\nNhiệm Vụ\nHàng Ngày", this, 1, AutoDailyTaskModule.instance));
    bool hasTimer = DelayTimerManager.instance.HasTimer(timerScanBooks);
    vec.Add(new Command(string.Concat("Auto Đóng\nSách Cũ\n", hasTimer ? "[Status: ON]" : "[Status: OFF]"), this, 0xc, null));
    string bgLabel;
    ICommandHandler bgHandler;
    int bgId;
    object bgObj;
    if (!isPcPlatform)
    {
        bgLabel = "Cài Đặt\nBackground";
        bgHandler = this;
        bgId = 1;
        bgObj = AutoBackgroundModule.instance;
    }
    else
    {
        bool bgOn = AutoBackgroundModule.instance.flagHideGameBackground.value;
        bgLabel = string.Concat("Loại Bỏ\nBackground\n", bgOn ? "[Status: ON]" : "[Status: OFF]");
        bgHandler = AutoBackgroundModule.instance;
        bgId = 3;
        bgObj = null;
    }
    vec.Add(new Command(bgLabel, bgHandler, bgId, bgObj));
    vec.Add(new Command("Mod\nSkin", this, 1, SkinModModule.instance));
    vec.Add(new Command("Cài Đặt\nHiển Thị", this, 1, ZoneInfoModule.instance));
    vec.Add(new Command("Cài Đặt\nMục Tiêu", this, 1, TargetSelector.instance));
    vec.Add(new Command("Cài Đặt\nFPS", this, 1, FpsSettingsModule.instance));
    vec.Add(new Command("Cài Đặt\nĐồ Họa", this, 1, GraphicsSettingsModule.instance));
    vec.Add(new Command(string.Concat("Hành Trang\n", GlassUiTheme.BagHorizontal ? "[Ngang]" : "[Dọc]"), this, 21, null));
    vec.Add(new Command(string.Concat("Menu Gọn\n", GlassUiTheme.CompactMenu ? "[Status: ON]" : "[Status: OFF]"), this, 20, null));
    vec.Add(new Command("Hướng Dẫn\nSử Dụng", this, 4, null));
    if (!isPcPlatform)
    {
        vec.Add(new Command("Cài Đặt\nProxy", this, 1, MobileProxySettingsModule.instance));
    }
    vec.Add(new Command("Thông Tin\nPhiên Bản", this, 10, null));
    return vec;
}

// RVA: 0x194370 Offset: 0x192F70 VA: 0x10194370
public void CaptureScreenshot() {
    if (isPcPlatform)
    {
        Char me = Char.GetChar();
        string rawName = me != null ? me.GetIdText() : "unknown";
        if (string.IsNullOrEmpty(rawName))
        {
            rawName = "unknown";
        }
        char[] invalid = System.IO.Path.GetInvalidFileNameChars();
        for (int i = 0; i < invalid.Length; i++)
        {
            rawName = rawName.Replace(invalid[i], '_');
        }
        string dir = string.Concat(System.IO.Directory.GetCurrentDirectory(), "\\CaptureScreen\\", rawName);
        if (!System.IO.Directory.Exists(dir))
        {
            System.IO.Directory.CreateDirectory(dir);
        }
        int n = 1;
        string path = string.Concat(dir, "\\MX", n.ToString(), ".png");
        while (System.IO.File.Exists(path))
        {
            n++;
            path = string.Concat(dir, "\\MX", n.ToString(), ".png");
        }
        ScreenCapture.CaptureScreenshot(path);
    }
}

// RVA: 0x193D50 Offset: 0x192950 VA: 0x10193D50
private void ShowNoTargetMessage() {
  if (Char.GetChar().charFocus != null) {
    TrackChar(Char.GetChar().charFocus);
    return;
  }
  if (Char.GetChar().itemFocus != null) {
    ResetMovement(Char.GetChar().itemFocus.x, Char.GetChar().itemFocus.y);
    return;
  }
  if (Char.GetChar().mobFocus != null) {
    ResetMovement(Char.GetChar().mobFocus.x, Char.GetChar().mobFocus.y);
    return;
  }
  if (Char.GetChar().npcFocus != null) {
    ResetMovement(Char.GetChar().npcFocus.cx, Char.GetChar().npcFocus.cy - 3);
    return;
  }
  GameScr.ds_hvx.HandleSystemMessage("Không Tìm Thấy Mục Tiêu", 0);
  return;
}

[CompilerGenerated]
// RVA: 0x19C9B0 Offset: 0x19B5B0 VA: 0x1019C9B0
private void TickAutoLastHit() {
    StartHoRoutine();
}

// RVA: 0x199BF0 Offset: 0x1987F0 VA: 0x10199BF0
public void GetDeviceFingerprint() {
    if (!string.IsNullOrEmpty(deviceId))
    {
        return;
    }
    string text = EncryptText(UnityEngine.SystemInfo.deviceUniqueIdentifier, ParseHexString("69757579656E"));
    System.Text.StringBuilder sb = new System.Text.StringBuilder();
    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(text);
    for (int i = 0; i < bytes.Length; i++)
    {
        sb.Append(bytes[i].ToString("X2"));
    }
    deviceId = sb.ToString();
}


[CompilerGenerated]
public sealed class HkJoinCoroutine : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
// Fields
private int state; // 0x8
private object current; // 0xC
public AutoController owner; // 0x10
public int targetIndex; // 0x14
public int targetZoneId; // 0x18
public int targetMapId; // 0x1C
public bool preserveEngineFlag; // 0x20
private int retryCount; // 0x24

// Methods

[DebuggerHidden]
// RVA: 0x1A3520 Offset: 0x1A2120 VA: 0x101A3520 Slot: 5
public void Dispose() {
  try {
  if ((state == -3) || ((uint)(state - 1) < 6)) {
    Reset();
  }
  } catch { Reset(); throw; }
  return;
}

// RVA: 0x1A35B0 Offset: 0x1A21B0 VA: 0x101A35B0
public void Reset() {
    AutoController ctrl = owner;
    state = -1;
    ctrl.coroutine_jpc = null;
    if (!preserveEngineFlag)
    {
        AutoMapEngine.instance.pathfindAllowed = false;
    }
}

[DebuggerHidden]
// RVA: 0x187A90 Offset: 0x186690 VA: 0x10187A90
public HkJoinCoroutine(int a) {
  state = a;
  return;
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 7 — IEnumerator.Current returns `current` (no backing field in the binary)
object IEnumerator.Current
{
    get { return current; }
}

[DebuggerHidden]
// VA: 0x10187BD0 Slot: 4 — IEnumerator<object>.Current returns `current`
object IEnumerator<object>.Current
{
    get { return current; }
}

// RVA: 0x1A2870 Offset: 0x1A1470 VA: 0x101A2870 Slot: 6
public bool MoveNext() {
    try {
    AutoController ctrl = owner;
    Service service;
    switch (state)
    {
        case 0:
            // Iterator-prologue store pinned by the binary (native 0x101a2936:
            // state=-1 immediately before state=-3; same pattern at case 0 of
            // every iterator MoveNext, e.g. 0x101a2110/0x101a5160).
            state = -1;
            state = -3;
            // Direct field stores pinned by the binary: native case 0 stores
            // targetIndex/targetZoneId to owner+0xC8/0xCC (AutoController.nrdX/
            // nrdY) with NO DLR callsite. This class is nested in AutoController
            // (binary hk.gz nested in hk), so it accesses the private fields
            // directly; the decompiler's dynamic was an invention.
            ctrl.nrdX = targetIndex;
            ctrl.nrdY = targetZoneId;
            break;
        case 1:
        case 5:
            state = -3;
            goto YieldHalf;
        case 2:
            state = -3;
            retryCount = 0;
            goto RetryCheck;
        case 3:
            state = -3;
            retryCount = retryCount + 1;
            goto RetryCheck;
        case 4:
            state = -3;
            goto ScreenCheck;
        case 6:
            state = -3;
            break;
        default:
            return false;
    }
    if (TileMap.mapID == targetMapId)
    {
        if (TileMap.zoneID == targetZoneId || targetZoneId == -1)
        {
            Reset();
            return false;
        }
    }
    Char chr = Char.GetChar();
    if (chr == null)
    {
        goto YieldHalf;
    }
    if (chr.meDead)
    {
        if (!ctrl.autoRevive)
        {
            service = Service.GetInstance();
            service.getQuayso();
        }
        goto YieldHalf;
    }
    if (TileMap.mapID == targetMapId)
    {
        if (TileMap.zoneID == targetZoneId || targetZoneId == -1)
        {
            goto YieldHalf;
        }
        service = Service.GetInstance();
        service.requestItemInfo(targetZoneId, -1);
        current = new UnityEngine.WaitForSecondsRealtime(0.5f);
        state = 1;
        return true;
    }
    if (TileMap.mapID != 0x18 && TileMap.mapID != 0x19 && TileMap.mapID != 0x1a)
    {
        if (AutoMapEngine.instance != null && AutoMapEngine.instance.IsMapLoadingSafe())
        {
            goto YieldHalf;
        }
        if (!preserveEngineFlag)
        {
            AutoMapEngine.instance.pathfindAllowed = true;
        }
        AutoMapEngine engine = AutoMapEngine.instance;
        Char chr2 = Char.GetChar();
        engine.goToMap(chr2.planet + 0x18);
        goto YieldHalf;
    }
    Npc npc = GameScr.GetFont(0x1d);
    if (npc == null)
    {
        goto ScreenCheck;
    }
    int distX = Math.Abs(npc.cx - Char.GetChar().cx);
    bool far = true;
    if (distX < 0x3d)
    {
        int distY = Math.Abs(npc.cy - Char.GetChar().cy);
        if (distY <= 0x3c)
        {
            far = false;
        }
    }
    if (far)
    {
        if (Char.GetChar().holdEffID == 0 && !Char.GetChar().hasStatusEff2 && !Char.GetChar().hasStatusEff1 && !Char.GetChar().isVisible)
        {
            
            ctrl.ResetMovement(npc.cx, npc.cy - 3);
        }
    }
    Menu menu = GameCanvas.menu;
    if (menu.showMenu)
    {
        if (menu.menuItems != null)
        {
            int i = 0;
            while (true)
            {
                if (menu.menuItems.Size() <= i)
                {
                    break;
                }
                Command cmd = menu.menuItems.Get(i) as Command;
                if (cmd == null || string.IsNullOrEmpty(cmd.caption))
                {
                    i = i + 1;
                    continue;
                }
                string text = cmd.caption.ToLower();
                if (text.Contains("tham") && text.Contains("gia"))
                {
                    goto MenuMatch;
                }
                if (text.Contains("join"))
                {
                    goto MenuMatch;
                }
                i = i + 1;
                continue;
            MenuMatch:
                GameCanvas.menu.menuSelectedItem = i;
                ctrl.RunCommand(cmd);
                goto YieldState4;
            }
        }
    }
    ctrl.closeAllPopups();
    service = Service.GetInstance();
    service.requestMapSelect(0x1d);
    current = new UnityEngine.WaitForSecondsRealtime(0.2f);
    state = 2;
    return true;
    RetryCheck:
    if (9 < retryCount)
    {
        goto YieldState4;
    }
    Menu menu2 = GameCanvas.menu;
    if (menu2.showMenu)
    {
        if (menu2.menuItems != null)
        {
            if (menu2.menuItems.Size() != 0)
            {
                goto YieldState4;
            }
        }
    }
    current = new UnityEngine.WaitForSecondsRealtime(0.1f);
    state = 3;
    return true;
    ScreenCheck:
    Panel screen = GameCanvas.panel;
    if (screen == null || screen.stringArray_lzg == null)
    {
        goto YieldHalf;
    }
    if (screen.stringArray_lzg.Length < 7 || targetIndex < 1 || targetIndex > screen.stringArray_lzg.Length)
    {
        goto YieldHalf;
    }
    int langIdx = mResources.INDONESIA;
    if (ctrl.stringGrid_jqf == null || langIdx < 0 || langIdx >= ctrl.stringGrid_jqf.Length ||
        ctrl.stringGrid_jqf[langIdx] == null || targetIndex > ctrl.stringGrid_jqf[langIdx].Length)
    {
        goto YieldHalf;
    }
    string entry = screen.stringArray_lzg[targetIndex - 1];
    string[] row = ctrl.stringGrid_jqf[langIdx];
    if (entry != row[targetIndex - 1])
    {
        goto YieldHalf;
    }
    Panel screen2 = GameCanvas.panel;
    screen2.closePanel();
    GameCanvas.panel.stringArray_lzg = null;
    service = Service.GetInstance();
    service.setLockInventory(targetIndex - 1);
    current = new UnityEngine.WaitForSecondsRealtime(1f);
    state = 5;
    return true;
    YieldState4:
    current = new UnityEngine.WaitForSecondsRealtime(0.5f);
    state = 4;
    return true;
    YieldHalf:
    current = new UnityEngine.WaitForSecondsRealtime(0.5f);
    state = 6;
    return true;
    } catch { Dispose(); throw; }
}
}
}


