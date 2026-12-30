// GlassIconAtlas — MOD X - H TEAM (ModX_Game).
using System;
using System.Collections.Generic;
using UnityEngine;

public enum GlassIconId
{
    MapPin, Bolt, Flame, Pickup, Bag, TargetRings, BossSkull, Bell,
    Star, UserPlus, History, ChatBubble, UsersFusion, MoveArrows, StatChart, HeartBean,
    PowerOff, DailyTask, SkinUser, EyeDisplay, Crosshair, SpeedFps, PaletteGfx, HelpQuestion,
    InfoCircle, KeyLogin, BookScan, ImageBg, MenuCompact, BagGrid, PanelGlass, LayersGlass,
    HeaderPin, HeaderClose
}

public static class GlassIconAtlas
{
    private const int TexSize = 40;
    private const int IconCount = 34;
    private static readonly Texture2D[] s_cache = new Texture2D[IconCount];
    private static readonly Color32[][] s_prebaked = new Color32[IconCount][];
    private static readonly float[] s_starX = new float[11];
    private static readonly float[] s_starY = new float[11];
    private static int s_bgStarted;
    private static bool s_allUploaded;

    static GlassIconAtlas()
    {
        for (int i = 0; i <= 10; i++)
        {
            double ang = Math.PI * 0.5 + i * (Math.PI / 5.0);
            float rad = (i % 2 == 0) ? 0.64f : 0.26f;
            s_starX[i] = (float)(Math.Cos(ang) * rad);
            s_starY[i] = (float)(Math.Sin(ang) * rad);
        }
    }

    public static void StartBackgroundPrewarm()
    {
        if (System.Threading.Interlocked.Exchange(ref s_bgStarted, 1) != 0) return;
        System.Threading.ThreadPool.QueueUserWorkItem(delegate
        {
            for (int i = 0; i < IconCount; i++)
            {
                if (s_prebaked[i] == null)
                {
                    s_prebaked[i] = ComputeIconPixels((GlassIconId)i);
                }
            }
        });
    }

    public static void PrewarmTexturesImmediate(int maxCount)
    {
        if (s_allUploaded) return;
        int uploaded = 0;
        int readyCount = 0;
        for (int i = 0; i < IconCount; i++)
        {
            if (s_cache[i] != null)
            {
                readyCount++;
                continue;
            }
            if (uploaded < maxCount && s_prebaked[i] != null)
            {
                s_cache[i] = UploadTexture(s_prebaked[i]);
                uploaded++;
                readyCount++;
            }
        }
        if (readyCount >= IconCount) s_allUploaded = true;
    }

    public static Texture2D Get(GlassIconId id)
    {
        int idx = (int)id;
        if (idx < 0 || idx >= IconCount) return null;
        Texture2D tex = s_cache[idx];
        if (tex != null) return tex;
        Color32[] pixels = s_prebaked[idx];
        if (pixels == null)
        {
            pixels = ComputeIconPixels(id);
            s_prebaked[idx] = pixels;
        }
        tex = UploadTexture(pixels);
        s_cache[idx] = tex;
        return tex;
    }

    private static Texture2D UploadTexture(Color32[] pixels)
    {
        Texture2D tex = new Texture2D(TexSize, TexSize, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave
        };
        tex.SetPixels32(pixels);
        tex.Apply(false, true);
        return tex;
    }

    private static Color32[] ComputeIconPixels(GlassIconId id)
    {
        Color32[] pixels = new Color32[TexSize * TexSize];
        float halfStroke = 0.058f;
        float invAa = TexSize * 0.5f;
        for (int py = 0; py < TexSize; py++)
        {
            float ny = ((py + 0.5f) / TexSize) * 2f - 1f;
            int row = py * TexSize;
            for (int px = 0; px < TexSize; px++)
            {
                float nx = ((px + 0.5f) / TexSize) * 2f - 1f;
                float d = EvalIcon(id, nx, ny, halfStroke);
                float a = 0.5f - d * invAa;
                byte alpha = a <= 0f ? (byte)0 : (a >= 1f ? (byte)255 : (byte)(a * 255f + 0.5f));
                pixels[row + px] = new Color32(255, 255, 255, alpha);
            }
        }
        return pixels;
    }

    private static float SdCircle(float x, float y, float cx, float cy, float r)
    {
        float dx = x - cx, dy = y - cy;
        return (float)Math.Sqrt(dx * dx + dy * dy) - r;
    }

    private static float SdRing(float x, float y, float cx, float cy, float r, float w)
    {
        float v = SdCircle(x, y, cx, cy, r);
        return (v < 0f ? -v : v) - w;
    }

    private static float SdSeg(float px, float py, float ax, float ay, float bx, float by, float w)
    {
        float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
        float denom = bax * bax + bay * bay;
        float h = denom > 1e-6f ? (pax * bax + pay * bay) / denom : 0f;
        if (h < 0f) h = 0f; else if (h > 1f) h = 1f;
        float dx = pax - bax * h, dy = pay - bay * h;
        return (float)Math.Sqrt(dx * dx + dy * dy) - w;
    }

    private static float SdRoundBox(float px, float py, float cx, float cy, float hx, float hy, float r)
    {
        float adx = px - cx; if (adx < 0f) adx = -adx;
        float ady = py - cy; if (ady < 0f) ady = -ady;
        float qx = adx - hx + r, qy = ady - hy + r;
        float ox = qx > 0f ? qx : 0f, oy = qy > 0f ? qy : 0f;
        float m = qx > qy ? qx : qy;
        return (m < 0f ? m : 0f) + (float)Math.Sqrt(ox * ox + oy * oy) - r;
    }

    private static float SdRoundBoxOutline(float px, float py, float cx, float cy, float hx, float hy, float r, float w)
    {
        float v = SdRoundBox(px, py, cx, cy, hx, hy, r);
        return (v < 0f ? -v : v) - w;
    }

    private static float SdArc(float x, float y, float cx, float cy, float r, float aMin, float aMax, float w)
    {
        float dx = x - cx, dy = y - cy;
        float ang = (float)Math.Atan2(dy, dx);
        if (ang >= aMin && ang <= aMax)
        {
            float v = (float)Math.Sqrt(dx * dx + dy * dy) - r;
            return (v < 0f ? -v : v) - w;
        }
        float ax = cx + (float)Math.Cos(aMin) * r, ay = cy + (float)Math.Sin(aMin) * r;
        float bx = cx + (float)Math.Cos(aMax) * r, by = cy + (float)Math.Sin(aMax) * r;
        float da = (float)Math.Sqrt((x - ax) * (x - ax) + (y - ay) * (y - ay)) - w;
        float db = (float)Math.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by)) - w;
        return da < db ? da : db;
    }

    private static float U(float a, float b) { return a < b ? a : b; }
    private static float U(float a, float b, float c) { return U(U(a, b), c); }
    private static float U(float a, float b, float c, float d) { return U(U(a, b), U(c, d)); }

    private static float EvalIcon(GlassIconId id, float x, float y, float w)
    {
        switch (id)
        {
            case GlassIconId.MapPin:
                return U(SdArc(x, y, 0f, 0.22f, 0.42f, -0.25f, Mathf.PI + 0.25f, w),
                    SdSeg(x, y, -0.40f, 0.12f, 0f, -0.68f, w),
                    SdSeg(x, y, 0.40f, 0.12f, 0f, -0.68f, w),
                    SdRing(x, y, 0f, 0.22f, 0.15f, w * 0.9f));
            case GlassIconId.Bolt:
                return U(U(SdSeg(x, y, 0.12f, 0.68f, -0.34f, -0.02f, w),
                    SdSeg(x, y, -0.34f, -0.02f, 0.08f, -0.02f, w),
                    SdSeg(x, y, 0.08f, -0.02f, -0.14f, -0.68f, w)),
                    U(SdSeg(x, y, -0.14f, -0.68f, 0.34f, 0.06f, w),
                    SdSeg(x, y, 0.34f, 0.06f, -0.04f, 0.06f, w)));
            case GlassIconId.Flame:
                return U(U(SdArc(x, y, 0f, -0.18f, 0.46f, -Mathf.PI + 0.05f, -0.05f, w),
                    SdSeg(x, y, -0.46f, -0.15f, -0.28f, 0.28f, w),
                    SdSeg(x, y, -0.28f, 0.28f, -0.10f, 0.12f, w),
                    SdSeg(x, y, -0.10f, 0.12f, 0.06f, 0.68f, w)),
                    U(SdSeg(x, y, 0.06f, 0.68f, 0.44f, 0.04f, w),
                    SdSeg(x, y, 0.44f, 0.04f, 0.46f, -0.18f, w),
                    SdRing(x, y, 0f, -0.24f, 0.16f, w * 0.85f)));
            case GlassIconId.Pickup:
                return U(U(SdSeg(x, y, 0f, 0.62f, 0f, -0.22f, w),
                    SdSeg(x, y, -0.26f, 0.04f, 0f, -0.22f, w),
                    SdSeg(x, y, 0.26f, 0.04f, 0f, -0.22f, w)),
                    U(SdSeg(x, y, -0.52f, -0.56f, 0.52f, -0.56f, w),
                    SdSeg(x, y, -0.52f, -0.56f, -0.52f, -0.34f, w),
                    SdSeg(x, y, 0.52f, -0.56f, 0.52f, -0.34f, w)));
            case GlassIconId.Bag:
                return U(SdRoundBoxOutline(x, y, 0f, -0.16f, 0.52f, 0.44f, 0.12f, w),
                    SdArc(x, y, 0f, 0.28f, 0.24f, 0f, Mathf.PI, w));
            case GlassIconId.TargetRings:
                return U(SdRing(x, y, 0f, 0f, 0.58f, w), SdRing(x, y, 0f, 0f, 0.30f, w * 0.92f), SdCircle(x, y, 0f, 0f, 0.09f));
            case GlassIconId.BossSkull:
                return U(U(SdArc(x, y, 0f, 0.10f, 0.52f, -0.38f, Mathf.PI + 0.38f, w),
                    SdSeg(x, y, -0.48f, -0.09f, -0.30f, -0.26f, w),
                    SdSeg(x, y, 0.48f, -0.09f, 0.30f, -0.26f, w),
                    SdRoundBoxOutline(x, y, 0f, -0.42f, 0.30f, 0.16f, 0.06f, w)),
                    U(SdCircle(x, y, -0.20f, 0.12f, 0.11f), SdCircle(x, y, 0.20f, 0.12f, 0.11f),
                    SdSeg(x, y, -0.10f, -0.38f, -0.10f, -0.56f, w * 0.85f),
                    SdSeg(x, y, 0.10f, -0.38f, 0.10f, -0.56f, w * 0.85f)));
            case GlassIconId.Bell:
                return U(U(SdArc(x, y, 0f, 0.16f, 0.40f, 0f, Mathf.PI, w),
                    SdSeg(x, y, -0.40f, 0.16f, -0.50f, -0.34f, w),
                    SdSeg(x, y, 0.40f, 0.16f, 0.50f, -0.34f, w)),
                    U(SdSeg(x, y, -0.54f, -0.34f, 0.54f, -0.34f, w),
                    SdArc(x, y, 0f, -0.36f, 0.16f, -Mathf.PI, 0f, w),
                    SdSeg(x, y, 0f, 0.56f, 0f, 0.68f, w)));
            case GlassIconId.Star:
            {
                float d = 10f;
                for (int i = 0; i < 10; i++)
                {
                    d = U(d, SdSeg(x, y, s_starX[i], s_starY[i], s_starX[i + 1], s_starY[i + 1], w * 0.9f));
                }
                return d;
            }
            case GlassIconId.UserPlus:
                return U(SdRing(x, y, -0.14f, 0.28f, 0.24f, w),
                    SdArc(x, y, -0.14f, -0.54f, 0.46f, 0.22f, Mathf.PI - 0.22f, w),
                    SdSeg(x, y, 0.26f, 0.10f, 0.66f, 0.10f, w),
                    SdSeg(x, y, 0.46f, -0.10f, 0.46f, 0.30f, w));
            case GlassIconId.History:
                return U(U(SdArc(x, y, 0f, 0f, 0.54f, -2.35f, 2.55f, w),
                    SdSeg(x, y, -0.46f, 0.30f, -0.56f, 0.56f, w),
                    SdSeg(x, y, -0.46f, 0.30f, -0.20f, 0.36f, w)),
                    U(SdSeg(x, y, 0f, 0.30f, 0f, 0f, w), SdSeg(x, y, 0f, 0f, 0.24f, -0.16f, w)));
            case GlassIconId.ChatBubble:
                return U(SdRoundBoxOutline(x, y, 0f, 0.08f, 0.56f, 0.42f, 0.16f, w),
                    SdSeg(x, y, -0.28f, -0.34f, -0.44f, -0.60f, w),
                    SdSeg(x, y, -0.44f, -0.60f, -0.06f, -0.34f, w));
            case GlassIconId.UsersFusion:
                return U(SdRing(x, y, -0.22f, 0.28f, 0.21f, w),
                    SdArc(x, y, -0.22f, -0.54f, 0.42f, 0.28f, Mathf.PI - 0.20f, w),
                    SdRing(x, y, 0.26f, 0.22f, 0.18f, w * 0.92f),
                    SdArc(x, y, 0.26f, -0.54f, 0.38f, 0.20f, Mathf.PI * 0.65f, w * 0.92f));
            case GlassIconId.MoveArrows:
                return U(U(SdSeg(x, y, 0f, -0.60f, 0f, 0.60f, w), SdSeg(x, y, -0.60f, 0f, 0.60f, 0f, w)),
                    U(U(SdSeg(x, y, -0.16f, 0.44f, 0f, 0.60f, w), SdSeg(x, y, 0.16f, 0.44f, 0f, 0.60f, w)),
                    U(SdSeg(x, y, -0.16f, -0.44f, 0f, -0.60f, w), SdSeg(x, y, 0.16f, -0.44f, 0f, -0.60f, w)),
                    U(SdSeg(x, y, -0.44f, 0.16f, -0.60f, 0f, w), SdSeg(x, y, -0.44f, -0.16f, -0.60f, 0f, w)),
                    U(SdSeg(x, y, 0.44f, 0.16f, 0.60f, 0f, w), SdSeg(x, y, 0.44f, -0.16f, 0.60f, 0f, w))));
            case GlassIconId.StatChart:
                return U(U(SdSeg(x, y, -0.56f, 0.56f, -0.56f, -0.52f, w), SdSeg(x, y, -0.56f, -0.52f, 0.58f, -0.52f, w)),
                    SdSeg(x, y, -0.36f, -0.24f, -0.08f, 0.12f, w),
                    SdSeg(x, y, -0.08f, 0.12f, 0.16f, -0.08f, w),
                    SdSeg(x, y, 0.16f, -0.08f, 0.50f, 0.40f, w));
            case GlassIconId.HeartBean:
                return U(SdArc(x, y, -0.25f, 0.22f, 0.26f, 0f, Mathf.PI + 0.35f, w),
                    SdArc(x, y, 0.25f, 0.22f, 0.26f, -0.35f, Mathf.PI, w),
                    SdSeg(x, y, -0.49f, 0.12f, 0f, -0.58f, w),
                    SdSeg(x, y, 0.49f, 0.12f, 0f, -0.58f, w));
            case GlassIconId.PowerOff:
                return U(SdArc(x, y, 0f, -0.06f, 0.52f, -Mathf.PI, 0.92f, w),
                    SdArc(x, y, 0f, -0.06f, 0.52f, 2.22f, Mathf.PI, w),
                    SdSeg(x, y, 0f, 0.12f, 0f, 0.66f, w));
            case GlassIconId.DailyTask:
                return U(SdRoundBoxOutline(x, y, 0f, -0.06f, 0.46f, 0.56f, 0.10f, w),
                    SdRoundBoxOutline(x, y, 0f, 0.50f, 0.22f, 0.12f, 0.05f, w),
                    SdSeg(x, y, -0.24f, 0.08f, 0.24f, 0.08f, w * 0.85f),
                    SdSeg(x, y, -0.24f, -0.18f, 0.24f, -0.18f, w * 0.85f));
            case GlassIconId.SkinUser:
                return U(SdRing(x, y, 0f, 0.32f, 0.24f, w), SdArc(x, y, 0f, -0.56f, 0.52f, 0.25f, Mathf.PI - 0.25f, w));
            case GlassIconId.EyeDisplay:
                return U(SdArc(x, y, 0f, -0.45f, 0.78f, 0.82f, Mathf.PI - 0.82f, w),
                    SdArc(x, y, 0f, 0.45f, 0.78f, -Mathf.PI + 0.82f, -0.82f, w),
                    SdRing(x, y, 0f, 0f, 0.19f, w));
            case GlassIconId.Crosshair:
                return U(U(SdRing(x, y, 0f, 0f, 0.44f, w), SdCircle(x, y, 0f, 0f, 0.09f)),
                    U(SdSeg(x, y, 0f, 0.34f, 0f, 0.66f, w), SdSeg(x, y, 0f, -0.34f, 0f, -0.66f, w),
                    SdSeg(x, y, -0.34f, 0f, -0.66f, 0f, w), SdSeg(x, y, 0.34f, 0f, 0.66f, 0f, w)));
            case GlassIconId.SpeedFps:
                return U(SdArc(x, y, 0f, -0.18f, 0.56f, -0.18f, Mathf.PI + 0.18f, w),
                    SdSeg(x, y, 0f, -0.18f, 0.30f, 0.16f, w), SdCircle(x, y, 0f, -0.18f, 0.09f));
            case GlassIconId.PaletteGfx:
                return U(SdRing(x, y, 0f, 0f, 0.54f, w),
                    U(SdCircle(x, y, -0.22f, 0.18f, 0.08f), SdCircle(x, y, 0.04f, 0.26f, 0.08f),
                    SdCircle(x, y, 0.24f, 0.08f, 0.08f), SdCircle(x, y, -0.20f, -0.14f, 0.08f)));
            case GlassIconId.HelpQuestion:
                return U(SdArc(x, y, 0f, 0.24f, 0.26f, -0.35f, Mathf.PI - 0.15f, w),
                    SdSeg(x, y, 0.22f, 0.14f, 0f, -0.06f, w),
                    SdSeg(x, y, 0f, -0.06f, 0f, -0.24f, w), SdCircle(x, y, 0f, -0.50f, 0.08f));
            case GlassIconId.InfoCircle:
                return U(SdRing(x, y, 0f, 0f, 0.56f, w), SdCircle(x, y, 0f, 0.28f, 0.075f), SdSeg(x, y, 0f, 0.04f, 0f, -0.34f, w));
            case GlassIconId.KeyLogin:
                return U(SdRing(x, y, -0.30f, 0.26f, 0.24f, w), SdSeg(x, y, -0.12f, 0.10f, 0.54f, -0.54f, w),
                    SdSeg(x, y, 0.24f, -0.24f, 0.40f, -0.08f, w), SdSeg(x, y, 0.42f, -0.42f, 0.56f, -0.28f, w));
            case GlassIconId.BookScan:
                return U(SdRoundBoxOutline(x, y, 0f, 0f, 0.40f, 0.58f, 0.10f, w),
                    SdSeg(x, y, -0.16f, 0.34f, 0.16f, 0.34f, w * 0.85f), SdCircle(x, y, 0f, -0.36f, 0.06f));
            case GlassIconId.ImageBg:
                return U(SdRoundBoxOutline(x, y, 0f, 0f, 0.58f, 0.46f, 0.10f, w),
                    U(SdSeg(x, y, -0.44f, -0.32f, -0.10f, 0.08f, w * 0.9f),
                    SdSeg(x, y, -0.10f, 0.08f, 0.14f, -0.14f, w * 0.9f),
                    SdSeg(x, y, 0.14f, -0.14f, 0.44f, 0.14f, w * 0.9f),
                    SdCircle(x, y, 0.28f, 0.24f, 0.08f)));
            case GlassIconId.MenuCompact:
                return U(U(SdCircle(x, y, -0.46f, 0.34f, 0.075f), SdCircle(x, y, -0.46f, 0.00f, 0.075f), SdCircle(x, y, -0.46f, -0.34f, 0.075f)),
                    U(SdSeg(x, y, -0.20f, 0.34f, 0.54f, 0.34f, w), SdSeg(x, y, -0.20f, 0.00f, 0.54f, 0.00f, w), SdSeg(x, y, -0.20f, -0.34f, 0.54f, -0.34f, w)));
            case GlassIconId.BagGrid:
                return U(SdRoundBoxOutline(x, y, -0.28f, 0.28f, 0.22f, 0.22f, 0.07f, w * 0.92f),
                    SdRoundBoxOutline(x, y, 0.28f, 0.28f, 0.22f, 0.22f, 0.07f, w * 0.92f),
                    SdRoundBoxOutline(x, y, -0.28f, -0.28f, 0.22f, 0.22f, 0.07f, w * 0.92f),
                    SdRoundBoxOutline(x, y, 0.28f, -0.28f, 0.22f, 0.22f, 0.07f, w * 0.92f));
            case GlassIconId.PanelGlass:
                return U(SdRoundBoxOutline(x, y, 0f, 0f, 0.58f, 0.46f, 0.10f, w), SdSeg(x, y, -0.14f, -0.44f, -0.14f, 0.44f, w));
            case GlassIconId.LayersGlass:
                return U(U(SdSeg(x, y, 0f, 0.54f, 0.56f, 0.22f, w * 0.9f), SdSeg(x, y, 0.56f, 0.22f, 0f, -0.06f, w * 0.9f),
                    SdSeg(x, y, 0f, -0.06f, -0.56f, 0.22f, w * 0.9f), SdSeg(x, y, -0.56f, 0.22f, 0f, 0.54f, w * 0.9f)),
                    U(SdSeg(x, y, -0.54f, -0.04f, 0f, -0.32f, w * 0.9f), SdSeg(x, y, 0f, -0.32f, 0.54f, -0.04f, w * 0.9f),
                    SdSeg(x, y, -0.54f, -0.30f, 0f, -0.58f, w * 0.9f), SdSeg(x, y, 0f, -0.58f, 0.54f, -0.30f, w * 0.9f)));
            case GlassIconId.HeaderPin:
                return U(U(SdSeg(x, y, -0.28f, 0.54f, 0.28f, 0.54f, w * 1.05f),
                    SdSeg(x, y, -0.20f, 0.54f, -0.28f, 0.04f, w * 1.05f),
                    SdSeg(x, y, 0.20f, 0.54f, 0.28f, 0.04f, w * 1.05f)),
                    U(SdSeg(x, y, -0.40f, 0.04f, 0.40f, 0.04f, w * 1.05f), SdSeg(x, y, 0f, 0.04f, 0f, -0.60f, w * 1.05f)));
            case GlassIconId.HeaderClose:
                return U(SdSeg(x, y, -0.42f, -0.42f, 0.42f, 0.42f, w * 1.15f), SdSeg(x, y, -0.42f, 0.42f, 0.42f, -0.42f, w * 1.15f));
        }
        return 1f;
    }
}
