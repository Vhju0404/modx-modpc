// File app_control.go chứa các phương thức Wails cho tab Điều khiển Socket, Auto Up SKH và Cập nhật.
// Hàm chính: GetSocketStatus, RestartSocketServer, SendSocketCommand, SendZoneSearch,
// ExecuteCustomCommand, StartUpSKH, StopUpSKH, ListActiveUpSKH, StartUpdate.
package main

import (
	"context"
	"errors"
	"fmt"
	"net"
	"strconv"
	"strings"

	"modx/hteam-modpc/src/socket"
	"modx/hteam-modpc/src/updater"
	"modx/hteam-modpc/src/upskh"
)

// GetSocketStatus trả về trạng thái máy chủ ControlManager và danh sách phiên kết nối.
func (a *App) GetSocketStatus() socket.ServerStatus {
	return a.sock.Status()
}

// RestartSocketServer khởi động lại máy chủ TCP ở cổng mới, lưu cổng vào Data\port.ini
// và đồng bộ SettingView["manager_local"] để cửa sổ game mở mới luôn kết nối đúng cổng.
func (a *App) RestartSocketServer(port int, allowLAN bool) (socket.ServerStatus, error) {
	if port <= 0 || port > 65535 {
		return a.sock.Status(), errors.New("cổng TCP phải từ 1 đến 65535")
	}
	_ = a.sock.Stop()
	if err := a.sock.Start(port, allowLAN); err != nil {
		return a.sock.Status(), err
	}
	if err := socket.WritePortFile(a.paths.PortFile, port); err != nil {
		a.logger.Warn("socket", "Không ghi được Data/port.ini: %v", err)
	}
	if a.store != nil {
		if cfg, err := a.store.LoadSettings(); err != nil {
			a.logger.Warn("socket", "Không đọc được SettingView để đồng bộ cổng local: %v", err)
		} else {
			cfg.LocalAddr = syncLocalAddrPort(cfg.LocalAddr, port)
			if err := a.store.SaveSettings(cfg); err != nil {
				a.logger.Warn("socket", "Không đồng bộ được SettingView[manager_local]: %v", err)
			}
		}
	}
	return a.sock.Status(), nil
}

func syncLocalAddrPort(currentAddr string, port int) string {
	host := "127.0.0.1"
	if h, _, err := net.SplitHostPort(strings.TrimSpace(currentAddr)); err == nil && strings.TrimSpace(h) != "" {
		host = strings.TrimSpace(h)
	}
	return net.JoinHostPort(host, strconv.Itoa(port))
}

// StopSocketServer dừng lắng nghe TCP ControlManager.
func (a *App) StopSocketServer() (socket.ServerStatus, error) {
	err := a.sock.Stop()
	return a.sock.Status(), err
}

// SetAutoRallyBoss bật/tắt tự gọi toàn bộ cửa sổ khác hội quân khi bất kỳ cửa sổ nào thấy Boss.
func (a *App) SetAutoRallyBoss(enabled bool) socket.ServerStatus {
	return a.sock.SetAutoRallyBoss(enabled)
}

// RallyToLastBoss gọi toàn bộ phiên còn lại tụ họp tới Boss mới nhất mà Boss Radar ghi nhận.
func (a *App) RallyToLastBoss() (int, error) {
	return a.sock.RallyToLastBoss()
}

// GetQuickItems trả về danh sách 20 vật phẩm nhanh (icon + lệnh).
func (a *App) GetQuickItems() []socket.QuickItem {
	return socket.QuickItems()
}

func containsStopAll(cmd string) bool {
	normalized := strings.ReplaceAll(cmd, "\r\n", "\n")
	for _, line := range strings.Split(normalized, "\n") {
		if strings.EqualFold(strings.TrimSpace(line), "stopall") {
			return true
		}
	}
	return false
}

// SendSocketCommand gửi lệnh tới 1 session cụ thể (sessionID > 0) hoặc toàn bộ (sessionID <= 0).
func (a *App) SendSocketCommand(sessionID int, cmd string) (int, error) {
	clean := strings.TrimSpace(cmd)
	if clean == "" {
		return 0, errors.New("lệnh gửi không được để trống")
	}
	if containsStopAll(clean) && a.skh != nil {
		if sessionID <= 0 {
			a.skh.StopAll()
		} else {
			a.skh.Stop(sessionID)
		}
	}
	if sessionID <= 0 {
		sent := a.sock.Broadcast(clean)
		return sent, nil
	}
	if err := a.sock.SendTo(sessionID, clean); err != nil {
		return 0, err
	}
	return 1, nil
}

// SendZoneSearch gửi lệnh "swzone" (Vào vị trí) hoặc "nzone" (Đổi khu) cho 1 phiên (sessionID > 0) hoặc toàn bộ (sessionID <= 0).
func (a *App) SendZoneSearch(sessionID int, mode, zonesText string) (int, error) {
	if mode != "swzone" && mode != "nzone" {
		return 0, errors.New("chế độ tìm khu chỉ hỗ trợ swzone hoặc nzone")
	}
	if strings.TrimSpace(zonesText) == "" {
		return 0, errors.New("vui lòng nhập danh sách khu tìm kiếm (vd: 0,1,2-14)")
	}
	sent := a.sock.SendZoneSearchTarget(sessionID, mode, zonesText)
	if sessionID > 0 && sent == 0 {
		return 0, fmt.Errorf("không tìm thấy Session #%d đang kết nối", sessionID)
	}
	return sent, nil
}

// GetCommandHistory trả về lịch sử mã lệnh tay đã lưu ở Data\history_code.ini.
func (a *App) GetCommandHistory() []string {
	a.histMu.Lock()
	defer a.histMu.Unlock()
	out := make([]string, len(a.history))
	copy(out, a.history)
	return out
}

// ExecuteCustomCommand gửi mã lệnh tay và lưu vào Data\history_code.ini.
func (a *App) ExecuteCustomCommand(sessionID int, cmd string) ([]string, error) {
	clean := strings.TrimSpace(cmd)
	if clean == "" {
		return a.GetCommandHistory(), errors.New("vui lòng nhập mã lệnh")
	}
	if _, err := a.SendSocketCommand(sessionID, clean); err != nil {
		return a.GetCommandHistory(), err
	}

	a.histMu.Lock()
	defer a.histMu.Unlock()
	a.history = append(a.history, clean)
	if len(a.history) > 100 {
		a.history = a.history[len(a.history)-100:]
	}
	snapshot := make([]string, len(a.history))
	copy(snapshot, a.history)

	_ = socket.SaveHistory(a.paths.HistoryFile, snapshot)
	return snapshot, nil
}

// GetUpSKHDefaultConfig trả về cấu hình Auto Up SKH mặc định cho phiên chọn.
func (a *App) GetUpSKHDefaultConfig(sessionID int) upskh.Config {
	return upskh.DefaultConfig(sessionID)
}

// StartUpSKH bắt đầu luồng Auto Up SKH độc lập cho sessionID (0 = tất cả).
func (a *App) StartUpSKH(cfg upskh.Config) (upskh.ActiveWorker, error) {
	return a.skh.Start(cfg)
}

// StopUpSKH dừng luồng Auto Up SKH của sessionID.
func (a *App) StopUpSKH(sessionID int) bool {
	return a.skh.Stop(sessionID)
}

// StopAllUpSKH dừng toàn bộ các luồng Auto Up SKH đang chạy.
func (a *App) StopAllUpSKH() {
	a.skh.StopAll()
}

// ListActiveUpSKH liệt kê toàn bộ luồng Auto Up SKH đang chạy.
func (a *App) ListActiveUpSKH() []upskh.ActiveWorker {
	return a.skh.ListActive()
}

// GetUpdateURL đọc liên kết cập nhật hiện tại từ Data\update.ini.
func (a *App) GetUpdateURL() string {
	return updater.ReadUpdateURL(a.paths.UpdateFile)
}

// SaveUpdateURL lưu liên kết cập nhật mới vào Data\update.ini.
func (a *App) SaveUpdateURL(rawURL string) error {
	return updater.SaveUpdateURL(a.paths.UpdateFile, rawURL)
}

// StartUpdate tải gói zip cập nhật và giải nén an toàn vào thư mục ứng dụng.
func (a *App) StartUpdate(downloadURL string) (int, error) {
	if !a.updating.CompareAndSwap(false, true) {
		return 0, errors.New("đang trong quá trình cập nhật, vui lòng đợi hoàn tất")
	}
	defer a.updating.Store(false)

	urlStr := strings.TrimSpace(downloadURL)
	if urlStr == "" {
		urlStr = updater.ReadUpdateURL(a.paths.UpdateFile)
	}
	ctx := a.getContext()
	if ctx == nil {
		ctx = context.Background()
	}
	return updater.RunUpdate(ctx, urlStr, a.paths.BaseDir, func(p updater.Progress) {
		a.emitEvent("updater:progress", p)
	})
}
