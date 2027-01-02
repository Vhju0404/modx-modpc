// MobileMenuButton — MOD X - H TEAM (ModX_Game).
// Nút nổi "MENU X" kéo di chuyển tự do trên màn hình Android/iOS để mở nhanh Menu Auto 4x8.
// Không chạy và không ảnh hưởng trên Windows PC (Main.isPC == true).
using System;
using UnityEngine;

public class MobileMenuButton
{
    public static readonly MobileMenuButton instance = new MobileMenuButton();

    private const string KeyPosX = "modx_menu_x_pct4";
    private const string KeyPosY = "modx_menu_y_pct4";

    private bool m_loadedPos;
    // Mặc định đặt gọn ở khoảng trời trống giữa thanh HP/KI và logo MOD X (không đè logo hay thông báo server góc phải)
    private float m_normX = 0.312f;
    private float m_normY = 0.014f;
    private Rect m_rect;
    private bool m_pressing;
    private bool m_dragging;
    private Vector2 m_pressStart;
    private Vector2 m_dragOffset;
    private GUIStyle m_labelStyle;

    public bool IsVisible()
    {
        if (Main.isPC) return false;
        if (GameCanvas.currentScreen == null) return false;
        if (GlassAutoMenu.instance != null && GlassAutoMenu.instance.IsShown) return false;
        if (DialogWindow.instance != null && DialogWindow.instance.isShown) return false;
        if (GameCanvas.currentScreen is GameScr) return true;
        if (GameCanvas.currentScreen is LoginScr) return true;
        if (GameCanvas.currentScreen is ServerListScreen && ServerListScreen.loadScreen) return true;
        return false;
    }

    private void EnsureLoaded()
    {
        if (m_loadedPos) return;
        m_loadedPos = true;
        int sx = StorageUtil.ReadInt(KeyPosX);
        int sy = StorageUtil.ReadInt(KeyPosY);
        if (sx >= 0 && sx <= 1000) m_normX = sx / 1000f;
        if (sy >= 0 && sy <= 1000) m_normY = sy / 1000f;
    }

    private void SavePos()
    {
        try
        {
            StorageUtil.SaveValue(KeyPosX, Mathf.RoundToInt(Mathf.Clamp01(m_normX) * 1000f));
            StorageUtil.SaveValue(KeyPosY, Mathf.RoundToInt(Mathf.Clamp01(m_normY) * 1000f));
        }
        catch { }
    }

    private void ComputeRect()
    {
        EnsureLoaded();
        float sw = Mathf.Max(320f, Screen.width);
        float sh = Mathf.Max(220f, Screen.height);
        float h = Mathf.Clamp(Mathf.Round(sh * 0.062f), 40f, 68f);
        float w = Mathf.Clamp(Mathf.Round(h * 2.15f), 96f, 156f);
        float padX = Mathf.Max(14f, sw * 0.018f);
        float padY = Mathf.Max(10f, sh * 0.016f);
        float maxX = Mathf.Max(padX, sw - w - padX);
        float maxY = Mathf.Max(padY, sh - h - padY);
        float x = Mathf.Clamp(m_normX * (sw - w), padX, maxX);
        float y = Mathf.Clamp(m_normY * (sh - h), padY, maxY);
        m_rect = new Rect(x, y, w, h);
    }

    private static Vector2 CanvasToScreen(int cx, int cy)
    {
        int z = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
        return new Vector2(cx * z, cy * z);
    }

    private static float GetDragThresholdPx()
    {
        // Ngưỡng kéo an toàn cho màn 395-450 DPI (~2.4mm), tránh chạm ngón cái bị tính nhầm là kéo
        return Mathf.Max(36f, Screen.height * 0.035f);
    }

    private Rect GetHitRect()
    {
        // Mở rộng nhẹ vùng bấm +8px quanh nút cho dễ chạm bằng ngón cái
        return new Rect(m_rect.x - 8f, m_rect.y - 8f, m_rect.width + 16f, m_rect.height + 16f);
    }

    public bool BlocksGameInput()
    {
        if (!IsVisible()) return false;
        ComputeRect();
        if (m_pressing || m_dragging) return true;
        if (GameCanvas.bRun || GameCanvas.isPointerClick || GameCanvas.isPointerJustDown)
        {
            Vector2 startPt = CanvasToScreen(GameCanvas.pxFirst, GameCanvas.pyFirst);
            if (GetHitRect().Contains(startPt)) return true;
        }
        return false;
    }

    private void TriggerOpenMenu()
    {
        GameCanvas.resetBg();
        if (AutoController.instance != null)
        {
            AutoController.instance.OpenMenu();
        }
        else if (GlassAutoMenu.instance != null)
        {
            GlassAutoMenu.instance.Toggle();
        }
    }

    public bool Update()
    {
        if (!IsVisible())
        {
            m_pressing = false;
            m_dragging = false;
            return false;
        }
        ComputeRect();

        Rect hit = GetHitRect();
        Vector2 startPt = CanvasToScreen(GameCanvas.pxFirst, GameCanvas.pyFirst);
        Vector2 curPt = CanvasToScreen(GameCanvas.px, GameCanvas.py);

        if (GameCanvas.isPointerClick)
        {
            bool wasPressing = m_pressing;
            bool wasDragging = m_dragging;
            m_pressing = false;
            m_dragging = false;

            if (wasDragging)
            {
                SavePos();
                GameCanvas.resetBg();
                return true;
            }
            if (wasPressing || (hit.Contains(startPt) && hit.Contains(curPt)))
            {
                TriggerOpenMenu();
                return true;
            }
            return false;
        }

        if (GameCanvas.bRun)
        {
            if (!m_pressing && hit.Contains(startPt))
            {
                m_pressing = true;
                m_dragging = false;
                m_pressStart = startPt;
                m_dragOffset = new Vector2(startPt.x - m_rect.x, startPt.y - m_rect.y);
            }
            if (m_pressing)
            {
                if (!m_dragging && Vector2.Distance(curPt, m_pressStart) >= GetDragThresholdPx())
                {
                    m_dragging = true;
                }
                if (m_dragging)
                {
                    float sw = Mathf.Max(320f, Screen.width);
                    float sh = Mathf.Max(220f, Screen.height);
                    float denomX = Mathf.Max(1f, sw - m_rect.width);
                    float denomY = Mathf.Max(1f, sh - m_rect.height);
                    m_normX = Mathf.Clamp01((curPt.x - m_dragOffset.x) / denomX);
                    m_normY = Mathf.Clamp01((curPt.y - m_dragOffset.y) / denomY);
                    ComputeRect();
                }
                return true;
            }
        }
        else if (m_pressing)
        {
            bool wasDragging = m_dragging;
            m_pressing = false;
            m_dragging = false;
            if (wasDragging)
            {
                SavePos();
            }
            else
            {
                TriggerOpenMenu();
            }
            return true;
        }

        return false;
    }

    public void Draw(mGraphics g)
    {
        if (!IsVisible()) return;
        ComputeRect();
        if (g != null) g.CreateLineMaterial();

        Color prevColor = GUI.color;
        Matrix4x4 prevMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.identity;
        GUI.color = Color.white;

        try
        {
            bool menuOpen = GlassAutoMenu.instance != null && GlassAutoMenu.instance.IsShown;
            float r = m_rect.height * 0.45f;
            UiPalette pal = GlassUiTheme.Current;
            Color fill = menuOpen
                ? new Color(pal.Accent.r, pal.Accent.g, pal.Accent.b, 0.94f)
                : (m_pressing ? new Color(0.14f, 0.42f, 0.46f, 0.95f) : new Color(0.06f, 0.13f, 0.19f, 0.90f));
            Color border = menuOpen
                ? new Color(0.84f, 1f, 0.97f, 0.98f)
                : new Color(pal.Accent.r, pal.Accent.g, pal.Accent.b, 0.96f);

            GlassUiTheme.DrawRoundedFill(m_rect, fill, r);
            GlassUiTheme.DrawRoundedBorder(m_rect, border, 2.4f, r);

            if (m_labelStyle == null)
            {
                m_labelStyle = new GUIStyle
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    wordWrap = false,
                    clipping = TextClipping.Overflow
                };
            }
            Font f = GlassUiTheme.GetUiFont();
            m_labelStyle.font = f;
            bool isDyn = f != null && f.dynamic;
            m_labelStyle.fontStyle = isDyn ? FontStyle.Bold : FontStyle.Normal;
            m_labelStyle.fontSize = isDyn ? Mathf.Clamp(Mathf.RoundToInt(m_rect.height * 0.42f), 16, 38) : 0;
            m_labelStyle.normal.textColor = Color.white;
            GlassUiTheme.DrawShadowedLabel(m_rect, menuOpen ? "ĐÓNG X" : "MENU X", m_labelStyle, true);
        }
        finally
        {
            GUI.color = prevColor;
            GUI.matrix = prevMatrix;
        }
    }
}
