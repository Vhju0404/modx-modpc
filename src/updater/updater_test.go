// File updater_test.go kiểm thử tải/giải nén zip từ máy chủ HTTP nội bộ và chặn lỗ hổng ZipSlip.
package updater

import (
	"archive/zip"
	"bytes"
	"context"
	"net/http"
	"net/http/httptest"
	"os"
	"path/filepath"
	"strings"
	"testing"

	"modx/hteam-modpc/src/chung"
)

func buildTestZip(t *testing.T, files map[string]string) []byte {
	t.Helper()
	var buf bytes.Buffer
	zw := zip.NewWriter(&buf)
	for name, body := range files {
		w, err := zw.Create(name)
		if err != nil {
			t.Fatalf("tạo mục zip %s lỗi: %v", name, err)
		}
		if _, err := w.Write([]byte(body)); err != nil {
			t.Fatalf("ghi mục zip %s lỗi: %v", name, err)
		}
	}
	if err := zw.Close(); err != nil {
		t.Fatalf("đóng zip lỗi: %v", err)
	}
	return buf.Bytes()
}

func TestRunUpdateSuccessOverHTTPS(t *testing.T) {
	zipData := buildTestZip(t, map[string]string{
		"Data/version": "0.2.8",
		"readme.txt":   "MOD X · H TEAM — Mod PC",
	})
	srv := httptest.NewTLSServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		w.WriteHeader(http.StatusOK)
		_, _ = w.Write(zipData)
	}))
	defer srv.Close()

	dest := t.TempDir()
	count, err := runUpdateWithClient(context.Background(), srv.URL+"/update.zip", dest, srv.Client(), nil)
	if err != nil {
		t.Fatalf("runUpdateWithClient lỗi: %v", err)
	}
	if count != 2 {
		t.Fatalf("cần giải nén 2 tệp, nhận %d", count)
	}
	got, err := os.ReadFile(filepath.Join(dest, "Data", "version"))
	if err != nil || string(got) != "0.2.8" {
		t.Fatalf("nội dung tệp giải nén sai: %q (err=%v)", string(got), err)
	}
}

func TestRunUpdateRejectsPlainHTTP(t *testing.T) {
	if _, err := RunUpdate(context.Background(), "http://127.0.0.1/update.zip", t.TempDir(), nil); err == nil {
		t.Fatal("RunUpdate phải từ chối URL http:// không mã hóa")
	}
	if err := SaveUpdateURL(filepath.Join(t.TempDir(), "update.ini"), "http://example.com/u.zip"); err == nil {
		t.Fatal("SaveUpdateURL phải từ chối URL http://")
	}
}

func TestExtractZipBlocksZipSlip(t *testing.T) {
	zipData := buildTestZip(t, map[string]string{
		"../../evil.txt": "blocked",
	})
	zipPath := filepath.Join(t.TempDir(), "evil.zip")
	if err := os.WriteFile(zipPath, zipData, 0o644); err != nil {
		t.Fatal(err)
	}
	if _, err := extractZipSafe(zipPath, t.TempDir(), ""); err == nil {
		t.Fatal("phải chặn đường dẫn ZipSlip ../../evil.txt")
	}
}

func TestExtractZipProtectsUserDataAndZipBomb(t *testing.T) {
	dest := t.TempDir()
	dataDir := filepath.Join(dest, "Data")
	_ = os.MkdirAll(dataDir, 0o755)
	appDataPath := filepath.Join(dataDir, "app.data")
	_ = os.WriteFile(appDataPath, []byte("REAL_ACCOUNTS_SAFE"), 0o644)

	malZip := buildTestZip(t, map[string]string{
		"Data/app.data": "WIPED_BY_UPDATE_ZIP",
	})
	malPath := filepath.Join(t.TempDir(), "wipe.zip")
	_ = os.WriteFile(malPath, malZip, 0o644)
	if _, err := extractZipSafe(malPath, dest, ""); err == nil {
		t.Fatal("phải chặn tệp zip ghi đè Data/app.data")
	}
	got, _ := os.ReadFile(appDataPath)
	if string(got) != "REAL_ACCOUNTS_SAFE" {
		t.Fatalf("Data/app.data bị thay đổi ngoài ý muốn: %q", string(got))
	}

	bombZip := buildTestZip(t, map[string]string{
		"a.txt": "0123456789",
		"b.txt": "0123456789",
		"c.txt": "0123456789",
	})
	bombPath := filepath.Join(t.TempDir(), "bomb.zip")
	_ = os.WriteFile(bombPath, bombZip, 0o644)
	if _, err := extractZipSafeWithLimit(bombPath, t.TempDir(), "", 25, 100); err == nil {
		t.Fatal("phải chặn tổng dung lượng giải nén vượt giới hạn Zip Bomb")
	}

	loginZip := buildTestZip(t, map[string]string{
		"Data/Login/evil_acc": "leak",
	})
	loginPath := filepath.Join(t.TempDir(), "login.zip")
	_ = os.WriteFile(loginPath, loginZip, 0o644)
	if _, err := extractZipSafe(loginPath, t.TempDir(), ""); err == nil {
		t.Fatal("phải chặn tệp ghi đè vào Data/Login/")
	}
}

func TestRunUpdateBlocksHTTPStoHTTPRedirectDowngrade(t *testing.T) {
	httpSrv := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		w.WriteHeader(http.StatusOK)
		_, _ = w.Write([]byte("insecure"))
	}))
	defer httpSrv.Close()

	httpsSrv := httptest.NewTLSServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		http.Redirect(w, r, httpSrv.URL+"/downgraded.zip", http.StatusFound)
	}))
	defer httpsSrv.Close()

	if _, err := runUpdateWithClient(context.Background(), httpsSrv.URL+"/start.zip", t.TempDir(), httpsSrv.Client(), nil); err == nil {
		t.Fatal("phải chặn chuyển hướng hạ cấp từ https:// sang http://")
	}
}

func TestExtractZipHandlesWindowsBackslashesAndPreservesExistingConfig(t *testing.T) {
	zipData := buildTestZip(t, map[string]string{
		`ModX_Game_Data\Managed\`:                    "",
		`ModX_Game_Data\Managed\Assembly-CSharp.dll`: "MANAGED_OK",
		`Data\Login\`:                                "",
		`Data\Rms\`:                                  "",
		`Data\port.ini`:                              "20177",
		`Data\version`:                               "0.2.8",
		`ModX_Game.exe`:                              "NEW_GAME_BIN",
	})
	zipPath := filepath.Join(t.TempDir(), "win_release.zip")
	_ = os.WriteFile(zipPath, zipData, 0o644)

	dest := t.TempDir()
	_ = os.MkdirAll(filepath.Join(dest, "Data"), 0o755)
	_ = os.WriteFile(filepath.Join(dest, "Data", "port.ini"), []byte("20999"), 0o644)
	_ = os.WriteFile(filepath.Join(dest, "Data", "app.data"), []byte("USER_DB_SAFE"), 0o644)

	extracted, err := extractZipSafe(zipPath, dest, "modx_hteam_modpc.exe")
	if err != nil {
		t.Fatalf("giải nén gói chuẩn Windows backslash bị lỗi: %v", err)
	}
	if extracted != 3 {
		t.Fatalf("số tệp giải nén sai: got=%d want=3", extracted)
	}
	if got, _ := os.ReadFile(filepath.Join(dest, "Data", "port.ini")); string(got) != "20999" {
		t.Fatalf("Data/port.ini tùy chỉnh của người dùng bị ghi đè: %q", string(got))
	}
	if got, _ := os.ReadFile(filepath.Join(dest, "ModX_Game.exe")); string(got) != "NEW_GAME_BIN" {
		t.Fatalf("ModX_Game.exe không được giải nén: %q", string(got))
	}
	if got, _ := os.ReadFile(filepath.Join(dest, "ModX_Game_Data", "Managed", "Assembly-CSharp.dll")); string(got) != "MANAGED_OK" {
		t.Fatalf("tệp Assembly-CSharp.dll giải nén sai: %q", string(got))
	}
}

func TestPreserveExistingConfigProtectsRuntimeIniJsonButUpdatesVersion(t *testing.T) {
	cases := []struct {
		rel  string
		want bool
	}{
		{"Data/port.ini", true},
		{"Data/update.ini", true},
		{"Data/history_code.ini", true},
		{"Data/captcha_api.ini", true},
		{`Data\Captcha_API.INI`, true},
		{"Data/auto_combat.json", true},
		{"Data/version", false},
		{"Data/LogoOption/logo.png", false},
		{"Data/sub/nested.ini", false},
		{"ModX_Game_Data/config.json", false},
	}
	for _, tc := range cases {
		if got := isPreserveExistingConfig(tc.rel); got != tc.want {
			t.Fatalf("isPreserveExistingConfig(%q) = %v, want %v", tc.rel, got, tc.want)
		}
	}

	dest := t.TempDir()
	dataDir := filepath.Join(dest, "Data")
	_ = os.MkdirAll(dataDir, 0o755)
	_ = os.WriteFile(filepath.Join(dataDir, "captcha_api.ini"), []byte("USER_CAPTCHA_KEY"), 0o644)
	_ = os.WriteFile(filepath.Join(dataDir, "auto_combat.json"), []byte(`{"keep":true}`), 0o644)
	_ = os.WriteFile(filepath.Join(dataDir, "version"), []byte("0.2.7"), 0o644)

	zipData := buildTestZip(t, map[string]string{
		"Data/captcha_api.ini":  "DEFAULT_EMPTY",
		"Data/auto_combat.json": `{"keep":false}`,
		"Data/version":          "0.2.8",
	})
	zipPath := filepath.Join(t.TempDir(), "preserve.zip")
	_ = os.WriteFile(zipPath, zipData, 0o644)

	extracted, err := extractZipSafe(zipPath, dest, "")
	if err != nil {
		t.Fatalf("extractZipSafe lỗi: %v", err)
	}
	if extracted != 1 {
		t.Fatalf("chỉ được phép giải nén 1 tệp (Data/version), nhận %d", extracted)
	}
	if got, _ := os.ReadFile(filepath.Join(dataDir, "captcha_api.ini")); string(got) != "USER_CAPTCHA_KEY" {
		t.Fatalf("Data/captcha_api.ini bị ghi đè: %q", string(got))
	}
	if got, _ := os.ReadFile(filepath.Join(dataDir, "auto_combat.json")); string(got) != `{"keep":true}` {
		t.Fatalf("Data/auto_combat.json bị ghi đè: %q", string(got))
	}
	if got, _ := os.ReadFile(filepath.Join(dataDir, "version")); string(got) != "0.2.8" {
		t.Fatalf("Data/version phải được cập nhật lên 0.2.8, nhận %q", string(got))
	}
}

func TestExtractRealReleaseZipWhenProvided(t *testing.T) {
	realZip := os.Getenv("MODX_TEST_RELEASE_ZIP")
	if realZip == "" {
		t.Skip("chỉ chạy khi kiểm chứng gói phát hành thực tế qua MODX_TEST_RELEASE_ZIP (vd: dist/ModX_HTeam_ModPC.zip)")
	}

	// Kiểm tra danh sách mục bên trong gói Unity Mono sạch trước khi giải nén.
	zr, err := zip.OpenReader(realZip)
	if err != nil {
		t.Fatalf("mở gói phát hành thật thất bại: %v", err)
	}
	var (
		hasLauncherExe     bool
		hasGameExe         bool
		hasUnityPlayer     bool
		hasGameDataDir     bool
		hasMonoDir         bool
		hasDataVersion     bool
		hasLogoOptionImage bool
	)
	for _, f := range zr.File {
		norm := strings.ToLower(strings.TrimPrefix(strings.ReplaceAll(f.Name, "\\", "/"), "./"))
		isDir := f.FileInfo().IsDir() || strings.HasSuffix(norm, "/")
		trimmed := strings.TrimSuffix(norm, "/")

		switch {
		case trimmed == "modx_hteam_modpc.exe":
			hasLauncherExe = true
		case trimmed == "modx_game.exe":
			hasGameExe = true
		case trimmed == "unityplayer.dll":
			hasUnityPlayer = true
		case trimmed == "modx_game_data" || strings.HasPrefix(norm, "modx_game_data/"):
			hasGameDataDir = true
		case trimmed == "monobleedingedge" || strings.HasPrefix(norm, "monobleedingedge/"):
			hasMonoDir = true
		case trimmed == "data/version":
			hasDataVersion = true
		case trimmed == "data/logooption/logo.png":
			hasLogoOptionImage = true
		}

		// Cấm tệp cũ / mã nguồn / dữ liệu người dùng lọt vào gói phát hành.
		if trimmed == "modx_client.exe" || strings.HasSuffix(trimmed, "/modx_client.exe") {
			t.Fatalf("gói phát hành không được chứa ModX_Client.exe cũ: %s", f.Name)
		}
		if trimmed == "assets" || strings.HasPrefix(norm, "assets/") {
			t.Fatalf("gói phát hành không được chứa thư mục assets/ cũ: %s", f.Name)
		}
		if strings.HasSuffix(trimmed, ".go") {
			t.Fatalf("gói phát hành không được chứa mã nguồn .go: %s", f.Name)
		}
		if trimmed == "app.data" || strings.HasSuffix(trimmed, "/app.data") ||
			strings.HasSuffix(trimmed, ".data-wal") || strings.HasSuffix(trimmed, ".data-shm") {
			t.Fatalf("gói phát hành không được chứa CSDL người dùng app.data: %s", f.Name)
		}
		if !isDir && (strings.HasPrefix(norm, "data/login/") || strings.HasPrefix(norm, "login/")) {
			t.Fatalf("gói phát hành không được chứa tệp phiên đăng nhập Login/*: %s", f.Name)
		}
		if !isDir && (strings.HasPrefix(norm, "data/rms/") || strings.HasPrefix(norm, "rms/")) {
			t.Fatalf("gói phát hành không được chứa cache người dùng Rms/*: %s", f.Name)
		}
	}
	_ = zr.Close()

	for name, ok := range map[string]bool{
		"ModX_HTeam_ModPC.exe":     hasLauncherExe,
		"ModX_Game.exe":            hasGameExe,
		"UnityPlayer.dll":          hasUnityPlayer,
		"ModX_Game_Data/":          hasGameDataDir,
		"MonoBleedingEdge/":        hasMonoDir,
		"Data/version":             hasDataVersion,
		"Data/LogoOption/logo.png": hasLogoOptionImage,
	} {
		if !ok {
			t.Fatalf("gói phát hành Unity Mono thiếu mục bắt buộc: %s", name)
		}
	}

	dest := t.TempDir()
	_ = os.MkdirAll(filepath.Join(dest, "Data"), 0o755)
	_ = os.WriteFile(filepath.Join(dest, "Data", "app.data"), []byte("KEEP_ME"), 0o644)
	_ = os.WriteFile(filepath.Join(dest, "Data", "port.ini"), []byte("21234"), 0o644)

	count, err := extractZipSafe(realZip, dest, "modx_hteam_modpc.exe")
	if err != nil {
		t.Fatalf("giải nén gói phát hành thật thất bại: %v", err)
	}
	if count < 100 {
		t.Fatalf("số tệp giải nén quá ít (%d), có thể thiếu dữ liệu Unity Mono", count)
	}
	for _, rel := range []string{
		"ModX_Game.exe",
		"UnityPlayer.dll",
		"ModX_Game_Data",
		"MonoBleedingEdge",
		filepath.Join("Data", "version"),
		filepath.Join("Data", "LogoOption", "logo.png"),
	} {
		if _, err := os.Stat(filepath.Join(dest, rel)); err != nil {
			t.Fatalf("thiếu %s sau khi giải nén gói phát hành: %v", rel, err)
		}
	}
	if _, err := os.Stat(filepath.Join(dest, "ModX_Client.exe")); !os.IsNotExist(err) {
		t.Fatalf("không được có ModX_Client.exe sau khi giải nén (err=%v)", err)
	}
	if _, err := os.Stat(filepath.Join(dest, "assets")); !os.IsNotExist(err) {
		t.Fatalf("không được có assets/ sau khi giải nén (err=%v)", err)
	}
	if got, _ := os.ReadFile(filepath.Join(dest, "Data", "app.data")); string(got) != "KEEP_ME" {
		t.Fatalf("Data/app.data bị thay đổi: %q", string(got))
	}
	if got, _ := os.ReadFile(filepath.Join(dest, "Data", "port.ini")); string(got) != "21234" {
		t.Fatalf("Data/port.ini bị ghi đè: %q", string(got))
	}
}

func legacyPlaceholderSampleURL() string {
	return "https://github.com/" + "hteam-" + "modx/" + "mod" + "-pc/releases/latest/download/ModX_HTeam_ModPC.zip"
}

func TestReadUpdateURLFallsBackToOfficialRelease(t *testing.T) {
	t.Setenv("MODX_UPDATE_URL", "")
	dir := t.TempDir()
	updateFile := filepath.Join(dir, "update.ini")

	if got := ReadUpdateURL(updateFile); got != chung.DefaultUpdateURL {
		t.Fatalf("file update.ini chưa tồn tại phải trả về mặc định %q, nhận %q", chung.DefaultUpdateURL, got)
	}

	_ = os.WriteFile(updateFile, []byte("   \r\n"), 0o644)
	if got := ReadUpdateURL(updateFile); got != chung.DefaultUpdateURL {
		t.Fatalf("file update.ini chỉ có khoảng trắng phải trả về mặc định %q, nhận %q", chung.DefaultUpdateURL, got)
	}

	legacyURL := legacyPlaceholderSampleURL()
	_ = os.WriteFile(updateFile, []byte(legacyURL), 0o644)
	if got := ReadUpdateURL(updateFile); got != chung.DefaultUpdateURL {
		t.Fatalf("file update.ini chứa URL mẫu cũ phải fallback về mặc định %q, nhận %q", chung.DefaultUpdateURL, got)
	}

	t.Setenv("MODX_UPDATE_URL", legacyURL)
	if got := ReadUpdateURL(updateFile); got != chung.DefaultUpdateURL {
		t.Fatalf("env MODX_UPDATE_URL chứa URL mẫu cũ phải fallback về mặc định %q, nhận %q", chung.DefaultUpdateURL, got)
	}

	t.Setenv("MODX_UPDATE_URL", "")
	customURL := "https://updates.example.com/mod.zip"
	_ = os.WriteFile(updateFile, []byte(customURL+"\n"), 0o644)
	if got := ReadUpdateURL(updateFile); got != customURL {
		t.Fatalf("file update.ini hợp lệ phải trả %q, nhận %q", customURL, got)
	}
}

func TestSaveUpdateURLAllowsClearingToDefault(t *testing.T) {
	t.Setenv("MODX_UPDATE_URL", "")
	updateFile := filepath.Join(t.TempDir(), "Data", "update.ini")

	if err := SaveUpdateURL(updateFile, legacyPlaceholderSampleURL()); err == nil {
		t.Fatal("SaveUpdateURL phải từ chối URL mẫu đã ngừng hỗ trợ")
	}

	customURL := "https://updates.example.com/mod.zip"
	if err := SaveUpdateURL(updateFile, customURL); err != nil {
		t.Fatalf("SaveUpdateURL hợp lệ lỗi: %v", err)
	}
	if got := ReadUpdateURL(updateFile); got != customURL {
		t.Fatalf("ReadUpdateURL = %q, want %q", got, customURL)
	}

	if err := SaveUpdateURL(updateFile, "   "); err != nil {
		t.Fatalf("SaveUpdateURL rỗng (reset về mặc định) phải hợp lệ, nhận lỗi: %v", err)
	}
	raw, err := os.ReadFile(updateFile)
	if err != nil || string(raw) != "" {
		t.Fatalf("update.ini sau khi xóa phải rỗng, nhận %q (err=%v)", string(raw), err)
	}
	if got := ReadUpdateURL(updateFile); got != chung.DefaultUpdateURL {
		t.Fatalf("ReadUpdateURL sau khi xóa phải fallback về %q, nhận %q", chung.DefaultUpdateURL, got)
	}
}

func TestRunUpdateReturnsLocalModeErrorWhenEmpty(t *testing.T) {
	var last Progress
	var events int
	for _, raw := range []string{"", "   ", legacyPlaceholderSampleURL()} {
		events = 0
		_, err := RunUpdate(context.Background(), raw, t.TempDir(), func(p Progress) {
			events++
			last = p
		})
		if err == nil || !strings.Contains(strings.ToLower(err.Error()), "local") {
			t.Fatalf("RunUpdate(%q) phải báo lỗi chế độ local, nhận %v", raw, err)
		}
		if events == 0 || last.Stage != "error" {
			t.Fatalf("RunUpdate(%q) phải phát Progress stage='error', nhận events=%d last=%+v", raw, events, last)
		}
	}
	if _, err := RunUpdate(context.Background(), "", t.TempDir(), nil); err == nil {
		t.Fatal("RunUpdate với callback nil cũng phải trả lỗi local sạch")
	}
}
