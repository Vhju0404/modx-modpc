// TField.Editing — MOD X - H TEAM (ModX_Game).
// Hỗ trợ chỉnh sửa văn bản chuẩn desktop trong mọi ô nhập liệu game:
// đặt con trỏ theo vị trí click, bôi đen bằng chuột/double-click/Shift+mũi tên,
// ←/→/Home/End/Backspace/Delete (lặp phím mượt), Ctrl+A/C/X/V, cuộn ngang theo con trỏ.
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class TField
{
    public bool IsDraggingSelect { get { return isDraggingSelect; } }

    public void MarkActiveForTests(int frame)
    {
        lastActiveFrame = frame;
    }

    public static bool IsFieldActiveInUi(TField tf, int currentFrame)
    {
        if (tf == null || !tf.isFocused) return false;
        if (currentFrame > 0 && (currentFrame - tf.lastActiveFrame) > 2)
        {
            return false;
        }
        return true;
    }

    private static bool WidgetOwnsField(UIWidget w, TField tf)
    {
        if (w == null || tf == null) return false;
        if (w is EditableValueItem && ((EditableValueItem)w).inputHelper == tf) return true;
        if (w is IntValueItem && ((IntValueItem)w).inputHelper == tf) return true;
        if (w is LongValueItem && ((LongValueItem)w).inputHelper == tf) return true;
        if (w is FloatValueItem && ((FloatValueItem)w).inputHelper == tf) return true;
        if (w.children != null)
        {
            for (int i = 0; i < w.children.Length; i++)
            {
                if (WidgetOwnsField(w.children[i], tf)) return true;
            }
        }
        return false;
    }

    public static TField ResolveActiveFocusedField()
    {
        TField tf = TField.instance;
        if (tf == null) return null;
        if (!tf.isFocused)
        {
            TField.instance = null;
            return null;
        }
        // Kiểm tra cứng container đang thực sự mở trên màn hình để không bao giờ kẹt focus sau khi đóng bảng
        bool ownedByVisibleUi = false;
        if (DialogWindow.instance != null && DialogWindow.instance.isShown)
        {
            List<UIWidget> items = DialogWindow.instance.items;
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (WidgetOwnsField(items[i], tf)) { ownedByVisibleUi = true; break; }
                }
            }
        }
        if (!ownedByVisibleUi && GameDialog.instance != null && GameDialog.instance.isVisible && GameDialog.instance.buttons != null)
        {
            for (int i = 0; i < GameDialog.instance.buttons.Length; i++)
            {
                if (GameDialog.instance.buttons[i] == tf) { ownedByVisibleUi = true; break; }
            }
        }
        if (!ownedByVisibleUi && GameCanvas.currentDialog != null && GameCanvas.currentDialog == GameCanvas.inputDlg && GameCanvas.inputDlg != null && GameCanvas.inputDlg.tfInput == tf)
        {
            ownedByVisibleUi = true;
        }
        if (!ownedByVisibleUi && ChatTextField.Instance() != null && ChatTextField.Instance().isShow && ChatTextField.Instance().tfChat == tf)
        {
            ownedByVisibleUi = true;
        }
        if (!ownedByVisibleUi && AutoController.instance != null && AutoController.instance.bh_jon != null && AutoController.instance.bh_jon.isShow && AutoController.instance.bh_jon.tfChat == tf)
        {
            ownedByVisibleUi = true;
        }
        if (!ownedByVisibleUi && GameCanvas.panel != null && GameCanvas.panel.isShow && GameCanvas.panel.chatTField != null && GameCanvas.panel.chatTField.isShow && GameCanvas.panel.chatTField.tfChat == tf)
        {
            ownedByVisibleUi = true;
        }
        if (!ownedByVisibleUi && GameCanvas.panel2 != null && GameCanvas.panel2.isShow && GameCanvas.panel2.chatTField != null && GameCanvas.panel2.chatTField.isShow && GameCanvas.panel2.chatTField.tfChat == tf)
        {
            ownedByVisibleUi = true;
        }
        if (!ownedByVisibleUi && (GameCanvas.currentScreen is LoginScr || GameCanvas.currentScreen is CreateCharScr || GameCanvas.currentScreen is RegisterScreen || GameCanvas.currentScreen is MoneyCharge))
        {
            ownedByVisibleUi = IsFieldActiveInUi(tf, Time.frameCount);
        }
        if (!ownedByVisibleUi)
        {
            tf.isFocused = false;
            tf.selAnchor = -1;
            tf.isDraggingSelect = false;
            TField.instance = null;
            return null;
        }
        return tf;
    }

    protected string GetVisualSourceText()
    {
        string s = text ?? string.Empty;
        if (inputType == TField.TYPE_PASSWORD || isPassword)
        {
            return new string('*', s.Length);
        }
        return s;
    }

    protected static int MeasurePrefixWidth(mFont font, string s, int len)
    {
        if (font == null || string.IsNullOrEmpty(s) || len <= 0) return 0;
        if (len > s.Length) len = s.Length;
        string sub = s.Substring(0, len);
        int w = font.GetTextWidth(string.Concat(sub, "a")) - font.GetTextWidth("a");
        return w > 0 ? w : 0;
    }

    protected void ClampCaretAndSelection()
    {
        int len = text != null ? text.Length : 0;
        if (caretPos < 0) caretPos = 0;
        if (caretPos > len) caretPos = len;
        if (selAnchor >= 0)
        {
            if (selAnchor > len) selAnchor = len;
            if (selAnchor == caretPos) selAnchor = -1;
        }
    }

    public bool HasSelection()
    {
        ClampCaretAndSelection();
        return selAnchor >= 0 && selAnchor != caretPos;
    }

    public void GetSelectionRange(out int start, out int end)
    {
        ClampCaretAndSelection();
        if (selAnchor < 0 || selAnchor == caretPos)
        {
            start = caretPos;
            end = caretPos;
            return;
        }
        start = selAnchor < caretPos ? selAnchor : caretPos;
        end = selAnchor < caretPos ? caretPos : selAnchor;
    }

    public void SelectAll()
    {
        if (text == null) text = string.Empty;
        selAnchor = text.Length > 0 ? 0 : -1;
        caretPos = text.Length;
        doChangeToTextBox();
    }

    protected bool DeleteSelectionInternal()
    {
        int s, e;
        GetSelectionRange(out s, out e);
        if (s == e) return false;
        string cur = text ?? string.Empty;
        text = string.Concat(cur.Substring(0, s), cur.Substring(e));
        caretPos = s;
        selAnchor = -1;
        if (keyboard != null) keyboard.text = text;
        doChangeToTextBox();
        return true;
    }

    protected int HitCharIndexFromPointerX(int pointerX)
    {
        string vis = displayText ?? string.Empty;
        mFont font = mFont.tahoma_8b;
        if (font == null || vis.Length == 0) return viewStart;
        int relX = pointerX - (x + 5);
        if (relX <= 0) return viewStart;
        int prevW = 0;
        for (int i = 1; i <= vis.Length; i++)
        {
            int curW = MeasurePrefixWidth(font, vis, i);
            if (relX < (prevW + curW) / 2)
            {
                return viewStart + i - 1;
            }
            prevW = curW;
        }
        return viewStart + vis.Length;
    }

    protected void SelectTokenAt(int idx)
    {
        string cur = text ?? string.Empty;
        if (cur.Length == 0) return;
        if (idx >= cur.Length) idx = cur.Length - 1;
        if (idx < 0) idx = 0;
        int s = idx;
        int e = idx + 1;
        bool sep = cur[idx] == ',' || cur[idx] == ' ' || cur[idx] == ';' || cur[idx] == '|';
        if (!sep)
        {
            while (s > 0 && cur[s - 1] != ',' && cur[s - 1] != ' ' && cur[s - 1] != ';' && cur[s - 1] != '|') s--;
            while (e < cur.Length && cur[e] != ',' && cur[e] != ' ' && cur[e] != ';' && cur[e] != '|') e++;
        }
        selAnchor = s;
        caretPos = e;
        doChangeToTextBox();
    }

    protected void HandlePointerFocusAndSelect(int pointerX)
    {
        int idx = HitCharIndexFromPointerX(pointerX);
        float now = Time.unscaledTime;
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (shift && isFocused)
        {
            if (selAnchor < 0) selAnchor = caretPos;
            caretPos = idx;
            clickStreak = 0;
            doChangeToTextBox();
            return;
        }
        if (isFocused && (now - lastClickTime) < 0.35f && Math.Abs(idx - lastClickCharIdx) <= 2)
        {
            clickStreak++;
        }
        else
        {
            clickStreak = 1;
        }
        lastClickTime = now;
        lastClickCharIdx = idx;
        setFocus(true);
        if (clickStreak >= 3)
        {
            SelectAll();
        }
        else if (clickStreak == 2)
        {
            SelectTokenAt(idx);
        }
        else
        {
            caretPos = idx;
            selAnchor = -1;
            doChangeToTextBox();
        }
    }

    protected void UpdateMouseDragSelect(int textAreaWidth)
    {
        if (!Main.isPC) return;
        if (GameCanvas.bRun && GameCanvas.isPointer(x, y, textAreaWidth, height))
        {
            if (!isDraggingSelect)
            {
                isDraggingSelect = true;
                if (!isFocused) setFocus(true);
                int startIdx = HitCharIndexFromPointerX(GameCanvas.pxFirst > 0 ? GameCanvas.pxFirst : GameCanvas.px);
                bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (!shift) selAnchor = startIdx;
                else if (selAnchor < 0) selAnchor = caretPos;
                caretPos = HitCharIndexFromPointerX(GameCanvas.px);
                doChangeToTextBox();
            }
        }
        if (isDraggingSelect)
        {
            if (GameCanvas.bRun)
            {
                int curIdx = HitCharIndexFromPointerX(GameCanvas.px);
                if (curIdx != caretPos)
                {
                    caretPos = curIdx;
                    doChangeToTextBox();
                }
            }
            else
            {
                isDraggingSelect = false;
                finishedDragThisFrame = true;
                ClampCaretAndSelection();
            }
        }
    }

    protected void DrawSelectionHighlight(mGraphics a, int boxY, int boxH)
    {
        if (!isFocused || !HasSelection()) return;
        mFont font = mFont.tahoma_8b;
        if (font == null) return;
        int s, e;
        GetSelectionRange(out s, out e);
        int visEnd = viewStart + (displayText != null ? displayText.Length : 0);
        int clipS = Math.Max(s, viewStart);
        int clipE = Math.Min(e, visEnd);
        if (clipE <= clipS) return;
        int pxS = MeasurePrefixWidth(font, displayText, clipS - viewStart);
        int pxE = MeasurePrefixWidth(font, displayText, clipE - viewStart);
        int selW = Math.Max(2, pxE - pxS);
        a.SetGray(0x5b9bd5);
        a.FillRect(x + 5 + pxS, boxY, selW, boxH);
    }

    public bool HandleUnityKeyDown(Event ev)
    {
        if (ev == null || !Main.isPC || !isFocused) return false;
        bool ctrl = ev.control || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        bool shift = ev.shift || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        return HandleEditKey(ev.keyCode, ctrl, shift);
    }

    public bool HandleEditKey(KeyCode kc, bool ctrl, bool shift)
    {
        if (!isFocused) return false;
        if (text == null) text = string.Empty;
        ClampCaretAndSelection();

        if (ctrl)
        {
            if (kc == KeyCode.A)
            {
                SelectAll();
                return true;
            }
            if (kc == KeyCode.C)
            {
                if (inputType != TField.TYPE_PASSWORD && !isPassword)
                {
                    int s, e;
                    GetSelectionRange(out s, out e);
                    GUIUtility.systemCopyBuffer = (e > s) ? text.Substring(s, e - s) : text;
                }
                return true;
            }
            if (kc == KeyCode.X)
            {
                if (inputType != TField.TYPE_PASSWORD && !isPassword)
                {
                    int s, e;
                    GetSelectionRange(out s, out e);
                    GUIUtility.systemCopyBuffer = (e > s) ? text.Substring(s, e - s) : text;
                    if (e > s) DeleteSelectionInternal();
                    else SetText(string.Empty);
                }
                return true;
            }
            if (kc == KeyCode.V)
            {
                string clip = GUIUtility.systemCopyBuffer;
                if (!string.IsNullOrEmpty(clip))
                {
                    SetTextInternal(clip);
                    textPasted = true;
                }
                return true;
            }
            return false;
        }

        if (kc == KeyCode.LeftArrow)
        {
            if (shift)
            {
                if (selAnchor < 0) selAnchor = caretPos;
                if (caretPos > 0) caretPos--;
            }
            else if (HasSelection())
            {
                int s, e; GetSelectionRange(out s, out e);
                caretPos = s; selAnchor = -1;
            }
            else if (caretPos > 0) caretPos--;
            doChangeToTextBox();
            return true;
        }
        if (kc == KeyCode.RightArrow)
        {
            if (shift)
            {
                if (selAnchor < 0) selAnchor = caretPos;
                if (caretPos < text.Length) caretPos++;
            }
            else if (HasSelection())
            {
                int s, e; GetSelectionRange(out s, out e);
                caretPos = e; selAnchor = -1;
            }
            else if (caretPos < text.Length) caretPos++;
            doChangeToTextBox();
            return true;
        }
        if (kc == KeyCode.Home)
        {
            if (shift) { if (selAnchor < 0) selAnchor = caretPos; }
            else selAnchor = -1;
            caretPos = 0;
            doChangeToTextBox();
            return true;
        }
        if (kc == KeyCode.End)
        {
            if (shift) { if (selAnchor < 0) selAnchor = caretPos; }
            else selAnchor = -1;
            caretPos = text.Length;
            doChangeToTextBox();
            return true;
        }
        if (kc == KeyCode.Backspace)
        {
            if (!DeleteSelectionInternal() && caretPos > 0)
            {
                text = string.Concat(text.Substring(0, caretPos - 1), text.Substring(caretPos));
                caretPos--;
                if (keyboard != null) keyboard.text = text;
                doChangeToTextBox();
            }
            return true;
        }
        if (kc == KeyCode.Delete)
        {
            if (!DeleteSelectionInternal() && caretPos < text.Length)
            {
                text = string.Concat(text.Substring(0, caretPos), text.Substring(caretPos + 1));
                if (keyboard != null) keyboard.text = text;
                doChangeToTextBox();
            }
            return true;
        }
        if ((kc == KeyCode.Return || kc == KeyCode.KeypadEnter) && (this is SubmitIconButton))
        {
            setDau();
            return true;
        }
        return false;
    }
}
