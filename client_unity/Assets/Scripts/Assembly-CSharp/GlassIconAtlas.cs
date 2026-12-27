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
    private const int TexSize = 48;
    private static readonly Dictionary<GlassIconId, Texture2D> s_cache = new Dictionary<GlassIconId, Texture2D>();

    public static Texture2D Get(GlassIconId id)
    {
        Texture2D tex;
        if (s_cache.TryGetValue(id, out tex) && tex != null) return tex;
        tex = BakeIcon(id);
        s_cache[id] = tex;
        return tex;
    }

    private static Texture2D BakeIcon(GlassIconId id)
    {
        Texture2D tex = new Texture2D(TexSize, TexSize, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave
        };

        Color[] pixels = new Color[TexSize * TexSize];
        float halfStroke = 0.056f;
        float aa = 2.0f / TexSize;

        for (int py = 0; py < TexSize; py++)
        {
            float ny = ((py + 0.5f) / TexSize) * 2f - 1f;
            for (int px = 0; px < TexSize; px++)
            {
                float nx = ((px + 0.5f) / TexSize) * 2f - 1f;
                float d = EvalIcon(id, nx, ny, halfStroke);
                pixels[py * TexSize + px] = new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - d / aa));
            }
        }
        tex.SetPixels(pixels);
        tex.Apply(false, true);
        return tex;
    }

    private static float SdCircle(float x, float y, float cx, float cy, float r)
    {
        float dx = x - cx, dy = y - cy;
        return Mathf.Sqrt(dx * dx + dy * dy) - r;
    }

    private static float SdRing(float x, float y, float cx, float cy, float r, float w)
    {
        return Mathf.Abs(SdCircle(x, y, cx, cy, r)) - w;
    }

    private static float SdSeg(float px, float py, float ax, float ay, float bx, float by, float w)
    {
        float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
        float denom = bax * bax + bay * bay;
        float h = denom > 1e-6f ? Mathf.Clamp01((pax * bax + pay * bay) / denom) : 0f;
        float dx = pax - bax * h, dy = pay - bay * h;
        return Mathf.Sqrt(dx * dx + dy * dy) - w;
    }

    private static float SdRoundBox(float px, float py, float cx, float cy, float hx, float hy, float r)
    {
        float qx = Mathf.Abs(px - cx) - hx + r, qy = Mathf.Abs(py - cy) - hy + r;
        float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
        return Mathf.Min(Mathf.Max(qx, qy), 0f) + Mathf.Sqrt(ox * ox + oy * oy) - r;
    }

    private static float SdRoundBoxOutline(float px, float py, float cx, float cy, float hx, float hy, float r, float w)
    {
        return Mathf.Abs(SdRoundBox(px, py, cx, cy, hx, hy, r)) - w;
    }

    private static float SdArc(float x, float y, float cx, float cy, float r, float aMin, float aMax, float w)
    {
        float dx = x - cx, dy = y - cy;
        float ang = Mathf.Atan2(dy, dx);
        if (ang >= aMin && ang <= aMax) return Mathf.Abs(Mathf.Sqrt(dx * dx + dy * dy) - r) - w;
        float ax = cx + Mathf.Cos(aMin) * r, ay = cy + Mathf.Sin(aMin) * r;
        float bx = cx + Mathf.Cos(aMax) * r, by = cy + Mathf.Sin(aMax) * r;
        float da = Mathf.Sqrt((x - ax) * (x - ax) + (y - ay) * (y - ay)) - w;
        float db = Mathf.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by)) - w;
        return Mathf.Min(da, db);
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
                    float a0 = Mathf.PI * 0.5f + i * (Mathf.PI / 5f);
                    float a1 = Mathf.PI * 0.5f + (i + 1) * (Mathf.PI / 5f);
                    float rad0 = (i % 2 == 0) ? 0.64f : 0.26f;
                    float rad1 = ((i + 1) % 2 == 0) ? 0.64f : 0.26f;
                    d = U(d, SdSeg(x, y, Mathf.Cos(a0) * rad0, Mathf.Sin(a0) * rad0, Mathf.Cos(a1) * rad1, Mathf.Sin(a1) * rad1, w * 0.9f));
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
