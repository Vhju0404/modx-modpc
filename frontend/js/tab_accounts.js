// File tab_accounts.js quản lý Tab 1: bảng tài khoản, chọn nhiều dòng, menu chuột phải,
// mở game (1 / chọn / khoảng ID / tất cả) và tự lưu cấu hình SettingView.
window.AccountsTab = (() => {
  const { api, escapeHtml, toast, formatErr } = window.MT;
  let allAccounts = [];
  let selectedIds = new Set();
  let proxyCheckMap = new Map();
  let liveSessionByAcc = new Map();
  let saveTimer = null;
  let pendingReloadList = false;

  async function init() {
    bindToolbarEvents();
    bindConfigEvents();
    bindContextMenu();
    await loadSettings();
    await refreshAccounts();
  }

  async function loadSettings() {
    clearTimeout(saveTimer);
    saveTimer = null;
    pendingReloadList = false;
    const cfg = await api().GetSettings();
    applySettingsToForm(cfg);
  }

  function applySettingsToForm(cfg) {
    clearTimeout(saveTimer);
    saveTimer = null;
    pendingReloadList = false;
    document.getElementById("chk-hide-user").checked = !!cfg.hideUsername;
    document.getElementById("chk-hide-proxy").checked = !!cfg.hideProxy;

    const sizeSel = document.getElementById("cfg-size-preset");
    const sizeCustom = document.getElementById("cfg-size-custom");
    if (cfg.sizeClient === "1024 x 600" || cfg.sizeClient === "480 x 320") {
      sizeSel.value = cfg.sizeClient;
      sizeCustom.classList.add("hidden");
    } else {
      sizeSel.value = "custom";
      sizeCustom.value = cfg.sizeClient || "480 x 320";
      sizeCustom.classList.remove("hidden");
    }

    document.getElementById("cfg-zoom").value = cfg.zoomLevel || "-1";
    document.getElementById("cfg-fps").value = cfg.fps || "60";
    document.getElementById("cfg-graphic").value = cfg.graphicLevel || "-1";

    const proxySel = document.getElementById("cfg-proxy-mode");
    const proxyCustom = document.getElementById("cfg-proxy-custom");
    if (cfg.proxyClient === "0" || cfg.proxyClient === "1") {
      proxySel.value = cfg.proxyClient;
      proxyCustom.classList.add("hidden");
    } else {
      proxySel.value = "custom";
      proxyCustom.value = cfg.proxyClient || "";
      proxyCustom.classList.remove("hidden");
    }

    document.getElementById("cfg-exename").value = cfg.exeName || "ModX_";
    document.getElementById("cfg-local-en").checked = !!cfg.localEnabled;
    document.getElementById("cfg-local-addr").value = cfg.localAddr || "127.0.0.1:20177";
    document.getElementById("cfg-ngrok-en").checked = !!cfg.ngrokEnabled;
    document.getElementById("cfg-ngrok-addr").value = cfg.ngrokAddr || "0.tcp.ap.ngrok.io:20177";
    document.getElementById("cfg-captcha-auto").checked = !!cfg.captchaAutoSolve;
    document.getElementById("cfg-captcha-url").value = cfg.captchaUrl || "";
    document.getElementById("cfg-captcha-key").value = cfg.captchaApiKey || "";
    toggleConfigBody(cfg.expandConfig !== false);
    updateSocketWarning();
  }

  function collectSettingsFromForm() {
    const sizeSel = document.getElementById("cfg-size-preset").value;
    const sizeClient = sizeSel === "custom"
      ? (document.getElementById("cfg-size-custom").value.trim() || "480 x 320")
      : sizeSel;

    const proxySel = document.getElementById("cfg-proxy-mode").value;
    const proxyClient = proxySel === "custom"
      ? document.getElementById("cfg-proxy-custom").value.trim()
      : proxySel;

    return {
      hideUsername: document.getElementById("chk-hide-user").checked,
      hideProxy: document.getElementById("chk-hide-proxy").checked,
      sizeClient,
      zoomLevel: document.getElementById("cfg-zoom").value,
      fps: document.getElementById("cfg-fps").value,
      graphicLevel: document.getElementById("cfg-graphic").value,
      proxyClient: proxyClient || "0",
      localEnabled: document.getElementById("cfg-local-en").checked,
      localAddr: document.getElementById("cfg-local-addr").value.trim(),
      ngrokEnabled: document.getElementById("cfg-ngrok-en").checked,
      ngrokAddr: document.getElementById("cfg-ngrok-addr").value.trim(),
      expandConfig: !document.getElementById("config-body").classList.contains("hidden"),
      exeName: document.getElementById("cfg-exename").value.trim() || "ModX_",
      captchaAutoSolve: document.getElementById("cfg-captcha-auto").checked,
      captchaUrl: document.getElementById("cfg-captcha-url").value.trim(),
      captchaApiKey: document.getElementById("cfg-captcha-key").value.trim(),
    };
  }

  function normalizeHostPort(raw, defaultPort = 20177) {
    const s = String(raw || "").trim().toLowerCase();
    if (!s) return "";
    let host = s;
    let port = defaultPort;
    if (s.startsWith("[")) {
      const endBracket = s.indexOf("]");
      if (endBracket !== -1) {
        host = s.slice(1, endBracket);
        const rest = s.slice(endBracket + 1);
        if (rest.startsWith(":")) {
          const p = parseInt(rest.slice(1), 10);
          if (!Number.isNaN(p) && p > 0) port = p;
        }
      }
    } else {
      const firstColon = s.indexOf(":");
      const lastColon = s.lastIndexOf(":");
      if (firstColon !== -1 && firstColon === lastColon) {
        host = s.slice(0, lastColon).trim();
        const p = parseInt(s.slice(lastColon + 1), 10);
        if (!Number.isNaN(p) && p > 0) port = p;
      }
    }
    if (host === "localhost" || host === "::1") host = "127.0.0.1";
    return host ? `${host}:${port}` : "";
  }

  function validateSocketTargets(cfg) {
    const warnings = [];
    const ngrokRaw = (cfg.ngrokAddr || "").trim();
    if (cfg.ngrokEnabled) {
      if (!ngrokRaw || ngrokRaw.toLowerCase() === "0.tcp.ap.ngrok.io:20177") {
        warnings.push("Ngrok / Server đang bật nhưng vẫn dùng địa chỉ mẫu (0.tcp.ap.ngrok.io:20177) hoặc để trống.");
      }
    }
    if (cfg.localEnabled && cfg.ngrokEnabled) {
      const localNorm = normalizeHostPort(cfg.localAddr || "127.0.0.1:20177");
      const ngrokNorm = normalizeHostPort(ngrokRaw);
      if (localNorm && ngrokNorm && localNorm === ngrokNorm) {
        warnings.push(`Socket Local và Ngrok cùng trỏ về ${localNorm} — dễ gây trùng kết nối.`);
      }
    }
    return warnings;
  }

  function updateSocketWarning() {
    const box = document.getElementById("cfg-socket-warn");
    if (!box) return;
    const warnings = validateSocketTargets(collectSettingsFromForm());
    if (warnings.length > 0) {
      box.textContent = "⚠ " + warnings.join(" ");
      box.classList.remove("hidden");
    } else {
      box.textContent = "";
      box.classList.add("hidden");
    }
  }

  function scheduleSaveSettings(reloadList = false) {
    pendingReloadList = pendingReloadList || reloadList;
    clearTimeout(saveTimer);
    saveTimer = setTimeout(async () => {
      saveTimer = null;
      const shouldReload = pendingReloadList;
      pendingReloadList = false;
      try {
        await api().SaveSettings(collectSettingsFromForm());
        if (shouldReload) await refreshAccounts();
      } catch (err) {
        toast(formatErr(err), "err");
      }
    }, 180);
  }

  function toggleConfigBody(expanded) {
    document.getElementById("config-body").classList.toggle("hidden", !expanded);
    document.getElementById("config-arrow").textContent = expanded ? "▼" : "▶";
  }

  async function refreshAccounts() {
    allAccounts = (await api().ListAccounts()) || [];
    const existingIds = new Set(allAccounts.map((a) => a.id));
    selectedIds = new Set([...selectedIds].filter((id) => existingIds.has(id)));
    renderTable();
  }

  function getFilteredAccounts() {
    const query = document.getElementById("acc-search").value.trim().toLowerCase();
    if (!query) return allAccounts;
    return allAccounts.filter((a) =>
      String(a.id).includes(query) ||
      a.username.toLowerCase().includes(query) ||
      String(a.server).includes(query) ||
      (a.note || "").toLowerCase().includes(query)
    );
  }

  function parseCompactProxyView(raw) {
    const s = String(raw || "").trim();
    if (!s) return null;
    if (/^\*+$/.test(s)) return { masked: true };
    const m = s.match(/^(socks5h?|https?):([^:]+):(\d+)(?::([^:]*):(.*))?$/i);
    if (!m) {
      return { scheme: "PROXY", hostPort: s.length > 32 ? s.slice(0, 29) + "..." : s, sessTag: "", sticky: false };
    }
    const scheme = m[1].toLowerCase().startsWith("socks") ? "SOCKS5" : "HTTP";
    const hostPort = `${m[2]}:${m[3]}`;
    const cred = `${m[4] || ""} ${m[5] || ""}`;
    let sessTag = "";
    let sticky = false;
    if (/\{session\}/i.test(cred)) {
      sessTag = "s:auto";
      sticky = true;
    } else {
      const sm = cred.match(/(?:-session-|_session_|session=)([a-z0-9]+)/i);
      if (sm) {
        sessTag = "s:" + sm[1].slice(0, 5);
        sticky = true;
      }
    }
    return { scheme, hostPort, sessTag, sticky };
  }

  function renderProxyCellHtml(acc) {
    const info = parseCompactProxyView(acc.proxy);
    if (!info) return '<span class="muted">—</span>';
    if (info.masked) return '<span class="proxy-pill"><span class="proxy-host">••••••••</span></span>';

    const schemeCls = info.scheme === "HTTP" ? "proxy-scheme http" : "proxy-scheme";
    const sessHtml = info.sessTag ? `<span class="proxy-sess">[${escapeHtml(info.sessTag)}]</span>` : "";
    const tip = `${info.scheme}://${info.hostPort}${info.sessTag ? " (" + info.sessTag + ")" : ""}`;

    let badgeHtml = "";
    const liveSess = liveSessionByAcc.get(acc.id);
    const chk = proxyCheckMap.get(acc.id);
    if (chk && chk.checking) {
      badgeHtml = `<span class="proxy-badge wait">⏳ Check...</span>`;
    } else if (chk) {
      badgeHtml = chk.alive
        ? `<span class="proxy-badge live" title="Proxy LIVE · Exit IP ${escapeHtml(chk.exitIp)}">● ${escapeHtml(chk.exitIp)} · ${chk.latencyMs}ms</span>`
        : `<span class="proxy-badge die" title="${escapeHtml(chk.error || "Proxy DIE")}">✕ DIE</span>`;
    } else if (liveSess && liveSess.exitIp) {
      badgeHtml = `<span class="proxy-badge live" title="Exit IP tab đang chạy (#${liveSess.id})">● ${escapeHtml(liveSess.exitIp)}</span>`;
    }

    return `<div class="proxy-cell" title="${escapeHtml(tip)}">
      <span class="proxy-pill"><span class="${schemeCls}">${escapeHtml(info.scheme)}</span><span class="proxy-host">${escapeHtml(info.hostPort)}</span>${sessHtml}</span>
      ${badgeHtml}
    </div>`;
  }

  function updateLiveSessions(sessions) {
    const next = new Map();
    if (Array.isArray(sessions)) {
      for (const s of sessions) {
        if (s && s.accountId > 0) next.set(s.accountId, s);
      }
    }
    let changed = next.size !== liveSessionByAcc.size;
    if (!changed) {
      for (const [k, v] of next.entries()) {
        const prev = liveSessionByAcc.get(k);
        if (!prev || prev.exitIp !== v.exitIp) { changed = true; break; }
      }
    }
    liveSessionByAcc = next;
    if (changed && allAccounts.length > 0) renderTable();
  }

  function renderTable() {
    const filtered = getFilteredAccounts();

    const tbody = document.getElementById("accounts-tbody");
    tbody.innerHTML = "";
    document.getElementById("accounts-empty").classList.toggle("hidden", filtered.length > 0);

    for (const acc of filtered) {
      const tr = document.createElement("tr");
      tr.dataset.id = String(acc.id);
      if (selectedIds.has(acc.id)) tr.classList.add("selected");
      tr.innerHTML = `
        <td class="col-check"><input type="checkbox" class="row-chk" ${selectedIds.has(acc.id) ? "checked" : ""} /></td>
        <td class="col-id">${acc.id}</td>
        <td>${escapeHtml(acc.username)}</td>
        <td class="col-sv">SV ${acc.server}</td>
        <td>${renderProxyCellHtml(acc)}</td>
        <td>${escapeHtml(acc.note)}</td>
      `;
      tr.addEventListener("click", (e) => onRowClick(acc.id, e));
      tr.addEventListener("contextmenu", (e) => onRowContextMenu(acc.id, e));
      tbody.appendChild(tr);
    }
    updateSelectionUI(filtered);
  }

  function onRowClick(id, e) {
    if (e.target.classList.contains("row-chk") || e.ctrlKey || e.metaKey) {
      if (selectedIds.has(id)) selectedIds.delete(id);
      else selectedIds.add(id);
    } else {
      selectedIds = new Set([id]);
    }
    renderTable();
  }

  function updateSelectionUI(visibleRows) {
    document.getElementById("selected-counter").textContent =
      `Đã chọn: ${selectedIds.size} / ${allAccounts.length} tài khoản (Chuột phải để thao tác nhanh)`;
    const selectAll = document.getElementById("chk-select-all");
    selectAll.checked = visibleRows.length > 0 && visibleRows.every((r) => selectedIds.has(r.id));
  }

  function bindToolbarEvents() {
    const modals = window.AccountModals;
    document.getElementById("btn-add-one").onclick = () => modals.openAddOne(refreshAccounts);
    document.getElementById("btn-import-bulk").onclick = () => modals.openImportBulk(refreshAccounts);
    document.getElementById("btn-check-proxy").onclick = () => runCheckAccountProxies([...selectedIds]);
    document.getElementById("btn-rotate-proxy").onclick = () => runRotateAccountProxies([...selectedIds]);
    document.getElementById("acc-search").addEventListener("input", renderTable);

    document.getElementById("chk-select-all").addEventListener("change", (e) => {
      const visible = getFilteredAccounts();
      if (e.target.checked) visible.forEach((a) => selectedIds.add(a.id));
      else visible.forEach((a) => selectedIds.delete(a.id));
      renderTable();
    });

    document.getElementById("chk-hide-user").addEventListener("change", () => scheduleSaveSettings(true));
    document.getElementById("chk-hide-proxy").addEventListener("change", () => scheduleSaveSettings(true));

    document.getElementById("btn-arrange").onclick = async () => {
      try {
        const count = await api().ArrangeGameWindows();
        toast(`Đã sắp xếp gọn ${count} cửa sổ game`, "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-reset-ids").onclick = async () => {
      try {
        await api().ResetAccountIDs();
        await refreshAccounts();
        toast("Đã sắp xếp lại số thứ tự ID liền mạch", "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-delete-all").onclick = () =>
      modals.openConfirmDeleteAll(async () => {
        selectedIds.clear();
        await refreshAccounts();
      });

    document.getElementById("btn-launch-selected").onclick = () => runLaunch("selected");
    document.getElementById("btn-launch-all").onclick = () => runLaunch("all");
    document.getElementById("btn-launch-range").onclick = () => runLaunch("range");
    document.getElementById("btn-launch-cancel").onclick = async () => {
      try {
        const ok = await api().CancelLaunch();
        if (ok) toast("Đang dừng quá trình mở dàn...");
      } catch (err) { toast(formatErr(err), "err"); }
    };
  }

  function setLaunchingState(launching) {
    for (const id of ["btn-launch-selected", "btn-launch-all", "btn-launch-range", "btn-reset-ids"]) {
      const el = document.getElementById(id);
      if (el) el.disabled = launching;
    }
    const cancelBtn = document.getElementById("btn-launch-cancel");
    if (cancelBtn) cancelBtn.classList.toggle("hidden", !launching);
  }

  function bindConfigEvents() {
    document.getElementById("btn-toggle-config").onclick = () => {
      const hidden = document.getElementById("config-body").classList.contains("hidden");
      toggleConfigBody(hidden);
      scheduleSaveSettings(false);
    };

    document.getElementById("cfg-size-preset").addEventListener("change", (e) => {
      document.getElementById("cfg-size-custom").classList.toggle("hidden", e.target.value !== "custom");
      scheduleSaveSettings(false);
    });
    document.getElementById("cfg-proxy-mode").addEventListener("change", (e) => {
      document.getElementById("cfg-proxy-custom").classList.toggle("hidden", e.target.value !== "custom");
      scheduleSaveSettings(false);
    });

    const ids = [
      "cfg-size-custom", "cfg-zoom", "cfg-fps", "cfg-graphic",
      "cfg-proxy-custom", "cfg-exename", "cfg-local-en", "cfg-local-addr",
      "cfg-ngrok-en", "cfg-ngrok-addr",
      "cfg-captcha-auto", "cfg-captcha-url", "cfg-captcha-key",
    ];
    for (const id of ids) {
      const el = document.getElementById(id);
      const isSocketField = id.startsWith("cfg-local-") || id.startsWith("cfg-ngrok-");
      const isCaptchaInput = id === "cfg-captcha-url" || id === "cfg-captcha-key";
      el.addEventListener("change", () => {
        if (isSocketField) updateSocketWarning();
        if (isCaptchaInput) setCaptchaCheckStatus("", "");
        scheduleSaveSettings(false);
      });
      if (el.tagName === "INPUT" && el.type === "text") {
        el.addEventListener("input", () => {
          if (isSocketField) updateSocketWarning();
          if (isCaptchaInput) setCaptchaCheckStatus("", "");
          scheduleSaveSettings(false);
        });
      }
    }

    const checkBtn = document.getElementById("btn-check-captcha-key");
    if (checkBtn) {
      checkBtn.onclick = () => checkCaptchaKeyNow();
    }
  }

  function setCaptchaCheckStatus(kind, text, titleText = "") {
    const el = document.getElementById("cfg-captcha-status");
    if (!el) return;
    el.classList.remove("ok", "err", "wait", "hidden");
    if (!text) {
      el.textContent = "";
      el.title = "";
      el.classList.add("hidden");
      return;
    }
    el.textContent = text;
    el.title = titleText || text;
    el.classList.add(kind || "wait");
  }

  async function checkCaptchaKeyNow() {
    const btn = document.getElementById("btn-check-captcha-key");
    const rawUrl = document.getElementById("cfg-captcha-url").value.trim();
    const rawKey = document.getElementById("cfg-captcha-key").value.trim();
    if (btn) btn.disabled = true;
    setCaptchaCheckStatus("wait", "Đang kiểm tra...");
    try {
      const res = await api().CheckCaptchaKey(rawUrl, rawKey);
      const summary = res.detail ? `${res.message} · ${res.detail}` : (res.message || "Không rõ kết quả");
      if (res.alive) {
        setCaptchaCheckStatus("ok", `✓ ${summary}`, summary);
        toast(`Captcha: ${summary}`, "ok");
      } else {
        setCaptchaCheckStatus("err", `✕ ${summary}`, summary);
        toast(`Captcha: ${summary}`, "err");
      }
    } catch (err) {
      const msg = formatErr(err);
      setCaptchaCheckStatus("err", `✕ ${msg}`, msg);
      toast(msg, "err");
    } finally {
      if (btn) btn.disabled = false;
    }
  }

  async function runLaunch(mode) {
    if (mode === "selected" && selectedIds.size === 0) {
      return toast("Hãy chọn ít nhất 1 tài khoản để mở", "err");
    }
    setLaunchingState(true);
    try {
      clearTimeout(saveTimer);
      saveTimer = null;
      const shouldReload = pendingReloadList;
      pendingReloadList = false;
      const cfg = collectSettingsFromForm();
      updateSocketWarning();
      const sockWarnings = validateSocketTargets(cfg);
      if (sockWarnings.length > 0) {
        toast(`Cảnh báo Socket: ${sockWarnings[0]}`, "err");
      }
      await api().SaveSettings(cfg);
      if (shouldReload) await refreshAccounts();
      let report;
      if (mode === "selected") {
        const ids = [...selectedIds].sort((a, b) => a - b);
        toast(`Đang mở ${ids.length} tài khoản...`);
        report = await api().LaunchSelected(ids);
      } else if (mode === "all") {
        toast("Đang mở toàn bộ tài khoản...");
        report = await api().LaunchAll();
      } else {
        const fromId = parseInt(document.getElementById("range-from").value, 10) || 1;
        const toId = parseInt(document.getElementById("range-to").value, 10) || 1;
        toast(`Đang mở danh sách từ ID ${fromId} đến ${toId}...`);
        report = await api().LaunchRange(fromId, toId);
      }
      const errNote = report.errors && report.errors.length ? ` · Lỗi: ${report.errors[0]}` : "";
      if (report.cancelled) {
        toast(`Đã dừng mở dàn (${report.launched} đã mở, bỏ qua: ${report.skipped})${errNote}`, report.errors?.length ? "err" : "info");
      } else {
        toast(`Đã mở ${report.launched} cửa sổ (bỏ qua đang chạy: ${report.skipped})${errNote}`, report.errors?.length ? "err" : "ok");
      }
    } catch (err) {
      toast(formatErr(err), "err");
    } finally {
      setLaunchingState(false);
    }
  }

  function onRowContextMenu(id, e) {
    e.preventDefault();
    if (!selectedIds.has(id)) {
      selectedIds = new Set([id]);
      renderTable();
    }
    const menu = document.getElementById("context-menu");
    document.getElementById("ctx-header").textContent = `Đã chọn ${selectedIds.size} tài khoản`;
    menu.classList.remove("hidden");
    menu.style.left = `${Math.min(e.clientX, window.innerWidth - 230)}px`;
    menu.style.top = `${Math.min(e.clientY, window.innerHeight - 230)}px`;
  }

  function bindContextMenu() {
    const menu = document.getElementById("context-menu");
    document.addEventListener("click", () => menu.classList.add("hidden"));
    menu.querySelectorAll("button[data-ctx]").forEach((btn) => {
      btn.addEventListener("click", () => handleContextAction(btn.dataset.ctx));
    });
  }

  async function runCheckAccountProxies(ids) {
    const targetIds = Array.isArray(ids) ? ids.filter((x) => x > 0) : [];
    const btn = document.getElementById("btn-check-proxy");
    const markIds = targetIds.length > 0 ? targetIds : allAccounts.filter((a) => a.proxy).map((a) => a.id);
    if (markIds.length === 0) return toast("Không có tài khoản nào đang gán Proxy để kiểm tra", "err");
    for (const id of markIds) proxyCheckMap.set(id, { checking: true });
    renderTable();
    if (btn) btn.disabled = true;
    try {
      const results = (await api().CheckAccountProxies(targetIds)) || [];
      let live = 0, die = 0;
      for (const r of results) {
        proxyCheckMap.set(r.accountId, r);
        if (r.alive) live++; else die++;
      }
      renderTable();
      toast(`Check Proxy xong: ${live} LIVE · ${die} DIE`, die > 0 && live === 0 ? "err" : "ok");
    } catch (err) {
      for (const id of markIds) proxyCheckMap.delete(id);
      renderTable();
      toast(formatErr(err), "err");
    } finally {
      if (btn) btn.disabled = false;
    }
  }

  async function runRotateAccountProxies(ids) {
    const targetIds = Array.isArray(ids) ? ids.filter((x) => x > 0).sort((a, b) => a - b) : [];
    if (targetIds.length === 0) return toast("Hãy chọn ít nhất 1 tài khoản để đổi IP Proxy", "err");
    const btn = document.getElementById("btn-rotate-proxy");
    if (btn) btn.disabled = true;
    try {
      const rep = await api().RotateAccountProxies(targetIds);
      for (const id of targetIds) proxyCheckMap.delete(id);
      await refreshAccounts();
      const firstNote = rep.items && rep.items.length === 1 ? ` · ${rep.items[0].note}` : "";
      toast(`Đổi IP Proxy: ${rep.rotated}/${rep.total} xoay session, đẩy live ${rep.livePushed} tab${firstNote}`, rep.rotated > 0 || rep.livePushed > 0 ? "ok" : "info");
    } catch (err) {
      toast(formatErr(err), "err");
    } finally {
      if (btn) btn.disabled = false;
    }
  }

  async function handleContextAction(action) {
    const ids = [...selectedIds].sort((a, b) => a - b);
    if (ids.length === 0) return;

    const modals = window.AccountModals;
    if (action === "launch") return runLaunch("selected");
    if (action === "password") return modals.openChangePassword(ids);
    if (action === "note") return modals.openChangeNote(ids, refreshAccounts);
    if (action === "proxy") return modals.openChangeProxy(ids, refreshAccounts);
    if (action === "check-proxy") return runCheckAccountProxies(ids);
    if (action === "rotate-proxy") return runRotateAccountProxies(ids);
    if (action === "delete") {
      return modals.openConfirmDelete(ids, async () => {
        selectedIds.clear();
        await refreshAccounts();
      });
    }
    if (action === "clear-proxy") {
      try {
        await api().ClearProxy(ids);
        for (const id of ids) proxyCheckMap.delete(id);
        await refreshAccounts();
        toast(`Đã xóa Proxy của ${ids.length} tài khoản`, "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    }
  }

  return { init, refreshAccounts, loadSettings, updateLiveSessions };
})();
