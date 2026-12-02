// MapLoader — MOD X - H TEAM (ModX_Game).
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


public class CreateCharScr : mScreen, ICommandHandler // TypeDefIndex
{
// Fields
public static CreateCharScr instance; // 0x0
public static bool isCreateChar; // 0x4
public static TField tAddName; // 0x8
public static int indexGender; // 0xC
public static int indexHair; // 0x10
public static int selected; // 0x14
public static int[][] intArrayArray_gtm; // 0x18
public static int[] intArray_gtn; // 0x1C
public static int[] intArray_gto; // 0x20
private int yButton; // 0x18
private int disY; // 0x1C
private int[] intArray_gtr; // 0x20
public int yBegin; // 0x24
private int curIndex; // 0x28
private int cx; // 0x2C
private int cy; // 0x30
private int dy; // 0x34
private int cp1; // 0x38

// Methods

// RVA: 0x36EE70 Offset: 0x36DA70 VA: 0x1036EE70 Slot: 5
public override void Paint(mGraphics a) {
    if (Char.isLoadingMap)
    {
        return;
    }
    GameCanvas.PaintMenu(a);
        a.Translate(-GameScr.camX, -GameScr.camY);
        if (!GameCanvas.lowGraphic && CharSelectMapData.images != null && CreateCharScr.indexGender >= 0 && CreateCharScr.indexGender < CharSelectMapData.images.Length && CharSelectMapData.images[CreateCharScr.indexGender] != null)
        {
            MyVector layers = CharSelectMapData.images[CreateCharScr.indexGender];
            for (int i = 0; i < layers.Size(); i++)
            {
                BgItem img = (BgItem)layers.Get(i);
                if (img != null && img.idImage != -1 && img.layer == 1)
                {
                    img.paint(a);
                }
            }
        }
    TileMap.PaintBackground(a);
    int spacing = 20;
    if (GameCanvas.w != 0x80)
    {
        spacing = 30;
    }
        BodyPartSet pair0 = GameScr.parts[CreateCharScr.intArrayArray_gtm[CreateCharScr.indexGender][CreateCharScr.indexHair]];
        BodyPartSet pair1 = GameScr.parts[CreateCharScr.intArray_gtn[CreateCharScr.indexGender]];
        BodyPartSet pair2 = GameScr.parts[CreateCharScr.intArray_gto[CreateCharScr.indexGender]];
        a.DrawImageSimple(TileMap.image_nqz, curIndex, cy + cx, 3);
        int[][] frameSet = Char.intArrayArrayArray_fqp[cp1];
        PartImage e0 = pair0.entries_mjb[frameSet[0][0]];
        SmallImage.PaintPart(a, e0.id, e0.dx + frameSet[0][1] + curIndex, (e0.dy - frameSet[0][2]) + cy + cx, 0, 0);
        PartImage e1 = pair1.entries_mjb[frameSet[1][0]];
        SmallImage.PaintPart(a, e1.id, e1.dx + frameSet[1][1] + curIndex, (e1.dy - frameSet[1][2]) + cy + cx, 0, 0);
        PartImage e2 = pair2.entries_mjb[frameSet[2][0]];
        SmallImage.PaintPart(a, e2.id, e2.dx + frameSet[2][1] + curIndex, (e2.dy - frameSet[2][2]) + cy + cx, 0, 0);
        if (!GameCanvas.lowGraphic && CharSelectMapData.images != null && CreateCharScr.indexGender >= 0 && CreateCharScr.indexGender < CharSelectMapData.images.Length && CharSelectMapData.images[CreateCharScr.indexGender] != null)
        {
            MyVector layers = CharSelectMapData.images[CreateCharScr.indexGender];
            for (int i = 0; i < layers.Size(); i++)
            {
                BgItem img = (BgItem)layers.Get(i);
                if (img != null && img.idImage != -1 && img.layer == 3)
                {
                    img.paint(a);
                }
            }
        }
        int clipH = a.getClipY();
        int trX = a.GetTranslateX();
        a.Translate(-clipH, -trX);
        if (GameCanvas.w < 200)
        {
            GameCanvas.paintz.DrawBoxAlt(GameScr.dialogX, GameScr.dialogY, GameScr.dialogWidth, GameScr.dialogHeight, a);
            int[][] fs0 = Char.intArrayArrayArray_fqp[0];
            PartImage b0 = pair0.entries_mjb[fs0[0][0]];
            SmallImage.PaintPart(a, b0.id, b0.dx + GameCanvas.w / 2 + fs0[0][1], ((spacing + 10) * 3 + b0.dy) - fs0[0][2] + cy + GameScr.dialogY, 0, 0);
            PartImage b1 = pair1.entries_mjb[fs0[1][0]];
            SmallImage.PaintPart(a, b1.id, b1.dx + GameCanvas.w / 2 + fs0[1][1], ((spacing + 10) * 3 + b1.dy) - fs0[1][2] + cy + GameScr.dialogY, 0, 0);
            PartImage b2 = pair2.entries_mjb[fs0[2][0]];
            SmallImage.PaintPart(a, b2.id, b2.dx + GameCanvas.w / 2 + fs0[2][1], ((spacing + 10) * 3 + b2.dy) - fs0[2][2] + cy + GameScr.dialogY, 0, 0);
            for (int i = 0; i < mResources.stringArray_lcp.Length; i++)
            {
                if (CreateCharScr.selected == i)
                {
                    a.DrawImageClipFlipped(GameScr.dl_iag, 0, 0, 13, 16, 2, (GameCanvas.gameTick % 7 > 3 ? 1 : 0) + 10 + GameScr.dialogX, spacing * i + 35 + GameScr.dialogY, GraphicsAnchors.anchorCenter);
                    a.DrawImageClipFlipped(GameScr.dl_iag, 0, 0, 13, 16, 0, ((GameCanvas.gameTick % 7 < 4 ? 1 : 0) - 11) + GameScr.dialogX + GameScr.dialogWidth, spacing * i + 35 + GameScr.dialogY, GraphicsAnchors.anchorCenter);
                }
                mFont.tahoma_7b_dark.drawString(a, mResources.stringArray_lcp[i], GameScr.dialogX + 20, GameScr.dialogY + spacing * i + 30, 0);
            }
            mFont.tahoma_7b_dark.drawString(a, mResources.stringArray_lcq[CreateCharScr.indexGender], GameScr.dialogX + 70, GameScr.dialogY + spacing + 30, mFont.LEFT);
            mFont.tahoma_7b_dark.drawString(a, mResources.stringArrayArray_lnx[CreateCharScr.indexGender][CreateCharScr.indexHair], GameScr.dialogX + 55, GameScr.dialogY + spacing * 2 + 30, mFont.LEFT);
        }
        else
        {
            if (!Main.isPC)
            {
                yButton = 110;
                disY = 60;
                if (mGraphics.addYWhenOpenKeyBoard == 0)
                {
                    if (GameCanvas.h < GameCanvas.w)
                    {
                        yButton = 100;
                        disY = 45;
                    }
                }
                else if (GameCanvas.h < GameCanvas.w)
                {
                    yButton = spacing * 3 + 15 + pair2.entries_mjb[Char.intArrayArrayArray_fqp[0][2][0]].dy + cy + GameScr.dialogY;
                    disY = 35;
                }
                CreateCharScr.tAddName.y = (yButton - CreateCharScr.tAddName.height) - disY + 5;
            }
            else
            {
                yButton = 110;
                disY = 60;
                if (GameCanvas.h < GameCanvas.w)
                {
                    yButton = 100;
                    disY = 45;
                }
                CreateCharScr.tAddName.y = yBegin;
            }
            for (int i = 0; i < 3; i++)
            {
                Image icon;
                if (i == CreateCharScr.indexGender)
                {
                    if (CreateCharScr.selected == 1)
                    {
                        int off = -19;
                        if (GameCanvas.gameTick % 7 < 4)
                        {
                            off = -20;
                        }
                        a.DrawImageClipFlipped(GameScr.dl_iag, 0, 0, 13, 16, 4, GameCanvas.w / 2 + i * 78 - 78, yButton + off, GraphicsAnchors.anchorCenter);
                    }
                    icon = GameScr.dl_hvm;
                }
                else
                {
                    icon = GameScr.dl_hvl;
                }
                a.DrawImageSimple(icon, GameCanvas.w / 2 + i * 78 - 78, yButton, 3);
                mFont.tahoma_7b_dark.drawString(a, mResources.stringArray_lcq[i], i * 78 + GameCanvas.w / 2 - 78, yButton - 5, mFont.CENTER);
            }
            for (int i = 0; i < 3; i++)
            {
                Image icon;
                if (i == CreateCharScr.indexHair)
                {
                    if (CreateCharScr.selected == 2)
                    {
                        int off = -19;
                        if (GameCanvas.gameTick % 7 < 4)
                        {
                            off = -20;
                        }
                        a.DrawImageClipFlipped(GameScr.dl_iag, 0, 0, 13, 16, 4, GameCanvas.w / 2 + i * 78 - 78, off + disY + yButton, GraphicsAnchors.anchorCenter);
                    }
                    icon = GameScr.dl_hvm;
                }
                else
                {
                    icon = GameScr.dl_hvl;
                }
                a.DrawImageSimple(icon, GameCanvas.w / 2 + i * 78 - 78, disY + yButton, 3);
                mFont.tahoma_7b_dark.drawString(a, mResources.stringArrayArray_lnx[CreateCharScr.indexGender][i], i * 78 + GameCanvas.w / 2 - 78, disY + yButton - 5, mFont.CENTER);
            }
        }
        CreateCharScr.tAddName.DrawIcon(a);
        a.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        base.Paint(a);
}

// RVA: 0x3723D0 Offset: 0x370FD0 VA: 0x103723D0
public void switchToMe() {
    if (CharSelectMapData.jaggedTable1 != null && indexGender >= 0 && indexGender < CharSelectMapData.jaggedTable1.Length && CharSelectMapData.jaggedTable1[indexGender] != null)
    {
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
    }
    TileMap.tileSetId = intArray_gtr[indexGender] + 1;
    TileMap.refreshTileSet();
    TileMap.ensureLoaded();
    GameCanvas.LoadBg(intArray_gtr[indexGender]);
    GameScr.initScreenLayout(false, curIndex, cx);
}

// RVA: 0x3716B0 Offset: 0x3702B0 VA: 0x103716B0
public static void LoadMapData(sbyte[] a) {
    mSystem.println("newwwwwwwwww =============");
    for (int i = 0; i < a.Length; i++)
    {
        DataInputStream reader = ResourceStreamFactory.openMapStream(string.Concat("/mymap/", a[i].ToString()));
        if (reader == null || reader.r == null)
        {
            continue;
        }
        CharSelectMapData.mapWidths[i] = reader.r.ReadByteAlt();
        CharSelectMapData.mapHeights[i] = reader.r.ReadByteAlt();
        _ = "Thong TIn : " + CharSelectMapData.mapWidths[i] + "::" + CharSelectMapData.mapHeights[i];
        CharSelectMapData.jaggedTable1[i] = new int[reader.r.readInt()];
        _ = "lent= " + CharSelectMapData.jaggedTable1[i].Length;
        int j = 0;
        int limit = CharSelectMapData.mapHeights[i] * CharSelectMapData.mapWidths[i];
        while (j < limit && j < CharSelectMapData.jaggedTable1[i].Length)
        {
            CharSelectMapData.jaggedTable1[i][j] = reader.ReadInt3();
            j++;
        }
        CharSelectMapData.jaggedTable2[i] = new int[CharSelectMapData.jaggedTable1[i].Length];
    }
}

// RVA: 0x36DE50 Offset: 0x36CA50 VA: 0x1036DE50
public CreateCharScr() {
    int[] num1 = new int[3];
    num1[1] = 4;
    num1[2] = 8;
    intArray_gtr = num1;
    curIndex = 0xa8;
    cx = 0x15e;
    cy = 0x2d;
    if (GameCanvas.loginScr == null) {
        GameCanvas.loginScr = new LoginScr();
    }
    try {
        if (GameCanvas.lowGraphic == false) {
            LoadMapData(new sbyte[3] { 39, 40, 41 });
        }
        LoadMapTable(new sbyte[3] { 39, 40, 41 });
    } catch (Exception e) {
        // p2-s23: native catch handler 0x1036e0c9 builds Concat2 ("Tao char loi " + ex) then
        // DISCARDS it — no println call (Rizin + Capstone agree). Pass-1 #7 added a println here
        // on the (refuted) "inlined-empty-println" theory; the original IL is Concat2 + pop.
        _ = "Tao char loi " + e.ToString();
    }
    // Round 2 P0-2: ctor tail 0x1036E11A-0x1036E73C (Group C report). tAddName was
    // never created, so the create-char screen NREd on first use.
    if (GameCanvas.w <= 200) {
        GameScr.layoutCenteredDialog(128, 100);
        GameScr.dialogX = (GameCanvas.w - 128) / 2;
        GameScr.dialogY = 10;
        cx = cx + 15;
        cy = cy - 15;
    }
    CreateCharScr.indexGender = 1;
    CreateCharScr.tAddName = new TField();
    CreateCharScr.tAddName.width = GameCanvas.loginScr.tfUser.width;
    if (GameCanvas.w < 200) {
        CreateCharScr.tAddName.width = 60;
    }
    CreateCharScr.tAddName.height = mScreen.ITEM_HEIGHT + 2;
    if (GameCanvas.w < 200) {
        CreateCharScr.tAddName.x = GameScr.dialogX + 45;
        CreateCharScr.tAddName.y = GameScr.dialogY + 12;
    } else {
        CreateCharScr.tAddName.x = GameCanvas.w / 2 - CreateCharScr.tAddName.width / 2;
        CreateCharScr.tAddName.y = 35;
    }
    if (!GameCanvas.isTouch) {
        CreateCharScr.tAddName.isFocused = true;
    }
    // MOD call 0x10347BE0 (report's setIputType) is src's keyPressedAny (same VA).
    CreateCharScr.tAddName.keyPressedAny(TField.TYPE_ANY);
    if (CreateCharScr.tAddName.GetText().Equals("@") && GameCanvas.loginScr != null && GameCanvas.loginScr.tfUser != null && !string.IsNullOrEmpty(GameCanvas.loginScr.tfUser.text)) {
        int atIdx = GameCanvas.loginScr.tfUser.text.IndexOf("@");
        if (atIdx >= 0) {
            CreateCharScr.tAddName.SetText(GameCanvas.loginScr.tfUser.text.Substring(0, atIdx));
        }
    }
    CreateCharScr.tAddName.hintText = mResources.char_name;
    CreateCharScr.indexGender = 1;
    CreateCharScr.indexHair = 0;
    center = new Command(mResources.NEWCHAR, this, 8000, null);
    left = new Command(mResources.BACK, this, 8001, null);
    if (!GameCanvas.isTouch) {
        right = CreateCharScr.tAddName.button_noc;
    }
    yBegin = CreateCharScr.tAddName.y;
}

// RVA: 0x36E760 Offset: 0x36D360 VA: 0x1036E760 Slot: 10
public void perform(int a, object b) {
    if (a < 8002)
    {
        if (a == 8000)
        {
            string text = tAddName != null ? tAddName.text : string.Empty;
            if (string.IsNullOrEmpty(text))
            {
                GameCanvas.ShowInfo(mResources.char_name_blank);
                return;
            }
            if (text.Length < 5)
            {
                GameCanvas.ShowInfo(mResources.char_name_short);
                return;
            }
            if (text.Length > 15)
            {
                GameCanvas.ShowInfo(mResources.char_name_long);
                return;
            }
            TopNotifyBanner.Start();
            Service service = (Service)(object)Service.GetInstance();
            service.SendTextData(text, indexGender, intArrayArray_gtm[indexGender][indexHair]);
            return;
        }
        if (a != 8001)
        {
            return;
        }
        if (GameCanvas.loginScr != null && GameCanvas.loginScr.isLogin2)
        {
            GameCanvas.ShowConfirm(mResources.note, new Command(mResources.YES, this, 10019, null), new Command(mResources.NO, this, 10020, null));
            return;
        }
        ((Socks5Session)(object)Socks5Session.GetInstance()).Close();
        ServerListScreen.isAutoLogin = false;
    }
    else
    {
        if (a != 10019)
        {
            if (a != 10020)
            {
                return;
            }
            GameCanvas.CloseMenu();
            return;
        }
        ((Socks5Session)(object)Socks5Session.GetInstance()).Close();
        GameCanvas.CloseMenu();
        ServerListScreen.isAutoLogin = false;
    }
    ((ServerListScreen)(object)GameCanvas.serverScr).UpdateAlt();
}

// RVA: 0x36DC70 Offset: 0x36C870 VA: 0x1036DC70
static CreateCharScr() {
    isCreateChar = false;
    intArrayArray_gtm = new int[3][]
    {
        new int[3] { 64, 30, 31 },
        new int[3] { 9, 29, 32 },
        new int[3] { 6, 27, 28 }
    };
    intArray_gtn = new int[3] { 2, 13, 8 };
    intArray_gto = new int[3] { 1, 12, 7 };
}

// RVA: 0x370970 Offset: 0x36F570 VA: 0x10370970 Slot: 7
public override void keyPress(int a) {
    tAddName.keyPressed(a);
}

// RVA: 0x3709E0 Offset: 0x36F5E0 VA: 0x103709E0 Slot: 4
public override void Update() {
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x15 : 2])
    {
        selected = selected - 1;
        if (selected < 0)
        {
            selected = mResources.stringArray_lcp.Length - 1;
        }
    }
    if (GameCanvas.boolArray_hfq[Main.isPC ? 0x16 : 8])
    {
        selected = selected + 1;
        if (mResources.stringArray_lcp.Length <= selected)
        {
            selected = 0;
        }
    }
    if (selected == 0)
    {
        if (!GameCanvas.isTouch)
        {
            right = tAddName.button_noc;
        }
        tAddName.setPasswordTest();
    }
    if (selected == 1)
    {
        if (GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4])
        {
            indexGender = indexGender - 1;
            if (indexGender < 0)
            {
                indexGender = mResources.stringArray_lcq.Length - 1;
            }
            switchToMe();
        }
        if (GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6])
        {
            indexGender = indexGender + 1;
            if (mResources.stringArray_lcq.Length - 1 < indexGender)
            {
                indexGender = 0;
            }
            switchToMe();
        }
        right = null;
    }
    if (selected == 2)
    {
        if (GameCanvas.boolArray_hfq[Main.isPC ? 0x17 : 4])
        {
            indexHair = indexHair - 1;
            if (indexHair < 0)
            {
                indexHair = mResources.stringArrayArray_lnx[0].Length - 1;
            }
        }
        if (GameCanvas.boolArray_hfq[Main.isPC ? 0x18 : 6])
        {
            indexHair = indexHair + 1;
            if (mResources.stringArrayArray_lnx[0].Length - 1 < indexHair)
            {
                indexHair = 0;
            }
        }
        right = null;
    }
    if (GameCanvas.isPointerClick)
    {
        int h1 = GameCanvas.w <= GameCanvas.h ? 0x3c : 0x28;
        int h2 = GameCanvas.w <= GameCanvas.h ? 0x6e : 100;
        if (GameCanvas.isPointer(GameCanvas.w / 2 - 0x75, 0xf, 0xea, 0x50))
        {
            selected = 0;
            tAddName.isFocused = true;
        }
        if (GameCanvas.isPointer(GameCanvas.w / 2 - 0x75, h2 - 0x1e, 0xea, h1 + 5))
        {
            selected = 1;
            int old = indexGender;
            indexGender = (GameCanvas.px - GameCanvas.w / 2 + 0x75) / 0x4e;
            if (indexGender < 0)
            {
                indexGender = 0;
            }
            if (mResources.stringArray_lcq.Length - 1 < indexGender)
            {
                indexGender = mResources.stringArray_lcq.Length - 1;
            }
            if (old != indexGender)
            {
                switchToMe();
            }
        }
        if (GameCanvas.isPointer(GameCanvas.w / 2 - 0x75, h1 - 0x19 + h2, 0xea, 0x41))
        {
            selected = 2;
            int old = indexHair;
            indexHair = (GameCanvas.px - GameCanvas.w / 2 + 0x75) / 0x4e;
            if (indexHair < 0)
            {
                indexHair = 0;
            }
            if (mResources.stringArrayArray_lnx[0].Length - 1 < indexHair)
            {
                indexHair = mResources.stringArrayArray_lnx[0].Length - 1;
            }
            if (old != selected)
            {
                switchToMe();
            }
        }
    }
    base.Update();
    GameCanvas.updateBG();
    GameCanvas.clearKeyPressed();
}

// RVA: 0x371600 Offset: 0x370200 VA: 0x10371600
public static CreateCharScr Instance() {
    if (instance == null)
    {
        instance = new CreateCharScr();
    }
    return instance;
}

// RVA: 0x36EC10 Offset: 0x36D810 VA: 0x1036EC10 Slot: 8
public override void UpdateAlt() {
    LoginScr.isContinueToLogin = false;
        GameCanvas.menu.showMenu = false;
        GameCanvas.CloseMenu();
        base.UpdateAlt();
        indexGender = Res.random_Am(0, 3);
        indexHair = Res.random_Am(0, 3);
        switchToMe();
        Char.isLoadingMap = false;
        tAddName.setFocus(true);
        ServerListScreen.countDieConnect = 0;
        return;
}

// RVA: 0x36EDA0 Offset: 0x36D9A0 VA: 0x1036EDA0 Slot: 9
public override void unLoad() {
    dy = dy + 1;
    if (30 < dy)
    {
        dy = 0;
    }
    cp1 = 4 < dy % 15 ? 1 : 0;
    tAddName.setPasswordTest();
    if (selected != 0)
    {
        tAddName.isFocused = false;
    }
}

// RVA: 0x371A70 Offset: 0x370670 VA: 0x10371A70
public void LoadMapTable(sbyte[] a) {
    try {
    if (!GameCanvas.lowGraphic)
    {
        for (int i = 0; i < a.Length; i++)
        {
            DataInputStream reader = ResourceStreamFactory.openMapStream(string.Concat("/mymap/mapTable", a[i].ToString()));
            // p2-s23: native 0x10371bdd builds Concat2 then DISCARDS it — no println call.
            // The "nItem= " println (0x10371cc2) and "item null" println (0x10371d71) SURVIVE in
            // the same function, so empty-call elimination cannot explain the absence (Rizin +
            // Capstone agree). Original IL: Concat2 + pop. Pass-1 #10 added a spurious println.
            _ = "mapTable : " + a[i];
            short count = reader.r.ReadShort();
            CharSelectMapData.images[i] = new MyVector();
            mSystem.println("nItem= " + count.ToString());
            for (int k = 0; k < count; k++)
            {
                short s1 = reader.readShort();
                short s2 = reader.readShort();
                short s3 = reader.readShort();
                if (TileMap.getBIById(s1) == null)
                {
                    mSystem.println("item null");
                    continue;
                }
                BgItem effect = TileMap.getBIById(s1);
                BgItem entry = new BgItem();
                entry.id = s1;
                entry.idImage = effect.idImage;
                entry.dx = effect.dx;
                entry.dy = effect.dy;
                entry.x = TileMap.size * s2;
                entry.y = TileMap.size * s3;
                entry.layer = effect.layer;
                CharSelectMapData.images[i].Add(entry);
                string key = entry.idImage.ToString() + string.Empty;
                try {
                if (!BgItem.imgNew.ContainsKey(key))
                {
                    Image img = GameCanvas.LoadImage(string.Concat("/mapBackGround/", entry.idImage.ToString(), ".png"));
                    if (img == null)
                    {
                        BgItem.imgNew.Put(key, Image.FromPixels(new int[1], 1, 1, true));
                        ((Service)(object)Service.GetInstance()).requestImageById(entry.idImage);
                    }
                    else
                    {
                        BgItem.imgNew.Put(key, img);
                    }
                    BgItem.vKeysLast.Add(key);
                }
                } catch (Exception) {
                {
                    Image img = GameCanvas.LoadImage(string.Concat("/mapBackGround/", entry.idImage.ToString(), ".png"));
                    if (img == null)
                    {
                        BgItem.imgNew.Put(key, Image.FromPixels(new int[1], 1, 1, true));
                        ((Service)(object)Service.GetInstance()).requestImageById(entry.idImage);
                    }
                    else
                    {
                        BgItem.imgNew.Put(key, img);
                    }
                    BgItem.vKeysLast.Add(key);
                }
                }
                if (!BgItem.Exists(key))
                {
                    BgItem.vKeysNew.Add(key);
                }
                entry.Load();
            }
        }
    }
    } catch (Exception e) {
        // p2-s23: native outer-catch handler 0x10372310 builds Concat2 then DISCARDS it — no
        // println call (Rizin + Capstone agree). Pass-1 #11 added a spurious println on the
        // refuted "inlined-empty-println" theory. Original IL: Concat2 + pop.
        _ = "LOI TAI loadMapTableFromResource" + e.ToString();
    }
}
}


