// File runner.go điều phối việc mở ModX_Game.exe cho 1 nick, danh sách chọn, khoảng ID hoặc tất cả,
// kèm chuẩn bị Data\Rms, Data\Login\<key>, Data\port.ini, Data\version, kiểm tra trùng cửa sổ, đổi tiêu đề ModX_<ID> và xếp lưới 192×208.
// Hàm chính: NewRunner, IsBusy, LaunchAccounts, ArrangeAllWindows.
package launcher

import (
	"errors"
	"fmt"
	"net"
	"os"
	"os/exec"
	"path/filepath"
	"strconv"
	"strings"
	"sync"
	"sync/atomic"
	"time"

	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/storage"
)

const (
	windowFindMaxAttempts = 100
	windowFindInterval    = 100 * time.Millisecond
	windowSettleDelay     = 500 * time.Millisecond
	betweenLaunchDelay    = 1000 * time.Millisecond
)

// LaunchReport tóm tắt kết quả sau khi chạy một đợt đăng nhập.
type LaunchReport struct {
	Launched int      `json:"launched"`
	Skipped  int      `json:"skipped"`
	Errors   []string `json:"errors"`
}

// Runner quản lý tiến trình khởi chạy ModX_Game.exe an toàn chống bấm chồng.
type Runner struct {
	gameExePath string
	logger      *chung.Logger
	busy        atomic.Bool
	mu          sync.Mutex
}

// NewRunner tạo bộ khởi chạy gắn với đường dẫn ModX_Game.exe.
func NewRunner(gameExePath string, logger *chung.Logger) *Runner {
	if logger == nil {
		logger = chung.NewLogger()
	}
	return &Runner{
		gameExePath: gameExePath,
		logger:      logger,
	}
}

// IsBusy báo trạng thái đang trong quá trình mở hàng loạt hay không.
func (r *Runner) IsBusy() bool {
	return r.busy.Load()
}

func (r *Runner) resolveGameExePath() (string, error) {
	if strings.TrimSpace(r.gameExePath) != "" {
		if _, err := os.Stat(r.gameExePath); err == nil {
			return r.gameExePath, nil
		}
		candidate := filepath.Join(filepath.Dir(r.gameExePath), chung.GameExeName)
		if _, err := os.Stat(candidate); err == nil {
			return candidate, nil
		}
	}
	return "", fmt.Errorf("không tìm thấy tệp game %s: hãy đặt ModX_HTeam_ModPC.exe chung thư mục với %s", r.gameExePath, chung.GameExeName)
}

func prepareClientDataFiles(baseDir string, acc storage.Account, cfg storage.Settings) {
	if strings.TrimSpace(baseDir) == "" {
		return
	}
	dataDir := filepath.Join(baseDir, "Data")
	loginDir := filepath.Join(dataDir, "Login")
	rmsDir := filepath.Join(dataDir, "Rms")
	// Bắt buộc tạo sẵn Data\Rms để Unity Client ghi NRdataVersion & tài nguyên, tránh lặp màn hình "Đang tải".
	_ = os.MkdirAll(loginDir, 0o755)
	_ = os.MkdirAll(rmsDir, 0o755)

	// Đảm bảo Data\version khớp chính xác "0.2.8" (không có ký tự xuống dòng) để đồng bộ phiên bản dữ liệu client.
	// Nếu file đã có phiên bản khác (không rỗng và không phải bản cũ lỗi "0.1.2") thì giữ nguyên để không xung đột khi client tự nâng cấp.
	versionPath := filepath.Join(dataDir, "version")
	rawVer, verErr := os.ReadFile(versionPath)
	rawVerStr := string(rawVer)
	trimmedVer := strings.TrimSpace(rawVerStr)
	if verErr != nil || trimmedVer == "" || trimmedVer == "0.1.2" {
		_ = os.WriteFile(versionPath, []byte(chung.ClientDataVersion), 0o644)
	} else if rawVerStr != trimmedVer {
		_ = os.WriteFile(versionPath, []byte(trimmedVer), 0o644)
	}

	// Đồng bộ Data\port.ini với cổng trong cfg.LocalAddr (nếu hợp lệ 1..65535); ngược lại đảm bảo có cổng mặc định 20177.
	portIniPath := filepath.Join(dataDir, "port.ini")
	syncedPort := false
	if _, p, err := net.SplitHostPort(strings.TrimSpace(cfg.LocalAddr)); err == nil {
		if portNum, pErr := strconv.Atoi(strings.TrimSpace(p)); pErr == nil && portNum >= 1 && portNum <= 65535 {
			_ = os.WriteFile(portIniPath, []byte(strconv.Itoa(portNum)), 0o644)
			syncedPort = true
		}
	}
	if !syncedPort {
		if raw, err := os.ReadFile(portIniPath); err != nil || strings.TrimSpace(string(raw)) == "" {
			_ = os.WriteFile(portIniPath, []byte(strconv.Itoa(chung.DefaultSocketPort)), 0o644)
		}
	}

	// Khởi tạo Data\Login\<key> = "0" khi chưa tồn tại; nếu Unity Client đã ghi mốc chờ relogin (nowMs + 31000) thì giữ nguyên để tránh lỗi server đá nick.
	if strings.TrimSpace(acc.Username) != "" {
		lockFile := filepath.Join(loginDir, ServerKeyForAccount(acc.Username, acc.Server))
		if _, err := os.Stat(lockFile); os.IsNotExist(err) {
			_ = os.WriteFile(lockFile, []byte("0"), 0o644)
		}
	}
}

// LaunchAccounts mở lần lượt các tài khoản đã chọn (cách nhau 1 giây nếu cửa sổ mới được tạo).
func (r *Runner) LaunchAccounts(accounts []storage.Account, cfg storage.Settings) (LaunchReport, error) {
	if len(accounts) == 0 {
		return LaunchReport{}, errors.New("không có tài khoản nào để đăng nhập")
	}
	exePath, err := r.resolveGameExePath()
	if err != nil {
		return LaunchReport{}, err
	}
	if !r.busy.CompareAndSwap(false, true) {
		return LaunchReport{}, errors.New("đang trong quá trình đăng nhập, vui lòng đợi xong")
	}
	defer r.busy.Store(false)

	var report LaunchReport
	for idx, acc := range accounts {
		started, err := r.launchSingle(exePath, acc, cfg)
		if err != nil {
			msg := fmt.Sprintf("ID %d (%s): %v", acc.ID, acc.Username, err)
			report.Errors = append(report.Errors, msg)
			r.logger.Error("launcher", "%s", msg)
			continue
		}
		if !started {
			report.Skipped++
			continue
		}
		report.Launched++
		if idx < len(accounts)-1 {
			time.Sleep(betweenLaunchDelay)
		}
	}
	return report, nil
}

func (r *Runner) launchSingle(exePath string, acc storage.Account, cfg storage.Settings) (bool, error) {
	title := WindowTitleForAccount(cfg.ExeName, acc.ID)
	if FindWindowByTitle(title) != 0 {
		r.logger.Info("launcher", "Bỏ qua ID %d vì cửa sổ %s đang mở sẵn", acc.ID, title)
		return false, nil
	}

	baseDir := filepath.Dir(exePath)
	prepareClientDataFiles(baseDir, acc, cfg)

	// Truyền đúng 12 tham số CLI chuẩn cho Unity Client (ModX_Game.exe).
	cliArgs, err := BuildLaunchArgs(acc, cfg)
	if err != nil {
		return false, err
	}
	cmd := exec.Command(exePath, cliArgs...)
	cmd.Dir = baseDir
	if err := cmd.Start(); err != nil {
		return false, fmt.Errorf("khởi chạy %s thất bại: %w", filepath.Base(exePath), err)
	}
	pid := uint32(cmd.Process.Pid)
	// Thu hồi Process Handle sau khi tiến trình game thoát và báo tín hiệu dừng chờ cửa sổ nếu tiến trình sập sớm.
	procDone := make(chan struct{})
	go func(c *exec.Cmd) {
		_ = c.Wait()
		close(procDone)
	}(cmd)

	r.logger.Info("launcher", "Đã mở %s (PID %d) cho tài khoản ID %d (%s)", title, pid, acc.ID, acc.Username)

	// Chờ cửa sổ thuộc đúng PID vừa mở (không khớp theo tiêu đề mặc định tránh cướp cửa sổ của tab khác).
	hwnd := waitForGameWindow(pid, title, procDone, windowFindMaxAttempts, windowFindInterval)
	if hwnd != 0 {
		SetWindowTitle(hwnd, title)
		time.Sleep(windowSettleDelay)
		placeWindowAtIndex(hwnd, acc.ID-1)
		time.Sleep(100 * time.Millisecond)
	}
	return true, nil
}

func waitForGameWindow(pid uint32, expectedTitle string, procDone <-chan struct{}, attempts int, delay time.Duration) uintptr {
	for i := 0; i < attempts; i++ {
		if hwnd := FindWindowByPID(pid); hwnd != 0 {
			return hwnd
		}
		if hwnd := FindWindowByTitle(expectedTitle); hwnd != 0 {
			return hwnd
		}
		select {
		case <-procDone:
			return 0
		case <-time.After(delay):
		}
	}
	return 0
}

func placeWindowAtIndex(hwnd uintptr, gridIndex int) {
	rc, ok := GetWindowRect(hwnd)
	if !ok {
		return
	}
	w := int(rc.Right - rc.Left)
	h := int(rc.Bottom - rc.Top)
	if w <= 0 || h <= 0 {
		return
	}
	screenW, screenH := ScreenBounds()
	x, y := CalcGridPosition(gridIndex, screenW, screenH)
	if x != int(rc.Left) || y != int(rc.Top) {
		MoveWindowRect(hwnd, x, y, w, h)
	}
}

// ArrangeAllWindows tìm toàn bộ cửa sổ ModX_Game đang mở và sắp xếp gọn thành lưới 192×208.
func (r *Runner) ArrangeAllWindows() (int, error) {
	r.mu.Lock()
	defer r.mu.Unlock()

	handles, err := FindGameWindows(chung.GameProcessName)
	if err != nil {
		return 0, fmt.Errorf("quét cửa sổ game thất bại: %w", err)
	}
	if len(handles) == 0 {
		return 0, fmt.Errorf("không tìm thấy cửa sổ %s nào đang chạy", chung.GameProcessName)
	}

	screenW, screenH := ScreenBounds()
	arranged := 0
	for _, hwnd := range handles {
		rc, ok := GetWindowRect(hwnd)
		if !ok {
			continue
		}
		w := int(rc.Right - rc.Left)
		h := int(rc.Bottom - rc.Top)
		if w <= 0 || h <= 0 {
			continue
		}
		x, y := CalcGridPosition(arranged, screenW, screenH)
		MoveWindowRect(hwnd, x, y, w, h)
		arranged++
	}
	r.logger.Info("launcher", "Đã sắp xếp %d cửa sổ game", arranged)
	return arranged, nil
}
