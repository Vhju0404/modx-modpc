// File app_test.go kiểm thử tích hợp xuyên suốt lớp App (SQLite + Account + Socket + Up SKH).
package main

import (
	"bufio"
	"fmt"
	"net"
	"os"
	"path/filepath"
	"strconv"
	"strings"
	"testing"
	"time"

	"modx/hteam-modpc/src/account"
	"modx/hteam-modpc/src/crypto"
	"modx/hteam-modpc/src/upskh"
)

func TestAppEndToEndIntegration(t *testing.T) {
	app := NewApp(t.TempDir())
	if err := app.initCoreServices(0, false); err != nil {
		t.Fatalf("initCoreServices thất bại: %v", err)
	}
	defer app.shutdownCoreServices()

	added, err := app.AddAccount(account.AddOneInput{
		Username: "e2e_user_1",
		Password: "e2e_pass_1",
		Server:   2,
		Note:     "kiem_thu_tich_hop",
	})
	if err != nil || added.ID != 1 {
		t.Fatalf("AddAccount thất bại: added=%+v err=%v", added, err)
	}

	if err := app.ChangeNote([]int{1}, "ghi_chu_moi"); err != nil {
		t.Fatalf("ChangeNote thất bại: %v", err)
	}
	list, err := app.ListAccounts()
	if err != nil || len(list) != 1 || list[0].Note != "ghi_chu_moi" {
		t.Fatalf("ListAccounts sau đổi ghi chú sai: %+v err=%v", list, err)
	}

	if !app.GetSocketStatus().Running {
		t.Fatal("máy chủ Socket phải đang chạy sau initCoreServices")
	}

	hist, err := app.ExecuteCustomCommand(0, "hs")
	if err != nil || len(hist) != 1 || hist[0] != "hs" {
		t.Fatalf("ExecuteCustomCommand sai: hist=%v err=%v", hist, err)
	}

	worker, err := app.StartUpSKH(upskh.DefaultConfig(0))
	if err != nil || worker.MapID != upskh.MapTraiDat || len(app.ListActiveUpSKH()) != 1 {
		t.Fatalf("StartUpSKH sai: worker=%+v err=%v", worker, err)
	}
	app.StopAllUpSKH()
	if len(app.ListActiveUpSKH()) != 0 {
		t.Fatal("StopAllUpSKH không dừng hết worker")
	}

	if err := app.OpenExternalURL("https:"); err == nil {
		t.Fatal("OpenExternalURL phải từ chối URL thiếu host")
	}
	if err := app.OpenExternalURL("http:///local"); err == nil {
		t.Fatal("OpenExternalURL phải từ chối URL rỗng host")
	}
}

func pickFreePort(t *testing.T) int {
	t.Helper()
	ln, err := net.Listen("tcp", "127.0.0.1:0")
	if err != nil {
		t.Fatalf("không lấy được cổng trống: %v", err)
	}
	port := ln.Addr().(*net.TCPAddr).Port
	_ = ln.Close()
	return port
}

func TestRestartSocketServerSyncsPortAndLocalAddr(t *testing.T) {
	app := NewApp(t.TempDir())
	if err := app.initCoreServices(0, false); err != nil {
		t.Fatalf("initCoreServices thất bại: %v", err)
	}
	defer app.shutdownCoreServices()

	port1 := pickFreePort(t)
	st, err := app.RestartSocketServer(port1, false)
	if err != nil || !st.Running || st.Port != port1 {
		t.Fatalf("RestartSocketServer(port1=%d) thất bại: st=%+v err=%v", port1, st, err)
	}
	rawPort, err := os.ReadFile(app.paths.PortFile)
	if err != nil || strings.TrimSpace(string(rawPort)) != strconv.Itoa(port1) {
		t.Fatalf("Data/port.ini chưa cập nhật đúng cổng %d: got=%q err=%v", port1, string(rawPort), err)
	}
	cfg, err := app.GetSettings()
	if err != nil {
		t.Fatalf("GetSettings lỗi: %v", err)
	}
	wantAddr1 := fmt.Sprintf("127.0.0.1:%d", port1)
	if cfg.LocalAddr != wantAddr1 {
		t.Fatalf("SettingView[manager_local] chưa đồng bộ cổng mới: got=%q want=%q", cfg.LocalAddr, wantAddr1)
	}

	// Khi người dùng đã cấu hình IP LAN trong LocalAddr, đổi cổng vẫn phải giữ nguyên host cũ.
	cfg.LocalAddr = "192.168.1.50:20177"
	if err := app.SaveSettings(cfg); err != nil {
		t.Fatalf("SaveSettings LAN lỗi: %v", err)
	}
	port2 := pickFreePort(t)
	if _, err := app.RestartSocketServer(port2, false); err != nil {
		t.Fatalf("RestartSocketServer(port2=%d) lỗi: %v", port2, err)
	}
	cfg2, err := app.GetSettings()
	if err != nil {
		t.Fatalf("GetSettings lần 2 lỗi: %v", err)
	}
	wantAddr2 := fmt.Sprintf("192.168.1.50:%d", port2)
	if cfg2.LocalAddr != wantAddr2 {
		t.Fatalf("đổi cổng không giữ host LAN cũ: got=%q want=%q", cfg2.LocalAddr, wantAddr2)
	}
}

func TestStopAllCommandStopsUpSKH(t *testing.T) {
	app := NewApp(t.TempDir())
	if err := app.initCoreServices(0, false); err != nil {
		t.Fatalf("initCoreServices thất bại: %v", err)
	}
	defer app.shutdownCoreServices()

	conn, err := net.DialTimeout("tcp", app.GetSocketStatus().Address, time.Second)
	if err != nil {
		t.Fatalf("kết nối client giả thất bại: %v", err)
	}
	defer conn.Close()
	r := bufio.NewReader(conn)
	_ = conn.SetReadDeadline(time.Now().Add(time.Second))
	hsLine, err := r.ReadString('\n')
	if err != nil {
		t.Fatalf("đọc handshake lỗi: %v", err)
	}
	if decoded, _ := crypto.DecodeUTF8Hex(hsLine); decoded != "sessionID 1" {
		t.Fatalf("handshake sai: %q", decoded)
	}

	if _, err := app.StartUpSKH(upskh.DefaultConfig(0)); err != nil {
		t.Fatalf("StartUpSKH(0) lỗi: %v", err)
	}
	if _, err := app.SendSocketCommand(0, "  stopall  "); err != nil {
		t.Fatalf("SendSocketCommand(0, stopall) lỗi: %v", err)
	}
	if len(app.ListActiveUpSKH()) != 0 {
		t.Fatalf("stopall cho session 0 phải dừng worker 0, còn %d", len(app.ListActiveUpSKH()))
	}

	if _, err := app.StartUpSKH(upskh.DefaultConfig(1)); err != nil {
		t.Fatalf("StartUpSKH(1) lỗi: %v", err)
	}
	if _, err := app.ExecuteCustomCommand(1, "hs\nSTOPALL"); err != nil {
		t.Fatalf("ExecuteCustomCommand(1, hs\\nSTOPALL) lỗi: %v", err)
	}
	if len(app.ListActiveUpSKH()) != 0 {
		t.Fatalf("STOPALL nhiều dòng cho session 1 phải dừng worker 1, còn %d", len(app.ListActiveUpSKH()))
	}

	// Gửi stopall riêng session 1 không được giết worker 0 đang phục vụ toàn dàn.
	if _, err := app.StartUpSKH(upskh.DefaultConfig(0)); err != nil {
		t.Fatalf("StartUpSKH(0) lần 2 lỗi: %v", err)
	}
	if _, err := app.SendSocketCommand(1, "stopall"); err != nil {
		t.Fatalf("SendSocketCommand(1, stopall) lỗi: %v", err)
	}
	if active := app.ListActiveUpSKH(); len(active) != 1 || active[0].SessionID != 0 {
		t.Fatalf("stopall riêng session 1 không được tắt worker 0: %+v", active)
	}
	app.StopAllUpSKH()
}

func TestSaveSettingsSyncsPortIni(t *testing.T) {
	app := NewApp(t.TempDir())
	if err := app.initCoreServices(0, false); err != nil {
		t.Fatalf("initCoreServices thất bại: %v", err)
	}
	defer app.shutdownCoreServices()

	cfg, err := app.GetSettings()
	if err != nil {
		t.Fatalf("GetSettings lỗi: %v", err)
	}
	cfg.LocalAddr = "127.0.0.1:20888"
	if err := app.SaveSettings(cfg); err != nil {
		t.Fatalf("SaveSettings lỗi: %v", err)
	}
	raw, err := os.ReadFile(app.paths.PortFile)
	if err != nil || strings.TrimSpace(string(raw)) != "20888" {
		t.Fatalf("SaveSettings phải đồng bộ Data/port.ini = 20888, nhận %q (err=%v)", string(raw), err)
	}
}

func TestSaveSettingsSyncsCaptchaFilesAndBroadcastsReload(t *testing.T) {
	app := NewApp(t.TempDir())
	if err := app.initCoreServices(0, false); err != nil {
		t.Fatalf("initCoreServices thất bại: %v", err)
	}
	defer app.shutdownCoreServices()

	conn, err := net.DialTimeout("tcp", app.GetSocketStatus().Address, time.Second)
	if err != nil {
		t.Fatalf("kết nối client giả thất bại: %v", err)
	}
	defer conn.Close()
	r := bufio.NewReader(conn)
	_ = conn.SetReadDeadline(time.Now().Add(time.Second))
	if _, err := r.ReadString('\n'); err != nil {
		t.Fatalf("đọc handshake lỗi: %v", err)
	}

	cfg, err := app.GetSettings()
	if err != nil {
		t.Fatalf("GetSettings lỗi: %v", err)
	}
	cfg.CaptchaAutoSolve = true
	cfg.CaptchaURL = "http://127.0.0.1:8000/api/solve-text"
	cfg.CaptchaAPIKey = "ab_11112222333344445555666677778888"
	if err := app.SaveSettings(cfg); err != nil {
		t.Fatalf("SaveSettings lỗi: %v", err)
	}

	gotURL, _ := os.ReadFile(filepath.Join(app.paths.DataDir, "captcha_url.ini"))
	gotKey, _ := os.ReadFile(filepath.Join(app.paths.DataDir, "captcha_api.ini"))
	gotAuto, _ := os.ReadFile(filepath.Join(app.paths.DataDir, "captcha_auto.ini"))
	if strings.TrimSpace(string(gotURL)) != cfg.CaptchaURL {
		t.Fatalf("captcha_url.ini sai: got=%q want=%q", string(gotURL), cfg.CaptchaURL)
	}
	if strings.TrimSpace(string(gotKey)) != cfg.CaptchaAPIKey {
		t.Fatalf("captcha_api.ini sai: got=%q want=%q", string(gotKey), cfg.CaptchaAPIKey)
	}
	if strings.TrimSpace(string(gotAuto)) != "1" {
		t.Fatalf("captcha_auto.ini sai: got=%q want=\"1\"", string(gotAuto))
	}

	_ = conn.SetReadDeadline(time.Now().Add(time.Second))
	line, err := r.ReadString('\n')
	if err != nil {
		t.Fatalf("client không nhận lệnh captcha_reload: %v", err)
	}
	decoded, _ := crypto.DecodeUTF8Hex(line)
	if decoded != "captcha_reload" {
		t.Fatalf("lệnh broadcast sai: got=%q want=\"captcha_reload\"", decoded)
	}
}
