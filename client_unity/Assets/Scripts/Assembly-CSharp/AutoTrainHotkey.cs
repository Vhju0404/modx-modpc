// AutoTrainHotkey — MOD X - H TEAM (ModX_Game).
using System;
using UnityEngine;

/// <summary>
/// Phím tắt bật/tắt nhanh Tàn Sát trên Mod PC (mặc định F5 — tránh bẫy Alt+F4 khi Alt+Tab,
/// cho phép xoay chọn F5 / ~ / F6 / [ / ] / Tắt).
/// Tách sạch hàm thuần để test Tầng 1 và bảo đảm không bao giờ đè Chat, Captcha hay ô nhập chữ.
/// </summary>
public static class AutoTrainHotkey
{
    public const string PrefKey = "modx_tansat_hotkey_v1";
    public const long DebounceMs = 220L;

    public const int PresetF5 = 0;
    public const int PresetBackQuote = 1;
    public const int PresetF6 = 2;
    public const int PresetLeftBracket = 3;
    public const int PresetRightBracket = 4;
    public const int PresetOff = 5;
    public const int PresetCount = 6;

    private static readonly KeyCode[] s_presetKeys = new KeyCode[]
    {
        KeyCode.F5,
        KeyCode.BackQuote,
        KeyCode.F6,
        KeyCode.LeftBracket,
        KeyCode.RightBracket,
        KeyCode.None
    };

    private static readonly string[] s_presetLabels = new string[]
    {
        "F5",
        "~ (`)",
        "F6",
        "[",
        "]",
        "Tắt"
    };

    private static readonly string[] s_presetShortLabels = new string[]
    {
        "F5",
        "~",
        "F6",
        "[",
        "]",
        ""
    };

    private static bool s_loaded;
    private static int s_presetIndex = PresetF5;
    private static long s_lastToggleMs;
    private static bool s_combatWasOnBeforeHotkey;
    private static string s_toastText;
    private static bool s_toastActive;
    private static long s_toastUntilMs;
    private const long ToastDurationMs = 1900L;

    public static int NormalizePreset(int idx)
    {
        if (idx < 0 || idx >= PresetCount) return PresetF5;
        return idx;
    }

    public static KeyCode KeyForPreset(int idx)
    {
        return s_presetKeys[NormalizePreset(idx)];
    }

    public static string LabelForPreset(int idx)
    {
        return s_presetLabels[NormalizePreset(idx)];
    }

    public static string ShortLabelForPreset(int idx)
    {
        return s_presetShortLabels[NormalizePreset(idx)];
    }

    public static int CurrentPresetIndex
    {
        get
        {
            EnsureLoaded();
            return s_presetIndex;
        }
    }

    public static KeyCode ActiveKeyCode
    {
        get
        {
            EnsureLoaded();
            return KeyForPreset(s_presetIndex);
        }
    }

    private static void EnsureLoaded()
    {
        if (s_loaded) return;
        s_loaded = true;
        try
        {
            s_presetIndex = NormalizePreset(PlayerPrefs.GetInt(PrefKey, PresetF5));
        }
        catch (Exception)
        {
            s_presetIndex = PresetF5;
        }
    }

    public static int CycleNextPreset()
    {
        EnsureLoaded();
        s_presetIndex = (s_presetIndex + 1) % PresetCount;
        try
        {
            PlayerPrefs.SetInt(PrefKey, s_presetIndex);
            PlayerPrefs.Save();
        }
        catch (Exception)
        {
        }
        string lbl = LabelForPreset(s_presetIndex);
        string toast = s_presetIndex == PresetOff
            ? "Phím Tắt Tàn Sát: ĐÃ TẮT"
            : string.Concat("Phím Tắt Tàn Sát: [", lbl, "]");
        ShowToast(toast, s_presetIndex != PresetOff);
        if (GameScr.ds_hvx != null)
        {
            string msg = s_presetIndex == PresetOff
                ? "Phím Tắt Tàn Sát\n[Đã Tắt]"
                : string.Concat("Phím Tắt Tàn Sát\n[", lbl, "]");
            GameScr.ds_hvx.HandleSystemMessage(msg, 0);
        }
        return s_presetIndex;
    }

    public static void ShowToast(string text, bool active)
    {
        s_toastText = text;
        s_toastActive = active;
        s_toastUntilMs = TimeUtils.GetCurrentTimeMillis() + ToastDurationMs;
    }

    public static void DrawToast(mGraphics g)
    {
        if (string.IsNullOrEmpty(s_toastText)) return;
        long remain = s_toastUntilMs - TimeUtils.GetCurrentTimeMillis();
        if (remain <= 0L)
        {
            s_toastText = null;
            return;
        }
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        float alpha = remain < 350L ? Mathf.Clamp01(remain / 350f) : 1f;
        float w = Mathf.Clamp(Screen.width * 0.36f, 185f, 270f);
        float h = Mathf.Clamp(Screen.height * 0.085f, 28f, 38f);
        float x = (Screen.width - w) * 0.5f;
        float y = Mathf.Clamp(Screen.height * 0.16f, 54f, 88f);
        Rect rect = new Rect(x, y, w, h);
        Color bg = s_toastActive
            ? new Color(0.05f, 0.28f, 0.18f, 0.90f * alpha)
            : new Color(0.24f, 0.10f, 0.12f, 0.90f * alpha);
        Color border = s_toastActive
            ? new Color(0.20f, 0.85f, 0.52f, 0.95f * alpha)
            : new Color(0.95f, 0.36f, 0.40f, 0.95f * alpha);
        GlassUiTheme.DrawRoundedFill(rect, bg, h * 0.45f);
        GlassUiTheme.DrawRoundedBorder(rect, border, 1.5f, h * 0.45f);
        int fontSz = Mathf.Clamp(Mathf.RoundToInt(h * 0.44f), 12, 16);
        GUIStyle style = GlassUiTheme.GetCardLabelStyle(fontSz);
        Color prev = style.normal.textColor;
        style.normal.textColor = new Color(1f, 1f, 1f, alpha);
        GlassUiTheme.DrawShadowedLabel(rect, s_toastText, style, true);
        style.normal.textColor = prev;
    }

    public static string FormatTrainToggleLabel()
    {
        EnsureLoaded();
        string s = ShortLabelForPreset(s_presetIndex);
        return string.IsNullOrEmpty(s) ? "Tàn Sát" : string.Concat("Tàn Sát [", s, "]");
    }

    public static string FormatHotkeyButtonLabel()
    {
        EnsureLoaded();
        return string.Concat("Phím Tắt Nhanh: ", LabelForPreset(s_presetIndex));
    }

    /// <summary>
    /// Hàm thuần quyết định có bật/tắt nhanh Tàn Sát hay không (0 phụ thuộc Unity Runtime).
    /// </summary>
    public static bool ShouldTriggerToggle(
        bool isPc,
        int pressedKeyCode,
        int activeKeyCode,
        bool altHeld,
        bool ctrlOrCmdHeld,
        bool inGameScr,
        bool hasChar,
        bool chatOpen,
        bool captchaOpen,
        bool textFieldFocused,
        long nowMs,
        long lastToggleMs)
    {
        if (!isPc) return false;
        if (activeKeyCode == 0 || pressedKeyCode != activeKeyCode) return false;
        if (altHeld || ctrlOrCmdHeld) return false;
        if (!inGameScr || !hasChar) return false;
        if (chatOpen || captchaOpen || textFieldFocused) return false;
        if (lastToggleMs > 0L && nowMs - lastToggleMs < DebounceMs) return false;
        return true;
    }

    public static bool TryHandleKeyDown(Event ev, bool textFieldFocused)
    {
        if (ev == null || ev.type != EventType.KeyDown) return false;
        EnsureLoaded();
        KeyCode active = KeyForPreset(s_presetIndex);
        if (active == KeyCode.None || ev.keyCode != active) return false;

        bool altHeld = ev.alt || Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
        bool ctrlHeld = ev.control || ev.command
            || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        bool inGameScr = GameScr.instance != null && GameCanvas.currentScreen == (object)GameScr.instance;
        bool hasChar = Char.GetChar() != null;
        bool chatOpen = ChatTextField.Instance() != null && ChatTextField.Instance().isShow;
        bool captchaOpen = inGameScr && GameScr.instance.ku_hwj != null;
        long nowMs = TimeUtils.GetCurrentTimeMillis();

        if (!ShouldTriggerToggle(
            Main.isPC,
            (int)ev.keyCode,
            (int)active,
            altHeld,
            ctrlHeld,
            inGameScr,
            hasChar,
            chatOpen,
            captchaOpen,
            textFieldFocused,
            nowMs,
            s_lastToggleMs))
        {
            return false;
        }

        s_lastToggleMs = nowMs;
        ToggleQuickTrain();
        return true;
    }

    public static bool ToggleQuickTrain()
    {
        AutoTrainModule train = AutoTrainModule.instance;
        if (train == null || train.boolSetting_juf == null) return false;

        bool nextState = !train.boolSetting_juf.value;
        if (nextState)
        {
            AutoCombatModule combat = AutoCombatModule.instance;
            s_combatWasOnBeforeHotkey = combat != null && combat.boolSetting_jrf != null && combat.boolSetting_jrf.value;
            train.boolSetting_juf.value = true;
            train.perform(2, null);
        }
        else
        {
            train.boolSetting_juf.value = false;
            train.perform(2, null);
            AutoCombatModule combat = AutoCombatModule.instance;
            if (!s_combatWasOnBeforeHotkey
                && combat != null
                && combat.boolSetting_jrf != null
                && AutoControlArbiter.CanWriteFastCombatFlag(AutoControlArbiter.ControlMode.Train))
            {
                combat.boolSetting_jrf.value = false;
            }
            s_combatWasOnBeforeHotkey = false;
        }

        EnsureLoaded();
        string shortLbl = ShortLabelForPreset(s_presetIndex);
        string title = string.IsNullOrEmpty(shortLbl) ? "Tàn Sát" : string.Concat("Tàn Sát [", shortLbl, "]");
        ShowToast(string.Concat(title, nextState ? ": BẬT" : ": TẮT"), nextState);
        if (GameScr.ds_hvx != null)
        {
            string status = nextState ? "\n[Status: ON]" : "\n[Status: OFF]";
            GameScr.ds_hvx.HandleSystemMessage(string.Concat(title, status), 0);
        }
        return nextState;
    }
}
