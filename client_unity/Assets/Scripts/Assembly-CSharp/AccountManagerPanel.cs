// AccountManagerPanel — MOD X - H TEAM (ModX_Game).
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


public class AccountManagerPanel : UIWidget, ICommandHandler // TypeDefIndex
{
// Fields
public static List<AccountManagerPanel> accountList; // 0x0
public static string serverLabel = "user_login"; // 0x4
public string displayName; // 0x20
public string subText; // 0x24
public int starRating; // 0x28
public Coroutine loadCoroutine; // 0x2C

// Methods

// RVA: 0x1DCEA0 Offset: 0x1DBAA0 VA: 0x101DCEA0 Slot: 8
public override void Draw(mGraphics a) {
        int iVar1 = x;
        int iVar4 = height / 2 + y - 6;
        a.SetGray(0x532905);
        a.DrawRect(iVar1, iVar4, 12, 12, 6);
        a.SetColor(Color.white);
        a.DrawRect(iVar1 + 1, iVar4 + 1, 10, 10, 5);
        try {
        if (ServerListScreen.ipSelect == starRating - 1) {
            LoginScr sess = GameCanvas.loginScr;
            if (sess != null) {
                bool cVar3 = sess.tfUser.text == displayName && sess.tfPass.text == subText;
                if (cVar3) {
                    a.SetGray(0x532905);
                    a.DrawRect(iVar1 + 2, iVar4 + 2, 8, 8, 4);
                }
            }
        }
        } catch { }
        string text = string.Concat("Máy chủ ", starRating.ToString(), " sao: ", displayName);
        mFont.tahoma_7b_dark.drawString(a, text, iVar1 + 0x11, height / 2 + y - 5, 0);
        return;
}

// RVA: 0x1DD690 Offset: 0x1DC290 VA: 0x101DD690
public static void ShowPanel() {
    try {
        DataOutputStream writer = new DataOutputStream();
        List<AccountManagerPanel> list = AccountManagerPanel.accountList;
        foreach (AccountManagerPanel item in list) {
            writer.WriteInt(item.starRating);
            writer.WriteString(item.displayName);
            writer.WriteString(item.subText);
        }
        StorageUtil.WriteSBytes(AccountManagerPanel.serverLabel, writer.ToBytes());
        return;

    } catch { }
}

// RVA: 0x1DD1B0 Offset: 0x1DBDB0 VA: 0x101DD1B0 Slot: 7
public override void OnAction() {
    MyVector cmds = new MyVector();
    cmds.Add(new Command("Đăng\nNhập", this, 1, null));
    cmds.Add(new Command("Xóa", this, 2, null));
    GameCanvas.menu.OpenMenu(cmds, 0);
    return;
}

// RVA: 0x1DCB50 Offset: 0x1DB750 VA: 0x101DCB50
public AccountManagerPanel(int a, string b, string c) {
  displayName = b;
  subText = c;
  starRating = a;
  height = mScreen.ITEM_HEIGHT;
  return;
}

// RVA: 0x1DD8D0 Offset: 0x1DC4D0 VA: 0x101DD8D0
public static void AddAccount(string a, string b) {
    try {
        List<AccountManagerPanel> list = AccountManagerPanel.accountList;
        TextMatchPredicate pred = new TextMatchPredicate();
        pred.firstText = a;
        pred.secondText = b;
        if (!System.Linq.Enumerable.Any(list, pred.Matches)) {
            list.Add(new AccountManagerPanel(ServerListScreen.ipSelect + 1, a, b));
            ShowPanel();
        }
        return;

    } catch { }
}

// RVA: 0x1DCBD0 Offset: 0x1DB7D0 VA: 0x101DCBD0 Slot: 13
public void perform(int a, object b) {
    if (a == 1) {
        DialogWindow.instance.isShown = false;
        try {
            LoginScr sess = GameCanvas.loginScr;
            if (sess != null) {
                sess.tfUser.SetText(displayName);
                sess.tfPass.SetText(subText);
            }
        } catch {}
        StorageUtil.WriteText("acc", displayName);
        StorageUtil.WriteText("pass", subText);
        if (loadCoroutine == null) {
            loadCoroutine = Main.main.StartCoroutine(LoadAccountsCoroutine());
        }
        return;
    }
    List<AccountManagerPanel> list = AccountManagerPanel.accountList;
    list.Remove(this);
    ShowPanel();
    RefreshList();
    return;
}

// RVA: 0x1DD420 Offset: 0x1DC020 VA: 0x101DD420
public static void HidePanel() {
    if (AccountManagerPanel.accountList == null) {
        AccountManagerPanel.accountList = new List<AccountManagerPanel>();
        try {
            sbyte[] data = StorageUtil.ReadSBytes(AccountManagerPanel.serverLabel);
            DataInputStream reader = new DataInputStream(data);
            List<AccountManagerPanel> list = AccountManagerPanel.accountList;
            while (true) {
                int count = reader.readInt();
                if (count < 1) {
                    break;
                }
                sbyte rating = reader.readByte();
                string name = reader.ReadString();
                string pass = reader.ReadString();
                list.Add(new AccountManagerPanel(rating, name, pass));
            }
        } catch {
        }
    }
    return;
}

// RVA: 0x1DCAE0 Offset: 0x1DB6E0 VA: 0x101DCAE0
static AccountManagerPanel() { }

// RVA: 0x1DD330 Offset: 0x1DBF30 VA: 0x101DD330
public static void RefreshList() {
    DialogWindow.instance.Show("User Manager", 220, 165, new List<UIWidget>(AccountManagerPanel.accountList));
    return;
}

// RVA: 0x1DD2D0 Offset: 0x1DBED0 VA: 0x101DD2D0
public IEnumerator LoadAccountsCoroutine() {
    ServerSelectIterator obj = new ServerSelectIterator(0);
    obj.owner = this;
    return obj;
}

// RVA: 0x14FDD0 Offset: 0x14E9D0 VA: 0x1014FDD0 Slot: 6
public override void Update() {
  return;
}
}


