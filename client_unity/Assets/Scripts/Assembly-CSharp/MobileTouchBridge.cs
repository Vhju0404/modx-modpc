// MobileTouchBridge — MOD X - H TEAM (ModX_Game).
// Bộ tiếp nhận cảm ứng riêng cho Android/iOS (!Main.isPC):
// - Đọc trực tiếp Input.touches (khóa theo primary fingerId, tránh ngón thứ 2 giật tọa độ D-pad/nút).
// - Fallback sang Input.GetMouseButton(0) khi không có touch (giữ hoạt động mượt trên Emulator chuột).
// - Đệm hàng đợi sự kiện Press/Move/Release để cú chạm nhanh (Began + Ended cùng 1 frame) không bị nuốt trước khi GameCanvas.OpenMenu() xử lý.
using System;
using UnityEngine;

public static class MobileTouchBridge
{
    private enum PointerEventKind
    {
        None = 0,
        Press = 1,
        Move = 2,
        Release = 3,
    }

    private struct QueuedPointerEvent
    {
        public PointerEventKind Kind;
        public int X;
        public int Y;
    }

    private const int MaxQueuedEvents = 8;
    private static readonly QueuedPointerEvent[] s_queue = new QueuedPointerEvent[MaxQueuedEvents];
    private static int s_head;
    private static int s_count;

    private static int s_activeFingerId = -1;
    private static bool s_mouseFallbackActive;
    private static int s_lastPolledFrame = -1;

    public static void Reset()
    {
        s_head = 0;
        s_count = 0;
        s_activeFingerId = -1;
        s_mouseFallbackActive = false;
        s_lastPolledFrame = -1;
    }

    private static void ToCanvasCoords(Vector2 screenPos, out int cx, out int cy)
    {
        int z = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
        cx = (int)(screenPos.x / z);
        cy = (int)((Screen.height - screenPos.y) / z) + mGraphics.addYWhenOpenKeyBoard;
    }

    private static void Enqueue(PointerEventKind kind, Vector2 screenPos)
    {
        int cx, cy;
        ToCanvasCoords(screenPos, out cx, out cy);

        // Coalesce consecutive Move events to avoid backlog during drag.
        if (kind == PointerEventKind.Move && s_count > 0)
        {
            int tailIdx = (s_head + s_count - 1) % MaxQueuedEvents;
            if (s_queue[tailIdx].Kind == PointerEventKind.Move)
            {
                s_queue[tailIdx].X = cx;
                s_queue[tailIdx].Y = cy;
                return;
            }
        }

        if (s_count >= MaxQueuedEvents)
        {
            // Drop oldest Move if full, never drop Press/Release silently when possible.
            s_head = (s_head + 1) % MaxQueuedEvents;
            s_count--;
        }

        int insertIdx = (s_head + s_count) % MaxQueuedEvents;
        s_queue[insertIdx] = new QueuedPointerEvent { Kind = kind, X = cx, Y = cy };
        s_count++;
    }

    public static void PollInUpdate()
    {
        if (Main.isPC) return;
        int curFrame = Time.frameCount;
        if (s_lastPolledFrame == curFrame) return;
        s_lastPolledFrame = curFrame;

        int touchCount = Input.touchCount;
        if (touchCount > 0)
        {
            s_mouseFallbackActive = false;
            if (s_activeFingerId < 0)
            {
                // Prefer a newly begun touch; otherwise pick the first active touch.
                int pickedIdx = -1;
                for (int i = 0; i < touchCount; i++)
                {
                    if (Input.GetTouch(i).phase == TouchPhase.Began)
                    {
                        pickedIdx = i;
                        break;
                    }
                }
                if (pickedIdx < 0) pickedIdx = 0;
                Touch t = Input.GetTouch(pickedIdx);
                s_activeFingerId = t.fingerId;
                Enqueue(PointerEventKind.Press, t.position);
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    Enqueue(PointerEventKind.Release, t.position);
                    s_activeFingerId = -1;
                }
                return;
            }

            bool foundActive = false;
            for (int i = 0; i < touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.fingerId != s_activeFingerId) continue;
                foundActive = true;
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    Enqueue(PointerEventKind.Release, t.position);
                    s_activeFingerId = -1;
                }
                else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    Enqueue(PointerEventKind.Move, t.position);
                }
                break;
            }
            if (!foundActive)
            {
                s_activeFingerId = -1;
            }
            return;
        }

        if (s_activeFingerId >= 0)
        {
            // Finger vanished without Ended event (e.g., OS gesture interrupt).
            s_activeFingerId = -1;
            Enqueue(PointerEventKind.Release, Input.mousePosition);
            return;
        }

        // Mouse fallback (Android Emulator / USB mouse on Android).
        if (Input.GetMouseButtonDown(0))
        {
            s_mouseFallbackActive = true;
            Enqueue(PointerEventKind.Press, Input.mousePosition);
        }
        else if (s_mouseFallbackActive && Input.GetMouseButton(0))
        {
            Enqueue(PointerEventKind.Move, Input.mousePosition);
        }
        if (Input.GetMouseButtonUp(0))
        {
            s_mouseFallbackActive = false;
            Enqueue(PointerEventKind.Release, Input.mousePosition);
        }
    }

    // Gọi ngay trước ServerConfig.manager.OpenMenu() trong FixedUpdate:
    // Mỗi tick rút tối đa 1 chuyển trạng thái chính (Press -> Move -> Release) để cú chạm nhanh
    // trong cùng 1 frame vẫn được GameCanvas nhìn thấy đủ Press ở tick N và Release ở tick N+1.
    public static void DispatchOneStepForTick()
    {
        if (Main.isPC || s_count <= 0 || ServerConfig.manager == null) return;

        QueuedPointerEvent ev = s_queue[s_head];
        s_head = (s_head + 1) % MaxQueuedEvents;
        s_count--;

        switch (ev.Kind)
        {
            case PointerEventKind.Press:
                ServerConfig.manager.handlePointerPress(ev.X, ev.Y);
                break;
            case PointerEventKind.Move:
                ServerConfig.manager.handlePointerMove(ev.X, ev.Y);
                break;
            case PointerEventKind.Release:
                ServerConfig.manager.pointerDragged(ev.X, ev.Y);
                break;
        }
    }
}
