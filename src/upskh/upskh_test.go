// File upskh_test.go kiểm thử thứ tự lệnh Auto Up SKH và hủy goroutine an toàn bằng mock sender.
package upskh

import (
	"sync"
	"testing"
	"time"

	"modx/hteam-modpc/src/chung"
)

type mockSender struct {
	mu   sync.Mutex
	cmds []string
}

func (m *mockSender) SendTo(_ int, cmd string) error {
	m.mu.Lock()
	defer m.mu.Unlock()
	m.cmds = append(m.cmds, cmd)
	return nil
}

func (m *mockSender) snapshot() []string {
	m.mu.Lock()
	defer m.mu.Unlock()
	out := make([]string, len(m.cmds))
	copy(out, m.cmds)
	return out
}

func TestUpSKHStartupAndLoopCommands(t *testing.T) {
	sender := &mockSender{}
	mgr := NewManager(sender, chung.NewLogger())
	mgr.timings = workerTimings{
		stepDelay: 5 * time.Millisecond,
		tickUnit:  20 * time.Millisecond,
	}

	cfg := DefaultConfig(1)
	cfg.Planet = "namec"
	cfg.UseClover = true
	cfg.UsePrivateTicket = true
	cfg.AutoAttack = true
	cfg.AutoSwitchZone = true
	cfg.AutoRevive = true
	cfg.ReviveIntervalSec = 1
	cfg.SwitchZoneIntervalSec = 2
	cfg.CloverIntervalSec = 100
	cfg.TicketIntervalSec = 100

	mgr.Start(cfg)
	time.Sleep(110 * time.Millisecond)
	mgr.Stop(1)

	if len(mgr.ListActive()) != 0 {
		t.Fatalf("sau khi Stop phải còn 0 worker, nhận %d", len(mgr.ListActive()))
	}

	cmds := sender.snapshot()
	if len(cmds) < 5 {
		t.Fatalf("quá ít lệnh được gửi: %v", cmds)
	}
	if CmdTanSat != "tansat_on" {
		t.Fatalf("CmdTanSat phải là \"tansat_on\" để bật Tàn sát không bị toggle ngược, nhận %q", CmdTanSat)
	}
	wantHead := []string{"gomap 11", ItemCo4La, ItemVeRiengTu, CmdTanSat}
	for i, w := range wantHead {
		if cmds[i] != w {
			t.Fatalf("lệnh khởi đầu #%d = %q, want %q (all=%v)", i, cmds[i], w, cmds)
		}
	}
}

func TestUpSKHOneShotExitsCleanlyWithoutLeak(t *testing.T) {
	sender := &mockSender{}
	mgr := NewManager(sender, chung.NewLogger())
	mgr.timings = workerTimings{
		stepDelay: 2 * time.Millisecond,
		tickUnit:  20 * time.Millisecond,
	}

	cfg := Config{
		SessionID:  2,
		Planet:     "xayda",
		AutoAttack: true,
	}
	mgr.Start(cfg)

	deadline := time.Now().Add(500 * time.Millisecond)
	for time.Now().Before(deadline) && len(mgr.ListActive()) != 0 {
		time.Sleep(5 * time.Millisecond)
	}
	if got := len(mgr.ListActive()); got != 0 {
		t.Fatalf("worker không có tác vụ định kỳ phải tự kết thúc, còn %d", got)
	}
	cmds := sender.snapshot()
	if len(cmds) != 2 || cmds[0] != "gomap 17" || cmds[1] != CmdTanSat {
		t.Fatalf("lệnh one-shot sai: %v", cmds)
	}
}

func TestUpSKHNormalizesNegativeSessionID(t *testing.T) {
	sender := &mockSender{}
	mgr := NewManager(sender, chung.NewLogger())
	mgr.timings = workerTimings{
		stepDelay: 5 * time.Millisecond,
		tickUnit:  50 * time.Millisecond,
	}
	defer mgr.StopAll()

	w1 := mgr.Start(DefaultConfig(0))
	w2 := mgr.Start(DefaultConfig(-5))
	if w1.SessionID != 0 || w2.SessionID != 0 {
		t.Fatalf("SessionID âm phải chuẩn hóa về 0: w1=%d w2=%d", w1.SessionID, w2.SessionID)
	}
	if active := mgr.ListActive(); len(active) != 1 || active[0].SessionID != 0 {
		t.Fatalf("không được sinh trùng worker broadcast: %+v", active)
	}
	if !mgr.Stop(-3) || len(mgr.ListActive()) != 0 {
		t.Fatal("Stop với SessionID âm phải dừng worker 0")
	}
}
