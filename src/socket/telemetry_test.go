// File telemetry_test.go kiểm thử Boss Radar lọc cùng ServerIndex (Đ4), SwZone/NZone theo session (Đ6) và CMD_ERR| (V7).
package socket

import (
	"bufio"
	"errors"
	"net"
	"testing"
	"time"

	"modx/hteam-modpc/src/chung"
	"modx/hteam-modpc/src/crypto"
)

func expectNoPacket(t *testing.T, r *bufio.Reader, conn net.Conn, wait time.Duration) {
	t.Helper()
	_ = conn.SetReadDeadline(time.Now().Add(wait))
	line, err := r.ReadString('\n')
	_ = conn.SetReadDeadline(time.Time{})
	if err == nil {
		decoded, _ := crypto.DecodeUTF8Hex(line)
		t.Fatalf("không được nhận gói ngoài ý muốn, nhưng lại nhận: %q", decoded)
	}
	var netErr net.Error
	if !errors.As(err, &netErr) || !netErr.Timeout() {
		t.Fatalf("lỗi đọc không phải timeout: %v", err)
	}
}

func dialAndHandshake(t *testing.T, addr string) (net.Conn, *bufio.Reader, string) {
	t.Helper()
	conn, err := net.DialTimeout("tcp", addr, time.Second)
	if err != nil {
		t.Fatalf("kết nối client thất bại: %v", err)
	}
	r := bufio.NewReader(conn)
	hs := readDecodedPacket(t, r, conn)
	return conn, r, hs
}

func TestBossRadarFiltersBySameServerIndex(t *testing.T) {
	srv := NewServer(chung.NewLogger(), nil)
	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start thất bại: %v", err)
	}
	defer srv.Stop()

	addr := srv.Status().Address
	c1, r1, _ := dialAndHandshake(t, addr)
	defer c1.Close()
	c2, r2, _ := dialAndHandshake(t, addr)
	defer c2.Close()
	c3, r3, _ := dialAndHandshake(t, addr)
	defer c3.Close()
	c4, r4, _ := dialAndHandshake(t, addr)
	defer c4.Close()

	_, _ = c1.Write([]byte(crypto.EncodeUTF8Hex("STATE|hero1|80|Núi khỉ|3|1000|1000|500|500|10000|7|60") + "\n"))
	_, _ = c2.Write([]byte(crypto.EncodeUTF8Hex("STATE|hero2|5|Đảo Kamê|1|1000|1000|500|500|10000|7|60") + "\n"))
	_, _ = c3.Write([]byte(crypto.EncodeUTF8Hex("STATE|hero3|5|Đảo Kamê|1|1000|1000|500|500|10000|3|60") + "\n"))

	deadline := time.Now().Add(time.Second)
	for time.Now().Before(deadline) {
		st := srv.Status()
		if len(st.Sessions) == 4 && st.Sessions[0].ServerIndex == 7 && st.Sessions[1].ServerIndex == 7 && st.Sessions[2].ServerIndex == 3 {
			break
		}
		time.Sleep(15 * time.Millisecond)
	}

	srv.SetAutoRallyBoss(true)
	_, _ = c1.Write([]byte(crypto.EncodeUTF8Hex("BOSS_FOUND|hero1|Xên Bọ Hung|80|Núi khỉ|3") + "\n"))

	if got := readDecodedPacket(t, r2, c2); got != "meetupboss 80 3 hero1" {
		t.Fatalf("phiên cùng SV 7 phải nhận meetupboss, nhận %q", got)
	}
	expectNoPacket(t, r3, c3, 120*time.Millisecond)
	expectNoPacket(t, r4, c4, 60*time.Millisecond)
	expectNoPacket(t, r1, c1, 60*time.Millisecond)

	st := srv.Status()
	if st.LastBoss == nil || st.LastBoss.ServerIndex != 7 {
		t.Fatalf("LastBoss.ServerIndex phải là 7: %+v", st.LastBoss)
	}
	sent, err := srv.RallyToLastBoss()
	if err != nil || sent != 1 {
		t.Fatalf("RallyToLastBoss phải chỉ gửi 1 phiên cùng SV 7, sent=%d err=%v", sent, err)
	}
	if got := readDecodedPacket(t, r2, c2); got != "meetupboss 80 3 hero1" {
		t.Fatalf("RallyToLastBoss gửi sai: %q", got)
	}
	expectNoPacket(t, r3, c3, 80*time.Millisecond)

	// Khi finder có ServerIndex=0 (chưa báo STATE), fallback gọi toàn bộ phiên còn lại.
	_, _ = c4.Write([]byte(crypto.EncodeUTF8Hex("BOSS_FOUND|unknown_sv|Fide|44|Rừng|2") + "\n"))
	for _, pair := range []struct {
		r *bufio.Reader
		c net.Conn
	}{{r1, c1}, {r2, c2}, {r3, c3}} {
		if got := readDecodedPacket(t, pair.r, pair.c); got != "meetupboss 44 2 unknown_sv" {
			t.Fatalf("fallback SV=0 phải gọi mọi phiên khác, nhận %q", got)
		}
	}
}

func TestSendZoneSearchTargetSingleVsBroadcast(t *testing.T) {
	srv := NewServer(chung.NewLogger(), nil)
	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start thất bại: %v", err)
	}
	defer srv.Stop()

	addr := srv.Status().Address
	c1, r1, _ := dialAndHandshake(t, addr)
	defer c1.Close()
	c2, r2, _ := dialAndHandshake(t, addr)
	defer c2.Close()

	if sent := srv.SendZoneSearchTarget(2, "swzone", "0, 1, 2-14"); sent != 1 {
		t.Fatalf("SendZoneSearchTarget(2) phải trả 1, nhận %d", sent)
	}
	if got := readDecodedPacket(t, r2, c2); got != "swzone 1 0,1,2-14 2" {
		t.Fatalf("phiên #2 nhận lệnh sai: %q", got)
	}
	expectNoPacket(t, r1, c1, 100*time.Millisecond)

	if sent := srv.SendZoneSearchTarget(99, "swzone", "0,1"); sent != 0 {
		t.Fatalf("SendZoneSearchTarget(99) không tồn tại phải trả 0, nhận %d", sent)
	}

	if sent := srv.SendZoneSearchTarget(0, "nzone", "5,6"); sent != 2 {
		t.Fatalf("SendZoneSearchTarget(0) phải broadcast đủ 2 phiên, nhận %d", sent)
	}
	if got := readDecodedPacket(t, r1, c1); got != "nzone 2 5,6 1,2" {
		t.Fatalf("phiên #1 broadcast sai: %q", got)
	}
	if got := readDecodedPacket(t, r2, c2); got != "nzone 2 5,6 1,2" {
		t.Fatalf("phiên #2 broadcast sai: %q", got)
	}
}

func TestCmdErrorCallbackParsing(t *testing.T) {
	if _, _, ok := ParseCmdErrorReport("CMD_ERR||"); ok {
		t.Fatal("ParseCmdErrorReport phải bỏ qua CMD_ERR|| rỗng")
	}

	type errEvent struct {
		sid    int
		cmd    string
		reason string
	}
	ch := make(chan errEvent, 4)

	srv := NewServer(chung.NewLogger(), nil)
	srv.SetOnCommandError(func(sessionID int, cmd, reason string) {
		ch <- errEvent{sid: sessionID, cmd: cmd, reason: reason}
	})
	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start thất bại: %v", err)
	}
	defer srv.Stop()

	c1, _, _ := dialAndHandshake(t, srv.Status().Address)
	defer c1.Close()

	_, _ = c1.Write([]byte(crypto.EncodeUTF8Hex("CMD_ERR|key XYZ|invalid key") + "\n"))
	_, _ = c1.Write([]byte(crypto.EncodeUTF8Hex("CMD_ERR|missing arg") + "\n"))
	_, _ = c1.Write([]byte(crypto.EncodeUTF8Hex("CMD_ERR|onlycmd|") + "\n"))

	want := []errEvent{
		{sid: 1, cmd: "key XYZ", reason: "invalid key"},
		{sid: 1, cmd: "", reason: "missing arg"},
		{sid: 1, cmd: "onlycmd", reason: "Lệnh không hợp lệ"},
	}
	for i, w := range want {
		select {
		case got := <-ch:
			if got != w {
				t.Fatalf("event #%d = %+v, want %+v", i, got, w)
			}
		case <-time.After(time.Second):
			t.Fatalf("thiếu callback CMD_ERR #%d", i)
		}
	}
}
