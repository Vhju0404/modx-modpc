// File app.go kết nối giao diện Wails với các dịch vụ Quản lý tài khoản, Cấu hình và Khởi chạy game.
// Hàm chính: NewApp, startup, shutdown, ListAccounts, AddAccount, ImportBulkAccounts,
// LaunchSelected, LaunchAll, LaunchRange, ArrangeGameWindows, GetSettings, SaveSettings.
package main

import (
	"context"
	"errors"
	"fmt"
	"net"
	"net/url"
	"os"
	"path/filepath"
	"strconv"
	"strings"
	"sync"
	"sync/atomic"

	"github.com/wailsapp/wails/v2/pkg/runtime"

	"modx/hteam-modpc/src/account"
	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/launcher"
	"modx/hteam-modpc/src/socket"
	"modx/hteam-modpc/src/storage"
	"modx/hteam-modpc/src/updater"
	"modx/hteam-modpc/src/upskh"
)

// App là cầu nối mỏng giữa giao diện Wails và các gói nghiệp vụ trong src/.
type App struct {
	ctxMu        sync.RWMutex
	ctx          context.Context
	shutdownOnce sync.Once
	paths        chung.AppPaths
	logger       *chung.Logger
	store        *storage.Store
	accounts     *account.Service
	runner       *launcher.Runner
	sock         *socket.Server
	skh          *upskh.Manager

	histMu   sync.Mutex
	history  []string
	updating atomic.Bool
}

// NewApp khởi tạo khung App gắn với thư mục gốc baseDir.
func NewApp(baseDir string) *App {
	return &App{
		paths:  chung.ResolvePaths(baseDir),
		logger: chung.NewLogger(),
	}
}

func (a *App) setContext(ctx context.Context) {
	a.ctxMu.Lock()
	a.ctx = ctx
	a.ctxMu.Unlock()
}

func (a *App) getContext() context.Context {
	a.ctxMu.RLock()
	defer a.ctxMu.RUnlock()
	return a.ctx
}

func (a *App) emitEvent(name string, payload any) {
	if ctx := a.getContext(); ctx != nil {
		runtime.EventsEmit(ctx, name, payload)
	}
}

func (a *App) startup(ctx context.Context) {
	a.setContext(ctx)
	if a.sock != nil {
		a.emitEvent("socket:status", a.sock.Status())
	}
}

func (a *App) initCoreServices(port int, allowLAN bool) error {
	updater.CleanupStaleOldExecutables(a.paths.BaseDir)
	if err := a.paths.EnsureDataDir(); err != nil {
		return fmt.Errorf("tạo thư mục Data thất bại: %w", err)
	}

	store, err := storage.Open(a.paths.DBPath)
	if err != nil {
		return err
	}
	a.store = store
	a.accounts = account.NewService(store)
	a.runner = launcher.NewRunner(a.paths.GameExePath, a.logger)
	a.history = socket.LoadHistory(a.paths.HistoryFile)

	a.sock = socket.NewServer(a.logger, func(st socket.ServerStatus) {
		a.emitEvent("socket:status", st)
	})
	a.skh = upskh.NewManager(a.sock, a.logger)
	a.skh.SetStateReader(socketStateAdapter{srv: a.sock})
	a.skh.SetOnChange(func() {
		a.emitEvent("upskh:changed", a.skh.ListActive())
	})
	a.sock.SetOnSessionClose(func(sessionID int) {
		if sessionID > 0 {
			a.skh.Stop(sessionID)
		}
		if a.sock.SessionCount() == 0 {
			a.skh.Stop(0)
		}
	})
	a.sock.SetOnCommandError(func(sessionID int, cmd, reason string) {
		a.emitEvent("socket:cmd_error", map[string]any{
			"sessionId": sessionID,
			"command":   cmd,
			"message":   reason,
		})
	})
	a.sock.SetOnSkhLoot(func(ev socket.SkhLootEvent) {
		a.emitEvent("skh:loot", ev)
	})

	if port > 0 {
		if _, err := os.Stat(a.paths.PortFile); os.IsNotExist(err) {
			_ = socket.WritePortFile(a.paths.PortFile, port)
		}
	}
	if err := a.sock.Start(port, allowLAN); err != nil {
		a.logger.Warn("socket", "Chưa tự mở được cổng %d: %v", port, err)
	}
	a.syncInitialCaptchaConfig()
	return nil
}

func (a *App) syncInitialCaptchaConfig() {
	if a.store == nil {
		return
	}
	cfg, err := a.store.LoadSettings()
	if err != nil {
		return
	}
	changed := false
	if strings.TrimSpace(cfg.CaptchaAPIKey) == "" {
		if raw, err := os.ReadFile(filepath.Join(a.paths.DataDir, launcher.CaptchaKeyFile)); err == nil {
			if v := strings.TrimSpace(string(raw)); v != "" {
				cfg.CaptchaAPIKey = v
				changed = true
			}
		}
	}
	if strings.TrimSpace(cfg.CaptchaURL) == "" {
		if raw, err := os.ReadFile(filepath.Join(a.paths.DataDir, launcher.CaptchaURLFile)); err == nil {
			if v := strings.TrimSpace(string(raw)); v != "" {
				cfg.CaptchaURL = v
				changed = true
			}
		}
	}
	if changed {
		_ = a.store.SaveSettings(cfg)
	}
	if err := launcher.SyncCaptchaFiles(a.paths.DataDir, cfg); err != nil {
		a.logger.Warn("captcha", "Không đồng bộ được Data/captcha_*.ini lúc khởi động: %v", err)
	}
}

func (a *App) shutdown(_ context.Context) {
	a.shutdownCoreServices()
}

func (a *App) shutdownCoreServices() {
	a.shutdownOnce.Do(func() {
		if a.runner != nil {
			a.runner.CancelLaunch()
		}
		if a.skh != nil {
			a.skh.StopAll()
		}
		if a.sock != nil {
			_ = a.sock.Stop()
		}
		if a.store != nil {
			_ = a.store.Close()
		}
	})
}

type socketStateAdapter struct {
	srv *socket.Server
}

func (s socketStateAdapter) SessionCount() int {
	return s.srv.SessionCount()
}

func (s socketStateAdapter) SessionStates() []upskh.SessionSnapshot {
	st := s.srv.Status()
	out := make([]upskh.SessionSnapshot, len(st.Sessions))
	for i, sess := range st.Sessions {
		out[i] = upskh.SessionSnapshot{
			ID:     sess.ID,
			MapID:  sess.MapID,
			ZoneID: sess.ZoneID,
			HP:     sess.HP,
			MaxHP:  sess.MaxHP,
		}
	}
	return out
}

func syncPortFileFromAddr(portFile, localAddr string) error {
	addr := strings.TrimSpace(localAddr)
	if addr == "" {
		addr = chung.DefaultLocalAddr
	}
	_, portStr, err := net.SplitHostPort(addr)
	if err != nil {
		return nil
	}
	portNum, err := strconv.Atoi(strings.TrimSpace(portStr))
	if err != nil || portNum < 1 || portNum > 65535 {
		return nil
	}
	return socket.WritePortFile(portFile, portNum)
}

func smokeSampleInput() account.ImportBulkInput {
	return account.ImportBulkInput{
		RawText: "smoke_user|1|smoke_pass",
		Format:  account.FormatTkSvMk,
	}
}

// GetBrandInfo trả về thông tin thương hiệu MOD X · H TEAM cho giao diện.
func (a *App) GetBrandInfo() chung.BrandInfo {
	return chung.GetBrandInfo()
}

// GetAppPaths trả về các đường dẫn dữ liệu quan trọng để hiển thị thông tin hệ thống.
func (a *App) GetAppPaths() map[string]string {
	return map[string]string{
		"baseDir": a.paths.BaseDir,
		"dbPath":  a.paths.DBPath,
		"gameExe": a.paths.GameExePath,
	}
}

// GetRecentLogs trả về danh sách nhật ký hoạt động gần nhất.
func (a *App) GetRecentLogs() []chung.LogEntry {
	return a.logger.Recent()
}

// OpenExternalURL mở đường dẫn http/https an toàn bằng trình duyệt mặc định.
func (a *App) OpenExternalURL(rawURL string) error {
	parsed, err := url.Parse(strings.TrimSpace(rawURL))
	if err != nil || (parsed.Scheme != "http" && parsed.Scheme != "https") || parsed.Host == "" {
		return errors.New("chỉ cho phép mở liên kết http hoặc https")
	}
	if ctx := a.getContext(); ctx != nil {
		runtime.BrowserOpenURL(ctx, parsed.String())
	}
	return nil
}

// GetSettings đọc toàn bộ cấu hình từ SettingView.
func (a *App) GetSettings() (storage.Settings, error) {
	return a.store.LoadSettings()
}

// SaveSettings lưu toàn bộ cấu hình vào SettingView, đồng bộ Data\port.ini + Data\captcha_*.ini
// và đẩy lệnh nạp lại cấu hình Captcha xuống các cửa sổ game đang kết nối.
func (a *App) SaveSettings(cfg storage.Settings) error {
	trimmedProxy := strings.TrimSpace(cfg.ProxyClient)
	if trimmedProxy != "" && trimmedProxy != "0" && trimmedProxy != "1" {
		if norm, err := account.ParseProxyLine(trimmedProxy); err == nil {
			cfg.ProxyClient = norm.Canonical()
		}
	}
	if err := a.store.SaveSettings(cfg); err != nil {
		return err
	}
	if err := syncPortFileFromAddr(a.paths.PortFile, cfg.LocalAddr); err != nil {
		a.logger.Warn("socket", "Không đồng bộ được Data/port.ini từ SaveSettings: %v", err)
	}
	if err := launcher.SyncCaptchaFiles(a.paths.DataDir, cfg); err != nil {
		a.logger.Warn("captcha", "Không đồng bộ được Data/captcha_*.ini từ SaveSettings: %v", err)
	}
	if a.sock != nil && a.sock.SessionCount() > 0 {
		a.sock.Broadcast("captcha_reload")
	}
	return nil
}

// CheckCaptchaKey kiểm tra link API & key Captcha hiện tại đang sống hay đã khóa/hết hạn/hết lượt.
func (a *App) CheckCaptchaKey(rawURL, apiKey string) launcher.CaptchaCheckResult {
	return launcher.CheckCaptchaKey(a.launchContext(), rawURL, apiKey)
}

// ListAccounts trả về danh sách tài khoản đã áp dụng ẩn TK/Proxy theo cấu hình.
func (a *App) ListAccounts() ([]account.DisplayAccount, error) {
	cfg, err := a.store.LoadSettings()
	if err != nil {
		return nil, err
	}
	return a.accounts.ListForDisplay(cfg.HideUsername, cfg.HideProxy)
}

// AddAccount thêm 1 tài khoản mới vào CSDL.
func (a *App) AddAccount(in account.AddOneInput) (account.DisplayAccount, error) {
	acc, err := a.accounts.AddOne(in)
	if err != nil {
		return account.DisplayAccount{}, err
	}
	a.logger.Info("account", "Đã thêm tài khoản #%d (%s, SV %d)", acc.ID, acc.Username, acc.Server)
	return account.DisplayAccount{
		ID:       acc.ID,
		Username: acc.Username,
		Server:   acc.Server,
		Proxy:    acc.Proxy,
		Note:     acc.Note,
	}, nil
}

// ImportBulkAccounts nhập nhiều tài khoản theo 1 trong 8 định dạng chuẩn.
func (a *App) ImportBulkAccounts(in account.ImportBulkInput) (int, error) {
	count, err := a.accounts.ImportBulk(in)
	if err != nil {
		return 0, err
	}
	a.logger.Info("account", "Đã nhập hàng loạt %d tài khoản (%s)", count, in.Format)
	return count, nil
}

// ChangePassword đổi mật khẩu cho các tài khoản chọn.
func (a *App) ChangePassword(ids []int, newPass string, alreadyEncrypted bool) error {
	if err := a.accounts.ChangePassword(ids, newPass, alreadyEncrypted); err != nil {
		return err
	}
	a.logger.Info("account", "Đã đổi mật khẩu cho %d tài khoản", len(ids))
	return nil
}

// ChangeNote đổi ghi chú cho các tài khoản chọn.
func (a *App) ChangeNote(ids []int, note string) error {
	return a.accounts.ChangeNote(ids, note)
}

// ChangeProxy gán danh sách Proxy xoay vòng cho các tài khoản chọn.
func (a *App) ChangeProxy(ids []int, rawProxyText string) error {
	return a.accounts.ChangeProxy(ids, rawProxyText)
}

// ClearProxy xóa Proxy khỏi các tài khoản chọn.
func (a *App) ClearProxy(ids []int) error {
	return a.accounts.ClearProxy(ids)
}

// CheckProxyLines kiểm tra sống/chết (Live/Die) thực tế cho từng dòng Proxy trong hộp thoại gán Proxy.
func (a *App) CheckProxyLines(rawText string) []account.ProxyCheckResult {
	return account.CheckProxyLines(a.launchContext(), rawText)
}

// CheckAccountProxies kiểm tra sống/chết Proxy đang gán cho các tài khoản chọn (hoặc toàn bộ nếu ids rỗng).
func (a *App) CheckAccountProxies(ids []int) ([]account.AccountProxyCheckResult, error) {
	var accs []storage.Account
	var err error
	if len(ids) > 0 {
		accs, err = a.store.GetAccountsByIDs(ids)
	} else {
		accs, err = a.store.ListAccounts()
	}
	if err != nil {
		return nil, err
	}
	var lines []string
	var idOrder []int
	for _, acc := range accs {
		if strings.TrimSpace(acc.Proxy) == "" {
			continue
		}
		lines = append(lines, acc.Proxy)
		idOrder = append(idOrder, acc.ID)
	}
	if len(lines) == 0 {
		return []account.AccountProxyCheckResult{}, nil
	}
	rawRes := account.CheckProxyLines(a.launchContext(), strings.Join(lines, "\n"))
	out := make([]account.AccountProxyCheckResult, 0, len(rawRes))
	for i, r := range rawRes {
		if i >= len(idOrder) {
			break
		}
		out = append(out, account.AccountProxyCheckResult{
			AccountID: idOrder[i],
			Canonical: r.Canonical,
			Compact:   r.Compact,
			Sticky:    r.Sticky,
			Alive:     r.Alive,
			ExitIP:    r.ExitIP,
			LatencyMs: r.LatencyMs,
			Error:     r.Error,
		})
	}
	return out, nil
}

// RotateAccountProxies xoay session IP mới cho Proxy sticky của các tài khoản chọn,
// lưu vào CSDL và đẩy lệnh proxy_set trực tiếp xuống các cửa sổ game đang chạy để đổi IP ngay không cần tắt tab.
func (a *App) RotateAccountProxies(ids []int) (account.RotateProxyReport, error) {
	if len(ids) == 0 {
		return account.RotateProxyReport{}, errors.New("chưa chọn tài khoản nào để đổi IP Proxy")
	}
	accs, err := a.store.GetAccountsByIDs(ids)
	if err != nil {
		return account.RotateProxyReport{}, err
	}
	rep := account.RotateProxyReport{Total: len(accs)}
	for _, acc := range accs {
		oldP := strings.TrimSpace(acc.Proxy)
		if oldP == "" {
			rep.Skipped++
			rep.Items = append(rep.Items, account.RotateProxyItem{
				AccountID: acc.ID,
				Note:      "Tài khoản chưa gán Proxy",
			})
			continue
		}
		newP, rotated, rErr := account.RotateStickyProxy(oldP)
		if rErr != nil {
			rep.Skipped++
			rep.Items = append(rep.Items, account.RotateProxyItem{
				AccountID: acc.ID,
				OldProxy:  oldP,
				Note:      "Proxy lỗi định dạng: " + rErr.Error(),
			})
			continue
		}
		pushed := 0
		if rotated {
			if err := a.store.UpdateProxyBatch([]int{acc.ID}, []string{newP}); err != nil {
				rep.Skipped++
				rep.Items = append(rep.Items, account.RotateProxyItem{
					AccountID: acc.ID,
					OldProxy:  oldP,
					Note:      "Lưu DB thất bại: " + err.Error(),
				})
				continue
			}
			rep.Rotated++
			if a.sock != nil {
				pushed = a.sock.SendToAccount(acc.ID, "proxy_set "+newP)
			}
			if pushed > 0 {
				rep.LivePushed += pushed
			}
			note := "Đã xoay session IP mới"
			if pushed > 0 {
				note = fmt.Sprintf("Đã xoay & đẩy đổi IP live (%d tab)", pushed)
			}
			rep.Items = append(rep.Items, account.RotateProxyItem{
				AccountID:  acc.ID,
				OldProxy:   oldP,
				NewProxy:   newP,
				Compact:    account.FormatCompactProxy(newP),
				Rotated:    true,
				LivePushed: pushed > 0,
				Note:       note,
			})
		} else {
			if a.sock != nil {
				pushed = a.sock.SendToAccount(acc.ID, "proxy_rotate")
			}
			if pushed > 0 {
				rep.LivePushed += pushed
			}
			rep.Skipped++
			note := "Proxy tĩnh (không có -session-)"
			if pushed > 0 {
				note = fmt.Sprintf("Proxy tĩnh — đã yêu cầu nối lại (%d tab)", pushed)
			}
			rep.Items = append(rep.Items, account.RotateProxyItem{
				AccountID:  acc.ID,
				OldProxy:   oldP,
				NewProxy:   newP,
				Compact:    account.FormatCompactProxy(newP),
				Rotated:    false,
				LivePushed: pushed > 0,
				Note:       note,
			})
		}
	}
	a.logger.Info("account", "Đổi IP Proxy: %d/%d xoay session, đẩy live %d tab", rep.Rotated, rep.Total, rep.LivePushed)
	return rep, nil
}

// DeleteAccounts xóa các tài khoản theo danh sách ID.
func (a *App) DeleteAccounts(ids []int) error {
	return a.accounts.Delete(ids)
}

// DeleteAllAccounts xóa toàn bộ tài khoản.
func (a *App) DeleteAllAccounts() error {
	return a.accounts.DeleteAll()
}

// ResetAccountIDs sắp xếp lại số thứ tự ID liền mạch 1..N (chặn khi đang đăng nhập).
func (a *App) ResetAccountIDs() error {
	if a.runner.IsBusy() {
		return errors.New("đang đăng nhập game, vui lòng đợi xong trước khi sắp xếp lại STT")
	}
	return a.accounts.ResetIDs()
}

// IsLauncherBusy báo trạng thái đang mở hàng loạt hay không.
func (a *App) IsLauncherBusy() bool {
	return a.runner.IsBusy()
}

// CancelLaunch hủy quá trình mở game hàng loạt đang chạy (nếu có).
func (a *App) CancelLaunch() bool {
	if a.runner == nil {
		return false
	}
	return a.runner.CancelLaunch()
}

func (a *App) launchContext() context.Context {
	if ctx := a.getContext(); ctx != nil {
		return ctx
	}
	return context.Background()
}

// LaunchSelected mở game cho danh sách ID tài khoản chọn.
func (a *App) LaunchSelected(ids []int) (launcher.LaunchReport, error) {
	accs, err := a.store.GetAccountsByIDs(ids)
	if err != nil {
		return launcher.LaunchReport{}, err
	}
	cfg, err := a.store.LoadSettings()
	if err != nil {
		return launcher.LaunchReport{}, err
	}
	return a.runner.LaunchAccountsContext(a.launchContext(), accs, cfg)
}

// LaunchAll mở game cho toàn bộ tài khoản trong bảng.
func (a *App) LaunchAll() (launcher.LaunchReport, error) {
	accs, err := a.store.ListAccounts()
	if err != nil {
		return launcher.LaunchReport{}, err
	}
	cfg, err := a.store.LoadSettings()
	if err != nil {
		return launcher.LaunchReport{}, err
	}
	return a.runner.LaunchAccountsContext(a.launchContext(), accs, cfg)
}

// LaunchRange mở game cho các tài khoản từ fromID đến toID.
func (a *App) LaunchRange(fromID, toID int) (launcher.LaunchReport, error) {
	accs, err := a.store.GetAccountsByRange(fromID, toID)
	if err != nil {
		return launcher.LaunchReport{}, err
	}
	cfg, err := a.store.LoadSettings()
	if err != nil {
		return launcher.LaunchReport{}, err
	}
	return a.runner.LaunchAccountsContext(a.launchContext(), accs, cfg)
}

// ArrangeGameWindows sắp xếp toàn bộ cửa sổ ModX_Game đang mở thành lưới 192×208.
func (a *App) ArrangeGameWindows() (int, error) {
	return a.runner.ArrangeAllWindows()
}
