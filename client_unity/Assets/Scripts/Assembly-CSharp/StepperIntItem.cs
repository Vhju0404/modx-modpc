// StepperIntItem — MOD X - H TEAM (ModX_Game).
// Cung cấp SectionHeaderItem (tiêu đề nhóm) và StepperIntItem (ô giá trị - [ số ] + kiểu viên thuốc gọn gàng).
using System;
using UnityEngine;

public sealed class SectionHeaderItem : UIWidget
{
    private readonly string title;

    public SectionHeaderItem(string titleText)
    {
        title = titleText ?? string.Empty;
        height = 18;
    }

    public override void Update() { }

    public override void Draw(mGraphics g)
    {
        if (GlassUiTheme.GlassPanel)
        {
            UiPalette p = GlassUiTheme.Current;
            GlassUiTheme.DrawClippedRect(g, x + 2, y + height - 2, width - 4, 1, p.Divider, Color.clear, 0f, 0f);
            mFont f = GlassUiTheme.IsLightTheme ? mFont.tahoma_7b_dark : mFont.tahoma_7b_yellow;
            f.drawString(g, title, x + 2, y + 3, 0);
            return;
        }
        g.SetGray(0x52aa9d);
        g.FillRect(x + 2, y + height - 2, width - 4, 1);
        mFont.tahoma_7b_blue.drawString(g, title, x + 2, y + 3, 0);
    }
}

public sealed class StepperIntItem : UIWidget
{
    private readonly string label;
    private readonly IntHolder holder;
    private readonly int minValue;
    private readonly int maxValue;
    private readonly int step;
    private readonly int pillWidth;
    private readonly Action<int> onChanged;

    private bool minusHover;
    private bool plusHover;
    private int holdDir;
    private float holdStartTime;
    private float lastRepeatTime;

    public StepperIntItem(string labelText, IntHolder target, int minVal, int maxVal, int stepVal = 1, int pillW = 86, Action<int> onChange = null)
    {
        label = labelText ?? string.Empty;
        holder = target ?? new IntHolder(minVal);
        minValue = minVal;
        maxValue = maxVal >= minVal ? maxVal : minVal;
        step = stepVal > 0 ? stepVal : 1;
        pillWidth = pillW >= 64 ? pillW : 86;
        onChanged = onChange;
        height = 24;
        ClampHolder();
    }

    private void ClampHolder()
    {
        if (holder.value < minValue) holder.value = minValue;
        if (holder.value > maxValue) holder.value = maxValue;
    }

    private void Adjust(int delta)
    {
        int next = holder.value + delta;
        if (next < minValue) next = minValue;
        if (next > maxValue) next = maxValue;
        if (next == holder.value) return;
        holder.value = next;
        try { SoundMn.GetInstance().AuraToolOption2(); } catch { }
        if (onChanged != null) onChanged(next);
    }

    private void GetPillRects(out int px, out int py, out int pw, out int ph, out int btnW)
    {
        pw = Math.Min(pillWidth, Math.Max(60, width / 2));
        ph = 18;
        px = x + width - pw - 2;
        py = y + (height - ph) / 2;
        btnW = 22;
    }

    public override bool HitTest(int px, int py)
    {
        int rx, ry, rw, rh, bw;
        GetPillRects(out rx, out ry, out rw, out rh, out bw);
        return px >= rx && px <= rx + rw && py >= ry && py <= ry + rh;
    }

    public override void Update()
    {
        int px, py, pw, ph, bw;
        GetPillRects(out px, out py, out pw, out ph, out bw);
        bool inMinus = GameCanvas.isPointer(px, py, bw, ph);
        bool inPlus = GameCanvas.isPointer(px + pw - bw, py, bw, ph);
        minusHover = inMinus && GameCanvas.bRun;
        plusHover = inPlus && GameCanvas.bRun;

        if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
        {
            if (inMinus)
            {
                if (holdDir == 0 || Time.unscaledTime - holdStartTime < 0.35f) Adjust(-step);
                holdDir = 0;
                GameCanvas.resetBg();
                return;
            }
            if (inPlus)
            {
                if (holdDir == 0 || Time.unscaledTime - holdStartTime < 0.35f) Adjust(step);
                holdDir = 0;
                GameCanvas.resetBg();
                return;
            }
        }

        if (GameCanvas.bRun && (inMinus || inPlus))
        {
            int dir = inMinus ? -1 : 1;
            float now = Time.unscaledTime;
            if (holdDir != dir)
            {
                holdDir = dir;
                holdStartTime = now;
                lastRepeatTime = now;
            }
            else if (now - holdStartTime >= 0.35f && now - lastRepeatTime >= 0.07f)
            {
                Adjust(dir * step);
                lastRepeatTime = now;
            }
        }
        else if (!GameCanvas.bRun)
        {
            holdDir = 0;
        }
    }

    public override void Draw(mGraphics g)
    {
        ClampHolder();
        mFont labelFont = GlassUiTheme.GlassPanel
            ? (GlassUiTheme.IsLightTheme ? mFont.tahoma_7b_dark : mFont.tahoma_7b_white)
            : mFont.tahoma_7b_dark;
        labelFont.drawString(g, label, x + 2, y + height / 2 - 5, 0);

        int px, py, pw, ph, bw;
        GetPillRects(out px, out py, out pw, out ph, out bw);

        if (GlassUiTheme.GlassPanel)
        {
            UiPalette p = GlassUiTheme.Current;
            Color pillBg = GlassUiTheme.IsLightTheme
                ? new Color(0.96f, 0.96f, 0.97f, 0.96f)
                : new Color(0.14f, 0.20f, 0.27f, 0.95f);
            Color pillBorder = GlassUiTheme.IsLightTheme
                ? new Color(0.45f, 0.50f, 0.55f, 0.65f)
                : p.CardBorder;
            GlassUiTheme.DrawClippedRect(g, px, py, pw, ph, pillBg, pillBorder, 1f, 9f);
            if (minusHover)
            {
                GlassUiTheme.DrawClippedRect(g, px + 1, py + 1, bw - 1, ph - 2, p.ActiveFill, Color.clear, 0f, 8f);
            }
            if (plusHover)
            {
                GlassUiTheme.DrawClippedRect(g, px + pw - bw, py + 1, bw - 1, ph - 2, p.ActiveFill, Color.clear, 0f, 8f);
            }
        }
        else
        {
            g.SetGray(0xf2efe9);
            g.FillRect(px, py, pw, ph);
            g.SetGray(0x52aa9d);
            g.DrawRect(px, py, pw, ph, 1);
        }

        mFont valFont = GlassUiTheme.GlassPanel
            ? (GlassUiTheme.IsLightTheme ? mFont.tahoma_7b_dark : mFont.tahoma_7b_white)
            : mFont.tahoma_7b_dark;
        int ty = py + (ph - 10) / 2;
        valFont.drawString(g, "-", px + bw / 2, ty, 2);
        valFont.drawString(g, holder.value.ToString(), px + pw / 2, ty, 2);
        valFont.drawString(g, "+", px + pw - bw / 2, ty, 2);
    }
}
