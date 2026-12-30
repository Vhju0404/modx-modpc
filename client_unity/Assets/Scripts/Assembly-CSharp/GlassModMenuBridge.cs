// GlassModMenuBridge — MOD X - H TEAM (ModX_Game).
// Chuyển mọi menu con dạng nút ngang cũ của Mod (Auto Map, Auto Train, Auto Skill, Auto Nhặt, Auto Boss...)
// sang bảng Glass DialogWindow 2 cột gọn gàng (tuyệt đối không đụng menu NPC/Login/Server/Game gốc).
using System;
using System.Collections.Generic;

public static class GlassModMenuBridge
{
    private sealed class CommandBridgeItem : UIWidget
    {
        private readonly Command cmd;
        private readonly string displayLabel;

        public CommandBridgeItem(Command command)
        {
            cmd = command;
            enabled = true;
            height = 28;
            string raw = command != null ? (command.caption ?? string.Empty) : string.Empty;
            if (string.IsNullOrEmpty(raw) && command != null && command.captionLines != null && command.captionLines.Length > 0)
            {
                raw = string.Join(" ", command.captionLines);
            }
            displayLabel = raw.Replace("\r", " ").Replace("\n", " ").Trim();
        }

        public string DisplayLabel => displayLabel;

        public override void OnAction()
        {
            GameCanvas.resetBg();
            DialogWindow.instance.Close();
            if (cmd != null)
            {
                cmd.setType();
            }
        }

        public override void Draw(mGraphics g)
        {
            if (GlassUiTheme.GlassPanel)
            {
                GlassUiTheme.DrawClippedGlassButton(g, x + 2, y + 3, width - 4, 22, visible);
                mFont f = GlassUiTheme.IsLightTheme ? mFont.tahoma_7b_dark : mFont.tahoma_7b_white;
                f.drawString(g, displayLabel, width / 2 + x, y + 9, 2);
                return;
            }
            ModuleCommandItem.DrawTriStateImage(
                visible ? Command.btn1left : Command.btn0left,
                visible ? Command.btn1mid : Command.btn0mid,
                visible ? Command.btn1right : Command.btn0right,
                x + 2, y + 4, width - 4, g);
            (visible ? mFont.tahoma_7b_green2 : mFont.tahoma_7b_dark).drawString(g, displayLabel, width / 2 + x, y + 11, 2);
        }
    }

    private static bool IsModCommandOwner(ICommandHandler handler)
    {
        if (handler == null) return false;
        if (handler is ModuleBase) return true;
        if (handler is AutoController) return true;
        if (handler is BossRecordItem) return true;
        if (handler is AccountManagerPanel) return true;
        return false;
    }

    private static string ResolveMenuTitle(ICommandHandler owner, MyVector items)
    {
        if (owner is AutoMapEngine)
        {
            if (items != null && items.Size() > 0)
            {
                Command first = items.Get(0) as Command;
                if (first != null && first.idAction == 2) return "Auto Map — Chọn Bản Đồ";
            }
            return "Auto Map (Xmap)";
        }
        if (owner is AutoTrainModule) return "Auto Train";
        if (owner is AutoCombatModule) return "Auto Skill";
        if (owner is ServerScr) return "Auto Nhặt";
        if (owner is AutoItemModule) return "Auto Item";
        if (owner is AutoBossModule) return "Tự Đánh Boss";
        if (owner is BossNotificationModule) return "Thông Tin Boss";
        if (owner is BossRecordItem) return "Thao Tác Boss";
        if (owner is AutoAttackCharModule) return "Tàn Sát Người";
        if (owner is SkinModModule) return "Mod Skin";
        if (owner is AccountManagerPanel) return "Quản Lý Tài Khoản";
        return "Chức Năng Mod";
    }

    public static bool TryShowModMenuAsGlassDialog(MyVector items, int menuType)
    {
        if (!GlassUiTheme.GlassPanel || menuType != 0 || items == null || items.Size() == 0)
        {
            return false;
        }
        ICommandHandler firstOwner = null;
        bool allAutoController = true;
        for (int i = 0; i < items.Size(); i++)
        {
            Command cmd = items.Get(i) as Command;
            if (cmd == null) return false;
            if (!IsModCommandOwner(cmd.actionListener))
            {
                return false;
            }
            if (!(cmd.actionListener is AutoController))
            {
                allAutoController = false;
                if (firstOwner == null || firstOwner is AutoController)
                {
                    firstOwner = cmd.actionListener;
                }
            }
            else if (firstOwner == null)
            {
                firstOwner = cmd.actionListener;
            }
        }
        if (firstOwner == null) return false;
        // Nếu người dùng cố tình tắt Menu Gọn để mở menu chính cổ điển (BuildAutoMenu), giữ nguyên menu ngang gốc.
        if (allAutoController && !GlassUiTheme.CompactMenu && items.Size() > 10)
        {
            return false;
        }

        List<UIWidget> widgets = new List<UIWidget>(items.Size());
        int maxLabelLen = 0;
        for (int i = 0; i < items.Size(); i++)
        {
            Command cmd = items.Get(i) as Command;
            if (cmd != null)
            {
                CommandBridgeItem item = new CommandBridgeItem(cmd);
                if (item.DisplayLabel.Length > maxLabelLen) maxLabelLen = item.DisplayLabel.Length;
                widgets.Add(item);
            }
        }
        bool singleCol = widgets.Count <= 5 && maxLabelLen > 22;
        int rows = singleCol ? widgets.Count : (widgets.Count + 1) / 2;
        int panelW = singleCol ? 280 : (maxLabelLen > 14 ? -320 : -280);
        int panelH = 34 + rows * 28 + 8;
        if (panelH < 96) panelH = 96;
        int maxH = Math.Min(230, Math.Max(140, GameCanvas.h - 32));
        if (panelH > maxH) panelH = maxH;
        string title = ResolveMenuTitle(firstOwner, items);
        DialogWindow.instance.Show(title, panelW, panelH, widgets);
        return true;
    }
}
