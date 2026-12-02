# MOD X · H TEAM — Mod PC (Open Source v2.0.0)

Bộ công cụ quản lý đa tài khoản (**Go + Wails v2**) và Game Client Ngọc Rồng Online (**Unity `2022.3.62f2` Mono C#**) mã nguồn mở **100%** chính chủ **MOD X · H TEAM (`HX`)**.

- **Miễn phí & Mã nguồn mở 100%**: Không kiểm tra key, không khóa bản quyền, không gửi thông tin máy ra bên ngoài.
- **Sạch & Tách biệt rõ ràng**: Mã nguồn được tổ chức gọn tại thư mục gốc; toàn bộ bản chạy (`ModX_HTeam_ModPC.exe`, `ModX_Game.exe` và `Data/`) nằm riêng trong `Ban_Chay/`, còn bản phát hành nén gọn tại `dist/`.

---

## 1. Cấu trúc thư mục

```text
mod pc/
├── main.go, app.go, app_control.go   # Điểm khởi chạy & cầu nối Wails v2 -> ModX_HTeam_ModPC.exe
├── go.mod, go.sum, wails.json        # Cấu hình Go module & Wails v2
├── src/                              # Backend Go thuần (CGO_ENABLED=0):
│   ├── account/                      #   Nhập/xuất 8 định dạng chuẩn, quản lý danh sách tài khoản
│   ├── chung/                        #   Cấu hình thương hiệu, đường dẫn Data/, Data\Rms, Data\Login
│   ├── crypto/                       #   Mã hóa 3DES mật khẩu cục bộ (Data\app.data) & mã hóa HEX
│   ├── launcher/                     #   Mở ModX_Game.exe (12 tham số CLI), xếp lưới cửa sổ 192×208
│   ├── socket/                       #   Máy chủ TCP ControlManager (cổng 20177, 20 phím nhanh + lệnh điều khiển, Boss Radar)
│   ├── storage/                      #   CSDL SQLite thuần Go (Data\app.data: Users & SettingView)
│   ├── updater/                      #   Cập nhật qua HTTPS có chặn ZipSlip / ZipBomb
│   └── upskh/                        #   Auto Up Set Kích Hoạt (SKH) độc lập từng phiên
├── frontend/                         # Giao diện 4 Tab HTML/CSS/Vanilla JS nhúng trực tiếp vào EXE
├── build/                            # Tài nguyên build tĩnh (icon, winres.json, logo client)
├── client_unity/                     # Mã nguồn Unity 2022.3.62f2 Mono C# -> ModX_Game.exe
│   ├── Assets/Scripts/               #   337 file Scripts C# sạch, hoạt động offline, tự tạo Data\Rms
│   ├── Assets/Editor/BuildModX.cs    #   Menu & lệnh batchmode build Windows Mono -> Ban_Chay\
│   └── ProjectSettings/              #   Cấu hình Unity Project chuẩn MOD X · H TEAM
├── scripts/                          # Script tự động hóa PowerShell:
│   ├── build-unity.ps1               #   Tìm Unity 2022.3.62f2, build & đồng bộ runtime sang Ban_Chay\
│   ├── tu-kiem-tra.ps1               #   Kiểm thử Go/JS/Roslyn C#, build QLTK & smoke-check
│   └── dong-goi.ps1                  #   Đồng bộ Ban_Chay\ sạch & nén dist\ModX_HTeam_ModPC.zip
├── docs/                             # Tài liệu kiến trúc, quyết định kỹ thuật & vận hành
├── Ban_Chay/                         # Thư mục chạy duy nhất (gitignored): EXE + Unity runtime + Data\
└── dist/                             # Gói phát hành sạch .zip (gitignored)
```

---

## 2. Tính năng nổi bật

### A. Trình quản lý `ModX_HTeam_ModPC.exe` (Go + Wails v2 — 4 Tab)
1. **Tab 1 — Quản lý tài khoản**: Thêm lẻ hoặc nhập hàng loạt 8 định dạng chuẩn, ẩn tài khoản/proxy, gán proxy xoay vòng (`HTTP` / `SOCKS5`), mở game theo chọn / khoảng ID / toàn bộ, tự tạo `Data\Rms` & bảo toàn cooldown `Data\Login\`, xếp cửa sổ lưới `192×208`.
2. **Tab 2 — Điều khiển Socket (20 phím nhanh + lệnh điều khiển)**: Máy chủ TCP `HEX + '\n'` thời gian thực trên cổng `127.0.0.1:20177`, theo dõi HP/MP/Sức mạnh/Map/Khu/FPS từng phiên, Radar Boss & Tự gọi hội quân, 10 nút Skill, 10 nút Khu, 20 vật phẩm nhanh, điều khiển NRD và lịch sử lệnh tay.
3. **Tab 3 — Auto Up SKH**: Tự động Up Sét Kích Hoạt độc lập cho từng phiên hoặc toàn bộ phiên kết nối.
4. **Tab 4 — Thông tin & Cập nhật**: Cập nhật an toàn qua HTTPS, tự động bảo vệ `Data\app.data` và cấu hình người dùng.

### B. Game Client `ModX_Game.exe` (`client_unity/` — Unity `2022.3.62f2` Mono C#)
- 337 file Scripts + `BuildModX.cs` mã nguồn C# sạch, rõ ràng, dễ tùy biến và biên dịch lại trực tiếp bằng Unity Mono.
- Tự động tạo `Data\Rms` khi lưu dữ liệu tải game (`StorageUtil.WriteBytes`), tránh lỗi lặp màn hình `Đang tải`.
- Nhận đủ 12 tham số CLI từ `ModX_HTeam_ModPC.exe`, tự động đăng nhập đa luồng, đọc `Data\version` (`0.2.8`) và kết nối TCP điều khiển.

---

## 3. Cách chạy nhanh

Mở trực tiếp trình quản lý trong thư mục chạy sạch:

```powershell
.\Ban_Chay\ModX_HTeam_ModPC.exe
```

> Lưu ý: Luôn chạy từ thư mục `Ban_Chay\` (nơi có sẵn `ModX_Game.exe`, `UnityPlayer.dll`, `ModX_Game_Data\`, `MonoBleedingEdge\` và `Data\`).

---

## 4. Hướng dẫn build, kiểm tra & đóng gói

### Yêu cầu môi trường
- **Build `ModX_HTeam_ModPC.exe`**: Go `1.27+` (cài thêm `go-winres` nếu muốn tự động nhúng icon/VersionInfo khi chạy script).
- **Build `ModX_Game.exe`**: Unity Hub + Unity Editor **`2022.3.62f2`** (kèm module **Windows Build Support (Mono)**).

### Build Unity Client (`ModX_Game.exe`)

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build-unity.ps1
```

Nếu cài Unity ở ổ đĩa khác, truyền đường dẫn trực tiếp:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build-unity.ps1 -UnityPath "D:\Unity\Hub\Editor\2022.3.62f2\Editor\Unity.exe"
```

Script build vào thư mục tạm `build\unity_stage\`, đồng bộ sạch runtime sang `Ban_Chay\` (giữ nguyên `Ban_Chay\Data\` và `Ban_Chay\ModX_HTeam_ModPC.exe`), rồi ghi log tại `build\unity_build.log`.
Ngoài ra có thể mở `client_unity/` bằng Unity `2022.3.62f2` và chọn menu **`MOD X - H TEAM/Build Windows Mono (ModX_Game.exe)`**.

### Tự kiểm tra & Build QLTK

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\tu-kiem-tra.ps1
```

Chạy đầy đủ: kiểm tra định dạng/tĩnh Go (`gofmt`, `go vet`), cú pháp JS, cú pháp C# (`client_unity/Assets/Scripts/`), quét sạch chuỗi thương hiệu cũ/đường dẫn cá nhân, chạy unit test Go (`go test -count=1 ./...`), build `Ban_Chay\ModX_HTeam_ModPC.exe` và chạy `--smoke-check`.

### Đóng gói phát hành

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\dong-goi.ps1
```

Chuẩn hóa `Ban_Chay\` (không chạm `app.data*`, `Login\*`, `Rms\*` của người dùng) và tạo gói phát hành sạch tại `dist\ModX_HTeam_ModPC.zip` kèm mã băm SHA-256.

---

## 5. Tài liệu chi tiết & Bảo mật

- Chi tiết kỹ thuật: [docs/KIEN-TRUC.md](docs/KIEN-TRUC.md), [docs/QUYET-DINH.md](docs/QUYET-DINH.md), [docs/VAN-HANH.md](docs/VAN-HANH.md).
- **Bảo mật**: Tuyệt đối không đưa `Ban_Chay\Data\app.data*`, `Ban_Chay\Data\Login\*`, `Ban_Chay\Data\Rms\*`, mật khẩu hay proxy cá nhân lên Git hoặc kho mã nguồn công khai.
- Phát hành theo giấy phép mã nguồn mở trong tệp `LICENSE`.
