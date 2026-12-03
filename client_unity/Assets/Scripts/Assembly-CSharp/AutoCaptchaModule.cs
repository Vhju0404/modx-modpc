// AutoCaptchaModule — MOD X - H TEAM (Assembly-CSharp)
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

public class AutoCaptchaModule : ModuleBase, ICommandHandler
{
    private const string KeyIniPath = "Data\\captcha_api.ini";
    private const string UrlIniPath = "Data\\captcha_url.ini";
    private const string AutoIniPath = "Data\\captcha_auto.ini";
    private const string DefaultCaptchaEndpointUrl = "https://antibug.online/api/solve-text";
    private const int HttpTimeoutMs = 15000;
    private const long RetryCooldownMs = 4000L;

    public static AutoCaptchaModule instance = new AutoCaptchaModule();
    public static string moduleName = "auto-captcha";
    public static string settingsKey = "auto_captcha";

    public string apiKey = string.Empty;
    public string captchaEndpointUrl = string.Empty;
    public string captchaApiKey = string.Empty;
    public bool enabled;
    public byte[] captchaImage;
    public BoolHolder flagAutoSolve = new BoolHolder(false);
    public TField keyInput;
    public TField urlInput;

    private long lastAttemptMs;

    private sealed class TimeoutWebClient : WebClient
    {
        private readonly int timeoutMs;

        public TimeoutWebClient(int timeoutMs)
        {
            this.timeoutMs = timeoutMs;
        }

        protected override WebRequest GetWebRequest(Uri address)
        {
            WebRequest req = base.GetWebRequest(address);
            if (req != null)
            {
                req.Timeout = timeoutMs;
            }
            return req;
        }
    }

    static AutoCaptchaModule() { }

    public AutoCaptchaModule()
    {
        SubmitIconButton urlBtn = new SubmitIconButton(this, 3);
        urlBtn.hintText = "URL API giải Captcha (vd: http://IP:8000/api/solve-text)";
        urlBtn.width = 0xb4;
        urlBtn.height = mScreen.ITEM_HEIGHT + 2;
        urlBtn.inputType = TField.TYPE_ANY;
        urlBtn.maxLength = 500;
        urlInput = urlBtn.SetText(captchaEndpointUrl);

        SubmitIconButton keyBtn = new SubmitIconButton(this, 2);
        keyBtn.hintText = "API Key giải Captcha (ab_...)";
        keyBtn.width = 0xb4;
        keyBtn.height = mScreen.ITEM_HEIGHT + 2;
        keyBtn.inputType = TField.TYPE_ANY;
        keyBtn.maxLength = 500;
        keyInput = keyBtn.SetText(captchaApiKey);
    }

    public override void UpdTouch_NewUI()
    {
        RefreshFieldsFromDisk(false);
        List<UIWidget> list = new List<UIWidget>();
        list.Add(new ToggleOptionItem("Tự Động Giải Captcha", flagAutoSolve, 1, this, flagAutoSolve));
        list.Add(new EditableValueItem("URL API:", urlInput));
        list.Add(new EditableValueItem("Key API:", keyInput));
        DialogWindow.instance.Show("Auto Captcha", 0xff, 0x78, list);
    }

    public void LoadKey()
    {
        if (DelayTimerManager.instance == null)
        {
            return;
        }
        if (flagAutoSolve.value == false)
        {
            DelayTimerManager.instance.RemoveTimer(AutoCaptchaModule.moduleName);
        }
        else
        {
            DelayTimerManager.instance.ScheduleTimer(AutoCaptchaModule.moduleName, 1000f, new Action(checkCaptchaTick));
        }
    }

    public void Init()
    {
        try
        {
            sbyte[] data = StorageUtil.ReadSBytes(AutoCaptchaModule.settingsKey);
            if (data != null)
            {
                SetCaptchaImage(data);
            }
            ReloadFromDisk();
        }
        catch { }
    }

    public void ReloadFromDisk()
    {
        RefreshFieldsFromDisk(true);
        LoadKey();
    }

    private void RefreshFieldsFromDisk(bool applyAutoFlag)
    {
        try
        {
            AutoController controller = (AutoController)(object)AutoController.instance;
            if (controller != null && controller.isPcPlatform == false)
            {
                return;
            }
            string rawUrl = CrossProcessFileIo.ReadTextSafe(UrlIniPath);
            if (rawUrl != null)
            {
                captchaEndpointUrl = rawUrl.Trim();
            }
            string rawKey = CrossProcessFileIo.ReadTextSafe(KeyIniPath);
            if (rawKey != null)
            {
                captchaApiKey = rawKey.Trim();
            }
            if (applyAutoFlag)
            {
                string rawAuto = CrossProcessFileIo.ReadTextSafe(AutoIniPath);
                if (rawAuto != null)
                {
                    string trimmedAuto = rawAuto.Trim();
                    if (trimmedAuto == "1" || string.Equals(trimmedAuto, "true", StringComparison.OrdinalIgnoreCase))
                    {
                        flagAutoSolve.value = true;
                    }
                    else if (trimmedAuto == "0" || string.Equals(trimmedAuto, "false", StringComparison.OrdinalIgnoreCase))
                    {
                        flagAutoSolve.value = false;
                    }
                }
            }
            if (urlInput != null)
            {
                urlInput.SetText(captchaEndpointUrl ?? string.Empty);
            }
            if (keyInput != null)
            {
                keyInput.SetText(captchaApiKey ?? string.Empty);
            }
        }
        catch { }
    }

    public void SetCaptchaImage(sbyte[] a)
    {
        try
        {
            DataInputStream reader = new DataInputStream(a);
            flagAutoSolve.value = reader.ReadBool();
            string savedKey = reader.ReadString() ?? string.Empty;
            captchaApiKey = savedKey.Trim();
            if (keyInput != null)
            {
                keyInput.SetText(captchaApiKey);
            }
            try
            {
                string savedUrl = reader.ReadString() ?? string.Empty;
                if (!string.IsNullOrEmpty(savedUrl))
                {
                    captchaEndpointUrl = savedUrl.Trim();
                    if (urlInput != null)
                    {
                        urlInput.SetText(captchaEndpointUrl);
                    }
                }
            }
            catch { }
        }
        catch { }
    }

    public sbyte[] SerializeSettings()
    {
        DataOutputStream writer = new DataOutputStream();
        writer.WriteBool(flagAutoSolve.value);
        writer.WriteString(captchaApiKey ?? string.Empty);
        writer.WriteString(captchaEndpointUrl ?? string.Empty);
        return writer.ToBytes();
    }

    public void LoadSettings(sbyte[] a)
    {
        if (a == null || a.Length == 0)
        {
            captchaImage = null;
            return;
        }
        byte[] bytes = new byte[a.Length];
        for (int i = 0; i < bytes.Length; i++)
        {
            bytes[i] = (byte)a[i];
        }
        captchaImage = bytes;
        lastAttemptMs = 0L;
    }

    public void perform(int a, object b)
    {
        AutoController controller = (AutoController)(object)AutoController.instance;
        bool isPc = controller == null || controller.isPcPlatform;

        if (a == 1)
        {
            StorageUtil.WriteSBytes(AutoCaptchaModule.settingsKey, SerializeSettings());
            if (isPc)
            {
                CrossProcessFileIo.WriteTextAtomic(AutoIniPath, flagAutoSolve.value ? "1" : "0");
            }
            LoadKey();
        }
        else if (a == 2)
        {
            SubmitIconButton button = b as SubmitIconButton;
            if (button == null) return;
            button.setFocused(false);
            captchaApiKey = (button.text ?? string.Empty).Trim();
            StorageUtil.WriteSBytes(AutoCaptchaModule.settingsKey, SerializeSettings());
            if (isPc)
            {
                CrossProcessFileIo.WriteTextAtomic(KeyIniPath, captchaApiKey);
            }
            NotifyGame("Đã lưu API Key Captcha!");
        }
        else if (a == 3)
        {
            SubmitIconButton button = b as SubmitIconButton;
            if (button == null) return;
            button.setFocused(false);
            captchaEndpointUrl = (button.text ?? string.Empty).Trim();
            StorageUtil.WriteSBytes(AutoCaptchaModule.settingsKey, SerializeSettings());
            if (isPc)
            {
                CrossProcessFileIo.WriteTextAtomic(UrlIniPath, captchaEndpointUrl);
            }
            NotifyGame("Đã lưu URL API Captcha!");
        }
    }

    private string EffectiveEndpointUrl()
    {
        string url = (captchaEndpointUrl ?? string.Empty).Trim();
        return string.IsNullOrEmpty(url) ? DefaultCaptchaEndpointUrl : url;
    }

    private void checkCaptchaTick()
    {
        if (enabled || MobCapcha.explode)
        {
            return;
        }
        GameScr canvas = GameScr.getNpcTask();
        if (canvas == null || canvas.ku_hwj == null || captchaImage == null)
        {
            return;
        }
        long now = TimeUtils.GetCurrentTimeMillis();
        if (lastAttemptMs > 0L && now - lastAttemptMs < RetryCooldownMs)
        {
            return;
        }
        RefreshFieldsFromDisk(false);
        if (string.IsNullOrEmpty(EffectiveEndpointUrl()))
        {
            return;
        }
        enabled = true;
        lastAttemptMs = now;
        TimeUtils.RunActionDelayed(new Action(solveCaptcha));
    }

    public void SaveKey()
    {
        if (enabled)
        {
            return;
        }
        RefreshFieldsFromDisk(false);
        if (!string.IsNullOrEmpty(EffectiveEndpointUrl()) && captchaImage != null)
        {
            enabled = true;
            lastAttemptMs = TimeUtils.GetCurrentTimeMillis();
            TimeUtils.RunActionDelayed(new Action(solveCaptcha));
        }
    }

    private static bool IsValidHttpUrl(string raw)
    {
        Uri uri;
        if (string.IsNullOrEmpty(raw) || !Uri.TryCreate(raw, UriKind.Absolute, out uri))
        {
            return false;
        }
        return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
    }

    private static string ParseCaptchaAnswer(string raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return string.Empty;
        }
        string trimmed = raw.Trim();
        if (trimmed.StartsWith("false|", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("ERROR_", StringComparison.OrdinalIgnoreCase))
        {
            return string.Empty;
        }
        string extracted = string.Empty;
        if (trimmed.StartsWith("true|", StringComparison.OrdinalIgnoreCase))
        {
            extracted = trimmed.Substring(5).Trim();
        }
        else if (trimmed.StartsWith("OK|", StringComparison.OrdinalIgnoreCase))
        {
            extracted = trimmed.Substring(3).Trim();
        }
        else if (trimmed.StartsWith("{"))
        {
            if (Regex.IsMatch(trimmed, "\"(?:ok|success)\"\\s*:\\s*false", RegexOptions.IgnoreCase))
            {
                return string.Empty;
            }
            string[] keys = new string[] { "captcha", "text", "data", "result" };
            for (int i = 0; i < keys.Length; i++)
            {
                Match m = Regex.Match(trimmed, "\"" + keys[i] + "\"\\s*:\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
                if (m.Success)
                {
                    extracted = m.Groups[1].Value.Trim();
                    break;
                }
            }
        }
        else
        {
            extracted = trimmed;
        }
        string clean = Regex.Replace(extracted, "[^0-9A-Za-z]", string.Empty);
        if (clean.Length < 4 || clean.Length > 10)
        {
            return string.Empty;
        }
        return clean;
    }

    private static void NotifyGame(string msg)
    {
        if (string.IsNullOrEmpty(msg)) return;
        if (MainThreadDispatcher.instance != null)
        {
            MainThreadDispatcher.instance.Enqueue(delegate
            {
                if (GameScr.ds_hvx != null)
                {
                    GameScr.ds_hvx.HandleSystemMessage(msg, 0);
                }
            });
        }
        else if (GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage(msg, 0);
        }
    }

    private void solveCaptcha()
    {
        try
        {
            string url = EffectiveEndpointUrl();
            string key = (captchaApiKey ?? string.Empty).Trim();
            byte[] imgBytes = captchaImage;
            if (!IsValidHttpUrl(url) || imgBytes == null || imgBytes.Length == 0)
            {
                return;
            }

            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
            }
            catch { }

            string b64 = Convert.ToBase64String(imgBytes);
            byte[] responseBytes;
            using (TimeoutWebClient client = new TimeoutWebClient(HttpTimeoutMs))
            {
                if (!string.IsNullOrEmpty(key))
                {
                    client.Headers["X-API-Key"] = key;
                }
                NameValueCollection values = new NameValueCollection();
                if (!string.IsNullOrEmpty(key))
                {
                    values["key"] = key;
                }
                values["captcha"] = b64;
                values["image"] = b64;
                responseBytes = client.UploadValues(url, "POST", values);
            }

            string response = Encoding.UTF8.GetString(responseBytes).Trim();
            string answer = ParseCaptchaAnswer(response);
            if (string.IsNullOrEmpty(answer))
            {
                Thread.Sleep(1500);
                return;
            }

            // Chờ nhịp ngắn tự nhiên trước khi nhập ký tự, hủy ngay nếu captcha đã biến mất
            for (int wait = 0; wait < 6; wait++)
            {
                GameScr checkCanvas = GameScr.getNpcTask();
                if (checkCanvas == null || checkCanvas.ku_hwj == null || MobCapcha.explode)
                {
                    return;
                }
                Thread.Sleep(250);
            }

            if (MainThreadDispatcher.instance != null)
            {
                MainThreadDispatcher.instance.Enqueue(delegate
                {
                    GameScr c0 = GameScr.getNpcTask();
                    if (c0 != null) c0.strCapcha = string.Empty;
                });
            }

            for (int i = 0; i < answer.Length; i++)
            {
                GameScr cur = GameScr.getNpcTask();
                if (cur == null || cur.ku_hwj == null || MobCapcha.explode)
                {
                    return;
                }
                char ch = answer[i];
                if (MainThreadDispatcher.instance != null)
                {
                    MainThreadDispatcher.instance.Enqueue(delegate
                    {
                        GameScr c = GameScr.getNpcTask();
                        Service s = Service.GetInstance();
                        if (c == null || c.ku_hwj == null || s == null || MobCapcha.explode) return;
                        s.sendCaptchaChar(ch);
                        c.strCapcha = (c.strCapcha ?? string.Empty) + char.ToString(ch);
                    });
                }
                else
                {
                    Service s = Service.GetInstance();
                    if (s == null) return;
                    s.sendCaptchaChar(ch);
                    cur.strCapcha = (cur.strCapcha ?? string.Empty) + char.ToString(ch);
                }
                Thread.Sleep(200);
            }
            Thread.Sleep(1500);
        }
        catch
        {
            Thread.Sleep(1500);
        }
        finally
        {
            enabled = false;
        }
    }
}
