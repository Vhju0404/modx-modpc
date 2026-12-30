// GuestAccountHelper — MOD X - H TEAM (ModX_Game).
// Nhận diện và điều phối đăng nhập tài khoản khách / User (User... không mật khẩu, type = 1, isLogin2 = true).
using System;

public static class GuestAccountHelper
{
    public static bool IsGuestUsername(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            return false;
        }
        string u = username.Trim();
        return u.Length > 4
            && u.IndexOf('@') < 0
            && u.StartsWith("user", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsGuestCredentials(string username, string password)
    {
        return string.IsNullOrEmpty(password) && IsGuestUsername(username);
    }

    public static bool IsAutoGuest(AutoController ac)
    {
        return ac != null
            && ac.coroutine_jpb != null
            && IsGuestCredentials(ac.username, ac.password);
    }

    // Xử lý đăng nhập tự động từ QLTK trong ServerListScreen.Login_New():
    // - Nếu là acc User (không mật khẩu): gửi trực tiếp type = 1 + isLogin2 = true, bỏ qua nhánh RMS acc/userAo.
    // - Nếu là acc thường nhưng RMS "acc" vừa bị tab Guest khác xóa sạch: vẫn gửi đúng acc thường (type = 0).
    public static bool TryAutoLogin(bool flagAcc, bool flagUser)
    {
        AutoController ac = AutoController.instance;
        if (ac == null || ac.coroutine_jpb == null || string.IsNullOrEmpty(ac.username))
        {
            return false;
        }
        bool isGuest = IsGuestCredentials(ac.username, ac.password);
        if (!isGuest && (flagAcc || flagUser || string.IsNullOrEmpty(ac.password)))
        {
            return false;
        }
        string cleanUser = ac.username.Trim();
        if (GameCanvas.loginScr != null)
        {
            GameCanvas.loginScr.isLogin2 = isGuest;
        }
        if (isGuest)
        {
            StorageUtil.WriteText("userAo" + ServerListScreen.ipSelect.ToString(), cleanUser);
        }
        Service.GetInstance().SendAccountData(
            cleanUser,
            isGuest ? string.Empty : ac.password,
            ServerConfig.text_hmo,
            (sbyte)(isGuest ? 1 : 0));
        StorageUtil.SaveValue(ServerListScreen.RMS_svselect, ServerListScreen.ipSelect);
        if (Socks5Session.isRunning)
        {
            GameCanvas.CloseDialog();
        }
        else
        {
            GameCanvas.startOK(
                string.Concat(mResources.maychutathoacmatsong, isGuest ? " [3]" : " [0]"),
                isGuest ? 8884 : 0x22B4,
                null);
        }
        if (ServerListScreen.serverNames_mwp != null
            && ServerListScreen.ipSelect >= 0
            && ServerListScreen.ipSelect < ServerListScreen.serverNames_mwp.Length)
        {
            LoginScr.serverName = ServerListScreen.serverNames_mwp[ServerListScreen.ipSelect];
        }
        GameCanvas.timeBreakLoading = mSystem.CurrentTimeMillis() + 30000;
        return true;
    }

    // Xử lý gói -102 (sub = 1) khi server yêu cầu gửi lại gói đăng nhập: giữ đúng type = 1 cho acc User.
    public static void HandleRelogin102()
    {
        AutoController ac = AutoController.instance;
        string rmsAcc = StorageUtil.ReadText("acc");
        string rmsPass = StorageUtil.ReadText("pass");
        bool isAutoGuest = IsAutoGuest(ac);
        bool isManualGuest = !isAutoGuest
            && (ac == null || ac.coroutine_jpb == null)
            && IsGuestCredentials(rmsAcc, rmsPass);
        bool isGuest = isAutoGuest || isManualGuest;
        if (GameCanvas.loginScr != null)
        {
            GameCanvas.loginScr.isLogin2 = isGuest;
        }
        string acc = isAutoGuest ? ac.username.Trim() : rmsAcc;
        string pass = isGuest ? string.Empty : rmsPass;
        ((Service)(object)Service.GetInstance()).SendAccountData(
            acc,
            pass,
            ServerConfig.text_hmo,
            (sbyte)(isGuest ? 1 : 0));
        LoginScr.isLoggingIn = true;
    }
}
