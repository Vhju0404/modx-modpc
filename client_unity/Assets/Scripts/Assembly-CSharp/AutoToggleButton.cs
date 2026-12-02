// AutoToggleButton — MOD X - H TEAM (Unity Mono Client).
using System;
using UnityEngine;

public class AutoToggleButton
{
// Fields
public bool isPressed; // 0x8
public int commandId; // 0xC
public string label; // 0x10
public int x; // 0x14
public int y; // 0x18
public int width; // 0x1C
public int height; // 0x20
public static Image normalImage; // 0x0
public static Image pressedImage; // 0x4

// Methods

// RVA: 0x1BEDA0 Offset: 0x1BD9A0 VA: 0x101BEDA0
public void Draw(mGraphics a) {
    if (!isPressed)
    {
        a.DrawImageCentered(normalImage, x, y, 0);
        mFont.tahoma_7b_yellow.drawString(a, label, width / 2 + x + 1, (height - mFont.tahoma_7b_red.GetFontHeight()) / 2 + y, 2);
    }
    else
    {
        a.DrawImageCentered(pressedImage, x, y, 0);
        mFont.tahoma_7b_yellow.drawString(a, label, width / 2 + x + 1, (height - mFont.tahoma_7b_red.GetFontHeight()) / 2 + y, 2);
    }
}

// RVA: 0x1BECE0 Offset: 0x1BD8E0 VA: 0x101BECE0
public static void LoadImages() {
    AutoToggleButton.normalImage = GameCanvas.LoadImageRes("/ui_mod/btnAuto");
    AutoToggleButton.pressedImage = GameCanvas.LoadImageRes("/ui_mod/btnAutoClick");
}

// RVA: 0x1BF0F0 Offset: 0x1BDCF0 VA: 0x101BF0F0
public void OnRelease() {
        ((AutoController)(object)AutoController.instance).HandleMenuCommand(commandId);
}

// RVA: 0x1BEC10 Offset: 0x1BD810 VA: 0x101BEC10
public AutoToggleButton(int a) {
    width = 22;
    height = 22;
    commandId = a;
    label = Convert.ToChar(a).ToString().ToUpper();
}

// RVA: 0x1BEF40 Offset: 0x1BDB40 VA: 0x101BEF40
public void OnPress() {
    if (!GameCanvas.isPointer(x, y, width, height))
    {
        isPressed = false;
    }
    else
    {
        isPressed = true;
        GameCanvas.isPointerJustDown = false;
        GameScr.getNpcTask().skillTouchLatch = false;
        if (GameCanvas.isPointerDown)
        {
            if (GameCanvas.isPointerClick)
            {
                ((AutoController)(object)AutoController.instance).HandleMenuCommand(commandId);
                GameCanvas.isPointerClick = false;
                GameCanvas.isPointerJustDown = false;
                GameCanvas.isPointerDown = false;
                GameCanvas.bRun = false;
                GameCanvas.resetBg();
            }
        }
    }
}
}


