// File self_update.go xử lý tự cập nhật chính tệp ModX_HTeam_ModPC.exe đang chạy (đổi tên sang .old),
// kiểm tra khóa ghi trên ModX_Game.exe trước khi tải/giải nén, dọn .old lúc khởi động lại,
// và tự phân giải bản phát hành mới nhất (gồm cả kênh Pre-release v2.0.x-test) từ GitHub Releases API.
package updater

import (
	"archive/zip"
	"context"
	"encoding/json"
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

var githubAPIBaseURL = "https://api.github.com"

const githubResolveTimeout = 15 * time.Second

type ghReleaseItem struct {
	TagName     string        `json:"tag_name"`
	Draft       bool          `json:"draft"`
	Prerelease  bool          `json:"prerelease"`
	PublishedAt string        `json:"published_at"`
	Assets      []ghAssetItem `json:"assets"`
}

type ghAssetItem struct {
	Name               string `json:"name"`
	BrowserDownloadURL string `json:"browser_download_url"`
}

// CleanupStaleOldExecutables xóa các tệp *.exe.old* còn sót lại từ lần tự cập nhật trước khi khởi động lại QLTK.
func CleanupStaleOldExecutables(baseDir string) {
	if strings.TrimSpace(baseDir) == "" {
		return
	}
	entries, err := os.ReadDir(baseDir)
	if err != nil {
		return
	}
	for _, entry := range entries {
		if entry.IsDir() {
			continue
		}
		lower := strings.ToLower(entry.Name())
		if strings.Contains(lower, ".exe.old") || strings.HasSuffix(lower, ".exe.new") {
			_ = os.Remove(filepath.Join(baseDir, entry.Name()))
		}
	}
}

// CheckWritableBeforeUpdate kiểm tra các tệp runtime Unity trong destDir có đang bị tiến trình game khóa ghi hay không.
func CheckWritableBeforeUpdate(destDir string) error {
	if strings.TrimSpace(destDir) == "" {
		return nil
	}
	targets := []string{
		filepath.Join(destDir, chung.GameExeName),
		filepath.Join(destDir, "UnityPlayer.dll"),
		filepath.Join(destDir, "ModX_Game_Data", "Managed", "Assembly-CSharp.dll"),
	}
	for _, p := range targets {
		info, err := os.Stat(p)
		if err != nil || info.IsDir() {
			continue
		}
		f, openErr := os.OpenFile(p, os.O_RDWR, 0)
		if openErr != nil {
			return fmt.Errorf("đang có cửa sổ game %s mở (%s đang bị khóa) — hãy đóng toàn bộ tab game trước khi bấm Cập nhật", chung.GameExeName, filepath.Base(p))
		}
		_ = f.Close()
	}
	return nil
}

// parseGitHubLatestAssetURL tách owner, repo, asset từ URL dạng https://github.com/<owner>/<repo>/releases/latest/download/<asset>.
func parseGitHubLatestAssetURL(rawURL string) (owner, repo, asset string, ok bool) {
	parsed, err := url.Parse(strings.TrimSpace(rawURL))
	if err != nil || !strings.EqualFold(parsed.Scheme, "https") || !strings.EqualFold(parsed.Hostname(), "github.com") {
		return "", "", "", false
	}
	parts := strings.Split(strings.Trim(parsed.Path, "/"), "/")
	if len(parts) != 6 || !strings.EqualFold(parts[2], "releases") || !strings.EqualFold(parts[3], "latest") || !strings.EqualFold(parts[4], "download") {
		return "", "", "", false
	}
	if parts[0] == "" || parts[1] == "" || parts[5] == "" {
		return "", "", "", false
	}
	return parts[0], parts[1], parts[5], true
}

// resolveLatestGitHubReleaseAsset truy vấn GitHub Releases API khi URL là .../releases/latest/download/...
// để lấy đúng gói .zip có thời gian phát hành mới nhất (kể cả bản thử nghiệm v2.0.x-test mới hơn bản Latest cũ).
// Nếu mạng/API lỗi hoặc bị giới hạn rate-limit thì an toàn quay về URL gốc.
func resolveLatestGitHubReleaseAsset(ctx context.Context, client *http.Client, rawURL string) (string, string) {
	owner, repo, wantedAsset, ok := parseGitHubLatestAssetURL(rawURL)
	if !ok {
		return rawURL, ""
	}
	if ctx == nil {
		ctx = context.Background()
	}
	apiCtx, cancel := context.WithTimeout(ctx, githubResolveTimeout)
	defer cancel()

	apiURL := strings.TrimRight(githubAPIBaseURL, "/") + "/repos/" + url.PathEscape(owner) + "/" + url.PathEscape(repo) + "/releases?per_page=10"
	req, err := http.NewRequestWithContext(apiCtx, http.MethodGet, apiURL, nil)
	if err != nil {
		return rawURL, ""
	}
	req.Header.Set("Accept", "application/vnd.github+json")
	req.Header.Set("User-Agent", "ModX_HTeam_ModPC/"+chung.AppVersion)

	httpClient := client
	if httpClient == nil {
		httpClient = &http.Client{Timeout: githubResolveTimeout, CheckRedirect: enforceHTTPSRedirect}
	}
	resp, err := httpClient.Do(req)
	if err != nil {
		return rawURL, ""
	}
	defer resp.Body.Close()
	if resp.StatusCode != http.StatusOK {
		return rawURL, ""
	}

	body, err := io.ReadAll(io.LimitReader(resp.Body, 2*1024*1024))
	if err != nil {
		return rawURL, ""
	}
	var releases []ghReleaseItem
	if err := json.Unmarshal(body, &releases); err != nil || len(releases) == 0 {
		return rawURL, ""
	}

	var (
		bestURL  string
		bestTag  string
		bestTime time.Time
		hasBest  bool
	)
	for _, rel := range releases {
		if rel.Draft {
			continue
		}
		assetURL := pickAllowedZipAsset(rel.Assets, owner, repo, wantedAsset)
		if assetURL == "" {
			continue
		}
		pubTime, _ := time.Parse(time.RFC3339, strings.TrimSpace(rel.PublishedAt))
		if !hasBest || (!pubTime.IsZero() && pubTime.After(bestTime)) {
			bestURL = assetURL
			bestTag = strings.TrimSpace(rel.TagName)
			bestTime = pubTime
			hasBest = true
		}
	}
	if !hasBest {
		return rawURL, ""
	}
	return bestURL, bestTag
}

func pickAllowedZipAsset(assets []ghAssetItem, owner, repo, wantedAsset string) string {
	expectedPrefix := "/" + strings.ToLower(owner) + "/" + strings.ToLower(repo) + "/releases/download/"
	var fallback string
	for _, a := range assets {
		name := strings.TrimSpace(a.Name)
		dl := strings.TrimSpace(a.BrowserDownloadURL)
		if name == "" || dl == "" || !strings.HasSuffix(strings.ToLower(name), ".zip") {
			continue
		}
		u, err := url.Parse(dl)
		if err != nil || !strings.EqualFold(u.Scheme, "https") || u.Host == "" {
			continue
		}
		if strings.EqualFold(u.Hostname(), "github.com") && !strings.HasPrefix(strings.ToLower(u.Path), expectedPrefix) {
			continue
		}
		if strings.EqualFold(name, wantedAsset) {
			return dl
		}
		if fallback == "" {
			fallback = dl
		}
	}
	return fallback
}

// extractExecutableWithSelfSwap giải nén tệp thực thi QLTK vào .new trước rồi thay thế nguyên tử;
// nếu tệp đích đang chạy (Windows khóa xóa/ghi đè nhưng cho phép Rename), tự đổi tên sang .old rồi đặt bản mới vào đúng chỗ.
func extractExecutableWithSelfSwap(f *zip.File, targetPath string, maxAllowed int64) (int64, bool, error) {
	stagePath := targetPath + ".new"
	_ = os.Remove(stagePath)
	written, err := extractSingleFile(f, stagePath, maxAllowed)
	if err != nil {
		_ = os.Remove(stagePath)
		return written, false, err
	}

	if _, statErr := os.Stat(targetPath); os.IsNotExist(statErr) {
		if renErr := os.Rename(stagePath, targetPath); renErr != nil {
			_ = os.Remove(stagePath)
			return written, false, renErr
		}
		return written, false, nil
	}

	// Luôn đổi tên tệp thực thi cũ sang .old trước rồi mới đặt .new vào đúng chỗ
	// (tuyệt đối không gọi os.Remove trực tiếp lên targetPath để tránh trạng thái NTFS DELETE_PENDING trên Windows cũ).
	var oldSlot string
	candidates := []string{
		targetPath + ".old",
		targetPath + ".old.1",
		targetPath + ".old.2",
		targetPath + ".old.3",
	}
	for _, cand := range candidates {
		_ = os.Remove(cand)
		if _, stErr := os.Stat(cand); os.IsNotExist(stErr) {
			oldSlot = cand
			break
		}
	}
	if oldSlot == "" {
		_ = os.Remove(stagePath)
		return written, false, errors.New("không thể dọn tệp .old cũ để cập nhật QLTK; hãy tắt QLTK mở lại rồi cập nhật")
	}

	if err := os.Rename(targetPath, oldSlot); err != nil {
		_ = os.Remove(stagePath)
		return written, false, fmt.Errorf("không thể đổi tên tệp đang chạy để tự cập nhật: %w", err)
	}
	if err := os.Rename(stagePath, targetPath); err != nil {
		_ = os.Rename(oldSlot, targetPath)
		_ = os.Remove(stagePath)
		return written, false, fmt.Errorf("không thể đặt tệp QLTK mới sau khi đổi tên .old: %w", err)
	}
	return written, true, nil
}
