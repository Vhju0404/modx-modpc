// MaintenanceGuard — MOD X - H TEAM (ModX_Game).
// Thoát game trước khi bảo trì (theo thông báo server hoặc lịch 03:30 VN UTC+7)
// và tự động online lại sau số phút người dùng cài đặt (hỗ trợ cả AutoLogin lẫn đăng nhập thường).
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public static class MaintenanceGuard
{
    public const string StorageKey = "auto_close";
    private const sbyte MagicA = 0x4D; // 'M'
    private const sbyte MagicB = 0x43; // 'C'
    private const sbyte FormatVer = 1;

    public const int DefaultExitBeforeMinutes = 5;
    public const int DefaultReloginAfterMinutes = 30;
    public const int MinExitBeforeMinutes = 1;
    public const int MaxExitBeforeMinutes = 60;
    public const int MinReloginAfterMinutes = 0;
    public const int MaxReloginAfterMinutes = 240;

    // Trạng thái cấu hình (được lưu vào Data\Rms\<char>_auto_close hoặc auto_close)
    public static readonly BoolHolder flagExitBeforeMaintenance = new BoolHolder(false);
    public static readonly IntHolder exitBeforeMinutes = new IntHolder(DefaultExitBeforeMinutes);
    public static readonly IntHolder reloginAfterMinutes = new IntHolder(DefaultReloginAfterMinutes);

    // Trạng thái runtime (chỉ dùng trong phiên hiện tại)
    private static long s_noticeStartAtMs;
    private static long s_noticeReceivedAtMs;
    private static bool s_isWaitingMaintenance;
    private static long s_reloginAtMs;
    private static long s_suppressUntilMs;
    private static int s_lastDailyDateVn;
    private static long s_lastTickMs;
    private static long s_manualReloginUntilMs;
    private static long s_lastManualKickMs;

    private static readonly Regex RxHours = new Regex(@"(\d+)\s*(?:giờ|gio|h\b)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxMinutes = new Regex(@"(\d+)\s*(?:phút|phut|p\b|min)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxSeconds = new Regex(@"(\d+)\s*(?:giây|giay|s\b|sec)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static bool IsWaitingMaintenance { get { return s_isWaitingMaintenance; } }

    public static bool IsHoldingForMaintenance()
    {
        if (!s_isWaitingMaintenance) return false;
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now >= s_reloginAtMs)
        {
            ResumeFromMaintenance(now);
            return false;
        }
        return true;
    }

    public static int GetRemainingWaitSeconds(long nowMs)
    {
        if (!s_isWaitingMaintenance) return 0;
        long diff = s_reloginAtMs - nowMs;
        if (diff <= 0) return 0;
        return (int)((diff + 999L) / 1000L);
    }

    public static void ClampSettings()
    {
        if (exitBeforeMinutes.value < MinExitBeforeMinutes) exitBeforeMinutes.value = MinExitBeforeMinutes;
        if (exitBeforeMinutes.value > MaxExitBeforeMinutes) exitBeforeMinutes.value = MaxExitBeforeMinutes;
        if (reloginAfterMinutes.value < MinReloginAfterMinutes) reloginAfterMinutes.value = MinReloginAfterMinutes;
        if (reloginAfterMinutes.value > MaxReloginAfterMinutes) reloginAfterMinutes.value = MaxReloginAfterMinutes;
    }

    // Phân tích thông báo hệ thống bảo trì từ server (thuần logic để kiểm thử Tier 1).
    // Trả true + số giây còn lại tới lúc bảo trì nếu đúng thông báo bảo trì hệ thống.
    public static bool TryParseMaintenanceRemainingSeconds(string rawMsg, out int remainingSeconds)
    {
        remainingSeconds = -1;
        if (string.IsNullOrEmpty(rawMsg)) return false;
        string lower = rawMsg.Trim().ToLowerInvariant();
        bool hasMaintWord = lower.Contains("bảo trì") || lower.Contains("bao tri") || lower.Contains("maintenance");
        if (!hasMaintWord) return false;

        // Lọc chặt thông báo hệ thống để không bị chat người chơi ("sắp bảo trì chưa ae") kích hoạt nhầm.
        bool isSystemPhrase =
            lower.Contains("hệ thống sẽ bảo trì") ||
            lower.Contains("he thong se bao tri") ||
            lower.Contains("máy chủ sẽ bảo trì") ||
            lower.Contains("may chu se bao tri") ||
            lower.Contains("server sẽ bảo trì") ||
            lower.Contains("server se bao tri") ||
            lower.Contains("hệ thống đang bảo trì") ||
            lower.Contains("máy chủ đang bảo trì") ||
            lower.Contains("server đang bảo trì") ||
            lower.Contains("bảo trì định kỳ") ||
            lower.Contains("bảo trì sau") ||
            lower.Contains("bao tri sau") ||
            lower.Contains("function in maintenance") ||
            lower.Contains("tạm dừng để bảo trì");
        if (!isSystemPhrase) return false;

        if (lower.Contains("đang bảo trì") || lower.Contains("dang bao tri") || lower.Contains("under maintenance"))
        {
            remainingSeconds = 0;
            return true;
        }

        int total = 0;
        bool matchedAny = false;
        Match mh = RxHours.Match(lower);
        if (mh.Success)
        {
            int h;
            if (int.TryParse(mh.Groups[1].Value, out h) && h >= 0 && h <= 24)
            {
                total += h * 3600;
                matchedAny = true;
            }
        }
        Match mm = RxMinutes.Match(lower);
        if (mm.Success)
        {
            int m;
            if (int.TryParse(mm.Groups[1].Value, out m) && m >= 0 && m <= 600)
            {
                total += m * 60;
                matchedAny = true;
            }
        }
        Match ms = RxSeconds.Match(lower);
        if (ms.Success)
        {
            int s;
            if (int.TryParse(ms.Groups[1].Value, out s) && s >= 0 && s <= 3600)
            {
                total += s;
                matchedAny = true;
            }
        }
        if (!matchedAny) return false;
        remainingSeconds = total;
        return true;
    }

    // Kiểm tra khung giờ bảo trì định kỳ NRO (03:30 giờ Việt Nam UTC+7, độc lập múi giờ máy Windows).
    public static bool TryCheckDailyVnSchedule(DateTime utcNow, int thresholdMinutes, int lastTriggeredDateKey, out int remainingSeconds, out int vnDateKey)
    {
        remainingSeconds = -1;
        DateTime vn = utcNow.AddHours(7);
        vnDateKey = vn.Year * 10000 + vn.Month * 100 + vn.Day;
        if (vnDateKey == lastTriggeredDateKey) return false;

        int clampedMin = thresholdMinutes < MinExitBeforeMinutes ? MinExitBeforeMinutes : (thresholdMinutes > MaxExitBeforeMinutes ? MaxExitBeforeMinutes : thresholdMinutes);
        int curSecOfDay = vn.Hour * 3600 + vn.Minute * 60 + vn.Second;
        const int maintSecOfDay = 3 * 3600 + 30 * 60; // 03:30:00 VN
        const int endGraceSecOfDay = 3 * 3600 + 35 * 60; // 03:35:00 VN
        int startWindowSec = maintSecOfDay - clampedMin * 60;
        if (curSecOfDay >= startWindowSec && curSecOfDay < endGraceSecOfDay)
        {
            remainingSeconds = maintSecOfDay > curSecOfDay ? (maintSecOfDay - curSecOfDay) : 0;
            return true;
        }
        return false;
    }

    // Tiếp nhận thông báo bảo trì từ server (InfoMe / Controller case -25/94/26).
    public static void OnServerNotice(string msg)
    {
        int remSec;
        if (!TryParseMaintenanceRemainingSeconds(msg, out remSec)) return;
        long now = TimeUtils.GetCurrentTimeMillis();
        s_noticeReceivedAtMs = now;
        s_noticeStartAtMs = now + (long)remSec * 1000L;
    }

    public static void ResetRuntimeForTests()
    {
        s_noticeStartAtMs = 0L;
        s_noticeReceivedAtMs = 0L;
        s_isWaitingMaintenance = false;
        s_reloginAtMs = 0L;
        s_suppressUntilMs = 0L;
        s_lastDailyDateVn = 0;
        s_lastTickMs = 0L;
        s_manualReloginUntilMs = 0L;
        s_lastManualKickMs = 0L;
    }

    // Hàm quyết định thuần cho kiểm thử & tick thực chiến.
    public static bool EvaluateShouldTriggerExit(long nowMs, DateTime utcNow, out int triggeredDailyDateVn)
    {
        triggeredDailyDateVn = 0;
        if (!flagExitBeforeMaintenance.value || s_isWaitingMaintenance) return false;
        if (nowMs < s_suppressUntilMs) return false;
        ClampSettings();
        int thresholdSec = exitBeforeMinutes.value * 60;

        // 1. Theo thông báo đếm ngược từ server (có hiệu lực tối đa 90 phút kể từ lúc nhận)
        if (s_noticeStartAtMs > 0L && nowMs - s_noticeReceivedAtMs <= 90L * 60000L)
        {
            long remMs = s_noticeStartAtMs - nowMs;
            if (remMs <= (long)thresholdSec * 1000L && remMs >= -180000L)
            {
                return true;
            }
        }

        // 2. Theo lịch bảo trì định kỳ 03:30 VN (UTC+7)
        int dailyRemSec;
        int vnDateKey;
        if (TryCheckDailyVnSchedule(utcNow, exitBeforeMinutes.value, s_lastDailyDateVn, out dailyRemSec, out vnDateKey))
        {
            triggeredDailyDateVn = vnDateKey;
            return true;
        }
        return false;
    }

    public static string GetInWorldHudLine()
    {
        if (!flagExitBeforeMaintenance.value || s_isWaitingMaintenance) return null;
        if (s_noticeStartAtMs <= 0L) return null;
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - s_noticeReceivedAtMs > 90L * 60000L) return null;
        long remSec = (s_noticeStartAtMs - now + 999L) / 1000L;
        if (remSec < 0L || remSec > 7200L) return null;
        int mm = (int)(remSec / 60L);
        int ss = (int)(remSec % 60L);
        return string.Concat("Bảo trì sau: ", mm.ToString("00"), ":", ss.ToString("00"), " (thoát <= ", exitBeforeMinutes.value.ToString(), "p)");
    }

    public static void TickMainThread()
    {
        long now = TimeUtils.GetCurrentTimeMillis();
        if (now - s_lastTickMs < 250L) return;
        s_lastTickMs = now;

        // A. Đang chờ bảo trì ngoài màn hình ServerListScreen -> kiểm tra hết giờ để online lại
        if (s_isWaitingMaintenance)
        {
            if (now >= s_reloginAtMs)
            {
                ResumeFromMaintenance(now);
            }
            return;
        }

        // B. Hậu bảo trì (dành cho tab tắt AutoLogin): đợi kết nối server rồi tự bấm vào game
        if (s_manualReloginUntilMs > 0L)
        {
            Char cur = Char.GetChar();
            if (cur != null && !string.IsNullOrEmpty(cur.currStrLevel))
            {
                s_manualReloginUntilMs = 0L;
                return;
            }
            if (now > s_manualReloginUntilMs)
            {
                s_manualReloginUntilMs = 0L;
                return;
            }
            TickManualRelogin(now);
            return;
        }

        // C. Đang trong game -> kiểm tra điều kiện thoát trước bảo trì
        Char me = Char.GetChar();
        if (me == null || string.IsNullOrEmpty(me.currStrLevel)) return;

        int dailyDateKey;
        if (EvaluateShouldTriggerExit(now, DateTime.UtcNow, out dailyDateKey))
        {
            if (dailyDateKey > 0) s_lastDailyDateVn = dailyDateKey;
            TriggerMaintenanceExit(now);
        }
    }

    private static void TriggerMaintenanceExit(long nowMs)
    {
        ClampSettings();
        s_noticeStartAtMs = 0L;
        s_noticeReceivedAtMs = 0L;

        int waitMin = reloginAfterMinutes.value;
        if (waitMin <= 0)
        {
            Application.Quit();
            return;
        }

        s_isWaitingMaintenance = true;
        s_reloginAtMs = nowMs + (long)waitMin * 60000L;
        s_suppressUntilMs = s_reloginAtMs + 10L * 60000L;

        try
        {
            if (AutoSkhModule.instance != null && AutoSkhModule.instance.isActive)
            {
                AutoSkhModule.instance.Stop(false);
            }
        }
        catch { }

        try { DialogWindow.instance.Close(); } catch { }
        try
        {
            ServerListScreen.isAutoLogin = false;
            ServerListScreen.waitToLogin = false;
            if (GameCanvas.instance != null)
            {
                GameCanvas.instance.doResetToLoginScr(GameCanvas.serverScr);
            }
            ServerListScreen.isAutoConect = false;
        }
        catch { }
    }

    public static void ResumeFromMaintenance(long nowMs)
    {
        s_isWaitingMaintenance = false;
        s_reloginAtMs = 0L;
        s_noticeStartAtMs = 0L;
        s_noticeReceivedAtMs = 0L;
        s_suppressUntilMs = nowMs + 10L * 60000L;
        ServerListScreen.isAutoConect = true;

        AutoController ac = AutoController.instance;
        if (ac != null && ac.coroutine_jpb != null)
        {
            // HkLoginCoroutine đang chạy nền sẽ tự nhận IsHoldingForMaintenance() == false trong <= 1s và login lại.
            return;
        }
        // Tab không bật AutoLogin -> tự nối lại máy chủ và bấm đăng nhập 1 lần.
        s_manualReloginUntilMs = nowMs + 35000L;
        s_lastManualKickMs = 0L;
        TickManualRelogin(nowMs);
    }

    private static void TickManualRelogin(long nowMs)
    {
        if (nowMs - s_lastManualKickMs < 1500L) return;
        s_lastManualKickMs = nowMs;
        if (GameCanvas.serverScr == null) return;
        Socks5Session sess = Socks5Session.GetInstance();
        if (sess == null || !sess.IsConnected())
        {
            try { GameCanvas.serverScr.switchToMe(); } catch { }
            return;
        }
        if (ServerListScreen.loadScreen)
        {
            try
            {
                GameCanvas.serverScr.perform(3, null);
                s_manualReloginUntilMs = 0L;
            }
            catch { }
        }
    }

    private static void GetBannerRect(out int bx, out int by, out int bw, out int bh)
    {
        bw = Math.Min(260, Math.Max(190, GameCanvas.w - 24));
        bh = 34;
        bx = (GameCanvas.w - bw) / 2;
        by = 8;
    }

    public static void HandleWaitingBannerInput()
    {
        if (!s_isWaitingMaintenance) return;
        if (!GameCanvas.isPointerClick || !GameCanvas.isPointerJustRelease) return;
        int bx, by, bw, bh;
        GetBannerRect(out bx, out by, out bw, out bh);
        if (GameCanvas.isPointer(bx, by, bw, bh))
        {
            GameCanvas.resetBg();
            ResumeFromMaintenance(TimeUtils.GetCurrentTimeMillis());
        }
    }

    public static void DrawWaitingBanner(mGraphics g)
    {
        if (!s_isWaitingMaintenance || g == null) return;
        long now = TimeUtils.GetCurrentTimeMillis();
        int remSec = GetRemainingWaitSeconds(now);
        int mm = remSec / 60;
        int ss = remSec % 60;

        int bx, by, bw, bh;
        GetBannerRect(out bx, out by, out bw, out bh);
        UiPalette p = GlassUiTheme.Current;
        GlassUiTheme.DrawClippedRect(g, bx, by, bw, bh, new Color(0.07f, 0.11f, 0.16f, 0.92f), p.Accent, 1.2f, 8f);
        string line1 = string.Concat("Tạm thoát bảo trì — Online lại sau ", mm.ToString("00"), ":", ss.ToString("00"));
        string line2 = "[ Bấm vào đây để vào lại ngay ]";
        mFont.tahoma_7b_yellow.drawString(g, line1, bx + bw / 2, by + 5, 2);
        mFont.tahoma_7_white.drawString(g, line2, bx + bw / 2, by + 18, 2);
    }

    // --- Lưu / Tải bền vững toàn bộ cài đặt AutoCloseModule + Theo Bảo Trì ---
    public static sbyte[] Serialize(AutoCloseModule m)
    {
        ClampSettings();
        DataOutputStream w = new DataOutputStream();
        try
        {
            w.WriteSByte(MagicA);
            w.WriteSByte(MagicB);
            w.WriteSByte(FormatVer);
            w.WriteBool(flagExitBeforeMaintenance.value);
            w.WriteInt(exitBeforeMinutes.value);
            w.WriteInt(reloginAfterMinutes.value);
            int flagCount = (m != null && m.conditionFlags != null) ? Math.Min(6, m.conditionFlags.Length) : 0;
            w.WriteSByte((sbyte)flagCount);
            for (int i = 0; i < flagCount; i++)
            {
                w.WriteBool(m.conditionFlags[i] != null && m.conditionFlags[i].value);
            }
            w.WriteLong(m != null && m.onlineTimeLimit != null ? m.onlineTimeLimit.value : 149000000L);
            w.WriteInt(m != null && m.disciplePowerThreshold != null ? m.disciplePowerThreshold.value : 180);
            w.WriteInt(m != null && m.hourMilestone != null ? m.hourMilestone.value : 3);
            w.WriteInt(m != null && m.minuteMilestone != null ? m.minuteMilestone.value : 20);
            w.WriteString(m != null ? m.BuildScheduleText() : string.Empty);
            return w.ToBytes();
        }
        finally { w.close(); }
    }

    public static bool Deserialize(sbyte[] data, AutoCloseModule m)
    {
        if (data == null || data.Length < 12) return false;
        DataInputStream r = new DataInputStream(data);
        try
        {
            if (r.ReadSByte() != MagicA || r.ReadSByte() != MagicB) return false;
            sbyte ver = r.ReadSByte();
            if (ver < 1) return false;
            flagExitBeforeMaintenance.value = r.ReadBool();
            exitBeforeMinutes.value = r.ReadInt();
            reloginAfterMinutes.value = r.ReadInt();
            ClampSettings();

            int flagCount = r.ReadSByte();
            for (int i = 0; i < flagCount; i++)
            {
                bool v = r.ReadBool();
                if (m != null && m.conditionFlags != null && i < m.conditionFlags.Length && m.conditionFlags[i] != null)
                {
                    m.conditionFlags[i].value = v;
                }
            }
            long petPow = r.ReadLong();
            int onlineMin = r.ReadInt();
            int hourMs = r.ReadInt();
            int minMs = r.ReadInt();
            string itemsTxt = r.ReadString();
            if (m != null)
            {
                if (m.onlineTimeLimit != null) m.onlineTimeLimit.value = petPow;
                if (m.disciplePowerThreshold != null) m.disciplePowerThreshold.value = onlineMin;
                if (m.hourMilestone != null) m.hourMilestone.value = hourMs;
                if (m.minuteMilestone != null) m.minuteMilestone.value = minMs;
                try { m.ParseSchedule(itemsTxt); } catch { }
                if (m.itemListInput != null) m.itemListInput.SetText(m.BuildScheduleText());
            }
            return true;
        }
        catch { return false; }
        finally { r.close(); }
    }

    public static void SaveToRms(AutoCloseModule m, bool perAccount)
    {
        sbyte[] payload = Serialize(m);
        string key = StorageKey;
        if (perAccount)
        {
            Char me = Char.GetChar();
            if (me != null && !string.IsNullOrEmpty(me.GetIdText()))
            {
                key = string.Concat(me.GetIdText(), "_", StorageKey);
            }
        }
        StorageUtil.WriteSBytes(key, payload);
        if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage(
                perAccount ? "Đã lưu cài đặt Tự Động Tắt Game / Bảo Trì cho tài khoản!" : "Đã lưu cài đặt Tự Động Tắt Game / Bảo Trì cho toàn bộ!",
                0);
        }
    }

    public static void LoadFromRms(AutoCloseModule m, bool forceGlobal)
    {
        sbyte[] raw = null;
        if (!forceGlobal)
        {
            Char me = Char.GetChar();
            if (me != null && !string.IsNullOrEmpty(me.GetIdText()))
            {
                raw = StorageUtil.ReadSBytes(string.Concat(me.GetIdText(), "_", StorageKey));
            }
        }
        if (raw == null)
        {
            raw = StorageUtil.ReadSBytes(StorageKey);
        }
        if (raw != null && Deserialize(raw, m) && m != null)
        {
            m.perform(1, null);
        }
    }
}
