<p align="center">
  <img src="build/promo_banner.png" alt="MOD X · H TEAM — Mod PC Full Auto 24/7 (Ngọc Rồng Online)" width="100%" />
</p>

# MOD X · H TEAM — Mod PC Full Auto 24/7 (v2.0.8)

> 🚀 **Điểm mới v2.0.8:**
> - **Vá dứt điểm `Dọn Rác`, `Mua TDLT` (+ nút `Mua Ngay`), `Mua Thỏi Vàng` & lỗi sinh đôi `Auto SKH` (`AutoTrainShopHelper`):** chạy độc lập kể cả khi tắt Tàn Sát/Goback; đi đúng hành tinh (`TĐ M0 Bunma / NM M7 Dende / XD M14 Appule`); mở shop tươi (`ShopOpenNonce`); bán rác 2 bước `cmd=7` qua hàng đợi không kẹt popup + bảo vệ tuyệt đối SKH/cường hóa/đồ khóa/TĐLT/Porata/Capsule/Vé riêng tư/Thỏi vàng; mua TĐLT đủ 3 gói `521/1523/1524` ở Santa Map 5 kèm tự điền modal số lượng `cmd=-125`, xác minh trừ ngọc/tăng giờ thật & tự bật TĐLT; nới rộng hộp thoại Dọn Rác không đè chữ, tự chốt ô nhập số.
> - **Vá triệt để `Auto Nhặt` — `"Không Nhặt Đồ Của Người Khác"` (`AutoPickupHelper`):** đổi đúng nhãn mặc định **BẬT xanh** (chặn hiểu ngược), khóa 1 hàm SSOT chỉ nhặt đúng đồ mình (`me.cID` / đệ `-me.cID`), chặn tuyệt đối đồ người khác & đồ rơi công khai (`other / 0 / -1`), kiểm đủ `D/S ItemID Nhặt/Loại Trừ` cả khi đã có `itemFocus`, blacklist đa ô `15s` ngay khi server từ chối nhặt và di chuyển an toàn khi không TĐLT.
> - **Kế thừa trọn bộ v2.0.7:** phím tắt nhanh Tàn Sát **`F5`** (`0ms` Glass toast, xoay phím `F5 / ~ / F6 / [ / ] / Tắt`), Anti-KS bám quái sống gần nhất & gỡ né `0ms` + công tắc **KS Vàng**, vá đánh thường Không TĐLT `0` kick *"Lỗi đa mục tiêu"*, Tàn Sát AIMD sàn động `415–560ms`, Log Up Vàng SSOT, Auto Vứt Đồ `20/20`, Vé riêng tư, Fresh DNS 22 SV & Auto-Updater tự tráo EXE đang chạy.

Bộ công cụ quản lý đa tài khoản (**Go + Wails v2**) kết hợp Game Client Ngọc Rồng Online (**Unity `2022.3.62f2` Mono C#**) mã nguồn mở **100%** chính chủ **MOD X · H TEAM (`HX`)**.

> 🔓 **100% FULL MÃ NGUỒN MỞ — NÓI KHÔNG VỚI KEYLOG:**
> Toàn bộ mã nguồn Go QLTK và 341 file C# Unity Client đều công khai sạch 100% tại repo này, không obfuscate, không kiểm tra key, tự build lại từ đầu bằng `scripts\tu-kiem-tra.ps1` và `scripts\build-unity.ps1`. **Không rành đọc code? Cứ quăng thẳng link GitHub này cho AI (ChatGPT / Gemini / Claude) soi sạch từng dòng trước khi dùng!**

---

## ✨ Điểm nổi bật

### 1. Trình quản lý đa tài khoản `ModX_HTeam_ModPC.exe` (Go + Wails v2 — 4 Tab)
- **Tab 1 — Quản lý tài khoản:** Thêm lẻ hoặc nhập hàng loạt **8 định dạng chuẩn**, che tài khoản/proxy, gán Proxy xoay vòng (`HTTP` / `SOCKS5`), mở game theo chọn / khoảng ID / toàn bộ kèm nút **Dừng mở dàn**, chống mở đúp theo PID + tiêu đề, xếp lưới cửa sổ Win32 `192×208`.
- **Tab 2 — Điều khiển Dual-Socket 20177 & Boss Radar:** Giao thức TCP `UTF8-HEX + '\n'` thời gian thực (`127.0.0.1:20177`), hiển thị trạng thái HP/MP/SM/Map/Khu/FPS từng tab, **20 nút Vật phẩm/Cờ/Hợp thể/GLT nhanh**, chia khu thông minh `swzone` / `nzone`, **Boss Radar** nhận `[SV N]` và tự gọi hội quân **chỉ trong cùng Server**, toast báo lỗi lệnh `CMD_ERR|`.
- **Tab 3 — Auto Up SKH (FSM State-Driven phía Go):** Hỗ trợ 3 hành tinh (Trái Đất `Map 3`, Namếc `Map 11`, Xayda `Map 17`) & Map tùy chọn; chờ đúng `mapID` mới bật tàn sát & dùng Cỏ 4 lá (`1635`) / Vé riêng tư (`1825`) có cooldown chống đốt đồ khi văng map, tự hồi sinh + quay lại bãi, chặn xung đột `sessionId 0` vs `k`.
- **Tab 4 — Thông tin & Tự động cập nhật HTTPS:** Cập nhật trực tiếp từ GitHub Releases với chống ZipSlip/ZipBomb và bảo vệ cứng `Data\app.data*`, `Data\Login\*`, `Data\Rms\*`.

### 2. Game Client `ModX_Game.exe` (Unity `2022.3.62f2` Mono C# — 12 Cụm Auto Thực Chiến)
- **Trọng tài điều phối `AutoControlArbiter` (11 chế độ):** Phân tầng ưu tiên chuẩn (`NrdRecall → Meetup → SpecialTrain → DailyTask → Whis/Boss/Yardrat/AttackChar/Stun → Train → IdleMove`), tự nhường tay lái không tranh map hay ghi đè cờ đánh nhanh.
- **Full Auto All-In-One:**
  - **Auto Map (XMap BFS + 1-Capsule)**, **Auto Move** (theo người ôm NRD, chạy/nhảy qua lại, chống MKN).
  - **Auto Train + Goback:** 8 submenu (Tàn sát BFS 8 hướng / TĐLT, né siêu quái, đổi khu trống, Goback hồi KI, Dọn rác bảo vệ đồ `$`, Mua TĐLT & Thỏi vàng tại Santa, Bùa Kilis, Log Up Vàng).
  - **Auto Nhiệm Vụ Hằng Ngày Bò Mộng:** Tự nhận/trả/hủy đủ 3 loại NV (Hạ quái, Nhặt vàng, Hạ người), chống kẹt menu `> 5s`.
  - **Auto Boss / Auto Whis (`LV:1..3`) / Up Yardrat (Round-Robin) / Overlay 10 nhóm Boss.**
  - **Auto Combat / Up Skill Đặc Biệt (`Map 129`) / Auto Khống Chế / Chống Sock Damage Xayda / Bom Nhanh** (tách riêng khỏi Skill 5) & **Auto Attack Char / Cover Sáo**.
  - **Auto Nhặt** (chống kẹt 5 lần skip `5s`, nhặt NRD), **Auto Item** (24 buff + 2 set đồ nhanh), **Đóng Sách Cũ**, **Auto Đậu Thần**, **Cộng Chỉ Số**, **Pha Lê Hóa & Bán Thỏi Vàng**, **Auto Up Đệ & Hợp Thể Porata**, **NRD Huýt Sáo (ĐHVT 23) & X7 HP**.
- **An toàn đa tab 24/7:** Khóa liên tiến trình `Named Mutex` + ghi nguyên tử (`CrossProcessFileIo`), giữ nguyên `Data\Rms\` khi đổi zoom, khóa chống spam đăng nhập `31s` (`Data\Login\`), **30 phím tắt** + hệ thống lệnh chat gọn không nuốt chat thường.

---

## ⚡ Chạy nhanh trong 3 bước

1. Tải bản đóng gói sạch **`ModX_HTeam_ModPC.zip`** tại mục [**Releases**](https://github.com/Vhju0404/modx-modpc/releases/latest) (hoặc tải 1 chạm từ cổng web MOD X · H TEAM).
2. Chuột phải vào file `.zip` chọn **Giải nén (Extract All)** ra một thư mục riêng (ví dụ `C:\ModX_ModPC\`) — không chạy trực tiếp bên trong WinRAR.
3. Mở **`ModX_HTeam_ModPC.exe`** → thêm tài khoản ở Tab 1 → chọn FPS/Kích thước/Proxy (nếu cần) → bấm **Đăng nhập**!

> **Lưu ý:** Luôn giữ nguyên các thư mục `ModX_Game_Data\`, `MonoBleedingEdge\`, `Data\`, `Backgrounds\`, `CaptureScreen\` cùng cấp với `ModX_HTeam_ModPC.exe`.

---

## 📂 Cấu trúc dự án

```text
mod pc/
├── main.go, app.go, app_control.go   # Điểm khởi chạy & cầu nối Wails v2 -> ModX_HTeam_ModPC.exe
├── src/                              # Backend Go thuần (CGO_ENABLED=0):
│   ├── account/                      #   Nhập/xuất 8 định dạng chuẩn, quản lý danh sách tài khoản
│   ├── chung/                        #   Cấu hình thương hiệu, đường dẫn Data/, Data\Rms, Data\Login
│   ├── crypto/                       #   Mã hóa 3DES mật khẩu cục bộ (Data\app.data) & mã hóa HEX
│   ├── launcher/                     #   Mở ModX_Game.exe (12 tham số CLI), xếp lưới cửa sổ 192×208
│   ├── socket/                       #   Máy chủ TCP ControlManager (cổng 20177, 20 phím nhanh, Boss Radar)
│   ├── storage/                      #   CSDL SQLite thuần Go (Data\app.data: Users & SettingView)
│   ├── updater/                      #   Cập nhật qua HTTPS có chặn ZipSlip / ZipBomb
│   └── upskh/                        #   Auto Up SKH State-Driven FSM (3 hành tinh + Map tùy chỉnh)
├── frontend/                         # Giao diện 4 Tab HTML/CSS/Vanilla JS nhúng trực tiếp vào EXE
├── build/                            # Icon, winres.json, logo client & promo_banner.png
├── client_unity/                     # Mã nguồn Unity 2022.3.62f2 Mono C# -> ModX_Game.exe
├── scripts/                          # build-unity.ps1 | tu-kiem-tra.ps1 | dong-goi.ps1
└── docs/                             # Tài liệu kiến trúc, quyết định kỹ thuật & vận hành
```

---

## 🛠️ Hướng dẫn Build, Kiểm tra & Đóng gói từ Source

**Yêu cầu:** Go `1.27+` (build QLTK) và Unity `2022.3.62f2` kèm module **Windows Build Support (Mono)** (nếu build lại Client game).

```powershell
# 1. Build Unity Client -> Ban_Chay\ModX_Game.exe
powershell -ExecutionPolicy Bypass -File .\scripts\build-unity.ps1

# 2. Kiểm tra Go/JS/Roslyn C#, chạy unit test & build Ban_Chay\ModX_HTeam_ModPC.exe
powershell -ExecutionPolicy Bypass -File .\scripts\tu-kiem-tra.ps1

# 3. Đóng gói sạch -> dist\ModX_HTeam_ModPC.zip (kèm kiểm chứng giải nén & SHA-256)
powershell -ExecutionPolicy Bypass -File .\scripts\dong-goi.ps1
```

---

## 🔒 Bảo mật & Giấy phép
- Mật khẩu lưu cục bộ trong `Data\app.data` (mã hóa 3DES), tuyệt đối không gửi ra máy chủ bên ngoài ngoài kết nối NRO chính thức / Proxy người dùng tự nhập.
- Phát hành miễn phí theo giấy phép mã nguồn mở trong tệp `LICENSE`.
