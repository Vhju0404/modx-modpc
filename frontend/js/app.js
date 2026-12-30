// File app.js khởi tạo ứng dụng giao diện MOD X · H TEAM — Mod PC,
// điều khiển chuyển 4 tab và lắng nghe sự kiện realtime từ Go backend.
document.addEventListener("DOMContentLoaded", async () => {
  const { onEvent, toast, formatErr } = window.MT;

  document.querySelectorAll(".tab-btn").forEach((btn) => {
    btn.addEventListener("click", () => {
      document.querySelectorAll(".tab-btn").forEach((b) => b.classList.remove("active"));
      document.querySelectorAll(".tab-panel").forEach((p) => p.classList.remove("active"));
      btn.classList.add("active");
      document.getElementById(`tab-${btn.dataset.tab}`).classList.add("active");
      if (btn.dataset.tab === "upskh") window.UpSKHAndAboutTab.refreshActiveUpSKH();
      if (btn.dataset.tab === "about") window.UpSKHAndAboutTab.refreshLogs();
    });
  });

  try {
    await window.MT.waitReady();
    onEvent("socket:status", (st) => {
      window.ControlTab.renderSocketStatus(st);
      if (window.AccountsTab && window.AccountsTab.updateLiveSessions) {
        window.AccountsTab.updateLiveSessions(st ? st.sessions : []);
      }
      if (window.UpSKHAndAboutTab && window.UpSKHAndAboutTab.updateLiveSessions) {
        window.UpSKHAndAboutTab.updateLiveSessions(st ? st.sessions : []);
      }
    });
    onEvent("socket:cmd_error", (ev) => {
      if (!ev) return;
      const sid = ev.sessionId > 0 ? `#${ev.sessionId} ` : "";
      const cmd = ev.command ? ` (${ev.command})` : "";
      toast(`Lệnh ${sid}báo lỗi${cmd}: ${ev.message || "Không xác định"}`, "err");
    });
    onEvent("upskh:changed", (list) => window.UpSKHAndAboutTab.renderActiveUpSKH(list));
    onEvent("skh:loot", (ev) => window.UpSKHAndAboutTab.appendLootEvent(ev));
    onEvent("updater:progress", (p) => window.UpSKHAndAboutTab.renderUpdateProgress(p));
    await window.AccountsTab.init();
    await window.ControlTab.init();
    await window.UpSKHAndAboutTab.init();
  } catch (err) {
    toast(`Khởi tạo giao diện gặp lỗi: ${formatErr(err)}`, "err");
  }
});
