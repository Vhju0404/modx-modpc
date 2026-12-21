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
        <div class="cfg-field"><label>Tài khoản *</label><input id="m-user" class="input" placeholder="Email / SĐT hoặc User..." /></div>
        <div class="cfg-field"><label>Mật khẩu (để trống nếu là acc User)</label><input id="m-pass" type="password" class="input" placeholder="Bỏ trống nếu tài khoản là User..." /></div>
        <div class="cfg-field"><label>Máy chủ (Server) *</label><input id="m-sv" type="number" min="1" value="1" class="input" /></div>
        <div class="cfg-field"><label>Ghi chú (tùy chọn)</label><input id="m-note" class="input" /></div>
        <div class="cfg-field"><label>Proxy (tùy chọn — http:host:port:user:pass)</label><input id="m-proxy" class="input" /></div>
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
        <textarea id="m-bulk-text" class="input" rows="8" placeholder="taikhoan1|1|matkhau1&#10;User123456|7|&#10;User123456||sv7"></textarea>
        <div class="format-grid">${radios}</div>
        <div class="hint" style="font-size:12px;opacity:.8;margin-top:4px">Acc User (không mật khẩu): nhập dạng <code>User...|SV|</code>, <code>User...|SV</code> hoặc <code>User...||sv7</code> (chọn định dạng TK|SV|MK).</div>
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
    openModal({
      title: `Đổi Proxy xoay vòng (${ids.length} tài khoản)`,
      confirmText: "Gán Proxy",
      bodyHtml: `<textarea id="m-new-proxy" class="input" rows="6" placeholder="http:host:port:user:pass&#10;socks5:host:port:user:pass"></textarea>`,
      onConfirm: async (box) => {
        await api().ChangeProxy(ids, box.querySelector("#m-new-proxy").value);
        await onDone();
        toast(`Đã đổi Proxy cho ${ids.length} tài khoản`, "ok");
      },
    });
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
