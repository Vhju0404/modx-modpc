# Hướng dẫn Vận hành — MOD X · H TEAM (Mod PC)

## 1. Chạy ứng dụng hằng ngày

1. Mở trực tiếp tệp `Ban_Chay\ModX_HTeam_ModPC.exe`.
2. Ở **Tab 1 — Quản lý tài khoản**:
   - Thêm tài khoản mới hoặc nhập danh sách theo 8 định dạng chuẩn.
   - Chọn độ phân giải, FPS, mức đồ họa, proxy (nếu cần) rồi bấm **Đăng nhập** (chọn 1 nick, nhiều nick, khoảng ID hoặc toàn bộ).
   - Các cửa sổ `ModX_Game.exe` sẽ tự nhận đủ 12 tham số CLI, đổi tiêu đề thành `ModX_<ID>` và có thể xếp gọn theo lưới `192×208`.
3. Ở **Tab 2 — Điều khiển Socket**:
   - Máy chủ TCP tự chạy trên cổng `127.0.0.1:20177` (cấu hình trong `Ban_Chay\Data\port.ini`).
   - Theo dõi HP/MP/Sức mạnh/Map/Khu/FPS, dùng 20 phím nhanh + lệnh điều khiển, Boss Radar và lịch sử lệnh tay.
4. Ở **Tab 3 — Auto Up SKH** và **Tab 4 — Thông tin & Cập nhật**:
   - Bật/tắt Auto Up SKH độc lập theo từng phiên.
   - Kiểm tra cập nhật trực tiếp từ nguồn cấu hình tại `Ban_Chay\Data\update.ini`.

---

## 2. Quy trình Build từ mã nguồn

### Yêu cầu công cụ
- **Go `1.27+`** (để build `ModX_HTeam_ModPC.exe`; cài thêm `go-winres` vào `%USERPROFILE%\go\bin\` nếu muốn nhúng icon HX và PE VersionInfo tự động).
- **Unity Hub + Unity Editor `2022.3.62f2`** kèm module **Windows Build Support (Mono)** (để build `ModX_Game.exe`).

### A. Build Unity Client (`ModX_Game.exe`)

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build-unity.ps1
```

- Script tự dò Unity `2022.3.62f2` (hoặc truyền `-UnityPath "<đường-dẫn>\Unity.exe"`).
- Quá trình build xuất sang thư mục tạm `build\unity_stage\`, sau đó đồng bộ runtime sạch (`ModX_Game.exe`, `UnityPlayer.dll`, `UnityCrashHandler32.exe`, `ModX_Game_Data\`, `MonoBleedingEdge\`) vào `Ban_Chay\` rồi tự dọn `build\unity_stage\`.
- **Không làm mất** `Ban_Chay\Data\` hay `Ban_Chay\ModX_HTeam_ModPC.exe`.
- Nhật ký build được lưu tại `build\unity_build.log`.
- **Mẹo tối ưu tốc độ build**: Nên giữ nguyên thư mục cache `client_unity\Library\` trên máy dev (đã được `.gitignore`). Có sẵn `Library\`, mỗi lần rebuild chỉ mất khoảng **~25 giây**; nếu xóa `Library\`, Unity sẽ phải import lại toàn bộ asset trong lần build kế tiếp (mất vài phút).

### B. Kiểm tra toàn dự án & Build QLTK (`tu-kiem-tra.ps1`)

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\tu-kiem-tra.ps1
```

Script thực hiện tuần tự:
1. Kiểm tra `gofmt`, `go vet ./...`, cú pháp JavaScript (`frontend/js/*.js`) và cú pháp C# bằng Roslyn cho toàn bộ `client_unity\Assets\Scripts\`.
2. Quét sạch chuỗi thương hiệu cũ và đường dẫn máy cá nhân trên toàn bộ mã nguồn, tài liệu và `LICENSE`.
3. Chạy toàn bộ unit test Go (`go test -count=1 ./...`).
4. Sinh tạm `rsrc_windows_windows_amd64.syso` bằng `go-winres`, biên dịch `Ban_Chay\ModX_HTeam_ModPC.exe`, chạy kiểm tra `--smoke-check`, rồi **tự xóa tệp `.syso` tạm trong khối `finally`**.
5. Xác nhận đủ runtime Unity Mono trong `Ban_Chay\` và đảm bảo thư mục gốc không bị lẫn tệp rác/binary runtime.

### C. Đóng gói phát hành (`dong-goi.ps1`)

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\dong-goi.ps1
```

- Đảm bảo `Ban_Chay\` có đầy đủ runtime, tệp cấu hình mặc định (`Data\port.ini`, `Data\update.ini`, `Data\version` = `0.2.8`, `Data\LogoOption\logo.png`, `Data\Login\`, `Data\Rms\`), `Backgrounds\`, `CaptureScreen\`, `HUONG-DAN-CHAY.txt` và `LICENSE`.
- **Tuyệt đối không xóa hoặc ghi đè** `Ban_Chay\Data\app.data*`, `Ban_Chay\Data\Login\*`, `Ban_Chay\Data\Rms\*` trên máy đang dùng.
- Tạo bản stage sạch (loại bỏ hoàn toàn dữ liệu cá nhân và mã nguồn) rồi nén thành `dist\ModX_HTeam_ModPC.zip`, in dung lượng và mã băm SHA-256.

---

## 3. Sao lưu & Bảo vệ `Ban_Chay\Data\app.data`

`Ban_Chay\Data\app.data` là CSDL SQLite chạy ở chế độ **WAL** (Write-Ahead Logging), có thể đi kèm 2 tệp `app.data-shm` và `app.data-wal`:
- **Cách sao lưu chuẩn**: Đóng hoàn toàn `ModX_HTeam_ModPC.exe` trước khi sao chép để SQLite gộp sạch dữ liệu vào `app.data`. Nếu cần sao lưu nóng, phải copy đồng thời cả 3 tệp `app.data`, `app.data-shm`, `app.data-wal`.
- **Không chia sẻ công khai**: Không gửi hoặc tải lên Git các tệp `Ban_Chay\Data\app.data*`, `Ban_Chay\Data\Login\*` hay `Ban_Chay\Data\Rms\*`.

---

## 4. Xử lý nhanh sự cố thường gặp

- **Game lặp màn hình `Đang tải`**: Kiểm tra thư mục `Ban_Chay\Data\Rms\` có tồn tại và có quyền ghi hay không; thử chạy lại từ `Ban_Chay\ModX_HTeam_ModPC.exe`.
- **Lệch phiên bản dữ liệu (`Data\version`)**: Launcher và `ModX_Game.exe` tự đồng bộ tệp `Ban_Chay\Data\version` về chuỗi `0.2.8` (không xuống dòng thừa, không tự thoát); nếu vẫn báo lỗi tải dữ liệu, hãy kiểm tra quyền ghi của thư mục `Ban_Chay\Data\`.
- **Không kết nối được Tab 2 (Socket)**: Kiểm tra cổng trong `Ban_Chay\Data\port.ini` (mặc định `20177`) xem có tiến trình khác đang chiếm cổng hay không; đổi sang cổng trống nếu cần rồi khởi động lại trình quản lý.
- **Mở nhiều nick bị máy chủ từ chối đăng nhập**: Giữ nguyên các tệp mốc thời gian trong `Ban_Chay\Data\Login\` để client tôn trọng chu kỳ chờ 31 giây giữa các lần đăng nhập cùng tài khoản.
