// File tab_upskh.js quản lý Tab 3 (Auto Up Sét Kích Hoạt) và Tab 4 (Thông tin & Cập nhật MOD X · H TEAM).
window.UpSKHAndAboutTab = (() => {
  const { api, escapeHtml, toast, formatErr } = window.MT;

  async function init() {
    bindUpSKHEvents();
    bindAboutEvents();
    await refreshActiveUpSKH();
    await loadBrandAndSystem();
  }

  function bindUpSKHEvents() {
    const planetSel = document.getElementById("skh-planet");
    const mapInput = document.getElementById("skh-mapid");
    const mapByPlanet = { trai_dat: 3, namec: 11, xayda: 17 };
    planetSel.addEventListener("change", () => {
      if (mapByPlanet[planetSel.value] !== undefined) {
        mapInput.value = mapByPlanet[planetSel.value];
      }
    });
    mapInput.addEventListener("input", () => {
      const v = parseInt(mapInput.value, 10);
      if (mapByPlanet[planetSel.value] !== undefined && v !== mapByPlanet[planetSel.value]) {
        planetSel.value = "custom";
      }
    });

    document.getElementById("btn-skh-start").onclick = async () => {
      const parsedMap = parseInt(mapInput.value, 10);
      const cfg = {
        sessionId: parseInt(document.getElementById("skh-session").value, 10) || 0,
        planet: planetSel.value,
        mapId: Number.isNaN(parsedMap) ? 3 : parsedMap,
        useClover: document.getElementById("skh-clover").checked,
        cloverIntervalSec: parseInt(document.getElementById("skh-clover-sec").value, 10) || 600,
        usePrivateTicket: document.getElementById("skh-ticket").checked,
        ticketIntervalSec: parseInt(document.getElementById("skh-ticket-sec").value, 10) || 900,
        autoAttack: document.getElementById("skh-attack").checked,
        autoSwitchZone: document.getElementById("skh-zone").checked,
        switchZoneIntervalSec: parseInt(document.getElementById("skh-zone-sec").value, 10) || 60,
        autoRevive: document.getElementById("skh-revive").checked,
        reviveIntervalSec: parseInt(document.getElementById("skh-revive-sec").value, 10) || 10,
      };
      try {
        const worker = await api().StartUpSKH(cfg);
        await refreshActiveUpSKH();
        const label = worker.sessionId === 0 ? "Tất cả Session" : `Session #${worker.sessionId}`;
        toast(`Đã bật Auto Up SKH (${label}, Map ${worker.mapId})`, "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-skh-stop-one").onclick = async () => {
      try {
        const sid = parseInt(document.getElementById("skh-session").value, 10) || 0;
        await api().StopUpSKH(sid);
        await refreshActiveUpSKH();
        toast(`Đã dừng Auto Up SKH cho phiên ${sid === 0 ? "Tất cả" : "#" + sid}`);
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-skh-stop-all").onclick = async () => {
      try {
        await api().StopAllUpSKH();
        await refreshActiveUpSKH();
        toast("Đã dừng toàn bộ luồng Auto Up SKH");
      } catch (err) { toast(formatErr(err), "err"); }
    };
  }

  async function refreshActiveUpSKH() {
    try {
      const list = (await api().ListActiveUpSKH()) || [];
      renderActiveUpSKH(list);
    } catch (err) {
      toast(formatErr(err), "err");
    }
  }

  function renderActiveUpSKH(list) {
    const workers = Array.isArray(list) ? list : [];
    const badge = document.getElementById("badge-upskh");
    badge.textContent = String(workers.length);
    badge.classList.toggle("badge-muted", workers.length === 0);
    const tbody = document.getElementById("skh-active-tbody");
    const empty = document.getElementById("skh-empty");
    tbody.innerHTML = "";
    empty.classList.toggle("hidden", workers.length > 0);

    for (const w of workers) {
      const opts = [];
      if (w.config.useClover) opts.push("Cỏ 4 lá");
      if (w.config.usePrivateTicket) opts.push("Vé riêng tư");
      if (w.config.autoAttack) opts.push("Tàn sát (tansat_on)");
      if (w.config.autoSwitchZone) opts.push("Đổi khu");
      if (w.config.autoRevive) opts.push("Hồi sinh");

      const tr = document.createElement("tr");
      const sessLabel = w.sessionId === 0 ? "Tất cả Session" : `Session #${w.sessionId}`;
      tr.innerHTML = `
        <td><strong>${escapeHtml(sessLabel)}</strong></td>
        <td>Map ${w.mapId}</td>
        <td>${escapeHtml(opts.join(" · "))}</td>
        <td>${escapeHtml(w.startedAt)}</td>
        <td><button class="btn btn-sm btn-danger-outline" data-stop-sid="${w.sessionId}">Dừng</button></td>
      `;
      tr.querySelector("button").onclick = async () => {
        try {
          await api().StopUpSKH(w.sessionId);
          await refreshActiveUpSKH();
        } catch (err) {
          toast(formatErr(err), "err");
        }
      };
      tbody.appendChild(tr);
    }
  }

  function bindAboutEvents() {
    document.getElementById("btn-save-update-url").onclick = async () => {
      const url = document.getElementById("update-url").value.trim();
      try {
        await api().SaveUpdateURL(url);
        if (!url) {
          document.getElementById("update-bar").style.width = "0%";
          document.getElementById("update-msg").textContent = "Chế độ Local — chưa cấu hình URL cập nhật HTTPS.";
          toast("Đã xóa URL cập nhật (chế độ Local)", "ok");
        } else {
          toast("Đã lưu đường dẫn cập nhật vào Data/update.ini", "ok");
        }
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-run-update").onclick = async () => {
      const url = document.getElementById("update-url").value.trim();
      if (!url) {
        document.getElementById("update-bar").style.width = "0%";
        document.getElementById("update-msg").textContent = "Đang chạy chế độ Local — chưa cấu hình URL cập nhật HTTPS.";
        toast("Đang chạy chế độ Local (chưa cấu hình URL cập nhật)", "err");
        return;
      }
      const btn = document.getElementById("btn-run-update");
      btn.disabled = true;
      try {
        const files = await api().StartUpdate(url);
        toast(`Cập nhật thành công (${files} tệp)`, "ok");
      } catch (err) {
        toast(formatErr(err), "err");
      } finally {
        btn.disabled = false;
      }
    };

    document.getElementById("btn-refresh-logs").onclick = refreshLogs;
  }

  async function loadBrandAndSystem() {
    const brand = await api().GetBrandInfo();
    document.getElementById("brand-name").textContent = brand.appName;
    document.getElementById("brand-ver").textContent = brand.version;
    const editionEl = document.getElementById("brand-edition");
    if (editionEl) editionEl.textContent = brand.edition || "MOD X · H TEAM · Open Source (Free 100%)";

    const links = [
      ["Trang chủ MOD X · H TEAM", brand.website],
      ["Hướng dẫn sử dụng", brand.guideUrl],
      ["Báo lỗi & Hỗ trợ", brand.supportUrl],
    ].filter(([, u]) => u && u.trim());
    const linkHost = document.getElementById("brand-links");
    linkHost.innerHTML = "";
    if (links.length === 0) {
      const localNote = document.createElement("span");
      localNote.className = "muted";
      localNote.textContent = "Chế độ chạy nội bộ (Local / Offline) — không dùng liên kết ngoài.";
      linkHost.appendChild(localNote);
    } else {
      for (const [label, url] of links) {
        const btn = document.createElement("button");
        btn.className = "btn btn-sm";
        btn.textContent = label;
        btn.onclick = () => api().OpenExternalURL(url).catch((e) => toast(formatErr(e), "err"));
        linkHost.appendChild(btn);
      }
    }

    const paths = await api().GetAppPaths();
    document.getElementById("sys-paths").innerHTML = `
      <div><strong>Thư mục chạy:</strong> ${escapeHtml(paths.baseDir)}</div>
      <div><strong>CSDL tài khoản:</strong> ${escapeHtml(paths.dbPath)}</div>
      <div><strong>Tệp game NRO:</strong> ${escapeHtml(paths.gameExe)}</div>
    `;

    const savedUrl = (await api().GetUpdateURL()) || "";
    document.getElementById("update-url").value = savedUrl;
    if (!savedUrl) {
      document.getElementById("update-msg").textContent = "Chế độ Local — sẵn sàng (hoặc nhập URL HTTPS để cập nhật).";
    }
    await refreshLogs();
  }

  function renderUpdateProgress(p) {
    if (!p) return;
    document.getElementById("update-bar").style.width = `${Math.max(0, Math.min(100, p.percent || 0))}%`;
    document.getElementById("update-msg").textContent = p.message || "";
  }

  async function refreshLogs() {
    try {
      const logs = (await api().GetRecentLogs()) || [];
      const box = document.getElementById("log-box");
      box.innerHTML = logs.map((l) =>
        `<div class="log-line-${escapeHtml(l.level)}">[${escapeHtml(l.time)}][${escapeHtml(l.scope)}] ${escapeHtml(l.message)}</div>`
      ).join("") || '<div class="muted">Chưa có nhật ký nào.</div>';
      box.scrollTop = box.scrollHeight;
    } catch (err) {
      toast(formatErr(err), "err");
    }
  }

  return { init, refreshActiveUpSKH, renderActiveUpSKH, renderUpdateProgress, refreshLogs };
})();
