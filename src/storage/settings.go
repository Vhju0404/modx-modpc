// File settings.go đọc/ghi cấu hình giao diện và khởi chạy game vào bảng SettingView.
// Hàm chính: DefaultSettings, LoadSettings, SaveSettings, SaveRawSetting.
package storage

import (
	"database/sql"
	"fmt"
	"strings"

	"modx/hteam-modpc/src/chung"
)

// Settings chứa toàn bộ cấu hình hiển thị và tham số khởi chạy ModX_Game.exe.
type Settings struct {
	HideUsername     bool   `json:"hideUsername"`
	HideProxy        bool   `json:"hideProxy"`
	SizeClient       string `json:"sizeClient"`   // "1024 x 600", "480 x 320", hoặc "W x H" tùy chỉnh
	ZoomLevel        string `json:"zoomLevel"`    // "-1", "1", "2", "3", "4"
	FPS              string `json:"fps"`          // "-2", "-1", "10".."480"
	GraphicLevel     string `json:"graphicLevel"` // "-1", "0".."5"
	ProxyClient      string `json:"proxyClient"`  // "0" (theo nick), "1" (không dùng), hoặc chuỗi proxy riêng
	LocalEnabled     bool   `json:"localEnabled"`
	LocalAddr        string `json:"localAddr"`
	NgrokEnabled     bool   `json:"ngrokEnabled"`
	NgrokAddr        string `json:"ngrokAddr"`
	ExpandConfig     bool   `json:"expandConfig"`
	ExeName          string `json:"exeName"`          // Tiền tố tiêu đề cửa sổ game, mặc định "ModX_"
	CaptchaAutoSolve bool   `json:"captchaAutoSolve"` // Tự động giải captcha trên mọi tab game
	CaptchaURL       string `json:"captchaUrl"`       // URL API giải captcha tùy chọn (không khóa cứng)
	CaptchaAPIKey    string `json:"captchaApiKey"`    // API Key giải captcha dùng chung
}

// DefaultSettings trả về bộ cấu hình mặc định chuẩn MOD X · H TEAM.
func DefaultSettings() Settings {
	return Settings{
		HideUsername: false,
		HideProxy:    false,
		SizeClient:   "480 x 320",
		ZoomLevel:    "-1",
		FPS:          "60",
		GraphicLevel: "-1",
		ProxyClient:  "0",
		LocalEnabled: true,
		LocalAddr:    chung.DefaultLocalAddr,
		NgrokEnabled: false,
		NgrokAddr:    chung.DefaultNgrokAddr,
		ExpandConfig: true,
		ExeName:      chung.DefaultWindowPrefix,
	}
}

// LoadSettings đọc toàn bộ bảng SettingView và ghép với giá trị mặc định.
func (s *Store) LoadSettings() (Settings, error) {
	rows, err := s.db.Query(`SELECT column_name, setting_value FROM SettingView`)
	if err != nil {
		return DefaultSettings(), fmt.Errorf("đọc SettingView thất bại: %w", err)
	}
	defer rows.Close()

	raw := make(map[string]string)
	for rows.Next() {
		var (
			k string
			v sql.NullString
		)
		if err := rows.Scan(&k, &v); err != nil {
			return DefaultSettings(), err
		}
		if v.Valid {
			raw[k] = v.String
		}
	}
	if err := rows.Err(); err != nil {
		return DefaultSettings(), err
	}

	return parseSettingsMap(raw), nil
}

func parseSettingsMap(raw map[string]string) Settings {
	cfg := DefaultSettings()
	if v, ok := raw["HideUsername"]; ok {
		cfg.HideUsername = v == "1"
	}
	if v, ok := raw["HideProxy"]; ok {
		cfg.HideProxy = v == "1"
	}
	if v, ok := raw["size_client"]; ok && strings.Contains(strings.ToLower(v), "x") {
		cfg.SizeClient = strings.TrimSpace(v)
	}
	if v, ok := raw["zoom_level"]; ok && v != "" {
		cfg.ZoomLevel = v
	}
	if v, ok := raw["fps"]; ok && v != "" {
		cfg.FPS = v
	}
	if v, ok := raw["graphic_level"]; ok && v != "" {
		cfg.GraphicLevel = v
	}
	if v, ok := raw["proxy_client"]; ok && v != "" && v != "-1" {
		cfg.ProxyClient = v
	}
	if v, ok := raw["manager_local"]; ok {
		cfg.LocalEnabled, cfg.LocalAddr = parseToggleAddr(v, chung.DefaultLocalAddr)
	}
	if v, ok := raw["manager_ngrok"]; ok {
		cfg.NgrokEnabled, cfg.NgrokAddr = parseToggleAddr(v, chung.DefaultNgrokAddr)
	}
	if v, ok := raw["expand_config"]; ok {
		cfg.ExpandConfig = v == "1"
	}
	if v, ok := raw["exe_name"]; ok && strings.TrimSpace(v) != "" {
		cfg.ExeName = strings.TrimSpace(v)
	}
	if v, ok := raw["captcha_auto_solve"]; ok {
		cfg.CaptchaAutoSolve = v == "1"
	}
	if v, ok := raw["captcha_url"]; ok {
		cfg.CaptchaURL = strings.TrimSpace(v)
	}
	if v, ok := raw["captcha_api_key"]; ok {
		cfg.CaptchaAPIKey = strings.TrimSpace(v)
	}
	return cfg
}

func parseToggleAddr(val, fallback string) (bool, string) {
	if val == "" || val == "-1" {
		return false, fallback
	}
	if strings.HasPrefix(val, "-") {
		addr := strings.TrimSpace(val[1:])
		if addr == "" || addr == "1" {
			addr = fallback
		}
		return true, addr
	}
	return false, strings.TrimSpace(val)
}

func formatToggleAddr(enabled bool, addr string) string {
	clean := strings.TrimSpace(addr)
	if enabled {
		return "-" + clean
	}
	return clean
}

func boolToFlag(b bool) string {
	if b {
		return "1"
	}
	return "0"
}

// SaveRawSetting lưu 1 cặp khóa-giá trị vào SettingView.
func (s *Store) SaveRawSetting(key, value string) error {
	_, err := s.db.Exec(
		`INSERT OR REPLACE INTO SettingView (column_name, setting_value) VALUES (?, ?)`,
		key, value,
	)
	return err
}

// SaveSettings lưu trọn bộ cấu hình vào SettingView trong 1 giao dịch.
func (s *Store) SaveSettings(cfg Settings) error {
	if strings.TrimSpace(cfg.ExeName) == "" {
		cfg.ExeName = chung.DefaultWindowPrefix
	}
	if strings.TrimSpace(cfg.LocalAddr) == "" {
		cfg.LocalAddr = chung.DefaultLocalAddr
	}
	if strings.TrimSpace(cfg.NgrokAddr) == "" {
		cfg.NgrokAddr = chung.DefaultNgrokAddr
	}

	pairs := map[string]string{
		"HideUsername":       boolToFlag(cfg.HideUsername),
		"HideProxy":          boolToFlag(cfg.HideProxy),
		"size_client":        strings.TrimSpace(cfg.SizeClient),
		"zoom_level":         cfg.ZoomLevel,
		"fps":                cfg.FPS,
		"graphic_level":      cfg.GraphicLevel,
		"proxy_client":       cfg.ProxyClient,
		"manager_local":      formatToggleAddr(cfg.LocalEnabled, cfg.LocalAddr),
		"manager_ngrok":      formatToggleAddr(cfg.NgrokEnabled, cfg.NgrokAddr),
		"expand_config":      boolToFlag(cfg.ExpandConfig),
		"exe_name":           cfg.ExeName,
		"captcha_auto_solve": boolToFlag(cfg.CaptchaAutoSolve),
		"captcha_url":        strings.TrimSpace(cfg.CaptchaURL),
		"captcha_api_key":    strings.TrimSpace(cfg.CaptchaAPIKey),
	}

	tx, err := s.db.Begin()
	if err != nil {
		return err
	}
	defer func() { _ = tx.Rollback() }()

	stmt, err := tx.Prepare(`INSERT OR REPLACE INTO SettingView (column_name, setting_value) VALUES (?, ?)`)
	if err != nil {
		return err
	}
	defer stmt.Close()

	for k, v := range pairs {
		if _, err := stmt.Exec(k, v); err != nil {
			return fmt.Errorf("lưu cấu hình %s thất bại: %w", k, err)
		}
	}
	return tx.Commit()
}
