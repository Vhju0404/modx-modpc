// GlassUiTheme — MOD X - H TEAM (ModX_Game).
// 4 bảng màu dịu mắt: Dark Slate (0), Màu Game Gốc (1), Đêm Ấm (2), Xanh Ngọc (3).
using System;
using UnityEngine;

public struct UiPalette
{
    public string Name;
    public bool IsLight;
    public Color Swatch;
    public Color OuterFill;
    public Color OuterBorder;
    public Color HeaderFill;
    public Color Divider;
    public Color CardFill;
    public Color CardHover;
    public Color CardBorder;
    public Color BodyFill;
    public Color BodyBorder;
    public Color ActiveFill;
    public Color ActiveBorder;
    public Color Accent;
    public Color TextPrimary;
    public Color IconTint;
    public Color SwitchOff;
}

public static class GlassUiTheme
{
    private const string KeyCompactMenu = "modx_ui_compact_menu";
    private const string KeyGlassPanel = "modx_ui_glass_panel";
    private const string KeyGlassUi = "modx_ui_glass_ui";
    private const string KeyBagHorizontal = "modx_ui_bag_horizontal";
    private const string KeyThemeId = "modx_ui_theme_id";
    private const string KeyMobileHotkeys = "modx_ui_mobile_hotkeys_v2";

    public const int ThemeCount = 4;

    private static readonly UiPalette[] s_palettes = new UiPalette[]
    {
        // 0: Dark Slate (màu tối xanh-xám dịu mắt)
        new UiPalette
        {
            Name = "Dark Slate", IsLight = false,
            Swatch = new Color(0.18f, 0.27f, 0.35f, 1f),
            OuterFill = new Color(0.08f, 0.12f, 0.16f, 0.90f),
            OuterBorder = new Color(0.75f, 0.88f, 0.95f, 0.30f),
            HeaderFill = new Color(0.055f, 0.09f, 0.125f, 0.95f),
            Divider = new Color(0.42f, 0.58f, 0.68f, 0.36f),
            CardFill = new Color(0.14f, 0.20f, 0.26f, 0.85f),
            CardHover = new Color(0.22f, 0.31f, 0.38f, 0.92f),
            CardBorder = new Color(0.72f, 0.84f, 0.92f, 0.28f),
            BodyFill = new Color(0.10f, 0.18f, 0.24f, 0.88f),
            BodyBorder = new Color(0.36f, 0.78f, 0.76f, 0.40f),
            ActiveFill = new Color(0.11f, 0.35f, 0.33f, 0.90f),
            ActiveBorder = new Color(0.30f, 0.88f, 0.78f, 0.72f),
            Accent = new Color(0.22f, 0.82f, 0.72f, 0.96f),
            TextPrimary = new Color(0.97f, 0.99f, 1f, 0.98f),
            IconTint = Color.white,
            SwitchOff = new Color(0.36f, 0.44f, 0.50f, 0.88f),
        },
        // 1: Màu Game Gốc (kem cát ấm NRO + xanh ngọc dịu, đỡ đau mắt)
        new UiPalette
        {
            Name = "Màu Game Gốc", IsLight = true,
            Swatch = new Color(0.84f, 0.75f, 0.64f, 1f),
            OuterFill = new Color(0.855f, 0.788f, 0.706f, 0.97f),
            OuterBorder = new Color(0.086f, 0.357f, 0.337f, 0.92f),
            HeaderFill = new Color(0.322f, 0.667f, 0.616f, 0.98f),
            Divider = new Color(0.086f, 0.357f, 0.337f, 0.65f),
            CardFill = new Color(0.937f, 0.925f, 0.906f, 0.96f),
            CardHover = new Color(0.98f, 0.97f, 0.94f, 1f),
            CardBorder = new Color(0.55f, 0.46f, 0.37f, 0.42f),
            BodyFill = new Color(0.890f, 0.845f, 0.780f, 0.96f),
            BodyBorder = new Color(0.24f, 0.56f, 0.51f, 0.58f),
            ActiveFill = new Color(0.76f, 0.91f, 0.83f, 0.97f),
            ActiveBorder = new Color(0.14f, 0.54f, 0.44f, 0.88f),
            Accent = new Color(0.18f, 0.64f, 0.56f, 0.98f),
            TextPrimary = new Color(0.25f, 0.14f, 0.05f, 1f),
            IconTint = new Color(0.27f, 0.16f, 0.06f, 0.96f),
            SwitchOff = new Color(0.71f, 0.64f, 0.56f, 0.95f),
        },
        // 2: Đêm Ấm (nâu than ấm giảm ánh sáng xanh ban đêm)
        new UiPalette
        {
            Name = "Đêm Ấm", IsLight = false,
            Swatch = new Color(0.68f, 0.50f, 0.24f, 1f),
            OuterFill = new Color(0.11f, 0.098f, 0.086f, 0.92f),
            OuterBorder = new Color(0.86f, 0.74f, 0.56f, 0.30f),
            HeaderFill = new Color(0.082f, 0.070f, 0.060f, 0.96f),
            Divider = new Color(0.62f, 0.50f, 0.36f, 0.36f),
            CardFill = new Color(0.175f, 0.150f, 0.128f, 0.88f),
            CardHover = new Color(0.25f, 0.21f, 0.175f, 0.94f),
            CardBorder = new Color(0.84f, 0.72f, 0.56f, 0.26f),
            BodyFill = new Color(0.21f, 0.17f, 0.13f, 0.90f),
            BodyBorder = new Color(0.86f, 0.66f, 0.32f, 0.42f),
            ActiveFill = new Color(0.30f, 0.23f, 0.12f, 0.92f),
            ActiveBorder = new Color(0.92f, 0.72f, 0.30f, 0.78f),
            Accent = new Color(0.88f, 0.67f, 0.26f, 0.96f),
            TextPrimary = new Color(0.98f, 0.95f, 0.90f, 0.98f),
            IconTint = new Color(0.98f, 0.94f, 0.87f, 0.98f),
            SwitchOff = new Color(0.42f, 0.37f, 0.32f, 0.88f),
        },
        // 3: Xanh Ngọc (rừng đêm dịu mắt)
        new UiPalette
        {
            Name = "Xanh Ngọc", IsLight = false,
            Swatch = new Color(0.13f, 0.48f, 0.44f, 1f),
            OuterFill = new Color(0.055f, 0.135f, 0.130f, 0.91f),
            OuterBorder = new Color(0.54f, 0.90f, 0.84f, 0.30f),
            HeaderFill = new Color(0.040f, 0.098f, 0.095f, 0.95f),
            Divider = new Color(0.32f, 0.64f, 0.60f, 0.38f),
            CardFill = new Color(0.095f, 0.21f, 0.20f, 0.86f),
            CardHover = new Color(0.14f, 0.30f, 0.28f, 0.92f),
            CardBorder = new Color(0.56f, 0.88f, 0.82f, 0.28f),
            BodyFill = new Color(0.08f, 0.24f, 0.22f, 0.90f),
            BodyBorder = new Color(0.32f, 0.86f, 0.74f, 0.44f),
            ActiveFill = new Color(0.11f, 0.37f, 0.33f, 0.92f),
            ActiveBorder = new Color(0.32f, 0.92f, 0.78f, 0.78f),
            Accent = new Color(0.20f, 0.84f, 0.68f, 0.96f),
            TextPrimary = new Color(0.94f, 0.99f, 0.98f, 0.98f),
            IconTint = new Color(0.93f, 0.99f, 0.97f, 0.98f),
            SwitchOff = new Color(0.28f, 0.42f, 0.40f, 0.88f),
        }
    };

    private static bool s_initialized;
    private static bool s_compactMenu = true;
    private static bool s_glassPanel = true;
    private static bool s_glassUi = false;
    private static bool s_bagHorizontal = true;
    private static bool s_showMobileHotkeys = false;
    private static int s_themeId = 0;

    public static bool IsDrawingGlassPanel;

    private static Material s_blurMaterial;
    private static bool s_blurChecked;
    private static Font s_uiFont;
    private static bool s_fontChecked;

    private static GUIStyle s_titleStyle;
    private static GUIStyle s_labelStyle;
    private static readonly GUIContent s_labelContent = new GUIContent();
    private static Texture2D s_mobileRoundFillTex;
    private static GUIStyle s_mobileRoundFillStyle;

    public static UiPalette Current { get { EnsureLoaded(); return s_palettes[s_themeId]; } }
    public static bool IsLightTheme { get { return Current.IsLight; } }
    public static UiPalette GetPalette(int id) { return s_palettes[Mathf.Clamp(id, 0, s_palettes.Length - 1)]; }

    public static int ThemeId
    {
        get { EnsureLoaded(); return s_themeId; }
        set
        {
            EnsureLoaded();
            int clamped = ((value % s_palettes.Length) + s_palettes.Length) % s_palettes.Length;
            if (s_themeId != clamped)
            {
                s_themeId = clamped;
                StorageUtil.SaveValue(KeyThemeId, clamped);
            }
        }
    }

    public static void CycleTheme() { ThemeId = (ThemeId + 1) % s_palettes.Length; }

    public static bool CompactMenu
    {
        get { EnsureLoaded(); return s_compactMenu; }
        set { EnsureLoaded(); if (s_compactMenu != value) { s_compactMenu = value; StorageUtil.SaveValue(KeyCompactMenu, value ? 1 : 0); } }
    }

    public static bool GlassPanel
    {
        get { EnsureLoaded(); return s_glassPanel; }
        set { EnsureLoaded(); if (s_glassPanel != value) { s_glassPanel = value; StorageUtil.SaveValue(KeyGlassPanel, value ? 1 : 0); } }
    }

    public static bool GlassUi
    {
        get { EnsureLoaded(); return s_glassUi; }
        set { EnsureLoaded(); if (s_glassUi != value) { s_glassUi = value; StorageUtil.SaveValue(KeyGlassUi, value ? 1 : 0); } }
    }

    public static bool BagHorizontal
    {
        get { EnsureLoaded(); return s_bagHorizontal; }
        set { EnsureLoaded(); if (s_bagHorizontal != value) { s_bagHorizontal = value; StorageUtil.SaveValue(KeyBagHorizontal, value ? 1 : 0); } }
    }

    public static bool ShowMobileHotkeys
    {
        get { EnsureLoaded(); return s_showMobileHotkeys; }
        set { EnsureLoaded(); if (s_showMobileHotkeys != value) { s_showMobileHotkeys = value; StorageUtil.SaveValue(KeyMobileHotkeys, value ? 1 : 0); } }
    }

    public static void WarmUpResources()
    {
        EnsureLoaded();
        GetBlurMaterial();
        Font f = GetUiFont();
        if (f != null && f.dynamic)
        {
            const string glyphs = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789·-:/()[]%ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúýĂăĐđĨĩŨũƠơƯưẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊịỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ";
            try { f.RequestCharactersInTexture(glyphs, 14, FontStyle.Bold); } catch { }
            try { f.RequestCharactersInTexture(glyphs, 18, FontStyle.Bold); } catch { }
        }
        GlassIconAtlas.StartBackgroundPrewarm();
    }

    public static void EnsureLoaded()
    {
        if (s_initialized) return;
        s_initialized = true;
        int vCompact = StorageUtil.ReadInt(KeyCompactMenu);
        int vPanel = StorageUtil.ReadInt(KeyGlassPanel);
        int vGlass = StorageUtil.ReadInt(KeyGlassUi);
        int vBag = StorageUtil.ReadInt(KeyBagHorizontal);
        int vHotkeys = StorageUtil.ReadInt(KeyMobileHotkeys);
        int vTheme = StorageUtil.ReadInt(KeyThemeId);
        s_compactMenu = vCompact < 0 ? true : (vCompact != 0);
        s_glassPanel = vPanel < 0 ? true : (vPanel != 0);
        s_glassUi = vGlass < 0 ? false : (vGlass != 0);
        s_bagHorizontal = vBag < 0 ? true : (vBag != 0);
        s_showMobileHotkeys = vHotkeys > 0;
        s_themeId = (vTheme >= 0 && vTheme < s_palettes.Length) ? vTheme : 0;
    }

    private static Material GetBlurMaterial()
    {
        if (!s_blurChecked)
        {
            s_blurChecked = true;
            try
            {
                Shader sh = Resources.Load<Shader>("Shaders/ModX_GlassBlur") ?? Shader.Find("Custom/ModX_GlassBlur");
                if (sh != null && sh.isSupported)
                {
                    s_blurMaterial = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                }
            }
            catch { s_blurMaterial = null; }
        }
        return s_blurMaterial;
    }

    public static Font GetUiFont()
    {
        if (!s_fontChecked)
        {
            s_fontChecked = true;
            try
            {
                string[] fontNames = Main.isPC
                    ? new string[] { "Segoe UI Semibold", "Segoe UI", "Arial", "Tahoma" }
                    : new string[] { "Roboto-Medium", "Roboto", "Noto Sans", "Droid Sans", "sans-serif", "Helvetica Neue", "Arial" };
                s_uiFont = Font.CreateDynamicFontFromOSFont(fontNames, 16);
                if (s_uiFont == null || !s_uiFont.dynamic)
                {
                    string[] osFonts = Font.GetOSInstalledFontNames();
                    if (osFonts != null && osFonts.Length > 0)
                    {
                        s_uiFont = Font.CreateDynamicFontFromOSFont(osFonts, 16);
                    }
                }
            }
            catch { s_uiFont = null; }
            if (s_uiFont == null)
            {
                try { s_uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
                catch { s_uiFont = null; }
            }
            if (s_uiFont == null && mFont.tahoma_7b_white != null) s_uiFont = mFont.tahoma_7b_white.myFont;
        }
        return s_uiFont;
    }

    public static GUIStyle GetTitleStyle(int fontSize)
    {
        if (s_titleStyle == null)
        {
            s_titleStyle = new GUIStyle { alignment = TextAnchor.MiddleLeft, wordWrap = false, clipping = TextClipping.Clip };
        }
        Font f = GetUiFont();
        s_titleStyle.font = f;
        bool isDyn = f != null && f.dynamic;
        s_titleStyle.fontStyle = isDyn ? FontStyle.Bold : FontStyle.Normal;
        s_titleStyle.fontSize = isDyn ? Mathf.Clamp(fontSize, 10, Main.isPC ? 26 : 48) : 0;
        s_titleStyle.normal.textColor = Color.white;
        return s_titleStyle;
    }

    public static GUIStyle GetCardLabelStyle(int fontSize)
    {
        if (s_labelStyle == null)
        {
            s_labelStyle = new GUIStyle { alignment = TextAnchor.MiddleCenter, wordWrap = true, clipping = TextClipping.Clip };
        }
        Font f = GetUiFont();
        s_labelStyle.font = f;
        bool isDyn = f != null && f.dynamic;
        s_labelStyle.fontStyle = isDyn ? FontStyle.Bold : FontStyle.Normal;
        s_labelStyle.fontSize = isDyn ? Mathf.Clamp(fontSize, 8, Main.isPC ? 20 : 34) : 0;
        s_labelStyle.normal.textColor = Current.TextPrimary;
        return s_labelStyle;
    }

    private static GUIStyle GetMobileRoundFillStyle()
    {
        if (s_mobileRoundFillStyle != null) return s_mobileRoundFillStyle;
        const int sz = 32;
        const float r = 8f;
        Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] px = new Color32[sz * sz];
        float half = sz * 0.5f;
        float bx = half - r;
        float by = half - r;
        for (int y = 0; y < sz; y++)
        {
            float dy = Mathf.Abs((y + 0.5f) - half) - by;
            int row = y * sz;
            for (int x = 0; x < sz; x++)
            {
                float dx = Mathf.Abs((x + 0.5f) - half) - bx;
                float ox = dx > 0f ? dx : 0f;
                float oy = dy > 0f ? dy : 0f;
                float dist = Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
                float a = Mathf.Clamp01(0.5f - dist);
                px[row + x] = new Color32(255, 255, 255, (byte)(a * 255f + 0.5f));
            }
        }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        s_mobileRoundFillTex = tex;
        s_mobileRoundFillStyle = new GUIStyle
        {
            border = new RectOffset(10, 10, 10, 10),
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0)
        };
        s_mobileRoundFillStyle.normal.background = s_mobileRoundFillTex;
        return s_mobileRoundFillStyle;
    }

    public static void DrawRoundedFill(Rect rect, Color color, float radius)
    {
        if (rect.width <= 0.5f || rect.height <= 0.5f) return;
        if (!Main.isPC)
        {
            Color prev = GUI.color;
            GUI.color = color;
            if (radius <= 0.5f || rect.width < 12f || rect.height < 12f)
            {
                GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill);
            }
            else if (Event.current != null && Event.current.type == EventType.Repaint)
            {
                GetMobileRoundFillStyle().Draw(rect, GUIContent.none, false, false, false, false);
            }
            GUI.color = prev;
            return;
        }
        float r = Mathf.Clamp(radius, 0f, Mathf.Min(rect.width, rect.height) * 0.5f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, Vector4.zero, new Vector4(r, r, r, r));
    }

    public static void DrawRoundedBorder(Rect rect, Color color, float borderWidth, float radius)
    {
        if (rect.width <= 1f || rect.height <= 1f || borderWidth <= 0f) return;
        float r = Mathf.Clamp(radius, 0f, Mathf.Min(rect.width, rect.height) * 0.5f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color,
            new Vector4(borderWidth, borderWidth, borderWidth, borderWidth), new Vector4(r, r, r, r));
    }

    public static void DrawGlassBackdrop(Rect rect, float radius, float blurRadius)
    {
        if (rect.width <= 1f || rect.height <= 1f) return;
        UiPalette p = Current;
        if (GlassUi)
        {
            // GrabPass 17-tap blur cực nặng trên GPU Mali/Adreno điện thoại -> chỉ dùng trên PC
            Material mat = Main.isPC ? GetBlurMaterial() : null;
            if (mat != null && Event.current != null && Event.current.type == EventType.Repaint)
            {
                Color tint = new Color(p.OuterFill.r, p.OuterFill.g, p.OuterFill.b, p.IsLight ? 0.72f : 0.60f);
                mat.SetColor("_TintColor", tint);
                mat.SetColor("_BorderColor", p.OuterBorder);
                mat.SetColor("_HighlightColor", new Color(1f, 1f, 1f, p.IsLight ? 0.14f : 0.08f));
                mat.SetVector("_RectSize", new Vector4(rect.width, rect.height, radius, 1.25f));
                mat.SetFloat("_BlurRadius", blurRadius);
                Graphics.DrawTexture(rect, Texture2D.whiteTexture, mat);
                return;
            }
            DrawRoundedFill(rect, new Color(p.OuterFill.r, p.OuterFill.g, p.OuterFill.b, 0.80f), radius);
            DrawRoundedBorder(rect, p.OuterBorder, 1.25f, radius);
            return;
        }
        DrawRoundedFill(rect, p.OuterFill, radius);
        DrawRoundedBorder(rect, p.OuterBorder, 1.25f, radius);
    }

    public static void DrawGlassCard(Rect rect, float radius, bool hovered, bool activeTint)
    {
        UiPalette p = Current;
        Color fill;
        Color border;
        if (GlassUi && !p.IsLight)
        {
            fill = hovered
                ? new Color(1f, 1f, 1f, 0.19f)
                : (activeTint ? new Color(p.Accent.r, p.Accent.g, p.Accent.b, 0.18f) : new Color(0.95f, 0.98f, 1f, 0.08f));
            border = hovered ? new Color(1f, 1f, 1f, 0.62f) : (activeTint ? p.ActiveBorder : p.CardBorder);
        }
        else
        {
            fill = hovered ? p.CardHover : (activeTint ? p.ActiveFill : p.CardFill);
            border = hovered ? (p.IsLight ? p.ActiveBorder : new Color(0.88f, 0.96f, 1f, 0.65f)) : (activeTint ? p.ActiveBorder : p.CardBorder);
        }
        DrawRoundedFill(rect, fill, radius);
        if (Main.isPC || activeTint)
        {
            DrawRoundedBorder(rect, border, 1f, radius);
        }
    }

    public static void DrawToggleSwitch(Rect rect, float anim01)
    {
        UiPalette p = Current;
        float t = Mathf.Clamp01(anim01);
        float radius = rect.height * 0.5f;
        Color trackOff = (GlassUi && !p.IsLight) ? new Color(1f, 1f, 1f, 0.28f) : p.SwitchOff;
        Color track = Color.Lerp(trackOff, p.Accent, t);

        DrawRoundedFill(rect, track, radius);
        if (Main.isPC)
        {
            DrawRoundedBorder(rect, new Color(1f, 1f, 1f, p.IsLight ? 0.45f : Mathf.Lerp(0.32f, 0.52f, t)), 0.9f, radius);
        }

        float pad = Mathf.Max(1.8f, rect.height * 0.13f);
        float knobSize = Mathf.Max(4f, rect.height - pad * 2f);
        float knobX = Mathf.Lerp(rect.x + pad, rect.xMax - pad - knobSize, t);
        DrawRoundedFill(new Rect(knobX, rect.y + pad, knobSize, knobSize), new Color(1f, 1f, 1f, 0.98f), knobSize * 0.5f);
    }

    public static void DrawShadowedLabel(Rect rect, string text, GUIStyle style, bool forceShadow)
    {
        if (string.IsNullOrEmpty(text)) return;
        s_labelContent.text = text;
        if (forceShadow || (Main.isPC && !Current.IsLight))
        {
            Color prev = style.normal.textColor;
            style.normal.textColor = new Color(0f, 0f, 0f, 0.42f);
            GUI.Label(new Rect(rect.x, rect.y + 1f, rect.width, rect.height), s_labelContent, style);
            style.normal.textColor = prev;
        }
        GUI.Label(rect, s_labelContent, style);
    }

    public static Color RemapGlassFontColor(sbyte fontId, Color fallback)
    {
        switch (fontId)
        {
            case 0: case 5: case 10: return Current.TextPrimary;
            case 14: return new Color(0.76f, 0.84f, 0.90f, 1f);
            case 6: case 7: case 12: case 17: return Current.Accent;
            case 1: case 15: return new Color(1f, 0.62f, 0.62f, 1f);
            case 2: case 11: case 16: return new Color(0.55f, 0.86f, 1f, 1f);
            case 4: case 13: return new Color(1f, 0.90f, 0.42f, 1f);
            default: return fallback;
        }
    }

    public static bool BeginClippedOverlay(mGraphics g, int gx, int gy, int gw, int gh, out Rect localRect, out bool usedClip)
    {
        int z = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
        float sx = gx * z + (g != null && g.isTranslate ? g.translateX : 0);
        float sy = gy * z + (g != null && g.isTranslate ? g.translateY : 0);
        float sw = gw * z;
        float sh = gh * z;
        usedClip = g != null && g.isClip;
        if (usedClip)
        {
            float cx = g.clipX + (g.isTranslate ? g.clipTX : 0);
            float cy = g.clipY + (g.isTranslate ? g.clipTY : 0);
            if (g.clipW <= 0 || g.clipH <= 0) { localRect = Rect.zero; usedClip = false; return false; }
            GUI.BeginGroup(new Rect(cx, cy, g.clipW, g.clipH));
            localRect = new Rect(sx - cx, sy - cy, sw, sh);
            return true;
        }
        localRect = new Rect(sx, sy, sw, sh);
        return true;
    }

    public static void DrawClippedRect(mGraphics g, int gx, int gy, int gw, int gh, Color fill, Color border, float borderW, float radius)
    {
        Rect rect;
        bool clipped;
        if (!BeginClippedOverlay(g, gx, gy, gw, gh, out rect, out clipped)) return;
        Color prev = GUI.color;
        GUI.color = Color.white;
        try
        {
            if (fill.a > 0.001f) DrawRoundedFill(rect, fill, radius);
            if (border.a > 0.001f && borderW > 0f) DrawRoundedBorder(rect, border, borderW, radius);
        }
        finally { GUI.color = prev; if (clipped) GUI.EndGroup(); }
    }

    public static void DrawClippedPanelBackdrop(mGraphics g, int gx, int gy, int gw, int gh, float radius)
    {
        int z = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
        float sx = gx * z + (g != null && g.isTranslate ? g.translateX : 0);
        float sy = gy * z + (g != null && g.isTranslate ? g.translateY : 0);
        Rect rect = new Rect(sx, sy, gw * z, gh * z);
        Color prev = GUI.color;
        Matrix4x4 prevMat = GUI.matrix;
        GUI.matrix = Matrix4x4.identity;
        GUI.color = Color.white;
        try { DrawGlassBackdrop(rect, radius * z, 6.5f); }
        finally { GUI.color = prev; GUI.matrix = prevMat; }
    }

    public static void DrawClippedToggle(mGraphics g, int gx, int gy, int gw, int gh, bool on)
    {
        Rect rect;
        bool clipped;
        if (!BeginClippedOverlay(g, gx, gy, gw, gh, out rect, out clipped)) return;
        Color prev = GUI.color;
        GUI.color = Color.white;
        try { DrawToggleSwitch(rect, on ? 1f : 0f); }
        finally { GUI.color = prev; if (clipped) GUI.EndGroup(); }
    }

    public static void DrawClippedGlassButton(mGraphics g, int gx, int gy, int gw, int gh, bool pressed)
    {
        UiPalette p = Current;
        DrawClippedRect(g, gx, gy, gw, gh, pressed ? p.ActiveFill : p.CardFill, pressed ? p.ActiveBorder : p.CardBorder, 1f, 6f);
    }

    public static void DrawDialogGlassFrame(int gx, int gy, int gw, int gh, int headerH, bool closeHovered)
    {
        int z = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
        Rect panelRect = new Rect(gx * z, gy * z, gw * z, gh * z);
        float radius = Mathf.Clamp(10f * z, 8f, 18f);
        UiPalette p = Current;
        Color prev = GUI.color;
        Matrix4x4 prevMat = GUI.matrix;
        GUI.matrix = Matrix4x4.identity;
        GUI.color = Color.white;
        try
        {
            DrawGlassBackdrop(panelRect, radius, 6.5f);
            float hdrPx = headerH * z;
            if (p.IsLight)
            {
                DrawRoundedFill(new Rect(panelRect.x + 1f, panelRect.y + 1f, panelRect.width - 2f, hdrPx - 1f), p.HeaderFill, Mathf.Max(0f, radius - 1f));
                DrawRoundedFill(new Rect(panelRect.x + 1f, panelRect.y + hdrPx * 0.55f, panelRect.width - 2f, hdrPx * 0.45f), p.HeaderFill, 0f);
            }
            DrawRoundedFill(new Rect(panelRect.x + 1f, panelRect.y + hdrPx, panelRect.width - 2f, 1f), p.Divider, 0f);

            float btnSize = Mathf.Clamp(hdrPx * 0.68f, 14f, 26f);
            float btnPad = Mathf.Max(5f, (hdrPx - btnSize) * 0.5f);
            Rect closeRect = new Rect(panelRect.xMax - btnPad - btnSize, panelRect.y + (hdrPx - btnSize) * 0.5f, btnSize, btnSize);
            DrawRoundedFill(closeRect, new Color(1f, 1f, 1f, closeHovered ? 0.28f : 0.14f), btnSize * 0.5f);
            DrawRoundedBorder(closeRect, new Color(1f, 1f, 1f, closeHovered ? 0.80f : 0.46f), 1f, btnSize * 0.5f);
            Texture2D xIcon = GlassIconAtlas.Get(GlassIconId.HeaderClose);
            if (xIcon != null)
            {
                float ic = btnSize * 0.54f;
                GUI.DrawTexture(new Rect(closeRect.x + (btnSize - ic) * 0.5f, closeRect.y + (btnSize - ic) * 0.5f, ic, ic), xIcon, ScaleMode.ScaleToFit, true);
            }
        }
        finally { GUI.color = prev; GUI.matrix = prevMat; }
    }
}
