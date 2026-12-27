// PanelBagLayout — MOD X - H TEAM (ModX_Game).
// Hành Trang & Rương Đồ Ngang (đồ đang mặc chi tiết ở trên + túi lưới 5 cột liền mạch ở dưới) ⇄ Dọc,
// giữ nguyên 100% bảng màu game gốc NRO.
using System;
using UnityEngine;

public static class PanelBagLayout
{
    public const int GridCols = 5;
    public const int GridCellH = 28;
    public const int ToolbarH = 19;
    public const int BodyToGridGap = 4;
    private const int ToggleBtnW = 44;
    private const int ToggleBtnH = 16;

    public static bool IsBagView(Panel p)
    {
        if (p == null) return false;
        if (p.type == 0 && p.currentTabIndex == 1) return true;
        if (p.type == 2 && p.currentTabIndex == 1) return true;
        if (p.type == 7) return true;
        if (p.type == 12 && p.currentTabIndex == 1) return true;
        if (p.type == 13 && p.currentTabIndex == 0 && p.Equals(GameCanvas.panel)) return true;
        if (p.type == 21 && p.currentTabIndex == 2) return true;
        return false;
    }

    public static bool IsBoxView(Panel p)
    {
        return p != null && p.type == 2 && p.currentTabIndex == 0;
    }

    public static bool HasToolbar(Panel p)
    {
        return IsBagView(p) || IsBoxView(p);
    }

    public static bool IsGridView(Panel p)
    {
        return GlassUiTheme.BagHorizontal && HasToolbar(p);
    }

    public static int GetContentTopY(Panel p)
    {
        if (p == null) return 80;
        return HasToolbar(p) ? (p.yScroll + ToolbarH) : p.yScroll;
    }

    public static int GetContentViewH(Panel p)
    {
        if (p == null) return 100;
        return HasToolbar(p) ? Math.Max(20, p.hScroll - ToolbarH) : p.hScroll;
    }

    public static void ToggleMode()
    {
        GlassUiTheme.BagHorizontal = !GlassUiTheme.BagHorizontal;
        RefreshOpenPanels();
    }

    public static void RefreshOpenPanels()
    {
        Panel p1 = GameCanvas.panel;
        if (p1 != null && p1.isShow)
        {
            SyncScrollLimits(p1);
        }
        Panel p2 = GameCanvas.panel2;
        if (p2 != null && p2.isShow)
        {
            SyncScrollLimits(p2);
        }
    }

    private static int GetGridCellW(Panel p)
    {
        int w = Math.Max(100, p.wScroll - 4);
        return Math.Max(20, w / GridCols);
    }

    private static int GetBodyCount(Panel p)
    {
        if (!IsBagView(p)) return 0;
        Char ch = Char.GetChar();
        return (ch != null && ch.arrItemBody != null) ? ch.arrItemBody.Length : 0;
    }

    public static void RecalcScrollLimits(Panel p)
    {
        if (p == null) return;
        int viewH = GetContentViewH(p);
        if (IsGridView(p))
        {
            Char ch = Char.GetChar();
            if (IsBagView(p))
            {
                int bodyLen = (ch != null && ch.arrItemBody != null) ? ch.arrItemBody.Length : 0;
                int bagLen = (ch != null && ch.arrItemBag != null) ? ch.arrItemBag.Length : 0;
                int gridRows = bagLen > 0 ? (bagLen + GridCols - 1) / GridCols : 0;
                int totalH = bodyLen * p.ITEM_HEIGHT + BodyToGridGap + gridRows * GridCellH + 6;
                p.cmyLim = Math.Max(0, totalH - viewH);
            }
            else
            {
                int boxLen = (ch != null && ch.arrItemBox != null) ? ch.arrItemBox.Length : 0;
                int gridRows = boxLen > 0 ? (boxLen + GridCols - 1) / GridCols : 0;
                int totalH = gridRows * GridCellH + 6;
                p.cmyLim = Math.Max(0, totalH - viewH);
            }
            return;
        }
        p.cmyLim = Math.Max(0, p.currentListLength * p.ITEM_HEIGHT - viewH);
    }

    public static void SyncScrollLimits(Panel p)
    {
        if (p == null) return;
        RecalcScrollLimits(p);
        if (p.cmy > p.cmyLim) { p.cmy = p.cmyLim; }
        if (p.cmtoY > p.cmyLim) { p.cmtoY = p.cmyLim; }
        if (p.cmy < 0) { p.cmy = 0; }
        if (p.cmtoY < 0) { p.cmtoY = 0; }
    }

    private static int MapVisualToReal(Item[] arr, int visualSlot)
    {
        if (arr == null || visualSlot < 0 || visualSlot >= arr.Length) return -1;
        int seen = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] != null)
            {
                if (seen == visualSlot) return i;
                seen++;
            }
        }
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == null)
            {
                if (seen == visualSlot) return i;
                seen++;
            }
        }
        return -1;
    }

    private static int MapRealToVisual(Item[] arr, int realIdx)
    {
        if (arr == null || realIdx < 0 || realIdx >= arr.Length) return 0;
        int pos = 0;
        if (arr[realIdx] != null)
        {
            for (int i = 0; i < realIdx; i++) { if (arr[i] != null) pos++; }
            return pos;
        }
        for (int i = 0; i < arr.Length; i++) { if (arr[i] != null) pos++; }
        for (int i = 0; i < realIdx; i++) { if (arr[i] == null) pos++; }
        return pos;
    }

    private static Item[] GetGridItems(Panel p)
    {
        Char ch = Char.GetChar();
        if (ch == null) return null;
        return IsBoxView(p) ? ch.arrItemBox : ch.arrItemBag;
    }

    public static int HitTestItem(Panel p, int px, int py)
    {
        if (p == null) return -1;
        int baseY = GetContentTopY(p);
        if (py < baseY) return -1;

        if (!IsGridView(p))
        {
            int idx = p.ITEM_HEIGHT > 0 ? (py - baseY + p.cmtoY) / p.ITEM_HEIGHT : -1;
            return (idx >= 0 && idx < p.currentListLength) ? idx : -1;
        }

        int relY = py - baseY + p.cmtoY;
        if (relY < 0) return -1;

        int bodyLen = GetBodyCount(p);
        int bodyH = bodyLen * p.ITEM_HEIGHT;
        if (IsBagView(p) && relY < bodyH)
        {
            int bIdx = p.ITEM_HEIGHT > 0 ? relY / p.ITEM_HEIGHT : -1;
            return (bIdx >= 0 && bIdx < bodyLen) ? bIdx : -1;
        }

        int gridY = IsBagView(p) ? (relY - (bodyH + BodyToGridGap)) : (relY - 2);
        if (gridY < 0) return -1;

        int cellW = GetGridCellW(p);
        int startX = p.xScroll + 2;
        if (px < startX) return -1;
        int col = (px - startX) / cellW;
        int row = gridY / GridCellH;
        if (col < 0 || col >= GridCols || row < 0) return -1;

        int visualSlot = row * GridCols + col;
        int realIdx = MapVisualToReal(GetGridItems(p), visualSlot);
        if (realIdx < 0) return -1;
        int idx2 = bodyLen + realIdx;
        return (idx2 >= bodyLen && idx2 < p.currentListLength) ? idx2 : -1;
    }

    public static int GetPopupY(Panel p)
    {
        if (p == null) return 80;
        int baseY = GetContentTopY(p);
        int viewH = GetContentViewH(p);
        if (!IsGridView(p))
        {
            int yVert = ((p.selected + 1) * p.ITEM_HEIGHT - p.cmy) + baseY;
            return Mathf.Clamp(yVert, baseY + 12, baseY + viewH - 10);
        }

        int bodyLen = GetBodyCount(p);
        int bottomLocalY;
        if (IsBagView(p) && p.selected >= 0 && p.selected < bodyLen)
        {
            bottomLocalY = (p.selected + 1) * p.ITEM_HEIGHT;
        }
        else
        {
            int realIdx = Math.Max(0, p.selected - bodyLen);
            int visualSlot = MapRealToVisual(GetGridItems(p), realIdx);
            int row = visualSlot / GridCols;
            int topOffset = IsBagView(p) ? (bodyLen * p.ITEM_HEIGHT + BodyToGridGap) : 2;
            bottomLocalY = topOffset + (row + 1) * GridCellH;
        }
        int screenY = baseY + bottomLocalY - p.cmy;
        return Mathf.Clamp(screenY, baseY + 14, baseY + viewH - 10);
    }

    private static void GetToggleRect(Panel p, out int bx, out int by, out int bw, out int bh)
    {
        bw = ToggleBtnW;
        bh = ToggleBtnH;
        bx = p.xScroll + p.wScroll - bw - 1;
        by = p.yScroll + 1;
    }

    public static bool TryHandleToolbarClick(Panel p)
    {
        if (p == null || !HasToolbar(p)) return false;
        int bx, by, bw, bh;
        GetToggleRect(p, out bx, out by, out bw, out bh);
        if (GameCanvas.isPointer(bx - 1, by - 1, bw + 2, bh + 2))
        {
            if (GameCanvas.isPointerClick)
            {
                GameCanvas.resetBg();
                p.pointerIsDowning = false;
                ToggleMode();
                return true;
            }
            if (GameCanvas.isPointerDown || GameCanvas.bRun)
            {
                return true;
            }
        }
        return false;
    }

    public static void PaintToolbar(Panel p, mGraphics g, bool isBox)
    {
        if (p == null || !HasToolbar(p)) return;
        g.setClip(p.xScroll, p.yScroll, p.wScroll, ToolbarH);

        int bx, by, bw, bh;
        GetToggleRect(p, out bx, out by, out bw, out bh);
        int titleW = Math.Max(20, bx - p.xScroll - 2);

        // Thanh tiêu đề màu game gốc NRO (kem sáng + viền xanh ngọc đáy)
        g.SetGray(0xefece7);
        g.FillRect(p.xScroll, p.yScroll + 1, titleW, ToggleBtnH);
        g.SetGray(0x52aa9d);
        g.FillRect(p.xScroll, p.yScroll + ToggleBtnH, titleW, 2);

        Char ch = Char.GetChar();
        string title;
        if (isBox)
        {
            Item[] box = ch != null ? ch.arrItemBox : null;
            int total = box != null ? box.Length : 0;
            title = "Rương đồ (" + CountNonNull(box) + "/" + total + ")";
        }
        else
        {
            Item[] bag = ch != null ? ch.arrItemBag : null;
            int total = bag != null ? bag.Length : 0;
            title = "Hành trang (" + CountNonNull(bag) + "/" + total + ")";
        }
        mFont.tahoma_7b_dark.drawString(g, title, p.xScroll + 4, p.yScroll + 4, mFont.LEFT);

        // Nút chuyển [Ngang] / [Dọc] màu game gốc NRO (vàng cam khi Ngang, cát ấm khi Dọc)
        bool horiz = GlassUiTheme.BagHorizontal;
        g.SetGray(horiz ? 0xf5a623 : 0xd4c7ad);
        g.FillRect(bx, by, bw, bh);
        g.SetGray(0x165b56);
        g.DrawLine(bx, by, bw - 1, bh - 1);
        mFont.tahoma_7b_dark.drawString(g, horiz ? "Ngang" : "Dọc", bx + bw / 2, by + 3, mFont.CENTER);
    }

    public static void PaintBagGridItems(MainGameScreen screen, Panel p, mGraphics g, Item[] bag, int bodyCount, int gridStartY)
    {
        if (p == null || bag == null) return;
        int baseY = GetContentTopY(p);
        int viewH = GetContentViewH(p);
        int cellW = GetGridCellW(p);
        int startX = p.xScroll + 2;

        // Dải phân cách mảnh giữa đồ đang mặc và lưới túi 5 cột
        g.SetGray(0x52aa9d);
        g.FillRect(p.xScroll, gridStartY - 3, p.wScroll, 1);

        for (int v = 0; v < bag.Length; v++)
        {
            int realIdx = MapVisualToReal(bag, v);
            if (realIdx < 0) continue;
            int col = v % GridCols;
            int row = v / GridCols;
            int cx = startX + col * cellW;
            int cy = gridStartY + row * GridCellH;
            int cw = cellW - 2;
            int ch = GridCellH - 2;
            if (cy - p.cmy <= baseY + viewH && cy + ch - p.cmy >= baseY)
            {
                DrawClassicGridCell(screen, g, bag[realIdx], cx, cy, cw, ch, (bodyCount + realIdx) == p.selected, v + 1);
            }
        }
    }

    public static bool TryPaintBoxGrid(MainGameScreen screen, mGraphics g)
    {
        Panel p = (Panel)(object)screen;
        if (!IsGridView(p) || !IsBoxView(p)) return false;

        Char ch = Char.GetChar();
        if (ch == null || ch.arrItemBox == null) return false;
        Item[] box = ch.arrItemBox;
        p.currentListLength = box.Length;

        PaintToolbar(p, g, true);
        SyncScrollLimits(p);

        int baseY = GetContentTopY(p);
        int viewH = GetContentViewH(p);
        g.setClip(p.xScroll, baseY, p.wScroll, viewH);
        g.Translate(0, -p.cmy);

        try
        {
            int cellW = GetGridCellW(p);
            int startX = p.xScroll + 2;
            for (int v = 0; v < box.Length; v++)
            {
                int realIdx = MapVisualToReal(box, v);
                if (realIdx < 0) continue;
                int col = v % GridCols;
                int row = v / GridCols;
                int cx = startX + col * cellW;
                int cy = baseY + 2 + row * GridCellH;
                int cellWDraw = cellW - 2;
                int cellHDraw = GridCellH - 2;
                if (cy - p.cmy <= baseY + viewH && cy + cellHDraw - p.cmy >= baseY)
                {
                    DrawClassicGridCell(screen, g, box[realIdx], cx, cy, cellWDraw, cellHDraw, realIdx == p.selected, v + 1);
                }
            }
        }
        catch (Exception) { }

        p.paintScrollArrows(g);
        return true;
    }

    private static int CountNonNull(Item[] arr)
    {
        if (arr == null) return 0;
        int n = 0;
        for (int i = 0; i < arr.Length; i++) { if (arr[i] != null) n++; }
        return n;
    }

    private static void DrawClassicGridCell(MainGameScreen screen, mGraphics g, Item item, int x, int y, int w, int h, bool selected, int slotNum)
    {
        bool combinePick = item != null && item.isSelect && GameCanvas.panel != null && GameCanvas.panel.type == 0xc;

        // Nền ô lưới 100% màu game gốc NRO (kem sáng #EFECE7, đang chọn #F9FF4A)
        g.SetGray(selected ? 0xf9ff4a : 0xefece7);
        g.FillRect(x, y, w, h);
        g.SetGray(combinePick ? 0xff2222 : (selected ? 0x165b56 : 0xb8a68e));
        g.DrawLine(x, y, w - 1, h - 1);

        if (item == null || item.template == null)
        {
            mFont.tahoma_7_red.drawString(g, slotNum.ToString(), x + w / 2, y + h / 2 - 5, mFont.CENTER);
            return;
        }

        int upgradeLvl = 0;
        string hsdTag = "";
        bool isSkh = false;
        int tdltMin = -1;
        if ((item.template.id == 521 || item.template.id == 1523 || item.template.id == 1524)
            && item.itemOption != null && item.itemOption.Length > 0 && item.itemOption[0] != null)
        {
            tdltMin = item.itemOption[0].param;
        }

        if (item.itemOption != null)
        {
            for (int k = 0; k < item.itemOption.Length; k++)
            {
                ItemOption opt = item.itemOption[k];
                if (opt == null || opt.optionTemplate == null) continue;
                int oid = opt.optionTemplate.id;
                int val = opt.param;
                if (oid == 0x48 && val > upgradeLvl) upgradeLvl = val;
                else if ((oid == 93 || oid == 63) && val > 0 && hsdTag.Length == 0) hsdTag = val + "D";
                else if ((oid == 252 || oid == 64) && val > 0 && hsdTag.Length == 0) hsdTag = val + "H";
                else if ((oid >= 127 && oid <= 144) || (oid >= 210 && oid <= 217)) isSkh = true;
            }
        }

        // Hiệu ứng ánh sáng đập đồ căn giữa ô
        int auraX = x + (w - 26) / 2;
        int auraY = y + (h - 24) / 2;
        if (upgradeLvl > 0) MainGameScreen.DrawIcon(g, auraX, auraY, upgradeLvl, true);
        SmallImage.PaintPart(g, (int)item.template.iconID, x + w / 2, y + h / 2, 0, 3);
        if (upgradeLvl > 0) MainGameScreen.DrawIcon(g, auraX, auraY, upgradeLvl, false);

        if (upgradeLvl > 0)
        {
            mFont.tahoma_7_yellow.drawStringBorder(g, "+" + upgradeLvl, x + 2, y + 1, mFont.LEFT, mFont.tahoma_7b_dark);
        }
        else if (hsdTag.Length > 0)
        {
            mFont.tahoma_7_blue.drawString(g, hsdTag, x + 2, y + 1, mFont.LEFT);
        }

        int stars = item.CountOptions();
        if (stars > 0 && screen != null)
        {
            screen.DrawImageRegion(g, x + w - 1, y, stars);
        }

        if (isSkh)
        {
            int fhSkh = mFont.tahoma_7_yellow.GetFontHeight();
            mFont.tahoma_7b_yellow.drawStringBorder(g, "SKH", x + 1, y + h - fhSkh, mFont.LEFT, mFont.tahoma_7b_dark);
        }

        if (item.quantity > 1)
        {
            string qtyTxt = item.quantity >= 1000 ? (item.quantity / 1000) + "k" : item.quantity.ToString();
            int fh = mFont.tahoma_7_yellow.GetFontHeight();
            mFont.tahoma_7b_yellow.drawStringBorder(g, qtyTxt, x + w - 1, y + h - fh, mFont.RIGHT, mFont.tahoma_7b_dark);
        }
        else if (tdltMin >= 0)
        {
            int fh = mFont.tahoma_7_yellow.GetFontHeight();
            mFont.tahoma_7_yellow.drawStringBorder(g, tdltMin + "P", x + w - 1, y + h - fh, mFont.RIGHT, mFont.tahoma_7b_dark);
        }
    }
}
