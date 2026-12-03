// File socket_test.go kiểm thử TCP ControlManager thật qua 127.0.0.1:0
// (handshake sessionID, gửi HEX, gửi chỉ định 1 session, swzone và dọn khi ngắt kết nối).
package socket

import (
	"bufio"
	"net"
	"path/filepath"
	"strings"
	"sync/atomic"
	"testing"
	"time"

	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/crypto"
)

func readDecodedPacket(t *testing.T, r *bufio.Reader, conn net.Conn) string {
	t.Helper()
	_ = conn.SetReadDeadline(time.Now().Add(2 * time.Second))
	line, err := r.ReadString('\n')
	if err != nil {
		t.Fatalf("đọc gói TCP thất bại: %v", err)
	}
	decoded, err := crypto.DecodeUTF8Hex(line)
	if err != nil {
		t.Fatalf("giải mã HEX thất bại (%q): %v", line, err)
	}
	return decoded
}

func TestSocketServerHandshakeBroadcastAndTargeted(t *testing.T) {
	var changeCalls atomic.Int32
	srv := NewServer(chung.NewLogger(), func(_ ServerStatus) {
		changeCalls.Add(1)
	})
	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start thất bại: %v", err)
	}
	defer srv.Stop()

	addr := srv.Status().Address
	c1, err := net.DialTimeout("tcp", addr, time.Second)
	if err != nil {
		t.Fatalf("kết nối client 1 thất bại: %v", err)
	}
	defer c1.Close()
	r1 := bufio.NewReader(c1)

	c2, err := net.DialTimeout("tcp", addr, time.Second)
	if err != nil {
		t.Fatalf("kết nối client 2 thất bại: %v", err)
	}
	defer c2.Close()
	r2 := bufio.NewReader(c2)

	p1 := readDecodedPacket(t, r1, c1)
	p2 := readDecodedPacket(t, r2, c2)
	if p1 != "sessionID 1" || p2 != "sessionID 2" {
		t.Fatalf("handshake sai: p1=%q p2=%q", p1, p2)
	}

	if sent := srv.Broadcast("skill 0"); sent != 2 {
		t.Fatalf("cần gửi 2 phiên, gửi %d", sent)
	}
	if readDecodedPacket(t, r1, c1) != "skill 0" || readDecodedPacket(t, r2, c2) != "skill 0" {
		t.Fatal("broadcast không tới đủ 2 phiên")
	}

	if err := srv.SendTo(2, "item 381"); err != nil {
		t.Fatalf("SendTo(2) lỗi: %v", err)
	}
	if got := readDecodedPacket(t, r2, c2); got != "item 381" {
		t.Fatalf("session 2 nhận sai: %q", got)
	}

	srv.SendZoneSearch("swzone", "0,1,2-14")
	sw := readDecodedPacket(t, r1, c1)
	if !strings.HasPrefix(sw, "swzone 2 0,1,2-14 1,2") {
		t.Fatalf("lệnh swzone sai: %q", sw)
	}

	_ = c1.Close()
	deadline := time.Now().Add(time.Second)
	for time.Now().Before(deadline) && srv.SessionCount() != 1 {
		time.Sleep(20 * time.Millisecond)
	}
	if srv.SessionCount() != 1 {
		t.Fatalf("kỳ vọng còn 1 session sau khi ngắt, hiện có %d", srv.SessionCount())
	}

	beforeStop := changeCalls.Load()
	_ = srv.Stop()
	time.Sleep(50 * time.Millisecond)
	if got := changeCalls.Load() - beforeStop; got != 1 {
		t.Fatalf("Stop() chỉ được notifyChange đúng 1 lần, nhận %d", got)
	}
}

func TestPortAndHistoryFiles(t *testing.T) {
	dir := t.TempDir()
	portFile := filepath.Join(dir, "port.ini")
	if ReadPortFile(portFile) != chung.DefaultSocketPort {
		t.Fatal("cổng mặc định sai khi chưa có port.ini")
	}
	if err := WritePortFile(portFile, 20299); err != nil {
		t.Fatalf("WritePortFile lỗi: %v", err)
	}
	if got := ReadPortFile(portFile); got != 20299 {
		t.Fatalf("ReadPortFile = %d, want 20299", got)
	}

	histFile := filepath.Join(dir, "history_code.ini")
	if err := SaveHistory(histFile, []string{"hs", "gomap 44"}); err != nil {
		t.Fatalf("SaveHistory lỗi: %v", err)
	}
	items := LoadHistory(histFile)
	if len(items) != 2 || items[1] != "gomap 44" {
		t.Fatalf("LoadHistory sai: %v", items)
	}
}

func TestLiveTelemetryAndBossAutoRally(t *testing.T) {
	srv := NewServer(chung.NewLogger(), nil)
	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start thất bại: %v", err)
	}
	defer srv.Stop()

	addr := srv.Status().Address
	c1, err := net.DialTimeout("tcp", addr, time.Second)
	if err != nil {
		t.Fatalf("client 1 connect: %v", err)
	}
	defer c1.Close()
	r1 := bufio.NewReader(c1)

	c2, err := net.DialTimeout("tcp", addr, time.Second)
	if err != nil {
		t.Fatalf("client 2 connect: %v", err)
	}
	defer c2.Close()
	r2 := bufio.NewReader(c2)

	_ = readDecodedPacket(t, r1, c1)
	_ = readDecodedPacket(t, r2, c2)

	stateLine := "STATE|hero_sv7|80|Núi khỉ vàng|3|1413665|1413665|1194520|1194520|43944028190|7|60"
	_, _ = c1.Write([]byte(crypto.EncodeUTF8Hex(stateLine) + "\n"))
	stateLine2 := "STATE|buddy_sv7|5|Đảo Kamê|1|1000000|1000000|500000|500000|10000000|7|60"
	_, _ = c2.Write([]byte(crypto.EncodeUTF8Hex(stateLine2) + "\n"))

	deadline := time.Now().Add(time.Second)
	for time.Now().Before(deadline) {
		st := srv.Status()
		if len(st.Sessions) == 2 && st.Sessions[0].CharName == "hero_sv7" && st.Sessions[0].MapID == 80 && st.Sessions[1].ServerIndex == 7 {
			break
		}
		time.Sleep(20 * time.Millisecond)
	}
	st := srv.Status()
	if len(st.Sessions) != 2 || st.Sessions[0].CharName != "hero_sv7" || st.Sessions[0].ZoneID != 3 || st.Sessions[0].FPS != 60 {
		t.Fatalf("telemetry không cập nhật đúng: %+v", st.Sessions)
	}

	srv.SetAutoRallyBoss(true)
	bossLine := "BOSS_FOUND|hero_sv7|Fide Đại Ca 2|80|Núi khỉ vàng|3"
	_, _ = c1.Write([]byte(crypto.EncodeUTF8Hex(bossLine) + "\n"))

	gotRally := readDecodedPacket(t, r2, c2)
	if gotRally != "meetupboss 80 3 hero_sv7" {
		t.Fatalf("kỳ vọng Client 2 nhận 'meetupboss 80 3 hero_sv7', nhận %q", gotRally)
	}
	st = srv.Status()
	if st.LastBoss == nil || st.LastBoss.BossName != "Fide Đại Ca 2" || st.LastBoss.MapID != 80 {
		t.Fatalf("LastBoss không khớp: %+v", st.LastBoss)
	}
	if sent, err := srv.RallyToLastBoss(); err != nil || sent != 1 {
		t.Fatalf("RallyToLastBoss thất bại: sent=%d err=%v", sent, err)
	}
	if manual := readDecodedPacket(t, r2, c2); manual != "meetupboss 80 3 hero_sv7" {
		t.Fatalf("RallyToLastBoss gửi sai: %q", manual)
	}
}

func TestOnSessionCloseAndEmptyZoneSearch(t *testing.T) {
	srv := NewServer(nil, nil)
	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start thất bại: %v", err)
	}
	defer srv.Stop()

	if sent := srv.SendZoneSearch("swzone", "0,1"); sent != 0 {
		t.Fatalf("SendZoneSearch khi 0 phiên phải trả 0, nhận %d", sent)
	}

	closedID := make(chan int, 1)
	srv.SetOnSessionClose(func(id int) {
		closedID <- id
	})

	conn, err := net.DialTimeout("tcp", srv.Status().Address, time.Second)
	if err != nil {
		t.Fatalf("connect thất bại: %v", err)
	}
	r := bufio.NewReader(conn)
	_ = readDecodedPacket(t, r, conn)
	_ = conn.Close()

	select {
	case id := <-closedID:
		if id != 1 {
			t.Fatalf("onSessionClose nhận id=%d, want 1", id)
		}
	case <-time.After(time.Second):
		t.Fatal("onSessionClose không được gọi khi client ngắt kết nối")
	}
}

func TestStopInvokesOnSessionCloseAndZoneSearchStripsSpaces(t *testing.T) {
	var changeCalls atomic.Int32
	srv := NewServer(nil, func(_ ServerStatus) {
		changeCalls.Add(1)
	})
	closedCh := make(chan int, 2)
	srv.SetOnSessionClose(func(id int) {
		closedCh <- id
	})
	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start thất bại: %v", err)
	}

	conn, err := net.DialTimeout("tcp", srv.Status().Address, time.Second)
	if err != nil {
		t.Fatalf("connect thất bại: %v", err)
	}
	defer conn.Close()
	r := bufio.NewReader(conn)
	_ = readDecodedPacket(t, r, conn)

	if sent := srv.SendZoneSearch("swzone", " 0, 1, 2 - 14 "); sent != 1 {
		t.Fatalf("SendZoneSearch phải gửi 1 phiên, nhận %d", sent)
	}
	if got := readDecodedPacket(t, r, conn); got != "swzone 1 0,1,2-14 1" {
		t.Fatalf("SendZoneSearch phải bỏ khoảng trắng trong zonesText: got %q", got)
	}

	beforeStop := changeCalls.Load()
	_ = srv.Stop()
	if got := changeCalls.Load() - beforeStop; got != 1 {
		t.Fatalf("Stop() chỉ được notifyChange 1 lần, nhận %d", got)
	}
	select {
	case id := <-closedCh:
		if id != 1 {
			t.Fatalf("Stop() gọi onSessionClose sai id=%d, want 1", id)
		}
	case <-time.After(time.Second):
		t.Fatal("Stop() phải gọi onSessionClose cho phiên đang kết nối để dọn worker")
	}
}
