package socket

import (
	"bufio"
	"net"
	"strings"
	"testing"
	"time"

	"modx/hteam-modpc/src/crypto"
)

func TestParseStateWithAccountIDAndExitIP(t *testing.T) {
	st, ok := ParseStateReport("STATE|chicolayto|3|Đồi hoa cúc|5|80000|83825|20000|39508|125000000|22|59|4|118.69.28.217")
	if !ok {
		t.Fatalf("ParseStateReport 14-field thất bại")
	}
	if st.AccountID != 4 || st.ExitIP != "118.69.28.217" || st.CharName != "chicolayto" || st.ServerIndex != 22 {
		t.Fatalf("ParseStateReport sai dữ liệu: %+v", st)
	}
	// Backward compatibility 12-field
	st12, ok12 := ParseStateReport("STATE|legacy|11|Thung lũng|2|100|100|50|50|1000|7|60")
	if !ok12 || st12.AccountID != 0 || st12.ExitIP != "" {
		t.Fatalf("12-field backward compat lỗi: ok=%v st=%+v", ok12, st12)
	}
}

func TestSendToAccountAndSkhTelemetry(t *testing.T) {
	srv := NewServer(nil, nil)
	lootCh := make(chan SkhLootEvent, 1)
	srv.SetOnSkhLoot(func(ev SkhLootEvent) { lootCh <- ev })

	if err := srv.Start(0, false); err != nil {
		t.Fatalf("Start lỗi: %v", err)
	}
	defer func() { _ = srv.Stop() }()

	conn, err := net.DialTimeout("tcp", srv.Status().Address, 2*time.Second)
	if err != nil {
		t.Fatalf("Dial lỗi: %v", err)
	}
	defer conn.Close()
	_ = conn.SetDeadline(time.Now().Add(3 * time.Second))

	sendLine := func(txt string) {
		_, _ = conn.Write([]byte(crypto.EncodeUTF8Hex(txt) + "\n"))
	}
	sendLine("STATE|chicolayto|3|Đồi hoa cúc|5|80000|83825|20000|39508|125000000|22|59|4|118.69.28.217")
	sendLine("SKH_STATE|FARM|Khu K5 Đồi hoa cúc|2|4|12/20|120")
	sendLine("SKH_LOOT|chicolayto|Songoku|3|Quần vải thô")

	select {
	case ev := <-lootCh:
		if ev.CharName != "chicolayto" || ev.SetName != "Songoku" || ev.Stars != 3 || ev.ItemName != "Quần vải thô" {
			t.Fatalf("SKH_LOOT sai: %+v", ev)
		}
	case <-time.After(2 * time.Second):
		t.Fatalf("timeout chờ SKH_LOOT")
	}

	deadline := time.Now().Add(2 * time.Second)
	for time.Now().Before(deadline) {
		st := srv.Status()
		if len(st.Sessions) == 1 && st.Sessions[0].AccountID == 4 && st.Sessions[0].SkhState == "FARM" {
			break
		}
		time.Sleep(15 * time.Millisecond)
	}
	st := srv.Status()
	if len(st.Sessions) != 1 || st.Sessions[0].AccountID != 4 || st.Sessions[0].ExitIP != "118.69.28.217" ||
		st.Sessions[0].SkhState != "FARM" || st.Sessions[0].SkhCount != 2 || st.Sessions[0].StarCount != 4 || st.Sessions[0].LuckPct != 120 {
		t.Fatalf("SessionInfo SKH/Proxy sai: %+v", st.Sessions)
	}

	pushed := srv.SendToAccount(4, "proxy_set socks5:1.2.3.4:1080:u:p")
	if pushed != 1 {
		t.Fatalf("SendToAccount(4) kỳ vọng 1, nhận %d", pushed)
	}
	if srv.SendToAccount(999, "proxy_set socks5:1.2.3.4:1080:u:p") != 0 {
		t.Fatalf("SendToAccount(999) phải trả 0")
	}

	br := bufio.NewReader(conn)
	found := false
	for i := 0; i < 6; i++ {
		line, err := br.ReadString('\n')
		if err != nil {
			break
		}
		dec, err := crypto.DecodeUTF8Hex(strings.TrimSpace(line))
		if err == nil && strings.HasPrefix(dec, "proxy_set socks5:1.2.3.4:1080:u:p") {
			found = true
			break
		}
	}
	if !found {
		t.Fatalf("không nhận được lệnh proxy_set từ SendToAccount")
	}
}
