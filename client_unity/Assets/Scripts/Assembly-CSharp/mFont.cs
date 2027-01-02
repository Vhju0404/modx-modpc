// GameTextFont — MOD X - H TEAM (ModX_Game).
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


public class mFont
{
// Fields
public static int LEFT = 0; // 0x0
public static int RIGHT = 1; // 0x4
public static int CENTER = 2; // 0x8
public static int RED = 0; // 0xC
public static int YELLOW = 1; // 0x10
public static int GREEN = 2; // 0x14
public static int FATAL = 3; // 0x18
public static int MISS = 4; // 0x1C
public static int ORANGE = 5; // 0x20
public static int ADDMONEY = 6; // 0x24
public static int MISS_ME = 7; // 0x28
public static int FATAL_ME = 8; // 0x2C
public static int HP = 9; // 0x30
public static int MP = 10; // 0x34
public int space; // 0x8
public static int[] colorTable = new int[] { 0, 16711680, 6520319, 16777215, 16755200, 5449989, 21285, 52224, 7386228, 16771788, 0, 65535, 21285, 16776960, 5592405, 16711680, 33023, 8701737, 15723503, 7999781, 16768815, 14961237, 4124899, 4671303, 16096312, 16711680, 16755200, 52224, 16777215, 6520319, 16096312 }; // 0x38
public static mFont gI; // 0x3C
public static mFont tahoma_7b_red; // 0x40
public static mFont tahoma_7b_blue; // 0x44
public static mFont tahoma_7b_white; // 0x48
public static mFont tahoma_7b_yellow; // 0x4C
public static mFont tahoma_7b_yellowSmall; // 0x50
public static mFont tahoma_7b_dark; // 0x54
public static mFont tahoma_7b_green2; // 0x58
public static mFont tahoma_7b_green; // 0x5C
public static mFont tahoma_7b_focus; // 0x60
public static mFont tahoma_7b_unfocus; // 0x64
public static mFont tahoma_7; // 0x68
public static mFont tahoma_7_blue1; // 0x6C
public static mFont tahoma_7_blue1Small; // 0x70
public static mFont tahoma_7_green2; // 0x74
public static mFont tahoma_7_yellow; // 0x78
public static mFont tahoma_7_grey; // 0x7C
public static mFont tahoma_7_red; // 0x80
public static mFont tahoma_7_blue; // 0x84
public static mFont tahoma_7_green; // 0x88
public static mFont tahoma_7_white; // 0x8C
public static mFont tahoma_8b; // 0x90
public static mFont number_yellow; // 0x94
public static mFont number_red; // 0x98
public static mFont number_green; // 0x9C
public static mFont number_gray; // 0xA0
public static mFont number_orange; // 0xA4
public static mFont bigNumber_red; // 0xA8
public static mFont bigNumber_While; // 0xAC
public static mFont bigNumber_yellow; // 0xB0
public static mFont bigNumber_green; // 0xB4
public static mFont bigNumber_orange; // 0xB8
public static mFont bigNumber_blue; // 0xBC
public static mFont bigNumber_black; // 0xC0
public static mFont nameFontRed; // 0xC4
public static mFont nameFontYellow; // 0xC8
public static mFont nameFontGreen; // 0xCC
public static mFont tahoma_7_greySmall; // 0xD0
public static mFont tahoma_7b_yellowSmall2; // 0xD4
public static mFont tahoma_7b_green2Small; // 0xD8
public static mFont tahoma_7_whiteSmall; // 0xDC
public static mFont tahoma_7b_greenSmall; // 0xE0
public static mFont kr_kpe; // 0xE4
public static mFont kr_kpf; // 0xE8
public Font myFont; // 0xC
private int height; // 0x10
private int wO; // 0x14
public Color color1; // 0x18
public static Color[] colorTable1; // 0xEC
public static Color[] colorTable2; // 0xF0
public sbyte id; // 0x28
private int fstyle; // 0x2C
private GUIStyle guiStyle; // 0x30
private static readonly GUIContent s_measureContent = new GUIContent();
private static readonly GUIContent s_drawContent = new GUIContent();

// Methods

// RVA: 0x1F6390 Offset: 0x1F4F90 VA: 0x101F6390
public int GetTextWidth(string a) {
    return GetTextWidthTrimmed(a);
}

// RVA: 0x1F4CB0 Offset: 0x1F38B0 VA: 0x101F4CB0
public mFont(sbyte a) {
    color1 = new Color(1f, 1f, 1f, 1f);
    guiStyle = new GUIStyle();
    guiStyle.fontSize = 0;
    guiStyle.fontStyle = FontStyle.Normal;
    guiStyle.richText = true;
    string fontName = "chelthm";
    if (((a < 1) || (9 < a)) && (a != 0x13))
    {
        if ((a < 10) || (0x12 < a))
        {
            if (0x18 < a)
            {
                fontName = "staccato";
            }
        }
        else
        {
            fstyle = 2;
            fontName = "chelthm";
        }
    }
    else
    {
        fstyle = 1;
        fontName = "barmeneb";
    }
    id = a;
    myFont = (Font)Resources.Load("FontSys/x" + mGraphics.zoomLevel.ToString() + "/" + fontName);
    if (a < 0x19)
    {
        SetAlign(a);
    }
    else
    {
        SetFontSize(a);
    }
    wO = GetTextWidthTrimmed("o");
    space = 1;
}

// RVA: 0x1F62B0 Offset: 0x1F4EB0 VA: 0x101F62B0
public string[] WrapText(string a, int b) {
    MyVector vec = CreateTextImage(a, b);
    string[] result = new string[vec.Size()];
    for (int i = 0; i < vec.Size(); i++)
    {
        result[i] = (string)vec.Get(i);
    }
    return result;
}

// RVA: 0x1F5F40 Offset: 0x1F4B40 VA: 0x101F5F40
public void DrawText(mGraphics a, string b, int c, int d, int e) {
    DrawTextAligned(a, b, c, d, e, (sbyte)0);
}

// RVA: 0x1F5C40 Offset: 0x1F4840 VA: 0x101F5C40
public void DrawTextAligned(mGraphics a, string b, int c, int d, int e, sbyte f) {
    if (a == null || b == null) return;
    sbyte effectiveAlign = id;
    if (0 < f)
    {
        effectiveAlign = f;
    }
    if (id < 0x19)
    {
        int colorValue = (colorTable != null && effectiveAlign >= 0 && effectiveAlign < colorTable.Length) ? colorTable[effectiveAlign] : 0;
        color1.r = (float)((colorValue >> 16) & 0xff) * 0.00390625f;
        color1.g = (float)((colorValue >> 8) & 0xff) * 0.00390625f;
        color1.b = (float)(colorValue & 0xff) * 0.00390625f;
        if (GlassUiTheme.IsDrawingGlassPanel)
        {
            Color remapped = GlassUiTheme.RemapGlassFontColor(effectiveAlign, color1);
            color1.r = remapped.r;
            color1.g = remapped.g;
            color1.b = remapped.b;
        }
    }
    else
    {
        int idx = id - 0x19;
        Color color = (colorTable1 != null && idx >= 0 && idx < colorTable1.Length) ? colorTable1[idx] : Color.black;
        color1.r = color.r;
        color1.g = color.g;
        color1.b = color.b;
        if (Main.isPC)
        {
            DrawTextBottom(a, b, c, d, e);
            DrawTextBottom(a, b, c - 2, d, e);
            DrawTextBottom(a, b, c - 1, d - 1, e);
            DrawTextBottom(a, b, c - 1, d + 1, e);
            DrawTextBottom(a, b, c, d + 1, e);
            DrawTextBottom(a, b, c, d - 1, e);
            DrawTextBottom(a, b, c - 2, d - 1, e);
            DrawTextBottom(a, b, c - 2, d + 1, e);
        }
        else
        {
            DrawTextBottom(a, b, c, d + 1, e);
        }
        SetFontSize(id);
    }
    DrawTextBottom(a, b, c - 1, d - fstyle, e);
}

// RVA: 0x1F5E90 Offset: 0x1F4A90 VA: 0x101F5E90
public void SetAlign(sbyte a) {
    int colorValue = (colorTable != null && a >= 0 && a < colorTable.Length) ? colorTable[a] : 0;
    color1.r = (float)((colorValue >> 16) & 0xff) * 0.00390625f;
    color1.g = (float)((colorValue >> 8) & 0xff) * 0.00390625f;
    color1.b = (float)(colorValue & 0xff) * 0.00390625f;
}

// RVA: 0x1F5F70 Offset: 0x1F4B70 VA: 0x101F5F70
public void DrawTextWithStyle(mGraphics a, string b, int c, int d, int e, mFont f) {
  if (!Main.isPC) {
    DrawTextAligned(a, b, c + 1, d + 1, e, f != null ? f.id : (sbyte)0);
    DrawTextAligned(a, b, c, d, e, (sbyte)0);
    return;
  }
  DrawTextAligned(a, b, c + -1, d + -1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + -1, d + 1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + 1, d + -1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + 1, d + 1, e, (sbyte)(0));
  DrawTextAligned(a, b, c, d + -1, e, (sbyte)(0));
  DrawTextAligned(a, b, c, d + 1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + 1, d, e, (sbyte)(0));
  DrawTextAligned(a, b, c + -1, d, e, (sbyte)(0));
  DrawTextAligned(a, b, c, d, e, (sbyte)(0));
  return;
}

// RVA: 0x1F5B00 Offset: 0x1F4700 VA: 0x101F5B00
public void SetFontSize(int a) {
    int idx = a - 0x19;
    if (colorTable2 == null || idx < 0 || idx >= colorTable2.Length) return;
    Color color = colorTable2[idx];
    color1.r = color.r;
    color1.g = color.g;
    color1.b = color.b;
}

// RVA: 0x1F6630 Offset: 0x1F5230 VA: 0x101F6630
public int GetFontHeight() {
    try {
        if (height < 1)
        {
            guiStyle.font = myFont;
            GUIContent content = new GUIContent("Adg");
            height = (int)guiStyle.CalcSize(content).y + 2;
        }
    }
    catch (Exception e) {
        Res.outz("FAIL GET HEIGHT " + e.StackTrace);
        height = 20;
    }
    int z = mGraphics.zoomLevel;
    return z > 0 ? height / z : height;
}

// RVA: 0x1F5AA0 Offset: 0x1F46A0 VA: 0x101F5AA0
public static Color GetColor(int a) {
    return new Color((float)((a >> 16) & 0xff) * 0.00390625f, (float)((a >> 8) & 0xff) * 0.00390625f, (float)(a & 0xff) * 0.00390625f, 1f);
}

// RVA: 0x1F65C0 Offset: 0x1F51C0 VA: 0x101F65C0
public int MeasureText(string a) {
    if (a == null) return 0;
    int z = mGraphics.zoomLevel;
    return z > 0 ? (wO * a.Length) / z : (wO * a.Length);
}

// RVA: 0x1F5A70 Offset: 0x1F4670 VA: 0x101F5A70
public void SetColor(Color a) {
    color1.r = a.r;
    color1.g = a.g;
    color1.b = a.b;
}

// RVA: 0x1F4EF0 Offset: 0x1F3AF0 VA: 0x101F4EF0
public static void InitFonts() {
    colorTable1 = new Color[]
    {
        new Color(0.359375f, 0f, 0f, 1f),
        new Color(0.42578125f, 0.390625f, 0.00390625f, 1f),
        new Color(0f, 0.1171875f, 0f, 1f),
        new Color(0f, 0f, 0f, 1f),
        new Color(0f, 0.140625f, 0.1875f, 1f),
        new Color(0.359375f, 0f, 0f, 1f),
    };
    colorTable2 = new Color[]
    {
        new Color(1f, 0f, 0f, 1f),
        new Color(1f, 235f / 255f, 4f / 255f, 1f),
        new Color(0f, 1f, 0f, 1f),
        new Color(1f, 1f, 1f, 1f),
        new Color(0f, 0.61328125f, 0.828125f, 1f),
        new Color(1f, 0f, 0f, 1f),
        new Color(0f, 0f, 0f, 1f),
    };
    gI = new mFont((sbyte)0);
    tahoma_7b_red = new mFont((sbyte)1);
    tahoma_7b_blue = new mFont((sbyte)2);
    tahoma_7b_white = new mFont((sbyte)3);
    tahoma_7b_yellow = new mFont((sbyte)4);
    tahoma_7b_yellowSmall = new mFont((sbyte)4);
    tahoma_7b_dark = new mFont((sbyte)5);
    tahoma_7b_green2 = new mFont((sbyte)6);
    tahoma_7b_green = new mFont((sbyte)7);
    tahoma_7b_focus = new mFont((sbyte)8);
    tahoma_7b_unfocus = new mFont((sbyte)9);
    tahoma_7 = new mFont((sbyte)10);
    tahoma_7_blue1 = new mFont((sbyte)11);
    tahoma_7_blue1Small = tahoma_7_blue1;
    tahoma_7_green2 = new mFont((sbyte)12);
    tahoma_7_yellow = new mFont((sbyte)13);
    tahoma_7_grey = new mFont((sbyte)14);
    tahoma_7_red = new mFont((sbyte)15);
    tahoma_7_blue = new mFont((sbyte)16);
    tahoma_7_green = new mFont((sbyte)17);
    tahoma_7_white = new mFont((sbyte)18);
    tahoma_8b = new mFont((sbyte)19);
    number_yellow = new mFont((sbyte)20);
    number_red = new mFont((sbyte)21);
    number_green = new mFont((sbyte)22);
    number_gray = new mFont((sbyte)23);
    number_orange = new mFont((sbyte)24);
    bigNumber_red = new mFont((sbyte)25);
    bigNumber_yellow = new mFont((sbyte)26);
    bigNumber_green = new mFont((sbyte)27);
    bigNumber_While = new mFont((sbyte)28);
    bigNumber_blue = new mFont((sbyte)29);
    bigNumber_orange = new mFont((sbyte)30);
    bigNumber_black = new mFont((sbyte)31);
    kr_kpe = new mFont("name_item");
    kr_kpf = new mFont("TikTokSans-Medium");
    nameFontRed = tahoma_7b_red;
    nameFontYellow = tahoma_7_yellow;
    nameFontGreen = tahoma_7_green;
    tahoma_7_greySmall = tahoma_7_grey;
    tahoma_7b_yellowSmall2 = tahoma_7_yellow;
    tahoma_7b_green2Small = tahoma_7b_green2;
    tahoma_7_whiteSmall = tahoma_7_white;
    tahoma_7b_greenSmall = tahoma_7b_green;
    BitmapFont.LoadFonts();
}

// RVA: 0x1F60C0 Offset: 0x1F4CC0 VA: 0x101F60C0
public MyVector CreateTextImage(string a, int b) {
    MyVector vec = new MyVector();
    if (string.IsNullOrEmpty(a))
    {
        return vec;
    }
    string line = string.Empty;
    int i = 0;
    while (true)
    {
        if (a.Length <= i)
        {
            return vec;
        }
        char ch = a[i];
        if (ch == 10 || ch == 8)
        {
            vec.Add(line);
            line = string.Empty;
            i++;
            continue;
        }
        line = line + ch.ToString();
        if (b < GetTextWidthTrimmed(line))
        {
            int sp = line.Length;
            do
            {
                sp--;
                if (sp < 0)
                {
                    sp = line.Length - 1;
                    break;
                }
            } while (line[sp] != ' ');
            vec.Add(line.Substring(0, sp));
            i = i + (sp - line.Length) + 1;
            line = string.Empty;
        }
        if (i != a.Length - 1)
        {
            i++;
            continue;
        }
        if (line.Trim().Equals(string.Empty))
        {
            i++;
            continue;
        }
        vec.Add(line);
        i++;
    }
}

// RVA: 0x1F5F70 Offset: 0x1F4B70 VA: 0x101F5F70
public void DrawStyledText(mGraphics a, string b, int c, int d, int e, mFont f) {
  if (!Main.isPC) {
    DrawTextAligned(a, b, c + 1, d + 1, e, f != null ? f.id : (sbyte)0);
    DrawTextAligned(a, b, c, d, e, (sbyte)0);
    return;
  }
  DrawTextAligned(a, b, c + -1, d + -1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + -1, d + 1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + 1, d + -1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + 1, d + 1, e, (sbyte)(0));
  DrawTextAligned(a, b, c, d + -1, e, (sbyte)(0));
  DrawTextAligned(a, b, c, d + 1, e, (sbyte)(0));
  DrawTextAligned(a, b, c + 1, d, e, (sbyte)(0));
  DrawTextAligned(a, b, c + -1, d, e, (sbyte)(0));
  DrawTextAligned(a, b, c, d, e, (sbyte)(0));
  return;
}

// RVA: 0x1F6800 Offset: 0x1F5400 VA: 0x101F6800
public void DrawTextBottom(mGraphics a, string b, int c, int d, int e) {
    if (a == null || string.IsNullOrEmpty(b)) return;
    int drawY = d + space;
    guiStyle.font = myFont;
    float x = 0f;
    float y = 0f;
    switch (e)
    {
        case 0:
            x = (float)c;
            y = (float)drawY;
            guiStyle.alignment = (TextAnchor)0;
            break;
        case 1:
            x = (float)(c - GameCanvas.w);
            y = (float)drawY;
            guiStyle.alignment = (TextAnchor)2;
            break;
        case 2:
        case 3:
            x = (float)(c - GameCanvas.w / 2);
            y = (float)drawY;
            guiStyle.alignment = (TextAnchor)1;
            break;
        default:
            break;
    }
    guiStyle.normal.textColor = color1;
        int labelX = mGraphics.zoomLevel * (int)x;
        int labelY = mGraphics.zoomLevel * ((int)y + 1);
        if (a.isTranslate)
        {
            labelX = labelX + a.translateX;
            labelY = labelY + a.translateY;
        }
        if (labelY > Screen.height + 24 || labelY < -110)
        {
            return;
        }
        float groupX = 0f;
        float groupY = 0f;
        bool needClip = a.isClip;
        if (needClip)
        {
            groupX = (float)a.clipX;
            groupY = (float)a.clipY;
            if (a.isTranslate)
            {
                groupX = (float)(a.clipX + a.clipTX);
                groupY = (float)(a.clipY + a.clipTY);
            }
            // Khi clip phủ kín toàn màn hình (setClip(0, 0, w, h) / setClip(0, -200, w, h+200)),
            // bỏ BeginGroup/EndGroup để tránh đẩy/xả IMGUI clip stack hàng trăm lần mỗi frame.
            if (groupX <= 0f && groupY <= 0f && groupX + a.clipW >= Screen.width && groupY + a.clipH >= Screen.height)
            {
                needClip = false;
                groupX = 0f;
                groupY = 0f;
            }
            else
            {
                GUI.BeginGroup(new Rect(groupX, groupY, (float)a.clipW, (float)a.clipH));
            }
        }
        s_drawContent.text = b;
        GUI.Label(new Rect((float)(labelX - (int)groupX), (float)(labelY - (int)groupY), ScreenScaler.scaleX_mun, 100f), s_drawContent, guiStyle);
        if (needClip)
        {
            GUI.EndGroup();
        }
}

// RVA: 0x1F4B40 Offset: 0x1F3740 VA: 0x101F4B40
public mFont(string a) {
    color1 = new Color(1f, 1f, 1f, 1f);
    guiStyle = new GUIStyle();
    guiStyle.fontSize = 0;
    guiStyle.fontStyle = FontStyle.Normal;
    guiStyle.richText = true;
    myFont = (Font)Resources.Load("FontSys/x" + mGraphics.zoomLevel.ToString() + "/" + a);
    SetAlign(id);
    wO = GetTextWidthTrimmed("o");
    space = -7;
}

// RVA: 0x1F5A10 Offset: 0x1F4610 VA: 0x101F5A10
public void setHeight(int a) {
    color1.r = (float)((a >> 16) & 0xff) * 0.00390625f;
    color1.g = (float)((a >> 8) & 0xff) * 0.00390625f;
    color1.b = (float)(a & 0xff) * 0.00390625f;
}

// RVA: 0x1F49F0 Offset: 0x1F35F0 VA: 0x101F49F0
static mFont() { }

// RVA: 0x1F63A0 Offset: 0x1F4FA0 VA: 0x101F63A0
public int GetTextWidthTrimmed(string a) {
    if (string.IsNullOrEmpty(a)) return 0;
    try {
        guiStyle.font = myFont;
        s_measureContent.text = a;
        float width = guiStyle.CalcSize(s_measureContent).x;
        int z = mGraphics.zoomLevel;
        return z > 0 ? (int)width / z : (int)width;
    }
    catch (Exception e) {
        Res.outz("GET WIDTH OF " + a + " FAIL.\n" + e.Message + "\n" + e.StackTrace);
        return MeasureText(a);
    }
}

// RVA: 0x1F5B90 Offset: 0x1F4790 VA: 0x101F5B90
public void setColorByID(int a) {
    if (colorTable == null || a < 0 || a >= colorTable.Length) return;
    int colorValue = colorTable[a];
    color1.r = (float)((colorValue >> 16) & 0xff) * 0.00390625f;
    color1.g = (float)((colorValue >> 8) & 0xff) * 0.00390625f;
    color1.b = (float)(colorValue & 0xff) * 0.00390625f;
}

// RVA: 0x1F5F40 Offset: 0x1F4B40 VA: 0x101F5F40
public void drawString(mGraphics a, string b, int c, int d, int e) {
  DrawTextAligned(a, b, c, d, e, (sbyte)(0));
  return;
}

// RVA: 0x1F6070 Offset: 0x1F4C70 VA: 0x101F6070
public void drawStringBorder(mGraphics a, string b, int c, int d, int e, mFont f) {
    DrawTextAligned(a, b, c, d + 1, e, f != null ? f.id : (sbyte)0);
    DrawTextAligned(a, b, c, d, e, (sbyte)0);
}
}


