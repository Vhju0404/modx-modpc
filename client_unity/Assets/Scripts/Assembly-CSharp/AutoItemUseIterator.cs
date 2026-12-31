// AutoItemUseIterator — MOD X - H TEAM (ModX_Game).
// Vòng lặp mua nhiều có khóa generation, kiểm tra đủ vàng/ngọc, ô túi, hủy ngay khi server báo lỗi hoặc mở GameDialog.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class AutoItemBuyRequest
{
    public Item Item;
    public sbyte BuyType; // -1 = tự động, 0 = vàng, 1 = ngọc, 3 = spec

    public AutoItemBuyRequest(Item item, sbyte buyType)
    {
        Item = item;
        BuyType = buyType;
    }
}

[CompilerGenerated]
public sealed class AutoItemUseIterator : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex
{
    private static int activeGen;
    private static Coroutine activeCoroutine;
    private static bool isBuyLoopActive;
    private static long lastBuySentMs;

    private int state; // 0x8
    private object current; // 0xC
    public Item item; // 0x10
    public int count; // 0x14
    public sbyte buyTypeOverride = -1;
    private int myGen;
    private int totalRequested;
    private int boughtSent;

    public object Current { get { return current; } }
    private object CurrentAlt { get { return current; } }
    public static bool IsBuyLoopActive { get { return isBuyLoopActive; } }

    [DebuggerHidden]
    public AutoItemUseIterator(int a)
    {
        state = a;
        myGen = activeGen;
    }

    public static void StartSafeBuy(object rawPayload, int buyCount)
    {
        if (Main.main == null || rawPayload == null || buyCount <= 0) return;
        Item target = rawPayload as Item;
        sbyte buyType = -1;
        AutoItemBuyRequest req = rawPayload as AutoItemBuyRequest;
        if (req != null)
        {
            target = req.Item;
            buyType = req.BuyType;
        }
        if (target == null || target.template == null) return;
        StopActive(null);
        int gen = ++activeGen;
        AutoItemUseIterator iter = new AutoItemUseIterator(0);
        iter.item = target;
        iter.count = buyCount;
        iter.totalRequested = buyCount;
        iter.buyTypeOverride = buyType;
        iter.myGen = gen;
        isBuyLoopActive = true;
        activeCoroutine = Main.main.StartCoroutine(iter);
    }

    public static void StopActive(string notifyMessage)
    {
        bool wasActive = isBuyLoopActive;
        activeGen++;
        isBuyLoopActive = false;
        if (activeCoroutine != null && Main.main != null)
        {
            try { Main.main.StopCoroutine(activeCoroutine); } catch { }
        }
        activeCoroutine = null;
        if (wasActive && !string.IsNullOrEmpty(notifyMessage) && GameScr.ds_hvx != null)
        {
            GameScr.ds_hvx.HandleSystemMessage(notifyMessage, 0);
        }
    }

    public static bool IsBuyRejectionMessage(string msg)
    {
        if (string.IsNullOrEmpty(msg)) return false;
        string low = msg.ToLowerInvariant();
        return low.Contains("không đủ") || low.Contains("khong du")
            || low.Contains("hành trang đã đầy") || low.Contains("hanh trang da day")
            || low.Contains("1 ô trống") || low.Contains("1 o trong")
            || low.Contains("không thể mua") || low.Contains("khong the mua")
            || low.Contains("nhập sai") || low.Contains("vượt quá")
            || low.Contains("số lượng cho phép") || low.Contains("còn thiếu")
            || low.Contains("đã mua hết") || low.Contains("hết hàng")
            || low.Contains("không bán");
    }

    public static void OnServerInfo(string msg)
    {
        if (!isBuyLoopActive || string.IsNullOrEmpty(msg)) return;
        if (IsBuyRejectionMessage(msg))
        {
            StopActive("Đã dừng Mua Nhiều: " + msg);
        }
    }

    public static sbyte ResolveBuyType(sbyte overrideType, int buyCoin, int buyGold, bool isBuySpec)
    {
        if (overrideType >= 0) return overrideType;
        if (isBuySpec) return 3;
        if (buyGold > 0 && buyCoin <= 0) return 1;
        if (buyCoin > 0 && buyGold <= 0) return 0;
        return buyGold > 0 ? (sbyte)1 : (sbyte)0;
    }

    public static bool CheckCanContinueBuy(
        long xu,
        int luong,
        int luongKhoa,
        sbyte buyType,
        int buyCoin,
        int buyGold,
        int buySpec,
        int freeBagSlots,
        bool canStackExisting,
        bool dialogVisible,
        out string stopReason)
    {
        stopReason = null;
        if (dialogVisible)
        {
            stopReason = null;
            return false;
        }
        if (freeBagSlots <= 0 && !canStackExisting)
        {
            stopReason = "Đã dừng Mua Nhiều: Hành trang đã đầy!";
            return false;
        }
        if (buyType == 0 && buyCoin > 0 && xu < (long)buyCoin)
        {
            stopReason = "Đã dừng Mua Nhiều: Không đủ Vàng!";
            return false;
        }
        if (buyType == 1 && buyGold > 0 && ((long)luong + (long)luongKhoa) < (long)buyGold)
        {
            stopReason = "Đã dừng Mua Nhiều: Không đủ Ngọc!";
            return false;
        }
        if (buyType == 3 && buySpec > 0 && ((long)luong + (long)luongKhoa) < (long)buySpec)
        {
            stopReason = "Đã dừng Mua Nhiều: Không đủ Ngọc!";
            return false;
        }
        return true;
    }

    [DebuggerHidden]
    public void Dispose()
    {
        if (myGen == activeGen)
        {
            isBuyLoopActive = false;
            activeCoroutine = null;
        }
    }

    public bool MoveNext()
    {
        if (myGen != activeGen || !isBuyLoopActive)
        {
            return false;
        }
        if (state == 0 || state == 1)
        {
            int remaining = count;
            state = -1;
            if (remaining <= 0)
            {
                isBuyLoopActive = false;
                activeCoroutine = null;
                return false;
            }
            GameScr scr = GameScr.getNpcTask();
            if (scr != null && scr.checkClickToCapcha())
            {
                StopActive("Đã dừng Mua Nhiều vì có Captcha.");
                return false;
            }
            Service svc = Service.GetInstance();
            Char me = Char.GetChar();
            if (item == null || item.template == null || svc == null || me == null || me.meDead)
            {
                StopActive(null);
                return false;
            }
            sbyte resolvedType = ResolveBuyType(buyTypeOverride, item.buyCoin, item.buyGold, item.isBuySpec);
            int freeSlots = AutoSkhShopManager.BagFree(me);
            bool stackable = item.template.isUpToUp && AutoSkhShopManager.HasInBag(me, item.template.id);
            bool dlgOpen = GameDialog.instance != null && GameDialog.instance.isVisible;
            string reason;
            if (!CheckCanContinueBuy(me.xu, me.luong, me.luongKhoa, resolvedType, item.buyCoin, item.buyGold, item.buySpec, freeSlots, stackable, dlgOpen, out reason))
            {
                StopActive(reason);
                return false;
            }
            count = remaining - 1;
            boughtSent++;
            lastBuySentMs = TimeUtils.GetCurrentTimeMillis();
            svc.buyItem(resolvedType, item.template.id, 0);
            if (count <= 0)
            {
                isBuyLoopActive = false;
                activeCoroutine = null;
                return false;
            }
            current = new UnityEngine.WaitForSecondsRealtime(1.05f);
            state = 1;
            return true;
        }
        return false;
    }

    [DebuggerHidden]
    private object GetCurrent() { return current; }

    [DebuggerHidden]
    private object GetCurrentNonGeneric() { return current; }

    public void Reset() { throw new System.NotSupportedException(); }
}


