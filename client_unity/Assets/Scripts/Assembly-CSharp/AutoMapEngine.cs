//  — MOD X - H TEAM (Assembly-CSharp).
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


public class AutoMapEngine : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoMapEngine instance = new AutoMapEngine(); // 0x0
public static string storageKey = "auto_map"; // 0x4
public string[] captions; // 0x8
public string[] labels; // 0xC
public VisitedPlaceTracker visitedTracker; // 0x10
public BoolHolder flagUseNormalCapsule; // 0x14
public BoolHolder flagUseSpecialCapsule; // 0x18
public BoolHolder kb_jez; // 0x1C
public BoolHolder kb_jfa; // 0x20
public BoolHolder kb_jfb; // 0x24
public bool pathfindAllowed; // 0x28
public bool isRecalling; // 0x29
public TField mapLoadDelayInput; // 0x2C
public IntHolder mapLoadDelayMs; // 0x30
public int targetMapId; // 0x34
public List<StepBase> steps; // 0x38
public Dictionary<int, List<StepBase>> stepsByMap; // 0x3C
public Dictionary<string, int[]> routesByName; // 0x40
public GenericPair<int, WaypointZoneStep>[] waypointPairs; // 0x44
public bool isMoving; // 0x48
public bool isMapLoading; // 0x49
public HashSet<string> hashSet_jfn; // 0x4C
public long lastMapLoadTime; // 0x50
public Coroutine runningCoroutine; // 0x58
public float pathElapsedTime; // 0x5C
public HashSet<int> futureMapIds; // 0x60
private long mapLoadingStartTime;

public void SetMapLoading(bool value) {
    isMapLoading = value;
    mapLoadingStartTime = value ? TimeUtils.GetCurrentTimeMillis() : 0L;
}

public bool IsMapLoadingSafe() {
    if (!isMapLoading) {
        mapLoadingStartTime = 0;
        return false;
    }
    long now = TimeUtils.GetCurrentTimeMillis();
    if (mapLoadingStartTime == 0) {
        mapLoadingStartTime = now;
    }
    long elapsed = now - mapLoadingStartTime;
    if (elapsed > 15000 || (!GameCanvas.isLoading && !Char.isLoadingMap && elapsed > 3000)) {
        SetMapLoading(false);
        return false;
    }
    return true;
}

// Methods

// RVA: 0x3FBBA0 Offset: 0x3FA7A0 VA: 0x103FBBA0
private void initStepsForMaps(int[] array) {
    for (int i = 0; i < array.Length; i++) {
        if (!stepsByMap.ContainsKey(array[i])) {
            stepsByMap.Add(array[i], new List<StepBase>());
        }
        if (i != 0) {
            stepsByMap[array[i]].Add(new GoToWaypointStep(array[i - 1]));
        }
        if (i != array.Length - 1) {
            stepsByMap[array[i]].Add(new GoToWaypointStep(array[i + 1]));
        }
    }
}

// RVA: 0x3FC220 Offset: 0x3FAE20 VA: 0x103FC220
public List<StepBase> GetSteps(int a, int b, bool c) {
    HashSet<AutoMapState> visited = new HashSet<AutoMapState>();
    Queue<StepGroup> queue = new Queue<StepGroup>();
    List<StepBase> startPath = new List<StepBase>();
    StepBase first = new StepBase();
    first.state = a;
    startPath.Add(first);
    queue.Enqueue(new StepGroup(startPath, false));
    while (true) {
        if (queue.Count < 1) {
            return null;
        }
        StepGroup group = queue.Dequeue();
        List<StepBase> path = group.steps;
        bool flag = group.loop;
        StepBase last = path[path.Count - 1];
        if (last.state == b) {
            return path;
        }
        AutoMapState key = new AutoMapState(last.state, flag);
        if (!visited.Contains(key)) {
            visited.Add(key);
            if (stepsByMap.ContainsKey(last.state)) {
                foreach (StepBase step in stepsByMap[last.state]) {
                    List<StepBase> newPath = new List<StepBase>(path);
                    newPath.Add(step);
                    queue.Enqueue(new StepGroup(newPath, flag));
                }
            }
            if (c && !flag && visitedTracker != null && visitedTracker.ids != null && TileMap.stringArray_nqx != null) {
                foreach (int visitedId in visitedTracker.ids) {
                    if (visitedId != last.state && visitedId >= 0 && visitedId < TileMap.stringArray_nqx.Length) {
                        List<StepBase> newPath = new List<StepBase>(path);
                        newPath.Add(new GoHomeStep(visitedId, TileMap.stringArray_nqx[visitedId]));
                        queue.Enqueue(new StepGroup(newPath, true));
                    }
                }
            }
        }
    }
}

// RVA: 0x3FC7C0 Offset: 0x3FB3C0 VA: 0x103FC7C0
private bool isCapsuleItem(ItemMap a) {
    return a != null && a.template != null && a.template.id >= 0x174 && a.template.id < 0x17b;
}

// RVA: 0x3FB940 Offset: 0x3FA540 VA: 0x103FB940
private IEnumerator FindPathRoutine(int a) {
    AutoMapPathfindIterator it = new AutoMapPathfindIterator(0);
    it.owner = this;
    it.targetMapId = a;
    return it;
}

// RVA: 0x3F9CD0 Offset: 0x3F88D0 VA: 0x103F9CD0 Slot: 5
public void perform(int a, object b) {
    switch (a) {
        case 1: {
            MyVector vec = new MyVector();
                int[] arr = (int[])b;
                if (arr != null) {
                    for (int i = 0; i < arr.Length; i++) {
                        int mapId = arr[i];
                        string mapName = (TileMap.stringArray_nqx != null && mapId >= 0 && mapId < TileMap.stringArray_nqx.Length)
                            ? TileMap.stringArray_nqx[mapId] : string.Empty;
                        string caption = string.Concat("[", mapId.ToString(), "]\n", mapName);
                        vec.Add(new Command(caption, this, 2, mapId));
                    }
                }
                GameCanvas.menu.OpenMenu(vec, 0);
            break;
        }
        case 2:
                goToMap((int)b);
            break;
        case 3: {
            List<UIWidget> items = new List<UIWidget>();
            items.Add(new ToggleOptionItem("Sử Dụng Capsule Đặc Biệt", flagUseSpecialCapsule));
            items.Add(new ToggleOptionItem("Sử Dụng Capsule Thường", flagUseNormalCapsule));
            items.Add(new ToggleOptionItem("Qua Nhanh Map Tương Lai", kb_jez));
            items.Add(new ToggleOptionItem("Khóa Đổi Map", kb_jfa));
            items.Add(new ToggleOptionItem("Bỏ qua CMD sự kiện", kb_jfb));
            items.Add(new EditableValueItem("Delay Load Map:", mapLoadDelayInput));
            items.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", this, 5));
            items.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", this, 6));
            items.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", this, 7));
            DialogWindow.instance.Show("Cài Đặt Auto Map", 0xaa, 200, items);
            break;
        }
        case 4: {
                SubmitIconButton btn = (SubmitIconButton)b;
                if (btn != null) {
                    int parsed;
                    if (int.TryParse(btn.text, out parsed) && parsed >= 0) {
                        mapLoadDelayMs.value = parsed;
                        string text = string.Concat("Delay Load Map: ", mapLoadDelayMs.value.ToString(), " ms");
                        if (GameScr.ds_hvx != null) GameScr.ds_hvx.HandleSystemMessage(text, 0);
                    }
                    else if (GameScr.ds_hvx != null) {
                        GameScr.ds_hvx.HandleSystemMessage("Delay Không Hợp Lệ!", 0);
                    }
                    btn.setFocused(false);
                }
            break;
        }
        case 5: {
                int parsed5;
                if (mapLoadDelayInput != null && int.TryParse(mapLoadDelayInput.text, out parsed5) && parsed5 >= 0) {
                    mapLoadDelayMs.value = parsed5;
                }
                StorageUtil.WriteSBytes(getAccountStorageKey(), SaveSettings());
            break;
        }
        case 6: {
                int parsed6;
                if (mapLoadDelayInput != null && int.TryParse(mapLoadDelayInput.text, out parsed6) && parsed6 >= 0) {
                    mapLoadDelayMs.value = parsed6;
                }
                StorageUtil.WriteSBytes(storageKey, SaveSettings());
            break;
        }
        case 7: {
            StorageUtil.SaveText(getAccountStorageKey());
            sbyte[] data = StorageUtil.ReadSBytes(storageKey);
            if (data != null) {
                LoadSettings(data);
                perform(3, null);
            }
            break;
        }
    }
}

// RVA: 0x3FD970 Offset: 0x3FC570 VA: 0x103FD970
public void moveToWaypoint(Waypoint a) {
    if (a == null) {
        return;
    }
    int newX;
    if (a.maxX < 0x3c) {
        newX = a.maxX - Res.random_Am(2, 5);
    }
    else if (TileMap.mapPixelWidth - 0x3c < a.minX) {
        newX = Res.random_Am(2, 5) + a.minX;
    }
    else {
        newX = Res.random_Am(-5, 5) + (a.maxX + a.minX) / 2;
    }
    int yy = a.popup != null
        ? MathUtils.min(a.maxY, findLandingY(a.popup.cw / 2 + a.popup.cx, a.popup.ch + a.popup.cy))
        : MathUtils.min(a.maxY, findLandingY(newX, a.maxY));
    AutoMapEngine engine = (AutoMapEngine)(object)AutoMapEngine.instance;
    engine.teleportTo(newX, yy);
    Service svc = (Service)(object)Service.GetInstance();
    if (svc == null) {
        return;
    }
    if (!a.isOffline && !TileMap.isSpawnMap()) {
        svc.getMapOffline();
        return;
    }
    svc.androidPack();
}

// RVA: 0x3FBDA0 Offset: 0x3FA9A0 VA: 0x103FBDA0
private void addWaypointStep(int a, int b, int c, int d) {
    if (!stepsByMap.ContainsKey(a)) {
        stepsByMap.Add(a, new List<StepBase>());
    }
    stepsByMap[a].Add(new WaypointStep(b, c, d));
}

// RVA: 0x3FB9D0 Offset: 0x3FA5D0 VA: 0x103FB9D0
private void SetCaptions(string[] captions) {
    for (int i = 0; i < captions.Length; i++) {
        string s = captions[i];
        if (string.IsNullOrEmpty(s)) {
            continue;
        }
        s = s.Replace("\n", "");
        s = s.Replace("\u0008", "");
        s = s.Replace("\r", "");
        s = s.ToLower();
        while (s.Contains(" ")) {
            s = s.Replace(" ", "");
        }
        if (!hashSet_jfn.Contains(s)) {
            hashSet_jfn.Add(s);
        }
    }
}

// RVA: 0x3FDC50 Offset: 0x3FC850 VA: 0x103FDC50
public void SetTexts(string[] a) {
  if (visitedTracker != null) {
    visitedTracker.ParseNames(a);
  }
  return;
}

// RVA: 0x3FC080 Offset: 0x3FAC80 VA: 0x103FC080
private void addDelayStep(int a, int b, int c, int d) {
    GeClosure123 closure = new GeClosure123();
    closure.state = b;
    if (!stepsByMap.ContainsKey(a)) {
        stepsByMap.Add(a, new List<StepBase>());
    }
    List<StepBase> list = stepsByMap[a];
    list.RemoveAll(closure.Invoke);
    list.Add(new DelayStep116(b, c, d));
}

// RVA: 0x3FD540 Offset: 0x3FC140 VA: 0x103FD540
public bool isFutureMap() {
    return TileMap.mapID >= 0x55 && TileMap.mapID < 0x5c;
}

// RVA: 0x3FB3B0 Offset: 0x3F9FB0 VA: 0x103FB3B0
public sbyte[] SaveSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteBool(flagUseSpecialCapsule.value);
    writer.WriteBool(flagUseNormalCapsule.value);
    writer.WriteBool(kb_jez.value);
    writer.WriteInt3(mapLoadDelayMs.value);
    AutoSettingsPersistHelper.AppendMapFlags(writer, this);
    return writer.ToBytes();
}

// RVA: 0x3FB9A0 Offset: 0x3FA5A0 VA: 0x103FB9A0
public bool canChangeMap() {
    if (targetMapId == -1 && !isMoving) {
        return kb_jfa.value;
    }
    return true;
}

// RVA: 0x3FA770 Offset: 0x3F9370 VA: 0x103FA770
public void rebuildDynamicSteps() {
    try {
        visitedTracker = null;
        SetMapLoading(false);
        Char me = Char.GetChar();
        if (me == null) {
            Close();
            return;
        }
        stepsByMap.Remove(0x54);
        stepsByMap.Remove(0x68);
        addWaypointStep(0x54, me.planet + 0x18, 10, 0);
        initStepsForMaps(new int[] { 0x54, 0x68 });
        if (waypointPairs != null) {
            for (int i = 0; i < waypointPairs.Length; i++) {
                GenericPair<int, WaypointZoneStep> pair = waypointPairs[i];
                if (pair != null && stepsByMap.ContainsKey(pair.jed)) {
                    stepsByMap[pair.jed].Remove(pair.jee);
                }
            }
        }
        waypointPairs = new GenericPair<int, WaypointZoneStep>[3];
        for (int i = 0; i < waypointPairs.Length; i++) {
            WaypointZoneStep step = new WaypointZoneStep(i + 0x1b, 0x66, 0x26, 1);
            GenericPair<int, WaypointZoneStep> pair = new GenericPair<int, WaypointZoneStep>(i + 0x1b, step);
            waypointPairs[i] = pair;
            if (!stepsByMap.ContainsKey(pair.jed)) {
                stepsByMap.Add(pair.jed, new List<StepBase>());
            }
            stepsByMap[pair.jed].Add(pair.jee);
        }
        if (stepsByMap.ContainsKey(0x50)) {
            if (GePredicateCache.predicate28_0 == null) {
                GePredicateCache.predicate28_0 = new Predicate<StepBase>(GePredicateCache.instance.InvokePredicate);
            }
            stepsByMap[0x50].RemoveAll(GePredicateCache.predicate28_0);
        }
        if (stepsByMap.ContainsKey(0x69)) {
            if (GePredicateCache.predicate28_1 == null) {
                GePredicateCache.predicate28_1 = new Predicate<StepBase>(GePredicateCache.instance.InvokePredicate2);
            }
            stepsByMap[0x69].RemoveAll(GePredicateCache.predicate28_1);
        }
        if (Char.GetChar().taskProgress > 0x1e) {
            initStepsForMaps(new int[] { 0x50, 0x69 });
        }
        for (int i = 0x55; i <= 0x5b; i++) {
            stepsByMap.Remove(i);
        }
        AddCaptionStep(0x55, Char.GetChar().planet + 0x15, 0x24, new string[] { "Về nhà", "Home", "House" });
        AddCaptionStep(0x56, Char.GetChar().planet + 0x15, 0x1e, new string[] { "Về nhà", "Home", "House" });
        AddCaptionStep(0x57, Char.GetChar().planet + 0x15, 0x1f, new string[] { "Về nhà", "Home", "House" });
        AddCaptionStep(0x58, Char.GetChar().planet + 0x15, 0x20, new string[] { "Về nhà", "Home", "House" });
        AddCaptionStep(0x59, Char.GetChar().planet + 0x15, 0x21, new string[] { "Về nhà", "Home", "House" });
        AddCaptionStep(0x5a, Char.GetChar().planet + 0x15, 0x22, new string[] { "Về nhà", "Home", "House" });
        AddCaptionStep(0x5b, Char.GetChar().planet + 0x15, 0x23, new string[] { "Về nhà", "Home", "House" });
        sbyte[] data = StorageUtil.ReadSBytes(getAccountStorageKey()) ?? StorageUtil.ReadSBytes(storageKey);
        if (data != null) LoadSettings(data);

    } catch { }
    Close();
}

// RVA: 0x3FB5D0 Offset: 0x3FA1D0 VA: 0x103FB5D0
public void goToMap(int a) {
    if (a < 0) {
        return;
    }
    IsMapLoadingSafe();
    GeClosure122 closure = new GeClosure122();
    closure.targetMapId = a;
    closure.owner = this;
    if (closure.targetMapId == 0x15 || closure.targetMapId == 0x16 || closure.targetMapId == 0x17) {
        Char me = Char.GetChar();
        if (me == null) {
            return;
        }
        closure.targetMapId = me.planet + 0x15;
    }
    if (TileMap.mapID == closure.targetMapId || (targetMapId == closure.targetMapId && runningCoroutine != null)) {
        return;
    }
    if (Thread.CurrentThread.Name != Main.mainThreadName) {
        if (MainThreadDispatcher.instance != null) {
            MainThreadDispatcher.instance.Enqueue(new Action(closure.Invoke));
        }
    }
    else {
        if (Main.main == null) {
            return;
        }
        if (runningCoroutine != null) {
            try { Main.main.StopCoroutine(runningCoroutine); } catch { } finally { runningCoroutine = null; }
        }
        steps = null;
        captions = null;
        labels = null;
        targetMapId = closure.targetMapId;
        pathElapsedTime = 0f;
        runningCoroutine = Main.main.StartCoroutine(FindPathRoutine(closure.targetMapId));
    }
}

// RVA: 0x3FD8C0 Offset: 0x3FC4C0 VA: 0x103FD8C0
public int findLandingY(int a, int b) {
    int num = b;
    while (num % 0x18 != 0) {
        num--;
    }
    int i = 0;
    while (true) {
        if (TileMap.hasTileFlag(a, num, 2)) {
            break;
        }
        i++;
        num += 0x18;
        if (0x1d < i) {
            return num;
        }
    }
    return num;
}

// RVA: 0x3FA440 Offset: 0x3F9040 VA: 0x103FA440 Slot: 4
public override void UpdTouch_NewUI() {
    MyVector vec = new MyVector();
    foreach (KeyValuePair<string, int[]> kvp in routesByName) {
        vec.Add(new Command(kvp.Key, this, 1, kvp.Value));
    }
    vec.Add(new Command("Cài Đặt", this, 3, null));
    GameCanvas.menu.OpenMenu(vec, 0);
}

// RVA: 0x3F7FC0 Offset: 0x3F6BC0 VA: 0x103F7FC0
public AutoMapEngine() {
    flagUseNormalCapsule = new BoolHolder(true);
    flagUseSpecialCapsule = new BoolHolder(true);
    kb_jez = new BoolHolder(false);
    kb_jfa = new BoolHolder(false);
    kb_jfb = new BoolHolder(true);
    mapLoadDelayMs = new IntHolder(500);
    targetMapId = -1;
    stepsByMap = new Dictionary<int, List<StepBase>>();
    routesByName = new Dictionary<string, int[]>();
    hashSet_jfn = new HashSet<string>();
    futureMapIds = new HashSet<int>();
    futureMapIds.Add(102);
    futureMapIds.Add(92);
    futureMapIds.Add(93);
    futureMapIds.Add(94);
    futureMapIds.Add(96);
    futureMapIds.Add(97);
    futureMapIds.Add(98);
    futureMapIds.Add(99);
    futureMapIds.Add(100);
    futureMapIds.Add(103);
    initStepsForMaps(new int[] { 0, 21 });
    initStepsForMaps(new int[] { 1, 47 });
    initStepsForMaps(new int[] { 47, 111 });
    initStepsForMaps(new int[] { 2, 24 });
    initStepsForMaps(new int[] { 5, 29 });
    initStepsForMaps(new int[] { 7, 22 });
    initStepsForMaps(new int[] { 9, 25 });
    initStepsForMaps(new int[] { 13, 33 });
    initStepsForMaps(new int[] { 14, 23 });
    initStepsForMaps(new int[] { 16, 26 });
    initStepsForMaps(new int[] { 20, 37 });
    initStepsForMaps(new int[] { 39, 21 });
    initStepsForMaps(new int[] { 40, 22 });
    initStepsForMaps(new int[] { 41, 23 });
    initStepsForMaps(new int[] { 109, 105 });
    initStepsForMaps(new int[] { 109, 106 });
    initStepsForMaps(new int[] { 106, 107 });
    initStepsForMaps(new int[] { 108, 105 });
    initStepsForMaps(new int[] { 3, 27, 28, 29, 30 });
    initStepsForMaps(new int[] { 11, 31, 32, 33, 34 });
    initStepsForMaps(new int[] { 17, 35, 36, 37, 38 });
    initStepsForMaps(new int[] { 109, 108, 107, 110, 106 });
    initStepsForMaps(new int[] { 47, 46 });
    initStepsForMaps(new int[] { 46, 45 });
    initStepsForMaps(new int[] { 131, 132, 133 });
    initStepsForMaps(new int[] { 42, 0, 1, 2, 3, 4, 5, 6 });
    initStepsForMaps(new int[] { 43, 7, 8, 9, 11, 12, 13, 10 });
    initStepsForMaps(new int[] { 52, 44, 14, 15, 16, 17, 18, 20, 19 });
    initStepsForMaps(new int[] { 53, 58, 59, 60, 61, 62, 55, 56, 54, 57 });
    initStepsForMaps(new int[] { 68, 69, 70, 71, 72, 64, 65, 63, 66, 67, 73, 74, 75, 76, 77, 81, 82, 83, 79, 80 });
    initStepsForMaps(new int[] { 102, 92, 93, 94, 96, 97, 98, 99, 100, 103 });
    initStepsForMaps(new int[] { 160, 161, 162, 163 });
    initStepsForMaps(new int[] { 156, 157, 158, 159 });
    initStepsForMaps(new int[] { 149, 147, 152, 151, 148 });
    initStepsForMaps(new int[] { 155, 166 });
    initStepsForMaps(new int[] { 173, 174, 175 });
    addDelayStep(46, 47, 100, 576);
    addDelayStep(45, 46, 100, 576);
    addWaypointStep(19, 68, 12, 1);
    addWaypointStep(19, 109, 12, 0);
    addWaypointStep(24, 25, 10, 0);
    addWaypointStep(24, 26, 10, 1);
    addWaypointStep(24, 84, 10, 2);
    addWaypointStep(25, 24, 11, 0);
    addWaypointStep(25, 26, 11, 1);
    addWaypointStep(25, 84, 11, 2);
    addWaypointStep(26, 24, 12, 0);
    addWaypointStep(26, 25, 12, 1);
    addWaypointStep(26, 84, 12, 2);
    addWaypointStep(27, 53, 25, 0);
    addWaypointStep(52, 127, 44, 0);
    addWaypointStep(68, 19, 12, 0);
    addWaypointStep(80, 131, 60, 0);
    addWaypointStep(102, 27, 38, 1);
    addWaypointStep(127, 52, 44, 2);
    addWaypointStep(131, 80, 60, 1);
    addWaypointStep(181, 52, 44, 0);
    AddCaptionStep(45, 48, 19, new string[] { "Đến Kaio", "Go to Kaio", "Pergi ke Kaio" });
    AddCaptionStep(48, 45, 20, new string[] { "Di chuyển", "Về thần điện", "Move", "Go to the Palace of god", "Move", "Pergi ke Istana Dewa" });
    AddCaptionStep(48, 50, 20, new string[] { "Di chuyển", "Thánh địa Kaio", "Move", "Kaio Realm", "Move", "Kaio Realm" });
    AddCaptionStep(50, 48, 44, new string[] { "Đến Kaio", "Go to Kaio", "Pergi ke Kaio" });
    AddCaptionStep(50, 154, 44, new string[] { "Đến hành tinh Bill", "Go to Beerus planet", "Pergi ke Beerus planet" });
    AddCaptionStep(154, 50, 55, new string[] { "Về thánh địa Kaio", "Go to The Sacred World of the Kais", "Pergi ke The Sacred World of the Kais" });
    AddCaptionStep(154, 155, 44, new string[] { "Đến hành tinh Ngục tù", "Go to Prison", "Pergi ke Penjara planet" });
    AddCaptionStep(155, 154, 44, new string[] { "Đến hành tinh Bill", "Go to Beerus planet", "Pergi ke Beerus planet" });
    AddCaptionStep(5, 153, 13, new string[] { "Nói chuyện", "Về khu vực bang", "Talk", "Return to Clan area", "Bicara", "Kembali ke area Clan" });
    AddCaptionStep(153, 5, 10, new string[] { "Đảo Kame", "Kame Island", "Kame Island" });
    AddCaptionStep(52, 113, 23, new string[] { "Giải Siêu Hạng", "Super Rank", "Super Rank" });
    AddCaptionStep(113, 52, 23, new string[] { "Về Đại Hội Võ Thuật", "Go to Martial Art Arena", "Pergi ke Martial Art Tournament" });
    AddCaptionStep(52, 129, 23, new string[] { "Đại Hội Võ Thuật Lần thứ 23", "World Martial Arena 23rd", "Tournament Tenkaichi Budokai ke 23" });
    AddCaptionStep(153, 165, 47, new string[] { "Khiêu chiến Boss", "Miễn phí", "Challenge Boss", "Close", "Tantangan Bos", "Tutup" });
    AddCaptionStep(153, 156, 47, new string[] { "OK", "OK", "OK" });
    AddCaptionStep(129, 52, 23, new string[] { "Về Đại Hội Võ Thuật", "Go to Martial Art Arena", "Pergi ke Martial Art Tournament" });
    AddCaptionStep(0, 149, 67, new string[] { "OK", "Đồng ý", "Yes" });
    AddCaptionStep(52, 181, 44, new string[] { "Bình hút năng lượng", "OK" });
    AddCaptionStep(0, 173, 81, new string[] { "Vùng đất băng giá Sự kiện Noel" });
    AddCaptionStep(7, 173, 81, new string[] { "Vùng đất băng giá Sự kiện Noel" });
    AddCaptionStep(17, 173, 81, new string[] { "Vùng đất băng giá Sự kiện Noel" });
    SetCaptions(new string[] { "Từ chối nhận kẹo", "Refuse candy", "Tolak permen" });
    SetCaptions(new string[] { "Chúc mừng Giáng sinh", "Merry Christmas" });
    routesByName.Add("Trái Đất", new int[] { 42, 21, 0, 1, 2, 3, 4, 5, 6, 27, 28, 29, 30, 42, 24, 46, 47, 45, 48, 50, 53, 58, 59, 60, 61, 62, 55, 56, 54, 57 });
    routesByName.Add("Namếc", new int[] { 43, 22, 7, 8, 9, 11, 12, 13, 10, 31, 32, 33, 34, 43, 25 });
    routesByName.Add("Xayda", new int[] { 44, 23, 14, 15, 16, 17, 18, 20, 19, 35, 36, 37, 38, 52, 44, 26, 84, 113, 127, 129 });
    routesByName.Add("Fide", new int[] { 68, 69, 70, 71, 72, 64, 65, 63, 66, 67, 73, 74, 75, 76, 77, 81, 82, 83, 79, 80, 131, 132, 133 });
    routesByName.Add("Tương Lai", new int[] { 102, 92, 93, 94, 96, 97, 98, 99, 100, 103 });
    routesByName.Add("Cold", new int[] { 109, 108, 107, 110, 106, 105 });
    routesByName.Add("Khí Ga", new int[] { 149, 147, 152, 151, 148 });
    routesByName.Add("Map Mới", new int[] { 154, 155, 166, 153, 165, 160, 161, 162, 163, 156, 157, 158, 159, 181, 173, 174, 175 });
    SubmitIconButton submitBtn = new SubmitIconButton(this, 4);
    submitBtn.hintText = "ms";
    submitBtn.width = 60;
    submitBtn.height = mScreen.ITEM_HEIGHT + 2;
    submitBtn.inputType = TField.TYPE_NUMERIC;
    submitBtn.maxLength = 5;
    mapLoadDelayInput = submitBtn.SetText("500");
}

// RVA: 0x3FDB60 Offset: 0x3FC760 VA: 0x103FDB60
public bool useItemByTemplateId(int a) {
    Char me = Char.GetChar();
    Service svc = (Service)(object)Service.GetInstance();
    if (me == null || me.arrItemBag == null || svc == null) {
        return false;
    }
    for (int i = 0; i < me.arrItemBag.Length; i++) {
        Item item = me.arrItemBag[i];
        if (item != null && item.template != null && item.template.id == a) {
            svc.useItem(0, 1, (sbyte)i, -1);
            return true;
        }
    }
    return false;
}

// RVA: 0x3FA6B0 Offset: 0x3F92B0 VA: 0x103FA6B0
public string getAccountStorageKey() {
    Char ch = Char.GetChar();
    if (ch == null) {
        return storageKey;
    }
    return string.Concat(ch.GetIdText(), "_", storageKey);
}

// RVA: 0x3FD820 Offset: 0x3FC420 VA: 0x103FD820
public int findGroundY(int a) {
    bool ch1;
    int num2;
    int num3;
  num2 = 0x32;
  num3 = 0;
  while (true) {
    num2 = num2 + 0x18;
    ch1 = TileMap.hasTileFlag(a, num2, 2);
    if (ch1 != false) break;
    num3 = num3 + 1;
    if (0x31 < num3) {
      return num2;
    }
  }
  if (num2 == (num2 / 0x18) * 0x18) {
    return num2;
  }
  return (num2 / 0x18) * 0x18;
}

// RVA: 0x3F7F10 Offset: 0x3F6B10 VA: 0x103F7F10
static AutoMapEngine() { }

// RVA: 0x3FC800 Offset: 0x3FB400 VA: 0x103FC800
public void moveToMapEdge(int a) {
    if (isMoving)
    {
        return;
    }
    isMoving = true;
    try
    {
        Char me = Char.GetChar();
        if (me == null)
        {
            return;
        }
        if (me.currentMovePoint != null)
        {
            me.currentMovePoint.removeAllElements();
        }
        me.eProtect = null;
        GameScr gs = GameScr.getNpcTask();
        if (gs != null)
        {
            gs.autoFireState = 0;
        }
        GameScr.focusAttackActive = false;
        if (a == 0)
        {
            if (!isFutureMap() && TileMap.ll_nqu != null && TileMap.ll_nqu.Size() != 0)
            {
                Waypoint best = null;
                for (int i = 0; i < TileMap.ll_nqu.Size(); i++)
                {
                    Waypoint e = (Waypoint)TileMap.ll_nqu.Get(i);
                    if (e != null && e.maxX < 100 && (best == null || best.maxY < e.maxY))
                    {
                        best = e;
                    }
                }
                if (best != null)
                {
                    moveToWaypoint(best);
                    return;
                }
                teleportTo(60, findGroundY(60));
                return;
            }
            teleportTo(60, findGroundY(60));
        }
        else if (a == 1)
        {
            if (!isFutureMap() && TileMap.ll_nqu != null && TileMap.ll_nqu.Size() != 0)
            {
                Waypoint best = null;
                for (int i = 0; i < TileMap.ll_nqu.Size(); i++)
                {
                    Waypoint e = (Waypoint)TileMap.ll_nqu.Get(i);
                    if (e != null && TileMap.mapPixelWidth - 100 <= e.minX && (best == null || best.maxY < e.maxY))
                    {
                        best = e;
                    }
                }
                if (best != null)
                {
                    moveToWaypoint(best);
                    return;
                }
                teleportTo(TileMap.mapPixelWidth - 60, findGroundY(TileMap.mapPixelWidth - 60));
                return;
            }
            int v = TileMap.mapPixelWidth - 60;
            teleportTo(v, findGroundY(v));
        }
        else if (a == 2)
        {
            if (!isFutureMap())
            {
                if (TileMap.ll_nqu == null || TileMap.ll_nqu.Size() == 0)
                {
                    int v = TileMap.mapPixelWidth / 2;
                    teleportTo(v, findGroundY(v));
                    return;
                }
                for (int i = 0; i < TileMap.ll_nqu.Size(); i++)
                {
                    Waypoint e = (Waypoint)TileMap.ll_nqu.Get(i);
                    if (e != null && e.minX < TileMap.mapPixelWidth - 100 && 100 < e.maxX)
                    {
                        moveToWaypoint(e);
                        return;
                    }
                }
                List<Waypoint> list = new List<Waypoint>();
                for (int i = 0; i < TileMap.ll_nqu.Size(); i++)
                {
                    Waypoint e = (Waypoint)TileMap.ll_nqu.Get(i);
                    if (e != null && TileMap.mapPixelWidth - 100 <= e.minX)
                    {
                        list.Add(e);
                    }
                }
                if (list.Count < 2)
                {
                    list.Clear();
                    for (int i = 0; i < TileMap.ll_nqu.Size(); i++)
                    {
                        Waypoint e = (Waypoint)TileMap.ll_nqu.Get(i);
                        if (e != null && e.maxX < 100)
                        {
                            list.Add(e);
                        }
                    }
                }
                if (list.Count >= 2)
                {
                    Waypoint pick = list[(list[1].maxY <= list[0].maxY) ? 1 : 0];
                    if (pick != null)
                    {
                        moveToWaypoint(pick);
                        return;
                    }
                }
                int v2 = TileMap.mapPixelWidth / 2;
                teleportTo(v2, findGroundY(v2));
                return;
            }
            if (!me.isUseSkillSpec())
            {
                if (GameScr.ll_hqa != null)
                {
                    int size = GameScr.ll_hqa.Size();
                    while (true)
                    {
                        size--;
                        if (size < 0)
                        {
                            break;
                        }
                        ItemMap item = (ItemMap)GameScr.ll_hqa.Get(size);
                        if (item != null && item.template != null && item.template.id >= 0x174 && item.template.id <= 0x17a)
                        {
                            me.setFocusTarget(item);
                            teleportTo(item.xEnd, item.yEnd);
                            return;
                        }
                    }
                }
                if (GameScr.ll_hqe != null)
                {
                    for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
                    {
                        Npc npc = (Npc)GameScr.ll_hqe.Get(i);
                        if (npc != null && npc.template != null && 0x1d < npc.template.npcTemplateId && npc.template.npcTemplateId < 0x25)
                        {
                            me.npcFocus = npc;
                            teleportTo(npc.cx, npc.cy - 3);
                            return;
                        }
                    }
                }
            }
            else if (GameScr.ll_hqe != null)
            {
                for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
                {
                    Npc npc = (Npc)GameScr.ll_hqe.Get(i);
                    if (npc != null && npc.template != null && 0x1d < npc.template.npcTemplateId && npc.template.npcTemplateId < 0x25)
                    {
                        me.npcFocus = npc;
                        teleportTo(npc.cx, npc.cy - 3);
                        return;
                    }
                }
            }
        }
    }
    finally
    {
        isMoving = false;
    }
}

// RVA: 0x3FBEC0 Offset: 0x3FAAC0 VA: 0x103FBEC0
private void AddCaptionStep(int a, int b, int c, string[] texts) {
    if (!stepsByMap.ContainsKey(a)) {
        stepsByMap.Add(a, new List<StepBase>());
    }
    List<StepBase> list = stepsByMap[a];
    list.Add(new CaptionStep(b, c, texts));
}

// RVA: 0x3FB460 Offset: 0x3FA060 VA: 0x103FB460
public void LoadSettings(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        flagUseSpecialCapsule.value = reader.ReadBool();
        flagUseNormalCapsule.value = reader.ReadBool();
        kb_jez.value = reader.ReadBool();
        mapLoadDelayMs.value = reader.read();
        mapLoadDelayInput.SetText(mapLoadDelayMs.value.ToString());
        AutoSettingsPersistHelper.ReadMapFlags(reader, this);

    } catch { }
}

// RVA: 0x3FD5B0 Offset: 0x3FC1B0 VA: 0x103FD5B0
public void teleportTo(int a, int b) {
  Char me = Char.GetChar();
  Service svc = Service.GetInstance();
  if (me == null || svc == null) {
    return;
  }
  me.isSetPos = false;
  me.eProtect = null;
  if (me.currentMovePoint != null) {
    me.currentMovePoint.removeAllElements();
  }
  if (GameScr.autoCombatOn == false) {
    if (Res.tan(me.cx - a) < 0x32) {
      if (Res.tan(me.cy - b) < 0x32) goto LAB_103fd7bf;
    }
    me.cx = a;
    me.cy = b;
    svc.petInfo();
    me.cx = a;
    me.cy = b + 1;
    svc.petInfo();
  }
  LAB_103fd7bf:
  me.cx = a;
  me.cy = b;
  svc.petInfo();
}

// RVA: 0x3F7DC0 Offset: 0x3F69C0 VA: 0x103F7DC0
public void Close() {
    try {
        if (runningCoroutine != null) {
            if (Main.main != null) {
                try { Main.main.StopCoroutine(runningCoroutine); } catch { }
            }
            runningCoroutine = null;
        }
        targetMapId = -1;
        steps = null;
        captions = null;
        labels = null;
        SetMapLoading(false);
    } finally { runningCoroutine = null; }
}

[CompilerGenerated]
private sealed class GeClosure122
{
// Fields
public int targetMapId; // 0x8
public AutoMapEngine owner; // 0xC

// Methods

// RVA: 0x3F67D0 Offset: 0x3F53D0 VA: 0x103F67D0
internal void Invoke() {
    if (owner == null || Main.main == null || targetMapId < 0)
    {
        return;
    }
    if (TileMap.mapID == targetMapId)
    {
        return;
    }
    AutoMapEngine engine = owner;
    if (engine.targetMapId == targetMapId && engine.runningCoroutine != null)
    {
        return;
    }
    if (engine.runningCoroutine != null)
    {
        try { Main.main.StopCoroutine(engine.runningCoroutine); } catch { engine.runningCoroutine = null; }
        engine.runningCoroutine = null;
    }
    engine.steps = null;
    engine.captions = null;
    engine.labels = null;
    engine.targetMapId = targetMapId;
    engine.pathElapsedTime = 0f;
    IEnumerator routine = engine.FindPathRoutine(targetMapId);
    engine.runningCoroutine = Main.main.StartCoroutine(routine);
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public GeClosure122() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}
}
