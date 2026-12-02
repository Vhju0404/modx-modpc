// BitmapFont — MOD X - H TEAM (ModX_Game).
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


public class BitmapFont
{
// Fields
public static BitmapFont defaultFont; // 0x0
public static BitmapFont goldFont; // 0x4
public static BitmapFont damageFont; // 0x8
public static BitmapFont hpFont; // 0xC
public static BitmapFont manaFont; // 0x10
public static BitmapFont expFont; // 0x14
public static BitmapFont strokeFont; // 0x18
public static BitmapFont jp_jzw; // 0x1C
public static BitmapFont[] allFonts; // 0x20
public TextAsset configAsset; // 0x8
public Texture2D texture; // 0xC
public Texture2D strokeTexture; // 0x10
public int lineHeight; // 0x14
private Dictionary<char, ItemObject> glyphs; // 0x18

// Methods

// RVA: 0x1E2A90 Offset: 0x1E1690 VA: 0x101E2A90
public int GetTextWidth(string a) {
    if (string.IsNullOrEmpty(a)) return 0;
    int num = 0;
    for (int i = 0; i < a.Length; i++)
    {
        ItemObject glyph;
        if (glyphs.TryGetValue(a[i], out glyph))
        {
            num += glyph.xAdvance;
        }
        else if (a[i] == ' ')
        {
            num += lineHeight;
        }
    }
    int z = mGraphics.zoomLevel;
    return z > 0 ? num / z : num;
}

// RVA: 0x1E2450 Offset: 0x1E1050 VA: 0x101E2450
private void InitFont(bool StringVaultBlob = false) {
    glyphs.Clear();
    string text = configAsset.ToString();
    string[] array = text.Split(new string[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
    int textureWidth = texture.width;
    int textureHeight = texture.height;
    for (int i = 0; i < array.Length; i++)
    {
        string line = array[i];
        if (line.StartsWith("char "))
        {
            Dictionary<string, float> dict = ParseConfig(line);
            if (dict.ContainsKey("id"))
            {
                ItemObject glyph = new ItemObject();
                glyph.id = (int)dict["id"];
                glyph.x = (int)dict["x"];
                glyph.y = (int)dict["y"];
                glyph.width = (int)dict["width"];
                glyph.height = (int)dict["height"];
                glyph.xOffset = (int)dict["xoffset"];
                glyph.yOffset = (int)dict["yoffset"];
                int num = 0;
                if (StringVaultBlob)
                {
                    num = mGraphics.zoomLevel * 2 - 1;
                }
                glyph.xAdvance = (int)dict["xadvance"] + num;
                if (glyph.id == 97)
                {
                    lineHeight = glyph.width / 2;
                }
                glyphs[(char)glyph.id] = glyph;
            }
        }
        else if (line.StartsWith("common "))
        {
            ParseConfig(line);
        }
    }
}

// RVA: 0x1E28D0 Offset: 0x1E14D0 VA: 0x101E28D0
private Dictionary<string, float> ParseConfig(string a) {
    Dictionary<string, float> dict = new Dictionary<string, float>();
    string[] array = a.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
    for (int i = 0; i < array.Length; i++)
    {
        string part = array[i];
        if (part.Contains("="))
        {
            string[] pair = part.Split('=');
            if (pair.Length == 2)
            {
                float value;
                if (float.TryParse(pair[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value))
                {
                    dict[pair[0]] = value;
                }
            }
        }
    }
    return dict;
}

// RVA: 0x1E1D60 Offset: 0x1E0960 VA: 0x101E1D60
public BitmapFont(string a, bool b = false) {
    glyphs = new Dictionary<char, ItemObject>();
    string path = "FontSys/Stroke/" + a + "x" + mGraphics.zoomLevel.ToString();
    configAsset = Resources.Load<TextAsset>(path);
    if (configAsset == null)
    {
        UnityEngine.Debug.LogError("[CustomBitmapFont] Không tìm thấy file cấu hình font tại: Resources/" + path);
        return;
    }
    texture = Resources.Load<Texture2D>(path);
    if (texture == null)
    {
        UnityEngine.Debug.LogError("[CustomBitmapFont] Không tìm thấy file ảnh texture font tại: Resources/" + path);
        return;
    }
    InitFont(b);
    if (path.Contains("Gold"))
    {
        string strokePath = "FontSys/Stroke/`x" + mGraphics.zoomLevel.ToString();
        strokeTexture = Resources.Load<Texture2D>(strokePath);
        if (strokeTexture != null)
        {
            ItemObject glyph = new ItemObject();
            glyph.id = 96;
            glyph.x = 0;
            glyph.y = 0;
            glyph.width = strokeTexture.width;
            glyph.height = strokeTexture.height;
            glyph.xOffset = -mGraphics.zoomLevel;
            glyph.yOffset = -mGraphics.zoomLevel;
            glyph.xAdvance = mGraphics.zoomLevel * 16 - mGraphics.zoomLevel;
            glyphs[(char)glyph.id] = glyph;
        }
    }
}

// RVA: 0x1E2B70 Offset: 0x1E1770 VA: 0x101E2B70
public void DrawText(mGraphics a, string b, int c, int d, int e) {
    if (string.IsNullOrEmpty(b))
    {
        return;
    }
    if (texture == null || a == null)
    {
        return;
    }
    if (e == 1)
    {
        c -= GetTextWidth(b);
    }
    else if (e == 2 || e == 3)
    {
        c -= GetTextWidth(b) / 2;
    }
    int scale = mGraphics.zoomLevel;
    c = mGraphics.zoomLevel * c;
    for (int i = 0; i < b.Length; i++)
    {
        char ch = b[i];
        if (ch == ' ')
        {
            c += lineHeight;
        }
        else
        {
            ItemObject glyph;
            if (glyphs.TryGetValue(ch, out glyph))
            {
                if (glyph.width > 0 && glyph.height > 0)
                {
                    int dy = glyph.yOffset + scale * d;
                    Texture2D tex;
                    if (ch == '`')
                    {
                        tex = strokeTexture;
                        dy += mGraphics.zoomLevel * -2;
                    }
                    else
                    {
                        tex = texture;
                    }
                    a.DrawTexture(tex, glyph.x, glyph.y, glyph.width, glyph.height, glyph.xOffset + c, dy);
                }
                c += glyph.xAdvance;
            }
        }
    }
}

// RVA: 0x1E2100 Offset: 0x1E0D00 VA: 0x101E2100
public static void LoadFonts() {
    defaultFont = new BitmapFont("StaccatoStrokeGold", false);
    goldFont = new BitmapFont("StaccatoStrokeDamage", false);
    damageFont = new BitmapFont("StaccatoStrokeHp", false);
    hpFont = new BitmapFont("StaccatoStrokeMana", false);
    manaFont = new BitmapFont("StaccatoStrokeExp", false);
    expFont = new BitmapFont("StaccatoStrokeGold", false);
    strokeFont = new BitmapFont("StaccatoStrokeWhite", false);
    jp_jzw = new BitmapFont("StaccatoStrokePink", false);
    allFonts = new BitmapFont[9];
    for (int i = 0; i < 9; i++)
    {
        allFonts[i] = new BitmapFont("BarmenoStroke" + i.ToString(), true);
    }
}

// RVA: 0x1E2DC0 Offset: 0x1E19C0 VA: 0x101E2DC0
public static void DrawTextWithStroke(mGraphics a, string b, int c, int d, int e, int f) {
    if (a == null || string.IsNullOrEmpty(b) || allFonts == null || allFonts.Length == 0 || allFonts[0] == null)
    {
        return;
    }
    if (f == 1)
    {
        d -= allFonts[0].GetTextWidth(b);
    }
    else if (f == 2 || f == 3)
    {
        d -= allFonts[0].GetTextWidth(b) / 2;
    }
    int scale = mGraphics.zoomLevel;
    d = mGraphics.zoomLevel * d;
    int num = MathUtils.max((int)((double)Time.timeScale + (double)Time.timeScale), 2);
    int highlight = GameCanvas.gameTick / num % b.Length;
    int index = c;
    if (index < 0)
    {
        index = 0;
    }
    else if (index >= allFonts.Length)
    {
        index = allFonts.Length - 1;
    }
    for (int i = 0; i < b.Length; i++)
    {
        BitmapFont font;
        if (i == highlight)
        {
            font = allFonts[0];
        }
        else
        {
            font = allFonts[index];
        }
        if (font == null || font.texture == null)
        {
            continue;
        }
        char ch = b[i];
        if (ch == ' ')
        {
            d += font.lineHeight;
        }
        else
        {
            ItemObject glyph;
            if (font.glyphs.TryGetValue(ch, out glyph))
            {
                if (glyph.width > 0 && glyph.height > 0)
                {
                    int dy = 0;
                    if (i == highlight)
                    {
                        dy = mGraphics.zoomLevel;
                    }
                    a.DrawTexture(font.texture, glyph.x, glyph.y, glyph.width, glyph.height, glyph.xOffset + d, dy + glyph.yOffset + scale * e);
                }
                d += glyph.xAdvance;
            }
        }
    }
}
}


