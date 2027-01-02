// GraphicsContext — MOD X - H TEAM (ModX_Game).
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


public class mGraphics
{
// Fields
public static int HCENTER = 1; // 0x0
public static int VCENTER = 2; // 0x4
public static int LEFT = 4; // 0x8
public static int RIGHT = 8; // 0xC
public static int TOP = 16; // 0x10
public static int BOTTOM = 32; // 0x14
private float r; // 0x8
private float g; // 0xC
private float b; // 0x10
private float a; // 0x14
public int clipX; // 0x18
public int clipY; // 0x1C
public int clipW; // 0x20
public int clipH; // 0x24
internal bool isClip; // 0x28
internal bool isTranslate; // 0x29
public int translateX; // 0x2C
public int translateY; // 0x30
private float translateXf; // 0x34
private float translateYf; // 0x38
public static int zoomLevel = 1; // 0x18
public const int BASELINE = 64;
public const int SOLID = 0;
public const int DOTTED = 1;
public const int TRANS_MIRROR = 2;
public const int TRANS_MIRROR_ROT180 = 1;
public const int TRANS_MIRROR_ROT270 = 4;
public const int TRANS_MIRROR_ROT90 = 7;
public const int TRANS_NONE = 0;
public const int TRANS_ROT180 = 3;
public const int TRANS_ROT270 = 6;
public const int TRANS_ROT90 = 5;
public static int addYWhenOpenKeyBoard; // 0x1C
internal int clipTX; // 0x3C
internal int clipTY; // 0x40
public Vector2 size; // 0x44
public Vector2 relativePosition; // 0x4C
public static Color transParentColor = new Color(1f, 1f, 1f, 0f); // 0x20
public static Material hueMaterial; // 0x30
private static float s_lastHueValue = float.NaN;
private Color clTrans; // 0x54

// Methods

// RVA: 0x1F70F0 Offset: 0x1F5CF0 VA: 0x101F70F0
public void setClip(int a_arg, int b_arg, int c, int d) {
    clipW = mGraphics.zoomLevel * c;
    clipTX = translateX;
    clipY = mGraphics.zoomLevel * b_arg;
    clipX = mGraphics.zoomLevel * a_arg;
    clipTY = translateY;
    clipH = mGraphics.zoomLevel * d;
    isClip = true;
}

// RVA: 0x1FB310 Offset: 0x1F9F10 VA: 0x101FB310
public void DrawImageAtFloat(Image a_arg, float b_arg, float c, int d, int e) {
    int var1;
    int var2;
  if (a_arg != null) {
    var1 = a_arg.getHeight();
    var2 = a_arg.getWidth();
    DrawImageClipRotated(a_arg, 0, 0, var1, var2, d, b_arg, c, e);
  }
  return;
}

// RVA: 0x1F7280 Offset: 0x1F5E80 VA: 0x101F7280
public void DrawRect(int a_arg, int b_arg, int c, int d, int e) {
  DrawGradientRect(a_arg, b_arg, c, d, 10, e, e, e, e);
  return;
}

// RVA: 0x1F72B0 Offset: 0x1F5EB0 VA: 0x101F72B0
public void DrawGradientRect(int a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i) {
    int x = mGraphics.zoomLevel * a_arg;
    int y = mGraphics.zoomLevel * b_arg;
    int w = mGraphics.zoomLevel * c;
    int hh = mGraphics.zoomLevel * d;
    if (0 < w && 0 < hh) {
        int drawY = y;
        if (isTranslate) {
            x = x + translateX;
            drawY = y + translateY;
        }
        if (isClip) {
            int clipX_arg = clipX;
            int clipOffY = 0;
            if (isTranslate) {
                clipX_arg = clipX_arg + clipTX;
                clipOffY = clipTY;
            }
            clipOffY = clipY + clipOffY;
            int maxX = clipX_arg;
            if (clipX_arg < x) {
                maxX = x;
            }
            int maxY = clipOffY;
            if (clipOffY < drawY) {
                maxY = drawY;
            }
            int right = clipW + clipX_arg;
            int x2 = w + x;
            if (right <= x2) {
                x2 = right;
            }
            int bottom = clipH + clipOffY;
            int y2 = hh + drawY;
            if (bottom <= y2) {
                y2 = bottom;
            }
            if (x2 <= maxX) {
                return;
            }
            if (y2 <= maxY) {
                return;
            }
            w = x2 - maxX;
            hh = y2 - maxY;
            drawY = maxY;
            x = maxX;
        }
        Color savedColor = GUI.color;
        GUI.color = clTrans;
        GUI.DrawTexture(new Rect(x, drawY, w, hh), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0f, GUI.color,
            new Vector4((float)x, (float)drawY, (float)(w - 2 * mGraphics.zoomLevel * e), (float)hh),
            new Vector4((float)(mGraphics.zoomLevel * f), (float)(mGraphics.zoomLevel * g_arg),
                        (float)(mGraphics.zoomLevel * i), (float)(mGraphics.zoomLevel * h)));
        GUI.color = savedColor;
    }
}

// RVA: 0x1F8910 Offset: 0x1F7510 VA: 0x101F8910
public void DrawImageClipScaled(Image a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i, float j) {
    if (GraphicsSettingsModule.instance.selectedPart < 4 && a_arg != null) {
        DrawImageHueShifted(a_arg, (float)(mGraphics.zoomLevel * b_arg), (float)(mGraphics.zoomLevel * c), mGraphics.zoomLevel * d, mGraphics.zoomLevel * e, f, mGraphics.zoomLevel * g_arg, mGraphics.zoomLevel * h, i, j);
    }
}

// RVA: 0x1F6D50 Offset: 0x1F5950 VA: 0x101F6D50
public static Image blendImageColor(Image img0, float level, int rgb) {
    if (img0 == null || img0.texture == null) {
        return null;
    }
    if (level < 0f) {
        level = 0f;
    }
    else if (1f < level) {
        level = 1f;
    }
    float blue = (float)(rgb & 0xff) / 255f;
    float green = (float)((rgb >> 8) & 0xff) / 255f;
    float red = (float)((rgb >> 16) & 0xff) / 255f;
    Color[] pixels = img0.texture.GetPixels();
    for (int i = 0; i < pixels.Length; i++) {
        if (IsTransparent(pixels[i])) {
            pixels[i].r = Mathf.Clamp01(level) * (red - pixels[i].r) + pixels[i].r;
            pixels[i].g = Mathf.Clamp01(level) * (green - pixels[i].g) + pixels[i].g;
            pixels[i].b = Mathf.Clamp01(level) * (blue - pixels[i].b) + pixels[i].b;
        }
    }
    Image result = Image.CreateSized(img0.w, img0.h);
    result.texture.SetPixels(pixels);
    Image.SetTexture(result.texture);
    result.texture.Apply();
    return result;
}

// RVA: 0x1FB190 Offset: 0x1F9D90 VA: 0x101FB190
public void DrawImage(Image a_arg, int b_arg, int c) {
    if (GraphicsSettingsModule.instance.selectedPart < 3 && a_arg != null) {
        DrawImageClipFlipped(a_arg, 0, 0, a_arg.getHeight(), a_arg.getWidth(), 0, b_arg, c, mGraphics.TOP | mGraphics.LEFT);
    }
}

// RVA: 0x1F8430 Offset: 0x1F7030 VA: 0x101F8430
public void SetColor(Color a_arg) {
    r = a_arg.r;
    clTrans.r = a_arg.r;
    b = a_arg.b;
    g = a_arg.g;
    clTrans.g = a_arg.g;
    clTrans.b = a_arg.b;
    clTrans.a = a_arg.a;
}

// RVA: 0x1F7610 Offset: 0x1F6210 VA: 0x101F7610
public void FillRectClipped(int a_arg, int b_arg, int c, int d) {
    if (b_arg == d) {
        int iVar1 = a_arg;
        if (a_arg <= c) {
            iVar1 = c;
            c = a_arg;
        }
        FillRect(c, b_arg, iVar1 - c, 1);
    }
    else if (a_arg == c) {
        int iVar1 = b_arg;
        if (b_arg <= d) {
            iVar1 = d;
            d = b_arg;
        }
        FillRect(a_arg, d, 1, iVar1 - d);
    }
    else {
        float x1 = (float)(mGraphics.zoomLevel * a_arg);
        float x2 = (float)(mGraphics.zoomLevel * c);
        float y1 = (float)(mGraphics.zoomLevel * b_arg);
        float y2 = (float)(mGraphics.zoomLevel * d);
        if (isTranslate) {
            x1 += (float)translateX;
            y1 += (float)translateY;
            x2 += (float)translateX;
            y2 += (float)translateY;
        }
        if (isClip) {
            float minX = (float)clipX;
            float minY = (float)clipY;
            if (isTranslate) {
                minX += (float)clipTX;
                minY += (float)clipTY;
            }
            float maxX = minX + (float)clipW;
            float maxY = minY + (float)clipH;
            float dxClip = x2 - x1;
            float dyClip = y2 - y1;
            float t0 = 0f;
            float t1 = 1f;
            if (!ClipLineEdge(-dxClip, x1 - minX, ref t0, ref t1) ||
                !ClipLineEdge(dxClip, maxX - x1, ref t0, ref t1) ||
                !ClipLineEdge(-dyClip, y1 - minY, ref t0, ref t1) ||
                !ClipLineEdge(dyClip, maxY - y1, ref t0, ref t1)) {
                return;
            }
            float nx1 = x1 + t0 * dxClip;
            float ny1 = y1 + t0 * dyClip;
            float nx2 = x1 + t1 * dxClip;
            float ny2 = y1 + t1 * dyClip;
            x1 = nx1;
            y1 = ny1;
            x2 = nx2;
            y2 = ny2;
        }
        float dx = x2 - x1;
        float dy = y2 - y1;
        float length = (float)System.Math.Sqrt((double)(dy * dy + dx * dx));
        if (length < 0.5f) {
            return;
        }
        float angle = (float)System.Math.Atan2((double)dy, (double)dx) * 57.29578f;
        float thickness = mGraphics.zoomLevel > 1 ? 1.5f : 1f;
        Color savedColor = GUI.color;
        Matrix4x4 savedMatrix = GUI.matrix;
        Color lineColor = clTrans;
        if (lineColor.a > 1f) {
            lineColor.a = 1f;
        }
        GUI.color = lineColor;
        GUI.matrix = savedMatrix * Matrix4x4.TRS(new Vector3(x1, y1, 0f), Quaternion.Euler(0f, 0f, angle), Vector3.one);
        GUI.DrawTexture(new Rect(0f, -thickness * 0.5f, length, thickness), Texture2D.whiteTexture, ScaleMode.StretchToFill);
        GUI.matrix = savedMatrix;
        GUI.color = savedColor;
    }
}

private static bool ClipLineEdge(float p, float q, ref float t0, ref float t1) {
    if (p == 0f) {
        return q >= 0f;
    }
    float t = q / p;
    if (p < 0f) {
        if (t > t1) return false;
        if (t > t0) t0 = t;
    }
    else {
        if (t < t0) return false;
        if (t < t1) t1 = t;
    }
    return true;
}

// RVA: 0x1F7580 Offset: 0x1F6180 VA: 0x101F7580
public void FillRectBordered(int a_arg, int b_arg, int c, int d, int e, int f) {
    a = 0.5f;
    clTrans.a = 0.5f;
    float blue = (float)(e & 0xff) * 0.00390625f;
    float green = (float)((e >> 8) & 0xff) * 0.00390625f;
    float red = (float)((e >> 16) & 0xff) * 0.00390625f;
    b = blue;
    g = green;
    r = red;
    clTrans.r = red;
    clTrans.g = green;
    clTrans.b = blue;
    FillRect(a_arg, b_arg, c, d);
}

// RVA: 0x1F7180 Offset: 0x1F5D80 VA: 0x101F7180
public int getClipX() {
  return GameScr.camX;
}

// RVA: 0x1F8BA0 Offset: 0x1F77A0 VA: 0x101F8BA0
public void DrawImageClipRotated(Image a_arg, int b_arg, int c, int d, int e, int f, float g_arg, float h, int i) {
    if (a_arg != null) {
        DrawImageTransformed(a_arg, mGraphics.zoomLevel * b_arg, mGraphics.zoomLevel * c, mGraphics.zoomLevel * d, mGraphics.zoomLevel * e, f, (float)mGraphics.zoomLevel * g_arg, (float)mGraphics.zoomLevel * h, i);
    }
}

// RVA: 0x1F7040 Offset: 0x1F5C40 VA: 0x101F7040
public int getClipY() {
    int num1 = translateX;
    int z = mGraphics.zoomLevel;
    return z > 0 ? num1 / z : num1;
}

// RVA: 0x1F9730 Offset: 0x1F8330 VA: 0x101F9730
public void _drawRegion(Image a_arg, float b_arg, float c, int d, int e, int f, int g_arg, int h, int i) {
    if (a_arg == null || a_arg.texture == null) {
        return;
    }
    if (isTranslate) {
        g_arg += translateX;
        h += translateY;
    }
    float srcW = (float)d;
    float srcH = (float)e;
    float anchorX = 0f;
    float anchorY = 0f;
    float scaleX = 1f;
    int scaleY = 1;
    float clipOffX = 0f;
    float clipOffY = 0f;
    float flipU = 0f;
    if ((mGraphics.HCENTER & i) != 0) {
        anchorX = 0f - srcW * 0.5f;
    }
    if ((mGraphics.VCENTER & i) != 0) {
        anchorY = 0f - srcH * 0.5f;
    }
    if ((mGraphics.RIGHT & i) != 0) {
        anchorX = anchorX - srcW;
    }
    if ((mGraphics.BOTTOM & i) != 0) {
        anchorY = anchorY - srcH;
    }
    g_arg = g_arg + (int)anchorX;
    float destY = (float)(h + (int)anchorY);
    float visW = srcW;
    float visH = srcH;
    if (isClip) {
        int clipX_arg = clipX;
        int clipY_arg = 0;
        if (isTranslate) {
            clipX_arg += clipTX;
            clipY_arg = clipTY;
        }
        clipY_arg += clipY;
        float fClipX = (float)clipX_arg;
        float fClipY = (float)clipY_arg;
        float fG = (float)g_arg;
        clipOffX = fClipX;
        if (fClipX < fG) {
            clipOffX = fG;
        }
        clipOffY = fClipY;
        if (fClipY < destY) {
            clipOffY = destY;
        }
        float right = (float)clipW + fClipX;
        visW = (float)d + fG;
        if (right <= visW) {
            visW = right;
        }
        float bottom = (float)clipH + fClipY;
        visH = (float)e + destY;
        if (bottom <= visH) {
            visH = bottom;
        }
        visW = visW - clipOffX;
        visH = visH - clipOffY;
        if (visW <= 0f) {
            return;
        }
        if (visH <= 0f) {
            return;
        }
        clipOffX = clipOffX - fG;
        clipOffY = clipOffY - destY;
        if (f == 2 || f == 4) {
            if (g_arg < clipX_arg) {
                flipU = 0f - clipOffX;
            }
            else if (clipW + clipX_arg < d + g_arg) {
                flipU = (float)(((d - clipW) - clipX_arg) + g_arg);
            }
        }
    }
    float drawOffX = 0f;
    float drawOffY = 0f;
    bool useMatrix;
    if (f == 1) {
        drawOffY = visH;
        scaleY = -1;
        useMatrix = false;
    }
    else if (f == 2) {
        drawOffX = visW;
        scaleX = -1f;
        useMatrix = false;
    }
    else if (f == 3) {
        drawOffX = visW;
        scaleX = -1f;
        drawOffY = visH;
        scaleY = -1;
        useMatrix = false;
    }
    else if (f == 4 || f == 5 || f == 6) {
        useMatrix = true;
    }
    else {
        useMatrix = f == 7;
    }
    Matrix4x4 savedMatrix = GUI.matrix;
    if (useMatrix) {
        float centerX = (float)d * 0.5f + (float)g_arg;
        float centerY = (float)e * 0.5f + destY;
        float angleDeg;
        switch (f) {
            case 4:
                drawOffX = drawOffX + visW;
                scaleX = -1f;
                angleDeg = 270f;
                break;
            case 5:
                angleDeg = 90f;
                break;
            case 7:
                drawOffY = drawOffY + visH;
                scaleY = -1;
                angleDeg = 270f;
                break;
            default:
                angleDeg = 270f;
                break;
        }
        GUI.matrix = savedMatrix * (Matrix4x4.TRS(new Vector3(centerX, centerY, 0f), Quaternion.Euler(0f, 0f, angleDeg), Vector3.one) * Matrix4x4.TRS(new Vector3(-centerX, -centerY, 0f), Quaternion.identity, Vector3.one));
    }
    float drawX = (float)g_arg + clipOffX + drawOffX;
    float drawY = destY + clipOffY + drawOffY;
    float texW = (float)a_arg.texture.width;
    float texH = (float)a_arg.texture.height;
    if (texW > 0f && texH > 0f) {
        Graphics.DrawTexture(new Rect(drawX, drawY, scaleX * visW, (float)scaleY * visH), a_arg.texture, new Rect((clipOffX + b_arg + flipU) / texW, ((texH - visH) - (clipOffY + c)) / texH, visW / texW, visH / texH), 0, 0, 0, 0);
    }
    if (useMatrix) {
        GUI.matrix = savedMatrix;
    }
}

// RVA: 0x1FA160 Offset: 0x1F8D60 VA: 0x101FA160
public void drawImage(Image a_arg, int b_arg, int c, int d) {
    if (GraphicsSettingsModule.instance.selectedPart < 3 && a_arg != null) {
        float value = GraphicsSettingsModule.instance.GetValue();
        if (value == 0f) {
            DrawImageClipFlipped(a_arg, 0, 0, a_arg.getHeight(), a_arg.getWidth(), 0, b_arg, c, d);
            return;
        }
        DrawImageClipScaledAlt(a_arg, 0, 0, a_arg.getHeight(), a_arg.getWidth(), 0, b_arg, c, d, value);
    }
}

// RVA: 0x1FA2C0 Offset: 0x1F8EC0 VA: 0x101FA2C0
public void drawImageFog(Image a_arg, int b_arg, int c, int d) {
    if (a_arg != null) {
        int w = a_arg.getHeight();
        int h = a_arg.getWidth();
        float value = GraphicsSettingsModule.instance.GetValue();
        DrawImageHueShifted(a_arg, 0f, 0f, mGraphics.zoomLevel * w, mGraphics.zoomLevel * h, 0, mGraphics.zoomLevel * b_arg, mGraphics.zoomLevel * c, d, value);
    }
}

// RVA: 0x1FB460 Offset: 0x1FA060 VA: 0x101FB460
public static int getImageWidth(Image a_arg) {
    return a_arg != null ? a_arg.getHeight() : 0;
}

// RVA: 0x1FB5C0 Offset: 0x1FA1C0 VA: 0x101FB5C0
public static int blendColor(float a_arg, int b_arg, int c) {
    float f = ((float)(byte)c * 0.00390625f * 255f + (float)(byte)b_arg * 0.00390625f) * a_arg + (float)(byte)b_arg * 0.00390625f;
    if (f < 0f) {
        return 0;
    }
    if (255f < f) {
        f = 255f;
    }
    return (int)f & 0xff;
}

// RVA: 0x1FA470 Offset: 0x1F9070 VA: 0x101FA470
public void DrawImageCentered(Image a_arg, int b_arg, int c, int d) {
    if (GraphicsSettingsModule.instance.selectedPart < 3 && a_arg != null) {
        float value = GraphicsSettingsModule.instance.GetValue();
        if (value == 0f) {
            DrawImageSimple(a_arg, b_arg, c, d);
            return;
        }
        DrawImageClipScaledAlt(a_arg, 0, 0, a_arg.getHeight(), a_arg.getWidth(), 0, b_arg, c, d, value);
    }
}

// RVA: 0x1FB660 Offset: 0x1FA260 VA: 0x101FB660
public static int getIntByColor(Color a_arg) {
    return ((int)(a_arg.r * 255f) & 0xff) << 16 | ((int)(a_arg.g * 255f) & 0xff) << 8 | ((int)(a_arg.b * 255f) & 0xff);
}

// RVA: 0x1FB6B0 Offset: 0x1FA2B0 VA: 0x101FB6B0
public void DrawImagePart(Image a_arg, int b_arg, int c, int d, int e) {
    b = 0f;
    g = 0f;
    r = 0f;
    a = 0.5f;
    clTrans.r = 0f;
    clTrans.g = 0f;
    clTrans.b = 0f;
    clTrans.a = 0.5f;
    FillRect(mGraphics.zoomLevel * b_arg, mGraphics.zoomLevel * c, mGraphics.zoomLevel * d, mGraphics.zoomLevel * e);
}

// RVA: 0x1F7E10 Offset: 0x1F6A10 VA: 0x101F7E10
public void DrawRectOutline(int a_arg, int b_arg, int c, int d) {
    float value = GraphicsSettingsModule.instance.GetValue();
    if (value != 0f) {
        FillRectAlpha(a_arg, b_arg, c, d, value);
        return;
    }
    FillRect(a_arg, b_arg, c, d);
}

// RVA: 0x1FA660 Offset: 0x1F9260 VA: 0x101FA660
public void DrawImageClipScaledAlt(Image a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i, float j) {
    if (GraphicsSettingsModule.instance.selectedPart < 4 && a_arg != null) {
        DrawImageHueShifted(a_arg, (float)(mGraphics.zoomLevel * b_arg), (float)(mGraphics.zoomLevel * c), mGraphics.zoomLevel * d, mGraphics.zoomLevel * e, f, mGraphics.zoomLevel * g_arg, mGraphics.zoomLevel * h, i, j);
    }
}

// RVA: 0x1FB830 Offset: 0x1FA430 VA: 0x101FB830
public void DrawTexture(Texture2D a_arg, int b_arg, int c, int d, int e, int f, int g_arg) {
    if (a_arg == null || a_arg.width <= 0 || a_arg.height <= 0) {
        return;
    }
    if (isTranslate) {
        f += translateX;
        g_arg += translateY;
    }
    float w = (float)d;
    float h = (float)e;
    float offX = 0f;
    float offY = 0f;
    if (isClip) {
        int clipX_arg = clipX;
        int clipY_arg = 0;
        if (isTranslate) {
            clipX_arg += clipTX;
            clipY_arg = clipTY;
        }
        clipY_arg += clipY;
        float fx = (float)f;
        float fy = (float)g_arg;
        offX = (float)clipX_arg;
        if (offX < fx) {
            offX = fx;
        }
        offY = (float)clipY_arg;
        if (offY < fy) {
            offY = fy;
        }
        float right = (float)clipW + (float)clipX_arg;
        w = (float)d + fx;
        if (right <= w) {
            w = right;
        }
        float bottom = (float)clipH + (float)clipY_arg;
        h = (float)e + fy;
        if (bottom <= h) {
            h = bottom;
        }
        w = w - offX;
        h = h - offY;
        if (w <= 0f || h <= 0f) {
            return;
        }
        offX = offX - fx;
        offY = offY - fy;
    }
    Graphics.DrawTexture(new Rect((float)f + offX, (float)g_arg + offY, w, h), a_arg, new Rect(((float)b_arg + offX) / (float)a_arg.width, (((float)a_arg.height - h) - ((float)c + offY)) / (float)a_arg.height, w / (float)a_arg.width, h / (float)a_arg.height), 0, 0, 0, 0);
}

// RVA: 0x1FA400 Offset: 0x1F9000 VA: 0x101FA400
public void DrawImageAnchored(Image a_arg, int b_arg, int c, int d) {
    if (a_arg == null || a_arg.texture == null) {
        return;
    }
    DrawImageClipFlipped(a_arg, 0, 0, a_arg.texture.width, a_arg.texture.height, 0, b_arg, c, d);
}

// RVA: 0x1F5AA0 Offset: 0x1F46A0 VA: 0x101F5AA0
public static Color IntToColor(int a_arg) {
    return new Color((float)((a_arg >> 16) & 0xff) * 0.00390625f, (float)((a_arg >> 8) & 0xff) * 0.00390625f, (float)(a_arg & 0xff) * 0.00390625f, 1f);
}

// RVA: 0x1FB790 Offset: 0x1FA390 VA: 0x101FB790
public static int getRealImageWidth(Image a_arg) {
    return a_arg != null ? a_arg.h : 0;
}

// RVA: 0x1FB7B0 Offset: 0x1FA3B0 VA: 0x101FB7B0
public void DrawThickLine(int a_arg, int b_arg, int c, int d, int e, int f) {
  FillRect(mGraphics.zoomLevel * a_arg, mGraphics.zoomLevel * b_arg, mGraphics.zoomLevel * c, mGraphics.zoomLevel * d);
  return;
}

// RVA: 0x1F8C60 Offset: 0x1F7860 VA: 0x101F8C60
public void DrawImageClipMirror(Image a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i, bool j) {
    if (GraphicsSettingsModule.instance.selectedPart < 4 && a_arg != null) {
        float value = GraphicsSettingsModule.instance.GetValue();
        if (value == 0f) {
            DrawImageClipFlipped(a_arg, b_arg, c, d, e, f, g_arg, h, i);
            return;
        }
        DrawImageHueShifted(a_arg, (float)(mGraphics.zoomLevel * b_arg), (float)(mGraphics.zoomLevel * c), mGraphics.zoomLevel * d, mGraphics.zoomLevel * e, f, mGraphics.zoomLevel * g_arg, mGraphics.zoomLevel * h, i, value);
    }
}

// RVA: 0x1FA770 Offset: 0x1F9370 VA: 0x101FA770
public void DrawImageHueShifted(Image a_arg, float b_arg, float c, int d, int e, int f, int g_arg, int h, int i, float j) {
    if (a_arg == null || a_arg.texture == null) {
        return;
    }
    if (isTranslate) {
        g_arg += translateX;
        h += translateY;
    }
    float srcW = (float)d;
    float srcH = (float)e;
    float anchorX = 0f;
    float anchorY = 0f;
    float scaleX = 1f;
    int scaleY = 1;
    float clipOffX = 0f;
    float clipOffY = 0f;
    float flipU = 0f;
    if ((mGraphics.HCENTER & i) != 0) {
        anchorX = 0f - srcW * 0.5f;
    }
    if ((mGraphics.VCENTER & i) != 0) {
        anchorY = 0f - srcH * 0.5f;
    }
    if ((mGraphics.RIGHT & i) != 0) {
        anchorX = anchorX - srcW;
    }
    if ((mGraphics.BOTTOM & i) != 0) {
        anchorY = anchorY - srcH;
    }
    g_arg = g_arg + (int)anchorX;
    float destY = (float)(h + (int)anchorY);
    float visW = srcW;
    float visH = srcH;
    if (isClip) {
        int clipX_arg = clipX;
        int clipY_arg = 0;
        if (isTranslate) {
            clipX_arg += clipTX;
            clipY_arg = clipTY;
        }
        clipY_arg += clipY;
        float fClipX = (float)clipX_arg;
        float fClipY = (float)clipY_arg;
        float fG = (float)g_arg;
        clipOffX = fClipX;
        if (fClipX < fG) {
            clipOffX = fG;
        }
        clipOffY = fClipY;
        if (fClipY < destY) {
            clipOffY = destY;
        }
        float right = (float)clipW + fClipX;
        visW = (float)d + fG;
        if (right <= visW) {
            visW = right;
        }
        float bottom = (float)clipH + fClipY;
        visH = (float)e + destY;
        if (bottom <= visH) {
            visH = bottom;
        }
        visW = visW - clipOffX;
        visH = visH - clipOffY;
        if (visW <= 0f) {
            return;
        }
        if (visH <= 0f) {
            return;
        }
        clipOffX = clipOffX - fG;
        clipOffY = clipOffY - destY;
        if (f == 2 || f == 4) {
            if (g_arg < clipX_arg) {
                flipU = 0f - clipOffX;
            }
            else if (clipW + clipX_arg < d + g_arg) {
                flipU = (float)(((d - clipW) - clipX_arg) + g_arg);
            }
        }
    }
    float drawOffX = 0f;
    float drawOffY = 0f;
    bool useMatrix;
    if (f == 1) {
        drawOffY = visH;
        scaleY = -1;
        useMatrix = false;
    }
    else if (f == 2) {
        drawOffX = visW;
        scaleX = -1f;
        useMatrix = false;
    }
    else if (f == 3) {
        drawOffX = visW;
        scaleX = -1f;
        drawOffY = visH;
        scaleY = -1;
        useMatrix = false;
    }
    else if (f == 4 || f == 5 || f == 6) {
        useMatrix = true;
    }
    else {
        useMatrix = f == 7;
    }
    Matrix4x4 savedMatrix = GUI.matrix;
    if (useMatrix) {
        float centerX = (float)d * 0.5f + (float)g_arg;
        float centerY = (float)e * 0.5f + destY;
        float angleDeg;
        switch (f) {
            case 4:
                drawOffX = drawOffX + visW;
                scaleX = -1f;
                angleDeg = 270f;
                break;
            case 5:
                angleDeg = 90f;
                break;
            case 7:
                drawOffY = drawOffY + visH;
                scaleY = -1;
                angleDeg = 270f;
                break;
            default:
                angleDeg = 270f;
                break;
        }
        GUI.matrix = savedMatrix * (Matrix4x4.TRS(new Vector3(centerX, centerY, 0f), Quaternion.Euler(0f, 0f, angleDeg), Vector3.one) * Matrix4x4.TRS(new Vector3(-centerX, -centerY, 0f), Quaternion.identity, Vector3.one));
    }
    float drawX = (float)g_arg + clipOffX + drawOffX;
    float drawY = destY + clipOffY + drawOffY;
    float texW = (float)a_arg.texture.width;
    float texH = (float)a_arg.texture.height;
    if (texW > 0f && texH > 0f) {
        Rect rect = new Rect(drawX, drawY, scaleX * visW, (float)scaleY * visH);
        Rect srcRect = new Rect((clipOffX + b_arg + flipU) / texW, ((texH - visH) - (clipOffY + c)) / texH, visW / texW, visH / texH);
        if (j == 0f || mGraphics.hueMaterial == null) {
            Graphics.DrawTexture(rect, a_arg.texture, srcRect, 0, 0, 0, 0);
        }
        else {
            if (mGraphics.s_lastHueValue != j) {
                mGraphics.s_lastHueValue = j;
                mGraphics.hueMaterial.SetFloat("_Hue", j);
            }
            Graphics.DrawTexture(rect, a_arg.texture, srcRect, 0, 0, 0, 0, mGraphics.hueMaterial);
        }
    }
    if (useMatrix) {
        GUI.matrix = savedMatrix;
    }
}

// RVA: 0x1F8670 Offset: 0x1F7270 VA: 0x101F8670
public void SetArgbWithAlpha(int a_arg, float b_arg) {
    float blue = (float)(a_arg & 0xff) * 0.00390625f;
    float green = (float)((a_arg >> 8) & 0xff) * 0.00390625f;
    float red = (float)((a_arg >> 16) & 0xff) * 0.00390625f;
    b = blue;
    g = green;
    r = red;
    a = b_arg;
    clTrans.r = red;
    clTrans.g = green;
    clTrans.b = blue;
    clTrans.a = b_arg;
}

// RVA: 0x1FB770 Offset: 0x1FA370 VA: 0x101FB770
public static int getRealImageHeight(Image a_arg) {
    return a_arg != null ? a_arg.w : 0;
}

// RVA: 0x1F7090 Offset: 0x1F5C90 VA: 0x101F7090
public int GetTranslateX() {
    int num1 = translateY;
    int z = mGraphics.zoomLevel;
    return (z > 0 ? num1 / z : num1) + mGraphics.addYWhenOpenKeyBoard;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0
internal void drawSmallRegion(Small a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i) {
  return;
}

// RVA: 0x1F6FC0 Offset: 0x1F5BC0 VA: 0x101F6FC0
public void Translate(int a_arg, int b_arg) {
    int num1;
    int num2;
  num1 = mGraphics.zoomLevel;
  num2 = mGraphics.zoomLevel;
  isTranslate = 1 != 0;
  num1 = translateX + num1 * a_arg;
  num2 = translateY + num2 * b_arg;
  translateX = num1;
  translateY = num2;
  if ((num1 == 0) && (num2 == 0)) {
    isTranslate = 0 != 0;
  }
  return;
}

// RVA: 0x1FB3A0 Offset: 0x1F9FA0 VA: 0x101FB3A0
public void CreateLineMaterial() {
  isClip = 0 != 0;
  isTranslate = false;
  translateX = 0;
  translateY = 0;
  return;
}

// RVA: 0x1F86F0 Offset: 0x1F72F0 VA: 0x101F86F0
public void drawRegion(Image a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i) {
    if (a_arg != null) {
        float value = GraphicsSettingsModule.instance.GetValue();
        DrawImageHueShifted(a_arg, (float)(mGraphics.zoomLevel * b_arg), (float)(mGraphics.zoomLevel * c), mGraphics.zoomLevel * d, mGraphics.zoomLevel * e, f, mGraphics.zoomLevel * g_arg, mGraphics.zoomLevel * h, i, value);
    }
}

// RVA: 0x1F8470 Offset: 0x1F7070 VA: 0x101F8470
public void SetColorWithAlpha(Color a_arg, float b_arg) {
    b = a_arg.b;
    g = a_arg.g;
    r = a_arg.r;
    a = b_arg;
    clTrans.r = a_arg.r;
    clTrans.g = a_arg.g;
    clTrans.b = a_arg.b;
    clTrans.a = b_arg;
}

// RVA: 0x1F71C0 Offset: 0x1F5DC0 VA: 0x101F71C0
public int GetClipX() {
  return GameScr.camY;
}

// RVA: 0x1F80D0 Offset: 0x1F6CD0 VA: 0x101F80D0
public void FillRectAlpha(int a_arg, int b_arg, int c, int d, float e) {
    a_arg = mGraphics.zoomLevel * a_arg;
    b_arg = mGraphics.zoomLevel * b_arg;
    c = mGraphics.zoomLevel * c;
    d = mGraphics.zoomLevel * d;
    if (c < 0) {
        return;
    }
    if (d < 0) {
        return;
    }
    if (isTranslate) {
        a_arg += translateX;
        b_arg += translateY;
    }
    Color savedColor = GUI.color;
    GUI.color = clTrans;
    if (isClip) {
        int clipX_arg = clipX;
        int clipY_arg = 0;
        if (isTranslate) {
            clipX_arg += clipTX;
            clipY_arg = clipTY;
        }
        clipY_arg += clipY;
        int nx = a_arg;
        if (a_arg <= clipX_arg) {
            nx = clipX_arg;
        }
        int ny = b_arg;
        if (b_arg <= clipY_arg) {
            ny = clipY_arg;
        }
        int right = clipX_arg + clipW;
        int x2 = a_arg + c;
        if (right <= x2) {
            x2 = right;
        }
        c = x2 - nx;
        int bottom = clipH + clipY_arg;
        int y2 = d + b_arg;
        if (bottom <= y2) {
            y2 = bottom;
        }
        d = y2 - ny;
        if (c < 1 || d < 1) {
            GUI.color = savedColor;
            return;
        }
        a_arg = nx;
        b_arg = ny;
        if (e != 0f && mGraphics.hueMaterial != null) {
            mGraphics.hueMaterial.SetFloat("_Hue", e);
        }
    }
    GUI.DrawTexture(new Rect(a_arg, b_arg, c, d), Texture2D.whiteTexture, ScaleMode.StretchToFill);
    GUI.color = savedColor;
}

// RVA: 0x1F84C0 Offset: 0x1F70C0 VA: 0x101F84C0
public void DrawString(string a_arg, int b_arg, int c, GUIStyle d) {
    if (string.IsNullOrEmpty(a_arg)) return;
    int x = mGraphics.zoomLevel * b_arg;
    int y = mGraphics.zoomLevel * (c + 1);
    if (isTranslate) {
        x += translateX;
        y += translateY;
    }
    if (y > Screen.height + 24 || y < -110) return;
    int gx = 0;
    int gy = 0;
    bool needClip = isClip;
    if (needClip) {
        gx = clipX;
        gy = clipY;
        if (isTranslate) {
            gx += clipTX;
            gy += clipTY;
        }
        if (gx <= 0 && gy <= 0 && gx + clipW >= Screen.width && gy + clipH >= Screen.height) {
            needClip = false;
            gx = 0;
            gy = 0;
        } else {
            GUI.BeginGroup(new Rect(gx, gy, clipW, clipH));
        }
    }
    GUI.Label(new Rect(x - gx, y - gy, ScreenScaler.scaleX_mun, 100f), a_arg, d);
    if (needClip) {
        GUI.EndGroup();
    }
}

// RVA: 0x1F8360 Offset: 0x1F6F60 VA: 0x101F8360
public void SetGray(int a_arg) {
    int color = GraphicsSettingsModule.instance.GetColorIndex(a_arg);
    a = 255f;
    clTrans.a = 255f;
    float blue = (float)(color & 0xff) * 0.00390625f;
    float green = (float)((color >> 8) & 0xff) * 0.00390625f;
    float red = (float)((color >> 16) & 0xff) * 0.00390625f;
    b = blue;
    g = green;
    r = red;
    clTrans.r = red;
    clTrans.g = green;
    clTrans.b = blue;
}

// RVA: 0x1F7DA0 Offset: 0x1F69A0 VA: 0x101F7DA0
public void DrawLine(int a_arg, int b_arg, int c, int d) {
  FillRect(a_arg, b_arg, c, 1);
  FillRect(a_arg, b_arg, 1, d);
  FillRect(a_arg + c, b_arg, 1, d + 1);
  FillRect(a_arg, b_arg + d, c + 1, 1);
  return;
}

// RVA: 0x1FB250 Offset: 0x1F9E50 VA: 0x101FB250
public void DrawImageScaled(Image a_arg, float b_arg, float c, int d) {
    if (GraphicsSettingsModule.instance.selectedPart < 3 && a_arg != null) {
        DrawImageClipRotated(a_arg, 0, 0, a_arg.getHeight(), a_arg.getWidth(), 0, b_arg, c, d);
    }
}

// RVA: 0x1F7240 Offset: 0x1F5E40 VA: 0x101F7240
public int GetClipWidth() {
  return GameScr.screenHeight;
}

// RVA: 0x1F7EC0 Offset: 0x1F6AC0 VA: 0x101F7EC0
public void FillRect(int a_arg, int b_arg, int c, int d) {
    a_arg = mGraphics.zoomLevel * a_arg;
    b_arg = mGraphics.zoomLevel * b_arg;
    c = mGraphics.zoomLevel * c;
    d = mGraphics.zoomLevel * d;
    if (c < 0) {
        return;
    }
    if (d < 0) {
        return;
    }
    if (isTranslate) {
        a_arg += translateX;
        b_arg += translateY;
    }
    Color savedColor = GUI.color;
    GUI.color = clTrans;
    if (isClip) {
        int clipX_arg = clipX;
        int clipY_arg = 0;
        if (isTranslate) {
            clipX_arg += clipTX;
            clipY_arg = clipTY;
        }
        clipY_arg += clipY;
        int nx = a_arg;
        if (a_arg <= clipX_arg) {
            nx = clipX_arg;
        }
        int ny = b_arg;
        if (b_arg <= clipY_arg) {
            ny = clipY_arg;
        }
        int right = clipX_arg + clipW;
        int x2 = a_arg + c;
        if (right <= x2) {
            x2 = right;
        }
        c = x2 - nx;
        int bottom = clipH + clipY_arg;
        int y2 = d + b_arg;
        if (bottom <= y2) {
            y2 = bottom;
        }
        d = y2 - ny;
        if (c < 1 || d < 1) {
            GUI.color = savedColor;
            return;
        }
        a_arg = nx;
        b_arg = ny;
    }
    GUI.DrawTexture(new Rect(a_arg, b_arg, c, d), Texture2D.whiteTexture, ScaleMode.StretchToFill);
    GUI.color = savedColor;
}

// RVA: 0x1FB480 Offset: 0x1FA080 VA: 0x101FB480
public static int GetImageHeight(Image a_arg) {
    return a_arg != null ? a_arg.getWidth() : 0;
}

// RVA: 0x1F6CF0 Offset: 0x1F58F0 VA: 0x101F6CF0
public mGraphics() {
    isTranslate = true;
    size = new Vector2(128f, 128f);
    relativePosition = new Vector2(0f, 0f);
    clTrans = new Color(1f, 1f, 1f, 1f);
}

// RVA: 0x1F7200 Offset: 0x1F5E00 VA: 0x101F7200
public int GetClipY() {
  return GameScr.screenWidth;
}

// RVA: 0x1FA5A0 Offset: 0x1F91A0 VA: 0x101FA5A0
public void DrawImageAlpha(Image a_arg, int b_arg, int c, int d, float e) {
    if (GraphicsSettingsModule.instance.selectedPart < 3 && a_arg != null) {
        DrawImageClipScaledAlt(a_arg, 0, 0, a_arg.getHeight(), a_arg.getWidth(), 0, b_arg, c, d, e);
    }
}

// RVA: 0x1FB4A0 Offset: 0x1FA0A0 VA: 0x101FB4A0
public static bool IsTransparent(Color a_arg) {
    if (9.999999439624929E-11 <= (double)(a_arg.r * a_arg.r + a_arg.g * a_arg.g + a_arg.b * a_arg.b + a_arg.a * a_arg.a)) {
        float dr = a_arg.r - mGraphics.transParentColor.r;
        float dg = a_arg.g - mGraphics.transParentColor.g;
        float db = a_arg.b - mGraphics.transParentColor.b;
        float da = a_arg.a - mGraphics.transParentColor.a;
        return 9.999999439624929E-11 <= (double)(dr * dr + dg * dg + db * db + da * da);
    }
    return false;
}

// RVA: 0x1FA0B0 Offset: 0x1F8CB0 VA: 0x101FA0B0
public void DrawImageSimple(Image a_arg, int b_arg, int c, int d) {
    if (GraphicsSettingsModule.instance.selectedPart < 3 && a_arg != null) {
        DrawImageClipFlipped(a_arg, 0, 0, a_arg.getHeight(), a_arg.getWidth(), 0, b_arg, c, d);
    }
}

// RVA: 0x1F6B60 Offset: 0x1F5760 VA: 0x101F6B60
static mGraphics() {
    if (mGraphics.hueMaterial == null) {
        Shader shader = Shader.Find("Custom/HueShift");
        if (shader != null && shader.isSupported) {
            mGraphics.hueMaterial = new Material(shader);
        }
    }
}

// RVA: 0x1FB3C0 Offset: 0x1F9FC0 VA: 0x101FB3C0
public Rect IntersectRect(Rect a_arg, Rect b_arg) {
    float x = a_arg.x;
    if (a_arg.x <= b_arg.x) {
        x = b_arg.x;
    }
    float y = a_arg.y;
    if (a_arg.y <= b_arg.y) {
        y = b_arg.y;
    }
    float right = a_arg.width + a_arg.x;
    if (b_arg.width + b_arg.x <= right) {
        right = b_arg.width + b_arg.x;
    }
    float bottom = a_arg.height + a_arg.y;
    if (b_arg.height + b_arg.y <= bottom) {
        bottom = b_arg.height + b_arg.y;
    }
    if (0f < right - x && 0f < bottom - y) {
        return new Rect(x, y, right - x, bottom - y);
    }
    return new Rect(0f, 0f, 0f, 0f);
}

// RVA: 0x1F8810 Offset: 0x1F7410 VA: 0x101F8810
public void DrawImageClipFlipped(Image a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i) {
    if (GraphicsSettingsModule.instance.selectedPart < 4 && a_arg != null) {
        _drawRegion(a_arg, (float)(mGraphics.zoomLevel * b_arg), (float)(mGraphics.zoomLevel * c), mGraphics.zoomLevel * d, mGraphics.zoomLevel * e, f, mGraphics.zoomLevel * g_arg, mGraphics.zoomLevel * h, i);
    }
}

// RVA: 0x1F8DE0 Offset: 0x1F79E0 VA: 0x101F8DE0
public void DrawImageTransformed(Image a_arg, int b_arg, int c, int d, int e, int f, float g_arg, float h, int i) {
    if (a_arg == null || a_arg.texture == null) {
        return;
    }
    float destX = g_arg;
    float destY = h;
    if (isTranslate) {
        destX = (float)translateX + g_arg;
        destY = (float)translateY + h;
    }
    float srcW = (float)d;
    float srcH = (float)e;
    float anchorX = 0f;
    float anchorY = 0f;
    float scaleX = 1f;
    int scaleY = 1;
    float clipOffX = 0f;
    float clipOffY = 0f;
    float flipU = 0f;
    if ((mGraphics.HCENTER & i) != 0) {
        anchorX = 0f - srcW * 0.5f;
    }
    if ((mGraphics.VCENTER & i) != 0) {
        anchorY = 0f - srcH * 0.5f;
    }
    if ((mGraphics.RIGHT & i) != 0) {
        anchorX = anchorX - srcW;
    }
    if ((mGraphics.BOTTOM & i) != 0) {
        anchorY = anchorY - srcH;
    }
    destX = anchorX + destX;
    destY = anchorY + destY;
    float visW = srcW;
    float visH = srcH;
    if (isClip) {
        int clipX_arg = clipX;
        int clipY_arg = 0;
        if (isTranslate) {
            clipX_arg += clipTX;
            clipY_arg = clipTY;
        }
        clipY_arg += clipY;
        float fClipX = (float)clipX_arg;
        float fClipY = (float)clipY_arg;
        clipOffX = fClipX;
        if (fClipX < destX) {
            clipOffX = destX;
        }
        clipOffY = fClipY;
        if (fClipY < destY) {
            clipOffY = destY;
        }
        float right = (float)clipW + fClipX;
        visW = (float)d + destX;
        if (right <= visW) {
            visW = right;
        }
        float bottom = (float)clipH + fClipY;
        visH = (float)e + destY;
        if (bottom <= visH) {
            visH = bottom;
        }
        visW = visW - clipOffX;
        visH = visH - clipOffY;
        if (visW <= 0f) {
            return;
        }
        if (visH <= 0f) {
            return;
        }
        clipOffX = clipOffX - destX;
        clipOffY = clipOffY - destY;
        if (f == 2 || f == 4) {
            if (fClipX <= destX) {
                if ((float)(clipW + clipX_arg) < (float)d + destX) {
                    flipU = 0f - (((float)(clipW + clipX_arg) - destX) - (float)d);
                }
            }
            else {
                flipU = 0f - clipOffX;
            }
        }
    }
    float drawOffX = 0f;
    float drawOffY = 0f;
    bool useMatrix;
    if (f == 1) {
        drawOffY = visH;
        scaleY = -1;
        useMatrix = false;
    }
    else if (f == 2) {
        drawOffX = visW;
        scaleX = -1f;
        useMatrix = false;
    }
    else if (f == 3) {
        drawOffX = visW;
        scaleX = -1f;
        drawOffY = visH;
        scaleY = -1;
        useMatrix = false;
    }
    else {
        useMatrix = f >= 4 && f < 8;
    }
    Matrix4x4 savedMatrix = GUI.matrix;
    if (useMatrix) {
        float centerX = (float)d * 0.5f + destX;
        float centerY = (float)e * 0.5f + destY;
        float angleDeg;
        switch (f) {
            case 4:
                drawOffX = drawOffX + visW;
                scaleX = -1f;
                angleDeg = 270f;
                break;
            case 5:
                angleDeg = 90f;
                break;
            case 7:
                scaleY = -1;
                drawOffY = drawOffY + visH;
                angleDeg = 270f;
                break;
            default:
                angleDeg = 270f;
                break;
        }
        GUI.matrix = savedMatrix * (Matrix4x4.TRS(new Vector3(centerX, centerY, 0f), Quaternion.Euler(0f, 0f, angleDeg), Vector3.one) * Matrix4x4.TRS(new Vector3(-centerX, -centerY, 0f), Quaternion.identity, Vector3.one));
    }
    float drawX = clipOffX + destX + drawOffX;
    float drawY = clipOffY + destY + drawOffY;
    float texW = (float)a_arg.texture.width;
    float texH = (float)a_arg.texture.height;
    if (texW > 0f && texH > 0f) {
        Graphics.DrawTexture(new Rect(drawX, drawY, scaleX * visW, (float)scaleY * visH), a_arg.texture, new Rect(((float)b_arg + clipOffX + flipU) / texW, ((texH - visH) - ((float)c + clipOffY)) / texH, visW / texW, visH / texH), 0, 0, 0, 0);
    }
    if (useMatrix) {
        GUI.matrix = savedMatrix;
    }
}

// RVA: 0x1F8A20 Offset: 0x1F7620 VA: 0x101F8A20
public void DrawImageClipAlt(Image a_arg, int b_arg, int c, int d, int e, int f, int g_arg, int h, int i) {
    if (GraphicsSettingsModule.instance.selectedPart < 4 && a_arg != null) {
        float value = GraphicsSettingsModule.instance.GetValue();
        if (value == 0f) {
            DrawImageClipFlipped(a_arg, b_arg, c, d, e, f, g_arg, h, i);
            return;
        }
        DrawImageHueShifted(a_arg, (float)(mGraphics.zoomLevel * b_arg), (float)(mGraphics.zoomLevel * c), mGraphics.zoomLevel * d, mGraphics.zoomLevel * e, f, mGraphics.zoomLevel * g_arg, mGraphics.zoomLevel * h, i, value);
    }
}
}


