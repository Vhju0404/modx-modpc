// CharStatusPanel — MOD X - H TEAM (ModX_Game).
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


public class CharStatusPanel : UIWidget // TypeDefIndex
{
// Fields
public static Color[] statusColors; // 0x0
public Char character; // 0x20
public int statusCount; // 0x24
public mFont font; // 0x28

// Methods

// RVA: 0x1DF6E0 Offset: 0x1DE2E0 VA: 0x101DF6E0
static CharStatusPanel() { statusColors = new Color[14] { new Color(0f, 0f, 0f, 1f), new Color(0f, 0.99609375f, 0.99609375f, 1f), new Color(1f, 0f, 0f, 1f), new Color(0.54296875f, 0f, 0.54296875f, 1f), new Color(1f, 0.92156863f, 0.015686275f, 1f), new Color(0f, 1f, 0f, 1f), new Color(0.99609375f, 0.51171875f, 0.9765625f, 1f), new Color(0.80078125f, 0.3984375f, 0f, 1f), new Color(0f, 0f, 0f, 1f), new Color(0f, 0f, 1f, 1f), new Color(1f, 0f, 0f, 1f), new Color(0f, 0f, 1f, 1f), new Color(1f, 1f, 1f, 1f), new Color(0f, 0f, 0f, 1f) }; }

// RVA: 0x1DFA10 Offset: 0x1DE610 VA: 0x101DFA10 Slot: 8
public override void Draw(mGraphics a) {
    if (character == null)
    {
        return;
    }
    a.SetArgbWithAlpha(0x298861, 0.4f);
    a.FillRect(x, y, width, height);
    if (character.isUseSkillSpec())
    {
        DrawStatusFor(a, character);
    }
    string header;
    if (character.hasRedName == false)
    {
        header = string.Concat("<color=black>", statusCount.ToString(), ". ", character.GetPlanetText(), ":</color>");
    }
    else
    {
        header = string.Concat("<color=black>", statusCount.ToString(), ".</color>");
    }
    string colorTag = (character.hasRedName == false && character.isUseSkillSpec() == false && character.cMaxHP <= 400000000) ? "white" : "yellow";
    string line1 = string.Concat(header, " <color=", colorTag, ">", character.currStrLevel, "</color>");
    string line2 = string.Concat(line1, " <color=black>[</color><color=red>", NinjaUtil.getDate2(character.cHP), "</color><color=black>/", NinjaUtil.FormatMoney(character.cMaxHP), "]</color>");
    int textY;
    if (((ZoneInfoModule)(object)ZoneInfoModule.instance).boolSettings[7].value == false)
    {
        textY = y + 5;
    }
    else
    {
        textY = y - 1;
    }
    font.drawString(a, line2, x + 2, textY, 0);
    if (character.cFlag > 0 && (int)character.cFlag < statusColors.Length)
    {
        a.SetColorWithAlpha(statusColors[(int)character.cFlag], 255f);
        a.FillRect(GameCanvas.w - height - width - 2, y + 1, height - 2, height - 2);
    }
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    if (me.charFocus == null || me.charFocus.cID != character.cID)
    {
        if (character.hasRedName == false && character.isUseSkillSpec() == false)
        {
            return;
        }
        a.SetGray(0xf9ff4a);
        a.FillRectClipped(me.cx - GameScr.camX, me.cy - GameScr.camY + 1, character.cx - GameScr.camX, character.cy - GameScr.camY);
        return;
    }
    if (CheckStatusFlag() == false)
    {
        DrawStatusFor(a, character);
    }
    a.SetGray(0xd80000);
    a.FillRectClipped(me.cx - GameScr.camX, me.cy - GameScr.camY + 1, character.cx - GameScr.camX, character.cy - GameScr.camY);
    int extra = character.cFlag < 1 ? 0 : height;
    if (GameScr.dl_hus != null && GameScr.dl_hus.texture != null)
    {
        Graphics.DrawTexture(new Rect((float)((GameCanvas.w - height - width - 2 - extra) * mGraphics.zoomLevel), (float)((y + 1) * mGraphics.zoomLevel), (float)((height - 2) * mGraphics.zoomLevel), (float)((height - 2) * mGraphics.zoomLevel)), GameScr.dl_hus.texture);
    }
}

// RVA: 0x1E0580 Offset: 0x1DF180 VA: 0x101E0580
public void BuildStatusText() {
    if (((ZoneInfoModule)(object)ZoneInfoModule.instance).boolSettings[7].value == false)
    {
        width = 0x8c;
        height = 6;
        if (mGraphics.zoomLevel == 1)
        {
            width = 0xa0;
            height = 8;
        }
        x = GameCanvas.w - width - 2;
        font = mFont.kr_kpf;
        return;
    }
    width = 0xa0;
    height = 9;
    x = GameCanvas.w - width - 2;
    font = mFont.tahoma_7;
}

// RVA: 0x1DF850 Offset: 0x1DE450 VA: 0x101DF850
public CharStatusPanel(Char a) {
    character = a;
    if (((ZoneInfoModule)(object)ZoneInfoModule.instance).boolSettings[7].value == false)
    {
        width = 0x8c;
        height = 6;
        if (mGraphics.zoomLevel == 1)
        {
            width = 0xa0;
            height = 8;
        }
        x = GameCanvas.w - width - 2;
        font = mFont.kr_kpf;
        return;
    }
    width = 0xa0;
    height = 9;
    x = GameCanvas.w - width - 2;
    font = mFont.tahoma_7;
}

// RVA: 0x1E11F0 Offset: 0x1DFDF0 VA: 0x101E11F0
public bool CheckStatusFlag() {
    if (TileMap.mapID < 0x55)
    {
        return false;
    }
    return TileMap.mapID < 0x5c;
}

// RVA: 0x1E0410 Offset: 0x1DF010 VA: 0x101E0410 Slot: 7
public override void OnAction() {
    if (character == null)
    {
        return;
    }
    Char me = Char.GetChar();
    if (me == null)
    {
        return;
    }
    me.eProtect = null;
    GameCanvas.resetBg();
        Char target = GameScr.GetCharById(character.cID);
        if (target == null)
        {
            return;
        }
        if (Char.GetChar().charFocus == target)
        {
            ((AutoController)(object)AutoController.instance).TrackChar(target);
            return;
        }
        ((AutoController)(object)AutoController.instance).UntrackChar(target);
        return;
}

// RVA: 0x1E0720 Offset: 0x1DF320 VA: 0x101E0720
private void DrawStatusFor(mGraphics a, Char b) {
    int yPos;
    if (((ZoneInfoModule)(object)ZoneInfoModule.instance).boolSettings[10].value == false)
    {
        mFont.tahoma_7_red.drawStringBorder(a, b.currStrLevel, GameCanvas.w / 2, 0x3e, 2, mFont.tahoma_7_grey);
        string moneyText = string.Concat(NinjaUtil.getDate2(b.cHP), "/", NinjaUtil.getDate2(b.cMaxHP));
        mFont.tahoma_7_red.drawStringBorder(a, moneyText, GameCanvas.w / 2, 0x48, 2, mFont.tahoma_7_grey);
        yPos = 0x52;
    }
    else
    {
        yPos = 0x55;
        GameScr.getNpcTask().paintFocusInfo(a, b, GameCanvas.w / 2 - GameScr.dl_igw.getHeight() / 2, 0x3e);
    }
    long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    if (b.isUseSkillSpec())
    {
        string text = string.Concat("Còn: ", TimeUtils.FormatDurationFull(MathUtils.MaxLong(b.buffEndTime - now, 0)), "s");
        mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
        yPos += 10;
    }
    if (b.protectEff && b.injureTime > 0)
    {
        string text = string.Concat("Khiên: ", TimeUtils.FormatDurationFull(MathUtils.MaxLong(b.injureTime - now, 0)), "s");
        mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
        yPos += 10;
    }
    if (b.isMonkey == 1 && b.skillCooldownEnd2 > 0)
    {
        string text = string.Concat("Khỉ: ", TimeUtils.FormatDurationFull(MathUtils.MaxLong(b.skillCooldownEnd2 - now, 0)), "s");
        mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
        yPos += 10;
    }
    if (now < b.skillCooldownEnd1)
    {
        string text = string.Concat("Huýt sáo: ", TimeUtils.FormatDurationFull(MathUtils.MaxLong(b.skillCooldownEnd1 - now, 0)), "s");
        mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
        yPos += 10;
    }
    if (b.hasStatusEff2 && b.statusEffectEnd2 > 0)
    {
        string text = string.Concat("Bị thôi miên: ", TimeUtils.FormatDurationFull(MathUtils.MaxLong(b.statusEffectEnd2 - now, 0)), "s");
        mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
        yPos += 10;
    }
    if (b.hasStatusEff1)
    {
        if (b.Equals(null) == false)
        {
            string text = string.Concat("Bị choáng: ", TimeUtils.FormatDurationFull(MathUtils.MaxLong(b.statusEffectEnd1 - now, 0)), "s");
            mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
            yPos += 10;
        }
    }
    if (b.isVisible)
    {
        string text = string.Concat("Bị TDHS: ", b.rideBlockCount.ToString(), "s");
        mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
        yPos += 10;
    }
    if (b.holdEffID != 0)
    {
        mFont.tahoma_7_red.drawStringBorder(a, "Bị trói", GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
        yPos += 10;
    }
    if (b.clanId != -1)
    {
        string text = string.Concat("ClanID: ", b.clanId.ToString());
        mFont.tahoma_7_red.drawStringBorder(a, text, GameCanvas.w / 2, yPos, 2, mFont.tahoma_7_grey);
    }
    return;
}
}


