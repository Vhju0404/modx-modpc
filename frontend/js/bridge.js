// File bridge.js bao bọc lời gọi tới backend Go (Wails v2), hàm chống XSS escapeHtml,
// thông báo Toast và hộp thoại Modal dùng chung cho toàn bộ giao diện.
window.MT = (() => {
  function api() {
    if (!window.go || !window.go.main || !window.go.main.App) {
      throw new Error("Không tìm thấy cầu nối Wails Go backend");
    }
    return window.go.main.App;
  }

  // waitReady chờ cầu nối Wails Go sẵn sàng trước khi gọi API khởi tạo giao diện.
  async function waitReady(timeoutMs = 5000) {
    const start = Date.now();
    while (Date.now() - start < timeoutMs) {
      if (window.go && window.go.main && window.go.main.App) return;
      await new Promise((r) => setTimeout(r, 25));
    }
    throw new Error("Quá thời gian chờ kết nối Wails Go backend");
  }

  function onEvent(eventName, handler) {
    if (window.runtime && typeof window.runtime.EventsOn === "function") {
      window.runtime.EventsOn(eventName, handler);
    }
  }

  // escapeHtml mã hóa ký tự đặc biệt HTML để chống XSS khi hiển thị dữ liệu người dùng.
  function escapeHtml(value) {
    return String(value ?? "")
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;")
      .replace(/"/g, "&quot;")
      .replace(/'/g, "&#39;");
  }

  function toast(message, kind = "info") {
    const host = document.getElementById("toast-container");
    const el = document.createElement("div");
    el.className = `toast ${kind}`;
    el.textContent = message;
    host.appendChild(el);
    setTimeout(() => el.remove(), 3400);
  }

  function formatErr(err) {
    if (!err) return "Có lỗi không xác định";
    return typeof err === "string" ? err : err.message || String(err);
  }

  function openModal({ title, bodyHtml, confirmText = "Xác nhận", onConfirm, danger = false }) {
    const backdrop = document.getElementById("modal-backdrop");
    const titleEl = document.getElementById("modal-title");
    const bodyEl = document.getElementById("modal-body");
    const footEl = document.getElementById("modal-foot");

    titleEl.textContent = title;
    bodyEl.innerHTML = bodyHtml;
    footEl.innerHTML = "";

    const cancelBtn = document.createElement("button");
    cancelBtn.className = "btn";
    cancelBtn.type = "button";
    cancelBtn.textContent = "Đóng";
    cancelBtn.onclick = closeModal;

    const okBtn = document.createElement("button");
    okBtn.className = danger ? "btn btn-danger-outline" : "btn btn-primary";
    okBtn.type = "button";
    okBtn.textContent = confirmText;
    okBtn.onclick = async () => {
      okBtn.disabled = true;
      try {
        const shouldClose = await onConfirm(bodyEl);
        if (shouldClose !== false) closeModal();
      } catch (err) {
        toast(formatErr(err), "err");
      } finally {
        okBtn.disabled = false;
      }
    };

    footEl.append(cancelBtn, okBtn);
    backdrop.classList.remove("hidden");
  }

  function closeModal() {
    document.getElementById("modal-backdrop").classList.add("hidden");
  }

  document.getElementById("modal-close").addEventListener("click", closeModal);
  document.getElementById("modal-backdrop").addEventListener("click", (e) => {
    if (e.target.id === "modal-backdrop") closeModal();
  });

  return { api, waitReady, onEvent, escapeHtml, toast, formatErr, openModal, closeModal };
})();
