// File self_update_test.go kiểm thử tự phân giải bản mới nhất qua GitHub Releases API (gồm Pre-release),
// tự cập nhật tệp thực thi QLTK đang chạy qua cơ chế đổi tên .old, và chặn cập nhật khi ModX_Game.exe đang khóa.
package updater

import (
	"context"
	"encoding/json"
	"io"
	"net/http"
	"net/http/httptest"
	"os"
	"os/exec"
	"path/filepath"
	"runtime"
	"strings"
	"syscall"
	"testing"
)

func TestResolveGitHubLatestReleasePicksNewestPrereleaseZip(t *testing.T) {
	newZip := buildTestZip(t, map[string]string{
		"Data/version":         "0.2.8",
		"ModX_HTeam_ModPC.exe": "QLTK_V205",
		"ModX_Game.exe":        "GAME_V205",
	})

	var srvURL string
	srv := httptest.NewTLSServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		switch r.URL.Path {
		case "/repos/Vhju0404/modx-modpc/releases":
			payload := []ghReleaseItem{
				{
					TagName:     "v2.0.1",
					Draft:       false,
					Prerelease:  false,
					PublishedAt: "2026-12-24T13:14:41Z",
					Assets: []ghAssetItem{
						{Name: "ModX_HTeam_ModPC.zip", BrowserDownloadURL: srvURL + "/dl/v201/ModX_HTeam_ModPC.zip"},
					},
				},
				{
					TagName:     "v2.0.5-test",
					Draft:       false,
					Prerelease:  true,
					PublishedAt: "2026-12-31T10:30:00Z",
					Assets: []ghAssetItem{
						{Name: "ModX_HTeam_ModPC_v205_Test.zip", BrowserDownloadURL: srvURL + "/dl/v205/ModX_HTeam_ModPC_v205_Test.zip"},
					},
				},
				{
					TagName:     "v2.0.6-draft",
					Draft:       true,
					Prerelease:  true,
					PublishedAt: "2026-12-31T12:00:00Z",
					Assets: []ghAssetItem{
						{Name: "ModX_HTeam_ModPC_draft.zip", BrowserDownloadURL: srvURL + "/dl/draft.zip"},
					},
				},
			}
			w.Header().Set("Content-Type", "application/json")
			_ = json.NewEncoder(w).Encode(payload)
		case "/dl/v205/ModX_HTeam_ModPC_v205_Test.zip":
			w.WriteHeader(http.StatusOK)
			_, _ = w.Write(newZip)
		default:
			w.WriteHeader(http.StatusNotFound)
		}
	}))
	defer srv.Close()
	srvURL = srv.URL

	origBase := githubAPIBaseURL
	githubAPIBaseURL = srv.URL
	defer func() { githubAPIBaseURL = origBase }()

	defaultURL := "https://github.com/Vhju0404/modx-modpc/releases/latest/download/ModX_HTeam_ModPC.zip"
	gotURL, gotTag := resolveLatestGitHubReleaseAsset(context.Background(), srv.Client(), defaultURL)
	if gotTag != "v2.0.5-test" || !strings.HasSuffix(gotURL, "/dl/v205/ModX_HTeam_ModPC_v205_Test.zip") {
		t.Fatalf("phải chọn bản mới nhất v2.0.5-test (bỏ qua draft và v2.0.1 cũ), nhận tag=%q url=%q", gotTag, gotURL)
	}

	dest := t.TempDir()
	var doneMsg string
	count, err := runUpdateWithClient(context.Background(), defaultURL, dest, srv.Client(), func(p Progress) {
		if p.Stage == "done" {
			doneMsg = p.Message
		}
	})
	if err != nil {
		t.Fatalf("runUpdateWithClient qua GitHub resolver lỗi: %v", err)
	}
	if count != 3 {
		t.Fatalf("phải giải nén đủ 3 tệp (kể cả ModX_HTeam_ModPC.exe), nhận %d", count)
	}
	if !strings.Contains(doneMsg, "v2.0.5-test") {
		t.Fatalf("thông báo hoàn tất phải hiện tag v2.0.5-test, nhận %q", doneMsg)
	}
}

func TestSelfUpdateSwapsLockedRunningExeViaOldRenameAndCleansUp(t *testing.T) {
	if runtime.GOOS != "windows" {
		t.Skip("chỉ kiểm tra khóa SEC_IMAGE tiến trình .exe đang chạy thật trên Windows")
	}
	dest := t.TempDir()
	exePath := filepath.Join(dest, "ModX_HTeam_ModPC.exe")

	// Chép tệp ping.exe chuẩn hệ thống thành ModX_HTeam_ModPC.exe và chạy thật tiến trình nền
	// để tạo đúng khóa kernel SEC_IMAGE y hệt khi khách đang mở QLTK trên Windows.
	sysRoot := os.Getenv("SystemRoot")
	if sysRoot == "" {
		sysRoot = `C:\Windows`
	}
	pingSrc, err := os.Open(filepath.Join(sysRoot, "System32", "ping.exe"))
	if err != nil {
		t.Fatalf("không mở được ping.exe mẫu: %v", err)
	}
	dstFile, err := os.OpenFile(exePath, os.O_CREATE|os.O_WRONLY|os.O_TRUNC, 0o755)
	if err != nil {
		_ = pingSrc.Close()
		t.Fatal(err)
	}
	_, copyErr := io.Copy(dstFile, pingSrc)
	_ = pingSrc.Close()
	_ = dstFile.Close()
	if copyErr != nil {
		t.Fatal(copyErr)
	}

	runningCmd := exec.Command(exePath, "-n", "30", "127.0.0.1")
	if err := runningCmd.Start(); err != nil {
		t.Fatalf("không khởi chạy được tiến trình ModX_HTeam_ModPC.exe giả lập: %v", err)
	}
	stopped := false
	defer func() {
		if !stopped && runningCmd.Process != nil {
			_ = runningCmd.Process.Kill()
			_ = runningCmd.Wait()
		}
	}()

	zipData := buildTestZip(t, map[string]string{
		"ModX_HTeam_ModPC.exe": "NEW_UPDATED_QLTK_V205",
		"ModX_Game.exe":        "NEW_GAME_V205",
	})
	zipPath := filepath.Join(t.TempDir(), "self_swap.zip")
	if err := os.WriteFile(zipPath, zipData, 0o644); err != nil {
		t.Fatal(err)
	}

	count, swapped, err := extractZipSafeWithSwapInfo(zipPath, dest, "modx_hteam_modpc.exe", maxUpdateZipBytes, maxZipEntries)
	if err != nil {
		t.Fatalf("tự cập nhật khi exe đang khóa SEC_IMAGE chạy thật thất bại: %v", err)
	}
	if count != 2 || !swapped {
		t.Fatalf("kỳ vọng count=2 swapped=true, nhận count=%d swapped=%v", count, swapped)
	}

	gotNew, err := os.ReadFile(exePath)
	if err != nil || string(gotNew) != "NEW_UPDATED_QLTK_V205" {
		t.Fatalf("ModX_HTeam_ModPC.exe chưa lên bản mới: %q (err=%v)", string(gotNew), err)
	}
	if _, err := os.Stat(exePath + ".old"); err != nil {
		t.Fatalf("phải tồn tại tệp .old giữ image tiến trình đang chạy: %v", err)
	}

	// Bấm cập nhật lần 2 liên tiếp khi chưa tắt QLTK (tiến trình cũ vẫn đang giữ .exe.old):
	zipData2 := buildTestZip(t, map[string]string{
		"ModX_HTeam_ModPC.exe": "NEW_UPDATED_QLTK_V206",
	})
	zipPath2 := filepath.Join(t.TempDir(), "self_swap_2.zip")
	_ = os.WriteFile(zipPath2, zipData2, 0o644)
	if _, swapped2, err := extractZipSafeWithSwapInfo(zipPath2, dest, "modx_hteam_modpc.exe", maxUpdateZipBytes, maxZipEntries); err != nil || !swapped2 {
		t.Fatalf("cập nhật lần 2 liên tiếp trước khi khởi động lại QLTK bị lỗi: swapped=%v err=%v", swapped2, err)
	}
	if got2, _ := os.ReadFile(exePath); string(got2) != "NEW_UPDATED_QLTK_V206" {
		t.Fatalf("cập nhật lần 2 chưa ghi bản V206: %q", string(got2))
	}

	// Tắt tiến trình QLTK cũ -> mở QLTK mới gọi CleanupStaleOldExecutables phải dọn sạch toàn bộ .exe.old*!
	_ = runningCmd.Process.Kill()
	_ = runningCmd.Wait()
	stopped = true

	CleanupStaleOldExecutables(dest)
	for _, rem := range []string{exePath + ".old", exePath + ".old.1"} {
		if _, err := os.Stat(rem); !os.IsNotExist(err) {
			t.Fatalf("CleanupStaleOldExecutables phải xóa sạch %s sau khi tiến trình cũ thoát (err=%v)", rem, err)
		}
	}
}

func TestRunUpdateRejectsLockedGameRuntimeBeforeDownload(t *testing.T) {
	if runtime.GOOS != "windows" {
		t.Skip("kiểm tra khóa chia sẻ tệp Windows")
	}
	dest := t.TempDir()
	gameExe := filepath.Join(dest, "ModX_Game.exe")
	if err := os.WriteFile(gameExe, []byte("RUNNING_GAME"), 0o644); err != nil {
		t.Fatal(err)
	}

	pUTF16, err := syscall.UTF16PtrFromString(gameExe)
	if err != nil {
		t.Fatal(err)
	}
	handle, err := syscall.CreateFile(
		pUTF16,
		syscall.GENERIC_READ,
		syscall.FILE_SHARE_READ, // Khóa ghi giống hệt khi ModX_Game.exe đang mở tab game
		nil,
		syscall.OPEN_EXISTING,
		syscall.FILE_ATTRIBUTE_NORMAL,
		0,
	)
	if err != nil {
		t.Fatal(err)
	}
	defer syscall.CloseHandle(handle)

	var hits int
	srv := httptest.NewTLSServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		hits++
		w.WriteHeader(http.StatusOK)
	}))
	defer srv.Close()

	_, err = runUpdateWithClient(context.Background(), srv.URL+"/update.zip", dest, srv.Client(), nil)
	if err == nil || !strings.Contains(err.Error(), "ModX_Game.exe") {
		t.Fatalf("phải chặn sớm khi ModX_Game.exe đang mở, nhận err=%v", err)
	}
	if hits != 0 {
		t.Fatalf("phải chặn trước khi tải 100MB từ máy chủ, nhưng đã gọi HTTP %d lần", hits)
	}
}

func TestRealReleaseZipSelfSwapsRunningExeAndPreservesDataWhenProvided(t *testing.T) {
	if runtime.GOOS != "windows" {
		t.Skip("chỉ kiểm tra tự cập nhật gói phát hành thật trên Windows")
	}
	zipPath := strings.TrimSpace(os.Getenv("MODX_TEST_RELEASE_ZIP"))
	if zipPath == "" {
		t.Skip("MODX_TEST_RELEASE_ZIP không được đặt; bỏ qua kiểm tra E2E tự cập nhật gói zip thật")
	}
	rawZip, err := os.ReadFile(zipPath)
	if err != nil {
		t.Fatalf("không đọc được gói zip thật %s: %v", zipPath, err)
	}

	dest := t.TempDir()
	dataDir := filepath.Join(dest, "Data")
	rmsDir := filepath.Join(dataDir, "Rms")
	if err := os.MkdirAll(rmsDir, 0o755); err != nil {
		t.Fatal(err)
	}
	if err := os.WriteFile(filepath.Join(dataDir, "app.data"), []byte("USER_VAULT_KEEP"), 0o600); err != nil {
		t.Fatal(err)
	}
	if err := os.WriteFile(filepath.Join(dataDir, "port.ini"), []byte("29177"), 0o644); err != nil {
		t.Fatal(err)
	}
	if err := os.WriteFile(filepath.Join(rmsDir, "sample_char_auto_pick"), []byte("DROP_CFG_KEEP"), 0o644); err != nil {
		t.Fatal(err)
	}

	exePath := filepath.Join(dest, "ModX_HTeam_ModPC.exe")
	sysRoot := os.Getenv("SystemRoot")
	if sysRoot == "" {
		sysRoot = `C:\Windows`
	}
	pingBytes, err := os.ReadFile(filepath.Join(sysRoot, "System32", "ping.exe"))
	if err != nil {
		t.Fatal(err)
	}
	if err := os.WriteFile(exePath, pingBytes, 0o755); err != nil {
		t.Fatal(err)
	}

	runningCmd := exec.Command(exePath, "-n", "30", "127.0.0.1")
	if err := runningCmd.Start(); err != nil {
		t.Fatalf("không mở được tiến trình QLTK cũ giả lập: %v", err)
	}
	stopped := false
	defer func() {
		if !stopped && runningCmd.Process != nil {
			_ = runningCmd.Process.Kill()
			_ = runningCmd.Wait()
		}
	}()

	srv := httptest.NewTLSServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		w.WriteHeader(http.StatusOK)
		_, _ = w.Write(rawZip)
	}))
	defer srv.Close()

	// Khi test chạy dưới go test (currentExeBaseName() == "updater.test.exe"), kiểm tra trực tiếp extractZipSafeWithSwapInfo
	// với skipExeLower = "modx_hteam_modpc.exe" đúng như tiến trình QLTK thật đang chạy!
	tmpDL := filepath.Join(t.TempDir(), "downloaded_release.zip")
	if err := downloadFile(context.Background(), srv.Client(), srv.URL+"/ModX_HTeam_ModPC.zip", tmpDL, nil); err != nil {
		t.Fatalf("tải gói phát hành thật qua HTTPS lỗi: %v", err)
	}
	count, swapped, err := extractZipSafeWithSwapInfo(tmpDL, dest, "modx_hteam_modpc.exe", maxUpdateZipBytes, maxZipEntries)
	if err != nil {
		t.Fatalf("giải nén gói phát hành thật khi QLTK đang chạy thất bại: %v", err)
	}
	if count < 10 || !swapped {
		t.Fatalf("kỳ vọng giải nén đầy đủ và swapped=true, nhận count=%d swapped=%v", count, swapped)
	}
	newInfo, err := os.Stat(exePath)
	if err != nil || newInfo.Size() <= int64(len(pingBytes))*2 {
		t.Fatalf("ModX_HTeam_ModPC.exe mới chưa thay thế bản cũ (size=%v err=%v)", newInfo, err)
	}
	if _, err := os.Stat(exePath + ".old"); err != nil {
		t.Fatalf("thiếu tệp .exe.old sau khi tự cập nhật QLTK đang chạy: %v", err)
	}
	if got, _ := os.ReadFile(filepath.Join(dataDir, "app.data")); string(got) != "USER_VAULT_KEEP" {
		t.Fatalf("Data\\app.data bị thay đổi: %q", string(got))
	}
	if got, _ := os.ReadFile(filepath.Join(dataDir, "port.ini")); string(got) != "29177" {
		t.Fatalf("Data\\port.ini bị ghi đè: %q", string(got))
	}
	if got, _ := os.ReadFile(filepath.Join(rmsDir, "sample_char_auto_pick")); string(got) != "DROP_CFG_KEEP" {
		t.Fatalf("Data\\Rms\\sample_char_auto_pick bị mất: %q", string(got))
	}

	_ = runningCmd.Process.Kill()
	_ = runningCmd.Wait()
	stopped = true

	smokeOut, smokeErr := exec.Command(exePath, "--smoke-check").CombinedOutput()
	if smokeErr != nil {
		t.Fatalf("chạy ModX_HTeam_ModPC.exe --smoke-check sau cập nhật lỗi: %v (%s)", smokeErr, string(smokeOut))
	}
	CleanupStaleOldExecutables(dest)
	if _, err := os.Stat(exePath + ".old"); !os.IsNotExist(err) {
		t.Fatalf("CleanupStaleOldExecutables chưa dọn sạch .exe.old sau khi khởi động lại")
	}
}
