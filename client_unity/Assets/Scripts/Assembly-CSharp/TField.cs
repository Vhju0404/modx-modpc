// TextInputField — MOD X - H TEAM (ModX_Game).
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


public partial class TField : ICommandHandler // TypeDefIndex
{
// Fields
public bool isFocused; // 0x8
public bool isPassword; // 0x9
public int x; // 0xC
public int y; // 0x10
public int width; // 0x14
public int height; // 0x18
public static readonly int TYPE_ANY = 0; // 0x0
public static readonly int TYPE_NUMERIC; // 0x4
public static readonly int TYPE_PASSWORD; // 0x8
public static readonly int TYPE_DECIMAL; // 0xC
public string text = string.Empty; // 0x1C
public string displayText = string.Empty; // 0x20
public int maxLength = 500; // 0x24
public int inputType = TField.TYPE_ANY; // 0x28
public static TField instance; // 0x10
public string hintText = string.Empty; // 0x2C
public Command button_noc; // 0x30
public Command button_nod; // 0x34
public static Image image_noe; // 0x14
public bool showCaret; // 0x38
public int textWidth; // 0x3C
public bool textPasted; // 0x40
private TouchScreenKeyboard keyboard; // 0x44
protected int caretPos;
protected int selAnchor = -1;
protected int viewStart;
protected bool isDraggingSelect;
protected bool finishedDragThisFrame;
protected float lastClickTime;
protected int clickStreak;
protected int lastClickCharIdx = -1;
protected int lastActiveFrame = -1000;
public bool justCompletedMobileDone;
public bool justCanceledMobile;
protected string mobileEditStartText = string.Empty;

// Methods

// RVA: 0x3466E0 Offset: 0x3452E0 VA: 0x103466E0
public TField() {
    text = string.Empty;
    button_noc = new Command(mResources.DELETE, this, 1000, null);
}

// RVA: 0x347980 Offset: 0x346580 VA: 0x10347980
public void doChangeToTextBox() {
    if (text == null)
    {
        text = string.Empty;
    }
    ClampCaretAndSelection();
    mFont font = mFont.tahoma_8b;
    string logical = GetVisualSourceText();
    if (font == null)
    {
        displayText = logical;
        textWidth = 0;
        return;
    }
    int availW = Math.Max(24, width - 26);
    if (caretPos < viewStart)
    {
        viewStart = caretPos;
    }
    if (viewStart > logical.Length)
    {
        viewStart = logical.Length;
    }
    // Cuộn phải nếu con trỏ vượt quá độ rộng hiển thị
    while (viewStart < caretPos && font.GetTextWidth(logical.Substring(viewStart, caretPos - viewStart)) > availW)
    {
        viewStart++;
    }
    // Giữ tràn đẹp bên trái nếu còn khoảng trống sau khi xóa
    while (viewStart > 0 && font.GetTextWidth(logical.Substring(viewStart - 1)) <= availW)
    {
        viewStart--;
    }
    // Cắt chuỗi hiển thị tối đa vừa trong availW kể từ viewStart
    int visLen = logical.Length - viewStart;
    while (visLen > 0 && font.GetTextWidth(logical.Substring(viewStart, visLen)) > availW)
    {
        visLen--;
    }
    displayText = logical.Substring(viewStart, visLen);
    int caretInVis = Math.Max(0, Math.Min(caretPos - viewStart, displayText.Length));
    textWidth = MeasurePrefixWidth(font, displayText, caretInVis);
}

// RVA: 0x346820 Offset: 0x345420 VA: 0x10346820 Slot: 4
public void perform(int a, object b) {
    if (a == 1000)
    {
        if (!string.IsNullOrEmpty(text))
        {
            SetText(text.Substring(0, text.Length - 1));
        }
        if (keyboard != null)
        {
            keyboard.text = text;
        }
    }
}

// RVA: 0x347BD0 Offset: 0x3467D0 VA: 0x10347BD0
public void clearKeyWhenPutText(int a) {
  maxLength = a;
  return;
}

// RVA: 0x347020 Offset: 0x345C20 VA: 0x10347020
public void clearAllText() {
    SetText(string.Empty);
    setFocus(true);
    if (keyboard != null)
    {
        keyboard.text = string.Empty;
    }
}

// RVA: 0x346880 Offset: 0x345480 VA: 0x10346880 Slot: 5
public virtual void Paint(mGraphics a, bool b, int c, int d, int e, int f) {
    int num1;
    int num3;
  a.SetGray(0);
  if (b == false) {
    a.DrawImageClipAlt(TField.image_noe, 0, 0, 0x1d, 0x1b, 0, c, d, 0);
    a.DrawImageClipAlt(TField.image_noe, 0, 0x36, 0x1d, 0x1b, 0, e + -0x1d + c, d, 0);
    a.DrawImageClipAlt(TField.image_noe, 0, 0x1b, 0x1d, 0x1b, 0, c + -0x3a + e, d, 0);
    num3 = 0;
    num1 = (e + -0x3a) / 0x1d;
    if (0 < num1) {
      do {
        a.DrawImageClipAlt(TField.image_noe, 0, 0x1b, 0x1d, 0x1b, 0, num3 * 0x1d + c + 0x1d, d, 0);
        num3 = num3 + 1;
      } while (num3 < num1);
    }
  }
  else {
    a.DrawImageClipAlt(TField.image_noe, 0, 0x51, 0x1d, 0x1b, 0, c, d, 0);
    a.DrawImageClipAlt(TField.image_noe, 0, 0x87, 0x1d, 0x1b, 0, e + -0x1d + c, d, 0);
    a.DrawImageClipAlt(TField.image_noe, 0, 0x6c, 0x1d, 0x1b, 0, c + -0x3a + e, d, 0);
    num3 = 0;
    num1 = (e + -0x3a) / 0x1d;
    if (0 < num1) {
      do {
        a.DrawImageClipAlt(TField.image_noe, 0, 0x6c, 0x1d, 0x1b, 0, num3 * 0x1d + c + 0x1d, d, 0);
        num3 = num3 + 1;
      } while (num3 < num1);
      return;
    }
  }
  return;
}

// RVA: 0x347570 Offset: 0x346170 VA: 0x10347570
public void setFocused(bool a) {
    isFocused = a;
    if (a)
    {
        TField.instance = this;
        if (keyboard != null)
        {
            keyboard.text = TField.instance.text;
        }
    }
}

// RVA: 0x346DC0 Offset: 0x3459C0 VA: 0x10346DC0 Slot: 6
public virtual void clear() {
    if (finishedDragThisFrame)
    {
        finishedDragThisFrame = false;
        if (HasSelection())
        {
            isFocused = true;
            return;
        }
    }
    if (!Main.isPC && (Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 14 || Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 14))
    {
        return;
    }
    if (GameCanvas.isPointer(x - 0x14 + width, y, 0x28, height))
    {
        setDau();
        isFocused = true;
        return;
    }
    if (GameCanvas.isPointer(x, y, width - 0x14, height))
    {
        HandlePointerFocusAndSelect(GameCanvas.px);
        return;
    }
    setFocus(false);
    selAnchor = -1;
}

// RVA: 0x347870 Offset: 0x346470 VA: 0x10347870
public string GetText() {
  return text;
}

// RVA: 0x346AE0 Offset: 0x3456E0 VA: 0x10346AE0 Slot: 7
public virtual void DrawIcon(mGraphics a) {
    Paint(a, isFocused, x, y - 1, width, height + 5);
    int fontHeight = mFont.tahoma_8b.GetFontHeight();
    mFont font;
    string text_arg;
    if (string.IsNullOrEmpty(displayText) == false)
    {
        font = mFont.tahoma_8b;
        text_arg = displayText;
    }
    else
    {
        font = mFont.tahoma_7b_focus;
        text_arg = hintText;
    }
    DrawSelectionHighlight(a, (height - mScreen.ITEM_HEIGHT - 1) / 2 + y + 5, 0x10);
    font.drawString(a, text_arg, x + 5, y + 2 + (height - fontHeight) / 2, 0);
    if (isFocused && showCaret)
    {
        if (0xf < GameCanvas.gameTick % 0x1e)
        {
            a.SetGray(0x7a1125);
            a.FillRect(textWidth + x + 5, (height - mScreen.ITEM_HEIGHT - 1) / 2 + y + 5, 1, 0x10);
        }
        if (text != null && 0 < text.Length && GameCanvas.isTouch)
        {
            a.DrawImageSimple(GameCanvas.imgClear, x + width - 0xd, height / 2 + y + 3, mGraphics.VCENTER | mGraphics.HCENTER);
        }
    }
}

// RVA: 0x346FD0 Offset: 0x345BD0 VA: 0x10346FD0
public void clearAll() {
    if (!string.IsNullOrEmpty(text))
    {
        SetText(text.Substring(0, text.Length - 1));
    }
    if (keyboard != null)
    {
        keyboard.text = text;
    }
}

// RVA: 0x346610 Offset: 0x345210 VA: 0x10346610
static TField() {
    TYPE_ANY = 0;
    TYPE_NUMERIC = 1;
    TYPE_PASSWORD = 2;
    TYPE_DECIMAL = 3;
    image_noe = GameCanvas.LoadImage("/mainImage/myTexture2dtf.png");
}

// RVA: 0x346F40 Offset: 0x345B40 VA: 0x10346F40
public void setOffset() {
    button_noc = new Command(mResources.DELETE, this, 1000, null);
}

// RVA: 0x347BE0 Offset: 0x3467E0 VA: 0x10347BE0
public void keyPressedAny(int a) {
  inputType = a;
  maxLength = 500;
  return;
}

// RVA: 0x346ED0 Offset: 0x345AD0 VA: 0x10346ED0 Slot: 8
public virtual void setDau() {
    text = string.Empty;
    if (keyboard != null)
    {
        keyboard.text = string.Empty;
    }
    doChangeToTextBox();
}

protected virtual void OnMobileKeyboardDone() { }

// RVA: 0x347620 Offset: 0x346220 VA: 0x10347620
public void setFocus(bool a) {
    isFocused = a;
    if (a == false)
    {
        if (TField.instance == this)
        {
            TField.instance = null;
        }
        if (keyboard != null)
        {
            keyboard.active = false;
            keyboard = null;
        }
    }
    else
    {
        TField.instance = this;
    }
    if (Thread.CurrentThread.Name == Main.mainThreadName && TField.instance != null)
    {
        if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
        {
            return;
        }
        bool secure = inputType == TField.TYPE_PASSWORD || isPassword;
        TouchScreenKeyboardType keyboardType = TouchScreenKeyboardType.Default;
        if (inputType == TField.TYPE_NUMERIC)
        {
            keyboardType = TouchScreenKeyboardType.NumberPad;
        }
        else if (secure)
        {
            keyboardType = TouchScreenKeyboardType.ASCIICapable;
        }
        justCompletedMobileDone = false;
        justCanceledMobile = false;
        mobileEditStartText = TField.instance.text ?? string.Empty;
        keyboard = TouchScreenKeyboard.Open(TField.instance.text, keyboardType, false, false, secure, false, TField.instance.hintText);
    }

}

// Unity 2022.3: the mod's own form — static TouchScreenKeyboard.visible.
public static bool IsKeyboardVisible() {
    return TouchScreenKeyboard.visible;
}

// RVA: 0x347470 Offset: 0x346070 VA: 0x10347470
private void SetTextInternal(string a) {
    if (string.IsNullOrEmpty(a)) return;
    string clean = a.Replace("\r", "").Replace("\n", "");
    if (inputType == TField.TYPE_NUMERIC)
    {
        clean = Regex.Replace(clean, "[^0-9\\-]", "");
    }
    DeleteSelectionInternal();
    string cur = text ?? string.Empty;
    ClampCaretAndSelection();
    string next = string.Concat(cur.Substring(0, caretPos), clean, cur.Substring(caretPos));
    if (inputType == TField.TYPE_NUMERIC)
    {
        next = Regex.Replace(next, "(?!^)-|[^0-9\\-]", "");
    }
    if (maxLength > 0 && next.Length > maxLength)
    {
        next = next.Substring(0, maxLength);
    }
    int delta = next.Length - cur.Length;
    text = next;
    caretPos = Math.Max(0, Math.Min(text.Length, caretPos + Math.Max(0, delta)));
    selAnchor = -1;
    if (keyboard != null)
    {
        keyboard.text = text;
    }
    doChangeToTextBox();
}

// RVA: 0x347880 Offset: 0x346480 VA: 0x10347880
public void clearKeyboardText() {
    if (keyboard != null)
    {
        keyboard.text = string.Empty;
    }
}

// RVA: 0x3478D0 Offset: 0x3464D0 VA: 0x103478D0
public TField SetText(string a) {
    if (a != null)
    {
        text = a;
        caretPos = text.Length;
        selAnchor = -1;
        if (a == "" && keyboard != null)
        {
            keyboard.text = string.Empty;
        }
        doChangeToTextBox();
    }
    return this;
}

// RVA: 0x347090 Offset: 0x345C90 VA: 0x10347090
public bool keyPressed(int a) {
    if (isFocused == false || (a != 0x76 && a != 0x56) || (Input.GetKey((KeyCode)0x132) == false && Input.GetKey((KeyCode)0x131) == false))
    {
        if (Main.isPC == false)
        {
            return true;
        }
        if (isFocused == false)
        {
            return true;
        }
        if (Input.GetKey((KeyCode)0x132) || Input.GetKey((KeyCode)0x131))
        {
            return true;
        }
        if (Input.GetKeyDown((KeyCode)8) == false)
        {
            if (inputType == TField.TYPE_NUMERIC)
            {
                if ((a < 0x30 || 0x39 < a) && a != 0x2d)
                {
                    return false;
                }
                if (a == 0x2d && (caretPos > 0 || (text.Length > 0 && !HasSelection())))
                {
                    return false;
                }
            }
            if ((uint)(a - 0x20) > 0x5e)
            {
                return true;
            }
            if (!HasSelection() && maxLength <= text.Length)
            {
                return true;
            }
            DeleteSelectionInternal();
            string cur = text ?? string.Empty;
            ClampCaretAndSelection();
            string left = string.Concat(cur.Substring(0, caretPos), char.ToString((char)(a & 0xffff)));
            string right = cur.Substring(caretPos);
            left = VietnameseTelexConverter.ConvertTelex(left);
            string combined = string.Concat(left, right);
            if (maxLength > 0 && combined.Length > maxLength)
            {
                return true;
            }
            text = combined;
            caretPos = Math.Min(text.Length, left.Length);
            selAnchor = -1;
            if (keyboard != null) keyboard.text = text;
            doChangeToTextBox();
            return true;
        }
        if (!DeleteSelectionInternal() && caretPos > 0)
        {
            text = string.Concat(text.Substring(0, caretPos - 1), text.Substring(caretPos));
            caretPos--;
            if (keyboard != null) keyboard.text = text;
            doChangeToTextBox();
        }
        return true;
    }
    SetTextInternal(GUIUtility.systemCopyBuffer);
    textPasted = true;
    return true;
}

// RVA: 0x347390 Offset: 0x345F90 VA: 0x10347390
public void setPasswordTest() {
    showCaret = true;
    lastActiveFrame = Time.frameCount;
    if (isFocused)
    {
        TField.instance = this;
    }
    else if (TField.instance == this)
    {
        TField.instance = null;
    }
    if (isFocused && keyboard != null)
    {
        if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
        {
            TouchScreenKeyboard.Status st = keyboard.status;
            if (st != TouchScreenKeyboard.Status.Canceled)
            {
                string kbText = keyboard.text ?? string.Empty;
                if (maxLength > 0 && kbText.Length > maxLength)
                {
                    kbText = kbText.Substring(0, maxLength);
                }
                SetText(kbText);
            }
            if (st == TouchScreenKeyboard.Status.Done
                || st == TouchScreenKeyboard.Status.Canceled
                || st == TouchScreenKeyboard.Status.LostFocus)
            {
                keyboard = null;
                isFocused = false;
                if (TField.instance == this)
                {
                    TField.instance = null;
                }
                if (st == TouchScreenKeyboard.Status.Done)
                {
                    justCompletedMobileDone = true;
                    OnMobileKeyboardDone();
                }
                else if (st == TouchScreenKeyboard.Status.LostFocus)
                {
                    if (!string.Equals(text ?? string.Empty, mobileEditStartText ?? string.Empty, StringComparison.Ordinal))
                    {
                        OnMobileKeyboardDone();
                    }
                }
                else if (st == TouchScreenKeyboard.Status.Canceled)
                {
                    justCanceledMobile = true;
                }
            }
        }
    }
    UpdateMouseDragSelect(Math.Max(16, width - 0x14));
    if (GameCanvas.isPointerClick)
    {
        clear();
    }
    finishedDragThisFrame = false;
}
}


