// Package updater đọc link cập nhật từ Data\update.ini, tải tệp zip có báo tiến độ
// và giải nén an toàn (chống lỗ hổng ZipSlip, tự bỏ qua tệp exe đang chạy).
// Hàm chính: ReadUpdateURL, SaveUpdateURL, RunUpdate.
package updater

import (
	"archive/zip"
	"context"
	"crypto/sha256"
	"encoding/hex"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/url"
	"os"
	"path/filepath"
	"strings"
	"time"

	"modx/hteam-modpc/src/chung"
)

const (
	maxUpdateZipBytes           = 500 * 1024 * 1024 // Giới hạn tải & tổng dung lượng giải nén 500 MB (chống Zip Bomb)
	maxZipEntries               = 5000              // Giới hạn số tệp tối đa trong 1 gói cập nhật
	progressEmitInterval        = 150 * time.Millisecond
	httpTimeout                 = 5 * time.Minute
	legacyPlaceholderRepoSHA256 = "2d213f7a286bfb69d559002308f92d8c5e74735e9e7217760e45d7a5623ae5ef"
)

// Progress báo cáo tiến độ tải/giải nén về giao diện.
type Progress struct {
	Stage      string `json:"stage"`   // "downloading", "extracting", "done", "error"
	Percent    int    `json:"percent"` // 0..100
	Downloaded int64  `json:"downloaded"`
	Total      int64  `json:"total"`
	Message    string `json:"message"`
}

func isLegacyPlaceholderURL(rawURL string) bool {
	parsed, err := url.Parse(strings.TrimSpace(rawURL))
	if err != nil || !strings.EqualFold(parsed.Hostname(), "github.com") {
		return false
	}
	trimmed := strings.TrimPrefix(strings.ToLower(parsed.Path), "/")
	parts := strings.SplitN(trimmed, "/", 3)
	if len(parts) < 2 {
		return false
	}
	sum := sha256.Sum256([]byte(parts[0] + "/" + parts[1]))
	return hex.EncodeToString(sum[:]) == legacyPlaceholderRepoSHA256
}

// ReadUpdateURL đọc URL tải cập nhật từ Data\update.ini (ưu tiên env nếu có).
// Trả về chuỗi rỗng ("") khi đang ở chế độ Local hoặc còn lưu URL mẫu đã ngừng dùng.
func ReadUpdateURL(updateFile string) string {
	if envURL := strings.TrimSpace(os.Getenv("MODX_UPDATE_URL")); envURL != "" {
		if isLegacyPlaceholderURL(envURL) {
			return chung.DefaultUpdateURL
		}
		return envURL
	}
	raw, err := os.ReadFile(updateFile)
	if err != nil {
		return chung.DefaultUpdateURL
	}
	line := strings.TrimSpace(string(raw))
	if line == "" || isLegacyPlaceholderURL(line) {
		return chung.DefaultUpdateURL
	}
	return line
}

// SaveUpdateURL lưu URL cập nhật vào Data\update.ini (cho phép rỗng để chuyển về chế độ Local, hoặc bắt buộc https://).
func SaveUpdateURL(updateFile, rawURL string) error {
	clean := strings.TrimSpace(rawURL)
	if clean != "" {
		if isLegacyPlaceholderURL(clean) {
			return errors.New("đường dẫn mẫu này đã ngừng hỗ trợ (chế độ Local); hãy để trống hoặc nhập URL HTTPS của bạn")
		}
		if err := validateURL(clean); err != nil {
			return err
		}
	}
	if err := os.MkdirAll(filepath.Dir(updateFile), 0o755); err != nil {
		return err
	}
	return os.WriteFile(updateFile, []byte(clean), 0o644)
}

func validateURL(rawURL string) error {
	parsed, err := url.Parse(rawURL)
	if err != nil {
		return fmt.Errorf("đường dẫn cập nhật không hợp lệ: %w", err)
	}
	if parsed.Scheme != "https" {
		return errors.New("đường dẫn cập nhật bắt buộc dùng giao thức bảo mật https://")
	}
	if parsed.Host == "" {
		return errors.New("đường dẫn cập nhật thiếu tên miền")
	}
	return nil
}

// RunUpdate tải tệp zip từ downloadURL (bắt buộc HTTPS, chống hạ cấp redirect HTTP) về thư mục tạm rồi giải nén an toàn vào destDir.
func RunUpdate(ctx context.Context, downloadURL, destDir string, onProgress func(Progress)) (int, error) {
	client := &http.Client{
		Timeout:       httpTimeout,
		CheckRedirect: enforceHTTPSRedirect,
	}
	return runUpdateWithClient(ctx, downloadURL, destDir, client, onProgress)
}

func enforceHTTPSRedirect(req *http.Request, via []*http.Request) error {
	if len(via) >= 10 {
		return errors.New("quá nhiều lần chuyển hướng (redirect) khi tải cập nhật")
	}
	if req.URL == nil || !strings.EqualFold(req.URL.Scheme, "https") {
		return errors.New("từ chối chuyển hướng (redirect) sang giao thức không bảo mật ngoài https://")
	}
	return nil
}

func runUpdateWithClient(ctx context.Context, downloadURL, destDir string, client *http.Client, onProgress func(Progress)) (int, error) {
	emit := func(p Progress) {
		if onProgress != nil {
			onProgress(p)
		}
	}
	cleanURL := strings.TrimSpace(downloadURL)
	if cleanURL == "" || isLegacyPlaceholderURL(cleanURL) {
		err := errors.New("đang chạy chế độ local (chưa cấu hình URL cập nhật HTTPS)")
		emit(Progress{Stage: "error", Percent: 0, Message: err.Error()})
		return 0, err
	}
	if err := validateURL(cleanURL); err != nil {
		return 0, err
	}
	if err := CheckWritableBeforeUpdate(destDir); err != nil {
		emit(Progress{Stage: "error", Percent: 0, Message: err.Error()})
		return 0, err
	}
	if client == nil {
		client = &http.Client{Timeout: httpTimeout}
	}
	if client.CheckRedirect == nil {
		cloned := *client
		cloned.CheckRedirect = enforceHTTPSRedirect
		client = &cloned
	}

	tmpFile, err := os.CreateTemp("", "modx_update_*.zip")
	if err != nil {
		return 0, fmt.Errorf("không tạo được tệp tạm: %w", err)
	}
	tmpPath := tmpFile.Name()
	_ = tmpFile.Close()
	defer os.Remove(tmpPath)

	emit(Progress{Stage: "downloading", Percent: 0, Message: "Đang kiểm tra bản phát hành mới nhất MOD X · H TEAM..."})
	resolvedURL, releaseTag := resolveLatestGitHubReleaseAsset(ctx, client, cleanURL)
	if releaseTag != "" {
		emit(Progress{Stage: "downloading", Percent: 2, Message: fmt.Sprintf("Phát hiện bản %s — đang tải gói cập nhật...", releaseTag)})
	}
	if err := downloadFile(ctx, client, resolvedURL, tmpPath, emit); err != nil {
		emit(Progress{Stage: "error", Message: err.Error()})
		return 0, err
	}

	if err := CheckWritableBeforeUpdate(destDir); err != nil {
		emit(Progress{Stage: "error", Percent: 85, Message: err.Error()})
		return 0, err
	}
	emit(Progress{Stage: "extracting", Percent: 90, Message: "Đang giải nén bản cập nhật..."})
	extracted, selfSwapped, err := extractZipSafeWithSwapInfo(tmpPath, destDir, currentExeBaseName(), maxUpdateZipBytes, maxZipEntries)
	if err != nil {
		emit(Progress{Stage: "error", Message: err.Error()})
		return 0, err
	}

	tagNote := ""
	if releaseTag != "" {
		tagNote = " [" + releaseTag + "]"
	}
	msg := fmt.Sprintf("Cập nhật hoàn tất%s (%d tệp đã được giải nén)", tagNote, extracted)
	if selfSwapped {
		msg = fmt.Sprintf("Cập nhật hoàn tất%s (%d tệp, đã nâng cấp cả QLTK) — hãy tắt QLTK mở lại để áp dụng!", tagNote, extracted)
	}
	emit(Progress{Stage: "done", Percent: 100, Message: msg})
	return extracted, nil
}

func downloadFile(ctx context.Context, client *http.Client, downloadURL, destPath string, emit func(Progress)) error {
	req, err := http.NewRequestWithContext(ctx, http.MethodGet, downloadURL, nil)
	if err != nil {
		return err
	}
	req.Header.Set("User-Agent", "ModX_HTeam_ModPC/"+chung.AppVersion)

	resp, err := client.Do(req)
	if err != nil {
		return fmt.Errorf("tải bản cập nhật thất bại: %w", err)
	}
	defer resp.Body.Close()

	if resp.StatusCode != http.StatusOK {
		return fmt.Errorf("máy chủ trả về mã lỗi HTTP %d", resp.StatusCode)
	}

	out, err := os.Create(destPath)
	if err != nil {
		return err
	}
	defer out.Close()

	var (
		downloaded int64
		total      = resp.ContentLength
		buf        = make([]byte, 32*1024)
		lastPct    = -1
		lastEmit   = time.Time{}
	)
	limited := io.LimitReader(resp.Body, maxUpdateZipBytes+1)
	for {
		n, readErr := limited.Read(buf)
		if n > 0 {
			downloaded += int64(n)
			if downloaded > maxUpdateZipBytes {
				return errors.New("tệp cập nhật vượt quá giới hạn an toàn 500 MB")
			}
			if _, wErr := out.Write(buf[:n]); wErr != nil {
				return wErr
			}
			pct := 50
			if total > 0 {
				pct = int((downloaded * 85) / total)
				if pct > 85 {
					pct = 85
				}
			}
			now := time.Now()
			if emit != nil && (pct != lastPct || now.Sub(lastEmit) >= progressEmitInterval) {
				lastPct = pct
				lastEmit = now
				emit(Progress{
					Stage:      "downloading",
					Percent:    pct,
					Downloaded: downloaded,
					Total:      total,
					Message:    fmt.Sprintf("Đang tải... %.1f MB", float64(downloaded)/(1024*1024)),
				})
			}
		}
		if readErr == io.EOF {
			break
		}
		if readErr != nil {
			return readErr
		}
	}
	return out.Close()
}

func extractZipSafe(zipPath, destDir, skipExeLower string) (int, error) {
	return extractZipSafeWithLimit(zipPath, destDir, skipExeLower, maxUpdateZipBytes, maxZipEntries)
}

func extractZipSafeWithLimit(zipPath, destDir, skipExeLower string, maxTotalBytes int64, maxEntries int) (int, error) {
	count, _, err := extractZipSafeWithSwapInfo(zipPath, destDir, skipExeLower, maxTotalBytes, maxEntries)
	return count, err
}

func extractZipSafeWithSwapInfo(zipPath, destDir, skipExeLower string, maxTotalBytes int64, maxEntries int) (int, bool, error) {
	reader, err := zip.OpenReader(zipPath)
	if err != nil {
		return 0, false, fmt.Errorf("tệp zip cập nhật bị hỏng: %w", err)
	}
	defer reader.Close()

	if len(reader.File) > maxEntries {
		return 0, false, fmt.Errorf("tệp zip vượt quá giới hạn %d mục (chống Zip Bomb)", maxEntries)
	}

	absDest, err := filepath.Abs(destDir)
	if err != nil {
		return 0, false, err
	}
	prefix := strings.TrimRight(absDest, string(os.PathSeparator)) + string(os.PathSeparator)

	count := 0
	selfSwapped := false
	var totalExtracted int64
	for _, f := range reader.File {
		entryName := strings.ReplaceAll(f.Name, "\\", "/")
		isDir := f.FileInfo().IsDir() || strings.HasSuffix(entryName, "/")
		trimmedName := strings.TrimSuffix(entryName, "/")
		if trimmedName == "" || trimmedName == "." {
			continue
		}

		targetPath := filepath.Join(absDest, filepath.FromSlash(trimmedName))
		cleanTarget := filepath.Clean(targetPath)
		if cleanTarget != absDest && !strings.HasPrefix(cleanTarget, prefix) {
			return count, selfSwapped, fmt.Errorf("phát hiện đường dẫn nguy hiểm trong tệp zip: %s", f.Name)
		}
		relPath, err := filepath.Rel(absDest, cleanTarget)
		if err != nil {
			return count, selfSwapped, fmt.Errorf("đường dẫn tệp zip không hợp lệ: %s", f.Name)
		}
		if isHardProtectedUserData(relPath, isDir) {
			return count, selfSwapped, fmt.Errorf("từ chối ghi đè dữ liệu người dùng được bảo vệ trong tệp zip: %s", f.Name)
		}
		if isDir {
			if err := os.MkdirAll(cleanTarget, 0o755); err != nil {
				return count, selfSwapped, err
			}
			continue
		}
		if isPreserveExistingConfig(relPath) {
			if _, statErr := os.Stat(cleanTarget); statErr == nil {
				continue
			}
		}
		remaining := maxTotalBytes - totalExtracted
		if remaining <= 0 {
			return count, selfSwapped, errors.New("tổng dung lượng giải nén vượt giới hạn an toàn (chống Zip Bomb)")
		}
		if skipExeLower != "" && strings.EqualFold(filepath.Base(cleanTarget), skipExeLower) {
			written, swapped, swapErr := extractExecutableWithSelfSwap(f, cleanTarget, remaining)
			totalExtracted += written
			if swapErr != nil {
				return count, selfSwapped, swapErr
			}
			if swapped {
				selfSwapped = true
			}
			count++
			continue
		}
		written, err := extractSingleFile(f, cleanTarget, remaining)
		totalExtracted += written
		if err != nil {
			return count, selfSwapped, err
		}
		count++
	}
	return count, selfSwapped, nil
}

func isHardProtectedUserData(relPath string, isDir bool) bool {
	norm := strings.ToLower(strings.TrimPrefix(filepath.ToSlash(filepath.Clean(relPath)), "./"))
	if strings.HasSuffix(norm, ".data") || strings.HasSuffix(norm, ".data-wal") ||
		strings.HasSuffix(norm, ".data-shm") || strings.HasSuffix(norm, ".bak") ||
		strings.HasSuffix(norm, ".env") {
		return true
	}
	if strings.HasPrefix(norm, "data/login/") ||
		strings.HasPrefix(norm, "data/rms/") {
		return true
	}
	if !isDir && (norm == "data/login" || norm == "data/rms") {
		return true
	}
	return false
}

func isPreserveExistingConfig(relPath string) bool {
	norm := strings.ToLower(strings.TrimPrefix(filepath.ToSlash(filepath.Clean(relPath)), "./"))
	if norm == "data/version" || !strings.HasPrefix(norm, "data/") {
		return false
	}
	rest := strings.TrimPrefix(norm, "data/")
	if rest == "" || strings.Contains(rest, "/") {
		return false
	}
	return strings.HasSuffix(rest, ".ini") || strings.HasSuffix(rest, ".json")
}

func extractSingleFile(f *zip.File, targetPath string, maxAllowed int64) (int64, error) {
	if err := os.MkdirAll(filepath.Dir(targetPath), 0o755); err != nil {
		return 0, err
	}
	rc, err := f.Open()
	if err != nil {
		return 0, err
	}
	defer rc.Close()

	out, err := os.OpenFile(targetPath, os.O_CREATE|os.O_WRONLY|os.O_TRUNC, 0o644)
	if err != nil {
		return 0, err
	}
	defer out.Close()

	n, err := io.Copy(out, io.LimitReader(rc, maxAllowed+1))
	if err != nil {
		return n, err
	}
	if n > maxAllowed {
		_ = out.Close()
		_ = os.Remove(targetPath)
		return n, errors.New("tổng dung lượng giải nén vượt giới hạn an toàn (chống Zip Bomb)")
	}
	if err := out.Close(); err != nil {
		return n, err
	}
	return n, nil
}

func currentExeBaseName() string {
	exe, err := os.Executable()
	if err != nil {
		return ""
	}
	return strings.ToLower(filepath.Base(exe))
}
