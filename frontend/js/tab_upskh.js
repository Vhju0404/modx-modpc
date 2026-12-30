// File tab_upskh.js quản lý Tab 3 (Auto Up Sét Kích Hoạt full engine) và Tab 4 (Thông tin & Cập nhật MOD X · H TEAM).
window.UpSKHAndAboutTab = (() => {
  const { api, escapeHtml, toast, formatErr } = window.MT;
  const SKH_STORAGE_KEY = "modx_modpc_skh_cfg_v26";
  let activeWorkers = [];
  let liveSessions = [];
  let lootLogs = [];

  async function init() {
    restoreSavedSkhForm();
    bindUpSKHEvents();
    bindAboutEvents();
    await refreshActiveUpSKH();
    await loadBrandAndSystem();
  }

  function collectSkhFormConfig() {
    const mapInput = document.getElementById("skh-mapid");
    const parsedMap = parseInt(mapInput.value, 10);
    const farmMode = document.getElementById("skh-mode").value;
    const zoneStrat = document.getElementById("skh-zone-strat").value;
    return {
      sessionId: parseInt(document.getElementById("skh-session").value, 10) || 0,
      planet: document.getElementById("skh-planet").value,
      mapId: Number.isNaN(parsedMap) ? 3 : parsedMap,
      useClientEngine: true,
      farmMode,
      zoneStrategy: zoneStrat,
      fixedZoneId: Math.max(0, parseInt(document.getElementById("skh-fixed-zone").value, 10) || 0),
      maxPlayersInZone: Math.max(0, parseInt(document.getElementById("skh-max-players").value, 10) || 0),
      noExpSwitchSec: Math.max(0, parseInt(document.getElementById("skh-noexp-sec").value, 10) || 0),
      autoAttack: document.getElementById("skh-attack").checked,
      keepSkh: document.getElementById("skh-keep-skh").checked,
      minStarKeep: Math.max(0, parseInt(document.getElementById("skh-min-stars").value, 10) || 0),
      autoStoreHome: document.getElementById("skh-store-home").checked,
      onBoxFull: document.getElementById("skh-box-full").value,
      autoSellTrash: document.getElementById("skh-sell-trash").checked,
      sellItemIds: document.getElementById("skh-sell-ids").value.trim(),
      useClover: document.getElementById("skh-clover").checked,
      usePrivateTicket: farmMode === "private_ticket",
      autoUseTdlt: document.getElementById("skh-tdlt").checked,
      autoReviveHome: document.getElementById("skh-rev-home").checked,
      reviveWithGem: document.getElementById("skh-rev-gem").checked,
      autoRevive: document.getElementById("skh-rev-gem").checked,
      autoAskClanBean: document.getElementById("skh-clan-bean").checked,
      autoBeanHp: Math.max(0, parseInt(document.getElementById("skh-bean-hp").value, 10) || 0),
      autoBeanMp: Math.max(0, parseInt(document.getElementById("skh-bean-mp").value, 10) || 0),
      autoPurpleGrape: Math.max(0, parseInt(document.getElementById("skh-grape").value, 10) || 0),
      autoBuyGoldBar: document.getElementById("skh-buy-bar").checked,
      minGoldForBar: Math.max(500000000, parseInt(document.getElementById("skh-bar-gold").value, 10) || 550000000),
      autoBuyTdlt: document.getElementById("skh-buy-tdlt").checked,
      tdltPackId: parseInt(document.getElementById("skh-tdlt-pack").value, 10) || 1524,
      tdltQty: 1,
      autoBuyClover: document.getElementById("skh-buy-clover").checked,
      cloverQty: 1,
      autoBuyPrivateTicket: document.getElementById("skh-buy-ticket").checked,
      ticketQty: 1,
      autoBuyTitle: document.getElementById("skh-buy-title").checked,
      autoBuyCharm: document.getElementById("skh-buy-charm").checked,
      charmDuration: document.getElementById("skh-charm-dur").value,
      minGemKeep: Math.max(0, parseInt(document.getElementById("skh-min-gem").value, 10) || 0),
      gemLockType: document.getElementById("skh-gem-lock").value,
      autoSwitchZone: zoneStrat !== "stay",
    };
  }

  function saveSkhFormToStorage() {
    try {
      const cfg = collectSkhFormConfig();
      localStorage.setItem(SKH_STORAGE_KEY, JSON.stringify(cfg));
    } catch (_) {}
  }

  function restoreSavedSkhForm() {
    try {
      const raw = localStorage.getItem(SKH_STORAGE_KEY);
      if (!raw) return;
      const c = JSON.parse(raw);
      const setVal = (id, v) => { const el = document.getElementById(id); if (el && v !== undefined && v !== null) el.value = String(v); };
      const setChk = (id, v) => { const el = document.getElementById(id); if (el && v !== undefined) el.checked = !!v; };
      setVal("skh-mode", c.farmMode);
      setVal("skh-planet", c.planet);
      setVal("skh-mapid", c.mapId);
      setVal("skh-zone-strat", c.zoneStrategy);
      setVal("skh-fixed-zone", c.fixedZoneId);
      setVal("skh-max-players", c.maxPlayersInZone);
      setVal("skh-noexp-sec", c.noExpSwitchSec);
      setChk("skh-attack", c.autoAttack);
      setChk("skh-keep-skh", c.keepSkh);
      setVal("skh-min-stars", c.minStarKeep);
      setChk("skh-store-home", c.autoStoreHome);
      setVal("skh-box-full", c.onBoxFull);
      setChk("skh-sell-trash", c.autoSellTrash);
      setVal("skh-sell-ids", c.sellItemIds);
      setChk("skh-clover", c.useClover);
      setChk("skh-tdlt", c.autoUseTdlt);
      setChk("skh-rev-home", c.autoReviveHome);
      setChk("skh-rev-gem", c.reviveWithGem);
      setChk("skh-clan-bean", c.autoAskClanBean);
      setVal("skh-bean-hp", c.autoBeanHp);
      setVal("skh-bean-mp", c.autoBeanMp);
      setVal("skh-grape", c.autoPurpleGrape);
      setChk("skh-buy-bar", c.autoBuyGoldBar);
      setVal("skh-bar-gold", c.minGoldForBar);
      setChk("skh-buy-tdlt", c.autoBuyTdlt);
      setVal("skh-tdlt-pack", c.tdltPackId);
      setChk("skh-buy-clover", c.autoBuyClover);
      setChk("skh-buy-ticket", c.autoBuyPrivateTicket);
      setChk("skh-buy-title", c.autoBuyTitle);
      setChk("skh-buy-charm", c.autoBuyCharm);
      setVal("skh-charm-dur", c.charmDuration);
      setVal("skh-min-gem", c.minGemKeep);
      setVal("skh-gem-lock", c.gemLockType);
    } catch (_) {}
  }

  function bindUpSKHEvents() {
    const planetSel = document.getElementById("skh-planet");
    const mapInput = document.getElementById("skh-mapid");
    const mapByPlanet = { trai_dat: 3, namec: 11, xayda: 17 };
    planetSel.addEventListener("change", () => {
      if (mapByPlanet[planetSel.value] !== undefined) {
        mapInput.value = mapByPlanet[planetSel.value];
      }
      saveSkhFormToStorage();
    });
    mapInput.addEventListener("input", () => {
      const v = parseInt(mapInput.value, 10);
      if (mapByPlanet[planetSel.value] !== undefined && v !== mapByPlanet[planetSel.value]) {
        planetSel.value = "custom";
      }
      saveSkhFormToStorage();
    });

    document.querySelectorAll("#tab-upskh input, #tab-upskh select").forEach((el) => {
      if (el.id === "skh-session") return;
      el.addEventListener("change", saveSkhFormToStorage);
    });

    document.getElementById("btn-skh-start").onclick = async () => {
      const cfg = collectSkhFormConfig();
      saveSkhFormToStorage();
      try {
        const worker = await api().StartUpSKH(cfg);
        await refreshActiveUpSKH();
        const label = worker.sessionId === 0 ? "Tất cả Session" : `Session #${worker.sessionId}`;
        toast(`Đã bật Auto Up SKH (${label}, chế độ ${cfg.farmMode})`, "ok");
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

    const btnClear = document.getElementById("btn-skh-clear-loot");
    if (btnClear) {
      btnClear.onclick = () => { lootLogs = []; renderLootLogs(); };
    }
  }

  async function refreshActiveUpSKH() {
    try {
      const list = (await api().ListActiveUpSKH()) || [];
      renderActiveUpSKH(list);
    } catch (err) {
      toast(formatErr(err), "err");
    }
  }

  function updateLiveSessions(sessions) {
    liveSessions = Array.isArray(sessions) ? sessions : [];
    renderActiveTable();
  }

  function appendLootEvent(ev) {
    if (!ev) return;
    lootLogs.unshift(ev);
    if (lootLogs.length > 80) lootLogs.length = 80;
    renderLootLogs();
  }

  function renderLootLogs() {
    const box = document.getElementById("skh-loot-box");
    if (!box) return;
    if (lootLogs.length === 0) {
      box.innerHTML = '<div class="muted">Chưa có món SKH/Sao mới trong phiên này.</div>';
      return;
    }
    box.innerHTML = lootLogs.map((l) => {
      const isSkh = !!(l.setName && l.setName.trim());
      const cls = isSkh ? "skh-loot-skh" : "skh-loot-star";
      const tag = isSkh
        ? `[SKH ${escapeHtml(l.setName)}${l.stars > 0 ? " · " + l.stars + "★" : ""}]`
        : `[${l.stars}★]`;
      return `<div class="${cls}">[${escapeHtml(l.time || "")}] #${l.sessionId} ${escapeHtml(l.charName || "")} nhặt ${tag} ${escapeHtml(l.itemName || "")}</div>`;
    }).join("");
  }

  function renderActiveUpSKH(list) {
    activeWorkers = Array.isArray(list) ? list : [];
    const badge = document.getElementById("badge-upskh");
    badge.textContent = String(activeWorkers.length);
    badge.classList.toggle("badge-muted", activeWorkers.length === 0);
    renderActiveTable();
  }

  function stateBadgeClass(st) {
    if (st === "FARM") return "skh-live-badge farm";
    if (st === "SHOP" || st === "STORE" || st === "SELL") return "skh-live-badge shop";
    if (st === "BOX_FULL" || st === "IDLE") return "skh-live-badge stop";
    return "skh-live-badge";
  }

  function renderActiveTable() {
    const tbody = document.getElementById("skh-active-tbody");
    const empty = document.getElementById("skh-empty");
    if (!tbody || !empty) return;
    tbody.innerHTML = "";
    empty.classList.toggle("hidden", activeWorkers.length > 0);

    const sessMap = new Map();
    for (const s of liveSessions) sessMap.set(s.id, s);

    for (const w of activeWorkers) {
      const matched = w.sessionId === 0 ? liveSessions : (sessMap.has(w.sessionId) ? [sessMap.get(w.sessionId)] : []);
      if (matched.length === 0) {
        const tr = document.createElement("tr");
        const sessLabel = w.sessionId === 0 ? "Tất cả Session" : `Session #${w.sessionId}`;
        tr.innerHTML = `
          <td><strong>${escapeHtml(sessLabel)}</strong></td>
          <td>Map ${w.mapId}</td>
          <td><span class="skh-live-badge">CHỜ KẾT NỐI</span> · lúc ${escapeHtml(w.startedAt)}</td>
          <td class="muted">—</td>
          <td><button class="btn btn-sm btn-danger-outline">Dừng</button></td>
        `;
        tr.querySelector("button").onclick = () => stopWorker(w.sessionId);
        tbody.appendChild(tr);
        continue;
      }
      for (const s of matched) {
        const tr = document.createElement("tr");
        const fsm = s.skhState || "ACTIVE";
        const loc = s.mapId >= 0 ? `${s.mapName || ("Map " + s.mapId)} (${s.mapId}-K${s.zoneId})` : `Map ${w.mapId}`;
        const stats = `🍀 ${s.luckPct || 0}% · SKH ${s.skhCount || 0} · Sao ${s.starCount || 0}${s.boxSummary ? " · Rương " + s.boxSummary : ""}`;
        tr.innerHTML = `
          <td><strong>#${s.id} ${escapeHtml(s.charName || s.remoteAddr)}</strong></td>
          <td>${escapeHtml(loc)}</td>
          <td><span class="${stateBadgeClass(fsm)}">${escapeHtml(fsm)}</span> ${escapeHtml(s.skhStatus || "")}</td>
          <td>${escapeHtml(stats)}</td>
          <td><button class="btn btn-sm btn-danger-outline">Dừng</button></td>
        `;
        tr.querySelector("button").onclick = () => stopWorker(w.sessionId);
        tbody.appendChild(tr);
      }
    }
  }

  async function stopWorker(sid) {
    try {
      await api().StopUpSKH(sid);
      await refreshActiveUpSKH();
    } catch (err) {
      toast(formatErr(err), "err");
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

  return { init, refreshActiveUpSKH, renderActiveUpSKH, updateLiveSessions, appendLootEvent, renderUpdateProgress, refreshLogs };
})();
