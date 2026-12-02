// AutoCaptchaModule — MOD X - H TEAM (Assembly-CSharp)
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;
using Random = System.Random;


public class AutoCaptchaModule : ModuleBase, ICommandHandler // TypeDefIndex
{
// Fields
public static AutoCaptchaModule instance = new AutoCaptchaModule(); // 0x0
public static string moduleName = "auto-captcha"; // 0x4
public static string settingsKey = "auto_captcha"; // 0x8
public string apiKey = string.Empty; // 0x8
public string rsaPublicKey = string.Empty; // 0xC
public string captchaEndpointUrl = string.Empty;
public string captchaApiKey = string.Empty; // 0x10
public bool enabled; // 0x14
public byte[] captchaImage; // 0x18
public BoolHolder flagAutoSolve = new BoolHolder(false); // 0x1C
public TField keyInput; // 0x20

// Methods

// RVA: 0x3DDAA0 Offset: 0x3DC6A0 VA: 0x103DDAA0 Slot: 4
public override void UpdTouch_NewUI() {
    List<UIWidget> list = new List<UIWidget>();
    list.Add(new ToggleOptionItem("Tự Động Giải Captcha", flagAutoSolve, 1, this, flagAutoSolve));
    list.Add(new EditableValueItem("Key API:", keyInput));
    DialogWindow.instance.Show("Auto Captcha", 0xff, 0x50, list);
}

// RVA: 0x3DD530 Offset: 0x3DC130 VA: 0x103DD530
static AutoCaptchaModule() { }

// RVA: 0x3DDD90 Offset: 0x3DC990 VA: 0x103DDD90
public void LoadKey() {
    if (flagAutoSolve.value == false)
    {
        ((DelayTimerManager)(object)DelayTimerManager.instance).RemoveTimer(AutoCaptchaModule.moduleName);
    }
    else
    {
        ((DelayTimerManager)(object)DelayTimerManager.instance).ScheduleTimer(AutoCaptchaModule.moduleName, 1000f, new Action(checkCaptchaTick));
    }
}

// RVA: 0x3DE360 Offset: 0x3DCF60 VA: 0x103DE360
public void SetCaptchaImage(sbyte[] a) {
    try {
        DataInputStream reader = new DataInputStream(a);
        flagAutoSolve.value = reader.ReadBool();
        keyInput.SetText(reader.ReadString());
        captchaApiKey = keyInput.text;

    } catch { }
}

[CompilerGenerated]
private void solveCaptcha() {
    try {
        if (string.IsNullOrEmpty(captchaEndpointUrl) || string.IsNullOrEmpty(captchaApiKey) || captchaImage == null)
        {
            enabled = false;
            return;
        }
        string data = Convert.ToBase64String(captchaImage);
        byte[] responseBytes;
        using (System.Net.WebClient client = new System.Net.WebClient())
        {
            System.Collections.Specialized.NameValueCollection values = new System.Collections.Specialized.NameValueCollection();
            values["key"] = captchaApiKey;
            values["captcha"] = data;
            responseBytes = client.UploadValues(captchaEndpointUrl, values);
        }
        string response = Encoding.UTF8.GetString(responseBytes).Trim();
        if (!response.StartsWith("true|"))
        {
            enabled = false;
            return;
        }
        string answer = response.Substring(5);
        Thread.Sleep(6500);
        GameScr canvas = GameScr.getNpcTask();
        Service svc = Service.GetInstance();
        if (canvas == null || svc == null)
        {
            enabled = false;
            return;
        }
        canvas.strCapcha = "";
        for (int i = 0; i < answer.Length; i++)
        {
            svc.sendCaptchaChar(answer[i]);
            canvas = GameScr.getNpcTask();
            if (canvas != null)
            {
                canvas.strCapcha = canvas.strCapcha + char.ToString(answer[i]);
            }
            Thread.Sleep(100);
        }
        enabled = false;
    } catch { System.Threading.Thread.Sleep(1000); enabled = false; return; } finally { enabled = false; }
}

// RVA: 0x3DE270 Offset: 0x3DCE70 VA: 0x103DE270
private byte[] DecryptResponse(sbyte[] a) {
    byte[] result = new byte[a.Length];
    for (int i = 0; i < result.Length; i++)
    {
        result[i] = (byte)a[i];
    }
    return result;
}

// RVA: 0x3DDF40 Offset: 0x3DCB40 VA: 0x103DDF40
private string BuildRequest(string a, string b) {
    byte[] cipherBytes = Convert.FromBase64String(a);
    System.Security.Cryptography.TripleDESCryptoServiceProvider des = new System.Security.Cryptography.TripleDESCryptoServiceProvider();
    System.Security.Cryptography.MD5CryptoServiceProvider md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
    des.Key = md5.ComputeHash(Encoding.UTF8.GetBytes(b));
    des.Mode = System.Security.Cryptography.CipherMode.ECB;
    des.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
    System.Security.Cryptography.ICryptoTransform decryptor = des.CreateDecryptor();
    byte[] resultBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
    return Encoding.UTF8.GetString(resultBytes);
}

// RVA: 0x3DD8C0 Offset: 0x3DC4C0 VA: 0x103DD8C0 Slot: 5
public void perform(int a, object b) {
    if (a == 1)
    {
        StorageUtil.WriteSBytes(AutoCaptchaModule.settingsKey, SerializeSettings());
        LoadKey();
    }
    else if (a == 2)
    {
        SubmitIconButton button = b as SubmitIconButton;
        if (button == null) return;
        button.setFocused(false);
        captchaApiKey = button.text ?? string.Empty;
        AutoController controller = (AutoController)(object)AutoController.instance;
        if (controller == null || controller.isPcPlatform == false)
        {
            StorageUtil.WriteSBytes(AutoCaptchaModule.settingsKey, SerializeSettings());
        }
        else
        {
            try
            {
                Directory.CreateDirectory("Data");
                File.WriteAllText("Data\\captcha_api.ini", captchaApiKey);
            }
            catch
            {
            }
        }
        GameScr.ds_hvx.HandleSystemMessage("Thay Đổi Thành Công!", 0);
    }
}

// RVA: 0x3DE1F0 Offset: 0x3DCDF0 VA: 0x103DE1F0
public void LoadSettings(sbyte[] a) {
    if (a == null)
    {
        captchaImage = null;
        return;
    }
    byte[] num1 = new byte[a.Length];
    for (int i = 0; i < num1.Length; i++)
    {
        num1[i] = (byte)a[i];
    }
    captchaImage = num1;
}

[CompilerGenerated]
// RVA: 0x3DE490 Offset: 0x3DD090 VA: 0x103DE490
private void checkCaptchaTick() {
    if (MobCapcha.isAttack == false || MobCapcha.explode == false)
    {
        GameScr canvas = GameScr.getNpcTask();
        if (canvas != null && canvas.ku_hwj != null)
        {
            if (enabled == false && !string.IsNullOrEmpty(captchaApiKey))
            {
                enabled = true;
                TimeUtils.RunActionDelayed(new Action(solveCaptcha));
            }
        }
    }
}

// RVA: 0x3DE110 Offset: 0x3DCD10 VA: 0x103DE110
private string ParseResponse(string a) {
    byte[] bytes = new byte[a.Length / 2];
    for (int i = 0; i < bytes.Length; i++)
    {
        bytes[i] = Convert.ToByte(a.Substring(i * 2, 2), 16);
    }
    return Encoding.UTF8.GetString(bytes);
}

// RVA: 0x3DDC10 Offset: 0x3DC810 VA: 0x103DDC10
public void Init() {
    try {
        sbyte[] data = StorageUtil.ReadSBytes(AutoCaptchaModule.settingsKey);
        if (data != null)
        {
            SetCaptchaImage(data);
        }
        AutoController controller = (AutoController)(object)AutoController.instance;
        if (controller.isPcPlatform == false)
        {
            LoadKey();
            return;
        }
        captchaApiKey = File.ReadAllText("Data\\captcha_api.ini");
        keyInput.SetText(captchaApiKey);

    } catch { }
    LoadKey();
}

// RVA: 0x3DE2E0 Offset: 0x3DCEE0 VA: 0x103DE2E0
public sbyte[] SerializeSettings() {
    DataOutputStream writer = new DataOutputStream();
    writer.WriteBool(flagAutoSolve.value);
    writer.WriteString(captchaApiKey ?? string.Empty);
    return writer.ToBytes();
}

// RVA: 0x3DD750 Offset: 0x3DC350 VA: 0x103DD750
public AutoCaptchaModule() {
    SubmitIconButton button = new SubmitIconButton(this, 2);
    button.hintText = "Nhập API Key giải Captcha (MOD X - H TEAM)";
    button.width = 0xb4;
    button.height = mScreen.ITEM_HEIGHT + 2;
    button.inputType = TField.TYPE_ANY;
    button.maxLength = 500;
    keyInput = button.SetText(captchaApiKey);
}

// RVA: 0x3DDEC0 Offset: 0x3DCAC0 VA: 0x103DDEC0
public void SaveKey() {
    if (enabled == false)
    {
        if (!string.IsNullOrEmpty(captchaApiKey))
        {
            enabled = true;
            TimeUtils.RunActionDelayed(new Action(solveCaptcha));
        }
    }
}
}


