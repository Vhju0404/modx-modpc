// MobileProxySettingsModule — MOD X - H TEAM (ModX_Game).
// Quản lý Proxy trực tiếp trong game cho bản Android (không cần QLTK PC):
// hỗ trợ HTTP / SOCKS5 / Sticky (-session-), Fail-Closed, Check Live/Die + Xem Exit IP & Đổi IP trực tiếp.
using System;
using System.Collections.Generic;
using System.Threading;

public sealed class MobileProxySettingsModule : ModuleBase, ICommandHandler
{
    public static readonly MobileProxySettingsModule instance = new MobileProxySettingsModule();

    private const string KeyProxyRaw = "modx_android_proxy_raw";
    private const string KeyProxyOn = "modx_android_proxy_on";

    public readonly BoolHolder flagEnabled = new BoolHolder(false);
    public TField proxyInput;
    private bool loaded;
    private volatile bool probing;
    private string lastProbeStatus = "Chưa kiểm tra";

    public MobileProxySettingsModule()
    {
        SubmitIconButton inp = new SubmitIconButton(this, 2);
        inp.width = 165;
        inp.height = mScreen.ITEM_HEIGHT + 2;
        inp.hintText = "socks5://u:p@h:p hoặc h:p:u:p";
        inp.maxLength = 220;
        proxyInput = inp;
    }

    public void LoadSavedOnStartup()
    {
        if (loaded) return;
        loaded = true;
        try
        {
            string savedRaw = StorageUtil.ReadText(KeyProxyRaw) ?? string.Empty;
            int onVal = StorageUtil.ReadInt(KeyProxyOn);
            flagEnabled.value = onVal == 1;
            proxyInput.SetText(savedRaw.Trim());
            if (flagEnabled.value && !string.IsNullOrEmpty(savedRaw.Trim()) && AutoController.instance != null)
            {
                string msg;
                ProxyTunnelHelper.ApplyLiveProxy(AutoController.instance, savedRaw.Trim(), out msg);
                lastProbeStatus = msg;
            }
        }
        catch
        {
        }
    }

    private void SaveToDisk()
    {
        try
        {
            string raw = proxyInput != null ? (proxyInput.text ?? string.Empty).Trim() : string.Empty;
            StorageUtil.WriteText(KeyProxyRaw, raw);
            StorageUtil.SaveValue(KeyProxyOn, flagEnabled.value ? 1 : 0);
        }
        catch
        {
        }
    }

    private static void Notify(string msg)
    {
        if (string.IsNullOrEmpty(msg)) return;
        try
        {
            if (GameScr.ds_hvx != null)
            {
                GameScr.ds_hvx.HandleSystemMessage(msg, 0);
                return;
            }
        }
        catch
        {
        }
        try { GameCanvas.ShowInfo(msg); } catch { }
    }

    private void ApplyCurrentProxy(bool notifyUser)
    {
        SaveToDisk();
        AutoController ac = AutoController.instance;
        if (ac == null) return;
        string raw = proxyInput != null ? (proxyInput.text ?? string.Empty).Trim() : string.Empty;
        if (!flagEnabled.value || string.IsNullOrEmpty(raw))
        {
            string clearMsg;
            ProxyTunnelHelper.ApplyLiveProxy(ac, string.Empty, out clearMsg);
            lastProbeStatus = "Đang dùng mạng gốc (không Proxy)";
            if (notifyUser) Notify(lastProbeStatus);
            return;
        }
        string applyMsg;
        bool ok = ProxyTunnelHelper.ApplyLiveProxy(ac, raw, out applyMsg);
        lastProbeStatus = applyMsg;
        if (notifyUser)
        {
            Notify(ok ? ("Đã áp dụng Proxy: " + applyMsg) : ("Proxy lỗi: " + applyMsg));
        }
    }

    private void StartAsyncProbe()
    {
        if (probing)
        {
            Notify("Đang kiểm tra Proxy, chờ vài giây...");
            return;
        }
        string raw = proxyInput != null ? (proxyInput.text ?? string.Empty).Trim() : string.Empty;
        if (string.IsNullOrEmpty(raw))
        {
            Notify("Chưa nhập chuỗi Proxy!");
            return;
        }
        ProxyInfo p = new ProxyInfo(raw);
        if (!p.isValid)
        {
            lastProbeStatus = "Sai định dạng Proxy!";
            Notify(lastProbeStatus);
            return;
        }
        probing = true;
        lastProbeStatus = "Đang kiểm tra Live/Die...";
        Notify("Đang kiểm tra Proxy " + p.value + ":" + p.number + "...");
        ThreadPool.QueueUserWorkItem(delegate
        {
            string resultMsg;
            try
            {
                long t0 = TimeUtils.GetCurrentTimeMillis();
                string ip = ProxyTunnelHelper.FetchExitIpThroughProxy(p);
                long ms = Math.Max(1L, TimeUtils.GetCurrentTimeMillis() - t0);
                if (!string.IsNullOrEmpty(ip))
                {
                    resultMsg = "LIVE (" + ms + "ms) · Exit IP: " + ip;
                }
                else
                {
                    resultMsg = "DIE — không nối được qua " + p.value + ":" + p.number;
                }
            }
            catch (Exception ex)
            {
                resultMsg = "Lỗi kiểm tra: " + ex.Message;
            }
            finally
            {
                probing = false;
            }
            lastProbeStatus = resultMsg;
            MainThreadDispatcher.instance.Enqueue(delegate
            {
                Notify("Proxy: " + resultMsg);
                RefreshDialogIfOpen();
            });
        });
    }

    private void RotateStickyNow()
    {
        string raw = proxyInput != null ? (proxyInput.text ?? string.Empty).Trim() : string.Empty;
        if (string.IsNullOrEmpty(raw))
        {
            Notify("Chưa nhập chuỗi Proxy!");
            return;
        }
        ProxyInfo cur = new ProxyInfo(raw);
        ProxyInfo rotated;
        if (!cur.isValid || !ProxyTunnelHelper.TryRotateStickyProxy(cur, out rotated))
        {
            Notify("Proxy không có mẫu -session- / _session_ để đổi IP!");
            return;
        }
        string canon = ProxyTunnelHelper.BuildCanonical(rotated);
        proxyInput.SetText(canon);
        flagEnabled.value = true;
        ApplyCurrentProxy(false);
        Notify("Đã đổi session Proxy mới! Đang dò IP...");
        StartAsyncProbe();
    }

    public override void UpdTouch_NewUI()
    {
        LoadSavedOnStartup();
        string curIp = ProxyTunnelHelper.GetCurrentExitIp();
        string statusLine = !string.IsNullOrEmpty(curIp)
            ? ("Exit IP: " + curIp + " · " + lastProbeStatus)
            : lastProbeStatus;

        List<UIWidget> list = new List<UIWidget>();
        list.Add(new ToggleOptionItem("Bật Proxy (Fail-Closed)", flagEnabled, 1, this, flagEnabled));
        list.Add(new EditableValueItem("Proxy:", proxyInput));
        list.Add(new SectionHeaderItem(statusLine));
        list.Add(new ModuleCommandItem("Lưu & Áp Dụng Proxy", this, 3));
        list.Add(new ModuleCommandItem("Kiểm Tra Live / Die & Xem IP", this, 4));
        list.Add(new ModuleCommandItem("Đổi IP Mới (Xoay Session)", this, 5));
        list.Add(new ModuleCommandItem("Tắt & Xóa Proxy (Mạng Gốc)", this, 6));
        DialogWindow.instance.Show("Cài Đặt Proxy (Android)", 292, 214, list);
    }

    private void RefreshDialogIfOpen()
    {
        if (DialogWindow.instance != null && DialogWindow.instance.isShown
            && DialogWindow.instance.title == "Cài Đặt Proxy (Android)")
        {
            UpdTouch_NewUI();
        }
    }

    public void perform(int a, object b)
    {
        if (a == 1)
        {
            ApplyCurrentProxy(true);
            RefreshDialogIfOpen();
        }
        else if (a == 2)
        {
            SubmitIconButton btn = b as SubmitIconButton;
            if (btn != null) btn.setFocused(false);
            SaveToDisk();
            if (flagEnabled.value)
            {
                ApplyCurrentProxy(true);
            }
            else
            {
                lastProbeStatus = "Đã lưu chuỗi Proxy (bật công tắc để kích hoạt)";
                Notify(lastProbeStatus);
            }
            RefreshDialogIfOpen();
        }
        else if (a == 3)
        {
            flagEnabled.value = true;
            ApplyCurrentProxy(true);
            RefreshDialogIfOpen();
        }
        else if (a == 4)
        {
            StartAsyncProbe();
            RefreshDialogIfOpen();
        }
        else if (a == 5)
        {
            RotateStickyNow();
            RefreshDialogIfOpen();
        }
        else if (a == 6)
        {
            flagEnabled.value = false;
            if (proxyInput != null) proxyInput.SetText(string.Empty);
            ApplyCurrentProxy(true);
            RefreshDialogIfOpen();
        }
    }
}
