// DialogWindow — MOD X - H TEAM (ModX_Game).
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


public class DialogWindow
{
// Fields
public static DialogWindow instance = new DialogWindow(); // 0x0
public string title; // 0x8
public bool isShown; // 0xC
public int x; // 0x10
public int y; // 0x14
public int width; // 0x18
public int height; // 0x1C
public int twoColumnMode; // 0x20
public List<UIWidget> items; // 0x24
public UIWidget selectedItem; // 0x28
public int scrollY; // 0x2C
public int targetScrollY; // 0x30
public int maxScrollY; // 0x34
public bool isDragging; // 0x38
public bool scrollDragStarted;
public int dragStartX; // 0x3C
public int dragLastY; // 0x40
public int contentX; // 0x44
public int contentY; // 0x48
public int contentWidth; // 0x4C
public int contentHeight; // 0x50
public float pressTime; // 0x54
public static int minScrollY = 25; // 0x4

// Methods

// RVA: 0x3FED10 Offset: 0x3FD910 VA: 0x103FED10
public void handleKeyPress(int a) {
    for (int i = 0; i < items.Count; i++)
    {
        items[i].OnPointerPressed(a);
    }
}

// RVA: 0x3FE800 Offset: 0x3FD400 VA: 0x103FE800
public void scrollBy(int a) {
  if (0 < maxScrollY && a != 0) {
    targetScrollY = Math.Max(0, Math.Min(maxScrollY, targetScrollY - a * 28));
  }
  return;
}

// RVA: 0x3FE480 Offset: 0x3FD080 VA: 0x103FE480
public void Draw(mGraphics a) {
    
    a.CreateLineMaterial();
    bool glassMode = GlassUiTheme.GlassPanel;
    if (glassMode)
    {
        bool closeHover = GameCanvas.pxMouse >= x + width - 26 && GameCanvas.pxMouse <= x + width
            && GameCanvas.pyMouse >= y && GameCanvas.pyMouse <= y + 0x1a;
        GlassUiTheme.DrawDialogGlassFrame(x, y, width, height, 0x1a, closeHover);
        mFont.tahoma_7b_white.drawStringBorder(a, title, width / 2 + x, y + 7, mFont.CENTER, mFont.tahoma_7b_dark);
    }
    else
    {
        a.SetGray(0x165b56);
        a.FillRect(x, y, width, height);
        a.SetGray(0xdac9b4);
        a.FillRect(x + 1, y + 0x1a, width - 2, height - 0x1b);
        a.SetGray(0x52aa9d);
        a.FillRect(x + 1, y + 1, width - 2, 0x18);
        mFont.tahoma_7b_white.drawStringBorder(a, title, width / 2 + x, y + 7, mFont.CENTER, mFont.tahoma_7b_dark);
    }
        a.setClip(contentX, contentY, contentWidth, contentHeight);
        GlassUiTheme.IsDrawingGlassPanel = glassMode && !GlassUiTheme.IsLightTheme;
        try
        {
        int yOff = 0;
        int pairCount = 0;
        for (int i = 0; i < items.Count; i++)
        {
            UIWidget item = items[i];
            
            item.OnKeyPressed((contentY - scrollY) + yOff);
            if (twoColumnMode == 1 && item.enabled)
            {
                if (pairCount % 2 == 1)
                {
                    yOff = yOff + item.height;
                }
                else
                {
                    if (i < items.Count - 1)
                    {
                        UIWidget next = items[i + 1];
                        
                        if (!next.enabled)
                        {
                            yOff = yOff + item.height;
                        }
                    }
                    else
                    {
                        yOff = yOff + item.height;
                    }
                }
                pairCount = pairCount + 1;
            }
            else
            {
                yOff = yOff + item.height;
            }
            if (item.y <= contentHeight + contentY && contentY - item.height <= item.y)
            {
                item.Draw(a);
            }
        }
        }
        finally
        {
            GlassUiTheme.IsDrawingGlassPanel = false;
        }
        if (0 < items.Count)
        {
            a.Translate(-a.getClipY(), -a.GetTranslateX());
            if (DialogWindow.minScrollY < scrollY)
            {
                a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 1, contentX + contentWidth - 0xc, contentY + 3, 0);
            }
            if (scrollY < maxScrollY)
            {
                a.DrawImageClipFlipped(Mob.imgHP, 0, 0, 9, 6, 0, contentX + contentWidth - 0xc, contentY + contentHeight - 8, 0);
            }
        }
        return;
}

// RVA: 0x3FDC70 Offset: 0x3FC870 VA: 0x103FDC70
public void Close() {
  isShown = 0 != 0;
  selectedItem = null;
  pressTime = 0f;
  isDragging = false;
  scrollDragStarted = false;
  if (TField.instance != null) TField.instance.setFocus(false);
  return;
}

// RVA: 0x3FE350 Offset: 0x3FCF50 VA: 0x103FE350
static DialogWindow() { }

// RVA: 0x3FEB80 Offset: 0x3FD780 VA: 0x103FEB80
private void updateScroll() {
    if (!GameCanvas.bRun)
    {
        isDragging = false;
        scrollDragStarted = false;
    }
    else
    {
        if (!isDragging && (TField.instance == null || !TField.instance.IsDraggingSelect))
        {
            if (GameCanvas.isPointerHoldIn(contentX, contentY, contentWidth, contentHeight))
            {
                isDragging = true;
                scrollDragStarted = false;
                dragStartX = GameCanvas.pxFirst;
                dragLastY = GameCanvas.pyFirst;
            }
        }
        if (isDragging)
        {
            if (!scrollDragStarted)
            {
                int scrollSlop = Main.isPC ? 1 : 10;
                if (Math.Abs(GameCanvas.py - GameCanvas.pyFirst) >= scrollSlop)
                {
                    scrollDragStarted = true;
                    dragLastY = GameCanvas.py;
                }
            }
            if (scrollDragStarted && GameCanvas.py != dragLastY)
            {
                targetScrollY = (dragLastY - GameCanvas.py) + targetScrollY;
                dragLastY = GameCanvas.py;
            }
        }
    }
    if (!isDragging)
    {
        if (targetScrollY < 0)
        {
            targetScrollY = 0;
        }
        if (maxScrollY < targetScrollY)
        {
            targetScrollY = maxScrollY;
        }
    }
    if (scrollY < targetScrollY)
    {
        int step = (targetScrollY - scrollY) >> 1;
        if (step < 1)
        {
            step = 1;
        }
        scrollY = scrollY + step;
    }
    else if (targetScrollY < scrollY)
    {
        int step = (scrollY - targetScrollY) >> 1;
        if (step < 1)
        {
            step = 1;
        }
        scrollY = scrollY - step;
    }
}

// RVA: 0x3FDC80 Offset: 0x3FC880 VA: 0x103FDC80
public void Update() {
    int tapSlop = Main.isPC ? 0 : 14;
    bool isTapGesture = Main.isPC
        ? GameCanvas.pointerMoved
        : (!scrollDragStarted
            && Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= tapSlop
            && Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= tapSlop);
    bool inside = GameCanvas.isPointer(x, y, width, height);
    if (!inside && !isDragging && !scrollDragStarted)
    {
        bool closeOutside = Main.isPC
            ? (GameCanvas.isPointerDown && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
            : (GameCanvas.isPointerClick && isTapGesture && !GameCanvas.isPointer(x, y, width, height));
        if (closeOutside)
        {
            Close();
            GameCanvas.resetBg();
            return;
        }
    }
    int closeBtnW = Main.isPC ? 26 : 38;
    int closeBtnH = Main.isPC ? 0x1a : 32;
    if (GlassUiTheme.GlassPanel && GameCanvas.isPointerClick && (Main.isPC ? GameCanvas.isPointerJustRelease : isTapGesture)
        && GameCanvas.isPointer(x + width - closeBtnW, y, closeBtnW, closeBtnH)
        && GameCanvas.pxFirst >= x + width - closeBtnW - 4 && GameCanvas.pxFirst <= x + width + 4
        && GameCanvas.pyFirst >= y - 4 && GameCanvas.pyFirst <= y + closeBtnH + 4)
    {
        Close();
        GameCanvas.resetBg();
        return;
    }
        for (int i = 0; i < items.Count; i++)
        {
            items[i].Update();
        }
        bool itemTapTriggered = Main.isPC
            ? (GameCanvas.isPointerDown && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease && GameCanvas.pointerMoved)
            : (GameCanvas.isPointerClick && isTapGesture);
        if (itemTapTriggered)
        {
            for (int i = 0; i < items.Count; i++)
            {
                UIWidget item = items[i];
                if (item.y <= contentHeight + contentY && contentY - item.height <= item.y)
                {
                    if (item.HitTest(GameCanvas.px, GameCanvas.py))
                    {
                        GameCanvas.resetBg();
                        break;
                    }
                    if (item.children == null)
                    {
                        if (GameCanvas.isPointer(item.x, item.y, item.width, item.height))
                        {
                            pressTime = Time.unscaledTime;
                            selectedItem = item;
                            GameCanvas.resetBg();
                            break;
                        }
                    }
                    else
                    {
                        bool pressed = false;
                        for (int j = 0; j < item.children.Length; j++)
                        {
                            UIWidget child = item.children[j];
                            if (child == null)
                            {
                                continue;
                            }
                            if (GameCanvas.isPointer(child.x, child.y, child.width, child.height))
                            {
                                pressTime = Time.unscaledTime;
                                selectedItem = child;
                                pressed = true;
                                break;
                            }
                        }
                        if (pressed)
                        {
                            GameCanvas.resetBg();
                            break;
                        }
                    }
                }
            }
        }
        try {
        if (selectedItem != null && 0f < pressTime && 0.05f < Time.unscaledTime - pressTime)
        {
            selectedItem.OnAction();
            pressTime = 0f;
            selectedItem = null;
        }
        } catch { pressTime = 0f; selectedItem = null; }
    if (maxScrollY < 1)
    {
        return;
    }
    updateScroll();
}

// RVA: 0x3FE820 Offset: 0x3FD420 VA: 0x103FE820
public void Show(string a, int b, int c, List<UIWidget> d) {
    isShown = false;
    selectedItem = null;
    pressTime = 0f;
    isDragging = false;
    if (d == null)
    {
        return;
    }
    if (d.Count == 1 && d[0] is TrainStatsItem)
    {
        if (b > 0 && b < 312) b = 312;
        if (c < 186) c = 186;
    }
    if (a == "Select Skill")
    {
        bool hasSaveBtn = false;
        for (int i = 0; i < d.Count; i++)
        {
            if (d[i] is ModuleCommandItem) { hasSaveBtn = true; break; }
        }
        if (!hasSaveBtn)
        {
            d.Add(new ModuleCommandItem("Lưu Cho Tài Khoản", AutoSettingsPersistHelper.SkillSelectHandler, 1));
            d.Add(new ModuleCommandItem("Lưu Cho Toàn Bộ", AutoSettingsPersistHelper.SkillSelectHandler, 2));
            d.Add(new ModuleCommandItem("Reload Cài Đặt (Theo Toàn Bộ)", AutoSettingsPersistHelper.SkillSelectHandler, 3));
        }
        if (b > 0 && b < 210) b = 210;
        if (c < 210) c = 210;
    }
    width = Res.tan(b);
    if (GameCanvas.w - 10 < width)
    {
        width = GameCanvas.w - 10;
    }
    height = c;
    if (GameCanvas.h - 10 < c)
    {
        height = GameCanvas.h - 10;
    }
    x = GameCanvas.w / 2 - width / 2;
    title = a;
    y = GameCanvas.h / 2 - height / 2;
    contentX = x + 1;
    contentY = y + 0x1a;
    contentWidth = width - 2;
    contentHeight = height - 0x1b;
    items.Clear();
    twoColumnMode = b < 1 ? 1 : 0;
    
    int yOff = 0;
    int pairCount = 0;
    for (int i = 0; i < d.Count; i++)
    {
        UIWidget item = d[i];
        if (twoColumnMode == 1)
        {
            
            if (item.enabled)
            {
                int xOff = 10;
                if ((pairCount & 1) != 0)
                {
                    xOff = contentWidth / 2;
                }
                item.OnKeyReleased(contentX + xOff);
                item.OnKeyPressed((contentY - scrollY) + yOff);
                item.OnCommandKey((contentWidth - 0x14) / 2);
                if (pairCount % 2 == 1)
                {
                    yOff = yOff + item.height;
                }
                else
                {
                    if (i < d.Count - 1)
                    {
                        UIWidget next = d[i + 1];
                        
                        if (!next.enabled)
                        {
                            yOff = yOff + item.height;
                        }
                    }
                    else
                    {
                        yOff = yOff + item.height;
                    }
                }
                pairCount = pairCount + 1;
                continue;
            }
        }
        
        item.OnKeyReleased(contentX + 10);
        item.OnKeyPressed((contentY - scrollY) + yOff);
        item.OnCommandKey(contentWidth - 0x14);
        yOff = yOff + item.height;
    }
    items.AddRange(d);
    int total = (yOff - contentHeight) + 5;
    targetScrollY = 0;
    scrollY = 0;
    maxScrollY = total;
    if (total < 0)
    {
        maxScrollY = 0;
    }
    isShown = true;
    return;
}

// RVA: 0x3FE410 Offset: 0x3FD010 VA: 0x103FE410
public DialogWindow() {
    items = new List<UIWidget>();
}
}


