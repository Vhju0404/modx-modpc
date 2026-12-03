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

	if _, err := mgr.Start(cfg); err != nil {
		t.Fatalf("Start lỗi: %v", err)
	}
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
	if _, err := mgr.Start(cfg); err != nil {
		t.Fatalf("Start one-shot lỗi: %v", err)
	}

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

	w1, err := mgr.Start(DefaultConfig(0))
	if err != nil {
		t.Fatalf("Start(0) lỗi: %v", err)
	}
	w2, err := mgr.Start(DefaultConfig(-5))
	if err != nil {
		t.Fatalf("Start(-5) lỗi: %v", err)
	}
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

type mockStateReader struct {
	mu     sync.Mutex
	states []SessionSnapshot
	count  int
}

func (r *mockStateReader) set(count int, states ...SessionSnapshot) {
	r.mu.Lock()
	r.count = count
	r.states = append([]SessionSnapshot(nil), states...)
	r.mu.Unlock()
}

func (r *mockStateReader) SessionCount() int {
	r.mu.Lock()
	defer r.mu.Unlock()
	return r.count
}

func (r *mockStateReader) SessionStates() []SessionSnapshot {
	r.mu.Lock()
	defer r.mu.Unlock()
	out := make([]SessionSnapshot, len(r.states))
	copy(out, r.states)
	return out
}

func waitCmds(t *testing.T, sender *mockSender, timeout time.Duration, pred func([]string) bool) []string {
	t.Helper()
	deadline := time.Now().Add(timeout)
	for time.Now().Before(deadline) {
		cmds := sender.snapshot()
		if pred(cmds) {
			return cmds
		}
		time.Sleep(5 * time.Millisecond)
	}
	return sender.snapshot()
}

func containsCmd(cmds []string, target string) bool {
	for _, c := range cmds {
		if c == target {
			return true
		}
	}
	return false
}

func countCmd(cmds []string, target string) int {
	n := 0
	for _, c := range cmds {
		if c == target {
			n++
		}
	}
	return n
}

func TestUpSKHStateDrivenWaitsForMapAndRecoversOnHomeMap(t *testing.T) {
	sender := &mockSender{}
	reader := &mockStateReader{}
	reader.set(1, SessionSnapshot{ID: 1, MapID: 0, HP: 1000, MaxHP: 1000})

	mgr := NewManager(sender, chung.NewLogger())
	mgr.SetStateReader(reader)
	mgr.timings = workerTimings{
		stepDelay:        2 * time.Millisecond,
		tickUnit:         15 * time.Millisecond,
		gomapCooldown:    20 * time.Millisecond,
		zeroSessionGrace: 200 * time.Millisecond,
	}
	defer mgr.StopAll()

	cfg := DefaultConfig(1)
	cfg.Planet = "namec"
	cfg.UseClover = true
	cfg.AutoAttack = true
	cfg.AutoRevive = true
	cfg.AutoSwitchZone = false
	cfg.CloverIntervalSec = 100
	cfg.ReviveIntervalSec = 1

	if _, err := mgr.Start(cfg); err != nil {
		t.Fatalf("Start lỗi: %v", err)
	}

	// Khi đang ở Map 0: chỉ được gửi gomap 11, tuyệt đối chưa ăn Cỏ 4 lá hay bật tansat_on.
	cmds := waitCmds(t, sender, 300*time.Millisecond, func(c []string) bool {
		return containsCmd(c, "gomap 11")
	})
	if !containsCmd(cmds, "gomap 11") {
		t.Fatalf("chưa gửi gomap 11 khi ở Map 0: %v", cmds)
	}
	time.Sleep(40 * time.Millisecond)
	cmds = sender.snapshot()
	if containsCmd(cmds, ItemCo4La) || containsCmd(cmds, CmdTanSat) {
		t.Fatalf("không được gửi item/tansat_on trước khi tới Map 11: %v", cmds)
	}

	// Tới Map 11 -> phải gửi item 1635 và tansat_on.
	reader.set(1, SessionSnapshot{ID: 1, MapID: 11, HP: 1000, MaxHP: 1000})
	cmds = waitCmds(t, sender, 400*time.Millisecond, func(c []string) bool {
		return containsCmd(c, ItemCo4La) && containsCmd(c, CmdTanSat)
	})
	if !containsCmd(cmds, ItemCo4La) || !containsCmd(cmds, CmdTanSat) {
		t.Fatalf("khi tới Map 11 phải gửi item 1635 và tansat_on: %v", cmds)
	}

	// Chết về Map 0 -> phải gửi tansat_off, hs và gomap 11.
	prevLen := len(cmds)
	reader.set(1, SessionSnapshot{ID: 1, MapID: 0, HP: 0, MaxHP: 1000})
	waitCmds(t, sender, 500*time.Millisecond, func(c []string) bool {
		tail := c[prevLen:]
		return containsCmd(tail, CmdTanSatOff) && containsCmd(tail, CmdHoiSinh) && containsCmd(tail, "gomap 11")
	})
	tail := sender.snapshot()[prevLen:]
	if !containsCmd(tail, CmdTanSatOff) || !containsCmd(tail, CmdHoiSinh) || !containsCmd(tail, "gomap 11") {
		t.Fatalf("chết về Map 0 phải gửi tansat_off, hs, gomap 11: %v", tail)
	}

	// Quay lại Map 11 -> phải bật lại tansat_on.
	prevLen2 := len(sender.snapshot())
	reader.set(1, SessionSnapshot{ID: 1, MapID: 11, HP: 1000, MaxHP: 1000})
	waitCmds(t, sender, 500*time.Millisecond, func(c []string) bool {
		return containsCmd(c[prevLen2:], CmdTanSat)
	})
	if !containsCmd(sender.snapshot()[prevLen2:], CmdTanSat) {
		t.Fatalf("quay lại Map 11 phải bật lại tansat_on: %v", sender.snapshot()[prevLen2:])
	}
}

func TestUpSKHStopAndStopAllSendTanSatOff(t *testing.T) {
	sender := &mockSender{}
	mgr := NewManager(sender, chung.NewLogger())
	mgr.timings = workerTimings{stepDelay: 2 * time.Millisecond, tickUnit: 50 * time.Millisecond}

	if _, err := mgr.Start(DefaultConfig(1)); err != nil {
		t.Fatalf("Start(1) lỗi: %v", err)
	}
	if !mgr.Stop(1) {
		t.Fatal("Stop(1) phải trả về true")
	}
	if !containsCmd(sender.snapshot(), CmdTanSatOff) {
		t.Fatalf("Stop(1) phải gửi %q: %v", CmdTanSatOff, sender.snapshot())
	}

	sender2 := &mockSender{}
	mgr2 := NewManager(sender2, chung.NewLogger())
	mgr2.timings = workerTimings{stepDelay: 2 * time.Millisecond, tickUnit: 50 * time.Millisecond}
	if _, err := mgr2.Start(DefaultConfig(2)); err != nil {
		t.Fatalf("Start(2) lỗi: %v", err)
	}
	if _, err := mgr2.Start(DefaultConfig(3)); err != nil {
		t.Fatalf("Start(3) lỗi: %v", err)
	}
	mgr2.StopAll()
	if len(mgr2.ListActive()) != 0 {
		t.Fatal("StopAll phải dừng toàn bộ worker")
	}
	offCount := 0
	for _, c := range sender2.snapshot() {
		if c == CmdTanSatOff {
			offCount++
		}
	}
	if offCount < 2 {
		t.Fatalf("StopAll phải gửi tansat_off cho đủ 2 worker, nhận %d: %v", offCount, sender2.snapshot())
	}
}

func TestUpSKHConflictBetweenAllAndSingleSession(t *testing.T) {
	sender := &mockSender{}
	mgr := NewManager(sender, chung.NewLogger())
	mgr.timings = workerTimings{stepDelay: 2 * time.Millisecond, tickUnit: 50 * time.Millisecond}
	defer mgr.StopAll()

	if _, err := mgr.Start(DefaultConfig(2)); err != nil {
		t.Fatalf("Start(2) lỗi: %v", err)
	}
	if _, err := mgr.Start(DefaultConfig(0)); err == nil {
		t.Fatal("phải chặn bật worker 0 khi đã có worker 2 đang chạy")
	}
	mgr.Stop(2)

	if _, err := mgr.Start(DefaultConfig(0)); err != nil {
		t.Fatalf("Start(0) sau khi dừng worker 2 phải thành công: %v", err)
	}
	if _, err := mgr.Start(DefaultConfig(2)); err == nil {
		t.Fatal("phải chặn bật worker 2 khi worker 0 đang chạy")
	}
	mgr.Stop(0)
	if _, err := mgr.Start(DefaultConfig(2)); err != nil {
		t.Fatalf("Start(2) sau khi dừng worker 0 phải thành công: %v", err)
	}
}

func TestUpSKHWorkerZeroAutoStopsOnZeroSessions(t *testing.T) {
	sender := &mockSender{}
	reader := &mockStateReader{}
	reader.set(0)

	mgr := NewManager(sender, chung.NewLogger())
	mgr.SetStateReader(reader)
	mgr.timings = workerTimings{
		stepDelay:        2 * time.Millisecond,
		tickUnit:         10 * time.Millisecond,
		gomapCooldown:    20 * time.Millisecond,
		zeroSessionGrace: 35 * time.Millisecond,
	}
	defer mgr.StopAll()

	if _, err := mgr.Start(DefaultConfig(0)); err != nil {
		t.Fatalf("Start(0) lỗi: %v", err)
	}
	if len(mgr.ListActive()) != 1 {
		t.Fatalf("worker 0 phải tồn tại ban đầu trong grace period, nhận %d", len(mgr.ListActive()))
	}

	deadline := time.Now().Add(500 * time.Millisecond)
	for time.Now().Before(deadline) && len(mgr.ListActive()) != 0 {
		time.Sleep(10 * time.Millisecond)
	}
	if len(mgr.ListActive()) != 0 {
		t.Fatalf("worker 0 phải tự dừng khi SessionCount == 0 quá grace period, còn %d", len(mgr.ListActive()))
	}
}

func TestUpSKHRapidMapBounceRespectsConsumableCooldown(t *testing.T) {
	sender := &mockSender{}
	reader := &mockStateReader{}
	reader.set(1, SessionSnapshot{ID: 1, MapID: 11, HP: 1000, MaxHP: 1000})

	mgr := NewManager(sender, chung.NewLogger())
	mgr.SetStateReader(reader)
	mgr.timings = workerTimings{
		stepDelay:        2 * time.Millisecond,
		tickUnit:         15 * time.Millisecond,
		gomapCooldown:    20 * time.Millisecond,
		zeroSessionGrace: 200 * time.Millisecond,
	}
	defer mgr.StopAll()

	cfg := DefaultConfig(1)
	cfg.Planet = "namec"
	cfg.UseClover = true
	cfg.CloverIntervalSec = 600
	cfg.UsePrivateTicket = true
	cfg.TicketIntervalSec = 900
	cfg.AutoAttack = true
	cfg.AutoSwitchZone = false
	cfg.AutoRevive = false

	if _, err := mgr.Start(cfg); err != nil {
		t.Fatalf("Start lỗi: %v", err)
	}

	// Lần đầu vào Map 11: ăn cả Cỏ 4 lá, Vé riêng tư và bật tàn sát.
	cmds := waitCmds(t, sender, 400*time.Millisecond, func(c []string) bool {
		return countCmd(c, CmdTanSat) >= 1
	})
	if countCmd(cmds, ItemCo4La) != 1 || countCmd(cmds, ItemVeRiengTu) != 1 || countCmd(cmds, CmdTanSat) != 1 {
		t.Fatalf("khởi đầu trên Map 11 sai lệnh: %v", cmds)
	}

	// Rời Map 11 về Map 0 nhanh: phải gửi tansat_off và gomap 11.
	prevLen := len(cmds)
	reader.set(1, SessionSnapshot{ID: 1, MapID: 0, HP: 1000, MaxHP: 1000})
	waitCmds(t, sender, 400*time.Millisecond, func(c []string) bool {
		tail := c[prevLen:]
		return containsCmd(tail, CmdTanSatOff) && containsCmd(tail, "gomap 11")
	})

	// Quay lại Map 11 ngay trong cooldown: chỉ bật lại tansat_on, KHÔNG gửi lại item 1635 / 1825.
	reader.set(1, SessionSnapshot{ID: 1, MapID: 11, HP: 1000, MaxHP: 1000})
	waitCmds(t, sender, 400*time.Millisecond, func(c []string) bool {
		return countCmd(c, CmdTanSat) >= 2
	})
	time.Sleep(35 * time.Millisecond)

	finalCmds := sender.snapshot()
	if got := countCmd(finalCmds, CmdTanSat); got != 2 {
		t.Fatalf("tansat_on count = %d, want 2 (cmds=%v)", got, finalCmds)
	}
	if got := countCmd(finalCmds, ItemCo4La); got != 1 {
		t.Fatalf("%s count = %d, want 1 (cmds=%v)", ItemCo4La, got, finalCmds)
	}
	if got := countCmd(finalCmds, ItemVeRiengTu); got != 1 {
		t.Fatalf("%s count = %d, want 1 (cmds=%v)", ItemVeRiengTu, got, finalCmds)
	}
}
