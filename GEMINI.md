# MOD X · H TEAM — Mod PC (Go + Wails v2 & Unity Mono)

## Tổng quan
Bộ công cụ **MOD X · H TEAM — Mod PC** mã nguồn mở 100%, miễn phí hoàn toàn, không kiểm tra key/license:
1. **Go + Wails v2 QLTK (`Ban_Chay\ModX_HTeam_ModPC.exe`)**: Quản lý đa tài khoản (8 định dạng chuẩn, mã hóa 3DES cục bộ tại SQLite `Data\app.data`), khởi chạy `ModX_Game.exe` qua 12 tham số CLI, xếp lưới cửa sổ `192×208`, máy chủ TCP `127.0.0.1:20177` (20 phím nhanh + lệnh điều khiển, khung `HEX + '\n'`), Auto Up SKH, Boss Radar và Updater chống ZipSlip/ZipBomb.
2. **Unity Mono Client (`client_unity/` -> `Ban_Chay\ModX_Game.exe`)**: Mã nguồn Unity **`2022.3.62f2` Mono C#** sạch (337 file Scripts + `BuildModX.cs`), tự tạo `Data\Rms`, dùng `Data\Login\` cho cooldown 31s và `Data\version` (`0.2.8`).

Tài liệu chi tiết: `docs/KIEN-TRUC.md`, `docs/QUYET-DINH.md`, `docs/VAN-HANH.md`.

## Lệnh build, kiểm tra & đóng gói
```powershell
# Chạy unit test & kiểm tra tĩnh Go nhanh
go vet ./...
go test -count=1 ./...

# Build Unity Mono (2022.3.62f2) -> đồng bộ runtime vào Ban_Chay\ (log: build\unity_build.log)
powershell -ExecutionPolicy Bypass -File .\scripts\build-unity.ps1

# Tự kiểm tra toàn dự án (gofmt, go vet, JS, Roslyn C#, quét thương hiệu, Go test, build QLTK & smoke-check)
powershell -ExecutionPolicy Bypass -File .\scripts\tu-kiem-tra.ps1

# Đồng bộ bản chạy sạch tại Ban_Chay\ và xuất gói phát hành dist\ModX_HTeam_ModPC.zip
powershell -ExecutionPolicy Bypass -File .\scripts\dong-goi.ps1
```

## Cấu trúc thư mục
- **Mã nguồn ở gốc**:
  - `main.go`, `app.go`, `app_control.go`, `app_test.go`, `go.mod`, `wails.json`: Entrypoint Go + Wails v2 (`//go:embed all:frontend`).
  - `src/`: 8 package Go thuần (`CGO_ENABLED=0`) gồm `account`, `chung`, `crypto`, `launcher`, `socket`, `storage`, `updater`, `upskh` (mỗi gói có `*_test.go`).
  - `frontend/`: Giao diện 4 tab HTML/CSS/Vanilla JS (`index.html`, `styles.css`, `js/*.js`, `assets/brand/hx_logo.png`, `assets/icons/*.png`).
  - `build/`: Tài nguyên build tĩnh (`appicon.png`, `windows/icon.ico`, `windows/winres.json`, `windows/info.json`, `client_logos/logo_option.png`).
  - `client_unity/`: Dự án Unity `2022.3.62f2` Mono (`Assets/`, `Packages/`, `ProjectSettings/`).
  - `scripts/`: `build-unity.ps1`, `tu-kiem-tra.ps1`, `dong-goi.ps1`.
  - `docs/`: `KIEN-TRUC.md`, `QUYET-DINH.md`, `VAN-HANH.md`.
- **Runtime & Phát hành (tách riêng, gitignored)**:
  - `Ban_Chay/`: Thư mục chạy duy nhất (`ModX_HTeam_ModPC.exe`, `ModX_Game.exe`, `UnityPlayer.dll`, `UnityCrashHandler32.exe`, `ModX_Game_Data/`, `MonoBleedingEdge/`, `Backgrounds/`, `CaptureScreen/`, `Data/`).
  - `dist/`: Bản nén phát hành sạch (`ModX_HTeam_ModPC.zip`).

## Quy ước & Cạm bẫy
- **Tách sạch Source vs `Ban_Chay/`**: Không đặt binary runtime (`ModX_HTeam_ModPC.exe`, `ModX_Game.exe`, `UnityPlayer.dll`, `ModX_Game_Data/`, `MonoBleedingEdge/`, `Data/`) hay tệp tạm `rsrc_windows_*.syso` ở thư mục gốc. Script `tu-kiem-tra.ps1` tự tạo `.syso` tạm khi build và xóa sạch trong `finally`.
- **Bảo toàn dữ liệu người dùng**: Khi build lại Unity hoặc đóng gói, tuyệt đối không xóa/ghi đè `Ban_Chay\Data\app.data*`, `Ban_Chay\Data\Login\*`, `Ban_Chay\Data\Rms\*`.
- **Cache Unity**: Giữ nguyên `client_unity\Library\` trên máy dev để rebuild nhanh (~25s), nhưng luôn ignore khỏi Git và không đóng gói vào `dist\`.
- **Đồng bộ phiên bản client**: `Ban_Chay\Data\version` được tự đồng bộ về `0.2.8` (không kèm ký tự xuống dòng thừa) giữa Launcher và `ModX_Game.exe` (client tự đồng bộ lại nếu lệch, không tự thoát).
- **Thương hiệu sạch 100%**: Chỉ dùng thương hiệu **MOD X · H TEAM** (`HX`); không để sót tên thương hiệu cũ, mã kiểm tra bản quyền hay ký hiệu decompile rác.
- **Bảo mật bắt buộc**: Không bao giờ commit, in log hoặc đóng gói vào `.zip` các tệp `Ban_Chay\Data\app.data*`, `Ban_Chay\Data\Login\*`, `Ban_Chay\Data\Rms\*`, tài khoản/mật khẩu thật, proxy hay đường dẫn cá nhân.
