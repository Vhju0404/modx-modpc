// GlassAutoMenu — MOD X - H TEAM (ModX_Game).
using System;
using System.Collections.Generic;
using UnityEngine;

public class GlassAutoMenu
{
    public static readonly GlassAutoMenu instance = new GlassAutoMenu();

    private sealed class TileEntry
    {
        public string label;
        public GlassIconId icon;
        public bool isToggle;
        public Func<bool> getToggle;
        public Action onClick;
        public float anim01;
        public Rect cachedRect;
    }

    public bool IsShown;
    public bool IsPinned;

    private readonly List<TileEntry> m_tiles = new List<TileEntry>(32);
    private bool m_tilesBuilt;

    private Rect m_panelRect;
    private Rect m_headerRect;
    private readonly Rect[] m_swatchRects = new Rect[GlassUiTheme.ThemeCount];
    private Rect m_hotkeysBtnRect;
    private Rect m_pinBtnRect;
    private Rect m_closeBtnRect;
    private Rect m_bodyRect;

    private bool m_hasCustomPos;
    private Vector2 m_customPos;
    private bool m_draggingWindow;
    private Vector2 m_dragOffset;

    private float m_scrollY;
    private float m_maxScrollY;
    private bool m_scrollingBody;
    private float m_scrollDragStartY;
    private float m_scrollStartValue;
    private float m_lastFrameTime;

    public void Open()
    {
        EnsureTiles();
        if (GameCanvas.menu != null) GameCanvas.menu.showMenu = false;
        SyncToggleAnimationsInstant();
        IsShown = true;
        m_draggingWindow = false;
        m_scrollingBody = false;
        m_scrollY = 0f;
        m_lastFrameTime = Time.unscaledTime;
    }

    public void Close()
    {
        IsShown = false;
        m_draggingWindow = false;
        m_scrollingBody = false;
    }

    public void Toggle()
    {
        if (IsShown) Close(); else Open();
    }

    public bool BlocksGameInput()
    {
        if (!IsShown) return false;
        if (!IsPinned || m_draggingWindow) return true;
        ComputeLayout();
        return m_panelRect.Contains(GetScreenMouse())
            || (GameCanvas.bRun && m_panelRect.Contains(CanvasToScreen(GameCanvas.pxFirst, GameCanvas.pyFirst)));
    }

    public void ScrollBy(int delta) { if (IsShown && m_maxScrollY > 0f) m_scrollY = Mathf.Clamp(m_scrollY - delta * 24f, 0f, m_maxScrollY); }
    private static Vector2 GetScreenMouse() { Vector3 p = Input.mousePosition; return new Vector2(p.x, Screen.height - p.y); }
    private static Vector2 CanvasToScreen(int cx, int cy) { int z = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1; return new Vector2(cx * z, cy * z); }

    private void EnsureTiles()
    {
        if (m_tilesBuilt) return;
        m_tilesBuilt = true;
        m_tiles.Clear();

        // Row 1 (8)
        AddAction("Auto Map", GlassIconId.MapPin, () => OpenModule(AutoMapEngine.instance));
        AddAction("Auto Skill", GlassIconId.Bolt, () => OpenModule(AutoCombatModule.instance));
        AddAction("Auto Train", GlassIconId.Flame, () => OpenModule(AutoTrainModule.instance));
        AddAction("Auto Nhặt", GlassIconId.Pickup, () => OpenModule(ServerScr.instance));
        AddAction("Auto Item", GlassIconId.Bag, () => OpenModule(AutoItemModule.instance));
        AddAction("Tàn Sát\nNgười", GlassIconId.TargetRings, () => OpenModule(AutoAttackCharModule.instance));
        AddAction("Tự Đánh\nBoss", GlassIconId.BossSkull, () => OpenModule(AutoBossModule.instance));
        AddAction("Thông Tin\nBoss", GlassIconId.Bell, () => OpenModule(BossNotificationModule.instance));

        // Row 2 (8)
        AddAction("Ngọc Rồng\nSao Đen", GlassIconId.Star, () => OpenModule(AutoRecallSettings.instance));
        AddAction("Auto\nUp Đệ", GlassIconId.UserPlus, () => OpenModule(AutoPetModule.instance));
        AddAction("Lịch Sử\nThay Đổi", GlassIconId.History, ShowChangelog);
        AddAction("Auto Chat", GlassIconId.ChatBubble, () => OpenModule(AutoChatModule.instance));
        AddAction("Auto\nHợp Thể", GlassIconId.UsersFusion, () => OpenModule(AutoFusionModule.instance));
        AddAction("Auto\nDi Chuyển", GlassIconId.MoveArrows, () => OpenModule(AutoMoveSettings.instance));
        AddAction("Auto Cộng\nChỉ Số", GlassIconId.StatChart, () => OpenModule(AutoStatUpSettings.instance));
        AddAction("Auto\nĐậu Thần", GlassIconId.HeartBean, () => OpenModule(AutoBeanSettings.instance));

        // Row 3 (8)
        AddAction("Tự Động\nTắt Game", GlassIconId.PowerOff, () => OpenModule(AutoCloseModule.instance));
        AddAction("Nhiệm Vụ\nHàng Ngày", GlassIconId.DailyTask, () => OpenModule(AutoDailyTaskModule.instance));
        AddAction("Mod\nSkin", GlassIconId.SkinUser, () => OpenModule(SkinModModule.instance));
        AddAction("Cài Đặt\nHiển Thị", GlassIconId.EyeDisplay, () => OpenModule(ZoneInfoModule.instance));
        AddAction("Cài Đặt\nMục Tiêu", GlassIconId.Crosshair, () => OpenModule(TargetSelector.instance));
        AddAction("Cài Đặt\nFPS", GlassIconId.SpeedFps, () => OpenModule(FpsSettingsModule.instance));
        AddAction("Cài Đặt\nĐồ Họa", GlassIconId.PaletteGfx, () => OpenModule(GraphicsSettingsModule.instance));
        AddAction("Hướng Dẫn\nSử Dụng", GlassIconId.HelpQuestion, () => RunControllerCmd(4));

        // Row 4 (1 action + 7 inline toggles — full 8 columns)
        AddAction("Thông Tin\nPhiên Bản", GlassIconId.InfoCircle, () => RunControllerCmd(10));
        AddToggle("Auto Login", GlassIconId.KeyLogin,
            () => AutoController.instance != null && AutoController.instance.coroutine_jpb != null,
            () => AutoController.instance.perform(2, null));
        AddToggle("Auto Đóng\nSách Cũ", GlassIconId.BookScan,
            () => DelayTimerManager.instance != null && DelayTimerManager.instance.HasTimer(AutoController.timerScanBooks),
            () => AutoController.instance.perform(12, null));
        AddToggle("Loại Bỏ\nBackground", GlassIconId.ImageBg,
            () => AutoBackgroundModule.instance != null && AutoBackgroundModule.instance.flagHideGameBackground.value,
            ToggleBackground);
        AddToggle("Menu Gọn", GlassIconId.MenuCompact, () => GlassUiTheme.CompactMenu, ToggleCompactMenu);
        AddToggle("Hành Trang\nNgang", GlassIconId.BagGrid, () => GlassUiTheme.BagHorizontal, ToggleBagLayout);
        AddToggle("Panel\nLưu Ly", GlassIconId.PanelGlass,
            () => GlassUiTheme.GlassPanel, () => { GlassUiTheme.GlassPanel = !GlassUiTheme.GlassPanel; });
        AddToggle("Giao Diện\nLưu Ly", GlassIconId.LayersGlass,
            () => GlassUiTheme.GlassUi, () => { GlassUiTheme.GlassUi = !GlassUiTheme.GlassUi; });

        // Row 5 (Mobile-only convenience shortcuts: in-app Proxy & Captcha AI without needing PC QLTK)
        if (!Main.isPC)
        {
            AddAction("Cài Đặt\nProxy", GlassIconId.KeyLogin, () => OpenModule(MobileProxySettingsModule.instance));
            AddAction("Auto\nCaptcha", GlassIconId.EyeDisplay, () => OpenModule(AutoCaptchaModule.instance));
        }
    }

    private void AddAction(string label, GlassIconId icon, Action onClick) { m_tiles.Add(new TileEntry { label = label, icon = icon, onClick = onClick }); }
    private void AddToggle(string label, GlassIconId icon, Func<bool> getter, Action onToggle) { m_tiles.Add(new TileEntry { label = label, icon = icon, isToggle = true, getToggle = getter, onClick = onToggle }); }
    private void SyncToggleAnimationsInstant() { for (int i = 0; i < m_tiles.Count; i++) { TileEntry t = m_tiles[i]; if (t.isToggle && t.getToggle != null) t.anim01 = t.getToggle() ? 1f : 0f; } }
    private void OpenModule(ModuleBase m) { if (m == null) return; if (!IsPinned) Close(); try { m.UpdTouch_NewUI(); } catch (Exception ex) { UnityEngine.Debug.LogException(ex); } }
    private void RunControllerCmd(int cmdId) { if (!IsPinned) Close(); try { AutoController.instance.perform(cmdId, null); } catch (Exception ex) { UnityEngine.Debug.LogException(ex); } }
    private void ToggleBackground() { try { AutoBackgroundModule.instance.perform(3, null); } catch (Exception ex) { UnityEngine.Debug.LogException(ex); } }
    private void ToggleBagLayout() { PanelBagLayout.ToggleMode(); }

    private void ToggleCompactMenu()
    {
        GlassUiTheme.CompactMenu = !GlassUiTheme.CompactMenu;
        if (!GlassUiTheme.CompactMenu)
        {
            Close();
            if (GameCanvas.menu != null && AutoController.instance != null)
            {
                GameCanvas.menu.OpenMenu(AutoController.instance.BuildAutoMenu(), 0);
            }
        }
    }

    private void ShowChangelog()
    {
        if (!IsPinned) Close();
        try
        {
            AutoController.instance.ShowNpcInfoPopup(
                "MOD X - H TEAM — Mod PC / Android v2.0.5\n" +
                "• Tàn Sát AIMD sàn động + Nhảy đón quái 0ms · Log Up Vàng SSOT\n" +
                "• Auto Vứt Đồ chống nghẽn 20/20 · Vé riêng tư · Fresh DNS 22 SV\n" +
                "• Android v2.0.5: Vá chạm bảng/bàn phím/chat/AutoLogin + Proxy trong game");
        }
        catch (Exception ex) { UnityEngine.Debug.LogException(ex); }
    }

    private void ComputeLayout()
    {
        EnsureTiles();
        float sw = Mathf.Max(320f, Screen.width);
        float sh = Mathf.Max(220f, Screen.height);
        bool mobile = !Main.isPC;

        bool narrow = sw < 540f;
        int cols = mobile ? 5 : (narrow ? 4 : 8);
        int rows = Mathf.CeilToInt((float)m_tiles.Count / cols);

        float marginX = Mathf.Clamp(sw * (mobile ? 0.03f : 0.032f), 10f, mobile ? 64f : 34f);
        float marginY = Mathf.Clamp(sh * (mobile ? 0.055f : 0.065f), 10f, mobile ? 56f : 44f);
        float maxPanelW = mobile ? (sw - marginX * 2f) : (narrow ? 480f : 960f);
        float maxPanelH = mobile ? (sh - marginY * 2f) : (narrow ? sh - 20f : 490f);
        float panelW = Mathf.Min(sw - marginX * 2f, maxPanelW);
        float panelH = Mathf.Min(sh - marginY * 2f, maxPanelH);

        float padX = Mathf.Clamp(panelW * 0.022f, 8f, mobile ? 36f : 20f);
        float padBottom = Mathf.Clamp(panelH * 0.032f, 8f, mobile ? 28f : 16f);
        float headerH = Mathf.Clamp(panelH * 0.135f, 32f, mobile ? 104f : 48f);

        float px = m_hasCustomPos
            ? Mathf.Clamp(m_customPos.x, 4f, Mathf.Max(4f, sw - panelW - 4f))
            : Mathf.Floor((sw - panelW) * 0.5f);
        float py = m_hasCustomPos
            ? Mathf.Clamp(m_customPos.y, 4f, Mathf.Max(4f, sh - panelH - 4f))
            : Mathf.Floor((sh - panelH) * 0.5f);

        m_panelRect = new Rect(px, py, panelW, panelH);
        m_headerRect = new Rect(px, py, panelW, headerH);

        float btnSize = Mathf.Clamp(headerH * 0.68f, 22f, mobile ? 72f : 32f);
        float btnY = py + (headerH - btnSize) * 0.5f;
        float btnGap = Mathf.Clamp(panelW * 0.01f, 6f, mobile ? 20f : 10f);
        m_closeBtnRect = new Rect(px + panelW - padX - btnSize, btnY, btnSize, btnSize);
        m_pinBtnRect = new Rect(m_closeBtnRect.x - btnGap - btnSize, btnY, btnSize, btnSize);

        float swSize = Mathf.Clamp(btnSize * 0.72f, 16f, mobile ? 50f : 22f);
        float swY = py + (headerH - swSize) * 0.5f;
        float swGap = Mathf.Clamp(btnGap * 0.75f, 5f, mobile ? 16f : 8f);
        float swRight = m_pinBtnRect.x - btnGap * 1.6f;
        for (int s = m_swatchRects.Length - 1; s >= 0; s--)
        {
            m_swatchRects[s] = new Rect(swRight - swSize, swY, swSize, swSize);
            swRight = m_swatchRects[s].x - swGap;
        }
        if (mobile)
        {
            float hkH = Mathf.Clamp(btnSize * 0.86f, 34f, 64f);
            float hkW = Mathf.Clamp(panelW * 0.145f, 150f, 310f);
            m_hotkeysBtnRect = new Rect(swRight - btnGap * 1.4f - hkW, py + (headerH - hkH) * 0.5f, hkW, hkH);
        }
        else
        {
            m_hotkeysBtnRect = Rect.zero;
        }
        m_bodyRect = new Rect(px + padX, py + headerH, panelW - padX * 2f, panelH - headerH - padBottom);

        float gapX = Mathf.Clamp(m_bodyRect.width * 0.011f, 4f, mobile ? 18f : 10f);
        float gapY = Mathf.Clamp(m_bodyRect.height * 0.025f, 4f, mobile ? 18f : 10f);
        float sbReserve = (mobile && rows > 3) ? 14f : 0f;
        float gridW = m_bodyRect.width - sbReserve;
        float tileW = (gridW - gapX * (cols - 1)) / cols;
        float visibleRows = mobile ? Math.Min(3f, (float)rows) : (float)rows;
        float tileH = narrow
            ? Mathf.Clamp(tileW * 0.72f, 50f, mobile ? 150f : 76f)
            : (m_bodyRect.height - gapY * Mathf.Max(0f, visibleRows - 1f)) / Mathf.Max(1f, visibleRows);

        float totalContentH = rows * tileH + Mathf.Max(0, rows - 1) * gapY;
        m_maxScrollY = Mathf.Max(0f, totalContentH - m_bodyRect.height);
        m_scrollY = Mathf.Clamp(m_scrollY, 0f, m_maxScrollY);

        for (int i = 0; i < m_tiles.Count; i++)
        {
            int col = i % cols;
            int row = i / cols;
            m_tiles[i].cachedRect = new Rect(m_bodyRect.x + col * (tileW + gapX), m_bodyRect.y + row * (tileH + gapY) - m_scrollY, tileW, tileH);
        }
    }

    public bool Update()
    {
        if (!IsShown) return false;
        ComputeLayout();

        float now = Time.unscaledTime;
        float dt = Mathf.Clamp(now - m_lastFrameTime, 0f, 0.1f);
        m_lastFrameTime = now;
        for (int i = 0; i < m_tiles.Count; i++)
        {
            TileEntry t = m_tiles[i];
            if (t.isToggle && t.getToggle != null)
            {
                t.anim01 = Mathf.MoveTowards(t.anim01, t.getToggle() ? 1f : 0f, dt * 8.5f);
            }
        }

        Vector2 startPt = CanvasToScreen(GameCanvas.pxFirst, GameCanvas.pyFirst);
        Vector2 curPt = CanvasToScreen(GameCanvas.px, GameCanvas.py);

        if (GameCanvas.isPointerClick)
        {
            if (m_draggingWindow) { m_draggingWindow = false; GameCanvas.resetBg(); return true; }
            if (m_scrollingBody) { m_scrollingBody = false; GameCanvas.resetBg(); return true; }
            bool startIn = m_panelRect.Contains(startPt);
            bool endIn = m_panelRect.Contains(curPt);
            if (!startIn && !endIn)
            {
                if (!IsPinned) { Close(); GameCanvas.resetBg(); return true; }
                return false;
            }
            GameCanvas.resetBg();
            int swHit = HitTestSwatch(curPt);
            if (swHit >= 0 && swHit == HitTestSwatch(startPt))
            {
                GlassUiTheme.ThemeId = swHit;
            }
            else if (!Main.isPC && m_hotkeysBtnRect.width > 0f && m_hotkeysBtnRect.Contains(startPt) && m_hotkeysBtnRect.Contains(curPt))
            {
                GlassUiTheme.ShowMobileHotkeys = !GlassUiTheme.ShowMobileHotkeys;
            }
            else if (m_closeBtnRect.Contains(startPt) && m_closeBtnRect.Contains(curPt)) Close();
            else if (m_pinBtnRect.Contains(startPt) && m_pinBtnRect.Contains(curPt)) IsPinned = !IsPinned;
            else if (m_bodyRect.Contains(curPt))
            {
                int idxStart = HitTestTile(startPt);
                int idxEnd = HitTestTile(curPt);
                if (idxEnd >= 0 && (idxEnd == idxStart || idxStart < 0))
                {
                    Action act = m_tiles[idxEnd].onClick;
                    if (act != null) act();
                }
            }
            return true;
        }

        if (GameCanvas.bRun)
        {
            float hdrDragThr = Main.isPC ? 4f : 26f;
            float bodyScrollThr = Main.isPC ? 12f : 26f;
            if (!m_draggingWindow && !m_scrollingBody && m_headerRect.Contains(startPt)
                && HitTestSwatch(startPt) < 0
                && !m_hotkeysBtnRect.Contains(startPt)
                && !m_pinBtnRect.Contains(startPt) && !m_closeBtnRect.Contains(startPt)
                && Vector2.Distance(curPt, startPt) >= hdrDragThr)
            {
                m_draggingWindow = true;
                m_dragOffset = new Vector2(startPt.x - m_panelRect.x, startPt.y - m_panelRect.y);
            }
            if (m_draggingWindow)
            {
                m_hasCustomPos = true;
                m_customPos = new Vector2(curPt.x - m_dragOffset.x, curPt.y - m_dragOffset.y);
                ComputeLayout();
                return true;
            }
            if (m_maxScrollY > 0f && m_bodyRect.Contains(startPt))
            {
                if (!m_scrollingBody && Mathf.Abs(curPt.y - startPt.y) >= bodyScrollThr)
                {
                    m_scrollingBody = true;
                    m_scrollDragStartY = curPt.y;
                    m_scrollStartValue = m_scrollY;
                }
                if (m_scrollingBody)
                {
                    m_scrollY = Mathf.Clamp(m_scrollStartValue - (curPt.y - m_scrollDragStartY), 0f, m_maxScrollY);
                    ComputeLayout();
                    return true;
                }
            }
            if (m_panelRect.Contains(startPt)) return true;
        }
        else { m_draggingWindow = false; m_scrollingBody = false; }

        return !IsPinned || m_panelRect.Contains(GetScreenMouse());
    }

    private int HitTestSwatch(Vector2 mp)
    {
        for (int i = 0; i < m_swatchRects.Length; i++)
        {
            if (m_swatchRects[i].Contains(mp)) return i;
        }
        return -1;
    }

    private int HitTestTile(Vector2 mp)
    {
        for (int i = 0; i < m_tiles.Count; i++)
        {
            if (m_tiles[i].cachedRect.width > 0f && m_tiles[i].cachedRect.Contains(mp)) return i;
        }
        return -1;
    }

    public void Draw(mGraphics g)
    {
        if (!IsShown) return;
        ComputeLayout();
        if (g != null) g.CreateLineMaterial();

        Color prevGuiColor = GUI.color;
        Matrix4x4 prevMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.identity;
        GUI.color = Color.white;

        try
        {
            bool mobile = !Main.isPC;
            Vector2 mp = GetScreenMouse();
            float outerRadius = Mathf.Clamp(m_panelRect.height * 0.042f, 10f, mobile ? 32f : 18f);
            float tileRadius = Mathf.Clamp(m_panelRect.height * 0.032f, 7f, mobile ? 24f : 13f);

            UiPalette pal = GlassUiTheme.Current;
            GlassUiTheme.DrawGlassBackdrop(m_panelRect, outerRadius, 7.0f);
            if (pal.IsLight)
            {
                Rect hdrBg = new Rect(m_panelRect.x + 1f, m_panelRect.y + 1f, m_panelRect.width - 2f, m_headerRect.height - 6f);
                GlassUiTheme.DrawRoundedFill(hdrBg, pal.HeaderFill, Mathf.Max(0f, outerRadius - 1f));
                GlassUiTheme.DrawRoundedFill(new Rect(hdrBg.x, hdrBg.y + hdrBg.height * 0.55f, hdrBg.width, hdrBg.height * 0.45f), pal.HeaderFill, 0f);
                GlassUiTheme.DrawRoundedFill(new Rect(hdrBg.x, hdrBg.yMax, hdrBg.width, 1f), pal.Divider, 0f);
            }

            int titleFontSize = Mathf.Clamp(Mathf.RoundToInt(m_headerRect.height * 0.42f), 12, mobile ? 40 : 19);
            float titleLeft = m_bodyRect.x + 2f;
            float titleRight = (mobile && m_hotkeysBtnRect.width > 0f ? m_hotkeysBtnRect.x : m_swatchRects[0].x) - 8f;
            Rect titleRect = new Rect(titleLeft, m_headerRect.y, Mathf.Max(60f, titleRight - titleLeft), m_headerRect.height - (pal.IsLight ? 4f : 0f));
            GlassUiTheme.DrawShadowedLabel(titleRect, "Menu Auto  ·  " + pal.Name, GlassUiTheme.GetTitleStyle(titleFontSize), true);

            if (mobile && m_hotkeysBtnRect.width > 0f)
            {
                bool hkOn = GlassUiTheme.ShowMobileHotkeys;
                float hkR = m_hotkeysBtnRect.height * 0.45f;
                Color hkFill = hkOn
                    ? new Color(pal.Accent.r, pal.Accent.g, pal.Accent.b, 0.42f)
                    : new Color(1f, 1f, 1f, 0.12f);
                Color hkBorder = hkOn
                    ? new Color(0.56f, 0.98f, 0.90f, 0.85f)
                    : new Color(1f, 1f, 1f, 0.36f);
                GlassUiTheme.DrawRoundedFill(m_hotkeysBtnRect, hkFill, hkR);
                GlassUiTheme.DrawRoundedBorder(m_hotkeysBtnRect, hkBorder, 1.4f, hkR);
                GUIStyle hkStyle = GlassUiTheme.GetCardLabelStyle(Mathf.Clamp(Mathf.RoundToInt(m_hotkeysBtnRect.height * 0.42f), 14, 28));
                hkStyle.normal.textColor = Color.white;
                GlassUiTheme.DrawShadowedLabel(m_hotkeysBtnRect, hkOn ? "Phím phụ: BẬT" : "Phím phụ: TẮT", hkStyle, true);
            }

            for (int s = 0; s < m_swatchRects.Length; s++)
            {
                Rect sr = m_swatchRects[s];
                bool sel = (s == GlassUiTheme.ThemeId);
                bool hov = Main.isPC && !DialogWindow.instance.isShown && sr.Contains(mp);
                GlassUiTheme.DrawRoundedFill(sr, GlassUiTheme.GetPalette(s).Swatch, sr.width * 0.5f);
                Color ring = sel ? Color.white : new Color(1f, 1f, 1f, hov ? 0.80f : 0.40f);
                GlassUiTheme.DrawRoundedBorder(sr, ring, sel ? 2.2f : 1f, sr.width * 0.5f);
            }

            DrawCircleHeaderButton(m_pinBtnRect, GlassIconId.HeaderPin, Main.isPC && !DialogWindow.instance.isShown && m_pinBtnRect.Contains(mp), IsPinned);
            DrawCircleHeaderButton(m_closeBtnRect, GlassIconId.HeaderClose, Main.isPC && !DialogWindow.instance.isShown && m_closeBtnRect.Contains(mp), false);

            GUI.BeginGroup(m_bodyRect);
            int labelFontSize = mobile
                ? Mathf.Clamp(Mathf.RoundToInt(Mathf.Min(m_panelRect.width / 54f, m_panelRect.height / 24f)), 14, 28)
                : Mathf.Clamp(Mathf.RoundToInt(Mathf.Min(m_panelRect.width / 60f, m_panelRect.height / 28f)), 9, 14);
            GUIStyle labelStyle = GlassUiTheme.GetCardLabelStyle(labelFontSize);

            for (int i = 0; i < m_tiles.Count; i++)
            {
                TileEntry t = m_tiles[i];
                Rect localRect = new Rect(t.cachedRect.x - m_bodyRect.x, t.cachedRect.y - m_bodyRect.y, t.cachedRect.width, t.cachedRect.height);
                if (localRect.yMax < 0f || localRect.y > m_bodyRect.height) continue;

                bool hovered = Main.isPC && !DialogWindow.instance.isShown && m_bodyRect.Contains(mp) && t.cachedRect.Contains(mp);
                GlassUiTheme.DrawGlassCard(localRect, tileRadius, hovered, t.isToggle && t.anim01 > 0.5f);
                if (t.isToggle) DrawToggleTileContent(localRect, t, labelStyle);
                else DrawActionTileContent(localRect, t, labelStyle);
            }
            if (mobile && m_maxScrollY > 1f)
            {
                float trackW = 6f;
                float trackX = m_bodyRect.width - trackW - 2f;
                float trackH = m_bodyRect.height;
                GlassUiTheme.DrawRoundedFill(new Rect(trackX, 2f, trackW, trackH - 4f), new Color(1f, 1f, 1f, 0.14f), 3f);
                float ratio = Mathf.Clamp(m_bodyRect.height / (m_bodyRect.height + m_maxScrollY), 0.18f, 0.92f);
                float thumbH = Mathf.Max(28f, (trackH - 4f) * ratio);
                float thumbY = 2f + ((trackH - 4f - thumbH) * (m_scrollY / m_maxScrollY));
                GlassUiTheme.DrawRoundedFill(new Rect(trackX, thumbY, trackW, thumbH), new Color(pal.Accent.r, pal.Accent.g, pal.Accent.b, 0.85f), 3f);
            }
            GUI.EndGroup();
        }
        finally { GUI.color = prevGuiColor; GUI.matrix = prevMatrix; }
    }

    private static void DrawCircleHeaderButton(Rect rect, GlassIconId iconId, bool hovered, bool active)
    {
        float r = rect.width * 0.5f;
        Color fill = active
            ? new Color(0.20f, 0.80f, 0.72f, hovered ? 0.58f : 0.42f)
            : (hovered ? new Color(1f, 1f, 1f, 0.24f) : new Color(1f, 1f, 1f, 0.11f));
        Color border = active
            ? new Color(0.56f, 0.98f, 0.90f, 0.80f)
            : new Color(1f, 1f, 1f, hovered ? 0.72f : 0.42f);

        GlassUiTheme.DrawRoundedFill(rect, fill, r);
        GlassUiTheme.DrawRoundedBorder(rect, border, 1f, r);

        Texture2D icon = GlassIconAtlas.Get(iconId);
        if (icon != null)
        {
            float iconSize = rect.width * 0.56f;
            GUI.DrawTexture(new Rect(rect.x + (rect.width - iconSize) * 0.5f, rect.y + (rect.height - iconSize) * 0.5f, iconSize, iconSize), icon, ScaleMode.ScaleToFit, true);
        }
    }

    private static void DrawActionTileContent(Rect rect, TileEntry tile, GUIStyle labelStyle)
    {
        bool mobile = !Main.isPC;
        float iconSize = Mathf.Clamp(Mathf.Min(rect.width * 0.28f, rect.height * 0.31f), 14f, mobile ? 56f : 24f);
        float topPad = Mathf.Clamp(rect.height * 0.12f, 5f, mobile ? 24f : 12f);
        Rect iconRect = new Rect(rect.x + (rect.width - iconSize) * 0.5f, rect.y + topPad, iconSize, iconSize);
        Texture2D icon = GlassIconAtlas.Get(tile.icon);
        if (icon != null)
        {
            Color prev = GUI.color;
            GUI.color = GlassUiTheme.Current.IconTint;
            GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, true);
            GUI.color = prev;
        }

        float textTop = iconRect.yMax + 2f;
        GlassUiTheme.DrawShadowedLabel(new Rect(rect.x + 3f, textTop, rect.width - 6f, Mathf.Max(14f, rect.yMax - textTop - 3f)), tile.label, labelStyle, false);
    }

    private static void DrawToggleTileContent(Rect rect, TileEntry tile, GUIStyle labelStyle)
    {
        bool mobile = !Main.isPC;
        float padX = Mathf.Clamp(rect.width * 0.10f, 5f, mobile ? 20f : 10f);
        float topPad = Mathf.Clamp(rect.height * 0.12f, 5f, mobile ? 22f : 11f);
        float iconSize = Mathf.Clamp(Mathf.Min(rect.width * 0.24f, rect.height * 0.28f), 13f, mobile ? 48f : 21f);
        float switchH = Mathf.Clamp(rect.height * 0.23f, 12f, mobile ? 40f : 18f);
        float switchW = Mathf.Max(switchH * 1.45f, Mathf.Min(rect.width - padX * 2f - iconSize - 4f, switchH * 1.95f));
        float rowCenterY = rect.y + topPad + Mathf.Max(iconSize, switchH) * 0.5f;

        Texture2D icon = GlassIconAtlas.Get(tile.icon);
        if (icon != null)
        {
            Color prev = GUI.color;
            GUI.color = GlassUiTheme.Current.IconTint;
            GUI.DrawTexture(new Rect(rect.x + padX, rowCenterY - iconSize * 0.5f, iconSize, iconSize), icon, ScaleMode.ScaleToFit, true);
            GUI.color = prev;
        }

        GlassUiTheme.DrawToggleSwitch(new Rect(rect.xMax - padX - switchW, rowCenterY - switchH * 0.5f, switchW, switchH), tile.anim01);

        float textTop = rowCenterY + Mathf.Max(iconSize, switchH) * 0.5f + 2f;
        GlassUiTheme.DrawShadowedLabel(new Rect(rect.x + 3f, textTop, rect.width - 6f, Mathf.Max(14f, rect.yMax - textTop - 3f)), tile.label, labelStyle, false);
    }
}
