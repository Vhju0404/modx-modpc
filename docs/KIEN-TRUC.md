# Kiến trúc hệ thống — MOD X · H TEAM (Mod PC)

## 1. Sơ đồ tổng thể

Hệ thống tách biệt rõ **mã nguồn** tại thư mục gốc và **bản chạy thực tế** tại `Ban_Chay\`, gồm 2 tiến trình giao tiếp nội bộ trên cùng máy:

```text
┌─────────────────────────────────────────────┐
│  ModX_HTeam_ModPC.exe (Go + Wails v2)       │
│  - UI WebView2 4 Tab (embed frontend/)      │
│  - SQLite WAL: Ban_Chay\Data\app.data       │
│  - Launcher: 12 CLI args + lưới 192×208     │
│  - TCP ControlManager: 127.0.0.1:20177      │
└──────────────┬──────────────────▲───────────┘
               │ 12 CLI args      │ TCP HEX(UTF-8) + '\n'
               │ (khởi chạy)      │ (20 phím nhanh + lệnh điều khiển & telemetry)
               ▼                  ▼
┌─────────────────────────────────────────────┐
│  ModX_Game.exe (Unity 2022.3.62f2 Mono C#)  │
│  - 337 file Scripts + BuildModX.cs          │
│  - Đọc Data\version (0.2.8) & LogoOption    │
│  - Ghi tài nguyên Data\Rms & lock Data\Login│
└─────────────────────────────────────────────┘
```

---

## 2. Trình quản lý `ModX_HTeam_ModPC.exe` (Go + Wails v2)

- **Điểm khởi chạy (`main.go`, `app.go`, `app_control.go`)**: Nhúng trực tiếp thư mục `frontend/` qua `//go:embed all:frontend`, biên dịch không cần CGO (`CGO_ENABLED=0`), xuất ra một tệp thực thi duy nhất tại `Ban_Chay\ModX_HTeam_ModPC.exe`.
- **8 gói backend trong `src/`**:
  - `src/chung`: Định nghĩa tên thương hiệu, đường dẫn chạy mặc định (`DefaultBaseDir`, `ResolvePaths`, `EnsureDataDir`), hằng số phiên bản `Data\version = 0.2.8` và logger.
  - `src/crypto`: Mã hóa/giải mã 3DES cục bộ cho mật khẩu lưu trong `Data\app.data` và bộ mã hóa/giải mã `HEX(UTF-8)` cho CLI/Socket.
  - `src/storage`: CSDL SQLite thuần Go (`modernc.org/sqlite`, bật chế độ WAL) quản lý 2 bảng `Users` và `SettingView` tại `Data\app.data`.
  - `src/account`: Nhập/xuất 8 định dạng danh sách tài khoản chuẩn, xử lý gán proxy (`HTTP` / `SOCKS5`).
  - `src/launcher`: Chuẩn bị `Data\Rms`, `Data\Login\<key>`, `Data\port.ini`, `Data\version`; dựng 12 tham số CLI mở `ModX_Game.exe`, đổi tiêu đề cửa sổ sang `ModX_<ID>` và xếp lưới `192×208` qua Win32 API.
  - `src/socket`: Máy chủ TCP ControlManager lắng nghe tại `127.0.0.1:20177` (đọc từ `Data\port.ini`), quản lý phiên kết nối, gửi/nhận 20 phím nhanh + lệnh điều khiển, thu thập telemetry (HP/MP/Sức mạnh/Map/Khu/FPS) và phát sự kiện Boss Radar.
  - `src/upskh`: Luồng tự động Up Set Kích Hoạt (SKH) hoạt động độc lập theo từng phiên.
  - `src/updater`: Tải và giải nén bản cập nhật qua HTTPS từ `Data\update.ini`, kiểm tra chống ZipSlip / ZipBomb và bảo vệ dữ liệu người dùng.

---

## 3. Game Client `ModX_Game.exe` (Unity `2022.3.62f2` Mono C#)

- **Mã nguồn (`client_unity/`)**: Gồm 337 file Scripts C# sạch trong `client_unity/Assets/Scripts/` + `Assets/Editor/BuildModX.cs`, tài nguyên trong `Assets/Resources/`, `Packages/` và `ProjectSettings/`.
- **Runtime trong `Ban_Chay\`**: Gồm `ModX_Game.exe`, `UnityPlayer.dll`, `UnityCrashHandler32.exe`, `ModX_Game_Data\` và `MonoBleedingEdge\`.
- **Tích hợp dữ liệu cục bộ**:
  - Tự động tạo `Data\Rms\` trong `StorageUtil.WriteBytes` khi tải dữ liệu game, loại bỏ tình trạng lặp màn hình `Đang tải`.
  - Kiểm tra tệp `Data\version` (giá trị chuẩn `0.2.8`) và nạp logo tùy biến từ `Data\LogoOption\logo.png`.
  - Đọc/ghi mốc khóa đăng nhập theo định dạng `Data\Login\<user>_sv<server>` để duy trì thời gian chờ relogin 31 giây, tránh bị máy chủ ngắt kết nối khi mở nhiều phiên.

---

## 4. Giao thức Khởi chạy & Điều khiển

### A. 12 tham số CLI chuẩn (`ModX_HTeam_ModPC.exe` -> `ModX_Game.exe`)
Được dựng bởi `src/launcher/args.go` (`BuildLaunchArgs`):

| Vị trí | Tham số | Ý nghĩa |
|---|---|---|
| `0` | `width` | Chiều rộng cửa sổ game (px) |
| `1` | `height` | Chiều cao cửa sổ game (px) |
| `2` | `graphicLevel` | Mức đồ họa (mặc định `-1`) |
| `3` | `fps` | Giới hạn FPS mục tiêu (mặc định `60`; `-2` theo nick, `-1` không giới hạn) |
| `4` | `zoomLevel` | Mức zoom màn hình (mặc định `-1`) |
| `5` | `isConnectLocal` | Bật/tắt kết nối Socket nội bộ (`1` / `0`) |
| `6` | `localIP` | Địa chỉ Socket nội bộ (mặc định `127.0.0.1:20177`) |
| `7` | `isConnectServer` | Bật/tắt kết nối Socket từ xa (`1` / `0`) |
| `8` | `serverIP` | Địa chỉ Socket từ xa (nếu bật) |
| `9` | `HEX(id\|user\|pass\|server)` | Thông tin phiên đăng nhập mã hóa HEX UTF-8 |
| `10` | `HEX(proxy \| "null")` | Cấu hình proxy hoặc `"null"` mã hóa HEX UTF-8 |
| `11` | `HEX(unlockPayload)` | Tham số nhận diện phiên bản MOD X · H TEAM mã hóa HEX UTF-8 |

### B. Giao thức TCP ControlManager (`127.0.0.1:20177`)
- **Đóng khung**: Mỗi gói tin là một dòng văn bản `HEX(UTF-8) + '\n'`.
- **Chức năng**: Đồng bộ trạng thái nhân vật thời gian thực, hỗ trợ **20 phím nhanh + lệnh điều khiển** (kỹ năng, đổi khu, vật phẩm nhanh, NRD, Boss Radar, tự gọi hội quân, Auto Up SKH và lệnh tay).
- **Cổng cấu hình**: Lưu tại `Ban_Chay\Data\port.ini` (mặc định `20177`), tự đồng bộ hai chiều với `SettingView["manager_local"]` giữa Go Socket Server (Tab 2) và Launcher (Tab 1).

---

## 5. Cấu trúc thư mục dữ liệu `Ban_Chay\Data\`

| Đường dẫn | Vai trò | Đưa vào Git / Zip? |
|---|---|---|
| `Data\app.data` (+ `-shm`, `-wal`) | CSDL SQLite WAL lưu tài khoản & cài đặt giao diện | **KHÔNG** (dữ liệu cá nhân) |
| `Data\port.ini` | Cổng TCP ControlManager (mặc định `20177`) | Có (giá trị mặc định) |
| `Data\update.ini` | Địa chỉ nguồn kiểm tra cập nhật HTTPS | Có (mặc định) |
| `Data\version` | Phiên bản dữ liệu client (`0.2.8`) | Có (`0.2.8`) |
| `Data\LogoOption\logo.png` | Logo hiển thị trong Unity Client | Có |
| `Data\Login\` | Tệp khóa cooldown 31s theo từng tài khoản/máy chủ | **KHÔNG** (chỉ tạo thư mục rỗng) |
| `Data\Rms\` | Bộ nhớ đệm tài nguyên tải về của Unity Client | **KHÔNG** (chỉ tạo thư mục rỗng) |
