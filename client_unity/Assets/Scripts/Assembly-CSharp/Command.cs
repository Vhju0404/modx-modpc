// Command — MOD X - H TEAM (ModX_Game).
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


public class Command
{
// Fields
public bool isDisplay; // 0x8
public ActionChat actionChat; // 0xC
public string caption; // 0x10
public string[] captionLines; // 0x14
public ICommandHandler actionListener; // 0x18
public int idAction; // 0x1C
public bool isPlaySoundButton; // 0x20
public Image img; // 0x24
public Image imgFocus; // 0x28
public Image imgBtn; // 0x2C
public int x; // 0x30
public int y; // 0x34
public int w; // 0x38
public int h; // 0x3C
public int hw; // 0x40
private int lenCaption; // 0x44
public bool isFocus; // 0x48
public object p; // 0x4C
public int type; // 0x50
public string caption2; // 0x54
public static Image btn0left; // 0x0
public static Image btn0mid; // 0x4
public static Image btn0right; // 0x8
public static Image btn1left; // 0xC
public static Image btn1mid; // 0x10
public static Image btn1right; // 0x14
public bool cmdClosePanel; // 0x58
public bool isPaintNew; // 0x59
public string hotkey; // 0x5C

// Methods

// RVA: 0x350B90 Offset: 0x34F790 VA: 0x10350B90
public static void PaintRow(Image a, Image b, Image c, int d, int e, int f, mGraphics g) {
    int i = 10;
    if (9 < f - 0x14)
    {
        do
        {
            
            g.DrawImageCentered(b, d + i, e, 0);
            i = i + 10;
        } while (i <= f - 0x14);
    }
    if (f % 10 < 1)
    {
        g.DrawImageCentered(a, d, e, 0);
        g.DrawImageCentered(c, f - 10 + d, e, 0);
        return;
    }
    else
    {
        float scale = ((GraphicsSettingsModule)(object)GraphicsSettingsModule.instance).GetValue();
        g.DrawImageClipScaledAlt(b, 0, 0, f % 10, 0x18, 0, (f / 10) * 10 - 10 + d, e, 0, scale);
        g.DrawImageCentered(a, d, e, 0);
        g.DrawImageCentered(c, f - 10 + d, e, 0);
        return;
    }
}

// RVA: 0x350430 Offset: 0x34F030 VA: 0x10350430
public void paint(mGraphics a) {
    if (img == null)
    {
        if (caption != string.Empty)
        {
            Image left;
            Image mid;
            Image right;
            if (isFocus == false)
            {
                left = btn0left;
                mid = btn0mid;
                right = btn0right;
            }
            else
            {
                left = btn1left;
                mid = btn1mid;
                right = btn1right;
            }
            PaintRow(left, mid, right, x, y, w, a);
        }
        int iconW = 0;
        int textX = w / 2 + x;
        if (imgBtn != null)
        {
            iconW = imgBtn.getHeight();
            textX = x + iconW;
            
            int iconY = y;
            if (isFocus)
            {
                iconY = y + 1;
            }
            a.DrawImageCentered(imgBtn, x, iconY, 0);
        }
        if (Main.isResBase == false)
        {
            mFont font = mFont.tahoma_7b_white;
            string color = "<color=#002c2a>";
            if (isFocus)
            {
                color = "<color=#070046>";
            }
            string text = string.Concat(color, caption, "</color>");
            int align = 2;
            if (iconW != 0)
            {
                align = 0;
            }
            if (font != null)
            {
                font.drawString(a, text, textX, y + 7, align);
                return;
            }
        }
        else if (isFocus == false)
        {
            int align = 2;
            if (iconW != 0)
            {
                align = 0;
            }
            mFont font = mFont.tahoma_7b_dark;
            if (font != null)
            {
                font.drawString(a, caption, textX, y + 7, align);
                return;
            }
        }
        else
        {
            int align = 2;
            if (iconW != 0)
            {
                align = 0;
            }
            mFont font = mFont.tahoma_7b_green2;
            if (font != null)
            {
                font.drawString(a, caption, textX, y + 7, align);
                return;
            }
        }
    }
    else
    {
        if (a != null)
        {
            a.DrawImageCentered(img, x, mGraphics.addYWhenOpenKeyBoard + y, 0);
            if (isFocus)
            {
                if (imgFocus == null)
                {
                    if (cmdClosePanel == false)
                    {
                        a.DrawImageSimple(ItemMap.imageFlare, x - (img.Equals(GameScr.dl_huv) ? 10 : 0), mGraphics.addYWhenOpenKeyBoard + y, 0);
                    }
                    else
                    {
                        int fx = x + 8;
                        int fy = mGraphics.addYWhenOpenKeyBoard + y + 8;
                        a.DrawImageSimple(ItemMap.imageFlare, fx, fy, 3);
                    }
                }
                else
                {
                    a.DrawImageCentered(imgFocus, x, mGraphics.addYWhenOpenKeyBoard + y, 0);
                }
            }
            if (caption == "menu" || caption == null)
            {
                return;
            }
            if (Main.isResBase == false)
            {
                mFont font = mFont.tahoma_7b_white;
                string color = "<color=#002c2a>";
                if (isFocus)
                {
                    color = "<color=#070046>";
                }
                string text = string.Concat(color, caption, "</color>");
                if (font != null)
                {
                    font.drawString(a, text, mGraphics.getImageWidth(img) / 2 + x, mGraphics.GetImageHeight(img) / 2 - 5 + y, 2);
                    return;
                }
            }
            else if (isFocus == false)
            {
                mFont font = mFont.tahoma_7b_dark;
                if (font != null)
                {
                    font.drawString(a, caption, mGraphics.getImageWidth(img) / 2 + x, mGraphics.GetImageHeight(img) / 2 + y - 5, 2);
                    return;
                }
            }
            else
            {
                mFont font = mFont.tahoma_7b_green2;
                if (font != null)
                {
                    font.drawString(a, caption, mGraphics.getImageWidth(img) / 2 + x, mGraphics.GetImageHeight(img) / 2 + y - 5, 2);
                    return;
                }
            }
        }
    }
    return;
}

// RVA: 0x34FD20 Offset: 0x34E920 VA: 0x1034FD20
public Command(string a, int b, object c) {
    int var1;
  isPlaySoundButton = 1 != 0;
  w = mScreen.cmdW;
  h = mScreen.cmdH;
  caption2 = string.Empty;
  caption = a;
  idAction = b;
  p = c;
  OnRelease();
  return;
}

// RVA: 0x34FFE0 Offset: 0x34EBE0 VA: 0x1034FFE0
public bool IsPressed() {
    AutoMapEngine engine = (AutoMapEngine)(object)AutoMapEngine.instance;
    if (engine != null && engine.kb_jfb != null)
    {
        if (engine.kb_jfb.value == false)
        {
            return false;
        }
        if (engine.hashSet_jfn != null)
        {
            return engine.hashSet_jfn.Contains(hotkey);
        }
    }
    return false;
}

// RVA: 0x34FF50 Offset: 0x34EB50 VA: 0x1034FF50
public Command() {
    int var1;
  isPlaySoundButton = 1 != 0;
  w = mScreen.cmdW;
  h = mScreen.cmdH;
  caption2 = string.Empty;
  return;
}

// RVA: 0x350410 Offset: 0x34F010 VA: 0x10350410
public void performAction() {
  type = 1;
  w = 0xa0;
  hw = 0x50;
  return;
}

// RVA: 0x34FC40 Offset: 0x34E840 VA: 0x1034FC40
public Command(string a, ICommandHandler b, int c, object d, int e, int f) {
    int var1;
  isPlaySoundButton = 1 != 0;
  w = mScreen.cmdW;
  h = mScreen.cmdH;
  caption2 = string.Empty;
  caption = a;
  idAction = c;
  actionListener = b;
  p = d;
  x = e;
  y = f;
  OnRelease();
  return;
}

// RVA: 0x350230 Offset: 0x34EE30 VA: 0x10350230
public void setType() {
    GameCanvas.resetBg();
    if (isPlaySoundButton)
    {
        bool skipSound = false;
        if (caption == null || caption.Equals(string.Empty))
        {
            if (img == null)
            {
                skipSound = true;
            }
        }
        else if (caption.Equals(mResources.saying))
        {
            if (img == null)
            {
                skipSound = true;
            }
        }
        if (skipSound == false)
        {
            SoundMn.GetInstance().AuraToolOption2();
        }
    }
    if (idAction < 1)
    {
        return;
    }
    if (actionListener == null)
    {
        GameScr.getNpcTask().actionPerform(idAction, p);
        return;
    }
    actionListener.perform(idAction, p);
}

// RVA: 0x34FDE0 Offset: 0x34E9E0 VA: 0x1034FDE0
public Command(string a, int b) {
  isPlaySoundButton = 1 != 0;
  w = mScreen.cmdW;
  h = mScreen.cmdH;
  caption2 = string.Empty;
  caption = a;
  idAction = b;
  OnRelease();
  return;
}

// RVA: 0x34FB70 Offset: 0x34E770 VA: 0x1034FB70
public Command(string a, ICommandHandler b, int c, object d) {
    int var1;
  isPlaySoundButton = 1 != 0;
  w = mScreen.cmdW;
  h = mScreen.cmdH;
  caption2 = string.Empty;
  caption = a;
  idAction = c;
  actionListener = b;
  p = d;
  OnRelease();
  return;
}

// RVA: 0x350CD0 Offset: 0x34F8D0 VA: 0x10350CD0
public bool isPointerPressInside() {
    isFocus = false;
    if (GameCanvas.isPointer(x, y, w, h))
    {
        if (GameCanvas.bRun)
        {
            isFocus = true;
        }
        return GameCanvas.isPointerClick;
    }
    return false;
}

// RVA: 0x350080 Offset: 0x34EC80 VA: 0x10350080
public void OnRelease() {
    try {
            if (caption != null) {
                string s = caption.Trim().ToLower();
                s = s.Replace("\n", "");
                s = s.Replace("\u0008", "");
                s = s.Replace("\r", "");
                s = s.Replace(" ", "");
                hotkey = s;
            }

    } catch { }
}

// RVA: 0x34FE90 Offset: 0x34EA90 VA: 0x1034FE90
public Command(string a, int b, int c, int d) {
    int var1;
  isPlaySoundButton = 1 != 0;
  w = mScreen.cmdW;
  h = mScreen.cmdH;
  caption2 = string.Empty;
  caption = a;
  idAction = b;
  x = c;
  y = d;
  OnRelease();
  return;
}
}


