// Class333EffectImageManager — MOD X - H TEAM (ModX_Game).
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


public class TileMap
{
// Fields
public static int mapTileWidth; // 0x0
public static int mapTileHeight; // 0x4
public static int mapPixelWidth; // 0x8
public static int mapPixelHeight; // 0xC
public static int tileSetId; // 0x10
public static int lastTileSetId = -1; // 0x14
public static int[] intArray_npl; // 0x18
public static int[] intArray_npm; // 0x1C
public static Image[] imgTile; // 0x20
public static Image image_npq; // 0x24
public static Image image_npr; // 0x28
public static Image image_nps; // 0x2C
public static Image image_npt; // 0x30
public static Image image_npu; // 0x34
public static sbyte size = 24; // 0x38
private static int tileScreenX; // 0x3C
private static int parallaxX; // 0x40
private static int parallaxDrawX; // 0x44
private static int parallaxScaledX; // 0x48
public static bool isMapDouble = false; // 0x4C
public static string mapName = string.Empty; // 0x50
public static sbyte versionMap = 1; // 0x54
public static int mapID; // 0x58
public static int lastBgID = -1; // 0x5C
public static int zoneID; // 0x60
public static int bgID; // 0x64
public static int bgType; // 0x68
public static int lastType = -1; // 0x6C
public static int typeMap; // 0x70
public static sbyte planetID; // 0x74
public static sbyte lastPlanetId = -1; // 0x75
public static MyVector ll_nqu = new MyVector(); // 0x78
public static MyVector ll_nqv = new MyVector(); // 0x7C
public static MyVector ll_nqw = new MyVector(); // 0x80
public static string[] stringArray_nqx; // 0x84
public static sbyte MAP_NORMAL = 0; // 0x88
public static Image image_nqz; // 0x8C
public static Image[] bgItem = new Image[8]; // 0x90
public static MyVector ll_nrs = new MyVector(); // 0x94
public static int[] intArray_nrt = new int[] { 21, 22, 23, 39, 40, 41 }; // 0x98
public static int[] intArray_nru = new int[] { 21, 22, 23, 24, 25, 26 }; // 0x9C
public static int[] intArray_nrv = new int[] { 0, 7, 14 }; // 0xA0
public static int[][] intMatrix_nrw; // 0xA4
public static int[][][] intCube_nrx; // 0xA8
public static Image image_nry = GameCanvas.LoadImage("/bg/light.png"); // 0xAC
public static int bgLightOffset = 2; // 0xB0
public static int scanTileX1; // 0xB4
public static int scanTileX2; // 0xB8
public static int scanTileY1; // 0xBC
public static int scanTileY2; // 0xC0
public static int scanTileWidth; // 0xC4
public static int scanTileHeight; // 0xC8
private static int[] intArray_nsg = new int[] { 5257738, 8807192 }; // 0xCC
public static int bgEffectY = 0; // 0xD0
public static Dictionary<int, sbyte[]> frameData = new Dictionary<int, sbyte[]>(); // 0xD4

// Methods

// RVA: 0x34B3F0 Offset: 0x349FF0 VA: 0x1034B3F0
public static int getTileType(int a, int b) {
    try
    {
        return TileMap.intArray_npm[TileMap.mapTileWidth * b + a];
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x1034B3F0, batch 7): catch returns 1000 (mov eax,0x3e8 @0x1034B4A2)
        return 1000;
    }
}

// RVA: 0x34AB00 Offset: 0x349700 VA: 0x1034AB00
public static void Paint(mGraphics a) {
    if (GameCanvas.lowGraphic) {
        return;
    }
    for (int x = GameScr.camTileX; x < GameScr.camTileEndX; x++) {
        for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++) {
            int tile = TileMap.getTileType(x, y);
            if ((tile & 0x40) != 0) {
                Image img;
                if (TileMap.tileSetId == 5) {
                    img = TileMap.image_npt;
                }
                else if (TileMap.tileSetId == 8) {
                    img = TileMap.image_npu;
                }
                else {
                    img = TileMap.image_nps;
                }
                if (!TileMap.mapPhuBang()) {
                    a.DrawImageClipFlipped(img, 0, 0, 0x18, 0x18, 0, TileMap.size * x, TileMap.size * y - 1, 0);
                    a.DrawImageClipFlipped(img, 0, 0, 0x18, 0x18, 0, TileMap.size * x, TileMap.size * y - 3, 0);
                }
                a.DrawImageClipFlipped(img, 0, ((GameCanvas.gameTick % 8) >> 2) * 0x18, 0x18, 0x18, 0, TileMap.size * x, TileMap.size * y - 0xc, 0);
                if (TileMap.bgEffectY == 0 && TileMap.mapPhuBang()) {
                    int color = 0xffffff;
                    TileMap.bgEffectY = TileMap.size * y - 0xc;
                    if (GameCanvas.typeBg == 2) {
                        color = 0xa5e1f7;
                    }
                    else if (GameCanvas.typeBg == 4) {
                        color = 0x7bc56e;
                    }
                    else if (GameCanvas.typeBg == 7) {
                        color = 0x56dec5;
                    }
                    else if (GameCanvas.typeBg == 0x13) {
                        color = 0xff0000;
                    }
                    BackgroudEffect.SetEffect(color, TileMap.bgEffectY + 0xf);
                }
            }
        }
    }
    BackgroudEffect.paintCloud2(a);
}

// RVA: 0x34B150 Offset: 0x349D50 VA: 0x1034B150
public static void saveMapToCache() {
    // IL2CPP (VA 0x1034B150, batch 7): empty-swallow catch (filter 0x10ac10e0)
    try
    {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteInt2(TileMap.mapTileWidth);
    writer.WriteInt2(TileMap.mapTileHeight);
    writer.WriteInt3(TileMap.intArray_npl.Length);
    for (int i = 0; i < TileMap.intArray_npl.Length; i++) {
        writer.WriteInt2(TileMap.intArray_npl[i]);
    }
    sbyte[] data = writer.ToBytes();
    if (TileMap.frameData.ContainsKey(TileMap.mapID)) {
        TileMap.frameData[TileMap.mapID] = data;
    }
    else {
        TileMap.frameData.Add(TileMap.mapID, data);
    }
    }
    catch
    {
    }
}

// RVA: 0x348780 Offset: 0x347380 VA: 0x10348780
public static void Init() {
    Image var1;
  if (TileMap.image_npq == null) {
    var1 = GameCanvas.LoadImageX("/tWater/wtf.png");
    TileMap.image_npq = var1;
  }
  if (TileMap.image_npr == null) {
    var1 = GameCanvas.LoadImageX("/tWater/twtf.png");
    TileMap.image_npr = var1;
  }
  if (TileMap.image_nps == null) {
    var1 = GameCanvas.LoadImageX("/tWater/wts.png");
    TileMap.image_nps = var1;
  }
  if (TileMap.image_npt == null) {
    var1 = GameCanvas.LoadImageX("/tWater/wtsN.png");
    TileMap.image_npt = var1;
  }
  if (TileMap.image_npu == null) {
    var1 = GameCanvas.LoadImageX("/tWater/wtsN2.png");
    TileMap.image_npu = var1;
  }
  TileMap.ensureLoaded();
  return;
}

// RVA: 0x348F10 Offset: 0x347B10 VA: 0x10348F10
public static bool isMirroredBgMap() {
    if (TileMap.isMapDouble) {
        return true;
    }
    int v = TileMap.mapID;
    return v == 0x2d || v == 0x2e || v == 0x30 || v == 0x33 || v == 0x34 || v == 0x67 || v == 0x70 || v == 0x71 || v == 0x73 || v == 0x75 || v == 0x76 || v == 0x77 || v == 0x78 || v == 0x79 || v == 0x7d || v == 0x81 || v == 0x82;
}

// RVA: 0x349CC0 Offset: 0x3488C0 VA: 0x10349CC0
public static void paintTile(mGraphics a, int b, int c, int d) {
    Image[] num1;
  if (a == null || TileMap.imgTile == null || TileMap.imgTile.Length == 0) {
    return;
  }
  num1 = TileMap.imgTile;
  if (num1.Length == 1) {
    a.DrawImageClipFlipped(num1[0], 0, (int)TileMap.size * b, (int)TileMap.size, (int)TileMap.size, 0, TileMap.size * c, TileMap.size * d, 0);
    return;
  }
  else {
    if (b < 0 || b >= num1.Length) {
      return;
    }
    a.DrawImageSimple(num1[b], TileMap.size * c, TileMap.size * d, 0);
    return;
  }
}

// RVA: 0x34B860 Offset: 0x34A460 VA: 0x1034B860
public static int snapXToTile(int a) {
  if (TileMap.size <= 0) return a;
  return a - a % (int)TileMap.size;
}

// RVA: 0x3482A0 Offset: 0x346EA0 VA: 0x103482A0
public static bool isSpawnMap() {
    int v = TileMap.mapID;
    return v == 0x27 || v == 0x28 || v == 0x29;
}

// RVA: 0x34B700 Offset: 0x34A300 VA: 0x1034B700
public static bool hasTileAtPixel(int a, int b) {
    try
    {
        return TileMap.intArray_npl[(b / TileMap.size) * TileMap.mapTileWidth + a / TileMap.size] > 0;
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x1034B700, batch 7): catch returns false (xor al,al @0x1034B7D3)
        return false;
    }
}

// RVA: 0x34B8B0 Offset: 0x34A4B0 VA: 0x1034B8B0
public static void refreshTileSet() {
  // IL2CPP (VA 0x1034B8B0, round-12 C-15): NO try/catch in the binary — batch-7 annotation was wrong
  if (TileMap.lastTileSetId != TileMap.tileSetId) {
    TileMap.getTile();
    TileMap.lastTileSetId = TileMap.tileSetId;
  }
  return;
}

// RVA: 0x348050 Offset: 0x346C50 VA: 0x10348050
public static void loadBg() {
    Image var1;
  var1 = GameCanvas.LoadImage("/mainImage/myTexture2dbong.png");
  TileMap.image_nqz = var1;
  if (mGraphics.zoomLevel != 1) {
    var1 = GameCanvas.LoadImage("/bg/light.png");
    TileMap.image_nry = var1;
  }
  return;
}

// RVA: 0x347C20 Offset: 0x346820 VA: 0x10347C20
static TileMap() { }

// RVA: 0x34B810 Offset: 0x34A410 VA: 0x1034B810
public static int snapYToTile(int a) {
  if (TileMap.size <= 0) return a;
  return a - a % (int)TileMap.size;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
public static void ensureLoaded() {
  return;
}

// RVA: 0x3481B0 Offset: 0x346DB0 VA: 0x103481B0
public static bool isVoDaiMap() {
    int v = TileMap.mapID;
    // IL2CPP (VA 0x103481B0, r38 AD-1318): binary DOES compare against 0x71 —
    // `cmp dword [eax+0x58], 0x71` at 0x1034824d (jz 0x10348297); `|| v == 0x71` restored.
    return v == 0x33 || v == 0x67 || v == 0x70 || v == 0x71 || v == 0x81 || v == 0x82;
}

// RVA: 0x348330 Offset: 0x346F30 VA: 0x10348330
public static bool isTrainingMap() {
  if (GameScr.dt_ifq == null) return false;
  return TileMap.mapID == GameScr.dt_ifq.idmapPaint;
}

// RVA: 0x349F40 Offset: 0x348B40 VA: 0x10349F40
public static void PaintBackground(mGraphics a) {
    if (Char.isLoadingMap || a == null) {
        return;
    }
    GraphicsSettingsModule settings = (GraphicsSettingsModule)(object)GraphicsSettingsModule.instance;
    if (settings == null || settings.selectedPart < 2) {
        GameScr canvas = GameScr.getNpcTask();
        if (canvas != null) {
            canvas.paintBgItems(a, 1);
        }
        for (int i = 0; i < GameScr.ll_hqa.Size(); i++) {
            ItemMap item = (ItemMap)GameScr.ll_hqa.Get(i);
            if (item != null) item.PaintAura(a);
        }
        if (TileMap.intArray_npl == null || TileMap.size <= 0) {
            return;
        }
        if (!Main.isPC && MobileTileBatcher.TryPaintTilemapBatched(a)) {
            return;
        }
        for (int x = GameScr.camTileX; x < GameScr.camTileEndX; x++) {
            for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++) {
                if (x <= 0) {
                    continue;
                }
                if (x >= TileMap.mapTileWidth - 1) {
                    continue;
                }
                int cellIdx = TileMap.mapTileWidth * y + x;
                if (cellIdx < 0 || cellIdx >= TileMap.intArray_npl.Length) {
                    continue;
                }
                int idx = TileMap.intArray_npl[cellIdx] - 1;
                int tile = TileMap.getTileType(x, y);
                if ((tile & 0x100) != 0) {
                    continue;
                }
                tile = TileMap.getTileType(x, y);
                if ((tile & 0x20) != 0) {
                    a.DrawImageClipFlipped(TileMap.image_npq, 0, ((GameCanvas.gameTick % 8) >> 1) * 0x18, 0x18, 0x18, 0, TileMap.size * x, TileMap.size * y, 0);
                    continue;
                }
                if ((sbyte)TileMap.getTileType(x, y) < 0) {
                    a.DrawImageClipFlipped(TileMap.image_npr, 0, ((GameCanvas.gameTick % 8) >> 1) * 0x18, 0x18, 0x18, 0, TileMap.size * x, TileMap.size * y, 0);
                    continue;
                }
                if (TileMap.tileSetId == 0xd && idx != -1) {
                    continue;
                }
                if (TileMap.tileSetId == 2) {
                    tile = TileMap.getTileType(x, y);
                    if ((tile & 0x200) != 0 && idx != -1) {
                        TileMap.paintTileAt(a, idx, TileMap.size * x, TileMap.size * y, 0x18, 1);
                        TileMap.paintTileAt(a, idx, TileMap.size * x, TileMap.size * y + 1, 0x18, 0x18);
                    }
                }
                tile = TileMap.getTileType(x, y);
                if ((tile & 0x10) != 0) {
                    TileMap.tileScreenX = TileMap.size * x - GameScr.camX;
                    TileMap.parallaxX = TileMap.tileScreenX - GameScr.halfScreenWidth;
                    TileMap.parallaxScaledX = ((TileMap.size - 2) * TileMap.parallaxX) / TileMap.size;
                    TileMap.parallaxDrawX = TileMap.parallaxScaledX + GameScr.halfScreenWidth;
                    TileMap.paintTileAt(a, idx, TileMap.parallaxDrawX + GameScr.camX, TileMap.size * y, 0x18, 0x18);
                    continue;
                }
                tile = TileMap.getTileType(x, y);
                if ((tile & 0x200) == 0) {
                    if (idx != -1) {
                        TileMap.paintTile(a, idx, x, y);
                    }
                }
                else if (idx != -1) {
                    TileMap.paintTileAt(a, idx, TileMap.size * x, TileMap.size * y, 0x18, 1);
                    TileMap.paintTileAt(a, idx, TileMap.size * x, TileMap.size * y + 1, 0x18, 0x18);
                }
            }
        }
        if (GameScr.camX < 0x18) {
            for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++) {
                int cellIdx = TileMap.mapTileWidth * y + 1;
                if (cellIdx < 0 || cellIdx >= TileMap.intArray_npl.Length) continue;
                int idx = TileMap.intArray_npl[cellIdx] - 1;
                if (idx != -1) {
                    TileMap.paintTile(a, idx, 0, y);
                }
            }
        }
        if (GameScr.camX <= GameScr.camMaxX) {
            return;
        }
        int lastX = TileMap.mapTileWidth;
        for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++) {
            int cellIdx = TileMap.mapTileWidth * y + lastX - 2;
            if (cellIdx < 0 || cellIdx >= TileMap.intArray_npl.Length) continue;
            int idx = TileMap.intArray_npl[cellIdx] - 1;
            if (idx != -1) {
                TileMap.paintTile(a, idx, lastX - 1, y);
            }
        }
    }
    else {
        if (settings.selectedPart > 4 || TileMap.intArray_npm == null) {
            return;
        }
        for (int x = GameScr.camTileX; x < GameScr.camTileEndX; x++) {
            for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++) {
                if (x > 0 && x < TileMap.mapTileWidth - 1) {
                    int cellIdx = TileMap.mapTileWidth * y + x;
                    if (cellIdx >= 0 && cellIdx < TileMap.intArray_npm.Length && TileMap.intArray_npm[cellIdx] > 0) {
                        a.SetColor(new Color(0.5f, 0.5f, 0.5f, 1f));
                        a.FillRect(TileMap.size * x, TileMap.size * y, TileMap.size, TileMap.size);
                    }
                }
            }
        }
    }
}

// RVA: 0x34B4E0 Offset: 0x34A0E0 VA: 0x1034B4E0
public static int getTileTypeAtPixel(int a, int b) {
    try
    {
        return TileMap.intArray_npm[(b / TileMap.size) * TileMap.mapTileWidth + a / TileMap.size];
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x1034B4E0, batch 7): catch returns 1000 (mov eax,0x3e8 @0x1034B5AF)
        return 1000;
    }
}

// RVA: 0x34AA10 Offset: 0x349610 VA: 0x1034AA10
public static bool mapPhuBang() {
    int v = TileMap.mapID;
    if (v == 0x36 || v == 0x37 || v == 0x38 || v == 0x39 || v == 0x8a) {
        return false;
    }
    return v != 0xa7;
}

// RVA: 0x348E80 Offset: 0x347A80 VA: 0x10348E80
public static bool isNoPkMap() {
    int v = TileMap.mapID;
    return v == 0x2d || v == 0x2e || v == 0x30;
}

// RVA: 0x34B5F0 Offset: 0x34A1F0 VA: 0x1034B5F0
public static bool hasTileFlag(int a, int b, int c) {
    try
    {
        return (TileMap.intArray_npm[(b / TileMap.size) * TileMap.mapTileWidth + a / TileMap.size] & c) == c;
    }
    catch (Exception)
    {
        // IL2CPP (VA 0x1034B5F0, batch 7): catch returns false (xor al,al @0x1034B6C8)
        return false;
    }
}

// RVA: 0x3483E0 Offset: 0x346FE0 VA: 0x103483E0
public static BgItem getBIById(int a) {
    for (int i = 0; i < TileMap.ll_nqv.Size(); i++) {
        BgItem img = (BgItem)TileMap.ll_nqv.Get(i);
        if (img.id == a) {
            return img;
        }
    }
    return null;
}

// RVA: 0x348560 Offset: 0x347160 VA: 0x10348560
public static bool isExistMoreOne(int a) {
    if (a == 0x9c || a == 0x14a || a == 0x159 || a == 0x14e) {
        return false;
    }
    int v = TileMap.mapID;
    if (v == 0x36 || v == 0x37 || v == 0x38 || v == 0x39 || v == 0x3a || v == 0x3b || v == 0x67) {
        return false;
    }
    int count = 0;
    for (int i = 0; i < TileMap.ll_nqw.Size(); i++) {
        BgItem img = (BgItem)TileMap.ll_nqw.Get(i);
        if (img.id == a) {
            count++;
        }
    }
    return count > 2;
}

// RVA: 0x349E20 Offset: 0x348A20 VA: 0x10349E20
public static void paintTileAt(mGraphics a, int b, int c, int d, int e, int f) {
    Image[] num1;
  if (a == null || TileMap.imgTile == null || TileMap.imgTile.Length == 0) {
    return;
  }
  num1 = TileMap.imgTile;
  if (num1.Length == 1) {
    a.DrawImageClipFlipped(num1[0], 0, b * e, e, e, 0, c, d, 0);
    return;
  }
  else {
    if (b < 0 || num1.Length <= b) {
      return;
    }
    a.DrawImageSimple(num1[b], c, d, 0);
    return;
  }
}

// RVA: 0x348AE0 Offset: 0x3476E0 VA: 0x10348AE0
public static void markTileFlag(int a, int[] b, int c) {
    for (int i = 0; i < b.Length; i++) {
        if (TileMap.intArray_npl[a] == b[i]) {
            TileMap.intArray_npm[a] |= c;
            return;
        }
    }
}

// RVA: 0x348B90 Offset: 0x347790 VA: 0x10348B90
public static void loadMap(int a) {
    TileMap.mapPixelHeight = TileMap.size * TileMap.mapTileHeight;
    TileMap.mapPixelWidth = TileMap.size * TileMap.mapTileWidth;
    mSystem.println("load tile ID= " + TileMap.tileSetId);
    int row = a - 1;
    // IL2CPP (VA 0x10348B90, batch 9 P1-W6b-3): System.Exception catch over the nested loops only
    // (filter pushes 0x10abf3d4, proven by raw bytes at 0x10348D96); catch is an empty swallow.
    try
    {
    for (int i = 0; i < TileMap.mapTileHeight * TileMap.mapTileWidth; i++) {
        for (int j = 0; j < TileMap.intMatrix_nrw[row].Length; j++) {
            TileMap.markTileFlag(i, TileMap.intCube_nrx[row][j], TileMap.intMatrix_nrw[row][j]);
        }
    }
    }
    catch (Exception)
    {
        mSystem.println("Error Load Map");
        if (ServerConfig.dd_hmr != null)
        {
            ServerConfig.dd_hmr.Exit();
        }
    }
}

// RVA: 0x3484D0 Offset: 0x3470D0 VA: 0x103484D0
public static bool isInAirMap() {
    for (int i = 0; i < TileMap.intArray_nrt.Length; i++) {
        if (TileMap.mapID == TileMap.intArray_nrt[i]) {
            return true;
        }
    }
    return false;
}

// RVA: 0x3491A0 Offset: 0x347DA0 VA: 0x103491A0
public static void getTile() {
    if (imgTile != null)
    {
        for (int i = 0; i < imgTile.Length; i++)
        {
            if (imgTile[i] != null)
            {
                Image.Release(imgTile[i]);
                imgTile[i] = null;
            }
        }
        TileMap.ensureLoaded();
    }
    if (Main.typeClient != 3 && Main.typeClient != 5)
    {
        if (mGraphics.zoomLevel == 1)
        {
            imgTile = new Image[100];
            for (int i = 0; i < imgTile.Length; i++)
            {
                string name = string.Concat("/t/", tileSetId.ToString(), i < 9 ? "/t_0" : "/t_", (i + 1).ToString());
                imgTile[i] = GameCanvas.LoadImage(name);
            }
            return;
        }
        Image img = GameCanvas.LoadImageX(string.Concat("/t/", tileSetId.ToString(), "$1.png"));
        if (img == null)
        {
            img = GameCanvas.LoadImageX(string.Concat("/t/", tileSetId.ToString(), ".png"));
            if (img == null)
            {
                return;
            }
            StorageUtil.SaveText("$");
            imgTile = new Image[1];
            imgTile[0] = img;
            return;
        }
        StorageUtil.SaveText(string.Concat("x", mGraphics.zoomLevel.ToString(), "t", tileSetId.ToString()));
        imgTile = new Image[100];
        imgTile[0] = img;
        for (int i = 1; i < imgTile.Length; i++)
        {
            string name = string.Concat(new string[] { "/t/", tileSetId.ToString(), "$", (i + 1).ToString(), ".png" });
            imgTile[i] = GameCanvas.LoadImageX(name);
        }
        return;
    }
    if (mGraphics.zoomLevel == 1)
    {
        imgTile = new Image[1];
        imgTile[0] = GameCanvas.LoadImage(string.Concat("/t/", tileSetId.ToString(), ".png"));
        return;
    }
    imgTile = new Image[100];
    for (int i = 0; i < imgTile.Length; i++)
    {
        string name = string.Concat(new string[] { "/t/", tileSetId.ToString(), "/", (i + 1).ToString(), ".png" });
        imgTile[i] = GameCanvas.LoadImage(name);
    }
}

// RVA: 0x34AF80 Offset: 0x349B80 VA: 0x1034AF80
public static void loadMapFromResource(int a) {
    if (TileMap.frameData == null || !TileMap.frameData.ContainsKey(a))
    {
        throw new System.Collections.Generic.KeyNotFoundException("Map data not cached: " + a);
    }
    sbyte[] data = TileMap.frameData[a];
    if (data == null || data.Length == 0)
    {
        throw new System.Collections.Generic.KeyNotFoundException("Map data empty: " + a);
    }
    DataInputStream reader = new DataInputStream(data);
    TileMap.mapTileWidth = reader.readShort();
    TileMap.mapTileHeight = reader.readShort();
    int count = reader.read();
    if (count <= 0)
    {
        throw new Exception("Invalid map tile count: " + count);
    }
    TileMap.intArray_npl = new int[count];
    int limit = TileMap.mapTileHeight * TileMap.mapTileWidth;
    if (limit > count) limit = count;
    for (int i = 0; i < limit; i++) {
        TileMap.intArray_npl[i] = reader.readShort();
    }
    TileMap.intArray_npm = new int[TileMap.intArray_npl.Length];
}
}


