// Package launcher chịu trách nhiệm dựng tham số khởi chạy, mở tiến trình ModX_Game.exe và sắp xếp cửa sổ Win32.
// File args.go dựng đủ 12 tham số dòng lệnh chuẩn cho Unity Client (ModX_Game.exe) và tọa độ lưới 192×208.
// Hàm chính: BuildLaunchArgs, BuildClientArgs, ServerKeyForAccount, WindowTitleForAccount, ParseClientSize, CalcGridPosition.
package launcher

import (
	"fmt"
	"strconv"
	"strings"

	"modx/hteam-modpc/src/account"
	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/crypto"
	"modx/hteam-modpc/src/storage"
)

const (
	GridCellWidth  = 192
	GridCellHeight = 208
)

// WindowTitleForAccount trả về tiêu đề cửa sổ duy nhất của tài khoản (vd: "ModX_1").
func WindowTitleForAccount(exePrefix string, accountID int) string {
	prefix := strings.TrimSpace(exePrefix)
	if prefix == "" {
		prefix = chung.DefaultWindowPrefix
	}
	return prefix + strconv.Itoa(accountID)
}

// ParseClientSize tách chuỗi độ phân giải dạng "1024 x 600" thành (width, height).
func ParseClientSize(sizeClient string) (int, int, error) {
	parts := strings.Split(strings.ToLower(sizeClient), "x")
	if len(parts) != 2 {
		return 0, 0, fmt.Errorf("độ phân giải %q không đúng dạng 'W x H'", sizeClient)
	}
	w, err := strconv.Atoi(strings.TrimSpace(parts[0]))
	if err != nil || w <= 0 {
		return 0, 0, fmt.Errorf("chiều rộng không hợp lệ trong %q", sizeClient)
	}
	h, err := strconv.Atoi(strings.TrimSpace(parts[1]))
	if err != nil || h <= 0 {
		return 0, 0, fmt.Errorf("chiều cao không hợp lệ trong %q", sizeClient)
	}
	return w, h, nil
}

// BuildLaunchArgs tạo đúng 12 tham số dòng lệnh cho ModX_Game.exe (Unity Client):
// [0]width [1]height [2]graphicLevel [3]fps [4]zoomLevel
// [5]isConnectLocal [6]localIP [7]isConnectServer [8]serverIP
// [9]HEX(id|user|plainPass|server) [10]HEX(proxy|"null") [11]HEX("MOD X - H TEAM|-1|2099")
func BuildLaunchArgs(acc storage.Account, cfg storage.Settings) ([]string, error) {
	width, height, err := ParseClientSize(cfg.SizeClient)
	if err != nil {
		return nil, err
	}

	var plainPass string
	if strings.TrimSpace(acc.Password) == "" && account.IsGuestUsername(acc.Username) {
		plainPass = ""
	} else {
		plainPass, err = crypto.DecryptPassword(acc.Password)
		if err != nil {
			return nil, fmt.Errorf("không giải mã được mật khẩu tài khoản #%d: %w", acc.ID, err)
		}
	}
	if strings.Contains(acc.Username, "|") || strings.Contains(plainPass, "|") {
		return nil, fmt.Errorf("tài khoản #%d hoặc mật khẩu chứa ký tự '|' không hợp lệ cho tham số CLI", acc.ID)
	}

	localFlag := boolToIntStr(cfg.LocalEnabled)
	localAddr := fallbackStr(cfg.LocalAddr, chung.DefaultLocalAddr)
	ngrokFlag := boolToIntStr(cfg.NgrokEnabled)
	ngrokAddr := fallbackStr(cfg.NgrokAddr, chung.DefaultNgrokAddr)

	userPayload := fmt.Sprintf("%d|%s|%s|%d", acc.ID, acc.Username, plainPass, acc.Server)
	proxyValue := resolveProxyValue(acc.Proxy, cfg.ProxyClient)

	return []string{
		strconv.Itoa(width),
		strconv.Itoa(height),
		fallbackStr(cfg.GraphicLevel, "-1"),
		fallbackStr(cfg.FPS, "-2"),
		fallbackStr(cfg.ZoomLevel, "-1"),
		localFlag,
		localAddr,
		ngrokFlag,
		ngrokAddr,
		crypto.EncodeUTF8Hex(userPayload),
		crypto.EncodeUTF8Hex(proxyValue),
		crypto.EncodeUTF8Hex(chung.DefaultUnlockPayload),
	}, nil
}

// BuildClientArgs là bí danh của BuildLaunchArgs trả về đủ 12 tham số CLI chuẩn cho ModX_Game.exe.
func BuildClientArgs(acc storage.Account, cfg storage.Settings) ([]string, error) {
	return BuildLaunchArgs(acc, cfg)
}

// ServerKeyForAccount tạo mã khóa tệp Data\Login\<key> khớp 1-1 với AutoController.GetServerKey (RVA 0x18D1E0).
func ServerKeyForAccount(username string, server int) string {
	cleanUser := strings.ReplaceAll(strings.TrimSpace(username), ".", "_")
	return cleanUser + "_sv" + strconv.Itoa(server)
}

func resolveProxyValue(accountProxy, settingProxy string) string {
	switch strings.TrimSpace(settingProxy) {
	case "", "0": // Dùng proxy riêng của từng nick
		if strings.TrimSpace(accountProxy) == "" {
			return "null"
		}
		return normalizeProxyScheme(accountProxy)
	case "1": // Không dùng proxy
		return "null"
	default: // Dùng proxy chung cấu hình ở panel
		return normalizeProxyScheme(settingProxy)
	}
}

func normalizeProxyScheme(raw string) string {
	trimmed := strings.TrimSpace(raw)
	if trimmed == "" || strings.EqualFold(trimmed, "null") {
		return "null"
	}
	idx := strings.IndexByte(trimmed, ':')
	if idx <= 0 {
		return trimmed
	}
	scheme := strings.ToLower(strings.TrimSpace(trimmed[:idx]))
	if scheme == "http" || scheme == "socks5" {
		return scheme + trimmed[idx:]
	}
	return trimmed
}

// CalcGridPosition tính tọa độ (x, y) đặt cửa sổ game trên lưới 192×208.
func CalcGridPosition(index, screenWidth, screenHeight int) (int, int) {
	if index < 0 {
		index = 0
	}
	cols := screenWidth / GridCellWidth
	if cols <= 0 {
		cols = 1
	}
	rows := screenHeight/GridCellHeight - 1
	if rows <= 0 {
		rows = 1
	}
	x := (index % cols) * GridCellWidth
	y := ((index / cols) % rows) * GridCellHeight
	return x, y
}

func boolToIntStr(b bool) string {
	if b {
		return "1"
	}
	return "0"
}

func fallbackStr(val, def string) string {
	if strings.TrimSpace(val) == "" {
		return def
	}
	return strings.TrimSpace(val)
}
