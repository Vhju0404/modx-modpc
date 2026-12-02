# Quyết định Kỹ thuật (ADR) — MOD X · H TEAM (Mod PC)

## ADR-01: Mã nguồn mở 100% và miễn phí hoàn toàn
- **Quyết định**: Loại bỏ mọi cơ chế kiểm tra key/license, không thu thập dữ liệu phần cứng và không gọi máy chủ xác thực từ xa.
- **Lý do**: Minh bạch, dễ kiểm chứng, người dùng tự biên dịch lại được toàn bộ cả trình quản lý lẫn game client từ mã nguồn.

## ADR-02: Chọn Go + Wails v2 thay cho WinForms
- **Quyết định**: Xây dựng trình quản lý `ModX_HTeam_ModPC.exe` bằng Go thuần (`CGO_ENABLED=0`) kết hợp Wails v2 (WebView2 + HTML/CSS/Vanilla JS nhúng sẵn) và SQLite thuần Go (`modernc.org/sqlite`).
- **Lý do**:
  - Đóng gói thành một tệp `.exe` duy nhất, không kéo theo các DLL phụ trợ rời như `e_sqlite3.dll` hay thư viện nén bên thứ ba.
  - Tách bạch rõ giao diện (`frontend/`) với nghiệp vụ (`src/*`), giúp viết unit test Go nhanh và độc lập với UI.
  - Quản lý đồng thời nhiều kết nối TCP (`goroutine`) gọn nhẹ, ít tiêu tốn RAM hơn khi chạy đa tài khoản.

## ADR-03: Chọn Unity `2022.3.62f2` Mono C# (`client_unity/`) thay cho IL2CPP và hướng viết lại client ngoài Unity
- **Quyết định**: Chuẩn hóa duy nhất một Game Client là `ModX_Game.exe` biên dịch từ dự án Unity `2022.3.62f2` với scripting backend **Mono** (`client_unity/`).
- **Lý do**:
  - **So với IL2CPP**: Unity Mono biên dịch trực tiếp mã C# sạch (`Assembly-CSharp.dll`), không phụ thuộc toolchain C++ nặng nề, thời gian rebuild nhanh (~25 giây khi có cache `Library/`), dễ kiểm tra cú pháp tĩnh bằng Roslyn và dễ sửa lỗi/mở rộng tính năng.
  - **So với việc duy trì thêm một client đồ họa viết lại ngoài Unity**: Tránh phân mảnh bảo trì hai bộ code song song, giữ nguyên 100% tài nguyên, phông chữ, hiệu ứng, cơ chế mạng và hành vi gốc của game; đồng thời giảm hàng trăm MB mã nguồn/asset trùng lặp khỏi kho dự án và gói phát hành.

## ADR-04: Tách riêng thư mục chạy `Ban_Chay/` khỏi thư mục mã nguồn gốc
- **Quyết định**:
  - Thư mục gốc chỉ chứa mã nguồn, cấu hình build, script và tài liệu (`src/`, `frontend/`, `build/`, `client_unity/`, `scripts/`, `docs/`).
  - Toàn bộ tệp thực thi, runtime Unity và `Data/` tập trung tại duy nhất một thư mục chạy `Ban_Chay/` (gitignored).
  - Bản phát hành nén tại `dist\ModX_HTeam_ModPC.zip` chỉ chứa runtime sạch (không trộn lẫn file `.go`/`src/`/`frontend/` và không chứa dữ liệu cá nhân).
- **Lý do**: Tránh trùng lặp binary hàng trăm MB giữa gốc và thư mục chạy, tránh lệch phiên bản `Data\app.data` giữa nhiều bản copy, giúp quy trình build (`build-unity.ps1`), kiểm tra (`tu-kiem-tra.ps1`) và đóng gói (`dong-goi.ps1`) nhất quán một đường dẫn đích duy nhất.

## ADR-05: Bảo toàn dữ liệu người dùng & tự tạo tài nguyên runtime
- **Quyết định**:
  - Launcher và Unity Client đều tự đảm bảo sự tồn tại của `Data\Rms\`, `Data\Login\`, `Data\port.ini` và `Data\version` (`0.2.8`).
  - Mọi script build/đóng gói đều chạy theo cơ chế đồng bộ vào `Ban_Chay/` nhưng bỏ qua dữ liệu cá nhân (`app.data*`, `Login\*`, `Rms\*`).
  - Khi sinh resource icon Windows (`rsrc_windows_windows_amd64.syso`) trong `tu-kiem-tra.ps1`, tệp tạm luôn được dọn trong khối `finally` để thư mục gốc luôn sạch.
- **Lý do**: Ngăn lỗi lặp màn hình `Đang tải` do thiếu `Data\Rms`, ngăn server đá nick do mất khóa cooldown 31s ở `Data\Login`, và loại bỏ nguy cơ mất dữ liệu tài khoản khi cập nhật hay build lại.
