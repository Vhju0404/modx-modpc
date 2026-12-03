// File tab_control.js quản lý Tab 2 (Điều khiển Socket): kỹ năng, khu vực, 20 vật phẩm,
// Ngọc Rồng Đen, điều khiển nhanh, lịch sử lệnh tay ↑/↓ và trạng thái phiên kết nối thời gian thực.
window.ControlTab = (() => {
  const { api, escapeHtml, toast, formatErr } = window.MT;
  let cmdHistory = [];
  let histIndex = -1;
  let lastSessions = [];
  let lastRenderedPort = null;
  let lastRenderedLan = null;

  async function init() {
    buildSkillAndZoneButtons();
    buildNRDStarButtons();
    await loadQuickItems();
    await loadHistory();
    bindControlEvents();
    const status = await api().GetSocketStatus();
    renderSocketStatus(status);
  }

  function currentTargetSession() {
    return parseInt(document.getElementById("sock-target").value, 10) || 0;
  }

  async function sendCmd(cmd) {
    try {
      const count = await api().SendSocketCommand(currentTargetSession(), cmd);
      toast(`Đã gửi "${cmd}" (${count} phiên)`, "ok");
    } catch (err) {
      toast(formatErr(err), "err");
    }
  }

  function buildSkillAndZoneButtons() {
    const skillBox = document.getElementById("skill-buttons");
    for (let i = 0; i < 10; i++) {
      const btn = document.createElement("button");
      btn.className = "btn btn-sm";
      btn.textContent = String(i + 1);
      btn.title = `Gửi skill ${i}`;
      btn.onclick = () => sendCmd(`skill ${i}`);
      skillBox.appendChild(btn);
    }

    const zoneBox = document.getElementById("zone-buttons");
    for (let z = 0; z < 10; z++) {
      const btn = document.createElement("button");
      btn.className = "btn btn-sm";
      btn.textContent = String(z);
      btn.title = `Vào khu ${z}`;
      btn.onclick = () => sendCmd(`zone ${z}`);
      zoneBox.appendChild(btn);
    }
  }

  function buildNRDStarButtons() {
    const box = document.getElementById("nrd-star-buttons");
    for (let star = 1; star <= 7; star++) {
      const btn = document.createElement("button");
      btn.className = "btn btn-sm btn-accent";
      btn.textContent = `${star} Sao`;
      btn.onclick = () => {
        const zone = document.getElementById("nrd-zone").value || "-1";
        const cap = document.getElementById("nrd-capsule").checked ? "1" : "0";
        sendCmd(`gtnrd ${star} ${zone} ${cap}`);
      };
      box.appendChild(btn);
    }
  }

  async function loadQuickItems() {
    const items = (await api().GetQuickItems()) || [];
    const grid = document.getElementById("item-grid");
    grid.innerHTML = "";
    for (const item of items) {
      const btn = document.createElement("button");
      btn.className = "item-btn";
      btn.title = `${item.label} (${item.command})`;
      btn.innerHTML = `<img src="assets/icons/${escapeHtml(item.icon)}" alt="${escapeHtml(item.label)}" />`;
      btn.onclick = () => sendCmd(item.command);
      grid.appendChild(btn);
    }
  }

  async function loadHistory() {
    cmdHistory = (await api().GetCommandHistory()) || [];
    histIndex = cmdHistory.length;
    if (cmdHistory.length > 0) {
      document.getElementById("cmd-raw").value = cmdHistory[cmdHistory.length - 1];
    }
  }

  function bindControlEvents() {
    document.getElementById("btn-sock-restart").onclick = async () => {
      const port = parseInt(document.getElementById("sock-port").value, 10) || 20177;
      const allowLan = document.getElementById("sock-lan").checked;
      try {
        const st = await api().RestartSocketServer(port, allowLan);
        renderSocketStatus(st);
        if (window.AccountsTab && window.AccountsTab.loadSettings) {
          await window.AccountsTab.loadSettings();
        }
        toast(`Đã mở cổng Socket ${st.address}`, "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-sock-stop").onclick = async () => {
      try {
        const st = await api().StopSocketServer();
        renderSocketStatus(st);
        toast("Đã dừng máy chủ Socket");
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("chk-auto-rally-boss").onchange = async (e) => {
      try {
        const st = await api().SetAutoRallyBoss(!!e.target.checked);
        renderSocketStatus(st);
        toast(e.target.checked ? "Đã BẬT Tự gọi hội quân khi thấy Boss" : "Đã TẮT Tự gọi hội quân Boss", "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-rally-boss").onclick = async () => {
      try {
        const sent = await api().RallyToLastBoss();
        toast(`Đã gọi ${sent} phiên hội quân đánh Boss!`, "ok");
      } catch (err) { toast(formatErr(err), "err"); }
    };

    document.getElementById("btn-zone-ok").onclick = () => {
      const z = document.getElementById("zone-num").value.trim();
      if (z === "") return toast("Vui lòng nhập số khu", "err");
      sendCmd(`zone ${z}`);
    };
    document.getElementById("btn-azone").onclick = () => {
      const z = document.getElementById("zone-num").value.trim();
      if (z === "") return toast("Vui lòng nhập số khu", "err");
      sendCmd(`azone ${z}`);
    };
    document.getElementById("btn-szone").onclick = () => sendCmd("szone");

    document.getElementById("btn-swzone").onclick = () => runZoneSearch("swzone");
    document.getElementById("btn-nzone").onclick = () => runZoneSearch("nzone");

    document.getElementById("btn-custom-item").onclick = () => {
      const itemId = document.getElementById("custom-item-id").value.trim();
      if (!itemId) return toast("Vui lòng nhập itemID", "err");
      sendCmd(`item ${itemId}`);
    };
    document.getElementById("btn-cmd-key").onclick = () => {
      const key = document.getElementById("cmd-key").value.trim();
      if (!key) return toast("Vui lòng nhập phím tắt", "err");
      sendCmd(`key ${key}`);
    };
    document.getElementById("btn-cmd-map").onclick = () => {
      const mapId = document.getElementById("cmd-map").value.trim();
      if (!mapId) return toast("Vui lòng nhập Map ID", "err");
      sendCmd(`gomap ${mapId}`);
    };
    document.getElementById("btn-cmd-tele").onclick = () => {
      const target = document.getElementById("cmd-tele").value.trim();
      if (!target) return toast("Vui lòng nhập Tên hoặc ID đồng đội", "err");
      sendCmd(`tele ${target}`);
    };
    document.getElementById("sock-target").addEventListener("change", () => {
      renderLiveSessionsStrip(lastSessions);
    });
    document.getElementById("btn-cmd-follow").onclick = () => {
      const target = document.getElementById("cmd-tele").value.trim();
      sendCmd(target ? `follow ${target}` : "follow");
    };
    document.getElementById("btn-cmd-unfollow").onclick = () => sendCmd("unfollow");
    document.getElementById("btn-cmd-meetup").onclick = () => {
      const mapId = document.getElementById("cmd-map").value.trim() || "15";
      const zone = document.getElementById("zone-num").value.trim();
      const target = document.getElementById("cmd-tele").value.trim();
      const parts = [target ? "meetupfollow" : "meetup", mapId];
      if (zone !== "") parts.push(zone);
      else if (target) parts.push("-1");
      if (target) parts.push(target);
      sendCmd(parts.join(" "));
    };
    document.getElementById("btn-cmd-trade").onclick = () => {
      const target = document.getElementById("cmd-tele").value.trim();
      sendCmd(target ? `trade ${target}` : "trade");
    };

    document.querySelectorAll("#tab-control button[data-cmd]").forEach((btn) => {
      btn.addEventListener("click", () => sendCmd(btn.dataset.cmd));
    });

    const rawInput = document.getElementById("cmd-raw");
    document.getElementById("btn-cmd-raw").onclick = submitCustomCommand;
    rawInput.addEventListener("keydown", (e) => {
      if (e.key === "Enter") {
        e.preventDefault();
        submitCustomCommand();
      } else if (e.key === "ArrowUp" && cmdHistory.length > 0) {
        e.preventDefault();
        histIndex = histIndex <= 0 ? cmdHistory.length - 1 : histIndex - 1;
        rawInput.value = cmdHistory[histIndex];
      } else if (e.key === "ArrowDown" && cmdHistory.length > 0) {
        e.preventDefault();
        histIndex = histIndex >= cmdHistory.length - 1 ? 0 : histIndex + 1;
        rawInput.value = cmdHistory[histIndex];
      }
    });
  }

  async function runZoneSearch(mode) {
    const zonesText = document.getElementById("zone-search-text").value.trim();
    const targetId = currentTargetSession();
    try {
      const count = await api().SendZoneSearch(targetId, mode, zonesText);
      const scope = targetId > 0 ? `phiên #${targetId}` : `${count} phiên`;
      toast(`Đã gửi ${mode} (${zonesText}) tới ${scope}`, "ok");
    } catch (err) { toast(formatErr(err), "err"); }
  }

  async function submitCustomCommand() {
    const input = document.getElementById("cmd-raw");
    const cmd = input.value.trim();
    if (!cmd) return;
    try {
      cmdHistory = (await api().ExecuteCustomCommand(currentTargetSession(), cmd)) || [];
      histIndex = cmdHistory.length;
      toast(`Đã gửi lệnh "${cmd}"`, "ok");
    } catch (err) { toast(formatErr(err), "err"); }
  }

  function renderSocketStatus(st) {
    if (!st) return;
    document.getElementById("badge-sessions").textContent = String(st.count || 0);
    const dot = document.getElementById("socket-dot");
    const mini = document.getElementById("socket-mini");
    dot.className = `status-dot ${st.running ? "online" : "offline"}`;
    mini.textContent = st.running ? `${st.address} (${st.count} Session)` : "Socket tắt";

    const portInput = document.getElementById("sock-port");
    if (st.port > 0 && st.port !== lastRenderedPort && document.activeElement !== portInput) {
      portInput.value = st.port;
      lastRenderedPort = st.port;
    }
    const lanInput = document.getElementById("sock-lan");
    if (Boolean(st.allowLan) !== lastRenderedLan && document.activeElement !== lanInput) {
      lanInput.checked = !!st.allowLan;
      lastRenderedLan = Boolean(st.allowLan);
    }

    const sessions = st.sessions || [];
    lastSessions = sessions;
    syncSessionDropdown("sock-target", sessions);
    syncSessionDropdown("skh-session", sessions);
    renderLiveSessionsStrip(sessions);
    renderBossRadar(st);
  }

  function formatCompactNum(n) {
    const v = Number(n) || 0;
    if (v >= 1e9) return (v / 1e9).toFixed(1) + "Tỉ";
    if (v >= 1e6) return (v / 1e6).toFixed(1) + "Tr";
    if (v >= 1e3) return (v / 1e3).toFixed(0) + "K";
    return String(v);
  }

  function formatSessionLabel(s) {
    if (s.charName) {
      const loc = s.mapName ? `${s.mapName} (${s.mapId}-K${s.zoneId})` : `Map ${s.mapId}-K${s.zoneId}`;
      return `#${s.id} ${s.charName} — ${loc}`;
    }
    return `Session #${s.id} (${s.remoteAddr})`;
  }

  function syncSessionDropdown(selectId, sessions) {
    const sel = document.getElementById(selectId);
    const nextOptions = [
      { value: "0", label: `[Tất cả Session (${sessions.length})]` },
      ...sessions.map((s) => ({ value: String(s.id), label: formatSessionLabel(s) })),
    ];
    const unchanged =
      sel.options.length === nextOptions.length &&
      nextOptions.every((o, idx) => sel.options[idx].value === o.value && sel.options[idx].textContent === o.label);
    if (unchanged) return;

    const prev = sel.value;
    sel.innerHTML = "";
    for (const o of nextOptions) {
      const opt = document.createElement("option");
      opt.value = o.value;
      opt.textContent = o.label;
      sel.appendChild(opt);
    }
    if (nextOptions.some((o) => o.value === prev)) sel.value = prev;
  }

  function renderLiveSessionsStrip(sessions) {
    const grid = document.getElementById("live-sessions-grid");
    if (!grid) return;
    if (!sessions.length) {
      grid.innerHTML = `<span class="boss-radar-idle">Chưa có cửa sổ ModX_Game.exe nào kết nối Socket.</span>`;
      return;
    }
    const curTarget = currentTargetSession();
    grid.innerHTML = sessions.map((s) => {
      const name = s.charName ? escapeHtml(s.charName) : escapeHtml(s.remoteAddr);
      const loc = s.mapId >= 0 ? escapeHtml(`${s.mapName || ("Map " + s.mapId)} (${s.mapId}-K${s.zoneId})`) : "Đang vào game...";
      const meta = s.maxHp > 0 ? `HP ${formatCompactNum(s.hp)} · ${s.fps || 60} FPS` : `Kết nối ${s.connectedAt || ""}`;
      const cls = curTarget === s.id ? "session-pill selected" : "session-pill";
      return `<button type="button" class="${cls}" data-sid="${s.id}" title="Bấm để chọn gửi lệnh riêng cho phiên #${s.id}"><span class="sp-name">#${s.id} ${name}</span><span class="sp-map">${loc}</span><span class="sp-meta">${escapeHtml(meta)}</span></button>`;
    }).join("");
    grid.querySelectorAll(".session-pill").forEach((btn) => {
      btn.onclick = () => {
        const sid = btn.dataset.sid;
        const sel = document.getElementById("sock-target");
        sel.value = sel.value === sid ? "0" : sid;
        renderLiveSessionsStrip(sessions);
      };
    });
  }

  function renderBossRadar(st) {
    const chk = document.getElementById("chk-auto-rally-boss");
    if (chk) chk.checked = !!st.autoRallyBoss;
    const text = document.getElementById("boss-radar-text");
    const btn = document.getElementById("btn-rally-boss");
    if (!text || !btn) return;
    if (!st.lastBoss) {
      text.className = "boss-radar-idle";
      text.textContent = "Đang lắng nghe cảnh báo Boss từ các cửa sổ game...";
      btn.disabled = true;
      return;
    }
    const b = st.lastBoss;
    const svTag = b.serverIndex > 0 ? `[SV ${b.serverIndex}] ` : "";
    text.className = "boss-radar-active";
    text.textContent = `${svTag}[#${b.sessionId} ${b.charName}] thấy ${b.bossName} tại ${b.mapName || ("Map " + b.mapId)} (${b.mapId}-K${b.zoneId}) lúc ${b.foundAt}`;
    btn.disabled = false;
  }

  return { init, renderSocketStatus };
})();
