// File tab_accounts.js quản lý Tab 1: bảng tài khoản, chọn nhiều dòng, menu chuột phải,
// mở game (1 / chọn / khoảng ID / tất cả) và tự lưu cấu hình SettingView.
window.AccountsTab = (() => {
  const { api, escapeHtml, toast, formatErr } = window.MT;
  let allAccounts = [];
  let selectedIds = new Set();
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
    const cfg = await api().GetSettings();
    applySettingsToForm(cfg);
  }

  function applySettingsToForm(cfg) {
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
    document.getElementById("cfg-fps").value = cfg.fps || "30";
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
    toggleConfigBody(cfg.expandConfig !== false);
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
    };
  }

  function scheduleSaveSettings(reloadList = false) {
    pendingReloadList = pendingReloadList || reloadList;
    clearTimeout(saveTimer);
    saveTimer = setTimeout(async () => {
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
        <td>${escapeHtml(acc.proxy)}</td>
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
    ];
    for (const id of ids) {
      const el = document.getElementById(id);
      el.addEventListener("change", () => scheduleSaveSettings(false));
      if (el.tagName === "INPUT" && el.type === "text") {
        el.addEventListener("input", () => scheduleSaveSettings(false));
      }
    }
  }

  async function runLaunch(mode) {
    try {
      clearTimeout(saveTimer);
      const shouldReload = pendingReloadList;
      pendingReloadList = false;
      await api().SaveSettings(collectSettingsFromForm());
      if (shouldReload) await refreshAccounts();
      let report;
      if (mode === "selected") {
        const ids = [...selectedIds].sort((a, b) => a - b);
        if (ids.length === 0) return toast("Hãy chọn ít nhất 1 tài khoản để mở", "err");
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
      toast(`Đã mở ${report.launched} cửa sổ (bỏ qua đang chạy: ${report.skipped})${errNote}`, report.errors?.length ? "err" : "ok");
    } catch (err) {
      toast(formatErr(err), "err");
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

  async function handleContextAction(action) {
    const ids = [...selectedIds].sort((a, b) => a - b);
    if (ids.length === 0) return;

    const modals = window.AccountModals;
    if (action === "launch") return runLaunch("selected");
    if (action === "password") return modals.openChangePassword(ids);
    if (action === "note") return modals.openChangeNote(ids, refreshAccounts);
    if (action === "proxy") return modals.openChangeProxy(ids, refreshAccounts);
    if (action === "delete") {
      return modals.openConfirmDelete(ids, async () => {
        selectedIds.clear();
        await refreshAccounts();
      });
    }
    if (action === "clear-proxy") {
      try {
        await api().ClearProxy(ids);
        await refreshAccounts();
        toast(`Đã xóa Proxy của ${ids.length} tài khoản`, "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    }
  }

  return { init, refreshAccounts, loadSettings };
})();
