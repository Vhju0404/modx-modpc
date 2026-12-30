// File account_modals.js chứa các hộp thoại Modal cho Tab 1:
// Thêm 1 tài khoản, Nhập nhiều tài khoản (8 định dạng chuẩn), Đổi mật khẩu, Đổi ghi chú, Đổi Proxy và Xóa.
window.AccountModals = (() => {
  const { api, escapeHtml, toast, openModal } = window.MT;

  const IMPORT_FORMATS = [
    ["stt_tk_sv_mk", "STT|TK|SV|MK"],
    ["tk_sv_mk", "TK|SV|MK (Mặc định)"],
    ["stt_tk_sv_mk_note", "STT|TK|SV|MK|NOTE"],
    ["tk_sv_mk_note", "TK|SV|MK|NOTE"],
    ["stt_tk_sv_mk_note_proxy", "STT|TK|SV|MK|NOTE|PROXY"],
    ["tk_sv_mk_note_proxy", "TK|SV|MK|NOTE|PROXY"],
    ["stt_tk_sv_mk_proxy", "STT|TK|SV|MK|PROXY"],
    ["tk_sv_mk_proxy", "TK|SV|MK|PROXY"],
  ];

  function openAddOne(onDone) {
    openModal({
      title: "Thêm 1 tài khoản",
      confirmText: "Thêm tài khoản",
      bodyHtml: `
        <div class="cfg-field"><label>Tài khoản *</label><input id="m-user" class="input" placeholder="Email/SĐT hoặc User123456..." /></div>
        <div class="cfg-field"><label>Mật khẩu (để trống nếu là User ảo)</label><input id="m-pass" type="password" class="input" placeholder="Bỏ trống với tài khoản User..." /></div>
        <div class="cfg-field"><label>Máy chủ (Server) *</label>
          <div style="display:flex;gap:8px;align-items:center">
            <input id="m-sv" type="number" min="1" value="1" class="input" style="width:92px;flex:0 0 92px" />
            <select id="m-sv-preset" class="input" style="flex:1" onchange="const v=this.value;if(v)this.previousElementSibling.value=v;">
              <option value="1">1 · Vũ trụ 1</option><option value="2">2 · Vũ trụ 2</option><option value="3">3 · Vũ trụ 3</option>
              <option value="4">4 · Vũ trụ 4</option><option value="5">5 · Vũ trụ 5</option><option value="6">6 · Vũ trụ 6</option>
              <option value="7">7 · Vũ trụ 7</option><option value="8">8 · Vũ trụ 8</option><option value="9">9 · Vũ trụ 9</option>
              <option value="10">10 · Vũ trụ 10</option><option value="11">11 · Vũ trụ 11</option><option value="12">12 · Vũ trụ 12</option>
              <option value="16">16 · Super 1</option><option value="17">17 · Super 2</option><option value="18">18 · Vũ trụ 13</option>
              <option value="19">19 · VIP 2</option><option value="20">20 · Vũ trụ 14</option><option value="21">21 · Vũ trụ 15</option>
              <option value="22">22 · Super 3</option>
            </select>
          </div>
        </div>
        <div class="cfg-field"><label>Ghi chú (tùy chọn)</label><input id="m-note" class="input" /></div>
        <div class="cfg-field"><label>Proxy (tùy chọn — socks5://user:pass@host:port, http://..., host:port:user:pass)</label><input id="m-proxy" class="input" placeholder="socks5://user:pass@host:port" /></div>
      `,
      onConfirm: async (box) => {
        await api().AddAccount({
          username: box.querySelector("#m-user").value,
          password: box.querySelector("#m-pass").value,
          server: parseInt(box.querySelector("#m-sv").value, 10) || 1,
          note: box.querySelector("#m-note").value,
          proxy: box.querySelector("#m-proxy").value,
        });
        await onDone();
        toast("Thêm tài khoản thành công", "ok");
      },
    });
  }

  function openImportBulk(onDone) {
    const radios = IMPORT_FORMATS.map(([val, label]) =>
      `<label><input type="radio" name="imp-fmt" value="${val}" ${val === "tk_sv_mk" ? "checked" : ""} /> ${escapeHtml(label)}</label>`
    ).join("");

    openModal({
      title: "Nhập nhiều tài khoản (Mỗi tài khoản 1 dòng)",
      confirmText: "Thêm danh sách",
      bodyHtml: `
        <textarea id="m-bulk-text" class="input" rows="8" placeholder="taikhoan1|1|matkhau1&#10;User1000000001||sv4&#10;User1000000002||super3&#10;User1000000003|22"></textarea>
        <div class="format-grid">${radios}</div>
        <label class="inline-check"><input type="checkbox" id="m-bulk-enc" /> Mật khẩu đã được mã hóa sẵn (3DES Base64)</label>
      `,
      onConfirm: async (box) => {
        const format = box.querySelector('input[name="imp-fmt"]:checked').value;
        const count = await api().ImportBulkAccounts({
          rawText: box.querySelector("#m-bulk-text").value,
          format,
          alreadyEncrypted: box.querySelector("#m-bulk-enc").checked,
        });
        await onDone();
        toast(`Thêm thành công ${count} tài khoản`, "ok");
      },
    });
  }

  function openChangePassword(ids) {
    openModal({
      title: `Đổi mật khẩu (${ids.length} tài khoản)`,
      confirmText: "Lưu mật khẩu",
      bodyHtml: `
        <div class="cfg-field"><label>Mật khẩu mới</label><input id="m-new-pw" class="input" /></div>
        <label class="inline-check"><input type="checkbox" id="m-pw-enc" /> Mật khẩu đã được mã hóa sẵn</label>
      `,
      onConfirm: async (box) => {
        await api().ChangePassword(ids, box.querySelector("#m-new-pw").value, box.querySelector("#m-pw-enc").checked);
        toast(`Đã đổi mật khẩu cho ${ids.length} tài khoản`, "ok");
      },
    });
  }

  function openChangeNote(ids, onDone) {
    openModal({
      title: `Đổi ghi chú (${ids.length} tài khoản)`,
      confirmText: "Lưu ghi chú",
      bodyHtml: `<div class="cfg-field"><label>Ghi chú mới</label><input id="m-new-note" class="input" /></div>`,
      onConfirm: async (box) => {
        await api().ChangeNote(ids, box.querySelector("#m-new-note").value);
        await onDone();
        toast(`Đã đổi ghi chú cho ${ids.length} tài khoản`, "ok");
      },
    });
  }

  function openChangeProxy(ids, onDone) {
    let lastCheck = [];
    openModal({
      title: `Đổi Proxy xoay vòng (${ids.length} tài khoản)`,
      confirmText: "Gán Proxy",
      bodyHtml: `
        <textarea id="m-new-proxy" class="input" rows="5" placeholder="socks5://user:pass@host:port&#10;http://user:pass@host:port&#10;socks5:host:port:user:pass&#10;http:host:port:user:pass&#10;host:port:user:pass"></textarea>
        <div class="proxy-check-bar">
          <div class="toolbar-group">
            <button type="button" id="m-btn-check-proxy" class="btn btn-sm btn-accent">🔍 Check Live/Die</button>
            <button type="button" id="m-btn-strip-die" class="btn btn-sm hidden">🧹 Bỏ dòng DIE</button>
          </div>
          <span id="m-proxy-summary" class="muted" style="font-size:11.5px">Nhập danh sách rồi bấm Check để lọc Proxy sống trước khi gán</span>
        </div>
        <div id="m-proxy-results" class="proxy-check-list hidden"></div>
      `,
      onConfirm: async (box) => {
        await api().ChangeProxy(ids, box.querySelector("#m-new-proxy").value);
        await onDone();
        toast(`Đã đổi Proxy cho ${ids.length} tài khoản`, "ok");
      },
    });
    const modalBody = document.getElementById("modal-body");
    if (!modalBody) return;
    const btnCheck = modalBody.querySelector("#m-btn-check-proxy");
    const btnStrip = modalBody.querySelector("#m-btn-strip-die");
    const txt = modalBody.querySelector("#m-new-proxy");
    const summary = modalBody.querySelector("#m-proxy-summary");
    const listBox = modalBody.querySelector("#m-proxy-results");

    if (btnCheck) {
      btnCheck.onclick = async () => {
        const raw = txt.value.trim();
        if (!raw) return toast("Vui lòng nhập ít nhất 1 dòng Proxy để kiểm tra", "err");
        btnCheck.disabled = true;
        btnCheck.textContent = "⏳ Đang check...";
        summary.textContent = "Đang bắt tay SOCKS5/HTTP và đo Exit IP...";
        try {
          lastCheck = (await api().CheckProxyLines(raw)) || [];
          let live = 0, die = 0;
          listBox.innerHTML = "";
          for (const r of lastCheck) {
            if (r.alive) live++; else die++;
            const row = document.createElement("div");
            row.className = "proxy-check-row";
            const label = r.compact || r.raw;
            const badge = r.alive
              ? `<span class="proxy-badge live">● LIVE ${escapeHtml(r.exitIp)} · ${r.latencyMs}ms</span>`
              : `<span class="proxy-badge die" title="${escapeHtml(r.error || "")}">✕ DIE · ${escapeHtml((r.error || "Lỗi").slice(0, 40))}</span>`;
            row.innerHTML = `<span class="proxy-host">#${r.index + 1} ${escapeHtml(label)}</span>${badge}`;
            listBox.appendChild(row);
          }
          listBox.classList.toggle("hidden", lastCheck.length === 0);
          btnStrip.classList.toggle("hidden", die === 0);
          summary.textContent = `Kết quả: ${live} LIVE · ${die} DIE (tổng ${lastCheck.length})`;
          toast(`Check Proxy xong: ${live} LIVE / ${die} DIE`, die > 0 && live === 0 ? "err" : "ok");
        } catch (err) {
          summary.textContent = "Kiểm tra thất bại";
          toast(window.MT.formatErr(err), "err");
        } finally {
          btnCheck.disabled = false;
          btnCheck.textContent = "🔍 Check Live/Die";
        }
      };
    }

    if (btnStrip) {
      btnStrip.onclick = () => {
        const aliveLines = lastCheck.filter((r) => r.alive).map((r) => r.canonical || r.raw);
        txt.value = aliveLines.join("\n");
        btnStrip.classList.add("hidden");
        summary.textContent = `Đã giữ lại ${aliveLines.length} dòng LIVE`;
        toast(`Đã xóa dòng DIE, còn ${aliveLines.length} Proxy sống`, "ok");
      };
    }
  }

  function openConfirmDelete(ids, onDone) {
    openModal({
      title: "Xác nhận xóa tài khoản",
      bodyHtml: `<p>Xóa <strong>${ids.length}</strong> tài khoản đang chọn?</p>`,
      confirmText: "Xóa",
      danger: true,
      onConfirm: async () => {
        await api().DeleteAccounts(ids);
        await onDone();
        toast(`Đã xóa ${ids.length} tài khoản`, "ok");
      },
    });
  }

  function openConfirmDeleteAll(onDone) {
    openModal({
      title: "Xác nhận xóa tất cả",
      bodyHtml: "<p>Bạn có chắc chắn muốn xóa <strong>toàn bộ tài khoản</strong> khỏi danh sách?</p>",
      confirmText: "Xóa tất cả",
      danger: true,
      onConfirm: async () => {
        await api().DeleteAllAccounts();
        await onDone();
        toast("Đã xóa toàn bộ tài khoản", "ok");
      },
    });
  }

  return {
    openAddOne,
    openImportBulk,
    openChangePassword,
    openChangeNote,
    openChangeProxy,
    openConfirmDelete,
    openConfirmDeleteAll,
  };
})();
