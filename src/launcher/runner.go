// File runner.go điều phối việc mở ModX_Game.exe cho 1 nick, danh sách chọn, khoảng ID hoặc tất cả,
// kèm chuẩn bị Data\Rms, Data\Login\<key>, Data\port.ini, Data\version, kiểm tra trùng cửa sổ, đổi tiêu đề ModX_<ID> và xếp lưới 192×208.
// Hàm chính: NewRunner, IsBusy, LaunchAccounts, ArrangeAllWindows.
package launcher

import (
	"context"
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
	Launched  int      `json:"launched"`
	Skipped   int      `json:"skipped"`
	Cancelled bool     `json:"cancelled,omitempty"`
	Errors    []string `json:"errors"`
}

// Runner quản lý tiến trình khởi chạy ModX_Game.exe an toàn chống bấm chồng.
type Runner struct {
	gameExePath string
	logger      *chung.Logger
	busy        atomic.Bool
	mu          sync.Mutex
	activePIDs  map[string]uint32
	isAlive     func(uint32) bool
	cmdFactory  func(name string, arg ...string) *exec.Cmd
	cancelMu    sync.Mutex
	cancelFn    context.CancelFunc
}

// NewRunner tạo bộ khởi chạy gắn với đường dẫn ModX_Game.exe.
func NewRunner(gameExePath string, logger *chung.Logger) *Runner {
	if logger == nil {
		logger = chung.NewLogger()
	}
	return &Runner{
		gameExePath: gameExePath,
		logger:      logger,
		activePIDs:  make(map[string]uint32),
		isAlive:     IsGameProcessAlive,
		cmdFactory:  exec.Command,
	}
}

// IsBusy báo trạng thái đang trong quá trình mở hàng loạt hay không.
func (r *Runner) IsBusy() bool {
	return r.busy.Load()
}

// CancelLaunch hủy quá trình mở game hàng loạt đang chạy (nếu có).
func (r *Runner) CancelLaunch() bool {
	r.cancelMu.Lock()
	fn := r.cancelFn
	r.cancelMu.Unlock()
	if fn == nil {
		return false
	}
	fn()
	return true
}

func accountLaunchKey(acc storage.Account) string {
	return strings.ToLower(strings.TrimSpace(acc.Username)) + "|" + strconv.Itoa(acc.Server)
}

func (r *Runner) getActivePID(key string) uint32 {
	r.mu.Lock()
	defer r.mu.Unlock()
	if r.activePIDs == nil {
		return 0
	}
	return r.activePIDs[key]
}

func (r *Runner) setActivePID(key string, pid uint32) {
	if pid == 0 {
		return
	}
	r.mu.Lock()
	if r.activePIDs == nil {
		r.activePIDs = make(map[string]uint32)
	}
	r.activePIDs[key] = pid
	r.mu.Unlock()
}

func (r *Runner) clearActivePID(key string, pid uint32) {
	r.mu.Lock()
	if r.activePIDs != nil && r.activePIDs[key] == pid {
		delete(r.activePIDs, key)
	}
	r.mu.Unlock()
}

func (r *Runner) checkPIDAlive(pid uint32) bool {
	if pid == 0 {
		return false
	}
	r.mu.Lock()
	fn := r.isAlive
	r.mu.Unlock()
	if fn == nil {
		return IsGameProcessAlive(pid)
	}
	return fn(pid)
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

	// Chỉ khởi tạo Data\port.ini khi chưa tồn tại hoặc rỗng; nguồn sự thật duy nhất là SaveSettings / RestartSocketServer.
	portIniPath := filepath.Join(dataDir, "port.ini")
	if raw, err := os.ReadFile(portIniPath); err != nil || strings.TrimSpace(string(raw)) == "" {
		initPort := chung.DefaultSocketPort
		if _, p, splitErr := net.SplitHostPort(strings.TrimSpace(cfg.LocalAddr)); splitErr == nil {
			if portNum, pErr := strconv.Atoi(strings.TrimSpace(p)); pErr == nil && portNum >= 1 && portNum <= 65535 {
				initPort = portNum
			}
		}
		_ = os.WriteFile(portIniPath, []byte(strconv.Itoa(initPort)), 0o644)
	}

	// Đồng bộ URL + API Key + bật/tắt Auto Captcha từ QLTK xuống Data\captcha_*.ini trước khi mở tab game.
	_ = SyncCaptchaFiles(dataDir, cfg)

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
	return r.LaunchAccountsContext(context.Background(), accounts, cfg)
}

// LaunchAccountsContext mở lần lượt các tài khoản và hỗ trợ hủy giữa chừng qua context hoặc CancelLaunch.
func (r *Runner) LaunchAccountsContext(ctx context.Context, accounts []storage.Account, cfg storage.Settings) (LaunchReport, error) {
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
	if ctx == nil {
		ctx = context.Background()
	}
	runCtx, cancel := context.WithCancel(ctx)
	r.cancelMu.Lock()
	r.cancelFn = cancel
	r.cancelMu.Unlock()

	defer func() {
		r.cancelMu.Lock()
		r.cancelFn = nil
		r.cancelMu.Unlock()
		cancel()
		r.busy.Store(false)
	}()

	var report LaunchReport
	for idx, acc := range accounts {
		if runCtx.Err() != nil {
			report.Cancelled = true
			break
		}
		started, err := r.launchSingleContext(runCtx, exePath, acc, cfg)
		if err != nil {
			msg := fmt.Sprintf("ID %d (%s): %v", acc.ID, acc.Username, err)
			report.Errors = append(report.Errors, msg)
			r.logger.Error("launcher", "%s", msg)
			if runCtx.Err() != nil {
				report.Cancelled = true
				break
			}
			continue
		}
		if !started {
			report.Skipped++
			if runCtx.Err() != nil {
				report.Cancelled = true
				break
			}
			continue
		}
		report.Launched++
		if runCtx.Err() != nil {
			report.Cancelled = true
			break
		}
		if idx < len(accounts)-1 && !sleepCtx(runCtx, betweenLaunchDelay) {
			report.Cancelled = true
			break
		}
	}
	return report, nil
}

func (r *Runner) launchSingleContext(ctx context.Context, exePath string, acc storage.Account, cfg storage.Settings) (bool, error) {
	key := accountLaunchKey(acc)
	if pid := r.getActivePID(key); pid != 0 {
		if r.checkPIDAlive(pid) {
			r.logger.Info("launcher", "Bỏ qua ID %d (%s SV %d) vì tiến trình PID %d đang chạy", acc.ID, acc.Username, acc.Server, pid)
			return false, nil
		}
		r.clearActivePID(key, pid)
	}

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
	factory := r.cmdFactory
	if factory == nil {
		factory = exec.Command
	}
	cmd := factory(exePath, cliArgs...)
	cmd.Dir = baseDir
	if err := cmd.Start(); err != nil {
		return false, fmt.Errorf("khởi chạy %s thất bại: %w", filepath.Base(exePath), err)
	}
	pid := uint32(cmd.Process.Pid)
	r.setActivePID(key, pid)
	// Thu hồi Process Handle sau khi tiến trình game thoát và báo tín hiệu dừng chờ cửa sổ nếu tiến trình sập sớm.
	procDone := make(chan struct{})
	go func(c *exec.Cmd, launchKey string, p uint32) {
		_ = c.Wait()
		r.clearActivePID(launchKey, p)
		close(procDone)
	}(cmd, key, pid)

	r.logger.Info("launcher", "Đã mở %s (PID %d) cho tài khoản ID %d (%s)", title, pid, acc.ID, acc.Username)

	// Chờ cửa sổ thuộc đúng PID vừa mở (không khớp theo tiêu đề mặc định tránh cướp cửa sổ của tab khác).
	hwnd := waitForGameWindowContext(ctx, pid, title, procDone, windowFindMaxAttempts, windowFindInterval)
	if hwnd != 0 {
		SetWindowTitle(hwnd, title)
		if !sleepCtx(ctx, windowSettleDelay) {
			return true, nil
		}
		placeWindowAtIndex(hwnd, acc.ID-1)
		_ = sleepCtx(ctx, 100*time.Millisecond)
	}
	return true, nil
}

func waitForGameWindow(pid uint32, expectedTitle string, procDone <-chan struct{}, attempts int, delay time.Duration) uintptr {
	return waitForGameWindowContext(context.Background(), pid, expectedTitle, procDone, attempts, delay)
}

func waitForGameWindowContext(ctx context.Context, pid uint32, expectedTitle string, procDone <-chan struct{}, attempts int, delay time.Duration) uintptr {
	if ctx == nil {
		ctx = context.Background()
	}
	for i := 0; i < attempts; i++ {
		if ctx.Err() != nil {
			return 0
		}
		if hwnd := FindWindowByPID(pid); hwnd != 0 {
			return hwnd
		}
		if hwnd := FindWindowByTitle(expectedTitle); hwnd != 0 {
			return hwnd
		}
		timer := time.NewTimer(delay)
		select {
		case <-ctx.Done():
			timer.Stop()
			return 0
		case <-procDone:
			timer.Stop()
			return 0
		case <-timer.C:
		}
	}
	return 0
}

func sleepCtx(ctx context.Context, d time.Duration) bool {
	if d <= 0 {
		return ctx.Err() == nil
	}
	timer := time.NewTimer(d)
	defer timer.Stop()
	select {
	case <-ctx.Done():
		return false
	case <-timer.C:
		return true
	}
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
