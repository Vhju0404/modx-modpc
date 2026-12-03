// File captcha_sync.go đồng bộ cấu hình Auto Captcha (URL, API Key, bật/tắt)
// ra các tệp Data\captcha_url.ini, Data\captcha_api.ini, Data\captcha_auto.ini theo kiểu ghi nguyên tử.
package launcher

import (
	"fmt"
	"os"
	"path/filepath"
	"strings"

	"modx/hteam-modpc/src/storage"
)

const (
	CaptchaKeyFile    = "captcha_api.ini"
	CaptchaURLFile    = "captcha_url.ini"
	CaptchaAutoFile   = "captcha_auto.ini"
	DefaultCaptchaURL = "https://antibug.online/api/solve-text"
)

// EffectiveCaptchaURL trả về URL tùy chỉnh nếu người dùng đã nhập, ngược lại dùng mặc định antibug.online.
func EffectiveCaptchaURL(raw string) string {
	trimmed := strings.TrimSpace(raw)
	if trimmed != "" {
		return trimmed
	}
	return DefaultCaptchaURL
}

// WriteTextAtomic ghi tệp UTF-8 (không BOM) qua tệp tạm cùng thư mục rồi đổi tên để tránh đọc dở khi đa tab.
func WriteTextAtomic(path, text string) error {
	dir := filepath.Dir(path)
	if err := os.MkdirAll(dir, 0o755); err != nil {
		return err
	}
	tmp, err := os.CreateTemp(dir, ".tmp-captcha-*")
	if err != nil {
		return os.WriteFile(path, []byte(text), 0o644)
	}
	tmpName := tmp.Name()
	cleanup := true
	defer func() {
		if cleanup {
			_ = os.Remove(tmpName)
		}
	}()
	if _, err := tmp.WriteString(text); err != nil {
		_ = tmp.Close()
		return err
	}
	if err := tmp.Close(); err != nil {
		return err
	}
	if err := os.Rename(tmpName, path); err != nil {
		// Trên Windows, os.Rename có thể gặp chia sẻ tệp khi game vừa mở đọc -> fallback WriteFile.
		if wErr := os.WriteFile(path, []byte(text), 0o644); wErr != nil {
			return fmt.Errorf("ghi %s thất bại: %w", filepath.Base(path), wErr)
		}
		return nil
	}
	cleanup = false
	return nil
}

// SyncCaptchaFiles đồng bộ toàn bộ cấu hình Captcha từ QLTK xuống thư mục Data\ của ModX_Game.exe.
func SyncCaptchaFiles(dataDir string, cfg storage.Settings) error {
	if strings.TrimSpace(dataDir) == "" {
		return nil
	}
	autoFlag := "0"
	if cfg.CaptchaAutoSolve {
		autoFlag = "1"
	}
	urlVal := strings.TrimSpace(cfg.CaptchaURL)
	keyVal := strings.TrimSpace(cfg.CaptchaAPIKey)
	if urlVal == "" && (keyVal != "" || cfg.CaptchaAutoSolve) {
		urlVal = DefaultCaptchaURL
	}
	items := []struct {
		name string
		val  string
	}{
		{CaptchaURLFile, urlVal},
		{CaptchaKeyFile, keyVal},
		{CaptchaAutoFile, autoFlag},
	}
	for _, it := range items {
		if err := WriteTextAtomic(filepath.Join(dataDir, it.name), it.val); err != nil {
			return err
		}
	}
	return nil
}
