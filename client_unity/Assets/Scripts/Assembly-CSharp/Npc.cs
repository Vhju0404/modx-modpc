// Npc — MOD X - H TEAM (ModX_Game).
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


public class Npc : Char // TypeDefIndex
{
// Fields
public const sbyte BINH_KHI = 0;
public const sbyte PHONG_CU = 1;
public const sbyte TRANG_SUC = 2;
public const sbyte DUOC_PHAM = 3;
public const sbyte TAP_HOA = 4;
public const sbyte THU_KHO = 5;
public const sbyte DA_LUYEN = 6;
public NpcTemplate template; // 0x648
public int npcId; // 0x64C
public bool isFocus = true; // 0x650
public static NpcTemplate[] arrNpcTemplate; // 0x0
public int sys; // 0x654
public bool isHide; // 0x658
private int duaHauIndex; // 0x65C
private int dyEff; // 0x660
public static bool mabuEff; // 0x4
public static int tMabuEff; // 0x8
private static int[] intArray_lvd; // 0xC
private static int[] intArray_lve; // 0x10
public static int shock_scr; // 0x14
public int[] intArray_lvg; // 0x664
public int seconds; // 0x668
public long last; // 0x670
public long cur; // 0x678
public int idItem; // 0x680

// Methods

// RVA: 0x214510 Offset: 0x213110 VA: 0x10214510
static Npc() { intArray_lvd = new int[] { 1, -1, 1, -1 }; intArray_lve = new int[] { 1, -1, -1, 1 }; }

// RVA: 0x214770 Offset: 0x213370 VA: 0x10214770
public void setStatus(sbyte a, int b) {
    duaHauIndex = a;
    long now = mSystem.CurrentTimeMillis();
    cur = now;
    last = now;
    seconds = b;
}

// RVA: 0x214940 Offset: 0x213540 VA: 0x10214940
public void PaintExtra(mGraphics a) {
    if (Char.isLoadingMap)
    {
        return;
    }
    if (isHide)
    {
        return;
    }
    if (!isSelectingSkillUseAlone())
    {
        return;
    }
    if (status == 15)
    {
        return;
    }
    if (template == null)
    {
        return;
    }
    if (template.npcTemplateId == 3)
    {
        bool focused = Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this);
        int y = focused ? cy - mFont.tahoma_7.GetFontHeight() - ch - 5 : cy - mFont.tahoma_7.GetFontHeight() - ch - 3;
        mFont.tahoma_7_yellow.drawStringBorder(a, template.name, cx, y, mFont.CENTER, mFont.tahoma_7_grey);
        dyEff = 60;
        return;
    }
    if (template.npcTemplateId == 4)
    {
        return;
    }
    if (template.npcTemplateId == 50 || template.npcTemplateId == 51)
    {
        if (intArray_lvg == null || duaHauIndex < 0 || duaHauIndex >= intArray_lvg.Length)
        {
            return;
        }
        int imgH = 0;
        int imgId = intArray_lvg[duaHauIndex];
        Small small = (SmallImage.imgNew != null && imgId >= 0 && imgId < SmallImage.imgNew.Length) ? SmallImage.imgNew[imgId] : null;
        if (small != null && small.img != null)
        {
            imgH = mGraphics.GetImageHeight(small.img);
        }
        bool focused = Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this);
        int y = focused ? (cy - mFont.tahoma_7.GetFontHeight() - ch) - imgH : (cy - mFont.tahoma_7.GetFontHeight() - ch) - imgH + 8;
        mFont.tahoma_7_yellow.drawStringBorder(a, template.name, cx, y, mFont.CENTER, mFont.tahoma_7_grey);
        return;
    }
    if (template.npcTemplateId == 6)
    {
        bool focused = Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this);
        int y = focused ? cy - mFont.tahoma_7.GetFontHeight() - ch - 16 : cy - mFont.tahoma_7.GetFontHeight() - ch - 8;
        mFont.tahoma_7_yellow.drawStringBorder(a, template.name, cx, y, mFont.CENTER, mFont.tahoma_7_grey);
        return;
    }
    if (TileMap.mapID == 51)
    {
        dyEff = 65;
        return;
    }
    int yBase = template.npcTemplateId == 47 ? 47 : 15;
    int xOff = 0;
    int yOff = 0;
    if (Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this))
    {
        if (TileMap.mapID == 113)
        {
            dyEff = 65;
            return;
        }
        if (Char.GetChar().npcFocus.template.npcTemplateId == 28 || Char.GetChar().npcFocus.template.npcTemplateId == 41)
        {
            xOff = 3;
            yOff = -12;
        }
        mFont.tahoma_7_yellow.drawStringBorder(a, template.name, xOff + cx, (cy - mFont.tahoma_7.GetFontHeight() - ch) - yBase + yOff, mFont.CENTER, mFont.tahoma_7_grey);
    }
    else
    {
        yBase = template.npcTemplateId == 47 ? 40 : 8;
        if (TileMap.mapID == 113)
        {
            dyEff = 65;
            return;
        }
        if (template.npcTemplateId == 28 || template.npcTemplateId == 41)
        {
            xOff = 3;
            yOff = -12;
        }
        mFont.tahoma_7_yellow.drawStringBorder(a, template.name, xOff + cx, (cy - mFont.tahoma_7.GetFontHeight() - ch) - yBase + yOff, mFont.CENTER, mFont.tahoma_7_grey);
    }
    dyEff = 65;
}

// RVA: 0x2145D0 Offset: 0x2131D0 VA: 0x102145D0
public Npc(int a, int b, int c, int d, int e, int f) {
  avatar = f;
  isShadown = 1 != 0;
  npcId = a;
  cx = c;
  cy = d;
  returnX = c;
  returnY = d;
  status = b;
  if (a != -1 && Npc.arrNpcTemplate != null && e >= 0 && e < Npc.arrNpcTemplate.Length) {
    template = Npc.arrNpcTemplate[e];
  }
  if ((e == 0x17) || (e == 0x2a)) {
    ch = 0x2d;
  }
  if (e == 0x33) {
    isShadown = 0 != 0;
    duaHauIndex = b;
  }
  if (template != null) {
    if (template.name == null) {
      template.name = string.Empty;
    }
    template.name = Res.changeString(template.name);
  }
  return;
}

// RVA: 0x215370 Offset: 0x213F70 VA: 0x10215370 Slot: 11
public override void Update() {
    if (template == null)
    {
        return;
    }
    if (template.npcTemplateId == 0x33)
    {
        long now = mSystem.CurrentTimeMillis();
        cur = now;
        if (now - last >= 1000L)
        {
            seconds--;
            last = cur;
            if (seconds < 0)
            {
                seconds = 0;
            }
        }
    }
    if (isShadown)
    {
        setCharFallFromJump();
    }
    if (eff0 == null && Char.GetChar() != null)
    {
        sbyte[] table = new sbyte[] { -1, 9, 9, 10, 10, 11, 11 };
        bool branchX = false;
        if (Char.GetChar().taskProgress < 9)
        {
            branchX = true;
        }
        else if (Char.GetChar().taskProgress > 10)
        {
            branchX = true;
        }
        else if (Char.GetChar().nClass == null || Char.GetChar().nClass.classId < 1 || Char.GetChar().nClass.classId >= table.Length)
        {
            branchX = true;
        }
        else if (table[Char.GetChar().nClass.classId] != template.npcTemplateId)
        {
            branchX = true;
        }
        else if (Char.GetChar().taskMaint == null)
        {
            if (GameScr.efs != null && 57 < GameScr.efs.Length)
            {
                eff0 = GameScr.efs[57];
                eff0Frame = 0;
            }
        }
        else if (Char.GetChar().taskMaint != null && Char.GetChar().taskMaint.stringArray_nms != null && Char.GetChar().taskMaint.type + 1 == Char.GetChar().taskMaint.stringArray_nms.Length)
        {
            if (GameScr.efs != null && 62 < GameScr.efs.Length)
            {
                eff0 = GameScr.efs[62];
                eff0Frame = 0;
            }
        }
        if (branchX)
        {
            sbyte serverType = GameScr.GetServerType();
            if (Char.GetChar().taskMaint == null)
            {
                if (serverType == template.npcTemplateId)
                {
                    eff0Frame = 0;
                }
            }
            else if (Char.GetChar().taskMaint != null && serverType == template.npcTemplateId)
            {
                if (Char.GetChar().taskMaint.stringArray_nms != null)
                {
                    _ = Char.GetChar().taskMaint.type + 1 == Char.GetChar().taskMaint.stringArray_nms.Length;
                }
                if (GameScr.efs != null && 98 < GameScr.efs.Length)
                {
                    eff0 = GameScr.efs[98];
                    eff0Frame = 0;
                }
            }
        }
    }
    base.searchItem();
    if (TileMap.mapID == 0x33)
    {
        Char chr = Char.GetChar();
        cDir = cx <= chr.cx ? 1 : -1;
        if ((template.npcTemplateId & 1) != 0)
        {
            return;
        }
        cf = cf != 1 ? 1 : 0;
    }
}

// RVA: 0x2147E0 Offset: 0x2133E0 VA: 0x102147E0
public static void InitStatics() {
    for (int i = 0; i < GameScr.ll_hqe.Size(); i++)
    {
        Npc npc = (Npc)GameScr.ll_hqe.Get(i);
        npc.eff0 = null;
        npc.eff0Frame = -1;
    }
}

// RVA: 0x215910 Offset: 0x214510 VA: 0x10215910 Slot: 10
public override void paint(mGraphics a) {
    if (Char.isLoadingMap)
    {
        return;
    }
    if (isHide)
    {
        return;
    }
    if (!isSelectingSkillUseAlone())
    {
        return;
    }
    if (status == 15)
    {
        return;
    }
    if (cTypePk != 0)
    {
        base.paint(a);
        return;
    }
    if (template == null)
    {
        return;
    }
    if (template.npcTemplateId != 4 && template.npcTemplateId != 51 && template.npcTemplateId != 50)
    {
        a.DrawImageSimple(TileMap.image_nqz, cx, cy, 3);
    }
    if (template.npcTemplateId == 3)
    {
        SmallImage.PaintPart(a, 265, cx, cy, 0, mGraphics.HCENTER | mGraphics.BOTTOM);
        if (Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this) && ChatPopup.currChatPopup == null)
        {
            a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, cx, (cy - ch) + 4, mGraphics.BOTTOM | mGraphics.HCENTER);
        }
        dyEff = 60;
    }
    else if (template.npcTemplateId != 4)
    {
        if (template.npcTemplateId == 50 || template.npcTemplateId == 51)
        {
            if (intArray_lvg != null)
            {
                if (template.npcTemplateId == 50 && Npc.mabuEff)
                {
                    Npc.tMabuEff++;
                    if (GameCanvas.gameTick % 3 == 0)
                    {
                        EffecMn.addEff(new Effect(19, cx + Res.random_Am(-50, 50), cy, 2, 1, -1));
                    }
                    if (GameCanvas.gameTick % 15 == 0)
                    {
                        EffecMn.addEff(new Effect(18, cx + Res.random_Am(-5, 5), Res.random_Am(-90, 0) + cy, 2, 1, -1));
                    }
                    if (Npc.tMabuEff == 100)
                    {
                        GameScr.getNpcTask().startChargeBall(cx, cy);
                    }
                    if (Npc.tMabuEff == 110)
                    {
                        Npc.mabuEff = false;
                        template.npcTemplateId = 4;
                    }
                }
                int imgH = 0;
                if (duaHauIndex >= 0 && duaHauIndex < intArray_lvg.Length)
                {
                    int imgId = intArray_lvg[duaHauIndex];
                    Small small = (SmallImage.imgNew != null && imgId >= 0 && imgId < SmallImage.imgNew.Length) ? SmallImage.imgNew[imgId] : null;
                    if (small != null && small.img != null)
                    {
                        imgH = mGraphics.GetImageHeight(small.img);
                    }
                    SmallImage.PaintPart(a, imgId, cx + Res.random_Am(-1, 1), cy, 0, mGraphics.HCENTER | mGraphics.BOTTOM);
                }
                bool focused = Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this);
                if (focused && ChatPopup.currChatPopup == null)
                {
                    a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, cx, ((cy - ch) - imgH) + 7, mGraphics.BOTTOM | mGraphics.HCENTER);
                }
                int textY = ((cy - mFont.tahoma_7.GetFontHeight() - ch) - imgH) + (focused ? -20 : -12);
                mFont.tahoma_7b_white.drawStringBorder(a, NinjaUtil.FormatInt(seconds), cx, textY, mFont.CENTER, mFont.tahoma_7b_dark);
            }
        }
        else if (template.npcTemplateId == 6)
        {
            SmallImage.PaintPart(a, 545, cx, cy + 5, 0, mGraphics.HCENTER | mGraphics.BOTTOM);
            if (Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this) && ChatPopup.currChatPopup == null)
            {
                a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, cx, (cy - ch) - 9, mGraphics.BOTTOM | mGraphics.HCENTER);
            }
            string countText = string.Concat(TileMap.zoneID.ToString(), string.Empty);
            mFont.tahoma_7b_white.drawString(a, countText, cx, (cy - mFont.tahoma_7.GetFontHeight() - ch) + 19, mFont.CENTER);
        }
        else
        {
            if (GameScr.parts == null || template.headId < 0 || template.headId >= GameScr.parts.Length || template.legId < 0 || template.legId >= GameScr.parts.Length || template.bodyId < 0 || template.bodyId >= GameScr.parts.Length || cf < 0 || cf >= Char.intArrayArrayArray_fqp.Length)
            {
                return;
            }
            BodyPartSet pairA = GameScr.parts[template.headId];
            BodyPartSet pairC = GameScr.parts[template.legId];
            BodyPartSet pairB = GameScr.parts[template.bodyId];
            if (pairA == null || pairB == null || pairC == null)
            {
                return;
            }
            int[][] frameSet = Char.intArrayArrayArray_fqp[cf];
            int flipE = cDir == 1 ? 0 : 2;
            int flipF = cDir == 1 ? 0 : 24;
            PartImage entryA = pairA.entries_mjb[frameSet[0][0]];
            SmallImage.PaintPart(a, entryA.id, cDir == 1 ? entryA.dx + frameSet[0][1] + cx : cx - entryA.dx - frameSet[0][1], (entryA.dy - frameSet[0][2]) + cy, flipE, flipF);
            PartImage entryC = pairC.entries_mjb[frameSet[1][0]];
            SmallImage.PaintPart(a, entryC.id, cDir == 1 ? entryC.dx + frameSet[1][1] + cx : cx - entryC.dx - frameSet[1][1], (entryC.dy - frameSet[1][2]) + cy, flipE, flipF);
            PartImage entryB = pairB.entries_mjb[frameSet[2][0]];
            SmallImage.PaintPart(a, entryB.id, cDir == 1 ? entryB.dx + frameSet[2][1] + cx : cx - entryB.dx - frameSet[2][1], (entryB.dy - frameSet[2][2]) + cy, flipE, flipF);
            if (TileMap.mapID != 51)
            {
                int yBase = template.npcTemplateId == 47 ? 47 : 15;
                if (Char.GetChar().npcFocus != null && Char.GetChar().npcFocus.Equals(this) && ChatPopup.currChatPopup == null)
                {
                    int xOff = 0;
                    int yOff = 0;
                    NpcTemplate targetData = Char.GetChar().npcFocus.template;
                    if (targetData.npcTemplateId == 28 || targetData.npcTemplateId == 41)
                    {
                        xOff = 3;
                        yOff = -12;
                    }
                    a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, xOff + cx, yOff + 8 + (cy - yBase - ch), mGraphics.BOTTOM | mGraphics.HCENTER);
                }
            }
            dyEff = 65;
        }
    }
    if (eff0Frame < 0)
    {
        return;
    }
    if (eff0 == null || eff0.arrEfInfo == null || eff0Frame >= eff0.arrEfInfo.Length)
    {
        return;
    }
    if (cTypePk != 0)
    {
        return;
    }
    EffectInfoPaint part = eff0.arrEfInfo[eff0Frame];
    SmallImage.PaintPart(a, part.idImg, cx + part.dx, (part.dy - dyEff) + cy, 0, mGraphics.HCENTER | mGraphics.VCENTER);
    if ((GameCanvas.gameTick & 1) == 0)
    {
        eff0Frame++;
        if (eff0.arrEfInfo.Length <= eff0Frame)
        {
            eff0Frame = 0;
        }
    }
}
}


