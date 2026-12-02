// TileMap — MOD X - H TEAM (ModX_Game).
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


public class SelectCharScr : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public static bool isWait; // 0x0
public static SelectCharScr instance; // 0x4
public Char mychar; // 0x18
private int indexGender; // 0x1C
private int cx; // 0x20
private int cy; // 0x24
private int dy = 0x2d; // 0x28
private int[] intArray_mwa = new int[] { 0, 4, 8 }; // 0x2C
private int[] intArray_mwb = new int[] { 0, 0, 0, 0, 0, 1, 1, 1, 1, 1 }; // 0x30
private int count; // 0x34

// Methods

// RVA: 0x25F4D0 Offset: 0x25E0D0 VA: 0x1025F4D0
public SelectCharScr() {
    try {
        if (GameCanvas.lowGraphic == false) {
            SelectCharScr.LoadMap(new sbyte[] { 39, 40, 41 });
        }
        LoadMapData(new sbyte[] { 39, 40, 41 });
    } catch (Exception ex) { mSystem.println("Tao char loi " + ex.ToString()); }
    cx = 168; cy = 350;
    SmallImage.imgNew = new Small[32000];
    SmallImage.sbyteArray_nfg = new sbyte[32000];
    SmallImage.maxSmall = (short)32000;
}

// RVA: 0x260C20 Offset: 0x25F820 VA: 0x10260C20
public void doChangeMap() {
    TileMap.intArray_npl = new int[CharSelectMapData.jaggedTable1[indexGender].Length];
    for (int j = 0; j < CharSelectMapData.jaggedTable1[indexGender].Length; j++)
    {
        TileMap.intArray_npl[j] = CharSelectMapData.jaggedTable1[indexGender][j];
    }
    TileMap.intArray_npm = CharSelectMapData.jaggedTable2[indexGender];
    TileMap.mapPixelHeight = CharSelectMapData.mapPixelHeights[indexGender];
    TileMap.mapPixelWidth = CharSelectMapData.mapPixelWidths[indexGender];
    TileMap.tileSetId = CharSelectMapData.mapPixelWidths[indexGender];
    TileMap.mapTileWidth = CharSelectMapData.mapWidths[indexGender];
    TileMap.mapTileHeight = CharSelectMapData.mapHeights[indexGender];
    TileMap.tileSetId = intArray_mwa[indexGender] + 1;
    TileMap.refreshTileSet();
    TileMap.ensureLoaded();
    GameCanvas.LoadBg(intArray_mwa[indexGender]);
    GameScr.initScreenLayout(true, cx, cy);
}

// RVA: 0x25F7E0 Offset: 0x25E3E0 VA: 0x1025F7E0 Slot: 10
public void perform(int a, object b) {
    if (a == 100)
    {
        ((ServerListScreen)(object)GameCanvas.serverScr).Login_New();
    }
    else if (a == 101)
    {
        ServerListScreen.isAutoLogin = false;
        ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
    }
}

// RVA: 0x25FB40 Offset: 0x25E740 VA: 0x1025FB40 Slot: 5
public override void Paint(mGraphics a) {
    if (Controller.isStopReadMessage && !SelectCharScr.isWait)
    {
        if (!Char.isLoadingMap)
        {
            GameCanvas.PaintMenu(a);
            a.Translate(-GameScr.camX, -GameScr.camY);
            int i = 0;
            while (true)
            {
                if (CharSelectMapData.images[indexGender].Size() <= i)
                {
                    TileMap.PaintBackground(a);
                    a.DrawImageSimple(TileMap.image_nqz, GameCanvas.hw + GameScr.camX, cy + dy + 1, 3);
                    if (mychar != null)
                    {
                        mychar.paintBodyParts(a, GameCanvas.hw + GameScr.camX, cy + dy, 1, intArray_mwb[count], true);
                        mFont.tahoma_7b_yellow.drawStringBorder(a, mychar.currStrLevel, GameCanvas.hw + GameScr.camX, cy - 15, mFont.CENTER, mFont.tahoma_7_greySmall);
                    }
                    a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                    base.Paint(a);
                    return;
                }
                BgItem image = (BgItem)CharSelectMapData.images[indexGender].Get(i);
                if (image.idImage != -1 && image.layer == 1)
                {
                    image.paint(a);
                }
                i++;
            }
        }
    }
}

// RVA: 0x260300 Offset: 0x25EF00 VA: 0x10260300
public void LoadMapData(sbyte[] a) {
    try {
    if (!GameCanvas.lowGraphic)
    {
        for (int i = 0; i < a.Length; i++)
        {
            DataInputStream reader = ResourceStreamFactory.openMapStream("/mymap/mapTable" + a[i].ToString());
            Res.Log("mapTable : " + a[i].ToString());
            short count_arg = (short)(reader.readShort() & 0xFFFF);
            CharSelectMapData.images[i] = new MyVector();
            Res.Log("nItem= " + count_arg.ToString());
            for (int j = 0; j < (short)count_arg; j++)
            {
                short s1 = reader.readShort();
                short s2 = reader.readShort();
                short s3 = reader.readShort();
                BgItem effect = TileMap.getBIById(s1);
                if (effect != null)
                {
                    effect = TileMap.getBIById(s1);
                    BgItem item = new BgItem();
                    item.id = s1;
                    item.idImage = effect.idImage;
                    item.dx = effect.dx;
                    item.dy = effect.dy;
                    item.x = TileMap.size * s2;
                    item.y = TileMap.size * s3;
                    item.layer = effect.layer;
                    CharSelectMapData.images[i].Add(item);
                    if (!BgItem.imgNew.ContainsKey(item.idImage.ToString() + string.Empty))
                    {
                    try {
                        Image image = GameCanvas.LoadImage("/mapBackGround/" + item.idImage.ToString() + ".png");
                        if (image != null)
                        {
                            BgItem.imgNew.Put(item.idImage.ToString() + string.Empty, image);
                        }
                        else
                        {
                            image = Image.FromPixels(new int[1], 1, 1, true);
                            BgItem.imgNew.Put(item.idImage.ToString() + string.Empty, image);
                            ((Service)(object)Service.GetInstance()).requestImageById(item.idImage);
                        }
                    } catch (Exception) {
                        Image image = GameCanvas.LoadImage("/mapBackGround/" + item.idImage.ToString() + ".png");
                        if (image == null)
                        {
                            image = Image.FromPixels(new int[1], 1, 1, true);
                            ((Service)(object)Service.GetInstance()).requestImageById(item.idImage);
                        }
                        BgItem.imgNew.Put(item.idImage.ToString() + string.Empty, image);
                    }
                    BgItem.vKeysLast.Add(item.idImage.ToString() + string.Empty);
                    }
                    if (!BgItem.Exists(item.idImage.ToString() + string.Empty))
                    {
                        BgItem.vKeysNew.Add(item.idImage.ToString() + string.Empty);
                    }
                    item.Load();
                }
            }
        }
    }
    } catch (Exception ex) {
        Res.Log("LOI TAI loadMapTableFromResource" + ex.ToString());
    }
}

// RVA: 0x25FA60 Offset: 0x25E660 VA: 0x1025FA60 Slot: 9
public override void unLoad() {
    bool ch1;
    Socks5Session num2s;
    int num2i;
  base.unLoad();
  num2s = Socks5Session.GetInstance();
    ch1 = num2s.IsConnected();
    if (ch1 == false) {
      SelectCharScr.isWait = true;
      num2i = count + 1;
      count = num2i;
      if (0x32 < num2i) {
        ServerListScreen.updateDeleteData();
        count = 0;
        return;
      }
    }
    else {
      SelectCharScr.isWait = false;
      num2i = count + 1;
      count = num2i;
      if (intArray_mwb.Length + -1 < num2i) {
        count = 0;
      }
    }
    return;
}


// RVA: 0x260FC0 Offset: 0x25FBC0 VA: 0x10260FC0
public void SetFocusEntity(Char a) {
    mychar = new Char();
    mychar.planet = a.planet;
    indexGender = a.planet;
    mychar.headPartId = a.headPartId;
    mychar.indexSpareSs = a.indexSpareSs;
    mychar.legPartId = a.legPartId;
    mychar.bodyPartId = a.bodyPartId;
    mychar.modPartId = a.modPartId;
    mychar.currStrLevel = a.currStrLevel;
    UpdateAlt();
}

// RVA: 0x25F8B0 Offset: 0x25E4B0 VA: 0x1025F8B0 Slot: 8
public override void UpdateAlt() {
    GameCanvas.menu.showMenu = false;
    GameCanvas.CloseMenu();
    GameScr.getNpcTask().updateChatVip();
    base.UpdateAlt();
    doChangeMap();
    Char.isLoadingMap = false;
    ServerListScreen.countDieConnect = 0;
    center = new Command(mResources.SELECT, this, 100, null);
    left = new Command(mResources.BACK, this, 101, null);
}

// RVA: 0x25FF50 Offset: 0x25EB50 VA: 0x1025FF50
public static void LoadMap(sbyte[] a) {
    Res.Log("newwwwwwwwww =============");
    for (int i = 0; i < a.Length; i++)
    {
        DataInputStream reader = ResourceStreamFactory.openMapStream("/mymap/" + a[i].ToString());
        CharSelectMapData.mapWidths[i] = reader.ReadInt3() & 0xFFFF;
        CharSelectMapData.mapHeights[i] = reader.ReadInt3() & 0xFFFF;
        Res.Log("Thong TIn : " + CharSelectMapData.mapWidths[i].ToString() + "::" + CharSelectMapData.mapHeights[i].ToString());
        CharSelectMapData.jaggedTable1[i] = new int[reader.readInt()];
        Res.Log("lent= " + CharSelectMapData.jaggedTable1[i].Length.ToString());
        for (int j = 0; j < CharSelectMapData.mapHeights[i] * CharSelectMapData.mapWidths[i]; j++)
        {
            CharSelectMapData.jaggedTable1[i][j] = reader.ReadInt3();
        }
        CharSelectMapData.jaggedTable2[i] = new int[CharSelectMapData.jaggedTable1[i].Length];
    }
}
}


