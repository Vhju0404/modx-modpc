// Skill — MOD X - H TEAM (ModX_Game).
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


public class Skill
{
// Fields
public const sbyte ATT_STAND = 0;
public const sbyte ATT_FLY = 1;
public const sbyte SKILL_AUTO_USE = 0;
public const sbyte SKILL_CLICK_USE_ATTACK = 1;
public const sbyte SKILL_CLICK_USE_BUFF = 2;
public const sbyte SKILL_CLICK_NPC = 3;
public const sbyte SKILL_CLICK_LIVE = 4;
public SkillTemplate template; // 0x8
public short skillId; // 0xC
public int point; // 0x10
public long powRequire; // 0x18
public int coolDown; // 0x20
public long lastTimeUseThisSkill; // 0x28
public int dx; // 0x30
public int dy; // 0x34
public int maxFight; // 0x38
public int manaUse; // 0x3C
public EffectTemplate[] options; // 0x40
public bool paintCanNotUseSkill; // 0x44
public short damage; // 0x46
public string moreInfo; // 0x48
public short price; // 0x4C
public short curExp; // 0x4E

// Methods

// RVA: 0x29BDE0 Offset: 0x29A9E0 VA: 0x1029BDE0
public string strCurExp() {
    int local_8;
    short sh1;
    string var2;
    string var3;
    string var4;
    string var5;
  if (curExp < 1000) {
    local_8 = (int)curExp / 10;
    sh1 = curExp;
    if ((int)curExp % 10 != 0) {
      var2 = local_8.ToString();
      var3 = ".";
      local_8 = ((int)sh1 % 10) % 10;
      var4 = local_8.ToString();
      var5 = "%";
      return string.Concat(var2, var3, var4, var5);
    }
    local_8 = (int)sh1 / 10;
    var2 = local_8.ToString();
    var3 = "%";
    return string.Concat(var2, var3);
  }
  return "MAX";
}

// RVA: 0x29BF20 Offset: 0x29AB20 VA: 0x1029BF20
public string strTimeReplay() {
    int local_8;
    int num4;
    string var1;
    string var2;
    string var3;
  num4 = coolDown;
  if (num4 != (num4 / 1000) * 1000) {
    local_8 = coolDown / 1000;
    num4 = num4 % 1000;
    var1 = local_8.ToString();
    var2 = ".";
    if (num4 == (num4 / 100) * 100) {
      local_8 = num4 / 100;
    }
    else {
      local_8 = num4 / 10;
    }
    local_8 = local_8 + (num4 >> 0x1f);
    local_8 = local_8 - (local_8 >> 0x1f);
    var3 = local_8.ToString();
    return string.Concat(var1, var2, var3);
  }
  local_8 = num4 / 1000;
  var1 = local_8.ToString();
  return string.Concat(var1, string.Empty);
}

// RVA: 0x29C070 Offset: 0x29AC70 VA: 0x1029C070 Slot: 4
public virtual void paint(int a, int b, mGraphics c) {
    if (template == null)
    {
        return;
    }
    SmallImage.PaintPart(c, template.iconId, a, b, 0, GraphicsAnchors.anchorCenter);
    long now = TimeUtils.GetCurrentTimeMillis();
    if (template.type == 0xc)
    {
        Char ch = Char.GetChar();
        if (ch.mobMe != null)
        {
            Char ch2 = Char.GetChar();
            if (ch2.bossTimerEnd > 0)
            {
                long remain = MathUtils.MaxLong(Char.GetChar().bossTimerEnd - now, 0);
                string text = TimeUtils.FormatDurationFull(remain) + "s";
                mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
            }
        }
    }
    else if (template.type == 0xd)
    {
        Char ch = Char.GetChar();
        if (ch.isMonkey == 1)
        {
            Char ch2 = Char.GetChar();
            if (ch2.skillCooldownEnd2 > 0)
            {
                long remain = MathUtils.MaxLong(Char.GetChar().skillCooldownEnd2 - now, 0);
                string text = TimeUtils.FormatDurationFull(remain) + "s";
                mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
            }
        }
    }
    else
    {
        switch (template.type)
        {
            case 0x13:
            {
                Char ch = Char.GetChar();
                if (ch.protectEff)
                {
                    Char ch2 = Char.GetChar();
                    if (ch2.injureTime > 0)
                    {
                        long remain = MathUtils.MaxLong(Char.GetChar().injureTime - now, 0);
                        string text = TimeUtils.FormatDurationFull(remain) + "s";
                        mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
                    }
                }
                break;
            }
            case 0x15:
            {
                Char ch = Char.GetChar();
                if (now <= ch.skillCooldownEnd1)
                {
                    long remain = MathUtils.MaxLong(Char.GetChar().skillCooldownEnd1 - now, 0);
                    string text = TimeUtils.FormatDurationFull(remain) + "s";
                    mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
                }
                break;
            }
            case 0x17:
            {
                Char ch = Char.GetChar();
                if (ch.holder)
                {
                    Char ch2 = Char.GetChar();
                    if (ch2.jumpStartTime > 0)
                    {
                        Char ch3 = Char.GetChar();
                        if (ch3.mobHold == null)
                        {
                            Char ch4 = Char.GetChar();
                            if (ch4.lastNormalSkill == null)
                            {
                                break;
                            }
                        }
                        long remain = MathUtils.MaxLong(Char.GetChar().jumpStartTime - now, 0);
                        string text = TimeUtils.FormatDurationFull(remain) + "s";
                        mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
                    }
                }
                break;
            }
        }
    }
    long elapsed = now - lastTimeUseThisSkill;
    long duration;
        if (template.icon_net.value == false)
        {
            duration = coolDown;
        }
        else
        {
            duration = 0x32;
        }
        if (duration <= elapsed)
        {
            paintCanNotUseSkill = false;
            return;
        }
        paintCanNotUseSkill = true;
        if (duration > 0)
        {
            if (template.icon_net.value == false)
            {
                int h = (int)(elapsed * 0x12 / duration);
                c.SetArgbWithAlpha(0x298861, 0.7f);
                c.FillRect(a - 9, b - 9 + h, 0x12, 0x12 - h);
            }
        }
        try
        {
        if (template.type == 6)
        {
            long lv = (long)point * 1000 + (lastTimeUseThisSkill - now) + 0x9c4;
            if (lv > 0)
            {
                string text = TimeUtils.FormatDurationFull(lv) + "s";
                mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
            }
        }
        else if (template.type == 0x14)
        {
            long lv = (lastTimeUseThisSkill - now) + 0x1194;
            if (lv > 0)
            {
                string text = TimeUtils.FormatDurationFull(lv) + "s";
                mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
            }
        }
        else if (template.type == 0x16)
        {
            long lv = (long)point * 1000 + (lastTimeUseThisSkill - now) + 0x1194;
            if (lv > 0)
            {
                string text = TimeUtils.FormatDurationFull(lv) + "s";
                mFont.kr_kpf.drawString(c, text, a + 1, b - 0xd, 2);
            }
        }
        if (template.icon_net.value)
        {
            return;
        }
        string text2 = TimeUtils.FormatDurationFull(duration - elapsed);
        mFont.tahoma_7_yellow.drawStringBorder(c, text2, a + 1, b - 6, 2, mFont.tahoma_7_grey);
        return;
        }
        catch
        {
        }
}

// RVA: 0x29CA80 Offset: 0x29B680 VA: 0x1029CA80
public long GetRemainCooldown() {
    if (template == null || (template.icon_net != null && template.icon_net.value))
    {
        return 0;
    }
    if (template.manaUseType == 2)
    {
        return 1;
    }
    if (template.manaUseType != 1)
    {
        return manaUse;
    }
    Char ch = Char.GetChar();
    return ch != null ? ch.cMaxMP * manaUse / 100 : 0;
}

// RVA: 0x29CB30 Offset: 0x29B730 VA: 0x1029CB30
public long GetCooldownDuration() {
    if (template == null || template.icon_net == null || template.icon_net.value == false)
    {
        return coolDown;
    }
    return 0x32;
}

// RVA: 0x174350 Offset: 0x172F50 VA: 0x10174350
public Skill() {
    int uStack00000008;
  uStack00000008 = 0;
  return;
}
}


