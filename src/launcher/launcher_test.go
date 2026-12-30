// File launcher_test.go kiểm thử 12 tham số dòng lệnh ModX_Game.exe (Unity Client), Data\Rms, Data\Login\ và lưới 192×208.
package launcher

import (
	"os"
	"path/filepath"
	"strings"
	"testing"
	"time"

	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/crypto"
	"modx/hteam-modpc/src/storage"
)

func TestBuildLaunchArgsExact12Tokens(t *testing.T) {
	encPass, err := crypto.EncryptPassword("fake_pw_123")
	if err != nil {
		t.Fatalf("EncryptPassword lỗi: %v", err)
	}
	acc := storage.Account{
		ID:       7,
		Username: "demo_nro",
		Password: encPass,
		Server:   3,
		Proxy:    "http:10.0.0.1:8080:u:p",
	}
	cfg := storage.DefaultSettings()
	cfg.SizeClient = "1024 x 600"
	cfg.GraphicLevel = "2"
	cfg.FPS = "60"
	cfg.ZoomLevel = "2"
	cfg.LocalEnabled = true
	cfg.LocalAddr = "127.0.0.1:20177"
	cfg.NgrokEnabled = false
	cfg.NgrokAddr = "0.tcp.ap.ngrok.io:20177"
	cfg.ProxyClient = "0"

	args, err := BuildClientArgs(acc, cfg)
	if err != nil {
		t.Fatalf("BuildClientArgs lỗi: %v", err)
	}
	if len(args) != 12 {
		t.Fatalf("cần đúng 12 tham số CLI chuẩn ModX_Game.exe, nhận %d: %v", len(args), args)
	}

	expectedPrefix := []string{"1024", "600", "2", "60", "2", "1", "127.0.0.1:20177", "0", "0.tcp.ap.ngrok.io:20177"}
	for i, want := range expectedPrefix {
		if args[i] != want {
			t.Fatalf("args[%d] = %q, want %q", i, args[i], want)
		}
	}

	gotUser, _ := crypto.DecodeUTF8Hex(args[9])
	if gotUser != "7|demo_nro|fake_pw_123|3" {
		t.Fatalf("user payload sai: %q", gotUser)
	}
	gotProxy, _ := crypto.DecodeUTF8Hex(args[10])
	if gotProxy != "http:10.0.0.1:8080:u:p" {
		t.Fatalf("proxy payload sai: %q", gotProxy)
	}
	gotUnlock, _ := crypto.DecodeUTF8Hex(args[11])
	if gotUnlock != chung.DefaultUnlockPayload {
		t.Fatalf("unlock payload args[11] sai: %q, want %q", gotUnlock, chung.DefaultUnlockPayload)
	}
	unlockParts := strings.Split(gotUnlock, "|")
	if len(unlockParts) != 3 || unlockParts[1] != "-1" {
		t.Fatalf("unlock payload phải có đúng 3 trường và parts[1]=='-1' để tắt throttleUpdates, nhận %v", unlockParts)
	}
}

func TestBuildLaunchArgsNoProxyMode(t *testing.T) {
	encPass, _ := crypto.EncryptPassword("fake_pw")
	acc := storage.Account{ID: 1, Username: "u1", Password: encPass, Server: 1, Proxy: "http:1.1.1.1:80:u:p"}
	cfg := storage.DefaultSettings()
	cfg.ProxyClient = "1"

	args, err := BuildLaunchArgs(acc, cfg)
	if err != nil {
		t.Fatalf("BuildLaunchArgs lỗi: %v", err)
	}
	gotProxy, _ := crypto.DecodeUTF8Hex(args[10])
	if gotProxy != "null" {
		t.Fatalf("chế độ không dùng proxy phải truyền 'null', nhận %q", gotProxy)
	}
}

func TestBuildLaunchArgsGuestUserEmptyPassword(t *testing.T) {
	encEmpty, err := crypto.EncryptPassword("")
	if err != nil {
		t.Fatalf("EncryptPassword(\"\") lỗi: %v", err)
	}
	acc := storage.Account{
		ID:       9,
		Username: "User1000000010",
		Password: encEmpty,
		Server:   22,
	}
	args, err := BuildLaunchArgs(acc, storage.DefaultSettings())
	if err != nil {
		t.Fatalf("BuildLaunchArgs cho User ảo lỗi: %v", err)
	}
	gotUser, err := crypto.DecodeUTF8Hex(args[9])
	if err != nil || gotUser != "9|User1000000010||22" {
		t.Fatalf("user payload cho User ảo sai: got=%q err=%v", gotUser, err)
	}

	// Hỗ trợ cả DB app.data cũ lưu password="" thô cho tài khoản User ảo.
	legacyGuest := storage.Account{ID: 10, Username: "User1000000010", Password: "", Server: 22}
	legacyArgs, err := BuildLaunchArgs(legacyGuest, storage.DefaultSettings())
	if err != nil {
		t.Fatalf("BuildLaunchArgs cho User ảo DB cũ (password rỗng thô) lỗi: %v", err)
	}
	gotLegacy, err := crypto.DecodeUTF8Hex(legacyArgs[9])
	if err != nil || gotLegacy != "10|User1000000010||22" {
		t.Fatalf("user payload cho User ảo DB cũ sai: got=%q err=%v", gotLegacy, err)
	}
	// Tài khoản thường bị password="" thô vẫn phải báo lỗi giải mã.
	if _, err := BuildLaunchArgs(storage.Account{ID: 11, Username: "a@b.com", Password: "", Server: 1}, storage.DefaultSettings()); err == nil {
		t.Fatal("tài khoản thường với mật khẩu thô rỗng vẫn phải bị từ chối")
	}
}

func TestBuildLaunchArgsNormalizesProxySchemeAndRejectsPipe(t *testing.T) {
	encPass, err := crypto.EncryptPassword("OkPass123")
	if err != nil {
		t.Fatalf("EncryptPassword lỗi: %v", err)
	}
	cfg := storage.DefaultSettings()
	cfg.ProxyClient = "0"
	acc := storage.Account{
		ID:       1,
		Username: "u1",
		Password: encPass,
		Server:   1,
		Proxy:    "HTTP:10.1.2.3:8080:UserA:PassB",
	}
	args, err := BuildLaunchArgs(acc, cfg)
	if err != nil {
		t.Fatalf("BuildLaunchArgs lỗi: %v", err)
	}
	gotProxy, _ := crypto.DecodeUTF8Hex(args[10])
	if gotProxy != "http:10.1.2.3:8080:UserA:PassB" {
		t.Fatalf("proxy riêng chưa hạ chữ thường scheme: got=%q", gotProxy)
	}

	cfg.ProxyClient = "SOCKS5:10.9.9.9:1080:GlobalU:GlobalP"
	args2, err := BuildLaunchArgs(acc, cfg)
	if err != nil {
		t.Fatalf("BuildLaunchArgs proxy chung lỗi: %v", err)
	}
	gotGlobal, _ := crypto.DecodeUTF8Hex(args2[10])
	if gotGlobal != "socks5:10.9.9.9:1080:GlobalU:GlobalP" {
		t.Fatalf("proxy chung chưa hạ chữ thường scheme: got=%q", gotGlobal)
	}

	// Hỗ trợ chuẩn hóa trực tiếp định dạng URL socks5://user:pass@host:port ở cả proxy riêng lẫn proxy chung.
	cfg.ProxyClient = "0"
	urlAcc := acc
	urlAcc.Proxy = "socks5://u-vn-session-1:pass99@lite.proxy.example:9696"
	args3, err := BuildLaunchArgs(urlAcc, cfg)
	if err != nil {
		t.Fatalf("BuildLaunchArgs proxy URL lỗi: %v", err)
	}
	gotUrlProxy, _ := crypto.DecodeUTF8Hex(args3[10])
	if gotUrlProxy != "socks5:lite.proxy.example:9696:u-vn-session-1:pass99" {
		t.Fatalf("proxy URL chưa chuẩn hóa đúng: got=%q", gotUrlProxy)
	}
	cfg.ProxyClient = "socks5://global-u:global-p@lite.proxy.example:9696"
	args4, err := BuildLaunchArgs(acc, cfg)
	if err != nil {
		t.Fatalf("BuildLaunchArgs proxy chung URL lỗi: %v", err)
	}
	gotGlobalUrl, _ := crypto.DecodeUTF8Hex(args4[10])
	if gotGlobalUrl != "socks5:lite.proxy.example:9696:global-u:global-p" {
		t.Fatalf("proxy chung URL chưa chuẩn hóa đúng: got=%q", gotGlobalUrl)
	}

	badUser := acc
	badUser.Username = "u|1"
	if _, err := BuildLaunchArgs(badUser, cfg); err == nil {
		t.Fatal("BuildLaunchArgs phải từ chối username chứa '|'")
	}
	badEnc, _ := crypto.EncryptPassword("p|1")
	badPassAcc := acc
	badPassAcc.Password = badEnc
	if _, err := BuildLaunchArgs(badPassAcc, cfg); err == nil {
		t.Fatal("BuildLaunchArgs phải từ chối mật khẩu chứa '|'")
	}
}

func TestCalcGridPosition(t *testing.T) {
	x0, y0 := CalcGridPosition(0, 1920, 1080)
	if x0 != 0 || y0 != 0 {
		t.Fatalf("index 0 sai: (%d,%d)", x0, y0)
	}
	x1, y1 := CalcGridPosition(1, 1920, 1080)
	if x1 != 192 || y1 != 0 {
		t.Fatalf("index 1 sai: (%d,%d)", x1, y1)
	}
	x10, y10 := CalcGridPosition(10, 1920, 1080)
	if x10 != 0 || y10 != 208 {
		t.Fatalf("index 10 phải xuống dòng 2: (%d,%d)", x10, y10)
	}
}

func TestFindWindowByPIDDoesNotLeakCallbacks(t *testing.T) {
	for i := 0; i < 2500; i++ {
		_ = FindWindowByPID(0xFFFFFFFE)
	}
}

func TestPrepareClientDataFilesAndServerKey(t *testing.T) {
	key := ServerKeyForAccount("test.acc.01@gmail.com", 4)
	if key != "test_acc_01@gmail_com_sv4" {
		t.Fatalf("ServerKeyForAccount sai: %q", key)
	}

	tmpDir := t.TempDir()
	acc := storage.Account{ID: 3, Username: "hero.nro", Server: 2}
	cfg := storage.DefaultSettings()
	cfg.LocalAddr = "127.0.0.1:20177"

	prepareClientDataFiles(tmpDir, acc, cfg)

	verRaw, err := os.ReadFile(filepath.Join(tmpDir, "Data", "version"))
	if err != nil || string(verRaw) != chung.ClientDataVersion {
		t.Fatalf("Data\\version sai (phải khớp chính xác %q không xuống dòng): %q, err=%v", chung.ClientDataVersion, string(verRaw), err)
	}
	if _, err := os.Stat(filepath.Join(tmpDir, "Data", "version.ini")); !os.IsNotExist(err) {
		t.Fatalf("không được sinh tệp thừa Data\\version.ini (err=%v)", err)
	}

	// Kiểm tra tự sửa bản cũ 0.1.2 về 0.2.8 và không ghi đè phiên bản mới hơn (vd 0.2.9).
	if err := os.WriteFile(filepath.Join(tmpDir, "Data", "version"), []byte("0.1.2"), 0o644); err != nil {
		t.Fatalf("ghi Data\\version cũ lỗi: %v", err)
	}
	prepareClientDataFiles(tmpDir, acc, cfg)
	if verFixed, err := os.ReadFile(filepath.Join(tmpDir, "Data", "version")); err != nil || string(verFixed) != chung.ClientDataVersion {
		t.Fatalf("phải sửa 0.1.2 về %q, nhận %q (err=%v)", chung.ClientDataVersion, string(verFixed), err)
	}
	if err := os.WriteFile(filepath.Join(tmpDir, "Data", "version"), []byte("0.2.9\r\n"), 0o644); err != nil {
		t.Fatalf("ghi Data\\version mới lỗi: %v", err)
	}
	prepareClientDataFiles(tmpDir, acc, cfg)
	if verKept, err := os.ReadFile(filepath.Join(tmpDir, "Data", "version")); err != nil || string(verKept) != "0.2.9" {
		t.Fatalf("phải giữ nguyên bản mới (đã bỏ newline) 0.2.9, nhận %q (err=%v)", string(verKept), err)
	}
	portRaw, err := os.ReadFile(filepath.Join(tmpDir, "Data", "port.ini"))
	if err != nil || strings.TrimSpace(string(portRaw)) != "20177" {
		t.Fatalf("Data\\port.ini sai: %q, err=%v", string(portRaw), err)
	}
	// Data\port.ini đã tồn tại thì prepareClientDataFiles KHÔNG được ghi đè khi cfg.LocalAddr đổi.
	cfgNewPort := cfg
	cfgNewPort.LocalAddr = "127.0.0.1:20999"
	prepareClientDataFiles(tmpDir, acc, cfgNewPort)
	portIniPath := filepath.Join(tmpDir, "Data", "port.ini")
	if portKept, err := os.ReadFile(portIniPath); err != nil || strings.TrimSpace(string(portKept)) != "20177" {
		t.Fatalf("Data\\port.ini đã tồn tại phải được giữ nguyên 20177: got=%q, err=%v", string(portKept), err)
	}
	// Khi Data\port.ini chưa tồn tại thì mới khởi tạo từ cfg.LocalAddr.
	_ = os.Remove(portIniPath)
	prepareClientDataFiles(tmpDir, acc, cfgNewPort)
	if portInit, err := os.ReadFile(portIniPath); err != nil || strings.TrimSpace(string(portInit)) != "20999" {
		t.Fatalf("Data\\port.ini khi chưa có phải được khởi tạo 20999: got=%q, err=%v", string(portInit), err)
	}
	lockPath := filepath.Join(tmpDir, "Data", "Login", "hero_nro_sv2")
	lockRaw, err := os.ReadFile(lockPath)
	if err != nil || strings.TrimSpace(string(lockRaw)) != "0" {
		t.Fatalf("Data\\Login\\hero_nro_sv2 sai: %q, err=%v", string(lockRaw), err)
	}
	if st, err := os.Stat(filepath.Join(tmpDir, "Data", "Rms")); err != nil || !st.IsDir() {
		t.Fatalf("prepareClientDataFiles phải tạo thư mục Data\\Rms để tránh vòng lặp Đang tải: err=%v", err)
	}
	// Không ghi đè mốc cooldown relogin (nowMs + 31000) do Unity Client đã ghi sẵn.
	if err := os.WriteFile(lockPath, []byte("1796105261415"), 0o644); err != nil {
		t.Fatalf("ghi mốc cooldown test lỗi: %v", err)
	}
	prepareClientDataFiles(tmpDir, acc, cfg)
	if preserved, err := os.ReadFile(lockPath); err != nil || string(preserved) != "1796105261415" {
		t.Fatalf("phải giữ nguyên mốc cooldown đã có trong Data\\Login\\<key>, nhận %q (err=%v)", string(preserved), err)
	}

	// Chỉ chấp nhận duy nhất tệp game chuẩn ModX_Game.exe.
	primaryExe := filepath.Join(tmpDir, chung.GameExeName)
	r := NewRunner(primaryExe, chung.NewLogger())
	if _, err := r.resolveGameExePath(); err == nil {
		t.Fatal("resolveGameExePath phải báo lỗi khi chưa có ModX_Game.exe")
	}
	if err := os.WriteFile(primaryExe, []byte("stub"), 0o644); err != nil {
		t.Fatalf("ghi ModX_Game.exe lỗi: %v", err)
	}
	resolvedPrimary, err := r.resolveGameExePath()
	if err != nil || resolvedPrimary != primaryExe {
		t.Fatalf("resolveGameExePath (ModX_Game.exe) sai: got=%q, want=%q, err=%v", resolvedPrimary, primaryExe, err)
	}
}

func TestWaitForGameWindowAbortsWhenProcessExits(t *testing.T) {
	procDone := make(chan struct{})
	close(procDone)
	start := time.Now()
	hwnd := waitForGameWindow(0xFFFFFFFE, "ModX_NoSuchWindow_9999", procDone, 50, 50*time.Millisecond)
	if hwnd != 0 {
		t.Fatalf("kỳ vọng hwnd=0 khi tiến trình đã thoát, nhận %v", hwnd)
	}
	if elapsed := time.Since(start); elapsed > 500*time.Millisecond {
		t.Fatalf("waitForGameWindow phải thoát sớm khi tiến trình chết, mất %v", elapsed)
	}
}
